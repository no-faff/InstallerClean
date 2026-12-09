using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;

using AccountCode = InstallerClean.Services.InstallerQueryService.AccountCode;
using AdvertisedListKey = InstallerClean.Services.InstallerQueryService.AdvertisedListKey;
using AdvertisedPatchesSource = InstallerClean.Services.InstallerQueryService.AdvertisedPatchesSource;
using EstablishedPatchReach = InstallerClean.Services.InstallerQueryService.EstablishedPatchReach;
using RegistryPackageRecord = InstallerClean.Services.InstallerQueryService.RegistryPackageRecord;
using RegistryProductEntry = InstallerClean.Services.InstallerQueryService.RegistryProductEntry;

namespace InstallerClean.Tests.Services;

/// <summary>
/// What a program the product walk listed, and whose records came back short, does to the
/// superseded offer.
///
/// THE MACHINE, IN PLAIN WORDS. One program holds one superseded patch, which nothing else
/// on the machine can reach, so on its own the patch is offered. A second program is listed
/// beside it, and one of its reads fails: its package record, one of its patches' package
/// records, or its patch list, which returns what it can and is then abandoned. The
/// registry fallback is handed in finished, holding whatever records and listings a test
/// gives it. The second program is per machine, or per user under one user's account.
///
/// WHERE ITS OWN ACCOUNT'S REGISTRY HOLDS WHAT THE FAILED READ WOULD HAVE RETURNED, the
/// program is asked about each superseded patch by name and its records are read against
/// each file, and nothing is held back on the whole machine for it. Anywhere else, every
/// superseded patch is.
/// </summary>
public class InstallerQueryServiceShortProgramTests
{
    private const uint BadConfiguration = 1610;
    private const uint AccessDenied = 5;
    private const uint UnknownPatch = 1647;

    private const string Listed = "{AAAAAAAA-0000-0000-0000-00000000000A}";
    private const string Short = "{BBBBBBBB-0000-0000-0000-00000000000B}";
    private const string Recovered = "{EEEEEEEE-0000-0000-0000-00000000000E}";
    private const string Superseded = "{CCCCCCCC-0000-0000-0000-00000000000C}";
    private const string OtherPatch = "{DDDDDDDD-0000-0000-0000-00000000000D}";
    private const string ThirdPatch = "{FFFFFFFF-0000-0000-0000-00000000000F}";

    /// <summary>A patch only a program's advertised key lists.</summary>
    private const string AdvertisedOnly = "{99999999-0000-0000-0000-000000000009}";

    private const string EndlessPatch = FakeMsiApi.EndlessPatch;

    private const string SupersededFile = @"C:\Windows\Installer\short-program-superseded.msp";
    private const string OtherPatchFile = @"C:\Windows\Installer\short-program-other.msp";
    private const string ListedFile = @"C:\Windows\Installer\short-program-listed.msi";
    private const string ShortFile = @"C:\Windows\Installer\short-program-short.msi";

    /// <summary>The account a per-machine installation's records sit under.</summary>
    private const string MachineAccount = "S-1-5-18";

    /// <summary>A user's account, which is not a per-machine installation's own.</summary>
    private const string OtherAccount = "S-1-5-21-1111111111-2222222222-3333333333-1001";

    /// <summary>
    /// The account a per-user unmanaged <see cref="Short"/> is installed under, a user other
    /// than <see cref="OtherAccount"/>.
    /// </summary>
    private const string OwnerAccount = "S-1-5-21-1111111111-2222222222-3333333333-1002";

    // ---- Whether the registry holds what the failed read would have returned ----

    [Theory]
    [InlineData(MachineAccount, 0)]
    [InlineData(null, 1)]
    [InlineData(OtherAccount, 1)]
    public async Task A_programs_failed_package_read_holds_every_superseded_patch_unless_its_own_account_records_the_package(
        string? recordedUnder, int unsettled)
    {
        var msi = Machine();
        msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(records: recordedUnder is null
            ? []
            : [new(Path.GetFullPath(ShortFile), IsPatch: false, Short, recordedUnder)]));

