using System.Reflection;
using System.Security.AccessControl;
using System.Runtime.InteropServices;

namespace InstallerClean.Services;

/// <summary>
/// <see cref="IPutBackTaskFolder"/> on Task Scheduler's own COM service
/// (<c>Schedule.Service</c>), reached through its automation interface by name, so no
/// <c>schtasks.exe</c> is started. Each call connects to the service on this PC and
/// releases what it took before it returns.
/// </summary>
internal sealed class TaskSchedulerFolder : IPutBackTaskFolder
{
    // TASK_ENUM_HIDDEN: GetTasks lists hidden tasks too.
    private const int TaskEnumHidden = 1;

    // The HRESULTs Task Scheduler answers in for a folder or task that is not there. .NET raises a COM error in the
    // Windows error facility as the exception it maps the number to (0x80070002 as a
    // FileNotFoundException), so each is told apart by its HResult, never by its type.
    private const int FileNotFound = unchecked((int)0x80070002);
    private const int PathNotFound = unchecked((int)0x80070003);

    private readonly string _name;

    public TaskSchedulerFolder() : this(PutBackTaskNames.Folder)
    {
    }

    /// <param name="name">The folder's name under the library's root. A test gives one of its own.</param>
    internal TaskSchedulerFolder(string name)
    {
        _name = name;
    }

    private string FolderPath => @"\" + _name;

    public IReadOnlyList<string>? TaskNames() => WithFolder(folder =>
    {
        var tasks = Call(folder, "GetTasks", TaskEnumHidden);
        try
        {
            var count = (int)Get(tasks, "Count");
            var names = new List<string>(count);
            // The collection is numbered from 1.
            for (var i = 1; i <= count; i++)
            {
                var task = Get(tasks, "Item", i);
                try
                {
                    names.Add((string)Get(task, "Name"));
                }
                finally
                {
                    Release(task);
                }
            }
            return names;
        }
        finally
        {
            Release(tasks);
        }
    }, whereAbsent: null);

    public void DeleteTask(string name) => WithFolder(folder =>
    {
        try
        {
            Call(folder, "DeleteTask", name, 0);
        }
        catch (Exception ex) when (ex.HResult is FileNotFound or PathNotFound)
        {
        }
        return true;
    }, whereAbsent: true);

    // Who may change the folder and each task in it: SYSTEM and the Administrators group, with
    // every signed-in account allowed to read them. Whoever could change a task SYSTEM runs
    // could have it run something else, and whoever could delete one could take a put-back
    // away while its file is still out of its place.
    internal const string Protected = "D:P(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)(A;OICI;FR;;;AU)";

    // The folder's owner and permissions, as it is made and as they are set back. The owner is
    // given, so a PC whose policy makes an administrator's new objects their own account's
    // still gets a folder the Administrators group owns.
    private const string OwnedAndProtected = "O:BA" + Protected;

    // The parts of a security descriptor read back: its owner and its permissions.
    private const int OwnerAndPermissions = 0x1 | 0x4;

    // TASK_CREATE_OR_UPDATE, and TASK_LOGON_SERVICE_ACCOUNT for a task that runs as SYSTEM.
    private const int CreateOrUpdate = 6;
    private const int ServiceAccountLogon = 5;
    private const int AlreadyExists = unchecked((int)0x800700B7);

    public void Register(string name, string xml) => WithService(service =>
    {
        var folder = FolderMade(service);
        try
        {
            Release(Call(folder, "RegisterTask", name, xml, CreateOrUpdate, "SYSTEM", null, ServiceAccountLogon, Protected));
            return true;
        }
        finally
        {
            Release(folder);
        }
    });

