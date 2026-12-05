using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// A product key under <c>UserData</c> whose name is not a program code. Where the registry
/// holds one, the scan reads the published lists that account's programs are listed in and
/// asks Windows about every code they name, so a program the walk left out is recovered and
/// asked as any recovered program is. The walk-derived offer is withheld unless those lists
/// account for the key: every list read, no name in them that is not a code, and every code
/// in them settled in its list's own account and context. The superseded class is withheld
/// on every such key but one whose account's lists account for it and name nothing, or only
/// per-machine programs, under the system account, or only programs the account installed per
/// user, managed or not, under any other, whichever account the scan runs as. A code the
/// account's managed list names is that managed installation alone, wherever else it is
/// published.
///
/// Every machine here holds one per-machine program, which the walk returns and whose cached
/// package it claims. The walk returns nothing else: a program a published list names is
/// found only by asking.
/// </summary>
public class InstallerQueryServicePublishedListTests
{
    private const string Before = "{11111111-1111-1111-1111-111111111111}";
    private const string Missed = "{22222222-2222-2222-2222-222222222222}";
    private const string Theirs = "{33333333-3333-3333-3333-333333333333}";
    private const string Managed = "{44444444-4444-4444-4444-444444444444}";
    private const string Account = "S-1-5-21-100-200-300-1001";
    private const string LocalSystem = "S-1-5-18";

    // Forty characters: too long to be a packed code.
    private const string TooLong = "ICTRIPZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ";

    private static string Packed(string code) => InstallerQueryService.PackRegistryCode(code)!;

    private static FakeMsiApi Machine()
    {
        var msi = new FakeMsiApi
        {
            ProductLists = [new FakeProductList(MsiInstallContext.Machine, null, [Packed(Before)])],
        };
        msi.SetProductProperty(Before, "LocalPackage", @"C:\Windows\Installer\published-list-before.msi");
        return msi;
    }

    // A fallback that read the registry's product keys: Before's, and the given number of
    // keys whose name is not a code under each account. The process runs as the signed-in
    // account unless a test says otherwise.
    private static InstallerQueryService.FallbackReader Fallback(Dictionary<string, int>? unparseableByAccount,
        string? runningAccount = Account) =>
        (_, _) => new InstallerQueryService.FallbackRead(
            0, 1 + (unparseableByAccount?.Values.Sum() ?? 0),
            RegistryProductCodes: [Before],
            UnparseableProductKeyNames: unparseableByAccount?.Values.Sum() ?? 0,
            UnparseableProductKeysByAccount: unparseableByAccount,
            RunningAccount: runningAccount);

    private static Task<InstallerQueryResult> Scan(FakeMsiApi msi, FakeProductLists lists,
        Dictionary<string, int>? unparseableByAccount, string? runningAccount = Account) =>
        new InstallerQueryService(msi, Fallback(unparseableByAccount, runningAccount), productLists: lists)
            .GetRegisteredPackagesAsync();

