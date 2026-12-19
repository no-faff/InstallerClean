using System.Diagnostics;
using System.ComponentModel;
using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Resources;

namespace InstallerClean.Services;

/// <summary>
/// Puts back into the Installer folder what earlier batches left in the app's own folder
/// there (<see cref="IInHandFolder"/>). A Move or Delete has at most one file out of its
/// place at a time, so a process that dies in that moment, or a power cut, leaves at most
/// that one file in its batch's folder, whole; and a file Windows would not let a batch
/// put back stays there the same way.
///
/// THE SCAN RUNS IT BEFORE ANYTHING ELSE (<see cref="FileSystemScanService"/>), in whichever
/// process scans, so a file put back is walked and judged by that scan like any other.
/// </summary>
public interface IInHandRecovery
{
    /// <summary>
    /// Puts back what earlier batches left under <paramref name="installerFolder"/> and
    /// answers what it did. Where there is no temporary folder it answers
    /// <see cref="InHandRecoveryResult.None"/> having read nothing else. It throws only
    /// for a cancel of <paramref name="cancellationToken"/>, and a cancel part way through
    /// throws <see cref="InHandRecoveryCancelledException"/>.
    ///
    /// A CALLER THAT GOES ON TO JUDGE FILES BY THEIR TIMES WAITS FIRST, where anything was
    /// put back (<see cref="InHandPause.AfterAPutBack"/>).
    ///
    /// <paramref name="waiting"/> is called with true once the put-back has waited about a
    /// second for another put-back's turn, and with false when it stops waiting, whether
    /// it then has the turn, gives up or is cancelled. It is called on the thread that
    /// waits, and a call that throws costs the put-back nothing.
    /// </summary>
    Task<InHandRecoveryResult> RecoverAsync(
        string installerFolder, CancellationToken cancellationToken, Action<bool>? waiting = null);
}

