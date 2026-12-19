using InstallerClean.Cli;
using InstallerClean.Models;
using InstallerClean.Resources;
using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The command line's half of the held-back reporting: its folds, its stopped-batch byte
/// arithmetic and its held-back stdout line.
///
/// They are tested here rather than left to the window's own coverage because the two
/// hosts do NOT share this code. The sentences and the order they come in are Core's, so
/// the two cannot disagree about the words; everything around them is written twice, once
/// per host, so the command line's side is tested on its own here.
/// </summary>
public class CliHeldBackTests
{
    private static OrphanedFile File(string name, long bytes) =>
        new($@"C:\Windows\Installer\{name}", bytes, false, false, false, Strings.Reason_Orphaned);

    /// <summary>
    /// The held-back sentence for a count, composed the way the line under test
    /// is: the form the count reaches in the displayed language, and the count
    /// formatted for that language. Reading the plural key straight answers for
    /// English and for every language whose rule has two arms, and parts company
    /// with the line wherever a Few form covers the count or the count is grouped.
    /// </summary>
    private static string HeldBackSentence(int count) =>
        string.Format(
            DisplayHelpers.Pluralise(count, Strings.Completion_HeldBack_Singular,
                Strings.Completion_HeldBack_Plural, "Completion.HeldBack"),
            DisplayHelpers.FormatCount(count));

    [Fact]
    public void FoldHeldBack_drops_the_held_back_rows_and_keeps_the_rest_in_order()
    {
        var files = new[] { File("a.msi", 1024), File("b.msp", 2048), File("c.msi", 4096) };

        var folded = Program.FoldHeldBack(files, new[] { @"C:\Windows\Installer\b.msp" });

        Assert.Equal(
            new[] { @"C:\Windows\Installer\a.msi", @"C:\Windows\Installer\c.msi" },
            folded.Select(f => f.FullPath));
    }

    [Fact]
    public void FoldHeldBack_matches_a_held_back_path_whatever_its_case()
    {
        // A claim's package path reaches the fold having been normalised the way
        // the registered rows are, and the scan matches paths case-insensitively
        // throughout. A fold that did not would silently keep a file the re-read
        // had just condemned inside the batch's own account of itself.
        var files = new[] { File("a.msi", 1024), File("b.msp", 2048) };

        var folded = Program.FoldHeldBack(files, new[] { @"c:\windows\installer\B.MSP" });

        Assert.Single(folded);
        Assert.Equal(@"C:\Windows\Installer\a.msi", folded[0].FullPath);
    }

    [Fact]
    public void FoldHeldBack_with_nothing_held_back_keeps_the_whole_batch()
    {
        var files = new[] { File("a.msi", 1024), File("b.msp", 2048) };

        var folded = Program.FoldHeldBack(files, Array.Empty<string>());

        Assert.Equal(files.Select(f => f.FullPath), folded.Select(f => f.FullPath));
    }

    [Fact]
    public void CompletedBytes_reads_the_list_positionally_so_the_fold_decides_the_rows()
    {
        // The sharpest fault this surface has had, and the reason the aborted path
        // needs the fold at least as much as the completed one. A stopped batch
        // reports how many files it reached, not which, so the bytes are taken from
        // the first that-many entries of the list it is handed. Hand it an
        // unfolded list and a held-back file sitting inside those positions has
        // its bytes counted as moved while a file that really moved drops off the
        // end: not an inflated total, the wrong rows.
        var held = File("held.msp", 4096);
        var moved = File("moved.msi", 1024);
        var untouched = File("untouched.msi", 2048);
        var unfolded = new[] { held, moved, untouched };
        var noErrors = Array.Empty<FileOperationError>();

        var wrong = Program.CompletedBytes(unfolded, completedCount: 1, noErrors);
        var right = Program.CompletedBytes(
            Program.FoldHeldBack(unfolded, new[] { held.FullPath }), completedCount: 1, noErrors);

        Assert.Equal(4096, wrong);
        Assert.Equal(1024, right);
    }

