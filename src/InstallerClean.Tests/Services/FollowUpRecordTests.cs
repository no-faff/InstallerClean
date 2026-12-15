using InstallerClean.Models;
using InstallerClean.Services;
using NSubstitute;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The follow-up record: which accepted first reports make one, what an accepted report does
/// to the settings, and the record's own reads.
/// </summary>
public class FollowUpRecordTests
{
    private const string Id = "0b6e4d2a-91c3-4f58-a7e0-3d5c8b1f9a46";
    private static readonly DateTime Claim = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private static string Report(int held, string reason, string id = Id, string extra = "") =>
        "{" + extra + "\"scan\":{\"withheldScanSignalCount\":" + held + ",\"scanSignalReason\":\"" + reason + "\"},"
        + "\"reportId\":\"" + id + "\"}";

    [Theory]
    [InlineData("installerInProgress")]
    [InlineData("msiExecuteMutexAccessRefused")]
    [InlineData("installerServiceUnreadable")]
    public void A_scan_held_by_any_blocking_signal_makes_a_record(string reason)
    {
        Assert.Equal((4, reason), FollowUpRecord.From(Report(4, reason)));
    }

    [Theory]
    [InlineData(0, "installerInProgress")]
    [InlineData(-1, "installerInProgress")]
    [InlineData(3, "none")]
    [InlineData(3, "notAsked")]
    [InlineData(3, "")]
    public void A_scan_nothing_was_held_in_or_no_signal_blocked_makes_none(int held, string reason)
    {
        Assert.Null(FollowUpRecord.From(Report(held, reason)));
    }

    [Fact]
    public void A_report_that_is_already_a_follow_up_makes_none()
    {
        Assert.Null(FollowUpRecord.From(Report(4, "installerInProgress", extra: "\"followUp\":{},")));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{}")]
    [InlineData("{\"scan\":{}}")]
    [InlineData("{\"scan\":{\"withheldScanSignalCount\":\"3\",\"scanSignalReason\":\"installerInProgress\"},\"reportId\":\"" + Id + "\"}")]
    public void Text_that_is_not_a_held_report_makes_none_and_never_throws(string body)
    {
        Assert.Null(FollowUpRecord.From(body));
        Assert.Null(FollowUpRecord.From(null));
    }

    [Fact]
    public void An_accepted_first_report_sets_the_sent_mark_ends_its_wait_and_keeps_the_record_where_held()
    {
        var settings = new AppSettings { ReportSendPending = true };

        FollowUpRecord.Accepted(settings, Report(4, "installerInProgress"), Claim);

        Assert.True(settings.HasSentResultLog);
        Assert.False(settings.ReportSendPending);
        Assert.Equal(4, settings.FollowUpEarlierHeldCount);
        Assert.Equal("installerInProgress", settings.FollowUpEarlierReason);
        Assert.False(settings.FollowUpSendPending);
    }

    [Fact]
    public void An_accepted_first_report_that_was_not_held_keeps_no_record()
    {
        var settings = new AppSettings { ReportSendPending = true };

        FollowUpRecord.Accepted(settings, Report(0, "none"), Claim);

        Assert.True(settings.HasSentResultLog);
        Assert.Equal(0, settings.FollowUpEarlierHeldCount);
    }

    [Fact]
    public void An_accepted_report_leaves_no_claim_on_it()
    {
        var settings = new AppSettings { ReportSendPending = true, ReportSendClaimedUtc = Claim };

        FollowUpRecord.Accepted(settings, Report(0, "none"), Claim);

        Assert.Null(settings.ReportSendClaimedUtc);
    }

    [Fact]
    public void An_accepted_report_of_either_kind_leaves_no_follow_up_waiting_to_be_sent()
    {
        var settings = new AppSettings { FollowUpSendPending = true };

        FollowUpRecord.Accepted(settings, Report(0, "none"), Claim);

        Assert.False(settings.FollowUpSendPending);
    }

    [Fact]
    public void A_follow_up_is_taken_once_whoever_asks_second_finds_it_gone()
    {
        var state = new AppSettings { FollowUpEarlierHeldCount = 4, FollowUpEarlierReason = "installerInProgress" };
        var settings = Substitute.For<ISettingsService>();
        settings.Update(Arg.Any<Action<AppSettings>>()).Returns(call =>
        {
            call.Arg<Action<AppSettings>>()(state);
            return true;
        });

        Assert.True(FollowUpRecord.TryTake(settings));
        Assert.False(FollowUpRecord.TryTake(settings));
        Assert.Equal(0, state.FollowUpEarlierHeldCount);
    }

    [Fact]
    public void A_follow_up_whose_settings_cannot_be_saved_is_not_taken()
    {
        var settings = Substitute.For<ISettingsService>();
        settings.Update(Arg.Any<Action<AppSettings>>()).Returns(call =>
        {
            call.Arg<Action<AppSettings>>()(new AppSettings { FollowUpEarlierHeldCount = 4, FollowUpEarlierReason = "x" });
            return false;
        });

        Assert.False(FollowUpRecord.TryTake(settings));
    }

    [Fact]
    public void An_accepted_follow_up_ends_its_own_wait_and_touches_nothing_else()
    {
        var settings = new AppSettings { HasSentResultLog = true, FollowUpSendPending = true };

        FollowUpRecord.Accepted(settings, Report(4, "installerInProgress", extra: "\"followUp\":{},"), Claim);

        Assert.False(settings.FollowUpSendPending);
        Assert.True(settings.HasSentResultLog);
        Assert.Equal(0, settings.FollowUpEarlierHeldCount);
    }

    [Fact]
    public void The_record_is_due_only_with_a_count_and_a_reason()
    {
        Assert.False(FollowUpRecord.IsDue(new AppSettings()));
        Assert.False(FollowUpRecord.IsDue(new AppSettings { FollowUpEarlierHeldCount = 4 }));
        Assert.False(FollowUpRecord.IsDue(new AppSettings { FollowUpEarlierReason = "installerInProgress" }));
        var due = new AppSettings { FollowUpEarlierHeldCount = 4, FollowUpEarlierReason = "installerInProgress" };
        Assert.True(FollowUpRecord.IsDue(due));
        Assert.Equal(new FollowUpInfo(4, "installerInProgress"), FollowUpRecord.MarkFor(due));
    }
}
