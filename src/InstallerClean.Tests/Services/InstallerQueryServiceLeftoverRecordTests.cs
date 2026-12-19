using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;

using EstablishedPatchReach = InstallerClean.Services.InstallerQueryService.EstablishedPatchReach;
using RegistryProductEntry = InstallerClean.Services.InstallerQueryService.RegistryProductEntry;

namespace InstallerClean.Tests.Services;

/// <summary>
/// A product key under <c>UserData</c> that no installation accounts for, weighed by what its
/// account's published lists say (<see cref="InstallerQueryService.StandingOf"/>). Where every list
/// reads, holds only program codes and names none as the key's code, and the code's own keyed
/// answer settled, no program is published under the key: it is left out of what the
/// declared-product screen is handed, and the patches its listing names are not held for it.
/// Anywhere else the key is handed on and holds what it holds today.
///
/// THE MACHINE, IN PLAIN WORDS. One per-machine program is installed and holds one superseded
/// patch, which on its own is offered. The registry also holds a key for a second code that Windows
/// lists no installation of, whose own listing names that superseded patch. So the patch is
/// offered exactly where the key is left out, and held back exactly where it is handed on.
/// </summary>
public class InstallerQueryServiceLeftoverRecordTests
{
    private const string Listed = "{AAAAAAAA-0000-0000-0000-00000000000A}";
    private const string Leftover = "{F1F1F1F1-0000-0000-0000-0000000000F1}";
    private const string Superseded = "{CCCCCCCC-0000-0000-0000-00000000000C}";
    private const string Other = "{D2D2D2D2-0000-0000-0000-0000000000D2}";

    private const string System = "S-1-5-18";
    private const string User = "S-1-5-21-1-2-3-1001";

    private const string SupersededFile = @"C:\Windows\Installer\leftover-record-superseded.msp";
    private const string ProductFile = @"C:\Windows\Installer\leftover-record-product.msi";

    // Forty characters: too long to be a packed code.
    private const string NoCode = "ICTRIPZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";

    private const uint BadConfiguration = 1610;

    // ---- Published nowhere: left out ----

    [Fact]
    public async Task A_system_key_no_list_names_is_left_out_and_holds_nothing()
    {
        var (msi, lists) = Machine();

        var result = await Scan(msi, lists, Key(System));

        Assert.Empty(result.UnlistedProductKeys);
        Assert.False(Row(result).WithheldOnUnlistedKey);
        AssertOnlyStanding(result, nowhereWith: 1);
        AssertOffered(Row(result));
    }

    [Fact]
    public async Task Each_of_the_system_accounts_three_lists_is_read()
    {
        var (msi, lists) = Machine();

        await Scan(msi, lists, Key(System));

        Assert.Contains((MsiInstallContext.Machine, (string?)null), lists.PublishedAsked);
        Assert.Contains((MsiInstallContext.UserManaged, (string?)System), lists.PublishedAsked);
        Assert.Contains((MsiInstallContext.UserUnmanaged, (string?)System), lists.PublishedAsked);
    }

    [Fact]
    public async Task A_key_published_nowhere_whose_listing_was_not_established_holds_nothing()
    {
        var (msi, lists) = Machine();

        var result = await Scan(msi, lists, new RegistryProductEntry(System, Leftover, null));

        Assert.Empty(result.UnlistedProductKeys);
        Assert.False(Row(result).WithheldOnUnlistedKey);
        AssertOffered(Row(result));
    }

    [Fact]
    public async Task A_key_without_InstallProperties_published_nowhere_is_left_out()
    {
        var (msi, lists) = Machine();

        var result = await Scan(msi, lists, Key(System) with { HasInstallProperties = false });

        Assert.Empty(result.UnlistedProductKeys);
        AssertOnlyStanding(result, nowhereWithout: 1);
        AssertOffered(Row(result));
    }

    [Fact]
    public async Task A_user_key_whose_loaded_hive_and_managed_list_name_nothing_is_left_out()
    {
        var (msi, lists) = Machine();

        var result = await Scan(msi, lists, Key(User));

        Assert.Empty(result.UnlistedProductKeys);
        Assert.Equal(
            [(MsiInstallContext.UserManaged, (string?)User), (MsiInstallContext.UserUnmanaged, User)],
            lists.PublishedAsked);
        AssertOnlyStanding(result, nowhereWith: 1);
        AssertOffered(Row(result));
    }

    // ---- Published: handed on ----

