using InstallerClean.Models;

namespace InstallerClean.Services;

/// <summary>
/// Asks a cached file what it declares itself to be, and puts that to Windows.
///
/// AN INSTALLATION PACKAGE declares the product it belongs to. The check puts that
/// product code to Windows and reports whether Windows still holds a record of it.
/// Where it does, the check reads the cached package each installation of that product
/// records, the original package each one's source list points at and the package in
/// the folder each one records as its <c>InstallSource</c>, and reports whether every
/// one of them is a different file from this one.
///
/// A PATCH declares its own patch code and the products it may be applied to. The
/// check finds the registrations Windows holds of that patch and reports whether there
/// are any. Where there are, the check reads the cached copy each registration records,
/// and reports whether every one of them is a different file from this one.
///
/// WHY IT EXISTS, AND IT IS ABOUT WHERE THE OTHER SOURCES START. Everything else
/// that decides whether a walked file is claimed begins at a REGISTRATION and works
/// towards a file. The path comparison asks whether any recorded <c>LocalPackage</c>
/// value is spelled the same as a walked file; the file-identity match asks whether
/// any recorded value NAMES the same file; and the registry fallback contributes
/// recorded values the API enumeration lost. Those are three ways of finding a claim,
/// and all three read the same recorded value. Where a product's or a patch's records
/// hold no value to read, none of them has anything to find, and the enumeration does
/// not notice: a <c>LocalPackage</c> that is present and zero-length merges no claim
/// AND records no gap, so the scan reports itself complete while short of a claim. The
/// cached file is then walked and matched against nothing, and the one view of it that
/// does not go through those records is the FILE, which is this.
///
/// AN INSTALLED PRODUCT DOES NOT ON ITS OWN MAKE THIS FILE THE ONE IT USES. Windows Installer
/// opens a product's cached package through the <c>LocalPackage</c> value recorded for each
/// installation of it, and its original package, when it needs that rather than the cached
/// copy, by looking for the package name in the folders on the product's source list. The
/// folder can hold further copies that declare the same product code while nothing in either
/// place names them, and those are not a package any installation of the product opens. So the
/// file is kept while some installation's package cannot be seen: a value that will not read,
/// that names nothing identifiable, that names a file declaring another product, or that names
/// this file under another spelling. An installation whose value is empty records no cached
/// package and opens what its sources name, so it keeps the file only where its
/// <c>InstallProperties</c> key does not show that it records none as well, or where a source
/// cannot be ruled out, and not at all where it is shown to have no source list and no
/// <c>InstallProperties</c> key recording a cached package or a folder it was installed from
/// that could be the Installer folder. It is kept too while some source cannot be ruled out:
/// one in the Installer folder itself, one naming this file, one that cannot be read, one whose
/// package does not answer within the check's time limit, and one on a drive or share the pass
/// has stopped reading: because a read there did not answer within that limit or failed only
/// after a long wait, because the reads that failed there took more time between them than the
/// check allows, because all the reads there took more time between them than the check allows
/// one drive or share, whatever each answered, or because the caller stopped waiting for it
/// (<see cref="SourceFolderWait.StopWaiting"/>). A source in a folder on the network, a share
/// or a network drive, is one of those only for a file whose name or short name its package
/// name could be, since Windows Installer looks in a source folder for that name alone, and so
/// is a source under a drive letter at which Windows reports no drive to this check, or on an
/// optical or removable drive that answers that it is not ready or has no media in it, whose
/// folder cannot be read. While Windows is set to follow a symbolic link reached through a
/// network path to this PC or to another network path, each is one for every file. A source
/// list with a media source keeps every file whose name or short name its package name could
/// be, the media search looking for that name alone at the list's media package path, the
/// package's folder on its installation media; while Windows is set to follow such a link, a
/// list naming a media package path keeps every file. The folder an installation records as its
/// <c>InstallSource</c>, the one its package was installed from, counts as a source whether or
/// not the list still holds it.
///
/// A SOURCE IN A FORM NOT COMPARED KEEPS A FILE BY THE PACKAGE NAME, a file whose name or short
/// name that name could be, and every file while Windows is set to follow a symbolic link
/// reached through a network path to this PC or to another network path. It is a URL other than
/// an http or https address; an entry, a source used last or an <c>InstallSource</c> that names
/// an environment variable, holds a null or starts neither with a drive letter, a ':' and a '\'
/// nor with two '\'; a source used last that is neither a network or media source nor an http or
/// https address; or a registry value of a type that no folder or address is read from. A media
/// package path keeps every file under that same setting. A package name naming a folder, a
/// drive, a stream or a variable, or holding a null, keeps every file, and so does a registry
/// key holding the list that will not read, is not there, or holds a package name as anything
/// but a REG_SZ. So does an <c>InstallSource</c> that will not read, and, for an installation
/// with no source list, one in a form not compared or held in the registry otherwise than the
/// API answers it. The package at an http or https address is one Windows Installer downloads
/// from a web server, so the address is not compared and keeps nothing. An installation in the
/// per-user-unmanaged context of an account other than the one this check runs as keeps every
/// file as well, its source list not being read.
///
/// A REGISTERED PATCH DOES NOT ON ITS OWN MAKE THIS FILE A COPY OF IT WINDOWS OPENS
/// EITHER.
/// Windows Installer opens a registered patch's cached copy through the
/// <c>LocalPackage</c> value each registration of it records. Microsoft documents that
/// it needs the patch's source for an installation or a reinstallation when that
/// cached copy is missing. The folder can hold further copies that declare the same
/// patch code while no registration names them. So the file is kept while some
/// registration's copy cannot be seen: a value that is empty, that will not read, that
/// names nothing identifiable, that names a file that does not read as the same patch,
/// or that names this file under another spelling. A cached copy that is not there is
/// among them, so the patch's source list is not read.
///
/// A PATCH'S REGISTRATIONS ARE FOUND THREE WAYS, AND THE THREE ARE UNIONED. The
/// machine-wide patch enumeration lists the registrations it names, each with its
/// product, account and context. The keyed patch read puts the patch to every
/// installation of every product the patch's own Template names, which reaches a
/// registration of those products that the enumeration does not list. And the same
/// read is put to every installation the caller's enumeration listed, which reaches a
/// registration against a product the Template does not name, a second copy of a
/// program among them. Each can only add a registration, and so only add a reason to
/// keep the file. Where the registrations the first two found already keep every
/// copy, the third is not asked.
///
/// EVERY ANSWER ABOUT A PRODUCT IS HELD AGAINST THE CALLER'S OWN ENUMERATION. The
/// check asks Windows for the installations of one product code at a time, and the
/// caller's enumeration has already listed the installations it found. An
/// answer about a code that leaves out an installation that enumeration listed
/// contradicts it, whether the answer is that the product is not installed or a list
/// short of that installation, and the check does not use it: an installation package
/// declaring the product is kept, and so is a patch naming it.
///
/// THE PRODUCT KEYS NO INSTALLATION ACCOUNTS FOR ARE ASKED LAST, OF A FILE THE CHECK WOULD
/// LET THROUGH (<see cref="UnlistedProductKey"/>). A key with an <c>InstallProperties</c> key
/// keeps an installation package declaring its code or the code its cached package declares,
/// a package its sources open, and a file one of its package names opens from that file's own
/// folder. Every installation package is kept where such a key's cached package does not say
/// what it is, which covers a cached package value with no path in it and an
/// <c>InstallProperties</c> key that will not read; where a key recording a cached package has
/// sources that will not read, or has no source list and was installed from a folder not shown
/// not to be the Installer folder; and where a key recording none was installed from the
/// Installer folder with no source list naming its package or with a source list that did not
/// read. A key without one keeps the package its source lists name at a folder on them, read
/// by identity, and a file its package name opens from that file's own folder where a folder on
/// a list is compared by name or the list searches media. It keeps every installation package
/// where a source list will not read, its account's hive not loaded among the reasons, where a
/// list holds a value in a form not compared, where the read of a package on a list does not
/// settle, and where the check has no way to read source lists. Where keys of either kind give a
/// package to compare with, a file whose own identity will not read is kept. A patch file is
/// kept where a key's <c>Patches</c> listing names it or was not established. All of this
/// comes off the registry, so it keeps a file and never releases one.
///
/// AN INSTALLATION ANSWERS FOR THE CODE ITS CACHED PACKAGE DECLARES, WHATEVER CODE IT IS
/// REGISTERED UNDER. A second copy of a program, installed under an instance transform,
/// is registered under the code the transform produced, while the original package it was
/// installed from declares the base code, and so can the package cached for it. So the
/// check reads the cached package of every installation the caller's enumeration listed,
/// and an installation package is put to every installation whose cached package
/// declares the code it declares, as well as to the installations of that code, each read
/// by the code it is registered under. Where an installation's cached package does not
/// say which product it declares, every installation package is kept unless that
/// installation's own record, read by this process, shows it to be an ordinary
/// installation, or it records no cached package and has no package to open at all. A
/// per-user installation keeps that record under its owner's account, and it is read only
/// where the owner is the account this process runs as. One that records no cached package
/// and has a package to open is judged by its sources so, where its <c>InstallProperties</c>
/// key records none as well and every package they name can be seen, every installation
/// package is compared with those packages instead, as with the installations below.
///
/// AND AN INSTALLATION THE CALLER COULD NOT RULE OUT AS A SECOND COPY ANSWERS FOR EVERY
/// FILE. Its cached package and its original package need not declare any code the check
/// can link it by, so every installation package the answer about its own product would
/// let through is compared by file identity with the packages each such installation
/// opens, its cached package and the packages its sources name, and one it opens as is
/// kept. Where those packages cannot all be seen, every such installation package is
/// kept, a package compared by name that cannot be ruled out keeping only a file whose
/// name it could be.
///
/// IT ONLY EVER WITHHOLDS. No answer it can give puts a file on the list, clears
/// one another gate kept, or weakens anything upstream: a candidate it lets
/// through is decided by the rest of the scan exactly as if this check had not
/// run. For an installation package, a file it cannot read, a question it cannot
/// put, an answer that contradicts the caller's enumeration, an installation whose
/// cached package does not say which product it declares, unless its own record shows an
/// ordinary installation or it is shown to record no cached package and either have no
/// package to open at all or, its <c>InstallProperties</c> key recording none as well, have
/// sources whose packages can all be seen, an installation not ruled
/// out as a second copy whose packages cannot all be seen, a source that answers off the
/// allowlist and a recorded package it cannot identify all keep the file. For a patch, a
/// file it cannot read, a registration it cannot list or ask about, an answer about a
/// product it names that contradicts the caller's enumeration and a recorded copy it
/// cannot identify all keep the file.
///
/// THE SUPERSEDED HALF OF THE OFFER IS NEVER PUT TO IT, AND THAT IS LOAD-BEARING. A
/// registered superseded patch's cached file is the very file its registrations
/// record, so this check would keep it: Windows holds a record of such a patch by
/// construction, that being what makes it superseded rather than unknown. The scan hands this check the walk's unclaimed candidates and
/// nothing else, and a superseded row reaches the offer from its own registration
/// without ever being one of them.
/// </summary>
public interface IDeclaredProductCheck
{
    /// <summary>
    /// Screens one scan's provisional candidates, in order, returning a verdict for each
    /// and every drive or share the pass gave up (<see cref="DeclaredProductScreening"/>).
    ///
    /// The whole pass is one call so that everything per-scan lives inside it.
    /// Several cached packages of one product declare one product code, so a
    /// folder holding six versions of the same program asks Windows once and not
    /// six times; the machine-wide patch enumeration is walked at most once, however
    /// many patches the list holds; and every such cache dies with the pass rather
    /// than outliving the machine state it describes.
    /// </summary>
    /// <param name="candidates">
    /// The files the path comparison and the file-identity match between them
    /// left unclaimed. The caller has already put every one through
    /// <see cref="CandidateGuard.CheckSafeToRemove"/>; see
    /// <see cref="IPackageIdentityReader.Read(string, bool, out string, out PackageReadRefusal)"/>
    /// for why that is a precondition and not a courtesy.
    /// </param>
    /// <param name="installations">
    /// Every installation the caller's own enumeration established,
    /// <see cref="InstallerQueryResult.Installations"/>. The check asks Windows for the
    /// installations of each product it puts a question about, and an answer leaving
    /// out one of these is an answer the check cannot use: the product half then gives
    /// <see cref="DeclaredProductOutcome.Unestablished"/>, and a patch naming that
    /// product gives <see cref="DeclaredProductOutcome.DeclaredPatchUnestablished"/>.
    /// The check also reads the cached package of each, once per pass, to find the
    /// installations registered under a code other than the one their package declares;
    /// and it reads the packages opened by each one marked
    /// <see cref="ListedInstallation.SecondCopyNotRuledOut"/>, once per pass, to compare
    /// every installation package with. An empty list compares nothing, which is right
    /// only for an enumeration that listed nothing.
    /// </param>
    /// <param name="unlisted">
    /// Every product key no installation in <paramref name="installations"/> accounts for,
    /// <see cref="InstallerQueryResult.UnlistedProductKeys"/>. Asked last, of a file the check
    /// would let through, and read at most once per pass.
    /// </param>
    /// <param name="recordRefusal">
    /// Where a refusal goes, given the exception to log and its cause. The cause opens with a
    /// prefix naming the step that wrote it and goes on with that step's detail: the reader's
    /// own short note on which refusal it was, or the check's account of what kept every
    /// installation package. A candidate's and a patch's entry is about that one file. The
    /// entries for the listed installations and for the product keys no installation accounts
    /// for are written at most once for the pass each, about every installation package the step
    /// keeps. Handed in by the scan that owns the crash log for the run rather than made here, so
    /// a test calling this pass directly has no run and writes nothing. A delegate rather than
    /// the log itself because this interface is public and that type is not.
    /// </param>
    /// <param name="namesAFileInInstallerFolder">
    /// Whether a path, once the kernel has expanded it, names a file directly in the
    /// Installer folder: true, false, or null where that was not established. Handed in
    /// by the scan, which has resolved that folder once for the run, as a delegate for
    /// the reason <paramref name="recordRefusal"/> is one. Without it no source can be
    /// ruled out, so every candidate whose declared product is installed is kept.
    /// </param>
    /// <param name="candidateReached">
    /// Told how many candidates the pass has reached, counting the one it is about to
    /// screen, once for each candidate in order, so the last call carries the length of
    /// the list. Handed in by the scan, which turns it into the progress it reports.
    /// </param>
    /// <param name="waitingOn">
    /// Told each wait a read of a source folder makes, once that read has waited about a
    /// second without answering, as a <see cref="SourceFolderWait"/> naming the drive or
    /// share it is waiting on, and told null when the wait ends, whether the read answered
    /// or its drive or share was given up. <see cref="SourceFolderWait.StopWaiting"/> gives
    /// that drive or share up for the rest of this pass. The end of a wait that cancelling
    /// the pass ends is not told. Handed in by the scan and by the check before a Move or
    /// Delete, which show the wait while it lasts.
    /// </param>
    /// <param name="installerFolder">
    /// The Installer folder's final path, as the scan resolved it for the run, or null where
    /// the kernel did not resolve it. A package at a source on a local drive whose file will
    /// not give its id is ruled out where it sits on another volume than this folder; with
    /// null, or where either volume cannot be named, it keeps every candidate as any package
    /// that will not identify does.
    /// </param>
    /// <param name="isTheInstallerFolder">
    /// Whether a folder, once the kernel has expanded it, is the Installer folder itself: true,
    /// false, or null where that was not established. Handed in by the scan and by the check
    /// before a Move or Delete, as <paramref name="namesAFileInInstallerFolder"/> is. It is asked
    /// of the folder an installation with no source list was installed from; without it, such an
    /// installation whose <c>InstallProperties</c> key records that folder keeps every candidate
    /// it would otherwise let through. A product key no installation accounts for, recording no
    /// cached package, keeps every candidate only on an answer of true; one recording a cached
    /// package with no source list keeps every candidate on any answer but false, so without the
    /// test it keeps them.
    /// </param>
    /// <param name="patchListsReadByInstallation">
    /// The enumeration's <see cref="Models.InstallerQueryResult.PatchListsReadByInstallation"/>,
    /// handed in by the scan and by the check before a Move or Delete beside
    /// <paramref name="installations"/>. Where the machine-wide patch walk stops at a row that
    /// did not read, a patch list of one of these accounts is read one installation at a time,
    /// as the enumeration reads it. Without it, such a stop keeps every candidate patch.
    /// </param>
    DeclaredProductScreening Screen(
        IReadOnlyList<OrphanedFile> candidates,
        IReadOnlyList<ListedInstallation> installations,
        IReadOnlyList<UnlistedProductKey> unlisted,
        CancellationToken cancellationToken = default,
        Action<Exception, string>? recordRefusal = null,
        Func<string, bool?>? namesAFileInInstallerFolder = null,
        Action<int>? candidateReached = null,
        Action<SourceFolderWait?>? waitingOn = null,
        string? installerFolder = null,
        Func<string, bool?>? isTheInstallerFolder = null,
        IReadOnlyDictionary<string, int>? patchListsReadByInstallation = null);

