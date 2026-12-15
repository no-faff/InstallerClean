using InstallerClean.Models;
using InstallerClean.Resources;

namespace InstallerClean.Tests.Models;

/// <summary>
/// Display-formatting pins for <see cref="FileOperationError"/> subtypes.
/// </summary>
public class FileOperationErrorTests
{
    [Fact]
    public void FileInUse_reads_for_both_operations_and_names_neither()
    {
        // Move and Delete share this category, both reaching it by
        // discriminating the same two HRESULTs off an IOException. So the
        // sentence names neither verb: "move" or "delete" would be wrong to half
        // the readers who see it.
        var err = new FileInUse(@"C:\Windows\Installer\x.msi");

        Assert.Equal(Strings.Error_FileInUse_Singular, err.LocalisedMessage);
        Assert.Contains("Another program is using this file", err.LocalisedMessage);
        Assert.DoesNotContain("move", err.LocalisedMessage, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("delete", err.LocalisedMessage, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("x.msi", err.LocalisedMessage);
    }

    /// <summary>
    /// The per-file sentence and the list heading are two different jobs. The
    /// CLI prints LocalisedMessage after "filename: " for every failed file, so
    /// it stays singular whatever the bucket size; the completion overlay puts
    /// LocalisedGroupHeading over the list of filenames beneath it, so it
    /// inflects.
    /// </summary>
    [Fact]
    public void LocalisedMessage_stays_singular_while_the_heading_inflects()
    {
        var err = new FileInUse(@"C:\Windows\Installer\x.msi");

        Assert.Equal(Strings.Error_FileInUse_Singular, err.LocalisedMessage);
        Assert.Equal(Strings.Error_FileInUse_Singular, err.LocalisedGroupHeading(1));
        Assert.Equal(Strings.Error_FileInUse_Plural, err.LocalisedGroupHeading(4));
    }

    [Fact]
    public void The_pluralising_categories_pick_their_plural_heading_for_a_bucket()
    {
        FileOperationError[] errors =
        [
            new FileInUse(@"C:\Windows\Installer\a.msi"),
            new IOFailure(@"C:\Windows\Installer\b.msi"),
            new AccessDenied(@"C:\Windows\Installer\c.msi"),
            new UnknownError(@"C:\Windows\Installer\d.msi"),
            new FileKeptChanging(@"C:\Windows\Installer\e.msi"),
            new SourceIsReparsePoint(@"C:\Windows\Installer\f.msi"),
            new CandidateOutsideCache(@"C:\Windows\Installer\g.msi"),
            new SpareCopyStayed(@"C:\Windows\Installer\h.msi"),
        ];
        string[] plurals =
        [
            Strings.Error_FileInUse_Plural,
            Strings.Error_IOFailure_Plural,
            Strings.Error_AccessDenied_Plural,
            Strings.Error_UnknownError_Plural,
            Strings.Error_FileKeptChanging_Plural,
            Strings.Error_SourceIsReparsePoint_Plural,
            Strings.Error_CandidateOutsideCache_Plural,
            Strings.Error_SpareCopyStayed_Plural,
        ];

        for (int i = 0; i < errors.Length; i++)
            Assert.Equal(plurals[i], errors[i].LocalisedGroupHeading(3));
    }

    [Fact]
    public void A_category_with_no_plural_form_heads_its_bucket_with_its_own_sentence()
    {
        // A missing source reads as a complete statement whatever the count, so it
        // has no plural variant and the base class default has to carry it rather
        // than a lookup missing and returning empty.
        var missing = new MissingSourceFile(@"C:\Windows\Installer\x.msi");

        Assert.Equal(missing.LocalisedMessage, missing.LocalisedGroupHeading(5));
    }
}
