using System.Diagnostics;
using System.IO.Abstractions;
using System.Security;
using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Resources;

namespace InstallerClean.Services;

/// <summary>
/// Default <see cref="IFileSystemScanService"/> implementation. Pairs
/// the API output from <see cref="IInstallerQueryService"/> with a
/// directory walk of <c>C:\Windows\Installer</c> via the injected
/// <see cref="IFileSystem"/>.
/// </summary>
public sealed class FileSystemScanService : IFileSystemScanService
{
    private readonly IInstallerQueryService _queryService;
    private readonly IFileSystem _fs;
    private readonly IShortNameCreationProbe? _shortNames;
    private readonly IFileIdentityReader? _fileIds;
    private readonly IDeclaredProductCheck? _declaredProducts;
    private readonly IFileTimesReader? _fileTimes;
    private readonly IPendingRebootService? _installerActivity;
    private readonly IInHandRecovery? _recovery;
    private readonly TimeProvider _clock;
    private readonly IEnumerable<string>? _overrideFiles;
    private readonly string? _installerFolderOverride;

    // How often the walk, the classification loop and the declared-product screen
    // report where they have reached. Each runs once per file in a folder whose size
    // is the machine's, so reporting per file would make the number of updates a
    // property of the machine: the walk reports on each multiple of the stride, and
    // the other two divide their own length so that a folder of any size produces
    // about the same number of updates. A host throttles again on its own
    // account; this is what keeps the work off a folder holding millions of
    // files.
    private const int WalkReportStride = 1_000;
    private const int ClassifyReportCount = 200;

    /// <summary>Production constructor. DI supplies every dependency; the override fields stay null.</summary>
    /// <remarks>
    /// Microsoft.Extensions.DependencyInjection resolves the public ctor
    /// with the most resolvable parameters and ignores internal ctors.
    /// The test ctors below are <c>internal</c> so DI cannot select one
    /// at resolution time and pass defaults the production code never
    /// expects.
    ///
    /// The short-name probe is the one dependency that decides nothing, and it is
    /// here rather than sampled by a host so that both hosts report the same
    /// figure without either having to remember to ask.
    /// </remarks>
    public FileSystemScanService(IInstallerQueryService queryService, IFileSystem fileSystem,
        IShortNameCreationProbe shortNames, IFileIdentityReader fileIdentities,
        IDeclaredProductCheck declaredProducts, IFileTimesReader fileTimes, TimeProvider clock,
        IPendingRebootService installerActivity, IInHandRecovery recovery)
        : this(queryService, fileSystem, shortNames, null, null, fileIdentities, declaredProducts,
            fileTimes, clock, installerActivity, recovery) { }

    /// <summary>
    /// Test constructor. Injects a filesystem and nothing else, for the tests
    /// whose subject is the walk itself.
    /// </summary>
    internal FileSystemScanService(IInstallerQueryService queryService, IFileSystem fileSystem)
        : this(queryService, fileSystem, shortNames: null, overrideFiles: null,
            installerFolderOverride: null, fileIdentities: null) { }

    /// <summary>Test constructor. Injects a fake file list.</summary>
    internal FileSystemScanService(IInstallerQueryService queryService, IEnumerable<string>? overrideFiles)
        : this(queryService, new AppFileSystem(), null, overrideFiles, null, null, null) { }

    /// <summary>Test constructor. Points enumeration at a real directory.</summary>
    internal FileSystemScanService(IInstallerQueryService queryService, IEnumerable<string>? overrideFiles, string? installerFolderOverride)
        : this(queryService, new AppFileSystem(), null, overrideFiles, installerFolderOverride, null, null) { }

    /// <summary>
    /// Test constructor. Injects an <see cref="IFileSystem"/> so the
    /// scan-against-registered-set logic can be verified without
    /// touching <c>C:\Windows\Installer</c> on the host machine.
    /// </summary>
    internal FileSystemScanService(IInstallerQueryService queryService, IFileSystem fileSystem,
        IEnumerable<string>? overrideFiles, string? installerFolderOverride)
        : this(queryService, fileSystem, null, overrideFiles, installerFolderOverride, null, null) { }

    /// <summary>
    /// Test constructor carrying the short-name probe as well, for the tests
    /// whose subject is what the scan reports about the machine.
    /// </summary>
    /// <param name="shortNames">
    /// Null in every test that is not about this, and a scan without one reports the
    /// setting as <see cref="ShortNameCreationLabels.Unreadable"/>, which says nothing
    /// was established, rather than as any setting a machine can have.
    /// </param>
    /// <param name="fileIdentities">
    /// Null in every test that is not about it, which leaves the path comparison a
    /// string match and nothing more, so the tests that pin the string
    /// classification go on pinning it.
    /// </param>
    /// <param name="declaredProducts">
    /// Null in every test that is not about it, on the same rule. A scan built
    /// without one skips the declared-product screen and nothing else: no candidate
    /// is kept back on its account, and nothing from it reaches the refusal log or
    /// the withholding split. The tests whose subject IS the screen inject one.
    ///
    /// DEFAULTED, WHICH IS THE ONE THING TO BE CAREFUL OF HERE. Every other seam on
    /// this constructor has to be spelled, so a test carries a null for each
    /// collaborator it is not about and the reader can see what was decided. This
    /// one may be left off, and the hazard that buys is narrow but real: a test
    /// asserting that the screen does NOT keep a file back passes just as well
    /// against a scan that has no screen at all. A test whose subject is this
    /// injects one for BOTH directions, and the pinning test for what the default
    /// itself means is in the suite beside them.
    /// </param>
    /// <param name="fileTimes">
    /// Null in every test that is not about the age check, which runs no age check at
    /// all, on the same terms as <paramref name="declaredProducts"/> and with the same
    /// hazard: a test asserting that the age check lets a file through passes just as
    /// well against a scan that has none. The tests whose subject is the age check
    /// inject a reader and show it holding a file back in the same fixture, and the
    /// pinning test for the default is beside them. Production always supplies one.
    /// </param>
    /// <param name="clock">
    /// The clock the age check judges against. Null means the system clock; the hosts
    /// pass <see cref="FileStampClock"/>.
    /// </param>
    /// <param name="installerActivity">
    /// What the scan reads Windows Installer's in-progress signals through, just after its
    /// clock. Null reads nothing, and the age check then judges every file by its times
    /// alone, on the terms <paramref name="fileTimes"/> sets out. Production always
    /// supplies one.
    /// </param>
    /// <param name="recovery">
    /// What the scan puts back a file an earlier batch left through, before anything else. Null
    /// puts nothing back and looks for nothing. Production always supplies one.
    /// </param>
    internal FileSystemScanService(IInstallerQueryService queryService, IFileSystem fileSystem,
        IShortNameCreationProbe? shortNames,
        IEnumerable<string>? overrideFiles, string? installerFolderOverride,
        IFileIdentityReader? fileIdentities,
        IDeclaredProductCheck? declaredProducts = null,
        IFileTimesReader? fileTimes = null,
        TimeProvider? clock = null,
        IPendingRebootService? installerActivity = null,
        IInHandRecovery? recovery = null)
    {
        _queryService = queryService;
        _fs = fileSystem;
        _shortNames = shortNames;
        _fileIds = fileIdentities;
        _declaredProducts = declaredProducts;
        _fileTimes = fileTimes;
        _installerActivity = installerActivity;
        _recovery = recovery;
        _clock = clock ?? TimeProvider.System;
        _overrideFiles = overrideFiles;
        _installerFolderOverride = installerFolderOverride;
    }

    /// <summary>
    /// Whether this scan runs the age check, for the test that holds the hosts' scan
    /// to running it. Every test constructor defaults the reader to null.
    /// </summary>
    internal bool ChecksAge => _fileTimes is not null;

    /// <summary>
    /// Whether this scan reads Windows Installer's in-progress signals after its clock,
    /// for the test that holds the hosts' scan to reading them. Every test constructor
    /// defaults the reader to null.
    /// </summary>
    internal bool ReadsInstallerActivity => _installerActivity is not null;

    /// <summary>
    /// Whether this scan puts back what an earlier batch left before it lists anything, for
    /// the test that holds the hosts' scan to doing so. Every test constructor defaults it
    /// to null.
    /// </summary>
    internal bool PutsBackWhatWasLeftInHand => _recovery is not null;

    /// <summary>
    /// Whether this scan judges file times against <see cref="FileStampClock"/>, for the
    /// test that holds the hosts' scan to it. Every test constructor takes a clock of its
    /// own or the system's.
    /// </summary>
    internal bool JudgesOnTheFileStampClock => _clock is FileStampClock;

    /// <summary>
    /// Whether this scan puts candidates to the declared-product screen, for the test
    /// that holds the hosts' scan to doing so. Every test constructor defaults the
    /// screen to null.
    /// </summary>
    internal bool ScreensDeclaredProducts => _declaredProducts is not null;