    /// <summary>
    /// The app's folder, made under the root where it is not there, owned by the Administrators
    /// group and with permissions that let nobody but SYSTEM and that group change it
    /// (<see cref="Protected"/>).
    ///
    /// A FOLDER ALREADY THERE IS USED ONLY WHERE ITS OWN OWNER AND PERMISSIONS SAY THE SAME,
    /// read back and judged as the folder holding the command line is (<see cref="Fits"/>).
    /// Task Scheduler makes a folder that is not there when a task is registered into it, with
    /// the permissions of the library's root, which let every signed-in account write. So a
    /// folder that does not fit is:
    /// <list type="bullet">
    /// <item>deleted and made again where it holds no task;</item>
    /// <item>otherwise, where its owner is SYSTEM, the Administrators group or TrustedInstaller
    /// and nobody else can change any task in it, given its owner and permissions again;</item>
    /// <item>otherwise refused (<see cref="TaskFolderRefusedException"/>), and no task is
    /// registered in it.</item>
    /// </list>
    /// Each answer is judged again before the folder is used.
    /// </summary>
    private object FolderMade(object service)
    {
        var folder = FolderOrNew(service);
        try
        {
            if (Fits(folder)) return folder;

            if (TaskCount(folder) == 0)
            {
                Release(folder);
                folder = null!;
                var remade = TryDeleteFolder(service);
                folder = FolderOrNew(service);
                if (remade)
                {
                    if (Fits(folder)) return folder;
                    throw new TaskFolderRefusedException(
                        $"The folder '{FolderPath}' in Task Scheduler, made again, still lets someone other than SYSTEM or the Administrators group change it, so no task is registered in it.");
                }
                // Task Scheduler refused to delete the folder, as it does once Windows has
                // deleted an expired task from it, so its owner and permissions are set instead.
            }

            if (DescriptorOf(folder).Owner is not { } owner || !PutBackTaskTarget.IsTrusted(owner))
                throw new TaskFolderRefusedException(
                    $"The folder '{FolderPath}' in Task Scheduler is owned by someone other than SYSTEM, the Administrators group or TrustedInstaller, and holds a task or would not be deleted, so no task is registered in it.");
            if (!EveryTaskFits(folder))
                throw new TaskFolderRefusedException(
                    $"The folder '{FolderPath}' in Task Scheduler holds a task someone other than SYSTEM or the Administrators group can change, so no task is registered in it.");

            Call(folder, "SetSecurityDescriptor", OwnedAndProtected, 0);
            if (Fits(folder)) return folder;
            throw new TaskFolderRefusedException(
                $"The folder '{FolderPath}' in Task Scheduler still lets someone other than SYSTEM or the Administrators group change it once its owner and permissions are set, so no task is registered in it.");
        }
        catch
        {
            Release(folder);
            throw;
        }
    }

    public bool DeleteFolderIfEmpty() => WithService(service => TryDeleteFolder(service));

    /// <summary>The app's folder, made where it is not there (<see cref="OwnedAndProtected"/>).</summary>
    private object FolderOrNew(object service)
    {
        try
        {
            return Call(service, "GetFolder", FolderPath);
        }
        catch (Exception ex) when (ex.HResult is FileNotFound or PathNotFound)
        {
            var root = Call(service, "GetFolder", @"\");
            try
            {
                return Call(root, "CreateFolder", _name, OwnedAndProtected);
            }
            catch (Exception exists) when (exists.HResult == AlreadyExists)
            {
                return Call(service, "GetFolder", FolderPath);
            }
            finally
            {
                Release(root);
            }
        }
    }

