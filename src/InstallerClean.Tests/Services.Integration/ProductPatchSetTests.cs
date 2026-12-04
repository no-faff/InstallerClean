using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;
using Microsoft.Win32;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// What the registry's per-product patch listing reduces to, which is the reading
/// the superseded-patch condition rests on.
///
/// AN INTEGRATION TEST BECAUSE THE SUBJECT IS A REAL KEY LISTING. The reader takes a
/// <c>RegistryKey</c> and walks its subkeys, and the properties that matter are ones
/// a fake cannot have: that a value's registry TYPE decides whether it is accepted,
/// that a subkey with no value at all is distinguishable from one carrying a zero,
/// and that <c>AllPatches</c> sitting beside the subkeys is not read.
///
/// Writes are confined to a GUID-named key under HKCU and removed in a finally, so
/// nothing needs elevation and nothing outlives the test, exactly as
/// <see cref="LocalPackageValueTypeTests"/> does it.
///
/// THE PACKED KEY NAMES HERE ARE NOT REAL PACKED GUIDS AND DO NOT NEED TO BE. The
/// reader is handed the product key's own name and opens two subkeys under it; it
/// never parses either name. Unpacking is the caller's job and has its own tests.
/// </summary>
public class ProductPatchSetTests
{
    private const string Product = "0000000000000000000000000000AAAA";

    // TWO REAL PATCH KEY NAMES AND THE CODES THEY UNPACK TO, taken from the pairs
    // measured off one elevated machine's hive and pinned in
    // InstallerQueryServiceProductCodeUnpackTests. Real ones rather than invented
    // ones, because these fixtures are about what the reader makes of a name and an
    // expectation composed by applying the same reading of the format the code
    // applies would pass on a shared misunderstanding.
    //
    // THE OTHER FIXTURES IN THIS FILE STILL NAME THEIR PATCHES p1 AND p2, and that is
    // deliberate rather than an oversight: those tests are about the verdict, which
    // never parses a name, and their unparseable names now also exercise the arm where
    // the listing cannot be established while the verdict still reads clean.
    private const string PackedPatchOne = "4D54076CED4F5BA32BBD3E5FAD1CD4C9";
    private const string PatchOne = "{C67045D4-F4DE-3AB5-B2DB-E3F5DAC14D9C}";
    private const string PackedPatchTwo = "2D0058F6F08A743309184BE1178C95B2";
    private const string PatchTwo = "{6F8500D2-A80F-3347-9081-B41E71C8592B}";

    [Fact]
    public void Every_patch_declaring_a_zero_is_the_only_clean_answer()
    {
        WithProductsKey(products =>
        {
            Patch(products, "p1", uninstallable: 0);
            Patch(products, "p2", uninstallable: 0);

            var (set, keys, registrations, _) = Read(products);

            Assert.Equal(ProductPatchSet.AllNonRemovable, set);
            Assert.Equal(1, keys);
            Assert.Equal(2, registrations);
        });
    }

    [Fact]
    public void One_patch_declaring_non_zero_fails_the_whole_product()
    {
        // The condition is about the product, not the patch: any patch here that can
        // be uninstalled can reach for a superseded sibling's cached file, so one is
        // enough and the other patches' answers do not soften it.
        WithProductsKey(products =>
        {
            Patch(products, "p1", uninstallable: 0);
            Patch(products, "p2", uninstallable: 1);
            Patch(products, "p3", uninstallable: 0);

            var (set, _, registrations, _) = Read(products);

            Assert.Equal(ProductPatchSet.RemovablePatchPresent, set);
            // AND THE COUNT, WHICH THIS FIXTURE COULD CATCH AND DISCARDED. p2 ends
            // the read with p3 still unexamined, which is the shape the count can be
            // wrong on: until 3.0.0 the counter lived inside the loop and stopped at
            // 2. A registration is registered whether or not the read reached it.
            Assert.Equal(3, registrations);
        });
    }