    public async Task<ScanResult> ScanAsync(
        IProgress<ScanProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        // WHAT AN EARLIER BATCH LEFT GOES BACK FIRST, BEFORE THE CLOCK IS READ. A Move or
        // Delete has one file at a time out of its place, in the app's own folder inside
        // this one. A process that dies in that moment leaves it there, and so does a
        // rename back that Windows refuses, where the walk below does not look. The rename back moves the file's change time, and the
        // age check keeps a file changed at or after the clock, so a file put back after
        // the clock was read would be kept for this scan. Put back before it, and with
        // the wait made below after a put-back, the file is walked and judged as any
        // other is.
        //
        // A put-back waiting for another's turn tells its host as the wait goes on past a
        // moment and as it ends (ScanProgressUpdate.IsPutBackWait).
        //
        // A put-back cancelled part way has put back what it reached, and is said to the host as
        // a whole one is before the cancel goes on (InHandRecoveryCancelledException.SoFar),
        // as is one that had listed the folder and has nothing to say: it may have found a
        // file gone that an earlier scan named as left (InHandRecoveryResult.Unreached).
        InHandRecoveryResult putBack;
        try
        {
            putBack = _recovery is null
                ? InHandRecoveryResult.None
                : await _recovery.RecoverAsync(
                        _installerFolderOverride ?? InstallerCacheHelpers.InstallerFolder, cancellationToken,
                        progress is null ? null : waiting => progress.Report(ScanProgressUpdate.WaitingForAPutBack(waiting)))
                    .ConfigureAwait(false);
        }
        catch (InHandRecoveryCancelledException cancelled)
        {
            // A host that throws as it is told costs the scan nothing: the cancel goes on as it came.
            try
            {
                if (cancelled.SoFar.SaysAnything || cancelled.SoFar.Unreached is not null)
                    progress?.Report(ScanProgressUpdate.ForPutBack(cancelled.SoFar));
            }
            catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
            {
                CrashLog.TryWrite(ex);
            }
            throw;
        }

        // Said to the host now and not left to the result: a scan that stops or is
        // cancelled further down returns none, and the files are back all the same. It is
        // said before the wait, which a cancel ends, where files were only left, and where
        // the put-back found nothing to say, so that the host knows the files an earlier
        // scan named as left were looked for.
        if (_recovery is not null) progress?.Report(ScanProgressUpdate.ForPutBack(putBack));

        if (putBack.PutBack.Count > 0 || putBack.SecondNamesRemoved > 0)
        {
            // See InHandPause.AfterAPutBack: the clock read below must be in a later
            // step of the system clock than the rename was, or the removal of a file's
            // second name, which changes its count of names.
            await InHandPause.SinceAsync(Stopwatch.GetTimestamp(), InHandPause.AfterAPutBack, cancellationToken)
                .ConfigureAwait(false);
        }

        // The age check's clock, read once and before the walk, so every candidate is
        // judged against the same instant and a file created or changed while the
        // scan runs is later than it. The wall-clock reading taken just before it is what
        // the age check measures the wall clock's own advance from once every file's times
        // are read (CachedFileAge.ClockWentBack). It comes first: taken after the clock, it
        // would start after a step back falling between the two, which the age check would
        // then not see while the files stamped after it read as before the clock.
        //
        // THE CHANGE JOURNAL IS READ FIRST, BEFORE BOTH. A file whose last record is numbered at
        // or above the number read here is kept whatever its times say (CachedFileAge.Judge), and
        // read before the clock, the reading leaves no stretch after the clock in which a change
        // could be recorded below it. It is not read between the two clock readings, which a
        // step forward there and back later would let through. Task.Run keeps its handle open
        // off the calling thread, as the signals' read below is kept.
        var journalAtClock = _fileTimes is null
            ? null
            : await Task.Run(() => _fileTimes.ReadJournal(InstallerFolderForTheJournal), cancellationToken)
                .ConfigureAwait(false);
        var wallAtStart = CachedFileAge.ReadWallClock(_clock);
        var scanClock = _clock.GetUtcNow();

        // WINDOWS INSTALLER'S IN-PROGRESS SIGNALS, READ AFTER THE CLOCK AND NEVER BEFORE
        // IT. A session running at the clock is either still running here, and every file
        // the walk finds is kept, or it has ended, having written the records naming every
        // copy it kept. Read the other way round, a session starting between the two reads
        // could put a copy in the folder with a time before the clock and no signal seen.
        // The same four signals hold a Move or Delete (IPendingRebootService), and a queued
        // restart rename naming the folder is among them because it can put a file there
        // under a cached package's name at the restart. Check throws in the one case its
        // own summary names, which leaves through the caller's error path before anything
        // is walked. Task.Run keeps its registry, file and volume reads off the calling
        // thread, for the reason the walk below gives.
        var installerActivity = _installerActivity is null
            ? null
            : await Task.Run(_installerActivity.Check, cancellationToken).ConfigureAwait(false);

        progress?.Report(new ScanProgressUpdate(Strings.Status_ScanningCache));

        // The folder the walk lists, in the spelling it lists it in. Every walked file
        // is spelled under it, and the correlation counts measure every registered
        // path against it (NamesFileDirectlyIn).
        var walkedFolder = (_installerFolderOverride ?? InstallerCacheHelpers.InstallerFolder)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        // Resolved once for the scan, before the walk, and off the caller's thread:
        // the GUI calls ScanAsync from the dispatcher, and the resolution opens a
        // handle on the folder. Both guard sites below resolve their own candidate per
        // file against it (see InstallerCacheRoot). The cancellation token is not
        // passed: the resolution is one handle open that nothing can interrupt, and
        // the walk and the loops below observe cancellation.
        var cacheRoot = await Task.Run(() => InstallerCacheRoot.Resolve(_installerFolderOverride))
            .ConfigureAwait(false);

        // THE SCAN STOPS HERE WHERE THE KERNEL SPELLS THE FOLDER SOME OTHER WAY THAN
        // THE WALK WOULD, as it does where the folder, or a folder above it, is a
        // junction or a directory symbolic link, and can where a volume is mounted at
        // the folder, depending on the name Windows gives that volume. Every
        // registered path the kernel resolves arrives in its spelling
        // (InstallerQueryService's NormaliseLocalPackagePath), so on such a machine no
        // resolved record names a file in the walked folder and the path comparison
        // below could match no walked file to a resolved record. Nothing has been
        // walked and no record has been read at this point.
        //
        // COMPARED EXACTLY AS NamesFileDirectlyIn COMPARES, through the same
        // SpellsTheSameFolder, so every scan that passes is one whose correlation
        // counts can see a record naming the walked folder. Case, which can differ
        // between the two on an ordinary machine, never stops a scan. A wider
        // comparison here would pass a machine the counts below cannot read, and a
        // narrower one would stop ordinary machines.
        //
        // Only a proven root is compared. A root the kernel never expanded is the
        // walked spelling made absolute, which says nothing about where Windows
        // reports the folder.
        if (cacheRoot.Proven && !SpellsTheSameFolder(walkedFolder, cacheRoot.Resolved))
            throw new LocalisedInvalidOperationException(string.Format(
                Strings.Error_ScanInstallerFolderElsewhere, ShownAsAFolder(cacheRoot.Resolved)), Strings.Error_NothingOfferedNothingRemoved);

        // Walk the disk BEFORE querying the API, and materialise the walk here
        // rather than leaving it lazy. A package cached after the walk finishes
        // is then simply absent from the candidate set. A file the walk found
        // that is registered while the scan runs meets the age check, which keeps
        // a file created, written or changed at or after the clock, and then the
        // check made just before a Move or Delete, which reads the records again
        // and re-runs this decision on it. Task.Run keeps
        // the walk off the calling thread: the GUI calls ScanAsync from the
        // dispatcher, and a synchronous directory walk here would freeze the very
        // window the scan keeps free.
        // ConfigureAwait(false): Core services do not bind to a caller's
        // SynchronizationContext.
        List<WalkedFile> diskFiles;
        if (_overrideFiles is not null)
        {
            // An injected list has no directory entry behind it, so the size is
            // asked for here. Test-only, which is why it is not worth a Task.Run.
            diskFiles = _overrideFiles.Select(p => new WalkedFile(p, StatSize(p))).ToList();
        }
        else
        {
            // Untrimmed, because a folder spelled as a bare volume root ("E:\")
            // trimmed to "E:" names the current directory on that volume.
            var folder = _installerFolderOverride ?? InstallerCacheHelpers.InstallerFolder;
            diskFiles = await Task.Run(() => MaterialiseInstallerFiles(folder, progress, cancellationToken), cancellationToken)
                .ConfigureAwait(false);
        }

        progress?.Report(new ScanProgressUpdate(Strings.Status_QueryingApi));

        var query = await _queryService.GetRegisteredPackagesAsync(progress, cancellationToken)
            .ConfigureAwait(false);
        var registered = query.Packages;

        var registeredPaths = new HashSet<string>(
            registered.Select(p => p.LocalPackagePath),
            StringComparer.OrdinalIgnoreCase);

        var removable = new List<OrphanedFile>();

        // Files from the walk the scan declined to offer, which the left-alone line counts
        // with the registrations. The containment check, the identity comparison, the
        // wholesale withholding, the declared-product screen and the age check each add to
        // it, and the tally below records which.
        var withheld = new List<OrphanedFile>();

        // Which decision put each of those there, kept apart because the report reads
        // them apart. It travels beside the list rather than being derived from it
        // afterwards: the list holds files and the files carry no verdict, so the only
        // place the question can be answered is where the decision is taken.
        var withheldBy = new WithholdingSplitTally
        {
            Journal = journalAtClock is null ? AgeCheckJournal.NotRead : AgeCheckJournal.Read,
        };

        // Candidates no registration claims by path and the containment check let
        // through, in walk order. Four passes decide THIS half of the offer: the path
        // comparison, the file-identity match below it, the declared-product screen and
        // the age check. A survivor of all four is an offered file.
        //
        // IT IS ONE OF TWO SOURCES OF OFFERED FILES AND THE OTHER IS NOT THE WALK AT
        // ALL. A superseded patch reaches the offer from the registered set, having
        // passed a condition about products rather than about paths. Keeping this list
        // separate is what lets the three sanity gates below be measured against what
        // the path comparison produced rather than against the whole offer, which is a
        // different quantity and would read a machine whose only offered files were
        // superseded patches as a machine whose comparison found nothing.
        var unclaimedByPath = new List<OrphanedFile>();

        // Budgeted, because a refusal is a per-file event on a loop whose length
        // is the size of C:\Windows\Installer. The guard's every input is a
        // machine-wide condition, so what refuses one candidate usually refuses
        // the lot: the cache root's own resolution degrading leaves every path
        // measured against an unexpanded root, and a filter driver refusing
        // CreateFile, or an attribute read failing across the folder, leaves
        // every verdict unproven. One full CrashLog.TryWrite each would rotate
        // crash.log, which holds 512 KB with one archive, many times over in one
        // scan, and nothing that was in the file before the scan would survive.
        // The refusals are also the least informative entries possible, being
        // near-identical restatements of one condition.
        // Cause strings, rather than the bare exception, because both sites
        // synthesise an InvalidOperationException: all four kinds carry the same
        // type and HRESULT, so without them the budget's novel-cause escape
        // hatch would fire once and swallow the other three.
        var refusalLog = new PerItemFailureLog("Scan",
            "The file behind each of them was left alone.");

        long stillUsedBytes = 0;
        // Registrations Windows reports superseded (2) and obsoleted (4), counted off
        // the machine rather than off the offer. See the increment site.
        int supersededRegistrations = 0;
        int obsoletedRegistrations = 0;
        int refusedCandidates = 0;
        // Superseded rows that reached the offer and that the containment check then kept
        // back, counted by its verdict. The rows stay on the kept list, so the left-alone
        // line has them already; these say why, for the report, and count them among the
        // files the finished screen and the command line say were held back.
        var supersededContained = new ContainmentTally();
        int missingAffected = 0;
        int missingUnaffected = 0;
        // The correlation gate's inputs, counted here rather than derived from the
        // branches below because they answer a different question from the ones
        // those branches exist for. Every registered row is measured by ONE rule,
        // whether it is removable or not: a survivor count that tested the
        // non-removable half on File.Exists alone and the removable half only after
        // the containment guard is two rules in one sum, and the larger half then
        // proves nothing about the folder at all.
        //
        // ALL THREE ASK ABOUT ONE POPULATION, the registrations naming a file
        // directly in the folder this run walked, and they ask it of every row on
        // the same rule whatever state the row carries.
        //
        // The missing count is separate from the two the report speaks and does
        // not replace them. Those drive the missing-from-disk line on both hosts
        // and the result-log payload, and a registration naming a file somewhere
        // other than this folder that has gone is exactly as much of a problem, so
        // narrowing them would silence something that is right to say. What that
        // is not is evidence about whether the records and THIS folder describe the
        // same place, which is all the gate is asking.
        int registeredNamingFolder = 0;
        int registeredInFolderPresent = 0;
        int missingInFolder = 0;
        var sizedPackages = new List<RegisteredPackage>(registered.Count);

        // Declared out here for the same reason: the three gates below the loops
        // read it, and it is taken inside them. Zero is the honest starting value,
        // a scan that leaves before the walk finishes having produced no
        // candidates for anything to have judged.
        var candidatesFromWalk = 0;

        // And these for the same reason again. A default tally is zero attempts,
        // which reads as a comparison that never ran rather than as one that ran
        // clean, and a scan leaving before the identity pass is exactly that.
        var registrationIdentityReads = default(FileIdentityReadTally);
        var candidateIdentityReads = default(FileIdentityReadTally);

        // And the drives and shares the declared-product screen gives up, the waits it
        // makes, what it reads of each listed installation's cached package and the running
        // account's own per-user source lists it reads, and the product keys whose source list
        // did not read, which the result built after the block below carries.
        IReadOnlyList<SourceRootGivenUp> sourceRootsGivenUp = [];
        var sourceWaitCount = 0;
        var cachedPackageCensus = CachedPackageCensus.None;
        var ownPerUserSourceLists = OwnPerUserSourceLists.None;
        var unlistedKeyHolds = UnlistedKeyHolds.None;
        var sourcesHolds = SourcesHolds.None;
        var keysWithAListUnread = 0;

        // The closing entry is owed on every exit, not just the clean one: a
        // cancel and the correlation gate both leave through here, and the gate
        // in particular fires on exactly the kind of broken machine that makes
        // the guard refuse wholesale, so its run is the one whose suppressed
        // count is worth having.
        try
        {
        // One update per this many files, so a folder of any size produces about
        // ClassifyReportCount of them. Floored at one, so a folder shorter than
        // that reports every file rather than none.
        var classifyStride = Math.Max(1, diskFiles.Count / ClassifyReportCount);
        var classified = 0;

        foreach (var walked in diskFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Counted before the tests below rather than after them, so the
            // position measures how far through the folder the loop has reached
            // rather than how many files got past the tests. Every file in the
            // list reaches this line, and the last one is reported whatever the
            // stride, so the position always ends on the total.
            classified++;
            if (classified % classifyStride == 0 || classified == diskFiles.Count)
                progress?.Report(new ScanProgressUpdate(
                    string.Format(Strings.Status_MatchingCount,
                        DisplayHelpers.FormatCount(classified),
                        DisplayHelpers.FormatCount(diskFiles.Count)),
                    IsMilestone: false, Position: classified, Total: diskFiles.Count));

            var filePath = walked.FullPath;
            if (registeredPaths.Contains(filePath))
                continue;

            // Re-checked rather than trusted from the walk: the walk filters on
            // the same test, but an override file list does not go through it.
            var ext = PathText.GetExtension(filePath);
            if (!IsCacheExtension(ext))
                continue;

            var file = new OrphanedFile(
                FullPath: filePath,
                SizeBytes: walked.SizeBytes,
                IsPatch: ext.Equals(".msp", StringComparison.OrdinalIgnoreCase),
                IsRemovablePatch: false,
                IsObsoleted: false,
                Reason: Strings.Reason_Orphaned);

            // A REPARSE POINT IS KEPT BACK HERE, AND THIS LOOP NEITHER OPENS IT NOR PUTS
            // IT TO THE CONTAINMENT CHECK. The walk read the attribute off the directory
            // entry and marked the file, and the check would refuse it on the same
            // attribute. It goes on the withheld list, which puts it on the left-alone
            // line and in the Details window, and the report counts it among the check's
            // refusals. Nothing that judges a candidate reaches it: the identity
            // comparison, the screen and the age check run over the list below, which it
            // never joins.
            //
            // It is kept out of refusedCandidates, which the root-unresolved gate below
            // reads as evidence that the comparison against the cache root failed. A
            // reparse point is refused whatever the root resolved to.
            if (walked.IsReparsePoint)
            {
                withheld.Add(file);
                withheldBy.Contained(CandidateGuard.RemovalSafety.Refused);
                continue;
            }

            // The containment check on every other file. A walked file came out of the
            // folder root, and the check establishes that it resolves there and is not a
            // reparse point before anything can offer it. A file it refuses or cannot
            // answer for is logged, under words that claim no more than the check showed,
            // and kept back on the withheld list, counted by the verdict. A transient read
            // failure is judged afresh on the next scan.
            var walkSafety = CandidateGuard.CheckSafeToRemove(filePath, cacheRoot);
            if (walkSafety != CandidateGuard.RemovalSafety.Safe)
            {
                refusedCandidates++;
                refusalLog.Record(new InvalidOperationException(
                    walkSafety == CandidateGuard.RemovalSafety.Refused
                        ? $"Removal candidate refused (not directly in the Installer cache, or a reparse point): {filePath}"
                        : $"Removal candidate left alone (its symlink status or location could not be read): {filePath}"),
                    cause: $"walk/{walkSafety}");
                withheld.Add(file);
                withheldBy.Contained(walkSafety);
                continue;
            }

            unclaimedByPath.Add(file);
        }

        // THE SECOND HALF OF THE PATH COMPARISON, and it is part of that gate
        // rather than of the declared-product screen below. The loop above asked
        // whether any registration's recorded path is SPELLED the same as a walked
        // file. This asks whether any registration's recorded path NAMES the same
        // file, which no comparison of strings can settle.
        //
        // The two are separated by cost, not by principle. Asking the filesystem
        // costs a handle per file, and this folder can hold millions of them, so the
        // string comparison runs over the whole walk and this runs over what it
        // left, which is bounded by the candidate count on one side and the
        // registration count on the other.
        //
        // A CLAIMED CANDIDATE IS NOT COUNTED ANYWHERE, and that is deliberate
        // rather than an omission. A file the string comparison matched has never
        // been counted either; it is simply claimed, and so is this one. Such a
        // file is not kept back at all: a registration names it, which is the
        // ordinary answer, and a count of it would invite a sentence about files
        // the app was unsure of that was false of every one of them.
        //
        // A CANDIDATE THIS PASS CANNOT IDENTIFY IS A DIFFERENT THING AND IS KEPT
        // BACK. It leaves the candidate list as well, but it goes onto the withheld
        // list rather than out of the reckoning. What was read on each side is
        // counted, in the two tallies this returns.
        //
        // THE THREE GATES BELOW ARE MEASURED BEFORE IT RUNS, and before the
        // declared-product screen and the age check too. Each of them reads an empty
        // candidate list as evidence that the comparison never worked, and a
        // candidate dropped here is the comparison WORKING: it found the registration
        // that names the file. Counting after the drop would let a machine whose every candidate
        // turned out to be a registered file under another spelling be refused as a
        // machine whose comparison was broken, and counting after the screen would
        // do the same to a machine whose candidates were all kept back.
        candidatesFromWalk = unclaimedByPath.Count;

        (registrationIdentityReads, candidateIdentityReads) =
            DropCandidatesRegisteredUnderAnotherSpelling(
                unclaimedByPath, withheld, withheldBy, registered, cancellationToken);

        // WHAT DECIDES THIS HALF OF THE OFFER: TWO COMPARISONS, ONE SCREEN AND ONE
        // AGE CHECK, and the difference between them is which end they start at. The
        // path comparison and the file-identity match above both start at a
        // REGISTRATION and ask whether it names this file. The screen a few lines
        // below starts at the FILE: it asks an installation package which product
        // it declares itself to belong to, puts that product code to Windows, and
        // keeps the file back where Windows still holds a record of it and some
        // installation of it opens a package, its cached copy or its original at a
        // source, not shown to be another file, or where the question could not be
        // settled. It asks a patch which patch it declares itself to be, finds the
        // registrations Windows holds of that patch, and keeps the file back where
        // some registration records no cached copy shown to be another present file, or
        // where the question could not be settled; see IDeclaredProductCheck. The age
        // check after it also starts at the file, and asks it when it was last created,
        // written or changed. Both can subtract from the offer and do nothing else, so
        // what survives all four is the offer.
        //
        // THE CLASS WHERE A REGISTRATION EXISTS AND THE SCAN FAILED TO MATCH IT TO
        // ITS FILE is reached by four separate mechanisms besides, which is the
        // thing to know before anybody simplifies one of them away. A registration
        // written in a spelling the walk never produces is matched by volume serial
        // and file ID immediately above, whatever it was spelled as, for as long as
        // its recorded path can be opened. A product the API enumeration lost is
        // claimed by the registry fallback instead, which reads the same UserData
        // keys and contributes the same paths. When the fallback is ALSO failing
        // reads, the scan does not offer the file: it refuses outright, at
        // InstallerQueryService's records-unreadable gate, on one unreadable
        // product and any fallback failure but a program's own patch list, which
        // records no cached file. And a recorded path holding an
        // environment variable is expanded before it is resolved, so it is compared
        // as the path it names.
        //
        // ALL FOUR OF THOSE READ A REGISTRATION, WHICH IS WHY THE SCREEN IS NOT ONE
        // MORE OF THEM. Where a product's or a patch's records hold no path to
        // match, all four have nothing to work from and nothing records the gap: a
        // LocalPackage value that is present and zero-length merges no claim AND
        // sets no shortfall, so the enumeration reports itself complete while short
        // of a claim, and the cached file is walked and matched against nothing.
        // Asking the file is the only view of that which does not go through the
        // records, and the screen is what keeps such a file.
        //
        // A REGISTRATION WHOSE RECORDED PATH RESOLVES TO NOTHING, WHERE THAT IS NOT A
        // READ FAILURE, IS REACHED BY THE SCREEN. No counter fires and no gate
        // refuses for it, and the file it means can sit in the folder under a
        // spelling the identity match cannot reach, there being nothing to open. The
        // screen starts at that file and has no interest in the registration that
        // could not be resolved. Where the file is an installation package, the
        // screen either finds the declared product installed with a recorded package
        // that is not present, or fails to settle the question, and both keep the
        // file. Where the file is a patch, the screen keeps it where it finds that
        // registration with its recorded copy not present, and where it cannot settle
        // the patch's registrations.
        //
        // THE FOUR ABOVE ARE NOT BELT AND BRACES. Each is there for the case written
        // beside it, which none of the others reaches.
        //
        // AND THE FIFTH IS HERE: A CLAIM THIS SCAN COULD NOT SETTLE WITHHOLDS THIS
        // WHOLE HALF. Where any registration's recorded path could not be turned into
        // a path at all, or could be but the filesystem would not settle its spelling,
        // that claim is compared in a form that need not match how the walk spells the
        // cached file it names, so any candidate in this list can be that file. WHICH ONE
        // cannot be established: the claim did not resolve, and the identity
        // match immediately above cannot be relied on to have reached it, since the
        // reasons a path will not resolve are largely the reasons a handle on it will
        // not open. Every candidate is therefore one that claim could have meant, so
        // none of them can be offered.
        //
        // IT CAN BE CAUSED BY AN ABSENCE OR BY A PERMISSION. Where the app can detect
        // that one of its own checks did not answer, it offers nothing that scan, and
        // no weighing of how often the condition arises enters it. So an unattached
        // drive, an unmapped share and a refused handle withhold alongside a value
        // that is not a path.
        //
        // A REGISTRATION WHOSE FILE IS SIMPLY GONE REACHES NONE OF THIS. The resolver
        // climbs to an existing ancestor and reattaches the missing suffix as text, so
        // a missing file resolves normally and this rule never sees it. What fires here
        // is a value that is not a path, or one the filesystem declined to settle.
        //
        // THE SUPERSEDED HALF OF THE OFFER IS WITHHELD ON THE SAME CONDITION, BY THE
        // ENUMERATION RATHER THAN HERE. Those rows come from the registered set rather
        // than from this candidate list, and a claim kept in a spelling nothing
        // resolves need not land on the row for the file it means, so it cannot be
        // relied on to take the verdict off it. InstallerQueryService asks
        // EnumerationCensus.AnyRecordedPathUnestablished before it returns and takes
        // the removable verdict off every superseded row where it answers true.
        //
        // IT IS NOT WITHHELD ON A SECOND COPY. A second copy is registered under its own
        // product code and is therefore asked by the per-product condition like any
        // other product, whatever the cached patch's own Template names, so a patch it
        // still holds takes the offer away. A product the registry names that this scan
        // could not ask about, a condition below, is also a product the scan could not
        // account for, and the enumeration withholds the superseded half on that count.
        //
        // THE QUESTION IS ASKED OF THE CENSUS RATHER THAN ASSEMBLED HERE. Naming the
        // members one by one at this line is correct and is one edit away from not
        // being: a cause added to the split is then a cause this rule silently does
        // not act on, a counter still reporting it and files still being offered. So
        // the question is spelled once, where the members are.
        //
        // THE LIST OF LEGS THAT FIRED IS THE SAME CALL (WithholdingLegs.Fired) rather than a
        // second reading of the census, which would be a copy of this rule able to answer
        // differently from it after any edit to either.
        //
        // AND THE SIXTH, WHICH IS THE SAME ARGUMENT ABOUT THE OTHER HALF OF THE
        // COMPARISON. A recorded path can be settled and the file it names still not
        // be identifiable: the handle is refused, or the volume will not answer for
        // it. Such a registration claims nothing through the identity pass, so any
        // candidate in this list can be the cached file it names and WHICH ONE cannot
        // be established. It is the same conclusion for a different reason, which is
        // why the two are asked separately here and never added into one number
        // anywhere.
        //
        // TWO RECORDS, EACH ASKED ITS OWN QUESTION, AND NO MEMBER NAMED IN THIS
        // FILE. A cause added to either population is acted on because the question
        // is spelled where the members are declared, and this line only says that a
        // failure on either side withholds.
        //
        // AND A PRODUCT THE REGISTRY NAMES THAT THIS SCAN COULD NOT ASK ABOUT.
        // What all of these share is that something this scan could not establish leaves
        // it unable to say which cached files belong to which programs. Such a product
        // was never asked its InstanceType, so nothing shows it is not a second copy of a
        // program, registered under a code an instance transform produced while the
        // original package it was installed from declares the base code; and that
        // original can be a file in this folder. The per-file screen below compares
        // every installation package with the packages each listed installation not
        // ruled out as a second copy opens, and this product is on no list, so nothing
        // compares a file with it. Nor does the screen's question about a patch file
        // reach it, which may hold the patch. So no walk-derived file is offered. The
        // question is asked of the census, where its members live, on the same rule as
        // the two above.
        //
        // AND A READ OF WINDOWS INSTALLER'S RECORDS THAT FAILED, on any key but a program's
        // own Patches key, which records no cached file. The key that would not read may be
        // the only claim on a cached file, and it may be a program no walk lists, so the
        // keys handed to the screen below can be short by it. It is asked of the census too.
        //
        // A SECOND COPY THE SCAN LISTED IS NOT A CONDITION HERE. Each listed
        // installation carries whether its own InstanceType reading ruled it out as one,
        // and the screen below compares the files with the packages each such
        // installation opens and keeps every installation package where those cannot
        // all be seen.
        //
        // AND IT IS ONE CALL RATHER THAN A CONDITION PER LEG SPELLED OUT HERE. The list of
        // legs that fired and the gate read the same expression: a condition added to
        // WithholdingLeg is one this line acts on and one the list names. A condition
        // written in beside this call instead, which would withhold an offer no leg
        // names, is what FileSystemScanServiceWithholdingLegsTests holds this line against.
        if (WithholdingLegs.Any(query.Census, registrationIdentityReads))
        {
            // Every candidate is already kept back on a fact about the machine, so the
            // per-file screen below could only reach the same answer at the cost of
            // opening it. None is handed to the screen.
            //
            // Candidates the identity pass already withheld one at a time are on the
            // withheld list and off this one, so nothing lands on it twice.
            withheld.AddRange(unclaimedByPath);
            withheldBy.Wholesale(unclaimedByPath.Count);
            unclaimedByPath.Clear();
        }

        // THE SCREEN IS A PHASE OF ITS OWN IN THE PROGRESS, with a milestone here and a
        // count against the files it is handed. It reads each file and asks Windows about
        // what the file declares, so on a folder holding thousands of candidates it runs
        // long after the matching count has reached its total. The milestone is reported
        // on every scan, one with nothing left to screen included, so a host dividing its
        // bar by the milestones divides it the same way on every machine.
        progress?.Report(new ScanProgressUpdate(Strings.Status_CheckingRemaining));

        (sourceRootsGivenUp, sourceWaitCount, cachedPackageCensus, ownPerUserSourceLists, unlistedKeyHolds, sourcesHolds) = WithholdCandidatesByWhatTheyDeclare(
            unclaimedByPath, withheld, withheldBy, cacheRoot, query.Installations, query.UnlistedProductKeys, cancellationToken,
            (ex, cause) => refusalLog.Record(ex, cause), progress, query.PatchListsReadByInstallation);

        // The screen reads no product key on a scan whose files were all held before its last
        // step or that had none to screen, and can stop before the last key, so this is asked of
        // every key without an InstallProperties key on its own. It reads the registry alone and
        // decides nothing.
        keysWithAListUnread =
            _declaredProducts?.CountKeysWithAListUnread(query.UnlistedProductKeys, cancellationToken) ?? 0;

        // THE LAST DECISION ON THIS HALF, AND IT TAKES WHAT THE SCREEN LET THROUGH.
        // Run after the screen rather than before it, so the screen's own verdicts
        // are counted where they always were and this counts only what it kept
        // back from the offer.
        WithholdCandidatesNotShownSettled(
            unclaimedByPath, withheld, withheldBy, scanClock, wallAtStart, journalAtClock,
            installerActivity, cancellationToken);

        removable.AddRange(unclaimedByPath);

        // Stat every registered package once here so the Details window
        // doesn't have to hit disk on the UI thread when it opens.
        foreach (var pkg in registered)
        {
            cancellationToken.ThrowIfCancellationRequested();

            long size = 0;
            bool exists = false;
            try
            {
                if (_fs.File.Exists(pkg.LocalPackagePath))
                {
                    exists = true;
                    size = _fs.FileInfo.New(pkg.LocalPackagePath).Length;
                }
            }
            // Same narrowed set as SafeLength: IOException for locked /
            // vanished, UnauthorizedAccessException for the deeply ACL'd payload
            // subfolder case, SecurityException for the rare CAS-policy path.
            // OOM / SOH propagate.
            catch (IOException) { /* file vanished or locked between Exists and Length */ }
            catch (UnauthorizedAccessException) { /* unreadable payload subfolder */ }
            catch (SecurityException) { /* CAS policy denies the FileInfo construction */ }

            var sized = pkg with { FileSizeBytes = size, FileExists = exists };

            // The correlation measurement, taken on every registered row before
            // the branch below splits them by verdict. A row's verdict has
            // nothing to do with whether the two sides of the scan describe the
            // same folder, so measuring it inside the branches is what would let
            // two rules into one sum.
            var namesFileInFolder = NamesFileDirectlyIn(pkg.LocalPackagePath, walkedFolder);
            if (namesFileInFolder)
            {
                registeredNamingFolder++;
                if (exists) registeredInFolderPresent++;
            }

            // THE SCAN-TIME COUNTS, TAKEN OFF THE MACHINE AND NEVER OFF THE OFFER.
            // Every cached patch path whose merged row Windows reports superseded or
            // obsoleted is counted here, one per path however many programs register
            // the patch, whatever its removability, whether or not its file is on the
            // disk and whether or not anything is offered. A count derived from the
            // offer sees only the rows that reached it, so it cannot answer whether a
            // machine HAS any. Obsoleted patches are not offered at all, so this is
            // the only way that class is ever visible. The superseded count's
            // difference from the offered figure is a mixed set, several separate
            // conditions keeping a row off the offer, so no single cause is stated
            // for it.
            if (pkg.PatchState == 2) supersededRegistrations++;
            else if (pkg.PatchState == 4) obsoletedRegistrations++;

            // A SUPERSEDED PATCH THAT SURVIVED EVERY WITHHOLDING IS OFFERED, and this
            // is the branch that offers it. What it rests on is not this line: by the
            // time a row arrives here carrying IsRemovable it has passed a positively
            // read Superseded state, its own Uninstallable read as zero or its own record
            // read as holding none (InstallerQueryService.OwnRecordHoldsNoUninstallable), and the
            // per-product condition that asks whether anything on any product sharing
            // the patch could be uninstalled and roll back onto its file. Four later
            // passes can still take the verdict away and none can grant one.
            //
            // ON DISK ONLY. A removable row whose file has already gone has nothing to
            // offer and belongs in the missing counts below, which is where it goes.
            //
            // THE CONTAINMENT GUARD RUNS HERE TOO, exactly as it does on a walked
            // candidate, and for the same reason: a registered path is a string out of
            // the records rather than something this run enumerated, so it has not been
            // shown to sit directly in the cache folder and must not be offered on the
            // strength of the records alone.
            if (exists && sized.IsRemovable)
            {
                var safety = CandidateGuard.CheckSafeToRemove(pkg.LocalPackagePath, cacheRoot);
                if (safety == CandidateGuard.RemovalSafety.Safe)
                {
                    removable.Add(new OrphanedFile(
                        FullPath: pkg.LocalPackagePath,
                        SizeBytes: size,
                        IsPatch: true,
                        IsRemovablePatch: true,
                        IsObsoleted: false,
                        Reason: Strings.Reason_Superseded));
                    // AND IT COMES OUT OF THE KEPT LIST, which is the half that is
                    // easy to forget. The kept list drives the left-alone count, the
                    // left-alone bytes and the details window, so a row on the offer
                    // that stayed in it would be shown to the user twice and counted
                    // on both summary lines. Taking the row out here applies that rule
                    // at the one place that can see both destinations.
                    continue;
                }

                // A ROW THE CHECK REFUSES OR CANNOT ANSWER FOR STAYS ON THE KEPT LIST,
                // which already puts it on the left-alone line and in the details window
                // as a registered file. What it adds is a count by verdict, so the
                // finished screen and the command line count it among the files held
                // back and the report carries why.
                refusedCandidates++;
                refusalLog.Record(new InvalidOperationException(
                    safety == CandidateGuard.RemovalSafety.Refused
                        ? $"Registered removal candidate refused (not directly in the Installer cache, or a reparse point): {pkg.LocalPackagePath}"
                        : $"Registered removal candidate left alone (its symlink status or location could not be read): {pkg.LocalPackagePath}"),
                    cause: $"registered/{safety}");
                supersededContained.Record(safety);
            }

            sizedPackages.Add(sized);

            // THE BANNER FIRES WHEN SOMETHING COULD STILL REACH FOR A FILE THAT IS
            // GONE. That is the whole rule, and the split below is how it is computed.
            //
            // NEITHER BARE AXIS WOULD DO IT. Splitting on the patch STATE alone says a
            // missing superseded file is benign because Windows has marked the patch
            // replaced, and that claim is false: with the superseded files gone,
            // uninstalling the superseding patch discards both patches and goes to the
            // unpatched base, with Windows looking for the absent files. Splitting on
            // the app's own REMOVABLE verdict alone fires on every missing obsoleted
            // registration, because an obsoleted patch is not removable for a policy
            // reason rather than a dangerous one.
            //
            // So the benign half is the conjunction: the state is superseded or
            // obsoleted, AND the app has POSITIVELY established that nothing on any
            // product sharing the patch could be uninstalled and roll back onto it.
            // Everything else fires, including every case the app could not establish.
            //
            // THE UNESTABLISHED CASE FIRES, WHICH IS THE OPPOSITE DIRECTION FROM THE
            // OFFER, and the two are not inconsistent: both refuse to claim something
            // the app has not shown. On the offer, what is unshown is that the file is
            // spare, so it is kept. Here, what is unshown is that its absence is
            // harmless, so it is reported. The costs are not symmetrical either: an
            // alarm nobody needed costs somebody a repair they choose to run, and a
            // silence that should have been an alarm costs them a failure months later
            // with nothing pointing back at this.
            //
            // AND A WITHHELD ROW FIRES TOO, WITH ONE EXCEPTION, which turns on what the
            // flag means. It means the scan could not establish something the offer
            // needs, whether about this patch or about the machine as a whole. Such a row
            // fires: where the app cannot say that nothing could reach for the file, it
            // has not established that the absence is harmless, so the benign side is
            // closed to it.
            //
            // THE EXCEPTION IS A ROW WITHHELD ONLY BECAUSE ITS PATCH FILE COULD NOT BE
            // READ, and for a row that has reached this branch the file is GONE, so that
            // read is a read of the very file whose absence is the subject. It could not
            // have succeeded for anybody, and it fails identically whatever removed the
            // file, so the row is judged on its verdict alone, and a file the same scan
            // positively established nothing could reach for raises no alarm.
            //
            // THAT EXCEPTION HOLDS ON A RUN THAT CAME UP SHORT ELSEWHERE, and the
            // scan-wide withholding leaves the marker alone. Clearing it on a run that
            // lost a claim would put the row back among the warned-about files on the strength of a
            // count whose terms are all about OTHER products. A registration whose
            // recorded path the run could not settle reaches this branch through the row
            // it lands on, and that row is judged here on its own terms. What either
            // condition reaches for is answered where answering still changes an
            // outcome: such a run removes no superseded patch at all.
            //
            // WHAT STILL FIRES FROM THE WITHHELD SIDE. A row whose patch set could not be
            // established carries an Unestablished verdict, so the state-and-verdict test
            // reports it without the flag being consulted. And a row withheld with no
            // unread-file marker set reaches here withheld without it and is reported:
            // every row the scan-wide withholding took is one, and so is every removable
            // path on a run whose machine-wide patch enumeration did not answer. See
            // MissingFilesReport.Affected, which owns the expression; this comment
            // explains the branch and must never grow a second copy of it.
            if (exists)
            {
                stillUsedBytes += size;
            }
            else
            {
                // Through the one named predicate rather than the expression written out
                // again, because the warning's population and the programs it names have
                // to be the same set and two copies of a conjunction drift.
                if (MissingFilesReport.Affected(sized)) missingAffected++;
                else missingUnaffected++;
                if (namesFileInFolder) missingInFolder++;
            }
        }
        }
        finally
        {
            refusalLog.WriteClosingEntry();
        }

        // A scan that could not put one file inside the folder it was scanning,
        // and whose empty list is indistinguishable from a machine with nothing
        // to clean. On a folder grown to tens of gigabytes, "nothing to clean
        // up" is the one answer a user has no way to question.
        //
        // Both halves are needed. An unproven root alone refuses nothing on a
        // machine with no reparse point in the path, the best-effort spelling
        // and the resolved one being the same string; refusals alone are a real
        // answer about real files, one candidate at a time. The pair is the
        // signature of a run whose comparison never worked.
        //
        // Refusing rather than reporting an empty list, because there is nothing
        // to report: no candidate was judged, so there is no shorter answer to
        // give.
        //
        // WHAT THE GATES BELOW ARE MEASURED AGAINST, AND IT IS NOT THE OFFER.
        // Each asks whether the COMPARISON worked and reads an empty result as its
        // evidence that it did not, so what they need is the count of files the
        // walk put in front of the comparison. On most runs that count and the offer
        // are equal, and they are still not the same question: the file-identity
        // match is why. It removes the candidates that turned out to be registered
        // files under another spelling, which are claims the comparison MADE rather
        // than files it failed to judge, so a machine whose every candidate resolved
        // that way has an empty offer and a comparison that worked perfectly.
        // Reading the offer here would refuse that machine.
        //
        // It is the walk's candidates and NOT the offer, and the difference is real
        // again now that a registered row can reach the offer without ever having been
        // a candidate. A machine whose only offered files are superseded patches has an
        // offer and no candidates, and the gates below must read that as a comparison
        // that found nothing rather than as a comparison that worked.
        var candidatesFromComparison = candidatesFromWalk;

        if (!cacheRoot.Proven && refusedCandidates > 0 && candidatesFromComparison == 0)
            throw new LocalisedInvalidOperationException(Strings.Error_ScanCacheRootUnresolved, Strings.Error_NothingRemoved);

        // The registered rows this scan is keeping. A superseded patch that reached
        // the offer is not among them, having been left out at the loop above rather
        // than filtered out here.
        var stillUsed = sizedPackages.AsReadOnly();

        // The populations inside that list, counted off the list itself rather
        // than tallied through the loop above. That is the point rather than a
        // tidiness: what the counts have to partition is exactly the set the
        // window shows, and a counter incremented on a different pass can come
        // apart from it without anything noticing. The unjudged rows are the ones
        // carrying no claim, so a sentence about files being needed is true of the
        // claimed count and of nothing else.
        var registeredClaimed = stillUsed
            .Count(p => !p.RemovableWithheld && !p.VerdictUnreadable);
        var registeredClaimedBytes = stillUsed
            .Where(p => p.FileExists && !p.RemovableWithheld && !p.VerdictUnreadable)
            .Sum(p => p.FileSizeBytes);
        // TWO COUNTS OVER ONE FLAG, AND THEY ANSWER DIFFERENT QUESTIONS. The pair
        // below is not a duplication: one variable serving both gives one answer to
        // two questions.
        //
        // The partition member counts ROWS. It has to, because what the three counts
        // partition is exactly the kept list, a row whose file has already gone
        // included, and a member that left one out would leave a hole in it. The
        // registered-files window is built from that same list and decides its own
        // rows on its own terms, so it is not what settles this.
        //
        // The cost figure counts FILES, and only the ones that are there. It answers
        // what the withholding cost this run, and a row whose file is not on the disk
        // cost nothing: an absent file could never have been offered, the branch that
        // offers a superseded row being gated on its existence. Counting it would
        // overstate what the withholding costs, in the figure the opt-in report
        // carries, the command line's Application log entry carries and the count that
        // keeps the window's all-clear off takes in.
        //
        // The flag itself is right in both cases and is not narrowed here. It records
        // a true fact about the RECORDS, established in the enumeration, and existence
        // is settled here, against the injected filesystem. Clearing it later would move
        // the row into the claimed count, which asserts a live claim the app has not
        // established.
        var registeredWithheld = stillUsed.Count(p => p.RemovableWithheld);
        var withheldCost = stillUsed.Count(p => p.RemovableWithheld && p.FileExists);
        var registeredUnjudged = stillUsed.Count(p => p.VerdictUnreadable);

        // SUPERSEDED AND OBSOLETED ROWS THIS SCAN IS KEEPING. A superseded row the scan
        // offers has left the kept list at the loop above, so what is counted here is
        // every superseded row it did not offer, plus every obsoleted row, which is not
        // offered at all. Files on disk only, a registration whose file has already gone
        // having no space to give back and belonging to the missing counts.
        //
        // Its rows can sit in any of the three counts above: a live claim in the
        // claimed, a verdict taken away in the withheld, and a State that read 2 or 4
        // whose Uninstallable read then failed, or a 2 whose Uninstallable came back
        // empty and whose own record was not read as holding none, in the unjudged. So
        // it is added to none of them.
        var registeredSuperseded = stillUsed
            .Count(p => p.IsSupersededOrObsoleted && p.FileExists);
        var registeredSupersededBytes = stillUsed
            .Where(p => p.IsSupersededOrObsoleted && p.FileExists)
            .Sum(p => p.FileSizeBytes);

        // The first correlation question, and it is asked before the numeric one
        // because it is the one that can be answered outright. Of the rows
        // Windows holds, do ANY of them name a file sitting directly in the
        // folder this run walked? Existence is not part of it, and that is what
        // makes it work where a survivor count cannot: a machine whose cache
        // another tool emptied still has registrations naming in-folder files,
        // they are simply gone, where a machine whose two sides describe
        // different places has none and can have none. Counting how many exist
        // cannot separate those two; asking whether any point here does.
        //
        // A registered set that is empty is not an answer to it, so it is not
        // treated as one. Nothing can be asked of no rows, and the empty case has
        // its own gate upstream (InstallerQueryService's NoRecordsAnywhere, which
        // stops the scan with Error.InstallerDbEmpty unless Windows Installer
        // holds no record at all), which is where it belongs: this one would be
        // reporting a mismatch it never measured.
        //
        // Ordered before the numeric gate deliberately, and it is not a
        // precedence chain covering a false sentence: where both conditions hold,
        // both messages are true of the machine, and this one names what was
        // actually established rather than a proportion.
        if (registered.Count > 0
            && registeredNamingFolder == 0
            && candidatesFromComparison > 0)
            throw new LocalisedInvalidOperationException(Strings.Error_ScanNoRegisteredFileInFolder, Strings.Error_NothingOfferedNothingRemoved);

        // Correlation sanity gate. On any real machine some registered path
        // resolves to a file that is actually there. If next to none do, yet the
        // walk still yielded files to offer for removal, then what Windows says
        // it has and what the folder holds have not correlated, and no healthy
        // machine looks like that.
        //
        // ONE RULE FOR EVERY ROW: a survivor is a registered path that lexically
        // names a file directly in the walked folder AND is on disk. DO NOT COUNT
        // ANY ROW ON File.Exists ALONE. A handful of packages cached under a user
        // profile exist and are nowhere near the folder, and counting them holds the
        // count above the absolute bound, which disarms this gate on exactly the
        // machine whose correlation is broken.
        // Paths are normalised before they are claimed, in InstallerQueryService's
        // NormaliseLocalPackagePath, and the scan has already stopped wherever the
        // kernel spells the walked folder another way, so a lexical test sees every
        // resolved record naming a file in it. A record the resolver refused keeps
        // a spelling nothing settled and is counted, and that count withholds the
        // walk-derived offer and every superseded patch still carrying its removable
        // verdict.
        //
        // A tool that genuinely wiped the cache would leave no files to be
        // orphans, so the candidate clause rules that benign case out. Refuse the
        // scan rather than offer the whole cache for deletion on a broken
        // correlation.
        //
        // A survivor or two must not disarm it, which testing for a total
        // collapse did: a mismatch that spares one path in two hundred is the
        // same fault as one that spares none.
        //
        // Every registered file found on disk counts as one, superseded ones
        // included. What the gate is asking is whether any registered path named
        // a real file in the folder, and a superseded patch's does exactly as
        // much as an applied one's. One that exists in the folder and then fails
        // the containment guard counts too, and that is not an oversight: the
        // guard answers whether a file may be removed, which is a different
        // question from whether the records and the folder line up, and a row that
        // answered neither counter would fall out of this arithmetic entirely.
        //
        // BOTH SIDES OF THE PROPORTION ASK ABOUT THE SAME POPULATION, the
        // registrations naming a file directly in this folder, and the gate reads
        // them on that one rule. A missing side taken as the whole needed set
        // wherever its paths pointed would count a registration naming a file
        // somewhere else that has gone against a folder it says nothing about, with
        // that registration unable to answer back on the survivor side, and would
        // refuse a machine whose folder correlation is perfect on forty absent
        // registrations that were never in the folder to begin with.
        //
        // THE NARROWER READING IS THIS GATE'S ALONE and is not shared with the
        // missing-from-disk report, which still counts every registration whose file
        // has gone wherever it pointed: see the counters' own notes above for why the
        // two must not be the same number.
        //
        // SUPERSEDED ROWS ARE ON BOTH SIDES. The survivor side counts every
        // in-folder registration whose file is there, superseded ones included, and
        // the missing side counts the same rows: a superseded file having gone is
        // not read as its expected end state. So a machine whose absent in-folder
        // registrations are mostly superseded patches can reach the bound. That
        // needs at most two registered files present in the folder, more than
        // nineteen times as many absent, and an offer with something in it, which
        // is not a shape a healthy machine takes.
        //
        // Two rather than a round number, because the absolute bound answers the
        // finding and no more; machines with most of their cache missing are
        // real, another tool having emptied the folder being exactly what the
        // missing-file warning is for.
        //
        // The proportional clause is 19P < M, with P floored at one before it is
        // applied. Unfloored it is 0 < M at P = 0, so one missing row refused the
        // whole scan there: a machine with a single registered package whose file
        // has gone, which is what the missing-file warning exists to report
        // and not the fault this gate was written for. Floored, a machine with no
        // survivor has to show the same twenty missing rows a machine with one
        // survivor already had to, and P = 1 and P = 2 are arithmetically
        // untouched. So the gate fires when the survivors, floored at one, are
        // fewer than a twentieth of that floored count and the missing in-folder
        // registrations together. The proportion is of the in-folder
        // registrations rather than of all of them, and the tests pin both sides
        // at each P the absolute bound admits.
        var presentRegistered = registeredInFolderPresent;
        var survivorsForBound = Math.Max(presentRegistered, 1);
        if (presentRegistered <= 2
            && survivorsForBound * 20 < survivorsForBound + missingInFolder
            && candidatesFromComparison > 0)
            throw new LocalisedInvalidOperationException(Strings.Error_ScanCorrelationFailed, Strings.Error_NothingOfferedNothingRemoved);

        progress?.Report(new ScanProgressUpdate(string.Format(Strings.Status_FoundUnused,
            DisplayHelpers.FormatCount(removable.Count),
            DisplayHelpers.PluraliseFile(removable.Count))));
        // THE PROGRESS LINE COUNTS WHAT IS OFFERED AND NAMES NOTHING KEPT BACK.
        // Files ARE kept back per file, by the declared-product screen, the age check
        // and the identity comparison, and they go on the withheld list rather
        // than into this sentence: what put them there differs between them, and one
        // running count over the lot could only be described by a cause false of some
        // of its members.
        //
        // The enumeration's own failures are counted in query.Census, and the withheld
        // list's causes in the split tally, one count per arm. The result carries both,
        // and the command line and the opt-in report read them apart.
        return new ScanResult(removable.AsReadOnly(), stillUsed, stillUsedBytes,
            missingAffected, missingUnaffected,
            // WITHHELD COUNTS WHAT THE WITHHOLDING COST THIS RUN: superseded rows on
            // disk whose removable verdict the scan took away because it could not
            // establish something the offer needs. Counted off the kept rows rather than
            // tallied, on the same reasoning as the three counts above it, and over the
            // rows whose file is still there, which is the half the partition member
            // below deliberately does not share.
            query.UnaccountedProductCount, withheldCost,
            query.Census,
            // Read after the classification is settled, so a probe that threw
            // could not cost anybody a scan; it does not throw, and the ordering
            // is the guarantee rather than the interface's promise.
            _shortNames?.Read() ?? ShortNameCreationLabels.Unreadable,
            registeredClaimed,
            registeredClaimedBytes,
            registeredWithheld,
            registeredUnjudged,
            registeredSuperseded,
            registeredSupersededBytes,
            supersededRegistrations,
            obsoletedRegistrations,
            withheld.AsReadOnly(),
            // What the identity comparison was told, per side. The registration
            // side's refusals are one of the conditions that withhold the walk-derived
            // offer wholesale; the candidate side's are the files it kept back one at
            // a time.
            registrationIdentityReads,
            candidateIdentityReads,
            // Which decision took each file on the withheld list. Read here rather
            // than derived, and held to that list's own length by a test: twelve
            // counts that no longer sum to it mean a thirteenth arm has been added and
            // is reported by none of them.
            withheldBy.Taken(),
            withheldBy.NotBeforeTheClockBytes,
            supersededContained.RefusedCount,
            supersededContained.UnestablishedCount,
            sourceRootsGivenUp,
            sourceWaitCount,
            cachedPackageCensus,
            withheldBy.DeclaredProductInstalledCauses,
            installerActivity,
            ownPerUserSourceLists,
            query.UnlistedProductKeys.Count(key => key.HasInstallProperties),
            query.UnlistedProductKeys.Count(key => !key.HasInstallProperties),
            unlistedKeyHolds,
            keysWithAListUnread,
            putBack,
            withheldBy.Journal,
            withheldBy.ByTheJournalCount,
            withheldBy.ByTheJournalWithNoEarlierRecordCount,
            withheldBy.ReleasedAfterClockStepCount,
            sourcesHolds);
    }

