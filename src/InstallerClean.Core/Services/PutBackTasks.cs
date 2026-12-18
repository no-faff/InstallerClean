using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>
/// The scheduled tasks that put back at start-up or sign-in what a Move or Delete left in
/// the app's own folder inside the Installer folder (<see cref="IInHandFolder"/>), one task
/// for each batch's folder, each running as SYSTEM the put-back written out for Windows
/// PowerShell (<see cref="PutBackTaskDefinition.PowerShellXml"/>), which needs nothing of
/// InstallerClean's own to be there when it runs.
///
/// ONLY THE INSTALLER FOLDER ITSELF HAS TASKS. Each task runs the put-back against the
/// Installer folder, so a batch or a recovery given any other folder makes and removes none.
/// </summary>
public interface IPutBackTasks
{
    /// <summary>
    /// Makes the task that puts back at the next start-up or sign-in what the batch whose
    /// folder is <paramref name="batch"/> leaves inside <paramref name="installerFolder"/>, and
    /// answers what became of it. The task runs Windows PowerShell where it may be named in a
    /// task (<see cref="PutBackTaskTarget.OfPowerShell"/>). It never throws: a failure of Task Scheduler is written to
    /// the crash log and answered as <see cref="PutBackTaskOutcome.Failed"/>, a permission test that threw as a refusal
    /// (<see cref="PutBackTaskOutcome.PowerShellWritable"/>, with <see cref="PutBackTaskRefusedWhy.Threw"/>), and the batch
    /// goes on as it would without a task.
    /// </summary>
    PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null);

    /// <summary>
    /// Starts judging Windows PowerShell in the background, for the batch that is about to make a task, and
    /// answers the judgement for <see cref="Make"/> to take, or null where no task will be asked for in
    /// <paramref name="installerFolder"/>. The judgement reads thousands of files' permissions, so it
    /// starts as the batch does and is waited for only when the task is to be made. A judgement is for
    /// the one batch that began it, and is never kept for another: permissions can change between batches.
    /// </summary>
    PutBackJudgement? BeginJudging(string installerFolder);

    /// <summary>
    /// Removes the task <see cref="Make"/> made for <paramref name="batch"/>, once that batch's
    /// folder is gone. It never throws: a task left behind is removed by the next put-back
    /// (<see cref="RemoveStale"/>), or by Windows when its triggers end.
    /// </summary>
    void Remove(string installerFolder, string batch);

    /// <summary>
    /// Removes each put-back task whose batch's folder inside
    /// <paramref name="installerFolder"/> is not there. A task whose batch's folder is there
    /// stays: that batch is running in another process, or a file in it is still to go back.
    /// The tasks' own folder in Task Scheduler stays too (<see cref="PutBackTaskNames.Folder"/>).
    /// It never throws: a failure is written to the crash log.
    /// </summary>
    void RemoveStale(string installerFolder);

    /// <summary>
    /// What the uninstaller does with the tasks once its put-back is over
    /// (<see cref="CliContract.UninstallPutBackSwitch"/>). Each put-back task whose batch's
    /// folder inside <paramref name="installerFolder"/> is not there, asked as that task is dealt
    /// with, is deleted. Every other one is made again to run Windows PowerShell, which needs
    /// nothing the uninstall removes, from now for its whole lifetime, whether its folder holds a
    /// file, is empty while its batch runs in another process, or will not say; so is the task of
    /// each batch in <paramref name="batchesWithFilesLeft"/>, whose folder still held a file when
    /// it was read. Where Windows PowerShell may not be named in a task, each of those tasks is
    /// deleted instead. Where no task is made and no batch is in
    /// <paramref name="batchesWithFilesLeft"/>, and only where <paramref name="holdsLock"/> says
    /// the uninstaller holds InstallerClean's lock, the tasks' own folder in Task Scheduler is
    /// deleted where it holds none.
    /// Answers whether every batch in <paramref name="batchesWithFilesLeft"/> has its task. It
    /// never throws: a failure is written to the crash log and answers false, and a folder Task
    /// Scheduler will not delete stays.
    /// </summary>
    bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false);
}

/// <summary>What became of a batch's put-back task.</summary>
public enum PutBackTaskOutcome
{
    /// <summary>No task was asked for: the batch's folder is not in the Installer folder the tasks run against.</summary>
    NotAsked,

