using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Resources;

namespace InstallerClean.Services;

/// <summary>How <see cref="ConsoleReportOffer"/> ended.</summary>
internal enum ReportOfferOutcome
{
    /// <summary>
    /// Nothing was asked and nothing sent: the report could not be saved, none was waiting,
    /// or the one waiting could not have its send recorded.
    /// </summary>
    NotOffered,

    /// <summary>The report was sent and the server accepted it.</summary>
    Sent,

    /// <summary>The answer was no, and the report is not sent, now or later.</summary>
    Declined,

    /// <summary>The answer was yes and the report did not go. It is kept for a later run.</summary>
    NotSent,

    /// <summary>Ctrl+C or a closing console came while the question or the send was waiting.</summary>
    Cancelled,
}

/// <summary>How <see cref="ConsoleReportOffer.TryClaimSend"/> ended.</summary>
internal enum ReportClaim
{
    /// <summary>The waiting report is this caller's to send.</summary>
    Claimed,

    /// <summary>No report is waiting, or another copy has the claim on it.</summary>
    NothingToSend,

    /// <summary>The settings would not save, so nothing is to be sent.</summary>
    NotSaved,
}

/// <summary>
/// The command line's offer to send the anonymous report of a run: the report is saved
/// as <c>last-run.json</c>, the person is asked, and the report goes only on a yes. Also
/// sends a report an earlier run left waiting. The settings it keeps are the ones the
/// window keeps (<see cref="AppSettings.ReportSendPending"/> and
/// <see cref="AppSettings.HasSentResultLog"/>), so either program sends what the other
/// left waiting.
/// </summary>
internal sealed class ConsoleReportOffer(
    IConsolePrompt console,
    IResultLogService resultLog,
    ISettingsService settings,
    string reportPath,
    string chartAddress,
    Func<bool> consoleClosing,
    TimeSpan controlCBound,
    TimeSpan answerBound)
{
    /// <summary>
    /// Saves <paramref name="entry"/> and asks whether to send it. Enter or Y, or this
    /// language's letter for yes, sends; N or its letter for no does not; a question
    /// mark prints what the report holds and the report itself, then asks again;
    /// anything else asks again. The end of input is no, unless the token is cancelled
    /// within the bound this offer was given for it, since Ctrl+C at the prompt can
    /// itself be read as the end of input, and a yes waits on the token for that bound too,
    /// so a Ctrl+C whose handler comes within it after the answer is read sends nothing.
    /// Nothing answered within the bound this offer was given for an answer is no, said as
    /// such. Where the report cannot be saved nothing is
    /// asked, as there is no file to name or to send. Never throws.
    /// </summary>
    public ReportOfferOutcome Offer(ResultLogEntry entry, CancellationToken token)
    {
        try
        {
            if (!resultLog.WriteAsync(entry).GetAwaiter().GetResult())
                return ReportOfferOutcome.NotOffered;

            console.WriteLine(string.Empty);
            while (true)
            {
                switch (ConsoleQuestion.Ask(
                    console, (yes, no) => string.Format(
                        entry.FollowUp is not null ? Strings.Cli_FollowUpReportPrompt : Strings.Cli_ReportPrompt,
                        reportPath, yes, no),
                    token, controlCBound, answerBound, out var answer))
                {
                    case ConsoleAnswer.Yes: return Send(waiting: false, entry.FollowUp is not null, token);
                    case ConsoleAnswer.No: return Declined();
                    case ConsoleAnswer.TimedOut:
                        console.WriteLine(Strings.Cli_ReportNoAnswer);
                        return Declined();
                    case ConsoleAnswer.Cancelled: return Cancelled();
                    case ConsoleAnswer.Other when answer == "?": ShowReport(); break;
                }
            }
        }
        catch (Exception ex)
        {
            CrashLog.TryWrite(ex);
            return ReportOfferOutcome.NotSent;
        }
    }

    /// <summary>
    /// Sends the report an earlier run left waiting, a first report or a follow-up
    /// (<see cref="IsWaiting"/>), after a line saying what is being sent. Asks nothing. Sends
    /// and prints nothing where the send could not be recorded (<see cref="CanRecordTheSend"/>).
    /// Never throws.
    /// </summary>
    public ReportOfferOutcome SendWaiting(CancellationToken token)
    {
        try
        {
            if (!settings.TryLoad(out var current) || !IsWaiting(current))
                return ReportOfferOutcome.NotOffered;
            // A report whose file is no longer there has nothing to send or to be kept.
            if (!resultLog.LastLogExists())
            {
                if (!settings.Update(s =>
                    {
                        s.ReportSendPending = false;
                        s.FollowUpSendPending = false;
                    }))
                    CrashLog.TryWrite(new InvalidOperationException(
                        "settings.json could not record that no report is waiting to be sent."));
                return ReportOfferOutcome.NotOffered;
            }
            if (!CanRecordTheSend(settings))
                return ReportOfferOutcome.NotOffered;
            console.WriteLine(Strings.Cli_ReportWaiting);
            return Send(waiting: true, followUp: false, token);
        }
        catch (Exception ex)
        {
            CrashLog.TryWrite(ex);
            return ReportOfferOutcome.NotSent;
        }
    }

    /// <summary>
    /// Whether <paramref name="current"/> says an earlier run left a report waiting to be
    /// sent: a first report, where <see cref="AppSettings.ReportSendPending"/> is set and
    /// <see cref="AppSettings.HasSentResultLog"/> is not, or a follow-up, where
    /// <see cref="AppSettings.FollowUpSendPending"/> is set. <see cref="SendWaiting"/> sends
    /// one only where this answers true and the saved report is still there.
    /// </summary>
    internal static bool IsWaiting(AppSettings current) =>
        (current.ReportSendPending && !current.HasSentResultLog) || current.FollowUpSendPending;

    /// <summary>Claims the waiting report for one send.</summary>
    internal static ReportClaim TryClaimSend(ISettingsService settings, DateTime utcNow) => ReportClaim.Claimed;

    /// <summary>
    /// Whether the settings holding a report as waiting save as they stand. A report left
    /// waiting is sent only where this answers true, since a send that could not be recorded
    /// would be made again at every start. Writes crash.log a line where they will not save.
    /// </summary>
    internal static bool CanRecordTheSend(ISettingsService settings)
    {
        if (settings.Update(_ => { })) return true;
        CrashLog.TryWrite(new InvalidOperationException(
            "settings.json could not be saved, so the report waiting to be sent was not sent."));
        return false;
    }

    /// <summary>
    /// Prints what the report holds, the panel's words with the chart named by its
    /// address, then the report as saved.
    /// </summary>
    private void ShowReport()
    {
        console.WriteLine(string.Empty);
        foreach (var line in ReportPanelText.ConsoleLines(
            string.Format(Strings.Cli_ReportChartAt, chartAddress)))
            console.WriteLine(line);
        console.WriteLine(string.Empty);
        console.WriteLine(Strings.Cli_ReportInFull);
        console.WriteLine(string.Empty);
        if (resultLog.ReadLastLogAsync().GetAwaiter().GetResult() is { } body)
            console.WriteLine(body);
        console.WriteLine(string.Empty);
    }

    private ReportOfferOutcome Declined()
    {
        console.WriteLine(Strings.Cli_ReportNotSent);
        return ReportOfferOutcome.Declined;
    }

    /// <summary>
    /// A closing console is given no line, as nobody can read it. The report stays
    /// unsent and not waiting: no yes was given.
    /// </summary>
    private ReportOfferOutcome Cancelled()
    {
        if (!consoleClosing()) console.WriteLine(Strings.Cli_ReportNotSent);
        return ReportOfferOutcome.Cancelled;
    }

    /// <summary>
    /// Records that the report is waiting, so a run that cannot send it leaves it for
    /// the next, sends the saved file, and where the server accepts it records that this
    /// account's report has gone (<see cref="FollowUpRecord.Accepted"/>).
    /// <paramref name="waiting"/> is a report an earlier run left, which is already
    /// recorded as waiting. <paramref name="followUp"/> is the follow-up, which waits under
    /// <see cref="AppSettings.FollowUpSendPending"/> instead of
    /// <see cref="AppSettings.ReportSendPending"/>.
    /// </summary>
    private ReportOfferOutcome Send(bool waiting, bool followUp, CancellationToken token)
    {
        void SetWaiting(AppSettings s, bool value)
        {
            if (followUp) s.FollowUpSendPending = value;
            else s.ReportSendPending = value;
        }

        if (!waiting && !settings.Update(s => SetWaiting(s, true)))
            CrashLog.TryWrite(new InvalidOperationException(
                "settings.json could not record that the report is waiting to be sent."));

        ResultLogSendOutcome outcome;
        string? body;
        try
        {
            body = resultLog.ReadLastLogAsync(token).GetAwaiter().GetResult();
            outcome = body is null
                ? ResultLogSendOutcome.NoLogToSend
                : resultLog.SendAsync(body, token).GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            // Ctrl+C while a yes is being sent stops it, and the report is no longer
            // waiting, so it is not sent again. Where the request had already reached the
            // server before the Ctrl+C, the server may have stored it all the same. A report
            // an earlier run left stays waiting for the next.
            if (!waiting && !settings.Update(s => SetWaiting(s, false)))
                CrashLog.TryWrite(new InvalidOperationException(
                    "settings.json could not record that the report is not waiting to be sent."));
            if (!consoleClosing()) console.WriteLine(Strings.Cli_ReportCancelledWhileSending);
            return ReportOfferOutcome.Cancelled;
        }

        if (outcome != ResultLogSendOutcome.Sent)
        {
            console.WriteLine(string.Format(Strings.Cli_ReportCouldNotBeSent, reportPath));
            return ReportOfferOutcome.NotSent;
        }

        if (!settings.Update(s => FollowUpRecord.Accepted(s, body!)))
            CrashLog.TryWrite(new InvalidOperationException(
                "The report was sent and settings.json could not record it."));
        console.WriteLine(Strings.Cli_ReportSent);
        return ReportOfferOutcome.Sent;
    }
}