    [Theory]
    // Stored as text, which is how the API side reports the same property. Accepting
    // it here would read an unanticipated store as a clean product, which is the one
    // direction that puts a file on the list.
    [InlineData(RegistryValueKind.String, "0")]
    // A 64-bit number, which is not what a REG_DWORD read yields.
    [InlineData(RegistryValueKind.QWord, 0L)]
    // A binary value, the shape a corrupt write leaves.
    [InlineData(RegistryValueKind.Binary, new byte[] { 0 })]
    public void A_value_that_is_not_an_int_leaves_the_set_unestablished(RegistryValueKind kind, object value)
    {
        WithProductsKey(products =>
        {
            using var patches = products.CreateSubKey($@"{Product}\Patches\p1", writable: true)!;
            patches.SetValue("Uninstallable", value, kind);

            var (set, _, registrations, _) = Read(products);

            Assert.Equal(ProductPatchSet.Unestablished, set);
            // Counted anyway: the registration is registered whatever the read made
            // of its value, which is what the shape figure is for. Only the verdict
            // withholds.
            Assert.Equal(1, registrations);
        });
    }

    /// <summary>
    /// One patch's record carries no Uninstallable value at all, which Windows Installer
    /// reads as a patch it will not uninstall, and the other's is a DWORD zero. Both are read
    /// as patches that cannot be uninstalled.
    /// </summary>
    [Fact]
    public void A_patch_carrying_no_Uninstallable_is_read_as_one_that_cannot_be_uninstalled()
    {
        WithProductsKey(products =>
        {
            using (var one = products.CreateSubKey($@"{Product}\Patches\{PackedPatchOne}", writable: true)!)
                one.SetValue("State", 1, RegistryValueKind.DWord);
            Patch(products, PackedPatchTwo, uninstallable: 0);

            var (set, codes, notRemovable) = ReadZeros(products);

            Assert.Equal(ProductPatchSet.AllNonRemovable, set);
            Assert.Equal(new[] { PatchOne, PatchTwo }.OrderBy(c => c), codes!.OrderBy(c => c));
            Assert.Equal(new[] { PatchOne, PatchTwo }.OrderBy(c => c), notRemovable.OrderBy(c => c));
        });
    }

    /// <summary>
    /// A patch whose record holds no Uninstallable value, beside one whose value is a
    /// DWORD one: the product holds a patch that can be uninstalled.
    /// </summary>
    [Fact]
    public void A_patch_carrying_no_Uninstallable_does_not_hide_one_that_can_be_uninstalled()
    {
        WithProductsKey(products =>
        {
            using (var one = products.CreateSubKey($@"{Product}\Patches\{PackedPatchOne}", writable: true)!)
                one.SetValue("State", 1, RegistryValueKind.DWord);
            Patch(products, PackedPatchTwo, uninstallable: 1);

            var (set, _, _) = ReadZeros(products);

            Assert.Equal(ProductPatchSet.RemovablePatchPresent, set);
        });
    }

    [Fact]
    public void A_positive_finding_outranks_an_unestablished_one_within_a_product()
    {
        // Both withhold, so the assertion is about which CAUSE the row carries: the
        // app knowing there is a removable patch is a finding, and being unable to
        // read one patch is not, so the finding is what gets said.
        WithProductsKey(products =>
        {
            Patch(products, "p1", uninstallable: 1);
            using var broken = products.CreateSubKey($@"{Product}\Patches\p2", writable: true)!;
            broken.SetValue("Uninstallable", "nonsense", RegistryValueKind.String);

            var (set, _, _, _) = Read(products);

            Assert.Equal(ProductPatchSet.RemovablePatchPresent, set);
        });
    }

