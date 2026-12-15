using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// What the by-path destination guard clears from a Move's destination, and the names it
/// takes for a leftover, over a substituted filesystem.
/// </summary>
public class ByPathDestinationGuardLeftoversTests
{
    private static readonly string Destination = Path.Combine(Path.GetTempPath(), "ic-leftovers-backup");

    private readonly MockFileSystem _fs = new();
    private readonly ByPathDestinationGuard _guard;

    public ByPathDestinationGuardLeftoversTests()
    {
        _fs.AddDirectory(Destination);
        _guard = new ByPathDestinationGuard(_fs);
    }

    private static string Hex(char c) => new(c, 32);

    private string At(string name) => _fs.Path.Combine(Destination, name);

    [Fact]
    public void A_name_the_guard_gives_a_copy_is_a_temporary_copy_name()
    {
        Assert.True(HandleDestinationGuard.IsTemporaryCopyName(HandleDestinationGuard.TemporaryCopyName()));
    }

    [Fact]
    public void A_temporary_copy_name_with_upper_case_hex_is_one()
    {
        Assert.True(HandleDestinationGuard.IsTemporaryCopyName("InstallerClean-copying-" + Hex('A') + ".tmp"));
        Assert.True(HandleDestinationGuard.IsTemporaryCopyName("InstallerClean-copying-0123456789ABCDEFabcdef0123456789.tmp"));
    }

    [Fact]
    public void A_temporary_copy_name_with_its_prefix_and_suffix_in_another_case_is_one()
    {
        Assert.True(HandleDestinationGuard.IsTemporaryCopyName("INSTALLERCLEAN-COPYING-" + Hex('a') + ".TMP"));
        Assert.True(HandleDestinationGuard.IsTemporaryCopyName("installerclean-copying-" + Hex('a') + ".tmp"));
    }

    [Theory]
    [InlineData("InstallerClean-copying-" + "0123456789abcdef0123456789abcde" + ".tmp")] // 31 hex
    [InlineData("InstallerClean-copying-" + "0123456789abcdef0123456789abcdef0" + ".tmp")] // 33 hex
    [InlineData("InstallerClean-copying-" + "0123456789abcdef0123456789abcdeg" + ".tmp")] // a non-hex character
    [InlineData("InstallerClean-copying-" + "0123456789abcdef0123456789abcde " + ".tmp")] // a space
    [InlineData("InstallerClean-0123456789abcdef0123456789abcdef.tmp")] // a probe name
    [InlineData("InstallerClean-copying-.tmp")]
    [InlineData("InstallerClean-copying-0123456789abcdef0123456789abcdef.tmp.bak")] // an extra suffix
    [InlineData("InstallerClean-copying-0123456789abcdef0123456789abcdef.msi")]
    [InlineData("x-InstallerClean-copying-0123456789abcdef0123456789abcdef.tmp")]
    [InlineData("")]
    public void A_name_that_is_not_a_temporary_copy_name_is_not_taken_for_one(string name)
    {
        Assert.False(HandleDestinationGuard.IsTemporaryCopyName(name));
    }

    [Fact]
    public void Clearing_the_leftovers_removes_each_copy_and_each_empty_probe_file_and_nothing_else()
    {
        var copyWithBytes = At(HandleDestinationGuard.TemporaryCopyName());
        var emptyCopy = At(HandleDestinationGuard.TemporaryCopyName());
        var emptyProbe = At(InHandFolders.NewProbeName());
        var probeWithBytes = At(InHandFolders.NewProbeName());
        var other = At("InstallerClean-other.tmp");
        var cached = At("a.msi");
        var inSubfolder = _fs.Path.Combine(Destination, "sub", HandleDestinationGuard.TemporaryCopyName());
        _fs.AddFile(copyWithBytes, new MockFileData("half a copy"));
        _fs.AddFile(emptyCopy, new MockFileData(""));
        _fs.AddFile(emptyProbe, new MockFileData(""));
        _fs.AddFile(probeWithBytes, new MockFileData("not empty"));
        _fs.AddFile(other, new MockFileData(""));
        _fs.AddFile(cached, new MockFileData("payload"));
        _fs.AddFile(inSubfolder, new MockFileData("in a subfolder"));
        using var destination = _guard.Open(Destination, out _)!;

        _guard.ClearLeftovers(destination);

        Assert.False(_fs.File.Exists(copyWithBytes));
        Assert.False(_fs.File.Exists(emptyCopy));
        Assert.False(_fs.File.Exists(emptyProbe));
        Assert.True(_fs.File.Exists(probeWithBytes));
        Assert.True(_fs.File.Exists(other));
        Assert.True(_fs.File.Exists(cached));
        Assert.True(_fs.File.Exists(inSubfolder));
    }

    [Fact]
    public void Clearing_the_leftovers_of_a_folder_with_none_changes_nothing()
    {
        _fs.AddFile(At("a.msi"), new MockFileData("payload"));
        using var destination = _guard.Open(Destination, out _)!;

        _guard.ClearLeftovers(destination);

        Assert.Equal([At("a.msi")], _fs.Directory.GetFiles(Destination));
    }
}