    /// <summary>
    /// One file the walk found, carrying the size and the reparse-point attribute its
    /// directory entry already held. Windows fills both in as part of enumerating the
    /// folder, so the walk carries them rather than asking for them again per file.
    ///
    /// A directory entry's size can in principle lag a fresh read, for a file
    /// with a writer still holding it open. Nothing decides anything on this
    /// figure: it is the size column, the totals on the main screen and in the
    /// confirmation dialog, and the freed-bytes figure the completion screen and
    /// the opt-in result log carry. Which files are offered does not depend on
    /// it, and a file being written is one the walk-before-query ordering, the
    /// removable re-verify and the action-time gates already govern.
    ///
    /// <see cref="IsReparsePoint"/> DOES DECIDE SOMETHING: the classification loop keeps
    /// a file carrying it back without opening it or putting it to the containment
    /// check. A list injected by a test carries it false, and the check then reads the
    /// attribute for itself.
    /// </summary>
    private readonly record struct WalkedFile(string FullPath, long SizeBytes, bool IsReparsePoint = false);

    /// <summary>
    /// Moves out of <paramref name="candidates"/> every file some registration's
    /// recorded path names, whatever either was spelled as, and moves into
    /// <paramref name="withheld"/> every candidate whose own identity would not read.
    /// Both lists keep walk order. The rule is <see cref="RegistrationIdentityMatch"/>,
    /// which the check made just before a Move or Delete runs again on the same half.
    ///
    /// A CLAIMED CANDIDATE IS NOT COUNTED ANYWHERE: a registration names it, which is
    /// the ordinary answer, and it simply leaves the list as a file the string
    /// comparison matched does.
    /// </summary>
    private (FileIdentityReadTally Registrations, FileIdentityReadTally Candidates)
        DropCandidatesRegisteredUnderAnotherSpelling(
            List<OrphanedFile> candidates,
            List<OrphanedFile> withheld,
            WithholdingSplitTally withheldBy,
            IReadOnlyList<RegisteredPackage> registered,
            CancellationToken cancellationToken)
    {
        // No reader, no comparison: the tallies leave at zero attempts.
        if (_fileIds is null) return (default, default);

        var comparison = RegistrationIdentityMatch.Compare(
            _fileIds, registered, candidates.Select(c => c.FullPath).ToList(), cancellationToken);

        var survivors = new List<OrphanedFile>(candidates.Count);
        for (var i = 0; i < candidates.Count; i++)
        {
            switch (comparison.Answers[i].Verdict)
            {
                case CandidateIdentityVerdict.Unclaimed:
                    survivors.Add(candidates[i]);
                    break;
                case CandidateIdentityVerdict.Claimed:
                    break;
                case CandidateIdentityVerdict.Unestablished:
                    withheld.Add(candidates[i]);
                    withheldBy.IdentityUnestablished();
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(candidates), comparison.Answers[i].Verdict,
                        "An identity verdict with no arm here. Name it in the same edit as the enum member.");
            }
        }

