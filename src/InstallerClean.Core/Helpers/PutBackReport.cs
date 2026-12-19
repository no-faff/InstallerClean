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
/// other than a running batch had it open. It names each file and the temporary folder the
/// files are inside, spelt as a person reads it, so the person can find them, and says what
/// the person can do.
/// </summary>
internal static class PutBackReport
{
    /// <summary>The command line's line for the files <paramref name="putBack"/> put back.</summary>
    internal static string CommandLine(InHandRecoveryResult putBack)
    {
        if (putBack.PutBack.Count == 0) return string.Empty;
        var names = DistinctNames(putBack.PutBack);
        return PutBackLine(DisplayHelpers.Pluralise(names.Count, Strings.Cli_ScanPutBack_Singular,
            Strings.Cli_ScanPutBack_Plural, "Cli.ScanPutBack"), names);
    }

    /// <summary>The command line's lines for what <paramref name="putBack"/> did, in order, each one there is.</summary>
    internal static IEnumerable<string> CommandLines(InHandRecoveryResult putBack)
    {
        if (putBack.NoTurn) yield return Strings.Cli_ScanPutBackNoTurn;
        if (putBack.PutBack.Count > 0) yield return CommandLine(putBack);
        if (putBack.LeftForALaterScan.Count > 0)
        {
            var names = DistinctNames(putBack.LeftForALaterScan);
            yield return LeftLine(DisplayHelpers.Pluralise(names.Count, Strings.Cli_ScanLeftInHand_Singular,
                Strings.Cli_ScanLeftInHand_Plural, "Cli.ScanLeftInHand"), names);
        }
        if (putBack.StoppedPartWay) yield return StoppedPartWay(Strings.Cli_PutBackStoppedPartWay);
    }

    /// <summary>
    /// The lines of the command line's put-back run (<see cref="CliContract.PutBackSwitch"/>)
    /// for what <paramref name="putBack"/> did, in order, each one there is.
    /// </summary>
    internal static IEnumerable<string> PutBackRunLines(InHandRecoveryResult putBack)
    {
        if (putBack.PutBack.Count > 0)
        {
            var names = DistinctNames(putBack.PutBack);
            yield return PutBackLine(DisplayHelpers.Pluralise(names.Count, Strings.Cli_PutBackPutBack_Singular,
                Strings.Cli_PutBackPutBack_Plural, "Cli.PutBackPutBack"), names);
        }
        if (putBack.LeftForALaterScan.Count > 0)
        {
            var names = DistinctNames(putBack.LeftForALaterScan);
            yield return LeftLine(DisplayHelpers.Pluralise(names.Count, Strings.Cli_PutBackLeftInHand_Singular,
                Strings.Cli_PutBackLeftInHand_Plural, "Cli.PutBackLeftInHand"), names);
        }
        // The run's exit code counts a put-back that stopped part way as a file left, so the
        // run says it.
        if (putBack.StoppedPartWay) yield return StoppedPartWay(Strings.Cli_PutBackStoppedPartWay);
    }

    /// <summary>
    /// What is known to be left in the app's folder once <paramref name="latest"/>, a scan's
    /// report of its put-back, is added to <paramref name="earlier"/>, what was known before
    /// it: the files left, and whether a put-back could not finish.
    ///
    /// A scan with no report, or whose put-back did not have its turn, did not look, and
    /// <paramref name="earlier"/> stands. Otherwise the files are those the report names as
    /// left, and those of the earlier ones it did not reach
    /// (<see cref="InHandRecoveryResult.Unreached"/>): a put-back that reached everything
    /// replaces them all, and a file reached and not named is no longer left. The earlier
    /// "could not finish" stands while there is something the report did not reach. A file
    /// known before keeps its place in the order, so the same files word the same lines.
    /// </summary>
    internal static InHandRecoveryResult Known(InHandRecoveryResult earlier, InHandRecoveryResult? latest)
    {
        if (latest is null || latest.NoTurn) return earlier;

        var named = new HashSet<string>(latest.LeftForALaterScan, StringComparer.OrdinalIgnoreCase);
        return InHandRecoveryResult.None with
        {
            LeftForALaterScan = earlier.LeftForALaterScan.Where(file => named.Contains(file) || latest.DidNotReach(file))
                .Concat(latest.LeftForALaterScan).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            StoppedPartWay = latest.StoppedPartWay || (earlier.StoppedPartWay && latest.Unreached?.Count > 0),
        };
    }

    /// <summary>
    /// The window's lines for what <paramref name="putBack"/> did not finish: the files it
    /// left where they lie for a later scan, by name and counted, with the temporary folder
    /// they are inside, and under them, after an empty line, that it could not finish. Empty
    /// where there is neither. A name two earlier batches each left a file under is named,
    /// and counted, once: only one file can have that name in the Installer folder.
    /// </summary>
    internal static string WindowLines(InHandRecoveryResult putBack)
    {
        var left = string.Empty;
        if (putBack.LeftForALaterScan.Count > 0)
        {
            var names = DistinctNames(putBack.LeftForALaterScan);
            left = LeftLine(DisplayHelpers.Pluralise(names.Count, Strings.Summary_LeftInHand_Singular,
                Strings.Summary_LeftInHand_Plural, "Summary.LeftInHand"), names);
        }
        if (!putBack.StoppedPartWay) return left;
        var stopped = StoppedPartWay(Strings.Summary_PutBackStoppedPartWay);
        return left.Length == 0 ? stopped : left + Environment.NewLine + Environment.NewLine + stopped;
    }

    /// <summary>
    /// The line for the files named <paramref name="names"/>, left where they lie for a later
    /// scan, in <paramref name="format"/>, the singular or the plural its caller chose for how
    /// many names there are: their names as a list, the temporary folder they are inside, and
    /// the count. Each caller chooses the form with its own key in view, which the
    /// counted-string inventory reads at the call.
    /// </summary>
    private static string LeftLine(string format, List<string> names) =>
        string.Format(format, DisplayHelpers.JoinAsList(names), InHandFolders.FolderAsShown, names.Count);

    /// <summary>The line for the files named <paramref name="names"/>, put back, in <paramref name="format"/>, as <see cref="LeftLine"/> takes it: their names as a list.</summary>
    private static string PutBackLine(string format, List<string> names) =>
        string.Format(format, DisplayHelpers.JoinAsList(names));

    /// <summary>The line that a put-back could not finish, naming the temporary folder.</summary>
    private static string StoppedPartWay(string format) => string.Format(format, InHandFolders.FolderAsShown);

    /// <summary>
    /// The names of the files at <paramref name="paths"/>, without their folder, each once: a
    /// name two earlier batches each left a file under is named, and counted, once, since only
    /// one file can have that name in the Installer folder.
    /// </summary>
    private static List<string> DistinctNames(IEnumerable<string> paths) =>
        paths.Select(path => PathText.GetFileName(path) ?? path).Distinct(StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>
    /// The files' names, without their folder, separated by a comma and a space, each once:
    /// two earlier batches can each have left a file of the same name.
    /// </summary>
    internal static string Names(IEnumerable<string> paths) =>
        string.Join(", ", paths.Select(PathText.GetFileName).Distinct(StringComparer.OrdinalIgnoreCase));
}
