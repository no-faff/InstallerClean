using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Models;
using InstallerClean.Services;
using Microsoft.Win32;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// What the registry fallback claims out of one account's subtree, for a registration
/// recording its cached package under <c>ManagedLocalPackage</c>, the name a per-user
/// managed installation uses, as well as or instead of <c>LocalPackage</c>.
///
/// AN INTEGRATION TEST FOR THE REASON <see cref="LocalPackageValueTypeTests"/> IS ONE:
/// the reader walks a real <c>RegistryKey</c>. The subtree is built under a GUID-named
/// key in HKCU standing in for <c>UserData</c> and removed in a finally, so nothing
/// needs elevation and nothing outlives the test.
///
/// THE CACHED FILES ARE CREATED, EMPTY, IN A FOLDER OF THE TEST'S OWN UNDER THE
/// TEMPORARY FOLDER, and removed with it. A recorded path that exists resolves, so a
/// claim reaches the dictionary as a location and not as a counted refusal, and the
/// fallback's own read of an unclaimed path has something to find.
/// Claims are matched on their leaf names, which carry a GUID each, because what the
/// resolver makes of the folder above them is a fact about the machine running the
/// suite.
/// </summary>
public class RegistryFallbackCachedPackageTests
{
    private const string Sid = "S-1-5-21-1000000000-1000000000-1000000000-1001";

    // Real packed key names and the codes they unpack to, as pinned in
    // InstallerQueryServiceProductCodeUnpackTests and used in ProductPatchSetTests.
    // Real ones, so the fallback's own unpacking names the patch the assertions
    // look up rather than an expectation composed from the same reading of the
    // format the code applies.
    private const string PackedPatch = "4D54076CED4F5BA32BBD3E5FAD1CD4C9";
    private const string PatchCode = "{C67045D4-F4DE-3AB5-B2DB-E3F5DAC14D9C}";
    private const string PackedProduct = "2D0058F6F08A743309184BE1178C95B2";

