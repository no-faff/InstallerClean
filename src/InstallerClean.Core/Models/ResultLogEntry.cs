using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;
using InstallerClean.Compatibility;
using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Models;

/// <summary>
/// The report of the PC's first run: a Move or a Delete, whether it finished, ended
/// before its last file or was cancelled having touched a file, or a scan that offered
/// nothing. Written once, as that run's card appears, to
/// <c>last-run.json</c> in <c>%LOCALAPPDATA%\InstallerClean</c>;
/// the file's contents are exactly what is POSTed when the card closes
/// with its report box ticked.
///
/// Schema is intentionally narrow. Every field is either categorical
/// or a count, apart from <see cref="ReportId"/>; no file paths, no usernames,
/// no machine identifiers, no time-of-day, nothing that could correlate two runs
/// from the same machine.
/// </summary>
/// <param name="ReportId">
/// A random GUID made when the report is made, so the receiver keeps one copy of a
/// report sent more than once. The window and the command line send the report again
/// from a later start whenever they did not see it accepted, and the server may have
/// stored it already. Every send reads <c>last-run.json</c>, so every copy carries the
/// same id. It is made from nothing on the PC and is written nowhere but the report.
/// Last in the record, so it is the report's last key.
/// </param>
public sealed record ResultLogEntry(
    int SchemaVersion,
    AppInfo App,
    string Os,
    MachineInfo Machine,
    ScanInfo Scan,
    OperationInfo Operation,
    Guid ReportId)
{
    /// <summary>
    /// Present only on the follow-up report, the one report a PC offers after a first report
    /// whose scan a Windows Installer in-progress signal held: the files that signal held back
    /// and the signal. Absent from every other report. Last in the report, after
    /// <c>reportId</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FollowUpInfo? FollowUp { get; init; }

    /// <summary>
    /// Schema 2 separates <see cref="ScanInfo.ObsoletedCount"/>
    /// (PatchState=4) from <see cref="ScanInfo.SupersededCount"/>
    /// (PatchState=2). Schema 1 envelopes lump both states under
    /// supersededCount; receivers must branch on this version before
    /// reading either field.
    ///
    /// Schema 3 adds an optional per-code count map to each error bucket,
    /// carrying the shell HRESULTs behind two delete-only categories. A
    /// schema-3 report carries those two categories and the map, or neither:
    /// without them it carries the same error categories as a Move and no
    /// <c>codes</c> field at all. Both are subtractions from an allowlisting
    /// receiver's point of view, so the version does not move for them.
    ///
    /// SCHEMA 4 IS THE FIRST BUMP THAT IS NOT A SHAPE CHANGE FOR ITS OWN SAKE.
    /// The payload carries what varies BETWEEN machines: a <c>machine</c> object of shape
    /// facts, the three terms behind the withholding rather than the one number
    /// that mixes them, the identity pass's three outcomes, the act-time
    /// re-verify's five, and the byte totals a count-shaped question cannot
    /// answer. <c>pendingReboot</c> leaves, being structurally forced on any run
    /// that could act and unvarying across every report received.
    ///
    /// A SCHEMA-4 REPORT TAKES ONE OF TWO SHAPES, on the schema-3 precedent above. In
    /// the second, six of those keys are absent: the identity pass's three scan-time
    /// outcomes, its instance-transform count, and two of the re-verify's five
    /// held-back causes. Two keys under <c>machine</c> are present in it instead,
    /// counting the products installed as a second instance of themselves and the
    /// products that would not answer that question. A KEY THAT CEASES TO BE PRODUCED
    /// IS A SUBTRACTION; A KEY WHOSE MEANING CHANGES IS NOT, which is why the
    /// missing-files split sits beside its total rather than over it.
    ///
    /// SCHEMA 5 ADDS KEYS AND TAKES NONE AWAY: the registry side's failed reads under
    /// <c>machine</c>; under <c>scan</c> the seven arms of the withholding split that
    /// schema 4 does not carry, so that from 5 the split's counts add up to
    /// <c>withheldCandidateCount</c>, the two counts of superseded rows the containment
    /// check kept back, the count of superseded rows withheld on a recorded path the scan
    /// could not settle, the count of superseded rows a condition on the whole machine held
    /// back, the count of listed programs the scan could not check, the count of
    /// installations of a program the enumeration returned that the scan found under an
    /// account or context the enumeration did not list them in, and the count of patch
    /// registrations naming a cached file that the scan could not match to a program it
    /// asks about; and under <c>operation</c> a fifth
    /// held-back cause, <c>heldBackFileNotConfirmed</c>. Under both <c>scan</c> and
    /// <c>operation</c> it adds the drives and shares the declared-product screen gave up and
    /// kept a file at, one count for each way it gives one up, the files it kept at them and
    /// the waits it made: the scan's under <c>scan</c>, and under <c>operation</c> those of
    /// the check made when Move or Delete is clicked. Under <c>app</c> it adds
    /// <c>windowsLanguage</c>, the Windows display language with no country, AND
    /// <c>app.language</c> CHANGES WHAT IT MEANS AT 5: it is the language the app was
    /// showing, one of the languages it ships, where schema 4 carries the UI culture's
    /// own tag, which on Automatic is the Windows display language with its region, or
    /// <c>invariant</c>. AND <c>scan.withheldCandidateCount</c> AND
    /// <c>scan.withheldTotalBytes</c> TAKE IN MORE FILES AT 5: from 5 the withheld list
    /// holds the files from the folder walk that the containment check kept back, which
    /// schema 4's figures leave out. AN ADDITION MOVES THE VERSION ONCE A RELEASE SENDS
    /// THE VERSION IT WOULD BE ADDED TO. From schema 4 on, the receiver holds each
    /// version to its exact set of keys and requires every count in it, so a key added
    /// to a version a release already sends could only be permitted there, never
    /// required, without rejecting every report from that release.
    ///
    /// SCHEMA 6 ADDS TWENTY-THREE KEYS UNDER <c>scan</c> AND TAKES NONE AWAY: what the
    /// declared-product screen found of the two conditions under which it holds back every
    /// installation package it would otherwise let through
    /// (<see cref="ScanInfo.SecondCopyListedCheckedCount"/> to
    /// <see cref="ScanInfo.SecondCopyUnseenByNameFileCount"/>).
    ///
    /// SCHEMA 7 ADDS ONE KEY UNDER <c>app</c> AND ONE UNDER <c>scan</c> AND TAKES NONE AWAY:
    /// <c>windowsRegion</c>, the Country or region set in Windows
    /// (<see cref="AppInfo.WindowsRegion"/>), and
    /// <c>secondCopyReleasedOpensNoPackageCount</c>, the installations the declared-product
    /// screen found with no package for Windows Installer to open
    /// (<see cref="ScanInfo.SecondCopyReleasedOpensNoPackageCount"/>).
    ///
    /// SCHEMA 8 ADDS KEYS UNDER <c>scan</c> AND RENAMES ONE. First, what the declared-product
    /// screen found of the installations recording no cached package that set the hold or would
    /// have (<see cref="ScanInfo.SecondCopyReleasedBySourcesCount"/> to
    /// <see cref="ScanInfo.SecondCopyKeepNoneRecordedSourcesNotRuledOutCount"/>): those it released
    /// because their <c>InstallProperties</c> key records none as well and every package their
    /// sources name was seen, and for each of the rest what kept it.
    /// <c>scan.secondCopyKeepNoneRecordedCount</c> AND <c>scan.secondCopyUnseenNoneRecordedCount</c>
    /// NARROW AT 8. From 8 an installation recording no cached package is counted in the first only
    /// where its <c>InstallProperties</c> key does not show it records none as well, or its sources
    /// could not all be seen, and in the second only where the key does not show it.
    /// <c>scan.secondCopyUnseenPerUserUnmanagedCount</c>,
    /// <c>scan.secondCopyUnseenSourcesGivenUpCount</c> AND
    /// <c>scan.secondCopyUnseenSourceNotRuledOutCount</c> WIDEN AT 8: from 8 they also count an
    /// installation recording no cached package whose key shows it records none, by the source
    /// step that stopped the read. After those come the keys saying why the screen kept each file
    /// counted in <c>scan.withheldDeclaredProductInstalledCount</c>, one key to a file
    /// (<see cref="ScanInfo.DeclaredInstalledIsItsCachedPackageCount"/> to
    /// <see cref="ScanInfo.DeclaredInstalledByNameCount"/>). Last come the counts of the files
    /// held because one of Windows Installer's in-progress signals was set as the scan began, and
    /// because the system clock went back or lost time while the scan read the files' times
    /// (<see cref="ScanInfo.WithheldScanSignalCount"/>, <see cref="ScanInfo.WithheldClockSetBackCount"/>).
    /// <c>scan.withheldUnderADayOldCount</c> IS <c>scan.withheldChangedSinceScanStartCount</c> FROM
    /// 8, in the same place, counting the files whose latest time is not before the scan's clock
    /// (<see cref="ScanInfo.WithheldNotBeforeTheClockCount"/>).
    ///
    /// SCHEMA 9 ADDS SEVEN KEYS UNDER <c>scan</c> AND TAKES NONE AWAY. Five split
    /// <c>scan.declaredInstalledSourcesFormNotComparedCount</c> by the form the screen met on the
    /// file's program's sources, and add up to it
    /// (<see cref="ScanInfo.DeclaredInstalledSourcesFormUrlCount"/> to
    /// <see cref="ScanInfo.DeclaredInstalledSourcesFormOtherCount"/>). Two count the running
    /// account's own per-user-unmanaged installations whose source lists the screen read, by
    /// whether every package each names was seen or left to be compared by name
    /// (<see cref="ScanInfo.DeclaredSourcesOwnPerUserReadCount"/>,
    /// <see cref="ScanInfo.DeclaredSourcesOwnPerUserKeptCount"/>).
    /// <c>scan.secondCopyKeepNoneRecordedRegistryDisagreesCount</c> NARROWS AT 9, AND
    /// <c>scan.secondCopyReleasedOpensNoPackageCount</c> AND
    /// <c>scan.secondCopyKeepNoneRecordedSourcesNotRuledOutCount</c> WIDEN. From 9 a per-machine
    /// installation recording no cached package and having no source list, whose
    /// <c>InstallProperties</c> key is there and records no cached package, is counted in the
    /// second where its <c>InstallSource</c> is none, a web address or a folder shown not to be the
    /// Installer folder, and in the third otherwise, and never in the first.
    /// <c>scan.declaredInstalledByNameCount</c>, <c>scan.secondCopyUnseenByNameFileCount</c> AND
    /// <c>scan.secondCopyReleasedBySourcesCount</c> WIDEN AT 9, AND
    /// <c>scan.declaredInstalledSourcesFormNotComparedCount</c> NARROWS. From 9 a source under a
    /// drive letter at which Windows reports no drive to the screen or on an optical or removable
    /// drive that answers that it is not ready or has no media in it, and the package the media
    /// search looks for on a source list with a media source, are compared by name as a folder on
    /// the network is, and a source used last that is a media source is compared as a folder, so a
    /// file kept for one of them is counted in the first or the second, an installation released
    /// with one in the third, and only a media package path while Windows follows a symbolic link
    /// reached through a network path in the fourth.
    ///
    /// SCHEMA 10 ADDS TWO KEYS UNDER <c>app</c> AND TAKES NONE AWAY: <c>host</c>, the program
    /// whose run the report describes (<see cref="AppInfo.Host"/>), and <c>copyKind</c>, the kind of copy
    /// of it that was running (<see cref="AppInfo.CopyKind"/>).
    ///
    /// SCHEMA 11 ADDS FIVE KEYS UNDER <c>scan</c> AND TAKES NONE AWAY: the product keys no
    /// installation the scan listed accounts for, with and without an <c>InstallProperties</c>
    /// key, the files the declared-product screen kept for keys of each kind, and the superseded
    /// files a key held back (<see cref="ScanInfo.UnlistedKeysWithInstallPropertiesCount"/> to
    /// <see cref="ScanInfo.SupersededHeldForUnlistedKeyCount"/>).
    ///
    /// SCHEMA 12 ADDS ONE KEY UNDER <c>scan</c> AND TAKES NONE AWAY: the product keys without an
    /// <c>InstallProperties</c> key one of whose source lists did not read or holds a value in a
    /// form the check does not compare
    /// (<see cref="ScanInfo.UnlistedKeysWithoutInstallPropertiesListUnreadCount"/>).
    ///
    /// SCHEMA 13 ADDS ONE KEY AT THE TOP LEVEL, TWO UNDER <c>machine</c> AND THREE UNDER
    /// <c>scan</c>, AND TAKES NONE AWAY: <c>reportId</c>, last (<see cref="ReportId"/>); the
    /// installations found by name whose patch set the scan left unestablished
    /// (<see cref="MachineInfo.RecoveredPatchSetUnestablishedCount"/>); and, last under
    /// <c>machine</c>, the failed reads of a program's own <c>Patches</c> key
    /// (<see cref="MachineInfo.ProductPatchListReadFailureCount"/>). Last under <c>scan</c>,
    /// the files kept by the package code an ordinary installation records whose cached package
    /// does not say what it declares, those kept there because their own package code would not
    /// read and they were not shown to have no Revision Number, and the installations of that
    /// kind that kept every package
    /// (<see cref="ScanInfo.DeclaredInstalledUndeclaredPackageCodeIsItCount"/> to
    /// <see cref="ScanInfo.SecondCopyKeepOrdinaryPackageCodeNotRuledOutCount"/>). A new
    /// top-level key, so the receiver deploys before a release sends it.
    ///
    /// SCHEMA 14 ADDS KEYS UNDER <c>machine</c>, <c>scan</c> AND <c>operation</c>, ADDS ONE LABEL
    /// TO <c>operation.outcome</c>, AND TAKES NONE AWAY. Under <c>machine</c>, last: the patches a
    /// program's own list names whose registration has gone, and the misnamed product keys the
    /// scan could not account for and those accounted for in the shapes that hold nothing back
    /// (<see cref="MachineInfo.PatchesListedWithoutRegistrationCount"/> to
    /// <see cref="MachineInfo.UnparseableKeyAccountedForCount"/>). Under <c>scan</c>, last:
    /// the superseded patches' files kept for a program that lacks the patch, by Windows
    /// Installer's answer, with their bytes; what the scan put back into the Installer folder and
    /// left in the app's own folder there, by reason; and the lists of installed programs whose
    /// walk stopped at an entry that is not a program code
    /// (<see cref="ScanInfo.SupersededKeptWouldApplyCount"/> to
    /// <see cref="ScanInfo.PublishedCodeAskedCount"/>); then what the age check had of the change
    /// journal, the files the journal kept and the files it let through after the clock went back
    /// (<see cref="ScanInfo.AgeCheckJournal"/> to <see cref="ScanInfo.ReleasedAfterClockStepCount"/>);
    /// then the patch lists whose walk stopped at a row that did not read
    /// (<see cref="ScanInfo.StoppedPatchListCount"/>); then the files held because the product keys no
    /// installation accounts for were not all seen and how each key was not seen
    /// (<see cref="ScanInfo.FilesHeldForKeysNotAllSeenCount"/> to
    /// <see cref="ScanInfo.UnlistedKeysNoCachedPackageInstallerFolderCount"/>); the label of the
    /// signal that held the scan (<see cref="ScanInfo.ScanSignalReason"/>); the files kept because a
    /// program's sources did not settle, a recorded package named nothing or a package code no
    /// installation shows, by place and by why they were not released, with their programs, package
    /// codes and lengths (<see cref="ScanInfo.SourcesDifferAtSourceListKeyCount"/> to
    /// <see cref="ScanInfo.UndeclaredPackageCodeRecordLessCount"/>); and the superseded files held only
    /// by a patch listing, scan-wide and then for an installation found by name, each with their bytes
    /// (<see cref="ScanInfo.SupersededHeldOnlyByPatchListingCount"/> to
    /// <see cref="ScanInfo.SupersededHeldForRecoveredListingBytes"/>); then the size of the
    /// superseded files offered (<see cref="ScanInfo.SupersededBytes"/>). Under <c>app</c>, last: the
    /// Windows build number and its update revision (<see cref="AppInfo.WindowsBuild"/> and
    /// <see cref="AppInfo.WindowsUpdateRevision"/>). Under <c>operation</c>, last: the sixth
    /// cause of a file held back, the full checks and waits of the whole batch, the batch's
    /// settles by what each look found, its put-backs, its files in use and not finished with,
    /// a Move's copies, why the batch ended, and what became of its start-up put-back task with
    /// the Windows error behind a failed one
    /// (<see cref="OperationInfo.HeldBackLackingProgram"/> to <see cref="OperationInfo.PutBackTaskError"/>),
    /// then the spare copies a Move left (<see cref="OperationInfo.SpareCopiesLeftCount"/>).
    /// A BATCH THAT ENDED BEFORE ITS LAST FILE, OR WAS CANCELLED, REPORTS FROM 14: its outcome is
    /// <c>endedEarly</c> or <c>cancelled</c>, which no earlier schema sends.
    /// <c>scan.withheldClockSetBackCount</c> NARROWS AT 14: from 14 it leaves out the files the change
    /// journal let through after the clock went back, which
    /// <see cref="ScanInfo.ReleasedAfterClockStepCount"/> counts, so the two together are what the
    /// first counted before. THESE KEYS COUNT SOMETHING OTHER THAN THEY DID AT 13, so a schema 13 report
    /// and a schema 14 one are not one series for them: <c>scan.declaredInstalledSourcesRegistryDiffersCount</c>,
    /// the five <c>scan.declaredInstalledSourcesForm*Count</c>,
    /// <c>scan.declaredInstalledSourcePackageNotRuledOutCount</c>, <c>scan.declaredInstalledSourcesGivenUpCount</c>,
    /// <c>scan.declaredInstalledUndeclaredPackageCodeIsItCount</c>,
    /// <c>scan.secondCopyKeepOrdinaryPackageCodeNotRuledOutCount</c>, <c>scan.secondCopyKeepAnotherAccountCount</c>,
    /// <c>scan.supersededScanWideWithheldCount</c>, <c>machine.unreadablePatchStateCount</c> and the
    /// <c>IOFailure</c> and <c>DestinationCollision</c> error buckets.
    ///
    /// SCHEMA 15 ADDS KEYS UNDER <c>scan</c> AND TAKES NONE AWAY: what kept each
    /// installation counted in <c>scan.secondCopyKeepNoneRecordedSourcesNotRuledOutCount</c>
    /// (<see cref="ScanInfo.SecondCopyKeepNoneRecordedSourcesAnotherAccountCount"/> to
    /// <see cref="ScanInfo.SecondCopyKeepNoneRecordedSourcesSystemsOwnListCount"/>); the
    /// installations held by name for a package code that is no GUID and those held by name for the form of
    /// a source (<see cref="ScanInfo.SecondCopyHeldByNameForUnreadablePackageCodeCount"/> and
    /// <see cref="ScanInfo.SecondCopyHeldByNameForFormCount"/>); and how the package code came back
    /// where it did not read (<see cref="ScanInfo.SecondCopyKeepPackageCodeUnansweredEmptyCount"/> to
    /// <see cref="ScanInfo.SecondCopyKeepPackageCodeUnansweredOtherErrorCount"/>); and the files let through
    /// though their program's sources did not settle (<see cref="ScanInfo.SourcesUnsettledLetThroughCount"/>).
    /// <c>scan.declaredInstalledByNameCount</c> WIDENS, taking a file kept for being named as a package of an
    /// installation whose sources did not settle, and the <c>scan.sourcesUnsettled...</c> and
    /// <c>scan.declaredInstalledSources...</c> counts NARROW by those files. While Windows follows no
    /// symbolic link reached through a network path, a source in a form not compared is held by
    /// name too, so <c>scan.declaredInstalledSourcesForm{Url,Media,Variable,Other}Count</c>,
    /// <c>scan.declaredInstalledSourcesFormNotComparedCount</c> and
    /// <c>scan.secondCopyKeepNoneRecordedSourcesFormCount</c> NARROW,
    /// <c>scan.declaredInstalledByNameCount</c> and <c>scan.secondCopyReleasedBySourcesCount</c>
    /// WIDEN, and a file named as no such package is in none of the narrowed counts.
    /// <c>scan.secondCopyReleasedOpensNoPackageCount</c>,
    /// <c>scan.secondCopyReleasedBySourcesCount</c> and the <c>scan.secondCopyKeep...</c> counts
    /// NARROW: an installation held by name for a package code that is no GUID is in none of them.
    ///
    /// SCHEMA 16 ADDS KEYS UNDER <c>operation</c> AND TAKES NONE AWAY: where a batch's start-up task was
    /// not made because of someone's permissions, which object it was, what was wrong there and whose
    /// permission it was, as three labels with no path, name or SID
    /// (<see cref="OperationInfo.PutBackTaskRefusedAt"/> to <see cref="OperationInfo.PutBackTaskRefusedFor"/>),
    /// each <c>none</c> where no task was refused for that. They sit between
    /// <see cref="OperationInfo.PutBackTaskError"/> and <see cref="OperationInfo.SpareCopiesLeftCount"/>.
    /// It also adds three keys at the end of <c>scan</c>: the files kept as an installation's lost
    /// cached copy by the product code they declare
    /// (<see cref="ScanInfo.DeclaredInstalledLostCopyByProductCodeCount"/>), the installations whose
    /// lost cached copy is kept that way (<see cref="ScanInfo.SecondCopyHeldByProductCodeForLostCopyCount"/>),
    /// and those that keep every installation package because their record does not settle which
    /// file that copy is (<see cref="ScanInfo.SecondCopyKeepNoneRecordedProductCodeMayDifferCount"/>).
    /// <c>scan.secondCopyKeepNoneRecordedCount</c> WIDENS AT 16, taking such an installation whose
    /// record does not settle which file that copy is, and <c>scan.secondCopyReleasedBySourcesCount</c>
    /// NARROWS by it; the last of the three keys is the fourth part of the first.
    /// After those come six keys for the product keys under <c>UserData</c> no installation accounts
    /// for, from <see cref="ScanInfo.UnlistedKeysPublishedNowhereWithInstallPropertiesCount"/> to
    /// <see cref="ScanInfo.UnlistedKeysCachedPackageIsAFolderCount"/>. <c>scan.unlistedKeysWithInstallPropertiesCount</c>
    /// and <c>scan.unlistedKeysWithoutInstallPropertiesCount</c> NARROW AT 16: a key published nowhere
    /// is no longer handed to the declared-product screen, and is counted in the first two of the six instead.
    ///
    /// A receiver that does not recognise a version stores the report under a
    /// lenient v&lt;n&gt;-unknown/ prefix rather than rejecting it, so a bump
    /// never loses data even if the allowlist has not caught up. THAT LENIENCE
    /// DOES NOT EXTEND TO THE TOP LEVEL: the receiver's top-level key allowlist
    /// runs for every version including the ones it cannot validate, so
    /// <c>machine</c> arriving before the receiving end knows the name is a
    /// rejected report and a user told sending failed. The receiver ships first.
    /// </summary>
    public const int CurrentSchemaVersion = 16;

    // Each factory takes windowsRegion as IWindowsRegion.Read returned it when the
    // report box was put on the card, so the report carries that reading. The host is the
    // program whose run the report describes and the copy is the kind of copy that made it.
    public static ResultLogEntry ForScanOnly(
        ScanResult scan,
        long scanDurationMs,
        string? windowsRegion,
        ReportHost host,
        AppCopyKind copy) =>
        new(
            CurrentSchemaVersion,
            AppInfo.Current(windowsRegion, host, copy),
            ResolveOs(),
            MachineInfo.From(scan),
            ScanInfo.From(scan, scanDurationMs),
            OperationInfo.ScanOnly(),
            NewReportId());

    public static ResultLogEntry ForMove(
        ScanResult scan,
        long scanDurationMs,
        MoveResult move,
        long bytesFreed,
        long operationDurationMs,
        string moveDestinationKind,
        ReverifyResult check,
        BatchCheckCounts firstCheck,
        string? windowsRegion,
        ReportHost host,
        AppCopyKind copy,
        bool destinationLost = false) =>
        new(
            CurrentSchemaVersion,
            AppInfo.Current(windowsRegion, host, copy),
            ResolveOs(),
            MachineInfo.From(scan),
            ScanInfo.From(scan, scanDurationMs),
            OperationInfo.FromMove(move, bytesFreed, operationDurationMs, moveDestinationKind, check, firstCheck,
                destinationLost),
            NewReportId());

    public static ResultLogEntry ForDelete(
        ScanResult scan,
        long scanDurationMs,
        DeleteResult delete,
        long bytesFreed,
        long operationDurationMs,
        ReverifyResult check,
        BatchCheckCounts firstCheck,
        string? windowsRegion,
        ReportHost host,
        AppCopyKind copy) =>
        new(
            CurrentSchemaVersion,
            AppInfo.Current(windowsRegion, host, copy),
            ResolveOs(),
            MachineInfo.From(scan),
            ScanInfo.From(scan, scanDurationMs),
            OperationInfo.FromDelete(delete, bytesFreed, operationDurationMs, check, firstCheck),
            NewReportId());

    /// <summary>
    /// The report of a Move or Delete whose first check never stood, so that nothing was
    /// touched: <paramref name="kind"/> is <see cref="OperationKinds.Move"/> or
    /// <see cref="OperationKinds.Delete"/>, and <paramref name="fileCount"/> the files the check
    /// was given (<see cref="OperationInfo.NotStarted"/>).
    /// </summary>
    public static ResultLogEntry ForBatchNotStarted(
        ScanResult scan,
        long scanDurationMs,
        string kind,
        string? moveDestinationKind,
        BatchCheckResult firstCheck,
        int fileCount,
        long operationDurationMs,
        string? windowsRegion,
        ReportHost host,
        AppCopyKind copy) =>
        new(
            CurrentSchemaVersion,
            AppInfo.Current(windowsRegion, host, copy),
            ResolveOs(),
            MachineInfo.From(scan),
            ScanInfo.From(scan, scanDurationMs),
            OperationInfo.NotStarted(kind, moveDestinationKind, firstCheck, fileCount, operationDurationMs),
            NewReportId());

    /// <summary>
    /// A new random GUID. The serialiser writes a Guid in its 36-character form, lower
    /// case, which is the form the receiver accepts.
    /// </summary>
    internal static Guid NewReportId() => Guid.NewGuid();

    private static string ResolveOs()
    {
        // Bucket to OS family and architecture only. The raw
        // RuntimeInformation.OSDescription string carries the Windows
        // build number (e.g. "10.0.26100"), which can narrow an
        // Insider-ring user to a population small enough to function
        // as a fingerprint. The schema's no-machine-identifier
        // contract requires a coarser shape.
        //
        // Build-number boundaries: Windows 11 starts at 22000
        // (released 2021-10-05). Earlier NT 10 builds are Windows 10.
        // The boundary holds for Windows 11 24H2 / build 26100 which
        // is also the Server 2025 build; the family label calls it
        // Windows 11 because the client population dominates and the
        // server population is a fraction of a percent of installs.
        var build = Environment.OSVersion.Version.Build;
        var family = build switch
        {
            >= 22000 => "Windows 11",
            >= 10000 => "Windows 10",
            > 0 => "Windows",
            _ => "Unknown",
        };
        return $"{family} ({FrameworkRuntimeInformation.OSArchitecture})";
    }
}

