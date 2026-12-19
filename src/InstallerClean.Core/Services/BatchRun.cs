using System.ComponentModel;
using System.Diagnostics;
using System.IO.Abstractions;
using InstallerClean.Compatibility;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Models;

namespace InstallerClean.Services;

/// <summary>What a look found (<see cref="BatchRun.Look"/>).</summary>
internal enum LookResult
{
    /// <summary>
    /// The read could not be made, and the batch has been ended on it
    /// (<see cref="BatchRun.Ended"/>). First member so that it is what the type's own zero
    /// carries.
    /// </summary>
    Failed,

    /// <summary>The watch reads unchanged and Windows Installer is not busy.</summary>
    Clean,

    /// <summary>The records have changed, the watch is not established, or Windows Installer is busy.</summary>
    NotClean,
}

/// <summary>What the comparison of a held file with the standing check's reading of it found (<see cref="BatchRun.CompareAtTake(IHeldFile, string, out FileStamp, bool)"/>).</summary>
internal enum TakeComparison
{
    /// <summary>The file is as the check read it, or there is no reading to compare it with.</summary>
    Same,

    /// <summary>
    /// The file has changed since the check read it, or could not be read at the hold for
    /// the first time in the batch. The caller lets the file go, still in its place, and
    /// settles.
    /// </summary>
    Differs,

    /// <summary>
    /// The file could not be read at the hold for the second time in the batch. The caller
    /// lets it go, still in its place, and then files it (<see cref="BatchRun.RefuseUnreadAtTake"/>).
    /// </summary>
    Refused,

    /// <summary>
    /// The file differed from the check's reading at the take for the third time in the
    /// batch. The caller lets it go, still in its place, and then files it
    /// (<see cref="BatchRun.RefuseChangedAtTake"/>), and the batch goes on.
    /// </summary>
    KeptChanging,
}

/// <summary>
/// One run of a Move or a Delete over one batch: what both services keep while they work
/// through the files, and the steps both make the same way. A service makes one for each
/// call and disposes of it when the call ends, so nothing of a batch outlives it; the
/// services themselves are singletons.
///
/// THE LOOK is a read of the watch armed before the batch's last full check and a read of
/// whether Windows Installer is busy. A service looks before it begins on a file and
/// again once the file is out of use, and acts only on clean looks; a Move that
/// copies a file looks before the copy as well.
///
/// THE SETTLE is what follows a look that is not clean: the watch is given up, the full
/// check is made again over every file not yet done (<see cref="IBatchCheck"/>, which
/// waits for Windows Installer first), the files that check drops leave the batch as
/// held back, and the run goes on under the new check's watch. A file in hand is put back
/// before a settle begins, since a full check reads each file in its place.
///
/// THE COMPARISON AT THE TAKE is made on the file as it is held, before it is taken out of
/// use: its stamp, read through the held handle, against the standing check's reading of
/// it (<see cref="CompareAtTake(IHeldFile, string, out FileStamp, bool)"/>). A file that has changed since the check read it is let
/// go and the batch settles, so the check is made again on the file as it now is.
/// </summary>
internal sealed class BatchRun : IDisposable
{
    private readonly IBatchCheck _batchCheck;
    private readonly IPendingRebootService _signals;
    private readonly IFileSystem _fs;
    private readonly InstallerCacheRoot _cacheRoot;
    private readonly string _operation;
    private readonly IProgress<OperationProgress>? _progress;
    private readonly CancellationToken _token;

    private readonly HashSet<string> _dropped = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _done = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _reported = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<string> _heldBack = [];
    private readonly List<SourceRootGivenUp> _sourceRootsGivenUp = [];
    private readonly List<string> _inUse = [];
    private StandingCheck _check;
    private int _position;
    // The file the last line named, and whether a check has reported since that line.
    private string? _lastNamed;
    private bool _checkReported;

    // The size of each file in the batch where the run counts bytes, and null where it counts
    // files only. The largest share of the batch any report has given, as the bytes done and
    // the total it was of, and when the last report made partway through a file was made.
    private Dictionary<string, long>? _sizes;
    private long _doneReached;
    private long _totalReached = 1;
    private long _lastCopyReportAt;
    private long _putBackAt;
    private long _refusedAsInUseAt;
    private BatchRunCounts _counts;

    // What the last look read: the watch, and the signal the busy read found where it made
    // one and found one. A settle is counted under it.
    private RecordsWatchReading _lookWatch;
    private PendingRebootReason? _lookSignal;

    // Whether the next settle is for a file that differed from the check's reading of it, or
    // could not be read, at the take; a look clears it.
    private bool _settleForTake;