    /// <summary>Whether Task Scheduler deleted the app's folder. Any refusal answers false.</summary>
    private bool TryDeleteFolder(object service)
    {
        var root = Call(service, "GetFolder", @"\");
        try
        {
            Call(root, "DeleteFolder", _name, 0);
            return true;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            return ex.HResult is FileNotFound or PathNotFound;
        }
        finally
        {
            Release(root);
        }
    }

    private static bool Fits(object folderOrTask) =>
        PutBackTaskTarget.OnlyAdministratorsCanChange(DescriptorOf(folderOrTask), PutBackTaskTarget.Role.ExeFolder);

    private static RawSecurityDescriptor DescriptorOf(object folderOrTask) =>
        new((string)Call(folderOrTask, "GetSecurityDescriptor", OwnerAndPermissions));

    private static int TaskCount(object folder)
    {
        var tasks = Call(folder, "GetTasks", TaskEnumHidden);
        try
        {
            return (int)Get(tasks, "Count");
        }
        finally
        {
            Release(tasks);
        }
    }

    /// <summary>Whether nobody but SYSTEM, the Administrators group and TrustedInstaller can change any task in <paramref name="folder"/>.</summary>
    private static bool EveryTaskFits(object folder)
    {
        var tasks = Call(folder, "GetTasks", TaskEnumHidden);
        try
        {
            var count = (int)Get(tasks, "Count");
            for (var i = 1; i <= count; i++)
            {
                var task = Get(tasks, "Item", i);
                try
                {
                    if (!Fits(task)) return false;
                }
                finally
                {
                    Release(task);
                }
            }
            return true;
        }
        finally
        {
            Release(tasks);
        }
    }

    /// <summary>
    /// <paramref name="use"/> on the app's folder, or <paramref name="whereAbsent"/> where
    /// Task Scheduler answers that the folder is not there.
    /// </summary>
    private T WithFolder<T>(Func<object, T> use, T whereAbsent) => WithService(service =>
    {
        object folder;
        try
        {
            folder = Call(service, "GetFolder", FolderPath);
        }
        catch (Exception ex) when (ex.HResult is FileNotFound or PathNotFound)
        {
            return whereAbsent;
        }

        try
        {
            return use(folder);
        }
        finally
        {
            Release(folder);
        }
    });

    /// <summary><paramref name="use"/> on a connection to Task Scheduler on this PC, as the account the app runs as.</summary>
    internal static T WithService<T>(Func<object, T> use)
    {
        var type = Type.GetTypeFromProgID("Schedule.Service", throwOnError: true)!;
        var service = Activator.CreateInstance(type)!;
        try
        {
            // Connect's four arguments, the server, user, domain and password, are left out:
            // this PC, as the account the app runs as.
            Call(service, "Connect", Type.Missing, Type.Missing, Type.Missing, Type.Missing);
            return use(service);
        }
        finally
        {
            Release(service);
        }
    }

    /// <summary>Calls the method <paramref name="name"/> on <paramref name="target"/>, raising the COM error itself where it fails.</summary>
    internal static object Call(object target, string name, params object?[] args) =>
        Unwrapped(() => target.GetType().InvokeMember(name, BindingFlags.InvokeMethod, null, target, args));

    /// <summary>Reads the property <paramref name="name"/> on <paramref name="target"/>, with its index where it takes one.</summary>
    internal static object Get(object target, string name, params object?[] args) =>
        Unwrapped(() => target.GetType().InvokeMember(name, BindingFlags.GetProperty, null, target, args));

    /// <summary>Sets the property <paramref name="name"/> on <paramref name="target"/>.</summary>
    internal static void Set(object target, string name, object? value) =>
        Unwrapped(() => target.GetType().InvokeMember(name, BindingFlags.SetProperty, null, target, [value]));

    // A late-bound call wraps what the COM object raised in a TargetInvocationException;
    // the error itself is what a caller tells apart.
    private static object Unwrapped(Func<object?> call)
    {
        try
        {
            return call()!;
        }
        catch (TargetInvocationException ex) when (ex.InnerException is not null)
        {
            ExceptionDispatchInfoThrow(ex.InnerException);
            throw;
        }
    }

    private static void ExceptionDispatchInfoThrow(Exception inner) =>
        System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(inner).Throw();

    internal static void Release(object? comObject)
    {
        if (comObject is not null && Marshal.IsComObject(comObject)) Marshal.FinalReleaseComObject(comObject);
    }
}

/// <summary>
/// The app's own refusal of its folder in Task Scheduler (<see cref="TaskSchedulerFolder"/>):
/// its owner or permissions, or a task in it, let someone other than SYSTEM, the Administrators
/// group or TrustedInstaller change it. It carries no Windows error, so a report tells it apart
/// from a refusal by Task Scheduler itself.
/// </summary>
internal sealed class TaskFolderRefusedException(string message) : Exception(message);
