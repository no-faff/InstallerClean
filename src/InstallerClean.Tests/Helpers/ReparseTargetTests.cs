using System.Text;
using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The target read from a REPARSE_DATA_BUFFER, over bytes built here from the documented
/// layout: tag, data length and 2 reserved bytes, four 2-byte name fields, flags for a
/// symbolic link only, then the substitute and print names in UTF-16.
/// </summary>
public class ReparseTargetTests
{
    private static byte[] Buffer(uint tag, string substitute, string print, uint flags = 0)
    {
        var sub = Encoding.Unicode.GetBytes(substitute);
        var prt = Encoding.Unicode.GetBytes(print);
        var symlink = tag == ReparseTarget.SymbolicLinkTag;
        var pathBuffer = symlink ? 20 : 16;
        var bytes = new byte[pathBuffer + sub.Length + prt.Length];
        BitConverter.GetBytes(tag).CopyTo(bytes, 0);
        BitConverter.GetBytes((ushort)(bytes.Length - 8)).CopyTo(bytes, 4);
        BitConverter.GetBytes((ushort)0).CopyTo(bytes, 8);
        BitConverter.GetBytes((ushort)sub.Length).CopyTo(bytes, 10);
        BitConverter.GetBytes((ushort)sub.Length).CopyTo(bytes, 12);
        BitConverter.GetBytes((ushort)prt.Length).CopyTo(bytes, 14);
        if (symlink) BitConverter.GetBytes(flags).CopyTo(bytes, 16);
        sub.CopyTo(bytes, pathBuffer);
        prt.CopyTo(bytes, pathBuffer + sub.Length);
        return bytes;
    }

    private static string? Read(byte[] bytes, string parent = @"C:\rg") =>
        ReparseTarget.Read(bytes, bytes.Length, parent);

    [Fact]
    public void A_junction_gives_its_target()
    {
        var bytes = Buffer(ReparseTarget.MountPointTag, @"\??\C:\rg\t\a", @"C:\rg\t\a");
        Assert.Equal(@"C:\rg\t\a", Read(bytes));
    }

    [Fact]
    public void A_junction_with_a_trailing_separator_gives_the_target_without_it()
    {
        Assert.Equal(@"D:\x", Read(Buffer(ReparseTarget.MountPointTag, @"\??\D:\x\", @"D:\x\")));
        Assert.Equal(@"D:\", Read(Buffer(ReparseTarget.MountPointTag, @"\??\D:\", @"D:\")));
    }

    [Fact]
    public void An_absolute_symbolic_link_gives_its_target()
    {
        var bytes = Buffer(ReparseTarget.SymbolicLinkTag, @"\??\E:\data\b", @"E:\data\b");
        Assert.Equal(@"E:\data\b", Read(bytes));
    }

    [Fact]
    public void A_relative_symbolic_link_is_resolved_against_the_folder_holding_it()
    {
        var bytes = Buffer(ReparseTarget.SymbolicLinkTag, @"..\other\.\c", @"..\other\c", flags: 1);
        Assert.Equal(@"C:\rg\other\c", Read(bytes, @"C:\rg\sub"));
        Assert.Equal(@"C:\other\c", Read(bytes, @"C:\rg"));
    }

    [Fact]
    public void A_relative_symbolic_link_that_climbs_out_of_the_root_has_no_folder()
    {
        var bytes = Buffer(ReparseTarget.SymbolicLinkTag, @"..\..\x", @"..\..\x", flags: 1);
        Assert.Null(Read(bytes, @"C:\rg"));
    }

    [Fact]
    public void A_relative_symbolic_link_in_a_share_is_resolved_in_the_share()
    {
        var bytes = Buffer(ReparseTarget.SymbolicLinkTag, @"..\y", @"..\y", flags: 1);
        Assert.Equal(@"\\srv\share\a\y", Read(bytes, @"\\srv\share\a\b"));
    }

    [Fact]
    public void A_relative_symbolic_link_whose_folder_is_not_known_has_no_folder_but_an_absolute_one_still_has()
    {
        var relative = Buffer(ReparseTarget.SymbolicLinkTag, @"..\other", @"..\other", flags: 1);
        var absolute = Buffer(ReparseTarget.SymbolicLinkTag, @"\??\E:\data\b", @"E:\data\b");
        Assert.Null(ReparseTarget.Read(relative, relative.Length, null));
        Assert.Equal(@"E:\data\b", ReparseTarget.Read(absolute, absolute.Length, null));
    }

    [Fact]
    public void A_volume_without_a_drive_letter_has_no_folder_to_name()
    {
        var bytes = Buffer(ReparseTarget.MountPointTag,
            @"\??\Volume{12345678-1234-1234-1234-123456789abc}\", @"\\?\Volume{12345678-1234-1234-1234-123456789abc}\");
        Assert.Null(Read(bytes));
    }

    [Fact]
    public void A_share_target_is_a_share_path()
    {
        var bytes = Buffer(ReparseTarget.SymbolicLinkTag, @"\??\UNC\srv\share\x", @"\\srv\share\x");
        Assert.Equal(@"\\srv\share\x", Read(bytes));
    }

    [Fact]
    public void A_tag_that_is_neither_kind_has_no_folder()
    {
        Assert.Null(Read(Buffer(0x9000001A, @"\??\C:\x", @"C:\x")));
    }

    [Fact]
    public void A_buffer_cut_short_or_with_names_outside_it_has_no_folder()
    {
        var bytes = Buffer(ReparseTarget.MountPointTag, @"\??\C:\x", @"C:\x");
        Assert.Null(ReparseTarget.Read(bytes, 10, @"C:\"));
        Assert.Null(ReparseTarget.Read(bytes, bytes.Length - 10, @"C:\"));
        BitConverter.GetBytes((ushort)5000).CopyTo(bytes, 10);
        Assert.Null(Read(bytes));
    }

    [Fact]
    public void The_two_link_tags_are_recognised()
    {
        Assert.True(ReparseTarget.IsLinkTag(0xA0000003));
        Assert.True(ReparseTarget.IsLinkTag(0xA000000C));
        Assert.False(ReparseTarget.IsLinkTag(0x9000001A));
    }
}
