using System.IO.Abstractions;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Services;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// A package name compared by name is opened in the candidate's own folder, so which files it
/// reaches is the volume's answer. Windows only: the file identities and the answer come from
/// the volume.
/// </summary>
public class DeclaredProductCheckNamesOnTheVolumeTests
{
    private const string Product = "{11111111-1111-1111-1111-111111111111}";
    private const string RecordedPackageCode = "{C0DE1111-1111-1111-1111-111111111111}";
    private const string OtherPackageCode = "{C0DE2222-2222-2222-2222-222222222222}";

    // The file is named in capitals. In order, the package name is the same name, then the
    // accent written as a second character after the o, then the name without the accent.
    [Theory]
    [InlineData("Configuraci\u00f3n.msi", true)]
    [InlineData("Configuracio\u0301n.msi", false)]
    [InlineData("Configuracion.msi", false)]
    public void A_package_name_keeps_the_file_the_volume_opens_under_it(string packageName, bool reached)
    {
        var folder = TestTemp.NewFolder("ic-names-on-volume-");
        var candidate = Path.Combine(folder, "CONFIGURACIÓN.MSI");
        var recorded = Path.Combine(folder, "recorded.msi");
        File.WriteAllBytes(candidate, new byte[100]);
        File.WriteAllBytes(recorded, new byte[100]);

        var packages = new ScriptedPackageIdentities();
        packages.Declares(candidate, Product);
        packages.Declares(recorded, Product);
        packages.CarriesPackageCode(candidate, OtherPackageCode);
        packages.CarriesPackageCode(recorded, RecordedPackageCode);

        // A source in a form not compared gives no path to read, only the name.
        var msi = new ScriptedMsiProducts();
        msi.Installed(Product);
        msi.RecordsPackage(Product, null, MsiInstallContext.Machine, recorded);
        msi.RecordsSources(Product, null, MsiInstallContext.Machine, packageName, @"%TEMP%\Setup\");
        msi.PackageCodeAnswers(Product, null, MsiInstallContext.Machine, MsiError.Success, RecordedPackageCode);

        var screening = new DeclaredProductCheck(msi, packages, new FileIdentityReader(), new FileSystem(), msi.Registry)
            .Screen(
                [new OrphanedFile(candidate, 100, IsPatch: false, IsRemovablePatch: false, IsObsoleted: false, Reason: "orphaned")],
                [], [], default, null,
                path => string.Equals(Path.GetDirectoryName(path), folder, StringComparison.OrdinalIgnoreCase));

        Assert.Equal(
            reached ? DeclaredProductOutcome.DeclaredProductInstalled : DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            screening.Outcomes[0]);
    }
}
