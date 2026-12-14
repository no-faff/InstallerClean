using InstallerClean.Cli;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Resources;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The put-back run's output and exit code (<see cref="Program.RunPutBack"/>), against a
/// recovery that answers what each test says.
/// </summary>
public class CliPutBackTests
{
    private const string Installer = @"C:\Windows\Installer";

    // Where a file of a batch lies in the app's temporary folder, as the put-back's result names it.
    private static string Hand(string batch, string name) => Installer + @"\InstallerClean-temp\" + batch + @"\" + name;

    // The paths as the line for the files left shows them: each spelt as a person reads it.
    private static string Shown(params string[] paths) => string.Join(", ", paths.Select(InstallerCacheHelpers.AsShown));
    private const string BatchA = "0123456789abcdef0123456789abcdef";

    private sealed class ScriptedRecovery(Func<InHandRecoveryResult> answer) : IInHandRecovery
    {
        public List<string> Asked { get; } = [];

        /// <summary>Where set, each call tells its caller that it is waiting and then that it has stopped.</summary>
        public bool Waits { get; init; }

        public Task<InHandRecoveryResult> RecoverAsync(
            string installerFolder, CancellationToken cancellationToken, Action<bool>? waiting = null)
        {
            Asked.Add(installerFolder);
            if (Waits)
            {
                waiting?.Invoke(true);
                waiting?.Invoke(false);
            }

            return Task.FromResult(answer());
        }
    }

    // A put-back whose console is closed while it runs, which asks the run to stop, and
    // which then stops with the cancel it was asked for.
    private static (CancelKey Key, ScriptedRecovery Recovery) Closed(Exception cancel)
    {
        var key = new CancelKey(_ => null, _ => { });
        return (key, new ScriptedRecovery(() =>
        {
            key.Control(Kernel32.CTRL_CLOSE_EVENT);
            throw cancel;
        }));
    }

    // The app's folder as the run reads it once the put-back is over: there and empty unless a
    // test puts files in it.
    private static (int Code, string Output) Run(
        IInHandRecovery recovery, ScriptedLeftInHand? folder = null, CancelKey? cancelKey = null)
    {
        var hand = folder ?? new ScriptedLeftInHand();
        var original = Console.Out;
        using var buffer = new StringWriter();
        try
        {
            Console.SetOut(buffer);
            var code = Program.RunPutBack(recovery, hand, Installer, cancelKey);
            return (code, buffer.ToString());
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    private static (int Code, RecordingPutBackTasks Tasks) RunUninstall(
        IInHandRecovery recovery, ScriptedLeftInHand? folder = null, bool keepAnswer = true,
        CancelKey? cancelKey = null, bool holdsLock = false)
    {
        var tasks = new RecordingPutBackTasks { KeepAnswer = keepAnswer };
        var original = Console.Out;
        using var buffer = new StringWriter();
        try
        {
            Console.SetOut(buffer);
            return (Program.RunUninstallPutBack(
                recovery, folder ?? new ScriptedLeftInHand(), tasks, Installer, cancelKey, holdsLock), tasks);
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    private static string Lines(InHandRecoveryResult result) =>
        string.Concat(PutBackReport.PutBackRunLines(result).Select(l => l + Environment.NewLine));

    [Fact]
    public void A_run_that_put_files_back_prints_the_report_lines_and_nothing_else_and_exits_ok()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi", Installer + @"\b.msp"]);

        var (code, output) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(Lines(result), output);
        Assert.NotEqual(string.Empty, output);
        Assert.Equal(CliContract.PutBackExitCode(result), code);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void A_run_with_nothing_to_put_back_prints_nothing_and_exits_ok()
    {
        var (code, output) = Run(new ScriptedRecovery(() => InHandRecoveryResult.None));

        Assert.Equal(string.Empty, output);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void A_run_that_waited_for_another_put_backs_turn_prints_the_waiting_line_once_ahead_of_the_rest()
    {
        var (code, output) = Run(new ScriptedRecovery(() => InHandRecoveryResult.None with { NoTurn = true }) { Waits = true });

        Assert.Equal(Strings.Cli_WaitingForAPutBack + Environment.NewLine + Strings.Cli_PutBackNoTurn + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Transient, code);
    }

    [Fact]
    public void A_run_that_did_not_have_its_turn_prints_the_no_turn_line_only_exits_transient_and_never_opens_the_folder()
    {
        var hand = new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7));

        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None with { NoTurn = true }), hand);

        Assert.Equal(Strings.Cli_PutBackNoTurn + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Transient, code);
        Assert.Empty(hand.Opened);
    }

    [Fact]
    public void A_run_that_left_a_file_prints_both_lines_and_exits_partial()
    {
        var result = new InHandRecoveryResult(
            [Installer + @"\a.msi"], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchA, "b.msp")]);