    /// <summary>
    /// The task is registered, running Windows PowerShell with the put-back written out in the
    /// task (<see cref="PutBackTaskDefinition.PowerShellXml"/>).
    /// </summary>
    MadePowerShell,

    /// <summary>Task Scheduler refused the task, or could not be reached.</summary>
    Failed,

    /// <summary>
    /// Someone other than SYSTEM, the Administrators group or TrustedInstaller could change
    /// Windows PowerShell, the config beside it or a folder on the way to it, or their
    /// permissions would not read (<see cref="PutBackTaskTargetRefusal.ExeWritable"/>).
    /// </summary>
    PowerShellWritable,

    /// <summary>Windows PowerShell is not there.</summary>
    PowerShellMissing,

    /// <summary>Windows PowerShell is not on the volume holding the Windows folder.</summary>
    NotOnWindowsVolume,
}

/// <summary>
/// Which object the permission test refused to let a task name
/// (<see cref="PutBackTaskOutcome.PowerShellWritable"/>), as a class that carries no path.
/// </summary>
public enum PutBackTaskRefusedAt
{
    /// <summary>No task was refused for its permissions.</summary>
    None,

    /// <summary>Windows PowerShell's exe.</summary>
    Exe,

    /// <summary>The config file beside the exe.</summary>
    ExeConfig,

    /// <summary>The folder holding the exe.</summary>
    ExeFolder,

    /// <summary>A file anywhere below the exe's folder, the exe and its config apart.</summary>
    InsideFile,

    /// <summary>A folder anywhere below the exe's folder.</summary>
    InsideFolder,

    /// <summary>The folder holding the exe's folder: <c>WindowsPowerShell</c> in System32.</summary>
    AboveWindowsPowerShell,

    /// <summary>The System32 folder, as a folder above what is loaded.</summary>
    AboveSystem32,

    /// <summary>The Windows folder, as a folder above what is loaded.</summary>
    AboveWindows,

    /// <summary>The root of the system drive, as a folder above what is loaded.</summary>
    AboveRoot,

    /// <summary>The .NET Framework's runtime folder, or a folder above it that is not one of the four named above.</summary>
    DotNetRuntime,

    /// <summary>A global assembly cache, or a folder above one that is not one of the four named above.</summary>
    Gac,

    /// <summary>The native images of .NET assemblies, or a folder above them that is not one of the four named above.</summary>
    NativeImages,

    /// <summary>A file in System32's own folder or in a language folder there.</summary>
    System32File,

    /// <summary>An antimalware scanning library Windows PowerShell loads, its folder, or a folder above it that is not one of the four named above.</summary>
    AmsiProvider,

    /// <summary>The permission test threw, or the object is a folder above what is loaded that none of the classes above names.</summary>
    Unknown,
}

/// <summary>What the permission test found wrong where it refused, as a class that carries no path.</summary>
public enum PutBackTaskRefusedWhy
{
    /// <summary>No task was refused for its permissions.</summary>
    None,

    /// <summary>Someone outside SYSTEM, the Administrators group and TrustedInstaller owns it, with no OWNER RIGHTS entry standing in.</summary>
    Owner,

    /// <summary>A permission entry gives someone else a right the object's part in the task bars.</summary>
    Grant,

    /// <summary>A permission entry of a kind that is not read.</summary>
    EntryKind,

    /// <summary>The object has no list of permissions, which gives everyone every right.</summary>
    NoList,

    /// <summary>The object's permissions would not read.</summary>
    Unreadable,

    /// <summary>A folder's contents would not list.</summary>
    WouldNotList,

    /// <summary>Folders were nested deeper than the test reads.</summary>
    TooDeep,

    /// <summary>The permission test threw.</summary>
    Threw,
}

/// <summary>
/// Whose permission the test refused on, as a class that carries no name or SID, where a
/// refusal names someone (<see cref="PutBackTaskRefusedWhy.Owner"/> and
/// <see cref="PutBackTaskRefusedWhy.Grant"/>).
/// </summary>
public enum PutBackTaskRefusedFor
{
    /// <summary>The refusal names no one.</summary>
    None,

    /// <summary>A local or domain account or group (a SID starting S-1-5-21).</summary>
    Account,

    /// <summary>Every account with an ordinary sign-in (S-1-5-32-545).</summary>
    Users,

    /// <summary>Every account that signed in (S-1-5-11).</summary>
    AuthenticatedUsers,

    /// <summary>Everyone (S-1-1-0).</summary>
    Everyone,