    [Fact]
    public async Task A_key_with_no_code_under_the_system_account_has_every_per_machine_code_asked()
    {
        var msi = Machine();
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.Machine, null)] = [Packed(Before), Packed(Missed)];

        var result = await Scan(msi, lists, new() { [LocalSystem] = 1 });

        Assert.Contains(result.Installations!, i => i.ProductCode == Missed);
        Assert.Equal(1, result.Census.PublishedCodesAsked);
        Assert.Equal(1, result.Census.RecoveredProductCount);
        Assert.Equal(0, result.Census.UnparseableProductKeysUnreachable);
        Assert.False(result.Census.RegistryProductUnaskable);
        Assert.Equal(0, result.UnaccountedProductCount);
    }

    /// <summary>
    /// Answers as the production reader does for a patch on the disk, naming
    /// <see cref="Before"/> as the product each patch file declares.
    /// </summary>
    private sealed class DeclaresBefore : IPackageIdentityReader
    {
        public PackageIdentity? Read(string filePath, bool isPatch, out string detail, out PackageReadRefusal refusal)
        {
            detail = string.Empty;
            refusal = PackageReadRefusal.WouldNotRead;
            return isPatch
                ? new PackageIdentity(string.Empty, true, new[] { Before })
                : new PackageIdentity(string.Empty, false, Array.Empty<string>());
        }

        public string? PackageCodeOf(string filePath) => null;

        public bool HoldsNoRevisionNumber(string filePath) => false;
    }

    [Fact]
    public async Task Beside_a_system_key_its_lists_account_for_a_patch_is_offered_unless_the_program_found_by_code_holds_it_applied()
    {
        // The system account's key, accounted for by a per-machine list naming a program the
        // walk left out, which is found by asking its code. The program the walk returned holds
        // patch P superseded. Where the program found by code holds P applied, it is asked
        // about P with every other installation and keeps P's cached file.
        const string Patch = "{77777777-7777-7777-7777-777777777777}";
        const string PatchFile = @"C:\Windows\Installer\published-list-patch.msp";

        async Task<InstallerQueryResult> ScanWith(bool missedHoldsItApplied, bool listHoldsANameThatIsNoCode = false)
        {
            var msi = Machine();
            msi.AddPatch(Before, Patch, PatchFile, state: "2", uninstallable: "0");
            msi.RouteAHolders.Add((Patch, Before));
            if (missedHoldsItApplied)
            {
                msi.AddPatch(Missed, Patch, PatchFile, state: "1", uninstallable: "0");
                msi.RouteAHolders.Add((Patch, Missed));
            }
            msi.PatchSequenceFor = (_, _) => FakeMsiApi.CannotApply;
            var lists = new FakeProductLists(msi);
            lists.PublishedInstead[(MsiInstallContext.Machine, null)] = listHoldsANameThatIsNoCode
                ? [Packed(Before), Packed(Missed), TooLong]
                : [Packed(Before), Packed(Missed)];

            // The registry's reading of every program's patch set, as the fallback gives one for
            // each product key; a program with none would hold back every patch it shares.
            var sets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase)
            {
                [Before] = ProductPatchSet.AllNonRemovable,
                [Missed] = ProductPatchSet.AllNonRemovable,
            };
            return await new InstallerQueryService(msi,
                    (_, _) => new InstallerQueryService.FallbackRead(0, 3,
                        RegistryProductCodes: [Before], UnparseableProductKeyNames: 1,
                        UnparseableProductKeysByAccount: new Dictionary<string, int> { [LocalSystem] = 1 },
                        ProductPatchSets: sets),
                    identityReader: new DeclaresBefore(), productLists: lists)
                .GetRegisteredPackagesAsync();
        }

        var held = await ScanWith(missedHoldsItApplied: true);
        var offered = await ScanWith(missedHoldsItApplied: false);
        var beside = await ScanWith(missedHoldsItApplied: false, listHoldsANameThatIsNoCode: true);

        Assert.Equal(1, held.Census.UnparseableKeysAccountedFor);
        Assert.Equal(0, held.UnaccountedProductCount);
        Assert.Contains(held.Installations!, i => i.ProductCode == Missed);
        Assert.Contains(held.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && !p.IsRemovable);
        // A name in the list that is not a code is a program nothing asked: the key holds P.
        Assert.Equal(1, beside.UnaccountedProductCount);
        Assert.Contains(beside.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && !p.IsRemovable);
        Assert.Equal(0, offered.UnaccountedProductCount);
        Assert.Contains(offered.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && p.IsRemovable);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    [InlineData(false, true, true)]
    [InlineData(true, true, true)]
    [InlineData(false, false, true)]
    [InlineData(true, false, true)]
    public async Task Beside_a_key_its_accounts_own_lists_account_for_a_patch_is_offered_unless_the_per_user_program_holds_it_applied(
        bool walked, bool managed, bool scanRunsAsAnotherAccount)
    {
        // The key of the account the scan runs as, or of another account with the scan running
        // as a different one, accounted for by the account's own lists naming a program it
        // installed per user, unmanaged or managed, which the walk returns or which is found
        // only by asking its code. Windows answers a managed program's patches the same to
        // every account, from its key under Installer\Managed, and another account's unmanaged
        // program's from its key under UserData, which is named by its code wherever Windows
        // answered for it. A managed program is published in the
        // account's managed list and in its own hive's list both, as Windows publishes one. The
        // per-machine program the walk returned holds patch P superseded. Where the per-user
        // program holds P applied, it is asked about P in its own account and context and keeps
        // P's cached file. Route A names only the per-machine holder, so the per-user program is
        // asked because the walk or the recovery listed it.
        const string Patch = "{77777777-7777-7777-7777-777777777777}";
        const string PatchFile = @"C:\Windows\Installer\published-list-user-patch.msp";

        async Task<InstallerQueryResult> ScanWith(bool theirsHoldsItApplied, bool listHoldsANameThatIsNoCode = false)
        {
            var msi = Machine();
            msi.AddPatch(Before, Patch, PatchFile, state: "2", uninstallable: "0");
            msi.RouteAHolders.Add((Patch, Before));
            var context = managed ? MsiInstallContext.UserManaged : MsiInstallContext.UserUnmanaged;
            msi.KeyedInstances[Theirs] = [(Account, context)];
            msi.SetProductProperty(Theirs, "LocalPackage", @"C:\Windows\Installer\published-list-theirs.msi");
            if (theirsHoldsItApplied)
                msi.AddPatch(Theirs, Patch, PatchFile, state: "1", uninstallable: "0");
            msi.PatchSequenceFor = (_, _) => FakeMsiApi.CannotApply;
            var lists = new FakeProductLists(msi);
            List<string> own = listHoldsANameThatIsNoCode ? [Packed(Theirs), TooLong] : [Packed(Theirs)];
            if (walked)
            {
                msi.ProductLists!.Add(new FakeProductList(context, Account, [Packed(Theirs)]));
                msi.WalkInstances[Theirs] = (Account, context);
            }
            lists.PublishedInstead[(context, Account)] = own;
            if (managed) lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [Packed(Theirs)];

            var sets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase)
            {
                [Before] = ProductPatchSet.AllNonRemovable,
                [Theirs] = ProductPatchSet.AllNonRemovable,
            };
            return await new InstallerQueryService(msi,
                    (_, _) => new InstallerQueryService.FallbackRead(0, 2,
                        RegistryProductCodes: [Before], UnparseableProductKeyNames: 1,
                        UnparseableProductKeysByAccount: new Dictionary<string, int> { [Account] = 1 },
                        ProductPatchSets: sets,
                        RunningAccount: scanRunsAsAnotherAccount ? "S-1-5-21-100-200-300-1002" : Account),
                    identityReader: new DeclaresBefore(), productLists: lists)
                .GetRegisteredPackagesAsync();
        }

        var held = await ScanWith(theirsHoldsItApplied: true);
        var offered = await ScanWith(theirsHoldsItApplied: false);
        var beside = await ScanWith(theirsHoldsItApplied: false, listHoldsANameThatIsNoCode: true);

        Assert.Equal(1, held.Census.UnparseableKeysAccountedFor);
        Assert.Equal(walked ? 0 : 1, held.Census.RecoveredProductCount);
        Assert.Equal(0, held.UnaccountedProductCount);
        Assert.False(held.Census.RegistryProductUnaskable);
        Assert.Contains(held.Installations!, i => i.ProductCode == Theirs && i.UserSid == Account
            && i.Context == (int)(managed ? MsiInstallContext.UserManaged : MsiInstallContext.UserUnmanaged));
        Assert.Contains(held.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && !p.IsRemovable);
        // A name in the list that is not a code is a program nothing asked: the key holds P.
        Assert.Equal(1, beside.UnaccountedProductCount);
        Assert.Contains(beside.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && !p.IsRemovable);
        Assert.Equal(0, offered.UnaccountedProductCount);
        Assert.Contains(offered.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && p.IsRemovable);
    }

    public enum KeyCase
    {
        SystemListsAccountFor, SystemListsNameAPerUserProgram, SystemListsHoldANameThatIsNoCode,
        SystemOwnListHoldsANameThatIsNoCode, SystemCodeNotInstalled, SystemCodeUnanswered, SystemListUnread,
        SystemListsEmpty,
        RunningAccountsListsAccountFor, RunningAccountsListsHoldANameThatIsNoCode, RunningAccountsListsEmpty,
        RunningAccountsListsNameAManagedProgram, RunningAccountsListsNameAManagedAndAPerUserProgram,
        RunningAccountsManagedProgramIsInBothLists, AnotherAccountTheScanDoesNotRunAs,
        AManagedProgramOfAnAccountTheScanDoesNotRunAs, RunningAccountsBothListsNameAProgramAnsweredUnmanaged,
        AnotherAccountsManagedProgramIsInBothLists, ScanAsTheSystemAccountManagedProgramIsInBothLists,
        AnotherAccountsListsNameAManagedAndAPerUserProgram, RunningAccountUnreadManagedProgram,
        AManagedProgramOfAnAccountWhoseHiveIsNotLoaded,
        ScanRunsAsTheSystemAccount, RunningAccountUnread,
        Unreachable, SystemAndUnreachable, SystemAndRunningAccountsListsAccountFor,
        AnotherAccountsProgramNotInstalled, AnotherAccountsProgramUnanswered,
        AnotherAccountsListsHoldANameThatIsNoCode, ScanAsTheSystemAccountListsHoldANameThatIsNoCode,
        AnotherAccountsListsEmpty, ScanAsTheSystemAccountListsEmpty,
    }

    [Theory]
    [InlineData(KeyCase.SystemListsAccountFor, 0, 1)]
    [InlineData(KeyCase.SystemListsNameAPerUserProgram, 1, 0)]
    [InlineData(KeyCase.SystemListsHoldANameThatIsNoCode, 1, 0)]
    [InlineData(KeyCase.SystemOwnListHoldsANameThatIsNoCode, 1, 0)]
    [InlineData(KeyCase.SystemCodeNotInstalled, 1, 0)]
    [InlineData(KeyCase.SystemCodeUnanswered, 2, 0)]
    [InlineData(KeyCase.SystemListUnread, 1, 0)]
    [InlineData(KeyCase.SystemListsEmpty, 0, 1)]
    [InlineData(KeyCase.RunningAccountsListsAccountFor, 0, 1)]
    [InlineData(KeyCase.RunningAccountsListsHoldANameThatIsNoCode, 1, 0)]
    [InlineData(KeyCase.RunningAccountsListsEmpty, 0, 1)]
    [InlineData(KeyCase.AnotherAccountsListsEmpty, 0, 1)]
    [InlineData(KeyCase.ScanAsTheSystemAccountListsEmpty, 0, 1)]
    [InlineData(KeyCase.RunningAccountsListsNameAManagedProgram, 0, 1)]
    [InlineData(KeyCase.RunningAccountsListsNameAManagedAndAPerUserProgram, 0, 1)]
    [InlineData(KeyCase.RunningAccountsManagedProgramIsInBothLists, 0, 1)]
    [InlineData(KeyCase.AManagedProgramOfAnAccountTheScanDoesNotRunAs, 0, 1)]
    [InlineData(KeyCase.RunningAccountsBothListsNameAProgramAnsweredUnmanaged, 1, 0)]
    [InlineData(KeyCase.AnotherAccountsManagedProgramIsInBothLists, 0, 1)]
    [InlineData(KeyCase.ScanAsTheSystemAccountManagedProgramIsInBothLists, 0, 1)]
    [InlineData(KeyCase.AnotherAccountsListsNameAManagedAndAPerUserProgram, 0, 1)]
    [InlineData(KeyCase.RunningAccountUnreadManagedProgram, 0, 1)]
    [InlineData(KeyCase.AManagedProgramOfAnAccountWhoseHiveIsNotLoaded, 1, 0)]
    [InlineData(KeyCase.AnotherAccountTheScanDoesNotRunAs, 0, 1)]
    [InlineData(KeyCase.ScanRunsAsTheSystemAccount, 0, 1)]
    [InlineData(KeyCase.RunningAccountUnread, 0, 1)]
    [InlineData(KeyCase.AnotherAccountsProgramNotInstalled, 1, 0)]
    [InlineData(KeyCase.AnotherAccountsProgramUnanswered, 2, 0)]
    [InlineData(KeyCase.AnotherAccountsListsHoldANameThatIsNoCode, 1, 0)]
    [InlineData(KeyCase.ScanAsTheSystemAccountListsHoldANameThatIsNoCode, 1, 0)]
    [InlineData(KeyCase.Unreachable, 2, 0)]
    [InlineData(KeyCase.SystemAndUnreachable, 1, 1)]
    [InlineData(KeyCase.SystemAndRunningAccountsListsAccountFor, 0, 2)]
    public async Task Only_a_key_its_lists_account_for_in_a_shape_Windows_still_answers_for_leaves_the_superseded_class_unwithheld(
        KeyCase plant, int withheld, int accountedFor)
    {
        // The system account's key, accounted for by a per-machine list naming a program the
        // walk left out; the same with SYSTEM's own list naming a program it installed per
        // user; with the per-machine list holding a name that is not a code; with SYSTEM's own
        // list holding one; with the code it names not installed; with that code unanswered;
        // with the per-machine list unread; with all three of its lists read and naming nothing,
        // which publish no program the key could be.
        // The key of the account the scan runs as, accounted for by its own list naming a
        // program the account installed per user; the same with a name that is not a code
        // beside its program's; with that account's lists empty, with the scan running as that
        // account, another account or the system account; with its managed list naming a
        // managed program in place of its own list; with each list naming a program of its own,
        // one managed; with both lists naming one managed program; with the scan running as
        // another account, as the system account, or as an account it did not read; a managed
        // program with the scan running as another account; both lists naming a program
        // Windows answers for as unmanaged only; a managed program in both lists with the scan
        // running as another account or as the system account; and a managed program and an
        // unmanaged one of an account the scan does not run as; a managed program with the scan
        // running as an account it did not read; and a managed program of an account whose hive
        // is not loaded, so its own list does not read. Two keys under an account whose
        // hive is not loaded; the first and that one together, one key each; and the first with
        // the running account's first, one key each. With the scan running as another account,
        // the account's own per-user program that Windows lists no installation of, or will not
        // answer about, so it is not settled; and its lists holding a name that is not a code
        // beside its program's, with the scan running as another account or as the system
        // account. Another account's per-user program settles only where Windows answered for
        // it by its code, which it does through the program's key under UserData, so the key
        // with no code is not that program's.
        var msi = Machine();
        var lists = new FakeProductLists(msi);
        var keys = new Dictionary<string, int>();
        var system = plant is KeyCase.SystemListsAccountFor or KeyCase.SystemListsNameAPerUserProgram
            or KeyCase.SystemListsHoldANameThatIsNoCode or KeyCase.SystemOwnListHoldsANameThatIsNoCode
            or KeyCase.SystemCodeNotInstalled or KeyCase.SystemCodeUnanswered or KeyCase.SystemListUnread
            or KeyCase.SystemListsEmpty or KeyCase.SystemAndUnreachable or KeyCase.SystemAndRunningAccountsListsAccountFor;
        if (system)
        {
            lists.PublishedInstead[(MsiInstallContext.Machine, null)] = plant switch
            {
                KeyCase.SystemListsHoldANameThatIsNoCode => [Packed(Before), Packed(Missed), TooLong],
                KeyCase.SystemListUnread => null,
                KeyCase.SystemListsEmpty => [],
                _ => [Packed(Before), Packed(Missed)],
            };
            keys[LocalSystem] = 1;
        }
        if (plant == KeyCase.SystemOwnListHoldsANameThatIsNoCode)
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, LocalSystem)] = [TooLong];
        if (plant == KeyCase.SystemCodeNotInstalled) msi.NotInstalled.Add(Missed);
        if (plant == KeyCase.SystemCodeUnanswered) msi.KeyedRowResult[(Missed, 0)] = 1610;
        if (plant is KeyCase.RunningAccountsListsEmpty or KeyCase.AnotherAccountsListsEmpty
            or KeyCase.ScanAsTheSystemAccountListsEmpty)
        {
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [];
            keys[Account] = 1;
        }
        if (plant == KeyCase.SystemListsNameAPerUserProgram)
        {
            msi.KeyedInstances[Theirs] = [(LocalSystem, MsiInstallContext.UserUnmanaged)];
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, LocalSystem)] = [Packed(Theirs)];
        }
        if (plant is KeyCase.RunningAccountsListsAccountFor or KeyCase.RunningAccountsListsHoldANameThatIsNoCode
            or KeyCase.SystemAndRunningAccountsListsAccountFor or KeyCase.AnotherAccountTheScanDoesNotRunAs
            or KeyCase.ScanRunsAsTheSystemAccount or KeyCase.RunningAccountUnread
            or KeyCase.AnotherAccountsProgramNotInstalled or KeyCase.AnotherAccountsProgramUnanswered
            or KeyCase.AnotherAccountsListsHoldANameThatIsNoCode or KeyCase.ScanAsTheSystemAccountListsHoldANameThatIsNoCode)
        {
            msi.KeyedInstances[Theirs] = [(Account, MsiInstallContext.UserUnmanaged)];
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] =
                plant is KeyCase.RunningAccountsListsHoldANameThatIsNoCode or KeyCase.AnotherAccountsListsHoldANameThatIsNoCode
                    or KeyCase.ScanAsTheSystemAccountListsHoldANameThatIsNoCode
                    ? [Packed(Theirs), TooLong]
                    : [Packed(Theirs)];
            keys[Account] = 1;
        }
        if (plant == KeyCase.AnotherAccountsProgramNotInstalled) msi.NotInstalled.Add(Theirs);
        if (plant == KeyCase.AnotherAccountsProgramUnanswered) msi.KeyedRowResult[(Theirs, 0)] = 1610;
        if (plant is KeyCase.RunningAccountsListsNameAManagedProgram or KeyCase.AManagedProgramOfAnAccountTheScanDoesNotRunAs
            or KeyCase.RunningAccountUnreadManagedProgram or KeyCase.AManagedProgramOfAnAccountWhoseHiveIsNotLoaded)
        {
            if (plant == KeyCase.AManagedProgramOfAnAccountWhoseHiveIsNotLoaded) lists.HiveNotLoaded.Add(Account);
            msi.KeyedInstances[Theirs] = [(Account, MsiInstallContext.UserManaged)];
            lists.PublishedInstead[(MsiInstallContext.UserManaged, Account)] = [Packed(Theirs)];
            keys[Account] = 1;
        }
        if (plant is KeyCase.RunningAccountsListsNameAManagedAndAPerUserProgram
            or KeyCase.AnotherAccountsListsNameAManagedAndAPerUserProgram)
        {
            msi.KeyedInstances[Theirs] = [(Account, MsiInstallContext.UserUnmanaged)];
            msi.KeyedInstances[Managed] = [(Account, MsiInstallContext.UserManaged)];
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [Packed(Theirs)];
            lists.PublishedInstead[(MsiInstallContext.UserManaged, Account)] = [Packed(Managed)];
            keys[Account] = 1;
        }
        if (plant is KeyCase.RunningAccountsManagedProgramIsInBothLists
            or KeyCase.AnotherAccountsManagedProgramIsInBothLists
            or KeyCase.ScanAsTheSystemAccountManagedProgramIsInBothLists
            or KeyCase.RunningAccountsBothListsNameAProgramAnsweredUnmanaged)
        {
            // Windows publishes a managed program in the account's own hive as well, and
            // lists it in the managed context alone; the last case is a managed list naming a
            // program Windows answers for as unmanaged only, whose managed row nothing settles.
            msi.KeyedInstances[Theirs] = plant == KeyCase.RunningAccountsBothListsNameAProgramAnsweredUnmanaged
                ? [(Account, MsiInstallContext.UserUnmanaged)]
                : [(Account, MsiInstallContext.UserManaged)];
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [Packed(Theirs)];
            lists.PublishedInstead[(MsiInstallContext.UserManaged, Account)] = [Packed(Theirs)];
            keys[Account] = 1;
        }
        if (plant is KeyCase.Unreachable or KeyCase.SystemAndUnreachable)
        {
            lists.HiveNotLoaded.Add(Account);
            keys[Account] = plant == KeyCase.Unreachable ? 2 : 1;
        }

        var running = plant switch
        {
            KeyCase.AnotherAccountTheScanDoesNotRunAs or KeyCase.AManagedProgramOfAnAccountTheScanDoesNotRunAs
                or KeyCase.AnotherAccountsManagedProgramIsInBothLists
                or KeyCase.AnotherAccountsListsNameAManagedAndAPerUserProgram
                or KeyCase.AnotherAccountsProgramNotInstalled or KeyCase.AnotherAccountsProgramUnanswered
                or KeyCase.AnotherAccountsListsHoldANameThatIsNoCode
                or KeyCase.AnotherAccountsListsEmpty => "S-1-5-21-100-200-300-1002",
            KeyCase.ScanRunsAsTheSystemAccount or KeyCase.ScanAsTheSystemAccountManagedProgramIsInBothLists
                or KeyCase.ScanAsTheSystemAccountListsHoldANameThatIsNoCode
                or KeyCase.ScanAsTheSystemAccountListsEmpty => LocalSystem,
            KeyCase.RunningAccountUnread or KeyCase.RunningAccountUnreadManagedProgram => null,
            _ => Account,
        };
        var result = await Scan(msi, lists, keys, running);

        Assert.Equal(withheld, result.UnaccountedProductCount);
        Assert.Equal(accountedFor, result.Census.UnparseableKeysAccountedFor);
        Assert.Equal(
            result.Census.UnsettledEnumeratedProductCount + result.Census.UnansweredProductCount
                + result.Census.UnparseableProductKeyNames - result.Census.UnparseableKeysAccountedFor,
            result.UnaccountedProductCount);
        Assert.Equal(plant is KeyCase.Unreachable or KeyCase.SystemAndUnreachable or KeyCase.SystemCodeNotInstalled
                or KeyCase.SystemCodeUnanswered or KeyCase.SystemListUnread or KeyCase.SystemListsHoldANameThatIsNoCode
                or KeyCase.SystemOwnListHoldsANameThatIsNoCode or KeyCase.RunningAccountsListsHoldANameThatIsNoCode
                or KeyCase.RunningAccountsBothListsNameAProgramAnsweredUnmanaged
                or KeyCase.AManagedProgramOfAnAccountWhoseHiveIsNotLoaded
                or KeyCase.AnotherAccountsProgramNotInstalled or KeyCase.AnotherAccountsProgramUnanswered
                or KeyCase.AnotherAccountsListsHoldANameThatIsNoCode
                or KeyCase.ScanAsTheSystemAccountListsHoldANameThatIsNoCode,
            result.Census.RegistryProductUnaskable);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_published_list_holding_only_a_name_that_is_no_code_accounts_for_nothing(bool systemAccount)
    {
        // The account's published lists read, and the only name in them is one no call can
        // name. Nothing asked that program, so it could be the one whose records the key holds.
        var msi = Machine();
        var lists = new FakeProductLists(msi);
        var account = systemAccount ? LocalSystem : Account;
        if (systemAccount)
            lists.PublishedInstead[(MsiInstallContext.Machine, null)] = [TooLong];
        else
            lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [TooLong];

        var result = await Scan(msi, lists, new() { [account] = 1 });

        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
        Assert.Equal(0, result.Census.UnparseableKeysAccountedFor);
        Assert.Equal(1, result.UnaccountedProductCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Published_lists_that_read_whole_and_name_no_program_account_for_the_key(bool systemAccount)
    {
        // Every list the account's programs are published in reads, and none names a program.
        // A program whose records are under the key is published nowhere, so no Windows
        // Installer call can reach it, and patch P, which the program the walk returned holds
        // superseded, is listed. The fallback claims the key's own cached files by path, so the
        // walk-derived offer stands too.
        const string Patch = "{77777777-7777-7777-7777-777777777777}";
        const string PatchFile = @"C:\Windows\Installer\published-list-empty-patch.msp";
        var msi = Machine();
        msi.AddPatch(Before, Patch, PatchFile, state: "2", uninstallable: "0");
        msi.RouteAHolders.Add((Patch, Before));
        msi.PatchSequenceFor = (_, _) => FakeMsiApi.CannotApply;
        var lists = new FakeProductLists(msi);
        var account = systemAccount ? LocalSystem : Account;
        if (systemAccount) lists.PublishedInstead[(MsiInstallContext.Machine, null)] = [];
        lists.PublishedInstead[(MsiInstallContext.UserManaged, account)] = [];
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, account)] = [];
        var sets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase)
        {
            [Before] = ProductPatchSet.AllNonRemovable,
        };

        var result = await new InstallerQueryService(msi,
                (_, _) => new InstallerQueryService.FallbackRead(0, 2,
                    RegistryProductCodes: [Before], UnparseableProductKeyNames: 1,
                    UnparseableProductKeysByAccount: new Dictionary<string, int> { [account] = 1 },
                    ProductPatchSets: sets, RunningAccount: Account),
                identityReader: new DeclaresBefore(), productLists: lists)
            .GetRegisteredPackagesAsync();

        Assert.Contains(result.Installations!, i => i.ProductCode == Before);
        Assert.Equal(0, result.Census.PublishedCodesAsked);
        Assert.Equal(0, result.Census.UnparseableProductKeysUnreachable);
        Assert.False(result.Census.RegistryProductUnaskable);
        Assert.Equal(1, result.Census.UnparseableKeysAccountedFor);
        Assert.Equal(0, result.UnaccountedProductCount);
        Assert.Contains(result.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile) && p.IsRemovable);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Beside_a_key_its_accounts_lists_account_for_a_patch_walk_that_stops_there_is_read_one_list_at_a_time(
        bool listHoldsANameThatIsNoCode)
    {
        // The scan runs as another account. Windows Installer's walk of every patch list returns the
        // per-machine program's superseded patch P, then stops at the key with no code under
        // Account, whose own unmanaged patch list stops at its first row. Account's lists name
        // its one program, found by code, which holds no patch. Read one installation at a time,
        // the list gives nothing more, and P is offered. In the second case Account's list also
        // holds a name that is not a code, so the key is not accounted for, the map is given up,
        // and P keeps its cached file.
        const string Patch = "{77777777-7777-7777-7777-777777777777}";
        const string PatchFile = @"C:\Windows\Installer\published-list-stopped-patch.msp";
        var msi = Machine();
        msi.AddPatch(Before, Patch, PatchFile, state: "2", uninstallable: "0");
        msi.RouteAHolders.Add((Patch, Before));
        msi.RouteAListFailFrom[("S-1-1-0", MsiInstallContext.All)] = (1, 234);
        msi.RouteAListFailFrom[(Account, MsiInstallContext.UserUnmanaged)] = (0, 234);
        msi.KeyedInstances[Theirs] = [(Account, MsiInstallContext.UserUnmanaged)];
        msi.SetProductProperty(Theirs, "LocalPackage", @"C:\Windows\Installer\published-list-theirs.msi");
        msi.PatchSequenceFor = (_, _) => FakeMsiApi.CannotApply;
        var lists = new FakeProductLists(msi);
        lists.AccountsInstead[MsiInstallContext.UserManaged] = [];
        lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = [Account];
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] =
            listHoldsANameThatIsNoCode ? [Packed(Theirs), TooLong] : [Packed(Theirs)];
        lists.RecordNamesInstead[Account] = [Packed(Theirs), TooLong];
        var sets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase)
        {
            [Before] = ProductPatchSet.AllNonRemovable,
            [Theirs] = ProductPatchSet.AllNonRemovable,
        };

        var result = await new InstallerQueryService(msi,
                (_, _) => new InstallerQueryService.FallbackRead(0, 2,
                    RegistryProductCodes: [Before], UnparseableProductKeyNames: 1,
                    UnparseableProductKeysByAccount: new Dictionary<string, int> { [Account] = 1 },
                    ProductPatchSets: sets, RunningAccount: "S-1-5-21-100-200-300-1002"),
                identityReader: new DeclaresBefore(), productLists: lists)
            .GetRegisteredPackagesAsync();

        Assert.Equal(1, result.Census.StoppedPatchLists);
        Assert.Equal(listHoldsANameThatIsNoCode ? 0 : 1, result.Census.UnparseableKeysAccountedFor);
        Assert.Equal(listHoldsANameThatIsNoCode ? Array.Empty<string>() : new[] { Account },
            result.PatchListsReadByInstallation.Keys);
        Assert.Contains(result.Packages, p => p.LocalPackagePath == Path.GetFullPath(PatchFile)
            && p.IsRemovable == !listHoldsANameThatIsNoCode);
    }

    [Fact]
    public async Task A_key_with_no_code_under_a_signed_in_account_has_its_own_list_asked()
    {
        var msi = Machine();
        msi.KeyedInstances[Theirs] = [(Account, MsiInstallContext.UserUnmanaged)];
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [Packed(Theirs)];

        var result = await Scan(msi, lists, new() { [Account] = 1 });

        Assert.Contains(result.Installations!, i => i.ProductCode == Theirs && i.UserSid == Account
            && i.Context == (int)MsiInstallContext.UserUnmanaged);
        Assert.Contains((MsiInstallContext.UserManaged, (string?)Account), lists.PublishedAsked);
        Assert.Contains((MsiInstallContext.UserUnmanaged, (string?)Account), lists.PublishedAsked);
        Assert.Equal(1, result.Census.PublishedCodesAsked);
        Assert.False(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_key_with_no_code_under_an_account_whose_hive_is_not_loaded_withholds_the_walk_derived_offer()
    {
        // The account's own list is in its hive, so the codes of its programs cannot be read.
        var msi = Machine();
        var lists = new FakeProductLists(msi);
        lists.HiveNotLoaded.Add(Account);

        var result = await Scan(msi, lists, new() { [Account] = 1 });

        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.Equal(0, result.Census.PublishedCodesAsked);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_published_list_that_will_not_read_withholds_the_walk_derived_offer()
    {
        var msi = Machine();
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.Machine, null)] = null;

        var result = await Scan(msi, lists, new() { [LocalSystem] = 2 });

        Assert.Equal(2, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_published_code_Windows_will_not_answer_about_withholds_the_walk_derived_offer()
    {
        var msi = Machine();
        msi.KeyedRowResult[(Missed, 0)] = 1610;
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.Machine, null)] = [Packed(Before), Packed(Missed)];

        var result = await Scan(msi, lists, new() { [LocalSystem] = 1 });

        // Unanswered, and so not found installed: the key is not accounted for either.
        Assert.Equal(1, result.Census.UnansweredProductCount);
        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_published_code_Windows_lists_no_installation_of_withholds_the_walk_derived_offer()
    {
        // Windows Installer's walks leave out per-user programs that are advertised only, even
        // asked by code, and a program whose records sit under a name that is not its code can
        // be one.
        var msi = Machine();
        msi.NotInstalled.Add(Theirs);
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [Packed(Theirs)];

        var result = await Scan(msi, lists, new() { [Account] = 1 });

        Assert.Equal(1, result.Census.PublishedCodesAsked);
        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_program_SYSTEM_installed_per_user_withholds_the_walk_derived_offer_for_a_key_with_no_code_under_its_account()
    {
        // No walk lists such a program, asked by code or not, so the key could be its.
        var msi = Machine();
        msi.NotInstalled.Add(Theirs);
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, LocalSystem)] = [Packed(Theirs)];

        var result = await Scan(msi, lists, new() { [LocalSystem] = 1 });

        Assert.Contains((MsiInstallContext.Machine, (string?)null), lists.PublishedAsked);
        Assert.Contains((MsiInstallContext.UserManaged, (string?)LocalSystem), lists.PublishedAsked);
        Assert.Contains((MsiInstallContext.UserUnmanaged, (string?)LocalSystem), lists.PublishedAsked);
        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_key_with_no_code_the_count_holds_and_no_account_does_withholds_the_walk_derived_offer()
    {
        var msi = Machine();
        var lists = new FakeProductLists(msi);

        var result = await new InstallerQueryService(msi,
                (_, _) => new InstallerQueryService.FallbackRead(0, 4,
                    RegistryProductCodes: [Before], UnparseableProductKeyNames: 3,
                    UnparseableProductKeysByAccount: new Dictionary<string, int> { [LocalSystem] = 1 }),
                productLists: lists)
            .GetRegisteredPackagesAsync();

        Assert.Equal(2, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_code_in_an_accounts_own_list_is_not_settled_by_its_per_machine_installation()
    {
        // The walk lists the program per machine, and the account's own list names it too: to
        // Windows Installer those are two installations, and only the per-machine one was asked.
        var msi = Machine();
        msi.ProductLists![0] = new FakeProductList(MsiInstallContext.Machine, null, [Packed(Before), Packed(Theirs)]);
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.UserUnmanaged, Account)] = [Packed(Theirs)];

        var result = await Scan(msi, lists, new() { [Account] = 1 });

        Assert.Contains(result.Installations!, i => i.ProductCode == Theirs
            && i.Context == (int)MsiInstallContext.Machine);
        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task A_walked_code_whose_own_answer_did_not_settle_does_not_account_for_the_key()
    {
        // The walk lists the account's program, and the keyed ask about it does not read, so
        // which of its installations exist is not established.
        var msi = Machine();
        msi.ProductLists!.Add(new FakeProductList(MsiInstallContext.UserUnmanaged, Account, [Packed(Theirs)]));
        msi.WalkInstances[Theirs] = (Account, MsiInstallContext.UserUnmanaged);
        msi.KeyedRowResult[(Theirs, 0)] = 1610;
        var lists = new FakeProductLists(msi);

        var result = await Scan(msi, lists, new() { [Account] = 1 });

        Assert.Contains(result.Installations!, i => i.ProductCode == Theirs && i.UserSid == Account);
        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }

    [Fact]
    public async Task Where_no_key_lacks_a_code_no_published_list_is_read()
    {
        var msi = Machine();
        var lists = new FakeProductLists(msi);
        lists.PublishedInstead[(MsiInstallContext.Machine, null)] = [Packed(Before), Packed(Missed)];

        var result = await Scan(msi, lists, unparseableByAccount: null);

        Assert.Empty(lists.PublishedAsked);
        Assert.Equal(0, result.Census.PublishedCodesAsked);
        Assert.DoesNotContain(result.Installations!, i => i.ProductCode == Missed);
    }

    [Fact]
    public async Task A_key_with_no_code_whose_account_the_fallback_did_not_record_withholds_the_walk_derived_offer()
    {
        var msi = Machine();
        var lists = new FakeProductLists(msi);

        var result = await new InstallerQueryService(msi,
                (_, _) => new InstallerQueryService.FallbackRead(0, 2,
                    RegistryProductCodes: [Before], UnparseableProductKeyNames: 1),
                productLists: lists)
            .GetRegisteredPackagesAsync();

        Assert.Empty(lists.PublishedAsked);
        Assert.Equal(1, result.Census.UnparseableProductKeysUnreachable);
        Assert.True(result.Census.RegistryProductUnaskable);
    }
}