    // The files whose stamp could not be read at the take once already in this batch.
    private readonly HashSet<string> _unreadAtTake = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>How many times a file may differ from the check's reading at the take before it is let go.</summary>
    private const int DifferencesAtTakeLimit = 3;

    // How many times each file has differed from the check's reading at the take in this batch.
    private readonly Dictionary<string, int> _differedAtTake = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// The least time between a file being refused as in use and its second try. In a
    /// long batch the files that follow it take longer than this and nothing is waited
    /// for. In a short one the second try would otherwise come at once, while whatever
    /// had the file open for a moment still has it.
    /// </summary>
    internal static readonly TimeSpan PauseBeforeTheSecondTry = Durations.FromSeconds(1);

    /// <param name="check">The standing check the host made, which this run owns from here on.</param>
    /// <param name="operation">"Move" or "Delete", for the crash log's entries.</param>
    internal BatchRun(
        StandingCheck check, IBatchCheck batchCheck, IPendingRebootService signals, IFileSystem fileSystem,
        InstallerCacheRoot cacheRoot, string operation, IProgress<OperationProgress>? progress,
        CancellationToken token)
    {
        _check = check;
        _batchCheck = batchCheck;
        _signals = signals;
        _fs = fileSystem;
        _cacheRoot = cacheRoot;
        _operation = operation;
        _progress = progress;
        _token = token;
        Files = check.Files;
        FailureLog = new PerItemFailureLog(operation, "The per-file list is on the completion screen.");
    }

    /// <summary>The least time between two reports made partway through a file's copy.</summary>
    internal static readonly TimeSpan CopyReportEvery = Durations.FromMilliseconds(250);

    /// <summary>
    /// The least time between two reports made partway through a file's copy. A test sets it to
    /// nothing, so that every read of the copy is reported.
    /// </summary>
    internal TimeSpan CopyReportInterval { get; set; } = CopyReportEvery;

    /// <summary>The files the batch began with, in order. A settle can drop some (<see cref="InBatch"/>).</summary>
    internal IReadOnlyList<string> Files { get; }

    /// <summary>Each file the run could not act on, with its cause.</summary>
    internal List<FileOperationError> Errors { get; } = [];

    internal PerItemFailureLog FailureLog { get; }

    /// <summary>The files later checks dropped from the batch, none of them touched.</summary>
    internal IReadOnlyList<string> HeldBack => _heldBack;

    /// <summary>How many of <see cref="HeldBack"/> fell to each cause.</summary>
    internal HeldBackReasons HeldBackReasons { get; private set; }

    /// <summary>The drives and shares later checks that stood stopped waiting for.</summary>
    internal IReadOnlyList<SourceRootGivenUp> SourceRootsGivenUp => _sourceRootsGivenUp;

    /// <summary>The waits on a source folder those checks made.</summary>
    internal int SourceWaitCount { get; private set; }

    /// <summary>What the later checks did, for the opt-in report.</summary>
    internal BatchCheckCounts CheckCounts { get; private set; }

    /// <summary>Why the batch ended before its last file. Null while it has not.</summary>
    internal BatchEnd? Ended { get; private set; }

    /// <summary>
    /// What the run did on its way through the files, for the opt-in report. Read once the
    /// batch is over and <see cref="FileWhatIsStillInUse"/> has run, so that the files
    /// neither finished with nor held back are those the batch ended or was cancelled
    /// before finishing with.
    /// </summary>
    internal BatchRunCounts Counts => _counts with
    {
        InUseAtTake = _inUse.Count,
        FilesNotFinished = Files.Count(f => !_done.Contains(f) && !_dropped.Contains(f)),
    };

    /// <summary>Counts a file moved or deleted at the one more try after the last file.</summary>
    internal void CountTakenAtTheSecondTry() =>
        _counts = _counts with { InUseTakenAtSecondTry = _counts.InUseTakenAtSecondTry + 1 };

    /// <summary>Counts a file a Move sent to its destination by copying it.</summary>
    internal void CountMovedByCopy() => _counts = _counts with { MovedByCopy = _counts.MovedByCopy + 1 };

    /// <summary>Counts a copy a Move is to make again, the file having changed since the last.</summary>
    internal void CountCopyMadeAgain() => _counts = _counts with { CopiesMadeAgain = _counts.CopiesMadeAgain + 1 };

    /// <summary>The files refused as in use on their first try, for the one more try after the last file.</summary>
    internal IReadOnlyList<string> InUse => _inUse;

    /// <summary>
    /// Makes the run's reports count bytes, for a Move that copies its files. The size of
    /// each file is the one the standing check read. Where the check read none of one of
    /// them, or the files hold no bytes between them, the reports stay counts of files: a
    /// total with a file missing from it would run past its end.
    /// </summary>
    internal void CountBytes()
    {
        var sizes = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        foreach (var file in Files)
        {
            if (!_check.Baseline.TryGetValue(file, out var stamp)) return;
            sizes[file] = stamp.Length;
        }

        if (sizes.Values.Sum() > 0) _sizes = sizes;
    }

