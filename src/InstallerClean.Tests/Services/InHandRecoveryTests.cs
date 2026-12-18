using System.Diagnostics;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The rules by which a scan puts back what earlier batches left in the app's temporary folder
/// (<see cref="InHandRecovery"/>), against a hand that answers what each test says. What
/// Windows refuses on real files is the subject of <c>InHandFolderTests</c>.
/// </summary>
public sealed class InHandRecoveryTests : IDisposable
{
    private const string Installer = @"C:\Windows\Installer";
    private const string BatchA = "0123456789abcdef0123456789abcdef";
    private const string BatchB = "fedcba9876543210fedcba9876543210";

    // The put-back's turn: had, unless a test says it is not.
    private readonly ScriptedTurn _turn = new();

    private sealed class ScriptedTurn : IPutBackTurn
    {
        public bool Had { get; set; } = true;

        // Where the turn is not had: another put-back holds it, unless a test says the turn
        // could not be taken at all.
        public bool HeldElsewhere { get; set; } = true;

        public int Taken { get; private set; }

        public int LetGo { get; private set; }

        // Where set, the turn tells its caller it is waiting and then that it has stopped.
        public bool Waits { get; set; }

        public IDisposable? Take(CancellationToken cancellationToken, out bool heldElsewhere, Action<bool>? waiting = null)
        {
            Taken++;
            if (Waits)
            {
                waiting?.Invoke(true);
                waiting?.Invoke(false);
            }

            heldElsewhere = !Had && HeldElsewhere;
            return Had ? new LetGoOnDispose(this) : null;
        }

        private sealed class LetGoOnDispose(ScriptedTurn turn) : IDisposable
        {
            public void Dispose() => turn.LetGo++;
        }
    }

    // Where a file of a batch lies in the app's temporary folder, as the result names it.
    private static string Hand(string batch, string name) => Installer + @"\InstallerClean-temp\" + batch + @"\" + name;

    private readonly ScriptedLeftInHand _hand = new();
    private readonly IDisposable _crashLog = TestCrashLog.OwnFolder();

    public InHandRecoveryTests() => EventLogRecorder.Clear();

    public void Dispose()
    {
        EventLogRecorder.Clear();
        _crashLog.Dispose();
    }

    private InHandRecoveryResult Recover(CancellationToken token = default, IPutBackTasks? tasks = null) =>
        new InHandRecovery(_hand, tasks, turn: _turn, isGone: _ => !_hand.HasInHandFolder).RecoverAsync(Installer, token).GetAwaiter().GetResult();

    /// <summary>Records each call into the hand's own steps, so the order against the hand shows.</summary>
    private sealed class ThrowingTasks : IPutBackTasks
    {
        public PutBackJudgement? BeginJudging(string installerFolder) => null;

        public PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null) => throw new NotSupportedException();

        public void Remove(string installerFolder, string batch) => throw new NotSupportedException();

        public void RemoveStale(string installerFolder) => throw new InvalidOperationException("the task folder would not read");

