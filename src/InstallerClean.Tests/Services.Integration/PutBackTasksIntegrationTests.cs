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
}
