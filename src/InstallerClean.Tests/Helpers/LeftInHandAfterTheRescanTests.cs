using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The finished screen's per-file errors after the window's own scan, which puts back
/// first what a batch left in the app's folder: a file that scan put back is no longer
/// named as in that folder, and one it left still is.
/// </summary>
public class LeftInHandAfterTheRescanTests
{
    private const string Folder = @"C:\Windows\Installer\InstallerClean-in-hand\0123456789abcdef0123456789abcdef";

    private static readonly FileOperationError Left = new FileLeftInHand(@"C:\WINDOWS\Installer\a.msi", Folder);
    private static readonly FileOperationError InUse = new FileInUse(@"C:\Windows\Installer\b.msp");

    /// <summary>The batch's folder no longer holds the file.</summary>
    private static bool Gone(string path) => false;

    [Fact]
    public void A_file_the_rescan_put_back_is_given_as_refused_and_in_its_place()
    {
        var rescan = new InHandRecoveryResult([@"C:\Windows\Installer\A.MSI"]);

        var errors = LeftInHandAfterTheRescan.Errors([Left, InUse], rescan, Gone);

        Assert.Collection(errors,
            e => Assert.Equal(new IOFailure(@"C:\WINDOWS\Installer\a.msi"), e),
            e => Assert.Same(InUse, e));
    }

    [Fact]
    public void A_file_the_rescan_left_for_a_later_scan_stays_named_as_in_the_apps_folder()
    {
        var rescan = new InHandRecoveryResult([], LeftInstallerBusy: 1, LeftForALaterScan: ["a.msi"]);

        Assert.Same(Left, Assert.Single(LeftInHandAfterTheRescan.Errors([Left], rescan, Gone)));
    }

    [Fact]
    public void A_file_the_rescan_left_as_a_programs_source_stays_named_as_in_the_apps_folder()
    {
        var rescan = new InHandRecoveryResult([], LeftAsSource: 1, LeftAsSourceNames: ["a.msi"]);

        Assert.Same(Left, Assert.Single(LeftInHandAfterTheRescan.Errors([Left], rescan, Gone)));
    }

    [Fact]
    public void A_name_the_rescan_both_put_back_and_left_stays_named_as_in_the_apps_folder()
    {
        // Two earlier batches each left an a.msi; the one put back may not be this one.
        var rescan = new InHandRecoveryResult(
            [@"C:\Windows\Installer\a.msi"], LeftNameTaken: 1, LeftForALaterScan: ["a.msi"]);

        Assert.Same(Left, Assert.Single(LeftInHandAfterTheRescan.Errors([Left], rescan, Gone)));
    }

    [Fact]
    public void A_file_still_in_the_batchs_folder_stays_named_there_though_the_rescan_put_back_one_of_its_name()
    {
        // Another batch's a.msi went back; this batch's is still in its folder, which a
        // scan finding it in use neither counts nor names.
        var rescan = new InHandRecoveryResult([@"C:\Windows\Installer\a.msi"]);
        var asked = new List<string>();

        var errors = LeftInHandAfterTheRescan.Errors([Left], rescan, path => { asked.Add(path); return true; });

        Assert.Same(Left, Assert.Single(errors));
        Assert.Equal([Folder + @"\a.msi"], asked);
    }

    [Fact]
    public void A_rescan_that_put_back_another_file_changes_nothing()
    {
        var rescan = new InHandRecoveryResult([@"C:\Windows\Installer\c.msi"]);

        Assert.Same(Left, Assert.Single(LeftInHandAfterTheRescan.Errors([Left], rescan, Gone)));
    }

    [Fact]
    public void No_rescan_changes_nothing()
    {
        IReadOnlyList<FileOperationError> errors = [Left, InUse];

        Assert.Same(errors, LeftInHandAfterTheRescan.Errors(errors, null, Gone));
    }
}