/// <summary>
/// Which build produced the report, which program made the run and which kind of copy
/// that was, which language its user was reading, which language Windows was showing them,
/// and the Country or region set in Windows.
/// </summary>
/// <param name="Language">
/// The language the app was showing for this run: one of
/// <see cref="SupportedLanguages.CultureNames"/>, as
/// <see cref="SupportedLanguages.Active"/> resolves it from
/// <see cref="Localisation.UiCulture"/>, the culture the app's strings are looked up
/// in, which is the same answer the language menu ticks. It follows a language picked
/// in the app and, on Automatic, the Windows display language resolved the way the app's
/// own strings resolve, so a display language the app has no translation for reports
/// <see cref="SupportedLanguages.Neutral"/>, the English the user saw.
///
/// It can only be one of the languages the app ships, so it cannot narrow anybody. It
/// is there because a report about a screen nobody can read in their own language is
/// a different report, and because which languages are actually used is not
/// otherwise knowable.
/// </param>
/// <param name="WindowsLanguage">
/// The language Windows shows its own interface in for this user, with any country or
/// region taken off and a script kept: <see cref="WindowsDisplayLanguage.Current"/>,
/// which also gives its two fixed labels. It is read from Windows, so a language picked
/// in the app does not change it.
///
/// BESIDE <paramref name="Language"/>, THE PAIR SAYS WHO READ THE APP IN A LANGUAGE
/// OTHER THAN THE ONE WINDOWS SHOWS: a machine showing Windows in Czech and the app in
/// English is somebody the app has no translation for. It names a language and never a
/// country.
/// </param>
/// <param name="WindowsRegion">
/// The Country or region set in Windows for the account running the app, the value
/// <see cref="IWindowsRegion.Read"/> gave when the report box was put on the card, in
/// the shape <see cref="WindowsRegionLabel.For"/> gives it: an ISO 3166-1 two-letter code,
/// a UN M.49 number, or one of two fixed labels.
/// </param>
/// <param name="Host">
/// The program whose run the report describes, as <see cref="ReportHostLabel.For"/> labels it: the
/// window or the command-line tool.
///
/// A COMMAND-LINE TOOL IN THE SETUP'S FOLDER AND THE WINDOW IN THE SAME FOLDER BOTH HAVE
/// THE SETUP'S COPY KIND, so this is what tells their reports apart.
/// </param>
/// <param name="CopyKind">
/// The kind of copy of the program that was running, as <see cref="AppCopyLabel.For"/>
/// labels <see cref="AppCopyKind"/>: the setup's, the portable download, the command
/// line's own download, Scoop's, a build from source, or a copy on a PC whose setup record
/// could not say. It names how the program came to be on the PC and
/// nothing about the PC or its user.
/// </param>
/// <param name="WindowsBuild">
/// The build number of the Windows the program ran on: the <c>CurrentBuild</c> value Windows keeps under
/// <c>HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion</c> (<see cref="WindowsVersionCheck"/>), a whole
/// number the same on every PC running that build. 22000 and above is Windows 11. Never the product name,
/// which says Windows 10 on Windows 11. Null where it does not read.
/// </param>
/// <param name="WindowsUpdateRevision">
/// The update revision, the <c>UBR</c> value beside the build: the number of the cumulative update the
/// build has had applied. Null where it does not read.
/// </param>
public sealed record AppInfo(
    string Version,
    string Language,
    string WindowsLanguage,
    string WindowsRegion,
    string Host,
    string CopyKind,
    int? WindowsBuild,
    int? WindowsUpdateRevision)
{
    /// <summary>
    /// This build and this user's languages, with <paramref name="windowsRegion"/>, a value
    /// <see cref="IWindowsRegion.Read"/> returned, and the program and the kind of copy
    /// that made the run.
    /// </summary>
    public static AppInfo Current(string? windowsRegion, ReportHost host, AppCopyKind copy)
    {
        var (build, updateRevision) = WindowsVersionCheck.NumbersOfThisPc();
        return new(Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.0.0",
            // The UI culture rather than the format culture, resolved to the
            // language whose strings were shown: a UI culture with no satellite of
            // its own, the invariant culture included, shows the neutral English.
            SupportedLanguages.Active(Localisation.UiCulture),
            WindowsDisplayLanguage.Current(),
            WindowsRegionLabel.For(windowsRegion),
            ReportHostLabel.For(host),
            AppCopyLabel.For(copy),
            build,
            updateRevision);
    }
}

/// <summary>
/// What the machine is like, as opposed to what this run did. Every field is a
/// count or a fixed label, and none of them narrows a machine to a person: the
/// shape of a Windows Installer cache is not a fingerprint, and nothing here
/// records a path, a product, a name or a time.
///
/// IT IS A TOP-LEVEL OBJECT RATHER THAN MORE KEYS UNDER <c>scan</c> because these
/// answer the same on two consecutive scans of the same machine and the run
/// figures do not, and a reader that has to keep a list of which key is which has
/// been handed the wrong structure.
///
/// It is collected because the shape of a machine's installer records varies from
/// one machine to the next, and only these reports can say how: whether short-name
/// creation is on, how many patches a machine carries, how large its cache is and
/// how its registry reads answer.
/// </summary>
/// <param name="ShortNameCreation">
/// Where the machine still generates 8dot3 short names, one of
/// <see cref="ShortNameCreationLabels"/>.
/// </param>
/// <param name="LongFileNameCount">
/// Registered cached paths whose file name is longer than eight characters before
/// the extension, so the name itself cannot be an 8dot3 short name. Read against
/// <see cref="ScanInfo.RegisteredCount"/> in the same report, which is the
/// population it is drawn from.
///
/// The census calls the same number <c>LongLeafStemCount</c>, which is the precise
/// word for the part of a name before its extension. This one is what a person
/// reads off the confirmation dialog, and it pairs with
/// <see cref="ShortNameCreation"/> two lines above: short name against long name is
/// a pair anybody can follow without knowing what a stem is.
/// </param>
/// <param name="NonStringLocalPackageCount">
/// Cached-package values, <c>LocalPackage</c> or <c>ManagedLocalPackage</c>, that were
/// there and were not a string, one per value. Every report answering zero is the
/// evidence that reading them as one is safe; a single report answering otherwise is
/// the evidence that it is not, and one such report is worth more than any number of
/// the first kind.
/// </param>
/// <param name="UnreadablePatchStateCount">
/// Patches whose State or Uninstallable read failed during the scan, or came back
/// empty where the pairing's verdict turns on it and the patch's own record was not read
/// as holding no Uninstallable value, one per product-to-patch pairing.
/// Each such pairing keeps its file, so the count says how often a machine cannot
/// answer the question, and never counts a file lost.
/// </param>
/// <param name="UnreadableVerdictPathCount">
/// The same unanswered reads counted once per cached PATH rather than once per pairing.
///
/// IT IS HERE RATHER THAN UNDER THE SCAN BECAUSE THE PAIR IS THE READING and
/// splitting them across two objects would throw that away: a machine where
/// several products' reads failed on one shared patch reports a high pairing count
/// against a single path, and a machine where the failures are spread reports the
/// two close together. Those are different faults wearing one number, and only the
/// two side by side tell them apart.
///
/// It counts REGISTRATIONS, not files on the disk: existence is not tested, unlike
/// the unclaimed-file counts under the scan. Nothing may read it as a quantity of
/// space or as files a user could go and look at.
/// </param>
/// <param name="UnparseableProductKeyCount">
/// Registry product key names that yielded no product code, so there was nothing
/// to ask Windows about. The registry says the machine has a product and nothing
/// can turn its name into a question.
///
/// A MACHINE FACT AND NOT A RUN OBSERVATION, which is what puts it here: it is
/// counted while walking every product key rather than only the ones a run
/// happened to miss, so two scans of one machine agree about it. Its sibling under
/// the scan, the unanswered count, is the opposite on both points.
/// </param>
/// <param name="ProductCount">Installed products the enumeration returned.</param>
/// <param name="RegistryProductKeyCount">
/// Product keys under Windows Installer's <c>UserData</c> key, in every account's
/// subtree: a count of the machine's products that does not come from the
/// enumeration, and that also counts a key a failed or partial uninstall left
/// behind. It sits here beside <see cref="ProductCount"/> rather than under the scan
/// because two scans of one machine agree about it.
///
/// The app derives nothing from the difference between the two. A product the
/// enumeration did not return is asked about by name where the registry names it with a
/// code: a product key under <c>UserData</c>, a list whose walk stopped at an entry that is
/// not a program code, or a published list read because a key under <c>UserData</c> in its
/// account has a name that yields no code. One found installed travels as the recovered
/// count, one Windows would not answer about as the unanswered count, and one the keyed
/// walk does not list travels in neither.
/// A key whose name yields no code travels as the unparseable count. The pair travels because
/// how far a machine's registry runs ahead of its enumeration is a fact only these
/// reports can establish.
/// </param>
/// <param name="PatchClaimCount">
/// Product-to-patch claims read, one per claim rather than per patch. With
/// <see cref="ProductCount"/> it gives the ratio that says how patch-heavy a
/// machine is.
/// </param>
/// <param name="InstanceProductCount">
/// Products installed as a second instance of themselves under an instance
/// transform. PRODUCTS, not files, and not a count of anything held back.
///
/// IT TRAVELS BECAUSE HOW OFTEN A MACHINE CARRIES SUCH A PRODUCT is a fact only these
/// reports can establish.
///
/// THE COUNT DECIDES NOTHING AND THE READING BEHIND IT IS LIVE. Each such installation,
/// and each whose InstanceType read failed, carries
/// <see cref="ListedInstallation.SecondCopyNotRuledOut"/> into the declared-product
/// screen, which compares every walk-derived installation package with the packages
/// that installation opens. A file one of them opens is kept as a package an installed
/// program opens, and where they cannot all be seen every such package is kept and
/// counted in <see cref="ScanInfo.WithheldSecondCopyUnestablishedCount"/>. The re-verification pass
/// puts the same question again between the scan and the click, and the command line
/// counts those files among the ones a run could not be certain about
/// (<c>ScanResult.UnestablishedWithheldCount</c>).
///
/// A machine fact rather than a run observation, which is what puts it in this
/// object: two scans of one machine agree about it.
/// </param>
/// <param name="InstanceTypeUnreadableCount">
/// Products whose <c>InstanceType</c> read failed, so they were neither counted
/// above nor shown to be ordinary.
///
/// IT TRAVELS SO THAT A ZERO ABOVE CANNOT BE READ AS "NO SUCH PRODUCT HERE". A
/// complete negative is a zero in both, and a zero above with a number here is a
/// machine that did not answer rather than a machine with none. A product the
/// enumeration never returned is asked only once Windows confirms it installed. One
/// Windows would not answer about travels as the unanswered count and a key whose name
/// yields no code as the unparseable count. The unanswered count withholds every superseded
/// patch and the walk-derived offer. The unparseable count withholds the walk-derived offer
/// where no published list accounts for the key, and every superseded patch but for a key
/// whose account's lists all read and name only per-machine programs, under the system
/// account, or only programs that account installed for itself, managed or not, under any
/// other, every one settled, or name nothing.
/// </param>
/// <param name="SupersededRegistrationCount">
/// Cached patch paths whose merged row Windows reports superseded: one per path however
/// many programs register the patch, whether or not the file is on the disk, counted
/// off the machine rather than off the offer. The name says registrations and the count
/// is of paths. A machine fact: two scans of one machine agree about it, where the scan
/// object's <c>supersededCount</c> answers what a run OFFERED.
///
/// THE DIFFERENCE BETWEEN THE TWO IS A MIXED SET. Several separate conditions keep a
/// superseded row off the offer, so no single cause may be stated for it.
/// </param>
/// <param name="ObsoletedRegistrationCount">
/// The same for cached patch paths whose merged row reads obsoleted, and for that class
/// this is the only figure that can ever be non-zero: they are not offered, so nothing
/// derived from the offer can see them. It answers whether a machine has one.
/// </param>
/// <param name="ProductPatchKeyCount">
/// Products whose registry patch-list key opened, from the listing the per-product
/// condition rests on. Against <see cref="ProductCount"/> it says how usual it is for
/// a product to carry one.
/// </param>
/// <param name="ProductPatchRegistrationCount">
/// Patch subkeys under those keys, one per (product, patch) registration. With the
/// count above it gives how many patches a machine's products carry.
/// </param>
/// <param name="ProductsWithRemovablePatchCount">
/// Products where at least one registered patch positively declared itself removable,
/// so a rollback there could reach for a superseded patch's cached file. THE FIGURE
/// THAT SAYS ON HOW MANY PRODUCTS THE CONDITION IS ARMED.
/// </param>
/// <param name="ProductsWithPatchSetUnestablishedCount">
/// Products whose patch set could not be established. The other half of the same
/// question and kept apart from it: one is the condition finding a reason to withhold,
/// this is the condition unable to look.
/// </param>
/// <param name="PathResolverAttemptCount">
/// Recorded paths this scan put to the final-path resolver, which from 3.0.0 is EVERY
/// value that got past the embedded-null test and the expansion.
///
/// READ THE FIVE BELOW AGAINST IT OR NOT AT ALL. Five zeros are five clean answers on
/// a machine that asked, and nothing at all on a machine with no registrations to ask
/// about. This is the only thing separating those two readings.
///
/// ITS MEANING CHANGED IN 3.0.0 AND THE OLD ONE IS WORTH KNOWING, because a receiver
/// comparing across that boundary is comparing two different quantities. Until then
/// the resolver was asked only for a value carrying a long-path or NT object prefix or
/// an 8dot3 alias, so this counted flagged spellings as well as attempts. It counts
/// attempts alone now, and <see cref="PathFlaggedSpellingCount"/> carries the other
/// half.
/// </param>
/// <param name="PathResolverNotAPathCount">
/// Of those, refused outright as not a path.
/// </param>
/// <param name="PathResolverNoAncestorCount">
/// Of those, with no existing component up to the root: an unattached drive, an
/// unmapped share, a detached virtual disk.
/// </param>
/// <param name="PathResolverOpenRefusedCount">
/// Of those, where an ancestor existed and no handle could be opened on it, most often
/// an ACL.
/// </param>
/// <param name="PathResolverNoFinalNameCount">
/// Of those, where an opened handle yielded an empty final name.
/// </param>
/// <param name="PathResolverFaultedCount">
/// Of those, where the attempt threw rather than answering. The resolved count is not
/// sent: it is the attempts less these five, and a stored copy could disagree with its
/// own parts.
///
/// THESE FIVE ARE SENT APART AND ACTED ON TOGETHER. All five withhold alike, and the
/// split is here as five numbers a receiver can read separately rather than as one
/// figure folding them together.
/// See <see cref="PathResolverRefusedCount"/>.
/// </param>
/// <param name="PathNormalisationRefusedAtExpansionCount">
/// Recorded values this scan could not turn into a path at all, refused while expanding
/// an environment variable. It and the three refusal counts below add up to
/// <see cref="PathNormalisationRefusedCount"/>.
///
/// THE FOUR ARE ONE POPULATION SPLIT BY CAUSE AND MUST NOT BE DESCRIBED AS ONE. A
/// sentence naming any single cause is false of the other three members; the only
/// thing true of every member is that the recorded value could not be turned into a
/// path.
/// </param>
/// <param name="PathNormalisationRefusedAtPrefixStripCount">
/// Recorded values this scan could not turn into a path, refused while taking a prefix
/// off or preparing the resolver's ask.
/// </param>
/// <param name="PathNormalisationRefusedAtFullPathCount">
/// Recorded values this scan could not turn into a path, refused by the full-path call:
/// one of nothing but spaces, a length past the API's limit.
/// </param>
/// <param name="PathFlaggedSpellingCount">
/// Recorded values carrying a spelling only the filesystem can settle: an 8dot3 alias,
/// or a prefix the strip left on for want of a drive root.
///
/// NOT AN OUTCOME AND NOT A FAULT. Every other count in this group says what happened
/// to a value; this says what the value looked like. A flagged spelling that resolves
/// is the mechanism working. What a figure above zero says is that this machine holds
/// the spellings the resolution exists for.
/// </param>
/// <param name="PathNormalisationRefusedAtEmbeddedNullCount">
/// Recorded values this scan could not turn into a path, refused for carrying an
/// embedded null, which no path can carry. The member that fires on Windows, and the
/// reason it is asked for separately: the expansion cuts such a value at the null and
/// returns without throwing, so this count, taken before it, is where the condition
/// shows.
///
/// LAST IN THE LIST AND FIRST IN THE METHOD. These are positional parameters and all
/// four are <c>int</c>, so a member inserted among the others would re-point every
/// argument after it with nothing in the build to say so.
/// </param>
/// <param name="RegistrationIdentityAttemptCount">
/// Recorded paths this scan asked the filesystem to identify, so that a registration
/// written in a spelling the folder walk never produces is still matched to its file.
///
/// READ THE FIVE BELOW AGAINST IT OR NOT AT ALL, on the same rule as the resolver's
/// attempts count. The comparison is skipped where the walk found no candidates and
/// where the records hold no registrations, and five zeros from a machine that never
/// asked are indistinguishable on the wire from five clean answers.
/// </param>
/// <param name="RegistrationIdentityNamesNothingCount">
/// Of those, the ones with no file at the path: a registration whose cached file has
/// already gone.
///
/// IT IS THE ONE FAILURE HERE THAT IS NOT A FAILURE OF THE MACHINE, and it is
/// deliberately outside <see cref="RegistrationIdentityRefusedCount"/>. Such a
/// registration claims none of the walked files, so nothing was given up by not
/// identifying it, and a machine reporting a high figure here is a machine that has
/// uninstalled things rather than one with anything wrong.
/// </param>
/// <param name="RegistrationIdentityNotAPathCount">
/// Of those, the ones with no string to open at all. Neither side of this comparison
/// produces such a value, so a figure above zero is a case the code does not expect.
/// </param>
/// <param name="RegistrationIdentityOpenRefusedCount">
/// Of those, where something is at the path and no handle could be opened on it.
/// </param>
/// <param name="RegistrationIdentityUnavailableCount">
/// Of those, where the handle opened and the filesystem would not give the file's id.
/// A volume or a Windows build that does not answer that information class gives this
/// for every registration whose file is there, and takes the whole walk-derived offer
/// with it.
/// </param>
/// <param name="RegistrationIdentityFaultedCount">
/// Of those, where the attempt threw rather than answering.
/// </param>
/// <param name="CandidateIdentityAttemptCount">
/// Walked files this scan asked the filesystem to identify, one per candidate the
/// registration side left an identity to compare against. Zero where no registration
/// yielded one, which is ordinary on a machine with nothing to compare.
/// </param>
/// <param name="CandidateIdentityNamesNothingCount">
/// Of those, the ones that were no longer there: a file that went between the walk
/// and this read. Outside the refused total for the same reason as its opposite
/// number, a file that is not there being one no registration's identity could have
/// matched either.
/// </param>
/// <param name="CandidateIdentityNotAPathCount">
/// Of those, the ones with no string to open. Unreachable, as above.
/// </param>
/// <param name="CandidateIdentityOpenRefusedCount">
/// Of those, where the file is there and no handle could be opened on it. A candidate
/// has already had a handle opened on it once, by the containment guard, so this is a
/// race or a volume that answers one call and not the other.
/// </param>
/// <param name="CandidateIdentityUnavailableCount">
/// Of those, where the handle opened and the filesystem would not name the file.
/// </param>
/// <param name="CandidateIdentityFaultedCount">
/// Of those, where the attempt threw.
///
/// SUCCESSFUL READS ARE NOT SENT ON EITHER SIDE. They are the attempts less the five,
/// and a stored copy could disagree with its own parts.
///
/// APPENDED, LIKE EVERY GROUP BEFORE THEM, for the reason the embedded-null note
/// above gives: these are positional <c>int</c> parameters and an insertion re-points
/// every argument after it with nothing in the build to say so.
/// </param>
/// <param name="RegistryKeyReadFailureCount">
/// Reads of Windows Installer's own registry records, under its <c>UserData</c> key,
/// that failed: a read that threw, whether of that key, of one account's products or
/// patches, or of one product's or patch's entry, and a package path value that was
/// there and was not a string.
/// <see cref="NonStringLocalPackageCount"/> is that last kind, so it is a part of this
/// figure and the reads that threw are this less that.
///
/// LESS THE FAILED READS OF A PROGRAM'S OWN <c>Patches</c> KEY, A KEY THAT RECORDS NO
/// CACHED FILE, IT IS ONE OF THE TWO TERMS OF THE CHECK THAT REFUSES A SCAN OUTRIGHT, the other
/// being the scan object's <c>unreadableProductCount</c>. With both above zero the scan
/// stops before it produces a result, so a report carrying this and
/// <c>unreadableProductCount</c> above zero carries only such failed reads. With the
/// product enumeration whole, that check passes whatever this says.
///
/// Appended after the identity groups for the reason given above.
/// </param>
/// <param name="RecoveredPatchSetUnestablishedCount">
/// Installations the recovery found by name whose patch set the scan left unestablished on
/// Windows Installer's own answers, each holding its product's superseded patches back
/// (<see cref="EnumerationCensus.RecoveredPatchSetUnestablishedCount"/>). Apart from
/// <see cref="ProductsWithPatchSetUnestablishedCount"/>, which counts the registry's own
/// reading. Appended after the registry's read failures.
/// </param>
/// <param name="ProductPatchListReadFailureCount">
/// The part of <see cref="RegistryKeyReadFailureCount"/> that is a program's own
/// <c>Patches</c> key failing to read, one per key
/// (<see cref="EnumerationCensus.ProductPatchListReadFailures"/>). Such a failure leaves the
/// program's patch set unestablished, so it holds back every superseded patch. That key
/// records no cached file, so these failures neither hold back the files no record names
/// nor stop the scan. Appended after the recovered count.
/// </param>
/// <param name="PatchesListedWithoutRegistrationCount">
/// Patches a program's own patch list names whose registration has gone, one for each program
/// and patch (<see cref="EnumerationCensus.PatchesListedWithoutRegistrationCount"/>). It counts
/// those pairings, not files: such a pairing names no cached file. Appended last, with the two
/// below.
/// </param>
/// <param name="UnparseableProductKeyUnreachableCount">
/// The part of <see cref="UnparseableProductKeyCount"/> that its account's published lists of
/// programs do not account for: the lists could not all be read, a name in them is not a program
/// code, a code they name has no installation found in that account, or its own answer did not
/// settle (<see cref="EnumerationCensus.UnparseableProductKeysUnreachable"/>). One count for every
/// reason.
/// </param>
/// <param name="UnparseableKeyAccountedForCount">
/// The part of <see cref="UnparseableProductKeyCount"/> whose account's published lists all read
/// and name nothing or, every one settled, only programs installed for the whole
/// machine, under the system account, or only programs that account installed for itself,
/// managed or not, under any other (<see cref="EnumerationCensus.UnparseableKeysAccountedFor"/>). These hold nothing back. It
/// is at most <see cref="UnparseableProductKeyCount"/> less
/// <see cref="UnparseableProductKeyUnreachableCount"/>.
/// </param>
public sealed record MachineInfo(
    string ShortNameCreation,
    int LongFileNameCount,
    int NonStringLocalPackageCount,
    int UnreadablePatchStateCount,
    int UnreadableVerdictPathCount,
    int UnparseableProductKeyCount,
    int ProductCount,
    int RegistryProductKeyCount,
    int PatchClaimCount,
    int InstanceProductCount,
    int InstanceTypeUnreadableCount,
    int SupersededRegistrationCount,
    int ObsoletedRegistrationCount,
    int ProductPatchKeyCount,
    int ProductPatchRegistrationCount,
    int ProductsWithRemovablePatchCount,
    int ProductsWithPatchSetUnestablishedCount,
    int PathResolverAttemptCount,
    int PathResolverNotAPathCount,
    int PathResolverNoAncestorCount,
    int PathResolverOpenRefusedCount,
    int PathResolverNoFinalNameCount,
    int PathResolverFaultedCount,
    int PathNormalisationRefusedAtExpansionCount,
    int PathNormalisationRefusedAtPrefixStripCount,
    int PathNormalisationRefusedAtFullPathCount,
    int PathNormalisationRefusedAtEmbeddedNullCount,
    int PathFlaggedSpellingCount,
    int RegistrationIdentityAttemptCount,
    int RegistrationIdentityNamesNothingCount,
    int RegistrationIdentityNotAPathCount,
    int RegistrationIdentityOpenRefusedCount,
    int RegistrationIdentityUnavailableCount,
    int RegistrationIdentityFaultedCount,
    int CandidateIdentityAttemptCount,
    int CandidateIdentityNamesNothingCount,
    int CandidateIdentityNotAPathCount,
    int CandidateIdentityOpenRefusedCount,
    int CandidateIdentityUnavailableCount,
    int CandidateIdentityFaultedCount,
    int RegistryKeyReadFailureCount,
    int RecoveredPatchSetUnestablishedCount,
    int ProductPatchListReadFailureCount,
    int PatchesListedWithoutRegistrationCount,
    int UnparseableProductKeyUnreachableCount,
    int UnparseableKeyAccountedForCount)
{
    public static MachineInfo From(ScanResult scan) =>
        new(
            scan.ShortNameCreation,
            scan.Census.LongLeafStemCount,
            scan.Census.NonStringLocalPackageValues,
            scan.Census.UnreadablePatchStates,
            scan.Census.UnreadableVerdictPaths,
            scan.Census.UnparseableProductKeyNames,
            scan.Census.ProductCount,
            scan.Census.RegistryProductKeys,
            scan.Census.PatchClaimCount,
            scan.Census.InstanceProductCount,
            scan.Census.InstanceTypeUnreadableCount,
            scan.SupersededRegistrationCount,
            scan.ObsoletedRegistrationCount,
            scan.Census.ProductPatchKeyCount,
            scan.Census.ProductPatchRegistrationCount,
            scan.Census.ProductsWithRemovablePatchCount,
            scan.Census.ProductsWithPatchSetUnestablishedCount,
            scan.Census.PathResolverAttemptCount,
            scan.Census.PathResolverNotAPathCount,
            scan.Census.PathResolverNoAncestorCount,
            scan.Census.PathResolverOpenRefusedCount,
            scan.Census.PathResolverNoFinalNameCount,
            scan.Census.PathResolverFaultedCount,
            scan.Census.PathNormalisationRefusedAtExpansionCount,
            scan.Census.PathNormalisationRefusedAtPrefixStripCount,
            scan.Census.PathNormalisationRefusedAtFullPathCount,
            scan.Census.PathNormalisationRefusedAtEmbeddedNullCount,
            scan.Census.PathFlaggedSpellingCount,
            // The two identity tallies, and they come off the SCAN rather than off
            // the census: the census is what the enumeration measured about the
            // machine's records, and these are what the scan measured about its
            // files.
            scan.RegistrationIdentityReads.AttemptCount,
            scan.RegistrationIdentityReads.NamesNothingCount,
            scan.RegistrationIdentityReads.NotAPathCount,
            scan.RegistrationIdentityReads.OpenRefusedCount,
            scan.RegistrationIdentityReads.IdentityUnavailableCount,
            scan.RegistrationIdentityReads.FaultedCount,
            scan.CandidateIdentityReads.AttemptCount,
            scan.CandidateIdentityReads.NamesNothingCount,
            scan.CandidateIdentityReads.NotAPathCount,
            scan.CandidateIdentityReads.OpenRefusedCount,
            scan.CandidateIdentityReads.IdentityUnavailableCount,
            scan.CandidateIdentityReads.FaultedCount,
            scan.Census.RegistryKeyReadFailures,
            scan.Census.RecoveredPatchSetUnestablishedCount,
            scan.Census.ProductPatchListReadFailures,
            scan.Census.PatchesListedWithoutRegistrationCount,
            scan.Census.UnparseableProductKeysUnreachable,
            scan.Census.UnparseableKeysAccountedFor);

    /// <summary>
    /// Every recorded value this scan could not turn into a path, whatever refused
    /// it: the sum of the four above.
    ///
    /// DERIVED RATHER THAN PASSED IN, and that is the whole of why it is down here
    /// instead of among the parameters. As a parameter it could be constructed
    /// disagreeing with its own parts, and a total that contradicts its breakdown
    /// inside one object is the failure that no reader of the payload could
    /// possibly diagnose. It is serialised like any other property, so the receiver
    /// sees it as a key beside them.
    ///
    /// IT IS THE ONLY MEMBER OF THIS GROUP A SENTENCE MAY BE BUILT ON, the four
    /// parts being four different facts about a machine. What it means is that the
    /// recorded path could not be turned into a path at all, so the claim is kept in
    /// the raw spelling Windows gave and matches nothing the folder walk produces.
    /// None of the four steps it counts refuses a value for anything it finds on disk,
    /// so no missing file, missing drive or permission produces it. The cached file it
    /// names is withheld with the rest of the walk-derived offer, which is what this
    /// figure says about the machine it came from.
    /// </summary>
    public int PathNormalisationRefusedCount =>
        PathNormalisationRefusedAtExpansionCount
        + PathNormalisationRefusedAtPrefixStripCount
        + PathNormalisationRefusedAtFullPathCount
        + PathNormalisationRefusedAtEmbeddedNullCount;

    /// <summary>
    /// Recorded values the final-path resolver was asked about and did not resolve,
    /// whichever way it failed: the sum of the five resolver outcomes. Derived here
    /// for the same reason as the total above, so it cannot be sent disagreeing with
    /// its own parts.
    ///
    /// A SECOND POPULATION BESIDE THAT TOTAL AND NEVER A PART OF IT. Those are values
    /// that could not be turned into a path at all; these are values that ARE paths
    /// and whose spelling the filesystem would not settle. One value can appear in
    /// both, so the two must not be added and the sum called a count of anything.
    ///
    /// AND THE APPLICATION ACTS ON IT, on the same rule as the other total: above
    /// zero on either, the scan withholds its whole walk-derived offer rather than
    /// name a file it cannot say is spare. So a report carrying a figure here is a
    /// report from a machine that was offered nothing from the folder walk.
    ///
    /// THE ONLY SENTENCE TRUE OF EVERY MEMBER is that the resolver was asked and did
    /// not answer. The five parts are five different facts about a machine and a
    /// sentence naming any one of them is false of the other four.
    /// </summary>
    public int PathResolverRefusedCount =>
        PathResolverNotAPathCount
        + PathResolverNoAncestorCount
        + PathResolverOpenRefusedCount
        + PathResolverNoFinalNameCount
        + PathResolverFaultedCount;

    /// <summary>
    /// Recorded paths the filesystem would not identify, whichever way the read
    /// failed. Derived here for the same reason as the two totals above, so it
    /// cannot be sent disagreeing with its own parts.
    ///
    /// A THIRD POPULATION AND NEVER PART OF EITHER OTHER TOTAL. Those two are about
    /// what Windows wrote down: a value that could not be turned into a path, and a
    /// path whose spelling the filesystem would not settle. This one is about the
    /// file: the path was settled and the file at the end of it could not be named.
    ///
    /// A MIXED SET, SO NOTHING MAY STATE A CAUSE FOR IT. The only thing true of every
    /// member is that the reader was asked which file a path names and did not say.
    /// The count of paths naming no file at all is outside it and is where an
    /// ordinary machine's failures go.
    ///
    /// AND THE APPLICATION ACTS ON IT. Above zero, the scan withheld its whole
    /// walk-derived offer, on the same rule as the other two totals: rather than name
    /// a file it cannot say is spare. So a report carrying a figure here is a report
    /// from a machine that was offered nothing from the folder walk.
    /// </summary>
    public int RegistrationIdentityRefusedCount =>
        RegistrationIdentityNotAPathCount
        + RegistrationIdentityOpenRefusedCount
        + RegistrationIdentityUnavailableCount
        + RegistrationIdentityFaultedCount;

    /// <summary>
    /// The same over the other side of that comparison, and the application acts on
    /// it DIFFERENTLY, which is the one thing to know before reading the two
    /// together.
    ///
    /// A registration nobody could identify might name any walked file, so the whole
    /// offer goes. A candidate nobody could identify is one file, every other
    /// candidate having been compared by a read that answered, so this figure is a
    /// count of files kept back one at a time and the offer around them stands.
    /// </summary>
    public int CandidateIdentityRefusedCount =>
        CandidateIdentityNotAPathCount
        + CandidateIdentityOpenRefusedCount
        + CandidateIdentityUnavailableCount
        + CandidateIdentityFaultedCount;
}

