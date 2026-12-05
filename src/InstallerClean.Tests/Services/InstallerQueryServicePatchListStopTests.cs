using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The machine-wide patch walk where the walk of every list at once stops at a row that did not
/// read. The patch lists are then walked one at a time: the per-machine list, then each
/// managed and unmanaged account's. A list that stops under an account whose keys with no code
/// are all accounted for is read one installation at a time, a patch an installation's
/// advertised key names that its own walk did not return counting as a patch with no program.
/// Anything else gives up the map, and every row the walk of every list at once returned must be
/// among the rows found one list at a time.
/// </summary>
public class InstallerQueryServicePatchListStopTests
{
    private const string MachineProgram = "{11111111-1111-1111-1111-111111111111}";
    private const string UserProgram = "{33333333-3333-3333-3333-333333333333}";
    private const string MachinePatch = "{66666666-6666-6666-6666-666666666666}";
    private const string UserPatch = "{77777777-7777-7777-7777-777777777777}";
    private const string AdvertisedOnly = "{88888888-8888-8888-8888-888888888888}";
    private const string Account = "S-1-5-21-100-200-300-1001";
    private const string Other = "S-1-5-21-100-200-300-1002";
    private const string LocalSystem = "S-1-5-18";
    private const string AllUsers = "S-1-1-0";
    private const uint BadConfiguration = 1610;
    private const uint MoreData = 234;
    private const uint AccessDenied = 5;

    // A per-machine program holding one patch, and a per-user program of Account holding
    // another. The walk of every list at once returns the machine row, then stops at the key
    // with no code under Account; Account's own unmanaged list stops at its first row.
    private static FakeMsiApi Machine(uint stop = MoreData)
    {
        var msi = new FakeMsiApi();
        msi.RouteAHolders.Add((MachinePatch, MachineProgram));
        msi.RouteAHolders.Add((UserPatch, UserProgram));
        msi.RouteAContexts[(UserPatch, UserProgram)] = (Account, MsiInstallContext.UserUnmanaged);
        msi.PatchCodes[MachineProgram] = [MachinePatch];
        msi.PatchCodes[UserProgram] = [UserPatch];
        msi.RouteAListFailFrom[(AllUsers, MsiInstallContext.All)] = (1, stop);
        msi.RouteAListFailFrom[(Account, MsiInstallContext.UserUnmanaged)] = (0, stop);
        return msi;
    }

    // Forty characters: too long to be a packed code.
    private const string NoCode = "ICTRIPZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";

    private static string Packed(string code) => InstallerQueryService.PackRegistryCode(code)!;

    // Each account's records: the system account's the per-machine program's key, Account's its
    // program's key and the key with no code, Other's the key with no code alone.
    private static FakeProductLists Lists(FakeMsiApi msi, params string[] unmanagedAccounts)
    {
        var lists = new FakeProductLists(msi);
        lists.AccountsInstead[MsiInstallContext.UserManaged] = [];
        lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = [.. unmanagedAccounts];
        lists.RecordNamesInstead[LocalSystem] = [Packed(MachineProgram), NoCode];
        lists.RecordNamesInstead[Account] = [Packed(UserProgram), NoCode];
        lists.RecordNamesInstead[Other] = [NoCode];
        return lists;
    }

    private static InstallerQueryService.PatchListsOneAtATime OneAtATime(FakeProductLists lists,
        params string[] accountedFor) =>
        new(lists,
            [(MachineProgram, null, MsiInstallContext.Machine), (UserProgram, Account, MsiInstallContext.UserUnmanaged)],
            accountedFor.ToDictionary(account => account, _ => 1, StringComparer.OrdinalIgnoreCase));

    private static InstallerQueryService.PatchHolderMap? Walk(FakeMsiApi msi,
        InstallerQueryService.PatchListsOneAtATime? oneAtATime, out int stopped) =>
        InstallerQueryService.EnumeratePatchHoldersAcrossAllProducts(msi, WalkRestarts.ReadsOnce,
            CancellationToken.None, oneAtATime, out stopped);

    private static bool Holds(InstallerQueryService.PatchHolderMap map, string patch, string product, string? sid,
        MsiInstallContext context) =>
        map.Named.TryGetValue(patch, out var holders)
        && holders.Any(h => h.ProductCode == product && h.Sid == sid && h.Context == context);