    /// <summary>Whoever is signed in at the keyboard (S-1-5-4).</summary>
    Interactive,

    /// <summary>The account that made the object (S-1-3-0), named in an entry that applies to the object itself.</summary>
    CreatorOwner,

    /// <summary>A service's own account (S-1-5-80) other than TrustedInstaller.</summary>
    Service,

    /// <summary>A packaged app (S-1-15-2).</summary>
    AppPackage,

    /// <summary>Anyone else.</summary>
    Other,
}

/// <summary>Where, why and for whom the permission test refused a task, in classes that carry no path, name or SID.</summary>
public readonly record struct PutBackTaskRefusal(
    PutBackTaskRefusedAt At, PutBackTaskRefusedWhy Why, PutBackTaskRefusedFor For);

/// <summary>
/// What <see cref="IPutBackTasks.Make"/> answered, with the Windows error where Task Scheduler
/// refused and, where the permission test refused, what it refused on.
/// </summary>
public readonly record struct PutBackTaskMade(
    PutBackTaskOutcome Outcome, int? WindowsError = null, PutBackTaskRefusal Refusal = default);

/// <summary>
/// A judgement of Windows PowerShell that <see cref="IPutBackTasks.BeginJudging"/> started and
/// <see cref="IPutBackTasks.Make"/> takes. It holds a throw as the answer it gave, for
/// <see cref="IPutBackTasks.Make"/> to treat as one.
/// </summary>
public sealed class PutBackJudgement
{
    /// <summary>The longest a judgement is taken for the answer: permissions can change while a batch waits.</summary>
    internal static readonly TimeSpan MostAge = Durations.FromSeconds(30);

    private readonly Task<(PutBackTaskTarget.Target? Target, Exception? Threw)> _task;
    private readonly Func<TimeSpan> _age;

    /// <summary>How long ago the judgement began.</summary>
    internal TimeSpan Age => _age();

    /// <param name="judge">Judges Windows PowerShell.</param>
    /// <param name="age">How long ago the judgement began, as a test sets it; the time that has passed where null.</param>
    internal PutBackJudgement(Func<PutBackTaskTarget.Target> judge, Func<TimeSpan>? age = null)
    {
        var started = System.Diagnostics.Stopwatch.StartNew();
        _age = age ?? (() => started.Elapsed);
        _task = Task.Run<(PutBackTaskTarget.Target? Target, Exception? Threw)>(() =>
        {
            try
            {
                return (judge(), null);
            }
            catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
            {
                return (null, ex);
            }
        });
    }

    /// <summary>The target, waiting for the judgement where it has not finished; throws what it threw.</summary>
    internal PutBackTaskTarget.Target Wait()
    {
        var (target, threw) = _task.GetAwaiter().GetResult();
        if (threw is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(threw).Throw();
        return target!.Value;
    }
}

/// <summary>The names the put-back tasks are registered under.</summary>
internal static class PutBackTaskNames
{
    /// <summary>
    /// The folder in Task Scheduler's library that holds every put-back task, under the root.
    ///
    /// NO PUT-BACK DELETES IT, and the uninstall deletes it only while it holds InstallerClean's
    /// lock (<see cref="IPutBackTasks.KeepForUninstall"/>), which a window or a command-line run
    /// holds while its batch registers a task. Task Scheduler makes a folder that is not there when a task is
    /// registered into it, with the library root's permissions, so a folder deleted while
    /// another process registers a task would come back writable by every signed-in account.
    /// The uninstaller goes on after a bounded wait for the lock, so without it a batch can be
    /// registering a task while the uninstall runs.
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

    /// <summary>
    /// Registers the task <paramref name="name"/> in the folder from <paramref name="xml"/>, to
    /// run as SYSTEM, making the folder where it is not there and setting its permissions back
    /// where they let others change it. A task of that name is replaced.
    /// </summary>
    void Register(string name, string xml);
}

/// <summary>The app's <see cref="IPutBackTasks"/>.</summary>
internal sealed class PutBackTasks : IPutBackTasks
{
    private readonly IPutBackTaskFolder _folder;
    private readonly string _installerFolder;
    private readonly Func<string, bool> _isGone;
    private readonly Func<PutBackTaskTarget.Target> _powerShell;
    private readonly Func<DateTime> _now;

    public PutBackTasks()
        : this(new TaskSchedulerFolder(), InstallerCacheHelpers.InstallerFolder, FolderIsGone,
            () => DateTime.Now, PutBackTaskTarget.OfPowerShell)
    {
    }

