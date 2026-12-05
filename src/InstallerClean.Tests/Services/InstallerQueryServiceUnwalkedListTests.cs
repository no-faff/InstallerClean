using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;

using EstablishedPatchReach = InstallerClean.Services.InstallerQueryService.EstablishedPatchReach;
using RegistryPackageRecord = InstallerClean.Services.InstallerQueryService.RegistryPackageRecord;
using RegistryProductEntry = InstallerClean.Services.InstallerQueryService.RegistryProductEntry;

namespace InstallerClean.Tests.Services;

/// <summary>
/// A program Windows Installer's walk across every account never reaches, because that walk
/// stopped at the first entry of a list the scan does not walk on its own.
///
/// THE MACHINE, IN PLAIN WORDS. One per-machine program is listed and its cached package is
/// claimed. Two accounts hold lists of per-user programs. The first, which the scan walks
/// account by account, holds a program and then an entry whose name is not a program code,
/// so its own walk stops and is settled against the list by name. The second is an account
/// the scan has no reason to walk alone: its list opens with an entry whose name is not a
/// program code, and the program it holds after that entry is named only in the registry.
/// The walk across every account meets the second list first, stops at its first entry, and
/// returns nothing of that program. Because the first account's walk also stops, the scan
/// accepts the result.
///
/// That program holds applied a patch the listed per-machine program holds superseded, which
/// on its own the scan offers, and has its own cached package. The registry fallback names
/// the program under the second account, with the package records of its package and its
/// patch. Where Windows answers about the program by code, the scan recovers it and keeps the
/// patch's file as the file of a patch it holds applied; where it lists no installation of
/// it, the program's key
/// under UserData is one no listed installation accounts for, and the scan holds the file
/// back on that key alone, as it does where Windows will not answer about the program by code.
///
/// THE SAME MACHINE IS BUILT A SECOND WAY, with the unwalked list under a key of
/// <c>UserData</c> whose name is not an account. The scan walks one at a time only the
/// accounts <see cref="RegistryProductLists.AccountsOf"/> gives, which leaves such a key out.
/// The walk across every account is built to meet that list where it meets an account's, and
/// once more to meet it nowhere, so that every walk ends cleanly and only the registry names
/// the program. In each the program under that key is kept the same way.
/// </summary>
public class InstallerQueryServiceUnwalkedListTests
{
    private const string Before = "{11111111-1111-1111-1111-111111111111}";
    private const string Walked = "{22222222-2222-2222-2222-222222222222}";
    private const string Missed = "{33333333-3333-3333-3333-333333333333}";
    private const string Patch = "{44444444-4444-4444-4444-444444444444}";

    private const string MachineAccount = "S-1-5-18";
    private const string WalkedAccount = "S-1-5-21-1-2-3-1001";
    private const string UnwalkedAccount = "S-1-5-21-1-2-3-1002";

    // A key under UserData whose name is not an account (InstallerQueryService.IsAccount), so
    // the scan's walk one account at a time leaves it out by the rule it uses on a real PC.
    private const string NotAnAccount = "S-1-5-21-1-2-3-1003.bak";

    private const string BeforeFile = @"C:\Windows\Installer\unwalked-list-before.msi";
    private const string WalkedFile = @"C:\Windows\Installer\unwalked-list-walked.msi";
    private const string MissedFile = @"C:\Windows\Installer\unwalked-list-missed.msi";
    private const string PatchFile = @"C:\Windows\Installer\unwalked-list-patch.msp";

    // Forty characters: a name too long to be a packed code.
    private const string TooLong = "ICTRIPZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";

    private static string Packed(string code) => InstallerQueryService.PackRegistryCode(code)!;

    // ---- The machine, as Windows walks it ----

    [Fact]
    public void The_walk_across_every_account_stops_at_the_unwalked_list_and_returns_no_row_of_the_missed_program()
    {
        // The fixture only means what it says if the walks really miss the program.
        var msi = Machine();
        var every = Walk(msi, "S-1-1-0", MsiInstallContext.All);
        var across = Walk(msi, "S-1-1-0", MsiInstallContext.UserUnmanaged);

        Assert.DoesNotContain(Missed, every, StringComparer.OrdinalIgnoreCase);
        Assert.DoesNotContain(Missed, across, StringComparer.OrdinalIgnoreCase);
        Assert.Contains(Before, every, StringComparer.OrdinalIgnoreCase);
        Assert.Empty(across);
    }