    /// <summary>
    /// How many of <paramref name="unlisted"/> have no <c>InstallProperties</c> key and a
    /// source list that does not read: its account's hive not loaded, its key not reading, or a
    /// value in a form the check does not compare. These are the lists for which
    /// <see cref="Screen"/>, reaching such a key, keeps every installation package. Each key's
    /// lists are read from the registry alone, whatever any screen read, and no package is
    /// read, so nothing here waits on a drive or share. A check with no registry reader reads no
    /// list, and counts every such key.
    ///
    /// IT COUNTS KEYS BY THEIR LISTS, NOT BY HOLDS, each key once however many of its lists do not
    /// read. A key whose lists all read is not counted, though the screen
    /// also keeps every installation package where the read of a package at a folder on one
    /// does not settle, and where the check has no way to read the packages a list names.
    /// </summary>
    int CountKeysWithAListUnread(
        IReadOnlyList<UnlistedProductKey> unlisted, CancellationToken cancellationToken = default);
}

/// <summary>
/// What one pass of <see cref="IDeclaredProductCheck.Screen"/> settled.
/// </summary>
/// <param name="Outcomes">
/// A verdict for each candidate: entry <c>i</c> answers candidate <c>i</c> of the list the
/// pass was handed.
/// </param>
/// <param name="RootsGivenUp">
/// Every drive or share, or path of another form, the pass stopped reading, once each and
/// in the order it gave them up, with the route each was given up by and how many of
/// <paramref name="Outcomes"/> keep their file at it (<see cref="SourceRootGivenUp"/>).
/// Empty where the pass gave none up.
/// </param>
/// <param name="WaitCount">
/// How many waits the pass made: reads still waiting, with neither an answer nor a stop,
/// after <see cref="DeclaredProductCheck.SourceFolderWaitThreshold"/>, each told to the
/// caller through <see cref="IDeclaredProductCheck.Screen"/>'s <c>waitingOn</c>. A host
/// showing the waits puts its waiting line up once for each. The pass makes one read at a
/// time, so no two of them overlap.
/// </param>
/// <param name="CachedPackages">
/// What the pass found of the two conditions under which it holds back every installation
/// package it would otherwise let through (<see cref="CachedPackageCensus"/>).
/// </param>
/// <param name="InstalledCauses">
/// Why each candidate given <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> was
/// kept, entry <c>i</c> answering candidate <c>i</c> as <paramref name="Outcomes"/> does, and
/// <see cref="DeclaredProductInstalledCause.None"/> for every other verdict
/// (<see cref="DeclaredProductInstalledCause"/>). Empty from a screening that gives none, which
/// a caller reads as no cause for any candidate.
/// </param>
/// <param name="OwnPerUserLists">
/// The source lists of the running account's own per-user-unmanaged installations the pass
/// read, each installation once (<see cref="OwnPerUserSourceLists"/>).
/// </param>
/// <param name="UnlistedHolds">
/// The files the pass's last step kept for product keys no installation accounts for, by the
/// kind of key (<see cref="UnlistedKeyHolds"/>).
/// </param>
/// <param name="SourcesHolds">
/// What the pass found of the files kept because sources did not settle, a cached package named
/// nothing, or a package code no installation shows could be theirs (<see cref="Services.SourcesHolds"/>).
/// </param>
public sealed record DeclaredProductScreening(
    IReadOnlyList<DeclaredProductOutcome> Outcomes,
    IReadOnlyList<SourceRootGivenUp> RootsGivenUp,
    int WaitCount,
    CachedPackageCensus? CachedPackages = null,
    IReadOnlyList<DeclaredProductInstalledCause>? InstalledCauses = null,
    OwnPerUserSourceLists? OwnPerUserLists = null,
    UnlistedKeyHolds? UnlistedHolds = null,
    SourcesHolds? SourcesHolds = null)
{
    /// <summary>Never null: a screening built without one reads as a pass that read no installation.</summary>
    public CachedPackageCensus CachedPackages { get; init; } = CachedPackages ?? CachedPackageCensus.None;

    /// <summary>Never null: a screening built without them reads as one giving no cause for any candidate.</summary>
    public IReadOnlyList<DeclaredProductInstalledCause> InstalledCauses { get; init; } = InstalledCauses ?? [];

    /// <summary>Never null: a screening built without them reads as a pass that read no such list.</summary>
    public OwnPerUserSourceLists OwnPerUserLists { get; init; } = OwnPerUserLists ?? OwnPerUserSourceLists.None;

    /// <summary>Never null: a screening built without them reads as a pass that kept nothing for a key.</summary>
    public UnlistedKeyHolds UnlistedHolds { get; init; } = UnlistedHolds ?? UnlistedKeyHolds.None;

    /// <summary>Never null: a screening built without them reads as a pass that kept nothing for these causes.</summary>
    public SourcesHolds SourcesHolds { get; init; } = SourcesHolds ?? SourcesHolds.None;
}

