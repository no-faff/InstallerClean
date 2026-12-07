using InstallerClean.Resources;
using InstallerClean.Services;

namespace InstallerClean.Helpers;

/// <summary>
/// The sentences saying what a scan, or the command line's put-back run, did with the files
/// an earlier Move or Delete had left in the app's own folder inside the Installer folder
/// (<see cref="IInHandRecovery"/>): those it put back and those it left for a later scan to
/// try again. On the command line, one line for each of the two that has a file, each naming
/// its files, and a line for a scan whose wait for its turn ran out
/// (<see cref="InHandRecoveryResult.NoTurn"/>), which names no file. In the window, the files
/// left, and no line for the files put back, which are back where they belong, nor for a wait
/// that ran out, after which the window keeps the lines it already shows. A put-back
/// that could not finish (<see cref="InHandRecoveryResult.StoppedPartWay"/>) is said in both.
///
/// THE LINE FOR THE FILES LEFT NAMES NO CAUSE: a later scan tries again with every file
/// left, whether its name was taken, Windows refused the open or the rename, or something
/// other than a running batch had it open. It gives each file's full path where it lies,
/// spelt as a person reads it, so the person can find it, and says what the person can do.
/// </summary>
internal static class PutBackReport
{
    /// <summary>The command line's line for the files <paramref name="putBack"/> put back.</summary>
    internal static string CommandLine(InHandRecoveryResult putBack) =>
        putBack.PutBack.Count == 0 ? string.Empty : string.Format(Strings.Cli_ScanPutBack, Names(putBack.PutBack));

    /// <summary>The command line's lines for what <paramref name="putBack"/> did, in order, each one there is.</summary>
    internal static IEnumerable<string> CommandLines(InHandRecoveryResult putBack)
    {
        if (putBack.NoTurn) yield return Strings.Cli_ScanPutBackNoTurn;
        if (putBack.PutBack.Count > 0) yield return CommandLine(putBack);
        if (putBack.LeftForALaterScan.Count > 0)
        {
            var shown = Shown(putBack.LeftForALaterScan);
            yield return string.Format(DisplayHelpers.Pluralise(shown.Count, Strings.Cli_ScanLeftInHand_Singular,
                Strings.Cli_ScanLeftInHand_Plural, "Cli.ScanLeftInHand"), string.Join(", ", shown));
        }
        if (putBack.StoppedPartWay) yield return Strings.Cli_PutBackStoppedPartWay;
    }

    /// <summary>
    /// The lines of the command line's put-back run (<see cref="CliContract.PutBackSwitch"/>)
    /// for what <paramref name="putBack"/> did, in order, each one there is.
    /// </summary>
    internal static IEnumerable<string> PutBackRunLines(InHandRecoveryResult putBack)
    {
        if (putBack.PutBack.Count > 0) yield return string.Format(Strings.Cli_PutBackPutBack, Names(putBack.PutBack));
        if (putBack.LeftForALaterScan.Count > 0)
        {
            var shown = Shown(putBack.LeftForALaterScan);
            yield return string.Format(DisplayHelpers.Pluralise(shown.Count, Strings.Cli_PutBackLeftInHand_Singular,
                Strings.Cli_PutBackLeftInHand_Plural, "Cli.PutBackLeftInHand"), string.Join(", ", shown));
        }
        // The run's exit code counts a put-back that stopped part way as a file left, so the
        // run says it.
        if (putBack.StoppedPartWay) yield return Strings.Cli_PutBackStoppedPartWay;
    }

    /// <summary>
    /// The window's lines for what <paramref name="putBack"/> did not finish: the files it
    /// left where they lie for a later scan, and under them, after an empty line, that it
    /// could not finish. Empty where there is neither.
    /// </summary>
    internal static string WindowLines(InHandRecoveryResult putBack)
    {
        var left = string.Empty;
        if (putBack.LeftForALaterScan.Count > 0)
        {
            var shown = Shown(putBack.LeftForALaterScan);
            left = string.Format(DisplayHelpers.Pluralise(shown.Count, Strings.Summary_LeftInHand_Singular,
                Strings.Summary_LeftInHand_Plural, "Summary.LeftInHand"), string.Join(", ", shown));
        }
        if (!putBack.StoppedPartWay) return left;
        return left.Length == 0
            ? Strings.Summary_PutBackStoppedPartWay
            : left + Environment.NewLine + Environment.NewLine + Strings.Summary_PutBackStoppedPartWay;
    }

    /// <summary>
    /// The files at <paramref name="paths"/>, each where it lies, spelt as a person reads it
    /// and each once. The lines for files left take the singular for one and the plural
    /// for more, each call naming its own key, which the counted-string inventory reads.
    /// </summary>
    private static List<string> Shown(IEnumerable<string> paths) =>
        paths.Select(InstallerCacheHelpers.AsShown).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// The files' names, without their folder, separated by a comma and a space, each once:
    /// two earlier batches can each have left a file of the same name.
    /// </summary>
    internal static string Names(IEnumerable<string> paths) =>
        string.Join(", ", paths.Select(PathText.GetFileName).Distinct(StringComparer.OrdinalIgnoreCase));
}