    [Fact]
    public void A_product_with_no_Patches_key_is_clean_and_its_key_is_not_counted()
    {
        // WHAT THIS FIXTURE MAKES TRUE: the product key exists and carries no Patches
        // subkey at all. That is a product holding no registered patch, so it holds no
        // removable one, so nothing on it can be uninstalled and reach for a
        // superseded patch's cached file. The verdict says so.
        //
        // IT MUST NOT ANSWER Unestablished. THE TWO WAYS OF GETTING NOTHING ARE TOLD
        // APART: a key that exists and will not open THROWS, and the caller catches it
        // and writes Unestablished with its own failure cause, so nothing that fails to
        // open arrives here.
        //
        // AND THE VERDICT IS NOT ONLY CONSULTED FOR A PRODUCT SOME CANDIDATE PATCH IS
        // REGISTERED TO. The judged product set includes the patch file's own declared
        // targets, which name products holding no patch at all, so withholding on those
        // would withhold the superseded class on every ordinary machine.
        WithProductsKey(products =>
        {
            using var _ = products.CreateSubKey($@"{Product}\InstallProperties", writable: true)!;

            var (set, keys, registrations, codes) = Read(products);

            Assert.Equal(ProductPatchSet.AllNonRemovable, set);
            // AND THE SAME SENTENCE ABOUT THE LISTING, WHICH IS A SEPARATE ANSWER AND
            // NOT A RESTATEMENT. A product holding no registered patch holds a
            // complete, empty list of them, and the caller may act on that: a
            // recovered product whose list is empty can reach for no cached file at
            // all. NotNull is the assertion that matters. Null here would mean "nobody
            // established what this product holds", which is what every unreadable
            // reading returns, and it would keep every file back on this machine
            // rather than none.
            Assert.NotNull(codes);
            Assert.Empty(codes);
            // NOT COUNTED AND NOT PRESENT, WHICH IS WHAT KEEPS THIS FIXTURE
            // DISTINGUISHABLE FROM THE NEXT ONE. The two agree on the verdict and the
            // listing, deliberately, because they say the same thing about the machine.
            // The counter answers how usual it is for a product to carry the key at all,
            // and the out parameter tells the caller which of the two it read, which an
            // installation whose patch enumeration came back short turns on. Moving the
            // increment above the branch, or setting the parameter there, would make the
            // two fixtures indistinguishable in that respect.
            Assert.Equal(0, keys);
            Assert.Equal(0, registrations);
            Assert.False(PatchesKeyPresent(products));
        });
    }

    [Fact]
    public void An_empty_Patches_key_is_clean_and_says_so()
    {
        // WHAT THIS FIXTURE MAKES TRUE: the Patches key exists and lists nothing. The
        // key opened and the listing was complete, which is a reading of an empty set
        // rather than a failure to read one.
        //
        // IT IS THE PAIR TO THE ABSENT-KEY TEST ABOVE. Both answer the same verdict
        // and the same empty listing, because an absent list and an empty list say the
        // same thing about the machine. The key counter holds them apart, 1 here
        // against 0 there, and so does the out parameter saying the key is present. A
        // reader that stopped distinguishing them would still pass both assertions on
        // the verdict and would fail on these.
        WithProductsKey(products =>
        {
            using var _ = products.CreateSubKey($@"{Product}\Patches", writable: true)!;

            var (set, keys, registrations, codes) = Read(products);

            Assert.Equal(ProductPatchSet.AllNonRemovable, set);
            Assert.Equal(1, keys);
            Assert.Equal(0, registrations);
            // A listing that was taken and named nothing, which is the same answer the
            // absent key gives and reached the other way about. Empty rather than
            // null, for the same reason it is empty there.
            Assert.NotNull(codes);
            Assert.Empty(codes);
            Assert.True(PatchesKeyPresent(products));
        });
    }

    [Fact]
    public void The_listing_names_every_patch_even_where_the_verdict_stops_at_the_first()
    {
        // WHAT THIS FIXTURE MAKES TRUE: a product holding two registered patches,
        // BOTH of them declaring themselves uninstallable, so the verdict loop returns
        // at whichever the enumeration reaches first and never sees the other. The
        // listing must still name both.
        //
        // WHY BOTH ARE REMOVABLE RATHER THAN ONE. Key enumeration order is not
        // something a test may assume, and with one removable patch this would prove
        // the property only when the enumeration happened to reach that one first. With
        // both removable the loop returns early whichever it reaches, so the fixture
        // cannot pass by luck.
        //
        // WHAT IT IS GUARDING. The listing is what lets a product recovered by name be
        // judged against the files it can reach rather than against all of them, and a
        // listing built inside the verdict loop would come back SHORT exactly on the
        // products that hold something uninstallable, which is to say on the products
        // that can cost somebody a file. That version of this code would still pass
        // every other test in this file.
        WithProductsKey(products =>
        {
            Patch(products, PackedPatchOne, uninstallable: 1);
            Patch(products, PackedPatchTwo, uninstallable: 1);

            var (set, _, _, codes) = Read(products);

            Assert.Equal(ProductPatchSet.RemovablePatchPresent, set);
            Assert.NotNull(codes);
            Assert.Equal(
                new[] { PatchOne, PatchTwo }.OrderBy(c => c, StringComparer.OrdinalIgnoreCase),
                codes.OrderBy(c => c, StringComparer.OrdinalIgnoreCase));
        });
    }