    [Theory]
    [InlineData(MsiInstallContext.Machine, null)]
    [InlineData(MsiInstallContext.UserManaged, System)]
    [InlineData(MsiInstallContext.UserUnmanaged, System)]
    public async Task A_system_key_any_one_of_its_lists_names_is_handed_on(MsiInstallContext context, string? sid)
    {
        // The system account's own list in its hive is the only place a program SYSTEM installed
        // per user for itself is published, and Windows Installer answers an administrator that
        // such a program is absent.
        var (msi, lists) = Machine();
        Add(lists, context, sid, Packed(Leftover));

        var result = await Scan(msi, lists, Key(System));

        AssertHandedOn(result);
        AssertOnlyStanding(result, published: 1);
    }

    [Theory]
    [InlineData(MsiInstallContext.UserManaged)]
    [InlineData(MsiInstallContext.UserUnmanaged)]
    public async Task A_user_key_either_of_its_lists_names_is_handed_on(MsiInstallContext context)
    {
        var (msi, lists) = Machine();
        Add(lists, context, User, Packed(Leftover));

        var result = await Scan(msi, lists, Key(User));

        AssertHandedOn(result);
        AssertOnlyStanding(result, published: 1);
    }

    [Fact]
    public async Task A_code_another_accounts_list_names_does_not_publish_the_key()
    {
        var (msi, lists) = Machine();
        Add(lists, MsiInstallContext.UserUnmanaged, User, Packed(Leftover));

        var result = await Scan(msi, lists, Key(System));

        Assert.Empty(result.UnlistedProductKeys);
        AssertOnlyStanding(result, nowhereWith: 1);
        AssertOffered(Row(result));
    }

