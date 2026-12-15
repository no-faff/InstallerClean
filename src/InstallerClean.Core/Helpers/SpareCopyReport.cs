using InstallerClean.Resources;
using InstallerClean.Services;

namespace InstallerClean.Helpers;

/// <summary>
/// The sentence saying which spare copies a Move by copy left in the backup folder
/// (<see cref="MoveResult.SpareCopiesLeft"/>): a copy of an installer file that Windows would
/// not let the app delete once the file itself stayed in the Installer folder. It gives each
/// copy's full path, spelt as a person reads it, says that the file itself is still in the
/// Installer folder and that the copy can be deleted. It names no cause. Empty where no copy
/// was left, and a singular for one copy and a plural for more, each call naming its own key,
/// which the counted-string inventory reads.
/// </summary>
internal static class SpareCopyReport
{
    /// <summary>The finished card's line.</summary>
    internal static string WindowLine(IEnumerable<string> copies)
    {
        var shown = Shown(copies);
        return shown.Count == 0
            ? string.Empty
            : string.Format(DisplayHelpers.Pluralise(shown.Count, Strings.Completion_SpareCopy_Singular,
                Strings.Completion_SpareCopy_Plural, "Completion.SpareCopy"), string.Join(", ", shown));
    }

    /// <summary>The command line's line.</summary>
    internal static string CommandLine(IEnumerable<string> copies)
    {
        var shown = Shown(copies);
        return shown.Count == 0
            ? string.Empty
            : string.Format(DisplayHelpers.Pluralise(shown.Count, Strings.Cli_SpareCopy_Singular,
                Strings.Cli_SpareCopy_Plural, "Cli.SpareCopy"), string.Join(", ", shown));
    }

    private static List<string> Shown(IEnumerable<string> copies) =>
        copies.Select(InstallerCacheHelpers.AsShown).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
}