/// <summary>
/// What the scan found. Counts and byte totals only.
/// </summary>
/// <param name="RegisteredBytes">
/// Total size of the registered files that are really on disk, and
/// <paramref name="RemovableBytes"/> the same for the files being offered.
///
/// THESE TWO ARE THE STRONGEST FIELDS IN THE SCHEMA: the question they answer is
/// whether somebody can tell, before running anything, that they probably have
/// something to reclaim. If the tell exists it is in bytes, since a count of
/// registered files says nothing about how large they are.
/// </param>
/// <param name="MissingNeededCount">
/// The half of <paramref name="MissingFromDiskCount"/> whose absence this scan could
/// not establish to be harmless, which is not the same as the half carrying no
/// superseded or obsoleted state. It is filled from
/// <see cref="ScanResult.MissingAffectedCount"/>, whose own remarks state the
/// conjunction in full and are the one place it is written down; a second copy here
/// would drift from it. It sits BESIDE the total rather than replacing it: the total
/// is read by the public chart with no version gate, and replacing it would split a
/// live series. The other half falls out by subtraction.
///
/// THE NAME SAYS "NEEDED", THE COUNT DOES NOT MEAN IT, AND THE WIRE SHAPE IS HELD
/// ANYWAY. What lands here is an absence this scan could not establish to be
/// harmless, which is a fact about what the scan managed to read rather than a
/// finding that anything wants the file back: a rise in this figure can as easily be
/// a run that read less. The two halves are registrations naming a file that is not
/// there, and they ARE graded, positively and narrowly, both hosts printing the graded
/// half rather than the total. The patch STATE does not grade them, Windows opening
/// every registered patch's cached file whether superseded or not, so the state is one
/// conjunct of three and settles nothing on its own.
///
/// REPORTS FROM v2.3.0 AND EARLIER COUNT A DIFFERENT POPULATION, SO A SERIES CROSSING
/// 3.0.0 IS NOT COMPARABLE. Those builds excluded every patch a scan called removable
/// and every one whose verdict it had withheld; from 3.0.0 only rows meeting that
/// whole conjunction are excluded. The key keeps its name because a receiver reads
/// it by that name.
/// </param>
/// <param name="WithheldPatchCount">
/// Superseded files a scan would have offered and did not, on one condition rather
/// than several: the scan could not establish something the offer needs. That covers a
/// read that established nothing, a scan unable to check every program entry in Windows
/// Installer's records or to match every cached patch file to a program it asks, a
/// product whose patch set could not be established at all, and a recorded path the
/// scan could not settle. The report counts the files a condition on the whole machine
/// held back in <c>supersededScanWideWithheldCount</c>, and of those the ones the scan-wide
/// withholding took while a recorded path was unsettled in
/// <c>supersededRecordedPathUnestablishedCount</c>. Reports from
/// builds that offered no registered file carry it as zero.
/// Obsoleted files are not in it: they are not withheld, they are simply not
/// offered, and they have their own count.
///
/// A PRODUCT HOLDING A PATCH THAT COULD BE UNINSTALLED AND ROLL BACK ONTO THE FILE IS
/// NOT IN IT. That row is downgraded with
/// withheld FALSE, the scan having positively established a live claim rather than
/// having failed to establish anything, so it never reaches this count. Stated here
/// because this is a wire contract and the receiver cannot see the predicate.
/// </param>
/// <param name="UnreadableProductCount">
/// Products whose records came back short. An exact per-product tally.
/// </param>
/// <param name="SkippedProductRowCount">
/// Rows the product walk passed without reading. This code always sends zero: a row
/// the walk cannot read ends it, and the scan then either settles the list that row
/// sits in by name or refuses, and a refused scan sends no report.
/// Counted inside <paramref name="UnreadableProductCount"/> as well.
/// </param>
/// <param name="UnclaimedProductFileCount">
/// Product registrations naming a cached file that is not shown to be gone (a file that
/// could not be read counts as there) and that the enumeration never claimed.
/// </param>
/// <param name="RecoveredProductCount">
/// Installations of products the registry named with a code (the sources are on
/// <see cref="MachineInfo.RegistryProductKeyCount"/>), this enumeration never returned, and
/// a keyed ask then found installed: each one named and confirmed, not inferred from two
/// totals. Installations the same ask found of a product the enumeration did return are
/// <paramref name="RecoveredEnumeratedInstallationCount"/>.
///
/// A non-zero reading is a machine whose enumeration came back short of a product
/// that is installed. It withholds nothing: the products behind it were asked
/// about rather than guessed at.
///
/// UNDER THE SCAN AND NOT THE MACHINE because it exists only where a run came back
/// short, so two scans of one machine need not agree about it.
/// </param>
/// <param name="UnansweredProductCount">
/// Products the registry named with a code (the sources are on
/// <see cref="MachineInfo.RegistryProductKeyCount"/>), this enumeration never returned, and
/// Windows would then not say were installed or not. A question that was put and got no answer,
/// which holds back every superseded patch and the whole walk-derived offer,
/// because nothing about an enumeration's completeness follows from silence.
///
/// NOT THE MACHINE OBJECT'S UNPARSEABLE COUNT, and the two may never be added
/// together under one name outside the withholding total: Windows was never asked
/// about those, so a sentence about what Windows would not say is false of every
/// one of them.
/// </param>
/// <param name="UnclaimedPatchFileCount">
/// The same for patch registrations. A patch entry names no product, so it
/// establishes only that at least one product went unreached.
///
/// A tally. The part of it that withholds is
/// <paramref name="UnattributedPatchFileCount"/>.
///
/// The machine object's two product headcounts are inputs to nothing the app derives:
/// their difference cannot tell a truncated enumeration from ordinary registry residue,
/// and the products behind it are asked about by name instead. They travel because how
/// far a real machine's registry runs ahead of its enumeration is a fact only these
/// reports can establish.
/// </param>
/// <param name="WithheldCandidateCount">
/// Files the folder walk found, that no registration's recorded path claimed, and
/// that this scan then declined to offer. <c>ScanResult.WithheldFiles</c>, which is
/// the list the Details window shows and the main window's left-alone line counts.
///
/// IT IS NOT <paramref name="WithheldPatchCount"/> AND THE TWO COUNT DIFFERENT
/// POPULATIONS. That one is superseded registrations the scan would have offered and
/// did not; this one never came from the registered set at all. A third figure,
/// <c>ScanResult.RegisteredWithheldCount</c>, is different again and travels as
/// <paramref name="RegisteredWithheldCount"/> below. Nothing may add any two of them.
///
/// IT IS HOW MUCH THE APP'S OWN WITHHOLDING HOLDS BACK ON A MACHINE, AND NOTHING ELSE
/// ON THE WIRE ANSWERS THAT. It is the figure that says whether a machine got nothing
/// because its folder was clean or because the scan could not settle it.
///
/// NO CAUSE TRAVELS WITH THIS FIGURE AND NONE MAY BE ATTACHED TO IT. Separate decisions
/// put files on that list and they are different facts about a machine; a sentence naming
/// any one of them would be false of the others. The counts of the split below are where
/// those decisions are counted apart, one finding each, and they are read apart for the
/// same reason. They are the scan's whole split of the list
/// (<c>WithholdingSplit.Total</c>), taken off the same result as this figure, so they add
/// up to it.
/// </param>
/// <param name="WithheldTotalBytes">
/// The bytes of the files behind <paramref name="WithheldCandidateCount"/>, summed
/// off the same list so the count sent and the size sent cannot come apart.
///
/// IT IS THE QUESTION A COUNT CANNOT ANSWER: forty megabytes and forty gigabytes are
/// the same file count. Several conditions withhold, and a count alone cannot say how
/// much any of them holds back. The window's finished screen prints a size beside the
/// count it gives, and so does the command line's sentence about files held back from
/// the folder walk, each the size of the files that sentence counts rather than this
/// whole-list figure, so a person at the machine can see how much was held back.
///
/// NO CAUSE TRAVELS WITH IT, on the same rule as the count it belongs to. It is a
/// long rather than an int because a byte total over a whole cache folder is not
/// bounded by anything an int holds.
/// </param>
/// <param name="RegisteredWithheldCount">
/// Registered rows whose removable verdict was taken away because a read established
/// nothing, whether or not the file is still on the disk:
/// <c>ScanResult.RegisteredWithheldCount</c>, which is a member of the three-way
/// partition of the rows the scan kept.
///
/// A THIRD POPULATION AND NOT A RESTATEMENT OF EITHER OF THE OTHERS.
/// <paramref name="WithheldPatchCount"/> answers what the withholding COST, so it
/// counts only the rows whose file is there; this is a member of a three-way
/// partition of the kept list, which lists a row whose file has gone like any other.
/// <paramref name="WithheldCandidateCount"/> never came from the registered set at
/// all. The two withheld registration figures agree on a machine whose cache is
/// intact and differ by exactly the rows something else has already removed, which is
/// a fact about that machine and is why both travel.
///
/// NO CAUSE TRAVELS WITH IT EITHER. Six separate findings take a removable verdict
/// away and they are different facts about a machine, so a sentence naming one would
/// be false of the rows the others put in the count.
/// </param>
/// <param name="WithheldIdentityUnestablishedCount">
/// Candidates kept back one at a time because the filesystem would not say which file
/// the candidate's own path names: at the identity comparison, or at the
/// declared-product screen when it came to compare the candidate with the packages or
/// copies the records name, where a candidate found gone is counted too:
/// <c>ScanResult.WithheldBy.IdentityUnestablishedCount</c>. The first of the counts that
/// split <paramref name="WithheldCandidateCount"/>.
///
/// IT IS NOT <c>machine</c>'S CANDIDATE-SIDE REFUSAL TOTAL. That total counts the
/// identity comparison's refusals, which are the candidates that comparison kept, so
/// this count less that total is the candidates the screen kept on its own read.
/// </param>
/// <param name="WithheldWholesaleCount">
/// Candidates kept back in one go on a fact about the machine rather than about any
/// file: the whole walk-derived offer (<c>ScanResult.WithheldBy.WholesaleCount</c>).
///
/// NO CAUSE TRAVELS WITH IT. Several named conditions reach that branch
/// (<c>WithholdingLeg</c>) and any combination of them can be true at once, so nothing
/// may say which one held a machine's offer back.
/// </param>
/// <param name="WithheldDeclaredProductInstalledCount">
/// Candidates the declared-product screen kept back because Windows still holds a
/// record of the product the file itself declares it belongs to, and some
/// installation of that product opens a package, its cached copy or its original at
/// a source, that the screen could not show is another file; or because an
/// installation the scan could not rule out as a second copy of a program opens the
/// file as its package; or because the file carries the package code an ordinary
/// installation records whose cached package does not say what product it declares, or
/// its own package code would not read where there is such an installation; or because it
/// declares the product code of an installation whose lost cached copy it can be:
/// <c>ScanResult.WithheldBy.DeclaredProductInstalledCount</c>. The keys from
/// <paramref name="DeclaredInstalledIsItsCachedPackageCount"/> to
/// <paramref name="DeclaredInstalledByNameCount"/>, with
/// <paramref name="DeclaredInstalledUndeclaredPackageCodeIsItCount"/>,
/// <paramref name="DeclaredInstalledUndeclaredPackageCodeUnreadCount"/> and
/// <paramref name="DeclaredInstalledLostCopyByProductCodeCount"/>, split it by why the screen kept
/// each file.
/// </param>
/// <param name="WithheldDeclaredProductUnestablishedCount">
/// Candidates the same screen kept back having settled nothing about them:
/// <c>ScanResult.WithheldBy.DeclaredProductUnestablishedCount</c>.
///
/// IT IS A DIFFERENT FINDING FROM THE ONE ABOVE IT AND THE TWO MUST NOT BE ADDED. That
/// one starts from a positive answer that the product is installed; this one is a
/// question that went unanswered, and it covers two different inabilities under one
/// name deliberately. A total over the pair would state a cause true of neither.
/// </param>
/// <param name="WithheldScreenUnansweredCount">
/// Candidates kept back because the screen answered a different number of files than it
/// was handed, so no verdict in it could be attached to any file:
/// <c>ScanResult.WithheldBy.ScreenUnansweredCount</c>.
///
/// A THIRD FACT AND NOT A MEMBER OF EITHER SCREEN OUTCOME ABOVE. Those two are verdicts
/// the screen reached about a file; this is the screen having reached none, and filing
/// it under either would state a cause that was never established.
/// </param>
/// <param name="WithheldNotBeforeTheClockCount">
/// Candidates the age check kept back because the latest of their times is not before
/// the scan's clock, or the volume's change journal holds a record for the file written
/// after the journal was read just before the clock, Windows Installer's in-progress
/// signals having read clear just after it: <c>ScanResult.WithheldBy.NotBeforeTheClockCount</c>. A time equal to the clock is
/// among them. The count that keeps the window's all-clear off
/// (<c>ScanResult.UnsettledHeldBackCount</c>) takes them in, and both hosts give them a line
/// of their own. They are among the files left alone.
///
/// SERIALISED AS <c>withheldChangedSinceScanStartCount</c>. The member keeps the name of
/// the arm it carries, as every arm's member here does: the test that walks the split's
/// arms into this record finds each member by that name.
/// </param>
/// <param name="WithheldAgeUnestablishedCount">
/// Candidates the age check kept back because their times were not established:
/// <c>ScanResult.WithheldBy.AgeUnestablishedCount</c>. Both hosts count them among the
/// files left alone.
///
/// A DIFFERENT FINDING FROM THE ONE ABOVE AND THE TWO MUST NOT BE ADDED. Where that one
/// counts files for their times, the scan read the times; this counts files whose times it
/// could not read or place, and a total over the pair would say the files were changed
/// around the scan when some of them were never shown to be.
/// </param>
/// <param name="WithheldDeclaredPatchRegisteredCount">
/// Patch copies the declared-product screen kept back because Windows holds a
/// registration of the patch each declares, and for at least one registration the screen
/// could not show that the cached copy it records is a different file:
/// <c>ScanResult.WithheldBy.DeclaredPatchRegisteredCount</c>.
/// Neither the count that keeps the window's all-clear off
/// (<c>ScanResult.UnsettledHeldBackCount</c>) nor the command line's held-back Application log
/// entries count them, as neither counts the files
/// <paramref name="WithheldDeclaredProductInstalledCount"/> counts.
/// </param>
/// <param name="WithheldDeclaredPatchUnestablishedCount">
/// Patch copies the same screen kept back without settling them: the copy yielded no
/// patch code and target products to ask about, or the registrations of the patch it
/// declares could not all be found:
/// <c>ScanResult.WithheldBy.DeclaredPatchUnestablishedCount</c>. Both
/// hosts count them among the files left alone.
///
/// NOT TO BE ADDED TO THE ONE ABOVE, for the reason given at the product half's pair.
///
/// THESE FOUR ARE APPENDED AFTER THE OTHER FIVE, in the order the split declares them,
/// because the members here are positional <c>int</c> parameters and an insertion would
/// re-point every argument after it with nothing in the build to say so.
/// </param>
/// <param name="WithheldContainmentRefusedCount">
/// Files from the folder walk that the containment check refused, each being a reparse
/// point or resolving somewhere other than directly in the folder:
/// <c>ScanResult.WithheldBy.ContainmentRefusedCount</c>. Both hosts count them among the
/// files left alone.
///
/// APPENDED AFTER THE NINE ABOVE, with the three members after it, for the reason the
/// four before it were.
/// </param>
/// <param name="WithheldContainmentUnestablishedCount">
/// Files from the folder walk that the containment check could not answer for, their
/// attributes or the location they resolve to not reading, or the Installer folder's own
/// location not being established, so that where they resolve could not be compared with
/// it: <c>ScanResult.WithheldBy.ContainmentUnestablishedCount</c>. Counted and left
/// unnamed as the one above is.
///
/// NOT TO BE ADDED TO THE ONE ABOVE. That one is a finding about the file and this one
/// the check failing to answer, and a total over the pair would say the files were
/// reparse points or lay elsewhere when some of them were never shown to be.
/// </param>
/// <param name="SupersededContainmentRefusedCount">
/// Superseded rows whose file is on disk, that carried a removable verdict to the offer,
/// and that the containment check then refused:
/// <c>ScanResult.SupersededContainmentRefusedCount</c>. They stay among the registered
/// files, so <paramref name="RegisteredCount"/> has them, and both hosts count them among
/// the superseded files held back.
///
/// IT IS NOT <paramref name="WithheldPatchCount"/>, which counts superseded rows on disk
/// whose removable verdict was taken away. These rows kept theirs, and the two travel
/// apart because they are different findings.
/// </param>
/// <param name="SupersededContainmentUnestablishedCount">
/// The same rows where the containment check could not answer:
/// <c>ScanResult.SupersededContainmentUnestablishedCount</c>. Not to be added to the one
/// above, for the reason given at the folder walk's pair.
/// </param>
/// <param name="SupersededRecordedPathUnestablishedCount">
/// Superseded files the scan withheld on a recorded path it could not settle: rows the
/// enumeration's scan-wide withholding took while that condition held, whose file is on
/// disk (<c>ScanResult.SupersededRecordedPathUnestablishedCount</c>).
///
/// A SUB-COUNT OF <paramref name="WithheldPatchCount"/>, never added to it. It counts a
/// row whether or not the scan also failed to account for every installed product,
/// which withholds the same rows, so it answers how many files this one condition holds
/// back, and <paramref name="WithheldPatchCount"/> less this is not a count of any other
/// condition. A row an earlier check had already withheld is not in it.
/// </param>
/// <param name="UnsettledEnumeratedProductCount">
/// Program codes the enumeration returned that the scan could not check: an installation
/// whose records came back short where the registry does not hold, under that
/// installation's own account, what the failed read would have returned, or a code whose
/// own keyed answer did not settle and whose registry entry names a cached file the
/// enumeration never claimed and that is not shown to be gone. One per code. Every installation whose
/// records came back short is in <c>UnreadableProductCount</c> whatever the registry
/// holds.
///
/// WITH <paramref name="UnansweredProductCount"/> AND THE MACHINE OBJECT'S UNPARSEABLE KEY
/// COUNT IT IS THE WHOLE OF THE FIGURE THE APPLICATION-LOG NOTICE CARRIES, and the three
/// never overlap, so their sum is that figure exactly. The sum is not sent.
///
/// THESE FOUR ARE APPENDED LAST, for the reason the members before them were.
/// </param>
/// <param name="RecoveredEnumeratedInstallationCount">
/// Installations of a product the enumeration returned, found by the keyed ask for that
/// product under an account or context the enumeration did not list them in. Each is
/// asked every question an enumerated installation is, and withholds nothing by being
/// found.
/// </param>
/// <param name="UnattributedPatchFileCount">
/// Patch registrations naming a cached file the enumeration never claimed that is on the
/// disk, whose key name yields no code or whose code no registry listing of a product the
/// scan asks by name records it as holding. One per registration. Any above zero
/// withholds every superseded patch. A count of registrations, never added to a count of
/// products.
/// </param>
/// <param name="SupersededScanWideWithheldCount">
/// Superseded files a condition on the whole machine held back, whose file is on disk
/// (<c>ScanResult.SupersededScanWideWithheldCount</c>): a program entry the scan could not
/// check, a cached patch file it could not match to a program it asks about, a recorded
/// path it could not settle, a machine-wide list of patch registrations that did not
/// run to its end, a product key no installation accounts for whose patch listing was not
/// established, or a failed read of Windows Installer's records in the registry.
///
/// A SUB-COUNT OF <paramref name="WithheldPatchCount"/>, never added to it. The rest of
/// that count is files withheld for a reason about that one file, a read about its patch
/// that established nothing or a product key no installation accounts for whose patch
/// listing names its patch, so the two tell a hold on the whole machine from a hold on one
/// file.
/// <paramref name="SupersededRecordedPathUnestablishedCount"/> is a sub-count of this.
/// </param>
/// <param name="WithheldSecondCopyUnestablishedCount">
/// Candidates the declared-product screen kept back because an installation the scan
/// could not rule out as a second copy of a program opens packages that could not all
/// be seen, or because an installation's cached package did not say which product it
/// declares, its own record did not show it to be an ordinary installation, and it is not
/// shown to have no package for Windows Installer to open, or because an ordinary
/// installation's cached package did not say which product it declares, the package code
/// its record holds did not read as a GUID both through Windows Installer and from the
/// registry, and its sources could not be ruled out:
/// <c>ScanResult.WithheldBy.SecondCopyUnestablishedCount</c>. One of the counts that
/// split <paramref name="WithheldCandidateCount"/>, appended after the members before it
/// for the reason they were.
///
/// NEVER ADDED TO <paramref name="WithheldDeclaredProductUnestablishedCount"/>. That one
/// is about the product a file declares; this is about another installation on the
/// machine.
/// </param>
/// <param name="SourcesGivenUpStoppedCount">
/// Drives or shares, or paths of another form, that the declared-product screen gave up in
/// this scan and kept at least one file at, where the person stopped waiting for it
/// (<see cref="SourceRootGiveUpRoute.StoppedWaiting"/>). The first of the counts, one for
/// each way the screen gives one up, read off
/// <see cref="ScanResult.SourceRootsGivenUpKeepingFiles"/>. A drive or share given up with
/// no file kept at it is in none of them, having changed nothing the scan decided.
///
/// COUNTS ONLY. No drive's or share's name travels in this report.
/// </param>
/// <param name="SourcesGivenUpNoAnswerCount">
/// The same, where a read there did not answer within the screen's time limit
/// (<see cref="SourceRootGiveUpRoute.NoAnswer"/>).
/// </param>
/// <param name="SourcesGivenUpSlowFailureCount">
/// The same, where a package read there answered false only after a long wait
/// (<see cref="SourceRootGiveUpRoute.SlowFailure"/>).
/// </param>
/// <param name="SourcesGivenUpFailedReadsCount">
/// The same, where the package reads there that answered false took more time between them
/// than the screen allows (<see cref="SourceRootGiveUpRoute.FailedReadsAddUp"/>).
/// </param>
/// <param name="SourcesGivenUpReadTimeCount">
/// The same, where all the reads there took more time between them than the screen allows
/// one drive or share, whatever each answered (<see cref="SourceRootGiveUpRoute.ReadsAddUp"/>).
///
/// EACH DRIVE OR SHARE IS IN ONE OF THEM. Where the read that gave it up met more than one
/// way, it takes the one <see cref="SourceRootGiveUpRoute"/> declares first, which is the
/// order of these keys, so their sum is how many drives and shares the scan gave up and kept
/// a file at. The sum is not sent.
/// </param>
/// <param name="FilesKeptForSourcesGivenUpCount">
/// Files the screen kept in this scan whose check stopped at a read it refused for a drive
/// or share it gave up (<see cref="SourceRootGivenUp.FilesKept"/>, which says which reads
/// those are), summed over the drives and shares the counts above count. A check stops at
/// the first thing that keeps its file, so this says where the check stopped, never that the
/// drive or share alone kept the file.
///
/// A COUNT OF FILES ON THE WITHHELD LIST, NEVER AN ARM OF ITS SPLIT AND NEVER ADDED TO IT.
/// Every file it counts is counted in the split under the screen's own verdict.
/// </param>
/// <param name="SourceWaitsShownCount">
/// How many waits the screen made in this scan, each a read still waiting after about a
/// second, for which a host showing the waits put its waiting line up
/// (<see cref="ScanResult.SourceWaitCount"/>). Every wait is counted, whether or not its
/// drive or share was then given up.
/// </param>
/// <param name="SecondCopyListedCheckedCount">
/// The listed installations whose cached package the declared-product screen looked for in
/// this scan (<see cref="CachedPackageCensus.ListedChecked"/>): every one, once, where an
/// installation package reached that step, and none where none did. Off
/// <see cref="ScanResult.CachedPackageCensus"/>, as is every key after it.
///
/// THEY ARE APPENDED LAST, for the reason the members before them were. Counts
/// of installations and of files, and nothing naming one.
/// </param>
/// <param name="SecondCopyKeepPathUnreadableCount">
/// Installations that set the hold counted in
/// <paramref name="WithheldSecondCopyUnestablishedCount"/> whose own record did not show an
/// ordinary installation: their cached package did not say which product it declares, and
/// they are not shown to have no package for Windows Installer to open, nor, where they record
/// none, in their <c>InstallProperties</c> key as well, to open only packages their sources name
/// that the screen saw.
/// Counted where the screen reads them, before any file's verdict, so they are counted
/// whether or not any file was then held back for them. This one counts those for which
/// Windows gave no answer about the cached package's path: a read that failed, or an answer
/// that it does not know the product in that account and context.
///
/// THE FIVE KEYS FROM THIS ONE SAY WHAT EACH SUCH INSTALLATION'S CACHED PACKAGE GAVE, AND
/// THE THREE AFTER THEM WHY ITS RECORD DID NOT SETTLE IT. Each installation is in one of
/// each, so the five and the three add up to the same figure, which is not sent.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedCount">
/// The same installations, where the installation records no cached package, and its
/// <c>InstallProperties</c> key does not show it records none as well, or a source it names could
/// not be ruled out, or no source holds a package shown to be its own and its record does not
/// settle which file its lost cached copy is.
/// </param>
/// <param name="SecondCopyKeepNotThereCount">
/// The same, where the cached package's path names no file that is there.
/// </param>
/// <param name="SecondCopyKeepWouldNotReadCount">
/// The same, where the cached package would not give up its product code: it would not open,
/// or its <c>Property</c> table or the value would not read.
/// </param>
/// <param name="SecondCopyKeepNoProductCodeCount">
/// The same, where the cached package read and declares no product code, or one that is not a
/// well-formed GUID, or reads as a patch.
/// </param>
/// <param name="SecondCopyKeepAnotherAccountCount">
/// The same installations, where the installation's record was not read: it is recorded under
/// the local system's account, or per-user unmanaged and not shown to belong to the account
/// the app runs as, or managed under a name that is not an account.
/// </param>
/// <param name="SecondCopyKeepPackageCodeUnansweredCount">
/// The same, where the record's <c>PackageCode</c> did not read as a value.
/// </param>
/// <param name="SecondCopyKeepInstanceTypeNotOrdinaryCount">
/// The same, where <c>PackageCode</c> read and <c>InstanceType</c> did not read as an
/// ordinary installation.
/// </param>
/// <param name="SecondCopyKeepPerMachineCount">
/// The same installations, where the installation is per-machine. Every one in
/// <paramref name="SecondCopyKeepAnotherAccountCount"/> is per-user.
/// </param>
/// <param name="SecondCopyReleasedOrdinaryCount">
/// Installations whose cached package did not say which product it declares and whose own
/// record shows an ordinary installation, so they do not set the hold, except those counted in
/// <paramref name="SecondCopyKeepOrdinaryPackageCodeNotRuledOutCount"/>, which are in no other count
/// of the installations setting it. One with no package
/// for Windows Installer to open is counted in
/// <paramref name="SecondCopyReleasedOpensNoPackageCount"/> instead, and its record is not
/// read.
/// </param>
/// <param name="SecondCopyUnruledCheckedCount">
/// The listed installations not ruled out as a second copy of a program whose packages the
/// screen looked for, the one it stopped at included. None where an installation sets the
/// hold, which the screen then does not look further than, or where no installation package
/// the answer about its own product lets through reached that step.
///
/// THE NINE KEYS AFTER THIS ONE SAY WHICH STEP STOPPED THE READ, at the first such
/// installation whose packages could not all be seen, which holds back every installation
/// package the screen would otherwise let through. At most one of them is 1 and the rest 0.
/// Counted where the read is made, before any file's verdict.
/// </param>
/// <param name="SecondCopyUnseenPathUnreadableCount">
/// Windows gave no answer about the cached package's path, as for
/// <paramref name="SecondCopyKeepPathUnreadableCount"/>.
/// </param>
/// <param name="SecondCopyUnseenNoneRecordedCount">
/// The installation records no cached package, and its <c>InstallProperties</c> key does not show
/// it records none as well. One whose key shows it, and whose sources stopped the read, is counted
/// in the key for the source step that stopped it.
/// </param>
/// <param name="SecondCopyUnseenNotThereCount">The cached package's path names no file that is there.</param>
/// <param name="SecondCopyUnseenWouldNotIdentifyCount">
/// The cached package's volume and file ID would not read.
/// </param>
/// <param name="SecondCopyUnseenWouldNotReadCount">
/// The cached package would not give up its product code, as for
/// <paramref name="SecondCopyKeepWouldNotReadCount"/>.
/// </param>
/// <param name="SecondCopyUnseenNoProductCodeCount">
/// The cached package declares no product code, or one that is not a well-formed GUID, or
/// reads as a patch.
/// </param>
/// <param name="SecondCopyUnseenPerUserUnmanagedCount">
/// The installation is in another account's per-user unmanaged context, whose source list is not
/// read.
/// </param>
/// <param name="SecondCopyUnseenSourcesGivenUpCount">
/// A package in a folder its sources name was refused for a drive or share given up for the
/// scan.
/// </param>
/// <param name="SecondCopyUnseenSourceNotRuledOutCount">
/// Its sources could not be ruled out for any other reason
/// (<see cref="CachedPackageCensus.UnseenSourceNotRuledOut"/>).
/// </param>
/// <param name="SecondCopyUnseenPerMachineCount">
/// 1 where the installation the read stopped at is per-machine, and 0 where it is per-user or
/// the read did not stop.
/// </param>
/// <param name="SecondCopyUnseenByNameFileCount">
/// Files held back because a package compared by name (in a folder on the network, under a drive
/// letter at which Windows reports no drive, on an optical or removable drive that answers that it
/// is not ready or has no media in it, or looked for by the media search), which the sources of an
/// installation not ruled out as a second copy name, or those of an installation recording no
/// cached package whose record does not show an ordinary installation, and which the file could be
/// by its name, could not be ruled out. Each is also counted in
/// <paramref name="WithheldSecondCopyUnestablishedCount"/>.
/// </param>
/// <param name="SecondCopyReleasedOpensNoPackageCount">
/// Installations which do not set the hold because Windows Installer has no package to open
/// for them, whatever their own record shows: per machine, recording no cached package, with no
/// source list, by the API's answer and in the registry alike, and with no
/// <c>InstallProperties</c> key, or one recording no cached package whose <c>InstallSource</c> is
/// none, a web address or a folder shown not to be the Installer folder
/// (<see cref="CachedPackageCensus.ReleasedOpensNoPackage"/>). One held by name for a package code
/// that is no GUID is counted in <paramref name="SecondCopyHeldByNameForUnreadablePackageCodeCount"/> instead.
/// Each is also counted in
/// <paramref name="SecondCopyListedCheckedCount"/>, and in none of the keys from
/// <paramref name="SecondCopyKeepPathUnreadableCount"/> to
/// <paramref name="SecondCopyReleasedOrdinaryCount"/>. Counted where the screen reads them,
/// before any file's verdict.
/// </param>
/// <param name="SecondCopyReleasedBySourcesCount">
/// Installations recording no cached package, with a package to open and a record that does not
/// show an ordinary installation, which do not set the hold because their <c>InstallProperties</c>
/// key records none as well and every package their sources name was seen or left to be compared
/// by name (<see cref="CachedPackageCensus.ReleasedBySources"/>). Every installation package
/// the screen would otherwise let through is compared with those packages instead. Each is also
/// counted in <paramref name="SecondCopyListedCheckedCount"/>, and in none of the keys from
/// <paramref name="SecondCopyKeepPathUnreadableCount"/> to
/// <paramref name="SecondCopyReleasedOrdinaryCount"/> nor in
/// <paramref name="SecondCopyReleasedOpensNoPackageCount"/>. Counted where the screen reads them,
/// before any file's verdict.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedOtherAnswerCount">
/// Of the installations in <paramref name="SecondCopyKeepNoneRecordedCount"/>, those per machine
/// for which Windows Installer answered the question of the installation's package name, asked of
/// its source list, with an error other than <c>ERROR_BAD_CONFIGURATION</c>, whichever of its
/// <c>InstallProperties</c> key and its sources then kept it
/// (<see cref="CachedPackageCensus.KeptNoneRecordedOtherAnswer"/>).
///
/// THE THREE KEYS FROM THIS ONE, WITH <paramref name="SecondCopyKeepNoneRecordedProductCodeMayDifferCount"/>,
/// SAY WHAT KEPT EACH INSTALLATION IN <paramref name="SecondCopyKeepNoneRecordedCount"/>, and they
/// add up to it.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedRegistryDisagreesCount">
/// The same, not counted in <paramref name="SecondCopyKeepNoneRecordedOtherAnswerCount"/>, where
/// the registry does not agree with Windows Installer: the installation's <c>InstallProperties</c>
/// key holds a cached package, or, per machine where Windows Installer answered
/// <c>ERROR_BAD_CONFIGURATION</c>, its <c>SourceList</c> key is there; or a key could not be read.
/// Per user as well as per machine.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesNotRuledOutCount">
/// The rest of them: per user, or per machine where Windows Installer answered with the package
/// name, and in each case, the <c>InstallProperties</c> key recording none as well, a source the
/// screen could not rule out, another account's per-user unmanaged installation and a drive or
/// share given up for the scan included; or per machine with no source list, where the
/// <c>InstallSource</c> the key records could not be ruled out as the Installer folder.
/// </param>
/// <param name="DeclaredInstalledIsItsCachedPackageCount">
/// Of the files in <paramref name="WithheldDeclaredProductInstalledCount"/>, those that open as the
/// cached package an installation of their own program records, under another path
/// (<see cref="DeclaredProductInstalledCauses.IsItsCachedPackage"/>).
///
/// THE KEYS FROM THIS ONE TO <paramref name="DeclaredInstalledByNameCount"/>, WITH
/// <paramref name="DeclaredInstalledUndeclaredPackageCodeIsItCount"/>,
/// <paramref name="DeclaredInstalledUndeclaredPackageCodeUnreadCount"/> AND
/// <paramref name="DeclaredInstalledLostCopyByProductCodeCount"/>, SAY WHY THE SCREEN KEPT
/// EACH FILE IN <paramref name="WithheldDeclaredProductInstalledCount"/>, one key for each file, and
/// they add up to it (<see cref="Services.DeclaredProductInstalledCause"/>). Those to
/// <paramref name="DeclaredInstalledIsAtAnotherInstallationsSourcesCount"/> are files that are a
/// package an installation opens. Those from <paramref name="DeclaredInstalledPathUnreadableCount"/>
/// to <paramref name="DeclaredInstalledSourcePackageNotRuledOutCount"/> are files whose own
/// program's packages could not all be seen, every file declaring that program counted under the
/// step that stopped the read at its first installation that could not be seen. The rest are
/// counted for the file itself, after its program's packages were seen.
/// </param>
/// <param name="DeclaredInstalledIsAtItsSourcesCount">
/// Those that open as the package at a source of one of their own program's installations
/// (<see cref="DeclaredProductInstalledCauses.IsAtItsSources"/>).
/// </param>
/// <param name="DeclaredInstalledIsAnotherCachedPackageCount">
/// Those that open as the cached package of an installation not ruled out as a second copy of a
/// program (<see cref="DeclaredProductInstalledCauses.IsAnotherCachedPackage"/>).
/// </param>
/// <param name="DeclaredInstalledIsAtAnotherInstallationsSourcesCount">
/// Those that open as the package at a source of an installation not ruled out as a second copy, or
/// of one recording no cached package that its sources released
/// (<see cref="DeclaredProductInstalledCauses.IsAtAnotherInstallationsSources"/>).
/// </param>
/// <param name="DeclaredInstalledPathUnreadableCount">
/// Those whose program has an installation whose cached package's path would not read
/// (<see cref="DeclaredProductInstalledCauses.PathUnreadable"/>).
/// </param>
/// <param name="DeclaredInstalledNoneRecordedRegistryDisagreesCount">
/// Those whose program has an installation recording no cached package whose
/// <c>InstallProperties</c> key holds one, would not read, or has a path that would not make
/// (<see cref="DeclaredProductInstalledCauses.NoneRecordedRegistryDisagrees"/>).
/// </param>
/// <param name="DeclaredInstalledNotThereUnestablishedCount">
/// Those whose program has an installation whose cached package's path names no file that is
/// there, a folder included, and is not shown to name nothing, or whose installation is another
/// account's per user and unmanaged
/// (<see cref="DeclaredProductInstalledCauses.NotThereUnestablished"/>).
/// </param>
/// <param name="DeclaredInstalledMissingPackageCodeUnreadCount">
/// Those whose program has an installation whose cached package's path is shown to name nothing,
/// where the package code the installation records was not read: through the API or from the
/// registry it does not read or is not a GUID, the two differ, or the installation is another
/// account's (<see cref="DeclaredProductInstalledCauses.MissingPackageCodeUnread"/>).
/// </param>
/// <param name="DeclaredInstalledWouldNotIdentifyCount">
/// Those whose program has an installation whose cached package's volume and file ID would not
/// read (<see cref="DeclaredProductInstalledCauses.WouldNotIdentify"/>).
/// </param>
/// <param name="DeclaredInstalledWouldNotReadCount">
/// Those whose program has an installation whose cached package would not give up its product code
/// (<see cref="DeclaredProductInstalledCauses.WouldNotRead"/>).
/// </param>
/// <param name="DeclaredInstalledNotThisProductCount">
/// Those whose program has an installation whose cached package declares no product code, another
/// product's or a patch (<see cref="DeclaredProductInstalledCauses.NotThisProduct"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesPerUserUnmanagedCount">
/// Those whose program has another account's per-user unmanaged installation, whose source list
/// is not read, and which, where it records no cached package, has an <c>InstallProperties</c>
/// key recording none as well (<see cref="DeclaredProductInstalledCauses.SourcesPerUserUnmanaged"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesGivenUpCount">
/// Those whose program has an installation with a package at a source, read for every file
/// declaring the program, under a drive or share the screen gave up, or an installation recording
/// no cached package and having no source list whose <c>InstallSource</c> folder is under one
/// (<see cref="DeclaredProductInstalledCauses.SourcesGivenUp"/>). Each is also one of the files in
/// <paramref name="FilesKeptForSourcesGivenUpCount"/>, which counts files of other keys as well.
/// </param>
/// <param name="DeclaredInstalledSourcesWouldNotReadCount">
/// Those whose program has an installation whose package name, source list, a property of the list,
/// a registry key holding them or <c>InstallSource</c> would not read
/// (<see cref="DeclaredProductInstalledCauses.SourcesWouldNotRead"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesRegistryDiffersCount">
/// Those whose program has an installation whose registry holds no <c>SourceList</c> key where
/// Windows Installer answers the package name, no <c>InstallProperties</c> key where its recorded
/// package code does not read, or an <c>InstallSource</c> otherwise than Windows Installer answers it
/// where it has no source list (<see cref="DeclaredProductInstalledCauses.SourcesRegistryDiffers"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesFormNotComparedCount">
/// Those whose program has an installation whose sources hold something the screen does not
/// compare: a URL other than an http or https address, a media package path while Windows follows
/// a symbolic link reached through a network path, a variable, a form not compared, or a source
/// used last that is neither a network or media folder nor an http or https address
/// (<see cref="DeclaredProductInstalledCauses.SourcesFormNotCompared"/>). The sum of
/// <see cref="DeclaredInstalledSourcesFormUrlCount"/> to
/// <see cref="DeclaredInstalledSourcesFormOtherCount"/>.
/// </param>
/// <param name="DeclaredInstalledSourcePackageNotRuledOutCount">
/// Those whose program has an installation with a package at a source that would not identify,
/// where it was not shown to be on another volume than the Installer folder, or could be a file
/// directly in the Installer folder, or an installation with no source list whose folder it was
/// installed from could be the Installer folder itself
/// (<see cref="DeclaredProductInstalledCauses.SourcePackageNotRuledOut"/>).
/// </param>
/// <param name="DeclaredInstalledMissingSparePackageCodeUnreadCount">
/// Those whose program has an installation whose cached package names nothing, where the file's
/// own package code would not read and the file was not shown to have no Revision Number
/// (<see cref="DeclaredProductInstalledCauses.MissingSparePackageCodeUnread"/>).
/// </param>
/// <param name="DeclaredInstalledMissingSpareIsItCount">
/// Those carrying the package code an installation of their program records whose cached package
/// names nothing (<see cref="DeclaredProductInstalledCauses.MissingSpareIsIt"/>).
/// </param>
/// <param name="DeclaredInstalledByNameCount">
/// Those a package compared by name, at a source of their own program, could be by their name,
/// where that package could not be ruled out: one in a folder on the network, one under a drive
/// letter at which Windows reports no drive to the screen or on an optical or removable drive that
/// answers that it is not ready or has no media in it, or the package the media search looks for,
/// one under a drive or share the screen gave up among them; and those that could be named as a
/// package of an installation whose sources did not settle
/// (<see cref="DeclaredProductInstalledCauses.ByName"/>).
/// </param>
/// <param name="WithheldScanSignalCount">
/// Candidates the age check kept back because one of Windows Installer's in-progress signals
/// was set when the scan read them just after its clock: <c>ScanResult.WithheldBy.ScanSignalCount</c>,
/// an arm of the split of <see cref="WithheldCandidateCount"/>. Where a signal was set every
/// candidate reaching the age check is counted here, so on one scan this and
/// <see cref="WithheldNotBeforeTheClockCount"/> are never both above nought. Both hosts count
/// them among the files left alone, and both give the signal's reason in a line of its own.
///
/// NOT TO BE ADDED TO <see cref="WithheldNotBeforeTheClockCount"/>: that one is a finding about each
/// file's times, and this one is a finding about the machine at one moment, made without reading any
/// file. Appended last, as the split's arms added after the first eleven are.
/// </param>
/// <param name="WithheldClockSetBackCount">
/// Candidates the age check kept back because the system clock went back or lost time while
/// the scan read their times, their own times having passed and the change journal not showing
/// their contents and name unchanged since it was read:
/// <c>ScanResult.WithheldBy.ClockSetBackCount</c>, an arm of the split of
/// <see cref="WithheldCandidateCount"/>. The count that keeps the window's all-clear off
/// (<c>ScanResult.UnsettledHeldBackCount</c>) and the command line's held-back Application log
/// entries count them, and each host says in a line of its own that the clock went back or
/// lost time (<c>ScanSignalReport</c>).
///
/// NOT TO BE ADDED TO <see cref="WithheldScanSignalCount"/>: that one is a finding about Windows
/// Installer, and this one is a finding about the system clock. Appended last, as the split's arms
/// added after the first eleven are.
/// </param>
/// <param name="DeclaredInstalledSourcesFormUrlCount">
/// The files <see cref="DeclaredInstalledSourcesFormNotComparedCount"/> counts whose program's
/// sources held a URL other than an http or https address, on the list or as the source used
/// last, while Windows was set to follow a symbolic link reached through a network path
/// (<see cref="DeclaredProductInstalledCauses.SourcesFormUrl"/>). Each of those files is counted in
/// one of this and the four after it, by the first such form the screen met on its program's
/// sources, so the five add up to that count. Appended after the age check's arms.
/// </param>
/// <param name="DeclaredInstalledSourcesFormMediaCount">
/// Those whose program's sources named a media package path while Windows was set to follow a
/// symbolic link reached through a network path
/// (<see cref="DeclaredProductInstalledCauses.SourcesFormMedia"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesFormVariableCount">
/// Those whose program's source list entry, source used last or <c>InstallSource</c> named a
/// variable while that setting was on, or whose installation with no source list recorded such
/// an <c>InstallSource</c> (<see cref="DeclaredProductInstalledCauses.SourcesFormVariable"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesFormPackageNameCount">
/// Those whose program's package name was empty, or named a folder, a drive, a stream or a variable,
/// or held a null (<see cref="DeclaredProductInstalledCauses.SourcesFormPackageName"/>).
/// </param>
/// <param name="DeclaredInstalledSourcesFormOtherCount">
/// Those whose program's source list entry, source used last or <c>InstallSource</c> held a null or
/// was in a form not compared, or whose source used last was a network or media source with no
/// folder or a source of any other kind, each while that setting was on for an installation's own
/// sources, and at either setting for a list <c>S-1-5-18</c> keeps for its own per-user
/// installation and for the <c>InstallSource</c> of an installation with no source list
/// (<see cref="DeclaredProductInstalledCauses.SourcesFormOther"/>).
/// </param>
/// <param name="DeclaredSourcesOwnPerUserReadCount">
/// The running account's own per-user-unmanaged installations whose source lists the screen read
/// with every package they name seen or left to be compared by name, each installation once
/// (<see cref="Services.OwnPerUserSourceLists.Read"/>). Installations, not files, and part of no
/// count above.
/// </param>
/// <param name="DeclaredSourcesOwnPerUserKeptCount">
/// The same installations whose source lists the screen read and could not all see, so each kept
/// the files its packages could be (<see cref="Services.OwnPerUserSourceLists.Kept"/>).
/// </param>
/// <param name="UnlistedKeysWithInstallPropertiesCount">
/// The product keys no installation the scan listed accounts for that have an
/// <c>InstallProperties</c> key (<c>ScanResult.UnlistedKeysWithInstallProperties</c>). Keys, not
/// files, and part of no count above.
/// </param>
/// <param name="UnlistedKeysWithoutInstallPropertiesCount">The same keys without one.</param>
/// <param name="FilesHeldForKeysWithInstallPropertiesCount">
/// The files the declared-product screen kept for a key with an <c>InstallProperties</c> key
/// (<see cref="Services.UnlistedKeyHolds.WithInstallProperties"/>). A file kept for keys of both
/// kinds counts here. A SUB-COUNT OF <paramref name="WithheldCandidateCount"/>, never added to it.
/// </param>
/// <param name="FilesHeldForKeysWithoutInstallPropertiesCount">
/// The files it kept for a key without one and for no key with one
/// (<see cref="Services.UnlistedKeyHolds.WithoutInstallProperties"/>). A SUB-COUNT OF
/// <paramref name="WithheldCandidateCount"/>, never added to it.
/// </param>
/// <param name="SupersededHeldForUnlistedKeyCount">
/// Superseded files on disk such a key held back (<c>ScanResult.SupersededHeldForUnlistedKeyCount</c>).
/// A SUB-COUNT OF <paramref name="WithheldPatchCount"/>, never added to it. It can overlap
/// <paramref name="SupersededScanWideWithheldCount"/>: a file withheld where a key's listing
/// was not established is in both, and so is one a key's listing names on a scan whose read
/// of the registry's records failed.
/// </param>
/// <param name="UnlistedKeysWithoutInstallPropertiesListUnreadCount">
/// The keys counted in <paramref name="UnlistedKeysWithoutInstallPropertiesCount"/> one of whose
/// source lists did not read: the account's hive not loaded, which is where a signed-out account's
/// lists are, the key not reading, or a value in a form the check does not compare
/// (<c>ScanResult.UnlistedKeysWithoutInstallPropertiesListUnread</c>). Asked of every such key from
/// the registry alone, whatever the screen read. Keys, not files, and part of
/// <paramref name="UnlistedKeysWithoutInstallPropertiesCount"/> and of no other count. IT
/// COUNTS KEYS BY THEIR LISTS, NOT BY HOLDS: the screen keeps every installation package for each key counted here
/// once it reaches it, and also for a key whose lists all read where the read of a package at a
/// folder on one does not settle, which is not counted here. A check with no registry reader
/// counts every such key, its lists not read.
/// <paramref name="FilesHeldForKeysWithoutInstallPropertiesCount"/> counts the files such keys kept.
/// </param>
/// <param name="DeclaredInstalledUndeclaredPackageCodeIsItCount">
/// Of the files in <paramref name="WithheldDeclaredProductInstalledCount"/>, those carrying the
/// package code recorded by an ordinary installation whose cached package does not say what product
/// it declares, which can be one made from a copy in the Installer folder through a transform giving
/// it a new product code (<see cref="DeclaredProductInstalledCauses.UndeclaredPackageCodeIsIt"/>).
/// </param>
/// <param name="DeclaredInstalledUndeclaredPackageCodeUnreadCount">
/// Those kept where there is such an installation because their own package code would not read
/// and they were not shown to have no Revision Number
/// (<see cref="DeclaredProductInstalledCauses.UndeclaredPackageCodeUnread"/>).
/// </param>
/// <param name="SecondCopyKeepOrdinaryPackageCodeNotRuledOutCount">
/// Of the installations in <paramref name="SecondCopyReleasedOrdinaryCount"/>, those that kept every
/// installation package all the same: the package code their record holds did not read as a GUID
/// both through Windows Installer and from the registry, and their sources could not be ruled out
/// (<see cref="CachedPackageCensus.KeptOrdinaryPackageCodeNotRuledOut"/>). Installations, not files.
/// </param>
/// <param name="SupersededKeptWouldApplyCount">
/// Superseded patches' files kept because a program the patch is for does not hold it and
/// Windows Installer answers that the patch would apply to it
/// (<see cref="ScanResult.SupersededKeptForLackingProgramCount"/>, <see cref="LackingProgramKeep.WouldApply"/>).
/// A file is under one answer, the strongest of its programs', so the three counts add up to every
/// file kept this way. Appended last, with the fifteen below.
/// </param>
/// <param name="SupersededKeptWouldApplyBytes">The bytes of those files.</param>
/// <param name="SupersededKeptSupersededThereCount">
/// The same, where Windows Installer answers that the patch is superseded on that program
/// (<see cref="LackingProgramKeep.SupersededThere"/>).
/// </param>
/// <param name="SupersededKeptSupersededThereBytes">The bytes of those files.</param>
/// <param name="SupersededKeptAnswerNotHadCount">
/// The same, where the answer could not be had (<see cref="LackingProgramKeep.AnswerNotHad"/>).
/// </param>
/// <param name="SupersededKeptAnswerNotHadBytes">The bytes of those files.</param>
/// <param name="InHandPutBackCount">
/// Files the scan put back into the Installer folder that an earlier Move or Delete had left in the
/// app's own folder there (<see cref="Services.InHandRecoveryResult.PutBack"/>).
/// </param>
/// <param name="InHandRemovedAsCopyCount">
/// Those among them whose place in the Installer folder already held the same file, byte for byte,
/// so that the copy in the app's folder was deleted (<see cref="Services.InHandRecoveryResult.RemovedAsCopies"/>).
/// </param>
/// <param name="InHandLeftNameTakenCount">
/// Such files the scan left where they lie because another file has their name in the Installer
/// folder (<see cref="Services.InHandRecoveryResult.LeftNameTaken"/>).
/// </param>
/// <param name="InHandLeftRefusedCount">
/// Those left because Windows refused the open or the rename, the app's own empty probe file among
/// them. A file found in use is in none of these counts.
/// </param>
/// <param name="StoppedProductListCount">
/// Lists of installed programs whose walk stopped at an entry that did not read, and which the scan
/// settled by reading the list by name (<see cref="EnumerationCensus.StoppedProductLists"/>).
/// </param>
/// <param name="UnnamedProductListEntryCount">
/// Entries of those lists whose name is not a program code (<see cref="EnumerationCensus.UnnamedProductListEntries"/>).
/// </param>
/// <param name="StoppedListInstallationCount">
/// Installations no walk returned and Windows listed when asked by code about a program an entry
/// of a stopped list names (<see cref="EnumerationCensus.StoppedListInstallations"/>).
/// </param>
/// <param name="PublishedCodeAskedCount">
/// Program codes a published list names and the registry's records do not, asked by code because a
/// key under <c>UserData</c> has a name that is not a code (<see cref="EnumerationCensus.PublishedCodesAsked"/>).
/// </param>
/// <param name="AgeCheckJournal">
/// What the age check had of the change journal of the Installer folder's volume, one of
/// <see cref="AgeCheckJournalLabels"/>: <c>read</c>, <c>notRead</c> or <c>recordsNotRead</c>
/// (<see cref="ScanResult.AgeCheckJournal"/>).
/// </param>
/// <param name="WithheldJournalCount">
/// Candidates the age check kept back whose times are before the scan's clock and which the change
/// journal kept: their records after the journal reading showed a change to their contents or name,
/// or their records did not read (<see cref="ScanResult.WithheldByTheJournalCount"/>). A part of
/// <see cref="WithheldNotBeforeTheClockCount"/>, never added to it. Where the clock went back and the
/// records read after the close records did not read, the files kept for that are counted in
/// <see cref="WithheldClockSetBackCount"/>, not here, and the journal's value is still
/// <c>recordsNotRead</c>.
/// </param>
/// <param name="WithheldJournalNoEarlierRecordCount">
/// Of <see cref="WithheldJournalCount"/>, the candidates kept on their first record in the journal
/// alone: no earlier record of them was left in the journal, and that record records no creation
/// (<see cref="ScanResult.WithheldByTheJournalWithNoEarlierRecordCount"/>). A part of
/// <see cref="WithheldJournalCount"/>, never added to it.
/// </param>
/// <param name="ReleasedAfterClockStepCount">
/// Candidates the age check let through where the system clock went back or lost time while the
/// scan read their times, the change journal alone showing their contents and name unchanged since
/// the scan began (<see cref="ScanResult.ReleasedAfterClockStepCount"/>). They are listed, so they
/// are in no held-back count; beside <see cref="WithheldClockSetBackCount"/>, the files the clock
/// kept, the two are every file the times passed on such a scan. 0 where the clock did not go back.
/// </param>
/// <param name="StoppedPatchListCount">
/// Patch lists whose walk stopped at a row that did not read (<see cref="EnumerationCensus.StoppedPatchLists"/>):
/// the lists walked one at a time that had stopped when that walk ended, and 1 where the walk of
/// every list at once stopped and no list walked alone was seen to stop. 0 where the walk of every
/// list at once did not stop at such a row, a walk refused access included. It does not say
/// whether the map of holders stood.
/// </param>
/// <param name="FilesHeldForKeysNotAllSeenCount">
/// FILES, of <see cref="FilesHeldForKeysWithInstallPropertiesCount"/>: those kept because the keys no
/// installation accounts for that have an <c>InstallProperties</c> key were not all seen
/// (<see cref="Services.UnlistedKeyHolds.NotAllSeen"/>), after the key's own code did not hold them. A
/// part of <see cref="WithheldCandidateCount"/>, <see cref="WithheldSecondCopyUnestablishedCount"/> and
/// <see cref="FilesHeldForKeysWithInstallPropertiesCount"/>, added to none.
/// </param>
/// <param name="UnlistedKeysRecordUnsaidCount">
/// KEYS, of <see cref="UnlistedKeysWithInstallPropertiesCount"/> that were not all seen, cached half,
/// first met: no cached package path was read and the key's record does not say it records none. With
/// the next two, at most <see cref="UnlistedKeysWithInstallPropertiesCount"/>.
/// </param>
/// <param name="UnlistedKeysCachedPackageGoneCount">
/// KEYS, of the same, cached half, first met: the first cached package that did not read names a file
/// that is not there.
/// </param>
/// <param name="UnlistedKeysCachedPackageUnsaidCount">
/// KEYS, of the same, cached half, first met: the first cached package that did not read had no reader,
/// would not identify, or declared nothing usable.
/// </param>
/// <param name="UnlistedKeysHiveNotLoadedCount">
/// KEYS, of the same, with a source list refused because its account's hive is not loaded, wherever met
/// in the sources half. A key can be counted here and in either of the next two. 0 where the check had
/// no way to read sources.
/// </param>
/// <param name="UnlistedKeysSourcesUnreadCount">
/// KEYS, of the same, sources half, first met: the check had no way to read sources; an
/// <c>InstallSource</c> in a form not compared; a place's list refused; a list in a form not compared;
/// a package at a folder not ruled out or at a root given up; or no list with an <c>InstallSource</c>
/// that is, or is not shown not to be, the Installer folder.
/// </param>
/// <param name="UnlistedKeysNoCachedPackageInstallerFolderCount">
/// KEYS, of the same, sources half, a key recording no cached package that was installed from the
/// Installer folder and whose source lists name no package, or did not all read. With the one before it,
/// at most <see cref="UnlistedKeysWithInstallPropertiesCount"/>.
/// </param>
/// <param name="ScanSignalReason">
/// A LABEL (<see cref="ScanSignalReasons"/>) for what Windows Installer's in-progress signals said when
/// the scan read them (<see cref="ScanResult.InstallerActivityAtScan"/>), whether or not any file was
/// then held: <c>none</c> where they were read and none blocked, <c>notAsked</c> where the scan had no
/// way to read them, and otherwise one label for the reason that blocked, never grouped. The files held
/// for it are <see cref="WithheldScanSignalCount"/>.
/// </param>
/// <param name="SupersededHeldOnlyByPatchListingCount">
/// FILES, of <see cref="SupersededScanWideWithheldCount"/>: those held where the only cause of the
/// scan-wide hold was installations whose patch list came back short and whose registry listing of their
/// patches, though it named every patch returned, could not be shown to be the whole list: which other
/// key, if any, Windows Installer reads their patch list from was not established, that key's list was
/// not read, or it named a patch the listing leaves out
/// (<see cref="ScanResult.SupersededHeldOnlyByPatchListingCount"/>). 0 on any other scan. A later check
/// may still hold some of them for a reason of its own.
/// </param>
/// <param name="SupersededHeldOnlyByPatchListingBytes">BYTES: the sizes of those files, summed.</param>
/// <param name="SupersededHeldForRecoveredListingCount">
/// FILES: the superseded files the scan held on an unestablished patch set where every program
/// judged against the file would have been clean had each installation the scan recovered by name
/// had a patch listing shown to be the whole list
/// (<see cref="ScanResult.SupersededHeldForRecoveredListingCount"/>). 0 on a scan held scan-wide. A
/// later check may still hold some of them for a reason of its own.
/// </param>
/// <param name="SupersededHeldForRecoveredListingBytes">BYTES: the sizes of those files, summed.</param>
/// <param name="SupersededBytes">
/// BYTES: the sizes of the files <paramref name="SupersededCount"/> counts, summed. Part of
/// <paramref name="RemovableBytes"/>, never added to it.
/// </param>
/// <param name="SourcesDifferAtSourceListKeyCount">
/// FILES, of those kept as <see cref="DeclaredInstalledSourcesRegistryDiffersCount"/>: those kept
/// because the <c>SourceList</c> key is absent where Windows Installer answers the package name.
/// With the next two it adds up to <see cref="DeclaredInstalledSourcesRegistryDiffersCount"/>.
/// </param>
/// <param name="SourcesDifferAtInstallPropertiesKeyCount">
/// FILES, of the same: kept because the <c>InstallProperties</c> key is absent on an installation
/// whose recorded package code does not read.
/// </param>
/// <param name="SourcesDifferAtInstallSourceCount">
/// FILES, of the same: kept because an installation with no source list has its <c>InstallSource</c>
/// held in the registry otherwise than Windows Installer answers it.
/// </param>
/// <param name="SourcesUnsettledProgramCount">
/// PROGRAMS: the different product codes the files kept for sources that did not settle declare. Those
/// files are the ones kept for <see cref="DeclaredInstalledSourcesRegistryDiffersCount"/>, the five
/// <c>DeclaredInstalledSourcesForm*Count</c> causes, <see cref="DeclaredInstalledSourcePackageNotRuledOutCount"/>
/// and <see cref="DeclaredInstalledSourcesGivenUpCount"/>, taken together where each is a refusal of an
/// installation's own sources. 0 exactly when there are none.
/// </param>
/// <param name="SourcesUnsettledPackageCodeCount">
/// PACKAGE CODES: the different package codes those files carry, over the files whose package code reads.
/// </param>
/// <param name="SourcesUnsettledPackageCodeAndSizeCount">
/// PAIRS: the different pairs of package code and length in bytes over the same files. At least
/// <see cref="SourcesUnsettledPackageCodeCount"/>.
/// </param>
/// <param name="SourcesUnsettledRecordUnreadCount">
/// FILES, of the files kept for sources that did not settle: those for which the answer gave no package
/// codes to compare the file's with, because an installation's recorded package code did not read, a
/// package name of a refused installation was not a plain name, or the refusal was not one the check weighs. With the next two it adds up to the files kept for sources that
/// did not settle.
/// </param>
/// <param name="SourcesUnsettledCarriesRecordedPackageCodeCount">
/// FILES, of the same: the file's package code reads and is one of the codes the answer carries.
/// </param>
/// <param name="SourcesUnsettledPackageCodeUnreadCount">
/// FILES, of the same: the file's package code does not read and it is not shown to have no Revision Number.
/// </param>
/// <param name="MissingSparePackageCodeCount">
/// PACKAGE CODES: the different package codes over the files kept as a missing cached package
/// (<see cref="DeclaredInstalledMissingSpareIsItCount"/>).
/// </param>
/// <param name="MissingSparePackageCodeAndSizeCount">
/// PAIRS: the different pairs of package code and length in bytes over the same files.
/// </param>
/// <param name="UndeclaredPackageCodePackageCodeCount">
/// PACKAGE CODES: the different package codes over the files kept for a package code no installation
/// shows (<see cref="DeclaredInstalledUndeclaredPackageCodeIsItCount"/>).
/// </param>
/// <param name="UndeclaredPackageCodePackageCodeAndSizeCount">
/// PAIRS: the different pairs of package code and length in bytes over the same files.
/// </param>
/// <param name="UndeclaredPackageCodeRecordLessCount">
/// FILES, of <see cref="DeclaredInstalledUndeclaredPackageCodeIsItCount"/>: those carrying the code of an
/// installation found to have no package to open and no <c>InstallProperties</c> key.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesAnotherAccountCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesAnotherAccount"/>. The ten keys from this
/// one add up to <paramref name="SecondCopyKeepNoneRecordedSourcesNotRuledOutCount"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesInstallSourceNotRuledOutCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesInstallSourceNotRuledOut"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesInstallPropertiesAbsentCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesInstallPropertiesAbsent"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesWouldNotReadCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesWouldNotRead"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesFormPackageNameCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesFormPackageName"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesSourceListKeyAbsentCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesSourceListKeyAbsent"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesFormCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesForm"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesPackageNotRuledOutCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesPackageNotRuledOut"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesGivenUpCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesGivenUp"/>.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedSourcesSystemsOwnListCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedSourcesSystemsOwnList"/>.
/// </param>
/// <param name="SecondCopyHeldByNameForUnreadablePackageCodeCount">
/// <see cref="CachedPackageCensus.HeldByNameForUnreadablePackageCode"/>.
/// </param>
/// <param name="SecondCopyHeldByNameForFormCount">
/// <see cref="CachedPackageCensus.HeldByNameForForm"/>.
/// </param>
/// <param name="SecondCopyKeepPackageCodeUnansweredEmptyCount">
/// <see cref="CachedPackageCensus.KeptPackageCodeUnansweredEmpty"/>. With the next two it adds up
/// to <paramref name="SecondCopyKeepPackageCodeUnansweredCount"/>.
/// </param>
/// <param name="SecondCopyKeepPackageCodeUnansweredError1610Count">
/// <see cref="CachedPackageCensus.KeptPackageCodeUnansweredError1610"/>.
/// </param>
/// <param name="SecondCopyKeepPackageCodeUnansweredOtherErrorCount">
/// <see cref="CachedPackageCensus.KeptPackageCodeUnansweredOtherError"/>.
/// </param>
/// <param name="SourcesUnsettledLetThroughCount">
/// FILES: those whose program's sources did not settle that the declared-product check let through all
/// the same, the file carrying none of the package codes its installations record and being named as
/// no package of an installation whose sources did not settle (<see cref="SourcesHolds.UnsettledLetThrough"/>).
/// </param>
/// <param name="DeclaredInstalledLostCopyByProductCodeCount">
/// Of the files in <paramref name="WithheldDeclaredProductInstalledCount"/>, those declaring the
/// product code of an installation that records no cached package and no package code that reads,
/// whose sources hold no package shown to be its own and nothing in whose record can have changed
/// that code: each can be its lost cached copy
/// (<see cref="DeclaredProductInstalledCauses.LostCopyByProductCode"/>).
/// </param>
/// <param name="SecondCopyHeldByProductCodeForLostCopyCount">
/// <see cref="CachedPackageCensus.HeldByProductCodeForLostCopy"/>: the installations whose lost
/// cached copy is kept by the product code it declares. Each is counted in
/// <paramref name="SecondCopyReleasedBySourcesCount"/> as well.
/// </param>
/// <param name="SecondCopyKeepNoneRecordedProductCodeMayDifferCount">
/// <see cref="CachedPackageCensus.KeptNoneRecordedProductCodeMayDiffer"/>: of the installations in
/// <paramref name="SecondCopyKeepNoneRecordedCount"/>, those whose sources were all seen with no
/// package at them shown to be their own, that record no package code that reads, and whose record
/// shows a transform, an instance or a patch, or did not read.
/// </param>
/// <param name="UnlistedKeysPublishedNowhereWithInstallPropertiesCount">
/// KEYS: product keys under <c>UserData</c> whose name is a code and that no installation the walk
/// listed or the recovery found accounts for, with an <c>InstallProperties</c> key, whose account's
/// published lists all read, hold only program codes and name none of them as this key's code, and whose
/// code Windows Installer's keyed answer settled. No program is published under such a key, so the
/// declared-product screen is not handed it and it keeps no file
/// (<see cref="EnumerationCensus.UnlistedKeysPublishedNowhereWithInstallProperties"/>).
///
/// THE FIVE KEYS FROM THIS ONE ADD UP TO EVERY SUCH KEY, each key in exactly one. This one and the next
/// are the keys left out; the three after are the keys still handed to the screen, and add up to
/// <see cref="UnlistedKeysWithInstallPropertiesCount"/> plus <see cref="UnlistedKeysWithoutInstallPropertiesCount"/>.
/// </param>
/// <param name="UnlistedKeysPublishedNowhereWithoutInstallPropertiesCount">
/// KEYS: the same, without an <c>InstallProperties</c> key.
/// </param>
/// <param name="UnlistedKeysPublishedCount">
/// KEYS: of the same keys before the split, those whose code a published list of their account names,
/// whether or not every list read: a program the walks did not list.
/// </param>
/// <param name="UnlistedKeysListsUnreadCount">
/// KEYS: of the same, not in the one before, those whose account's published lists did not all read,
/// held a name that is not a program code, or were not read at all (no way to read them, or an account
/// subtree whose name is not an account).
/// </param>
/// <param name="UnlistedKeysUnsettledCount">
/// KEYS: of the same, those whose account's lists read whole and name no code of theirs, and whose code
/// Windows Installer's keyed answer did not settle.
/// </param>
/// <param name="UnlistedKeysCachedPackageIsAFolderCount">
/// KEYS, of <see cref="UnlistedKeysWithInstallPropertiesCount"/> that were not all seen, whose cached half
/// did not say and a cached package of which that did not read names a folder, wherever met. 0 where the
/// check had no file system to ask.
/// </param>
public sealed record ScanInfo(
    long DurationMs,
    int RegisteredCount,
    long RegisteredBytes,
    int OrphanedCount,
    int SupersededCount,
    int ObsoletedCount,
    long RemovableBytes,
    int MissingFromDiskCount,
    int MissingNeededCount,
    int WithheldPatchCount,
    int UnreadableProductCount,
    int SkippedProductRowCount,
    int UnclaimedProductFileCount,
    int UnclaimedPatchFileCount,
    int RecoveredProductCount,
    int UnansweredProductCount,
    int WithheldCandidateCount,
    long WithheldTotalBytes,
    int RegisteredWithheldCount,
    int WithheldIdentityUnestablishedCount,
    int WithheldWholesaleCount,
    int WithheldDeclaredProductInstalledCount,
    int WithheldDeclaredProductUnestablishedCount,
    int WithheldScreenUnansweredCount,
    [property: JsonPropertyName("withheldChangedSinceScanStartCount")] int WithheldNotBeforeTheClockCount,
    int WithheldAgeUnestablishedCount,
    int WithheldDeclaredPatchRegisteredCount,
    int WithheldDeclaredPatchUnestablishedCount,
    int WithheldContainmentRefusedCount,
    int WithheldContainmentUnestablishedCount,
    int SupersededContainmentRefusedCount,
    int SupersededContainmentUnestablishedCount,
    int SupersededRecordedPathUnestablishedCount,
    int UnsettledEnumeratedProductCount,
    int RecoveredEnumeratedInstallationCount,
    int UnattributedPatchFileCount,
    int SupersededScanWideWithheldCount,
    int WithheldSecondCopyUnestablishedCount,
    int SourcesGivenUpStoppedCount,
    int SourcesGivenUpNoAnswerCount,
    int SourcesGivenUpSlowFailureCount,
    int SourcesGivenUpFailedReadsCount,
    int SourcesGivenUpReadTimeCount,
    int FilesKeptForSourcesGivenUpCount,
    int SourceWaitsShownCount,
    int SecondCopyListedCheckedCount,
    int SecondCopyKeepPathUnreadableCount,
    int SecondCopyKeepNoneRecordedCount,
    int SecondCopyKeepNotThereCount,
    int SecondCopyKeepWouldNotReadCount,
    int SecondCopyKeepNoProductCodeCount,
    int SecondCopyKeepAnotherAccountCount,
    int SecondCopyKeepPackageCodeUnansweredCount,
    int SecondCopyKeepInstanceTypeNotOrdinaryCount,
    int SecondCopyKeepPerMachineCount,
    int SecondCopyReleasedOrdinaryCount,
    int SecondCopyUnruledCheckedCount,
    int SecondCopyUnseenPathUnreadableCount,
    int SecondCopyUnseenNoneRecordedCount,
    int SecondCopyUnseenNotThereCount,
    int SecondCopyUnseenWouldNotIdentifyCount,
    int SecondCopyUnseenWouldNotReadCount,
    int SecondCopyUnseenNoProductCodeCount,
    int SecondCopyUnseenPerUserUnmanagedCount,
    int SecondCopyUnseenSourcesGivenUpCount,
    int SecondCopyUnseenSourceNotRuledOutCount,
    int SecondCopyUnseenPerMachineCount,
    int SecondCopyUnseenByNameFileCount,
    int SecondCopyReleasedOpensNoPackageCount,
    int SecondCopyReleasedBySourcesCount,
    int SecondCopyKeepNoneRecordedOtherAnswerCount,
    int SecondCopyKeepNoneRecordedRegistryDisagreesCount,
    int SecondCopyKeepNoneRecordedSourcesNotRuledOutCount,
    int DeclaredInstalledIsItsCachedPackageCount,
    int DeclaredInstalledIsAtItsSourcesCount,
    int DeclaredInstalledIsAnotherCachedPackageCount,
    int DeclaredInstalledIsAtAnotherInstallationsSourcesCount,
    int DeclaredInstalledPathUnreadableCount,
    int DeclaredInstalledNoneRecordedRegistryDisagreesCount,
    int DeclaredInstalledNotThereUnestablishedCount,
    int DeclaredInstalledMissingPackageCodeUnreadCount,
    int DeclaredInstalledWouldNotIdentifyCount,
    int DeclaredInstalledWouldNotReadCount,
    int DeclaredInstalledNotThisProductCount,
    int DeclaredInstalledSourcesPerUserUnmanagedCount,
    int DeclaredInstalledSourcesGivenUpCount,
    int DeclaredInstalledSourcesWouldNotReadCount,
    int DeclaredInstalledSourcesRegistryDiffersCount,
    int DeclaredInstalledSourcesFormNotComparedCount,
    int DeclaredInstalledSourcePackageNotRuledOutCount,
    int DeclaredInstalledMissingSparePackageCodeUnreadCount,
    int DeclaredInstalledMissingSpareIsItCount,
    int DeclaredInstalledByNameCount,
    int WithheldScanSignalCount,
    int WithheldClockSetBackCount,
    int DeclaredInstalledSourcesFormUrlCount,
    int DeclaredInstalledSourcesFormMediaCount,
    int DeclaredInstalledSourcesFormVariableCount,
    int DeclaredInstalledSourcesFormPackageNameCount,
    int DeclaredInstalledSourcesFormOtherCount,
    int DeclaredSourcesOwnPerUserReadCount,
    int DeclaredSourcesOwnPerUserKeptCount,
    int UnlistedKeysWithInstallPropertiesCount,
    int UnlistedKeysWithoutInstallPropertiesCount,
    int FilesHeldForKeysWithInstallPropertiesCount,
    int FilesHeldForKeysWithoutInstallPropertiesCount,
    int SupersededHeldForUnlistedKeyCount,
    int UnlistedKeysWithoutInstallPropertiesListUnreadCount,
    int DeclaredInstalledUndeclaredPackageCodeIsItCount,
    int DeclaredInstalledUndeclaredPackageCodeUnreadCount,
    int SecondCopyKeepOrdinaryPackageCodeNotRuledOutCount,
    int SupersededKeptWouldApplyCount,
    long SupersededKeptWouldApplyBytes,
    int SupersededKeptSupersededThereCount,
    long SupersededKeptSupersededThereBytes,
    int SupersededKeptAnswerNotHadCount,
    long SupersededKeptAnswerNotHadBytes,
    int InHandPutBackCount,
    int InHandRemovedAsCopyCount,
    int InHandLeftNameTakenCount,
    int InHandLeftRefusedCount,
    int StoppedProductListCount,
    int UnnamedProductListEntryCount,
    int StoppedListInstallationCount,
    int PublishedCodeAskedCount,
    string AgeCheckJournal,
    int WithheldJournalCount,
    int WithheldJournalNoEarlierRecordCount,
    int ReleasedAfterClockStepCount,
    int StoppedPatchListCount,
    int FilesHeldForKeysNotAllSeenCount,
    int UnlistedKeysRecordUnsaidCount,
    int UnlistedKeysCachedPackageGoneCount,
    int UnlistedKeysCachedPackageUnsaidCount,
    int UnlistedKeysHiveNotLoadedCount,
    int UnlistedKeysSourcesUnreadCount,
    int UnlistedKeysNoCachedPackageInstallerFolderCount,
    string ScanSignalReason,
    int SourcesDifferAtSourceListKeyCount,
    int SourcesDifferAtInstallPropertiesKeyCount,
    int SourcesDifferAtInstallSourceCount,
    int SourcesUnsettledProgramCount,
    int SourcesUnsettledPackageCodeCount,
    int SourcesUnsettledPackageCodeAndSizeCount,
    int SourcesUnsettledRecordUnreadCount,
    int SourcesUnsettledCarriesRecordedPackageCodeCount,
    int SourcesUnsettledPackageCodeUnreadCount,
    int MissingSparePackageCodeCount,
    int MissingSparePackageCodeAndSizeCount,
    int UndeclaredPackageCodePackageCodeCount,
    int UndeclaredPackageCodePackageCodeAndSizeCount,
    int UndeclaredPackageCodeRecordLessCount,
    int SupersededHeldOnlyByPatchListingCount,
    long SupersededHeldOnlyByPatchListingBytes,
    int SupersededHeldForRecoveredListingCount,
    long SupersededHeldForRecoveredListingBytes,
    long SupersededBytes,
    int SecondCopyKeepNoneRecordedSourcesAnotherAccountCount,
    int SecondCopyKeepNoneRecordedSourcesInstallSourceNotRuledOutCount,
    int SecondCopyKeepNoneRecordedSourcesInstallPropertiesAbsentCount,
    int SecondCopyKeepNoneRecordedSourcesWouldNotReadCount,
    int SecondCopyKeepNoneRecordedSourcesFormPackageNameCount,
    int SecondCopyKeepNoneRecordedSourcesSourceListKeyAbsentCount,
    int SecondCopyKeepNoneRecordedSourcesFormCount,
    int SecondCopyKeepNoneRecordedSourcesPackageNotRuledOutCount,
    int SecondCopyKeepNoneRecordedSourcesGivenUpCount,
    int SecondCopyKeepNoneRecordedSourcesSystemsOwnListCount,
    int SecondCopyHeldByNameForUnreadablePackageCodeCount,
    int SecondCopyHeldByNameForFormCount,
    int SecondCopyKeepPackageCodeUnansweredEmptyCount,
    int SecondCopyKeepPackageCodeUnansweredError1610Count,
    int SecondCopyKeepPackageCodeUnansweredOtherErrorCount,
    int SourcesUnsettledLetThroughCount,
    int DeclaredInstalledLostCopyByProductCodeCount,
    int SecondCopyHeldByProductCodeForLostCopyCount,
    int SecondCopyKeepNoneRecordedProductCodeMayDifferCount,
    int UnlistedKeysPublishedNowhereWithInstallPropertiesCount,
    int UnlistedKeysPublishedNowhereWithoutInstallPropertiesCount,
    int UnlistedKeysPublishedCount,
    int UnlistedKeysListsUnreadCount,
    int UnlistedKeysUnsettledCount,
    int UnlistedKeysCachedPackageIsAFolderCount)
{
    public static ScanInfo From(ScanResult scan, long durationMs)
    {
        // DERIVED FROM THE OFFER, WHICH IS WHAT THESE TWO KEYS MEAN, and the obsoleted one
        // is structurally zero: an obsoleted patch cannot reach the offer at all. It stays
        // derived rather than written as a literal, because the derivation is what would
        // notice if one ever did, where a hard-coded zero would report a clean shape over
        // it.
        //
        // THE SCAN-TIME COUNTS ARE THE DIFFERENT QUESTION AND TRAVEL SEPARATELY. These
        // two answer what this run OFFERED; the machine object's registration counts
        // answer what the machine HAS. For obsoleted patches the second is the only one
        // that can ever be non-zero.
        var obsoletedCount = scan.RemovableFiles.Count(f => f.IsObsoleted);
        var supersededCount = scan.RemovableFiles.Count(f => f.IsRemovablePatch) - obsoletedCount;
        var givenUp = SourcesGivenUpCounts.Of(scan);
        var cachedPackages = scan.CachedPackageCensus;
        var installedBy = scan.WithheldDeclaredProductInstalledCauses;
        return new(
            durationMs,
            scan.RegisteredPackages.Count,
            scan.RegisteredTotalBytes,
            scan.RemovableFiles.Count - supersededCount - obsoletedCount,
            supersededCount,
            obsoletedCount,
            scan.RemovableTotalBytes,
            scan.MissingFromDiskCount,
            // What this one counts is in the field's own note.
            scan.MissingAffectedCount,
            scan.WithheldCount,
            scan.Census.UnreadableProducts,
            scan.Census.SkippedProductRows,
            scan.Census.UnclaimedProductFiles,
            scan.Census.UnclaimedPatchFiles,
            scan.Census.RecoveredProductCount,
            scan.Census.UnansweredProductCount,
            // Off the list rather than tallied, so the number sent and the rows the
            // Details window shows cannot come apart: both are read off the same
            // list. Null is a scan that never reached the decision, which reads as
            // zero here and is not the same thing as a scan that kept nothing back;
            // no run that produces a report can leave it null.
            scan.WithheldFiles?.Count ?? 0,
            // Summed off the same list the count above is read from, so the two are
            // one reading. A null list reads as zero here for the reason it does
            // there: a scan that never reached the decision, which no run producing a
            // report can be.
            scan.WithheldTotalBytes,
            // Counted off the kept list by the scan, so the number sent and the rows
            // the registered-files window shows cannot come apart.
            scan.RegisteredWithheldCount,
            // The counts that split the withheld count above, taken off the one place that
            // knows them, so with the arms appended after them they add up to it. Appended
            // rather than placed among the members they belong beside: every argument after
            // an insertion point re-points at its neighbour's value, and a shift within a
            // run of ints compiles silently.
            scan.WithheldBy.IdentityUnestablishedCount,
            scan.WithheldBy.WholesaleCount,
            scan.WithheldBy.DeclaredProductInstalledCount,
            scan.WithheldBy.DeclaredProductUnestablishedCount,
            scan.WithheldBy.ScreenUnansweredCount,
            scan.WithheldBy.NotBeforeTheClockCount,
            scan.WithheldBy.AgeUnestablishedCount,
            scan.WithheldBy.DeclaredPatchRegisteredCount,
            scan.WithheldBy.DeclaredPatchUnestablishedCount,
            scan.WithheldBy.ContainmentRefusedCount,
            scan.WithheldBy.ContainmentUnestablishedCount,
            // The superseded rows the containment check kept back, by its verdict. They
            // are registered rows and not on the withheld list, so they are no part of
            // the split above.
            scan.SupersededContainmentRefusedCount,
            scan.SupersededContainmentUnestablishedCount,
            // A sub-count of the withheld superseded figure above, never added to it.
            scan.SupersededRecordedPathUnestablishedCount,
            scan.Census.UnsettledEnumeratedProductCount,
            scan.Census.RecoveredEnumeratedInstallationCount,
            scan.Census.UnattributedPatchFileCount,
            // Also a sub-count of the withheld superseded figure, and the one above is
            // a sub-count of this.
            scan.SupersededScanWideWithheldCount,
            // An arm of the split of the withheld count, appended here rather than
            // beside the others for the reason they were.
            scan.WithheldBy.SecondCopyUnestablishedCount,
            // The drives and shares the screen gave up and kept a file at, by route, the
            // files it kept at them and its waits. Part of no total above.
            givenUp.Stopped,
            givenUp.NoAnswer,
            givenUp.SlowFailure,
            givenUp.FailedReads,
            givenUp.ReadTime,
            givenUp.FilesKept,
            givenUp.WaitsShown,
            // What the screen found of the two conditions under which it holds back every
            // installation package it would otherwise let through.
            cachedPackages.ListedChecked,
            cachedPackages.KeptPathUnreadable,
            cachedPackages.KeptNoneRecorded,
            cachedPackages.KeptNotThere,
            cachedPackages.KeptWouldNotRead,
            cachedPackages.KeptNoProductCode,
            cachedPackages.KeptAnotherAccount,
            cachedPackages.KeptPackageCodeUnanswered,
            cachedPackages.KeptInstanceTypeNotOrdinary,
            cachedPackages.KeptPerMachine,
            cachedPackages.ReleasedOrdinary,
            cachedPackages.UnruledChecked,
            cachedPackages.UnseenPathUnreadable,
            cachedPackages.UnseenNoneRecorded,
            cachedPackages.UnseenNotThere,
            cachedPackages.UnseenWouldNotIdentify,
            cachedPackages.UnseenWouldNotRead,
            cachedPackages.UnseenNoProductCode,
            cachedPackages.UnseenPerUserUnmanaged,
            cachedPackages.UnseenSourcesGivenUp,
            cachedPackages.UnseenSourceNotRuledOut,
            cachedPackages.UnseenPerMachine,
            cachedPackages.UnseenByNameFiles,
            cachedPackages.ReleasedOpensNoPackage,
            cachedPackages.ReleasedBySources,
            cachedPackages.KeptNoneRecordedOtherAnswer,
            cachedPackages.KeptNoneRecordedRegistryDisagrees,
            cachedPackages.KeptNoneRecordedSourcesNotRuledOut,
            // Why the screen kept each file counted under the declared-product-installed arm
            // of the split, one cause to a file, so with the two package-code causes appended
            // last they add up to that arm.
            installedBy.IsItsCachedPackage,
            installedBy.IsAtItsSources,
            installedBy.IsAnotherCachedPackage,
            installedBy.IsAtAnotherInstallationsSources,
            installedBy.PathUnreadable,
            installedBy.NoneRecordedRegistryDisagrees,
            installedBy.NotThereUnestablished,
            installedBy.MissingPackageCodeUnread,
            installedBy.WouldNotIdentify,
            installedBy.WouldNotRead,
            installedBy.NotThisProduct,
            installedBy.SourcesPerUserUnmanaged,
            installedBy.SourcesGivenUp,
            installedBy.SourcesWouldNotRead,
            installedBy.SourcesRegistryDiffers,
            installedBy.SourcesFormNotCompared,
            installedBy.SourcePackageNotRuledOut,
            installedBy.MissingSparePackageCodeUnread,
            installedBy.MissingSpareIsIt,
            installedBy.ByName,
            // Two arms of the split of the withheld count, appended after the arguments
            // before them for the same reason.
            scan.WithheldBy.ScanSignalCount,
            scan.WithheldBy.ClockSetBackCount,
            // The form-not-compared count split by form, appended after the age check's arms,
            // and the running account's own per-user source lists the screen read.
            installedBy.SourcesFormUrl,
            installedBy.SourcesFormMedia,
            installedBy.SourcesFormVariable,
            installedBy.SourcesFormPackageName,
            installedBy.SourcesFormOther,
            scan.OwnPerUserSourceLists.Read,
            scan.OwnPerUserSourceLists.Kept,
            // The product keys no listed installation accounts for, and what they held back.
            scan.UnlistedKeysWithInstallProperties,
            scan.UnlistedKeysWithoutInstallProperties,
            scan.UnlistedKeyHolds.WithInstallProperties,
            scan.UnlistedKeyHolds.WithoutInstallProperties,
            scan.SupersededHeldForUnlistedKeyCount,
            scan.UnlistedKeysWithoutInstallPropertiesListUnread,
            // The files kept by the package code of an installation whose cached package does
            // not say what it declares, the last two causes of the declared-product-installed
            // arm, and those installations that kept every package.
            installedBy.UndeclaredPackageCodeIsIt,
            installedBy.UndeclaredPackageCodeUnread,
            cachedPackages.KeptOrdinaryPackageCodeNotRuledOut,
            // What the O14 rule kept, by Windows Installer's answer; what the scan put back and
            // left in the app's own folder; the lists whose walk stopped. Appended after the
            // arguments before them for the same reason.
            scan.SupersededKeptForLackingProgramCount(LackingProgramKeep.WouldApply),
            scan.SupersededKeptForLackingProgramBytes(LackingProgramKeep.WouldApply),
            scan.SupersededKeptForLackingProgramCount(LackingProgramKeep.SupersededThere),
            scan.SupersededKeptForLackingProgramBytes(LackingProgramKeep.SupersededThere),
            scan.SupersededKeptForLackingProgramCount(LackingProgramKeep.AnswerNotHad),
            scan.SupersededKeptForLackingProgramBytes(LackingProgramKeep.AnswerNotHad),
            scan.PutBack.PutBack.Count,
            scan.PutBack.RemovedAsCopies,
            scan.PutBack.LeftNameTaken,
            scan.PutBack.LeftRefused,
            scan.Census.StoppedProductLists,
            scan.Census.UnnamedProductListEntries,
            scan.Census.StoppedListInstallations,
            scan.Census.PublishedCodesAsked,
            // What the age check had of the change journal, the files it kept, and the files it
            // let through after the clock went back.
            AgeCheckJournalLabels.Of(scan.AgeCheckJournal),
            scan.WithheldByTheJournalCount,
            scan.WithheldByTheJournalWithNoEarlierRecordCount,
            scan.ReleasedAfterClockStepCount,
            scan.Census.StoppedPatchLists,
            scan.UnlistedKeyHolds.NotAllSeen,
            scan.UnlistedKeyHolds.KeysRecordUnsaid,
            scan.UnlistedKeyHolds.KeysCachedPackageGone,
            scan.UnlistedKeyHolds.KeysCachedPackageUnsaid,
            scan.UnlistedKeyHolds.KeysHiveNotLoaded,
            scan.UnlistedKeyHolds.KeysSourcesUnread,
            scan.UnlistedKeyHolds.KeysNoCachedPackageInstallerFolder,
            ScanSignalReasons.For(scan.InstallerActivityAtScan),
            scan.SourcesHolds.DifferAtSourceListKey,
            scan.SourcesHolds.DifferAtInstallPropertiesKey,
            scan.SourcesHolds.DifferAtInstallSource,
            scan.SourcesHolds.UnsettledPrograms,
            scan.SourcesHolds.UnsettledPackageCodes,
            scan.SourcesHolds.UnsettledPackageCodesAndSizes,
            scan.SourcesHolds.UnsettledRecordUnread,
            scan.SourcesHolds.UnsettledCarriesRecordedPackageCode,
            scan.SourcesHolds.UnsettledPackageCodeUnread,
            scan.SourcesHolds.MissingSparePackageCodes,
            scan.SourcesHolds.MissingSparePackageCodesAndSizes,
            scan.SourcesHolds.UndeclaredPackageCodes,
            scan.SourcesHolds.UndeclaredPackageCodesAndSizes,
            scan.SourcesHolds.UndeclaredRecordLess,
            scan.SupersededHeldOnlyByPatchListingCount,
            scan.SupersededHeldOnlyByPatchListingBytes,
            scan.SupersededHeldForRecoveredListingCount,
            scan.SupersededHeldForRecoveredListingBytes,
            // The size of the rows supersededCount counts. removableBytes less this is the
            // size of the orphans and of any obsoleted rows.
            scan.RemovableFiles.Where(f => f.IsRemovablePatch && !f.IsObsoleted).Sum(f => f.SizeBytes),
            // What kept each installation its sources keep, the two counts of installations
            // let go and the shapes of a package code that did not read, in the parameters' order.
            cachedPackages.KeptNoneRecordedSourcesAnotherAccount,
            cachedPackages.KeptNoneRecordedSourcesInstallSourceNotRuledOut,
            cachedPackages.KeptNoneRecordedSourcesInstallPropertiesAbsent,
            cachedPackages.KeptNoneRecordedSourcesWouldNotRead,
            cachedPackages.KeptNoneRecordedSourcesFormPackageName,
            cachedPackages.KeptNoneRecordedSourcesSourceListKeyAbsent,
            cachedPackages.KeptNoneRecordedSourcesForm,
            cachedPackages.KeptNoneRecordedSourcesPackageNotRuledOut,
            cachedPackages.KeptNoneRecordedSourcesGivenUp,
            cachedPackages.KeptNoneRecordedSourcesSystemsOwnList,
            cachedPackages.HeldByNameForUnreadablePackageCode,
            cachedPackages.HeldByNameForForm,
            cachedPackages.KeptPackageCodeUnansweredEmpty,
            cachedPackages.KeptPackageCodeUnansweredError1610,
            cachedPackages.KeptPackageCodeUnansweredOtherError,
            scan.SourcesHolds.UnsettledLetThrough,
            // The files kept as an installation's lost cached copy, and the installations that
            // kept them or kept every package for one.
            installedBy.LostCopyByProductCode,
            cachedPackages.HeldByProductCodeForLostCopy,
            cachedPackages.KeptNoneRecordedProductCodeMayDiffer,
            // What the published lists say of each product key no installation accounts for.
            scan.Census.UnlistedKeysPublishedNowhereWithInstallProperties,
            scan.Census.UnlistedKeysPublishedNowhereWithoutInstallProperties,
            scan.Census.UnlistedKeysPublished,
            scan.Census.UnlistedKeysListsUnread,
            scan.Census.UnlistedKeysUnsettled,
            scan.UnlistedKeyHolds.KeysCachedPackageIsAFolder);
    }
}