    [Fact]
    public void CompletedBytes_over_a_folded_list_excludes_the_files_that_errored()
    {
        var held = File("held.msp", 4096);
        var failed = File("failed.msi", 512);
        var moved = File("moved.msi", 1024);
        var untouched = File("untouched.msi", 2048);
        var errors = new FileOperationError[] { new AccessDenied(failed.FullPath) };

        var bytes = Program.CompletedBytes(
            Program.FoldHeldBack(new[] { held, failed, moved, untouched }, new[] { held.FullPath }),
            completedCount: 1, errors);

        // Reached two of the three left in the batch (one moved, one errored), and
        // only the one that moved counts.
        Assert.Equal(1024, bytes);
    }

    [Fact]
    public void ReportHeldBack_prints_the_sentence_at_a_count_of_one()
    {
        var written = CaptureStdout(() =>
            Program.ReportHeldBack(new HeldBackReasons(Reclaimed: 1)));

        Assert.Equal(HeldBackSentence(1), written.TrimEnd());
    }

    [Theory]
    [InlineData(1, "1 error:")]
    [InlineData(2, "2 errors:")]
    [InlineData(21, "21 errors:")]
    public void The_error_header_is_singular_for_one_and_plural_for_more(int count, string expected) =>
        Assert.Equal(expected, Program.ErrorsHeader(count));

    [Fact]
    public void A_file_error_is_its_name_and_its_sentence_on_one_indented_line()
    {
        var error = new FileInUse(@"C:\Windows\Installer\a.msi");

        Assert.Equal("  a.msi: " + error.LocalisedMessage, Program.FileErrorLines(error));
    }

    [Fact]
    public void An_error_that_names_its_file_is_its_paragraphs_alone_each_line_indented()
    {
        var error = new FileLeftInHand(
            @"C:\Windows\Installer\1a2b3c.msi", @"C:\Windows\Installer\InstallerClean-temp\0123456789abcdef0123456789abcdef\marked");
        var paragraphs = error.LocalisedMessage.Replace("\r\n", "\n").Split(["\n\n"], StringSplitOptions.None);

        Assert.Equal(2, paragraphs.Length);
        Assert.Equal(
            "  " + paragraphs[0] + Environment.NewLine + Environment.NewLine + "  " + paragraphs[1],
            Program.FileErrorLines(error));
        Assert.DoesNotContain("1a2b3c.msi:", Program.FileErrorLines(error));
    }

    [Theory]
    [InlineData("de")]
    [InlineData("ru")]
    [InlineData("ja")]
    public void The_error_header_stays_English_on_a_machine_in_another_language(string cultureName)
    {
        // The command line follows the OS UI language, which is the thread's UI culture.
        var before = System.Globalization.CultureInfo.CurrentUICulture;
        System.Globalization.CultureInfo.CurrentUICulture = System.Globalization.CultureInfo.GetCultureInfo(cultureName);
        try
        {
            Assert.Equal("1 error:", Program.ErrorsHeader(1));
            Assert.Equal("3 errors:", Program.ErrorsHeader(3));
        }
        finally { System.Globalization.CultureInfo.CurrentUICulture = before; }
    }

    [Fact]
    public void ReportSpareCopies_prints_nothing_where_no_copy_was_left_and_one_line_where_some_were()
    {
        Assert.Equal(string.Empty, CaptureStdout(() => Program.ReportSpareCopies([])));

        var one = CaptureStdout(() => Program.ReportSpareCopies([@"D:\Backup\a.msi"]));
        Assert.Equal(string.Format(Strings.Cli_SpareCopy_Singular, @"D:\Backup\a.msi"), one.TrimEnd());

        var two = CaptureStdout(() => Program.ReportSpareCopies([@"D:\Backup\a.msi", @"D:\Backup\b.msp"]));
        Assert.Equal(
            string.Format(Strings.Cli_SpareCopy_Plural, @"D:\Backup\a.msi, D:\Backup\b.msp"), two.TrimEnd());
    }

    [Fact]
    public void ReportHeldBack_prints_ONE_line_for_a_batch_that_met_several_causes()
    {
        // A mixed batch, which is where four sentences used to print. It is one
        // line now and the number on it is the batch total, so stdout and the
        // window's overlay cannot disagree about how many files were held back.
        var written = CaptureStdout(() =>
            Program.ReportHeldBack(
                new HeldBackReasons(Reclaimed: 2, RecordsChanged: 1, RecordsUnreadable: 1)));

        Assert.Equal(
            new[] { HeldBackSentence(4) },
            written.TrimEnd().Split(Environment.NewLine));
    }