    [Fact]
    public void A_walk_of_every_list_that_reaches_its_end_is_the_map_and_no_list_is_walked_alone()
    {
        var msi = Machine();
        msi.RouteAListFailFrom.Clear();
        var lists = Lists(msi, Account);

        var map = Walk(msi, OneAtATime(lists, Account), out var stopped);

        Assert.NotNull(map);
        Assert.Equal(0, stopped);
        Assert.True(Holds(map!, UserPatch, UserProgram, Account, MsiInstallContext.UserUnmanaged));
        Assert.Empty(lists.AdvertisedAsked);
    }

    [Theory]
    [InlineData(MoreData)]
    [InlineData(BadConfiguration)]
    public void A_list_that_stops_under_an_account_whose_keys_are_accounted_for_is_read_one_installation_at_a_time(uint stop)
    {
        // The per-machine list ends and gives its row; Account's list stops at its first row and
        // is read through its one installation, whose own walk returns its patch.
        var msi = Machine(stop);
        var lists = Lists(msi, Account);

        var map = Walk(msi, OneAtATime(lists, Account), out var stopped);

        Assert.NotNull(map);
        Assert.Equal(1, stopped);
        Assert.True(Holds(map!, MachinePatch, MachineProgram, null, MsiInstallContext.Machine));
        Assert.True(Holds(map!, UserPatch, UserProgram, Account, MsiInstallContext.UserUnmanaged));
        Assert.Empty(map!.Unnamed);
        Assert.Equal(new[] { (MsiInstallContext.UserUnmanaged, (string?)Account, UserProgram) }, lists.AdvertisedAsked);
    }

    [Fact]
    public void A_patch_the_advertised_key_names_and_the_installations_walk_does_not_return_is_a_patch_with_no_program()
    {
        var msi = Machine();
        var lists = Lists(msi, Account);
        lists.AdvertisedInstead[(MsiInstallContext.UserUnmanaged, Account, UserProgram)] = [UserPatch, AdvertisedOnly];

        var map = Walk(msi, OneAtATime(lists, Account), out var stopped);

        Assert.NotNull(map);
        Assert.Equal(1, stopped);
        Assert.Equal(new[] { AdvertisedOnly }, map!.Unnamed);
        Assert.False(map.NamesEveryHolderOf([AdvertisedOnly]));
        Assert.True(map.NamesEveryHolderOf([UserPatch]));
    }

    [Fact]
    public void An_advertised_key_that_will_not_read_gives_up_the_map()
    {
        var msi = Machine();
        var lists = Lists(msi, Account);
        lists.AdvertisedInstead[(MsiInstallContext.UserUnmanaged, Account, UserProgram)] = null;

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(1, stopped);
    }

    [Fact]
    public void An_installations_own_walk_that_does_not_end_gives_up_the_map()
    {
        var msi = Machine();
        msi.PatchRowsFailFrom[UserProgram] = 0;
        var lists = Lists(msi, Account);

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(1, stopped);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_list_that_stops_under_an_account_not_accounted_for_gives_up_the_map(bool anotherAccountIs)
    {
        // Account's keys are not all accounted for; in the second case another account's are.
        var msi = Machine();
        var lists = Lists(msi, Account);

        Assert.Null(Walk(msi, OneAtATime(lists, anotherAccountIs ? new[] { Other } : Array.Empty<string>()), out var stopped));
        Assert.Equal(1, stopped);
        Assert.Empty(lists.AdvertisedAsked);
    }

    [Fact]
    public void A_key_under_the_account_with_a_code_the_scan_did_not_establish_gives_up_the_map()
    {
        // The account's records hold a program's key the scan established no installation of:
        // the list could hold its patches past the stop.
        var msi = Machine();
        var lists = Lists(msi, Account);
        lists.RecordNamesInstead[Account] = [Packed(UserProgram), Packed(AdvertisedOnly), NoCode];

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(1, stopped);
        Assert.Empty(lists.AdvertisedAsked);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void Keys_with_no_code_other_than_those_the_scan_counted_give_up_the_map(int keysWithNoCode)
    {
        var msi = Machine();
        var lists = Lists(msi, Account);
        lists.RecordNamesInstead[Account] = [Packed(UserProgram), .. Enumerable.Repeat(NoCode, keysWithNoCode)];

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out _));
    }

