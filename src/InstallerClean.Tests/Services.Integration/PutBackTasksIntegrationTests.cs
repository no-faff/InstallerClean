using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The two parts of the put-back task removal that ask Windows itself: whether a batch's
/// folder is gone (<see cref="PutBackTasks.FolderIsGone"/>) and the app's folder in Task
/// Scheduler (<see cref="TaskSchedulerFolder"/>), the latter on folders of the tests' own
/// names, in which the tests plant tasks and which each test deletes when it ends.
/// </summary>
public sealed class PutBackTasksIntegrationTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "InstallerClean-test-PutBack-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    [AdministratorFact]
    public void A_folder_that_is_there_is_not_gone()
    {
        Directory.CreateDirectory(_root);

        Assert.False(PutBackTasks.FolderIsGone(_root));
    }

    [AdministratorFact]
    public void A_folder_that_is_not_there_is_gone()
    {
        Assert.True(PutBackTasks.FolderIsGone(Path.Combine(_root, "batch")));
    }

    [AdministratorFact]
    public void A_folder_under_a_parent_that_is_not_there_is_gone()
    {
        Assert.True(PutBackTasks.FolderIsGone(Path.Combine(_root, "missing", "batch")));
    }

    [AdministratorFact]
    public void A_task_folder_never_made_has_no_task_names()
    {
        var folder = new TaskSchedulerFolder("InstallerClean-tests-" + Guid.NewGuid().ToString("N"));

        Assert.Null(folder.TaskNames());
    }

    [AdministratorFact]
    public void Deleting_a_task_in_a_task_folder_never_made_does_not_throw()
    {
        var folder = new TaskSchedulerFolder("InstallerClean-tests-" + Guid.NewGuid().ToString("N"));

        folder.DeleteTask("Put back 0123456789abcdef0123456789abcdef");

        Assert.Null(folder.TaskNames());
    }

    [AdministratorFact]
    public void A_planted_task_is_listed_and_then_deleted()
    {
        var name = TestFolderName();
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            Plant(name, taskName);

            Assert.Contains(taskName, folder.TaskNames()!);

            folder.DeleteTask(taskName);

            Assert.Empty(folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(taskName);
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void Deleting_a_task_folder_that_is_not_there_answers_true()
    {
        var folder = new TaskSchedulerFolder(TestFolderName());

        Assert.True(folder.DeleteFolderIfEmpty());
    }

    [AdministratorFact]
    public void Deleting_an_empty_task_folder_answers_true_and_the_folder_is_gone()
    {
        var name = TestFolderName();
        var folder = new TaskSchedulerFolder(name);
        try
        {
            MakeFolder(name);
            Assert.NotNull(folder.TaskNames());

            Assert.True(folder.DeleteFolderIfEmpty());

            Assert.Null(folder.TaskNames());
        }
        finally
        {
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void Deleting_a_task_folder_that_holds_a_task_answers_false_and_the_task_is_still_there()
    {
        var name = TestFolderName();
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            Plant(name, taskName);

            Assert.False(folder.DeleteFolderIfEmpty());

            Assert.Contains(taskName, folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(taskName);
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void RemoveStale_deletes_the_task_whose_batch_folder_is_gone_keeps_the_one_whose_folder_is_there_and_leaves_the_folder_holding_it()
    {
        var name = TestFolderName();
        var goneBatch = Guid.NewGuid().ToString("N");
        var thereBatch = Guid.NewGuid().ToString("N");
        var installer = Path.Combine(_root, "Installer");
        Directory.CreateDirectory(Path.Combine(installer, InHandFolders.FolderName, thereBatch));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            Plant(name, PutBackTaskNames.For(goneBatch));
            Plant(name, PutBackTaskNames.For(thereBatch));

            new PutBackTasks(folder, installer, PutBackTasks.FolderIsGone, () => true).RemoveStale(installer);

            Assert.Equal([PutBackTaskNames.For(thereBatch)], folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(PutBackTaskNames.For(goneBatch));
            folder.DeleteTask(PutBackTaskNames.For(thereBatch));
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void RemoveAllForUninstall_deletes_every_task_then_the_folder_where_the_lock_is_held_and_leaves_it_otherwise()
    {
        var name = TestFolderName();
        var folder = new TaskSchedulerFolder(name);
        var tasks = new PutBackTasks(folder, _root, PutBackTasks.FolderIsGone, () => false);
        try
        {
            Plant(name, PutBackTaskNames.For(Guid.NewGuid().ToString("N")));
            Plant(name, PutBackTaskNames.For(Guid.NewGuid().ToString("N")));

            tasks.RemoveAllForUninstall(holdsLock: false);

            Assert.Empty(folder.TaskNames()!);

            tasks.RemoveAllForUninstall(holdsLock: true);

            Assert.Null(folder.TaskNames());
        }
        finally
        {
            DeleteTestFolder(name);
        }
    }

    private static string TestFolderName() => "InstallerClean-tests-" + Guid.NewGuid().ToString("N");

    // A task that never runs, so a test plants one without anything starting.
    private const string PlantedTaskXml =
        "<?xml version=\"1.0\" encoding=\"UTF-16\"?>"
        + "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">"
        + "<Triggers><TimeTrigger><StartBoundary>2099-01-01T00:00:00</StartBoundary><Enabled>true</Enabled></TimeTrigger></Triggers>"
        + "<Principals><Principal id=\"Author\"><UserId>S-1-5-18</UserId><RunLevel>HighestAvailable</RunLevel></Principal></Principals>"
        + "<Actions Context=\"Author\"><Exec><Command>C:\\Windows\\System32\\whoami.exe</Command></Exec></Actions>"
        + "</Task>";

    private const string FolderSddl = "O:BAD:P(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)";

    // TASK_CREATE_OR_UPDATE, and TASK_LOGON_SERVICE_ACCOUNT for a task that runs as SYSTEM.
    private const int CreateOrUpdate = 6;
    private const int ServiceAccountLogon = 5;

    /// <summary>Makes the folder <paramref name="name"/> under the root of Task Scheduler's library, where it is not there.</summary>
    private static void MakeFolder(string name) => TaskSchedulerFolder.WithService(service =>
    {
        var root = TaskSchedulerFolder.Call(service, "GetFolder", @"\");
        try
        {
            TaskSchedulerFolder.Release(TaskSchedulerFolder.Call(root, "CreateFolder", name, FolderSddl));
        }
        catch (Exception ex) when (ex.HResult == unchecked((int)0x800700B7))
        {
        }
        finally
        {
            TaskSchedulerFolder.Release(root);
        }
        return true;
    });

    /// <summary>Registers the task <paramref name="taskName"/> in the folder <paramref name="name"/>, made first where it is not there.</summary>
    private static void Plant(string name, string taskName)
    {
        MakeFolder(name);
        TaskSchedulerFolder.WithService(service =>
        {
            var taskFolder = TaskSchedulerFolder.Call(service, "GetFolder", @"\" + name);
            try
            {
                TaskSchedulerFolder.Release(TaskSchedulerFolder.Call(
                    taskFolder, "RegisterTask", taskName, PlantedTaskXml, CreateOrUpdate, "SYSTEM", null, ServiceAccountLogon, null));
            }
            finally
            {
                TaskSchedulerFolder.Release(taskFolder);
            }
            return true;
        });
    }

    /// <summary>Deletes the test's folder under the root of Task Scheduler's library. A folder that is not there is not an error.</summary>
    private static void DeleteTestFolder(string name) => TaskSchedulerFolder.WithService(service =>
    {
        var root = TaskSchedulerFolder.Call(service, "GetFolder", @"\");
        try
        {
            TaskSchedulerFolder.Call(root, "DeleteFolder", name, 0);
        }
        catch (Exception ex) when (ex.HResult is unchecked((int)0x80070002) or unchecked((int)0x80070003))
        {
        }
        finally
        {
            TaskSchedulerFolder.Release(root);
        }
        return true;
    });
}