    // ---- What the scan does with the registry's entry ----

    [Fact]
    public async Task A_program_in_a_list_the_walk_stopped_in_is_recovered_by_code_and_its_patch_file_is_not_offered()
    {
        var msi = Machine();
        msi.KeyedInstances[Missed] = [(UnwalkedAccount, MsiInstallContext.UserUnmanaged)];

        var result = await Scan(msi, Fallback());

        Assert.Equal(1, result.Census.StoppedProductLists);
        Assert.Equal(1, result.Census.RecoveredProductCount);
        Assert.Contains(result.Installations!, i => string.Equals(i.ProductCode, Missed, StringComparison.OrdinalIgnoreCase));
        var row = PatchRow(result);
        Assert.False(row.IsRemovable);
        Assert.False(row.WithheldScanWide);
        Assert.False(row.WithheldOnUnlistedKey);
        Assert.False(row.RemovableWithheld);
    }

    [Fact]
    public async Task A_program_Windows_lists_no_installation_of_by_code_holds_its_patch_file_back_on_its_key()
    {
        var msi = Machine();
        msi.KeyedRowResult[(Missed, 0)] = MsiError.NoMoreItems;

        var result = await Scan(msi, Fallback());

        Assert.Equal(0, result.Census.RecoveredProductCount);
        Assert.DoesNotContain(result.Installations!, i => string.Equals(i.ProductCode, Missed, StringComparison.OrdinalIgnoreCase));
        var row = PatchRow(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnlistedKey);
        Assert.False(row.WithheldScanWide);
    }

    [Fact]
    public async Task A_program_Windows_will_not_answer_about_by_code_holds_its_patch_file_back_on_its_key()
    {
        var msi = Machine();
        msi.KeyedRowResult[(Missed, 0)] = MsiError.BadConfiguration;

        var result = await Scan(msi, Fallback());

        Assert.Equal(1, result.Census.StoppedProductLists);
        Assert.Equal(1, result.Census.UnansweredProductCount);
        Assert.Equal(0, result.Census.RecoveredProductCount);
        Assert.DoesNotContain(result.Installations!, i => string.Equals(i.ProductCode, Missed, StringComparison.OrdinalIgnoreCase));
        var row = PatchRow(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnlistedKey);
        Assert.False(row.WithheldScanWide);
    }

    // ---- The same, with the unwalked list under a key whose name is not an account ----

