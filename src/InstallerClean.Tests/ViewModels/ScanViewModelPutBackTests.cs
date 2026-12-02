using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Resources;
using InstallerClean.Services;
using InstallerClean.ViewModels;
using NSubstitute;

namespace InstallerClean.Tests.ViewModels;

/// <summary>
/// The window where a scan put back files an earlier Move or Delete had left in the app's
/// own folder: the line under the left-alone count, the message of a scan that failed
/// after it, and a cancelled scan's files named as it ends. The scan reports
/// what it put back through its progress, before anything else, and each scan here is a
/// Re-scan started on a stand-in for the window's dispatcher.
/// </summary>
public class ScanViewModelPutBackTests
{
    private const string A = @"C:\Windows\Installer\a.msi";
    private const string B = @"C:\Windows\Installer\b.msp";
    private const string BatchOne = "0123456789abcdef0123456789abcdef";
    private const string BatchTwo = "fedcba9876543210fedcba9876543210";

    // Where a file of a batch lies in the app's own folder, as the put-back's result names it.
    private static string Hand(string batch, string name) =>
        @"C:\Windows\Installer\InstallerClean-temp\" + batch + @"\" + name;

    // The paths as the line for the files left shows them: each spelt as a person reads it.
    private static string Shown(params string[] paths) => string.Join(", ", paths.Select(InstallerCacheHelpers.AsShown));

    private readonly IFileSystemScanService _scanService = Substitute.For<IFileSystemScanService>();
    private readonly IPendingRebootService _rebootService = Substitute.For<IPendingRebootService>();
    private readonly IDialogService _dialogs = Substitute.For<IDialogService>();
    private readonly DispatcherStandIn _dispatcher = new();

    public ScanViewModelPutBackTests() => _rebootService.Check().Returns(PendingRebootResult.Clean);

    private ScanViewModel NewViewModel() => new(_scanService, _rebootService, _dialogs);

    private static ScanResult Result() => new(
        [new OrphanedFile(A, 4096, false, false, false, "unclaimed")], [], 0);

