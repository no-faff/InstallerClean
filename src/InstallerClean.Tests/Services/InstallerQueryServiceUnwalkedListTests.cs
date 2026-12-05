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
/// back on that key alone.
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
    public async Task The_same_machine_with_no_such_program_offers_the_patch_file()
    {
        // Control: nothing names the program anywhere, and the listed program's patch is offered.
        var msi = Machine(withMissed: false);

        var result = await Scan(msi, Fallback(withMissed: false));

        var row = PatchRow(result);
        Assert.True(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
    }

    // ---- The machine and the fallback ----

    private static FakeMsiApi Machine(bool withMissed = true)
    {
        var unwalked = withMissed
            ? new List<string> { TooLong, Packed(Missed) }
            : new List<string> { TooLong };
        var msi = new FakeMsiApi
        {
            ProductLists =
            [
                new FakeProductList(MsiInstallContext.Machine, null, [Packed(Before)]),
                new FakeProductList(MsiInstallContext.UserUnmanaged, UnwalkedAccount, unwalked),
                new FakeProductList(MsiInstallContext.UserUnmanaged, WalkedAccount, [Packed(Walked), TooLong]),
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

    private static FakeProductLists Lists(FakeMsiApi msi)
    {
        var lists = new FakeProductLists(msi);
        lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = [WalkedAccount];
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
        Fallback(bool withMissed = true) => (_, _) =>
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
            entries.Add(new RegistryProductEntry(UnwalkedAccount, Missed, [Patch]));
            records.Add(new RegistryPackageRecord(Path.GetFullPath(MissedFile), IsPatch: false, Missed, UnwalkedAccount));
            records.Add(new RegistryPackageRecord(Path.GetFullPath(PatchFile), IsPatch: true, Patch, UnwalkedAccount));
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
        Func<Dictionary<string, RegisteredPackage>, CancellationToken, InstallerQueryService.FallbackRead> fallback) =>
        await new InstallerQueryService(msi, (claimed, ct) => fallback(claimed, ct), productLists: Lists(msi))
            .GetRegisteredPackagesAsync();

    private static bool Is(RegisteredPackage package, string file) =>
        package.LocalPackagePath.EndsWith(Path.GetFileName(file), StringComparison.OrdinalIgnoreCase);

    private static RegisteredPackage PatchRow(InstallerQueryResult result) =>
        Assert.Single(result.Packages, p => Is(p, PatchFile));
}