    /// <summary>
    /// The bytes done and the bytes in the batch now, where the run counts bytes:
    /// <paramref name="inFile"/> is how much of the file in hand has been copied. Done is the
    /// finished files, which include those filed as errors, and the file in hand as far as
    /// it is copied, and is never a smaller share of the total than an earlier report gave
    /// nor more than the total. A copy made again starts the file's count over, and a file
    /// a check drops takes its bytes out of the total, without moving the share back.
    /// Where the run counts files, both are -1.
    /// </summary>
    private (long Done, long Total) BytesNow(long inFile)
    {
        if (_sizes is null) return (-1, -1);
        long total = 0, finished = 0;
        foreach (var file in Files)
        {
            if (_dropped.Contains(file)) continue;
            var size = _sizes[file];
            total += size;
            if (_done.Contains(file)) finished += size;
        }

        if (total <= 0) return (-1, -1);
        // The least bytes that make the share an earlier report gave, worked in decimal so no
        // byte is lost to rounding and the share cannot fall.
        var atLeast = (long)Math.Ceiling((decimal)_doneReached * total / _totalReached);
        var done = Math.Min(Math.Max(finished + inFile, atLeast), total);
        _doneReached = done;
        _totalReached = total;
        return (done, total);
    }

    /// <summary>
    /// Reports how far the copy of <paramref name="path"/> has got, at most once in
    /// <see cref="CopyReportInterval"/>, which a copy reading a megabyte at a time would
    /// otherwise exceed by hundreds of thousands of reports in a long batch. The line is
    /// <see cref="OperationProgress.Resumed"/>: the file is the one already reached and the
    /// count has not moved. A host that throws costs the copy nothing, since the line says
    /// nothing a later one does not.
    /// </summary>
    internal void ReportCopied(string path, long copied)
    {
        if (_progress is null || _sizes is null) return;
        var now = Stopwatch.GetTimestamp();
        if (now - _lastCopyReportAt < CopyReportInterval.Ticks * Stopwatch.Frequency / TimeSpan.TicksPerSecond)
            return;
        _lastCopyReportAt = now;
        // One byte short of the file's end, so the batch is not at its end until the file is
        // finished with: what follows the last read (the length check, the naming of the
        // copy, the original's removal) is still to come.
        _sizes.TryGetValue(path, out var size);
        var (done, total) = BytesNow(Math.Min(copied, Math.Max(size - 1, 0)));
        try
        {
            _progress.Report(new OperationProgress(
                _position, Files.Count - _dropped.Count, PathText.GetFileName(path), Resumed: true,
                BytesDone: done, BytesTotal: total));
        }
        catch (Exception ex) when (!BatchStop.EndsBatch(ex, _token))
        {
            CrashLog.TryWrite(ex);
        }
    }

    /// <summary>Whether <paramref name="path"/> is still in the batch: no settle has dropped it.</summary>
    internal bool InBatch(string path) => !_dropped.Contains(path);

    /// <summary>Ends the batch for a reason a service finds itself.</summary>
    internal void End(BatchEnd end) => Ended ??= end;

    /// <summary>
    /// Marks <paramref name="path"/> as finished with, whether it was acted on or filed as
    /// an error, so no later check is asked about it.
    /// </summary>
    internal void Done(string path) => _done.Add(path);

    /// <summary>
    /// Reports <paramref name="path"/> as the file the run has reached, once however often
    /// a settle starts the file again. The count is of the files reached and the total of
    /// the files still in the batch. At the second try (<paramref name="lastTry"/>) a file
    /// already reached is named again, the count as it stands, where the last line named
    /// another (<see cref="OperationProgress.Resumed"/>).
    /// </summary>
    internal void ReportReached(string path, bool lastTry = false)
    {
        if (_reported.Add(path))
        {
            _position++;
            Name(path, resumed: false);
        }
        else if (lastTry && !string.Equals(_lastNamed, path, StringComparison.OrdinalIgnoreCase))
        {
            Name(path, resumed: true);
        }
    }

    /// <summary>Reports the line naming <paramref name="path"/>, at the count as it stands.</summary>
    private void Name(string path, bool resumed)
    {
        _lastNamed = path;
        _checkReported = false;
        _lastCopyReportAt = Stopwatch.GetTimestamp();
        var (done, total) = BytesNow(0);
        _progress?.Report(new OperationProgress(
            _position, Files.Count - _dropped.Count, PathText.GetFileName(path), Resumed: resumed,
            BytesDone: done, BytesTotal: total));
    }

