using System.Runtime.InteropServices;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// Which put-back tasks <see cref="PutBackTasks.RemoveStale"/> removes, against a folder in
/// Task Scheduler that holds the tasks each test names and a batch folder check that answers
/// which of their folders are gone. What Task Scheduler does on a real PC is the subject of
/// <c>PutBackTasksIntegrationTests</c>.
/// </summary>
public sealed class PutBackTasksTests : IDisposable
{
    private const string Installer = @"C:\Windows\Installer";
    private const string BatchA = "0123456789abcdef0123456789abcdef";
    private const string BatchB = "FEDCBA9876543210FEDCBA9876543210";

    private readonly ScriptedTaskFolder _folder = new();
    private readonly HashSet<string> _gone = new(StringComparer.Ordinal);
    private readonly List<string> _asked = [];
    private readonly IDisposable _crashLog = TestCrashLog.OwnFolder();

    public void Dispose() => _crashLog.Dispose();

    private void RemoveStale(string installerFolder = Installer) =>
        new PutBackTasks(_folder, Installer, path =>
        {
            _asked.Add(path);
            return _gone.Contains(path);
        }).RemoveStale(installerFolder);

    private static string Folder(string batch) => Installer + @"\" + InHandFolders.FolderName + @"\" + batch;

    [Fact]
    public void A_task_whose_batch_folder_is_gone_is_deleted_and_the_task_folder_is_left()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        RemoveStale();

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
    }

    [Fact]
    public void A_task_whose_batch_folder_is_there_stays_and_nothing_is_deleted()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        RemoveStale();

        Assert.Empty(_folder.Calls);
        Assert.Equal([Folder(BatchA)], _asked);
    }

    [Fact]
    public void Only_the_tasks_whose_batch_folder_is_gone_are_deleted()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchA));

        RemoveStale();

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
    }

    [Theory]
    [InlineData("Something else")]
    [InlineData("put back 0123456789abcdef0123456789abcdef")]
    [InlineData("Put back 0123456789abcdef0123456789abcde")]
    public void A_task_not_named_put_back_and_32_hex_digits_stays_without_its_folder_being_asked_about(string name)
    {
        _folder.Tasks.Add(name);

        RemoveStale();

        Assert.Empty(_folder.Calls);
        Assert.Empty(_asked);
    }

    [Fact]
    public void A_task_that_will_not_delete_leaves_the_others_deleted_and_does_not_throw()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchA));
        _gone.Add(Folder(BatchB));
        _folder.DeleteThrowsFor = PutBackTaskNames.For(BatchA);

        RemoveStale();

        Assert.Equal([PutBackTaskNames.For(BatchA), PutBackTaskNames.For(BatchB)], _folder.Calls);
    }

    [Fact]
    public void Every_task_stale_is_deleted_one_by_one_and_nothing_else_is_deleted()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchA));
        _gone.Add(Folder(BatchB));

        RemoveStale();

        Assert.Equal([PutBackTaskNames.For(BatchA), PutBackTaskNames.For(BatchB)], _folder.Calls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_folder_whose_tasks_cannot_be_read_does_not_throw(bool notFromCom)
    {
        _folder.TaskNamesThrows = notFromCom
            ? new InvalidOperationException("a property read as null")
            : new COMException("Task Scheduler is not running", unchecked((int)0x80010108));

        RemoveStale();

        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void A_folder_that_is_not_there_has_nothing_touched()
    {
        _folder.Absent = true;

        RemoveStale();

        Assert.Empty(_folder.Calls);
        Assert.Empty(_asked);
    }

    [Fact]
    public void A_folder_with_no_task_in_it_is_left()
    {
        RemoveStale();

        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void Another_folder_than_the_installer_folder_touches_nothing_not_even_the_task_names()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        RemoveStale(@"D:\Elsewhere");

        Assert.Equal(0, _folder.NameReads);
        Assert.Empty(_folder.Calls);
        Assert.Empty(_asked);
    }

    [Theory]
    [InlineData(@"C:\Windows\Installer\")]
    [InlineData(@"c:\windows\installer")]
    [InlineData(@"C:\WINDOWS\INSTALLER\")]
    public void The_installer_folder_with_a_trailing_backslash_or_in_another_case_still_counts(string spelling)
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        RemoveStale(spelling);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
    }

    [Fact]
    public void The_batch_folder_asked_about_is_the_installer_folders_temporary_folder_and_the_tasks_batch()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));

        RemoveStale();

        Assert.Equal([Installer + @"\InstallerClean-temp\" + BatchB], _asked);
    }

    [Fact]
    public void The_name_for_a_batch_is_read_back_as_that_batch()
    {
        var name = PutBackTaskNames.For(BatchA);

        Assert.Equal("Put back " + BatchA, name);
        Assert.True(PutBackTaskNames.TryReadBatch(name, out var batch));
        Assert.Equal(BatchA, batch);
    }

    [Fact]
    public void A_name_with_upper_case_hex_digits_is_read()
    {
        Assert.True(PutBackTaskNames.TryReadBatch(PutBackTaskNames.For(BatchB), out var batch));
        Assert.Equal(BatchB, batch);
    }

    [Theory]
    [InlineData("put back 0123456789abcdef0123456789abcdef")]
    [InlineData("PUT BACK 0123456789abcdef0123456789abcdef")]
    [InlineData("Put back 0123456789abcdef0123456789abcde")]
    [InlineData("Put back 0123456789abcdef0123456789abcdef0")]
    [InlineData("Put back 0123456789abcdef0123456789abcdeg")]
    [InlineData("Put back 0123456789abcdef0123456789abcde ")]
    [InlineData("Put back  123456789abcdef0123456789abcdef")]
    [InlineData("0123456789abcdef0123456789abcdef")]
    [InlineData("")]
    public void A_name_that_is_not_put_back_and_32_hex_digits_is_not_read(string name)
    {
        Assert.False(PutBackTaskNames.TryReadBatch(name, out var batch));
        Assert.Equal(string.Empty, batch);
    }

    // Make and Remove.

    private static readonly DateTime Now = new(2026, 11, 30, 9, 15, 0, DateTimeKind.Local);
    private const string ExePath = @"C:\Program Files\InstallerClean\installerclean-cli.exe";

    private PutBackTasks Tasks(PutBackTaskTarget.Target? target = null) =>
        new(_folder, Installer, _ => false,
            () => target ?? new PutBackTaskTarget.Target(ExePath, PutBackTaskTargetRefusal.None), () => Now);

    [Fact]
    public void Make_for_another_folder_asks_for_no_task_and_registers_nothing()
    {
        var made = Tasks().Make(@"D:\Somewhere\Installer", BatchA);

        Assert.Equal(PutBackTaskOutcome.NotAsked, made.Outcome);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
    }

    private void ARefusalAnswers(PutBackTaskTargetRefusal refusal, PutBackTaskOutcome expected)
    {
        var made = Tasks(new PutBackTaskTarget.Target(null, refusal)).Make(Installer, BatchA);

        Assert.Equal(expected, made.Outcome);
        Assert.Null(made.WindowsError);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void Make_where_the_exe_is_writable_answers_ExeWritable_and_registers_nothing() =>
        ARefusalAnswers(PutBackTaskTargetRefusal.ExeWritable, PutBackTaskOutcome.ExeWritable);

    [Fact]
    public void Make_where_there_is_no_command_line_answers_NoCommandLine_and_registers_nothing() =>
        ARefusalAnswers(PutBackTaskTargetRefusal.NoCommandLine, PutBackTaskOutcome.NoCommandLine);

    [Fact]
    public void Make_where_the_command_line_is_not_on_the_Windows_volume_answers_NotOnWindowsVolume_and_registers_nothing() =>
        ARefusalAnswers(PutBackTaskTargetRefusal.NotOnWindowsVolume, PutBackTaskOutcome.NotOnWindowsVolume);

    [Fact]
    public void Make_with_a_target_registers_the_task_under_the_batchs_name_from_the_definition()
    {
        var made = Tasks().Make(Installer + @"\", BatchA);

        Assert.Equal(PutBackTaskOutcome.Made, made.Outcome);
        var (name, xml) = Assert.Single(_folder.Registered);
        Assert.Equal("Put back " + BatchA, name);
        Assert.Equal(PutBackTaskDefinition.Xml(ExePath, Now), xml);
    }

    [Fact]
    public void Make_that_Task_Scheduler_refuses_with_access_denied_answers_Failed_with_Windows_error_5_and_does_not_throw()
    {
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));

        var made = Tasks().Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Equal(5, made.WindowsError);
        Assert.Empty(_folder.Registered);
    }

    [Fact]
    public void Make_that_Task_Scheduler_refuses_with_an_HRESULT_outside_the_Win32_facility_answers_that_HRESULT()
    {
        const int invalidTask = unchecked((int)0x80041318);
        _folder.RegisterThrows = new COMException("The task XML is malformed", invalidTask);

        var made = Tasks().Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Equal(invalidTask, made.WindowsError);
    }

    [Fact]
    public void ErrorOf_answers_no_Windows_error_for_the_apps_own_refusal_of_its_task_folder()
    {
        Assert.Null(PutBackTasks.ErrorOf(new TaskFolderRefusedException("x")));
    }

    [Fact]
    public void Remove_deletes_only_the_batchs_task_and_leaves_the_task_folder_where_no_task_is_left()
    {
        Tasks().Remove(Installer, BatchA);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Equal(0, _folder.NameReads);
    }

    [Fact]
    public void Remove_deletes_only_its_own_task_where_another_task_is_left()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));

        Tasks().Remove(Installer, BatchA);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Equal(0, _folder.NameReads);
    }

    [Fact]
    public void Remove_deletes_its_task_and_nothing_else_where_the_folder_is_not_there_to_read()
    {
        _folder.Absent = true;

        Tasks().Remove(Installer, BatchA);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Equal(0, _folder.NameReads);
    }

    [Fact]
    public void Remove_for_another_folder_touches_nothing()
    {
        Tasks().Remove(@"D:\Somewhere\Installer", BatchA);

        Assert.Empty(_folder.Calls);
        Assert.Equal(0, _folder.NameReads);
    }

    [Fact]
    public void Remove_never_throws_where_the_task_will_not_delete()
    {
        _folder.DeleteThrowsFor = PutBackTaskNames.For(BatchA);

        Tasks().Remove(Installer, BatchA);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Equal(0, _folder.NameReads);
    }

    // Make where the command line may not be named in a task and Windows PowerShell may.

    private const string PowerShellPath = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";

    private PutBackTasks TasksWithPowerShell(
        PutBackTaskTarget.Target commandLine, PutBackTaskTarget.Target powerShell, Action? onPowerShellAsked = null) =>
        new(_folder, Installer, _ => false, () => commandLine, () => Now, () =>
        {
            onPowerShellAsked?.Invoke();
            return powerShell;
        });

    private static PutBackTaskTarget.Target Refused(PutBackTaskTargetRefusal refusal) => new(null, refusal);

    private static PutBackTaskTarget.Target PowerShellAllowed() => new(PowerShellPath, PutBackTaskTargetRefusal.None);

    [Theory]
    [InlineData((int)PutBackTaskTargetRefusal.ExeWritable)]
    [InlineData((int)PutBackTaskTargetRefusal.NoCommandLine)]
    [InlineData((int)PutBackTaskTargetRefusal.NotOnWindowsVolume)]
    public void Make_where_the_command_line_is_refused_and_PowerShell_is_allowed_answers_MadePowerShell_and_registers_the_PowerShell_task(
        int refusal)
    {
        var made = TasksWithPowerShell(Refused((PutBackTaskTargetRefusal)refusal), PowerShellAllowed()).Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.MadePowerShell, made.Outcome);
        Assert.Null(made.WindowsError);
        var (name, xml) = Assert.Single(_folder.Registered);
        Assert.Equal(PutBackTaskNames.For(BatchA), name);
        Assert.Contains(PowerShellPath, xml, StringComparison.Ordinal);
        Assert.Contains("-Command", xml, StringComparison.Ordinal);
        Assert.Equal(
            PutBackTaskDefinition.PowerShellXml(PowerShellPath, Installer, PutBackTaskNames.Folder, BatchA, Now), xml);
    }

    [Theory]
    [InlineData((int)PutBackTaskTargetRefusal.ExeWritable, PutBackTaskOutcome.ExeWritable)]
    [InlineData((int)PutBackTaskTargetRefusal.NoCommandLine, PutBackTaskOutcome.NoCommandLine)]
    [InlineData((int)PutBackTaskTargetRefusal.NotOnWindowsVolume, PutBackTaskOutcome.NotOnWindowsVolume)]
    public void Make_where_the_command_line_and_PowerShell_are_both_refused_answers_the_command_lines_refusal_and_registers_nothing(
        int refusal, PutBackTaskOutcome expected)
    {
        var made = TasksWithPowerShell(Refused((PutBackTaskTargetRefusal)refusal), Refused(PutBackTaskTargetRefusal.ExeWritable)).Make(Installer, BatchA);

        Assert.Equal(expected, made.Outcome);
        Assert.Null(made.WindowsError);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void Make_where_the_command_line_is_allowed_answers_Made_and_never_asks_about_PowerShell()
    {
        var asked = 0;
        var made = TasksWithPowerShell(
            new PutBackTaskTarget.Target(ExePath, PutBackTaskTargetRefusal.None), PowerShellAllowed(), () => asked++).Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Made, made.Outcome);
        Assert.Equal(0, asked);
        Assert.Equal(PutBackTaskDefinition.Xml(ExePath, Now), Assert.Single(_folder.Registered).Xml);
    }

    [Fact]
    public void Make_where_Task_Scheduler_refuses_the_PowerShell_task_answers_Failed_with_its_Windows_error()
    {
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));

        var made = TasksWithPowerShell(Refused(PutBackTaskTargetRefusal.ExeWritable), PowerShellAllowed()).Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Equal(5, made.WindowsError);
        Assert.Empty(_folder.Registered);
    }

    [Fact]
    public void Make_for_another_folder_does_not_ask_about_PowerShell()
    {
        var asked = 0;
        var made = TasksWithPowerShell(Refused(PutBackTaskTargetRefusal.ExeWritable), PowerShellAllowed(), () => asked++)
            .Make(@"D:\Somewhere\Installer", BatchA);

        Assert.Equal(PutBackTaskOutcome.NotAsked, made.Outcome);
        Assert.Equal(0, asked);
        Assert.Empty(_folder.Registered);
    }

    // What the crash log says where the command line may not be named in a task.

    private const string CommandLineBecause = @"'C:\Program Files\InstallerClean\helper.dll' in its folder lets someone other than SYSTEM change it";
    private const string PowerShellBecause = @"the folder 'C:\Windows\System32' above it lets someone other than SYSTEM change it";

    [Fact]
    public void Make_where_the_command_line_and_PowerShell_are_both_refused_writes_one_crash_log_entry_naming_both_reasons_and_the_batch_and_registers_nothing()
    {
        var made = TasksWithPowerShell(
            new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.ExeWritable, CommandLineBecause),
            new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.ExeWritable, PowerShellBecause)).Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.ExeWritable, made.Outcome);
        Assert.Empty(_folder.Registered);
        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(CommandLineBecause, entry, StringComparison.Ordinal);
        Assert.Contains(PowerShellBecause, entry, StringComparison.Ordinal);
        Assert.Contains(BatchA, entry, StringComparison.Ordinal);
    }

    [Fact]
    public void Make_where_both_are_refused_without_a_reason_writes_each_refusal_by_name()
    {
        TasksWithPowerShell(
            Refused(PutBackTaskTargetRefusal.NotOnWindowsVolume), Refused(PutBackTaskTargetRefusal.NoCommandLine)).Make(Installer, BatchA);

        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(nameof(PutBackTaskTargetRefusal.NotOnWindowsVolume), entry, StringComparison.Ordinal);
        Assert.Contains(nameof(PutBackTaskTargetRefusal.NoCommandLine), entry, StringComparison.Ordinal);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void Make_where_the_command_line_is_refused_and_PowerShell_is_allowed_writes_one_crash_log_entry_naming_the_reason_the_task_and_Windows_PowerShell()
    {
        var made = TasksWithPowerShell(
            new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.ExeWritable, CommandLineBecause),
            PowerShellAllowed()).Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.MadePowerShell, made.Outcome);
        Assert.Single(_folder.Registered);
        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(CommandLineBecause, entry, StringComparison.Ordinal);
        Assert.Contains("Windows PowerShell", entry, StringComparison.Ordinal);
        Assert.Contains(PutBackTaskNames.For(BatchA), entry, StringComparison.Ordinal);
        Assert.DoesNotContain(PowerShellBecause, entry, StringComparison.Ordinal);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void Make_where_the_command_line_is_refused_and_registering_the_PowerShell_task_throws_answers_Failed_and_writes_one_crash_log_entry_naming_the_reason()
    {
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));

        var made = TasksWithPowerShell(
            new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.ExeWritable, CommandLineBecause),
            PowerShellAllowed()).Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Equal(5, made.WindowsError);
        Assert.Empty(_folder.Registered);
        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(CommandLineBecause, entry, StringComparison.Ordinal);
        Assert.Contains(PutBackTaskNames.For(BatchA), entry, StringComparison.Ordinal);
    }

    [Fact]
    public void Make_where_registering_the_command_lines_task_throws_writes_one_crash_log_entry_that_names_no_command_line_refusal()
    {
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));

        var made = Tasks().Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.DoesNotContain("may not be named in a task", TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    [Fact]
    public void Make_where_the_command_line_is_allowed_writes_no_crash_log_entry()
    {
        var made = Tasks().Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Made, made.Outcome);
        Assert.Empty(TestCrashLog.Entries());
    }

    [Fact]
    public void Make_for_another_folder_writes_no_crash_log_entry()
    {
        TasksWithPowerShell(Refused(PutBackTaskTargetRefusal.ExeWritable), Refused(PutBackTaskTargetRefusal.ExeWritable))
            .Make(@"D:\Somewhere\Installer", BatchA);

        Assert.Empty(TestCrashLog.Entries());
    }

    /// <summary>A folder in Task Scheduler holding the named tasks, recording what is deleted and in what order.</summary>
    private sealed class ScriptedTaskFolder : IPutBackTaskFolder
    {
        /// <summary>The task names in the folder.</summary>
        public List<string> Tasks { get; } = [];

        public bool Absent { get; set; }

        public Exception? TaskNamesThrows { get; set; }

        public string? DeleteThrowsFor { get; set; }

        /// <summary>How many times the task names were read.</summary>
        public int NameReads { get; private set; }

        /// <summary>Each task's name as it is deleted, in order.</summary>
        public List<string> Calls { get; } = [];

        public IReadOnlyList<string>? TaskNames()
        {
            NameReads++;
            if (TaskNamesThrows is { } thrown) throw thrown;
            return Absent ? null : Tasks;
        }

        public void DeleteTask(string name)
        {
            Calls.Add(name);
            if (name == DeleteThrowsFor) throw new COMException("Access is denied", unchecked((int)0x80070005));
        }

        /// <summary>Each task registered, by name, with its XML.</summary>
        public List<(string Name, string Xml)> Registered { get; } = [];

        public Exception? RegisterThrows { get; set; }

        public void Register(string name, string xml)
        {
            Calls.Add("register " + name);
            if (RegisterThrows is { } thrown) throw thrown;
            Registered.Add((name, xml));
            Tasks.Add(name);
        }
    }
}
