using System.Runtime.InteropServices;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// Which put-back tasks <see cref="PutBackTasks.RemoveStale"/> and
/// <see cref="PutBackTasks.RemoveAllForUninstall"/> remove, and when they delete the tasks'
/// folder, against a folder in Task Scheduler that holds the tasks each test names and a batch
/// folder check that answers which of their folders are gone. What Task Scheduler does on a
/// real PC is the subject of <c>PutBackTasksIntegrationTests</c>.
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

    private bool _lockHeldByThisProcess = true;

    private PutBackTasks Tasks(string? lockName = null) =>
        new(_folder, Installer, path =>
        {
            _asked.Add(path);
            return _gone.Contains(path);
        }, () => _lockHeldByThisProcess, lockName ?? LockName());

    private static string LockName() => $@"Local\InstallerClean_PutBackTasksTest_{Guid.NewGuid():N}";

    private void RemoveStale(string installerFolder = Installer) => Tasks().RemoveStale(installerFolder);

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

    [Fact]
    public void RemoveStale_deletes_the_task_folder_where_this_process_holds_the_lock_and_no_task_is_left()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));

        RemoveStale();

        Assert.Equal(1, _folder.FolderDeletes);
        Assert.Empty(_folder.Tasks);
    }

    [Fact]
    public void RemoveStale_leaves_the_task_folder_where_another_process_holds_the_lock()
    {
        _lockHeldByThisProcess = false;
        var name = LockName();
        using var held = new LockHeldOnAnotherThread(name);

        Tasks(name).RemoveStale(Installer);

        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveStale_still_deletes_a_stale_task_where_another_process_holds_the_lock()
    {
        _lockHeldByThisProcess = false;
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _gone.Add(Folder(BatchA));
        var name = LockName();
        using var held = new LockHeldOnAnotherThread(name);

        Tasks(name).RemoveStale(Installer);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveStale_takes_the_lock_where_it_is_free_deletes_the_task_folder_and_lets_the_lock_go()
    {
        _lockHeldByThisProcess = false;
        var name = LockName();

        Tasks(name).RemoveStale(Installer);

        Assert.Equal(1, _folder.FolderDeletes);
        // A mutex is re-entrant for the thread holding it, so another thread asks.
        Assert.True(OnOtherThread(() =>
        {
            using var second = new InstanceLock(name);
            var took = second.TryTake();
            if (took) second.Release();
            return took;
        }));
    }

    [Fact]
    public void RemoveStale_does_not_ask_for_the_lock_where_this_process_holds_it()
    {
        var name = LockName();
        using var held = new LockHeldOnAnotherThread(name);

        Tasks(name).RemoveStale(Installer);

        Assert.Equal(1, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveStale_for_another_installer_folder_deletes_no_task_folder()
    {
        RemoveStale(@"D:\Elsewhere");

        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveStale_where_the_tasks_cannot_be_read_deletes_no_task_folder()
    {
        _folder.TaskNamesThrows = new InvalidOperationException("a property read as null");

        RemoveStale();

        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveAllForUninstall_deletes_every_put_back_task_whatever_its_batch_folder_and_asks_about_none()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _gone.Add(Folder(BatchA));

        Tasks().RemoveAllForUninstall(holdsLock: false);

        Assert.Equal([PutBackTaskNames.For(BatchA), PutBackTaskNames.For(BatchB)], _folder.Calls);
        Assert.Empty(_folder.Tasks);
        Assert.Empty(_asked);
    }

    [Fact]
    public void RemoveAllForUninstall_never_deletes_a_task_that_is_not_named_as_a_put_back_task()
    {
        _folder.Tasks.Add("Something else");
        _folder.Tasks.Add("put back " + BatchA);
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        Tasks().RemoveAllForUninstall(holdsLock: true);

        Assert.Equal([PutBackTaskNames.For(BatchA)], _folder.Calls);
        Assert.Contains("Something else", _folder.Tasks);
        Assert.Contains("put back " + BatchA, _folder.Tasks);
    }

    [Fact]
    public void RemoveAllForUninstall_holding_the_lock_deletes_the_task_folder()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        Tasks().RemoveAllForUninstall(holdsLock: true);

        Assert.Equal(1, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveAllForUninstall_without_the_lock_deletes_no_task_folder()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));

        Tasks().RemoveAllForUninstall(holdsLock: false);

        Assert.Empty(_folder.Tasks);
        Assert.Equal(0, _folder.FolderDeletes);
    }

    [Fact]
    public void RemoveAllForUninstall_where_a_task_will_not_delete_writes_one_crash_log_entry_and_goes_on()
    {
        _folder.Tasks.Add(PutBackTaskNames.For(BatchA));
        _folder.Tasks.Add(PutBackTaskNames.For(BatchB));
        _folder.DeleteThrowsFor = PutBackTaskNames.For(BatchA);

        Tasks().RemoveAllForUninstall(holdsLock: true);

        Assert.Equal([PutBackTaskNames.For(BatchA), PutBackTaskNames.For(BatchB)], _folder.Calls);
        Assert.Equal(1, _folder.FolderDeletes);
        Assert.Contains(PutBackTaskNames.For(BatchA), TestCrashLog.OnlyEntry(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RemoveAllForUninstall_where_the_tasks_cannot_be_read_does_not_throw(bool notFromCom)
    {
        _folder.TaskNamesThrows = notFromCom
            ? new InvalidOperationException("a property read as null")
            : new COMException("Task Scheduler is not running", unchecked((int)0x80010108));

        Tasks().RemoveAllForUninstall(holdsLock: true);

        Assert.Empty(_folder.Calls);
    }

    [Fact]
    public void RemoveAllForUninstall_where_the_folder_is_not_there_touches_no_task()
    {
        _folder.Absent = true;

        Tasks().RemoveAllForUninstall(holdsLock: false);

        Assert.Empty(_folder.Calls);
    }

    private static T OnOtherThread<T>(Func<T> work)
    {
        T? result = default;
        var thread = new Thread(() => result = work());
        thread.Start();
        thread.Join();
        return result!;
    }

    /// <summary>Holds the mutex <paramref name="name"/> names on a thread of its own until it is disposed of, as another process would.</summary>
    private sealed class LockHeldOnAnotherThread : IDisposable
    {
        private readonly ManualResetEventSlim _taken = new();
        private readonly ManualResetEventSlim _letGo = new();
        private readonly Thread _thread;

        public LockHeldOnAnotherThread(string name)
        {
            _thread = new Thread(() =>
            {
                using var held = new InstanceLock(name);
                held.TryTake();
                _taken.Set();
                _letGo.Wait();
                held.Release();
            });
            _thread.Start();
            _taken.Wait();
        }

        public void Dispose()
        {
            _letGo.Set();
            _thread.Join();
        }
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

        /// <summary>How many times <see cref="DeleteFolderIfEmpty"/> was called.</summary>
        public int FolderDeletes { get; private set; }

        public bool DeleteFolderIfEmpty()
        {
            FolderDeletes++;
            return Absent || Tasks.Count == 0;
        }
    }
}
