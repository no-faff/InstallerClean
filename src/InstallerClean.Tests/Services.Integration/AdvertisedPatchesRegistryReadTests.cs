using InstallerClean.Interop;
using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Services;
using Microsoft.Win32;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// What <see cref="InstallerQueryService.ReadAdvertisedPatches"/> reads off a product's
/// advertised key, read from a real <c>RegistryKey</c>. The key standing in for
/// <c>Classes\Installer\Products</c> is built under a GUID-named key in HKCU and removed in a
/// finally, so nothing needs elevation and nothing outlives the test.
///
/// A list that will not read is null, and every reader holds the program's superseded patches
/// back on it.
/// </summary>
public class AdvertisedPatchesRegistryReadTests
{
    // A real product and patch code and the packed names Windows Installer writes them under.
    private const string ProductCode = "{F0C3E5D1-1ADE-321E-8167-68EF0DE699A5}";
    private const string PackedProduct = "1D5E3C0FEDA1E123187686FED06E995A";
    private const string PatchCode = "{6F8500D2-A80F-3347-9081-B41E71C8592B}";
    private const string PackedPatch = "2D0058F6F08A743309184BE1178C95B2";

    private const string PatchesKey = $@"{PackedProduct}\Patches";

    [Fact]
    public void Each_value_named_by_a_packed_code_is_a_patch_and_the_keys_own_list_and_default_value_are_not()
    {
        WithProducts(products =>
        {
            using (var patches = products.CreateSubKey(PatchesKey, writable: true)!)
            {
                patches.SetValue(PackedPatch, ":SP1.1;:#SP1.1", RegistryValueKind.String);
                patches.SetValue("Patches", new[] { PackedPatch }, RegistryValueKind.MultiString);
                patches.SetValue("", "default", RegistryValueKind.String);
            }

            Assert.Equal(new[] { PatchCode },
                InstallerQueryService.ReadAdvertisedPatches(products, ProductCode, CancellationToken.None));
        });
    }

    [Fact]
    public void A_product_key_with_no_Patches_key_lists_no_patch()
    {
        WithProducts(products =>
        {
            products.CreateSubKey(PackedProduct, writable: true)!.Dispose();

            Assert.Empty(InstallerQueryService.ReadAdvertisedPatches(products, ProductCode, CancellationToken.None)!);
        });
    }

    /// <summary>
    /// The registry holds the product's records, so a product key that is not there leaves
    /// its list unread.
    /// </summary>
    [Fact]
    public void A_product_key_that_is_not_there_leaves_the_list_unread()
    {
        WithProducts(products =>
            Assert.Null(InstallerQueryService.ReadAdvertisedPatches(products, ProductCode, CancellationToken.None)));
    }

    [Fact]
    public void A_value_named_by_anything_else_leaves_the_list_unread()
    {
        WithProducts(products =>
        {
            using (var patches = products.CreateSubKey(PatchesKey, writable: true)!)
            {
                patches.SetValue(PackedPatch, "", RegistryValueKind.String);
                patches.SetValue("not-a-code", "", RegistryValueKind.String);
            }

            Assert.Null(InstallerQueryService.ReadAdvertisedPatches(products, ProductCode, CancellationToken.None));
        });
    }

    [Fact]
    public void A_Patches_key_that_will_not_open_leaves_the_list_unread()
    {
        WithProducts(products =>
        {
            using (var patches = products.CreateSubKey(PatchesKey, writable: true)!)
                patches.SetValue(PackedPatch, "", RegistryValueKind.String);

            SetDeny(products, add: true);
            try
            {
                Assert.Null(InstallerQueryService.ReadAdvertisedPatches(products, ProductCode, CancellationToken.None));
            }
            finally
            {
                SetDeny(products, add: false);
            }
        });
    }

    [Fact]
    public void A_code_that_will_not_pack_leaves_the_list_unread()
    {
        WithProducts(products =>
            Assert.Null(InstallerQueryService.ReadAdvertisedPatches(products, "not-a-code", CancellationToken.None)));
    }