/// <summary>
/// What one pass of the declared-product check found of the files it kept because the sources of a
/// program's installations did not settle, because a cached package named nothing, and because a
/// package code no installation shows could be theirs. Each count is of the files the pass kept for
/// that cause, and none is read back into a verdict.
/// </summary>
/// <param name="DifferAtSourceListKey">Files kept for a registry that differs, of the files for it: the <c>SourceList</c> key is absent where Windows Installer answers the package name.</param>
/// <param name="DifferAtInstallPropertiesKey">The same files, the <c>InstallProperties</c> key absent on an installation whose recorded package code does not read.</param>
/// <param name="DifferAtInstallSource">The same files, an installation with no source list whose <c>InstallSource</c> the registry holds otherwise than Windows Installer answers it.</param>
/// <param name="UnsettledPrograms">Different product codes the files kept for sources that did not settle declare.</param>
/// <param name="UnsettledPackageCodes">Different package codes those files carry, over the files whose package code reads.</param>
/// <param name="UnsettledPackageCodesAndSizes">Different pairs of package code and length in bytes, over the same files.</param>
/// <param name="UnsettledRecordUnread">Of those files: the answer gave no package codes to compare with.</param>
/// <param name="UnsettledCarriesRecordedPackageCode">Of those files: the file's package code reads and is one the answer carries.</param>
/// <param name="UnsettledPackageCodeUnread">Of those files: the file's package code does not read.</param>
/// <param name="MissingSparePackageCodes">Different package codes over the files kept as a missing cached package.</param>
/// <param name="MissingSparePackageCodesAndSizes">Different pairs of package code and length over the same files.</param>
/// <param name="UndeclaredPackageCodes">Different package codes over the files kept for a package code no installation shows.</param>
/// <param name="UndeclaredPackageCodesAndSizes">Different pairs of package code and length over the same files.</param>
/// <param name="UndeclaredRecordLess">Of those files: the code is that of an installation found to have no package to open and no <c>InstallProperties</c> key.</param>
/// <param name="UnsettledLetThrough">Files whose program's sources did not settle that the check let through all the same.</param>
public sealed record SourcesHolds(
    int DifferAtSourceListKey,
    int DifferAtInstallPropertiesKey,
    int DifferAtInstallSource,
    int UnsettledPrograms,
    int UnsettledPackageCodes,
    int UnsettledPackageCodesAndSizes,
    int UnsettledRecordUnread,
    int UnsettledCarriesRecordedPackageCode,
    int UnsettledPackageCodeUnread,
    int MissingSparePackageCodes,
    int MissingSparePackageCodesAndSizes,
    int UndeclaredPackageCodes,
    int UndeclaredPackageCodesAndSizes,
    int UndeclaredRecordLess,
    int UnsettledLetThrough)
{
    /// <summary>A pass that kept nothing for these causes.</summary>
    public static SourcesHolds None { get; } = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);
}

