using System.Security.AccessControl;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The two parts of the put-back tasks that ask Windows itself: whether a batch's folder is
/// gone (<see cref="PutBackTasks.FolderIsGone"/>) and the app's folder in Task Scheduler
/// (<see cref="TaskSchedulerFolder"/>), the latter on a folder of the test's own name that is
/// never made, so no task is created or removed.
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
    public void Deleting_a_task_or_the_folder_of_a_task_folder_never_made_does_not_throw()
    {
        var folder = new TaskSchedulerFolder("InstallerClean-tests-" + Guid.NewGuid().ToString("N"));

        folder.DeleteTask("Put back 0123456789abcdef0123456789abcdef");
        folder.DeleteFolderIfEmpty();

        Assert.Null(folder.TaskNames());
    }

    [AdministratorFact]
    public void A_registered_task_reads_back_with_both_triggers_as_SYSTEM_and_the_command_line_and_is_then_removed()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        const string exe = @"C:\Windows\System32\whoami.exe";
        var folder = new TaskSchedulerFolder(name);
        try
        {
            folder.Register(taskName, PutBackTaskDefinition.Xml(exe, DateTime.Now));

            Assert.Contains(taskName, folder.TaskNames()!);

            var xml = TaskSchedulerFolder.WithService(service =>
            {
                var taskFolder = TaskSchedulerFolder.Call(service, "GetFolder", @"\" + name);
                try
                {
                    var task = TaskSchedulerFolder.Call(taskFolder, "GetTask", taskName);
                    try
                    {
                        return (string)TaskSchedulerFolder.Get(task, "Xml");
                    }
                    finally
                    {
                        TaskSchedulerFolder.Release(task);
                    }
                }
                finally
                {
                    TaskSchedulerFolder.Release(taskFolder);
                }
            });

            var document = System.Xml.Linq.XDocument.Parse(xml);
            System.Xml.Linq.XElement One(string local) =>
                Assert.Single(document.Descendants().Where(e => e.Name.LocalName == local));
            One("BootTrigger");
            One("LogonTrigger");
            var user = One("UserId").Value;
            Assert.True(user is "S-1-5-18" or "SYSTEM", "UserId was " + user);
            Assert.Contains("whoami.exe", One("Command").Value, StringComparison.OrdinalIgnoreCase);
            Assert.Equal("/putback", One("Arguments").Value);

            folder.DeleteTask(taskName);
            folder.DeleteFolderIfEmpty();

            Assert.Null(folder.TaskNames());
        }
        finally
        {
            folder.DeleteTask(taskName);
            folder.DeleteFolderIfEmpty();
        }
    }

    private static string DescriptorOfFolder(string name) => TaskSchedulerFolder.WithService(service =>
    {
        var taskFolder = TaskSchedulerFolder.Call(service, "GetFolder", @"\" + name);
        try
        {
            return (string)TaskSchedulerFolder.Call(taskFolder, "GetSecurityDescriptor", 5);
        }
        finally
        {
            TaskSchedulerFolder.Release(taskFolder);
        }
    });

    private static string DescriptorOfTask(string name, string taskName) => TaskSchedulerFolder.WithService(service =>
    {
        var taskFolder = TaskSchedulerFolder.Call(service, "GetFolder", @"\" + name);
        try
        {
            var task = TaskSchedulerFolder.Call(taskFolder, "GetTask", taskName);
            try
            {
                return (string)TaskSchedulerFolder.Call(task, "GetSecurityDescriptor", 5);
            }
            finally
            {
                TaskSchedulerFolder.Release(task);
            }
        }
        finally
        {
            TaskSchedulerFolder.Release(taskFolder);
        }
    });

    [AdministratorFact]
    public void A_registered_task_and_the_folder_made_for_it_can_be_changed_only_by_administrators()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            folder.Register(taskName, PutBackTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

            var folderSddl = DescriptorOfFolder(name);
            var taskSddl = DescriptorOfTask(name, taskName);

            Assert.True(
                PutBackTaskTarget.OnlyAdministratorsCanChange(new RawSecurityDescriptor(folderSddl), PutBackTaskTarget.Role.ExeFolder),
                "The folder's descriptor was " + folderSddl);
            Assert.True(
                PutBackTaskTarget.OnlyAdministratorsCanChange(new RawSecurityDescriptor(taskSddl), PutBackTaskTarget.Role.ExeFolder),
                "The task's descriptor was " + taskSddl);
        }
        finally
        {
            folder.DeleteTask(taskName);
            folder.DeleteFolderIfEmpty();
        }
    }

    [AdministratorFact]
    public void A_task_folder_made_first_with_Authenticated_Users_allowed_full_control_makes_Register_throw_and_registers_nothing()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            TaskSchedulerFolder.WithService(service =>
            {
                var root = TaskSchedulerFolder.Call(service, "GetFolder", @"\");
                try
                {
                    TaskSchedulerFolder.Release(TaskSchedulerFolder.Call(
                        root, "CreateFolder", name, "D:(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)(A;OICI;FA;;;AU)"));
                }
                finally
                {
                    TaskSchedulerFolder.Release(root);
                }
                return true;
            });

            Assert.Throws<UnauthorizedAccessException>(
                () => folder.Register(taskName, PutBackTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now)));

            Assert.Empty(folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(taskName);
            folder.DeleteFolderIfEmpty();
        }
    }
}