    /// <summary>
    /// After a check in the middle of the batch that stood, where the check reported a stage,
    /// reports that the batch goes on (<see cref="OperationProgress.Resumed"/>): the check's
    /// stage holds the host's heading, and a file the settle starts again is not reported
    /// again, while a settle at the last file, or one dropping every file left, has no file
    /// after it to report at all. It names the file last named where that file is still in
    /// the batch and not finished with, which is the file the settle starts again.
    /// </summary>
    private void ReportGoingOn()
    {
        if (!_checkReported) return;
        _checkReported = false;
        var name = _lastNamed is { } last && InBatch(last) && !_done.Contains(last)
            ? PathText.GetFileName(last)
            : string.Empty;
        // A host that throws here costs no file: the file in hand may already be dropped or
        // filed, and the line is only the heading's.
        try
        {
            var (done, total) = BytesNow(0);
            _progress?.Report(new OperationProgress(
                _position, Files.Count - _dropped.Count, name, Resumed: true, BytesDone: done, BytesTotal: total));
        }
        catch (Exception ex) when (!BatchStop.EndsBatch(ex, _token))
        {
            CrashLog.TryWrite(ex);
        }
    }

    /// <summary>
    /// The checks made on a file in its place before the first look: that it is there, is
    /// not a link, and resolves to a file directly in the Installer folder. False where
    /// one refuses it, with the error filed and the file finished with.
    ///
    /// THE LAST TWO READ THE REAL FILESYSTEM whatever filesystem was injected, so a
    /// substitute cannot answer for them, and they run on the file in its place and never
    /// on a file in hand: the containment guard passes only a file that stands directly in
    /// the Installer folder.
    ///
    /// A LINK IS REFUSED FIRST, so a symlink is reported as one: acting on a link acts on
    /// the link or reads through it to a file outside the folder. An attribute read that
    /// fails refuses the file as an unknown error, since it has not shown a link.
    ///
    /// THE CONTAINMENT GUARD IS TESTED INVERTED, so only an answer that positively said
    /// Safe goes on to the take, and a member added to
    /// <see cref="CandidateGuard.RemovalSafety"/> later is a refusal. The default arm files
    /// the unknown error Unproven files and does not borrow its sentence: a member nobody
    /// has written yet has not been shown to be a path that could not be resolved.
    /// </summary>
    internal bool PassesSourceChecks(string path)
    {
        if (!_fs.File.Exists(path)) return Refuse(new MissingSourceFile(path));

        var reparse = StorageHelpers.CheckReparsePoint(path, out var reparseError);
        if (reparse == StorageHelpers.ReparseCheck.Yes) return Refuse(new SourceIsReparsePoint(path));
        if (reparse == StorageHelpers.ReparseCheck.Unreadable)
        {
            FailureLog.Record(reparseError!);
            return Refuse(new UnknownError(path));
        }

        var safety = CandidateGuard.CheckSafeToRemove(path, _cacheRoot);
        if (safety == CandidateGuard.RemovalSafety.Safe) return true;
        switch (safety)
        {
            case CandidateGuard.RemovalSafety.Refused:
                return Refuse(new CandidateOutsideCache(path));
            case CandidateGuard.RemovalSafety.Unproven:
                FailureLog.Record(new InvalidOperationException(
                    $"{_operation} refused: {path} could not be resolved, so it could not be shown to be inside the Installer cache."));
                return Refuse(new UnknownError(path));
            default:
                FailureLog.Record(new InvalidOperationException(
                    $"{_operation} refused: the containment guard answered {safety} for {path}, which this service has no handling for."));
                return Refuse(new UnknownError(path));
        }
    }

    /// <summary>Files <paramref name="error"/> and finishes with its file. Always false, for a caller to return.</summary>
    internal bool Refuse(FileOperationError error)
    {
        Errors.Add(error);
        Done(error.FilePath);
        return false;
    }

    /// <summary>
    /// Files what Windows refused at <paramref name="step"/> for <paramref name="path"/>
    /// by its error: a sharing or lock violation as in use, an access refusal as that, a
    /// file or path not found as no longer there, and anything else as an IO failure. The
    /// error and the step go to the crash log, which is the only place the code is kept.
    /// </summary>
    internal void RefuseByWindowsError(string path, int windowsError, string step)
    {
        FailureLog.Record(
            new IOException($"{_operation}: {step} was refused for {path}.", new Win32Exception(windowsError)),
            cause: $"{step}:{windowsError}");
        Refuse(windowsError switch
        {
            Kernel32.ERROR_SHARING_VIOLATION or Kernel32.ERROR_LOCK_VIOLATION => new FileInUse(path),
            Kernel32.ERROR_ACCESS_DENIED => new AccessDenied(path),
            Kernel32.ERROR_FILE_NOT_FOUND or Kernel32.ERROR_PATH_NOT_FOUND => new MissingSourceFile(path),
            _ => new IOFailure(path),
        });
    }