    [Fact]
    public async Task A_list_naming_the_code_counts_it_published_when_another_list_will_not_read()
    {
        var (msi, lists) = Machine();
        Add(lists, MsiInstallContext.Machine, null, Packed(Leftover));
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, System)] = null;

        var result = await Scan(msi, lists, Key(System));

        AssertHandedOn(result);
        AssertOnlyStanding(result, published: 1);
    }

    // ---- Lists unread: handed on ----

    [Theory]
    [InlineData(MsiInstallContext.Machine, null)]
    [InlineData(MsiInstallContext.UserManaged, System)]
    [InlineData(MsiInstallContext.UserUnmanaged, System)]
    public async Task A_system_key_one_of_whose_lists_will_not_read_is_handed_on(MsiInstallContext context, string? sid)
    {
        var (msi, lists) = Machine();
        lists.PublishedInstead[(context, sid)] = null;

        var result = await Scan(msi, lists, Key(System));

        AssertHandedOn(result);
        AssertOnlyStanding(result, listsUnread: 1);
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine, null)]
    [InlineData(MsiInstallContext.UserManaged, System)]
    [InlineData(MsiInstallContext.UserUnmanaged, System)]
    public async Task A_system_key_one_of_whose_lists_holds_a_name_that_is_no_code_is_handed_on(
        MsiInstallContext context, string? sid)
    {
        // Such a name is a published program no call can name, which may be the key's.
        var (msi, lists) = Machine();
        Add(lists, context, sid, NoCode);

        var result = await Scan(msi, lists, Key(System));

        AssertHandedOn(result);
        AssertOnlyStanding(result, listsUnread: 1);
    }

    [Fact]
    public async Task A_user_key_whose_hive_is_not_loaded_is_handed_on()
    {
        var (msi, lists) = Machine();
        lists.HiveNotLoaded.Add(User);

        var result = await Scan(msi, lists, Key(User));

        AssertHandedOn(result);
        AssertOnlyStanding(result, listsUnread: 1);
    }

    [Fact]
    public async Task A_user_key_whose_own_list_answers_that_it_will_not_read_is_handed_on()
    {
        // The answer the registry's lists give for a temporary profile's hive.
        var (msi, lists) = Machine();
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, User)] = null;

        var result = await Scan(msi, lists, Key(User));

        AssertHandedOn(result);
        AssertOnlyStanding(result, listsUnread: 1);
    }

    [Fact]
    public async Task A_key_under_a_subtree_that_is_no_account_is_handed_on()
    {
        var (msi, lists) = Machine();

        var result = await Scan(msi, lists, Key("S-1-5-18_Classes"));

        AssertHandedOn(result);
        AssertOnlyStanding(result, listsUnread: 1);
    }

    [Fact]
    public async Task With_no_way_to_read_the_lists_every_key_is_handed_on()
    {
        var (msi, _) = Machine();

        var result = await new InstallerQueryService(msi, (_, _) => Fallback(Key(System))).GetRegisteredPackagesAsync();

        AssertHandedOn(result);
        AssertOnlyStanding(result, listsUnread: 1);
    }

    // ---- Unsettled: handed on ----

    [Fact]
    public async Task A_key_whose_code_Windows_would_not_answer_about_is_handed_on()
    {
        var (msi, lists) = Machine();
        msi.KeyedRowResult[(Leftover, 0)] = BadConfiguration;

        var result = await Scan(msi, lists, Key(System));

        AssertHandedOn(result);
        AssertOnlyStanding(result, unsettled: 1);
    }

    [Fact]
    public async Task A_key_whose_code_was_never_asked_about_is_handed_on()
    {
        var (msi, lists) = Machine();

        var result = await new InstallerQueryService(msi,
                (_, _) => Fallback(Key(System)) with { RegistryProductCodes = [Listed] }, productLists: lists)
            .GetRegisteredPackagesAsync();

        AssertHandedOn(result);
        AssertOnlyStanding(result, unsettled: 1);
    }

    [Fact]
    public async Task A_key_of_a_listed_code_whose_keyed_answer_did_not_settle_is_counted_unsettled()
    {
        // The walk lists the code per machine; asked by code, Windows will not answer, so which
        // installations of it exist is not established, and a key of it under another account
        // stays handed on.
        var (msi, lists) = Machine();
        msi.KeyedRowResult[(Listed, 0)] = BadConfiguration;
        Add(lists, MsiInstallContext.Machine, null, Packed(Listed));

        var result = await Scan(msi, lists, new RegistryProductEntry(User, Listed, [Superseded]));

        Assert.Single(result.UnlistedProductKeys);
        AssertOnlyStanding(result, unsettled: 1);
    }

    // ---- The counts ----

    [Fact]
    public async Task Every_unlisted_key_is_counted_in_exactly_one_standing()
    {
        const string second = "{F2F2F2F2-0000-0000-0000-0000000000F2}";
        const string third = "{F3F3F3F3-0000-0000-0000-0000000000F3}";
        const string fourth = "{F4F4F4F4-0000-0000-0000-0000000000F4}";
        const string otherUser = "S-1-5-21-1-2-3-1002";
        var (msi, lists) = Machine();
        msi.KeyedRowResult[(second, 0)] = MsiError.NoMoreItems;
        msi.KeyedRowResult[(third, 0)] = MsiError.NoMoreItems;
        msi.KeyedRowResult[(fourth, 0)] = BadConfiguration;
        Add(lists, MsiInstallContext.Machine, null, Packed(second));
        lists.HiveNotLoaded.Add(otherUser);

        var result = await Scan(msi, lists,
            Key(System),
            new RegistryProductEntry(User, Leftover, [], HasInstallProperties: false),
            new RegistryProductEntry(System, second, []),
            new RegistryProductEntry(otherUser, third, []),
            new RegistryProductEntry(System, fourth, []));

        var census = result.Census;
        Assert.Equal((1, 1, 1, 1, 1),
            (census.UnlistedKeysPublishedNowhereWithInstallProperties,
                census.UnlistedKeysPublishedNowhereWithoutInstallProperties, census.UnlistedKeysPublished,
                census.UnlistedKeysListsUnread, census.UnlistedKeysUnsettled));
        Assert.Equal(3, result.UnlistedProductKeys.Count);
        Assert.Equal(
            census.UnlistedKeysPublished + census.UnlistedKeysListsUnread + census.UnlistedKeysUnsettled,
            result.UnlistedProductKeys.Count);
    }

    [Fact]
    public async Task Each_accounts_lists_are_read_once_in_a_scan()
    {
        var (msi, lists) = Machine();

        await Scan(msi, lists, Key(System), new RegistryProductEntry(System, Other, []));

        Assert.Single(lists.PublishedAsked, asked => asked == (MsiInstallContext.Machine, null));
    }

    // ---- The predicate ----

    [Fact]
    public void A_code_named_by_a_list_is_published_whatever_else_the_lists_say()
    {
        var published = new InstallerQueryService.AccountPublished([Leftover.ToLowerInvariant()], Whole: false);

        Assert.Equal(InstallerQueryService.UnlistedKeyStanding.Published,
            InstallerQueryService.StandingOf(Leftover, published, []));
    }

    [Fact]
    public void Lists_not_read_settle_nothing()
    {
        Assert.Equal(InstallerQueryService.UnlistedKeyStanding.ListsUnread,
            InstallerQueryService.StandingOf(Leftover, null, [Leftover]));
    }

    [Fact]
    public void Whole_lists_naming_nothing_settle_only_with_the_codes_own_answer()
    {
        var published = new InstallerQueryService.AccountPublished([Other], Whole: true);

        Assert.Equal(InstallerQueryService.UnlistedKeyStanding.PublishedNowhere,
            InstallerQueryService.StandingOf(Leftover, published, [Leftover.ToLowerInvariant()]));
        Assert.Equal(InstallerQueryService.UnlistedKeyStanding.Unsettled,
            InstallerQueryService.StandingOf(Leftover, published, [Other]));
    }

    // ---- The missing-files warning ----

    private const string LeftoverFile = @"C:\Windows\Installer\leftover-record-own.msi";

    [Fact]
    public async Task A_missing_file_of_a_key_published_nowhere_is_not_counted_missing()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile));

        var row = Own(result);
        Assert.True(row.RecordPublishedNowhere);
        Assert.False(MissingFilesReport.Affected(row with { FileExists = false }));
        Assert.Empty(MissingFilesReport.Products([row with { FileExists = false }]));
    }

    [Fact]
    public async Task A_missing_file_of_a_key_a_list_names_is_still_counted_missing()
    {
        var (msi, lists) = Machine();
        Add(lists, MsiInstallContext.Machine, null, Packed(Leftover));

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile));

        var row = Own(result);
        Assert.False(row.RecordPublishedNowhere);
        Assert.True(MissingFilesReport.Affected(row with { FileExists = false }));
    }

    [Fact]
    public async Task A_missing_file_of_a_key_the_lists_cannot_settle_is_still_counted_missing()
    {
        var (msi, lists) = Machine();
        msi.KeyedRowResult[(Leftover, 0)] = BadConfiguration;

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile));

        var row = Own(result);
        Assert.False(row.RecordPublishedNowhere);
        Assert.True(MissingFilesReport.Affected(row with { FileExists = false }));
    }

    [Fact]
    public async Task A_missing_file_whose_lists_did_not_read_is_still_counted_missing()
    {
        var (msi, _) = Machine();

        var result = await new InstallerQueryService(msi,
                (claimed, _) => FallbackNaming(claimed, Key(System), Own(System, LeftoverFile)))
            .GetRegisteredPackagesAsync();

        Assert.True(MissingFilesReport.Affected(Own(result) with { FileExists = false }));
    }

    [Fact]
    public async Task A_file_a_patch_record_also_names_is_still_counted_missing()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile),
            new InstallerQueryService.RegistryPackageRecord(LeftoverFile, IsPatch: true, Other, System));

        Assert.False(Own(result).RecordPublishedNowhere);
    }

    [Fact]
    public async Task A_file_a_second_key_that_is_published_also_names_is_still_counted_missing()
    {
        // Two keys record one file: one is published nowhere, the other is named by a list.
        var (msi, lists) = Machine();
        Add(lists, MsiInstallContext.UserManaged, User, Packed(Leftover));

        var result = await ScanNaming(msi, lists, [Key(System), Key(User)],
            [Own(System, LeftoverFile), Own(User, LeftoverFile)]);

        Assert.False(Own(result).RecordPublishedNowhere);
    }

    [Fact]
    public async Task A_marked_row_still_claims_its_path_and_changes_no_verdict_on_the_patch()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile));

        Assert.Contains(result.Packages, r => r.LocalPackagePath == LeftoverFile && r.RecordPublishedNowhere);

        var (msiBare, listsBare) = Machine();
        var bare = await Scan(msiBare, listsBare, Key(System));
        Assert.Equal((Row(bare).IsRemovable, Row(bare).RemovableWithheld),
            (Row(result).IsRemovable, Row(result).RemovableWithheld));
    }

    [Fact]
    public async Task A_read_of_the_registrys_records_that_failed_leaves_the_file_counted_missing()
    {
        // An unread record may name the same file for a program Windows Installer does open.
        var (msi, lists) = Machine();

        var result = await new InstallerQueryService(msi,
                (claimed, _) => FallbackNaming(claimed, [Key(System)], [Own(System, LeftoverFile)]) with { Failures = 1 },
                productLists: lists)
            .GetRegisteredPackagesAsync();

        var row = Own(result);
        Assert.False(row.RecordPublishedNowhere);
        Assert.True(MissingFilesReport.Affected(row with { FileExists = false }));
    }

    [Fact]
    public async Task A_patch_record_naming_the_file_in_another_case_leaves_it_counted_missing()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile),
            new InstallerQueryService.RegistryPackageRecord(LeftoverFile.ToUpperInvariant(), IsPatch: true, Other, System));

        Assert.False(Own(result).RecordPublishedNowhere);
    }

    [Fact]
    public async Task A_record_of_a_key_whose_name_is_not_a_code_leaves_the_file_counted_missing()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile),
            new InstallerQueryService.RegistryPackageRecord(LeftoverFile, IsPatch: false, null, System));

        Assert.False(Own(result).RecordPublishedNowhere);
    }

    [Fact]
    public async Task A_file_an_installation_Windows_Installer_lists_claimed_is_left_unmarked()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, ProductFile));

        var row = Assert.Single(result.Packages, r => r.LocalPackagePath.EndsWith(
            Path.GetFileName(ProductFile), StringComparison.OrdinalIgnoreCase));
        Assert.Equal(Listed, row.ProductCode);
        Assert.False(row.RecordPublishedNowhere);
    }

    [Fact]
    public async Task With_no_package_records_nothing_is_marked()
    {
        var (msi, lists) = Machine();

        var result = await new InstallerQueryService(msi,
                (claimed, _) =>
                {
                    InstallerQueryService.MergeClaim(claimed, new RegisteredPackage(LeftoverFile, "", ""),
                        InstallerQueryService.ClaimSource.RegistryFallback);
                    return Fallback(Key(System));
                },
                productLists: lists)
            .GetRegisteredPackagesAsync();

        Assert.False(Own(result).RecordPublishedNowhere);
    }

    [Fact]
    public async Task A_marked_row_keeps_its_file_and_is_not_offered()
    {
        var (msi, lists) = Machine();

        var result = await ScanNaming(msi, lists, Key(System), Own(System, LeftoverFile));

        var row = Own(result);
        Assert.True(row.RecordPublishedNowhere);
        Assert.False(row.IsRemovable);
    }

    [Fact]
    public void A_row_with_no_such_mark_is_counted_missing_exactly_as_before()
    {
        var row = new RegisteredPackage(LeftoverFile, "", "", FileExists: false);

        Assert.True(MissingFilesReport.Affected(row));
        Assert.False(MissingFilesReport.Affected(row with { RecordPublishedNowhere = true }));
        // A mark does not turn a present file into a missing one.
        Assert.False(MissingFilesReport.Affected(row with { FileExists = true }));
    }

    private static InstallerQueryService.RegistryPackageRecord Own(string account, string path) =>
        new(path, IsPatch: false, Leftover, account);

    private static RegisteredPackage Own(InstallerQueryResult result) =>
        Assert.Single(result.Packages, r => r.LocalPackagePath == LeftoverFile);

    private static Task<InstallerQueryResult> ScanNaming(FakeMsiApi msi, FakeProductLists lists,
        RegistryProductEntry key, params InstallerQueryService.RegistryPackageRecord[] records) =>
        ScanNaming(msi, lists, [key], records);

    private static Task<InstallerQueryResult> ScanNaming(FakeMsiApi msi, FakeProductLists lists,
        RegistryProductEntry[] keys, InstallerQueryService.RegistryPackageRecord[] records) =>
        new InstallerQueryService(msi, (claimed, _) => FallbackNaming(claimed, keys, records), productLists: lists)
            .GetRegisteredPackagesAsync();

    private static InstallerQueryService.FallbackRead FallbackNaming(
        Dictionary<string, RegisteredPackage> claimed, RegistryProductEntry key,
        params InstallerQueryService.RegistryPackageRecord[] records) =>
        FallbackNaming(claimed, [key], records);

    /// <summary>The fallback's reading with the registry's claim on each recorded path made as the fallback makes it.</summary>
    private static InstallerQueryService.FallbackRead FallbackNaming(
        Dictionary<string, RegisteredPackage> claimed, RegistryProductEntry[] keys,
        InstallerQueryService.RegistryPackageRecord[] records)
    {
        foreach (var record in records)
            InstallerQueryService.MergeClaim(claimed, new RegisteredPackage(record.Path, "", ""),
                InstallerQueryService.ClaimSource.RegistryFallback);
        return Fallback(keys) with { PackageRecords = records };
    }

    // ---- Helpers ----

    /// <summary>
    /// The listed program with its superseded patch, Windows listing no installation of the
    /// leftover code when asked by it, and published lists in which only the per-machine list
    /// names anything: the listed program.
    /// </summary>
    private static (FakeMsiApi Msi, FakeProductLists Lists) Machine()
    {
        var msi = new FakeMsiApi();
        msi.AddProduct(Listed);
        msi.SetProductProperty(Listed, "LocalPackage", ProductFile);
        msi.SetProductProperty(Listed, "ProductName", "A Program");
        msi.AddPatch(Listed, Superseded, SupersededFile, state: "2", uninstallable: "0");
        msi.KeyedRowResult[(Leftover, 0)] = MsiError.NoMoreItems;
        msi.KeyedRowResult[(Other, 0)] = MsiError.NoMoreItems;

        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.Machine, null)] = [Packed(Listed)];
        return (msi, lists);
    }

    private static RegistryProductEntry Key(string account) => new(account, Leftover, [Superseded]);

    private static string Packed(string code) => InstallerQueryService.PackRegistryCode(code)!;

    private static void Add(FakeProductLists lists, MsiInstallContext context, string? sid, string name)
    {
        var names = lists.PublishedInstead.TryGetValue((context, sid), out var held) && held is not null
            ? held
            : [];
        lists.PublishedInstead[(context, sid)] = [.. names, name];
    }

    private static Task<InstallerQueryResult> Scan(FakeMsiApi msi, FakeProductLists lists,
        params RegistryProductEntry[] entries) =>
        new InstallerQueryService(msi, (_, _) => Fallback(entries), productLists: lists).GetRegisteredPackagesAsync();

    /// <summary>
    /// The registry fallback's reading: the listed program's own key under the system account,
    /// naming the superseded patch, and each of <paramref name="entries"/>, every code asked about
    /// by code. Every program's patch set is established and holds nothing removable, so only a
    /// key's listing can hold the patch back.
    /// </summary>
    private static InstallerQueryService.FallbackRead Fallback(params RegistryProductEntry[] entries)
    {
        var codes = new List<string> { Listed };
        var patchSets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase)
        {
            [Listed] = ProductPatchSet.AllNonRemovable,
        };
        var held = new Dictionary<string, IReadOnlyCollection<string>?>(StringComparer.OrdinalIgnoreCase)
        {
            [Listed] = [Superseded],
        };
        foreach (var entry in entries)
        {
            if (!codes.Contains(entry.Code, StringComparer.OrdinalIgnoreCase)) codes.Add(entry.Code);
            patchSets[entry.Code] = ProductPatchSet.AllNonRemovable;
            if (!held.ContainsKey(entry.Code)) held[entry.Code] = entry.PatchCodes;
        }

        return new InstallerQueryService.FallbackRead(
            0, codes.Count,
            RegistryProductCodes: codes,
            ProductPatchSets: patchSets,
            Reach: new EstablishedPatchReach(held,
                new Dictionary<string, IReadOnlyCollection<string>?>(StringComparer.OrdinalIgnoreCase)
                {
                    [Superseded] = [Path.GetFullPath(SupersededFile)],
                }),
            ProductEntries: [new RegistryProductEntry(System, Listed, [Superseded]), .. entries]);
    }

    private static RegisteredPackage Row(InstallerQueryResult result) =>
        Assert.Single(result.Packages, r => r.LocalPackagePath.EndsWith(
            Path.GetFileName(SupersededFile), StringComparison.OrdinalIgnoreCase));

    private static void AssertOffered(RegisteredPackage row)
    {
        Assert.True(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
    }

    /// <summary>The key reaches the declared-product screen, and its listing holds the patch back.</summary>
    private static void AssertHandedOn(InstallerQueryResult result)
    {
        var key = Assert.Single(result.UnlistedProductKeys);
        Assert.Equal(Leftover, key.Code);
        var row = Row(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnlistedKey);
    }

    private static void AssertOnlyStanding(InstallerQueryResult result, int nowhereWith = 0, int nowhereWithout = 0,
        int published = 0, int listsUnread = 0, int unsettled = 0) =>
        Assert.Equal((nowhereWith, nowhereWithout, published, listsUnread, unsettled),
            (result.Census.UnlistedKeysPublishedNowhereWithInstallProperties,
                result.Census.UnlistedKeysPublishedNowhereWithoutInstallProperties,
                result.Census.UnlistedKeysPublished, result.Census.UnlistedKeysListsUnread,
                result.Census.UnlistedKeysUnsettled));
}
