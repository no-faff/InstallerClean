using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// Whether the hive loaded under an account is the one in its own profile folder, which an
/// account's own published list is read from only where it is: an account with no
/// <c>ProfileList\&lt;sid&gt;.bak</c> entry, or one whose <c>.bak</c> entry names the folder of the
/// file <c>hivelist</c> gives for the account's hive.
/// </summary>
public class RegistryProductListsProfileTests
{
    private const string Volume = @"\Device\HarddiskVolume3";

    private static string? DeviceOf(string drive) =>
        string.Equals(drive, "C:", StringComparison.OrdinalIgnoreCase) ? Volume : null;

    [Fact]
    public void An_account_with_no_bak_entry_has_its_own_hive_whatever_else_is_read()
    {
        Assert.True(RegistryProductLists.HiveIsTheProfiles(false, null, null, _ => null));
    }

    [Theory]
    // The account's own profile, after a temporary-profile episode: the .bak entry stays and
    // names the folder the hive was loaded from, in any case, with or without a closing
    // separator, and with the closing NUL hivelist's value carries.
    [InlineData(@"C:\Users\ictp3", Volume + @"\Users\ictp3\NTUSER.DAT", true)]
    [InlineData(@"c:\users\ICTP3\", Volume + @"\Users\ictp3\NTUSER.DAT" + "\0", true)]
    // A temporary profile: the hive is loaded from \Users\TEMP and the .bak entry names the
    // account's own folder.
    [InlineData(@"C:\Users\ictp3", Volume + @"\Users\TEMP\NTUSER.DAT", false)]
    // A folder whose name starts with the profile's is another folder.
    [InlineData(@"C:\Users\ictp3", Volume + @"\Users\ictp3.TEMP\NTUSER.DAT", false)]
    // The same folder on another volume.
    [InlineData(@"C:\Users\ictp3", @"\Device\HarddiskVolume4\Users\ictp3\NTUSER.DAT", false)]
    // A drive with no device, a profile path that is not on a drive, and a hive file with no
    // folder.
    [InlineData(@"D:\Users\ictp3", @"\Device\HarddiskVolume5\Users\ictp3\NTUSER.DAT", false)]
    [InlineData(@"%SystemDrive%\Users\ictp3", Volume + @"\Users\ictp3\NTUSER.DAT", false)]
    [InlineData(@"\\server\profiles\ictp3", Volume + @"\Users\ictp3\NTUSER.DAT", false)]
    [InlineData(@"C:\Users\ictp3", "NTUSER.DAT", false)]
    public void With_a_bak_entry_the_hive_is_the_accounts_own_only_where_it_is_in_the_folder_the_entry_names(
        string backupProfile, string hiveFile, bool own)
    {
        Assert.Equal(own, RegistryProductLists.HiveIsTheProfiles(true, backupProfile, hiveFile, DeviceOf));
    }

    [Theory]
    [InlineData(null, Volume + @"\Users\ictp3\NTUSER.DAT")]
    [InlineData(@"C:\Users\ictp3", null)]
    public void With_a_bak_entry_a_value_that_does_not_read_is_not_the_accounts_own(
        string? backupProfile, string? hiveFile)
    {
        // The .bak entry's ProfileImagePath, or the hivelist value for the account, did not
        // read: no hive is loaded under the account's name, or the value is not text.
        Assert.False(RegistryProductLists.HiveIsTheProfiles(true, backupProfile, hiveFile, DeviceOf));
    }
}