    /// <summary>
    /// A file something else has open. On its first try it is remembered for one more try
    /// after the last file: a scanner's open of a file lasts a moment, and a file Windows
    /// Installer has open stays refused and stays in its place. On that second try it is
    /// filed as in use.
    /// </summary>
    internal void RefuseAsInUse(string path, bool lastTry)
    {
        if (lastTry)
        {
            Refuse(new FileInUse(path));
            return;
        }

        _inUse.Add(path);
        _refusedAsInUseAt = Stopwatch.GetTimestamp();
    }

    /// <summary>
    /// Waits, where any file was refused as in use, until
    /// <see cref="PauseBeforeTheSecondTry"/> has passed since the last such refusal. A
    /// service calls it between the batch's files and the second try at those files. A
    /// cancel ends the wait as it ends the batch.
    /// </summary>
    internal Task BeforeTheSecondTryAsync() =>
        _inUse.Count == 0
            ? Task.CompletedTask
            : InHandPause.SinceAsync(_refusedAsInUseAt, PauseBeforeTheSecondTry, _token);

    /// <summary>
    /// Files as in use every file that was remembered for one more try and never had it,
    /// because the batch was cancelled, was stopped or ended first. Each was reached and
    /// refused, so it is an error of the batch and not a file the batch never came to. A
    /// host works out what a stopped batch did from the files it reached in order, which
    /// are the ones acted on and the ones filed.
    /// </summary>
    internal void FileWhatIsStillInUse()
    {
        foreach (var path in _inUse)
            if (!_done.Contains(path) && !_dropped.Contains(path)) Refuse(new FileInUse(path));
    }

    /// <summary>
    /// Files what Windows refused at <paramref name="step"/>, a step made on the Move's
    /// destination and not on the file: an access refusal as that, and anything else as an
    /// IO failure. The file itself is where it was.
    /// </summary>
    internal void RefuseForDestination(string path, int windowsError, string step)
    {
        FailureLog.Record(
            new IOException($"{_operation}: {step} was refused for {path}.", new Win32Exception(windowsError)),
            cause: $"{step}:{windowsError}");
        Refuse(windowsError == Kernel32.ERROR_ACCESS_DENIED ? new AccessDenied(path) : new IOFailure(path));
    }

    /// <summary>
    /// Opens <paramref name="path"/> to the app alone, where it stands. Null where it
    /// could not be held, with the file filed or remembered as in use.
    /// </summary>
    internal IHeldFile? Hold(IInHandBatch hand, string path, bool lastTry)
    {
        var hold = hand.Hold(path);
        return Opened(hold.Outcome, hold.File, hold.WindowsError, path, lastTry) ? hold.File : null;
    }

    /// <summary>
    /// Opens <paramref name="path"/> to be read for a copy, where it stands. Null where
    /// it could not be opened, with the file filed or remembered as in use.
    /// </summary>
    internal ICopySource? OpenToCopy(IInHandBatch hand, string path, bool lastTry)
    {
        var open = hand.OpenToCopy(path);
        return Opened(open.Outcome, open.Source, open.WindowsError, path, lastTry) ? open.Source : null;
    }

    /// <summary>
    /// Whether an open of <paramref name="path"/> gave something to work with. Where it
    /// did not, the file is filed by what the open found, or remembered as in use.
    /// </summary>
    private bool Opened(HoldOutcome outcome, object? opened, int windowsError, string path, bool lastTry)
    {
        switch (outcome)
        {
            case HoldOutcome.Held when opened is not null:
                return true;
            case HoldOutcome.InUse:
                RefuseAsInUse(path, lastTry);
                return false;
            case HoldOutcome.Gone:
                return Refuse(new MissingSourceFile(path));
            case HoldOutcome.NotAPlainFile:
                // A link or a folder now stands where the checks made on the file in its
                // place found a file. Which of the two is not established, so no error
                // naming one is filed.
                FailureLog.Record(new InvalidOperationException(
                    $"{_operation} refused: {path} was no longer a plain file when it was opened."));
                return Refuse(new UnknownError(path));
            default:
                RefuseByWindowsError(path, windowsError, "the open of the file");
                return false;
        }
    }

