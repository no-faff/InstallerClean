using Microsoft.Win32;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// A throwaway key of a test's own in HKCU, under <c>Software\InstallerCleanTests</c> and named
/// by a GUID, so nothing needs elevation and two runs never share one. Disposing it removes
/// the key whole.
/// </summary>
/// <remarks>
/// The shared parent is removed as the run's AppDomain ends (<see cref="DomainEnd"/>), and
/// then only where it is empty. Removing it as each key is disposed would let it go between
/// another test's creating it and creating its own key under it, failing that test on this
/// one's tidy-up, so it stays for the whole run.
/// </remarks>
internal sealed class ScratchRegistryKey : IDisposable
{
    private const string Parent = @"Software\InstallerCleanTests";

    private static int _parentCleanUpRegistered;

    /// <summary>The key's path under HKCU.</summary>
    public string Path { get; } = $@"{Parent}\{Guid.NewGuid():N}";

    /// <summary>The key, opened for writing.</summary>
    public RegistryKey Key { get; }

    public ScratchRegistryKey()
    {
        if (Interlocked.Exchange(ref _parentCleanUpRegistered, 1) == 0)
            DomainEnd.Then(RemoveParentIfEmpty);

        Key = Registry.CurrentUser.CreateSubKey(Path, writable: true)
            ?? throw new InvalidOperationException($@"HKCU\{Path} could not be created.");
    }

    public void Dispose()
    {
        Key.Dispose();

        try { Registry.CurrentUser.DeleteSubKeyTree(Path, throwOnMissingSubKey: false); }
        catch (Exception) { /* the test's verdict must not turn on the tidy-up */ }
    }

    private static void RemoveParentIfEmpty()
    {
        bool empty;
        using (var parent = Registry.CurrentUser.OpenSubKey(Parent))
            empty = parent is not null && parent.SubKeyCount == 0 && parent.ValueCount == 0;
        if (empty) Registry.CurrentUser.DeleteSubKey(Parent, throwOnMissingSubKey: false);
    }
}
