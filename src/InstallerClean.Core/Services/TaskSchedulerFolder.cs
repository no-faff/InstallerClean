using System.Reflection;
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

    // The HRESULTs Task Scheduler answers in for a folder or task that is not there, and
    // for a folder it will not delete because it holds a task. .NET raises a COM error in the
    // Windows error facility as the exception it maps the number to (0x80070002 as a
    // FileNotFoundException), so each is told apart by its HResult, never by its type.
    private const int FileNotFound = unchecked((int)0x80070002);
    private const int PathNotFound = unchecked((int)0x80070003);
    private const int DirNotEmpty = unchecked((int)0x80070091);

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

    public void DeleteFolderIfEmpty() => WithService(service =>
    {
        var root = Call(service, "GetFolder", @"\");
        try
        {
            Call(root, "DeleteFolder", _name, 0);
        }
        catch (Exception ex) when (ex.HResult is FileNotFound or PathNotFound or DirNotEmpty)
        {
        }
        finally
        {
            Release(root);
        }
        return true;
    });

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
