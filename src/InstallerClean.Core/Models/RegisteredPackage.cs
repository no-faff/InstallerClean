namespace InstallerClean.Models;

/// <summary>
/// A cached installer package (.msi or .msp) some Windows Installer registration
/// names. PatchState: 0 = not a patch, 1 = applied, 2 = superseded, 4 = obsoleted.
///
/// NEARLY EVERY ROW IS KEPT, AND ONE NARROW SHAPE LEAVES FOR THE OFFER. A row is
/// offered only where Windows positively reported the patch SUPERSEDED, its own
/// <c>Uninstallable</c> positively read zero or its own record holds no
/// <c>Uninstallable</c> value, <see cref="ProductPatchSetVerdict"/>
/// came back clean across every product sharing the patch, no program the patch is for
/// that does not hold it keeps the file (<see cref="KeptForLackingProgram"/>), the file
/// is on disk and the containment guard passed it. Everything else on this record is kept, and
/// nothing here grants that verdict on its own: see
/// <see cref="Services.IFileSystemScanService"/> for where the row is read and
/// <see cref="ProductPatchSetVerdict"/> for what the flags do and do not establish.
///
/// A SUPERSEDED PATCH IS ONE WINDOWS STILL HOLDS A RECORD OF, in Microsoft's own
/// words "applied to this product instance but is superseded"
/// (learn.microsoft.com/en-us/windows/win32/msi/patch-state). THAT IS WHY THE STATE
/// IS NOT ENOUGH ON ITS OWN and never decides anything by itself. Windows holding a
/// record is exactly the condition under which uninstalling the superseding patch
/// can reach back for the cached file, so the state opens the question and the
/// per-product condition is what answers it.
///
/// <see cref="PatchState"/> SEPARATES THEM FOR REPORTING AND IS PART OF WHAT ACTS.
/// What the state says about a file that has GONE from disk is still nothing:
/// Windows opens every patch registered to a product whether or not it has been
/// superseded, so a record pointing at an absent file is the same condition
/// whichever state it carries (see <see cref="IsMissingFromDisk"/>).
///
/// RemovableWithheld and VerdictUnreadable are both live and neither is machinery
/// kept against a class coming back. VerdictUnreadable means a patch's State or
/// Uninstallable read failed, or came back empty where the pairing's verdict turns on
/// it and the patch's own record does not answer for it, so nothing was established
/// about that registration either way.
/// RemovableWithheld means a removable verdict was taken away, which is a thing that
/// happens on any scan that withholds one. Nothing may put a row carrying either flag
/// under a sentence that names a claim, because there is no claim to name.
/// </summary>
/// <param name="ProductPatchSetVerdict">
/// Whether anything on any product this registration is registered under could be
/// uninstalled and roll back onto its cached file, across the union of every source
/// that can see those products' patch sets.
///
/// SEPARATE FROM <paramref name="IsRemovable"/> BECAUSE THAT FLAG CONFLATES THREE
/// FACTS AND THIS IS ONLY ONE OF THEM. A row is removable where the state read
/// SUPERSEDED, its own <c>Uninstallable</c> positively read zero or its own record
/// holds no <c>Uninstallable</c> value, AND this verdict is clean. So a clean verdict cannot be recovered from the flag: an OBSOLETED row on
/// entirely clean products is not removable, because the rule gates on superseded, and
/// is then indistinguishable from a superseded row that failed this very condition.
/// Those two need opposite treatment where a missing file is being judged, which is
/// what this member exists for.
///
/// IT IS STAMPED FOR PATCH ROWS ONLY, meaning a state of 2 or 4, and defaults to
/// <see cref="ProductPatchSet.Unestablished"/> everywhere else. That is not a claim
/// about those other rows: it is the honest default for a question nobody asked of
/// them. Its two consumers only ever read it for a patch row, because a product's own
/// package and an applied patch can be neither offered from the registered set nor
/// called a benign absence.
///
/// DEFAULTING TO UNESTABLISHED RATHER THAN CLEAN IS LOAD-BEARING. A row nobody judged
/// must not read as a row judged safe, and every consumer treats this value's absence
/// of a positive as a reason to act cautiously: to withhold on the offer, and to raise
/// the alarm on a missing file.
/// </param>
/// <param name="WithheldOnUnreadableFile">
/// The row's removable verdict was taken away for one reason and one only: the pass
/// that reads a patch file to ask what products it declares could not read the file the
/// record names. A cause, and nothing besides. It settles nothing on its own and it is
/// not a claim that the file is absent.
///
/// IT EXISTS BECAUSE THAT ONE CAUSE CARRIES TWO MEANINGS AND THE ENUMERATION CANNOT TELL
/// THEM APART. A file that is THERE and will not give up an identity is the app unable to
/// establish something it could have established, and the withholding is a finding worth
/// acting on. A file that is NOT THERE cannot be read by anybody, so the withholding is a
/// tautology and says nothing at all about the machine. The enumeration does not decide which
/// it met: the scan stamps <paramref name="FileExists"/> once, against the same filesystem it
/// walks, and a second reading in the enumeration could disagree with that stamp. So the
/// cause is recorded here and the two meanings are separated at the one place holding both
/// facts, <c>MissingFilesReport.Affected</c>.
///
/// IT MEANS THAT WAS THE ONLY REASON, AND THE ONLY REASON IS WHAT MAKES IT READABLE. A row
/// carrying this flag carries no other withholding cause. That comes from the shape of the
/// downgrade rather than from any bookkeeping: every downgrade is one-way and the first one
/// wins, a row already withheld is skipped, and one call site sets this flag. So no earlier
/// cause can be sitting underneath it and no later one can be added on top.
///
/// AND IT IS A PROPERTY ONE PLACE MAINTAINS RATHER THAN ONE THE TYPE ENFORCES. Anything new
/// that withholds a row has to decide the same question, and getting it wrong is silent in
/// both directions: a cause joined to this one makes the flag overstate what it knows, and a
/// row withheld for something else while this flag stands makes it say an unread file was
/// the whole of it when it was not.
///
/// THE SCAN-WIDE WITHHOLDING NEITHER SETS NOR CLEARS IT. It runs after the confirmation loop
/// and only touches rows still carrying <paramref name="IsRemovable"/>, so it passes over a
/// row this flag has already taken.
/// </param>
/// <param name="WithheldOnRecordedPathUnestablished">
/// The scan-wide withholding took this row's removable verdict away on a scan where a
/// recorded path could not be settled
/// (<see cref="EnumerationCensus.AnyRecordedPathUnestablished"/>). Set by that one loop and
/// nowhere else, so a row an earlier pass had already withheld never carries it.
///
/// IT DOES NOT SAY THAT WAS THE ONLY REASON. The same loop also withholds on a scan that
/// could not check every program entry or match every cached patch file, and a row
/// withheld while both held carries this flag. What it records is that this condition held
/// when the row lost its verdict, which is what lets the opt-in report count the files this
/// condition holds back whatever else fired: see <see cref="ScanResult.SupersededRecordedPathUnestablishedCount"/>.
/// It decides nothing.
/// </param>
/// <param name="WithheldOnlyByPatchListing">
/// The scan-wide withholding that took this row's removable verdict away had no cause but one or
/// more installations whose patch list came back short and whose registry listing of their patches,
/// though it named every patch returned, could not be shown to be the whole list: which other key, if
/// any, Windows Installer reads their patch list from was not established, that key's list was not
/// read, or it named a patch the listing leaves out
/// (<see cref="Services.InstallerQueryService"/>). Set with <see cref="WithheldScanWide"/> and never
/// alone. It says which hold this was, and decides nothing.
/// </param>
/// <param name="WithheldOnlyByRecoveredListing">
/// The judging pass took this superseded row's removable verdict away on an unestablished patch
/// set, and would have found every program it judged the row against clean had each installation
/// the scan recovered by name had a patch listing shown to be the whole list
/// (<see cref="Services.InstallerQueryService"/>). Never set on a scan the scan-wide withholding
/// held. It says which hold this was, and decides nothing.
/// </param>
/// <param name="WithheldScanWide">
/// A condition on the whole machine took this row's removable verdict away. The scan-wide
/// withholding sets it on a program entry the scan could not check, a cached patch file it
/// could not match to a program it asks about, and a recorded path it could not settle. The
/// two passes that judge a patch against its products set it where the machine-wide list of patch
/// registrations cannot be used: it did not run to its end, or it listed a patch with no program
/// that walks of it did not agree on or that an installation answered for outside its own patch
/// set. They set it wherever they withhold the row for that. The pass over the product keys no installation accounts for sets it on every
/// row it withholds where such a key's patch listing was not established, or where a read of
/// the registry's product and patch records failed.
///
/// Withholding a row for a reason about that one file, a read about its patch that
/// established nothing or such a key's listing naming its patch, never sets it, and nor does
/// a downgrade on a claim. It separates the superseded files a condition on the whole
/// machine holds back from those held back for a reason about the one file, which is what
/// <see cref="ScanResult.SupersededScanWideWithheldCount"/> counts. It records where the cause
/// lies, not whether the cause bears on this file. It decides nothing.
/// </param>
/// <param name="OtherHoldNotRuledOut">
/// Something besides a superseded or obsoleted registration of a patch holds this file, or
/// may. A claim that brought no patch state named it: a product's own package record, read
/// through the API or out of the registry, a registry record of a patch the claims do not
/// name for the path, a patch registration whose State would not read, the listing of a
/// product key no installation accounts for, or a failed read of the registry records that
/// may have held such a listing. Or an installation asked about the row's patch did not
/// answer.
///
/// SUCH A CLAIM LEAVES <paramref name="PatchState"/> AS IT WAS, having none of its own to
/// bring, so the row can still read superseded. This is what tells
/// <c>MissingFilesReport.Affected</c> that the file is not shown to be held by superseded or
/// obsoleted registrations alone, and so that its absence is not shown harmless. A claim
/// that brings an applied state carries it onto the row instead, and needs no flag.
///
/// Read only where the row's state is superseded or obsoleted. It decides nothing about the
/// offer: every row it is set on is already kept.
/// </param>
/// <param name="WithheldOnUnlistedKey">
/// A product key no installation accounts for took this row's removable verdict away: its own
/// listing names the patch, or a listing was not established and may name it. Set where the
/// row still carried the verdict, so a row an earlier pass had already withheld never carries
/// it. A failed read of the registry alone takes the verdict with no key to name, and does not
/// set it.
/// </param>
/// <param name="KeptForLackingProgram">
/// A program the patch is for, which does not hold it, took this row's removable verdict
/// away, and the answer Windows Installer gave about that program
/// (<see cref="LackingProgramKeep"/>). Set where the row still carried the verdict and every
/// installation asked about the patch had answered, so a row an earlier pass had already
/// taken never carries it. A row kept on an answer Windows gave carries no
/// <paramref name="RemovableWithheld"/>; one kept because the answer was not had carries it.
/// </param>
/// <param name="RecordPublishedNowhere">
/// The registry fallback alone named this file, and every key under <c>UserData</c> that names it is a
/// program key that no installation Windows Installer lists accounts for and that no published list
/// of its account names: no program is published under it, so Windows Installer neither repairs,
/// removes nor upgrades such a program and does not open the file the key records
/// (<see cref="Services.InstallerQueryService.StandingOf"/>, which decides it). A file that has gone
/// from such a record is not one Windows Installer will look for, so
/// <c>MissingFilesReport.Affected</c> leaves it out of the missing-files warning. It decides nothing
/// else: the row is still claimed by its path and the file is still kept.
/// </param>
public record RegisteredPackage(
    string LocalPackagePath,
    string ProductName,
    string ProductCode,
    int PatchState = 0,
    bool IsRemovable = false,
    bool RemovableWithheld = false,
    bool VerdictUnreadable = false,
    ProductPatchSet ProductPatchSetVerdict = ProductPatchSet.Unestablished,
    long FileSizeBytes = 0,
    bool FileExists = true,
    bool WithheldOnUnreadableFile = false,
    bool WithheldOnRecordedPathUnestablished = false,
    bool WithheldScanWide = false,
    bool OtherHoldNotRuledOut = false,
    bool WithheldOnUnlistedKey = false,
    LackingProgramKeep KeptForLackingProgram = LackingProgramKeep.None,
    bool WithheldOnlyByPatchListing = false,
    bool WithheldOnlyByRecoveredListing = false,
    bool RecordPublishedNowhere = false)
{
    /// <summary>
    /// Windows holds a record naming this file and the file is not there. The one
    /// condition the missing-from-disk report is for, and the whole of it.
    ///
    /// SUPERSEDED AND OBSOLETED PATCHES ARE IN IT. The file having gone is not those
    /// patches' end state, because the state does not mean Windows has finished with
    /// the file. Microsoft's own Windows Installer engineer, on
    /// Microsoft's setup blog on 16 August 2008: "Windows Installer will always
    /// open every patch registered to a product whether or not it has already been
    /// obsolesced or superseded when opening a product or package handle (as long
    /// as machine state is not ignored)".
    ///
    /// WHAT A MISSING FILE THEN COSTS IS NOT ONE OUTCOME. The same post states the
    /// chain: the handle opens,
    /// the cached copy is not there, Windows goes looking for a source, and
    /// "failing to resolve the source location for the patch, Windows Installer
    /// returns error code 1635". This project then measured the other end of it. On
    /// ONE machine, Windows 11 build 26200, not reproduced anywhere else, with an
    /// applied patch's cached file moved away: the first three steps ran exactly as
    /// described and the fourth did not. The source hunt failed and the patch was
    /// ORPHANED, a silent registry repair returning 0, Windows deleting the patch
    /// registration and leaving the patch's installed files untouched at the
    /// patched version.
    ///
    /// WEIGH THAT READING FOR EXACTLY WHAT IT IS. A single machine can kill a claim
    /// and can never rescue one, so it establishes that the outcome is not always
    /// 1635 and it says nothing about what the outcome usually is. Neither may be
    /// written as THE consequence: the post is about an install that needs the
    /// patch's content and the measurement was a repair that does not, and a
    /// sentence naming either one is false of the other.
    ///
    /// SO WHAT THIS PROPERTY RESTS ON IS THE FIRST SENTENCE AND NOT THE SECOND.
    /// Windows opens the cached file whatever state the patch carries, so a
    /// registration naming a file that has gone is a record Windows will act on and
    /// cannot satisfy. That is enough to report it and no more is claimed here.
    ///
    /// KB 971187 IS CITED FOR ITS TEST AND IS NOT AN ARTICLE ABOUT THIS STATE. It is
    /// a Windows Server article whose
    /// symptom is a MISSING patch registration, whose own logged error is 1612, and
    /// whose resolution is to re-create or to delete a registration rather than to
    /// restore a file. Its test is the part that carries, and it carries with no
    /// carve-out for any patch state: "if the LocalPackage string value or
    /// referenced package is missing, the product is affected". The number and the
    /// quotation move together or neither moves, the other candidate article
    /// containing no LocalPackage text at all.
    ///
    /// SO NO SENTENCE MAY GRADE THE THREE STATES. Applied, superseded and obsoleted
    /// reach this property on the same terms, the recovery step is the same, and the
    /// only thing that can differ is what removed the file, which no surface may
    /// speak to: whatever removed it leaves an identical record. The split survives
    /// as two counts on <see cref="ScanResult"/> so the data keeps it; the copy does
    /// not.
    /// </summary>
    public bool IsMissingFromDisk => !FileExists;

    /// <summary>
    /// Windows reports this registration as a patch it has superseded (2) or
    /// obsoleted (4). Both are sub-states of applied and neither says the cached
    /// file is spare; this is a label on the record, not a verdict on the file.
    /// </summary>
    public bool IsSupersededOrObsoleted => PatchState is 2 or 4;
}
