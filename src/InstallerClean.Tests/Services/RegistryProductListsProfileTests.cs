using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// Whether the hive loaded under an account is the one in its own profile folder, which an
/// account's own published list is read from only where it is: an account with no
/// <c>ProfileList\&lt;sid&gt;.bak</c> entry whose live entry's <c>State</c> reads and does not mark a
/// temporary profile, or one whose <c>.bak</c> entry names the folder of the file <c>hivelist</c>
/// gives for the account's hive, whatever <c>State</c> holds.
/// </summary>
public class RegistryProductListsProfileTests
{
    private const string Volume = @"\Device\HarddiskVolume3";

    private static string? DeviceOf(string drive) =>
        string.Equals(drive, "C:", StringComparison.OrdinalIgnoreCase) ? Volume : null;

    [Fact]
    public void An_account_with_no_bak_entry_and_no_temporary_State_has_its_own_hive_whatever_else_is_read()
    {
        Assert.True(RegistryProductLists.HiveIsTheProfiles(false, false, null, null, _ => null));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(null)]
    public void An_account_with_no_bak_entry_whose_State_marks_a_temporary_profile_or_will_not_read_is_not_its_own(
        bool? temporary)
    {
        Assert.False(RegistryProductLists.HiveIsTheProfiles(temporary, false, @"C:\Users\ictp3",
            Volume + @"\Users\ictp3\NTUSER.DAT", DeviceOf));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public void With_a_bak_entry_the_folder_decides_whatever_State_holds(bool? temporary)
    {
        Assert.True(RegistryProductLists.HiveIsTheProfiles(temporary, true, @"C:\Users\ictp3",
            Volume + @"\Users\ictp3\NTUSER.DAT", DeviceOf));
        Assert.False(RegistryProductLists.HiveIsTheProfiles(temporary, true, @"C:\Users\ictp3",
            Volume + @"\Users\TEMP\NTUSER.DAT", DeviceOf));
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
        Assert.Equal(own, RegistryProductLists.HiveIsTheProfiles(false, true, backupProfile, hiveFile, DeviceOf));
    }

    [Theory]
    [InlineData(null, Volume + @"\Users\ictp3\NTUSER.DAT")]
    [InlineData(@"C:\Users\ictp3", null)]
    public void With_a_bak_entry_a_value_that_does_not_read_is_not_the_accounts_own(
        string? backupProfile, string? hiveFile)
    {
        // The .bak entry's ProfileImagePath, or the hivelist value for the account, did not
        // read: no hive is loaded under the account's name, or the value is not text.
        Assert.False(RegistryProductLists.HiveIsTheProfiles(false, true, backupProfile, hiveFile, DeviceOf));
    }

    [Theory]
    // A temporary profile's live entry as Windows writes it beside a .bak entry
    // (0x4 0x200 0x800 0x4000), where the folder decides, and the bit alone.
    [InlineData(0x4A04, true)]
    [InlineData(0x800, true)]
    [InlineData(0x800L, true)]
    // No bit set, and other bits without this one.
    [InlineData(0, false)]
    [InlineData(0x8000, false)]
    [InlineData(0x8000L, false)]
    public void A_live_entry_whose_State_has_the_temporary_bit_is_a_temporary_profile(object state, bool temporary)
    {
        Assert.Equal(temporary, RegistryProductLists.IsTemporaryProfile(state));
    }

    [Fact]
    public void A_State_that_is_not_a_number_is_not_read_either_way()
    {
        // Null is what a value that is not there or would not read reads as; a DWORD of another
        // length reads as its bytes.
        Assert.Null(RegistryProductLists.IsTemporaryProfile(null));
        Assert.Null(RegistryProductLists.IsTemporaryProfile(new byte[] { 0x00, 0x08 }));
        Assert.Null(RegistryProductLists.IsTemporaryProfile("2048"));
    }
}