/// <summary>What one run of <see cref="IInHandRecovery.RecoverAsync"/> did.</summary>
/// <param name="PutBack">
/// The files back in their place, each once by its full path in the Installer folder: those
/// renamed back, and those whose place already held the same file, whose copy here is
/// deleted (<paramref name="RemovedAsCopies"/>).
/// </param>
/// <param name="LeftNameTaken">
/// Files left because another file now has their name in the Installer folder, and it is
/// not the same file, or the two could not be compared, or the copy here would not delete.
/// </param>
/// <param name="LeftRefused">
/// Files left because Windows refused the open or the rename for a reason other than the
/// file being in use or its name being taken.
/// </param>
/// <param name="LeftForALaterScan">
/// The files counted in <paramref name="LeftNameTaken"/>, <paramref name="LeftRefused"/> and
/// <paramref name="LeftInUse"/>, each by its full path where it lies, in its batch's folder
/// inside the app's own folder: files every later scan tries to put back again. The command line's put-back run replaces
/// it with the files the folder still holds once the put-back is over, a running batch's left out, and keeps the counts. The app's own empty
/// file a batch makes to try a rename (<see cref="LeftFile.IsProbe"/>), refused, is counted
/// there and not named here.
/// </param>
/// <param name="RemovedAsCopies">
/// How many of <paramref name="PutBack"/> were already in their place, the same file
/// byte for byte, so that the copy here was deleted and nothing renamed.
/// </param>
/// <param name="LeftInUse">
/// Files left because something has them open, where no running batch holds their batch's
/// folder (<see cref="ILeftInHand.BatchFolderHeld"/>). A file in use in the folder of a batch
/// that is running is that batch's, for a moment, and is in no count; it is named in the
/// crash log.
/// </param>
/// <param name="SecondNamesRemoved">
/// How many names in a batch's folder were second names of a file standing in its place in
/// the Installer folder, and were removed. A batch cut short by a power cut leaves one: the
/// file never left its place, so none is in <paramref name="PutBack"/>, said on screen or
/// written to the Application log.
/// </param>
public sealed record InHandRecoveryResult(
    IReadOnlyList<string> PutBack,
    int LeftNameTaken = 0,
    int LeftRefused = 0,
    IReadOnlyList<string>? LeftForALaterScan = null,
    int RemovedAsCopies = 0,
    int LeftInUse = 0,
    int SecondNamesRemoved = 0)
{
    /// <summary>Nothing was put back and nothing was left.</summary>
    public static InHandRecoveryResult None { get; } = new(Array.Empty<string>());

    /// <summary>
    /// Whether the put-back could not finish, so that files may lie in the app's folder that
    /// it did not reach: it failed part way, or the app's folder or a batch's folder there
    /// would not open or list. What it put back is in the result.
    /// </summary>
    public bool StoppedPartWay { get; init; }

    /// <summary>
    /// Whether the put-back did nothing because another put-back still held the turn
    /// (<see cref="IPutBackTurn"/>) when its wait ran out: it read no folder, so it says
    /// nothing of what is there, and the put-back holding the turn, or the next, deals with
    /// the files.
    /// </summary>
    public bool NoTurn { get; init; }

    /// <summary>
    /// What a put-back that looked at only part of the app's folder did not reach, each the
    /// full path of a file or of a folder whose files it did not see: it was cancelled or
    /// failed part way, or a folder would not open or list. A file an earlier put-back named
    /// as left, and that is none of these and in none of these folders, was reached: it is in
    /// <see cref="LeftForALaterScan"/> or it is no longer left. Null for a put-back that
    /// reached everything, and for one cancelled before it listed the folder, which says
    /// nothing else either. A put-back that did not have its turn (<see cref="NoTurn"/>)
    /// reached nothing and leaves it null. Nothing is done to a file because of what is here.
    /// </summary>
    public IReadOnlyList<string>? Unreached { get; init; }

    /// <summary>
    /// Whether this put-back did not reach the file at <paramref name="file"/>, a full path:
    /// <see cref="Unreached"/> holds that path or a folder holding it.
    /// </summary>
    internal bool DidNotReach(string file) => Unreached?.Any(path =>
        file.Equals(path, StringComparison.OrdinalIgnoreCase)
        || file.StartsWith(path + "\\", StringComparison.OrdinalIgnoreCase)) == true;

    /// <summary>Never null: an absent list reads as no file left for a later scan.</summary>
    public IReadOnlyList<string> LeftForALaterScan { get; init; } = LeftForALaterScan ?? Array.Empty<string>();

    /// <summary>
    /// Whether the scan put back or left any file, could not finish, or its wait for its turn
    /// ran out. A put-back cancelled part way is told to its host where this is true or it had
    /// listed the folder (<see cref="Unreached"/>); one that ran to its end is told whatever it
    /// came to (<see cref="Models.ScanProgressUpdate.PutBack"/>).
    /// </summary>
    public bool SaysAnything => PutBack.Count > 0 || LeftForALaterScan.Count > 0 || NoTurn || StoppedPartWay;
}

/// <summary>The run a put-back is part of.</summary>
public enum InHandRecoveryRun
{
    /// <summary>A scan, in the window or the command line, which puts back before it lists anything.</summary>
    Scan,

    /// <summary>The command line's put-back alone (<see cref="Helpers.CliContract.PutBackSwitch"/>).</summary>
    PutBack,
}

/// <summary>
/// A cancel of <see cref="IInHandRecovery.RecoverAsync"/> part way, carrying what was put
/// back and left before it in <see cref="SoFar"/>.
/// </summary>
public sealed class InHandRecoveryCancelledException(InHandRecoveryResult soFar)
    : OperationCanceledException("The put-back was cancelled.")
{
    /// <summary>What the put-back did before the cancel.</summary>
    public InHandRecoveryResult SoFar { get; } = soFar;
}

