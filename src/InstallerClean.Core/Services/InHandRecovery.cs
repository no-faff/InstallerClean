using System.ComponentModel;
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
    /// </summary>
    Task<InHandRecoveryResult> RecoverAsync(string installerFolder, CancellationToken cancellationToken);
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
/// The names of the files counted in <paramref name="LeftNameTaken"/> and
/// <paramref name="LeftRefused"/>, each without its folder: files every later scan tries
/// to put back again. The command line's put-back run replaces it with every file the folder
/// still holds once the put-back is over, and keeps the two counts. The app's own empty
/// file a batch makes to try a rename (<see cref="LeftFile.IsProbe"/>), refused, is counted
/// there and not named here.
/// </param>
/// <param name="RemovedAsCopies">
/// How many of <paramref name="PutBack"/> were already in their place, the same file
/// byte for byte, so that the copy here was deleted and nothing renamed.
/// </param>
public sealed record InHandRecoveryResult(
    IReadOnlyList<string> PutBack,
    int LeftNameTaken = 0,
    int LeftRefused = 0,
    IReadOnlyList<string>? LeftForALaterScan = null,
    int RemovedAsCopies = 0)
{
    /// <summary>Nothing was put back and nothing was left.</summary>
    public static InHandRecoveryResult None { get; } = new(Array.Empty<string>());

    /// <summary>
    /// Whether the put-back stopped part way on a failure of its own, so that files may lie
    /// in the app's folder that it did not reach. What it put back before that is in the
    /// result.
    /// </summary>
    public bool StoppedPartWay { get; init; }

    /// <summary>Never null: an absent list reads as no file left for a later scan.</summary>
    public IReadOnlyList<string> LeftForALaterScan { get; init; } = LeftForALaterScan ?? Array.Empty<string>();

    /// <summary>Whether the scan put back or left any file, which its host is then told (<see cref="Models.ScanProgressUpdate.PutBack"/>).</summary>
    public bool SaysAnything => PutBack.Count > 0 || LeftForALaterScan.Count > 0;
}

/// <summary>The run a put-back is part of.</summary>
public enum InHandRecoveryRun
{
    /// <summary>A scan, in the window or the command line, which puts back before it lists anything.</summary>
    Scan,

    /// <summary>The command line's put-back alone (<see cref="Helpers.CliContract.PutBackSwitch"/>), which a put-back task runs.</summary>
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
/// and renamed back through its hold, replacing nothing. A file that is in use is one a
/// batch running in another process has out of its place at this moment, or one something
/// is reading, and is not counted or touched.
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

    /// <param name="hand">The app's own folder inside the Installer folder.</param>
    /// <param name="tasks">
    /// The put-back tasks, each of whose batch's folder is gone once the files are back is
    /// removed. Null where none are kept.
    /// </param>
    /// <param name="run">The run the put-back is part of, which its Application-log entries name.</param>
    public InHandRecovery(IInHandFolder hand, IPutBackTasks? tasks = null, InHandRecoveryRun run = InHandRecoveryRun.Scan)
    {
        _hand = hand;
        _tasks = tasks;
        _run = run;
    }

    // Off the caller's thread: the window scans from its dispatcher, and this opens
    // folders and reads files.
    public Task<InHandRecoveryResult> RecoverAsync(string installerFolder, CancellationToken cancellationToken) =>
        Task.Run(() =>
        {
            var result = Recover(installerFolder, cancellationToken);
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

    private InHandRecoveryResult Recover(string installerFolder, CancellationToken cancellationToken)
    {
        var putBack = new List<string>();
        var forALaterScan = new List<string>();
        int nameTaken = 0, refused = 0, removedAsCopies = 0;
        var stoppedPartWay = false;
        InHandRecoveryResult Result() =>
            new(putBack, nameTaken, refused, forALaterScan, removedAsCopies) { StoppedPartWay = stoppedPartWay };

        try
        {
            // Disposed of after each hold is closed: disposing of it removes the folders
            // that are then empty.
            using var left = _hand.OpenLeft(installerFolder);
            if (left is null) return InHandRecoveryResult.None;

            foreach (var batch in left.Batches)
            {
                foreach (var file in batch.Files)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var hold = left.Hold(file);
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
                                        $"The empty file a Move or Delete made in '{InHandFolders.FolderName}\\{file.Batch}' inside the Installer folder, '{file.Name}', is left where it is: Windows refused to delete it.",
                                        new Win32Exception(probeError)));
                                }
                            }
                            break;
                        case HoldOutcome.Held:
                            using (hold.File) PutBackOne(file, hold.File!, cancellationToken);
                            break;
                        case HoldOutcome.InUse:
                        case HoldOutcome.Gone:
                            break;
                        default:
                            refused++;
                            // The app's own empty file was never in the Installer folder,
                            // so it is not one a person is told could not go back there.
                            if (!file.IsProbe) forALaterScan.Add(file.Name);
                            CrashLog.TryWrite(new IOException(
                                $"A file an earlier Move or Delete left in '{InHandFolders.FolderName}\\{file.Batch}' inside the Installer folder, '{file.Name}', is left where it is: "
                                + (hold.Outcome == HoldOutcome.NotAPlainFile
                                    ? "it is a link or a folder, which the app does not act on."
                                    : "Windows refused to open it."),
                                new Win32Exception(hold.WindowsError)));
                            break;
                    }
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Raised with no token of its own, so the task carries this exception, and with
            // it what was put back before the cancel, rather than a cancel with nothing in it.
            throw new InHandRecoveryCancelledException(Result());
        }
        catch (Exception ex) when (ex is not OperationCanceledException and not OutOfMemoryException and not StackOverflowException)
        {
            // What was put back stays put back and is reported; whatever was not reached
            // lies where it lay, for the next scan.
            stoppedPartWay = true;
            CrashLog.TryWrite(ex);
        }
        finally
        {
            // Written here, by whichever process scanned, so that a scan cancelled or
            // stopped after this point has still said what it did.
            Notice(CliEventClass.ScanPutBackNotice, putBack);
            Notice(CliEventClass.ScanLeftInHandNotice, forALaterScan);
        }

        return Result();

        void PutBackOne(LeftFile file, IHeldFile hold, CancellationToken cancellationToken)
        {
            if (hold.PutBack(out var code))
            {
                putBack.Add(hold.RecordedPath);
                return;
            }

            var at = $"A file an earlier Move or Delete left in '{InHandFolders.FolderName}\\{file.Batch}' inside the Installer folder";
            if (code != Kernel32.ERROR_ALREADY_EXISTS)
            {
                refused++;
                forALaterScan.Add(file.Name);
                CrashLog.TryWrite(new IOException(
                    $"{at}, '{file.Name}', was not put back: Windows refused the rename. It is left where it is.",
                    new Win32Exception(code)));
                return;
            }

            var compared = hold.RemoveIfItsPlaceHoldsTheSameFile(cancellationToken, out var error);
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
            forALaterScan.Add(file.Name);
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