        // The folder holds a second file the put-back did not name; the run reports both.
        var (code, output) = Run(
            new ScriptedRecovery(() => result), new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7), ("c.msi", 9)));

        Assert.Equal(
            string.Format(Strings.Cli_PutBackPutBack, "a.msi") + Environment.NewLine
            + string.Format(Strings.Cli_PutBackLeftInHand_Plural, Shown(Hand(BatchA, "b.msp"), Hand(BatchA, "c.msi"))) + Environment.NewLine,
            output);
        Assert.Equal(CliExitCode.Partial, code);
    }

    [Fact]
    public void A_run_that_put_none_back_and_left_one_exits_error()
    {
        var result = new InHandRecoveryResult(
            Array.Empty<string>(), LeftRefused: 1, LeftForALaterScan: [Hand(BatchA, "b.msp")]);

        var (code, output) = Run(
            new ScriptedRecovery(() => result), new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)));

        Assert.Equal(Lines(result), output);
        Assert.Equal(CliExitCode.Error, code);
    }

    [Fact]
    public void The_recovery_is_asked_about_the_folder_the_run_is_given()
    {
        var recovery = new ScriptedRecovery(() => InHandRecoveryResult.None);

        Run(recovery);

        Assert.Equal([Installer], recovery.Asked);
    }

    [Fact]
    public void A_recovery_cancelled_prints_the_cancelled_line_only_and_exits_cancelled()
    {
        var (key, recovery) = Closed(new OperationCanceledException());

        var (code, output) = Run(recovery, cancelKey: key);

        Assert.Equal(Strings.Cli_Cancelled + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Cancelled, code);
    }

    [Fact]
    public void A_cancellation_nobody_asked_for_is_a_failed_put_back_and_not_a_cancelled_one()
    {
        // An aborted read reaches the put-back as a cancellation. It goes on to the run's
        // last-resort handler (Program.Main).
        Assert.Throws<OperationCanceledException>(
            () => Run(new ScriptedRecovery(() => throw new OperationCanceledException())));
    }

    [Fact]
    public void A_recovery_cancelled_part_way_prints_what_it_put_back_then_the_cancelled_line()
    {
        var soFar = new InHandRecoveryResult([Installer + @"\a.msi"]);

        var (key, recovery) = Closed(new InHandRecoveryCancelledException(soFar));

        var (code, output) = Run(recovery, cancelKey: key);

        Assert.Equal(Lines(soFar) + Strings.Cli_Cancelled + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Cancelled, code);
    }

    [Theory]
    [InlineData("/putback")]
    [InlineData("/PutBack")]
    public void An_extra_argument_after_the_put_back_switch_gets_the_put_back_hint(string command) =>
        Assert.Equal(Strings.Cli_PutBackTooManyArguments, Program.TooManyArgumentsHint(command));

    [Theory]
    [InlineData("/m", nameof(Strings.Cli_TooManyArguments))]
    [InlineData("/s", nameof(Strings.Cli_TooManyArgumentsNoPath))]
    [InlineData("/d", nameof(Strings.Cli_TooManyArgumentsNoPath))]
    public void An_extra_argument_after_the_other_commands_keeps_their_hint(string command, string expected) =>
        Assert.Equal(
            typeof(Strings).GetProperty(expected)!.GetValue(null),
            Program.TooManyArgumentsHint(command));

    [Fact]
    public void A_put_back_that_stopped_part_way_says_so()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"]) { StoppedPartWay = true };

        Assert.Equal(
            [string.Format(Strings.Cli_PutBackPutBack, "a.msi"), Strings.Cli_PutBackStoppedPartWay],
            PutBackReport.PutBackRunLines(result));
    }

    [Fact]
    public void A_scans_put_back_that_stopped_part_way_says_so_last_and_only_then()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"]) { StoppedPartWay = true };

        Assert.Equal(
            [PutBackReport.CommandLine(result), Strings.Cli_PutBackStoppedPartWay],
            PutBackReport.CommandLines(result));
        Assert.DoesNotContain(
            Strings.Cli_PutBackStoppedPartWay, PutBackReport.CommandLines(result with { StoppedPartWay = false }));
    }

    [Fact]
    public void The_window_says_a_put_back_could_not_finish_under_any_files_left_and_only_then()
    {
        var stopped = InHandRecoveryResult.None with { StoppedPartWay = true };
        var left = new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchA, "b.msp")]);
        var leftLine = PutBackReport.WindowLines(left);

        Assert.Equal(Strings.Summary_PutBackStoppedPartWay, PutBackReport.WindowLines(stopped));
        Assert.Equal(
            leftLine + Environment.NewLine + Environment.NewLine + Strings.Summary_PutBackStoppedPartWay,
            PutBackReport.WindowLines(left with { StoppedPartWay = true }));
        Assert.DoesNotContain(Strings.Summary_PutBackStoppedPartWay, leftLine);
        Assert.Empty(PutBackReport.WindowLines(InHandRecoveryResult.None));
    }

    [Fact]
    public void A_file_still_in_the_folder_that_the_put_back_did_not_count_is_reported_left_and_the_run_does_not_exit_ok()
    {
        // The put-back found the file in use and counted nothing; the folder still holds it.
        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None), new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)));

        Assert.Equal(string.Format(Strings.Cli_PutBackLeftInHand_Singular, Shown(Hand(BatchA, "b.msp"))) + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Error, code);
    }

    private const string BatchRunningOne = "89abcdef0123456789abcdef01234567";

    private static IEnumerable<string> LeftNotices() =>
        EventLogRecorder.Entries.Where(e => e.Class == CliEventClass.ScanLeftInHandNotice).Select(e => e.Text);

    private static string OneLeft(string path) =>
        string.Format(Strings.Cli_PutBackLeftInHand_Singular, Shown(path)) + Environment.NewLine;

    [Fact]
    public void A_running_batchs_file_that_the_put_back_did_not_name_is_not_reported_left()
    {
        EventLogRecorder.Clear();

        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)).BatchRunning(BatchA));

        Assert.Equal(string.Empty, output);
        Assert.Empty(LeftNotices());
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void Only_the_file_of_a_batch_that_is_not_running_is_reported_left()
    {
        EventLogRecorder.Clear();

        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)).Batch(BatchRunningOne, ("c.msi", 9))
                .BatchRunning(BatchRunningOne));

        Assert.Equal(OneLeft(Hand(BatchA, "b.msp")), output);
        Assert.Equal(
            MachineContract.English(() => string.Format(Strings.Cli_EventLogPutBackLeftInHand, "b.msp")),
            Assert.Single(LeftNotices()));
        Assert.Equal(CliExitCode.Error, code);
    }

    [Fact]
    public void A_file_the_put_back_named_is_reported_left_where_something_holds_its_folder()
    {
        var result = new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchA, "b.msp")]);

        var (code, output) = Run(
            new ScriptedRecovery(() => result),
            new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)).BatchRunning(BatchA));

        Assert.Equal(OneLeft(Hand(BatchA, "b.msp")), output);
        Assert.Equal(CliExitCode.Error, code);
    }

    [Theory]
    [InlineData(@"\" + BatchA + @"\b.msp")]
    [InlineData(@"\" + BatchA)]
    [InlineData("")]
    public void A_held_folders_file_that_the_put_back_did_not_reach_is_reported_left(string unreached)
    {
        // The file itself, its batch's folder or the whole temporary folder.
        var result = InHandRecoveryResult.None with
        {
            StoppedPartWay = true,
            Unreached = [Installer + @"\InstallerClean-temp" + unreached],
        };

        var (code, output) = Run(
            new ScriptedRecovery(() => result),
            new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)).BatchRunning(BatchA));

        Assert.StartsWith(OneLeft(Hand(BatchA, "b.msp")), output, StringComparison.Ordinal);
        Assert.Equal(CliExitCode.Error, code);
    }

    [Fact]
    public void A_running_batchs_file_is_not_reported_left_where_another_batchs_folder_would_not_list()
    {
        var result = InHandRecoveryResult.None with
        {
            StoppedPartWay = true,
            Unreached = [Installer + @"\InstallerClean-temp\" + BatchA],
        };
        var hand = new ScriptedLeftInHand().Batch(BatchRunningOne, ("c.msi", 9)).BatchRunning(BatchRunningOne);
        hand.Unlisted.Add(BatchA);

        var (code, output) = Run(new ScriptedRecovery(() => result), hand);

        Assert.Equal(Strings.Cli_PutBackStoppedPartWay + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Error, code);
    }

    [Fact]
    public void A_listed_file_that_is_gone_when_asked_about_is_not_reported_left()
    {
        EventLogRecorder.Clear();

        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7)).GoneAfterTheListing("b.msp"));

        Assert.Equal(string.Empty, output);
        Assert.Empty(LeftNotices());
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void Each_batchs_folder_is_asked_about_once_and_before_its_files_are_looked_for()
    {
        var hand = new ScriptedLeftInHand().Batch(BatchA, ("b.msp", 7), ("c.msi", 9)).Batch(BatchRunningOne, ("d.msi", 1));

        Run(new ScriptedRecovery(() => InHandRecoveryResult.None), hand);

        Assert.Equal(
            ["held? " + BatchA, "gone? b.msp", "gone? c.msi", "held? " + BatchRunningOne, "gone? d.msi"],
            hand.Steps.Where(step => step.Contains("? ")));
    }

    [Fact]
    public void The_apps_own_empty_file_still_in_the_folder_is_not_reported_and_the_run_exits_ok()
    {
        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand().Batch(BatchA, ("InstallerClean-0123456789abcdef0123456789abcdef.tmp", 0)));

        Assert.Equal(string.Empty, output);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void A_file_the_put_back_counted_left_but_that_is_gone_from_the_folder_is_not_reported_left()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchA, "b.msp")]);

        var (code, output) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(string.Format(Strings.Cli_PutBackPutBack, "a.msi") + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void A_batchs_folder_that_will_not_list_counts_as_stopped_part_way()
    {
        var (code, output) = Run(
            new ScriptedRecovery(() => InHandRecoveryResult.None), new ScriptedLeftInHand { EveryBatchListed = false });

        Assert.Equal(Strings.Cli_PutBackStoppedPartWay + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Error, code);
    }

    [Fact]
    public void A_put_back_that_stopped_part_way_but_left_the_folder_empty_has_not_left_anything()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"]) { StoppedPartWay = true };

        var (code, output) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(string.Format(Strings.Cli_PutBackPutBack, "a.msi") + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void A_temporary_folder_that_does_not_open_is_nothing_left_where_it_is_gone_and_a_stop_where_it_is_there(
        bool unopened, bool stoppedPartWay)
    {
        var result = Program.AsTheFolderStands(
            new InHandRecoveryResult(Array.Empty<string>(), LeftRefused: 1, LeftForALaterScan: [Hand(BatchA, "b.msp")]),
            new ScriptedLeftInHand { HasInHandFolder = false, Unopened = unopened }, Installer);

        Assert.Equal(stoppedPartWay, result.StoppedPartWay);
        Assert.Equal(unopened ? [Hand(BatchA, "b.msp")] : Array.Empty<string>(), result.LeftForALaterScan);
    }

    [Fact]
    public void A_folder_read_that_throws_counts_as_stopped_part_way_and_keeps_what_was_put_back()
    {
        var result = Program.AsTheFolderStands(
            new InHandRecoveryResult([Installer + @"\a.msi"]), new ThrowingFolder(), Installer);

        Assert.True(result.StoppedPartWay);
        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
    }

    private const string BatchB = "fedcba9876543210fedcba9876543210";

    [Fact]
    public void An_uninstall_put_back_with_nothing_left_exits_ok_and_asks_for_no_batch_to_be_kept()
    {
        var (code, tasks) = RunUninstall(new ScriptedRecovery(() => InHandRecoveryResult.None));

        Assert.Equal(CliExitCode.Ok, code);
        Assert.Equal(["keep-for-uninstall"], tasks.Steps);
        Assert.Empty(Assert.Single(tasks.Kept));
        Assert.Equal([Installer], tasks.Folders);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_uninstall_put_back_hands_on_whether_the_uninstaller_holds_the_lock(bool holdsLock)
    {
        var (_, tasks) = RunUninstall(new ScriptedRecovery(() => InHandRecoveryResult.None), holdsLock: holdsLock);

        Assert.Equal([holdsLock], tasks.HeldLock);
    }

    [Fact]
    public void An_uninstall_put_back_that_left_a_file_in_one_batch_exits_3_where_its_task_is_kept()
    {
        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand().Batch(BatchB, ("b.msp", 7)));

        Assert.Equal(CliExitCode.LeftWithATask, code);
        Assert.Equal([BatchB], Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_that_did_not_have_its_turn_exits_3_where_the_task_of_the_batch_left_is_kept()
    {
        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => InHandRecoveryResult.None with { NoTurn = true }),
            new ScriptedLeftInHand().Batch(BatchB, ("b.msp", 7)));

        Assert.Equal(CliExitCode.LeftWithATask, code);
        Assert.Equal([BatchB], Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_that_did_not_have_its_turn_exits_transient_where_the_task_is_not_kept()
    {
        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => InHandRecoveryResult.None with { NoTurn = true }),
            new ScriptedLeftInHand().Batch(BatchB, ("b.msp", 7)), keepAnswer: false);

        Assert.Equal(CliExitCode.Transient, code);
        Assert.Equal([BatchB], Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_that_put_one_back_and_left_another_exits_3_where_the_task_is_kept()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchB, "b.msp")]);

        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => result), new ScriptedLeftInHand().Batch(BatchB, ("b.msp", 7)));

        Assert.Equal(CliExitCode.LeftWithATask, code);
        Assert.Equal([BatchB], Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_that_left_a_file_with_nothing_put_back_exits_error_where_the_task_is_not_kept()
    {
        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand().Batch(BatchB, ("b.msp", 7)), keepAnswer: false);

        Assert.Equal(CliExitCode.Error, code);
        Assert.Equal([BatchB], Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_that_put_one_back_and_left_another_exits_partial_where_the_task_is_not_kept()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchB, "b.msp")]);

        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => result), new ScriptedLeftInHand().Batch(BatchB, ("b.msp", 7)), keepAnswer: false);

        Assert.Equal(CliExitCode.Partial, code);
        Assert.Equal([BatchB], Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_with_a_batch_folder_that_will_not_list_keeps_tasks_by_their_folders_alone_and_exits_what_the_put_back_did()
    {
        // RunPutBack counts the folder that will not list as stopped part way, so its code is error (1).
        var (code, tasks) = RunUninstall(
            new ScriptedRecovery(() => InHandRecoveryResult.None),
            new ScriptedLeftInHand { EveryBatchListed = false }, keepAnswer: true);

        Assert.Equal(CliExitCode.Error, code);
        Assert.Empty(Assert.Single(tasks.Kept));
    }

    [Fact]
    public void An_uninstall_put_back_cancelled_exits_cancelled_and_keeps_no_task()
    {
        var (key, recovery) = Closed(new OperationCanceledException());

        var (code, tasks) = RunUninstall(recovery, cancelKey: key);

        Assert.Equal(CliExitCode.Cancelled, code);
        Assert.Empty(tasks.Steps);
    }

    [Fact]
    public void BatchesWithFilesLeft_ignores_the_apps_probe_files_and_names_each_batch_once()
    {
        var hand = new ScriptedLeftInHand()
            .Batch(BatchA, ("a.msi", 5), ("b.msp", 7))
            .Batch(BatchB, ("InstallerClean-0123456789abcdef0123456789abcdef.tmp", 0))
            .Batch(BatchB.ToUpperInvariant(), ("c.msi", 9));

        var batches = Program.BatchesWithFilesLeft(hand, Installer);

        Assert.Equal([BatchA, BatchB.ToUpperInvariant()], batches);
        Assert.Equal([Installer], hand.Opened);
    }

    [Fact]
    public void BatchesWithFilesLeft_is_empty_where_only_probe_files_are_left()
    {
        var hand = new ScriptedLeftInHand()
            .Batch(BatchA, ("InstallerClean-0123456789abcdef0123456789abcdef.tmp", 0));

        Assert.Empty(Program.BatchesWithFilesLeft(hand, Installer)!);
    }

    [Fact]
    public void BatchesWithFilesLeft_is_unknown_where_a_batch_folder_will_not_list_and_where_the_read_throws()
    {
        Assert.Null(Program.BatchesWithFilesLeft(new ScriptedLeftInHand { EveryBatchListed = false }, Installer));
        Assert.Null(Program.BatchesWithFilesLeft(new ThrowingFolder(), Installer));
    }

    [Fact]
    public void BatchesWithFilesLeft_is_empty_where_there_is_no_folder_and_unknown_where_it_will_not_open()
    {
        Assert.Empty(Program.BatchesWithFilesLeft(new ScriptedLeftInHand { HasInHandFolder = false }, Installer)!);
        Assert.Null(Program.BatchesWithFilesLeft(new ScriptedLeftInHand { Unopened = true }, Installer));
    }

    private sealed class ThrowingFolder : IInHandFolder
    {
        public IInHandBatch? OpenBatch(string installerFolder, out int failureCode) => throw new NotSupportedException();

        public ILeftInHand? OpenLeft(string installerFolder, out bool unopened) => throw new IOException("the folder went away");
    }
}