/// <summary>
/// The files one pass of the declared-product check kept at its last step, for the product keys
/// no installation accounts for (<see cref="UnlistedProductKey"/>), each file once. A file kept
/// for keys of both kinds counts under the first. These files are all among the ones the pass
/// withholds, so these are parts of those counts.
/// </summary>
/// <param name="WithInstallProperties">Files kept for a key with an <c>InstallProperties</c> key.</param>
/// <param name="WithoutInstallProperties">Files kept for a key without one.</param>
public sealed record UnlistedKeyHolds(int WithInstallProperties, int WithoutInstallProperties)
{
    /// <summary>
    /// Of <see cref="WithInstallProperties"/>, the files kept because the keys with an
    /// <c>InstallProperties</c> key were not all seen. Held for no other reason than a key's
    /// own code, so it is a part of the held-back counts and added to none.
    /// </summary>
    public int NotAllSeen { get; init; }

    /// <summary>Keys not all seen, cached half, first met: no path was read and the record does not say it records none.</summary>
    public int KeysRecordUnsaid { get; init; }

    /// <summary>Keys not all seen, cached half, first met: the first package that did not read names a file that is not there.</summary>
    public int KeysCachedPackageGone { get; init; }

    /// <summary>Keys not all seen, cached half, first met: the first package that did not read had no reader, would not identify or declared nothing usable.</summary>
    public int KeysCachedPackageUnsaid { get; init; }