    /// <summary>
    /// The running account's advertised key is read for the product keys under that
    /// account in whatever case the product key's account is spelled, and a product key
    /// under any other account gets no list.
    /// </summary>
    [Fact]
    public void The_running_accounts_advertised_key_is_read_for_its_product_keys_in_any_case()
    {
        const string other = "S-1-5-21-1111111111-2222222222-3333333333-1001";
        WithProducts(root =>
        {
            using (var ownPatches = root.CreateSubKey(
                       $@"{RunningAs}\Software\Microsoft\Installer\Products\{PatchesKey}", writable: true)!)
                ownPatches.SetValue(PackedPatch, ":SP1.1;:#SP1.1", RegistryValueKind.String);
            var lists = new Dictionary<InstallerQueryService.AdvertisedListKey, IReadOnlyCollection<string>?>();

            InstallerQueryService.ReadEveryAdvertisedPatchList(root, root, RunningAs,
                [new(RunningAs.ToLowerInvariant(), ProductCode, []), new(other, ProductCode, [])], lists, null,
                CancellationToken.None);

            // The running account's product key also names its managed key, which is not
            // there in this fixture, so it leaves no entry.
            var read = Assert.Single(lists);
            Assert.Equal(new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.RunningAccountHive, RunningAs, ProductCode), read.Key);
            Assert.Equal(new[] { PatchCode }, read.Value);
        });
    }

    private static string ManagedPatchesKey(string account) =>
        $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\{account}\Installer\Products\{PatchesKey}";

    /// <summary>
    /// A user's managed product is read from the machine's
    /// <c>Installer\Managed\{account}\Installer\Products</c>, keyed as managed, for any
    /// account, whoever the scan runs as.
    /// </summary>
    [Fact]
    public void The_managed_key_is_read_for_a_users_product_key()
    {
        const string other = "S-1-5-21-1111111111-2222222222-3333333333-1001";
        WithProducts(root =>
        {
            using (var patches = root.CreateSubKey(ManagedPatchesKey(other), writable: true)!)
                patches.SetValue(PackedPatch, ":SP1.1;:#SP1.1", RegistryValueKind.String);
            var lists = new Dictionary<InstallerQueryService.AdvertisedListKey, IReadOnlyCollection<string>?>();

            InstallerQueryService.ReadEveryAdvertisedPatchList(root, root, RunningAs,
                [new(other, ProductCode, [])], lists, null, CancellationToken.None);

            var read = Assert.Single(lists);
            Assert.Equal(new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.Managed, other, ProductCode), read.Key);
            Assert.Equal(new[] { PatchCode }, read.Value);
        });
    }

    /// <summary>
    /// The running account's product key has an advertised list in its own hive and a
    /// managed one under the machine's, with a different patch in each. Both are read, under
    /// their own keys, and neither overwrites the other.
    /// </summary>
    [Fact]
    public void The_running_accounts_product_key_gets_both_its_own_hive_list_and_its_managed_list()
    {
        const string hivePatch = "{AC76BA86-7AD7-0000-2550-AC17014E6000}";
        const string hivePackedPatch = "68AB67CA7DA700005205CA7110E40600";
        WithProducts(root =>
        {
            using (var own = root.CreateSubKey(
                       $@"{RunningAs}\Software\Microsoft\Installer\Products\{PatchesKey}", writable: true)!)
                own.SetValue(hivePackedPatch, "", RegistryValueKind.String);
            using (var managed = root.CreateSubKey(ManagedPatchesKey(RunningAs), writable: true)!)
                managed.SetValue(PackedPatch, "", RegistryValueKind.String);
            var lists = new Dictionary<InstallerQueryService.AdvertisedListKey, IReadOnlyCollection<string>?>();

            InstallerQueryService.ReadEveryAdvertisedPatchList(root, root, RunningAs,
                [new(RunningAs, ProductCode, [])], lists, null, CancellationToken.None);

            Assert.Equal(2, lists.Count);
            Assert.Equal(new[] { hivePatch },
                lists[new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.RunningAccountHive, RunningAs, ProductCode)]);
            Assert.Equal(new[] { PatchCode },
                lists[new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.Managed, RunningAs, ProductCode)]);
        });
    }

    /// <summary>
    /// One key stands in for the machine's hive and for the hive of every loaded account.
    /// A per-machine product is read from the machine's advertised products, the running
    /// account's from that account's own, and another account's product gets no list.
    /// </summary>
    [Theory]
    [InlineData(RunningAs, true)]
    [InlineData("S-1-5-18", false)]
    [InlineData(null, false)]
    public void The_machines_advertised_key_and_the_running_accounts_own_are_each_read_for_their_own_product_keys(
        string? runningAs, bool readsTheRunningAccounts)
    {
        const string other = "S-1-5-21-1111111111-2222222222-3333333333-1001";
        const string otherPatch = "{AC76BA86-7AD7-0000-2550-AC17014E6000}";
        const string otherPackedPatch = "68AB67CA7DA700005205CA7110E40600";
        WithProducts(root =>
        {
            using (var machinePatches = root.CreateSubKey(
                       $@"SOFTWARE\Classes\Installer\Products\{PatchesKey}", writable: true)!)
                machinePatches.SetValue(PackedPatch, "", RegistryValueKind.String);
            using (var ownPatches = root.CreateSubKey(
                       $@"{RunningAs}\Software\Microsoft\Installer\Products\{PatchesKey}", writable: true)!)
                ownPatches.SetValue(otherPackedPatch, "", RegistryValueKind.String);
            var lists = new Dictionary<InstallerQueryService.AdvertisedListKey, IReadOnlyCollection<string>?>();

            InstallerQueryService.ReadEveryAdvertisedPatchList(root, root, runningAs,
                [new("S-1-5-18", ProductCode, []), new(RunningAs, ProductCode, []), new(other, ProductCode, [])],
                lists, null, CancellationToken.None);

            Assert.Equal(new[] { PatchCode },
                lists[new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.Machine, "S-1-5-18", ProductCode)]);
            Assert.False(lists.Keys.Any(key => key.Source != InstallerQueryService.AdvertisedPatchesSource.Managed
                && string.Equals(key.Product.Account, other, StringComparison.OrdinalIgnoreCase)));
            if (readsTheRunningAccounts)
                Assert.Equal(new[] { otherPatch },
                    lists[new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.RunningAccountHive, RunningAs, ProductCode)]);
            else
                Assert.False(lists.ContainsKey(new InstallerQueryService.AdvertisedListKey(InstallerQueryService.AdvertisedPatchesSource.RunningAccountHive, RunningAs, ProductCode)));
        });
    }

    private const string RunningAs = "S-1-5-21-1111111111-2222222222-3333333333-1002";

    /// <summary>
    /// The reader and the decider follow one rule. The machine's advertised key, the
    /// running account's own and each account's managed key each list the patch, the listing under <c>UserData</c> names it
    /// too, and for every account, context and running account the decider answers yes
    /// exactly where the rule names a key it can read or no key at all. A key the rule names
    /// and the reader did not read answers no, and fails this.
    /// </summary>
    [Theory]
    [InlineData(RunningAs)]
    [InlineData("S-1-5-18")]
    [InlineData(null)]
    public void The_decider_judges_a_listing_against_exactly_the_keys_the_reader_read(string? runningAs)
    {
        const string other = "S-1-5-21-1111111111-2222222222-3333333333-1001";
        string[] accounts = ["S-1-5-18", RunningAs, other];
        MsiInstallContext[] contexts =
            [MsiInstallContext.Machine, MsiInstallContext.UserUnmanaged, MsiInstallContext.UserManaged];
        WithProducts(root =>
        {
            foreach (var path in new[]
                     {
                         $@"SOFTWARE\Classes\Installer\Products\{PatchesKey}",
                         $@"{RunningAs}\Software\Microsoft\Installer\Products\{PatchesKey}",
                         $@"S-1-5-18\Software\Microsoft\Installer\Products\{PatchesKey}",
                         $@"{other}\Software\Microsoft\Installer\Products\{PatchesKey}",
                         ManagedPatchesKey(RunningAs),
                         ManagedPatchesKey("S-1-5-18"),
                         ManagedPatchesKey(other),
                     })
                using (var patches = root.CreateSubKey(path, writable: true)!)
                    patches.SetValue(PackedPatch, "", RegistryValueKind.String);
            var lists = new Dictionary<InstallerQueryService.AdvertisedListKey, IReadOnlyCollection<string>?>();

            InstallerQueryService.ReadEveryAdvertisedPatchList(root, root, runningAs,
                accounts.Select(account => new InstallerQueryService.RegistryProductEntry(account, ProductCode, []))
                    .ToList(),
                lists, null, CancellationToken.None);
            var fallback = new InstallerQueryService.FallbackRead(0, 0,
                AdvertisedPatches: lists, RunningAccount: runningAs);

            foreach (var account in accounts)
                foreach (var context in contexts)
                {
                    var source = InstallerQueryService.AdvertisedPatchesSourceFor(account, context, runningAs);
                    var because = $"{account}, {context}, running as {runningAs ?? "nobody read"}: {source}";
                    Assert.True(
                        InstallerQueryService.ListingCoversTheWalk(fallback, account, context, ProductCode, [PatchCode])
                            == (source != InstallerQueryService.AdvertisedPatchesSource.Unestablished),
                        because);
                    Assert.True(
                        InstallerQueryService.ListingCoversTheWalk(fallback, account, context, ProductCode, [])
                            == (source == InstallerQueryService.AdvertisedPatchesSource.None),
                        because);
                }
        });
    }

    [Fact]
    public void An_advertised_key_that_is_not_there_gives_no_product_a_list()
    {
        var lists = new Dictionary<InstallerQueryService.AdvertisedListKey, IReadOnlyCollection<string>?>();

        InstallerQueryService.ReadAdvertisedPatchLists(null, InstallerQueryService.AdvertisedPatchesSource.Machine,
            [new("S-1-5-18", ProductCode, [])], lists, null, CancellationToken.None);

        Assert.Empty(lists);
    }

    private static readonly RegistryRights DeniedRights =
        RegistryRights.QueryValues | RegistryRights.EnumerateSubKeys;

    private static void SetDeny(RegistryKey products, bool add)
    {
        using var key = products.OpenSubKey(PatchesKey, RegistryKeyPermissionCheck.ReadWriteSubTree,
            RegistryRights.ChangePermissions | RegistryRights.ReadPermissions)!;
        var security = key.GetAccessControl();
        var rule = new RegistryAccessRule(WindowsIdentity.GetCurrent().User!, DeniedRights,
            AccessControlType.Deny);
        if (add) security.AddAccessRule(rule);
        else security.RemoveAccessRule(rule);
        key.SetAccessControl(security);
    }

    private static void WithProducts(Action<RegistryKey> body)
    {
        var keyPath = $@"Software\InstallerCleanTests\{Guid.NewGuid():N}";
        try
        {
            using var products = Registry.CurrentUser.CreateSubKey(keyPath, writable: true);
            Assert.NotNull(products);
            body(products);
        }
        finally
        {
            try { Registry.CurrentUser.DeleteSubKeyTree(keyPath, throwOnMissingSubKey: false); }
            catch (Exception) { /* the test's verdict must not turn on the tidy-up */ }

            try
            {
                using var parent = Registry.CurrentUser.OpenSubKey(@"Software\InstallerCleanTests");
                if (parent is not null && parent.SubKeyCount == 0 && parent.ValueCount == 0)
                {
                    parent.Dispose();
                    Registry.CurrentUser.DeleteSubKey(@"Software\InstallerCleanTests", throwOnMissingSubKey: false);
                }
            }
            catch (Exception) { /* as above */ }
        }
    }
}