/// <summary>
/// The app's <see cref="IInHandRecovery"/>.
/// </summary>
/// <remarks>
/// Each file left is held so that nothing else can open it (<see cref="ILeftInHand.Hold"/>)
/// and renamed back through its hold, replacing nothing.
///
/// A FILE IN USE IS LOOKED AT AGAIN ONCE EVERY OTHER FILE IS DEALT WITH, and once
/// <see cref="BatchRun.PauseBeforeTheSecondTry"/> has passed since the last file was found in
/// use, as a batch's second try waits. Where a running batch holds its batch's folder
/// (<see cref="ILeftInHand.BatchFolderHeld"/>), the file is that batch's, out of its place
/// for a moment, and is not counted, put back or listed, and is named in the crash log.
/// Otherwise it is held again: a file now free is put back as any other, and one still in
/// use is left, named and written down like a file whose put-back Windows refused, because
/// something other than a batch has a file Windows Installer may need open out of its place.
///
/// EVERY PUT-BACK TAKES ONE TURN FOR THE WHOLE OF ITS RUN (<see cref="IPutBackTurn"/>), the
/// window's, the command line's and their scans' alike, so no put-back finds a file in use
/// because another put-back has it in hand. A put-back whose wait for its turn runs out puts
/// nothing back, leaves every file to the put-back holding it or the next, and says so
/// (<see cref="InHandRecoveryResult.NoTurn"/>). One whose turn will not open, be made or be
/// waited on goes on without it.
///
/// WHERE ANOTHER FILE HAS ITS NAME IN THE INSTALLER FOLDER, the two are compared byte for
/// byte (<see cref="IHeldFile.RemoveIfItsPlaceHoldsTheSameFile"/>). The same file there is
/// one somebody copied back by hand, and the copy here is deleted. A different file there,
/// or one that will not read, keeps the copy here, and every later scan tries again. No
/// file in the Installer folder is ever replaced.
/// </remarks>
internal sealed class InHandRecovery : IInHandRecovery
{
    private readonly IInHandFolder _hand;
    private readonly IPutBackTasks? _tasks;
    private readonly InHandRecoveryRun _run;
    private readonly IPutBackTurn _turn;
    private readonly Func<string, bool> _isGone;

    /// <param name="hand">The app's own folder inside the Installer folder.</param>
    /// <param name="tasks">
    /// The put-back tasks an older copy of InstallerClean registered, each of which is
    /// removed once its batch's folder is gone. Null where none are looked for.
    /// </param>
    /// <param name="run">The run the put-back is part of, which its Application-log entries name.</param>
    /// <param name="turn">The turn every put-back takes; <see cref="PutBackTurn"/>'s where null.</param>
    /// <param name="isGone">
    /// Whether a folder is not there, which no put-back waits for its turn to learn;
    /// <see cref="PutBackTasks.FolderIsGone"/> where null.
    /// </param>
    public InHandRecovery(
        IInHandFolder hand, IPutBackTasks? tasks = null, InHandRecoveryRun run = InHandRecoveryRun.Scan,
        IPutBackTurn? turn = null, Func<string, bool>? isGone = null)
    {
        _hand = hand;
        _tasks = tasks;
        _run = run;
        _turn = turn ?? new PutBackTurn();
        _isGone = isGone ?? PutBackTasks.FolderIsGone;
    }

