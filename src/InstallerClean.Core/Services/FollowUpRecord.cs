using System.Text.Json;
using InstallerClean.Models;

namespace InstallerClean.Services;

/// <summary>
/// The follow-up report's record in <c>settings.json</c>: which report a Windows Installer
/// in-progress signal held the scan of, so that the next finished run can offer one more
/// report. The record is made from the body the server accepted, in the one step both
/// programs take when an accepted send is recorded (<see cref="Accepted"/>), and is cleared
/// as the follow-up is offered (<see cref="TryTake"/>).
/// </summary>
internal static class FollowUpRecord
{
    /// <summary>
    /// The files held back and the signal label of <paramref name="body"/> where its scan was
    /// held by a blocking signal: <c>scan.withheldScanSignalCount</c> above zero with a
    /// <c>scan.scanSignalReason</c> that names one. Null for any other body, for a body that
    /// already carries <c>followUp</c>, and for text that is not a report. Never throws.
    /// </summary>
    internal static (int HeldCount, string Reason)? From(string? body)
    {
        if (body is not { Length: > 0 }) return null;
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object || root.TryGetProperty("followUp", out _)) return null;
            if (!root.TryGetProperty("scan", out var scan) || scan.ValueKind != JsonValueKind.Object) return null;
            if (!scan.TryGetProperty("withheldScanSignalCount", out var count)
                || count.ValueKind != JsonValueKind.Number || !count.TryGetInt32(out var held) || held <= 0)
                return null;
            if (!scan.TryGetProperty("scanSignalReason", out var reason) || reason.ValueKind != JsonValueKind.String) return null;
            var label = reason.GetString();
            if (!NamesASignal(label)) return null;
            return (held, label!);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Whether <paramref name="label"/> names a signal that blocked, rather than none or no read.</summary>
    private static bool NamesASignal(string? label) =>
        label is { Length: > 0 } && label != ScanSignalReasons.None && label != ScanSignalReasons.NotAsked;

    /// <summary>
    /// Whether a Windows Installer in-progress signal held back the run that <paramref name="entry"/>
    /// reports: files of its scan (the same finding <see cref="From"/> reads off a sent body), or the
    /// batch itself, which ended because a signal would not clear. A follow-up is offered only from a
    /// run where this is false, since a held run cannot show whether the files it held could be
    /// cleaned once Windows Installer was free, and the follow-up stays due for the next run. A signal
    /// set while no file reached the age check held nothing back.
    /// </summary>
    internal static bool HeldBySignal(ResultLogEntry entry) =>
        (entry.Scan.WithheldScanSignalCount > 0 && NamesASignal(entry.Scan.ScanSignalReason))
        || entry.Operation.EndedReason == OperationEndedReasons.SignalNotClearing;

    /// <summary>Whether <paramref name="body"/> is a report carrying the <c>followUp</c> mark.</summary>
    internal static bool IsFollowUp(string? body)
    {
        if (body is not { Length: > 0 }) return false;
        try
        {
            using var doc = JsonDocument.Parse(body);
            return doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("followUp", out _);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    /// <summary>
    /// Records, in <paramref name="settings"/>, that the server accepted <paramref name="body"/>,
    /// sent under the claim made at <paramref name="claim"/>. A follow-up report ends its own
    /// wait and makes no record. A first report sets
    /// <see cref="AppSettings.HasSentResultLog"/>, ends its wait, and where a signal held its scan
    /// keeps the follow-up record, once: a first report accepted again keeps none, so its
    /// follow-up is offered once. Where another copy has claimed the report since
    /// (<see cref="ConsoleReportOffer.NoOtherClaim"/>), that copy's claim and the waits are left
    /// as they are.
    /// </summary>
    internal static void Accepted(AppSettings settings, string body, DateTime claim)
    {
        var ownsWait = ConsoleReportOffer.NoOtherClaim(settings, claim);
        // Whatever the server accepted is what last-run.json held, so with no other copy's
        // claim on it no follow-up is left waiting to be sent after it.
        if (ownsWait)
        {
            settings.FollowUpSendPending = false;
            settings.ReportSendClaimedUtc = null;
        }
        if (IsFollowUp(body)) return;
        var acceptedBefore = settings.HasSentResultLog;
        settings.HasSentResultLog = true;
        if (ownsWait) settings.ReportSendPending = false;
        if (!acceptedBefore && From(body) is { } record)
        {
            settings.FollowUpEarlierHeldCount = record.HeldCount;
            settings.FollowUpEarlierReason = record.Reason;
        }
    }

    /// <summary>Whether <paramref name="settings"/> hold a follow-up that has not been offered.</summary>
    internal static bool IsDue(AppSettings settings) =>
        settings.FollowUpEarlierHeldCount > 0 && !string.IsNullOrEmpty(settings.FollowUpEarlierReason);

    /// <summary>
    /// The mark for the follow-up that <paramref name="settings"/> are due, or null where none is.
    /// </summary>
    internal static FollowUpInfo? MarkFor(AppSettings settings) =>
        IsDue(settings)
            ? new FollowUpInfo(settings.FollowUpEarlierHeldCount, settings.FollowUpEarlierReason!)
            : null;

    /// <summary>
    /// Clears the record as the follow-up is put on a card or asked for, so it is offered once.
    /// True only where this call found the record due in settings.json as it stands and cleared
    /// it, so of two programs taking the same follow-up the second finds it gone. False where the
    /// record was gone or settings.json could not be saved. Never throws.
    /// </summary>
    internal static bool TryTake(ISettingsService settings)
    {
        var took = false;
        var saved = settings.Update(s =>
        {
            if (!IsDue(s)) return;
            s.FollowUpEarlierHeldCount = 0;
            s.FollowUpEarlierReason = null;
            took = true;
        });
        return saved && took;
    }
}
