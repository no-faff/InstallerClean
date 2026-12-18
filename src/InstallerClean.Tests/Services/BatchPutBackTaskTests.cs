using System.Runtime.InteropServices;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// When <see cref="BatchPutBackTask"/> removes a batch's task: only where it was made and the
/// batch's folder went, and never while the batch is still undisposed and its folder still there.
/// </summary>
public sealed class BatchPutBackTaskTests
{
    private const string Installer = @"C:\Windows\Installer";
    private const string BatchName = "0123456789abcdef0123456789abcdef";

    private readonly RecordingPutBackTasks _tasks = new();

    private sealed class FakeBatch : IInHandBatch
    {
        /// <summary>Set by <see cref="Dispose"/> as the real batch does: true where the folder went.</summary>
        public bool FolderGoesOnDispose { get; set; } = true;

        public string Folder => Installer + @"\" + InHandFolders.FolderName + @"\" + BatchName;

        public string Name => BatchName;

        public bool FolderRemoved { get; set; }

        public bool Disposed { get; private set; }

        public FileHold Hold(string path) => throw new NotSupportedException();

        public CopySourceOpen OpenToCopy(string path) => throw new NotSupportedException();

        public RenameReach ReachOf(DestinationFolder destination, out int failureCode) => throw new NotSupportedException();

        public void Dispose()
        {
            Disposed = true;
            FolderRemoved = FolderGoesOnDispose;
        }
    }

    [Fact]
    public void The_judgement_begins_with_the_batch_task_and_before_its_task_is_made()
    {
        using var batchTask = new BatchPutBackTask(_tasks, Installer);

        Assert.Equal([Installer], _tasks.Begun);
        Assert.Empty(_tasks.Steps);
    }

    [Fact]
    public void A_judgement_that_will_not_begin_does_not_stop_the_batch_or_its_task()
    {
        using var batchTask = new BatchPutBackTask(new ThrowingPutBackTasks(null, null, onBegin: new InvalidOperationException("x")), Installer);

        Assert.Equal(PutBackTaskOutcome.MadePowerShell, batchTask.MakeFor(new FakeBatch()).Outcome);
    }

    [Fact]
    public void A_task_never_made_is_not_removed()
    {
        using (new BatchPutBackTask(_tasks, Installer))
        {
            // MakeFor is never called.
        }

        Assert.Empty(_tasks.Steps);
    }

    [Theory]
    [InlineData(PutBackTaskOutcome.NotAsked)]
    [InlineData(PutBackTaskOutcome.Failed)]
    [InlineData(PutBackTaskOutcome.PowerShellWritable)]
    [InlineData(PutBackTaskOutcome.PowerShellMissing)]
    [InlineData(PutBackTaskOutcome.NotOnWindowsVolume)]
    public void A_task_that_was_not_made_is_not_removed_though_the_folder_went(PutBackTaskOutcome outcome)
    {
        _tasks.Answer = new PutBackTaskMade(outcome);
        var batch = new FakeBatch { FolderRemoved = true };

        using (var task = new BatchPutBackTask(_tasks, Installer)) task.MakeFor(batch);

        Assert.Equal(["make " + BatchName], _tasks.Steps);
    }

    [Fact]
    public void A_task_made_is_removed_once_with_the_batchs_name_where_the_folder_went()
    {
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(_tasks, Installer);
        task.MakeFor(batch);

        batch.Dispose();
        task.Dispose();

        Assert.Equal(["make " + BatchName, "remove " + BatchName], _tasks.Steps);
        Assert.Equal([Installer, Installer], _tasks.Folders);
    }

    [Fact]
    public void A_PowerShell_task_made_is_removed_once_with_the_batchs_name_where_the_folder_went()
    {
        _tasks.Answer = new PutBackTaskMade(PutBackTaskOutcome.MadePowerShell);
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(_tasks, Installer);
        task.MakeFor(batch);

        batch.Dispose();
        task.Dispose();

        Assert.Equal(["make " + BatchName, "remove " + BatchName], _tasks.Steps);
        Assert.Equal([Installer, Installer], _tasks.Folders);
    }