    [Fact]
    public void One_patch_name_that_is_not_a_packed_guid_leaves_the_whole_listing_unestablished()
    {
        // WHAT THIS FIXTURE MAKES TRUE: two registered patches, one named in the packed
        // form and one whose name is not a packed GUID at all. The registry is saying
        // this product holds a patch and nothing here can turn that name into a code to
        // compare, so what the product holds is not established and it is judged against
        // every cached file rather than against the one code that did unpack.
        //
        // THE VERDICT IS THE CONTROL AND IT IS THE POINT OF ASSERTING IT. It reads
        // clean, exactly as it does without the unparseable name, so nothing else in
        // the reading has been disturbed and the listing is the only thing that changed.
        // A reader that skipped the bad name and returned the one good code would pass
        // the verdict assertion and fail here.
        WithProductsKey(products =>
        {
            Patch(products, PackedPatchOne, uninstallable: 0);
            Patch(products, "not-a-packed-guid", uninstallable: 0);

            var (set, _, registrations, codes) = Read(products);

            Assert.Equal(ProductPatchSet.AllNonRemovable, set);
            Assert.Equal(2, registrations);
            Assert.Null(codes);
        });
    }

    [Fact]
    public void AllPatches_is_not_read_even_when_it_contradicts_the_subkeys()
    {
        // THE TRAP THIS TEST EXISTS FOR, AND THIS TEST IS NOW THE ONLY LIVE GUARD ON
        // IT. The same key carries an AllPatches REG_MULTI_SZ that looks like a
        // ready-made list of exactly this, and on a machine holding superseded patches
        // it lists the applied patch alone and omits the superseded ones, so anything
        // built on it silently excludes the class the condition exists for. That was
        // measured on one machine while it still held superseded patches, and the
        // disagreement is ABOUT superseded patches: a machine that no longer holds any
        // has nothing to disagree about. This test plants the disagreement
        // instead of waiting for one: AllPatches names one patch, the subkeys hold a
        // second that is removable, and reading AllPatches would answer clean.
        WithProductsKey(products =>
        {
            using (var patches = products.CreateSubKey($@"{Product}\Patches", writable: true)!)
                patches.SetValue("AllPatches", new[] { "p1" }, RegistryValueKind.MultiString);
            Patch(products, "p1", uninstallable: 0);
            Patch(products, "p2", uninstallable: 1);

            var (set, _, registrations, _) = Read(products);

            Assert.Equal(ProductPatchSet.RemovablePatchPresent, set);
            Assert.Equal(2, registrations);
        });
    }

    [Fact]
    public void Two_readings_of_one_product_merge_to_the_worse()
    {
        // Both argument orders for every pair, so the merge cannot depend on which SID
        // subtree the walk reached first. A Theory would be the natural shape and
        // cannot be used: the enum is internal, and an internal parameter type on the
        // public method xUnit needs is a compile error.
        const ProductPatchSet clean =
            ProductPatchSet.AllNonRemovable;
        const ProductPatchSet unknown =
            ProductPatchSet.Unestablished;
        const ProductPatchSet removable =
            ProductPatchSet.RemovablePatchPresent;

        Assert.Equal(clean, InstallerQueryService.Worse(clean, clean));

        Assert.Equal(unknown, InstallerQueryService.Worse(clean, unknown));
        Assert.Equal(unknown, InstallerQueryService.Worse(unknown, clean));
        Assert.Equal(unknown, InstallerQueryService.Worse(unknown, unknown));

        Assert.Equal(removable, InstallerQueryService.Worse(clean, removable));
        Assert.Equal(removable, InstallerQueryService.Worse(removable, clean));
        Assert.Equal(removable, InstallerQueryService.Worse(unknown, removable));
        Assert.Equal(removable, InstallerQueryService.Worse(removable, unknown));
        Assert.Equal(removable, InstallerQueryService.Worse(removable, removable));
    }

