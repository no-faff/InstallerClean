using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Resources;
using InstallerClean.Services;
using InstallerClean.ViewModels;
using NSubstitute;

namespace InstallerClean.Tests.ViewModels;

/// <summary>
/// The window where a scan put back files an earlier Move or Delete had left in the app's
/// temporary folder: the lines under the left-alone count name only the files a scan left there,
/// in the result, in the message of a scan that failed and as a cancelled scan ends. Files
/// put back are named nowhere in the window. The scan reports what it put back through its
/// progress, before anything else, and each scan here is a Re-scan started on a stand-in for
/// the window's dispatcher.
/// </summary>
public class ScanViewModelPutBackTests
{
    private const string A = @"C:\Windows\Installer\a.msi";
    private const string B = @"C:\Windows\Installer\b.msp";
    private const string BatchOne = "0123456789abcdef0123456789abcdef";
    private const string BatchTwo = "fedcba9876543210fedcba9876543210";

    // Where a file of a batch lies in the app's temporary folder, as the put-back's result names it.
    private static string Hand(string batch, string name) =>
        @"C:\Windows\Installer\InstallerClean-temp\" + batch + @"\" + name;

    // The line for the files left: their names alone (each once, whatever the case), the temporary folder as
    // a person reads it, and the count.
    private static string LeftLine(params string[] paths)
    {
        var names = paths.Select(path => path.Substring(path.LastIndexOf('\\') + 1))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        return string.Format(
            names.Count == 1 ? Strings.Summary_LeftInHand_Singular : Strings.Summary_LeftInHand_Plural,
            DisplayHelpers.JoinAsList(names), InHandFolders.FolderAsShown, names.Count);
    }

    private static string Stopped(string format) => string.Format(format, InHandFolders.FolderAsShown);

    private readonly IFileSystemScanService _scanService = Substitute.For<IFileSystemScanService>();
    private readonly IPendingRebootService _rebootService = Substitute.For<IPendingRebootService>();
    private readonly IDialogService _dialogs = Substitute.For<IDialogService>();
    private readonly DispatcherStandIn _dispatcher = new();

    public ScanViewModelPutBackTests() => _rebootService.Check().Returns(PendingRebootResult.Clean);

    // The scan the cancel belongs to: a Re-scan's view model, or the source of the token a
    // scan after a Move or Delete was handed.
    private ScanViewModel? _rescanning;
    private CancellationTokenSource? _refreshing;

    /// <summary>
    /// What a scan the person cancels throws, once the cancel has been asked for: a scan
    /// treats only a cancel somebody asked for as one.
    /// </summary>
    private OperationCanceledException Cancelled()
    {
        _rescanning?.CancelScanCommand.Execute(null);
        _refreshing?.Cancel();
        return new OperationCanceledException();
    }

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
            .Returns(_ => Task.FromException<ScanResult>(Cancelled()));