    /// <summary>
    /// Takes a held file out of use (<see cref="IHeldFile.TakeOut"/>). False where Windows
    /// refused, with the file in its place, the handle closed and the file filed, or
    /// remembered as in use where the refusal was a sharing or lock violation. A take that
    /// could not be undone leaves the file out of its place, and it is filed as a put-back
    /// would file it (<see cref="PutBack"/>).
    /// </summary>
    internal bool TakeOut(IHeldFile held, IInHandBatch hand, bool lastTry)
    {
        if (held.TakeOut(out var code)) return true;
        if (held.IsOut)
        {
            PutBack(held, hand);
            return false;
        }
        held.Dispose();
        if (code is Kernel32.ERROR_SHARING_VIOLATION or Kernel32.ERROR_LOCK_VIOLATION)
            RefuseAsInUse(held.RecordedPath, lastTry);
        else
            RefuseByWindowsError(held.RecordedPath, code, "the take");
        return false;
    }

    /// <summary>
    /// Puts a held file back in use where it was recorded, if it is out of use, and closes
    /// its handles. False where the file would not go back: it is then left whole in the
    /// batch's folder of second names, filed with that folder's path so that a person can find it, and
    /// finished with. <paramref name="forALook"/> is true where a look made with the file out
    /// of use was not clean, and the file is then counted as put back
    /// (<see cref="BatchRunCounts.PutBacks"/>) where it went back.
    /// </summary>
    internal bool PutBack(IHeldFile held, IInHandBatch hand, bool forALook = false)
    {
        var wasOut = held.IsOut;
        var code = 0;
        var back = !wasOut || held.PutBack(out code);
        if (!back)
        {
            FailureLog.Record(
                new IOException(
                    $"{_operation}: {held.RecordedPath} could not be put back in its place and is in {hand.SecondNamesFolder}.",
                    new Win32Exception(code)),
                cause: $"put back:{code}");
            Refuse(new FileLeftInHand(held.RecordedPath, hand.SecondNamesFolder));
        }
        else if (wasOut)
        {
            _putBackAt = Stopwatch.GetTimestamp();
            if (forALook) _counts = _counts with { PutBacks = _counts.PutBacks + 1 };
        }
        held.Dispose();
        return back;
    }

    /// <summary>
    /// Reads the watch and, where it is unchanged, whether Windows Installer is busy. It
    /// makes those two reads and no other: a look is made twice for every file, and three
    /// times for a file a Move copies. What they
    /// read is kept, for a settle after the look to be counted under.
    ///
    /// A read that throws ends the batch (<see cref="BatchEndReason.CheckFailed"/>) and
    /// answers <see cref="LookResult.Failed"/>, so that a caller with a file in hand puts it back
    /// on the way out as it does after any look that is not clean.
    /// </summary>
    internal LookResult Look()
    {
        try
        {
            _lookSignal = null;
            _settleForTake = false;
            _lookWatch = _check.Watch.Read();
            if (_lookWatch != RecordsWatchReading.Unchanged) return LookResult.NotClean;
            var busy = _signals.CheckBusy();
            if (!busy.IsBlocked) return LookResult.Clean;
            _lookSignal = busy.Reason;
            return LookResult.NotClean;
        }
        catch (Exception ex) when (!BatchStop.EndsBatch(ex, _token))
        {
            End(new BatchEnd(BatchEndReason.CheckFailed, Failure: ex));
            return LookResult.Failed;
        }
    }