    /// <param name="folder">The app's folder in Task Scheduler.</param>
    /// <param name="installerFolder">The Installer folder, against which every task runs.</param>
    /// <param name="isGone">Whether the batch's folder at a full path is not there.</param>
    /// <param name="now">The local time, from which a task's triggers run.</param>
    /// <param name="powerShell">Windows PowerShell, which every task runs, or why it may not be named in one.</param>
    internal PutBackTasks(
        IPutBackTaskFolder folder, string installerFolder, Func<string, bool> isGone,
        Func<DateTime>? now = null,
        Func<PutBackTaskTarget.Target>? powerShell = null)
    {
        _folder = folder;
        _installerFolder = installerFolder;
        _isGone = isGone;
        _now = now ?? (() => DateTime.Now);
        _powerShell = powerShell ?? (() => new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.NoCommandLine));
    }

    /// <summary>What the report says of a judgement that threw: no object, no one.</summary>
    private static readonly PutBackTaskRefusal JudgementThrew =
        new(PutBackTaskRefusedAt.Unknown, PutBackTaskRefusedWhy.Threw, PutBackTaskRefusedFor.None);

    public PutBackJudgement? BeginJudging(string installerFolder) => BeginJudging(installerFolder, null);

    /// <summary><see cref="BeginJudging(string)"/>, with how old the judgement is told by <paramref name="age"/> where a test sets it.</summary>
    internal PutBackJudgement? BeginJudging(string installerFolder, Func<TimeSpan>? age) =>
        IsTheInstallerFolder(installerFolder) ? new PutBackJudgement(_powerShell, age) : null;

