using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Services;
using NSubstitute;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// The declared-product check answers about drives through a default that asks Windows, and a
/// check built without overriding it is the one the app runs.
/// </summary>
public class DeclaredProductCheckDefaultsTests
{
    private static DeclaredProductCheck Check() =>
        new(Substitute.For<IMsiApi>(), Substitute.For<IPackageIdentityReader>());

    [Fact]
    public void The_default_drive_kind_is_the_kind_Windows_reports_for_the_drive()
    {
        var root = Path.GetPathRoot(Environment.SystemDirectory)!;
        var drive = root.TrimEnd('\\');

        var kind = Check().DriveKindOf(drive);

        Assert.Equal(StorageHelpers.GetDriveKind(root), kind);
        Assert.Equal(DriveType.Fixed, kind);
    }
}