/// <summary>
/// Operation taken after the scan and the outcome.
/// <see cref="Kind"/> is <c>scan</c> when no Move or Delete ran
/// (the scan reported zero orphans, or the completion overlay was
/// dismissed without Move/Delete); <c>move</c> or <c>delete</c>
/// otherwise. <see cref="Outcome"/> is <c>complete</c> /
/// <c>partial</c> / <c>failed</c> / <c>noFiles</c>. <see cref="Errors"/>
/// is the per-category count only (no paths, no exception messages).
/// <see cref="MoveDestinationKind"/> is null when not a move; otherwise
/// <c>sameDrive</c> / <c>differentFixedDrive</c> / <c>removableDrive</c>
/// / <c>uncShare</c> / <c>unknown</c>.
///
/// <see cref="DurationMs"/> is THIS operation's, and the payload also carries the
/// scan's own under <c>scan</c>. This one answers whether a three-thousand-file
/// delete is a pleasant thing to sit through, which nothing else can. Zero on a
/// scan-only run, where no operation ran to time.
///
/// The held-back counts are the act-time re-verify's, and they are NOT the scan's
/// withholding: they count what the check made just before acting did not confirm,
/// where <c>scan.withheldPatchCount</c> and <c>scan.withheldCandidateCount</c> count
/// what never reached the list at all. They are several numbers rather than one because a single batch
/// can meet more than one cause and a cause named for the set would be false of some
/// of its members; they are not summed here for the same reason.
///
/// THE COUNT IS DELIBERATELY NOT WRITTEN HERE. A figure in prose beside a list that
/// moves is a figure that goes stale silently. The list below is the count.
///
/// EACH IS A REQUIRED KEY IN THE VERSION THAT CARRIES IT. Schema 4 carries the first
/// four and schema 5 adds <see cref="HeldBackFileNotConfirmed"/>. A receiver can start
/// requiring a key only while no release sends its version; after that, requiring it
/// would reject every report from that release, so it could never be required at all
/// and a machine could stop sending it with nothing to see. Receiver deployed first,
/// client second.
///
/// THE KEYS AFTER THE CAUSES ARE <see cref="ScanInfo"/>'S KEYS OF THE SAME NAMES, FOR THE
/// CHECK MADE WHEN MOVE OR DELETE IS CLICKED: the drives and shares its declared-product
/// screen gave up and kept a file at, by route, the files it kept at them and the waits it
/// made (<see cref="ReverifyResult.SourceRootsGivenUpKeepingFiles"/>,
/// <see cref="ReverifyResult.SourceWaitCount"/>), each read as the scan's is. The check
/// gives up its own drives and shares, whatever the scan before it gave up. Every file the
/// files count takes in is held back as <see cref="HeldBackFileNotConfirmed"/> or
/// <see cref="HeldBackOwnershipUnestablished"/> and counted there, so it is a part of those
/// two and never added to them. All of them are nought on a scan-only report.
/// </summary>
/// <param name="HeldBackLackingProgram">
/// The sixth cause of a file held back: a superseded patch's file kept because a program the
/// patch is for does not hold it (<see cref="HeldBackReasons.LackingProgram"/>). With it the six
/// causes add up to the files the checks held back. Appended last, with the counts below.
/// </param>
/// <param name="HeldBackByLaterChecksCount">
/// The part of the six causes that a check made in the middle of the batch held back, never added
/// to them (<see cref="MoveResult.HeldBack"/>, <see cref="DeleteResult.HeldBack"/>).
/// </param>
/// <param name="FullCheckCount">
/// Full checks of the files the batch began, the first check's included
/// (<see cref="BatchCheckCounts.ChecksMade"/>, the first check's and the later ones').
/// </param>
/// <param name="FullCheckNotStandingCount">Of those, the ones thrown away because Windows Installer was busy or its records changed while the check ran.</param>
/// <param name="FullCheckMs">The time spent in all of them.</param>
/// <param name="LaterFullCheckCount">The full checks begun after the first one stood.</param>
/// <param name="InstallerWaitMs">The time spent waiting for Windows Installer, the first check's wait included.</param>
/// <param name="WaitsForMutexCount">Waits that began on the Windows Installer mutex being held.</param>
/// <param name="WaitsForInProgressKeyCount">Waits that began on the InProgress registry key.</param>
/// <param name="WaitsForInProgressFileCount">Waits that began on Windows Installer's in-progress file.</param>
/// <param name="WaitsForServiceCount">Waits that began on the Windows Installer service running.</param>
/// <param name="SettleCount">
/// Times a look was not clean, or a file held was not as the check read it, and the batch checked its
/// files again (<see cref="BatchRunCounts.Settles"/>). Each counts under one of the seven below or
/// under <paramref name="SettlesForChangedSinceCheckCount"/>, which add up to it.
/// </param>
/// <param name="SettlesForRecordsChangedCount">
/// Those whose look found the records changed, a change of which accounts' registry hives are loaded
/// (an account signing in or out) among them.
/// </param>
/// <param name="SettlesForWatchUnestablishedCount">Those whose look found the watch on the records not established.</param>
/// <param name="SettlesForMutexCount">Those whose look found the Windows Installer mutex held.</param>
/// <param name="SettlesForInProgressKeyCount">Those whose look found the InProgress registry key.</param>
/// <param name="SettlesForInProgressFileCount">Those whose look found Windows Installer's in-progress file.</param>
/// <param name="SettlesForServiceCount">Those whose look found the Windows Installer service running.</param>
/// <param name="SettlesForOtherSignalCount">Those whose look found any other sign of Windows Installer, a read refused or unanswered among them.</param>
/// <param name="SettlesForRecordsChangedNotBusyCount">
/// Of <paramref name="SettlesForRecordsChangedCount"/>, those whose check call returned having
/// found Windows Installer not busy at every read it made of it
/// (<see cref="BatchRunCounts.SettlesForRecordsChangedNotBusy"/>). A settle whose check call threw
/// or was cancelled is not among them.
/// </param>
/// <param name="FullChecksForRecordsChangedNotBusyCount">The full checks those settles began.</param>
/// <param name="FullChecksForRecordsChangedNotBusyMs">The time spent in them.</param>
/// <param name="PutBackCount">Files put back in their place because the look made with them out of it was not clean.</param>
/// <param name="InUseAtTakeCount">Files refused as in use when they were opened or taken, on their first try.</param>
/// <param name="InUseTakenAtSecondTryCount">Of those, the files moved or deleted at the one more try after the last file.</param>
/// <param name="FilesNotFinishedCount">
/// Files of the batch neither moved nor deleted, filed as an error or held back, because the batch
/// ended or was cancelled first. With <paramref name="FilesProcessed"/>, <paramref name="FilesFailed"/>
/// and <paramref name="HeldBackByLaterChecksCount"/> it adds up to the files the first check handed
/// over. For a batch whose first check never stood, every file the check was given.
/// </param>
/// <param name="MovedByCopyCount">Files a Move sent to its destination by copying them. Nought for a Delete.</param>
/// <param name="CopiesMadeAgainCount">Copies a Move began again because the file had changed since the last. Nought for a Delete.</param>
/// <param name="SettlesForChangedSinceCheckCount">
/// Settles begun because a file held was not as the standing check read it, by its identity, length,
/// last-write time or change time, or could not be read when it was held
/// (<see cref="BatchRunCounts.SettlesForChangedSinceCheck"/>). Appended after <see cref="CopiesMadeAgainCount"/>, with the four below.
/// </param>
/// <param name="FilesRefusedUnreadAtTakeCount">
/// Of <paramref name="FilesFailed"/>, the files filed as an IO failure because they could not be read
/// when they were held, for the second time in the batch (<see cref="BatchRunCounts.FilesRefusedUnreadAtTake"/>).
/// </param>
/// <param name="BaselineReadsFailedCount">
/// Readings of a file that failed in the checks that stood, one for each file in each such check, so
/// that the file was not compared when it was held under that check
/// (<see cref="BatchCheckCounts.BaselineReadsFailed"/>, the first check's and the later ones').
/// </param>
/// <param name="FilesRefusedChangedAtTakeCount">
/// Of <paramref name="FilesFailed"/>, the files filed as having kept changing because they were not as
/// the check read them when they were held, for the third time in the batch
/// (<see cref="BatchRunCounts.FilesRefusedChangedAtTake"/>). Each begins no settle, so none is in
/// <paramref name="SettleCount"/>.
/// </param>
/// <param name="FilesRefusedCopyKeptChangingCount">
/// Of <paramref name="FilesFailed"/>, the files a Move filed as having kept changing because each of
/// three copies made of the file differed from it when it came to be taken
/// (<see cref="BatchRunCounts.FilesRefusedCopyKeptChanging"/>). Nought for a Delete.
/// </param>
/// <param name="EndedReason">
/// Why the batch ended before its last file, as <see cref="OperationEndedReasons"/> labels it, or
/// <c>none</c> where it did not, a cancelled batch included, whose cancel is its
/// <paramref name="Outcome"/>.
/// </param>
/// <param name="PutBackTask">
/// What became of the batch's start-up put-back task, as <see cref="PutBackTaskLabels"/> labels it:
/// <c>none</c> where none was asked for, which is every scan-only operation and every batch that
/// made no folder.
/// </param>
/// <param name="PutBackTaskError">
/// The Windows error behind <paramref name="PutBackTask"/> where it is <c>failed</c> and the
/// failure carried one, from Task Scheduler or from reading what the task would run;
/// otherwise null.
/// </param>
/// <param name="PutBackTaskRefusedAt">
/// Which object the permission test refused to let the task name, as <see cref="PutBackTaskRefusedAtLabels"/>
/// labels it: <c>none</c> unless <paramref name="PutBackTask"/> is <c>powerShellWritable</c>. No path.
/// </param>
/// <param name="PutBackTaskRefusedWhy">
/// What the test found wrong there, as <see cref="PutBackTaskRefusedWhyLabels"/> labels it: <c>none</c>
/// where <paramref name="PutBackTaskRefusedAt"/> is.
/// </param>
/// <param name="PutBackTaskRefusedFor">
/// Whose permission it was, as <see cref="PutBackTaskRefusedForLabels"/> labels it: <c>none</c> where
/// the finding names no one. No name and no SID.
/// </param>
/// <param name="SpareCopiesLeftCount">
/// FILES: the copies a Move by copy left in the Move folder while the original stayed in the Installer
/// folder (<see cref="MoveResult.SpareCopiesLeft"/>). 0 for a Delete and for a scan-only report. NOT THE
/// SAME FILES AS THE <c>SpareCopyStayed</c> ERROR BUCKET, in either direction: a copy discarded where the
/// Move ends on an exception, a cancel, a host stop or an ended reason is listed with no error filed,
/// and a later file whose destination name is a spare copy already left in the batch files the error and
/// adds no copy.
/// </param>
public sealed record OperationInfo(
    string Kind,
    string Outcome,
    long DurationMs,
    int FilesProcessed,
    int FilesFailed,
    long BytesFreed,
    IReadOnlyList<ErrorBucket> Errors,
    string? MoveDestinationKind,
    int HeldBackReclaimed,
    int HeldBackRecordsChanged,
    int HeldBackRecordsUnreadable,
    int HeldBackOwnershipUnestablished,
    int HeldBackFileNotConfirmed,
    int SourcesGivenUpStoppedCount,
    int SourcesGivenUpNoAnswerCount,
    int SourcesGivenUpSlowFailureCount,
    int SourcesGivenUpFailedReadsCount,
    int SourcesGivenUpReadTimeCount,
    int FilesKeptForSourcesGivenUpCount,
    int SourceWaitsShownCount,
    int HeldBackLackingProgram,
    int HeldBackByLaterChecksCount,
    int FullCheckCount,
    int FullCheckNotStandingCount,
    long FullCheckMs,
    int LaterFullCheckCount,
    long InstallerWaitMs,
    int WaitsForMutexCount,
    int WaitsForInProgressKeyCount,
    int WaitsForInProgressFileCount,
    int WaitsForServiceCount,
    int SettleCount,
    int SettlesForRecordsChangedCount,
    int SettlesForWatchUnestablishedCount,
    int SettlesForMutexCount,
    int SettlesForInProgressKeyCount,
    int SettlesForInProgressFileCount,
    int SettlesForServiceCount,
    int SettlesForOtherSignalCount,
    int SettlesForRecordsChangedNotBusyCount,
    int FullChecksForRecordsChangedNotBusyCount,
    long FullChecksForRecordsChangedNotBusyMs,
    int PutBackCount,
    int InUseAtTakeCount,
    int InUseTakenAtSecondTryCount,
    int FilesNotFinishedCount,
    int MovedByCopyCount,
    int CopiesMadeAgainCount,
    int SettlesForChangedSinceCheckCount,
    int FilesRefusedUnreadAtTakeCount,
    int BaselineReadsFailedCount,
    int FilesRefusedChangedAtTakeCount,
    int FilesRefusedCopyKeptChangingCount,
    string EndedReason,
    string PutBackTask,
    int? PutBackTaskError,
    string PutBackTaskRefusedAt,
    string PutBackTaskRefusedWhy,
    string PutBackTaskRefusedFor,
    int SpareCopiesLeftCount)
{
    // Every held-back cause, every give-up count and every count of the batch nought, no
    // check having run.
    public static OperationInfo ScanOnly() =>
        new(OperationKinds.Scan, OperationOutcomes.NoFiles, 0, 0, 0, 0,
            Array.Empty<ErrorBucket>(), null, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0,
            OperationEndedReasons.None, PutBackTaskLabels.None, null,
            PutBackTaskRefusedAtLabels.None, PutBackTaskRefusedWhyLabels.None, PutBackTaskRefusedForLabels.None, 0);

    /// <summary>
    /// The operation block of a Move. <paramref name="check"/> is the result of the check made
    /// when Move was clicked, with what the checks made in the middle of the batch held back
    /// added to it, and <paramref name="firstCheck"/> the counts of the call that made it.
    /// <paramref name="destinationLost"/> is true for a Move the destination guard stopped
    /// part-way (<see cref="Services.MoveAbortedException"/>), whose result carries no end.
    /// </summary>
    public static OperationInfo FromMove(MoveResult result, long bytesFreed, long durationMs,
        string moveDestinationKind, ReverifyResult check, BatchCheckCounts firstCheck,
        bool destinationLost = false) =>
        Build(OperationKinds.Move, result.MovedCount, result.Errors, result.Cancelled,
            destinationLost ? OperationEndedReasons.DestinationLost : OperationEndedReasons.For(result.Ended),
            bytesFreed, durationMs, moveDestinationKind, check, firstCheck, result.CheckCounts,
            result.Counts, result.HeldBack.Count, result.PutBackTask, result.SpareCopiesLeft.Count);

    /// <summary>
    /// The operation block of a Delete, <paramref name="check"/> and
    /// <paramref name="firstCheck"/> being as <see cref="FromMove"/> takes them.
    /// </summary>
    public static OperationInfo FromDelete(DeleteResult result, long bytesFreed, long durationMs,
        ReverifyResult check, BatchCheckCounts firstCheck) =>
        Build(OperationKinds.Delete, result.DeletedCount, result.Errors, result.Cancelled,
            OperationEndedReasons.For(result.Ended), bytesFreed, durationMs, null, check, firstCheck,
            result.CheckCounts, result.Counts, result.HeldBack.Count, result.PutBackTask, 0);

    /// <summary>
    /// The operation block of a Move or Delete whose first check never stood
    /// (<see cref="BatchCheckResult.Ended"/>): nothing was moved, deleted or held back, the
    /// counts are the check's, and every one of the <paramref name="fileCount"/> files the check
    /// was given is counted as not finished with.
    /// </summary>
    public static OperationInfo NotStarted(string kind, string? moveDestinationKind, BatchCheckResult firstCheck,
        int fileCount, long durationMs) =>
        Build(kind, 0, Array.Empty<FileOperationError>(), cancelled: false,
            OperationEndedReasons.For(firstCheck.Ended), 0, durationMs, moveDestinationKind,
            new ReverifyResult(Array.Empty<string>(), Array.Empty<string>()), firstCheck.Counts,
            default, new BatchRunCounts(FilesNotFinished: fileCount), 0, default, 0);

    private static OperationInfo Build(
        string kind, int processed, IReadOnlyList<FileOperationError> errors, bool cancelled, string endedReason,
        long bytesFreed, long durationMs, string? moveDestinationKind, ReverifyResult check,
        BatchCheckCounts first, BatchCheckCounts later, BatchRunCounts run, int heldBackByLaterChecks,
        PutBackTaskMade putBack, int spareCopiesLeft)
    {
        var heldBack = check.Reasons;
        // Only a refusal on permissions has a place, a reason and an owner to report.
        var refusal = putBack.Outcome == PutBackTaskOutcome.PowerShellWritable ? putBack.Refusal : default;
        var givenUp = SourcesGivenUpCounts.Of(check);
        var checks = first + later;
        return new(
            kind,
            OutcomeOf(processed, errors.Count, endedReason, cancelled),
            durationMs,
            processed,
            errors.Count,
            bytesFreed,
            BucketErrors(errors),
            moveDestinationKind,
            heldBack.Reclaimed,
            heldBack.RecordsChanged,
            heldBack.RecordsUnreadable,
            heldBack.OwnershipUnestablished,
            heldBack.FileNotConfirmed,
            givenUp.Stopped,
            givenUp.NoAnswer,
            givenUp.SlowFailure,
            givenUp.FailedReads,
            givenUp.ReadTime,
            givenUp.FilesKept,
            givenUp.WaitsShown,
            heldBack.LackingProgram,
            heldBackByLaterChecks,
            checks.ChecksMade,
            checks.ChecksThatDidNotStand,
            checks.CheckMilliseconds,
            later.ChecksMade,
            checks.WaitMilliseconds,
            checks.WaitsForMutex,
            checks.WaitsForInProgressKey,
            checks.WaitsForInProgressFile,
            checks.WaitsForService,
            run.Settles,
            run.SettlesForRecordsChanged,
            run.SettlesForWatchUnestablished,
            run.SettlesForMutex,
            run.SettlesForInProgressKey,
            run.SettlesForInProgressFile,
            run.SettlesForService,
            run.SettlesForOtherSignal,
            run.SettlesForRecordsChangedNotBusy,
            run.ChecksForRecordsChangedNotBusy,
            run.CheckMillisecondsForRecordsChangedNotBusy,
            run.PutBacks,
            run.InUseAtTake,
            run.InUseTakenAtSecondTry,
            run.FilesNotFinished,
            run.MovedByCopy,
            run.CopiesMadeAgain,
            run.SettlesForChangedSinceCheck,
            run.FilesRefusedUnreadAtTake,
            checks.BaselineReadsFailed,
            run.FilesRefusedChangedAtTake,
            run.FilesRefusedCopyKeptChanging,
            endedReason,
            PutBackTaskLabels.For(putBack.Outcome),
            putBack.Outcome == PutBackTaskOutcome.Failed ? putBack.WindowsError : null,
            PutBackTaskRefusedAtLabels.For(refusal.At),
            PutBackTaskRefusedWhyLabels.For(refusal.Why),
            PutBackTaskRefusedForLabels.For(refusal.For),
            spareCopiesLeft);
    }

    /// <summary>
    /// The outcome label: <c>endedEarly</c> for a batch that ended before its last file,
    /// <c>cancelled</c> for one the person or the host stopped, and otherwise
    /// <see cref="ClassifyOutcome"/>'s answer for a batch that reached its end.
    /// </summary>
    private static string OutcomeOf(int processed, int failed, string endedReason, bool cancelled) =>
        endedReason != OperationEndedReasons.None ? OperationOutcomes.EndedEarly
        : cancelled ? OperationOutcomes.Cancelled
        : ClassifyOutcome(processed, failed);

    /// <summary>
    /// The outcome label of a batch that reached its end, decided from the two counts it
    /// reports and nothing else. Deliberately the same rule as
    /// <see cref="Helpers.CliContract.ClassifyFileOperation"/>, which reaches
    /// the same three answers for the CLI's exit code: the two surfaces
    /// describe one operation and must agree about it.
    ///
    /// No candidate total is taken. Those two counts ARE the batch that was
    /// attempted, whereas any total handed in from outside describes an
    /// earlier moment, and the act-time re-verify sits between the two: it can
    /// hold a candidate back, so a scan-shaped total exceeds what was attempted
    /// and "everything failed" stops being expressible as failed == total. That
    /// is what silently retired the failed label once, and a rule that reads
    /// only its own batch cannot be broken again by a stage landing between the
    /// scan and the act.
    /// </summary>
    private static string ClassifyOutcome(int processed, int failed)
    {
        if (failed == 0) return OperationOutcomes.Complete;
        if (processed > 0) return OperationOutcomes.Partial;
        return OperationOutcomes.Failed;
    }

    private static IReadOnlyList<ErrorBucket> BucketErrors(IReadOnlyList<FileOperationError> errors)
    {
        if (errors.Count == 0) return Array.Empty<ErrorBucket>();
        return errors
            .GroupBy(e => e.GetType().Name)
            .Select(g => new ErrorBucket(g.Key, g.Count()))
            .OrderByDescending(b => b.Count)
            .ToList();
    }
}