    public PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null)
    {
        if (!IsTheInstallerFolder(installerFolder)) return new PutBackTaskMade(PutBackTaskOutcome.NotAsked);

        // A judgement that throws is a refusal, as it is where tasks are kept for the uninstall: Windows
        // PowerShell is not shown to be unchangeable.
        PutBackTaskTarget.Target powerShellTarget;
        try
        {
            powerShellTarget = begun is { } started && started.Age <= PutBackJudgement.MostAge ? started.Wait() : _powerShell();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The permissions Windows PowerShell runs on could not be judged, so no scheduled task puts back at start-up what this Move or Delete leaves in '{InHandFolders.FolderName}\\{batch}', and the next scan does.",
                ex));
            return new PutBackTaskMade(PutBackTaskOutcome.PowerShellWritable, null, JudgementThrew);
        }

        try
        {
            if (powerShellTarget is { Refusal: PutBackTaskTargetRefusal.None, CommandLine: { } powerShell })
            {
                _folder.Register(
                    PutBackTaskNames.For(batch),
                    PutBackTaskDefinition.PowerShellXml(powerShell, _installerFolder, PutBackTaskNames.Folder, batch, _now()));
                return new PutBackTaskMade(PutBackTaskOutcome.MadePowerShell);
            }

            // A batch with no task is otherwise recorded nowhere that names the folder it fell on.
            CrashLog.TryWrite(new IOException(
                $"No scheduled task puts back at start-up what this Move or Delete leaves in '{InHandFolders.FolderName}\\{batch}', so the next scan does. Windows PowerShell may not be named in a task: {Why(powerShellTarget)}."));
            return new PutBackTaskMade(powerShellTarget.Refusal switch
            {
                PutBackTaskTargetRefusal.NotOnWindowsVolume => PutBackTaskOutcome.NotOnWindowsVolume,
                PutBackTaskTargetRefusal.ExeWritable => PutBackTaskOutcome.PowerShellWritable,
                _ => PutBackTaskOutcome.PowerShellMissing,
            }, null, powerShellTarget.Why);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled task '\\{PutBackTaskNames.Folder}\\{PutBackTaskNames.For(batch)}' was not made, so a file this Move or Delete leaves in '{InHandFolders.FolderName}\\{batch}' goes back at the next scan rather than at start-up.",
                ex));
            return new PutBackTaskMade(PutBackTaskOutcome.Failed, ErrorOf(ex));
        }
    }

    public void Remove(string installerFolder, string batch)
    {
        if (!IsTheInstallerFolder(installerFolder)) return;

        try
        {
            _folder.DeleteTask(PutBackTaskNames.For(batch));
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled task '\\{PutBackTaskNames.Folder}\\{PutBackTaskNames.For(batch)}' is left in Task Scheduler after its batch ended; the next put-back removes it.",
                ex));
        }
    }

    public bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false)
    {
        if (!IsTheInstallerFolder(installerFolder)) return false;

        try
        {
            // Windows PowerShell is judged once, when the first task is to be kept. A judgement
            // that throws counts as a refusal, as one whose permissions would not read does, so
            // every other task is still dealt with.
            PutBackTaskTarget.Target? powerShellTarget = null;
            string? PowerShell()
            {
                if (powerShellTarget is null)
                {
                    try
                    {
                        powerShellTarget = _powerShell();
                    }
                    catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
                    {
                        CrashLog.TryWrite(ex);
                        powerShellTarget = new PutBackTaskTarget.Target(
                            null, PutBackTaskTargetRefusal.ExeWritable, $"its permissions were not read: {ex.Message}",
                            JudgementThrew);
                    }
                }

                return powerShellTarget is { Refusal: PutBackTaskTargetRefusal.None, CommandLine: { } allowed }
                    ? allowed
                    : null;
            }

            var withFilesLeft = new HashSet<string>(batchesWithFilesLeft, StringComparer.OrdinalIgnoreCase);
            var tasked = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var refusedFor = new List<string>();
            var every = true;
            var made = 0;

            // Each task's batch folder is asked about at the moment that task is dealt with,
            // never from a reading taken before: a batch makes its folder before its task and
            // removes its task only after its folder is gone, so a folder that is gone here
            // means a batch that will make no further use of its task.
            foreach (var name in _folder.TaskNames() ?? Array.Empty<string>())
            {
                if (!PutBackTaskNames.TryReadBatch(name, out var batch)) continue;
                if (_isGone(BatchFolder(batch)))
                {
                    DeleteForUninstall(name);
                    continue;
                }

                tasked.Add(batch);
                if (PowerShell() is not { } powerShell)
                {
                    refusedFor.Add(batch);
                    DeleteForUninstall(name);
                    continue;
                }

                if (RemakeForUninstall(powerShell, batch)) made++;
                else if (withFilesLeft.Contains(batch)) every = false;
            }

            foreach (var batch in batchesWithFilesLeft)
            {
                if (!tasked.Add(batch) || _isGone(BatchFolder(batch))) continue;
                if (PowerShell() is not { } powerShell)
                {
                    refusedFor.Add(batch);
                    continue;
                }

                if (RemakeForUninstall(powerShell, batch)) made++;
                else every = false;
            }

            if (refusedFor.Count > 0)
            {
                CrashLog.TryWrite(new IOException(
                    $"No scheduled task is kept at the uninstall for '{string.Join("', '", refusedFor.Select(left => InHandFolders.FolderName + "\\" + left))}', so nothing puts back at start-up whatever is left there once the app is removed: Windows PowerShell may not be named in a task: {Why(powerShellTarget!.Value)}."));
                if (refusedFor.Exists(withFilesLeft.Contains)) every = false;
            }

            if (made == 0 && withFilesLeft.Count == 0 && holdsLock) _folder.DeleteFolderIfEmpty();
            return every;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
            return false;
        }
    }

    /// <summary>Deletes the put-back task <paramref name="name"/> at the uninstall, writing a refusal to the crash log.</summary>
    private void DeleteForUninstall(string name)
    {
        try
        {
            _folder.DeleteTask(name);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled task '\\{PutBackTaskNames.Folder}\\{name}' is left in Task Scheduler at the uninstall: Task Scheduler refused to delete it.",
                ex));
        }
    }

    /// <summary>
    /// Makes <paramref name="batch"/>'s task again at the uninstall to run
    /// <paramref name="powerShell"/>, from now for its whole lifetime, and answers whether it is
    /// registered. A refusal is written to the crash log. A batch whose folder goes between the
    /// folder's check and the register has its task deleted again, as the batch itself may
    /// already have deleted the one it made.
    /// </summary>
    private bool RemakeForUninstall(string powerShell, string batch)
    {
        try
        {
            _folder.Register(
                PutBackTaskNames.For(batch),
                PutBackTaskDefinition.PowerShellXml(powerShell, _installerFolder, PutBackTaskNames.Folder, batch, _now()));
            if (_isGone(BatchFolder(batch))) DeleteForUninstall(PutBackTaskNames.For(batch));
            return true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(new IOException(
                $"The scheduled task '\\{PutBackTaskNames.Folder}\\{PutBackTaskNames.For(batch)}' was not made to run Windows PowerShell at the uninstall, so nothing puts back whatever is left in '{InHandFolders.FolderName}\\{batch}' once the app is removed.",
                ex));
            return false;
        }
    }

    /// <summary>Why <paramref name="target"/> may not be named in a task, for the crash log.</summary>
    private static string Why(PutBackTaskTarget.Target target) =>
        string.IsNullOrEmpty(target.Because) ? target.Refusal.ToString() : target.Because!;

    /// <summary>
    /// The Windows error a failed call into Task Scheduler answered: the Windows error number
    /// where the HRESULT is in the Windows error facility (0x8007xxxx), and otherwise the
    /// HRESULT itself, Task Scheduler's own among them (0x8004xxxx), which as a signed number
    /// is negative and so never mistaken for a Windows error number.
    /// </summary>
    internal static int? ErrorOf(Exception ex)
    {
        if (WindowsErrors.Of(ex) is { } code) return code;
        // A COM error .NET maps to another exception (0x80070005 as an
        // UnauthorizedAccessException) keeps the HRESULT it was raised with.
        if ((ex.HResult & unchecked((int)0xFFFF0000)) == unchecked((int)0x80070000)) return ex.HResult & 0xFFFF;
        return ex is COMException ? ex.HResult : null;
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

                try
                {
                    _folder.DeleteTask(name);
                }
                catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
                {
                    CrashLog.TryWrite(new IOException(
                        $"The scheduled task '\\{PutBackTaskNames.Folder}\\{name}' is left in Task Scheduler: its batch's folder is gone, and Task Scheduler refused to delete it.",
                        ex));
                }
            }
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

