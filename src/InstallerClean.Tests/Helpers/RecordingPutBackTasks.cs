using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// An <see cref="IPutBackTasks"/> that keeps no task and records each call, into its own list
/// or one a test shares with another recorder so that the order between them shows.
/// </summary>
internal sealed class RecordingPutBackTasks(List<string>? steps = null) : IPutBackTasks
{
    /// <summary>Each call as "make" or "remove" with its batch, or "remove-stale" or "keep-for-uninstall", in order.</summary>
    public List<string> Steps { get; } = steps ?? [];

    /// <summary>The Installer folder each call named, in order.</summary>
    public List<string> Folders { get; } = [];

    /// <summary>What <see cref="Make"/> answers.</summary>
    public PutBackTaskMade Answer { get; set; } = new(PutBackTaskOutcome.MadePowerShell);

    /// <summary>The Installer folder the tasks run against; a call naming another asks for nothing.</summary>
    public string InstallerFolder { get; set; } = @"C:\Windows\Installer";

    /// <summary>Runs on each Make, before it answers: where a test looks at the state the batch is in.</summary>
    public Action<string>? OnMake { get; set; }

    /// <summary>Runs on each Remove, before it returns.</summary>
    public Action<string>? OnRemove { get; set; }

    public List<string> Made => Steps.Where(s => s.StartsWith("make ", StringComparison.Ordinal)).ToList();

    public List<string> Removed => Steps.Where(s => s.StartsWith("remove ", StringComparison.Ordinal)).ToList();

    /// <summary>Each Installer folder <see cref="BeginJudging"/> was given, in order; it begins nothing.</summary>
    public List<string> Begun { get; } = [];

    public PutBackJudgement? BeginJudging(string installerFolder)
    {
        Begun.Add(installerFolder);
        return null;
    }

    public PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null)
    {
        Steps.Add("make " + batch);
        Folders.Add(installerFolder);
        OnMake?.Invoke(batch);
        return string.Equals(installerFolder, InstallerFolder, StringComparison.OrdinalIgnoreCase)
            ? Answer
            : new PutBackTaskMade(PutBackTaskOutcome.NotAsked);
    }

    public void Remove(string installerFolder, string batch)
    {
        Steps.Add("remove " + batch);
        Folders.Add(installerFolder);
        OnRemove?.Invoke(batch);
    }

    public void RemoveStale(string installerFolder) => Steps.Add("remove-stale");

    /// <summary>What <see cref="KeepForUninstall"/> answers.</summary>
    public bool KeepAnswer { get; set; } = true;

    /// <summary>The batches each <see cref="KeepForUninstall"/> call was given, in order.</summary>
    public List<IReadOnlyCollection<string>> Kept { get; } = [];

    /// <summary>The <c>holdsLock</c> each <see cref="KeepForUninstall"/> call was given, in order.</summary>
    public List<bool> HeldLock { get; } = [];

    public bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false)
    {
        Steps.Add("keep-for-uninstall");
        Folders.Add(installerFolder);
        Kept.Add(batchesWithFilesLeft.ToList());
        HeldLock.Add(holdsLock);
        return KeepAnswer;
    }
}