    /// <summary>Keys not all seen with a source list refused because its account's hive is not loaded, wherever met; may be counted in the two after it too.</summary>
    public int KeysHiveNotLoaded { get; init; }

    /// <summary>Keys not all seen, sources half, first met, other than a key recording no cached package settled by its InstallSource.</summary>
    public int KeysSourcesUnread { get; init; }

    /// <summary>Keys not all seen, sources half: a key recording no cached package whose InstallSource is, or is not shown not to be, the Installer folder.</summary>
    public int KeysNoCachedPackageInstallerFolder { get; init; }

    /// <summary>Keys not all seen, cached half: a cached package that did not read names a folder, wherever met.</summary>
    public int KeysCachedPackageIsAFolder { get; init; }

    /// <summary>A pass that kept nothing for such a key.</summary>
    public static UnlistedKeyHolds None { get; } = new(0, 0);
}

/// <summary>
/// The source lists of the running account's own per-user-unmanaged installations one pass of
/// the declared-product check read, counting installations and not files, each installation
/// once, by its first reading in the pass. A list is counted where the check went on to read it:
/// another account's list, which is not read, is in neither count, and so is one whose
/// installation records no cached package while its <c>InstallProperties</c> key does not show
/// it records none.
/// </summary>
/// <param name="Read">
/// The lists read with every package they name read, or left to be compared by name for a
/// file whose name it could be.
/// </param>
/// <param name="Kept">
/// The lists read that could not all be seen, so each kept the files its installation's
/// packages could be.
/// </param>
public sealed record OwnPerUserSourceLists(int Read, int Kept)
{
    /// <summary>A pass that read no such list.</summary>
    public static OwnPerUserSourceLists None { get; } = new(0, 0);
}

/// <summary>
/// What the screen settled about one candidate. Some verdicts keep the file and the
/// rest let it through, and <see cref="DeclaredProductOutcomes.Withholds"/> is the only
/// place that says which.
/// </summary>
public enum DeclaredProductOutcome
{
    /// <summary>
    /// An installation package yielded no product code to ask about, or the code was
    /// read and the question could not be put or its answer could not be used. Kept
    /// back.
    ///
    /// IT IS FIRST SO THAT THE DEFAULT VALUE WITHHOLDS. A verdict nobody set is a
    /// verdict nobody established, and this enum's zero has to mean that rather
    /// than mean an answer.
    ///
    /// TWO KINDS OF INABILITY UNDER ONE NAME, DELIBERATELY, AND THE NAME STATES NEITHER
    /// CAUSE. One is about the FILE: it would not open, it holds no Property
    /// table, its ProductCode row is absent or is not a GUID. The other is about
    /// the RECORDS: the keyed enumeration answered with something outside the
    /// returns that mean an answer, or with an answer that leaves out an installation
    /// of the product the caller's own enumeration listed, or a product key no installation
    /// accounts for keeps the file. They are different things to
    /// have found out, which is exactly why they are not reported
    /// anywhere as one thing; what they share, and the whole of what this value claims,
    /// is that nothing was established. Nothing outside this pass reads which of the two
    /// it was.
    /// </summary>
    Unestablished,