    /// <summary>
    /// Settles after <paramref name="look"/>, which was not clean. True where the run goes
    /// on, under a new standing check; the caller then asks <see cref="InBatch"/> before it
    /// goes back to a file. False where the batch has ended (<see cref="Ended"/>).
    ///
    /// CALL IT WITH NO FILE IN HAND. The full check reads each file in its place, and the
    /// wait before it can last as long as an installation.
    ///
    /// ONLY A CHECK THAT STANDS DROPS FILES. One that did not stand is thrown away whole
    /// inside <see cref="IBatchCheck"/> and made again over the same files.
    /// </summary>
    internal async Task<bool> SettleAsync(LookResult look)
    {
        if (look == LookResult.Failed || Ended is not null) return false;

        // Nothing is left to check where the file the look was made for has since been
        // finished with and was the last.
        var notYetDone = Files.Where(f => !_done.Contains(f) && !_dropped.Contains(f)).ToList();
        if (notYetDone.Count == 0) return true;
        var settleRecordsChanged = false;

        // The request that keeps the PC awake is kept until the new check has made its own,
        // so no moment of the pause or the wait is without one.
        var awake = _check.TakeAwake();
        _check.Dispose();

        BatchCheckResult result;
        try
        {
            // See InHandPause.AfterAPutBack. A cancel during it ends the batch as any cancel does.
            await InHandPause.SinceAsync(_putBackAt, InHandPause.AfterAPutBack, _token).ConfigureAwait(false);

            // Counted here, where the check is made, so a cancel in the pause counts no settle.
            var recordsChanged = CountSettle();

            try
            {
                result = await _batchCheck.RunAsync(notYetDone, _check.WaitBound, new CheckReports(this), _token)
                    .ConfigureAwait(false);
            }
            catch (Exception ex) when (!BatchStop.EndsBatch(ex, _token))
            {
                End(new BatchEnd(BatchEndReason.CheckFailed, Failure: ex));
                return false;
            }

            settleRecordsChanged = recordsChanged;
        }
        finally
        {
            awake?.Dispose();
        }

        CheckCounts += result.Counts;
        if (settleRecordsChanged && result.Counts.CallsNeverBusy > 0)
            _counts = _counts with
            {
                SettlesForRecordsChangedNotBusy = _counts.SettlesForRecordsChangedNotBusy + 1,
                ChecksForRecordsChangedNotBusy = _counts.ChecksForRecordsChangedNotBusy + result.Counts.ChecksMade,
                CheckMillisecondsForRecordsChangedNotBusy =
                    _counts.CheckMillisecondsForRecordsChangedNotBusy + result.Counts.CheckMilliseconds,
            };
        if (result.Stood is not { } stood)
        {
            // One of the two is always set (BatchCheckResult).
            End(result.Ended!);
            return false;
        }

        _check = stood;
        foreach (var dropped in stood.Result.Dropped)
        {
            if (!_dropped.Add(dropped)) continue;
            _heldBack.Add(dropped);
            // A file already reported gives its place in the count to the next one.
            if (_reported.Contains(dropped)) _position--;
        }
        HeldBackReasons += stood.Result.Reasons;
        _sourceRootsGivenUp.AddRange(stood.Result.SourceRootsGivenUp);
        SourceWaitCount += stood.Result.SourceWaitCount;
        ReportGoingOn();
        return true;
    }

    /// <summary>
    /// Compares <paramref name="held"/>, held at <paramref name="path"/>, with the standing
    /// check's reading of it (<see cref="StandingCheck.Baseline"/>), before the file leaves its
    /// place. <paramref name="atTake"/> is its stamp, read through the held handle where there is
    /// something to compare it with, and otherwise the default.
    ///
    /// A file the check did not read is taken under the watch and the looks, as every file is
    /// (<see cref="BatchCheckCounts.BaselineReadsFailed"/>). Where <paramref name="readNeeded"/>
    /// is true, because the caller compares the stamp with something else too, a failed read
    /// is dealt with as below whether or not the check read the file.
    ///
    /// A FAILED READ AT THE TAKE IS A DIFFERENCE, the first time in the batch for that file:
    /// nothing shows the file is the one the check read. The second time, the answer is
    /// <see cref="TakeComparison.Refused"/>: the caller lets the file go, still in its place, and
    /// files it (<see cref="RefuseUnreadAtTake"/>), so a file that cannot be read never settles
    /// the batch without end. Every settle reads a new reading, and the count of failed reads is
    /// kept across settles.
    ///
    /// A FILE THAT DIFFERS FROM THE CHECK'S READING settles the first and the second time in the
    /// batch. The third time the answer is <see cref="TakeComparison.KeptChanging"/>: the caller lets
    /// the file go, still in its place, files it (<see cref="RefuseChangedAtTake"/>) and goes on to
    /// the next file. The count is kept across settles, and a difference never counts towards
    /// <see cref="BatchCheck"/>'s limit of checks the watch spoiled.
    /// </summary>
    internal TakeComparison CompareAtTake(IHeldFile held, string path, out FileStamp atTake, bool readNeeded = false)
    {
        atTake = default;
        var checkRead = _check.Baseline.TryGetValue(path, out var atCheck);
        if (!checkRead && !readNeeded) return TakeComparison.Same;
        return Compare(path, held.TryReadStamp(out atTake), atTake, checkRead, atCheck);
    }

    /// <summary>
    /// Compares <paramref name="path"/>, open to be copied, with the standing check's reading
    /// of it, from the stamp read through the handle the copy is read from
    /// (<see cref="ICopySource.Stamp"/>), before any byte is copied. The copy is later
    /// compared with the file by this stamp, so a stamp that did not read is dealt with as at
    /// the hold whether or not the check read the file.
    /// </summary>
    internal TakeComparison CompareAtTake(ICopySource source, string path) =>
        Compare(path, source.StampRead, source.Stamp, _check.Baseline.TryGetValue(path, out var atCheck), atCheck);

    /// <summary>
    /// Files <paramref name="path"/> as an IO failure after <see cref="TakeComparison.Refused"/>.
    /// CALL IT ONLY ONCE THE FILE IS LET GO: the crash log's write can wait on the disk, and
    /// nothing that can wait runs while a file is held.
    /// </summary>
    internal void RefuseUnreadAtTake(string path)
    {
        FailureLog.Record(
            new IOException($"{_operation}: {path} could not be read twice when it was held, so it was left in its place."),
            cause: "stamp at the take");
        _counts = _counts with { FilesRefusedUnreadAtTake = _counts.FilesRefusedUnreadAtTake + 1 };
        Refuse(new IOFailure(path));
    }

