using InstallerClean.Interop;
using InstallerClean.Services;

using Source = InstallerClean.Services.InstallerQueryService.AdvertisedPatchesSource;

namespace InstallerClean.Tests.Services;

/// <summary>
/// Where Windows Installer's patch list for an installation reads its applied patches,
/// beside the installation's <c>UserData</c> listing, for each account, context and
/// running account (<see cref="InstallerQueryService.AdvertisedPatchesSourceFor"/>).
/// </summary>
public class AdvertisedPatchesSourceTests
{
    private const string LocalSystem = "S-1-5-18";
    private const string Owner = "S-1-5-21-1111111111-2222222222-3333333333-1002";
    private const string Other = "S-1-5-21-1111111111-2222222222-3333333333-1001";

    [Theory]
    // Per machine: the machine's advertised key, whoever the process runs as.
    [InlineData(LocalSystem, MsiInstallContext.Machine, Owner, nameof(Source.Machine))]
    [InlineData(LocalSystem, MsiInstallContext.Machine, LocalSystem, nameof(Source.Machine))]
    [InlineData(LocalSystem, MsiInstallContext.Machine, null, nameof(Source.Machine))]
    [InlineData(Owner, MsiInstallContext.Machine, Owner, nameof(Source.Unestablished))]
    // Per user, unmanaged: the running account's own hive for its own program, nothing
    // more for another account's, the installation's account spelled in either case.
    [InlineData(Owner, MsiInstallContext.UserUnmanaged, Owner, nameof(Source.RunningAccountHive))]
    [InlineData("s-1-5-21-1111111111-2222222222-3333333333-1002", MsiInstallContext.UserUnmanaged, Owner, nameof(Source.RunningAccountHive))]
    [InlineData(Other, MsiInstallContext.UserUnmanaged, Owner, nameof(Source.None))]
    [InlineData(Owner, MsiInstallContext.UserUnmanaged, LocalSystem, nameof(Source.None))]
    // Not established: the local system's account per user, an unread running account,
    // a managed installation, no account.
    [InlineData(LocalSystem, MsiInstallContext.UserUnmanaged, Owner, nameof(Source.Unestablished))]
    [InlineData(LocalSystem, MsiInstallContext.UserUnmanaged, LocalSystem, nameof(Source.Unestablished))]
    [InlineData(Owner, MsiInstallContext.UserUnmanaged, null, nameof(Source.Unestablished))]
    [InlineData("s-1-5-21-1111111111-2222222222-3333333333-1002", MsiInstallContext.UserUnmanaged, "s-1-5-21-1111111111-2222222222-3333333333-1002", nameof(Source.Unestablished))]
    [InlineData(Owner, MsiInstallContext.Machine, LocalSystem, nameof(Source.Unestablished))]
    [InlineData(Owner, MsiInstallContext.UserManaged, Owner, nameof(Source.Unestablished))]
    [InlineData(Other, MsiInstallContext.UserManaged, Owner, nameof(Source.Unestablished))]
    [InlineData(null, MsiInstallContext.Machine, Owner, nameof(Source.Unestablished))]
    [InlineData(null, MsiInstallContext.UserUnmanaged, Owner, nameof(Source.Unestablished))]
    public void Each_installation_is_answered_from_the_keys_its_context_and_account_name(
        string? account, MsiInstallContext context, string? runningAccount, string expected) =>
        Assert.Equal(Enum.Parse<Source>(expected), InstallerQueryService.AdvertisedPatchesSourceFor(account, context, runningAccount));
}
