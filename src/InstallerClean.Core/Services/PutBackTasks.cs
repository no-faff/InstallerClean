using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>
/// The scheduled tasks an older copy of InstallerClean registered, one for each batch's
/// folder inside the app's own folder in the Installer folder (<see cref="IInHandFolder"/>),
/// named <c>Put back</c> and the batch's 32 hex digits, and the removal of them. This copy
/// registers none: it removes the ones an older copy left, so nothing is left running a
/// put-back whose folder is gone.
///
/// ONLY THE INSTALLER FOLDER ITSELF HAS TASKS. Each task was registered against the
/// Installer folder, so a removal given any other folder removes none.
/// </summary>
public interface IPutBackTasks
{
    /// <summary>
    /// Removes each put-back task whose batch's folder inside
    /// <paramref name="installerFolder"/> is not there. A task whose batch's folder is there
    /// stays: that batch may be running in an older copy, or a file in it is still to go
    /// back. Then deletes the tasks' own folder in Task Scheduler where it holds no task,
    /// and only while this process holds InstallerClean's lock
    /// (<see cref="PutBackTaskNames.Folder"/>): where another process holds it, the folder
    /// stays. It never throws: a failure is written to the crash log.
    /// </summary>
    void RemoveStale(string installerFolder);

    /// <summary>
    /// What the uninstaller does with the tasks once its put-back is over
    /// (<see cref="CliContract.UninstallPutBackSwitch"/>): deletes every put-back task, and,
    /// only where <paramref name="holdsLock"/> says the uninstaller holds InstallerClean's
    /// lock, the tasks' own folder in Task Scheduler where it holds none. It makes no task.
    /// It never throws: a failure is written to the crash log, and a folder Task Scheduler
    /// will not delete stays.
    /// </summary>
    void RemoveAllForUninstall(bool holdsLock);
}

/// <summary>The names the put-back tasks are registered under.</summary>
internal static class PutBackTaskNames
{
    /// <summary>
    /// The folder in Task Scheduler's library that holds every put-back task, under the root.
    ///
    /// IT IS DELETED ONLY BY A PROCESS HOLDING INSTALLERCLEAN'S LOCK
    /// (<see cref="InstanceLock"/>). Task Scheduler makes a folder that is not there when a
    /// task is registered into it, with the library root's permissions, which every signed-in
    /// account can write, and an older copy of InstallerClean registers its task while it
    /// holds the lock. A folder deleted only under the lock is never deleted while one
    /// registers, so it never comes back writable by every signed-in account.
    /// Once Windows has deleted an expired task, it refuses to delete the folder that held it.
    /// </summary>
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
    /// Deletes the folder where it holds no task, and answers whether it is gone. A folder that
    /// is not there is gone; one that holds a task, or that Task Scheduler refuses to delete, as
    /// it does once Windows has deleted an expired task from it, stays, and that is not an error.
    /// </summary>
    bool DeleteFolderIfEmpty();
}

/// <summary>The app's <see cref="IPutBackTasks"/>.</summary>
internal sealed class PutBackTasks : IPutBackTasks
{
    private readonly IPutBackTaskFolder _folder;
    private readonly string _installerFolder;
    private readonly Func<string, bool> _isGone;
    private readonly Func<bool> _lockHeldByThisProcess;
    private readonly string _lockName;

    public PutBackTasks()
        : this(new TaskSchedulerFolder(), InstallerCacheHelpers.InstallerFolder, FolderIsGone)
    {
    }

    /// <param name="folder">The app's folder in Task Scheduler.</param>
    /// <param name="installerFolder">The Installer folder, against which every task was registered.</param>
    /// <param name="isGone">Whether the batch's folder at a full path is not there.</param>
    /// <param name="lockHeldByThisProcess">Whether this process holds InstallerClean's lock (<see cref="InstanceLock.HeldByThisProcess"/>).</param>
    /// <param name="lockName">The name of the mutex that is InstallerClean's lock.</param>
    internal PutBackTasks(
        IPutBackTaskFolder folder, string installerFolder, Func<string, bool> isGone,
        Func<bool>? lockHeldByThisProcess = null, string lockName = InstanceLock.Name)
    {
        _folder = folder;
        _installerFolder = installerFolder;
        _isGone = isGone;
        _lockHeldByThisProcess = lockHeldByThisProcess ?? (() => InstanceLock.HeldByThisProcess);
        _lockName = lockName;
    }

    public void RemoveStale(string installerFolder)
    {
        if (!IsTheInstallerFolder(installerFolder)) return;

        try
        {
            var names = _folder.TaskNames();
            if (names is null) return;

            foreach (var name in names)
            {
                if (!PutBackTaskNames.TryReadBatch(name, out var batch) || !_isGone(BatchFolder(batch))) continue;
                DeleteTask(name, "its batch's folder is gone, and Task Scheduler refused to delete it");
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled tasks in '\\{PutBackTaskNames.Folder}' in Task Scheduler were not read, so any whose batch's folder is gone is left there.",
                ex));
            return;
        }

        try
        {
            DeleteFolderUnderTheLock();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
        }
    }

    public void RemoveAllForUninstall(bool holdsLock)
    {
        try
        {
            foreach (var name in _folder.TaskNames() ?? Array.Empty<string>())
            {
                if (!PutBackTaskNames.TryReadBatch(name, out _)) continue;
                DeleteTask(name, "the uninstall removes every put-back task, and Task Scheduler refused to delete it");
            }

            if (holdsLock) _folder.DeleteFolderIfEmpty();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
        }
    }

    /// <summary>Deletes the put-back task <paramref name="name"/>, writing a refusal to the crash log.</summary>
    private void DeleteTask(string name, string because)
    {
        try
        {
            _folder.DeleteTask(name);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled task '\\{PutBackTaskNames.Folder}\\{name}' is left in Task Scheduler: {because}.",
                ex));
        }
    }

    /// <summary>
    /// Deletes the tasks' folder where it is empty, and only while this process holds
    /// InstallerClean's lock (<see cref="PutBackTaskNames.Folder"/>). A process that does not
    /// hold it tries once, without waiting, and deletes the folder only where it took it. The
    /// lock is taken and released on this thread, the one that owns a mutex it holds.
    /// </summary>
    private void DeleteFolderUnderTheLock()
    {
        if (_lockHeldByThisProcess())
        {
            _folder.DeleteFolderIfEmpty();
            return;
        }

        using var taken = new InstanceLock(_lockName);
        try
        {
            if (taken.TryTake()) _folder.DeleteFolderIfEmpty();
        }
        finally
        {
            taken.Release();
        }
    }

    /// <summary>Whether <paramref name="installerFolder"/> is the Installer folder the tasks were registered against.</summary>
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