    /// <summary>
    /// Files <paramref name="path"/> as one that kept changing, after <see cref="TakeComparison.KeptChanging"/>:
    /// it was not as the check read it at the take, each time in the batch it was held, the third
    /// time with no settle after it. CALL IT ONLY ONCE THE FILE IS LET GO, as
    /// <see cref="RefuseUnreadAtTake"/> is.
    /// </summary>
    internal void RefuseChangedAtTake(string path)
    {
        FailureLog.Record(
            new IOException(
                $"{_operation}: {path} differed from the check's reading of it {DifferencesAtTakeLimit} times "
                + "in this batch, so it was left in its place."),
            cause: "changed at the take");
        _counts = _counts with { FilesRefusedChangedAtTake = _counts.FilesRefusedChangedAtTake + 1 };
        Refuse(new FileKeptChanging(path));
    }

    /// <summary>
    /// Files <paramref name="path"/> as one that kept changing, for a Move that made
    /// <paramref name="copies"/> copies of it and found it unlike each when it came to take it.
    /// CALL IT ONLY ONCE THE FILE IS LET GO.
    /// </summary>
    internal void RefuseCopyKeptChanging(string path, int copies)
    {
        FailureLog.Record(
            new IOException($"{_operation}: {path} differed at the take from each of {copies} copies made of it."),
            cause: "copy kept changing");
        _counts = _counts with { FilesRefusedCopyKeptChanging = _counts.FilesRefusedCopyKeptChanging + 1 };
        Refuse(new FileKeptChanging(path));
    }

    private TakeComparison Compare(string path, bool read, in FileStamp atTake, bool checkRead, in FileStamp atCheck)
    {
        if (!read)
        {
            if (_unreadAtTake.Add(path))
            {
                _settleForTake = true;
                return TakeComparison.Differs;
            }

            return TakeComparison.Refused;
        }

        if (checkRead && atTake != atCheck)
        {
            _differedAtTake.TryGetValue(path, out var differed);
            _differedAtTake[path] = ++differed;
            if (differed >= DifferencesAtTakeLimit) return TakeComparison.KeptChanging;
            _settleForTake = true;
            return TakeComparison.Differs;
        }
        return TakeComparison.Same;
    }

    /// <summary>
    /// Counts a settle under what the look before it read, or under the comparison at the take
    /// where that is what began it, and answers whether it was the watch reading changed. A
    /// look returns on the watch without the busy read, and the busy read names the first
    /// signal it finds, so each settle counts under one cause.
    /// </summary>
    private bool CountSettle()
    {
        var c = _counts with { Settles = _counts.Settles + 1 };
        if (_settleForTake)
        {
            _settleForTake = false;
            _counts = c with { SettlesForChangedSinceCheck = c.SettlesForChangedSinceCheck + 1 };
            return false;
        }
        _counts = _lookWatch switch
        {
            RecordsWatchReading.Changed => c with { SettlesForRecordsChanged = c.SettlesForRecordsChanged + 1 },
            RecordsWatchReading.Unestablished =>
                c with { SettlesForWatchUnestablished = c.SettlesForWatchUnestablished + 1 },
            _ => _lookSignal switch
            {
                PendingRebootReason.MsiExecuteMutexHeld => c with { SettlesForMutex = c.SettlesForMutex + 1 },
                PendingRebootReason.InstallerInProgress =>
                    c with { SettlesForInProgressKey = c.SettlesForInProgressKey + 1 },
                PendingRebootReason.InstallerInProgressMarker =>
                    c with { SettlesForInProgressFile = c.SettlesForInProgressFile + 1 },
                PendingRebootReason.InstallerServiceRunning => c with { SettlesForService = c.SettlesForService + 1 },
                _ => c with { SettlesForOtherSignal = c.SettlesForOtherSignal + 1 },
            },
        };
        return _lookWatch == RecordsWatchReading.Changed;
    }

    /// <summary>Releases the watch of the standing check the run holds.</summary>
    public void Dispose() => _check.Dispose();

    /// <summary>
    /// Passes a later check's reports to the batch's own progress, with the count as it
    /// stands, on the thread that makes them.
    /// </summary>
    private sealed class CheckReports(BatchRun run) : IProgress<BatchCheckProgress>
    {
        public void Report(BatchCheckProgress value)
        {
            run._checkReported = true;
            run._progress?.Report(new OperationProgress(
                run._position, run.Files.Count - run._dropped.Count, string.Empty, value));
        }
    }
}