    [Fact]
    public void Exactly_one_pair_of_readings_merges_to_the_value_that_permits()
    {
        // Taken over every pair the enum can produce rather than over the three named
        // above, so a value added to it is in this sweep without anybody having to put
        // it here, and a merge that let one through would have to be agreed here too.
        var permitting = (from a in Enum.GetValues<ProductPatchSet>()
                          from b in Enum.GetValues<ProductPatchSet>()
                          where InstallerQueryService.Worse(a, b) == ProductPatchSet.AllNonRemovable
                          select (a, b)).ToArray();

        Assert.Equal(
            new[] { (ProductPatchSet.AllNonRemovable, ProductPatchSet.AllNonRemovable) },
            permitting);
    }

    // An Uninstallable value of the wrong length is not a clean zero, and a REG_QWORD of
    // four bytes is read as the number it holds, as .NET 10 reads both.
    [Theory]
    [InlineData(RawRegistryValue.REG_DWORD, 0, ProductPatchSet.Unestablished)]
    [InlineData(RawRegistryValue.REG_DWORD, 2, ProductPatchSet.Unestablished)]
    [InlineData(RawRegistryValue.REG_QWORD, 4, ProductPatchSet.AllNonRemovable)]
    public void An_uninstallable_value_is_a_number_only_at_its_full_length(int type, int length, ProductPatchSet expected)
    {
        WithProductsKey(products =>
        {
            using var patch = products.CreateSubKey($@"{Product}\Patches\p1", writable: true)!;
            RawRegistryValue.Write(patch, "Uninstallable", type, new byte[length]);
            patch.SetValue("State", 2, RegistryValueKind.DWord);

            var (set, _, _, _) = Read(products);

            Assert.Equal(expected, set);
        });
    }

    /// <summary>
    /// One patch's Uninstallable is a DWORD zero, and it is read as zero. The other's is
    /// the text "0": that patch is listed and not read as zero.
    /// </summary>
    [Fact]
    public void A_patch_is_read_as_zero_only_where_its_value_is_a_DWORD_zero()
    {
        WithProductsKey(products =>
        {
            Patch(products, PackedPatchOne, uninstallable: 0);
            using (var two = products.CreateSubKey($@"{Product}\Patches\{PackedPatchTwo}", writable: true)!)
                two.SetValue("Uninstallable", "0", RegistryValueKind.String);

            var (set, codes, zeros) = ReadZeros(products);

            Assert.Equal(ProductPatchSet.Unestablished, set);
            Assert.Equal(new[] { PatchOne, PatchTwo }.OrderBy(c => c), codes!.OrderBy(c => c));
            Assert.Equal(new[] { PatchOne }, zeros);
        });
    }

    /// <summary>
    /// The listing names a patch whose key has gone by the time it is opened, as when the
    /// patch is unregistered between the two. It stays in the listing, holds nothing, and
    /// is not read as zero, its value never having been read.
    /// </summary>
    [Fact]
    public void A_listed_patch_whose_key_has_gone_at_open_is_listed_and_not_read_as_zero()
    {
        WithProductsKey(products =>
        {
            Patch(products, PackedPatchOne, uninstallable: 0);

            var forTests = RegistryNames.CallsForTests;
            RegistryNames.CallsForTests = (key, calls) =>
                key.Name.EndsWith(@"\Patches", StringComparison.OrdinalIgnoreCase)
                    ? new AlsoNames(calls, PackedPatchTwo)
                    : calls;
            try
            {
                var (set, codes, zeros) = ReadZeros(products);

                Assert.Equal(ProductPatchSet.AllNonRemovable, set);
                Assert.Equal(new[] { PatchOne, PatchTwo }.OrderBy(c => c), codes!.OrderBy(c => c));
                Assert.Equal(new[] { PatchOne }, zeros);
            }
            finally
            {
                RegistryNames.CallsForTests = forTests;
            }
        });
    }

    /// <summary>
    /// A patch key the account is refused the rights to read is one whose Uninstallable
    /// was never read: the product is left unestablished, the patch stays in the listing,
    /// which is built from the key's names, and it is not read as zero.
    /// </summary>
    [Fact]
    public void A_patch_key_that_will_not_open_leaves_the_set_unestablished_and_the_listing_standing()
    {
        WithProductsKey(products =>
        {
            Patch(products, PackedPatchOne, uninstallable: 0);
            SetDeny(products, PackedPatchOne, add: true);
            try
            {
                var (set, codes, zeros) = ReadZeros(products);

                Assert.Equal(ProductPatchSet.Unestablished, set);
                Assert.Equal(new[] { PatchOne }, codes);
                Assert.Empty(zeros);
            }
            finally
            {
                SetDeny(products, PackedPatchOne, add: false);
            }
        });
    }

