using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// The walk over a real junction. A junction made here, with administrator rights on the
/// runner, is trusted, so Windows never refuses it (448) and the real question is replaced by
/// the test's: the walk's own finding of the link and its target, without following it, is
/// what is read.
/// </summary>
public class LinkFinderTests : IDisposable
{
    private readonly string _root = TestTemp.NewFolder("link-finder-");

    public void Dispose()
    {
        foreach (var dir in Directory.GetDirectories(_root))
        {
            if (StorageHelpers.CheckReparsePoint(dir, out _) == StorageHelpers.ReparseCheck.Yes)
                Directory.Delete(dir);
        }
        TestTemp.Delete(_root);
    }

    private string MakeJunction(string name, string target)
    {
        var link = Path.Combine(_root, name);
        AppDataFolderMoveTests.MakeLink("/J", link, target);
        return link;
    }

    [Fact]
    public void A_junction_in_the_path_is_found_with_its_target_and_the_real_folder()
    {
        var target = Path.Combine(_root, "real");
        Directory.CreateDirectory(target);
        var link = MakeJunction("j", target);

        var found = new LinkFinder(_ => true).Find(Path.Combine(link, "b", "c"));

        Assert.NotNull(found);
        Assert.Equal(link, found!.LinkPath, ignoreCase: true);
        Assert.Equal(target, found.Target, ignoreCase: true);
        Assert.Equal(Path.Combine(target, "b", "c"), found.RealFolder, ignoreCase: true);
    }

    [Fact]
    public void A_junction_that_is_the_destination_gives_its_target()
    {
        var target = Path.Combine(_root, "real");
        Directory.CreateDirectory(target);
        var link = MakeJunction("j", target);

        var found = new LinkFinder(_ => true).Find(link + @"\");

        Assert.Equal(target, found!.RealFolder, ignoreCase: true);
    }

    [Fact]
    public void A_junction_Windows_follows_is_walked_past_and_not_named()
    {
        var target = Path.Combine(_root, "real");
        Directory.CreateDirectory(target);
        var link = MakeJunction("j", target);

        Assert.Null(new LinkFinder().Find(Path.Combine(link, "b")));
    }

    [Fact]
    public void A_plain_path_has_no_link()
    {
        var plain = Path.Combine(_root, "plain", "deeper");
        Directory.CreateDirectory(plain);

        Assert.Null(new LinkFinder(_ => true).Find(plain));
    }

    [Fact]
    public void A_path_with_nothing_there_has_no_link()
    {
        Assert.Null(new LinkFinder(_ => true).Find(Path.Combine(_root, "nothing", "here")));
    }
}
