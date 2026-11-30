using System.Security.AccessControl;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The two parts of the put-back tasks that ask Windows itself: whether a batch's folder is
/// gone (<see cref="PutBackTasks.FolderIsGone"/>) and the app's folder in Task Scheduler
/// (<see cref="TaskSchedulerFolder"/>), the latter on folders of the tests' own names, in
/// which the tests register tasks and which each test deletes when it ends.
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

            Assert.Empty(folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(taskName);
            DeleteTestFolder(name);
        }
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

    private static void MakeFolder(string name, string sddl) => TaskSchedulerFolder.WithService(service =>
    {
        var root = TaskSchedulerFolder.Call(service, "GetFolder", @"\");
        try
        {
            TaskSchedulerFolder.Release(TaskSchedulerFolder.Call(root, "CreateFolder", name, sddl));
        }
        finally
        {
            TaskSchedulerFolder.Release(root);
        }
        return true;
    });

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
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void An_empty_task_folder_owned_by_the_Administrators_group_that_lets_Authenticated_Users_change_it_is_made_again_and_the_task_registered()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            MakeFolder(name, "O:BAD:(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)(A;OICI;FA;;;AU)");

            folder.Register(taskName, PutBackTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

            Assert.Contains(taskName, folder.TaskNames()!);
            var folderSddl = DescriptorOfFolder(name);
            Assert.True(
                PutBackTaskTarget.OnlyAdministratorsCanChange(new RawSecurityDescriptor(folderSddl), PutBackTaskTarget.Role.ExeFolder),
                "The folder's descriptor was " + folderSddl);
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
        var folder = new TaskSchedulerFolder("InstallerClean-tests-" + Guid.NewGuid().ToString("N"));

        Assert.True(folder.DeleteFolderIfEmpty());
    }

    [AdministratorFact]
    public void Deleting_an_empty_task_folder_answers_true_and_the_folder_is_gone()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var folder = new TaskSchedulerFolder(name);
        try
        {
            MakeFolder(name, TaskSchedulerFolder.Protected);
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
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        try
        {
            folder.Register(taskName, PutBackTaskDefinition.Xml(@"C:\Windows\System32\whoami.exe", DateTime.Now));

            Assert.False(folder.DeleteFolderIfEmpty());

            Assert.Contains(taskName, folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(taskName);
            DeleteTestFolder(name);
        }
    }

    private const string TaskExe = @"C:\Windows\System32\whoami.exe";
    private const string LooseTaskSddl = "D:(A;;FA;;;SY)(A;;FA;;;BA)(A;;FA;;;AU)";

    /// <summary>The SDDL that makes a folder owned by the test's own account, which is neither SYSTEM nor the Administrators group.</summary>
    private static string OwnedByTheTestAccount()
    {
        // A CI runner's account is a member of the Administrators group but is not the group, so
        // the owner set here is outside SYSTEM and Administrators.
        var self = System.Security.Principal.WindowsIdentity.GetCurrent().User!;
        Assert.False(
            self.IsWellKnown(System.Security.Principal.WellKnownSidType.BuiltinAdministratorsSid)
            || self.IsWellKnown(System.Security.Principal.WellKnownSidType.LocalSystemSid),
            "The test's account is SYSTEM or the Administrators group, so its folder would be set, not refused.");
        return "O:" + self.Value + "D:(A;OICI;FA;;;SY)(A;OICI;FA;;;BA)(A;OICI;FA;;;AU)";
    }

    /// <summary>Registers a task straight through Task Scheduler, in the folder at <paramref name="folderPath"/> (the root, or a folder under it).</summary>
    private static void RegisterPlanted(string folderPath, string taskName, string sddl) => TaskSchedulerFolder.WithService(service =>
    {
        var taskFolder = TaskSchedulerFolder.Call(service, "GetFolder", folderPath);
        try
        {
            TaskSchedulerFolder.Release(TaskSchedulerFolder.Call(
                taskFolder, "RegisterTask", taskName, PutBackTaskDefinition.Xml(TaskExe, DateTime.Now), 6, "SYSTEM", null, 5, sddl));
        }
        finally
        {
            TaskSchedulerFolder.Release(taskFolder);
        }
        return true;
    });

    [AdministratorFact]
    public void An_empty_task_folder_owned_by_another_account_is_made_again_and_the_task_registered()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var folder = new TaskSchedulerFolder(name);
        var made = OwnedByTheTestAccount();
        try
        {
            MakeFolder(name, made);

            folder.Register(taskName, PutBackTaskDefinition.Xml(TaskExe, DateTime.Now));

            Assert.Contains(taskName, folder.TaskNames()!);
            var folderSddl = DescriptorOfFolder(name);
            var descriptor = new RawSecurityDescriptor(folderSddl);
            Assert.True(
                PutBackTaskTarget.OnlyAdministratorsCanChange(descriptor, PutBackTaskTarget.Role.ExeFolder),
                "The folder's descriptor was " + folderSddl);
            Assert.True(
                descriptor.Owner!.IsWellKnown(System.Security.Principal.WellKnownSidType.BuiltinAdministratorsSid),
                "The folder's owner was " + descriptor.Owner + ", in " + folderSddl);
        }
        finally
        {
            folder.DeleteTask(taskName);
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void A_task_folder_owned_by_another_account_holding_a_task_others_can_change_makes_Register_throw_and_registers_nothing()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var plantedName = "Planted " + Guid.NewGuid().ToString("N");
        var folder = new TaskSchedulerFolder(name);
        var made = OwnedByTheTestAccount();
        try
        {
            MakeFolder(name, made);
            RegisterPlanted(@"\" + name, plantedName, LooseTaskSddl);

            Assert.Throws<TaskFolderRefusedException>(
                () => folder.Register(taskName, PutBackTaskDefinition.Xml(TaskExe, DateTime.Now)));

            Assert.DoesNotContain(taskName, folder.TaskNames()!);
        }
        finally
        {
            folder.DeleteTask(taskName);
            folder.DeleteTask(plantedName);
            DeleteTestFolder(name);
        }
    }

    [AdministratorFact]
    public void A_task_folder_Task_Scheduler_made_itself_while_registering_a_task_is_given_its_owner_and_permissions_and_used()
    {
        var name = "InstallerClean-tests-" + Guid.NewGuid().ToString("N");
        var taskName = PutBackTaskNames.For(Guid.NewGuid().ToString("N"));
        var plantedName = "Planted " + Guid.NewGuid().ToString("N");
        var folder = new TaskSchedulerFolder(name);
        try
        {
            // Registering into a path whose folder is not there makes the folder, with the root's permissions.
            RegisterPlanted(@"\", @"\" + name + @"\" + plantedName, TaskSchedulerFolder.Protected);
            var before = DescriptorOfFolder(name);
            var fitBefore = PutBackTaskTarget.OnlyAdministratorsCanChange(new RawSecurityDescriptor(before), PutBackTaskTarget.Role.ExeFolder);

            folder.Register(taskName, PutBackTaskDefinition.Xml(TaskExe, DateTime.Now));

            var names = folder.TaskNames()!;
            Assert.Contains(taskName, names);
            Assert.Contains(plantedName, names);
            var after = DescriptorOfFolder(name);
            Assert.True(
                PutBackTaskTarget.OnlyAdministratorsCanChange(new RawSecurityDescriptor(after), PutBackTaskTarget.Role.ExeFolder),
                "The folder's descriptor was " + after + " (before Register it " + (fitBefore ? "already fitted: " : "did not fit: ") + before + ")");
        }
        finally
        {
            folder.DeleteTask(taskName);
            folder.DeleteTask(plantedName);
            DeleteTestFolder(name);
        }
    }
}