/// <summary>
/// The drives and shares one pass of the declared-product screen gave up and kept a file at,
/// counted by the route each was given up by, with the files kept at them and the waits the
/// pass made: the counts <see cref="ScanInfo"/> and <see cref="OperationInfo"/> each end with,
/// read for both off one expression.
/// </summary>
internal readonly record struct SourcesGivenUpCounts(
    int Stopped,
    int NoAnswer,
    int SlowFailure,
    int FailedReads,
    int ReadTime,
    int FilesKept,
    int WaitsShown)
{
    /// <summary>The counts for a scan.</summary>
    internal static SourcesGivenUpCounts Of(ScanResult scan) =>
        Count(scan.SourceRootsGivenUpKeepingFiles, scan.SourceWaitCount);

    /// <summary>The counts for the check made when Move or Delete is clicked.</summary>
    internal static SourcesGivenUpCounts Of(ReverifyResult check) =>
        Count(check.SourceRootsGivenUpKeepingFiles, check.SourceWaitCount);

    /// <summary>
    /// Counts each root in <paramref name="keepingFiles"/> under its route, and adds up the
    /// files kept at them.
    ///
    /// A ROUTE WITH NO COUNT HERE THROWS, so the first report meeting it fails rather than
    /// sending counts that add up to less than the drives and shares the pass gave up.
    /// A member added to <see cref="SourceRootGiveUpRoute"/> gains a count here, and a key in
    /// both report blocks, in the same edit.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A root given up by a route with no count, which is a defect in this type and not a
    /// machine state.
    /// </exception>
    private static SourcesGivenUpCounts Count(IReadOnlyList<SourceRootGivenUp> keepingFiles, int waits)
    {
        var counts = new SourcesGivenUpCounts(0, 0, 0, 0, 0, 0, waits);
        foreach (var root in keepingFiles)
        {
            counts = root.Route switch
            {
                SourceRootGiveUpRoute.StoppedWaiting => counts with { Stopped = counts.Stopped + 1 },
                SourceRootGiveUpRoute.NoAnswer => counts with { NoAnswer = counts.NoAnswer + 1 },
                SourceRootGiveUpRoute.SlowFailure => counts with { SlowFailure = counts.SlowFailure + 1 },
                SourceRootGiveUpRoute.FailedReadsAddUp => counts with { FailedReads = counts.FailedReads + 1 },
                SourceRootGiveUpRoute.ReadsAddUp => counts with { ReadTime = counts.ReadTime + 1 },
                _ => throw new ArgumentOutOfRangeException(nameof(keepingFiles), root.Route,
                    "A give-up route with no count. Add it to SourcesGivenUpCounts, and a key for it to "
                    + "both blocks of the opt-in report, in the same edit as the enum member."),
            };
            counts = counts with { FilesKept = counts.FilesKept + root.FilesKept };
        }

        return counts;
    }
}

