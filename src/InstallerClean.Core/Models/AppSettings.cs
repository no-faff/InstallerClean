namespace InstallerClean.Models;

/// <summary>
/// Persisted user preferences. Serialised to
/// <c>%LOCALAPPDATA%\InstallerClean\settings.json</c> by
/// <see cref="Services.ISettingsService"/>. New fields must be optional /
/// have a default so an older file deserialises cleanly into a newer
/// schema and a corrupt-file <c>.bad</c> backup is only triggered for
/// genuinely unreadable JSON, not version skew.
/// </summary>
public sealed class AppSettings
{
    /// <summary>
    /// Folder last picked for the Move-orphans operation. Empty until
    /// the first Move, and Move is offered with it empty: the command
    /// asks for a destination at the point of use and writes the
    /// choice back here.
    /// </summary>
    /// <remarks>
    /// Validation contract: the textbox accepts any string and the
    /// debounced write to settings.json never validates, so a
    /// hand-edited settings.json, or one carried in from a prior
    /// install with a since-invalidated destination, reaches the Move
    /// with nothing having checked it. The
    /// <c>IsInstallerFolderOrChild</c> / <c>IsSystemFolderOrChild</c>
    /// gates therefore run at use time: in
    /// <c>CleanupViewModel.MoveAllAsync</c>, in the CLI's
    /// <c>Program.cs</c>, and again inside <c>MoveFilesService</c>,
    /// which is the one no caller can route around.
    /// </remarks>
    public string MoveDestination { get; set; } = string.Empty;

    /// <summary>
    /// True once this account's report has been sent and accepted. The report goes
    /// from the PC's first finished card, as the card closes with its box ticked,
    /// or from a later start retrying one that did not go
    /// (<see cref="ReportSendPending"/>). The window's start check also reads it as an
    /// earlier run in this account. Nothing clears it.
    /// </summary>
    public bool HasSentResultLog { get; set; }

    /// <summary>
    /// True from the person's yes to this account's report until the report is
    /// accepted: set as the first finished card closes with its box ticked, which
    /// closing the window with the card up does too, and as the command line's
    /// question is answered yes. It is set false once the report is accepted, and
    /// where the command line's send is cancelled; a send that ends either way
    /// leaves it as it is where another copy has claimed the report since
    /// (<see cref="ReportSendClaimedUtc"/>). A start that finds it true with
    /// <see cref="HasSentResultLog"/> false sends <c>last-run.json</c>, and every
    /// later start tries again until one is accepted, each only where it can claim the
    /// report (<see cref="ReportSendClaimedUtc"/>), which takes a settings save, so that
    /// the send can be recorded. A <c>last-run.json</c> with no
    /// true beside it is never sent: a box left unticked, a question answered no, a
    /// process that crashed or was ended while its card was still up.
    /// </summary>
    public bool ReportSendPending { get; set; }

    /// <summary>
    /// The files the report this account sent had held back because a Windows Installer
    /// in-progress signal was set (its <c>scan.withheldScanSignalCount</c>), kept from the
    /// moment that report is accepted until the follow-up report is put on a card or asked
    /// for. Nought where there is none. A start that finds it above nought offers the follow-up
    /// at the next card or run that would have carried a first report, and clears it as that
    /// follow-up is put on the card or asked for, so a follow-up is offered once. Read off the
    /// body the server accepted (<see cref="Services.FollowUpRecord"/>).
    /// </summary>
    public int FollowUpEarlierHeldCount { get; set; }

    /// <summary>
    /// The <c>scan.scanSignalReason</c> label of the report <see cref="FollowUpEarlierHeldCount"/>
    /// counts the files of, set and cleared with it.
    /// </summary>
    public string? FollowUpEarlierReason { get; set; }

    /// <summary>
    /// True from the person's yes to the follow-up report until it is accepted, as
    /// <see cref="ReportSendPending"/> is for the first report: a later start sends
    /// <c>last-run.json</c> again until one send is accepted, or until the file is gone.
    /// </summary>
    public bool FollowUpSendPending { get; set; }

    /// <summary>
    /// When a copy of the app claimed the saved report to send it (UTC), or null where none
    /// has it. The window and the command line each claim a report before they send it, so a
    /// report waiting under <see cref="ReportSendPending"/> or <see cref="FollowUpSendPending"/>
    /// is sent by one of them (<see cref="Services.ConsoleReportOffer.TryClaimSend"/>). The copy
    /// that made it clears it as its send ends, a claim another copy has made since staying,
    /// and one more than a minute from the present time is taken over, so a copy that ended
    /// with the claim leaves the report to a later start.
    /// </summary>
    public DateTime? ReportSendClaimedUtc { get; set; }

    /// <summary>
    /// Whether the app asks GitHub for a newer version once per session,
    /// started at launch. Defaults to true (absent from
    /// an older settings file reads as true, so existing installs gain the
    /// check on upgrade, matching how mainstream desktop apps behave). A
    /// typical session lasts seconds, so the check races the startup scan
    /// rather than waiting behind it: any delay would routinely land the
    /// answer after the user had closed the window. The check itself stays
    /// quiet but for a newer version, which shows the notice at the top of the
    /// main window; an up-to-date result and a failure both say nothing. The off
    /// switch is the checkbox in the About window; the check reads this file as it
    /// fires, on the startup path, before there is a window to untick it
    /// from, so a change made in one session governs the next launch and
    /// every one after. It gates the automatic check only: the main
    /// window's update button checks on demand whatever this says.
    /// </summary>
    public bool AutoUpdateCheck { get; set; } = true;

    /// <summary>
    /// UI-language preference. <c>null</c> or absent means Automatic:
    /// follow the Windows display language. A non-null value is a culture
    /// name the app ships a translation for (an entry of
    /// <c>SupportedLanguages.CultureNames</c>), validated against that list
    /// at startup and otherwise ignored. Applied by <c>App.OnStartup</c> before any window
    /// loads; changing it in the bottom-bar language menu takes effect on the next launch.
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// Where the main window stood, and how big it was, when it last closed, so it opens
    /// there again. <c>null</c> or absent until the window has closed once, and the window
    /// then opens at its first-open size. Written as the window closes, read as it opens,
    /// where a value that could not be a window's place is refused and the first-open size
    /// is used.
    /// </summary>
    public WindowPlacement? MainWindowPlacement { get; set; }
}

/// <summary>
/// A window's place on the screen when it is neither minimised nor maximised, in screen
/// coordinates and device pixels, and whether it was maximised over that place.
/// </summary>
public sealed class WindowPlacement
{
    public int Left { get; set; }
    public int Top { get; set; }
    public int Right { get; set; }
    public int Bottom { get; set; }
    public bool Maximised { get; set; }
}
