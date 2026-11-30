using InstallerClean.Services;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The put-back's turn (<see cref="PutBackTurn"/>) on a real mutex, under a name of the test's
/// own. A mutex belongs to the thread that takes it, so each holder is a thread of its own.
/// </summary>
public sealed class PutBackTurnTests
{
    private readonly string _name = @"Local\InstallerClean-test-turn-" + Guid.NewGuid().ToString("N");

    /// <summary>
    /// Starts a thread of its own that takes the turn, and answers once that thread has
    /// it; the thread lets it go when <paramref name="release"/> is set, or ends without
    /// letting it go where <paramref name="abandon"/> is true.
    /// </summary>
    private Thread Holder(ManualResetEventSlim release, bool abandon = false)
    {
        var had = new ManualResetEventSlim();
        var thread = new Thread(() =>
        {
            var turn = new PutBackTurn(_name).Take(CancellationToken.None);
            Assert.NotNull(turn);
            had.Set();
            if (abandon) return;
            release.Wait();
            turn!.Dispose();
        }) { IsBackground = true };
        thread.Start();
        Assert.True(had.Wait(TimeSpan.FromSeconds(10)), "The holder never had the turn.");
        return thread;
    }

    [Fact]
    public void A_turn_nobody_has_is_had_and_once_let_go_is_had_again()
    {
        var first = new PutBackTurn(_name).Take(CancellationToken.None);
        Assert.NotNull(first);
        first!.Dispose();

        var second = new PutBackTurn(_name).Take(CancellationToken.None);
        Assert.NotNull(second);
        second!.Dispose();
    }

    [Fact]
    public void A_turn_another_thread_has_is_not_had_once_the_wait_runs_out_and_is_answered_as_held_elsewhere()
    {
        using var release = new ManualResetEventSlim();
        var holder = Holder(release);

        var turn = new PutBackTurn(_name, TimeSpan.FromMilliseconds(300)).Take(CancellationToken.None, out var heldElsewhere);

        Assert.Null(turn);
        Assert.True(heldElsewhere);
        release.Set();
        Assert.True(holder.Join(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    public void A_turn_whose_mutex_Windows_will_not_open_is_not_had_and_is_not_answered_as_held_elsewhere()
    {
        // A backslash past the namespace's own names no folder Windows has for objects, so
        // the open and the make are both refused.
        using var crashLog = TestCrashLog.OwnFolder();
        var turn = new PutBackTurn(_name + @"\no-such-folder").Take(CancellationToken.None, out var heldElsewhere);

        Assert.Null(turn);
        Assert.False(heldElsewhere);
    }

    [Fact]
    public async Task A_turn_let_go_during_the_wait_is_had()
    {
        using var release = new ManualResetEventSlim();
        var holder = Holder(release);

        // Taken and let go on the one thread, as a turn is.
        var waiting = Task.Run(() =>
        {
            var turn = new PutBackTurn(_name, TimeSpan.FromSeconds(10)).Take(CancellationToken.None);
            turn?.Dispose();
            return turn is not null;
        });
        Thread.Sleep(200);
        release.Set();

        Assert.True(await waiting);
        Assert.True(holder.Join(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    public void A_turn_whose_holder_ended_without_letting_it_go_is_had()
    {
        using var release = new ManualResetEventSlim();
        var holder = Holder(release, abandon: true);
        Assert.True(holder.Join(TimeSpan.FromSeconds(10)));

        var turn = new PutBackTurn(_name, TimeSpan.FromSeconds(2)).Take(CancellationToken.None);

        Assert.NotNull(turn);
        turn!.Dispose();
    }

    [Fact]
    public void A_cancel_during_the_wait_ends_it_with_a_cancel()
    {
        using var release = new ManualResetEventSlim();
        var holder = Holder(release);
        using var cancel = new CancellationTokenSource(TimeSpan.FromMilliseconds(200));
        var timer = System.Diagnostics.Stopwatch.StartNew();

        Assert.ThrowsAny<OperationCanceledException>(
            () => new PutBackTurn(_name, TimeSpan.FromSeconds(30)).Take(cancel.Token));

        Assert.True(timer.Elapsed < TimeSpan.FromSeconds(10), $"The cancel took {timer.Elapsed.TotalMilliseconds} ms.");
        release.Set();
        Assert.True(holder.Join(TimeSpan.FromSeconds(10)));
    }

    [Fact]
    public void A_name_something_else_has_taken_is_a_turn_not_had_and_throws_nothing()
    {
        using var squatter = new EventWaitHandle(false, EventResetMode.ManualReset, _name);

        var turn = new PutBackTurn(_name, TimeSpan.FromMilliseconds(300)).Take(CancellationToken.None);

        Assert.Null(turn);
    }
}