    // Off the caller's thread: the window scans from its dispatcher, and this opens
    // folders and reads files.
    public Task<InHandRecoveryResult> RecoverAsync(
        string installerFolder, CancellationToken cancellationToken, Action<bool>? waiting = null) =>
        Task.Run(() =>
        {
            var result = Recover(installerFolder, cancellationToken, waiting);
            // After the put-back, which removes each batch's folder it empties: a task whose
            // batch's folder is then gone has nothing left to put back. A failure here never
            // costs the caller what was put back.
            try
            {
                _tasks?.RemoveStale(installerFolder);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
            {
                CrashLog.TryWrite(ex);
            }
            return result;
        }, cancellationToken);

    private InHandRecoveryResult Recover(
        string installerFolder, CancellationToken cancellationToken, Action<bool>? waiting = null)
    {
        var putBack = new List<string>();
        var forALaterScan = new List<string>();
        var inUse = new List<LeftFile>();
        long lastInUseAt = 0;
        int nameTaken = 0, refused = 0, removedAsCopies = 0, leftInUse = 0, secondNamesRemoved = 0;
        var stoppedPartWay = false;
        // What the run has listed and not yet dealt with, once there is a listing, and the
        // folders it could not see into (InHandRecoveryResult.Unreached).
        List<LeftFile>? toDeal = null;
        IReadOnlyList<string> unseen = Array.Empty<string>();
        IReadOnlyList<string>? unreached = null;
        var inHandFolder = PathText.Combine(installerFolder, InHandFolders.FolderName);
        InHandRecoveryResult Result() =>
            new(putBack, nameTaken, refused, forALaterScan, removedAsCopies, leftInUse, secondNamesRemoved)
            {
                StoppedPartWay = stoppedPartWay,
                Unreached = unreached,
            };
        List<string> NotDealtWith() => toDeal!.Select(LyingAt).Concat(unseen).ToList();

        // Taken on this thread and let go on it, once the folders are closed.
        IDisposable? turn = null;
        try
        {
            // The turn is taken before the folder is read, so the reading is of the folder as
            // the put-back before this one left it, and only where there is a folder to read.
            // Where the wait runs out with the turn still held, the put-back holding it, or the
            // next, puts these files back.
            //
            // Where the turn will not open, be made or be waited on, nothing shows another
            // put-back is running, and this one goes on without it. A put-back holds each file
            // so that nothing else can open it before it moves it, and never replaces a file, so
            // a file another put-back has in hand is found in use here and left where it lies.
            if (_isGone(PathText.Combine(installerFolder, InHandFolders.FolderName))) return InHandRecoveryResult.None;
            turn = _turn.Take(cancellationToken, out var heldElsewhere, waiting);
            if (turn is null)
            {
                if (heldElsewhere)
                {
                    CrashLog.TryWriteLine(
                        $"The put-back of what earlier batches left in '{InHandFolders.FolderName}' did not run: another put-back still held its turn when the wait for it ran out.");
                    return InHandRecoveryResult.None with { NoTurn = true };
                }
                CrashLog.TryWriteLine(
                    $"The put-back of what earlier batches left in '{InHandFolders.FolderName}' goes on without its turn, which could not be opened, made or waited on.");
            }

            // Disposed of after each hold is closed: disposing of it removes the folders
            // that are then empty.
            using var left = _hand.OpenLeft(installerFolder, out var unopened);
            if (left is null)
            {
                if (!unopened) return InHandRecoveryResult.None;
                CrashLog.TryWriteLine(
                    $"The put-back did not run: the Installer folder, or the folder '{InHandFolders.FolderName}' inside it, would not open or list.");
                stoppedPartWay = true;
                unreached = [inHandFolder];
                return Result();
            }

            toDeal = left.Batches.SelectMany(batch => batch.Files).Where(file => !file.IsProbe).ToList();
            unseen = left.UnlistedBatches.Select(batch => PathText.Combine(inHandFolder, batch)).ToList();

            foreach (var batch in left.Batches)
            {
                foreach (var file in batch.Files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Deal(file, left.Hold(file), firstLook: true);
                }
            }

            // The files in use, once every other file is dealt with: a batch's folder is asked
            // about once, and each file not a running batch's is held again once the pause has
            // passed since the last file was found in use.
            var running = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in inUse)
                if (!running.ContainsKey(file.Batch)) running[file.Batch] = left.BatchFolderHeld(file.Batch);
            inUse.RemoveAll(file =>
            {
                if (!running[file.Batch]) return false;
                toDeal.Remove(file);
                // Named in the crash log: the file is in no count and on no list, so this
                // line is the only trace of it. The app's own empty file is never named.
                if (!file.IsProbe)
                    CrashLog.TryWrite(new IOException(
                        $"A file in '{file.Folder}' inside the Installer folder, '{file.Name}', is in use and its folder is held open, which reads as a batch still running, so it is left where it is."));
                return true;
            });
            if (inUse.Count > 0)
            {
                var wait = BatchRun.PauseBeforeTheSecondTry - Durations.Since(lastInUseAt);
                if (wait > TimeSpan.Zero) cancellationToken.WaitHandle.WaitOne(wait);
            }
            foreach (var file in inUse)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Deal(file, left.Hold(file), firstLook: false);
            }

            // A batch's folder that would not list may hold files this run cannot reach. Set
            // once every listed file is dealt with, so a cancel before then does not report a
            // run that has named no file as one that could not finish. The folder is in what
            // that run did not reach either way (InHandRecoveryResult.Unreached).
            if (!left.EveryBatchListed)
            {
                stoppedPartWay = true;
                unreached = unseen;
                CrashLog.TryWriteLine(
                    $"The put-back could not finish: a folder inside '{InHandFolders.FolderName}' in the Installer folder would not open or list.");
            }

            void Deal(LeftFile file, FileHold hold, bool firstLook)
            {
                switch (hold.Outcome)
                {
                    case HoldOutcome.Held when file.IsProbe:
                        // The app's own empty file, which was never in the Installer
                        // folder: closing the hold removes it.
                        using (hold.File)
                        {
                            if (!hold.File!.Delete(out var probeError))
                            {
                                refused++;
                                CrashLog.TryWrite(new IOException(
                                    $"The empty file a Move or Delete made in '{file.Folder}' inside the Installer folder, '{file.Name}', is left where it is: Windows refused to delete it.",
                                    new Win32Exception(probeError)));
                            }
                        }
                        break;
                    case HoldOutcome.Held:
                        using (hold.File) PutBackOne(file, hold.File!, cancellationToken);
                        break;
                    case HoldOutcome.InUse when firstLook:
                        lastInUseAt = Stopwatch.GetTimestamp();
                        inUse.Add(file);
                        return;
                    case HoldOutcome.InUse when !file.IsProbe && left.IsASecondName(file):
                        // A second name of a file that is in its place, which something has
                        // open: what a power cut leaves, met while the file is in use. Nothing
                        // is out of its place, so it is in no count and on no list, and a
                        // later scan removes it.
                        CrashLog.TryWriteLine(
                            $"A name in '{file.Folder}' inside the Installer folder, '{file.Name}', is a second name of the file of that name in the Installer folder, which is in its place and in use. It is left for a later scan to remove.");
                        break;
                    case HoldOutcome.InUse:
                        // The app's own empty file was never in the Installer folder, so
                        // it is not one a person is told could not go back there.
                        leftInUse++;
                        if (!file.IsProbe) forALaterScan.Add(LyingAt(file));
                        CrashLog.TryWrite(new IOException(
                            $"A file an earlier Move or Delete left in '{file.Folder}' inside the Installer folder, '{file.Name}', is left where it is: something other than a running batch has it open.",
                            new Win32Exception(hold.WindowsError)));
                        break;
                    case HoldOutcome.Gone:
                        break;
                    default:
                        refused++;
                        // The app's own empty file was never in the Installer folder,
                        // so it is not one a person is told could not go back there.
                        if (!file.IsProbe) forALaterScan.Add(LyingAt(file));
                        CrashLog.TryWrite(new IOException(
                            $"A file an earlier Move or Delete left in '{file.Folder}' inside the Installer folder, '{file.Name}', is left where it is: "
                            + (hold.Outcome == HoldOutcome.NotAPlainFile
                                ? "it is a link or a folder, which the app does not act on."
                                : "Windows refused to open it."),
                            new Win32Exception(hold.WindowsError)));
                        break;
                }
                // Every outcome but the first look at a file in use, which returns above.
                toDeal!.Remove(file);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Raised with no token of its own, so the task carries this exception, and with
            // it what was put back before the cancel, rather than a cancel with nothing in it.
            if (toDeal is not null) unreached = NotDealtWith();
            throw new InHandRecoveryCancelledException(Result());
        }
        // A cancel somebody asked for has been taken above. One nobody asked for, such as
        // Windows aborting a read (error 995), is a stop part way like any other.
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            // What was put back stays put back and is reported; whatever was not reached
            // lies where it lay, for the next scan.
            stoppedPartWay = true;
            unreached = toDeal is null ? [inHandFolder] : NotDealtWith();
            CrashLog.TryWrite(ex);
        }
        finally
        {
            // Written here, by whichever process scanned, so that a scan cancelled or
            // stopped after this point has still said what it did.
            Notice(CliEventClass.ScanPutBackNotice, putBack);
            Notice(CliEventClass.ScanLeftInHandNotice, forALaterScan);
            turn?.Dispose();
        }