/// <summary>
/// One batch's put-back task: made once the batch's folder is (<see cref="MakeFor"/>) and
/// before any file is held, and removed on disposal where the batch's folder went
/// (<see cref="IInHandBatch.FolderRemoved"/>).
///
/// DISPOSE OF IT AFTER THE BATCH. It reads whether the batch's folder went at that moment, so
/// disposed of first it finds the folder still there and leaves the task, which the next
/// put-back removes once the folder is gone (<see cref="IPutBackTasks.RemoveStale"/>). So does a
/// batch that throws past it or a process that ends before it is disposed of.
/// </summary>
internal sealed class BatchPutBackTask(IPutBackTasks tasks, string installerFolder) : IDisposable
{
    private IInHandBatch? _batch;

    // Windows PowerShell is judged from the moment the batch is, so the wait for it is as short as the
    // batch's own first steps leave it.
    private readonly PutBackJudgement? _judging = Begin(tasks, installerFolder);

    private static PutBackJudgement? Begin(IPutBackTasks tasks, string installerFolder)
    {
        try
        {
            return tasks.BeginJudging(installerFolder);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
            return null;
        }
    }

    /// <summary>What became of the task; <see cref="PutBackTaskOutcome.NotAsked"/> until <see cref="MakeFor"/>.</summary>
    public PutBackTaskMade Made { get; private set; } = new(PutBackTaskOutcome.NotAsked);

    /// <summary>Makes the task for <paramref name="batch"/>, whose folder has just been made.</summary>
    public PutBackTaskMade MakeFor(IInHandBatch batch)
    {
        _batch = batch;
        // The batch goes on whatever becomes of its task.
        try
        {
            Made = tasks.Make(installerFolder, batch.Name, _judging);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
            Made = new PutBackTaskMade(PutBackTaskOutcome.Failed, PutBackTasks.ErrorOf(ex));
        }
        return Made;
    }

    public void Dispose()
    {
        if (Made.Outcome is not PutBackTaskOutcome.MadePowerShell
            || _batch is not { FolderRemoved: true } batch) return;
        try
        {
            tasks.Remove(installerFolder, batch.Name);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            CrashLog.TryWrite(ex);
        }
    }
}

/// <summary>The <see cref="IPutBackTasks"/> of a test seam that keeps no tasks: none is ever asked for.</summary>
internal sealed class NoPutBackTasks : IPutBackTasks
{
    internal static readonly NoPutBackTasks Instance = new();

    private NoPutBackTasks() { }

    public PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null) => new(PutBackTaskOutcome.NotAsked);

    public PutBackJudgement? BeginJudging(string installerFolder) => null;

    public void Remove(string installerFolder, string batch) { }

    public void RemoveStale(string installerFolder) { }

    public bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false) =>
        batchesWithFilesLeft.Count == 0;
}