    /// <summary>
    /// The file declared a product code, the keyed enumeration across every account and
    /// context positively answered that it lists no such product, the caller's own
    /// enumeration listed no installation of it, no product key no installation accounts for
    /// keeps the file, and no cached package the check read,
    /// of the installations it listed, declares it, every one whose cached package did
    /// not read being shown by its own record to be an ordinary installation, or shown to
    /// record no cached package and have no source list and no <c>InstallProperties</c> key
    /// recording a cached package or a folder it was installed from that could be the
    /// Installer folder, so that it opens none, or to record none, in its
    /// <c>InstallProperties</c> key as well, and open only packages its sources name that the
    /// check saw. Every installation
    /// the caller could not rule out as a second copy opens packages the check saw, and this
    /// file is shown to be a different file from all of those packages. The candidate goes
    /// on being decided by everything else.
    ///
    /// A POSITIVE ANSWER AND NOT AN ABSENCE OF ONE, which is the distinction the
    /// whole check turns on. Only a return documented to mean the product is not
    /// there reaches this; anything else is <see cref="Unestablished"/>, and so is
    /// that return for a product the caller's enumeration listed.
    /// </summary>
    DeclaredProductNotInstalled,

    /// <summary>
    /// Windows still holds a record of the product this file declares it belongs
    /// to, or of an installation whose cached package declares that product, and for at
    /// least one such installation the check cannot show that every package it opens is
    /// a different file; or an installation the caller could not rule out as a second copy
    /// of a program opens this file as its package. Kept back.
    ///
    /// That covers a recorded <c>LocalPackage</c> value that will not read, one naming a folder
    /// or a file that cannot be identified, one naming a file that declares another product,
    /// and one naming this very file under another spelling. A value naming a file that is not
    /// there is covered unless it is a plain path on a drive Windows reports as local, the
    /// identity read answers that it names nothing, and the installation's
    /// <c>InstallProperties</c> key holds that same text; it is covered for an installation of
    /// an account other than the one this check runs as, where the installation's package code
    /// does not read through the API and from the registry alike, where this file carries that
    /// package code or its own does not read, unless it has no Revision Number, and otherwise
    /// through the installation's sources, below. An empty value is covered where the
    /// installation's <c>InstallProperties</c> key holds a cached package or will not read, and
    /// otherwise through its sources, below; it is not covered at all for an installation that
    /// has no source list and no <c>InstallProperties</c> key recording a cached package or a
    /// folder it was installed from that could be the Installer folder. It covers a source list
    /// or package name that will not read, a source whose package is this file, will not
    /// identify while not shown to be on another volume than the Installer folder, or does not
    /// answer within the check's time limit, a source on a drive or share the check has stopped
    /// reading for the pass (a read there did not answer within that limit or failed only after
    /// a long wait, the reads that failed there took more time between them than the check
    /// allows, or all the reads there took more time between them than the check allows one
    /// drive or share, whatever each answered), a source not on a local drive that is the
    /// Installer folder itself or cannot be resolved, and an installation in the
    /// per-user-unmanaged context of an account other than the one this check runs as, whose
    /// source list is not read. It covers a source in a form not compared, for a file whose name or
    /// short name the package name could be, and for every file while Windows is set to follow a
    /// symbolic link reached through a network path to this PC or to another network path, as a
    /// media package path does under that setting. Such a source is a URL other than an http or
    /// https address, an entry, a source used last or an <c>InstallSource</c> that names an
    /// environment variable, holds a null or starts neither with a drive letter, a ':' and a '\'
    /// nor with two '\', a source used last that is neither a network or media source nor an http
    /// or https address, or a registry value of a type that no folder or address is read from. It
    /// covers every file for a package name naming a folder, a drive, a stream or a variable, or
    /// holding a null, and for a registry key holding the list that is not there or holds a
    /// package name as anything but a REG_SZ. It covers an <c>InstallSource</c> whose package is
    /// this file, will not identify while not shown to be on another volume than the Installer
    /// folder, or does not answer within the time limit, one on a drive or share the check has
    /// stopped reading, one not on a local drive that is the Installer folder itself, one that
    /// will not read, and, for an installation with no source list, one in a form not compared or
    /// held in the registry otherwise than the API answers it. A
    /// source or an <c>InstallSource</c> in a folder on the network, under a drive letter at
    /// which Windows reports no drive to this check or on an optical or removable drive that
    /// answers that it is not ready or has no media in it, and the package the media search
    /// looks for, cover this only where the package name could be this file's name or short
    /// name, or where Windows is set to follow a symbolic link reached through a network path
    /// to this PC or to another network path. In each of them this file is, or could be, the
    /// package that installation opens. For an ordinary installation whose cached package does
    /// not say which product it declares, it covers this file carrying the package code the
    /// installation's record holds, or its own package code not reading, unless it has no
    /// Revision Number. A check constructed without its two file readers or its registry reader, or
    /// screening without the Installer folder to compare against, answers this for every
    /// installed product, having no way to look.
    ///
    /// Where every package was seen and this file's own identity does not read, the
    /// answer is <see cref="CandidateIdentityUnestablished"/> instead.
    ///
    /// WHAT IT DOES NOT ESTABLISH, so no copy may be built on it: that a program
    /// would break without this particular copy.
    /// </summary>
    DeclaredProductInstalled,