    /// <summary>
    /// Adds or removes a rule denying the running account the rights a read of a patch
    /// key asks for. The key is opened here for its permissions alone, which the rule
    /// does not deny, so the test can take the rule off again.
    /// </summary>
    private static void SetDeny(RegistryKey products, string patchName, bool add)
    {
        using var key = products.OpenSubKey($@"{Product}\Patches\{patchName}",
            RegistryKeyPermissionCheck.ReadWriteSubTree,
            RegistryRights.ChangePermissions | RegistryRights.ReadPermissions)!;
        var security = key.GetAccessControl();
        var rule = new RegistryAccessRule(WindowsIdentity.GetCurrent().User!,
            RegistryRights.QueryValues | RegistryRights.EnumerateSubKeys, AccessControlType.Deny);
        if (add) security.AddAccessRule(rule);
        else security.RemoveAccessRule(rule);
        key.SetAccessControl(security);
    }

    private static (ProductPatchSet Set, IReadOnlyCollection<string>? Codes, IReadOnlyCollection<string> Zeros)
        ReadZeros(RegistryKey products)
    {
        var keys = 0;
        var registrations = 0;
        var set = InstallerQueryService.ReadProductPatchSet(
            products, Product, ref keys, ref registrations, out var codes, out _, out var zeros,
            CancellationToken.None);
        return (set, codes, zeros);
    }

    /// <summary>
    /// A key's own subkey listing with one more name after the last, whose subkey is not
    /// there.
    /// </summary>
    private sealed class AlsoNames(RegistryNames.IKeyCalls calls, string extra) : RegistryNames.IKeyCalls
    {
        private int _count;

        public int QueryCounts(out int subKeys, out int values)
        {
            var result = calls.QueryCounts(out subKeys, out values);
            _count = subKeys;
            subKeys++;
            return result;
        }

        public int EnumKey(int index, char[] name, ref int nameLength)
        {
            if (index != _count) return calls.EnumKey(index, name, ref nameLength);
            extra.CopyTo(0, name, 0, extra.Length);
            nameLength = extra.Length;
            return 0;
        }

        public int EnumValue(int index, char[] name, ref int nameLength) =>
            calls.EnumValue(index, name, ref nameLength);

        public void MarkHandleInvalid() => calls.MarkHandleInvalid();
    }

    private static void Patch(RegistryKey products, string name, int uninstallable)
    {
        using var patch = products.CreateSubKey($@"{Product}\Patches\{name}", writable: true)!;
        patch.SetValue("Uninstallable", uninstallable, RegistryValueKind.DWord);
        patch.SetValue("State", 2, RegistryValueKind.DWord);
    }

    private static (ProductPatchSet Set, int Keys, int Registrations, IReadOnlyCollection<string>? Codes)
        Read(RegistryKey products)
    {
        var keys = 0;
        var registrations = 0;
        var set = InstallerQueryService.ReadProductPatchSet(
            products, Product, ref keys, ref registrations, out var codes, out _, out _, CancellationToken.None);
        return (set, keys, registrations, codes);
    }

    private static bool PatchesKeyPresent(RegistryKey products)
    {
        var keys = 0;
        var registrations = 0;
        InstallerQueryService.ReadProductPatchSet(
            products, Product, ref keys, ref registrations, out _, out var present, out _, CancellationToken.None);
        return present;
    }

    /// <summary>
    /// Creates a throwaway HKCU key to stand in for a SID subtree's Products key,
    /// runs the body against it, and removes it whatever happens. Same shape and same
    /// reasoning as <see cref="LocalPackageValueTypeTests"/>'s own helper.
    /// </summary>
    private static void WithProductsKey(Action<RegistryKey> body)
    {
        var path = $@"Software\InstallerCleanTests\{Guid.NewGuid():N}";
        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(path, writable: true);
            Assert.NotNull(key);
            body(key);
        }
        finally
        {
            try { Registry.CurrentUser.DeleteSubKeyTree(path, throwOnMissingSubKey: false); }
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