/// <summary>
/// One error category in a result-log operation: the category name and how
/// many files fell into it, and nothing else. The category name is the error
/// record's type name, so it is a value the receiver allowlists.
/// </summary>
public sealed record ErrorBucket(string Category, int Count);

public static class OperationKinds
{
    public const string Scan = "scan";
    public const string Move = "move";
    public const string Delete = "delete";
}

public static class OperationOutcomes
{
    public const string Complete = "complete";
    public const string Partial = "partial";
    public const string Failed = "failed";
    public const string NoFiles = "noFiles";
    public const string Cancelled = "cancelled";
    public const string EndedEarly = "endedEarly";
}

/// <summary>
/// The <c>followUp</c> mark of a follow-up report: how many files the earlier report's scan held
/// back because a Windows Installer in-progress signal was set, and the label of that signal. It
/// carries nothing that identifies the earlier report.
/// </summary>
/// <param name="EarlierWithheldScanSignalCount">The earlier report's <c>scan.withheldScanSignalCount</c>.</param>
/// <param name="EarlierScanSignalReason">The earlier report's <c>scan.scanSignalReason</c>.</param>
public sealed record FollowUpInfo(int EarlierWithheldScanSignalCount, string EarlierScanSignalReason);

/// <summary>The labels of <see cref="ScanInfo.ScanSignalReason"/>.</summary>
public static class ScanSignalReasons
{
    public const string None = "none";
    public const string NotAsked = "notAsked";
    public const string MsiExecuteMutexHeld = "msiExecuteMutexHeld";
    public const string MsiExecuteMutexAccessRefused = "msiExecuteMutexAccessRefused";
    public const string InstallerInProgress = "installerInProgress";
    public const string PendingRenameInCache = "pendingRenameInCache";
    public const string PendingRenameUnresolved = "pendingRenameUnresolved";
    public const string RegistryCheckUnreadable = "registryCheckUnreadable";
    public const string InstallerInProgressMarker = "installerInProgressMarker";
    public const string InstallerInProgressMarkerAccessRefused = "installerInProgressMarkerAccessRefused";
    public const string MsiExecuteMutexUnreadable = "msiExecuteMutexUnreadable";
    public const string InstallerServiceRunning = "installerServiceRunning";
    public const string InstallerServiceUnreadable = "installerServiceUnreadable";