    [Fact]
    public void A_PowerShell_task_made_stays_where_a_file_stayed_and_the_folder_did_not_go()
    {
        _tasks.Answer = new PutBackTaskMade(PutBackTaskOutcome.MadePowerShell);
        var batch = new FakeBatch { FolderGoesOnDispose = false };
        var task = new BatchPutBackTask(_tasks, Installer);
        task.MakeFor(batch);

        batch.Dispose();
        task.Dispose();

        Assert.Equal(["make " + BatchName], _tasks.Steps);
    }

    [Fact]
    public void A_task_made_stays_where_a_file_stayed_and_the_folder_did_not_go()
    {
        var batch = new FakeBatch { FolderGoesOnDispose = false };
        var task = new BatchPutBackTask(_tasks, Installer);
        task.MakeFor(batch);

        batch.Dispose();
        task.Dispose();

        Assert.Equal(["make " + BatchName], _tasks.Steps);
    }

    [Fact]
    public void The_task_is_never_removed_while_the_batchs_folder_is_still_there()
    {
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(_tasks, Installer);
        task.MakeFor(batch);

        // The wrong order: the task first, with the batch not yet disposed of.
        task.Dispose();
        Assert.False(batch.FolderRemoved);
        batch.Dispose();

        Assert.True(batch.FolderRemoved);
        Assert.Equal(["make " + BatchName], _tasks.Steps);
    }

    // An IPutBackTasks whose Make or Remove throws what a test gives it.
    private sealed class ThrowingPutBackTasks(Exception? onMake, Exception? onRemove, Exception? onBegin = null) : IPutBackTasks
    {
        public int Removes { get; private set; }

        public PutBackJudgement? BeginJudging(string installerFolder) => onBegin is null ? null : throw onBegin;

        public PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null) =>
            onMake is null ? new PutBackTaskMade(PutBackTaskOutcome.MadePowerShell) : throw onMake;

        public void Remove(string installerFolder, string batch)
        {
            Removes++;
            if (onRemove is not null) throw onRemove;
        }

        public void RemoveStale(string installerFolder) { }

        public bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false) =>
            throw new NotSupportedException();
    }

    [Fact]
    public void A_Make_that_throws_an_access_denied_COM_error_answers_Failed_with_Windows_error_5_and_does_not_throw()
    {
        var tasks = new ThrowingPutBackTasks(new COMException("denied", unchecked((int)0x80070005)), null);
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(tasks, Installer);

        var made = task.MakeFor(batch);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Equal(5, made.WindowsError);
        Assert.Equal(made, task.Made);
    }

    [Fact]
    public void A_Make_that_throws_an_InvalidOperationException_answers_Failed_with_no_Windows_error_and_does_not_throw()
    {
        var tasks = new ThrowingPutBackTasks(new InvalidOperationException("no"), null);
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(tasks, Installer);

        var made = task.MakeFor(batch);

        Assert.Equal(PutBackTaskOutcome.Failed, made.Outcome);
        Assert.Null(made.WindowsError);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_Make_that_threw_leaves_nothing_to_remove_when_the_task_is_disposed_of(bool comError)
    {
        Exception thrown = comError ? new COMException("denied", unchecked((int)0x80070005)) : new InvalidOperationException("no");
        var tasks = new ThrowingPutBackTasks(thrown, null);
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(tasks, Installer);
        task.MakeFor(batch);

        batch.Dispose();
        task.Dispose();

        Assert.True(batch.FolderRemoved);
        Assert.Equal(0, tasks.Removes);
    }

    [Fact]
    public void A_Remove_that_throws_does_not_throw_out_of_Dispose()
    {
        var tasks = new ThrowingPutBackTasks(null, new COMException("denied", unchecked((int)0x80070005)));
        var batch = new FakeBatch();
        var task = new BatchPutBackTask(tasks, Installer);
        Assert.Equal(PutBackTaskOutcome.MadePowerShell, task.MakeFor(batch).Outcome);

        batch.Dispose();
        var thrown = Record.Exception(task.Dispose);

        Assert.Null(thrown);
        Assert.Equal(1, tasks.Removes);
    }
}
