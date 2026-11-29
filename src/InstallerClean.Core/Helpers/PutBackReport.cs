using InstallerClean.Resources;
using InstallerClean.Services;

namespace InstallerClean.Helpers;

/// <summary>
/// The sentences saying what a scan, or the command line's put-back run, did with the files
/// an earlier Move or Delete had left in the app's own folder inside the Installer folder
/// (<see cref="IInHandRecovery"/>): those it put back and those it left for a later scan to
/// try again. One line for each of the two that has a file, each naming its files, on the
/// command line and in the window. Empty where a list is empty.
///
/// THE LINE FOR THE FILES LEFT NAMES NO CAUSE: a later scan tries again with every file
/// left, whether its name was taken or Windows refused the open or the rename.
/// </summary>
internal static class PutBackReport
{
    /// <summary>The command line's line for the files <paramref name="putBack"/> put back.</summary>
    internal static string CommandLine(InHandRecoveryResult putBack) =>
        putBack.PutBack.Count == 0 ? string.Empty : string.Format(Strings.Cli_ScanPutBack, Names(putBack.PutBack));

    /// <summary>The command line's lines for what <paramref name="putBack"/> did, in order, each one there is.</summary>
    internal static IEnumerable<string> CommandLines(InHandRecoveryResult putBack)
    {
        if (putBack.PutBack.Count > 0) yield return CommandLine(putBack);
        if (putBack.LeftForALaterScan.Count > 0)
            yield return string.Format(Strings.Cli_ScanLeftInHand, Names(putBack.LeftForALaterScan));
    }

    /// <summary>
    /// The lines of the command line's put-back run (<see cref="CliContract.PutBackSwitch"/>)
    /// for what <paramref name="putBack"/> did, in order, each one there is.
    /// </summary>
    internal static IEnumerable<string> PutBackRunLines(InHandRecoveryResult putBack)
    {
        if (putBack.PutBack.Count > 0) yield return string.Format(Strings.Cli_PutBackPutBack, Names(putBack.PutBack));
        if (putBack.LeftForALaterScan.Count > 0)
            yield return string.Format(Strings.Cli_PutBackLeftInHand, Names(putBack.LeftForALaterScan));
        // The run's exit code counts a put-back that stopped part way as a file left, so the
        // run says it.
        if (putBack.StoppedPartWay) yield return Strings.Cli_PutBackStoppedPartWay;
    }

    /// <summary>The window's line for the files at <paramref name="paths"/>.</summary>
    internal static string WindowLine(IReadOnlyCollection<string> paths) =>
        paths.Count == 0 ? string.Empty : string.Format(Strings.Summary_PutBack, Names(paths));

    /// <summary>
    /// The window's line for the files <paramref name="left"/> left where they lie for a
    /// later scan. Empty where it left none.
    /// </summary>
    internal static string WindowLeftLines(InHandRecoveryResult left) =>
        left.LeftForALaterScan.Count == 0 ? string.Empty
            : string.Format(Strings.Summary_LeftInHand, Names(left.LeftForALaterScan));

    /// <summary>
    /// The files' names, without their folder, separated by a comma and a space, each once:
    /// two earlier batches can each have left a file of the same name.
    /// </summary>
    internal static string Names(IEnumerable<string> paths) =>
        string.Join(", ", paths.Select(PathText.GetFileName).Distinct(StringComparer.OrdinalIgnoreCase));
}