    /// <summary>
    /// The label for what the scan's read of the signals answered: <see cref="NotAsked"/> where
    /// <paramref name="read"/> is null, <see cref="None"/> where it did not block, and otherwise the
    /// label of the reason that blocked.
    ///
    /// A REASON WITH NO LABEL HERE THROWS, so the first report meeting it fails rather than
    /// sending a label the receiver does not know. A member added to
    /// <see cref="PendingRebootReason"/> gains a label here, and in the receiver's list, in the same edit.
    /// The last two labels are given only by the read of the busy signals alone, which a scan does not
    /// make, so they are here to keep the mapping total.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A reason with no label, a defect in this type.</exception>
    internal static string For(PendingRebootResult? read) =>
        read is null ? NotAsked
        : !read.IsBlocked ? None
        : read.Reason switch
        {
            PendingRebootReason.MsiExecuteMutexHeld => MsiExecuteMutexHeld,
            PendingRebootReason.MsiExecuteMutexAccessRefused => MsiExecuteMutexAccessRefused,
            PendingRebootReason.InstallerInProgress => InstallerInProgress,
            PendingRebootReason.PendingRenameInCache => PendingRenameInCache,
            PendingRebootReason.PendingRenameUnresolved => PendingRenameUnresolved,
            PendingRebootReason.RegistryCheckUnreadable => RegistryCheckUnreadable,
            PendingRebootReason.InstallerInProgressMarker => InstallerInProgressMarker,
            PendingRebootReason.InstallerInProgressMarkerAccessRefused => InstallerInProgressMarkerAccessRefused,
            PendingRebootReason.MsiExecuteMutexUnreadable => MsiExecuteMutexUnreadable,
            PendingRebootReason.InstallerServiceRunning => InstallerServiceRunning,
            PendingRebootReason.InstallerServiceUnreadable => InstallerServiceUnreadable,
            { } reason => throw new ArgumentOutOfRangeException(nameof(read), reason,
                "A signal reason with no report label. Add it here and to the receiver's list in the same edit."),
            null => throw new ArgumentOutOfRangeException(nameof(read), "A blocked read with no reason."),
        };
}

