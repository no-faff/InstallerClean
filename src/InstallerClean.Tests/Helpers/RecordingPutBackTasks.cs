using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// An <see cref="IPutBackTasks"/> that removes no task and records each call, into its own list
/// or one a test shares with another recorder so that the order between them shows.
/// </summary>
internal sealed class RecordingPutBackTasks(List<string>? steps = null) : IPutBackTasks
{
    /// <summary>Each call as "remove-stale" or "remove-all-for-uninstall", in order.</summary>
    public List<string> Steps { get; } = steps ?? [];

    /// <summary>The Installer folder each <see cref="RemoveStale"/> call named, in order.</summary>
    public List<string> Folders { get; } = [];

    /// <summary>The <c>holdsLock</c> each <see cref="RemoveAllForUninstall"/> call was given, in order.</summary>
    public List<bool> HeldLock { get; } = [];

    public void RemoveStale(string installerFolder)
    {
        Steps.Add("remove-stale");
        Folders.Add(installerFolder);
    }

    public void RemoveAllForUninstall(bool holdsLock)
    {
        Steps.Add("remove-all-for-uninstall");
        HeldLock.Add(holdsLock);
    }
}