        AssertCounted(result, unsettled);
    }

    [Theory]
    [InlineData(MachineAccount, 0)]
    [InlineData(null, 1)]
    [InlineData(OtherAccount, 1)]
    public async Task A_patchs_failed_package_read_holds_every_superseded_patch_unless_its_own_account_records_the_package(
        string? recordedUnder, int unsettled)
    {
        var msi = Machine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchPropertyResult[(OtherPatch, Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(records: recordedUnder is null
            ? []
            : [new(Path.GetFullPath(OtherPatchFile), IsPatch: true, OtherPatch, recordedUnder)]));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The patch list returns <see cref="OtherPatch"/> and is then abandoned. The listing is
    /// the one the fallback read under <paramref name="listedUnder"/>, or none: a product key
    /// with no <c>Patches</c> key yields no listing, and that is how the second case is
    /// built.
    /// </summary>
    [Theory]
    [InlineData(MachineAccount, new[] { OtherPatch, ThirdPatch }, 0)]
    [InlineData(null, null, 1)]
    [InlineData(MachineAccount, new[] { ThirdPatch }, 1)]
    [InlineData(OtherAccount, new[] { OtherPatch, ThirdPatch }, 1)]
    public async Task A_patch_list_that_came_back_short_holds_every_superseded_patch_unless_its_own_accounts_listing_names_every_patch_it_returned(
        string? listedUnder, string[]? listing, int unsettled)
    {
        var msi = Machine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(listings: listedUnder is null
            ? new()
            : new() { [new AccountCode(listedUnder, Short)] = listing! }));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The patch list returns <see cref="OtherPatch"/> and is then abandoned, beside a
    /// listing under the local system's account naming every patch. The program's
    /// advertised key lists the patches given, or was not read where they are null. Windows
    /// Installer lists a per-machine program's patches from both keys, so the listing
    /// stands in only where the advertised key lists no patch it leaves out.
    /// </summary>
    [Theory]
    [InlineData(new string[0], 0)]
    [InlineData(new[] { OtherPatch }, 0)]
    [InlineData(new[] { OtherPatch, AdvertisedOnly }, 1)]
    [InlineData(null, 1)]
    public async Task A_patch_list_that_came_back_short_holds_every_superseded_patch_where_the_programs_advertised_key_lists_a_patch_its_listing_leaves_out(
        string[]? advertised, int unsettled)
    {
        var msi = ShortPatchList();

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(MachineAccount, Short)] = [OtherPatch, ThirdPatch] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = advertised,
            }));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The patch list stops at its first row, which will not read, so it returns no patch
    /// and is then abandoned. An empty listing under the program's own account says the
    /// program holds no patch where Windows has just met one, and does not answer for it.
    /// </summary>
    [Theory]
    [InlineData(new[] { OtherPatch }, 0)]
    [InlineData(new string[0], 1)]
    [InlineData(null, 1)]
    public async Task A_patch_list_that_came_back_short_before_naming_any_patch_holds_every_superseded_patch_unless_its_own_listing_names_one(
        string[]? listing, int unsettled)
    {
        var msi = Machine();
        msi.PatchRowsFailFrom[Short] = 0;

        var result = await Scan(msi, Fallback(listings: listing is null
            ? new()
            : new() { [new AccountCode(MachineAccount, Short)] = listing }));

        AssertCounted(result, unsettled);
    }

    [Theory]
    [InlineData(null, MsiInstallContext.Machine, MachineAccount)]
    [InlineData(OtherAccount, MsiInstallContext.Machine, null)]
    [InlineData(OtherAccount, MsiInstallContext.UserManaged, OtherAccount)]
    [InlineData(null, MsiInstallContext.UserManaged, null)]
    [InlineData(@"S-1-5-21-1\..\S-1-5-18", MsiInstallContext.UserManaged, null)]
    [InlineData(OtherAccount, MsiInstallContext.UserUnmanaged, OtherAccount)]
    [InlineData(null, MsiInstallContext.UserUnmanaged, null)]
    [InlineData(@"S-1-5-21-1\..\S-1-5-18", MsiInstallContext.UserUnmanaged, null)]
    public void An_installations_records_are_read_only_under_the_account_it_is_installed_in(
        string? sid, MsiInstallContext context, string? account)
    {
        // Per machine is the local system's subtree, and per user, managed or not, is the
        // user's own. Per machine with an account and per user without one have no
        // subtree whose records answer for them.
        Assert.Equal(account, InstallerQueryService.UserDataAccount(sid, context));
    }

    // ---- A per-user unmanaged program, whose records answer from its own account ----

    [Theory]
    [InlineData(OwnerAccount, 0)]
    [InlineData(OtherAccount, 1)]
    [InlineData(MachineAccount, 1)]
    [InlineData(null, 1)]
    public async Task A_per_user_programs_failed_package_read_holds_every_superseded_patch_unless_its_own_account_records_the_package(
        string? recordedUnder, int unsettled)
    {
        var msi = PerUserMachine();
        msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records: recordedUnder is null
                ? []
                : [new(Path.GetFullPath(ShortFile), IsPatch: false, Short, recordedUnder)]));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The patch whose package read fails is listed in the program's own account and
    /// context, so its record answers under <see cref="OwnerAccount"/> and under no other.
    /// </summary>
    [Theory]
    [InlineData(OwnerAccount, 0)]
    [InlineData(OtherAccount, 1)]
    [InlineData(MachineAccount, 1)]
    [InlineData(null, 1)]
    public async Task A_per_user_programs_failed_patch_package_read_holds_every_superseded_patch_unless_its_own_account_records_the_package(
        string? recordedUnder, int unsettled)
    {
        var msi = PerUserMachine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchPropertyResult[(OtherPatch, Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records: recordedUnder is null
                ? []
                : [new(Path.GetFullPath(OtherPatchFile), IsPatch: true, OtherPatch, recordedUnder)]));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// A per-user unmanaged program of <see cref="OwnerAccount"/> whose patch list comes back
    /// short, in a scan run as another account, or as an account that was not read where
    /// <paramref name="runningAs"/> is null. Windows Installer lists another account's
    /// program's patches from that account's <c>UserData</c> key alone, so the program's
    /// own listing stands in by itself, and a listing under any other account does not. A
    /// process running as the local system is another account to every user's installation.
    /// Where the scan does not know which account it runs as, nothing stands in.
    /// </summary>
    [Theory]
    [InlineData(OwnerAccount, OtherAccount, 0)]
    [InlineData(OtherAccount, OtherAccount, 1)]
    [InlineData(MachineAccount, OtherAccount, 1)]
    [InlineData(null, OtherAccount, 1)]
    [InlineData(OwnerAccount, null, 1)]
    [InlineData(OwnerAccount, MachineAccount, 0)]
    [InlineData(OtherAccount, MachineAccount, 1)]
    [InlineData(MachineAccount, MachineAccount, 1)]
    [InlineData(null, MachineAccount, 1)]
    public async Task Another_accounts_per_user_programs_short_patch_list_holds_every_superseded_patch_unless_its_own_accounts_listing_names_every_patch_it_returned(
        string? listedUnder, string? runningAs, int unsettled)
    {
        var msi = PerUserMachine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(
            listings: listedUnder is null
                ? new()
                : new() { [new AccountCode(listedUnder, Short)] = [OtherPatch, ThirdPatch] },
            runningAccount: runningAs));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The same program in a scan run as <see cref="OwnerAccount"/> itself, beside a listing
    /// under that account naming every patch. Windows Installer lists the running account's
    /// own program's patches from that account's advertised key as well, so the listing
    /// stands in only where that key lists no patch it leaves out. The key lists the patches
    /// given, or was not read where they are null.
    /// </summary>
    [Theory]
    [InlineData(new string[0], 0)]
    [InlineData(new[] { OtherPatch }, 0)]
    [InlineData(new[] { OtherPatch, AdvertisedOnly }, 1)]
    [InlineData(null, 1)]
    public async Task The_running_accounts_per_user_programs_short_patch_list_holds_every_superseded_patch_where_its_advertised_key_lists_a_patch_its_listing_leaves_out(
        string[]? advertised, int unsettled)
    {
        var msi = PerUserMachine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(OwnerAccount, Short)] = [OtherPatch, ThirdPatch] },
            advertised: new() { [new AdvertisedListKey(AdvertisedPatchesSource.RunningAccountHive, OwnerAccount, Short)] = advertised },
            runningAccount: OwnerAccount));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The running account's own program whose advertised key the scan did not reach, and
    /// one whose only advertised list was read under another account: neither is a list
    /// read for it, and every superseded patch is held back.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData(MachineAccount)]
    public async Task The_running_accounts_per_user_programs_short_patch_list_holds_every_superseded_patch_where_no_advertised_list_was_read_for_it(
        string? advertisedUnder)
    {
        var msi = PerUserMachine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(OwnerAccount, Short)] = [OtherPatch, ThirdPatch] },
            advertised: advertisedUnder is null
                ? new()
                : new() { [new AdvertisedListKey(AdvertisedPatchesSource.Machine, advertisedUnder, Short)] = [] },
            runningAccount: OwnerAccount));

        AssertCounted(result, unsettled: 1);
    }

    /// <summary>
    /// A per-user unmanaged program's listing that names every patch the short list returned
    /// fails only on the listing, whichever way it cannot be shown to be the whole list: the
    /// key Windows Installer reads the program's patch list from beside it is not established
    /// (for instance, the running account was not read), that key's list was not read, or it names a patch
    /// the listing leaves out. Where that key names nothing the listing leaves out, it does
    /// not.
    /// </summary>
    [Theory]
    [InlineData(null, false, new string[0], true)]
    [InlineData(OwnerAccount, true, null, true)]
    [InlineData(OwnerAccount, true, new[] { OtherPatch, AdvertisedOnly }, true)]
    [InlineData(OwnerAccount, true, new[] { OtherPatch }, false)]
    public void A_listing_that_cannot_be_shown_to_be_the_whole_list_fails_only_on_the_listing_whichever_way_it_cannot_be_shown(
        string? runningAs, bool keyEntry, string[]? advertised, bool failsOnlyOnTheListing)
    {
        var fallback = new InstallerQueryService.FallbackRead(0, 0,
            PackageRecords: [new RegistryPackageRecord(@"C:\Windows\Installer\x.msi", IsPatch: false, Listed, OwnerAccount)],
            PatchListings: new Dictionary<AccountCode, IReadOnlyCollection<string>>
            {
                [new AccountCode(OwnerAccount, Listed)] = [OtherPatch],
            },
            AdvertisedPatches: keyEntry
                ? new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
                {
                    [new AdvertisedListKey(AdvertisedPatchesSource.RunningAccountHive, OwnerAccount, Listed)] = advertised,
                }
                : new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>(),
            RunningAccount: runningAs);
        var installation = new InstallerQueryService.ShortInstallation(
            Listed, OwnerAccount, MsiInstallContext.UserUnmanaged, PackageLost: true, PatchListShort: true,
            [OtherPatch], []);

        Assert.Equal(failsOnlyOnTheListing, InstallerQueryService.FailsOnlyOnTheListing(installation, fallback));
    }

    /// <summary>
    /// A per-user managed program's short patch list, beside a listing under its account
    /// naming every patch the list returned. Windows Installer lists a managed
    /// installation's patches from the machine's <c>Installer\Managed</c> key beside
    /// <c>UserData</c>, whoever the scan runs as, so the listing stands in only where the
    /// managed list names nothing the listing leaves out. The managed list names the
    /// patches given, or was not read where they are null.
    /// </summary>
    [Theory]
    [InlineData(new string[0], OtherAccount, 0)]
    [InlineData(new[] { OtherPatch }, OtherAccount, 0)]
    [InlineData(new[] { OtherPatch, ThirdPatch }, OwnerAccount, 0)]
    [InlineData(new string[0], null, 0)]
    [InlineData(new[] { OtherPatch, AdvertisedOnly }, OtherAccount, 1)]
    [InlineData(new[] { AdvertisedOnly }, OwnerAccount, 1)]
    [InlineData(null, OtherAccount, 1)]
    [InlineData(null, OwnerAccount, 1)]
    public async Task A_per_user_managed_programs_short_patch_list_holds_every_superseded_patch_where_its_managed_list_names_a_patch_its_listing_leaves_out(
        string[]? advertised, string? runningAs, int unsettled)
    {
        var msi = PerUserMachine(MsiInstallContext.UserManaged);
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(OwnerAccount, Short)] = [OtherPatch, ThirdPatch] },
            advertised: new() { [new AdvertisedListKey(AdvertisedPatchesSource.Managed, OwnerAccount, Short)] = advertised },
            runningAccount: runningAs));

        AssertCounted(result, unsettled);
    }

    /// <summary>
    /// The same program where no managed list was read for it: the reads stopped before it,
    /// or the only list read was another source's, which is not the list Windows Installer
    /// reads beside <c>UserData</c> for a managed installation.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData(nameof(AdvertisedPatchesSource.RunningAccountHive))]
    [InlineData(nameof(AdvertisedPatchesSource.Machine))]
    public async Task A_per_user_managed_programs_short_patch_list_holds_every_superseded_patch_where_no_managed_list_was_read_for_it(
        string? readFrom)
    {
        var msi = PerUserMachine(MsiInstallContext.UserManaged);
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(OwnerAccount, Short)] = [OtherPatch, ThirdPatch] },
            advertised: readFrom is { } source
                ? new() { [new AdvertisedListKey(Enum.Parse<AdvertisedPatchesSource>(source), OwnerAccount, Short)] = [] }
                : new(),
            runningAccount: OwnerAccount));

        AssertCounted(result, unsettled: 1);
    }

    /// <summary>
    /// A managed installation under the local system's account is not an account whose
    /// managed key is named, so its listing answers for nothing.
    /// </summary>
    [Fact]
    public async Task A_per_user_managed_program_under_the_local_systems_account_holds_every_superseded_patch_whatever_its_managed_list_names()
    {
        var msi = Machine();
        msi.WalkInstances[Short] = (MachineAccount, MsiInstallContext.UserManaged);
        msi.KeyedInstances[Short] = [(MachineAccount, MsiInstallContext.UserManaged)];
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(MachineAccount, Short)] = [OtherPatch, ThirdPatch] },
            advertised: new() { [new AdvertisedListKey(AdvertisedPatchesSource.Managed, MachineAccount, Short)] = [] },
            runningAccount: OwnerAccount));

        AssertCounted(result, unsettled: 1);
    }

    [Fact]
    public async Task A_short_per_user_program_holding_no_record_of_the_patch_is_asked_in_its_own_account_and_leaves_it_offered()
    {
        var msi = PerUserMachine();
        msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records: [new(Path.GetFullPath(ShortFile), IsPatch: false, Short, OwnerAccount)]));

        Assert.Equal(0, result.UnaccountedProductCount);
        Assert.Contains(msi.PatchInfoReads, r => r.PatchCode == Superseded && r.ProductCode == Short
            && r.Sid == OwnerAccount && r.Context == MsiInstallContext.UserUnmanaged && r.Property == "State");
        AssertOffered(Row(result));
    }

    [Fact]
    public async Task A_short_per_user_program_holding_the_patch_applied_keeps_it_as_a_claim()
    {
        var msi = PerUserMachine();
        msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;
        msi.SetPatchProperty(Superseded, Short, "State", "1");
        msi.SetPatchProperty(Superseded, Short, "Uninstallable", "0");

        var result = await Scan(msi, Fallback(
            records: [new(Path.GetFullPath(ShortFile), IsPatch: false, Short, OwnerAccount)]));

        AssertKeptOnAClaim(Row(result));
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task A_per_user_program_whose_own_account_records_what_it_lost_holds_every_superseded_patch_where_Windows_will_not_list_it_again_and_its_entry_names_an_unclaimed_file()
    {
        // Its own account records the package its read lost, and asked by its code the
        // program will not answer while its registry entry names a cached file the
        // enumeration never claimed.
        var msi = PerUserMachine();
        msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;
        msi.KeyedRowResult[(Short, 0)] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records: [new(Path.GetFullPath(ShortFile), IsPatch: false, Short, OwnerAccount)],
            unclaimedProductFiles: [Short]));

        AssertCounted(result, unsettled: 1);
    }

    // ---- A short program whose own account's registry holds what it lost ----

    [Fact]
    public async Task A_short_program_holding_no_record_of_the_patch_leaves_it_offered()
    {
        var result = await Scan(ShortPatchList(), ShortProgramsListing());

        AssertOffered(Row(result));
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task A_short_program_holding_the_patch_applied_keeps_it_as_a_claim()
    {
        // Its patch list never reached the patch. Asked by the patch's code, it answers
        // that the patch is applied.
        var msi = ShortPatchList();
        msi.SetPatchProperty(Superseded, Short, "State", "1");
        msi.SetPatchProperty(Superseded, Short, "Uninstallable", "0");

        var result = await Scan(msi, ShortProgramsListing(Superseded));

        AssertKeptOnAClaim(Row(result));
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task A_short_program_that_will_not_answer_about_the_patch_holds_that_file_alone()
    {
        var msi = ShortPatchList();
        msi.SetPatchProperty(Superseded, Short, "Uninstallable", "0");
        msi.PatchPropertyResult[(Superseded, Short, "State")] = BadConfiguration;

        var result = await Scan(msi, ShortProgramsListing(Superseded));

        var row = Row(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.False(row.WithheldScanWide);
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task A_short_program_holding_the_patch_superseded_beside_one_it_can_uninstall_keeps_it()
    {
        // Asked by name, it answers that the patch is superseded and declares zero, which
        // on its own would let the file go. What keeps it is that the program holds a patch
        // that can be uninstalled, and a rollback on it can reach for the shared file. Its
        // answer is the only thing that puts it among the programs the file is judged
        // against: no claim names it on this file.
        var msi = Machine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "1");
        msi.PatchRowsFailFrom[Short] = 1;
        msi.SetPatchProperty(Superseded, Short, "State", "2");
        msi.SetPatchProperty(Superseded, Short, "Uninstallable", "0");

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(MachineAccount, Short)] = [OtherPatch, Superseded] },
            removablePatchOn: Short));

        var row = Row(result);
        Assert.Equal(ProductPatchSet.RemovablePatchPresent, row.ProductPatchSetVerdict);
        AssertKeptOnAClaim(row);
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task A_short_programs_package_record_naming_the_patchs_file_keeps_it_as_a_claim()
    {
        var msi = Machine();
        msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records: [new(Path.GetFullPath(SupersededFile), IsPatch: false, Short, MachineAccount)]));

        AssertKeptOnAClaim(Row(result));
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task Another_patchs_package_record_naming_the_patchs_file_keeps_it_as_a_claim()
    {
        // The short program's own read of its other patch's package record failed. The
        // registry's copy of that record names the superseded patch's file.
        var msi = Machine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchPropertyResult[(OtherPatch, Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records: [new(Path.GetFullPath(SupersededFile), IsPatch: true, OtherPatch, MachineAccount)]));

        AssertKeptOnAClaim(Row(result));
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task The_patchs_own_package_records_under_two_accounts_leave_it_offered()
    {
        // The short program holds the patch superseded, and its read of the patch's
        // package record failed. The registry records the patch's own file under two
        // accounts, the program's own among them.
        var msi = Machine();
        msi.AddPatch(Short, Superseded, SupersededFile, state: "2", uninstallable: "0");
        msi.PatchPropertyResult[(Superseded, Short, "LocalPackage")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            records:
            [
                new(Path.GetFullPath(SupersededFile), IsPatch: true, Superseded, MachineAccount),
                new(Path.GetFullPath(SupersededFile), IsPatch: true, Superseded, OtherAccount),
            ]));

        AssertOffered(Row(result));
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    // ---- An applied patch whose Uninstallable answers empty ----

    /// <summary>
    /// <see cref="Listed"/> holds <see cref="Superseded"/> and <see cref="OtherPatch"/>,
    /// applied, whose Uninstallable Windows Installer answers with an empty value. The
    /// registry reads <see cref="OtherPatch"/>'s record with no Uninstallable value, which
    /// Windows Installer will not uninstall, so the superseded patch is offered. Where the
    /// registry did not read it as a patch that cannot be uninstalled, it is withheld.
    /// </summary>
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public async Task An_applied_patch_answering_an_empty_uninstallable_is_answered_by_its_record(
        bool recordReadAsNotRemovable, bool withheld)
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: "1", uninstallable: "");
        var own = new AccountCode(MachineAccount, Listed);

        var result = await Scan(msi, Fallback(
            listings: new() { [own] = [Superseded, OtherPatch] },
            readAsNotRemovable: new()
            {
                [own] = recordReadAsNotRemovable ? [Superseded, OtherPatch] : [Superseded],
            }));

        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// <see cref="OtherPatch"/>'s record is gone from <see cref="Listed"/>'s listing while
    /// the machine's advertised key still names it, and Windows Installer answers its State
    /// as applied and its Uninstallable with an empty value. Windows Installer will not
    /// uninstall such a patch, so the superseded patch is offered. It is withheld where the
    /// advertised key does not name the patch, where that key was not read, and where the
    /// patch's State does not answer applied.
    /// </summary>
    [Theory]
    [InlineData("1", true, true, false)]
    [InlineData("1", false, true, true)]
    [InlineData("1", true, false, true)]
    [InlineData("2", true, true, true)]
    [InlineData("", true, true, true)]
    public async Task An_applied_patch_whose_record_is_gone_while_its_advertised_key_names_it_cannot_be_uninstalled(
        string state, bool advertisedNamesIt, bool advertisedRead, bool withheld)
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: state, uninstallable: "");
        var own = new AccountCode(MachineAccount, Listed);

        var result = await Scan(msi, Fallback(
            listings: new() { [own] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] =
                    !advertisedRead ? null : advertisedNamesIt ? [OtherPatch] : [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
            }));

        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// <see cref="OtherPatch"/>'s record is gone from <see cref="Listed"/>'s listing and its
    /// registration is gone too: Windows Installer answers that it holds no record of the
    /// patch's cached file, and the registry's listing of the local system's patch keys leaves
    /// it out. The machine's advertised key still names it, and Windows Installer answers its
    /// State as applied and its Uninstallable with an empty value. Windows Installer will not
    /// uninstall such a patch, so the superseded patch is offered. It is withheld where the
    /// advertised key does not name the patch or was not read, where the patch's State does
    /// not answer applied, and where the registry still lists a key for the patch or its
    /// listing of the patch keys was not read.
    ///
    /// The machine-wide patch list is as Windows Installer returns it in this shape: each
    /// patch on the program, and, where the registration is gone, the applied patch once more
    /// with no program.
    /// </summary>
    [Theory]
    [InlineData("1", true, true, "gone", false)]
    [InlineData("1", false, true, "gone", true)]
    [InlineData("1", true, false, "gone", true)]
    [InlineData("2", true, true, "gone", true)]
    [InlineData("", true, true, "gone", true)]
    [InlineData("1", true, true, "still listed", true)]
    [InlineData("1", true, true, "not read", true)]
    public async Task An_applied_patch_whose_record_and_registration_are_gone_while_its_advertised_key_names_it_cannot_be_uninstalled(
        string state, bool advertisedNamesIt, bool advertisedRead, string registration, bool withheld)
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, localPackage: "", state: state, uninstallable: "");
        msi.PatchPropertyResult[(OtherPatch, Listed, "LocalPackage")] = UnknownPatch;
        msi.RouteAHolders.Add((OtherPatch, Listed));
        msi.RouteAHolders.Add((Superseded, Listed));
        if (registration != "still listed") msi.RouteAHolders.Add((OtherPatch, ""));
        var own = new AccountCode(MachineAccount, Listed);

        var result = await Scan(msi, Fallback(
            listings: new() { [own] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] =
                    !advertisedRead ? null : advertisedNamesIt ? [OtherPatch] : [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
            }) with
            {
                PatchKeys = registration == "not read"
                    ? null
                    : new Dictionary<string, IReadOnlyCollection<string>>(StringComparer.OrdinalIgnoreCase)
                    {
                        [MachineAccount] = registration == "gone" ? [Superseded] : [Superseded, OtherPatch],
                    },
            });

        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// The same shape for a per-user program of the account running the scan, whose own
    /// advertised key names <see cref="OtherPatch"/>. Where only the patch's record is gone
    /// (its cached file still recorded), the superseded patch is offered. Where its
    /// registration is gone too, the superseded patch is withheld: that Windows Installer
    /// refuses to uninstall such a patch is established for a program installed for the whole
    /// PC only.
    /// </summary>
    [Theory]
    [InlineData(MsiInstallContext.UserUnmanaged, false, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, true, true)]
    [InlineData(MsiInstallContext.UserManaged, false, false)]
    [InlineData(MsiInstallContext.UserManaged, true, true)]
    public async Task A_per_user_applied_patch_whose_registration_is_gone_too_is_not_answered_by_its_advertised_key(
        MsiInstallContext context, bool registrationGone, bool withheld)
    {
        var msi = Machine();
        msi.WalkInstances[Listed] = (OwnerAccount, context);
        msi.KeyedInstances[Listed] = [(OwnerAccount, context)];
        msi.AddPatch(Listed, OtherPatch, registrationGone ? "" : OtherPatchFile, state: "1", uninstallable: "");
        msi.RouteAHolders.Add((Superseded, Listed));
        msi.RouteAHolders.Add((OtherPatch, Listed));
        msi.RouteAContexts[(Superseded, Listed)] = (OwnerAccount, context);
        msi.RouteAContexts[(OtherPatch, Listed)] = (OwnerAccount, context);
        if (registrationGone)
        {
            msi.PatchPropertyResult[(OtherPatch, Listed, "LocalPackage")] = UnknownPatch;
            msi.RouteAHolders.Add((OtherPatch, ""));
        }
        var own = new AccountCode(OwnerAccount, Listed);
        var source = context == MsiInstallContext.UserManaged
            ? AdvertisedPatchesSource.Managed
            : AdvertisedPatchesSource.RunningAccountHive;

        var result = await Scan(msi, Fallback(
            listings: new() { [own] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(source, OwnerAccount, Listed)] = [OtherPatch],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
            },
            runningAccount: OwnerAccount) with
            {
                PatchKeys = new Dictionary<string, IReadOnlyCollection<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [OwnerAccount] = registrationGone ? [Superseded] : [Superseded, OtherPatch],
                },
            });

        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// A per-user program of the account running the scan whose applied patch
    /// <see cref="OtherPatch"/> has neither a record nor a registration, as Windows Installer
    /// shows it: the program's own patch list names only
    /// <see cref="Superseded"/>, and the machine-wide list names <see cref="Superseded"/> on
    /// the program and <see cref="OtherPatch"/> with no program. Windows Installer knows no
    /// such patch on the program and repairs it with the superseded patch's file gone, so the
    /// superseded patch is offered. Where Windows Installer instead answers a State for
    /// <see cref="OtherPatch"/> on the program, which the program's own patch list did not
    /// return, the program may hold it beyond what its patch set was read from, so the map of
    /// patch holders is given up and the superseded patch is withheld on the whole machine.
    /// </summary>
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public async Task A_per_user_applied_patch_windows_lists_with_no_program_does_not_hold_the_superseded_patch(
        bool windowsAnswersAState, bool withheld)
    {
        var msi = Machine();
        msi.WalkInstances[Listed] = (OwnerAccount, MsiInstallContext.UserUnmanaged);
        msi.KeyedInstances[Listed] = [(OwnerAccount, MsiInstallContext.UserUnmanaged)];
        msi.RouteAHolders.Add((Superseded, Listed));
        msi.RouteAHolders.Add((OtherPatch, ""));
        msi.RouteAContexts[(Superseded, Listed)] = (OwnerAccount, MsiInstallContext.UserUnmanaged);
        if (windowsAnswersAState) msi.SetPatchProperty(OtherPatch, Listed, "State", "1");
        var own = new AccountCode(OwnerAccount, Listed);

        var result = await Scan(msi, Fallback(
            listings: new() { [own] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.RunningAccountHive, OwnerAccount, Listed)] = [OtherPatch],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
            },
            runningAccount: OwnerAccount) with
            {
                PatchKeys = new Dictionary<string, IReadOnlyCollection<string>>(StringComparer.OrdinalIgnoreCase)
                {
                    [OwnerAccount] = [Superseded],
                },
            });

        AssertOfferedOrWithheldScanWide(Row(result), withheld);
    }

    /// <summary>
    /// The machine-wide patch list returns a row with no program. Where that row is
    /// <see cref="Superseded"/>'s own, a holder of it is unknown and it is withheld; where it
    /// is another patch's, <see cref="Superseded"/>'s holders are all named and it is offered.
    /// A row that names no patch leaves every patch's holders unknown, and the superseded
    /// patch is withheld on the whole machine.
    /// </summary>
    [Theory]
    [InlineData(OtherPatch, false, false)]
    [InlineData(Superseded, true, false)]
    [InlineData("", true, true)]
    public async Task A_patch_listed_with_no_program_leaves_only_its_own_holders_unknown(
        string unnamedRow, bool withheld, bool scanWide)
    {
        var msi = Machine();
        msi.RouteAHolders.Add((Superseded, Listed));
        msi.RouteAHolders.Add((unnamedRow, ""));

        var result = await Scan(msi, Fallback(listings: new() { [new AccountCode(MachineAccount, Listed)] = [Superseded] }));

        if (scanWide) AssertOfferedOrWithheldScanWide(Row(result), withheld);
        else AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// <see cref="OtherPatch"/>'s record is gone while the machine's advertised key names it,
    /// and its Uninstallable read fails rather than answering an empty value. A record that is
    /// not there answers for an empty value alone, so the superseded patch is withheld.
    /// </summary>
    [Fact]
    public async Task An_applied_patch_whose_uninstallable_read_fails_is_not_answered_by_its_record_being_gone()
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchPropertyResult[(OtherPatch, Listed, "Uninstallable")] = BadConfiguration;
        var own = new AccountCode(MachineAccount, Listed);

        var result = await Scan(msi, Fallback(
            listings: new() { [own] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [OtherPatch],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
            }));

        AssertOfferedOrWithheld(Row(result), withheld: true);
    }

    /// <summary>
    /// A recovered program's applied patch answers its Uninstallable with an empty value.
    /// Its record holds no Uninstallable value, or its record is gone while the machine's
    /// advertised key names it: either way the superseded patch is offered.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_recovered_programs_applied_patch_answering_an_empty_uninstallable_is_answered_by_its_record(
        bool recordThere)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "");
        var own = new AccountCode(MachineAccount, Recovered);
        string[] listing = recordThere ? [Superseded, OtherPatch] : [Superseded];

        var result = await Scan(msi, Fallback(
            registryCodes: [Listed, Short, Recovered],
            listings: new() { [own] = listing },
            productEntries: [new(MachineAccount, Recovered, listing)],
            heldCodes: new() { [Recovered] = listing },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Recovered)] =
                    recordThere ? [] : [OtherPatch],
            }));

        Assert.Equal(0, result.Census.RecoveredPatchSetUnestablishedCount);
        AssertOffered(Row(result));
    }

    /// <summary>
    /// How a recovered program's applied patch answers when Windows Installer is asked for
    /// its cached file, in the scans below that leave the patch's record gone.
    /// </summary>
    public enum CachedFileRead { ReadsAPath, HoldsNoRecord, ReadsEmpty, FailsToRead }

    /// <summary>
    /// A recovered per-user program's applied patch answers its Uninstallable with an empty
    /// value, its record is gone, and the program's advertised key still names it. The patch
    /// is taken as one Windows Installer will not uninstall only where its cached file
    /// reads, which is the case the product loop takes a per-user pairing to. Where Windows
    /// Installer holds no record of the cached file, reads it empty or fails to read it,
    /// the program's superseded patch is held.
    /// </summary>
    [Theory]
    [InlineData(MsiInstallContext.UserManaged, CachedFileRead.ReadsAPath, false)]
    [InlineData(MsiInstallContext.UserManaged, CachedFileRead.HoldsNoRecord, true)]
    [InlineData(MsiInstallContext.UserManaged, CachedFileRead.ReadsEmpty, true)]
    [InlineData(MsiInstallContext.UserManaged, CachedFileRead.FailsToRead, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, CachedFileRead.ReadsAPath, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, CachedFileRead.HoldsNoRecord, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, CachedFileRead.ReadsEmpty, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, CachedFileRead.FailsToRead, true)]
    public async Task A_recovered_per_user_programs_patch_whose_record_is_gone_is_answered_only_where_its_cached_file_reads(
        MsiInstallContext context, CachedFileRead cachedFile, bool withheld)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "");
        msi.KeyedInstances[Recovered] = [(OwnerAccount, context)];
        ReadOtherPatchesCachedFile(msi, cachedFile);
        var source = context == MsiInstallContext.UserManaged
            ? AdvertisedPatchesSource.Managed
            : AdvertisedPatchesSource.RunningAccountHive;

        var result = await Scan(msi, Fallback(
            registryCodes: [Listed, Short, Recovered],
            listings: new() { [new AccountCode(OwnerAccount, Recovered)] = [Superseded] },
            productEntries: [new(OwnerAccount, Recovered, [Superseded])],
            heldCodes: new() { [Recovered] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
                [new AdvertisedListKey(source, OwnerAccount, Recovered)] = [OtherPatch],
            },
            runningAccount: OwnerAccount));

        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// A recovered per-machine program's applied patch is answered by its record being gone
    /// and its advertised key naming it, whatever its cached file reads: Windows Installer
    /// answers the same whether the patch's registration is there or gone.
    /// </summary>
    [Theory]
    [InlineData(CachedFileRead.ReadsAPath)]
    [InlineData(CachedFileRead.HoldsNoRecord)]
    [InlineData(CachedFileRead.ReadsEmpty)]
    [InlineData(CachedFileRead.FailsToRead)]
    public async Task A_recovered_per_machine_programs_patch_whose_record_is_gone_is_answered_whatever_its_cached_file_reads(
        CachedFileRead cachedFile)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "");
        ReadOtherPatchesCachedFile(msi, cachedFile);

        var result = await Scan(msi, Fallback(
            registryCodes: [Listed, Short, Recovered],
            listings: new() { [new AccountCode(MachineAccount, Recovered)] = [Superseded] },
            productEntries: [new(MachineAccount, Recovered, [Superseded])],
            heldCodes: new() { [Recovered] = [Superseded] },
            advertised: new()
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Recovered)] = [OtherPatch],
            }));

        Assert.Equal(0, result.Census.RecoveredPatchSetUnestablishedCount);
        AssertOffered(Row(result));
    }

    private static void ReadOtherPatchesCachedFile(FakeMsiApi msi, CachedFileRead cachedFile)
    {
        switch (cachedFile)
        {
            case CachedFileRead.HoldsNoRecord:
                msi.PatchPropertyResult[(OtherPatch, Recovered, "LocalPackage")] = UnknownPatch;
                break;
            case CachedFileRead.ReadsEmpty:
                msi.SetPatchProperty(OtherPatch, Recovered, "LocalPackage", "");
                break;
            case CachedFileRead.FailsToRead:
                msi.PatchPropertyResult[(OtherPatch, Recovered, "LocalPackage")] = BadConfiguration;
                break;
        }
    }

    /// <summary>
    /// Which installations' advertised keys can show a patch's record gone: the machine's
    /// for a per-machine pairing, the running account's own hive for its own per-user
    /// program, and the machine's <c>Managed</c> key for a managed one. Another account's
    /// unmanaged program, whose patch list Windows Installer reads from <c>UserData</c>
    /// alone, and a pairing in another context than its installation, answer false.
    /// </summary>
    [Theory]
    [InlineData(MsiInstallContext.Machine, null, MsiInstallContext.Machine, (int)AdvertisedPatchesSource.Machine, MachineAccount, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, MsiInstallContext.UserUnmanaged, (int)AdvertisedPatchesSource.RunningAccountHive, OwnerAccount, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, MsiInstallContext.UserUnmanaged, (int)AdvertisedPatchesSource.RunningAccountHive, OtherAccount, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, MsiInstallContext.UserManaged, (int)AdvertisedPatchesSource.Managed, OtherAccount, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, MachineAccount, MsiInstallContext.UserUnmanaged, (int)AdvertisedPatchesSource.RunningAccountHive, MachineAccount, false)]
    [InlineData(MsiInstallContext.Machine, null, MsiInstallContext.UserUnmanaged, (int)AdvertisedPatchesSource.Machine, MachineAccount, false)]
    public void Only_the_advertised_key_Windows_Installer_reads_shows_a_patchs_record_gone(
        MsiInstallContext installationContext, string? patchSid, MsiInstallContext patchContext,
        int sourceValue, string runningAs, bool gone)
    {
        var source = (AdvertisedPatchesSource)sourceValue;
        var account = patchSid ?? MachineAccount;
        var fallback = new InstallerQueryService.FallbackRead(0, 0,
            PatchListings: new Dictionary<AccountCode, IReadOnlyCollection<string>>
            {
                [new AccountCode(account, Listed)] = [Superseded],
            },
            AdvertisedPatches: new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
            {
                [new AdvertisedListKey(source, account, Listed)] = [OtherPatch.ToLowerInvariant()],
            },
            RunningAccount: runningAs);

        Assert.Equal(gone, InstallerQueryService.RecordGoneWhileAdvertised(
            fallback, Listed, installationContext, OtherPatch, patchSid, patchContext));
        Assert.False(InstallerQueryService.RecordGoneWhileAdvertised(
            fallback, Listed, installationContext, Superseded, patchSid, patchContext));
        Assert.False(InstallerQueryService.RecordGoneWhileAdvertised(
            fallback with { PatchListings = null }, Listed, installationContext, OtherPatch, patchSid, patchContext));
    }

    // ---- A recovered program's patches, as Windows Installer lists them ----

    [Fact]
    public async Task A_recovered_program_Windows_says_holds_an_uninstallable_patch_holds_the_superseded_one()
    {
        // The registry reads the program as holding nothing that could be uninstalled.
        // Windows Installer, asked for the program's own patches, answers that one can be,
        // and that patch could roll back onto the superseded patch's file.
        var msi = RecoveredHolder(otherPatchUninstallable: "1");

        var result = await Scan(msi, Fallback(registryCodes: [Listed, Short, Recovered]));

        // Kept on the answer, not withheld: a withheld row would mean the walk's answer
        // had been read as no answer.
        AssertKeptOnAClaim(Row(result));
    }

    // Every scan below reads the recovered program's product key under its own account:
    // a key under any other account is an entry no listed installation accounts for, which
    // holds the superseded patch back on its own (WithholdOnUnlistedEntries) and would pass
    // a row whatever the rule under test did. The account half is tested on the helpers.

    /// <summary>
    /// Windows refuses the patch list before returning a row. The registry's reading of
    /// the program, which here holds nothing that could be uninstalled, stands on the
    /// program's own product key, whether that key lists the program's patches or has no
    /// <c>Patches</c> key.
    /// </summary>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_recovered_programs_patch_list_Windows_refuses_before_any_row_leaves_the_registrys_reading_of_its_own_product_key_standing(
        bool keyListsPatches)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "1");
        msi.PatchEnumResult[Recovered] = AccessDenied;

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount,
            keyListsPatches ? [Superseded, OtherPatch] : null));

        AssertOffered(Row(result));
        Assert.Equal(0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// The same refusal, where the program's own key lists every patch and its advertised
    /// key lists the patches given, or was not read where they are null. The registry's
    /// reading stands only where the advertised key lists no patch the listing leaves out.
    /// </summary>
    [Theory]
    [InlineData(new string[0], false)]
    [InlineData(new[] { OtherPatch }, false)]
    [InlineData(new[] { AdvertisedOnly }, true)]
    [InlineData(null, true)]
    public async Task A_recovered_programs_patch_list_Windows_refuses_holds_the_superseded_one_where_its_advertised_key_lists_a_patch_its_listing_leaves_out(
        string[]? advertised, bool withheld)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "1");
        msi.PatchEnumResult[Recovered] = AccessDenied;

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, [Superseded, OtherPatch]) with
        {
            AdvertisedPatches = new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Recovered)] = advertised,
            },
        });

        // The program's own key answers for the refused walk, so the listing alone holds it.
        AssertOfferedOrWithheld(Row(result), withheld, onRecoveredListingAlone: withheld);
        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// The same refusal where the registry read no product key for the program: nothing
    /// answers for it, and the superseded patch is held back.
    /// </summary>
    [Fact]
    public async Task A_recovered_programs_patch_list_Windows_refuses_holds_the_superseded_one_where_the_registry_read_no_key_of_its_own()
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "1");
        msi.PatchEnumResult[Recovered] = AccessDenied;

        var result = await Scan(msi, Fallback(registryCodes: [Listed, Short, Recovered]));

        AssertOfferedOrWithheld(Row(result), withheld: true);
        Assert.Equal(1, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// Windows returns <see cref="Superseded"/> and then refuses the rest of the list. The
    /// registry's reading stands only where the program's own listing names the row
    /// returned.
    /// </summary>
    [Theory]
    [InlineData(new[] { Superseded, OtherPatch }, false)]
    [InlineData(new[] { OtherPatch }, true)]
    public async Task A_recovered_programs_patch_list_Windows_refuses_after_a_row_holds_the_superseded_one_unless_its_own_listing_names_that_row(
        string[] listing, bool withheld)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "1");
        msi.PatchRowResult[(Recovered, 1)] = AccessDenied;

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, listing));

        AssertOfferedOrWithheld(Row(result), withheld);
        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// A patch list that never ends, returning <see cref="EndlessPatch"/> at every index,
    /// and one abandoned after a run of rows that will not read, from its second row or
    /// from its first. The registry's reading stands only where the program's own listing
    /// names every patch Windows returned, and a list that met a row it could not read
    /// needs a listing that names at least one patch however few rows it named.
    /// </summary>
    [Theory]
    [InlineData(-1, new[] { Superseded, OtherPatch, EndlessPatch }, false)]
    [InlineData(-1, new[] { Superseded, OtherPatch }, true)]
    [InlineData(1, new[] { Superseded, OtherPatch }, false)]
    [InlineData(1, new[] { OtherPatch, ThirdPatch }, true)]
    [InlineData(0, new[] { Superseded, OtherPatch }, false)]
    [InlineData(0, new string[0], true)]
    [InlineData(0, null, true)]
    public async Task A_recovered_programs_patch_list_that_is_not_whole_holds_the_superseded_one_unless_its_own_listing_names_every_patch_returned(
        int rowsFailFrom, string[]? listing, bool withheld)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "1");
        if (rowsFailFrom < 0) NeverEndingPatchList(msi);
        else msi.PatchRowsFailFrom[Recovered] = (uint)rowsFailFrom;

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, listing));

        AssertOfferedOrWithheld(Row(result), withheld);
        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// Windows Installer lists <see cref="OtherPatch"/> and gives no Uninstallable for it:
    /// the read fails, answers empty, or answers that the program holds no record of the
    /// patch. Where the read fails or answers empty, the registry's reading of the patch as
    /// one that cannot be uninstalled covers it where the program's own listing names it,
    /// and the program holds the superseded patch back where that listing leaves the patch
    /// out or the program's key has no <c>Patches</c> key. An answer that there is no record
    /// holds the superseded patch back whatever the listing names.
    /// </summary>
    [Theory]
    [InlineData(BadConfiguration, new[] { Superseded, OtherPatch }, false)]
    [InlineData(null, new[] { Superseded, OtherPatch }, false)]
    [InlineData(UnknownPatch, new[] { Superseded, OtherPatch }, true)]
    [InlineData(BadConfiguration, new[] { Superseded }, true)]
    [InlineData(null, new[] { Superseded }, true)]
    [InlineData(BadConfiguration, null, true)]
    [InlineData(null, null, true)]
    public async Task A_recovered_programs_patch_whose_uninstallable_Windows_will_not_give_holds_the_superseded_one_unless_its_own_listing_reads_it_as_one_that_cannot_be_uninstalled(
        uint? error, string[]? listing, bool withheld)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: error is null ? "" : "1");
        if (error is { } code) msi.PatchPropertyResult[(OtherPatch, Recovered, "Uninstallable")] = code;

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, listing));

        AssertOfferedOrWithheld(Row(result), withheld);
        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// The same, with <see cref="Recovered"/> installed per user under
    /// <see cref="OwnerAccount"/>, whose product key sits under that account. Where the
    /// installation is managed or not and the read fails, the registry's zero covers the
    /// patch where the program's own listing names it.
    /// </summary>
    [Theory]
    [InlineData(true, new[] { Superseded, OtherPatch }, MsiInstallContext.UserUnmanaged, false)]
    [InlineData(true, new[] { Superseded }, MsiInstallContext.UserUnmanaged, true)]
    [InlineData(true, new[] { Superseded, OtherPatch }, MsiInstallContext.UserManaged, false)]
    [InlineData(true, new[] { Superseded }, MsiInstallContext.UserManaged, true)]
    [InlineData(false, new[] { Superseded, OtherPatch }, MsiInstallContext.UserUnmanaged, false)]
    [InlineData(false, new[] { Superseded, OtherPatch }, MsiInstallContext.UserManaged, false)]
    public async Task A_per_user_recovered_programs_patch_whose_uninstallable_read_fails_holds_the_superseded_one_unless_its_own_listing_names_that_patch(
        bool readFails, string[] listing, MsiInstallContext context, bool withheld)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: readFails ? "1" : "0");
        msi.KeyedInstances[Recovered] = [(OwnerAccount, context)];
        if (readFails) msi.PatchPropertyResult[(OtherPatch, Recovered, "Uninstallable")] = BadConfiguration;

        var result = await Scan(msi, RecoveredProgramsKey(OwnerAccount, listing));

        AssertOfferedOrWithheld(Row(result), withheld);
        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// <see cref="Recovered"/> per user under <see cref="OwnerAccount"/>, its patch list
    /// refused before any row or after its first, beside a product key and a listing under
    /// that account naming every patch. For an unmanaged installation of an account other
    /// than the one the scan runs as, the listing is all Windows Installer's own list reads,
    /// and the registry's reading stands. For the running account's own, it stands only
    /// where that account's advertised key lists no patch the listing leaves out, and not
    /// where that key has no entry or was not read. A process running as the local system is
    /// another account to every user's installation. For a managed installation it stands
    /// where the account's managed advertised key lists no patch the listing leaves out,
    /// whoever the scan runs as, and not where that key has no entry. Where the scan does not
    /// know which account it runs as, an unmanaged installation's superseded patch is held
    /// back.
    /// </summary>
    [Theory]
    [InlineData(MsiInstallContext.UserUnmanaged, OtherAccount, false, null, true, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OtherAccount, false, null, false, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, true, new string[0], true, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, true, new string[0], false, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, true, new[] { AdvertisedOnly }, true, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, true, new[] { AdvertisedOnly }, false, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, true, null, true, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, true, null, false, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, false, null, true, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, false, null, false, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, null, false, null, true, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, null, false, null, false, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, MachineAccount, false, null, true, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, MachineAccount, false, null, false, false)]
    [InlineData(MsiInstallContext.UserManaged, OtherAccount, false, null, true, true)]
    [InlineData(MsiInstallContext.UserManaged, OtherAccount, false, null, false, true)]
    [InlineData(MsiInstallContext.UserManaged, OtherAccount, true, new string[0], true, false)]
    [InlineData(MsiInstallContext.UserManaged, OtherAccount, true, new string[0], false, false)]
    [InlineData(MsiInstallContext.UserManaged, null, true, new string[0], true, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, true, new[] { AdvertisedOnly }, true, true)]
    public async Task A_per_user_recovered_programs_patch_list_Windows_refuses_holds_the_superseded_one_unless_its_own_listing_is_all_Windows_Installer_reads(
        MsiInstallContext context, string? runningAs, bool advertisedHasAnEntry, string[]? advertised,
        bool beforeAnyRow, bool withheld)
    {
        var msi = RecoveredHolder();
        msi.KeyedInstances[Recovered] = [(OwnerAccount, context)];
        if (beforeAnyRow) msi.PatchEnumResult[Recovered] = AccessDenied;
        else msi.PatchRowResult[(Recovered, 1)] = AccessDenied;

        var lists = new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>();
        if (advertisedHasAnEntry)
            lists[new AdvertisedListKey(
                context == MsiInstallContext.UserManaged
                    ? AdvertisedPatchesSource.Managed
                    : AdvertisedPatchesSource.RunningAccountHive,
                OwnerAccount, Recovered)] = advertised;

        var result = await Scan(msi, RecoveredProgramsKey(OwnerAccount, [Superseded, OtherPatch]) with
        {
            AdvertisedPatches = lists,
            RunningAccount = runningAs,
        });

        // The key and the listing answer for every row the walk returned, so where the
        // superseded patch is held, the listing alone holds it.
        AssertOfferedOrWithheld(Row(result), withheld, onRecoveredListingAlone: withheld);
        Assert.Equal(withheld ? 1 : 0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// <see cref="Recovered"/>'s patch list is refused after <see cref="Superseded"/>, its own
    /// listing names every patch, and its advertised key lists a patch the listing leaves out,
    /// so its listing alone leaves its patch set unestablished. The superseded patch is held
    /// back each time, and is marked as held only by that listing where nothing else would have
    /// held it: not where the registry's own patch set of a program it is judged against is
    /// unestablished, not where Windows Installer answers that the program holds no record of
    /// the patch, and not where another program the scan could not settle holds every
    /// superseded patch back.
    /// </summary>
    [Theory]
    [InlineData(null, null, false, true)]
    [InlineData(Recovered, null, false, false)]
    [InlineData(Listed, null, false, false)]
    [InlineData(null, UnknownPatch, false, false)]
    [InlineData(null, null, true, false)]
    public async Task A_superseded_patch_is_marked_as_held_only_by_a_recovered_programs_listing_where_nothing_else_holds_it(
        string? registrySetUnestablished, uint? supersededReadError, bool shortProgramUnsettled, bool marked)
    {
        var msi = RecoveredHolder();
        msi.PatchRowResult[(Recovered, 1)] = AccessDenied;
        if (supersededReadError is { } error)
            msi.PatchPropertyResult[(Superseded, Recovered, "Uninstallable")] = error;
        if (shortProgramUnsettled)
            msi.ProductPropertyResult[(Short, "LocalPackage")] = BadConfiguration;

        var fallback = RecoveredProgramsKey(MachineAccount, [Superseded, OtherPatch]) with
        {
            AdvertisedPatches = new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Recovered)] = [AdvertisedOnly],
            },
        };
        if (registrySetUnestablished is not null)
        {
            var sets = fallback.ProductPatchSets!.ToDictionary(
                entry => entry.Key, entry => entry.Value, StringComparer.OrdinalIgnoreCase);
            sets[registrySetUnestablished] = ProductPatchSet.Unestablished;
            fallback = fallback with { ProductPatchSets = sets };
        }

        var result = await Scan(msi, fallback);

        var row = Row(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.Equal(marked, row.WithheldOnlyByRecoveredListing);
        Assert.Equal(1, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    /// <summary>
    /// The same listing, where the walk also returns <see cref="OtherPatch"/> before it is
    /// refused, and Windows Installer answers that <see cref="OtherPatch"/> can be uninstalled.
    /// The superseded patch is kept on that answer, which is not a hold the listing made.
    /// </summary>
    [Fact]
    public async Task A_superseded_patch_a_recovered_program_could_roll_back_onto_is_not_marked_as_held_by_its_listing()
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "1");
        msi.AddPatch(Recovered, ThirdPatch, @"C:\Windows\Installer\short-program-third.msp", state: "1", uninstallable: "0");
        msi.PatchRowResult[(Recovered, 2)] = AccessDenied;

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, [Superseded, OtherPatch]) with
        {
            AdvertisedPatches = new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Short)] = [],
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Recovered)] = [AdvertisedOnly],
            },
        });

        AssertKeptOnAClaim(Row(result));
        Assert.Equal(1, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    // ---- A listed program's patches, as Windows Installer answers for them ----

    /// <summary>
    /// <see cref="Listed"/>, which holds <see cref="Superseded"/>, also holds
    /// <see cref="OtherPatch"/> applied, and Windows Installer gives no Uninstallable for
    /// it: the read fails, answers empty, or answers that the program holds no record of
    /// the patch. Where the read fails or answers empty, the registry's reading of the patch
    /// as one that cannot be uninstalled covers it where the program's own listing under the
    /// local system's account names it, and the program holds the superseded patch back where
    /// that listing leaves the patch out or the program's key has no <c>Patches</c> key. An
    /// answer that there is no record holds the superseded patch back whatever the listing
    /// names.
    /// </summary>
    [Theory]
    [InlineData(BadConfiguration, new[] { Superseded, OtherPatch }, false)]
    [InlineData(null, new[] { Superseded, OtherPatch }, false)]
    [InlineData(UnknownPatch, new[] { Superseded, OtherPatch }, true)]
    [InlineData(BadConfiguration, new[] { Superseded }, true)]
    [InlineData(null, new[] { Superseded }, true)]
    [InlineData(BadConfiguration, null, true)]
    [InlineData(null, null, true)]
    public async Task A_listed_programs_patch_whose_uninstallable_Windows_will_not_give_holds_the_superseded_one_unless_its_own_listing_reads_it_as_one_that_cannot_be_uninstalled(
        uint? error, string[]? listing, bool withheld)
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: "1", uninstallable: error is null ? "" : "1");
        if (error is { } code) msi.PatchPropertyResult[(OtherPatch, Listed, "Uninstallable")] = code;

        var result = await Scan(msi, Fallback(listings: listing is null
            ? new()
            : new() { [new AccountCode(MachineAccount, Listed)] = listing }));

        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// The same, where the program's own listing names <see cref="OtherPatch"/> and the
    /// registry read no zero for it, its key having gone by the time it was opened. Only a
    /// value that was read answers for the patch, so the superseded patch is held back.
    /// </summary>
    [Fact]
    public async Task A_listed_programs_patch_the_listing_names_and_whose_value_the_registry_did_not_read_holds_the_superseded_one()
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: "1", uninstallable: "1");
        msi.PatchPropertyResult[(OtherPatch, Listed, "Uninstallable")] = BadConfiguration;

        var result = await Scan(msi, Fallback(
            listings: new() { [new AccountCode(MachineAccount, Listed)] = [Superseded, OtherPatch] },
            readAsNotRemovable: new() { [new AccountCode(MachineAccount, Listed)] = [Superseded] }));

        AssertOfferedOrWithheld(Row(result), withheld: true);
    }

    /// <summary>
    /// The same, with <see cref="Listed"/> installed per user under
    /// <see cref="OwnerAccount"/>, and its listing under that account naming every patch.
    /// Where the read fails, the registry's zero covers the patch and the superseded patch
    /// is offered, for a managed installation and an unmanaged one alike.
    /// </summary>
    [Theory]
    [InlineData(true, MsiInstallContext.UserUnmanaged, false)]
    [InlineData(true, MsiInstallContext.UserManaged, false)]
    [InlineData(false, MsiInstallContext.UserUnmanaged, false)]
    [InlineData(false, MsiInstallContext.UserManaged, false)]
    public async Task A_per_user_listed_programs_patch_whose_uninstallable_read_fails_offers_the_superseded_one_where_its_own_listing_names_that_patch(
        bool readFails, MsiInstallContext context, bool withheld)
    {
        var msi = Machine();
        msi.WalkInstances[Listed] = (OwnerAccount, context);
        msi.KeyedInstances[Listed] = [(OwnerAccount, context)];
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: "1", uninstallable: readFails ? "1" : "0");
        if (readFails) msi.PatchPropertyResult[(OtherPatch, Listed, "Uninstallable")] = BadConfiguration;

        var result = await Scan(msi, Fallback(listings: new()
        {
            [new AccountCode(OwnerAccount, Listed)] = [Superseded, OtherPatch],
        }));

        AssertOfferedOrWithheld(Row(result), withheld);
    }

    /// <summary>
    /// <see cref="Listed"/> also holds <see cref="OtherPatch"/>, whose State will not read
    /// and whose Uninstallable is "0". That row is kept, and the superseded patch is
    /// offered: whether a patch can roll back onto it turns on Uninstallable alone.
    /// </summary>
    [Fact]
    public async Task A_listed_programs_patch_whose_state_will_not_read_is_kept_and_leaves_the_superseded_one_offered()
    {
        var msi = Machine();
        msi.AddPatch(Listed, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchPropertyResult[(OtherPatch, Listed, "State")] = BadConfiguration;

        var result = await Scan(msi, Fallback());

        AssertOffered(Row(result));
        var other = Assert.Single(result.Packages, r => r.LocalPackagePath.EndsWith(
            Path.GetFileName(OtherPatchFile), StringComparison.OrdinalIgnoreCase));
        Assert.False(other.IsRemovable);
    }

    // ---- Whether the registry's reading answers for a patch Windows Installer gave no answer for ----

    [Theory]
    [InlineData(MsiInstallContext.Machine, null, MsiInstallContext.Machine, MachineAccount, true)]
    [InlineData(MsiInstallContext.Machine, null, MsiInstallContext.Machine, OtherAccount, false)]
    [InlineData(MsiInstallContext.Machine, OtherAccount, MsiInstallContext.Machine, MachineAccount, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, MsiInstallContext.UserUnmanaged, OwnerAccount, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, MsiInstallContext.UserUnmanaged, OtherAccount, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, null, MsiInstallContext.UserUnmanaged, OwnerAccount, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, MachineAccount, MsiInstallContext.UserUnmanaged, MachineAccount, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, MsiInstallContext.UserManaged, OwnerAccount, true)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, MsiInstallContext.UserManaged, OtherAccount, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, MsiInstallContext.UserUnmanaged, OwnerAccount, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, null, MsiInstallContext.Machine, MachineAccount, false)]
    [InlineData(MsiInstallContext.Machine, OwnerAccount, MsiInstallContext.UserUnmanaged, OwnerAccount, false)]
    public void Only_a_pairings_own_listing_in_its_own_context_answers_for_a_patch_Windows_Installer_gave_no_answer_for(
        MsiInstallContext installationContext, string? patchSid, MsiInstallContext patchContext,
        string listedUnder, bool answers)
    {
        var listings = new Dictionary<AccountCode, IReadOnlyCollection<string>>
        {
            [new AccountCode(listedUnder, Listed)] = [OtherPatch.ToLowerInvariant()],
        };

        Assert.Equal(answers, InstallerQueryService.RegistryAnswersFor(
            listings, Listed, installationContext, OtherPatch, patchSid, patchContext));
        Assert.False(InstallerQueryService.RegistryAnswersFor(
            listings, Listed, installationContext, ThirdPatch, patchSid, patchContext));
        Assert.False(InstallerQueryService.RegistryAnswersFor(
            null, Listed, installationContext, OtherPatch, patchSid, patchContext));
    }

    [Theory]
    [InlineData(null, MsiInstallContext.Machine, true)]
    [InlineData(OwnerAccount, MsiInstallContext.Machine, false)]
    [InlineData(OwnerAccount, MsiInstallContext.UserUnmanaged, true)]
    [InlineData(null, MsiInstallContext.UserUnmanaged, false)]
    [InlineData(MachineAccount, MsiInstallContext.UserUnmanaged, false)]
    [InlineData(@"S-1-5-21-1\..\S-1-5-18", MsiInstallContext.UserUnmanaged, false)]
    [InlineData(OwnerAccount, MsiInstallContext.UserManaged, true)]
    [InlineData(null, MsiInstallContext.UserManaged, false)]
    [InlineData(MachineAccount, MsiInstallContext.UserManaged, false)]
    public void The_registry_holds_the_Uninstallable_of_a_per_machine_pairing_and_of_a_per_user_one(
        string? patchSid, MsiInstallContext patchContext, bool isTheSource) =>
        Assert.Equal(isTheSource, InstallerQueryService.RegistryValueIsTheSource(patchSid, patchContext));

    [Theory]
    [InlineData(new string[0], new[] { OtherPatch }, true)]
    [InlineData(new[] { OtherPatch }, new[] { OtherPatch, ThirdPatch }, true)]
    [InlineData(new[] { OtherPatch }, new[] { ThirdPatch }, false)]
    [InlineData(new string[0], null, true)]
    [InlineData(new[] { OtherPatch }, null, false)]
    [InlineData(null, new[] { OtherPatch }, false)]
    public void A_listing_stands_in_only_where_the_advertised_key_lists_no_patch_it_leaves_out(
        string[]? advertised, string[]? listed, bool stands)
    {
        var advertisedPatches = new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
        {
            [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] =
                advertised?.Select(code => code.ToLowerInvariant()).ToArray(),
        };

        Assert.Equal(stands, InstallerQueryService.AdvertisedPatchesListed(
            advertisedPatches, AdvertisedPatchesSource.Machine, MachineAccount.ToLowerInvariant(), Listed, listed));
        Assert.False(InstallerQueryService.AdvertisedPatchesListed(
            advertisedPatches, AdvertisedPatchesSource.Machine, MachineAccount, Short, listed));
        Assert.False(InstallerQueryService.AdvertisedPatchesListed(
            advertisedPatches, AdvertisedPatchesSource.Machine, OwnerAccount, Listed, listed));
        // A list read from one source is not the list another source holds.
        Assert.False(InstallerQueryService.AdvertisedPatchesListed(
            advertisedPatches, AdvertisedPatchesSource.Managed, MachineAccount, Listed, listed));
        Assert.False(InstallerQueryService.AdvertisedPatchesListed(
            advertisedPatches, AdvertisedPatchesSource.RunningAccountHive, MachineAccount, Listed, listed));
        Assert.False(InstallerQueryService.AdvertisedPatchesListed(
            null, AdvertisedPatchesSource.Machine, MachineAccount, Listed, listed));
    }

    /// <summary>
    /// A listing naming <see cref="OtherPatch"/>, for an installation of
    /// <see cref="Listed"/> under <paramref name="account"/>, in a scan run as
    /// <paramref name="runningAs"/>, where the advertised key read under that same account
    /// lists <paramref name="advertised"/>, or was not read where that is null.
    /// </summary>
    [Theory]
    [InlineData(MsiInstallContext.Machine, MachineAccount, OtherAccount, new string[0], true)]
    [InlineData(MsiInstallContext.Machine, MachineAccount, null, new[] { OtherPatch }, true)]
    [InlineData(MsiInstallContext.Machine, MachineAccount, OtherAccount, new[] { AdvertisedOnly }, false)]
    [InlineData(MsiInstallContext.Machine, MachineAccount, OtherAccount, null, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, OtherAccount, null, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, OtherAccount, new[] { AdvertisedOnly }, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, null, new string[0], false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, MachineAccount, null, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, "s-1-5-18", new[] { AdvertisedOnly }, true)]
    [InlineData(MsiInstallContext.UserUnmanaged, MachineAccount, MachineAccount, new string[0], false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, OwnerAccount, new string[0], true)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, "s-1-5-21-1111111111-2222222222-3333333333-1002", new[] { AdvertisedOnly }, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, OwnerAccount, new[] { AdvertisedOnly }, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, OwnerAccount, OwnerAccount, null, false)]
    [InlineData(MsiInstallContext.UserUnmanaged, MachineAccount, OtherAccount, new string[0], false)]
    [InlineData(MsiInstallContext.UserUnmanaged, null, OtherAccount, new string[0], false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, OtherAccount, new string[0], true)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, OwnerAccount, new string[0], true)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, null, new[] { OtherPatch }, true)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, OtherAccount, new[] { AdvertisedOnly }, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, OwnerAccount, new[] { AdvertisedOnly }, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, OtherAccount, null, false)]
    [InlineData(MsiInstallContext.UserManaged, OwnerAccount, MachineAccount, new string[0], true)]
    [InlineData(MsiInstallContext.UserManaged, MachineAccount, OtherAccount, new string[0], false)]
    [InlineData(MsiInstallContext.UserManaged, null, OtherAccount, new string[0], false)]
    public void A_listing_is_all_Windows_Installer_reads_only_for_the_contexts_and_accounts_whose_keys_are_established(
        MsiInstallContext context, string? account, string? runningAs, string[]? advertised, bool covers)
    {
        var fallback = new InstallerQueryService.FallbackRead(0, 0,
            AdvertisedPatches: account is null
                ? null
                : new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
                {
                    [new AdvertisedListKey(
                        context switch
                        {
                            MsiInstallContext.Machine => AdvertisedPatchesSource.Machine,
                            MsiInstallContext.UserManaged => AdvertisedPatchesSource.Managed,
                            _ => AdvertisedPatchesSource.RunningAccountHive,
                        },
                        account, Listed)] = advertised,
                },
            RunningAccount: runningAs);

        Assert.Equal(covers, InstallerQueryService.ListingCoversTheWalk(
            fallback, account, context, Listed, [OtherPatch]));
    }

    /// <summary>
    /// An installation whose patch list came back short, whose own package record the registry holds and
    /// whose listing names every patch the walk returned, is held on its listing alone where the
    /// listing does not cover the walk, and on something else where its package record is not held.
    /// </summary>
    [Theory]
    [InlineData(true, true, false, true)]
    [InlineData(true, false, false, false)]
    [InlineData(true, true, true, false)]
    [InlineData(false, true, false, false)]
    public void An_installation_that_fails_only_on_its_listing_is_told_from_one_that_fails_otherwise(
        bool patchListShort, bool packageRecordHeld, bool listingCovers, bool failsOnlyOnTheListing)
    {
        var fallback = new InstallerQueryService.FallbackRead(0, 0,
            PackageRecords: packageRecordHeld
                ? [new RegistryPackageRecord(@"C:\Windows\Installer\x.msi", IsPatch: false, Listed, MachineAccount)]
                : [],
            PatchListings: new Dictionary<AccountCode, IReadOnlyCollection<string>>
            {
                [new AccountCode(MachineAccount, Listed)] = [OtherPatch],
            },
            AdvertisedPatches: new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>
            {
                [new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, Listed)] =
                    listingCovers ? [OtherPatch] : [OtherPatch, AdvertisedOnly],
            });
        var installation = new InstallerQueryService.ShortInstallation(
            Listed, null, MsiInstallContext.Machine, PackageLost: true, PatchListShort: patchListShort,
            [OtherPatch], []);

        Assert.Equal(failsOnlyOnTheListing, InstallerQueryService.FailsOnlyOnTheListing(installation, fallback));
        // Failing only on the listing is a way of not being held by the registry, never of being held.
        Assert.False(failsOnlyOnTheListing && InstallerQueryService.RegistryHoldsWhatWasLost(installation, fallback));
    }

    [Theory]
    [InlineData("0", false, ProductPatchSet.AllNonRemovable)]
    [InlineData("1", false, ProductPatchSet.RemovablePatchPresent)]
    [InlineData("2", false, ProductPatchSet.RemovablePatchPresent)]
    [InlineData("", false, null)]
    [InlineData("0", true, null)]
    [InlineData("", true, null)]
    public void A_patchs_uninstallable_answers_for_its_product_only_where_it_reads_a_value(
        string value, bool unreadable, ProductPatchSet? answer)
    {
        Assert.Equal(answer, InstallerQueryService.PatchSetAnswer(
            new InstallerQueryService.PropertyRead(value, unreadable)));
    }

    [Theory]
    [InlineData("", true, false, false, true)]
    [InlineData("", true, true, false, false)]
    [InlineData("", true, true, true, false)]
    [InlineData("", false, false, false, true)]
    [InlineData("", false, true, false, false)]
    [InlineData("0", false, false, false, false)]
    [InlineData("1", false, false, false, false)]
    public void A_failed_or_empty_uninstallable_read_may_be_answered_by_the_registry(
        string value, bool unreadable, bool notRegistered, bool patchNotHeld, bool mayStandIn)
    {
        Assert.Equal(mayStandIn, InstallerQueryService.RegistryMayStandIn(
            new InstallerQueryService.PropertyRead(value, unreadable, notRegistered, patchNotHeld)));
    }

    /// <summary>
    /// Windows Installer answers <see cref="OtherPatch"/>'s Uninstallable with an error once,
    /// an answer that the program holds no record of the patch included, and with "0" on
    /// the reads after it. The read is made again, the patch counts as one that cannot be
    /// uninstalled, and the superseded patch is offered though the program's own listing
    /// leaves <see cref="OtherPatch"/> out.
    /// </summary>
    [Theory]
    [InlineData(BadConfiguration)]
    [InlineData(UnknownPatch)]
    public async Task A_recovered_programs_patch_whose_uninstallable_meets_an_error_once_is_read_again(uint error)
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "0");
        msi.PassingReadError(OtherPatch, Recovered, "Uninstallable", error);

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, [Superseded]));

        Assert.Equal(0, result.Census.RecoveredPatchSetUnestablishedCount);
        AssertOffered(Row(result));
    }

    /// <summary>
    /// After the error <see cref="OtherPatch"/>'s Uninstallable reads "0" and then "1". The
    /// two reads do not agree, so the error stands and the superseded patch is held back.
    /// </summary>
    [Fact]
    public async Task A_recovered_programs_uninstallable_read_after_an_error_that_the_next_read_does_not_give_again_leaves_the_error_standing()
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "0");
        msi.PassingReadError(OtherPatch, Recovered, "Uninstallable", BadConfiguration);
        msi.PassingReadValues(OtherPatch, Recovered, "Uninstallable", "0", "1");

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, [Superseded]));

        Assert.Equal(1, result.Census.RecoveredPatchSetUnestablishedCount);
        AssertOfferedOrWithheld(Row(result), withheld: true);
    }

    /// <summary>
    /// The scan's restart budget is spent before the recovered program is reached, by
    /// <see cref="Short"/>'s patches, whose State never reads. <see cref="OtherPatch"/>'s
    /// Uninstallable meets an error once and is still read again, on the budget the
    /// recovered programs' reads share.
    /// </summary>
    [Fact]
    public async Task A_recovered_programs_uninstallable_is_read_again_after_the_scans_restart_budget_is_spent()
    {
        var msi = RecoveredHolder(otherPatchUninstallable: "0");
        for (var i = 0; i < 20; i++)
        {
            var patch = $"{{{i + 1:X8}-9999-0000-0000-000000000009}}";
            msi.AddPatch(Short, patch, $@"C:\Windows\Installer\short-program-unread-{i}.msp", state: "1", uninstallable: "0");
            msi.PatchPropertyResult[(patch, Short, "State")] = BadConfiguration;
        }
        msi.PassingReadError(OtherPatch, Recovered, "Uninstallable", BadConfiguration);

        var result = await Scan(msi, RecoveredProgramsKey(MachineAccount, [Superseded]));

        Assert.Equal(0, result.Census.RecoveredPatchSetUnestablishedCount);
    }

    [Theory]
    [InlineData(MachineAccount, true)]
    [InlineData("s-1-5-18", true)]
    [InlineData(OtherAccount, false)]
    [InlineData(null, false)]
    public void Only_the_listing_and_the_product_key_under_the_installations_own_account_answer_for_it(
        string? account, bool answers)
    {
        var listings = new Dictionary<AccountCode, IReadOnlyCollection<string>>
        {
            [new AccountCode(MachineAccount, Recovered)] = [OtherPatch],
        };
        RegistryProductEntry[] entries = [new(MachineAccount, Recovered, [OtherPatch])];

        Assert.Equal(answers, InstallerQueryService.OwnListing(listings, account, Recovered) is not null);
        Assert.Equal(answers, InstallerQueryService.ReadOwnProductKey(entries, account, Recovered));
    }

    [Theory]
    [InlineData(new[] { OtherPatch, ThirdPatch }, new[] { OtherPatch }, true)]
    [InlineData(new[] { OtherPatch }, new[] { "{dddddddd-0000-0000-0000-00000000000d}" }, true)]
    [InlineData(new[] { OtherPatch }, new[] { OtherPatch, ThirdPatch }, false)]
    [InlineData(new string[0], new string[0], true)]
    [InlineData(null, new string[0], false)]
    public void A_listing_names_every_patch_only_where_it_is_established_and_holds_each_one(
        string[]? listed, string[] patchCodes, bool namesEvery) =>
        Assert.Equal(namesEvery, InstallerQueryService.NamesEvery(listed, patchCodes));

    // ---- The machine and the fallback ----

    /// <summary>
    /// <see cref="Listed"/> holding <see cref="Superseded"/> superseded and declaring zero,
    /// which nothing on the machine can roll back onto, and <see cref="Short"/> listed beside
    /// it holding nothing a test has not given it.
    /// </summary>
    private static FakeMsiApi Machine()
    {
        var msi = new FakeMsiApi();
        msi.AddProduct(Listed);
        msi.SetProductProperty(Listed, "LocalPackage", ListedFile);
        msi.SetProductProperty(Listed, "ProductName", "A Program");
        msi.AddPatch(Listed, Superseded, SupersededFile, state: "2", uninstallable: "0");
        msi.AddProduct(Short);
        msi.SetProductProperty(Short, "LocalPackage", ShortFile);
        msi.SetProductProperty(Short, "ProductName", "A Short Program");
        return msi;
    }

    /// <summary>
    /// The same machine, with <see cref="Short"/>'s patch list returning
    /// <see cref="OtherPatch"/> and then abandoned.
    /// </summary>
    private static FakeMsiApi ShortPatchList()
    {
        var msi = Machine();
        msi.AddPatch(Short, OtherPatch, OtherPatchFile, state: "1", uninstallable: "0");
        msi.PatchRowsFailFrom[Short] = 1;
        return msi;
    }

    /// <summary>
    /// The same machine, with <see cref="Short"/> installed per user under
    /// <see cref="OwnerAccount"/>, unmanaged unless <paramref name="context"/> says managed,
    /// as the product walk lists it and as the keyed query answers for it.
    /// </summary>
    private static FakeMsiApi PerUserMachine(MsiInstallContext context = MsiInstallContext.UserUnmanaged)
    {
        var msi = Machine();
        msi.WalkInstances[Short] = (OwnerAccount, context);
        msi.KeyedInstances[Short] = [(OwnerAccount, context)];
        return msi;
    }

    /// <summary>
    /// A fallback whose listing of <see cref="Short"/>'s patches, under its own account,
    /// names what its list returned and <paramref name="alsoHeld"/>.
    /// </summary>
    private static InstallerQueryService.FallbackRead ShortProgramsListing(params string[] alsoHeld) =>
        Fallback(listings: new() { [new AccountCode(MachineAccount, Short)] = [OtherPatch, .. alsoHeld] });

    /// <summary>
    /// <see cref="Recovered"/>, a program the walk never listed, holding
    /// <see cref="Superseded"/> superseded and declaring zero, and <see cref="OtherPatch"/>,
    /// declaring <paramref name="otherPatchUninstallable"/>.
    /// It holds no claim, and asked by name it answers that it holds the patch.
    /// </summary>
    private static FakeMsiApi RecoveredHolder(string otherPatchUninstallable = "0")
    {
        var msi = Machine();
        msi.AddPatch(Recovered, Superseded, SupersededFile, state: "2", uninstallable: "0");
        msi.AddPatch(Recovered, OtherPatch, OtherPatchFile, state: "1", uninstallable: otherPatchUninstallable);
        return msi;
    }

    /// <summary>
    /// <see cref="Recovered"/>'s patch list returns <see cref="EndlessPatch"/> at every
    /// index, and that patch is registered to it and cannot be uninstalled.
    /// </summary>
    private static void NeverEndingPatchList(FakeMsiApi msi)
    {
        msi.NeverEndPatchesFor = Recovered;
        msi.SetPatchProperty(EndlessPatch, Recovered, "State", "1");
        msi.SetPatchProperty(EndlessPatch, Recovered, "Uninstallable", "0");
    }

    /// <summary>
    /// The registry fallback's reading. Every code in <paramref name="registryCodes"/> has
    /// an established patch set holding nothing removable, except
    /// <paramref name="removablePatchOn"/>, so only what a test adds can hold the patch back.
    /// <paramref name="listings"/> are the own-account patch listings the reader established,
    /// and <paramref name="unclaimedProductFiles"/> the codes whose entry names a cached file on
    /// the disk that the enumeration never claimed. <paramref name="productEntries"/> are the
    /// product keys the reader read, and <paramref name="heldCodes"/> replaces the patch codes
    /// the reach holds for each code it names. The patches read as zero are every listed
    /// patch of a product read as holding nothing removable, as the reader takes them, or
    /// <paramref name="readAsNotRemovable"/> where a test gives it. Every product's advertised key
    /// under the local system's account lists no patch, or the advertised lists are what
    /// <paramref name="advertised"/> gives. The scan runs as
    /// <paramref name="runningAccount"/>, or as an account that was not read.
    /// </summary>
    private static InstallerQueryService.FallbackRead Fallback(
        string[]? registryCodes = null,
        Dictionary<AccountCode, IReadOnlyCollection<string>>? listings = null,
        RegistryPackageRecord[]? records = null,
        string? removablePatchOn = null,
        string?[]? unclaimedProductFiles = null,
        RegistryProductEntry[]? productEntries = null,
        Dictionary<string, IReadOnlyCollection<string>>? heldCodes = null,
        Dictionary<AccountCode, IReadOnlyCollection<string>>? readAsNotRemovable = null,
        Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>? advertised = null,
        string? runningAccount = null)
    {
        registryCodes ??= [Listed, Short];
        var patchSets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase);
        var held = new Dictionary<string, IReadOnlyCollection<string>?>(StringComparer.OrdinalIgnoreCase);
        foreach (var code in registryCodes)
        {
            patchSets[code] = code == removablePatchOn
                ? ProductPatchSet.RemovablePatchPresent
                : ProductPatchSet.AllNonRemovable;
            held[code] = code == Listed ? [Superseded] : null;
        }
        foreach (var (code, codes) in heldCodes ?? [])
            held[code] = codes;

        return new InstallerQueryService.FallbackRead(
            0, registryCodes.Length,
            UnclaimedProductFileCodes: unclaimedProductFiles,
            RegistryProductCodes: registryCodes,
            ProductPatchSets: patchSets,
            Reach: new EstablishedPatchReach(held,
                new Dictionary<string, IReadOnlyCollection<string>?>(StringComparer.OrdinalIgnoreCase)
                {
                    [Superseded] = [Path.GetFullPath(SupersededFile)],
                }),
            PackageRecords: records,
            PatchListings: listings,
            ProductEntries: productEntries,
            PatchesReadAsNotRemovable: readAsNotRemovable ?? listings?
                .Where(entry => !string.Equals(entry.Key.Code, removablePatchOn, StringComparison.OrdinalIgnoreCase))
                .ToDictionary(entry => entry.Key, entry => entry.Value),
            AdvertisedPatches: advertised ?? registryCodes.ToDictionary(
                code => new AdvertisedListKey(AdvertisedPatchesSource.Machine, MachineAccount, code),
                IReadOnlyCollection<string>? (_) => []),
            RunningAccount: runningAccount);
    }

    /// <summary>
    /// A fallback reading <see cref="Recovered"/> as holding nothing that could be
    /// uninstalled, from its product key under <paramref name="keyUnder"/>, whose
    /// <c>Patches</c> key lists <paramref name="listing"/>, or is not there where
    /// <paramref name="listing"/> is null. The patch codes the reach holds for
    /// <see cref="Recovered"/> are that same listing, as the reader builds both from one
    /// read.
    /// </summary>
    private static InstallerQueryService.FallbackRead RecoveredProgramsKey(
        string keyUnder, string[]? listing) =>
        Fallback(
            registryCodes: [Listed, Short, Recovered],
            listings: listing is null
                ? new()
                : new() { [new AccountCode(keyUnder, Recovered)] = listing },
            productEntries: [new(keyUnder, Recovered, listing ?? [])],
            heldCodes: new() { [Recovered] = listing ?? [] });

    private static async Task<InstallerQueryResult> Scan(FakeMsiApi msi, InstallerQueryService.FallbackRead fallback) =>
        await new InstallerQueryService(msi, (_, _) => fallback).GetRegisteredPackagesAsync();

    /// <summary>
    /// The superseded patch's row, found by its file name. A package record is handed in
    /// as the reader hands it over, normalised, and the row carries the spelling the
    /// normalisation settled on.
    /// </summary>
    private static RegisteredPackage Row(InstallerQueryResult result) =>
        Assert.Single(result.Packages, r => r.LocalPackagePath.EndsWith(
            Path.GetFileName(SupersededFile), StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The short program is counted as a program whose records came back short whatever
    /// the registry holds, and as a program the scan could not check in
    /// <paramref name="unsettled"/>.
    /// </summary>
    private static void AssertCounted(InstallerQueryResult result, int unsettled)
    {
        Assert.Equal(1, result.Census.UnreadableProducts);
        Assert.Equal(unsettled, result.Census.UnsettledEnumeratedProductCount);
        Assert.Equal(unsettled, result.UnaccountedProductCount);
    }

    private static void AssertOffered(RegisteredPackage row)
    {
        Assert.True(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
        Assert.False(row.WithheldOnlyByRecoveredListing);
    }

    /// <summary>
    /// The row is offered, or withheld for its program alone: a withheld row is not a
    /// claim and is not held back on the whole machine. A withheld row is marked as held only
    /// by a recovered program's patch listing where <paramref name="onRecoveredListingAlone"/>
    /// says so, and is not marked anywhere else.
    /// </summary>
    private static void AssertOfferedOrWithheld(
        RegisteredPackage row, bool withheld, bool onRecoveredListingAlone = false)
    {
        if (!withheld)
        {
            AssertOffered(row);
            return;
        }

        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.False(row.WithheldScanWide);
        Assert.Equal(onRecoveredListingAlone, row.WithheldOnlyByRecoveredListing);
    }

    /// <summary>
    /// The row is offered, or withheld on the whole machine: the map of which programs hold
    /// each patch was given up, which holds back every superseded patch at once.
    /// </summary>
    private static void AssertOfferedOrWithheldScanWide(RegisteredPackage row, bool withheld)
    {
        if (!withheld)
        {
            AssertOffered(row);
            return;
        }

        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldScanWide);
        Assert.False(row.WithheldOnlyByRecoveredListing);
    }

    private static void AssertKeptOnAClaim(RegisteredPackage row)
    {
        Assert.False(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
        Assert.False(row.WithheldScanWide);
        Assert.False(row.WithheldOnlyByRecoveredListing);
    }
}