    [Fact]
    public void An_accounts_records_that_will_not_read_give_up_the_map()
    {
        var msi = Machine();
        var lists = Lists(msi, Account);
        lists.RecordNamesInstead[Account] = null;

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out _));
    }

    [Fact]
    public void With_nothing_to_walk_the_lists_with_a_stop_gives_up_the_map()
    {
        Assert.Null(Walk(Machine(), null, out var stopped));
        Assert.Equal(1, stopped);
    }

    [Fact]
    public void Accounts_that_will_not_read_give_up_the_map()
    {
        var msi = Machine();
        var lists = Lists(msi, Account);
        lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = null;

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(1, stopped);
    }

    [Fact]
    public void A_walk_of_every_list_refused_access_is_not_walked_one_list_at_a_time()
    {
        var msi = Machine();
        msi.RouteAListFailFrom[(AllUsers, MsiInstallContext.All)] = (0, AccessDenied);
        var lists = Lists(msi, Account);

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(0, stopped);
        Assert.Empty(lists.AdvertisedAsked);
    }

    [Fact]
    public void A_list_walked_alone_that_is_refused_access_gives_up_the_map()
    {
        var msi = Machine();
        msi.RouteAListFailFrom[(Account, MsiInstallContext.UserUnmanaged)] = (0, AccessDenied);
        var lists = Lists(msi, Account);

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out _));
        Assert.Empty(lists.AdvertisedAsked);
    }

    [Fact]
    public void Where_no_list_walked_alone_stops_the_map_is_given_up()
    {
        // The walk of every list stops, and every list walked alone reaches its end: the row it
        // stopped at is in a list no account read here holds.
        var msi = Machine();
        msi.RouteAListFailFrom.Remove((Account, MsiInstallContext.UserUnmanaged));
        var lists = Lists(msi, Account);

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(1, stopped);
    }

    [Fact]
    public void A_row_of_the_walk_of_every_list_found_in_no_list_walked_alone_gives_up_the_map()
    {
        // The walk of every list returns, before it stops, a row of Other's, whose list is not
        // among the accounts read.
        var msi = Machine();
        msi.RouteAHolders.Insert(0, (MachinePatch, UserProgram));
        msi.RouteAContexts[(MachinePatch, UserProgram)] = (Other, MsiInstallContext.UserUnmanaged);
        msi.RouteAListFailFrom[(AllUsers, MsiInstallContext.All)] = (2, MoreData);
        var lists = Lists(msi, Account);

        Assert.Null(Walk(msi, OneAtATime(lists, Account), out var stopped));
        Assert.Equal(1, stopped);
    }

    [Fact]
    public void The_per_machine_list_stopping_under_a_system_key_accounted_for_is_read_one_installation_at_a_time()
    {
        var msi = Machine();
        msi.RouteAListFailFrom.Clear();
        msi.RouteAListFailFrom[(AllUsers, MsiInstallContext.All)] = (0, MoreData);
        msi.RouteAListFailFrom[(null, MsiInstallContext.Machine)] = (0, MoreData);
        var lists = Lists(msi, Account);

        var map = Walk(msi, OneAtATime(lists, LocalSystem), out var stopped);

        Assert.NotNull(map);
        Assert.Equal(1, stopped);
        Assert.True(Holds(map!, MachinePatch, MachineProgram, null, MsiInstallContext.Machine));
        Assert.True(Holds(map!, UserPatch, UserProgram, Account, MsiInstallContext.UserUnmanaged));
        Assert.Equal(new[] { (MsiInstallContext.Machine, (string?)null, MachineProgram) }, lists.AdvertisedAsked);
    }

    [Fact]
    public void Two_lists_that_stop_are_both_counted()
    {
        var msi = Machine();
        msi.RouteAListFailFrom[(Other, MsiInstallContext.UserUnmanaged)] = (0, MoreData);
        var lists = Lists(msi, Account, Other);

        var map = Walk(msi, OneAtATime(lists, Account, Other), out var stopped);

        Assert.NotNull(map);
        Assert.Equal(2, stopped);
    }
}
