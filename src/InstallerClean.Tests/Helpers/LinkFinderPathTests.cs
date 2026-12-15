using InstallerClean.Helpers;
using InstallerClean.Models;

namespace InstallerClean.Tests.Helpers;

public class LinkFinderPathTests
{
    [Fact]
    public void A_link_in_the_path_is_replaced_by_its_target_and_the_rest_follows()
    {
        Assert.Equal(@"D:\x\b\c", LinkFinder.RealFolder(@"C:\a\j\b\c", @"C:\a\j", @"D:\x"));
    }

    [Fact]
    public void A_link_that_is_the_destination_gives_the_target()
    {
        Assert.Equal(@"D:\x", LinkFinder.RealFolder(@"C:\a\j", @"C:\a\j", @"D:\x"));
    }

    [Fact]
    public void Case_and_separators_do_not_matter()
    {
        Assert.Equal(@"D:\x\b", LinkFinder.RealFolder(@"c:\A\J\\b\", @"C:\a\j", @"D:\x"));
        Assert.Equal(@"D:\x\b", LinkFinder.RealFolder("C:/a/j/b", @"C:\a\j\", @"D:\x\"));
    }

    [Fact]
    public void A_target_that_is_a_root_is_joined_with_one_separator()
    {
        Assert.Equal(@"D:\b", LinkFinder.RealFolder(@"C:\a\j\b", @"C:\a\j", @"D:\"));
    }

    [Fact]
    public void A_link_that_is_not_in_the_path_answers_null()
    {
        Assert.Null(LinkFinder.RealFolder(@"C:\a\k\b", @"C:\a\j", @"D:\x"));
        Assert.Null(LinkFinder.RealFolder(@"C:\a", @"C:\a\j", @"D:\x"));
        Assert.Null(LinkFinder.RealFolder(@"E:\a\j", @"C:\a\j", @"D:\x"));
    }

    [Fact]
    public void The_extended_length_spelling_is_read_as_the_plain_one()
    {
        Assert.Equal(@"D:\x\b", LinkFinder.RealFolder(@"\\?\C:\a\j\b", @"C:\a\j", @"D:\x"));
        Assert.Equal(@"D:\x\b", LinkFinder.RealFolder(@"\\?\UNC\srv\share\j\b", @"\\srv\share\j", @"D:\x"));
    }

    [Fact]
    public void A_path_with_a_dot_part_has_no_real_folder_to_name()
    {
        Assert.Null(LinkFinder.RealFolder(@"C:\a\j\..\b", @"C:\a\j", @"D:\x"));
        Assert.Null(LinkFinder.RealFolder(@"C:\a\j\.\b", @"C:\a\j", @"D:\x"));
    }

    [Fact]
    public void A_search_that_throws_leaves_a_notice_with_no_folder_to_name()
    {
        var notice = RefusedLinkNotice.For(@"C:\a\j", new ThrowingFinder());

        Assert.Equal(@"C:\a\j", notice.Folder);
        Assert.Null(notice.RealFolder);
    }

    private sealed class ThrowingFinder : ILinkFinder
    {
        public FoundLink? Find(string destination) => throw new NotSupportedException();
    }

    [Fact]
    public void A_path_that_is_not_rooted_has_no_link_to_find()
    {
        Assert.Null(LinkFinder.RealFolder(@"a\j\b", @"a\j", @"D:\x"));
    }

    [Fact]
    public void A_share_path_is_walked_from_its_share()
    {
        Assert.Equal(@"D:\x\b", LinkFinder.RealFolder(@"\\srv\share\j\b", @"\\srv\share\j", @"D:\x"));
    }
}
