using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The Installer folder as a person reads it:
/// <see cref="InstallerCacheHelpers.OnDiskSpelling(string, Func{string, IReadOnlyList{string}?})"/>
/// over a folder listing the test gives, each part spelt as the folder above holds its name;
/// and, on this machine, <see cref="InstallerCacheHelpers.InstallerFolderAsShown"/> and
/// <see cref="InstallerCacheHelpers.AsShown"/>.
/// </summary>
public sealed class InstallerCacheHelpersOnDiskSpellingTests
{
    // Matched exactly, so a lookup built from the spelling given rather than the one read
    // above it finds nothing.
    private static Func<string, IReadOnlyList<string>?> Disk(params (string Path, string Name)[] entries) =>
        path => entries.FirstOrDefault(entry => string.Equals(entry.Path, path, StringComparison.Ordinal)) is { Name: { } name }
            ? new[] { name }
            : null;

    [Fact]
    public void Each_part_takes_the_name_the_folder_above_holds()
    {
        var spelt = InstallerCacheHelpers.OnDiskSpelling(
            @"C:\WINDOWS\INSTALLER",
            Disk((@"C:\WINDOWS", "Windows"), (@"C:\Windows\INSTALLER", "Installer")));

        Assert.Equal(@"C:\Windows\Installer", spelt);
    }

    [Fact]
    public void The_drive_letter_is_upper_case()
    {
        var spelt = InstallerCacheHelpers.OnDiskSpelling(
            @"c:\Windows\Installer",
            Disk((@"C:\Windows", "Windows"), (@"C:\Windows\Installer", "Installer")));

        Assert.Equal(@"C:\Windows\Installer", spelt);
    }

    [Fact]
    public void A_part_whose_name_will_not_read_keeps_the_spelling_given_and_the_parts_after_it_are_still_read()
    {
        var spelt = InstallerCacheHelpers.OnDiskSpelling(
            @"C:\WINDOWS\INSTALLER",
            Disk((@"C:\WINDOWS\INSTALLER", "Installer")));

        Assert.Equal(@"C:\WINDOWS\Installer", spelt);
    }

    [Fact]
    public void A_path_not_on_a_drive_letter_is_answered_as_given()
    {
        var asked = new List<string>();
        var spelt = InstallerCacheHelpers.OnDiskSpelling(@"\\server\share\Installer", path =>
        {
            asked.Add(path);
            return new[] { "x" };
        });

        Assert.Equal(@"\\server\share\Installer", spelt);
        Assert.Empty(asked);
    }

    [Fact]
    public void A_name_that_reads_empty_keeps_the_spelling_given()
    {
        var spelt = InstallerCacheHelpers.OnDiskSpelling(@"C:\WINDOWS", _ => Array.Empty<string>());

        Assert.Equal(@"C:\WINDOWS", spelt);
    }

    [Fact]
    public void A_short_name_given_for_a_long_one_keeps_the_spelling_given()
    {
        var spelt = InstallerCacheHelpers.OnDiskSpelling(
            @"C:\WINDOW~1\Installer",
            Disk((@"C:\WINDOW~1", "Windows"), (@"C:\WINDOW~1\Installer", "Installer")));

        Assert.Equal(@"C:\WINDOW~1\Installer", spelt);
    }

    [Fact]
    public void The_folder_as_shown_names_the_folder_the_app_scans_in_another_case_at_most()
    {
        Assert.Equal(InstallerCacheHelpers.InstallerFolder, InstallerCacheHelpers.InstallerFolderAsShown, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void AsShown_spells_each_run_naming_the_folder_as_shown_and_leaves_the_rest()
    {
        var folder = InstallerCacheHelpers.InstallerFolder;
        var text = "a " + folder.ToUpperInvariant() + "\\x.msi and " + folder.ToLowerInvariant() + " b";

        var shown = InstallerCacheHelpers.AsShown(text);

        var asShown = InstallerCacheHelpers.InstallerFolderAsShown;
        Assert.Equal("a " + asShown + "\\x.msi and " + asShown + " b", shown);
    }
}