/// <summary>The labels of <see cref="OperationInfo.EndedReason"/>.</summary>
public static class OperationEndedReasons
{
    public const string None = "none";
    public const string SignalNotClearing = "signalNotClearing";
    public const string WaitBound = "waitBound";
    public const string RecordsKeptChanging = "recordsKeptChanging";
    public const string WatchNotArmed = "watchNotArmed";
    public const string BatchFolderNotMade = "batchFolderNotMade";
    public const string CheckFailed = "checkFailed";
    public const string DestinationLost = "destinationLost";

    /// <summary>
    /// The label for <paramref name="ended"/>, or <see cref="None"/> where the batch did not end.
    ///
    /// A REASON WITH NO LABEL HERE THROWS, so the first report meeting it fails rather than
    /// sending a label the receiver does not know. A member added to
    /// <see cref="BatchEndReason"/> gains a label here, and in the receiver's list, in the same edit.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A reason with no label, a defect in this type.</exception>
    internal static string For(BatchEnd? ended) => ended?.Reason switch
    {
        null => None,
        BatchEndReason.SignalWaitCannotClear => SignalNotClearing,
        BatchEndReason.WaitBoundReached => WaitBound,
        BatchEndReason.RecordsKeptChanging => RecordsKeptChanging,
        BatchEndReason.WatchUnavailable => WatchNotArmed,
        BatchEndReason.InHandFolderUnavailable => BatchFolderNotMade,
        BatchEndReason.CheckFailed => CheckFailed,
        { } reason => throw new ArgumentOutOfRangeException(nameof(ended), reason,
            "A batch end with no report label. Add it here and to the receiver's list in the same edit."),
    };
}

/// <summary>The labels of <see cref="OperationInfo.PutBackTask"/>.</summary>
public static class PutBackTaskLabels
{
    public const string None = "none";
    public const string MadePowerShell = "madePowerShell";
    public const string Failed = "failed";
    public const string PowerShellWritable = "powerShellWritable";
    public const string PowerShellMissing = "powerShellMissing";
    public const string NotOnWindowsVolume = "notOnWindowsVolume";

    /// <summary>
    /// The label for <paramref name="outcome"/>.
    ///
    /// AN OUTCOME WITH NO LABEL HERE THROWS, so the first report meeting it fails rather than
    /// sending a label the receiver does not know. A member added to
    /// <see cref="PutBackTaskOutcome"/> gains a label here, and in the receiver's list, in the same edit.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">An outcome with no label, a defect in this type.</exception>
    internal static string For(PutBackTaskOutcome outcome) => outcome switch
    {
        PutBackTaskOutcome.NotAsked => None,
        PutBackTaskOutcome.MadePowerShell => MadePowerShell,
        PutBackTaskOutcome.Failed => Failed,
        PutBackTaskOutcome.PowerShellWritable => PowerShellWritable,
        PutBackTaskOutcome.PowerShellMissing => PowerShellMissing,
        PutBackTaskOutcome.NotOnWindowsVolume => NotOnWindowsVolume,
        _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome,
            "A put-back task outcome with no report label. Add it here and to the receiver's list in the same edit."),
    };
}

/// <summary>The labels of <see cref="OperationInfo.PutBackTaskRefusedAt"/>.</summary>
public static class PutBackTaskRefusedAtLabels
{
    public const string None = "none";
    public const string Exe = "exe";
    public const string ExeConfig = "exeConfig";
    public const string ExeFolder = "exeFolder";
    public const string InsideFile = "insideFile";
    public const string InsideFolder = "insideFolder";
    public const string AboveWindowsPowerShell = "aboveWindowsPowerShell";
    public const string AboveSystem32 = "aboveSystem32";
    public const string AboveWindows = "aboveWindows";
    public const string AboveRoot = "aboveRoot";
    public const string DotNetRuntime = "dotNetRuntime";
    public const string Gac = "gac";
    public const string NativeImages = "nativeImages";
    public const string System32File = "system32File";
    public const string AmsiProvider = "amsiProvider";
    public const string Unknown = "unknown";

    /// <summary>
    /// The label for <paramref name="at"/>. A member with no label here throws, so the first report
    /// meeting it fails rather than sending a label the receiver does not know; a member added to
    /// <see cref="PutBackTaskRefusedAt"/> gains a label here, and in the receiver's list, in the same edit.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">A member with no label, a defect in this type.</exception>
    internal static string For(PutBackTaskRefusedAt at) => at switch
    {
        PutBackTaskRefusedAt.None => None,
        PutBackTaskRefusedAt.Exe => Exe,
        PutBackTaskRefusedAt.ExeConfig => ExeConfig,
        PutBackTaskRefusedAt.ExeFolder => ExeFolder,
        PutBackTaskRefusedAt.InsideFile => InsideFile,
        PutBackTaskRefusedAt.InsideFolder => InsideFolder,
        PutBackTaskRefusedAt.AboveWindowsPowerShell => AboveWindowsPowerShell,
        PutBackTaskRefusedAt.AboveSystem32 => AboveSystem32,
        PutBackTaskRefusedAt.AboveWindows => AboveWindows,
        PutBackTaskRefusedAt.AboveRoot => AboveRoot,
        PutBackTaskRefusedAt.DotNetRuntime => DotNetRuntime,
        PutBackTaskRefusedAt.Gac => Gac,
        PutBackTaskRefusedAt.NativeImages => NativeImages,
        PutBackTaskRefusedAt.System32File => System32File,
        PutBackTaskRefusedAt.AmsiProvider => AmsiProvider,
        PutBackTaskRefusedAt.Unknown => Unknown,
        _ => throw new ArgumentOutOfRangeException(nameof(at), at,
            "A refused-at class with no report label. Add it here and to the receiver's list in the same edit."),
    };
}

/// <summary>The labels of <see cref="OperationInfo.PutBackTaskRefusedWhy"/>.</summary>
public static class PutBackTaskRefusedWhyLabels
{
    public const string None = "none";
    public const string Owner = "owner";
    public const string Grant = "grant";
    public const string EntryKind = "entryKind";
    public const string NoList = "noList";
    public const string Unreadable = "unreadable";
    public const string WouldNotList = "wouldNotList";
    public const string TooDeep = "tooDeep";
    public const string Threw = "threw";

    /// <summary>The label for <paramref name="why"/>, as <see cref="PutBackTaskRefusedAtLabels.For"/> answers for its own.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A member with no label, a defect in this type.</exception>
    internal static string For(PutBackTaskRefusedWhy why) => why switch
    {
        PutBackTaskRefusedWhy.None => None,
        PutBackTaskRefusedWhy.Owner => Owner,
        PutBackTaskRefusedWhy.Grant => Grant,
        PutBackTaskRefusedWhy.EntryKind => EntryKind,
        PutBackTaskRefusedWhy.NoList => NoList,
        PutBackTaskRefusedWhy.Unreadable => Unreadable,
        PutBackTaskRefusedWhy.WouldNotList => WouldNotList,
        PutBackTaskRefusedWhy.TooDeep => TooDeep,
        PutBackTaskRefusedWhy.Threw => Threw,
        _ => throw new ArgumentOutOfRangeException(nameof(why), why,
            "A refused-why class with no report label. Add it here and to the receiver's list in the same edit."),
    };
}

/// <summary>The labels of <see cref="OperationInfo.PutBackTaskRefusedFor"/>.</summary>
public static class PutBackTaskRefusedForLabels
{
    public const string None = "none";
    public const string Account = "account";
    public const string Users = "users";
    public const string AuthenticatedUsers = "authenticatedUsers";
    public const string Everyone = "everyone";
    public const string Interactive = "interactive";
    public const string CreatorOwner = "creatorOwner";
    public const string Service = "service";
    public const string AppPackage = "appPackage";
    public const string Other = "other";

    /// <summary>The label for <paramref name="whose"/>, as <see cref="PutBackTaskRefusedAtLabels.For"/> answers for its own.</summary>
    /// <exception cref="ArgumentOutOfRangeException">A member with no label, a defect in this type.</exception>
    internal static string For(PutBackTaskRefusedFor whose) => whose switch
    {
        PutBackTaskRefusedFor.None => None,
        PutBackTaskRefusedFor.Account => Account,
        PutBackTaskRefusedFor.Users => Users,
        PutBackTaskRefusedFor.AuthenticatedUsers => AuthenticatedUsers,
        PutBackTaskRefusedFor.Everyone => Everyone,
        PutBackTaskRefusedFor.Interactive => Interactive,
        PutBackTaskRefusedFor.CreatorOwner => CreatorOwner,
        PutBackTaskRefusedFor.Service => Service,
        PutBackTaskRefusedFor.AppPackage => AppPackage,
        PutBackTaskRefusedFor.Other => Other,
        _ => throw new ArgumentOutOfRangeException(nameof(whose), whose,
            "A refused-for class with no report label. Add it here and to the receiver's list in the same edit."),
    };
}

public static class MoveDestinationKinds
{
    public const string SameDrive = "sameDrive";
    public const string DifferentFixedDrive = "differentFixedDrive";
    public const string RemovableDrive = "removableDrive";
    public const string UncShare = "uncShare";
    public const string Unknown = "unknown";
}
