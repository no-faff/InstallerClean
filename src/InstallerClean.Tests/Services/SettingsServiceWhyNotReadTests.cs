using System.ComponentModel;
using InstallerClean.Models;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// What an open of settings.json that came back null says about the file, over a read of
/// the attributes the test supplies (a refusal with 448 cannot be made on a runner, since
/// a link made there with administrator rights is trusted).
/// </summary>
public class SettingsServiceWhyNotReadTests
{
    private const int AccessDenied = 5;
    private const int SharingViolation = 32;

    private static SettingsLoadFailure Why(int openError, Func<FileAttributes> attributes) =>
        SettingsService.WhyNotRead(openError, attributes);

    private static Func<FileAttributes> Throws(Exception ex) => () => throw ex;

    private static Func<FileAttributes> Reads(FileAttributes attributes) => () => attributes;

    private static IOException Refusal() => new("refused", unchecked((int)0x800701C0));

    [Fact]
    public void An_attribute_read_refused_with_448_is_a_refused_link()
    {
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(AccessDenied, Throws(Refusal())));
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(AccessDenied, Throws(new Win32Exception(448))));
    }

    [Fact]
    public void An_open_refused_with_448_is_a_refused_link_whatever_the_attributes_say()
    {
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(448, Throws(new IOException("x"))));
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(448, Reads(FileAttributes.Normal)));
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(448, Reads(FileAttributes.Directory)));
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(448, Reads(FileAttributes.ReparsePoint)));
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(448, Throws(new FileNotFoundException())));
        Assert.Equal(SettingsLoadFailure.RefusedLink, Why(448, Throws(new DirectoryNotFoundException())));
    }

    [Fact]
    public void An_attribute_read_that_fails_another_way_is_unreadable_and_not_absent()
    {
        Assert.Equal(SettingsLoadFailure.Unreadable, Why(AccessDenied, Throws(new IOException("device"))));
        Assert.Equal(SettingsLoadFailure.Unreadable, Why(AccessDenied, Throws(new UnauthorizedAccessException())));
        Assert.Equal(SettingsLoadFailure.Unreadable, Why(SharingViolation, Throws(new Win32Exception(5))));
    }

    [Fact]
    public void A_file_that_is_there_and_was_refused_is_unreadable()
    {
        Assert.Equal(SettingsLoadFailure.Unreadable, Why(SharingViolation, Reads(FileAttributes.Normal)));
        Assert.Equal(SettingsLoadFailure.Unreadable, Why(AccessDenied, Reads(FileAttributes.Archive)));
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void An_open_that_found_nothing_is_a_missing_file(int error)
    {
        Assert.Equal(SettingsLoadFailure.None, Why(error, Throws(new Win32Exception(AccessDenied))));
    }

    [Fact]
    public void An_attribute_read_that_finds_nothing_is_a_missing_file()
    {
        Assert.Equal(SettingsLoadFailure.None, Why(AccessDenied, Throws(new FileNotFoundException())));
        Assert.Equal(SettingsLoadFailure.None, Why(AccessDenied, Throws(new DirectoryNotFoundException())));
    }

    [Fact]
    public void A_link_at_the_name_lets_a_save_go_ahead()
    {
        Assert.Equal(SettingsLoadFailure.None, Why(0, Throws(new IOException("x"))));
        Assert.Equal(SettingsLoadFailure.None, Why(SharingViolation, Reads(FileAttributes.ReparsePoint | FileAttributes.Archive)));
    }

    [Fact]
    public void A_folder_at_the_name_is_no_settings_file()
    {
        Assert.Equal(SettingsLoadFailure.None, Why(AccessDenied, Reads(FileAttributes.Directory)));
    }
}