    [Fact]
    public void A_product_recording_its_package_only_under_ManagedLocalPackage_is_claimed()
    {
        WithSubtree(f =>
        {
            var managed = f.Files.Create("msi");
            using (var props = ProductValues(f))
                props.SetValue("ManagedLocalPackage", managed, RegistryValueKind.String);

            var (read, claimed) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, managed));
            Assert.Equal(1, read.UnclaimedProductFiles);
        });
    }

    [Fact]
    public void A_product_key_whose_name_is_no_code_has_both_its_cached_packages_claimed_and_is_counted()
    {
        // What a key with no code for a name holds back rests on this: whatever the key is
        // called, every cached-file value under it is claimed by path.
        WithSubtree(f =>
        {
            var local = f.Files.Create("msi");
            var managed = f.Files.Create("msi");
            using (var props = f.Account.CreateSubKey(@"Products\NOT-A-PACKED-PRODUCT-CODE-ZZZZZZZZZZ\InstallProperties", writable: true)!)
            {
                props.SetValue("LocalPackage", local, RegistryValueKind.String);
                props.SetValue("ManagedLocalPackage", managed, RegistryValueKind.String);
            }

            var (read, claimed) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, local));
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, managed));
            Assert.Equal(2, read.PackageRecords!.Count(r => !r.IsPatch));
            Assert.Equal(1, read.UnparseableProductKeyNames);
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_products_own_patch_listing_is_kept_under_its_account_only_where_its_Patches_key_is_there(
        bool patchesKey)
    {
        WithSubtree(f =>
        {
            using (var props = ProductValues(f))
                props.SetValue("LocalPackage", f.Files.Create("msi"), RegistryValueKind.String);
            if (patchesKey)
            {
                using var patch = f.Account.CreateSubKey($@"Products\{PackedProduct}\Patches\{PackedPatch}", writable: true)!;
                patch.SetValue("Uninstallable", 0, RegistryValueKind.DWord);
            }

            var (read, _) = Read(f);

            var product = InstallerQueryService.UnpackRegistryProductCode(PackedProduct)!;
            Assert.NotNull(read.PatchListings);
            Assert.NotNull(read.PatchesReadAsNotRemovable);
            if (patchesKey)
            {
                Assert.Equal(new[] { PatchCode },
                    read.PatchListings[new InstallerQueryService.AccountCode(Sid, product)]);
                Assert.Equal(new[] { PatchCode },
                    read.PatchesReadAsNotRemovable[new InstallerQueryService.AccountCode(Sid, product)]);
            }
            else
            {
                Assert.Empty(read.PatchListings);
                Assert.Empty(read.PatchesReadAsNotRemovable);
            }
            // The product's package record carries the account it was read under.
            Assert.Equal(Sid, Assert.Single(read.PackageRecords!, r => !r.IsPatch).Account);
        });
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_product_key_is_an_entry_under_its_account_whether_or_not_it_has_a_Patches_key(bool patchesKey)
    {
        WithSubtree(f =>
        {
            f.Account.CreateSubKey($@"Products\{PackedProduct}", writable: true)!.Dispose();
            if (patchesKey)
                f.Account.CreateSubKey($@"Products\{PackedProduct}\Patches\{PackedPatch}", writable: true)!.Dispose();

            var (read, _) = Read(f);

            var entry = Assert.Single(read.ProductEntries!);
            Assert.Equal(Sid, entry.Account);
            Assert.Equal(InstallerQueryService.UnpackRegistryProductCode(PackedProduct), entry.Code);
            Assert.Equal(patchesKey ? [PatchCode] : [], entry.PatchCodes);
            Assert.Equal(0, read.Failures);
        });
    }

    [Fact]
    public void A_listing_holding_a_name_that_is_no_code_is_an_entry_with_no_listing()
    {
        WithSubtree(f =>
        {
            f.Account.CreateSubKey($@"Products\{PackedProduct}\Patches\not-a-packed-code", writable: true)!.Dispose();

            var (read, _) = Read(f);

            Assert.Null(Assert.Single(read.ProductEntries!).PatchCodes);
        });
    }

    [Theory]
    [InlineData("the product's patch list")]
    [InlineData("the product's entry")]
    [InlineData("a patch's entry")]
    public void A_scan_cancelled_during_the_read_stops_it_as_a_cancel_and_logs_no_failure(string listing)
    {
        // A cancel that arrives while a listing inside one of the walk's own tries pauses
        // between two readings that disagree leaves the read as the cancel, never as a
        // failure counted or written to the failure log. Each row's listing is the one
        // read inside that try: the product's Patches key, its InstallProperties and the
        // patch's own key. The token is cancelled from inside that listing, after the
        // walk's loop has checked it, so the try's own catch is what meets the cancel.
        WithSubtree(f =>
        {
            using (var values = listing == "a patch's entry" ? PatchValues(f) : ProductValues(f))
                values.SetValue("LocalPackage", f.Files.Create(listing == "a patch's entry" ? "msp" : "msi"),
                    RegistryValueKind.String);
            f.Account.CreateSubKey($@"Products\{PackedProduct}\Patches\{PackedPatch}", writable: true)!.Dispose();
            var keyEnd = listing switch
            {
                "the product's patch list" => $@"\{Sid}\Products\{PackedProduct}\Patches",
                "the product's entry" => $@"\{Sid}\Products\{PackedProduct}\InstallProperties",
                _ => $@"\{Sid}\Patches\{PackedPatch}",
            };
            using var cts = new CancellationTokenSource();
            var disagreed = 0;
            var logged = new List<Exception>();

            RegistryNames.CallsForTests = (key, calls) =>
            {
                if (!key.Name.EndsWith(keyEnd, StringComparison.OrdinalIgnoreCase))
                    return calls;
                disagreed++;
                return new DisagreeingCalls(calls, cts);
            };
            try
            {
                Assert.ThrowsAny<OperationCanceledException>(() => InstallerQueryService.ReadFallbackSid(
                    f.UserData, Sid, new Dictionary<string, RegisteredPackage>(StringComparer.OrdinalIgnoreCase),
                    new HashSet<string>(StringComparer.OrdinalIgnoreCase), cts.Token,
                    new PerItemFailureLog("Registry fallback", "Test run.", logged.Add)));
            }
            finally
            {
                RegistryNames.CallsForTests = null;
            }

            Assert.Equal(1, disagreed);
            Assert.Empty(logged);
        });
    }

    [Theory]
    [InlineData("the product's patch list", 1)]
    [InlineData("the product's entry", 0)]
    [InlineData("a patch's entry", 0)]
    public void A_failed_read_is_counted_and_only_a_products_own_patch_list_is_counted_apart(
        string listing, int patchListFailures)
    {
        // A product's Patches key records no cached file, so its failure is counted apart
        // from the failures that can hide one. The product's InstallProperties and the
        // patch's own key each record a cached package.
        WithSubtree(f =>
        {
            using (var values = ProductValues(f))
                values.SetValue("LocalPackage", f.Files.Create("msi"), RegistryValueKind.String);
            using (var values = PatchValues(f))
                values.SetValue("LocalPackage", f.Files.Create("msp"), RegistryValueKind.String);
            f.Account.CreateSubKey($@"Products\{PackedProduct}\Patches\{PackedPatch}", writable: true)!.Dispose();
            var keyEnd = listing switch
            {
                "the product's patch list" => $@"\{Sid}\Products\{PackedProduct}\Patches",
                "the product's entry" => $@"\{Sid}\Products\{PackedProduct}\InstallProperties",
                _ => $@"\{Sid}\Patches\{PackedPatch}",
            };
            var disagreed = 0;

            RegistryNames.CallsForTests = (key, calls) =>
            {
                if (!key.Name.EndsWith(keyEnd, StringComparison.OrdinalIgnoreCase))
                    return calls;
                disagreed++;
                return new DisagreeingCalls(calls, cts: null);
            };
            InstallerQueryService.FallbackRead read;
            try
            {
                (read, _) = Read(f);
            }
            finally
            {
                RegistryNames.CallsForTests = null;
            }

            Assert.Equal(1, disagreed);
            Assert.Equal(1, read.Failures);
            Assert.Equal(patchListFailures, read.PatchListFailures);
        });
    }

    [Fact]
    public void The_patch_keys_an_account_holds_are_listed_under_it_whatever_they_record()
    {
        WithSubtree(f =>
        {
            // A key with no value in it: it records no path, and it is there.
            PatchValues(f).Dispose();

            var (read, _) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.NotNull(read.PatchKeys);
            Assert.Equal([PatchCode], read.PatchKeys[Sid]);
        });
    }

    [Fact]
    public void An_account_with_no_Patches_key_is_listed_as_holding_no_patch_key()
    {
        WithSubtree(f =>
        {
            using (var props = ProductValues(f))
                props.SetValue("LocalPackage", f.Files.Create("msi"), RegistryValueKind.String);

            var (read, _) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.NotNull(read.PatchKeys);
            Assert.Empty(read.PatchKeys[Sid]);
        });
    }

    [Theory]
    // The account's Patches key would not list, so which patch keys it holds is not known.
    [InlineData(false, false)]
    // One patch's own key would not read. The listing above it ran to its end, and the key
    // is in it.
    [InlineData(true, true)]
    public void An_accounts_patch_keys_are_listed_only_where_its_Patches_key_listed_to_the_end(
        bool theFailureIsInsideOnePatchKey, bool listed)
    {
        WithSubtree(f =>
        {
            using (var values = PatchValues(f))
                values.SetValue("LocalPackage", f.Files.Create("msp"), RegistryValueKind.String);
            var keyEnd = theFailureIsInsideOnePatchKey ? $@"\{Sid}\Patches\{PackedPatch}" : $@"\{Sid}\Patches";

            RegistryNames.CallsForTests = (key, calls) =>
                key.Name.EndsWith(keyEnd, StringComparison.OrdinalIgnoreCase)
                    ? new DisagreeingCalls(calls, cts: null)
                    : calls;
            InstallerQueryService.FallbackRead read;
            try
            {
                (read, _) = Read(f);
            }
            finally
            {
                RegistryNames.CallsForTests = null;
            }

            Assert.Equal(1, read.Failures);
            if (listed)
                Assert.Equal([PatchCode], read.PatchKeys![Sid]);
            else
                Assert.Null(read.PatchKeys);
        });
    }

    /// <summary>
    /// A key's real calls with a count one higher at every reading, so no two readings
    /// agree, and the token, where there is one, cancelled at the first.
    /// </summary>
    private sealed class DisagreeingCalls(RegistryNames.IKeyCalls calls, CancellationTokenSource? cts)
        : RegistryNames.IKeyCalls
    {
        private int _readings;

        public int QueryCounts(out int subKeys, out int values)
        {
            cts?.Cancel();
            var result = calls.QueryCounts(out subKeys, out values);
            _readings++;
            subKeys += _readings;
            values += _readings;
            return result;
        }

        public int EnumKey(int index, char[] name, ref int nameLength) => calls.EnumKey(index, name, ref nameLength);

        public int EnumValue(int index, char[] name, ref int nameLength) => calls.EnumValue(index, name, ref nameLength);

        public void MarkHandleInvalid() => calls.MarkHandleInvalid();
    }

    [Fact]
    public void A_product_recording_both_values_claims_both_and_counts_once()
    {
        // Two paths, one product. The unclaimed-file figure is weighed against a count
        // of products, so the entry adds one to it and not two.
        WithSubtree(f =>
        {
            var local = f.Files.Create("msi");
            var managed = f.Files.Create("msi");
            using var props = ProductValues(f);
            props.SetValue("LocalPackage", local, RegistryValueKind.String);
            props.SetValue("ManagedLocalPackage", managed, RegistryValueKind.String);

            var (read, claimed) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, local));
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, managed));
            Assert.Equal(1, read.UnclaimedProductFiles);
        });
    }

    [Fact]
    public void A_product_ManagedLocalPackage_that_is_not_a_string_is_a_counted_failure()
    {
        // Present and unreadable is a read that failed, on this name as on the other.
        // It reaches the failure count the degraded-sources gate weighs and the
        // non-string count the report carries, and the LocalPackage beside it is still
        // claimed.
        WithSubtree(f =>
        {
            var local = f.Files.Create("msi");
            using var props = ProductValues(f);
            props.SetValue("LocalPackage", local, RegistryValueKind.String);
            props.SetValue("ManagedLocalPackage", Array.Empty<byte>(), RegistryValueKind.None);

            var (read, claimed) = Read(f);

            Assert.Equal(1, read.Failures);
            Assert.Equal(1, read.NonStringLocalPackageValues);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, local));
        });
    }

    [Fact]
    public void A_patch_recording_only_LocalPackage_is_recorded_as_its_path()
    {
        // The control for the tests below: the subtree, the unpacking and the reach
        // map all work on a registration of the shape every machine has, so a result
        // below that differs from this one is about the managed value and not about
        // the fixture.
        WithSubtree(f =>
        {
            var local = f.Files.Create("msp");
            using (var patch = PatchValues(f))
                patch.SetValue("LocalPackage", local, RegistryValueKind.String);

            var (read, claimed) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, local));
            var paths = RecordedPaths(read);
            Assert.NotNull(paths);
            Assert.Single(paths, p => EndsWithLeaf(p, local));
        });
    }

    [Fact]
    public void A_patch_recording_only_ManagedLocalPackage_is_claimed_and_recorded_as_its_path()
    {
        WithSubtree(f =>
        {
            var managed = f.Files.Create("msp");
            using (var patch = PatchValues(f))
                patch.SetValue("ManagedLocalPackage", managed, RegistryValueKind.String);

            var (read, claimed) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, managed));
            Assert.Equal(1, read.UnclaimedPatchFiles);
            var paths = RecordedPaths(read);
            Assert.NotNull(paths);
            Assert.Single(paths, p => EndsWithLeaf(p, managed));
        });
    }

    [Fact]
    public void A_patch_recording_both_values_records_both_paths()
    {
        // A recovered product holding this patch is judged against either file, so
        // both have to be in the set: a set of one would let the other go.
        WithSubtree(f =>
        {
            var local = f.Files.Create("msp");
            var managed = f.Files.Create("msp");
            using var patch = PatchValues(f);
            patch.SetValue("LocalPackage", local, RegistryValueKind.String);
            patch.SetValue("ManagedLocalPackage", managed, RegistryValueKind.String);

            var (read, _) = Read(f);

            var paths = RecordedPaths(read);
            Assert.NotNull(paths);
            Assert.Equal(2, paths.Count);
            Assert.Single(paths, p => EndsWithLeaf(p, local));
            Assert.Single(paths, p => EndsWithLeaf(p, managed));
            Assert.Equal(1, read.UnclaimedPatchFiles);
        });
    }

    [Fact]
    public void A_patch_whose_ManagedLocalPackage_will_not_read_leaves_its_paths_unestablished()
    {
        // The readable LocalPackage is claimed, and the patch's recorded paths are
        // still nothing established: the value that would not read may be recording
        // any path, so a recovered product holding this patch is judged against every
        // path rather than against the one that did read.
        WithSubtree(f =>
        {
            var local = f.Files.Create("msp");
            using var patch = PatchValues(f);
            patch.SetValue("LocalPackage", local, RegistryValueKind.String);
            patch.SetValue("ManagedLocalPackage", Array.Empty<byte>(), RegistryValueKind.None);

            var (read, claimed) = Read(f);

            Assert.Equal(1, read.Failures);
            Assert.Equal(1, read.NonStringLocalPackageValues);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, local));
            Assert.NotNull(read.Reach.CachedPathsByPatchCode);
            Assert.True(read.Reach.CachedPathsByPatchCode.ContainsKey(PatchCode));
            Assert.Null(RecordedPaths(read));
        });
    }

    [Theory]
    [InlineData("LocalPackage", "ManagedLocalPackage")]
    [InlineData("ManagedLocalPackage", "LocalPackage")]
    public void A_patch_with_one_value_empty_beside_a_path_leaves_its_paths_unestablished(
        string emptyName, string pathName)
    {
        // Empty is not unreadable and not absent: the value is there, reads as text,
        // and records no path. A recovered product holding this patch is judged
        // against every path, as it is for a patch recording no path at all, so the
        // path the other name gives is claimed and the patch's recorded paths are
        // still nothing established. Nothing about it is a failed read.
        WithSubtree(f =>
        {
            var named = f.Files.Create("msp");
            using var patch = PatchValues(f);
            patch.SetValue(emptyName, "", RegistryValueKind.String);
            patch.SetValue(pathName, named, RegistryValueKind.String);

            var (read, claimed) = Read(f);

            Assert.Equal(0, read.Failures);
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, named));
            Assert.NotNull(read.Reach.CachedPathsByPatchCode);
            Assert.True(read.Reach.CachedPathsByPatchCode.ContainsKey(PatchCode));
            Assert.Null(RecordedPaths(read));
        });
    }

    // 5: refused. 21 and 53: the drive or share did not answer. 32 and 448: other refusals.
    [Theory]
    [InlineData(true, 5)]
    [InlineData(false, 5)]
    [InlineData(true, 32)]
    [InlineData(false, 32)]
    [InlineData(true, 448)]
    [InlineData(false, 448)]
    [InlineData(true, 21)]
    [InlineData(false, 21)]
    [InlineData(true, 53)]
    [InlineData(false, 53)]
    public void A_recorded_file_Windows_would_not_let_the_app_read_counts_as_there(bool patch, int error)
    {
        WithSubtree(f =>
        {
            using (var values = patch ? PatchValues(f) : ProductValues(f))
                values.SetValue("LocalPackage", f.Files.Create(patch ? "msp" : "msi"), RegistryValueKind.String);

            var (read, _) = Read(f, _ => (error, 0));

            if (patch)
            {
                Assert.Equal([PatchCode], read.UnclaimedPatchFileCodes);
                Assert.Empty(read.UnclaimedProductFileCodes!);
            }
            else
            {
                Assert.Equal([InstallerQueryService.UnpackRegistryProductCode(PackedProduct)],
                    read.UnclaimedProductFileCodes);
                Assert.Empty(read.UnclaimedPatchFileCodes!);
            }
        });
    }

    // 2 and 3: nothing at the name. 87, 123, 161 and 206: no file can have the name.
    [Theory]
    [InlineData(true, 2)]
    [InlineData(false, 2)]
    [InlineData(true, 3)]
    [InlineData(false, 3)]
    [InlineData(true, 87)]
    [InlineData(false, 87)]
    [InlineData(true, 123)]
    [InlineData(false, 123)]
    [InlineData(true, 161)]
    [InlineData(false, 161)]
    [InlineData(true, 206)]
    [InlineData(false, 206)]
    public void A_recorded_file_shown_to_be_gone_is_not_counted(bool patch, int error)
    {
        WithSubtree(f =>
        {
            var file = f.Files.Create(patch ? "msp" : "msi");
            using (var values = patch ? PatchValues(f) : ProductValues(f))
                values.SetValue("LocalPackage", file, RegistryValueKind.String);

            var (read, claimed) = Read(f, _ => (error, 0));

            Assert.Empty(read.UnclaimedPatchFileCodes!);
            Assert.Empty(read.UnclaimedProductFileCodes!);
            // The claim is made whatever the read says.
            Assert.Single(claimed.Keys, k => EndsWithLeaf(k, file));
        });
    }

    [Fact]
    public void A_recorded_folder_is_not_counted_and_a_recorded_file_is()
    {
        WithSubtree(f =>
        {
            using (var values = PatchValues(f))
                values.SetValue("LocalPackage", f.Files.Create("msp"), RegistryValueKind.String);

            var (folder, _) = Read(f, _ => (0, Kernel32.FILE_ATTRIBUTE_DIRECTORY));
            Assert.Empty(folder.UnclaimedPatchFileCodes!);

            var (file, _) = Read(f, _ => (0, 0x20));
            Assert.Equal([PatchCode], file.UnclaimedPatchFileCodes);
        });
    }

    private static IReadOnlyCollection<string>? RecordedPaths(InstallerQueryService.FallbackRead read)
    {
        Assert.NotNull(read.Reach.CachedPathsByPatchCode);
        return read.Reach.CachedPathsByPatchCode.TryGetValue(PatchCode, out var paths) ? paths : null;
    }

    private static bool EndsWithLeaf(string path, string file) =>
        path.EndsWith(@"\" + Path.GetFileName(file), StringComparison.OrdinalIgnoreCase);

    private static RegistryKey ProductValues(Fixture f) =>
        f.Account.CreateSubKey($@"Products\{PackedProduct}\InstallProperties", writable: true);

    private static RegistryKey PatchValues(Fixture f) =>
        f.Account.CreateSubKey($@"Patches\{PackedPatch}", writable: true);

    /// <summary>
    /// The fallback's read of the one account in the fixture, into a claims dictionary
    /// built as the scan builds its own, with the failure log's sink discarded so a
    /// counted failure does not write to the real crash log.
    /// </summary>
    private static (InstallerQueryService.FallbackRead Read, Dictionary<string, RegisteredPackage> Claimed)
        Read(Fixture f, Func<string, (int Error, uint Attributes)>? readRecordedFile = null)
    {
        var claimed = new Dictionary<string, RegisteredPackage>(StringComparer.OrdinalIgnoreCase);
        var read = InstallerQueryService.ReadFallbackSid(
            f.UserData, Sid, claimed,
            new HashSet<string>(StringComparer.OrdinalIgnoreCase),
            CancellationToken.None,
            new PerItemFailureLog("Registry fallback", "Test run.", _ => { }),
            readRecordedFile);
        return (read, claimed);
    }

    private sealed record Fixture(RegistryKey UserData, RegistryKey Account, TempFiles Files);

    private sealed class TempFiles(string folder)
    {
        public string Create(string extension)
        {
            var path = Path.Combine(folder, $"{Guid.NewGuid():N}.{extension}");
            File.WriteAllBytes(path, []);
            return path;
        }
    }

    /// <summary>
    /// Builds a throwaway stand-in for <c>UserData</c> under HKCU, a
    /// <see cref="ScratchRegistryKey"/> holding one account's subtree, and a throwaway
    /// folder for the cached files, runs the body, and removes both whatever happens.
    /// </summary>
    private static void WithSubtree(Action<Fixture> body)
    {
        var folder = TestTemp.NewFolder("ictest-");
        try
        {
            using var scratch = new ScratchRegistryKey();
            using var account = scratch.Key.CreateSubKey(Sid, writable: true);
            Assert.NotNull(account);
            body(new Fixture(scratch.Key, account, new TempFiles(folder)));
        }
        catch (Exception) when (TestTemp.KeepOnFailure(folder)) { }
        finally
        {
            TestTemp.Delete(folder);
        }
    }
}