    [Fact]
    public void ReportHeldBack_prints_the_same_line_whichever_cause_a_batch_met()
    {
        // The line names no cause, pinned on this host too because it is the host
        // whose reader is likeliest to be scripting against the output. Two
        // batches of four kept-back files, reached by different causes, one of them
        // the cause that is about the machine rather than about any file.
        var perFile = CaptureStdout(() =>
            Program.ReportHeldBack(new HeldBackReasons(Reclaimed: 3, RecordsUnreadable: 1)));
        var machineWide = CaptureStdout(() =>
            Program.ReportHeldBack(new HeldBackReasons(OwnershipUnestablished: 4)));

        Assert.Equal(perFile, machineWide);
        Assert.Equal(HeldBackSentence(4), perFile.TrimEnd());
    }

    [Fact]
    public void ReportHeldBack_says_nothing_when_nothing_was_held_back()
    {
        // The commonest run by far. A line reporting a count of zero on every
        // clean run is noise in a scheduled task's log.
        var written = CaptureStdout(() =>
            Program.ReportHeldBack(default));

        Assert.Equal(string.Empty, written);
    }

    [Fact]
    public void AbortedMoveEventLogLine_names_the_folder_the_files_are_in()
    {
        // The audit record an RMM keeps, and the half of this fault with no
        // companion warning: the window at least follows its summary with a dialog
        // saying the folder changed, where this line stands alone in the
        // Application channel. It exists to say where the files that left
        // C:\Windows\Installer went, so naming the path the run was given, which is
        // the one path now known NOT to lead there, is the one thing it must not do.
        var files = new[] { File("a.msi", 1024), File("b.msi", 2048) };
        var ex = new MoveAbortedException(
            "swapped", new MoveResult(1, Array.Empty<FileOperationError>()),
            @"E:\where-they-really-went", MoveAbortReason.ResolvesElsewhere);

        //
        // No paired "and not the path it was given" assertion, because there is
        // nothing to assert it against: that path is not a parameter of this
        // method, which is the guarantee itself and a stronger one than a string
        // comparison. A negative over a value the call could never have seen
        // passes whatever the code does.
        var line = MachineContract.English(
            () => Program.AbortedMoveEventLogLine("/m", ex, files.Length, files));

        Assert.Contains(@"E:\where-they-really-went", line);
        // The counts either side of it, so a line that happened to carry the path
        // in some other slot would not pass. Composed rather than written out, and
        // composed through the same scope the line is: the write site builds this
        // in en-GB, so the noun compared against it is the machine contract's and
        // not the host language's.
        Assert.Contains(
            MachineContract.English(() => $"1 of 2 {DisplayHelpers.PluraliseFile(2)}"), line);
    }

    [Fact]
    public void AbortedMoveEventLogLine_carries_the_size_in_the_form_tooling_reads()
    {
        // Two terabytes moved before the batch stopped. The window and the console
        // say "2.00 TB"; the Application channel says "2048.00 GB", ungrouped and in
        // the largest unit its entries carry, because tooling reads that line by its
        // exact text.
        var files = new[] { File("a.msi", 2_199_023_255_552), File("b.msi", 2048) };
        var ex = new MoveAbortedException(
            "stopped", new MoveResult(1, Array.Empty<FileOperationError>()),
            @"E:\where-they-really-went", MoveAbortReason.StoppedResolving);

        var line = MachineContract.English(
            () => Program.AbortedMoveEventLogLine("/m", ex, files.Length, files));

        Assert.Contains("2048.00 GB", line, StringComparison.Ordinal);
        Assert.DoesNotContain("TB", line, StringComparison.Ordinal);
        // The people-facing form of the same size, so the pair above is shown to be
        // telling the two forms apart rather than passing on a line with no size in it.
        Assert.Equal("2.00 TB", MachineContract.English(() => DisplayHelpers.FormatSize(2_199_023_255_552)));
    }

