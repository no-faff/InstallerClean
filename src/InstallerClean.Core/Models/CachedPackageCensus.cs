namespace InstallerClean.Models;

/// <summary>
/// What one pass of the declared-product check found about the conditions under which it
/// holds back every installation package it would otherwise let through, as
/// <see cref="Services.DeclaredProductOutcome.SecondCopyUnestablished"/>. Counts of listed
/// installations, and of files, and nothing naming either.
///
/// THE FIRST CONDITION IS AN INSTALLATION THAT SETS THE HOLD: one whose cached package does
/// not say which product it declares, whose own record does not show an ordinary
/// installation, which is not shown to have no package for Windows Installer to open
/// (<see cref="ReleasedOpensNoPackage"/>), and which, where it records no cached package, has
/// an <c>InstallProperties</c> key that does not show it records none as well, or a source the
/// check cannot rule out (<see cref="ReleasedBySources"/>). The check looks for the cached
/// package of every installation the caller listed, once, the first time an installation
/// package reaches that step, reads the record of each one whose cached package gave no product
/// code, other than one with no package to open, and reads the <c>InstallProperties</c> key, and
/// where that records none the sources, of each of those recording no cached package whose
/// record does not show an ordinary installation.
/// The count is taken there, before any file's verdict, so an installation is counted as
/// setting the hold whether or not any installation package was then let through for it to
/// hold back. Each such installation is counted once among the five members saying what its
/// cached package gave, and once among the three saying why its record did not settle it, so
/// the two groups add up to the same figure. One recording no cached package is also counted
/// once among the four saying what kept it, <see cref="KeptNoneRecordedOtherAnswer"/>,
/// <see cref="KeptNoneRecordedRegistryDisagrees"/>, <see cref="KeptNoneRecordedSourcesNotRuledOut"/>
/// and <see cref="KeptNoneRecordedProductCodeMayDiffer"/>, which add up to
/// <see cref="KeptNoneRecorded"/>.
///
/// AN ORDINARY INSTALLATION SETS THE HOLD TOO where its cached package does not say which product
/// it declares, the package code its record holds did not read as a GUID both through Windows
/// Installer and from the registry, and its sources could not be ruled out. It is counted in
/// <see cref="KeptOrdinaryPackageCodeNotRuledOut"/>, among those its record released
/// (<see cref="ReleasedOrdinary"/>) and in <see cref="ListedChecked"/>, and in none of the groups
/// above that set the hold.
///
/// THE SECOND CONDITION IS READ ONLY WHERE NO INSTALLATION SETS THE HOLD: an installation the
/// caller could not rule out as a second copy of a program whose packages cannot all be seen.
/// The check reads those installations one at a time, the first time an installation package
/// the answer about its own product lets through reaches that step, and stops at the first one
/// whose packages it cannot see. That installation is counted in one of the nine members from
/// <see cref="UnseenPathUnreadable"/> to <see cref="UnseenSourceNotRuledOut"/> by the step that
/// stopped it, so at most one of them is above zero. This count too is taken before any file's
/// verdict. A package compared by name, in a folder on the network, under a drive letter at
/// which Windows reports no drive, on an optical or removable drive that answers that it is not
/// ready or has no media in it, or looked for by the media search, is looked at later, for each
/// file whose name it could be, and <see cref="UnseenByNameFiles"/> counts the files held back
/// where one cannot be ruled out.
///
/// A check built without its file readers reads no cached package and no second copy's
/// packages, and counts nothing. A check with them that cannot read sources counts that
/// under <see cref="UnseenSourceNotRuledOut"/>.
/// </summary>
/// <param name="ListedChecked">
/// The listed installations whose cached package the pass looked for: every one, where an
/// installation package reached that step, and none where none did.
/// </param>
/// <param name="KeptPathUnreadable">
/// Installations setting the hold for which Windows gave no answer about the cached package's
/// path: a read that failed, or an answer that it does not know the product in that account
/// and context.
/// </param>
/// <param name="KeptNoneRecorded">
/// Installations setting the hold that record no cached package: the path read as empty, or as
/// a value the record does not carry. Each has an <c>InstallProperties</c> key that does not show
/// it records none as well, or a source the check cannot rule out, or no package at any source and
/// a record that does not settle which file its lost cached copy is.
/// </param>
/// <param name="KeptNotThere">
/// Installations setting the hold whose cached package's path names no file that is there, a
/// path naming a folder included.
/// </param>
/// <param name="KeptWouldNotRead">
/// Installations setting the hold whose cached package would not give up its product code: it
/// would not open, or its <c>Property</c> table or the value would not read.
/// </param>
/// <param name="KeptNoProductCode">
/// Installations setting the hold whose cached package read and declares no product code, or
/// one that is not a well-formed GUID, or read as a patch.
/// </param>
/// <param name="KeptAnotherAccount">
/// Installations setting the hold in a per-user context whose record is not read: one
/// recorded under the local system's account; one that is unmanaged and not shown to belong
/// to the account this process runs as (another account's, or one whose account, or this
/// process's, is not known); or one that is managed under a name that is not an account.
/// </param>
/// <param name="KeptPackageCodeUnanswered">
/// Installations setting the hold whose record's <c>PackageCode</c> did not read as a value.
/// </param>
/// <param name="KeptInstanceTypeNotOrdinary">
/// Installations setting the hold whose <c>PackageCode</c> read and whose <c>InstanceType</c>
/// read as a second instance, or did not read.
/// </param>
/// <param name="KeptPerMachine">The installations setting the hold that are in the per-machine context.</param>
/// <param name="ReleasedOrdinary">
/// Installations whose cached package did not say what it declares and whose own record shows
/// an ordinary installation, so they do not set the hold, except those counted in
/// <see cref="KeptOrdinaryPackageCodeNotRuledOut"/>, which are counted in no other count of the
/// installations setting it. One with no package for Windows
/// Installer to open is counted in <see cref="ReleasedOpensNoPackage"/> instead, and its record
/// is not read.
/// </param>
/// <param name="UnruledChecked">
/// The listed installations not ruled out as a second copy whose packages the pass looked for,
/// the one it stopped at included. None where an installation sets the hold, or where no
/// installation package the answer about its own product lets through reached that step.
/// </param>
/// <param name="UnseenPathUnreadable">
/// The read stopped at an installation for which Windows gave no answer about its cached
/// package's path.
/// </param>
/// <param name="UnseenNoneRecorded">
/// The read stopped at an installation that records no cached package and has a package to open,
/// and has an <c>InstallProperties</c> key that does not show it records none as well. One whose
/// key shows it, and whose sources stopped the read, is counted by the source step that stopped it.
/// </param>
/// <param name="UnseenNotThere">
/// The read stopped at an installation whose cached package's path names no file that is there.
/// </param>
/// <param name="UnseenWouldNotIdentify">
/// The read stopped at an installation whose cached package's volume and file ID would not read.
/// </param>
/// <param name="UnseenWouldNotRead">
/// The read stopped at an installation whose cached package would not give up its product
/// code, as for <see cref="KeptWouldNotRead"/>.
/// </param>
/// <param name="UnseenNoProductCode">
/// The read stopped at an installation whose cached package declares no product code, or one
/// that is not a well-formed GUID, or read as a patch.
/// </param>
/// <param name="UnseenPerUserUnmanaged">
/// The read stopped at an installation in another account's per-user unmanaged context, whose
/// source list is not read.
/// </param>
/// <param name="UnseenSourcesGivenUp">
/// The read stopped at a package in a folder an installation's sources name, refused for a drive
/// or share given up for the pass, whether before the read or by it.
/// </param>
/// <param name="UnseenSourceNotRuledOut">
/// The read stopped at an installation whose sources could not be ruled out for any other
/// reason: the check had no way to read them; its package name, source list or installed-from
/// folder would not read, held a form the check does not compare, or differed from what the
/// registry holds; or a package there would not identify and was not shown to be on another
/// volume than the Installer folder, or could be a file directly in the Installer folder.
/// </param>
/// <param name="UnseenPerMachine">
/// The read stopped at an installation in the per-machine context: one, where one of the nine
/// members from <see cref="UnseenPathUnreadable"/> to <see cref="UnseenSourceNotRuledOut"/> is
/// above zero and that installation is per-machine, and none otherwise.
/// </param>
/// <param name="UnseenByNameFiles">
/// Files held back because a package compared by name, which the sources of an
/// installation not ruled out as a second copy name, or of one counted in
/// <see cref="ReleasedBySources"/>, or are a package name of one counted in
/// <see cref="HeldByNameForUnreadablePackageCode"/>, and which the file could be by its name, could
/// not be ruled out.
/// </param>
/// <param name="ReleasedOpensNoPackage">
/// Installations which do not set the hold because Windows Installer has no package to open for
/// them, whatever their own record shows: per machine, recording no cached package, with no
/// source list, both by the API's answer and in the registry, and with no
/// <c>InstallProperties</c> key, or one recording no cached package whose <c>InstallSource</c> is
/// none, a web address or a folder shown not to be the Installer folder. One held by name for a
/// package code that is no GUID is counted in <see cref="HeldByNameForUnreadablePackageCode"/> instead.
/// </param>
/// <param name="ReleasedBySources">
/// Installations recording no cached package, with a package to open and a record that does not
/// show an ordinary installation, which do not set the hold because their <c>InstallProperties</c>
/// key records none as well and every package their sources name was seen or left to be compared
/// by name. Every installation package the answer about its own product lets through is compared
/// with those packages instead.
/// </param>
/// <param name="KeptNoneRecordedOtherAnswer">
/// Of the installations counted in <see cref="KeptNoneRecorded"/>, those per machine for which the
/// source-list API answered the question of its package name with an error other than
/// <c>ERROR_BAD_CONFIGURATION</c>, whichever of their <c>InstallProperties</c> key and their sources
/// then kept them.
/// </param>
/// <param name="KeptNoneRecordedRegistryDisagrees">
/// Of the installations counted in <see cref="KeptNoneRecorded"/> and not in
/// <see cref="KeptNoneRecordedOtherAnswer"/>, those whose registry does not agree with Windows
/// Installer: the installation's <c>InstallProperties</c> key holds a cached package, or, per
/// machine where the source-list API answered <c>ERROR_BAD_CONFIGURATION</c>, its
/// <c>SourceList</c> key is there; or a key could not be read.
/// Per user as well as per machine.
/// </param>
/// <param name="KeptNoneRecordedSourcesNotRuledOut">
/// Of the installations counted in <see cref="KeptNoneRecorded"/>, the rest: per user, or checked
/// without a registry reader, where the source-list API is not asked, or per machine with a package
/// name the API answered, and in each case a source that could not be ruled out, a drive or share
/// given up for the pass included, where the <c>InstallProperties</c> key records none as well or
/// was not read; or per machine with no source list, where the <c>InstallSource</c> that key
/// records could not be ruled out as the Installer folder. With
/// <see cref="KeptNoneRecordedOtherAnswer"/>, <see cref="KeptNoneRecordedRegistryDisagrees"/> and
/// <see cref="KeptNoneRecordedProductCodeMayDiffer"/> it adds up to <see cref="KeptNoneRecorded"/>.
/// </param>
/// <param name="KeptOrdinaryPackageCodeNotRuledOut">
/// Of the installations counted in <see cref="ReleasedOrdinary"/>, those that keep every
/// installation package all the same: the package code their record holds did not read as a GUID
/// both through Windows Installer and from the registry, and their sources could not be ruled out.
/// An installation with no package to open and no <c>InstallProperties</c> key whose package code
/// did not read both ways is counted here as well.
/// </param>
/// <param name="KeptNoneRecordedSourcesAnotherAccount">
/// Of the installations counted in <see cref="KeptNoneRecordedSourcesNotRuledOut"/>, those in
/// another account's per-user unmanaged context. The ten members from this one add up to
/// <see cref="KeptNoneRecordedSourcesNotRuledOut"/>, one for each installation.
/// </param>
/// <param name="KeptNoneRecordedSourcesInstallSourceNotRuledOut">
/// Those with no source list whose <c>InstallSource</c> could not be ruled out as the Installer
/// folder, or whose registry reading of it did not settle.
/// </param>
/// <param name="KeptNoneRecordedSourcesInstallPropertiesAbsent">
/// Those with no <c>InstallProperties</c> key and a recorded package code that does not read.
/// </param>
/// <param name="KeptNoneRecordedSourcesWouldNotRead">
/// Those a read of whose sources failed, or checked without a way to read them.
/// </param>
/// <param name="KeptNoneRecordedSourcesFormPackageName">Those whose package name is not the name of one file.</param>
/// <param name="KeptNoneRecordedSourcesSourceListKeyAbsent">
/// Those with no <c>SourceList</c> key where Windows Installer answers the package name.
/// </param>
/// <param name="KeptNoneRecordedSourcesForm">Those with a source in a form the check does not compare.</param>
/// <param name="KeptNoneRecordedSourcesPackageNotRuledOut">Those with a package at a source that could not be ruled out.</param>
/// <param name="KeptNoneRecordedSourcesGivenUp">
/// Those stopped at a drive or share given up for the pass. One with no source list whose
/// <c>InstallSource</c> stopped there is under
/// <see cref="KeptNoneRecordedSourcesInstallSourceNotRuledOut"/>.
/// </param>
/// <param name="KeptNoneRecordedSourcesSystemsOwnList">
/// Those kept by a source list <c>S-1-5-18</c> keeps for its own per-user installation of the code,
/// whatever refused it.
/// </param>
/// <param name="HeldByNameForUnreadablePackageCode">
/// Installations recording no cached package and a package code that is no GUID, held by their
/// package names alone: a candidate that could carry one is kept, and no source is read.
/// </param>
/// <param name="HeldByNameForForm">
/// Installations released by their sources with at least one of them held by name for its form.
/// </param>
/// <param name="HeldByProductCodeForLostCopy">
/// Installations released by their sources that record no package code that reads, where every
/// package at their sources declares their product code, or where nothing in their record can have
/// changed that code: a candidate declaring it is kept as their lost cached copy, unless it carries
/// the package code of a package their sources hold. Each is counted in
/// <see cref="ReleasedBySources"/> as well.
/// </param>
/// <param name="KeptNoneRecordedProductCodeMayDiffer">
/// Of the installations counted in <see cref="KeptNoneRecorded"/>, those whose sources were all
/// seen with no package at them that is shown to be their own, that record no package code that
/// reads, and whose record shows a transform, an instance or a patch, or did not read, so that their
/// lost cached copy cannot be told by the product code it declares.
/// </param>
/// <param name="KeptPackageCodeUnansweredEmpty">
/// Of the installations counted in <see cref="KeptPackageCodeUnanswered"/>, those whose
/// <c>PackageCode</c> read as empty or as not set. With the next two it adds up to that count.
/// </param>
/// <param name="KeptPackageCodeUnansweredError1610">
/// Those whose read answered ERROR_BAD_CONFIGURATION.
/// </param>
/// <param name="KeptPackageCodeUnansweredOtherError">Those whose read failed any other way.</param>
public sealed record CachedPackageCensus(
    int ListedChecked,
    int KeptPathUnreadable,
    int KeptNoneRecorded,
    int KeptNotThere,
    int KeptWouldNotRead,
    int KeptNoProductCode,
    int KeptAnotherAccount,
    int KeptPackageCodeUnanswered,
    int KeptInstanceTypeNotOrdinary,
    int KeptPerMachine,
    int ReleasedOrdinary,
    int UnruledChecked,
    int UnseenPathUnreadable,
    int UnseenNoneRecorded,
    int UnseenNotThere,
    int UnseenWouldNotIdentify,
    int UnseenWouldNotRead,
    int UnseenNoProductCode,
    int UnseenPerUserUnmanaged,
    int UnseenSourcesGivenUp,
    int UnseenSourceNotRuledOut,
    int UnseenPerMachine,
    int UnseenByNameFiles,
    int ReleasedOpensNoPackage,
    int ReleasedBySources,
    int KeptNoneRecordedOtherAnswer,
    int KeptNoneRecordedRegistryDisagrees,
    int KeptNoneRecordedSourcesNotRuledOut,
    int KeptOrdinaryPackageCodeNotRuledOut,
    int KeptNoneRecordedSourcesAnotherAccount,
    int KeptNoneRecordedSourcesInstallSourceNotRuledOut,
    int KeptNoneRecordedSourcesInstallPropertiesAbsent,
    int KeptNoneRecordedSourcesWouldNotRead,
    int KeptNoneRecordedSourcesFormPackageName,
    int KeptNoneRecordedSourcesSourceListKeyAbsent,
    int KeptNoneRecordedSourcesForm,
    int KeptNoneRecordedSourcesPackageNotRuledOut,
    int KeptNoneRecordedSourcesGivenUp,
    int KeptNoneRecordedSourcesSystemsOwnList,
    int HeldByNameForUnreadablePackageCode,
    int HeldByNameForForm,
    int HeldByProductCodeForLostCopy,
    int KeptNoneRecordedProductCodeMayDiffer,
    int KeptPackageCodeUnansweredEmpty,
    int KeptPackageCodeUnansweredError1610,
    int KeptPackageCodeUnansweredOtherError)
{
    /// <summary>A pass that looked for no installation's packages.</summary>
    public static CachedPackageCensus None { get; } =
        new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
}