    [Fact]
    public void A_key_whose_name_is_not_an_account_is_left_out_of_the_walk_one_account_at_a_time()
    {
        // The fixture only means what it says if the scan's own rule leaves the key out.
        Assert.Equal([WalkedAccount],
            RegistryProductLists.AccountsOf([MachineAccount, NotAnAccount, WalkedAccount], []));
        Assert.DoesNotContain(Missed, Walk(Machine(unwalked: NotAnAccount), "S-1-1-0", MsiInstallContext.All),
            StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task A_program_under_a_key_whose_name_is_not_an_account_holds_its_patch_file_back_on_its_key()
    {
        var msi = Machine(unwalked: NotAnAccount);
        msi.KeyedRowResult[(Missed, 0)] = MsiError.NoMoreItems;

        var result = await Scan(msi, Fallback(unwalked: NotAnAccount), NotAnAccount);

        Assert.Equal(1, result.Census.StoppedProductLists);
        Assert.Equal(0, result.Census.RecoveredProductCount);
        Assert.DoesNotContain(result.Installations!, i => string.Equals(i.ProductCode, Missed, StringComparison.OrdinalIgnoreCase));
        var row = PatchRow(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnlistedKey);
        Assert.False(row.WithheldScanWide);
    }

    [Fact]
    public async Task A_program_under_a_key_whose_name_is_not_an_account_that_Windows_will_not_answer_about_holds_its_patch_file_back_on_its_key()
    {
        var msi = Machine(unwalked: NotAnAccount);
        msi.KeyedRowResult[(Missed, 0)] = MsiError.BadConfiguration;

        var result = await Scan(msi, Fallback(unwalked: NotAnAccount), NotAnAccount);

        Assert.Equal(1, result.Census.StoppedProductLists);
        Assert.Equal(1, result.Census.UnansweredProductCount);
        Assert.Equal(0, result.Census.RecoveredProductCount);
        Assert.DoesNotContain(result.Installations!, i => string.Equals(i.ProductCode, Missed, StringComparison.OrdinalIgnoreCase));
        var row = PatchRow(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnlistedKey);
        Assert.False(row.WithheldScanWide);
    }

    [Fact]
    public async Task A_program_under_a_key_whose_name_is_not_an_account_that_no_walk_meets_holds_its_patch_file_back_on_its_key()
    {
        // Every walk ends cleanly, and only the registry names the program.
        var msi = Machine(unwalked: NotAnAccount, walkMeetsIt: false);
        msi.KeyedRowResult[(Missed, 0)] = MsiError.NoMoreItems;

        var result = await Scan(msi, Fallback(unwalked: NotAnAccount), NotAnAccount);

        Assert.Equal(0, result.Census.StoppedProductLists);
        Assert.Equal(0, result.Census.RecoveredProductCount);
        Assert.DoesNotContain(result.Installations!, i => string.Equals(i.ProductCode, Missed, StringComparison.OrdinalIgnoreCase));
        var row = PatchRow(result);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnlistedKey);
        Assert.False(row.WithheldScanWide);
    }

    [Fact]
    public async Task The_same_machine_where_no_walk_meets_the_key_and_no_such_program_offers_the_patch_file()
    {
        // Control for the test above.
        var msi = Machine(withMissed: false, NotAnAccount, walkMeetsIt: false);

        var result = await Scan(msi, Fallback(withMissed: false, NotAnAccount), NotAnAccount);

        var row = PatchRow(result);
        Assert.True(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
    }

    [Theory]
    [InlineData(UnwalkedAccount)]
    [InlineData(NotAnAccount)]
    public async Task The_same_machine_with_no_such_program_offers_the_patch_file(string unwalked)
    {
        // Control: nothing names the program anywhere, and the listed program's patch is offered.
        var msi = Machine(withMissed: false, unwalked);

        var result = await Scan(msi, Fallback(withMissed: false, unwalked), unwalked);

        var row = PatchRow(result);
        Assert.True(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
    }

    // ---- The machine and the fallback ----

    /// <summary>
    /// The machine as Windows walks it. Where <paramref name="walkMeetsIt"/> is false, the
    /// walks never meet the unwalked list and the walked account's list holds only its
    /// program, so every walk ends cleanly; the program under the unwalked key is then named
    /// only by the registry fallback.
    /// </summary>
    private static FakeMsiApi Machine(bool withMissed = true, string unwalked = UnwalkedAccount,
        bool walkMeetsIt = true)
    {
        var unwalkedNames = withMissed
            ? new List<string> { TooLong, Packed(Missed) }
            : new List<string> { TooLong };
        var msi = new FakeMsiApi
        {
            ProductLists = walkMeetsIt
                ?
                [
                    new FakeProductList(MsiInstallContext.Machine, null, [Packed(Before)]),
                    new FakeProductList(MsiInstallContext.UserUnmanaged, unwalked, unwalkedNames),
                    new FakeProductList(MsiInstallContext.UserUnmanaged, WalkedAccount, [Packed(Walked), TooLong]),
                ]
                :
                [
                    new FakeProductList(MsiInstallContext.Machine, null, [Packed(Before)]),
                    new FakeProductList(MsiInstallContext.UserUnmanaged, WalkedAccount, [Packed(Walked)]),
                ],
        };
        msi.SetProductProperty(Before, "LocalPackage", BeforeFile);
        msi.SetProductProperty(Walked, "LocalPackage", WalkedFile);
        msi.KeyedInstances[Walked] = [(WalkedAccount, MsiInstallContext.UserUnmanaged)];
        msi.AddPatch(Before, Patch, PatchFile, state: "2", uninstallable: "0");
        if (withMissed)
        {
            msi.SetProductProperty(Missed, "LocalPackage", MissedFile);
            msi.AddPatch(Missed, Patch, PatchFile, state: "1", uninstallable: "0");
        }
        return msi;
    }

    /// <summary>
    /// The lists, with the accounts walked one at a time given in place of those the lists
    /// hold. Where the unwalked list is under <see cref="UnwalkedAccount"/>, they are given by
    /// hand. Where it is under a key whose name is not an account, the keys under
    /// <c>UserData</c> are given as the registry holds them, the accounts by the scan's own rule
    /// over those keys, and that key's list by name as <see cref="RegistryProductLists"/> reads
    /// a name that is not an account: as a list that will not read.
    /// </summary>
    private static FakeProductLists Lists(FakeMsiApi msi, string unwalked = UnwalkedAccount)
    {
        var lists = new FakeProductLists(msi);
        if (unwalked == UnwalkedAccount)
        {
            lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = [WalkedAccount];
            return lists;
        }

        List<string> keys = [MachineAccount, unwalked, WalkedAccount];
        lists.OwnersInstead[MsiInstallContext.UserUnmanaged] = keys;
        lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = [.. RegistryProductLists.AccountsOf(keys, [])];
        lists.NamesInstead[(MsiInstallContext.UserUnmanaged, unwalked)] = null;
        return lists;
    }

    private static List<string> Walk(FakeMsiApi msi, string? sid, MsiInstallContext context)
    {
        var codes = new List<string>();
        for (uint index = 0; ; index++)
        {
            var code = new char[39];
            var sidBuffer = new char[187];
            var sidLength = (uint)sidBuffer.Length;
            var result = msi.EnumProducts(null, sid, context, index, code, out _, sidBuffer, ref sidLength);
            if (result != MsiError.Success) break;
            var text = new string(code).TrimEnd('\0');
            if (text.Length > 0) codes.Add(text);
        }
        return codes;
    }

    /// <summary>
    /// The parts of the registry fallback's reading these tests turn on, not every field the real
    /// reader fills: the listed program's key under
    /// the machine's subtree, and where <paramref name="withMissed"/> is set the missed
    /// program's key under the unwalked account, with the package records of its package and
    /// of the patch, and its code among the registry's.
    /// </summary>
    private static Func<Dictionary<string, RegisteredPackage>, CancellationToken, InstallerQueryService.FallbackRead>
        Fallback(bool withMissed = true, string unwalked = UnwalkedAccount) => (_, _) =>
    {
        var codes = new List<string> { Before, Walked };
        var entries = new List<RegistryProductEntry>
        {
            new(MachineAccount, Before, [Patch]),
            new(WalkedAccount, Walked, []),
        };
        var records = new List<RegistryPackageRecord>
        {
            new(Path.GetFullPath(BeforeFile), IsPatch: false, Before, MachineAccount),
            new(Path.GetFullPath(WalkedFile), IsPatch: false, Walked, WalkedAccount),
            new(Path.GetFullPath(PatchFile), IsPatch: true, Patch, MachineAccount),
        };
        var held = new Dictionary<string, IReadOnlyCollection<string>?>(StringComparer.OrdinalIgnoreCase)
        {
            [Before] = [Patch],
            [Walked] = [],
        };
        if (withMissed)
        {
            codes.Add(Missed);
            entries.Add(new RegistryProductEntry(unwalked, Missed, [Patch]));
            records.Add(new RegistryPackageRecord(Path.GetFullPath(MissedFile), IsPatch: false, Missed, unwalked));
            records.Add(new RegistryPackageRecord(Path.GetFullPath(PatchFile), IsPatch: true, Patch, unwalked));
            held[Missed] = [Patch];
        }

        var patchSets = codes.ToDictionary(c => c, _ => ProductPatchSet.AllNonRemovable, StringComparer.OrdinalIgnoreCase);
        return new InstallerQueryService.FallbackRead(
            0, codes.Count,
            RegistryProductCodes: codes.ToArray(),
            ProductPatchSets: patchSets,
            Reach: new EstablishedPatchReach(held,
                new Dictionary<string, IReadOnlyCollection<string>?>(StringComparer.OrdinalIgnoreCase)
                {
                    [Patch] = [Path.GetFullPath(PatchFile)],
                }),
            PackageRecords: records,
            ProductEntries: entries);
    };

    private static async Task<InstallerQueryResult> Scan(
        FakeMsiApi msi,
        Func<Dictionary<string, RegisteredPackage>, CancellationToken, InstallerQueryService.FallbackRead> fallback,
        string unwalked = UnwalkedAccount) =>
        await new InstallerQueryService(msi, (claimed, ct) => fallback(claimed, ct), productLists: Lists(msi, unwalked))
            .GetRegisteredPackagesAsync();

    private static bool Is(RegisteredPackage package, string file) =>
        package.LocalPackagePath.EndsWith(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase);

    private static RegisteredPackage PatchRow(InstallerQueryResult result) =>
        Assert.Single(result.Packages, p => Is(p, PatchFile));
}