        return Result();

        // Where the file lies: its batch's folder, or that folder's folder of second names, inside the app's own folder in the Installer folder.
        string LyingAt(LeftFile file) => PathText.Combine(
            PathText.Combine(installerFolder, file.Folder), file.Name);

        void PutBackOne(LeftFile file, IHeldFile hold, CancellationToken cancellationToken)
        {
            if (hold.PutBack(out var code))
            {
                putBack.Add(hold.RecordedPath);
                return;
            }

            var at = $"A file an earlier Move or Delete left in '{file.Folder}' inside the Installer folder";
            if (code != Kernel32.ERROR_ALREADY_EXISTS)
            {
                refused++;
                forALaterScan.Add(LyingAt(file));
                CrashLog.TryWrite(new IOException(
                    $"{at}, '{file.Name}', was not put back: Windows refused the rename. It is left where it is.",
                    new Win32Exception(code)));
                return;
            }

            var compared = hold.RemoveIfItsPlaceHoldsTheSameFile(cancellationToken, out var error);
            switch (compared)
            {
                case CopyInPlace.SecondName:
                    secondNamesRemoved++;
                    CrashLog.TryWriteLine(
                        $"{at}, '{file.Name}', was a second name of the file of that name in the Installer folder, and is removed. That file is in its place.");
                    return;
                case CopyInPlace.SecondNameStayed:
                    // The file is in its place, so it is in no count of files left and on no
                    // list; every later scan tries the removal again.
                    CrashLog.TryWrite(new IOException(
                        $"{at}, '{file.Name}', is a second name of the file of that name in the Installer folder, which is in its place, and is left where it is: Windows refused to remove it.",
                        new Win32Exception(error)));
                    return;
            }

            if (compared == CopyInPlace.Removed)
            {
                // Two batches can each have left a copy of the one file in its place: both
                // copies go, and the file is put back once.
                if (!putBack.Contains(hold.RecordedPath, StringComparer.OrdinalIgnoreCase))
                {
                    putBack.Add(hold.RecordedPath);
                    removedAsCopies++;
                }
                CrashLog.TryWrite(new IOException(
                    $"{at}, '{file.Name}', is deleted: the file of that name in the Installer folder is the same file, byte for byte."));
                return;
            }

            nameTaken++;
            forALaterScan.Add(LyingAt(file));
            CrashLog.TryWrite(compared switch
            {
                CopyInPlace.Different => new IOException(
                    $"{at} was not put back: another file now has its name, '{file.Name}', in the Installer folder. It is left where it is."),
                CopyInPlace.DeleteRefused => new IOException(
                    $"{at}, '{file.Name}', is the same file as the one of that name in the Installer folder, and is left where it is: Windows refused to delete it.",
                    new Win32Exception(error)),
                _ => new IOException(
                    $"{at} was not put back: another file now has its name, '{file.Name}', in the Installer folder, and the two could not be compared. It is left where it is.",
                    new Win32Exception(error)),
            });
        }
    }

    /// <summary>
    /// Writes the Application log's entry of <paramref name="kind"/> naming the files in
    /// <paramref name="files"/>, in English, where there is one.
    /// </summary>
    private void Notice(CliEventClass kind, IReadOnlyCollection<string> files)
    {
        if (files.Count == 0) return;
        var names = PutBackReport.Names(files);
        EventLogWriter.Write(kind, () => MachineCulture.English(() => string.Format(FormatFor(kind), names)));
    }

    /// <summary>The English resource for <paramref name="kind"/>'s entry in this run, read inside the English scope.</summary>
    private string FormatFor(CliEventClass kind) => (kind == CliEventClass.ScanPutBackNotice, _run) switch
    {
        (true, InHandRecoveryRun.PutBack) => Strings.Cli_EventLogPutBackPutBack,
        (false, InHandRecoveryRun.PutBack) => Strings.Cli_EventLogPutBackLeftInHand,
        (true, _) => Strings.Cli_EventLogScanPutBack,
        _ => Strings.Cli_EventLogScanLeftInHand,
    };
}

