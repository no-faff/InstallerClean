using InstallerClean.Models;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The follow-up record: which accepted first reports make one, what an accepted report does
/// to the settings, and the record's own reads.
/// </summary>
public class FollowUpRecordTests
{
    private const string Id = "0b6e4d2a-91c3-4f58-a7e0-3d5c8b1f9a46";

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

        FollowUpRecord.Accepted(settings, Report(4, "installerInProgress"));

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

        FollowUpRecord.Accepted(settings, Report(0, "none"));

        Assert.True(settings.HasSentResultLog);
        Assert.Equal(0, settings.FollowUpEarlierHeldCount);
    }

    [Fact]
    public void An_accepted_follow_up_ends_its_own_wait_and_touches_nothing_else()
    {
        var settings = new AppSettings { HasSentResultLog = true, FollowUpSendPending = true };

        FollowUpRecord.Accepted(settings, Report(4, "installerInProgress", extra: "\"followUp\":{},"));

        Assert.False(settings.FollowUpSendPending);
        Assert.True(settings.HasSentResultLog);
        Assert.Equal(0, settings.FollowUpEarlierHeldCount);
    }

    [Fact]
    public void The_record_is_due_only_with_a_count_and_a_reason_and_is_cleared_by_taking_it()
    {
        Assert.False(FollowUpRecord.IsDue(new AppSettings()));
        Assert.False(FollowUpRecord.IsDue(new AppSettings { FollowUpEarlierHeldCount = 4 }));
        Assert.False(FollowUpRecord.IsDue(new AppSettings { FollowUpEarlierReason = "installerInProgress" }));
        var due = new AppSettings { FollowUpEarlierHeldCount = 4, FollowUpEarlierReason = "installerInProgress" };
        Assert.True(FollowUpRecord.IsDue(due));
        Assert.Equal(new FollowUpInfo(4, "installerInProgress"), FollowUpRecord.MarkFor(due));

        FollowUpRecord.Taken(due);

        Assert.False(FollowUpRecord.IsDue(due));
        Assert.Null(FollowUpRecord.MarkFor(due));
    }
}