        candidates.Clear();
        candidates.AddRange(survivors);
        return (comparison.Registrations, comparison.Candidates);
    }

    /// <summary>
    /// The running split of why each candidate was kept back, folded into the
    /// immutable <see cref="WithholdingSplit"/> the result carries.
    ///
    /// EVERY METHOD SITS BESIDE THE ADD IT COUNTS, one statement after it, so that a
    /// file reaching the withheld list without being accounted for takes a deliberate
    /// edit rather than an oversight. WithholdingSplitTallyTests is what notices if one
    /// ever does: it walks the withholding verdicts the enum declares and holds each one
    /// to an arm of its own, so a verdict arriving without an arm is red by construction.
    /// </summary>
    internal sealed class WithholdingSplitTally
    {
        private int _identityUnestablished;
        private int _wholesale;
        private int _declaredProductInstalled;
        private int _declaredProductUnestablished;
        private int _screenUnanswered;
        private int _notBeforeTheClock;
        private long _notBeforeTheClockBytes;
        private int _byTheJournal;
        private int _byTheJournalWithNoEarlierRecord;
        private int _scanSignal;
        private int _clockSetBack;
        private int _ageUnestablished;
        private int _declaredPatchRegistered;
        private int _declaredPatchUnestablished;
        private int _secondCopyUnestablished;
        private readonly int[] _declaredProductInstalledBy =
            new int[Enum.GetValues<DeclaredProductInstalledCause>().Max(cause => (int)cause) + 1];
        private readonly ContainmentTally _containment = new();

        internal void IdentityUnestablished() => _identityUnestablished++;

        internal void NotBeforeTheClock(long sizeBytes, bool byTheJournal = false, bool withNoEarlierRecord = false)
        {
            _notBeforeTheClock++;
            _notBeforeTheClockBytes += sizeBytes;
            if (byTheJournal) _byTheJournal++;
            if (byTheJournal && withNoEarlierRecord) _byTheJournalWithNoEarlierRecord++;
        }

        /// <summary>
        /// The files counted under the not-before-the-clock arm whose times are before the
        /// clock and which the change journal kept (<see cref="AgeCheckJudgements.ByTheJournal"/>),
        /// carried beside the split as <see cref="NotBeforeTheClockBytes"/> is: they are a part
        /// of that arm and not an arm of their own.
        /// </summary>
        internal int ByTheJournalCount => _byTheJournal;

        /// <summary>
        /// Of <see cref="ByTheJournalCount"/>, the files kept on their first record in the journal
        /// alone, no earlier record of them being left there
        /// (<see cref="AgeCheckJudgements.WithNoEarlierRecord"/>).
        /// </summary>
        internal int ByTheJournalWithNoEarlierRecordCount => _byTheJournalWithNoEarlierRecord;

        /// <summary>
        /// What the age check had of the change journal, set where the age check read any
        /// file's times (<see cref="AgeCheckJudgements.Journal"/>), and otherwise what the
        /// reading before the clock found.
        /// </summary>
        internal AgeCheckJournal Journal { get; set; }

        internal void ScanSignal(int count) => _scanSignal += count;

        internal void ClockSetBack(int count) => _clockSetBack += count;

        /// <summary>
        /// The files the age check let through after the clock went back, on the change journal
        /// alone (<see cref="CachedFileAge.ReleaseAfterClockStep"/>). Not an arm of the split: these
        /// files are listed, not held.
        /// </summary>
        internal int ReleasedAfterClockStepCount { get; private set; }

        internal void ReleasedAfterClockStep(int count) => ReleasedAfterClockStepCount += count;

        internal void AgeUnestablished() => _ageUnestablished++;

        /// <summary>
        /// The size of the files counted under the not-before-the-clock arm, carried
        /// beside the split, which holds counts and nothing else, so the line about
        /// recently changed files can give their size.
        /// </summary>
        internal long NotBeforeTheClockBytes => _notBeforeTheClockBytes;

        internal void Wholesale(int count) => _wholesale += count;

        internal void ScreenUnanswered(int count) => _screenUnanswered += count;

        /// <summary>
        /// The screen's own withholding verdicts, named one by one.
        ///
        /// NONE IS A CATCH-ALL, AND THAT IS THE POINT. <c>Withholds</c> is written
        /// as the complement of the verdicts that let a file through, so a member added
        /// to the enum withholds by default and would arrive here unnamed. Counting it
        /// under any of these would put a cause on it that nobody established, so an
        /// unnamed verdict counts nowhere and the split falls short of the list it
        /// splits. Such a member wants an arm of its own, and
        /// WithholdingSplitTallyTests walks the enum's withholding members against this
        /// switch, so adding one has to be a deliberate edit here as well as there.
        ///
        /// A CANDIDATE WHOSE OWN IDENTITY THE SCREEN COULD NOT READ, including one gone
        /// by the time the screen read it, is counted with the candidates the identity
        /// comparison could not identify. The comparison hands a gone candidate on
        /// uncounted, so only the screen's share of this arm holds one.
        ///
        /// A FILE KEPT AS <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> IS
        /// COUNTED BY ITS CAUSE AS WELL, <paramref name="cause"/>, in the same arm, so the
        /// counts by cause add up to the arm's count wherever every such file has a cause
        /// (<see cref="Models.DeclaredProductInstalledCauses"/>). A file with
        /// <see cref="DeclaredProductInstalledCause.None"/>, or with a value the enum does not
        /// declare, is counted in the arm and under no cause. Every other verdict takes no cause.
        /// </summary>
        internal void Screened(DeclaredProductOutcome outcome, DeclaredProductInstalledCause cause)
        {
            switch (outcome)
            {
                case DeclaredProductOutcome.DeclaredProductInstalled:
                    _declaredProductInstalled++;
                    if (cause != DeclaredProductInstalledCause.None && Enum.IsDefined(cause))
                        _declaredProductInstalledBy[(int)cause]++;
                    break;
                case DeclaredProductOutcome.Unestablished:
                    _declaredProductUnestablished++;
                    break;
                case DeclaredProductOutcome.DeclaredPatchRegistered:
                    _declaredPatchRegistered++;
                    break;
                case DeclaredProductOutcome.DeclaredPatchUnestablished:
                    _declaredPatchUnestablished++;
                    break;
                case DeclaredProductOutcome.CandidateIdentityUnestablished:
                    _identityUnestablished++;
                    break;
                case DeclaredProductOutcome.SecondCopyUnestablished:
                    _secondCopyUnestablished++;
                    break;
            }
        }

        /// <summary>
        /// The files counted under the declared-product-installed arm, by the cause each was
        /// screened with (<see cref="Screened"/>).
        /// </summary>
        internal DeclaredProductInstalledCauses DeclaredProductInstalledCauses => new(
            IsItsCachedPackage: By(DeclaredProductInstalledCause.IsItsCachedPackage),
            IsAtItsSources: By(DeclaredProductInstalledCause.IsAtItsSources),
            IsAnotherCachedPackage: By(DeclaredProductInstalledCause.IsAnotherCachedPackage),
            IsAtAnotherInstallationsSources: By(DeclaredProductInstalledCause.IsAtAnotherInstallationsSources),
            PathUnreadable: By(DeclaredProductInstalledCause.PathUnreadable),
            NoneRecordedRegistryDisagrees: By(DeclaredProductInstalledCause.NoneRecordedRegistryDisagrees),
            NotThereUnestablished: By(DeclaredProductInstalledCause.NotThereUnestablished),
            MissingPackageCodeUnread: By(DeclaredProductInstalledCause.MissingPackageCodeUnread),
            WouldNotIdentify: By(DeclaredProductInstalledCause.WouldNotIdentify),
            WouldNotRead: By(DeclaredProductInstalledCause.WouldNotRead),
            NotThisProduct: By(DeclaredProductInstalledCause.NotThisProduct),
            SourcesPerUserUnmanaged: By(DeclaredProductInstalledCause.SourcesPerUserUnmanaged),
            SourcesGivenUp: By(DeclaredProductInstalledCause.SourcesGivenUp),
            SourcesWouldNotRead: By(DeclaredProductInstalledCause.SourcesWouldNotRead),
            SourcesRegistryDiffers: By(DeclaredProductInstalledCause.SourcesRegistryDiffers),
            SourcesFormUrl: By(DeclaredProductInstalledCause.SourcesFormUrl),
            SourcesFormMedia: By(DeclaredProductInstalledCause.SourcesFormMedia),
            SourcesFormVariable: By(DeclaredProductInstalledCause.SourcesFormVariable),
            SourcesFormPackageName: By(DeclaredProductInstalledCause.SourcesFormPackageName),
            SourcesFormOther: By(DeclaredProductInstalledCause.SourcesFormOther),
            SourcePackageNotRuledOut: By(DeclaredProductInstalledCause.SourcePackageNotRuledOut),
            MissingSparePackageCodeUnread: By(DeclaredProductInstalledCause.MissingSparePackageCodeUnread),
            MissingSpareIsIt: By(DeclaredProductInstalledCause.MissingSpareIsIt),
            ByName: By(DeclaredProductInstalledCause.ByName),
            UndeclaredPackageCodeIsIt: By(DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt),
            UndeclaredPackageCodeUnread: By(DeclaredProductInstalledCause.UndeclaredPackageCodeUnread),
            LostCopyByProductCode: By(DeclaredProductInstalledCause.LostCopyByProductCode));

        private int By(DeclaredProductInstalledCause cause) => _declaredProductInstalledBy[(int)cause];

        /// <summary>
        /// The containment check's verdict on a file from the walk, counted through
        /// <see cref="ContainmentTally"/>, which the superseded half of the scan counts
        /// through too, so both halves read one verdict the same way.
        /// </summary>
        internal void Contained(CandidateGuard.RemovalSafety verdict) => _containment.Record(verdict);

        internal WithholdingSplit Taken() => new(
            _identityUnestablished,
            _wholesale,
            _declaredProductInstalled,
            _declaredProductUnestablished,
            _screenUnanswered,
            _notBeforeTheClock,
            _ageUnestablished,
            _declaredPatchRegistered,
            _declaredPatchUnestablished,
            _containment.RefusedCount,
            _containment.UnestablishedCount,
            _secondCopyUnestablished,
            _scanSignal,
            _clockSetBack);
    }

    /// <summary>
    /// Files the containment check kept back, counted by its verdict. The walk's files
    /// are counted into <see cref="WithholdingSplit"/> through
    /// <see cref="WithholdingSplitTally.Contained"/>, and the superseded rows travel on
    /// the result as counts of their own.
    ///
    /// <see cref="CandidateGuard.RemovalSafety.Safe"/> COUNTS NOWHERE, AND NEITHER DOES A
    /// VERDICT THE SWITCH DOES NOT NAME. Counting an unnamed verdict under Refused or
    /// Unproven would put a finding on the file that nobody established.
    /// ContainmentTallyTests walks the enum and holds every verdict but Safe to a count of
    /// its own, so a verdict added to it has to be named here in the same edit.
    /// </summary>
    internal sealed class ContainmentTally
    {
        private int _refused;
        private int _unestablished;

        /// <summary>
        /// Counts <paramref name="verdict"/> and says whether it did.
        /// </summary>
        internal bool Record(CandidateGuard.RemovalSafety verdict)
        {
            switch (verdict)
            {
                case CandidateGuard.RemovalSafety.Refused:
                    _refused++;
                    return true;
                case CandidateGuard.RemovalSafety.Unproven:
                    _unestablished++;
                    return true;
                default:
                    return false;
            }
        }

        internal int RefusedCount => _refused;

        internal int UnestablishedCount => _unestablished;
    }

    /// <summary>
    /// Moves out of <paramref name="candidates"/> and into
    /// <paramref name="withheld"/> every installation package whose own declared
    /// product Windows still holds a record of, unless every package each
    /// installation of that product opens, cached or original, is shown to be a
    /// different file; every installation package that an installation not ruled out as a
    /// second copy of a program opens, and every one while the packages such an
    /// installation opens cannot all be seen; every installation package this pass could
    /// not settle; every patch whose own declared patch Windows holds a registration of,
    /// unless the cached copy every registration records is shown to be a different file;
    /// and every patch this pass could not settle. Both lists keep walk order.
    ///
    /// THE THIRD SOURCE, AND IT IS THE ONLY ONE THAT STARTS AT THE FILE. The two
    /// comparisons above it start at a registration and work towards a file, and
    /// both of them read the same recorded LocalPackage value, so a product or a
    /// patch whose records hold no value to read has nothing for either to find and
    /// nothing records the gap. See <see cref="IDeclaredProductCheck"/> for the
    /// mechanism in full; what it means here is that a cached file can be walked and
    /// matched against nothing while its product is installed or its patch
    /// registered, and this is where such a file is kept.
    ///
    /// IT CAN ONLY EVER SUBTRACT FROM THE OFFER. Nothing it returns adds a file or
    /// clears a withholding made anywhere else, so a scan with no screen injected
    /// offers what the rest of the scan decides.
    ///
    /// A WITHHELD CANDIDATE CARRIES NO CAUSE AND MUST NOT ACQUIRE ONE. It joins a
    /// list that already holds files kept back for a different reason entirely,
    /// and the surfaces that read that list say only that the app left these
    /// alone, which is true of both. Any sentence naming a cause over the whole
    /// list would be false of one half or the other. A cause is carried per arm of
    /// the split instead, as the opt-in report carries it.
    ///
    /// It returns every drive or share the screen gave up
    /// (<see cref="DeclaredProductScreening.RootsGivenUp"/>), and none where it handed the
    /// screen nothing or did not use its answer, and how many waits the screen made
    /// (<see cref="DeclaredProductScreening.WaitCount"/>), whether or not its answer was used,
    /// a host showing the waits having shown each of them, and what the screen found of the
    /// conditions that hold back every file it would otherwise let through
    /// (<see cref="DeclaredProductScreening.CachedPackages"/>), a pass that looked at no
    /// installation where it handed the screen nothing or did not use its answer, and the
    /// running account's own per-user source lists the screen read
    /// (<see cref="DeclaredProductScreening.OwnPerUserLists"/>), none on the same terms, and the
    /// files it kept for product keys no installation accounts for
    /// (<see cref="DeclaredProductScreening.UnlistedHolds"/>), none on the same terms, and the files it
    /// kept for sources that did not settle, a missing cached package and a package code no
    /// installation shows (<see cref="DeclaredProductScreening.SourcesHolds"/>), none on the same terms.
    /// </summary>
    private (IReadOnlyList<SourceRootGivenUp> RootsGivenUp, int WaitCount, CachedPackageCensus CachedPackages,
        OwnPerUserSourceLists OwnPerUserLists, UnlistedKeyHolds UnlistedHolds, SourcesHolds SourcesHolds)
        WithholdCandidatesByWhatTheyDeclare(
        List<OrphanedFile> candidates,
        List<OrphanedFile> withheld,
        WithholdingSplitTally withheldBy,
        InstallerCacheRoot cacheRoot,
        IReadOnlyList<ListedInstallation> installations,
        IReadOnlyList<UnlistedProductKey> unlisted,
        CancellationToken cancellationToken,
        Action<Exception, string>? recordRefusal = null,
        IProgress<ScanProgressUpdate>? progress = null,
        IReadOnlyDictionary<string, int>? patchListsReadByInstallation = null)
    {
        if (_declaredProducts is null || candidates.Count == 0)
            return ([], 0, CachedPackageCensus.None, OwnPerUserSourceLists.None, UnlistedKeyHolds.None, SourcesHolds.None);

        // Reported on the same stride rule as the matching count, and the last candidate
        // whatever the stride, so the position ends on the total.
        var total = candidates.Count;
        var stride = Math.Max(1, total / ClassifyReportCount);
        void Reached(int reached)
        {
            if (reached % stride == 0 || reached == total)
                progress?.Report(new ScanProgressUpdate(
                    string.Format(Strings.Status_MatchingCount,
                        DisplayHelpers.FormatCount(reached), DisplayHelpers.FormatCount(total)),
                    IsMilestone: false, Position: reached, Total: total));
        }

        // The Installer folder the screen compares a source's package against is the
        // root this run resolved, the one every candidate was judged against, and the
        // installations every answer about a product is held against are the ones this
        // run's enumeration listed. A wait on a source folder is reported as it starts
        // and as it ends, so the host can say what the scan is waiting for and offer to
        // stop waiting for it.
        var screening = _declaredProducts.Screen(
            candidates, installations, unlisted, cancellationToken, recordRefusal,
            path => InstallerCacheHelpers.NamesAFileDirectlyInInstallerFolder(path, cacheRoot),
            Reached,
            wait => progress?.Report(ScanProgressUpdate.Waiting(wait)),
            cacheRoot.Proven ? cacheRoot.Resolved : null,
            folder => InstallerCacheHelpers.IsTheInstallerFolder(folder, cacheRoot),
            patchListsReadByInstallation);
        var outcomes = screening.Outcomes;

        // Read beside the verdicts only where there is one cause for each, so no cause is read
        // against another file's verdict. A screening giving no causes, or a list of another
        // length, gives none for any candidate.
        var causes = screening.InstalledCauses.Count == outcomes.Count ? screening.InstalledCauses : [];

        // A screen that answered a different number of candidates than it was
        // given has not answered about these files, and reading it positionally
        // would attach one file's verdict to another. Every candidate is kept
        // rather than none, which is the direction this whole pass fails in. The drives
        // and shares it says it gave up are not carried either, its answer not being used,
        // nor what it found of the installations. Its waits are, each having been reported
        // whatever it answered.
        if (outcomes.Count != candidates.Count)
        {
            withheld.AddRange(candidates);
            withheldBy.ScreenUnanswered(candidates.Count);
            candidates.Clear();
            return ([], screening.WaitCount, CachedPackageCensus.None, OwnPerUserSourceLists.None, UnlistedKeyHolds.None,
                SourcesHolds.None);
        }

        // Partitioned forward into a second list rather than removed in place from
        // the back, so that BOTH sides come out in walk order without either of
        // them being reversed afterwards. Reversing would have been right only
        // while the withheld list was known to be empty on arrival, and it is
        // filled from another decision entirely a few lines up: a later edit that
        // let both fill would have quietly reordered the first one's files.
        var survivors = new List<OrphanedFile>(candidates.Count);
        for (var i = 0; i < candidates.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (outcomes[i].Withholds())
            {
                withheld.Add(candidates[i]);
                withheldBy.Screened(outcomes[i],
                    causes.Count == 0 ? DeclaredProductInstalledCause.None : causes[i]);
            }
            else survivors.Add(candidates[i]);
        }

        candidates.Clear();
        candidates.AddRange(survivors);
        return (screening.RootsGivenUp, screening.WaitCount, screening.CachedPackages, screening.OwnPerUserLists,
            screening.UnlistedHolds, screening.SourcesHolds);
    }

    /// <summary>
    /// The folder whose volume's change journal the age check reads: the one the walk lists.
    /// </summary>
    private string InstallerFolderForTheJournal => _installerFolderOverride ?? InstallerCacheHelpers.InstallerFolder;

    /// <summary>
    /// Moves out of <paramref name="candidates"/> and into
    /// <paramref name="withheld"/> every file not shown to have been last created,
    /// written and changed before a moment at which Windows Installer had nothing in
    /// progress, and, where the system clock went back while the scan read their times,
    /// every file the change journal alone does not show unchanged since the scan began.
    /// Both lists keep walk order.
    ///
    /// WHAT IT IS FOR. Windows Installer writes a package's new copy into this folder
    /// before any record names it and, until a record does, no comparison with the
    /// records can tell that copy from a spare: it declares its product like any other
    /// copy, and where the product is already installed its records name a different
    /// file that is present. So a file here is offered only where the in-progress
    /// signals read just after <paramref name="scanClock"/> were clear
    /// (<paramref name="installerActivity"/>) and the file's times, read on a local NTFS
    /// volume, are before that clock. See <see cref="CachedFileAge"/> for how the times
    /// are read and why that pair of facts is enough.
    ///
    /// WHERE A SIGNAL WAS SET, EVERY CANDIDATE IS KEPT AND NO FILE'S TIMES ARE READ. Each is
    /// kept on a fact about the machine, counted in an arm of its own
    /// (<see cref="WithholdingSplit.ScanSignalCount"/>), and the hosts give the signal's
    /// own reason for them. A signal read that did not answer is a signal set: Check
    /// returns a block for it.
    ///
    /// A FILE THE CHANGE JOURNAL SHOWS CHANGED IN ITS CONTENTS OR NAME AFTER IT WAS READ IS KEPT,
    /// whatever its times say, <paramref name="journalAtClock"/> being the journal read before
    /// the clock, and so is a file whose records after the reading did not read
    /// (<see cref="CachedFileAge.JudgeEach"/>). Each is counted with the files whose times are
    /// not before the clock, both having been changed after the scan began, and counted again
    /// apart (<see cref="WithholdingSplitTally.ByTheJournalCount"/>). A file whose only record
    /// after the reading is the close of a handle opened before it, a file this scan put back
    /// among them, keeps its times' verdict.
    ///
    /// WHERE THE CLOCK WENT BACK, EVERY CANDIDATE IS KEPT TOO
    /// (<see cref="CachedFileAge.ClockWentBack(TimeProvider, WallClockReading)"/>,
    /// <paramref name="wallAtStart"/> being the wall-clock reading taken just before
    /// <paramref name="scanClock"/>), but for the ones its times passed that the change journal
    /// alone shows unchanged in their contents and name since it was read
    /// (<see cref="CachedFileAge.ReleaseAfterClockStep"/>). The ones its times passed and the
    /// journal did not are counted in an arm of their own
    /// (<see cref="WithholdingSplit.ClockSetBackCount"/>).
    ///
    /// EVERY CANDIDATE, INSTALLATION PACKAGE AND PATCH ALIKE. A patch's cached copy
    /// arrives the same way, before any registration names it, and no comparison with
    /// the records can tell it from a spare either.
    ///
    /// ONLY THE WALK'S CANDIDATES. A superseded patch reaches the offer from its own
    /// registration, which names the file, so it is never on this list.
    ///
    /// IT CAN ONLY EVER SUBTRACT FROM THE OFFER. A scan built with no reader runs no
    /// age check, and nothing it returns adds a file or clears a withholding made
    /// anywhere else.
    /// </summary>
    private void WithholdCandidatesNotShownSettled(
        List<OrphanedFile> candidates,
        List<OrphanedFile> withheld,
        WithholdingSplitTally withheldBy,
        DateTimeOffset scanClock,
        WallClockReading wallAtStart,
        ChangeJournalReading? journalAtClock,
        PendingRebootResult? installerActivity,
        CancellationToken cancellationToken)
    {
        if (_fileTimes is null || candidates.Count == 0) return;

        if (installerActivity?.IsBlocked == true)
        {
            withheld.AddRange(candidates);
            withheldBy.ScanSignal(candidates.Count);
            candidates.Clear();
            return;
        }

        // Partitioned forward into a second list for the reason the screen's pass
        // gives: both sides keep walk order without either being reversed.
        var survivors = new List<OrphanedFile>(candidates.Count);
        var firstHeldHere = withheld.Count;
        var paths = candidates.Select(candidate => candidate.FullPath).ToList();
        var judged = CachedFileAge.JudgeEach(
            _fileTimes, InstallerFolderForTheJournal, paths, scanClock, journalAtClock, cancellationToken);
        withheldBy.Journal = judged.Journal;
        for (var i = 0; i < candidates.Count; i++)
        {
            var candidate = candidates[i];
            var verdict = judged.Verdicts[i];
            if (verdict == CachedFileAgeVerdict.BeforeTheClock)
            {
                survivors.Add(candidate);
                continue;
            }

            // Counted by which of the two keeping verdicts it was. The opt-in report
            // carries the two counts apart. The command line's held-back Application log
            // entry counts a file whose times were not established and leaves out a file
            // not before the clock, whose size is summed here for the line about recently
            // changed files. The count that keeps the window's all-clear off
            // (ScanResult.UnsettledHeldBackCount) takes in both.
            withheld.Add(candidate);
            if (verdict == CachedFileAgeVerdict.NotBeforeTheClock)
                withheldBy.NotBeforeTheClock(candidate.SizeBytes, judged.ByTheJournal[i], judged.WithNoEarlierRecord[i]);
            else
                withheldBy.AgeUnestablished();
        }

        // THE CLOCK, ASKED ONCE THE LAST FILE'S TIMES ARE READ. Where it went back after it
        // was read, a time before it no longer shows a file was written before it, so a file
        // that passed on its times is let through only where the change journal alone shows its
        // contents and name unchanged since the journal was read
        // (CachedFileAge.ReleaseAfterClockStep), and every other is kept, counted in an arm of
        // its own (WithholdingSplit.ClockSetBackCount). The step writes a close record into the
        // volume's change journal for each file its times passed, and changes no file's contents,
        // times or attributes. Records
        // that did not read keep every one of them, and the report says so
        // (AgeCheckJournal.RecordsNotRead). The files already
        // kept for their times keep their own arms, and the list is rebuilt from the candidates
        // so it keeps walk order.
        if (survivors.Count > 0 && CachedFileAge.ClockWentBack(_clock, wallAtStart))
        {
            var step = CachedFileAge.ReleaseAfterClockStep(
                _fileTimes, InstallerFolderForTheJournal, paths, judged, journalAtClock, cancellationToken);
            if (!step.RecordsRead) withheldBy.Journal = AgeCheckJournal.RecordsNotRead;

            withheld.RemoveRange(firstHeldHere, withheld.Count - firstHeldHere);
            survivors.Clear();
            var heldForTheClock = 0;
            for (var i = 0; i < candidates.Count; i++)
            {
                if (step.Released[i])
                {
                    survivors.Add(candidates[i]);
                    continue;
                }

                withheld.Add(candidates[i]);
                if (judged.Verdicts[i] == CachedFileAgeVerdict.BeforeTheClock) heldForTheClock++;
            }

            withheldBy.ClockSetBack(heldForTheClock);
            withheldBy.ReleasedAfterClockStep(survivors.Count);
        }

        candidates.Clear();
        candidates.AddRange(survivors);
    }

    /// <summary>
    /// Whether a registered path names a file sitting DIRECTLY in the folder the
    /// walk enumerated, judged on the string alone.
    ///
    /// IT FEEDS THREE COUNTS, AND THROUGH ONE OF THEM IT CAN REFUSE THE WHOLE SCAN.
    /// <c>registeredNamingFolder</c> and <c>registeredInFolderPresent</c> are the two
    /// correlation counts. <c>missingInFolder</c> is the third: it is the other term
    /// in the proportional clause that throws <c>Error_ScanCorrelationFailed</c>, so
    /// an audit of what that gate rests on has to be able to reach it from the
    /// predicate the gate is built on. NO INDIVIDUAL FILE'S FATE TURNS ON ANY OF THE
    /// THREE.
    ///
    /// NOT A GATE, and the distance from <see cref="CandidateGuard.CheckSafeToRemove"/>
    /// is why it exists rather than borrowing that. The guard asks the kernel
    /// where a path really is, because a wrong answer there costs somebody a
    /// file. This asks whether the two sides of the scan describe the same place,
    /// and they meet as strings: orphanhood is decided by string equality between
    /// a registered path and a walked one, so a spelling the walk never produces
    /// is exactly what this has to be able to see. Resolving the path here would
    /// hide the thing it counts.
    ///
    /// Measured against the WALKED folder, because the walked spelling is the one a
    /// registered path has to carry for the path comparison to recognise it. Every
    /// registered path the kernel resolves arrives in its spelling, and the scan
    /// stops before its walk wherever the kernel spells the walked folder another way
    /// (see <see cref="SpellsTheSameFolder"/>), so on every scan that gets here a
    /// resolved path to a file directly in the folder names the walked folder under
    /// this comparison.
    /// </summary>
    private static bool NamesFileDirectlyIn(string path, string folder)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;

        var parent = PathText.GetDirectoryName(
            path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
        return parent is not null && SpellsTheSameFolder(parent, folder);
    }

    /// <summary>
    /// Whether two spellings name one folder as the scan's comparisons read a
    /// spelling: trailing separators aside, and without regard to case.
    ///
    /// ONE RULE FOR THE CHECK BEFORE THE WALK AND FOR THE CORRELATION COUNTS AFTER
    /// IT. The check stops a scan where the walked folder and the kernel's spelling of
    /// it differ under this rule, and the counts read every registered path under the
    /// same rule, so a scan the check lets through is one whose counts can see a
    /// record naming the walked folder. Changing the rule for one of them alone either
    /// lets through a scan the counts cannot read or stops one they can.
    ///
    /// CASE IS IGNORED BECAUSE THE TWO SPELLINGS CAN DIFFER IN IT ON AN ORDINARY
    /// MACHINE. The walked folder is spelled as Windows gives its own folder, which
    /// can be <c>C:\WINDOWS</c>, and the kernel spells it as the disk holds it.
    /// </summary>
    private static bool SpellsTheSameFolder(string one, string other) =>
        one.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            .Equals(other.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar),
                StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// A folder spelling as the user is shown it. <see cref="InstallerCacheRoot"/>
    /// carries its root without a trailing separator, which leaves a volume root as
    /// <c>E:</c>, and that spelling names the current folder on the volume rather than
    /// the volume, so the separator goes back on.
    /// </summary>
    private static string ShownAsAFolder(string folder) =>
        folder.Length == 2 && folder[1] == ':' ? folder + Path.DirectorySeparatorChar : folder;

    /// <summary>
    /// Enumerates the walk into a list, checking the cancellation token per
    /// file. Runs inside a <c>Task.Run</c> so the directory walk stays off the
    /// caller's thread (the GUI's dispatcher).
    ///
    /// Reports the running count and no total, because the walk is what
    /// establishes how many files there are: a host gets a number it can show and
    /// cannot place. A total reported from here is one that is still being
    /// counted, and a bar filled in proportion to it moves against a denominator
    /// that keeps growing.
    /// </summary>
    private List<WalkedFile> MaterialiseInstallerFiles(string folder,
        IProgress<ScanProgressUpdate>? progress, CancellationToken cancellationToken)
    {
        var list = new List<WalkedFile>();
        foreach (var file in GetInstallerFiles(folder))
        {
            cancellationToken.ThrowIfCancellationRequested();
            list.Add(file);
            if (list.Count % WalkReportStride == 0)
                progress?.Report(new ScanProgressUpdate(
                    DisplayHelpers.FormatCount(list.Count), IsMilestone: false, Position: list.Count));
        }
        return list;
    }

    /// <summary>
    /// The walk. One pass over the folder ROOT, yielding each cache file with
    /// the size and the reparse-point attribute its directory entry already carried.
    ///
    /// Root only. A registered LocalPackage path only ever sits at the root, so
    /// for any file in a subdirectory the API correlation carries no signal at
    /// all: calling such a file orphaned would be asking Windows about a file it
    /// was never told to track. Root-only makes the candidate set "files at the
    /// root that no registered package claims", which cannot acquire a new blind
    /// spot. A recursive walk would need a list of subtrees to leave out, such as
    /// $PatchCache$, the patch engine's baseline payload copies, and would walk any
    /// subfolder that list does not name. The root-only walk leaves every subfolder
    /// out, named or not.
    ///
    /// One pass, not a pass for "*.msi" concatenated with a pass for "*.msp":
    /// each pattern is a complete traversal of the folder's index, and the
    /// second bought only the tenth of the entries that are patches. Filtering
    /// here matches what .NET's own matcher does for those two patterns, which
    /// runs in managed code against the long name (so neither form ever matched
    /// an 8.3 short name), and it is the test the classification loop applies to
    /// every candidate anyway.
    ///
    /// The three things the enumeration options would otherwise carry are handled
    /// here instead, because the entry's own metadata is wanted and only the
    /// <see cref="IDirectoryInfo"/> form carries it, and that form rejects a
    /// changed AttributesToSkip under the test double (System.IO.Abstractions
    /// 22.2.0 raises NotSupportedException). SearchOption.TopDirectoryOnly maps
    /// to AttributesToSkip = 0 and IgnoreInaccessible = false, so:
    /// a reparse point is listed with the attribute marked on it rather than
    /// skipped, and the classification loop keeps a marked entry back and counts it
    /// without opening it or putting it to the containment check, which is
    /// assertable against a MockFileSystem;
    /// Hidden and System stay included, because real cache entries sometimes
    /// carry those attributes; and a listing that is refused throws rather than
    /// being passed over.
    ///
    /// A LISTING THAT ENDS IN AN ERROR STOPS THE SCAN, whether Windows reports the
    /// folder is not there, refuses the listing, or fails a read part-way through
    /// the folder. Everything after the walk reads its list as the folder's whole
    /// contents, down to the finished screen saying there is nothing to clean up in
    /// the folder, so the walk hands on a listing that ended without an error or
    /// stops the scan. The stop carries the error as its inner exception.
    ///
    /// AN ERROR THAT ENDS A LISTING ARRIVES AS ONE OF THREE TYPES, each raised by
    /// .NET from the error Windows returned: <see cref="UnauthorizedAccessException"/>
    /// for a refusal, <see cref="IOException"/> for any other failed read, and
    /// <see cref="OperationCanceledException"/> for a read Windows aborted. The
    /// enumeration takes no cancellation token, so an OperationCanceledException
    /// from it is always the answer Windows returned. The user's cancellation is
    /// raised between entries by the loop consuming the walk
    /// (<see cref="MaterialiseInstallerFiles"/>), outside both guarded calls, and
    /// stays a cancellation.
    ///
    /// TWO MESSAGES, AND ONLY WINDOWS SAYING THE FOLDER CANNOT BE FOUND GETS THE
    /// FIRST. .NET raises <see cref="DirectoryNotFoundException"/> for
    /// ERROR_PATH_NOT_FOUND alone, and for ERROR_FILE_NOT_FOUND as well when it
    /// opens the folder, so that message can say Windows reports the folder does
    /// not exist. Everything else gets the second, which says Windows reported an
    /// error listing the folder and names no cause. Widening the first to any other
    /// type puts that sentence over a folder Windows never said was missing.
    ///
    /// THE CALL AND EVERY MOVE ARE BOTH GUARDED. The enumeration opens the folder
    /// when it is built, so a missing folder or a refused listing surfaces from
    /// EnumerateFiles itself, and a read that fails later surfaces from MoveNext.
    ///
    /// ONLY A CACHE FILE IS MARKED. The extension test comes first, so an entry of
    /// any other kind is left out whether or not it carries the attribute.
    /// </summary>
    private IEnumerable<WalkedFile> GetInstallerFiles(string folder)
    {
        IEnumerator<IFileInfo> entries;
        try
        {
            entries = _fs.DirectoryInfo.New(folder)
                .EnumerateFiles("*", SearchOption.TopDirectoryOnly)
                .GetEnumerator();
        }
        catch (Exception ex) when (EndsTheListing(ex))
        {
            throw ListingNotTakenWhole(ex);
        }

        using (entries)
        {
            while (true)
            {
                IFileInfo entry;
                try
                {
                    if (!entries.MoveNext()) yield break;
                    entry = entries.Current;
                }
                catch (Exception ex) when (EndsTheListing(ex))
                {
                    throw ListingNotTakenWhole(ex);
                }

                if (!IsCacheExtension(entry.Extension)) continue;

                yield return new WalkedFile(entry.FullName, SafeLength(entry),
                    IsReparsePoint: (entry.Attributes & FileAttributes.ReparsePoint) != 0);
            }
        }
    }

    /// <summary>
    /// Whether an exception from the folder listing is one the walk turns into the
    /// scan's stop. <see cref="GetInstallerFiles"/> says what each of the three is.
    /// </summary>
    private static bool EndsTheListing(Exception ex) =>
        ex is UnauthorizedAccessException or IOException or OperationCanceledException;

    /// <summary>
    /// The scan's stop for a listing of the folder it could not take whole, with what
    /// ended the listing as its inner exception.
    /// </summary>
    private static LocalisedInvalidOperationException ListingNotTakenWhole(Exception cause) =>
        new(cause is DirectoryNotFoundException
                ? Strings.Error_ScanInstallerFolderNotFound
                : Strings.Error_ScanInstallerFolderListFailed,
            Strings.Error_NothingOfferedNothingRemoved,
            cause);

    private static bool IsCacheExtension(string extension) =>
        extension.Equals(".msi", StringComparison.OrdinalIgnoreCase)
        || extension.Equals(".msp", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The size off an enumerated entry. On Windows the directory read already
    /// returned it, so this costs nothing.
    ///
    /// IOException covers locked / vanished files; UnauthorizedAccess covers
    /// payload subfolders the elevated process still can't read (deeply ACL'd
    /// MSI directories); SecurityException covers the rare CAS-policy path. OOM
    /// and the like propagate. A size that could not be read is 0, leaving the
    /// file offered with a zero-byte row rather than dropped: what is offered
    /// must not turn on whether its size could be read. Written out rather than
    /// shared through a delegate, which would put a closure on the heap per
    /// file over a loop this change exists to take allocation out of.
    /// </summary>
    private static long SafeLength(IFileInfo file)
    {
        try { return file.Length; }
        catch (IOException) { return 0; }
        catch (UnauthorizedAccessException) { return 0; }
        catch (SecurityException) { return 0; }
    }

    /// <summary>
    /// The same figure for a path the walk did not produce, so it has to be
    /// asked for. The construction is inside the guard because that is what can
    /// fail on the CAS-policy path. See <see cref="SafeLength"/> for the rest.
    /// </summary>
    private long StatSize(string path)
    {
        try { return _fs.FileInfo.New(path).Length; }
        catch (IOException) { return 0; }
        catch (UnauthorizedAccessException) { return 0; }
        catch (SecurityException) { return 0; }
    }
}