    /// <summary>The next scan reports <paramref name="recovery"/> and then returns a result.</summary>
    private void ScanReports(InHandRecoveryResult recovery) =>
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(recovery));
                return Task.FromResult(Result());
            });

    /// <summary>The next scan reports <paramref name="recovery"/> and is then cancelled.</summary>
    private void CancelledScanReports(InHandRecoveryResult recovery) =>
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(recovery));
                return Task.FromException<ScanResult>(Cancelled());
            });

    private static InHandRecoveryResult NoTurn() => InHandRecoveryResult.None with { NoTurn = true };

    private async Task RescanAsync(ScanViewModel vm)
    {
        (_rescanning, _refreshing) = (vm, null);
        var scan = Task.CompletedTask;
        await _dispatcher.RunAsync(() => scan = vm.ScanCommand.ExecuteAsync(null));
        await scan;
        Assert.Empty(_dispatcher.Thrown);
    }

    /// <summary>The scan after a Move or Delete, with a token a cancel can be asked of.</summary>
    private async Task RefreshAsync(ScanViewModel vm)
    {
        using var stop = new CancellationTokenSource();
        (_rescanning, _refreshing) = (null, stop);
        var refresh = Task.CompletedTask;
        await _dispatcher.RunAsync(() => refresh = vm.RefreshAsync(stop.Token));
        await refresh;
        _refreshing = null;
    }

    private static InHandRecoveryResult LeftC() =>
        new([], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")]);

    private static string LeftCLine() => LeftLine(Hand(BatchOne, "c.msi"));

    /// <summary>
    /// The message of a Re-scan that reported <paramref name="reported"/> and then failed,
    /// on a window of its own.
    /// </summary>
    private async Task<string> MessageOfAFailedRescanAsync(InHandRecoveryResult reported)
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(reported));
                return Task.FromException<ScanResult>(
                    new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        return vm.LastScanError;
    }

    private async Task CancelledStartUpScanAsync(ScanViewModel vm)
    {
        var scan = Task.CompletedTask;
        await _dispatcher.RunAsync(
            () => scan = vm.ScanWithProgressAsync(null, new CancellationToken(canceled: true)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => scan);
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
    public async Task A_scan_that_put_files_back_and_left_none_shows_no_line_with_its_result()
    {
        ScanPutsBack([A, B], Result);
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.False(vm.HasPutBack);
        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.True(vm.HasOrphans);
    }

    [Fact]
    public async Task A_scan_that_did_not_have_its_turn_adds_no_line_to_a_window_with_none()
    {
        ScanReports(NoTurn());
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.False(vm.HasPutBack);
        Assert.Equal(string.Empty, vm.PutBackText);
    }

    [Fact]
    public async Task A_Re_scan_that_did_not_have_its_turn_leaves_the_results_lines_with_its_own_result()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);

        ScanReports(NoTurn());
        await RescanAsync(vm);

        Assert.True(vm.HasScanned);
        Assert.Equal(LeftCLine(), vm.PutBackText);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_that_did_not_have_its_turn_leaves_the_results_lines()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);

        CancelledScanReports(NoTurn());
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_failed_scan_that_did_not_have_its_turn_has_its_message_as_it_is()
    {
        var withNothingPutBack = await MessageOfAFailedRescanAsync(InHandRecoveryResult.None);

        var message = await MessageOfAFailedRescanAsync(NoTurn());

        Assert.Equal(withNothingPutBack, message);
    }

    /// <summary>
    /// A window showing a result that names a file left, and then a scan whose put-back
    /// did not look for it, by <paramref name="turnRanOut"/> because its wait for its turn
    /// ran out and otherwise because it never reported, and which then ends in
    /// <paramref name="ending"/>.
    /// </summary>
    private async Task<ScanViewModel> OverALineLeftAScanThatDidNotLookAsync(
        bool turnRanOut, Exception ending, bool afterAMoveOrDelete)
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);

        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                if (turnRanOut)
                    call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(NoTurn()));
                return Task.FromException<ScanResult>(ending is OperationCanceledException ? Cancelled() : ending);
            });
        if (!afterAMoveOrDelete)
        {
            await RescanAsync(vm);
            return vm;
        }
        await RefreshAsync(vm);
        return vm;
    }

    private static Exception Stopped() =>
        new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed.");

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_failed_Re_scan_whose_put_back_did_not_look_leaves_the_line_on_screen(bool turnRanOut)
    {
        var vm = await OverALineLeftAScanThatDidNotLookAsync(turnRanOut, Stopped(), afterAMoveOrDelete: false);

        Assert.False(vm.HasScanned);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.DoesNotContain("c.msi", vm.LastScanError, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_failed_scan_after_a_Move_or_Delete_whose_put_back_did_not_look_leaves_the_line_on_screen(
        bool turnRanOut)
    {
        var vm = await OverALineLeftAScanThatDidNotLookAsync(turnRanOut, Stopped(), afterAMoveOrDelete: true);

        Assert.False(vm.HasScanned);
        Assert.True(vm.HasUnfinishedRefresh);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.DoesNotContain("c.msi", vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task A_cancelled_scan_after_a_Move_or_Delete_whose_put_back_did_not_look_leaves_the_line_and_reads_it(
        bool turnRanOut)
    {
        var vm = await OverALineLeftAScanThatDidNotLookAsync(
            turnRanOut, new OperationCanceledException(), afterAMoveOrDelete: true);

        Assert.False(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Equal(LeftCLine(), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_failed_Re_scan_whose_put_back_looked_says_its_lines_in_the_message_alone()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);

        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Stopped());
            });
        await RescanAsync(vm);

        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.Contains(LeftCLine(), vm.LastScanError, StringComparison.Ordinal);
    }

    /// <summary>A window showing a result that names the file c.msi as left.</summary>
    private async Task<ScanViewModel> AResultNamingCAsync()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        return vm;
    }

    [Fact]
    public async Task A_cancel_that_never_reached_a_file_leaves_its_line()
    {
        var vm = await AResultNamingCAsync();

        CancelledScanReports(new InHandRecoveryResult([A]) { Unreached = [Hand(BatchOne, "c.msi")] });
        await RescanAsync(vm);

        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancel_that_reached_a_file_and_found_it_gone_takes_its_line_away()
    {
        var vm = await AResultNamingCAsync();

        CancelledScanReports(new InHandRecoveryResult([]) { Unreached = [] });
        await RescanAsync(vm);

        Assert.Equal(string.Empty, vm.PutBackText);
    }

    [Fact]
    public async Task A_put_back_that_could_not_open_the_folder_keeps_the_line_and_says_it_could_not_finish()
    {
        var vm = await AResultNamingCAsync();

        ScanReports(new InHandRecoveryResult([])
        {
            StoppedPartWay = true,
            Unreached = [@"C:\Windows\Installer\InstallerClean-temp"],
        });
        await RescanAsync(vm);

        Assert.Equal(
            LeftCLine() + Environment.NewLine + Environment.NewLine + Stopped(Strings.Summary_PutBackStoppedPartWay),
            vm.PutBackText);
    }

    /// <summary>A window whose only scan looked, named c.msi as left and then failed, so that
    /// the line is in the message and nowhere else.</summary>
    private async Task<ScanViewModel> AFailedScanNamingCAsync()
    {
        FailedScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Contains(LeftCLine(), vm.LastScanError, StringComparison.Ordinal);
        Assert.Equal(string.Empty, vm.PutBackText);
        return vm;
    }

    /// <summary>The next scan reports <paramref name="recovery"/> and then fails.</summary>
    private void FailedScanReports(InHandRecoveryResult recovery) =>
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(recovery));
                return Task.FromException<ScanResult>(Stopped());
            });

    private static InHandRecoveryResult LeftCAndD() =>
        new([], LeftNameTaken: 2, LeftForALaterScan: [Hand(BatchOne, "c.msi"), Hand(BatchOne, "d.msi")]);

    private static string LeftLines(params string[] names) => LeftLine(names.Select(name => Hand(BatchOne, name)).ToArray());

    private static string AndCouldNotFinish(string lines) =>
        lines + Environment.NewLine + Environment.NewLine + Stopped(Strings.Summary_PutBackStoppedPartWay);

    /// <summary>
    /// A window whose Re-scan reported <paramref name="reported"/> and failed, with
    /// <paramref name="underIt"/> at the end of its message.
    /// </summary>
    private async Task<(ScanViewModel Vm, string WithoutTheLines)> AFailedRescanAsync(
        InHandRecoveryResult reported, string underIt)
    {
        FailedScanReports(reported);
        var vm = NewViewModel();
        await RescanAsync(vm);
        var ending = Environment.NewLine + Environment.NewLine + underIt;
        Assert.EndsWith(ending, vm.LastScanError, StringComparison.Ordinal);
        return (vm, vm.LastScanError.Substring(0, vm.LastScanError.Length - ending.Length));
    }

    [Fact]
    public async Task A_cancel_that_put_back_one_of_the_files_a_failures_message_names_takes_the_lines_off_the_message()
    {
        var (vm, withoutTheLines) = await AFailedRescanAsync(LeftCAndD(), LeftLines("c.msi", "d.msi"));
        var raised = new List<string?>();
        vm.PropertyChanged += (_, e) => raised.Add(e.PropertyName);

        CancelledScanReports(new InHandRecoveryResult([Hand(BatchOne, "c.msi")]) { Unreached = [Hand(BatchOne, "d.msi")] });
        await RescanAsync(vm);

        Assert.Equal(withoutTheLines, vm.LastScanError);
        // The window re-reads the message it draws when this is raised.
        Assert.Contains(nameof(ScanViewModel.HasScanError), raised);
        Assert.Equal(LeftLines("d.msi"), vm.PutBackText);
        Assert.Equal(LeftLines("d.msi"), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancel_that_put_back_every_file_a_failures_message_names_leaves_none_named()
    {
        var (vm, withoutTheLines) = await AFailedRescanAsync(LeftCAndD(), LeftLines("c.msi", "d.msi"));

        CancelledScanReports(new InHandRecoveryResult([Hand(BatchOne, "c.msi"), Hand(BatchOne, "d.msi")]) { Unreached = [] });
        await RescanAsync(vm);

        Assert.Equal(withoutTheLines, vm.LastScanError);
        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancel_after_which_the_put_back_could_finish_takes_that_line_off_a_failures_message()
    {
        var (vm, withoutTheLines) = await AFailedRescanAsync(
            LeftC() with { StoppedPartWay = true }, AndCouldNotFinish(LeftCLine()));

        CancelledScanReports(LeftC() with { Unreached = [] });
        await RescanAsync(vm);

        Assert.Equal(withoutTheLines, vm.LastScanError);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Equal(LeftCLine(), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancel_that_found_the_named_file_gone_and_could_not_finish_says_only_that()
    {
        var (vm, withoutTheLines) = await AFailedRescanAsync(
            LeftC() with { StoppedPartWay = true }, AndCouldNotFinish(LeftCLine()));

        CancelledScanReports(new InHandRecoveryResult([]) { StoppedPartWay = true, Unreached = [] });
        await RescanAsync(vm);

        Assert.Equal(withoutTheLines, vm.LastScanError);
        Assert.Equal(Stopped(Strings.Summary_PutBackStoppedPartWay), vm.PutBackText);
        Assert.Equal(Stopped(Strings.Summary_PutBackStoppedPartWay), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancel_that_found_another_file_names_every_file_once_below_a_failures_message()
    {
        var (vm, withoutTheLines) = await AFailedRescanAsync(LeftC(), LeftCLine());

        CancelledScanReports(LeftCAndD() with { Unreached = [] });
        await RescanAsync(vm);

        Assert.Equal(withoutTheLines, vm.LastScanError);
        Assert.Equal(LeftLines("c.msi", "d.msi"), vm.PutBackText);
        Assert.Equal(LeftLines("c.msi", "d.msi"), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_failed_start_up_scans_message_loses_the_name_of_a_file_a_cancelled_Re_scan_put_back()
    {
        FailedScanReports(LeftC());
        var vm = NewViewModel();
        var scan = Task.CompletedTask;
        await _dispatcher.RunAsync(() => scan = vm.ScanWithProgressAsync(null));
        await scan;
        Assert.Contains("c.msi", vm.LastScanError, StringComparison.Ordinal);

        CancelledScanReports(new InHandRecoveryResult([Hand(BatchOne, "c.msi")]) { Unreached = [] });
        await RescanAsync(vm);

        Assert.DoesNotContain("c.msi", vm.LastScanError, StringComparison.Ordinal);
        Assert.NotEmpty(vm.LastScanError);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task The_message_of_a_failed_scan_after_a_Move_or_Delete_loses_the_name_of_a_file_put_back_since()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        FailedScanReports(LeftCAndD());
        await RefreshAsync(vm);
        var ending = Environment.NewLine + Environment.NewLine + LeftLines("c.msi", "d.msi");
        Assert.EndsWith(ending, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        var withoutTheLines = vm.UnfinishedRefreshMessage.Substring(0, vm.UnfinishedRefreshMessage.Length - ending.Length);

        CancelledScanReports(new InHandRecoveryResult([Hand(BatchOne, "c.msi")]) { Unreached = [Hand(BatchOne, "d.msi")] });
        await RescanAsync(vm);

        Assert.Equal(withoutTheLines, vm.UnfinishedRefreshMessage);
        Assert.Equal(LeftLines("d.msi"), vm.PutBackText);
        Assert.Equal(LeftLines("d.msi"), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_file_named_only_in_a_failures_message_is_named_with_the_next_result_whose_scan_did_not_look()
    {
        var vm = await AFailedScanNamingCAsync();

        ScanReports(NoTurn());
        await RescanAsync(vm);

        Assert.True(vm.HasScanned);
        Assert.Equal(LeftCLine(), vm.PutBackText);
    }

    [Fact]
    public async Task A_file_named_only_in_a_failures_message_stays_on_screen_through_a_second_failure_that_did_not_look()
    {
        var vm = await AFailedScanNamingCAsync();

        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromException<ScanResult>(Stopped()));
        await RescanAsync(vm);

        Assert.DoesNotContain("c.msi", vm.LastScanError, StringComparison.Ordinal);
        Assert.Equal(LeftCLine(), vm.PutBackText);
    }

    [Fact]
    public async Task A_cancel_over_a_failures_message_that_names_the_file_does_not_draw_it_twice()
    {
        var vm = await AFailedScanNamingCAsync();

        ScanCancelledBeforeItsPutBackReports();
        await RescanAsync(vm);

        Assert.Contains(LeftCLine(), vm.LastScanError, StringComparison.Ordinal);
        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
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
    public async Task A_scan_that_fails_after_putting_files_back_has_its_message_as_it_is()
    {
        var withNothingPutBack = await MessageOfAFailedRescanAsync(InHandRecoveryResult.None);

        var message = await MessageOfAFailedRescanAsync(new InHandRecoveryResult([A]));

        Assert.StartsWith("The scan stopped.", message, StringComparison.Ordinal);
        Assert.Equal(withNothingPutBack, message);
        Assert.DoesNotContain("a.msi", message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_cancelled_start_up_scan_that_put_files_back_and_left_none_shows_no_line_with_no_result_on_screen()
    {
        ScanPutsBack([A], () => throw Cancelled());
        var vm = NewViewModel();

        await CancelledStartUpScanAsync(vm);

        Assert.False(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Empty(vm.CancelledScanLines);
        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_whose_put_back_looked_and_found_nothing_takes_away_the_results_lines()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);

        // The put-back ran and reported, with nothing put back and nothing left: the file the
        // result named is no longer in the app's temporary folder.
        ScanPutsBack([], () => throw Cancelled());
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Empty(vm.CancelledScanLines);
        Assert.Equal(string.Empty, vm.PutBackText);
    }

    [Fact]
    public async Task A_cancelled_scan_after_a_Move_or_Delete_shows_no_line_for_the_files_it_put_back_once_the_result_has_gone()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.True(vm.HasScanned);

        ScanPutsBack([B], () => throw Cancelled());
        await RefreshAsync(vm);

        Assert.False(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Empty(vm.CancelledScanLines);
        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_whose_put_back_left_nothing_takes_away_the_results_line_and_names_no_file_it_put_back()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);

        ScanPutsBack([Hand(BatchOne, "c.msi")], () => throw Cancelled());
        await RescanAsync(vm);

        Assert.True(vm.HasScanned);
        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(string.Empty, vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_that_left_the_same_files_as_the_result_leaves_its_lines_and_says_nothing_more()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);

        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Cancelled());
            });
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_that_left_a_file_over_a_result_with_no_line_names_it_and_reads_it_out()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(string.Empty, vm.PutBackText);

        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Cancelled());
            });
        await RescanAsync(vm);

        Assert.True(vm.HasScanned);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Equal(LeftCLine(), vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancelled_Re_scan_whose_put_back_never_reported_leaves_the_results_lines()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();
        await RescanAsync(vm);

        ScanCancelledBeforeItsPutBackReports();
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Empty(vm.CancelledScanLines);
    }

    [Fact]
    public async Task A_cancelled_start_up_scan_whose_wait_for_its_turn_ran_out_leaves_an_earlier_cancels_lines_and_reads_them()
    {
        var vm = NewViewModel();
        // An earlier cancelled start-up scan left a file, and its lines are on screen.
        await CancelledStartUpScanWithLeftCAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);

        CancelledScanReports(NoTurn());
        await CancelledStartUpScanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Equal(LeftCLine(), vm.CancelledScanLines);
    }

    private async Task CancelledStartUpScanWithLeftCAsync(ScanViewModel vm)
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Cancelled());
            });
        await CancelledStartUpScanAsync(vm);
    }

    [Fact]
    public async Task A_cancelled_start_up_scans_lines_are_only_the_files_it_left_and_not_the_files_it_put_back()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(
                    new InHandRecoveryResult([A], LeftNameTaken: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi")])));
                return Task.FromException<ScanResult>(Cancelled());
            });
        var vm = NewViewModel();

        await CancelledStartUpScanAsync(vm);

        Assert.Equal(LeftCLine(), vm.CancelledScanLines);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.DoesNotContain("a.msi", vm.PutBackText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_second_cancelled_scan_with_no_result_on_screen_shows_its_own_lines_and_none_of_the_first_cancels()
    {
        _scanService.ScanAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(call =>
            {
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Cancelled());
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);

        // The file has gone back since, put back by another run, and this scan's put-back,
        // cancelled after it ran, found nothing to say.
        ScanPutsBack([], () => throw Cancelled());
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
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Cancelled());
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        var lines = vm.PutBackText;
        Assert.Equal(LeftCLine(), lines);

        // Cancelled before its put-back looked for c.msi: what the first cancel said of it
        // stands, and is read out under "Scan cancelled." as it is drawn.
        ScanCancelledBeforeItsPutBackReports();
        await RescanAsync(vm);

        Assert.True(vm.LastScanWasCancelled);
        Assert.Equal(lines, vm.PutBackText);
        Assert.Equal(lines, vm.CancelledScanLines);
    }

    [Fact]
    public async Task Files_a_scan_left_are_named_and_the_files_it_put_back_are_not()
    {
        ScanReports(new InHandRecoveryResult([A], LeftNameTaken: 1, LeftRefused: 1, LeftForALaterScan: [Hand(BatchOne, "c.msi"), Hand(BatchOne, "d.msi")]));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.Equal(
            LeftLine(Hand(BatchOne, "c.msi"), Hand(BatchOne, "d.msi")),
            vm.PutBackText);
    }

    [Fact]
    public async Task Files_left_by_a_scan_that_put_nothing_back_show_on_their_own()
    {
        ScanReports(LeftC());
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.True(vm.HasPutBack);
        Assert.Equal(LeftCLine(), vm.PutBackText);
    }

    [Fact]
    public async Task Files_left_are_said_by_each_scan_for_itself_and_go_with_a_scan_that_left_none()
    {
        ScanReports(LeftC());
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
                call.Arg<IProgress<ScanProgressUpdate>?>()!.Report(ScanProgressUpdate.ForPutBack(LeftC()));
                return Task.FromException<ScanResult>(Cancelled());
            });
        var vm = NewViewModel();
        await RescanAsync(vm);
        Assert.Equal(LeftCLine(), vm.PutBackText);
        Assert.Equal(vm.PutBackText, vm.CancelledScanLines);

        ScanPutsBack([], Result);
        await RescanAsync(vm);

        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_scan_that_did_not_have_its_turn_and_then_fails_has_its_message_as_it_is()
    {
        var withNothingReported = await MessageOfAFailedRescanAsync(InHandRecoveryResult.None);

        var message = await MessageOfAFailedRescanAsync(InHandRecoveryResult.None with { NoTurn = true });

        Assert.StartsWith("The scan stopped.", message, StringComparison.Ordinal);
        Assert.Equal(withNothingReported, message);
    }

    [Fact]
    public async Task A_scan_that_fails_after_leaving_files_names_them_in_its_message()
    {
        var message = await MessageOfAFailedRescanAsync(LeftC());

        Assert.StartsWith("The scan stopped.", message, StringComparison.Ordinal);
        Assert.EndsWith(LeftCLine(), message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_scan_whose_put_back_could_not_finish_says_so_under_the_result()
    {
        ScanReports(InHandRecoveryResult.None with { StoppedPartWay = true });
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.True(vm.HasScanned);
        Assert.Equal(Stopped(Strings.Summary_PutBackStoppedPartWay), vm.PutBackText);
    }

    [Fact]
    public async Task A_failed_scan_whose_put_back_could_not_finish_says_so_under_its_message()
    {
        var message = await MessageOfAFailedRescanAsync(InHandRecoveryResult.None with { StoppedPartWay = true });

        Assert.EndsWith(Stopped(Strings.Summary_PutBackStoppedPartWay), message, StringComparison.Ordinal);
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
        await RefreshAsync(vm);

        Assert.False(vm.HasScanned);
        Assert.False(vm.HasPutBack);
        Assert.StartsWith(Strings.Body_RescanNotFinished_Why, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.EndsWith(
            Environment.NewLine + Environment.NewLine + LeftCLine(),
            vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_failed_scan_after_a_Move_or_Delete_that_put_files_back_adds_no_line_for_them_to_its_message()
    {
        ScanPutsBack([], Result);
        var vm = NewViewModel();
        await RescanAsync(vm);

        ScanPutsBack([B], () => throw new LocalisedInvalidOperationException("The scan stopped.", "Nothing was removed."));
        await RefreshAsync(vm);

        Assert.StartsWith(Strings.Body_RescanNotFinished_Why, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.DoesNotContain("b.msp", vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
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
        await RefreshAsync(vm);

        Assert.StartsWith(Strings.Body_RescanNotFinished_Why, vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.DoesNotContain("c.msi", vm.UnfinishedRefreshMessage, StringComparison.Ordinal);
        Assert.False(vm.HasPutBack);
    }

    [Fact]
    public async Task A_file_two_earlier_batches_each_left_is_named_and_counted_once()
    {
        ScanReports(new InHandRecoveryResult(
            [], LeftNameTaken: 2, LeftForALaterScan: [Hand(BatchOne, "a.msi"), Hand(BatchTwo, "a.msi")]));
        var vm = NewViewModel();

        await RescanAsync(vm);

        Assert.Equal(
            LeftLine(Hand(BatchOne, "a.msi")),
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
            LeftLine(Hand(BatchOne, "a.msi"), Hand(BatchOne, "b.msp")),
            vm.PutBackText);
    }
}