        public bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false) =>
            throw new NotSupportedException();
    }

    private sealed class RecordingTasks(List<string> steps) : IPutBackTasks
    {
        public List<string> Asked { get; } = [];

        public PutBackJudgement? BeginJudging(string installerFolder) => null;

        public PutBackTaskMade Make(string installerFolder, string batch, PutBackJudgement? begun = null) => throw new NotSupportedException();

        public void Remove(string installerFolder, string batch) => throw new NotSupportedException();

        public void RemoveStale(string installerFolder)
        {
            Asked.Add(installerFolder);
            steps.Add("remove-stale");
        }

        public bool KeepForUninstall(string installerFolder, IReadOnlyCollection<string> batchesWithFilesLeft, bool holdsLock = false) =>
            throw new NotSupportedException();
    }

    [Fact]
    public void A_pc_with_no_temporary_folder_has_nothing_else_read()
    {
        _hand.HasInHandFolder = false;

        var result = Recover();

        Assert.Same(InHandRecoveryResult.None, result);
        Assert.False(result.NoTurn);
        Assert.Empty(_hand.Opened);
        Assert.Equal(0, _turn.Taken);
        Assert.Empty(EventLogRecorder.Entries);
        Assert.Equal(string.Empty, TestCrashLog.Text());
    }

    [Fact]
    public void A_temporary_folder_with_nothing_in_it_is_opened_and_closed()
    {
        _hand.Batch(BatchA);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(["open", "close"], _hand.Steps);
    }

    [Fact]
    public void A_file_left_is_held_then_renamed_back_and_let_go_before_the_folders_close()
    {
        _hand.Batch(BatchA, ("a.msi", 5));

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Equal(0, result.RemovedAsCopies);
        // The hold is let go before the folders are closed, which is what removes them.
        Assert.Equal(["open", "hold a.msi", "put-back a.msi", "let-go a.msi", "close"], _hand.Steps);
    }

    [Fact]
    public void Each_file_is_put_back_and_let_go_before_the_next_is_held()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7));

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi", Installer + @"\b.msp"], result.PutBack);
        Assert.Equal(
            ["open", "hold a.msi", "put-back a.msi", "let-go a.msi", "hold b.msp", "put-back b.msp", "let-go b.msp", "close"],
            _hand.Steps);
    }

    [Fact]
    public void A_file_in_use_in_the_folder_of_a_running_batch_is_left_with_no_count_or_name_and_one_crash_log_line()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", HoldOutcome.InUse).BatchRunning(BatchA);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.LeftRefused + result.LeftNameTaken + result.LeftInUse);
        Assert.Empty(result.LeftForALaterScan);
        Assert.Equal(["open", "hold a.msi", "held? " + BatchA, "close"], _hand.Steps);
        Assert.Empty(EventLogRecorder.Entries);
        var entry = Assert.Single(TestCrashLog.Entries());
        Assert.Contains(InHandFolders.FolderName + @"\" + BatchA, entry, StringComparison.Ordinal);
        Assert.Contains("'a.msi'", entry, StringComparison.Ordinal);
        Assert.Contains("held open", entry, StringComparison.Ordinal);
    }

    [Fact]
    public void Each_real_file_in_use_in_the_folder_of_a_running_batch_has_a_crash_log_line_and_the_probe_none()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msp", 5), (probe, 0))
            .HoldAnswers("a.msi", HoldOutcome.InUse).HoldAnswers("b.msp", HoldOutcome.InUse)
            .HoldAnswers(probe, HoldOutcome.InUse).BatchRunning(BatchA);

        var result = Recover();

        Assert.Equal(0, result.LeftRefused + result.LeftNameTaken + result.LeftInUse);
        Assert.Empty(result.LeftForALaterScan);
        var entries = TestCrashLog.Entries();
        Assert.Equal(2, entries.Count);
        Assert.Contains(entries, entry => entry.Contains("'a.msi'", StringComparison.Ordinal));
        Assert.Contains(entries, entry => entry.Contains("'b.msp'", StringComparison.Ordinal));
        Assert.DoesNotContain(entries, entry => entry.Contains(probe, StringComparison.Ordinal));
    }

    [Fact]
    public void The_apps_own_empty_file_in_use_in_the_folder_of_a_running_batch_is_left_unnamed_everywhere()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (probe, 0)).HoldAnswers(probe, HoldOutcome.InUse).BatchRunning(BatchA);

        var result = Recover();

        Assert.Equal(0, result.LeftRefused + result.LeftNameTaken + result.LeftInUse);
        Assert.Empty(result.LeftForALaterScan);
        Assert.Equal(["open", "hold " + probe, "held? " + BatchA, "close"], _hand.Steps);
        Assert.Equal(string.Empty, TestCrashLog.Text());
    }

    [Fact]
    public void A_file_still_in_use_where_no_batch_holds_its_folder_is_counted_named_and_written_down()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", HoldOutcome.InUse);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(1, result.LeftInUse);
        Assert.Equal(0, result.LeftRefused + result.LeftNameTaken);
        Assert.Equal([Hand(BatchA, "a.msi")], result.LeftForALaterScan);
        Assert.Equal(["open", "hold a.msi", "held? " + BatchA, "hold a.msi", "close"], _hand.Steps);
        var entry = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(CliEventClass.ScanLeftInHandNotice, entry.Class);
        Assert.Contains("a.msi", entry.Text, StringComparison.Ordinal);
        Assert.Contains("something other than a running batch has it open", TestCrashLog.Text(), StringComparison.Ordinal);
    }

    [Fact]
    public void A_put_back_whose_wait_for_its_turn_ran_out_puts_nothing_back_and_names_nothing()
    {
        _turn.Had = false;
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msi", 5)).HoldAnswers("a.msi", HoldOutcome.InUse);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Empty(result.LeftForALaterScan);
        Assert.True(result.NoTurn);
        Assert.Empty(_hand.Steps);
        Assert.Empty(EventLogRecorder.Entries);
    }

    [Fact]
    public void A_put_back_whose_wait_for_its_turn_ran_out_is_one_its_host_is_told_of()
    {
        _turn.Had = false;
        _hand.Batch(BatchA, ("a.msi", 5));

        Assert.True(Recover().SaysAnything);
    }

    [Fact]
    public async Task A_put_back_passes_what_it_is_told_of_the_wait_for_its_turn_to_the_caller()
    {
        _turn.Waits = true;
        _hand.Batch(BatchA, ("a.msi", 5));
        var told = new List<bool>();

        var result = await new InHandRecovery(_hand, null, turn: _turn, isGone: _ => !_hand.HasInHandFolder)
            .RecoverAsync(Installer, CancellationToken.None, told.Add);

        Assert.Equal([true, false], told);
        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
    }

    [Fact]
    public void A_put_back_whose_wait_for_its_turn_ran_out_says_so_and_is_not_the_empty_result()
    {
        _turn.Had = false;
        _hand.Batch(BatchA, ("a.msi", 5));

        var result = Recover();

        Assert.True(result.NoTurn);
        Assert.NotSame(InHandRecoveryResult.None, result);
        Assert.Empty(result.PutBack);
        Assert.Empty(result.LeftForALaterScan);
        Assert.Empty(_hand.Opened);
        Assert.Empty(EventLogRecorder.Entries);
        var entry = Assert.Single(TestCrashLog.Entries());
        Assert.Contains("did not run: another put-back still held its turn", entry, StringComparison.Ordinal);
        Assert.DoesNotContain("Exception", entry, StringComparison.Ordinal);
    }

    [Fact]
    public void A_put_back_whose_turn_could_not_be_opened_goes_on_without_it_and_puts_the_file_back()
    {
        _turn.Had = false;
        _turn.HeldElsewhere = false;
        _hand.Batch(BatchA, ("a.msi", 5));

        var result = Recover();

        Assert.False(result.NoTurn);
        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Empty(result.LeftForALaterScan);
        Assert.True(result.SaysAnything);
        Assert.Equal(["open", "hold a.msi", "put-back a.msi", "let-go a.msi", "close"], _hand.Steps);
        Assert.Equal((1, 0), (_turn.Taken, _turn.LetGo));
        var notice = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(CliEventClass.ScanPutBackNotice, notice.Class);
        var entry = Assert.Single(TestCrashLog.Entries());
        Assert.Contains("goes on without its turn", entry, StringComparison.Ordinal);
        Assert.DoesNotContain("Exception", entry, StringComparison.Ordinal);
    }

    [Fact]
    public void A_running_batchs_file_in_use_costs_no_pause()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", HoldOutcome.InUse).BatchRunning(BatchA);
        var timer = Stopwatch.StartNew();

        Recover();

        Assert.True(timer.Elapsed < BatchRun.PauseBeforeTheSecondTry - TimeSpan.FromMilliseconds(300),
            $"The put-back took {timer.Elapsed.TotalMilliseconds} ms.");
    }

    [Fact]
    public void Every_put_back_takes_its_turn_once_and_lets_it_go()
    {
        _hand.Batch(BatchA, ("a.msi", 5));

        Recover();

        Assert.Equal((1, 1), (_turn.Taken, _turn.LetGo));
    }

    [Fact]
    public void A_file_in_use_is_held_again_only_once_the_pause_a_batchs_second_try_waits_has_passed()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", HoldOutcome.InUse);
        var timer = Stopwatch.StartNew();

        Recover();

        Assert.True(timer.Elapsed >= BatchRun.PauseBeforeTheSecondTry - TimeSpan.FromMilliseconds(50),
            $"The second hold came {timer.Elapsed.TotalMilliseconds} ms after the first.");
    }

    [Fact]
    public void A_file_free_at_its_second_hold_is_put_back()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswersInTurn("a.msi", HoldOutcome.InUse, HoldOutcome.Held);

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Equal(0, result.LeftInUse);
        Assert.Empty(result.LeftForALaterScan);
    }

    [Fact]
    public void A_file_gone_by_its_second_hold_is_not_counted()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswersInTurn("a.msi", HoldOutcome.InUse, HoldOutcome.Gone);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.LeftInUse + result.LeftRefused + result.LeftNameTaken);
        Assert.False(result.SaysAnything);
    }

    [Fact]
    public void The_files_in_use_are_held_again_after_every_other_file_and_each_batchs_folder_is_asked_about_once()
    {
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msi", 5)).Batch(BatchB, ("c.msi", 5))
            .HoldAnswers("a.msi", HoldOutcome.InUse).HoldAnswers("b.msi", HoldOutcome.InUse);

        var result = Recover();

        Assert.Equal([Installer + @"\c.msi"], result.PutBack);
        Assert.Equal([Hand(BatchA, "a.msi"), Hand(BatchA, "b.msi")], result.LeftForALaterScan);
        Assert.Equal(
            ["open", "hold a.msi", "hold b.msi", "hold c.msi", "put-back c.msi", "let-go c.msi",
                "held? " + BatchA, "hold a.msi", "hold b.msi", "close"],
            _hand.Steps);
    }

    [Fact]
    public void The_apps_own_empty_file_in_use_is_counted_but_not_named()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (probe, 0)).HoldAnswers(probe, HoldOutcome.InUse);

        var result = Recover();

        Assert.Equal(1, result.LeftInUse);
        Assert.Empty(result.LeftForALaterScan);
    }

    [Fact]
    public void A_file_that_has_gone_since_the_listing_is_not_counted()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", HoldOutcome.Gone);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.LeftRefused);
    }

    [Theory]
    [InlineData(HoldOutcome.Refused)]
    [InlineData(HoldOutcome.NotAPlainFile)]
    public void A_file_that_will_not_open_is_left_and_counted_and_the_others_still_go_back(HoldOutcome outcome)
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7)).HoldAnswers("a.msi", outcome);

        var result = Recover();

        Assert.Equal(1, result.LeftRefused);
        Assert.Equal([Installer + @"\b.msp"], result.PutBack);
        Assert.DoesNotContain("put-back a.msi", _hand.Steps);
    }

    [Fact]
    public void A_rename_Windows_refuses_for_another_reason_leaves_the_file_counted_apart_with_no_comparison()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).PutBackRefused("a.msi", Kernel32.ERROR_ACCESS_DENIED);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.LeftNameTaken);
        Assert.Equal(1, result.LeftRefused);
        Assert.DoesNotContain("compare a.msi", _hand.Steps);
        Assert.Contains("a.msi", TestCrashLog.Text(), StringComparison.Ordinal);
    }

    // A name already taken in the Installer folder: the two files are compared.

    [Fact]
    public void A_name_taken_by_the_same_file_has_the_copy_deleted_and_counts_as_put_back()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed);

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Equal(1, result.RemovedAsCopies);
        Assert.Equal(0, result.LeftNameTaken);
        Assert.Empty(result.LeftForALaterScan);
        Assert.Equal(
            ["open", "hold a.msi", "put-back a.msi", "compare a.msi", "delete a.msi", "let-go a.msi", "close"],
            _hand.Steps);
        var entry = Assert.Single(TestCrashLog.Entries());
        Assert.Contains("a.msi", entry, StringComparison.Ordinal);
        Assert.Contains("same file", entry, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(CopyInPlace.Different)]
    [InlineData(CopyInPlace.Unread)]
    public void A_name_taken_by_a_different_file_or_one_that_will_not_compare_leaves_the_copy(CopyInPlace found)
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", found);

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.RemovedAsCopies);
        Assert.Equal(1, result.LeftNameTaken);
        Assert.Equal(0, result.LeftRefused);
        Assert.Equal([Hand(BatchA, "a.msi")], result.LeftForALaterScan);
        Assert.DoesNotContain("delete a.msi", _hand.Steps);
        var log = TestCrashLog.Text();
        Assert.Contains("a.msi", log, StringComparison.Ordinal);
        Assert.Contains(BatchA, log, StringComparison.Ordinal);
    }

    [Fact]
    public void The_same_file_whose_copy_will_not_delete_is_left_for_a_later_scan()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed).DeleteRefused("a.msi");

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.RemovedAsCopies);
        Assert.Equal(1, result.LeftNameTaken);
        Assert.Equal([Hand(BatchA, "a.msi")], result.LeftForALaterScan);
        Assert.Contains("refused to delete", TestCrashLog.Text(), StringComparison.Ordinal);
    }

    [Fact]
    public void Two_batches_each_with_a_copy_of_the_file_in_place_have_both_copies_deleted_and_the_file_counted_once()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed);

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Equal(1, result.RemovedAsCopies);
        Assert.Equal(2, _hand.Steps.Count(s => s == "delete a.msi"));
        var entry = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(CliEventClass.ScanPutBackNotice, entry.Class);
    }

    [Fact]
    public void A_name_taken_by_the_same_file_is_written_to_the_Application_log_as_put_back()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed);

        Recover();

        var entry = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(CliEventClass.ScanPutBackNotice, entry.Class);
        Assert.Contains("a.msi", entry.Text, StringComparison.Ordinal);
    }

    // The names of the files left, for the lines the person reads (PutBackReport).

    [Fact]
    public void A_rename_refused_for_another_reason_is_named_for_a_later_scan()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).PutBackRefused("a.msi", Kernel32.ERROR_ACCESS_DENIED);

        var result = Recover();

        Assert.Equal([Hand(BatchA, "a.msi")], result.LeftForALaterScan);
        Assert.True(result.SaysAnything);
    }

    [Theory]
    [InlineData(HoldOutcome.Refused)]
    [InlineData(HoldOutcome.NotAPlainFile)]
    public void A_file_that_will_not_open_is_named_for_a_later_scan(HoldOutcome outcome)
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", outcome);

        var result = Recover();

        Assert.Equal([Hand(BatchA, "a.msi")], result.LeftForALaterScan);
    }

    [Fact]
    public void The_apps_own_probe_that_will_not_open_is_counted_and_not_named()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (probe, 0)).HoldAnswers(probe, HoldOutcome.Refused);

        var result = Recover();

        Assert.Equal(1, result.LeftRefused);
        Assert.Empty(result.LeftForALaterScan);
        Assert.False(result.SaysAnything);
    }

    [Fact]
    public void A_running_batchs_file_in_use_is_neither_counted_nor_named()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).HoldAnswers("a.msi", HoldOutcome.InUse).BatchRunning(BatchA);

        var result = Recover();

        Assert.Empty(result.LeftForALaterScan);
        Assert.False(result.SaysAnything);
    }

    [Fact]
    public void Files_put_back_are_not_named_as_left()
    {
        _hand.Batch(BatchA, ("a.msi", 5));

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Empty(result.LeftForALaterScan);
        Assert.True(result.SaysAnything);
    }

    [Fact]
    public void The_apps_own_empty_probe_is_removed_and_never_put_in_the_Installer_folder()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (probe, 0));

        var result = Recover();

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.LeftRefused);
        Assert.Equal(["open", "hold " + probe, "delete " + probe, "let-go " + probe, "close"], _hand.Steps);
    }

    [Fact]
    public void The_apps_own_empty_probe_whose_delete_is_refused_is_counted_and_written_to_the_crash_log()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (probe, 0)).DeleteRefused(probe);

        var result = Recover();

        Assert.Equal(1, result.LeftRefused);
        Assert.Empty(result.LeftForALaterScan);
        Assert.DoesNotContain("put-back " + probe, _hand.Steps);
        Assert.Contains(probe, Assert.Single(TestCrashLog.Entries()), StringComparison.Ordinal);
    }

    [Fact]
    public void A_file_with_the_probes_name_that_is_not_empty_is_a_file_like_any_other()
    {
        var name = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (name, 1));

        var result = Recover();

        Assert.Equal([Installer + @"\" + name], result.PutBack);
        Assert.DoesNotContain("delete " + name, _hand.Steps);
    }

    [Theory]
    [InlineData("InstallerClean-0123456789abcdef0123456789ABCDEF.tmp", true)]
    [InlineData("installerclean-0123456789abcdef0123456789abcdef.TMP", true)]
    [InlineData("InstallerClean-0123456789abcdef0123456789abcde.tmp", false)]
    [InlineData("InstallerClean-0123456789abcdef0123456789abcdeg.tmp", false)]
    [InlineData("InstallerClean-0123456789abcdef0123456789abcdef.msi", false)]
    [InlineData("InstallerClean-copying-0123456789abcdef0123456789abcdef.tmp", false)]
    [InlineData("1a2b3c.msi", false)]
    public void A_probes_name_is_told_from_every_other(string name, bool isProbe) =>
        Assert.Equal(isProbe, InHandFolders.IsProbeName(name));

    [Fact]
    public void A_put_back_is_written_to_the_Application_log_once_naming_each_file()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7));

        Recover();

        var entry = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(CliEventClass.ScanPutBackNotice, entry.Class);
        Assert.Equal(3008, CliContract.EventIdFor(entry.Class));
        Assert.Equal(System.Diagnostics.EventLogEntryType.Information, CliContract.EntryTypeFor(entry.Class));
        Assert.Contains("a.msi, b.msp", entry.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void Files_left_for_a_later_scan_are_written_to_the_Application_log_as_a_warning_naming_each()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7))
            .NameTakenBy("a.msi", CopyInPlace.Different).PutBackRefused("b.msp", Kernel32.ERROR_ACCESS_DENIED);

        Recover();

        var entry = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(CliEventClass.ScanLeftInHandNotice, entry.Class);
        Assert.Equal(3009, CliContract.EventIdFor(entry.Class));
        Assert.Equal(System.Diagnostics.EventLogEntryType.Warning, CliContract.EntryTypeFor(entry.Class));
        Assert.Contains("a.msi, b.msp", entry.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void A_scan_that_put_every_file_back_writes_no_entry_for_files_left()
    {
        _hand.Batch(BatchA, ("a.msi", 5));

        Recover();

        Assert.Equal(CliEventClass.ScanPutBackNotice, Assert.Single(EventLogRecorder.Entries).Class);
    }

    [Fact]
    public void The_apps_own_probe_refused_writes_no_entry()
    {
        var probe = InHandFolders.NewProbeName();
        _hand.Batch(BatchA, (probe, 0)).HoldAnswers(probe, HoldOutcome.Refused);

        Recover();

        Assert.Empty(EventLogRecorder.Entries);
    }

    [Fact]
    public void A_cancel_before_the_first_hold_throws_and_touches_nothing()
    {
        _hand.Batch(BatchA, ("a.msi", 5));
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();

        Assert.ThrowsAny<OperationCanceledException>(() => Recover(cancel.Token));

        Assert.DoesNotContain(_hand.Steps, s => s.StartsWith("hold", StringComparison.Ordinal));
    }

    [Fact]
    public void A_cancel_during_a_comparison_throws_and_deletes_no_copy()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed);
        using var cancel = new CancellationTokenSource();
        _hand.OnCompare = cancel.Cancel;

        Assert.ThrowsAny<OperationCanceledException>(() => Recover(cancel.Token));

        Assert.DoesNotContain("delete a.msi", _hand.Steps);
        Assert.Contains("let-go a.msi", _hand.Steps);
    }

    [Fact]
    public void A_hand_that_throws_part_way_reports_what_was_put_back_and_does_not_throw()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7))
            .HoldThrows("b.msp", new IOException("the folder went away"));

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.True(result.StoppedPartWay);
        Assert.Contains("the folder went away", TestCrashLog.Text(), StringComparison.Ordinal);
        Assert.Equal(CliEventClass.ScanPutBackNotice, Assert.Single(EventLogRecorder.Entries).Class);
        Assert.Equal("close", _hand.Steps[^1]);
    }

    [Fact]
    public void A_cancellation_nobody_asked_for_stops_it_part_way_and_keeps_what_was_put_back()
    {
        // An aborted read reaches the put-back as a cancellation.
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7))
            .HoldThrows("b.msp", new OperationCanceledException());

        var result = Recover();

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.True(result.StoppedPartWay);
    }

    [Fact]
    public void A_batchs_folder_that_would_not_list_stops_it_part_way_and_the_others_are_still_put_back()
    {
        _hand.Batch(BatchA, ("a.msi", 5));
        _hand.EveryBatchListed = false;

        var result = Recover();

        Assert.True(result.StoppedPartWay);
        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
    }

    [Fact]
    public void A_temporary_folder_that_is_there_and_will_not_open_stops_it_part_way_and_that_is_something_to_say()
    {
        _hand.Unopened = true;

        var result = Recover();

        Assert.True(result.StoppedPartWay);
        Assert.True(result.SaysAnything);
    }

    [Fact]
    public void A_cancel_before_the_listed_files_are_dealt_with_does_not_report_a_batch_folder_that_would_not_list()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed);
        _hand.EveryBatchListed = false;
        using var cancel = new CancellationTokenSource();
        _hand.OnCompare = cancel.Cancel;

        var thrown = Assert.Throws<InHandRecoveryCancelledException>(() => Recover(cancel.Token));

        Assert.False(thrown.SoFar.SaysAnything);
    }

    // A batch that has just ended removes the temporary folder, so the folder can be there
    // when the put-back asks whether it is gone and be on its way out when it opens it.
    [Fact]
    public async Task A_temporary_folder_being_removed_as_it_is_opened_does_not_stop_it_part_way()
    {
        _hand.HasInHandFolder = false;

        var result = await new InHandRecovery(_hand, turn: _turn, isGone: _ => false)
            .RecoverAsync(Installer, default);

        Assert.Same(InHandRecoveryResult.None, result);
    }

    [Fact]
    public void The_put_back_tasks_are_asked_once_about_the_installer_folder_after_a_file_is_put_back()
    {
        _hand.Batch(BatchA, ("a.msi", 5));
        var tasks = new RecordingTasks(_hand.Steps);

        var result = Recover(tasks: tasks);

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
        Assert.Equal([Installer], tasks.Asked);
    }

    [Fact]
    public void The_put_back_tasks_are_asked_after_the_hands_folders_are_closed()
    {
        _hand.Batch(BatchA, ("a.msi", 5));
        var tasks = new RecordingTasks(_hand.Steps);

        Recover(tasks: tasks);

        Assert.Equal(["open", "hold a.msi", "put-back a.msi", "let-go a.msi", "close", "remove-stale"], _hand.Steps);
    }

    [Fact]
    public void The_put_back_tasks_are_asked_where_there_is_no_temporary_folder()
    {
        _hand.HasInHandFolder = false;
        var tasks = new RecordingTasks(_hand.Steps);

        var result = Recover(tasks: tasks);

        Assert.Same(InHandRecoveryResult.None, result);
        Assert.Equal([Installer], tasks.Asked);
    }

    [Fact]
    public void The_put_back_tasks_are_not_asked_when_the_recovery_is_cancelled()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).NameTakenBy("a.msi", CopyInPlace.Removed);
        using var cancel = new CancellationTokenSource();
        _hand.OnCompare = cancel.Cancel;
        var tasks = new RecordingTasks(_hand.Steps);

        Assert.ThrowsAny<OperationCanceledException>(() => Recover(cancel.Token, tasks));

        Assert.Empty(tasks.Asked);
    }

    [Fact]
    public void The_put_back_tasks_are_not_asked_when_the_token_is_cancelled_before_the_run()
    {
        _hand.Batch(BatchA, ("a.msi", 5));
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();
        var tasks = new RecordingTasks(_hand.Steps);

        Assert.ThrowsAny<OperationCanceledException>(() => Recover(cancel.Token, tasks));

        Assert.Empty(tasks.Asked);
    }

    [Fact]
    public void A_cancel_part_way_carries_what_was_put_back_before_it()
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7)).NameTakenBy("b.msp", CopyInPlace.Removed);
        using var cancel = new CancellationTokenSource();
        _hand.OnCompare = cancel.Cancel;

        var thrown = Assert.Throws<InHandRecoveryCancelledException>(() => Recover(cancel.Token));

        Assert.Equal([Installer + @"\a.msi"], thrown.SoFar.PutBack);
    }

    private const string InHand = Installer + @"\InstallerClean-temp";

    private static string Lying(string batch, string name) => InHand + @"\" + batch + @"\" + name;

    [Fact]
    public void A_recovery_that_reaches_every_file_names_nothing_it_did_not_reach()
    {
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msi", 6)).PutBackRefused("b.msi", Kernel32.ERROR_ACCESS_DENIED);

        Assert.Null(Recover().Unreached);
    }

    [Fact]
    public void A_cancel_names_the_file_in_hand_and_those_not_yet_dealt_with_as_not_reached()
    {
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msp", 7), ("c.msi", 9)).NameTakenBy("b.msp", CopyInPlace.Removed);
        using var cancel = new CancellationTokenSource();
        _hand.OnCompare = cancel.Cancel;

        var thrown = Assert.Throws<InHandRecoveryCancelledException>(() => Recover(cancel.Token));

        Assert.Equal([Lying(BatchA, "b.msp"), Lying(BatchA, "c.msi")], thrown.SoFar.Unreached);
    }

    [Fact]
    public void A_cancel_names_a_file_found_in_use_and_not_yet_tried_again_as_not_reached()
    {
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msp", 7))
            .HoldAnswers("a.msi", HoldOutcome.InUse).NameTakenBy("b.msp", CopyInPlace.Removed);
        using var cancel = new CancellationTokenSource();
        _hand.OnCompare = cancel.Cancel;

        var thrown = Assert.Throws<InHandRecoveryCancelledException>(() => Recover(cancel.Token));

        Assert.Equal([Lying(BatchA, "a.msi"), Lying(BatchA, "b.msp")], thrown.SoFar.Unreached);
    }

    [Fact]
    public void A_batch_folder_that_will_not_list_is_named_as_not_reached()
    {
        _hand.Batch(BatchA, ("a.msi", 5));
        _hand.Unlisted.Add(BatchB);

        var result = Recover();

        Assert.True(result.StoppedPartWay);
        Assert.Equal([InHand + @"\" + BatchB], result.Unreached);
    }

    [Fact]
    public void A_temporary_folder_that_will_not_open_is_named_as_not_reached()
    {
        _hand.Unopened = true;

        Assert.Equal([InHand], Recover().Unreached);
    }

    [Fact]
    public void A_recovery_stopped_by_an_exception_names_the_files_it_had_not_dealt_with()
    {
        _hand.Batch(BatchA, ("a.msi", 5), ("b.msp", 7), ("c.msi", 9))
            .HoldThrows("b.msp", new InvalidOperationException("no"));

        var result = Recover();

        Assert.True(result.StoppedPartWay);
        Assert.Equal([Lying(BatchA, "b.msp"), Lying(BatchA, "c.msi")], result.Unreached);
    }

    [Fact]
    public async Task A_recovery_stopped_by_an_exception_before_the_listing_reached_nothing()
    {
        var result = await new InHandRecovery(_hand, turn: _turn, isGone: _ => throw new IOException("no"))
            .RecoverAsync(Installer, default);

        Assert.True(result.StoppedPartWay);
        Assert.Equal([InHand], result.Unreached);
    }

    [Fact]
    public void A_recovery_that_reaches_every_file_has_not_stopped_part_way()
    {
        _hand.Batch(BatchA, ("a.msi", 5));

        Assert.False(Recover().StoppedPartWay);
    }

    [Fact]
    public void Put_back_tasks_that_throw_cost_nothing_of_what_was_put_back()
    {
        _hand.Batch(BatchA, ("a.msi", 5));

        var result = Recover(tasks: new ThrowingTasks());

        Assert.Equal([Installer + @"\a.msi"], result.PutBack);
    }

    [Theory]
    [InlineData(InHandRecoveryRun.Scan, "Scan: ")]
    [InlineData(InHandRecoveryRun.PutBack, "Put-back: ")]
    public async Task Each_Application_log_entry_names_the_run_the_put_back_is_part_of(InHandRecoveryRun run, string opening)
    {
        _hand.Batch(BatchA, ("a.msi", 5)).Batch(BatchB, ("b.msp", 7)).PutBackRefused("b.msp", 5);

        await new InHandRecovery(_hand, run: run, turn: _turn, isGone: _ => !_hand.HasInHandFolder).RecoverAsync(Installer, default);

        Assert.Equal(
            [CliEventClass.ScanPutBackNotice, CliEventClass.ScanLeftInHandNotice],
            EventLogRecorder.Entries.Select(e => e.Class));
        Assert.All(EventLogRecorder.Entries, e => Assert.StartsWith(opening, e.Text, StringComparison.Ordinal));
    }
}