    /// <summary>
    /// Windows still holds a record of the product this file declares, or of an installation
    /// whose cached package declares it, every such installation records a cached package that
    /// is present, is a different file, and itself declares the same product, or records one
    /// that names nothing and a package code this file does not carry, or records none, no
    /// installation is in the per-user-unmanaged context of an account other than the one this
    /// check runs as, and no package in a folder on an installation's source list, in the
    /// folder it used last as a source or in its <c>InstallSource</c> is this file or, on a
    /// root other than a local drive, would be a file directly in the Installer folder, a
    /// package compared by name, in a folder on the network, under a drive letter at which
    /// Windows reports no drive to this check, on an optical or removable drive that answers
    /// that it is not ready or has no media in it, or looked for by the media search, counting
    /// only where its package name could be this file's name. Every installation's source list
    /// has a registry key that is there and holds its package name as a REG_SZ, and every package
    /// name names a file alone. A source in a form not compared, as
    /// <see cref="DeclaredProductInstalled"/> sets out, has a package name that could not be this
    /// file's name or short name, and there is one only while Windows follows no symbolic link
    /// reached through a network path to this PC or to another network path, as is so of a media
    /// package path. Every installation the caller could
    /// not rule out as a second copy opens packages the check saw, and this file is a different
    /// file from all of them too. The candidate goes on being decided by everything else.
    ///
    /// Windows Installer opens a product's cached package through the
    /// <c>LocalPackage</c> value recorded for each installation, and its original
    /// package through the package name in the folders on the source list, so a copy
    /// that none of those names is not a package any installation of the product
    /// opens.
    ///
    /// AN INSTALLATION RECORDING NO CACHED PACKAGE OPENS WHAT ITS SOURCES NAME so, where its
    /// <c>InstallProperties</c> key records none as well, its sources are read as above and no
    /// cached package is asked of it.
    ///
    /// AN INSTALLATION WHOSE CACHED PACKAGE IS MISSING OPENS WHAT ITS SOURCES NAME TOO, and
    /// this file is not that missing package. Windows Installer records, for each
    /// installation, the package code of the package it cached for it, the API and the
    /// product's registry key answer the same one, and this file's own package code, the
    /// Revision Number of its summary information, is another. Its sources are read as above.
    ///
    /// AN INSTALLATION WITH NEITHER IS LEFT OUT OF ALL OF THIS. A per-machine installation
    /// that records no cached package and has no source list, by the API's answer and in
    /// the registry alike, and no <c>InstallProperties</c> key recording a cached package or a
    /// folder it was installed from that could be the Installer folder, opens no package, so
    /// there is none for this file to be. Every other installation of the product is read as
    /// above.
    ///
    /// EVERY INSTALLATION, NOT ONE. One code can name a per-machine installation and
    /// per-user installations under several accounts, each recording its own
    /// package, and a single installation whose package cannot be seen gives
    /// <see cref="DeclaredProductInstalled"/> instead. Every installation the caller's
    /// own enumeration listed is among them, an answer without one of those giving
    /// <see cref="Unestablished"/>.
    ///
    /// DIFFERENT IS DECIDED BY FILE IDENTITY, NOT BY SPELLING. A recorded value can
    /// reach this file through a short name, a long-path prefix or a link, so the
    /// comparison is between the volume and file ID each path opens, and a recorded
    /// package that opens as this file keeps it.
    /// </summary>
    DeclaredProductCachedAsAnotherFile,

    /// <summary>
    /// The file is a patch, and either it yielded no patch code and target products to
    /// ask about, or the registrations of the patch it declares could not all be found.
    /// Kept back.
    ///
    /// SEVERAL INABILITIES UNDER ONE NAME, AS FOR <see cref="Unestablished"/>, AND THE
    /// NAME STATES NONE OF THEM. One is about the FILE: its summary stream would not
    /// open, its patch code is absent or is not a GUID, or its Template is absent, is not
    /// a list of GUIDs or names no product. The others are about the RECORDS: the
    /// machine-wide patch enumeration did not run to its end, a product the patch names
    /// would not list its installations or listed them without one the caller's own
    /// enumeration listed, or an installation of one, or one the caller's enumeration
    /// listed, would not answer the keyed patch read. That last includes an installation
    /// answering that its product is not installed, which contradicts the enumeration
    /// that listed it. A <c>Patches</c> listing of a product key no installation accounts for
    /// can name the patch, or not have been established. What they share, and the whole of what
    /// this value claims, is that nothing was established.
    ///
    /// A PATCH HAS A VERDICT OF ITS OWN FOR THIS RATHER THAN SHARING
    /// <see cref="Unestablished"/>, so that everything counting the two can tell a
    /// patch copy from an installation package.
    /// </summary>
    DeclaredPatchUnestablished,

    /// <summary>
    /// The file is a patch, and Windows positively answered that it holds no
    /// registration of the patch the file declares: the machine-wide patch enumeration
    /// ran to its end and listed none, every installation of every product the patch
    /// names answered that it holds no record of the patch, or the keyed read lists no
    /// such product and the caller's own enumeration listed no installation of it, and every
    /// installation that enumeration listed answered the same. The candidate goes on
    /// being decided by everything else.
    ///
    /// A POSITIVE ANSWER AND NOT AN ABSENCE OF ONE, as for
    /// <see cref="DeclaredProductNotInstalled"/>. Only ERROR_UNKNOWN_PATCH from the keyed
    /// read, the return of an installation that holds no record of the patch, counts as
    /// an installation answering that way. Any other return of that read is either a
    /// registration or, where it gave no answer that can be used,
    /// <see cref="DeclaredPatchUnestablished"/>,
    /// and an enumeration that did not reach its end gives
    /// <see cref="DeclaredPatchUnestablished"/> too.
    /// </summary>
    DeclaredPatchNotRegistered,

