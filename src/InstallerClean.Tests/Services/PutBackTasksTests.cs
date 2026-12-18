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
    private const string PowerShellPath = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
    private const string PowerShellBecause = @"the folder 'C:\Windows\System32' above it lets someone other than SYSTEM change it";

    private PutBackTasks Tasks(PutBackTaskTarget.Target? powerShell = null, Action? onPowerShellAsked = null) =>
        new(_folder, Installer, _ => false, () => Now, () =>
        {
            onPowerShellAsked?.Invoke();
            return powerShell ?? PowerShellAllowed();
        });

    private static PutBackTaskTarget.Target Refused(PutBackTaskTargetRefusal refusal) => new(null, refusal);

    private static PutBackTaskTarget.Target PowerShellAllowed() => new(PowerShellPath, PutBackTaskTargetRefusal.None);

    [Fact]
    public void Make_for_another_folder_asks_for_no_task_registers_nothing_and_does_not_ask_about_PowerShell()
    {
        var asked = 0;
        var made = Tasks(onPowerShellAsked: () => asked++).Make(@"D:\Somewhere\Installer", BatchA);

        Assert.Equal(PutBackTaskOutcome.NotAsked, made.Outcome);
        Assert.Equal(0, asked);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
        Assert.Empty(TestCrashLog.Entries());
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void Make_registers_the_PowerShell_task_under_the_batchs_name_answers_MadePowerShell_and_writes_no_crash_log_entry()
    {
        var made = Tasks().Make(Installer + @"\", BatchA);

        Assert.Equal(PutBackTaskOutcome.MadePowerShell, made.Outcome);
        Assert.Null(made.WindowsError);
        var (name, xml) = Assert.Single(_folder.Registered);
        Assert.Equal("Put back " + BatchA, name);
        Assert.Equal(
            PutBackTaskDefinition.PowerShellXml(PowerShellPath, Installer, PutBackTaskNames.Folder, BatchA, Now), xml);
        Assert.Empty(TestCrashLog.Entries());
    }

    [Theory]
    [InlineData((int)PutBackTaskTargetRefusal.ExeWritable, PutBackTaskOutcome.PowerShellWritable)]
    [InlineData((int)PutBackTaskTargetRefusal.NoCommandLine, PutBackTaskOutcome.PowerShellMissing)]
    [InlineData((int)PutBackTaskTargetRefusal.NotOnWindowsVolume, PutBackTaskOutcome.NotOnWindowsVolume)]
    public void Make_where_PowerShell_is_refused_answers_its_refusal_and_registers_nothing(int refusal, PutBackTaskOutcome expected)
    {
        var made = Tasks(Refused((PutBackTaskTargetRefusal)refusal)).Make(Installer, BatchA);

        Assert.Equal(expected, made.Outcome);
        Assert.Null(made.WindowsError);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void Make_where_PowerShell_is_refused_writes_one_crash_log_entry_naming_the_reason_and_the_batch()
    {
        Tasks(new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.ExeWritable, PowerShellBecause)).Make(Installer, BatchA);

        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(PowerShellBecause, entry, StringComparison.Ordinal);
        Assert.Contains("Windows PowerShell", entry, StringComparison.Ordinal);
        Assert.Contains(InHandFolders.FolderName + @"\" + BatchA, entry, StringComparison.Ordinal);
    }

    [Fact]
    public void Make_where_PowerShell_is_refused_without_a_reason_writes_the_refusal_by_name()
    {
        Tasks(Refused(PutBackTaskTargetRefusal.NotOnWindowsVolume)).Make(Installer, BatchA);

        Assert.Contains(nameof(PutBackTaskTargetRefusal.NotOnWindowsVolume), TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void Make_that_Task_Scheduler_refuses_with_access_denied_answers_Failed_with_Windows_error_5_and_writes_one_crash_log_entry()
    {
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));

        var made = Tasks().Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Equal(5, made.WindowsError);
        Assert.Empty(_folder.Registered);
        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(PutBackTaskNames.For(BatchA), entry, StringComparison.Ordinal);
        Assert.DoesNotContain("may not be named in a task", entry, StringComparison.Ordinal);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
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
    public void Make_where_judging_PowerShell_throws_answers_a_refusal_that_threw_and_writes_one_crash_log_entry()
    {
        var tasks = new PutBackTasks(_folder, Installer, _ => false, () => Now,
            () => throw new UnauthorizedAccessException("the permissions would not read"));

        var made = tasks.Make(Installer, BatchA);

        Assert.Equal(PutBackTaskOutcome.PowerShellWritable, made.Outcome);
        Assert.Null(made.WindowsError);
        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.Unknown, PutBackTaskRefusedWhy.Threw, PutBackTaskRefusedFor.None),
            made.Refusal);
        Assert.Empty(_folder.Registered);
        Assert.Contains(BatchA, TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    [Fact]
    public void A_judgement_begun_for_a_batch_is_the_one_its_task_is_made_from_and_is_made_once()
    {
        var asked = 0;
        var tasks = Tasks(onPowerShellAsked: () => asked++);

        var begun = tasks.BeginJudging(Installer);
        var made = tasks.Make(Installer, BatchA, begun);

        Assert.NotNull(begun);
        Assert.Equal(PutBackTaskOutcome.MadePowerShell, made.Outcome);
        Assert.Equal(1, asked);
    }

    [Fact]
    public void Each_batch_is_judged_for_itself_and_never_from_an_earlier_batchs_judgement()
    {
        var asked = 0;
        var tasks = Tasks(onPowerShellAsked: () => asked++);

        var first = tasks.BeginJudging(Installer);
        tasks.Make(Installer, BatchA, first);
        var second = tasks.BeginJudging(Installer);
        tasks.Make(Installer, BatchB, second);
        // A task made with no judgement begun judges for itself.
        tasks.Make(Installer, BatchA);

        Assert.Equal(3, asked);
    }

    [Fact]
    public void A_judgement_older_than_the_bound_is_not_taken_and_the_task_is_judged_again()
    {
        var asked = 0;
        var tasks = Tasks(onPowerShellAsked: () => asked++);

        var stale = tasks.BeginJudging(Installer, () => PutBackJudgement.MostAge + TimeSpan.FromSeconds(1));
        tasks.Make(Installer, BatchA, stale);
        var fresh = tasks.BeginJudging(Installer, () => PutBackJudgement.MostAge);
        tasks.Make(Installer, BatchB, fresh);

        // The stale one was begun and then judged again at Make; the fresh one was taken as it was.
        Assert.Equal(3, asked);
    }

    [Fact]
    public void No_judgement_is_begun_for_a_folder_that_has_no_tasks()
    {
        var asked = 0;

        var begun = Tasks(onPowerShellAsked: () => asked++).BeginJudging(@"C:\Elsewhere");

        Assert.Null(begun);
        Assert.Equal(0, asked);
    }

    [Fact]
    public void A_judgement_begun_that_throws_is_a_refusal_that_threw_when_the_task_is_made()
    {
        var tasks = new PutBackTasks(_folder, Installer, _ => false, () => Now,
            () => throw new UnauthorizedAccessException("the permissions would not read"));

        var made = tasks.Make(Installer, BatchA, tasks.BeginJudging(Installer));

        Assert.Equal(PutBackTaskOutcome.PowerShellWritable, made.Outcome);
        Assert.Equal(PutBackTaskRefusedWhy.Threw, made.Refusal.Why);
        Assert.Empty(_folder.Registered);
    }

    [Fact]
    public void Make_carries_the_classes_of_a_refusal_on_permissions_and_none_where_it_is_not_one()
    {
        var why = new PutBackTaskRefusal(PutBackTaskRefusedAt.Gac, PutBackTaskRefusedWhy.Owner, PutBackTaskRefusedFor.Account);

        var writable = Tasks(new PutBackTaskTarget.Target(null, PutBackTaskTargetRefusal.ExeWritable, PowerShellBecause, why))
            .Make(Installer, BatchA);
        var missing = Tasks(Refused(PutBackTaskTargetRefusal.NoCommandLine)).Make(Installer, BatchA);

        Assert.Equal(why, writable.Refusal);
        Assert.Equal(default, missing.Refusal);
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

    // KeepForUninstall.

    private PutBackTasks TasksForUninstall(PutBackTaskTarget.Target powerShell, DateTime? now = null) =>
        new(_folder, Installer, path =>
        {
            _folder.Calls.Add("ask " + path);
            return _gone.Contains(path);
        }, () => now ?? Now, () => powerShell);

    private PutBackTaskTarget.Target PowerShellRefused() =>
        new(null, PutBackTaskTargetRefusal.ExeWritable, PowerShellBecause);

    [Fact]
    public void KeepForUninstall_holding_the_lock_with_no_batch_deletes_the_task_folder_where_empty_registers_nothing_and_answers_true()
    {
        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [], holdsLock: true);

        Assert.True(kept);
        Assert.Equal(1, _folder.FolderDeletes);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void KeepForUninstall_without_the_lock_deletes_no_folder_whatever_is_left_to_delete()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, []);

        Assert.True(kept);
        Assert.Empty(_folder.Tasks);
        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void KeepForUninstall_without_the_lock_and_with_no_task_deletes_no_folder()
    {
        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [], holdsLock: false);

        Assert.True(kept);
        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void KeepForUninstall_holding_the_lock_keeps_the_folder_where_a_task_is_made()
    {
        TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchA], holdsLock: true);

        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void KeepForUninstall_holding_the_lock_keeps_the_folder_where_a_file_is_left_and_no_task_can_be_made()
    {
        var kept = TasksForUninstall(PowerShellRefused()).KeepForUninstall(Installer, [BatchA], holdsLock: true);

        Assert.False(kept);
        Assert.Equal(0, _folder.FolderDeletes);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_registers_each_batchs_task_as_the_PowerShell_task_and_answers_true()
    {
        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchA, BatchB]);

        Assert.True(kept);
        Assert.Equal(0, _folder.FolderDeletes);
        Assert.Equal(2, _folder.Registered.Count);
        foreach (var batch in new[] { BatchA, BatchB })
        {
            var (name, xml) = Assert.Single(_folder.Registered, r => r.Name == PutBackTaskNames.For(batch));
            Assert.Contains(PowerShellPath, xml, StringComparison.Ordinal);
            Assert.Contains("-Command", xml, StringComparison.Ordinal);
            Assert.Equal(PutBackTaskDefinition.PowerShellXml(PowerShellPath, Installer, PutBackTaskNames.Folder, batch, Now), xml);
        }
        Assert.Empty(TestCrashLog.Entries());
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_makes_the_triggers_begin_a_day_before_the_time_it_is_given_and_end_thirty_days_after_it()
    {
        var madeAt = new DateTime(2027, 3, 5, 14, 30, 0, DateTimeKind.Local);

        TasksForUninstall(PowerShellAllowed(), madeAt).KeepForUninstall(Installer, [BatchA]);

        var xml = Assert.Single(_folder.Registered).Xml;
        Assert.Contains("<StartBoundary>2027-03-04T14:30:00</StartBoundary>", xml, StringComparison.Ordinal);
        Assert.Contains("<EndBoundary>2027-04-04T14:30:00</EndBoundary>", xml, StringComparison.Ordinal);
        Assert.DoesNotContain("2026-11", xml, StringComparison.Ordinal);
    }

    [Fact]
    public void KeepForUninstall_where_PowerShell_is_refused_registers_nothing_writes_one_crash_log_entry_and_answers_false()
    {
        var kept = TasksForUninstall(PowerShellRefused()).KeepForUninstall(Installer, [BatchA]);

        Assert.False(kept);
        Assert.Empty(_folder.Registered);
        Assert.Equal(0, _folder.FolderDeletes);
        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(PowerShellBecause, entry, StringComparison.Ordinal);
        Assert.Contains(InHandFolders.FolderName + @"\" + BatchA, entry, StringComparison.Ordinal);
    }

    [Fact]
    public void KeepForUninstall_where_PowerShell_is_refused_deletes_the_task_of_a_batch_with_a_file_left_and_answers_false()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        var kept = TasksForUninstall(PowerShellRefused()).KeepForUninstall(Installer, [BatchA]);

        Assert.False(kept);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Tasks);
        Assert.Equal(["ask " + Folder(BatchA), PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Equal(0, _folder.FolderDeletes);
        Assert.Contains(PowerShellBecause, TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    [Fact]
    public void KeepForUninstall_where_PowerShell_is_refused_deletes_the_task_of_a_batch_whose_folder_is_empty_and_answers_true()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        var kept = TasksForUninstall(PowerShellRefused()).KeepForUninstall(Installer, [], holdsLock: true);

        Assert.True(kept);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Tasks);
        Assert.Equal(1, _folder.FolderDeletes);
        var entry = TestCrashLog.OnlyEntry();
        Assert.Contains(PowerShellBecause, entry, StringComparison.Ordinal);
        Assert.Contains(InHandFolders.FolderName + @"\" + BatchA, entry, StringComparison.Ordinal);
    }

    [Fact]
    public void KeepForUninstall_where_PowerShell_is_refused_deletes_the_task_of_a_batch_whose_folder_is_gone_without_naming_it()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        var kept = TasksForUninstall(PowerShellRefused()).KeepForUninstall(Installer, []);

        Assert.True(kept);
        Assert.Empty(_folder.Tasks);
        Assert.Empty(TestCrashLog.Entries());
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_where_one_register_throws_still_registers_the_other_and_answers_false()
    {
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));
        _folder.RegisterThrowsFor = PutBackTaskNames.For(BatchA);

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchA, BatchB]);

        Assert.False(kept);
        Assert.Equal([PutBackTaskNames.For(BatchB)], _folder.Registered.Select(r => r.Name));
        Assert.Equal(
            ["ask " + Folder(BatchA), "register " + PutBackTaskNames.For(BatchA),
             "ask " + Folder(BatchB), "register " + PutBackTaskNames.For(BatchB), "ask " + Folder(BatchB)],
            _folder.Calls);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_deletes_the_task_of_a_batch_whose_folder_is_gone_and_registers_the_kept_batchs_task_afresh()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchA));

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchB]);

        Assert.True(kept);
        Assert.Equal(
            ["ask " + Folder(BatchA), PutBackTaskNames.For(BatchA), "ask " + Folder(BatchB), "register " + PutBackTaskNames.For(BatchB), "ask " + Folder(BatchB)],
            _folder.Calls);
        Assert.DoesNotContain(PutBackTaskNames.For(BatchA), _folder.Tasks);
        Assert.Equal([PutBackTaskNames.For(BatchB)], _folder.Registered.Select(r => r.Name));
        Assert.Equal(0, _folder.FolderDeletes);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_makes_again_as_the_PowerShell_task_the_task_of_a_batch_whose_folder_is_there_and_holds_no_file()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, []);

        Assert.True(kept);
        Assert.Equal(["ask " + Folder(BatchA), "register " + PutBackTaskNames.For(BatchA), "ask " + Folder(BatchA)], _folder.Calls);
        var (_, xml) = Assert.Single(_folder.Registered);
        Assert.Equal(PutBackTaskDefinition.PowerShellXml(PowerShellPath, Installer, PutBackTaskNames.Folder, BatchA, Now), xml);
        Assert.Equal(0, _folder.FolderDeletes);
        Assert.Empty(TestCrashLog.Entries());
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_asks_about_each_batch_folder_as_it_deals_with_that_batchs_task()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchB));

        TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, []);

        Assert.Equal(
            ["ask " + Folder(BatchA), "register " + PutBackTaskNames.For(BatchA), "ask " + Folder(BatchA), "ask " + Folder(BatchB), PutBackTaskNames.For(BatchB)],
            _folder.Calls);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_where_the_task_of_a_batch_whose_folder_holds_no_file_will_not_register_writes_it_to_the_crash_log_and_answers_true()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.RegisterThrows = new COMException("Access is denied", unchecked((int)0x80070005));
        _folder.RegisterThrowsFor = PutBackTaskNames.For(BatchA);

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchB]);

        Assert.True(kept);
        Assert.Equal([PutBackTaskNames.For(BatchB)], _folder.Registered.Select(r => r.Name));
        Assert.Contains(PutBackTaskNames.For(BatchA), TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_registers_a_batch_with_a_file_left_once_where_its_task_is_also_in_the_folder()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA.ToUpperInvariant()));

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchA]);

        Assert.True(kept);
        Assert.Single(_folder.Registered);
    }

    [Fact]
    public void KeepForUninstall_registers_nothing_for_a_batch_with_a_file_left_whose_folder_is_gone_by_then()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [BatchA]);

        Assert.True(kept);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Tasks);
        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void KeepForUninstall_where_judging_PowerShell_throws_deletes_every_task_and_answers_false_for_a_batch_with_a_file_left()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchB));
        var tasks = new PutBackTasks(_folder, Installer, path => _gone.Contains(path), () => Now,
            () => throw new UnauthorizedAccessException("the permissions would not read"));

        var kept = tasks.KeepForUninstall(Installer, [BatchA]);

        Assert.False(kept);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Tasks);
        Assert.Equal(0, _folder.FolderDeletes);
        Assert.Contains(TestCrashLog.Entries(), entry => entry.Contains("the permissions would not read", StringComparison.Ordinal));
    }

    // Builds the PowerShell task's XML, which reads resource strings and is not run under mono.
    [Fact]
    public void KeepForUninstall_deletes_again_the_task_it_made_where_the_batch_folder_went_between_its_check_and_the_register()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        var asks = 0;
        var tasks = new PutBackTasks(_folder, Installer, _ => ++asks > 1, () => Now, () => PowerShellAllowed());

        var kept = tasks.KeepForUninstall(Installer, []);

        Assert.True(kept);
        Assert.Equal(["register " + PutBackTaskNames.For(BatchA), PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Empty(_folder.Tasks);
    }

    [Fact]
    public void KeepForUninstall_never_deletes_a_task_that_is_not_named_as_a_put_back_task()
    {
        _folder.Tasks.Add("Something else");
        _folder.Tasks.Add("put back " + BatchA);
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, []);

        Assert.Equal(["ask " + Folder(BatchA), PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Contains("Something else", _folder.Tasks);
        Assert.Contains("put back " + BatchA, _folder.Tasks);
    }

    [Fact]
    public void KeepForUninstall_holding_the_lock_deletes_every_put_back_task_whose_batch_folder_is_gone_and_then_the_folder()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchA));
        _gone.Add(Folder(BatchB));

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [], holdsLock: true);

        Assert.True(kept);
        Assert.Equal(
            ["ask " + Folder(BatchA), PutBackTaskNames.For(BatchA), "ask " + Folder(BatchB), PutBackTaskNames.For(BatchB)],
            _folder.Calls);
        Assert.Empty(_folder.Tasks);
        Assert.Equal(1, _folder.FolderDeletes);
        Assert.Empty(_folder.Registered);
    }

    [Fact]
    public void KeepForUninstall_where_a_stale_task_will_not_delete_writes_one_crash_log_entry_and_goes_on()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));
        _folder.DeleteThrowsFor = PutBackTaskNames.For(BatchA);

        var kept = TasksForUninstall(PowerShellAllowed()).KeepForUninstall(Installer, [], holdsLock: true);

        Assert.True(kept);
        Assert.Equal(1, _folder.FolderDeletes);
        Assert.Contains(PutBackTaskNames.For(BatchA), TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void KeepForUninstall_for_another_installer_folder_does_nothing_and_answers_false(int batches)
    {
        var kept = TasksForUninstall(PowerShellAllowed())
            .KeepForUninstall(@"D:\Somewhere\Installer", batches == 0 ? [] : [BatchA]);

        Assert.False(kept);
        Assert.Equal(0, _folder.FolderDeletes);
        Assert.Empty(_folder.Registered);
        Assert.Empty(_folder.Calls);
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
            return Absent ? null : Tasks.ToList();
        }

        public void DeleteTask(string name)
        {
            Calls.Add(name);
            if (name == DeleteThrowsFor) throw new COMException("Access is denied", unchecked((int)0x80070005));
            Tasks.Remove(name);
        }

        /// <summary>Each task registered, by name, with its XML.</summary>
        public List<(string Name, string Xml)> Registered { get; } = [];

        public Exception? RegisterThrows { get; set; }

        /// <summary>Where set, only the register of this task name throws <see cref="RegisterThrows"/>.</summary>
        public string? RegisterThrowsFor { get; set; }

        /// <summary>How many times <see cref="DeleteFolderIfEmpty"/> was called.</summary>
        public int FolderDeletes { get; private set; }

        public bool DeleteFolderIfEmpty()
        {
            FolderDeletes++;
            return Absent || Tasks.Count == 0;
        }

        public void Register(string name, string xml)
        {
            Calls.Add("register " + name);
            if (RegisterThrows is { } thrown && (RegisterThrowsFor is null || RegisterThrowsFor == name)) throw thrown;
            Registered.Add((name, xml));
            // Task Scheduler's register replaces a task of the same name.
            if (!Tasks.Contains(name)) Tasks.Add(name);
        }
    }
}
