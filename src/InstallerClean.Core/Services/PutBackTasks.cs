using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>
/// The scheduled tasks that put back at start-up or sign-in what a Move or Delete left in
/// the app's own folder inside the Installer folder (<see cref="IInHandFolder"/>), one task
/// for each batch's folder, each running the command line's <c>/putback</c>
/// (<see cref="CliContract.PutBackSwitch"/>) as SYSTEM.
///
/// ONLY THE INSTALLER FOLDER ITSELF HAS TASKS. Each task runs the put-back against the
/// Installer folder, so a batch or a recovery given any other folder makes and removes none.
/// </summary>
public interface IPutBackTasks
{
    /// <summary>
    /// Removes each put-back task whose batch's folder inside
    /// <paramref name="installerFolder"/> is not there, and the tasks' own folder in Task
    /// Scheduler where that leaves it empty. A task whose batch's folder is there stays:
    /// that batch is running in another process, or a file in it is still to go back. It
    /// never throws: a failure is written to the crash log.
    /// </summary>
    void RemoveStale(string installerFolder);
}

/// <summary>The names the put-back tasks are registered under.</summary>
internal static class PutBackTaskNames
{
    /// <summary>The folder in Task Scheduler's library that holds every put-back task, under the root.</summary>
    internal const string Folder = "InstallerClean";

    private const string Prefix = "Put back ";

    /// <summary>The task's name for the batch whose folder is <paramref name="batch"/>, 32 hex digits.</summary>
    internal static string For(string batch) => Prefix + batch;

    /// <summary>
    /// The batch's folder name <paramref name="taskName"/> names, where it is a put-back
    /// task's name: <c>Put back </c> and 32 hex digits. Any other task in the folder is not
    /// one of these, and is never removed.
    /// </summary>
    internal static bool TryReadBatch(string taskName, out string batch)
    {
        batch = string.Empty;
        if (taskName.Length != Prefix.Length + 32
            || !taskName.StartsWith(Prefix, StringComparison.Ordinal))
            return false;

        for (var i = Prefix.Length; i < taskName.Length; i++)
        {
            var c = taskName[i];
            if (c is not ((>= '0' and <= '9') or (>= 'a' and <= 'f') or (>= 'A' and <= 'F'))) return false;
        }
        batch = taskName.Substring(Prefix.Length);
        return true;
    }
}

/// <summary>
/// The app's own folder in Task Scheduler's library (<see cref="PutBackTaskNames.Folder"/>),
/// as <see cref="PutBackTasks"/> reads and changes it. Each member throws what Task
/// Scheduler raised.
/// </summary>
internal interface IPutBackTaskFolder
{
    /// <summary>The names of the tasks in the folder, hidden ones included, or null where the folder is not there.</summary>
    IReadOnlyList<string>? TaskNames();

    /// <summary>Deletes the task named <paramref name="name"/> from the folder. A task that is not there is not an error.</summary>
    void DeleteTask(string name);

    /// <summary>
    /// Deletes the folder where it holds no task. A folder that is not there, or that holds
    /// a task, is not an error, and the folder then stays.
    /// </summary>
    void DeleteFolderIfEmpty();
}

/// <summary>The app's <see cref="IPutBackTasks"/>.</summary>
internal sealed class PutBackTasks : IPutBackTasks
{
    private readonly IPutBackTaskFolder _folder;
    private readonly string _installerFolder;
    private readonly Func<string, bool> _isGone;

    public PutBackTasks() : this(new TaskSchedulerFolder(), InstallerCacheHelpers.InstallerFolder, FolderIsGone)
    {
    }

    /// <param name="folder">The app's folder in Task Scheduler.</param>
    /// <param name="installerFolder">The Installer folder, against which every task runs.</param>
    /// <param name="isGone">Whether the batch's folder at a full path is not there.</param>
    internal PutBackTasks(IPutBackTaskFolder folder, string installerFolder, Func<string, bool> isGone)
    {
        _folder = folder;
        _installerFolder = installerFolder;
        _isGone = isGone;
    }

    public void RemoveStale(string installerFolder)
    {
        if (!IsTheInstallerFolder(installerFolder)) return;

        try
        {
            var names = _folder.TaskNames();
            if (names is null) return;

            var staying = 0;
            foreach (var name in names)
            {
                if (!PutBackTaskNames.TryReadBatch(name, out var batch) || !_isGone(BatchFolder(batch)))
                {
                    staying++;
                    continue;
                }

                try
                {
                    _folder.DeleteTask(name);
                }
                catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
                {
                    staying++;
                    CrashLog.TryWrite(new IOException(
                        $"The scheduled task '\\{PutBackTaskNames.Folder}\\{name}' is left in Task Scheduler: its batch's folder is gone, and Task Scheduler refused to delete it.",
                        ex));
                }
            }

            if (staying == 0) _folder.DeleteFolderIfEmpty();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled tasks in '\\{PutBackTaskNames.Folder}' in Task Scheduler were not read, so any whose batch's folder is gone is left there.",
                ex));
        }
    }

    /// <summary>Whether <paramref name="installerFolder"/> is the Installer folder the tasks run against.</summary>
    private bool IsTheInstallerFolder(string installerFolder) =>
        string.Equals(
            PathText.TrimEndingDirectorySeparator(installerFolder),
            PathText.TrimEndingDirectorySeparator(_installerFolder),
            StringComparison.OrdinalIgnoreCase);

    private string BatchFolder(string batch) =>
        PathText.Combine(_installerFolder, InHandFolders.FolderName, batch);

    /// <summary>
    /// Whether the folder at <paramref name="path"/> is not there, as Windows answers it.
    /// Anything else Windows answers, a refusal to read it among them, leaves the folder
    /// counted as there, so its task stays.
    /// </summary>
    internal static bool FolderIsGone(string path)
    {
        if (Kernel32.GetFileAttributesEx(path, Kernel32.GetFileExInfoStandard, out _)) return false;
        var error = Marshal.GetLastWin32Error();
        return error is Kernel32.ERROR_FILE_NOT_FOUND or Kernel32.ERROR_PATH_NOT_FOUND;
    }
}