    /// <summary>
    /// The next scan's put-back runs and reports <paramref name="putBack"/> as put back, and
    /// nothing else, and the scan then ends as <paramref name="ending"/> says.
    /// </summary>
    private void ScanPutsBack(string[] putBack, Func<ScanResult> ending) =>
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(
                    ScanProgressUpdate.ForPutBack(new InHandRecoveryResult(putBack)));
                return Task.FromResult(ending());
            });

    /// <summary>The next scan is cancelled before its put-back has reported anything.</summary>
    private void ScanCancelledBeforeItsPutBackReports() =>
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ScanResult>(new OperationCanceledException()));

    /// <summary>The next scan reports <paramref name="recovery"/> and then returns a result.</summary>
    private void ScanReports(InHandRecoveryResult recovery) =>
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(recovery));
                return Task.FromResult(Result());
            });

    private async Task RescanAsync(ScanViewModel vm)
    {
        var scan = Task.CompletedTask;
        await _dispatcher.RunAsync(() => scan = vm.ScanCommand.ExecuteAsync(null));
        await scan;
        Assert.Empty(_dispatcher.Thrown);
    }

    [Fact]
    public async Task A_scan_that_put_nothing_back_shows_no_line()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_scan_that_put_files_back_names_them_in_the_line_with_its_result()
    {
        ScanPutsBack([A, B], Result);
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.True(vm.HasPutBack);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi, b.msp"), vm.PutBackText);
        Assert.True(vm.HasOrphans);
    }

    [Fact]
    public async Task A_scan_that_did_not_have_its_turn_says_so_with_its_result()
    {
        ScanReports(InHandRecoveryResult.None with { NoTurn = true });
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.True(vm.HasPutBack);
        Assert.Equal(Strings.Summary_PutBackNoTurn, vm.PutBackText);
    }

    [Fact]
    public async Task The_line_goes_with_the_next_result_that_put_nothing_back()
    {
        ScanPutsBack([A], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.True(vm.HasPutBack);

        ScanPutsBack([], Result);
        await RescanAsync(vm);

        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task The_put_back_report_is_not_shown_as_progress()
    {
        ScanPutsBack([A], Result);
        var vm = NewViewModel();
        var tickers = new List<string>();
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(ScanViewModel.ScanTicker)) tickers.Add(vm.ScanTicker);
        };

        await RescanAsync(vm);

        // The report carries no message, and a ticker line set from it would blank the line.
        Assert.DoesNotContain(tickers, t => t.Length > 0);
    }

    [Fact]
    public async Task A_scan_that_fails_after_putting_files_back_says_so_in_its_message_once()
    {
        ScanPutsBack([A], () => throw new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
        var vm = NewViewModel();

        await RescanAsync(vm);

        var line = string.Format(Strings.Summary_PutBack, "a.msi");
        Assert.EndsWith(line, vm.LastScanError, StringComparison.Ordinal);
        Assert.StartsWith("The scan stopped.", vm.LastScanError, StringComparison.Ordinal);
        Assert.False(vm.HasPutBack);

        // The next scan puts nothing back, and has nothing left over to say.
        ScanPutsBack([], Result);
        await RescanAsync(vm);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_scan_that_fails_having_put_nothing_back_has_its_message_as_it_is()
    {
        ScanPutsBack([], () => throw new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.DoesNotContain("a.msi", vm.LastScanError, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_cancelled_scans_files_are_named_as_it_ends_and_not_again_with_the_next_result()
    {
        ScanPutsBack([A], () => throw new OperationCanceledException());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi"), vm.CancelledScanLines);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi"), vm.PutBackText);

        // This scan found nothing left to put back: the first one's file was named already.
        ScanPutsBack([], Result);
        await RescanAsync(vm);

        Assert.Empty(vm.CancelledScanLines);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_cancelled_scan_with_nothing_put_back_or_left_leaves_the_line_of_the_result_on_screen()
    {
        ScanPutsBack([A], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        var line = vm.PutBackText;
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi"), line);

        ScanPutsBack([], () => throw new OperationCanceledException());
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Empty(vm.CancelledScanLines);
        Assert.Equal(line, vm.PutBackText);
    }

    [Fact]
    public async Task A_cancelled_start_up_scan_names_the_files_it_put_back_with_no_result_on_screen()
    {
        ScanPutsBack([A], () => throw new OperationCanceledException());
        var vm = NewViewModel();
        var scan = Task.CompletedTask;

        await _dispatcher.RunAsync(() => scan = vm.ScanWithProgressAsync(null));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scan);

        Assert.False(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi"), vm.CancelledScanLines);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi"), vm.PutBackText);
    }

    [Fact]
    public async Task A_cancelled_scan_after_a_Move_or_Delete_names_the_files_it_put_back_once_the_result_has_gone()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.True(vm.HasScanned);

        ScanPutsBack([B], () => throw new OperationCanceledException());
        var refresh = Task.CompletedTask;
        await _dispatcher.RunAsync(() => refresh = vm.RefreshAsync());
        await refresh;

        Assert.False(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "b.msp"), vm.CancelledScanLines);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "b.msp"), vm.PutBackText);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_over_a_result_adds_the_files_it_put_back_under_the_results_own_lines_and_its_cancel_says_only_that_line()
    {
        ScanReports(new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")]));
        var vm = NewViewModel();
        await RescanAsync(vm);
        var resultsLines = vm.PutBackText;
        Assert.Equal(string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))), resultsLines);

        ScanPutsBack([B], () => throw new OperationCanceledException());
        await RescanAsync(vm);

        Assert.True(vm.HasScanned);
        Assert.Equal(
            string.Join(Environment.NewLine, resultsLines, string.Format(Strings.Summary_PutBack, "b.msp")),
            vm.PutBackText);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "b.msp"), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancelled_start_up_scan_whose_wait_for_its_turn_ran_out_says_so()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(
                    ScanProgressUpdate.ForPutBack(InHandRecoveryResult.None with { NoTurn = true }));
                return Task.FromException<ScanResult>(new OperationCanceledException());
            });
        var vm = NewViewModel();
        var scan = Task.CompletedTask;

        await _dispatcher.RunAsync(() => scan = vm.ScanWithProgressAsync(null));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scan);

        Assert.Equal(Strings.Summary_PutBackNoTurn, vm.CancelledScanLines);
        Assert.Equal(Strings.Summary_PutBackNoTurn, vm.PutBackText);
    }

    [Fact]
    public async Task A_cancelled_start_up_scans_lines_are_the_files_it_put_back_and_the_files_it_left_one_under_the_other()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([A], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(new OperationCanceledException());
            });
        var vm = NewViewModel();
        var scan = Task.CompletedTask;

        await _dispatcher.RunAsync(() => scan = vm.ScanWithProgressAsync(null));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scan);

        var lines = string.Join(Environment.NewLine,
            string.Format(Strings.Summary_PutBack, "a.msi"),
            string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))));
        Assert.Equal(lines, vm.CancelledScanLines);
        Assert.Equal(lines, vm.PutBackText);
    }

    [Fact]
    public async Task A_second_cancelled_scan_with_no_result_on_screen_shows_its_own_lines_and_none_of_the_first_cancels()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(new OperationCanceledException());
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))), vm.PutBackText);

        // The file has gone back since, put back by another run, and this scan's put-back,
        // cancelled after it ran, found nothing to say.
        ScanPutsBack([], () => throw new OperationCanceledException());
        await RescanAsync(vm);

        Assert.False(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Empty(vm.CancelledScanLines);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_second_cancelled_scan_whose_put_back_never_reported_leaves_the_first_cancels_lines_and_reads_them()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(new OperationCanceledException());
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        var lines = vm.PutBackText;
        Assert.Equal(string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))), lines);

        // Cancelled before its put-back looked for c.msi: what the first cancel said of it
        // stands, and is read out under "Scan cancelled." as it is drawn.
        ScanCancelledBeforeItsPutBackReports();
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(lines, vm.PutBackText);
        Assert.Equal(lines, vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_second_cancelled_scan_with_no_result_on_screen_names_only_what_it_put_back()
    {
        ScanPutsBack([A], () => throw new OperationCanceledException());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "a.msi"), vm.PutBackText);

        ScanPutsBack([B], () => throw new OperationCanceledException());
        await RescanAsync(vm);

        Assert.Equal(string.Format(Strings.Summary_PutBack, "b.msp"), vm.CancelledScanLines);
        Assert.Equal(string.Format(Strings.Summary_PutBack, "b.msp"), vm.PutBackText);
    }

    [Fact]
    public async Task Files_a_scan_left_are_named_under_the_files_it_put_back()
    {
        ScanReports(new InHandRecoveryResult([A], LeftNameTaken: 1, LeftRefused: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi"), Hand(BatchOne, "d.msi")]));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.Equal(
            string.Join(Environment.NewLine,
                string.Format(Strings.Summary_PutBack, "a.msi"),
                string.Format(Strings.Summary_LeftInHand_Plural, Shown(Hand(BatchOne, "c.msi"), Hand(BatchOne, "d.msi")))),
            vm.PutBackText);
    }

    [Fact]
    public async Task Files_left_by_a_scan_that_put_nothing_back_show_on_their_own()
    {
        ScanReports(new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")]));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.True(vm.HasPutBack);
        Assert.Equal(string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))), vm.PutBackText);
    }

    [Fact]
    public async Task Files_left_are_said_by_each_scan_for_itself_and_go_with_a_scan_that_left_none()
    {
        ScanReports(new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")]));
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.True(vm.HasPutBack);

        ScanPutsBack([], Result);
        await RescanAsync(vm);

        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_cancelled_scans_files_left_are_named_as_it_ends_and_not_carried_to_the_next_result()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(new OperationCanceledException());
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))), vm.PutBackText);
        Assert.Equal(vm.PutBackText, vm.CancelledScanLines);

        ScanPutsBack([], Result);
        await RescanAsync(vm);

        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_scan_that_did_not_have_its_turn_and_then_fails_leaves_the_line_out_of_its_message()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(
                    ScanProgressUpdate.ForPutBack(InHandRecoveryResult.None with { NoTurn = true }));
                return Task.FromException<ScanResult>(
                    new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
            });
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.DoesNotContain(Strings.Summary_PutBackNoTurn, vm.LastScanError, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_scan_that_fails_after_leaving_files_names_them_in_its_message()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(
                    new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
            });
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.StartsWith("The scan stopped.", vm.LastScanError, StringComparison.Ordinal);
        Assert.EndsWith(string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))), vm.LastScanError, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_failed_scan_after_a_Move_or_Delete_names_the_files_it_left_under_its_message()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.True(vm.HasScanned);

        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([], LeftRefused: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(
                    new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
            });
        var refresh = Task.CompletedTask;
        await _dispatcher.RunAsync(() => refresh = vm.RefreshAsync());
        await refresh;

        Assert.False(vm.HasScanned);
        Assert.False(vm.HasPutBack);
        Assert.StartsWith(Strings.Body_RescanNotFinished_Why, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.EndsWith(
            Environment.NewLine + Environment.NewLine
                + string.Format(Strings.Summary_LeftInHand_Singular, Shown(Hand(BatchOne, "c.msi"))),
            vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_failed_scan_after_a_Move_or_Delete_names_the_files_it_put_back_under_its_message_once()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);

        ScanPutsBack([B], () => throw new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
        var refresh = Task.CompletedTask;
        await _dispatcher.RunAsync(() => refresh = vm.RefreshAsync());
        await refresh;

        Assert.StartsWith(Strings.Body_RescanNotFinished_Why, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.EndsWith(string.Format(Strings.Summary_PutBack, "b.msp"), vm.UnfinishedRefreshMessage, StringComparison.Ordinal);

        // The next scan puts nothing back, and has nothing left over to say.
        ScanPutsBack([], Result);
        await RescanAsync(vm);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_failed_scan_after_a_Move_or_Delete_whose_put_back_had_nothing_to_say_adds_no_line()
    {
        // The result on screen names c.msi as left; the failed scan's put-back then looks
        // and finds nothing to say, so no line about c.msi stands under its message.
        ScanReports(new InHandRecoveryResult([], LeftRefused: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")]));
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Contains("c.msi", vm.PutBackText, StringComparison.Ordinal);

        ScanPutsBack([], () => throw new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
        var refresh = Task.CompletedTask;
        await _dispatcher.RunAsync(() => refresh = vm.RefreshAsync());
        await refresh;

        Assert.StartsWith(Strings.Body_RescanNotFinished_Why, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.DoesNotContain("c.msi", vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_file_two_earlier_batches_each_left_is_said_once_for_each_place_it_lies()
    {
        ScanReports(new InHandRecoveryResult(
            [], LeftNameTaken: 2, LeftForALaterScan: [Hand(BatchOne, "a.msi"), Hand(BatchTwo, "a.msi")]));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.Equal(
            string.Format(Strings.Summary_LeftInHand_Plural, Shown(Hand(BatchOne, "a.msi"), Hand(BatchTwo, "a.msi"))),
            vm.PutBackText);
    }

    [Fact]
    public async Task A_path_given_twice_in_two_cases_is_said_once()
    {
        ScanReports(new InHandRecoveryResult(
            [], LeftNameTaken: 2,
            LeftForALaterScan: [Hand(BatchOne, "a.msi"), Hand(BatchOne, "A.msi"), Hand(BatchOne, "b.msp")]));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.Equal(
            string.Format(Strings.Summary_LeftInHand_Plural, Shown(Hand(BatchOne, "a.msi"), Hand(BatchOne, "b.msp"))),
            vm.PutBackText);
    }
}