    [Theory]
    [InlineData(MoveAbortReason.ResolvesElsewhere)]
    [InlineData(MoveAbortReason.StoppedResolving)]
    public void AbortedMoveEventLogLine_opens_with_what_holds_for_either_condition(
        MoveAbortReason reason)
    {
        // One line covers both of the guard's conditions and nothing selects on
        // Reason, so its opening has to hold for a batch that met either. A share
        // that dropped or an ACL that closed leaves the destination exactly where
        // the user put it, so a sentence about the destination having changed is a
        // sentence about the other condition.
        var files = new[] { File("a.msi", 1024), File("b.msi", 2048) };
        var ex = new MoveAbortedException(
            "stopped", new MoveResult(1, Array.Empty<FileOperationError>()),
            @"E:\where-they-really-went", reason);

        var line = MachineContract.English(
            () => Program.AbortedMoveEventLogLine("/m", ex, files.Length, files));

        Assert.DoesNotContain("the destination changed", line, StringComparison.OrdinalIgnoreCase);
        // Beside the absence, so the absence is attributable: a line that had
        // stopped saying anything about the destination at all would satisfy the
        // assertion above on its own.
        Assert.Contains("could no longer confirm the destination", line, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(1, "/s mode: 1 program entry in Windows Installer's records could not be checked, so no superseded patch was listed as safe to delete.")]
    [InlineData(3, "/s mode: 3 program entries in Windows Installer's records could not be checked, so no superseded patch was listed as safe to delete.")]
    public void The_withheld_notice_counts_entries_that_could_not_be_checked(int entries, string expected)
    {
        // Three kinds reach this figure and never overlap: a code the enumeration
        // returned that could not be checked, a code it never returned that Windows would
        // not answer about, and a registry key whose name is no code. What is true of all
        // three is that the entry could not be checked, and the third need not be a
        // program. Composed here exactly as the write site composes it.
        var line = MachineContract.English(() => string.Format(
            DisplayHelpers.Pluralise(entries,
                Strings.Cli_EventLogScanWithheld_Singular,
                Strings.Cli_EventLogScanWithheld_Plural,
                "Cli.EventLogScanWithheld"),
            "/s", entries));

        Assert.Equal(expected, line);
    }

    [Theory]
    [InlineData(1, "/s mode: 1 cached patch file could not be matched to any program this scan could ask about, so no superseded patch was listed as safe to delete.")]
    [InlineData(4, "/s mode: 4 cached patch files could not be matched to any program this scan could ask about, so no superseded patch was listed as safe to delete.")]
    public void The_withheld_notice_counts_patch_files_where_they_are_the_only_reason(int files, string expected)
    {
        var line = MachineContract.English(() => string.Format(
            DisplayHelpers.Pluralise(files,
                Strings.Cli_EventLogScanWithheldPatchFiles_Singular,
                Strings.Cli_EventLogScanWithheldPatchFiles_Plural,
                "Cli.EventLogScanWithheldPatchFiles"),
            "/s", files));

        Assert.Equal(expected, line);
    }

    [Theory]
    [InlineData(1, "/d mode: InstallerClean could not be certain that 1 superseded file is no longer needed, so it left it alone.")]
    [InlineData(5, "/d mode: InstallerClean could not be certain that 5 superseded files are no longer needed, so it left them alone.")]
    public void The_superseded_notice_carries_the_count_of_superseded_files_held_back(int held, string expected)
    {
        // Event ID 3003, written wherever ScanResult.SupersededHeldBackCount is above nought
        // and carrying that count, so a run nobody watches still records it.
        var line = MachineContract.English(() => string.Format(
            DisplayHelpers.Pluralise(held,
                Strings.Cli_EventLogSupersededHeldBack_Singular,
                Strings.Cli_EventLogSupersededHeldBack_Plural,
                "Cli.EventLogSupersededHeldBack"),
            "/d", held));

        Assert.Equal(expected, line);
        Assert.Equal(3003, CliContract.EventIdFor(CliEventClass.ScanSupersededHeldBackNotice));
        Assert.Equal(System.Diagnostics.EventLogEntryType.Warning,
            CliContract.EntryTypeFor(CliEventClass.ScanSupersededHeldBackNotice));
    }

    /// <summary>
    /// The two Event ID 3002 notices, composed with the three arguments the write
    /// site passes and inside the en-GB scope it builds them in.
    ///
    /// It holds the wording and the argument slots, read back from the templates
    /// rather than from a run.
    ///
    /// THE en-GB SCOPE IS THE WRITE SITE'S OWN DOOR RATHER THAN A CHECK ON IT.
    /// The template is the neutral's alone, no satellite declaring either of these
    /// keys. The noun beside the count is a different matter: its Plural.File pair
    /// is declared in every satellite the app ships, and the Slavic languages carry
    /// a Few form that a count of three reaches. So the scope does govern part of
    /// the composed line, and whatever the assertion compares against it is built
    /// inside the same scope.
    /// </summary>
    /// <remarks>
    /// A SHARE-NAMING WORD IS THE MECHANICAL HALF OF A CLAIM ABOUT TWO RUNS. Both
    /// notices are written where the offer survived beside the withheld half AND
    /// where nothing was offered at all, and on the second of those the outcome
    /// entry one band away says the app could not establish that any of the files
    /// are unneeded. A word here naming a share of them describes one machine two
    /// ways, a band apart in the same log. The list below is the wording that does
    /// it rather than the whole of the property, which is why the note above each
    /// value carries the reasoning.
    /// </remarks>
    [Theory]
    [InlineData(false, 3)]
    [InlineData(true, 3)]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    public void Neither_scan_notice_names_a_share_of_the_files_it_held_back(
        bool perFile, int heldBack)
    {
        var line = MachineContract.English(() => string.Format(
            perFile
                ? Strings.Cli_EventLogNothingOfferedPerFileNotice
                : Strings.Cli_EventLogNothingOfferedNotice,
            "/s", heldBack, DisplayHelpers.PluraliseFile(heldBack)));

        foreach (var share in new[] { "some", "any", "all", "every", "most", "several" })
            Assert.DoesNotMatch($@"\b{share}\b", line);

        // And the three slots the write site fills, so a line that had stopped
        // naming a share by dropping the sentence would not pass on the absence.
        Assert.StartsWith("/s mode:", line, StringComparison.Ordinal);
        // The count and its noun are built through the same door the line is, so
        // the pair compared here is the pair the write site would have produced.
        var countAndNoun = MachineContract.English(
            () => $"{heldBack} {DisplayHelpers.PluraliseFile(heldBack)}");
        Assert.Contains(countAndNoun, line, StringComparison.Ordinal);
    }

    [Fact]
    public void The_wholesale_scan_notice_is_the_only_one_of_the_two_that_names_the_walk()
    {
        // The one thing the two do not share. The wholesale arm emptied the offer it
        // built by walking the folder and says so; the per-file arm holds files back
        // out of an offer that may still have something in it, so the same clause
        // would be false of every run of that kind.
        var wholesale = MachineContract.English(() => string.Format(
            Strings.Cli_EventLogNothingOfferedNotice, "/s", 3, DisplayHelpers.PluraliseFile(3)));
        var perFile = MachineContract.English(() => string.Format(
            Strings.Cli_EventLogNothingOfferedPerFileNotice, "/s", 3, DisplayHelpers.PluraliseFile(3)));

        Assert.Contains("no file it found by looking in the folder was listed as safe to delete", wholesale, StringComparison.Ordinal);
        Assert.DoesNotContain("no file it found by looking in the folder was listed as safe to delete", perFile, StringComparison.Ordinal);
    }

    /// <summary>
    /// Runs <paramref name="action"/> with stdout redirected and returns what it
    /// wrote, putting the console back afterwards whatever happens.
    ///
    /// Console.Out is process-global, so this is only safe because the assembly
    /// disables test parallelisation (AssemblyInfo.cs, for a different reason of
    /// its own). Anything that re-enables it has to give this its own
    /// non-parallel collection or these tests will read another test's output.
    /// </summary>
    private static string CaptureStdout(Action action)
    {
        var original = Console.Out;
        using var buffer = new StringWriter();
        try
        {
            Console.SetOut(buffer);
            action();
        }
        finally
        {
            Console.SetOut(original);
        }
        return buffer.ToString();
    }
}