    /// <summary>
    /// Windows holds a registration of the patch this file declares, and for at least
    /// one registration the check cannot show that the cached copy it records is a
    /// different file. Kept back.
    ///
    /// That covers a recorded <c>LocalPackage</c> value that is empty or will not
    /// read, one naming a folder or a file that is absent or cannot be identified, one
    /// naming a file that does not read as the same patch, and one naming this very
    /// file under another spelling. A check constructed without its two file readers
    /// answers this for every registered patch, having no way to look. Where every copy
    /// was seen and this file's own identity does not read, the answer is
    /// <see cref="CandidateIdentityUnestablished"/> instead.
    ///
    /// A REGISTRATION IS ANY RECORD WINDOWS HOLDS OF THE PATCH AGAINST AN INSTALLATION
    /// OF A PRODUCT, whatever state the patch is in there, so it is wider than
    /// <see cref="Interop.MsiPatchFilter.Registered"/>, which is one of those states.
    ///
    /// WHAT IT DOES NOT ESTABLISH, so no copy may be built on it: that a program
    /// would break without this particular copy.
    /// </summary>
    DeclaredPatchRegistered,

    /// <summary>
    /// Windows holds a registration of the patch this file declares, and every
    /// registration records a cached copy that is present, is a different file, and
    /// itself declares the same patch. The candidate goes on being decided by
    /// everything else.
    ///
    /// EVERY REGISTRATION, NOT ONE. A patch can be registered against several products
    /// and under several accounts, each registration recording its own value, and a
    /// single registration whose copy cannot be seen gives
    /// <see cref="DeclaredPatchRegistered"/> instead.
    ///
    /// DIFFERENT IS DECIDED BY FILE IDENTITY, NOT BY SPELLING, for the reason given at
    /// <see cref="DeclaredProductCachedAsAnotherFile"/>.
    /// </summary>
    DeclaredPatchCachedAsAnotherFile,

    /// <summary>
    /// Windows holds a record of the product this installation package declares, or a
    /// registration of the patch this patch copy declares, or a product key no installation
    /// accounts for gives a package or a package name to compare this file with, whatever
    /// Windows says of the product; and this file's own identity did not read, so it could not
    /// be compared with any of them. Kept back. Where Windows holds the record, the check saw
    /// every package or copy it opens that this file could be; a package name a key gives is
    /// not followed where this file's identity did not read.
    ///
    /// IT IS ABOUT THE FILE AND NOT ABOUT THE RECORDS. The records gave something to compare
    /// this file with; what the comparison lacks is this file's own volume and file ID. So
    /// both halves give this one verdict, and the scan counts it with the files the identity
    /// comparison could not identify.
    ///
    /// A FILE GONE BY THE TIME ITS IDENTITY IS READ IS GIVEN IT TOO. It declared its
    /// product or patch earlier in the same pass, and nothing at its path shows it to be
    /// a different file from any the records name.
    /// </summary>
    CandidateIdentityUnestablished,

    /// <summary>
    /// The answer about the product this installation package declares would let it
    /// through, and either an installation the caller could not rule out as a second copy
    /// of a program opens packages the check could not all see, or an installation's cached
    /// package does not say which product it declares, its own record does not show it to
    /// be an ordinary installation, and it is not shown to record no cached package and
    /// either have no source list and no <c>InstallProperties</c> key recording a cached
    /// package or a folder it was installed from that could be the Installer folder, or
    /// have sources whose packages the check saw, or an ordinary installation's cached
    /// package does not say which product it declares, the package code its record holds
    /// does not read through the API and from the registry alike, and its sources cannot be
    /// ruled out. Kept back.
    ///
    /// IT IS ABOUT ANOTHER INSTALLATION AND NOT ABOUT THIS FILE. Such an installation
    /// could be a second copy of a program installed under an instance transform, whose
    /// packages need not declare any code this file could be linked to it by, so any
    /// installation package could be one it opens. So every candidate the answer would
    /// let through is given this verdict, on the same pass, whatever it declares. A
    /// package compared by name that cannot be ruled out gives it only to a file whose name
    /// that package's name could be.
    ///
    /// A product key no installation accounts for gives it the same way, where its cached
    /// package does not say what it is, which covers a cached package value with no path in it
    /// and an <c>InstallProperties</c> key that will not read; where a key recording a cached
    /// package has sources that will not read, or has no source list and was installed from a
    /// folder not shown not to be the Installer folder; and where a key recording none was
    /// installed from the Installer folder with no source list naming its package or with a
    /// source list that did not read. A key without an <c>InstallProperties</c> key gives it
    /// where a source list will not read, its account's hive not loaded among the reasons, where
    /// a list holds a value in a form not compared, where the read of a package on a list does
    /// not settle, and where the check has no way to read source lists.
    ///
    /// Where a single installation's packages cannot all be seen it covers what
    /// <see cref="DeclaredProductInstalled"/> covers for one: a cached package that will
    /// not read, names nothing identifiable or yields no product code, and every source the
    /// check cannot rule out, another account's per-user-unmanaged context and a source in
    /// the Installer folder among them. An installation recording no cached package is read by
    /// its sources alone, and only where its <c>InstallProperties</c> key shows it records none;
    /// a key that does not is covered too. A check constructed without its two file
    /// readers or its registry reader, or screening without the Installer folder to
    /// compare against, answers this beside every such installation, having no way to
    /// look.
    /// </summary>
    SecondCopyUnestablished,
}

/// <summary>Reading a <see cref="DeclaredProductOutcome"/>.</summary>
public static class DeclaredProductOutcomes
{
    /// <summary>
    /// Whether this outcome keeps the file back.
    ///
    /// STATED AS "ANYTHING BUT THE FOUR THAT LET A FILE THROUGH" RATHER THAN BY
    /// NAMING THE WITHHOLDING MEMBERS, and that is the safety property rather than a
    /// style. Named positively, a member added later would silently not withhold: the
    /// pass would set it and the files it covers would go on being offered. Named this
    /// way an unconsidered member keeps the file, which is the direction a mistake here
    /// has to fail in.
    /// </summary>
    public static bool Withholds(this DeclaredProductOutcome outcome) =>
        outcome is not (DeclaredProductOutcome.DeclaredProductNotInstalled
            or DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile
            or DeclaredProductOutcome.DeclaredPatchNotRegistered
            or DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile);
}
