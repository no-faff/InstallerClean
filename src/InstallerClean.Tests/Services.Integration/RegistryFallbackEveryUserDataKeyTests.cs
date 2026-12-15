using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Services;
using Microsoft.Win32;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The registry fallback reads every key under <c>UserData</c>, whatever its name: an
/// account's, the local system's, and one whose name is not an account at all.
///
/// A PROGRAM THE WALK OF EVERY ACCOUNT'S PROGRAMS NEVER REACHES IS KEPT BY THIS READ. The
/// scan walks one at a time only the accounts <see cref="RegistryProductLists.AccountsOf"/>
/// gives, which leaves out the local system's key and every name that is not an account. A
/// program whose records are under such a key is claimed by its cached package's path and
/// compared by account and code with the installations the walks listed only because the
/// fallback reads that key too. A read narrowed to the walked accounts fails the second test.
///
/// AN INTEGRATION TEST FOR THE REASON <see cref="RegistryFallbackCachedPackageTests"/> IS ONE:
/// the reader walks a real <c>RegistryKey</c>. The stand-in for the machine's registry is a
/// <see cref="ScratchRegistryKey"/>, so nothing needs elevation and nothing outlives the test.
/// The cached files are created, empty, in a folder of the test's own.
/// </summary>
public class RegistryFallbackEveryUserDataKeyTests
{
    private const string LocalSystem = "S-1-5-18";
    private const string Account = "S-1-5-21-1000000000-1000000000-1000000000-1001";

    // Not an account (InstallerQueryService.IsAccount): an account's name with a suffix.
    private const string NotAnAccount = "S-1-5-21-1000000000-1000000000-1000000000-1002.bak";

    private static readonly string[] Keys = [LocalSystem, Account, NotAnAccount];

    private static readonly Dictionary<string, string> CodeOf = new(StringComparer.OrdinalIgnoreCase)
    {
        [LocalSystem] = "{11111111-1111-1111-1111-111111111111}",
        [Account] = "{22222222-2222-2222-2222-222222222222}",
        [NotAnAccount] = "{33333333-3333-3333-3333-333333333333}",
    };

    private const string AdvertisedPatch = "{44444444-4444-4444-4444-444444444444}";

    [Fact]
    public void The_walk_one_account_at_a_time_leaves_out_two_of_the_three_keys()
    {
        // The fixture only means what it says if the walk really leaves these keys out.
        Assert.Equal([Account], RegistryProductLists.AccountsOf(Keys, []));
    }

    [Fact]
    public void Every_key_under_UserData_is_read_whatever_its_name()
    {
        using var scratch = new ScratchRegistryKey();
        var folder = TestTemp.NewFolder("ictest-");
        try
        {
            var packages = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in Keys)
            {
                var package = Path.Combine(folder, $"{Guid.NewGuid():N}.msi");
                File.WriteAllBytes(package, []);
                packages[key] = package;
                using var props = scratch.Key.CreateSubKey(
                    $@"UserData\{key}\Products\{InstallerQueryService.PackRegistryCode(CodeOf[key])}\InstallProperties",
                    writable: true)!;
                props.SetValue("LocalPackage", package, RegistryValueKind.String);
            }

            // The machine's and the users' roots are both the scratch key, so the read of the
            // advertised patch lists that follows the walk of UserData reads nothing of the
            // machine running the test. The local system's program is advertised under the
            // machine root with one patch, which that read finds there.
            using (var advertised = scratch.Key.CreateSubKey(
                $@"SOFTWARE\Classes\Installer\Products\{InstallerQueryService.PackRegistryCode(CodeOf[LocalSystem])}\Patches",
                writable: true)!)
                advertised.SetValue(InstallerQueryService.PackRegistryCode(AdvertisedPatch)!, "", RegistryValueKind.String);

            var claimed = new Dictionary<string, RegisteredPackage>(StringComparer.OrdinalIgnoreCase);
            var read = InstallerQueryService.ReadRegistryFallback(claimed, runningAccount: null,
                () => Registry.CurrentUser.OpenSubKey(scratch.Path)!,
                () => Registry.CurrentUser.OpenSubKey(scratch.Path)!,
                "UserData", CancellationToken.None);

            Assert.Equal(0, read.Failures);
            Assert.Equal(3, read.ProductKeys);
            foreach (var key in Keys)
            {
                Assert.Single(claimed.Keys, k => EndsWithLeaf(k, packages[key]));
                Assert.Contains(read.ProductEntries!, e =>
                    e.Account == key && string.Equals(e.Code, CodeOf[key], StringComparison.OrdinalIgnoreCase));
                Assert.Contains(read.PackageRecords!, r =>
                    r.Account == key && !r.IsPatch && EndsWithLeaf(r.Path, packages[key]));
                Assert.Contains(CodeOf[key], read.RegistryProductCodes!, StringComparer.OrdinalIgnoreCase);
            }

            var machineList = Assert.Single(read.AdvertisedPatches!, kv =>
                kv.Key.Source == InstallerQueryService.AdvertisedPatchesSource.Machine
                && string.Equals(kv.Key.Product.Code, CodeOf[LocalSystem], StringComparison.OrdinalIgnoreCase));
            Assert.Equal([AdvertisedPatch], machineList.Value!, StringComparer.OrdinalIgnoreCase);
        }
        catch (Exception) when (TestTemp.KeepOnFailure(folder)) { }
        finally
        {
            TestTemp.Delete(folder);
        }
    }

    private static bool EndsWithLeaf(string path, string file) =>
        path.EndsWith(@"\" + Path.GetFileName(file), StringComparison.OrdinalIgnoreCase);
}
