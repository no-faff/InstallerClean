using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;
using NSubstitute;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The request that keeps the PC from sleeping by itself: made when a check begins, held by
/// the check that stands for as long as the batch holds it, and withdrawn when that check is
/// disposed of or when a call ends with none standing.
/// </summary>
public class KeepAwakeTests
{
    private static readonly string[] Files = [@"C:\Windows\Installer\a.msi"];

    private sealed class CountingKeepAwake : IKeepAwake
    {
        public int Begun { get; private set; }
        public int Withdrawn { get; private set; }

        public IDisposable Begin()
        {
            Begun++;
            return new Request(this);
        }

        private sealed class Request(CountingKeepAwake owner) : IDisposable
        {
            private bool _withdrawn;

            public void Dispose()
            {
                if (_withdrawn) return;
                _withdrawn = true;
                owner.Withdrawn++;
            }
        }
    }

    private readonly ScriptedSignals _signals = new();
    private readonly IRemovableReverifier _reverifier = Substitute.For<IRemovableReverifier>();
    private readonly CountingKeepAwake _awake = new();

    public KeepAwakeTests() =>
        _reverifier.ReverifyAsync(
                Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>(),
                Arg.Any<IProgress<ScanProgressUpdate>>())
            .Returns(call => Task.FromResult(
                new ReverifyResult(call.Arg<IReadOnlyList<string>>(), Array.Empty<string>())));

    private BatchCheck Sut() =>
        new(_signals, _reverifier, new FakeRecordsWatchFactory(), (_, token) =>
        {
            token.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }, keepAwake: _awake);

    [Fact]
    public async Task A_check_that_stands_keeps_the_request_until_it_is_disposed_of()
    {
        var result = await Sut().RunAsync(Files, null);

        Assert.NotNull(result.Stood);
        Assert.Equal(1, _awake.Begun);
        Assert.Equal(0, _awake.Withdrawn);

        result.Dispose();
        Assert.Equal(1, _awake.Withdrawn);

        result.Stood!.Dispose();
        Assert.Equal(1, _awake.Withdrawn);
    }

    [Fact]
    public async Task A_call_that_ends_with_no_check_standing_withdraws_the_request_as_it_returns()
    {
        _signals.All(PendingRebootResult.Block(PendingRebootReason.PendingRenameInCache, "x"));

        var result = await Sut().RunAsync(Files, null);

        Assert.Null(result.Stood);
        Assert.Equal(1, _awake.Begun);
        Assert.Equal(1, _awake.Withdrawn);
    }

    [Fact]
    public async Task A_call_that_is_cancelled_withdraws_the_request()
    {
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => Sut().RunAsync(Files, null, cancellationToken: cancel.Token));

        Assert.Equal(1, _awake.Begun);
        Assert.Equal(1, _awake.Withdrawn);
    }

    [Fact]
    public async Task A_request_handed_to_a_check_already_disposed_of_is_withdrawn_at_once()
    {
        var check = StandingChecks.Of(Files);
        check.Dispose();

        check.HoldAwake(_awake.Begin());

        Assert.Equal(1, _awake.Withdrawn);
        await Task.CompletedTask;
    }

    [Fact]
    public async Task A_check_handing_its_request_on_does_not_withdraw_it_by_being_disposed_of()
    {
        var check = StandingChecks.Of(Files);
        check.HoldAwake(_awake.Begin());

        var carried = check.TakeAwake();
        check.Dispose();

        Assert.Equal(0, _awake.Withdrawn);
        carried!.Dispose();
        Assert.Equal(1, _awake.Withdrawn);
        await Task.CompletedTask;
    }

    [Fact]
    public void The_request_Windows_makes_can_be_made_and_withdrawn_twice_without_failing()
    {
        var request = new WindowsKeepAwake().Begin();

        request.Dispose();
        request.Dispose();
    }
}