/// <summary>
/// The turn every put-back takes for the whole of its run, so that two never run at once in
/// any two processes (<see cref="InHandRecovery"/>).
/// </summary>
internal interface IPutBackTurn
{
    /// <summary>
    /// Takes the turn, waiting for a put-back that has it, and answers what lets it go, or
    /// null where it could not be had: <paramref name="heldElsewhere"/> is then true where
    /// the wait ran out with the turn still held, or where a wait failed after an earlier one
    /// had run out that way, and false where the turn could not be opened, made or waited on
    /// at all. Let go on the thread that took it. Throws
    /// <see cref="OperationCanceledException"/> where <paramref name="cancellationToken"/> is
    /// cancelled first.
    ///
    /// <paramref name="waiting"/> is called with true once the wait has gone on for a moment
    /// with the turn still held, and with false when the wait ends however it ends; it is not
    /// called for a turn had at once or soon. A call that throws is written to the crash log
    /// and costs the turn nothing.
    /// </summary>
    IDisposable? Take(CancellationToken cancellationToken, out bool heldElsewhere, Action<bool>? waiting = null);
}

/// <summary>
/// The app's <see cref="IPutBackTurn"/>: the mutex <paramref name="name"/> names, waited for
/// up to <paramref name="wait"/> or until the wait is cancelled. A mutex whose last owner
/// ended without letting it go is taken. A caller that asks to be told is told once the wait
/// has gone on for <paramref name="showWaitingAfter"/>.
/// </summary>
internal sealed class PutBackTurn(
    string name = PutBackTurn.Name, TimeSpan? wait = null, TimeSpan? showWaitingAfter = null) : IPutBackTurn
{
    /// <summary>
    /// The mutex's name. Every copy, older and newer, that keeps a turn takes this one name,
    /// so changing it lets two put-backs run at once.
    /// </summary>
    internal const string Name = @"Global\InstallerClean_PutBack";

    /// <summary>
    /// How long a put-back waits for one that has the turn: long enough for another put-back's
    /// whole run, its byte-for-byte comparisons of large files among it.
    /// </summary>
    internal static readonly TimeSpan Wait = Durations.FromSeconds(60);

    /// <summary>
    /// How long a wait goes on before the caller is told of it, the time a wait on a source
    /// folder takes to be shown (<see cref="DeclaredProductCheck"/>): a turn that comes
    /// within it is had without a line on screen.
    /// </summary>
    internal static readonly TimeSpan ShowWaitingAfter = Durations.FromSeconds(1);

    private readonly TimeSpan _wait = wait ?? Wait;
    private readonly TimeSpan _showWaitingAfter = showWaitingAfter ?? ShowWaitingAfter;

    /// <summary><see cref="Take(CancellationToken, out bool, Action{bool})"/>, for a caller that does not ask why.</summary>
    public IDisposable? Take(CancellationToken cancellationToken) => Take(cancellationToken, out _);

    public IDisposable? Take(CancellationToken cancellationToken, out bool heldElsewhere, Action<bool>? waiting = null)
    {
        heldElsewhere = false;
        // Set once a wait has run out with the mutex still held: from then on another
        // put-back is known to hold the turn, so a later wait that fails answers that it is
        // held elsewhere, and the caller does not go on beside it.
        var seenHeld = false;
        Mutex? mutex = null;
        try
        {
            mutex = SharedMutex.Open(name);
            SafeHandle[] handles = [mutex.SafeWaitHandle, cancellationToken.WaitHandle.SafeWaitHandle];
            var first = waiting is null || _wait <= _showWaitingAfter ? _wait : _showWaitingAfter;
            var (index, result) = HandleWait.Any(handles, first);
            if (result == HandleWaitResult.TimedOut && first < _wait)
            {
                seenHeld = true;
                Tell(waiting, true);
                try
                {
                    (index, result) = HandleWait.Any(handles, _wait - first);
                }
                finally
                {
                    Tell(waiting, false);
                }
            }

            if (index == 0 && result is HandleWaitResult.Signalled or HandleWaitResult.Abandoned)
                return new Held(mutex);
            heldElsewhere = result == HandleWaitResult.TimedOut;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
            heldElsewhere = seenHeld;
        }
        mutex?.Dispose();
        cancellationToken.ThrowIfCancellationRequested();
        return null;
    }

    /// <summary>Calls <paramref name="waiting"/> with <paramref name="isWaiting"/>; a call that throws is written to the crash log.</summary>
    private static void Tell(Action<bool>? waiting, bool isWaiting)
    {
        try
        {
            waiting?.Invoke(isWaiting);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
        }
    }

    private sealed class Held(Mutex mutex) : IDisposable
    {
        public void Dispose()
        {
            mutex.ReleaseMutex();
            mutex.Dispose();
        }
    }
}
