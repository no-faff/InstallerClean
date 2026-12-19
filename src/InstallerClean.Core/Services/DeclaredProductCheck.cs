using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;
using System.IO.Abstractions;
using System.Runtime.ExceptionServices;
using System.Text;
using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using Microsoft.Win32;

namespace InstallerClean.Services;

/// <summary>
/// Production <see cref="IDeclaredProductCheck"/>. For each candidate installation package it reads
/// the package's own ProductCode through <see cref="IPackageIdentityReader"/>, puts it to Windows
/// through the same keyed enumeration the patch-target route uses, and for an installed product
/// reads the <c>LocalPackage</c> each installation records, the package each one's source list
/// points at and the package in the folder each one records as its <c>InstallSource</c>. A package
/// compared by name, in a folder on the network, under a drive letter at which Windows reports no
/// drive or an optical or removable drive that answers that it is not ready or has no media in it,
/// or one the media search looks for, is looked at only for a candidate whose name it could be
/// (<see cref="AddSourcePackages"/>). Every answer about a product is held against the
/// installations the caller's own enumeration listed, and one leaving out any of them keeps the
/// file. The cached package of each of those installations is read too, and a candidate is also put
/// to every installation whose cached package declares the candidate's code while the installation
/// is registered under another, read by the code it is registered under. Every candidate
/// installation package is compared as well with the packages each installation the caller could
/// not rule out as a second copy of a program opens, its cached package and the packages its
/// sources name, and where those cannot all be seen every candidate installation package is kept.
/// So is every one where an installation's cached package does not say which product it
/// declares, unless it records no cached package and a package code that is no GUID, when only the
/// candidates that could carry its package name are kept, or its own record shows it to be an ordinary installation, or it records no cached package
/// and has no source list, by the API's answer and in the registry, and its
/// <c>InstallProperties</c> key, where it has one, records no cached package and no folder it was
/// installed from that could be the Installer folder, so that Windows Installer has no package to
/// open for it; one of those with no <c>InstallProperties</c> key keeps a candidate carrying the
/// package code its record holds, its lost cached package, and every candidate where a package code
/// it records does not read. An ordinary one is linked by the package code its record holds instead: a candidate
/// carrying that code is kept and, where the API or the product key gives no package code, its
/// sources are read and, where they cannot be ruled out either, every candidate installation
/// package is kept. An installation that records no cached package and has a package to open is
/// judged by its sources, and every candidate is compared with the packages they name where its
/// <c>InstallProperties</c> key records no cached package either and they can all be seen; where
/// none of them holds a package and its record holds no package code that reads, a candidate
/// declaring its product code is kept as its lost cached package, and every candidate where its
/// record shows a transform, an instance or a patch that can have changed that code, or does not
/// read. An
/// installation whose recorded cached package names nothing is judged by its sources as well, and a
/// candidate carrying the package code it records, read through the API and from the registry
/// alike, is kept as that missing package, as is one whose own package code does not read, unless
/// its summary information opens and holds no Revision Number. For each candidate patch it reads
/// the patch's own code and the products its Template names, finds the registrations of that patch
/// through the machine-wide patch enumeration and the keyed patch read, and reads the
/// <c>LocalPackage</c> each registration records. A product's source list in another account's
/// per-user-unmanaged context is not read, and an installation in one keeps the file; one in the
/// account this process runs as is read like any other. Every source list it does read is read
/// twice, through the API and from the registry key that holds it, and every folder and package
/// name either reading gives is compared. Every <c>InstallSource</c> it reads is read the same two
/// ways, and both are compared. Where an installation's own sources still do not settle, the
/// package codes its installations record and its package names stand in for them: a candidate carrying one of the codes, or whose
/// own package code does not read, unless it has no Revision Number, is kept for those sources, and one that could be named as a
/// package name of theirs is kept by name. A file all of that would let through is put to the
/// product keys no installation accounts for (<see cref="PutToUnlistedKeys"/>), whose sources are
/// read from the registry alone.
///
/// IT COMPOSES THINGS THAT ALREADY EXIST. The reading of each file, package or
/// patch, is the reader's. The asking is
/// <see cref="InstallerQueryService.ResolveProductInstances"/>,
/// <see cref="InstallerQueryService.EnumeratePatchHoldersAcrossAllProducts(IMsiApi, WalkRestarts, CancellationToken, InstallerQueryService.PatchListsOneAtATime?)"/>,
/// <see cref="InstallerQueryService.ReadProductProperty"/>,
/// <see cref="InstallerQueryService.GetPatchProperty"/> and
/// <see cref="InstallerQueryService.ReadSourceListProperty"/>, shared rather than copied
/// because the part of them that decides anything is which returns are allowed to
/// mean "not installed", "not registered", "the end of the list" or "no value":
/// those allowlists are the difference between a file kept and a file offered, and
/// a second copy of them is a second thing to keep right. The comparison of recorded
/// packages against the candidate is <see cref="IFileIdentityReader"/>, the reader
/// the scan's own path comparison uses.
/// </summary>
public sealed class DeclaredProductCheck : IDeclaredProductCheck
{
    private readonly IMsiApi _msi;
    private readonly IPackageIdentityReader _identityReader;
    private readonly IFileIdentityReader? _fileIdentities;
    private readonly IFileSystem? _fileSystem;
    private readonly IRegistryReader? _registry;
    private readonly IRunningAccount? _runningAccount;

    /// <param name="fileIdentities">
    /// Identifies the file each recorded package path opens, and the candidate's own.
    /// </param>
    /// <param name="fileSystem">
    /// Answers whether a recorded package path names a file, so that a value naming a
    /// folder is not taken for a package.
    /// </param>
    /// <param name="registry">
    /// Reads the registry, among it the key each source list is held in, which the list the
    /// API returns is checked against, and the source lists and <c>InstallProperties</c> key of
    /// a product key no installation accounts for, read from the registry alone.
    /// </param>
    /// <param name="runningAccount">
    /// The account this process runs as, which a per-user unmanaged installation's account is
    /// held against before its own record is read (<see cref="WhatItsOwnRecordShows"/>).
    /// </param>
    /// <remarks>
    /// WITHOUT BOTH FILE READERS NO RECORDED PACKAGE IS LOOKED AT, and every candidate
    /// whose declared product is installed is kept as
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/>, and every
    /// candidate whose declared patch is registered as
    /// <see cref="DeclaredProductOutcome.DeclaredPatchRegistered"/>, and beside an
    /// installation not ruled out as a second copy every candidate the answer would let
    /// through is kept as <see cref="DeclaredProductOutcome.SecondCopyUnestablished"/>.
    /// WITHOUT THE REGISTRY READER NO SOURCE LIST IS RELIED ON, and every candidate the comparison
    /// reaches a source list for is kept the same way. WITHOUT THE RUNNING ACCOUNT NO
    /// PER-USER INSTALLATION'S RECORD IS READ, so one whose cached package does not say
    /// what it declares keeps every installation package. That is the direction a missing
    /// dependency has to fail in. The composition root supplies all four.
    /// </remarks>
    public DeclaredProductCheck(
        IMsiApi msi,
        IPackageIdentityReader identityReader,
        IFileIdentityReader? fileIdentities = null,
        IFileSystem? fileSystem = null,
        IRegistryReader? registry = null,
        IRunningAccount? runningAccount = null)
    {
        _msi = msi;
        _identityReader = identityReader;
        _fileIdentities = fileIdentities;
        _fileSystem = fileSystem;
        _registry = registry;
        _runningAccount = runningAccount;
    }

    /// <summary>Whether this check compares recorded packages with the candidate.</summary>
    internal bool ComparesRecordedPackages => _fileIdentities is not null && _fileSystem is not null;

    /// <summary>Whether this check reads the registry key each source list is held in.</summary>
    internal bool ReadsSourceListKeys => _registry is not null;

    /// <summary>Whether this check knows the account this process runs as.</summary>
    internal bool KnowsTheRunningAccount => _runningAccount is not null;

    /// <inheritdoc />
    public DeclaredProductScreening Screen(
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
        IReadOnlyDictionary<string, int>? patchListsReadByInstallation = null)
    {
        var outcomes = new DeclaredProductOutcome[candidates.Count];
        var causes = new DeclaredProductInstalledCause[candidates.Count];

        // Per pass, so it cannot outlive the machine state it describes. A folder
        // holding six cached packages of one program declares one product code
        // six times, and the answer to a keyed enumeration does not change inside
        // a scan.
        //
        // ORDINAL, because the reader canonicalises every code it returns to the
        // braced upper-case form for exactly this: two readings of one code are
        // then the same string, and a comparer that folded case would be covering
        // for a reader that had stopped doing that.
        var asked = new Dictionary<string, DeclarationAnswer>(StringComparer.Ordinal);

        // What the pass has asked about installations and patch registrations, shared
        // by both halves, for the same reason and with the same lifetime, and the
        // installations the caller's enumeration listed, which every answer about a
        // product is held against.
        var pass = new PassAnswers(_msi, installations, cancellationToken, waitingOn, WalkPause)
        {
            PatchListsOneAtATime = patchListsReadByInstallation is { Count: > 0 } accounts
                ? new InstallerQueryService.PatchListsOneAtATime(ProductLists,
                    installations.Select(i => (i.ProductCode, i.UserSid, (MsiInstallContext)i.Context)).ToList(),
                    accounts)
                : null,
            InstallerFolderVolume = new Lazy<VolumeName?>(
                () => installerFolder is null || _fileIdentities is null
                    ? null
                    : _fileIdentities.VolumeOf(installerFolder)),
            IsTheInstallerFolder = isTheInstallerFolder,
            UnlistedKeys = unlisted,
        };

        for (var i = 0; i < candidates.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            candidateReached?.Invoke(i + 1);

            var candidate = candidates[i];

            // A PATCH DECLARES A PATCH CODE AND NOT A PRODUCT CODE, so it is screened
            // against the registrations of that patch rather than against the
            // installations of a product.
            if (candidate.IsPatch)
            {
                outcomes[i] = ScreenPatch(candidate.FullPath, pass, recordRefusal);
                continue;
            }

            var identity = _identityReader.Read(candidate.FullPath, isPatch: false, out var detail);

            // THREE REFUSALS UNDER ONE ARM, and each of them is the file failing
            // to give this pass something to ask about. Null is the reader's own
            // "nothing here to ask", documented as covering everything from a
            // file that would not open to a code that is not a GUID. An empty
            // code is the same outcome reached without a null, which the seam's
            // do-nothing implementations produce. A reading that came back
            // marked as a patch is a reader that did not answer the question
            // asked, and a code of the wrong kind put to a keyed product
            // enumeration would be answered about nothing.
            if (identity is null
                || identity.Value.Code.Length == 0
                || identity.Value.IsPatch)
            {
                // ONLY THE NULL ARM HAS A DETAIL TO KEEP. The other two are answers
                // the reader gave rather than failures it had, so it wrote nothing down
                // about them and a note saying the file did not yield a code would be
                // untrue of one that did. What the detail is for, and why no path goes
                // with it, is at the sibling site in InstallerQueryService.
                if (identity is null)
                    recordRefusal?.Invoke(
                        new InvalidOperationException(
                            "A cached package did not yield the product code it declares, so it is "
                            + "left alone. Reader detail: "
                            + (detail.Length == 0 ? "none given" : detail) + "."),
                        CandidateCause + detail);

                outcomes[i] = DeclaredProductOutcome.Unestablished;
                continue;
            }

            var code = identity.Value.Code;
            if (!asked.TryGetValue(code, out var answer))
            {
                answer = Ask(code, pass, namesAFileInInstallerFolder, recordRefusal);
                asked[code] = answer;
            }

            // The product-level answer is shared by every candidate declaring the
            // code; whether the recorded packages are OTHER files is a question about
            // this candidate, so it is asked per file.
            outcomes[i] = Settle(
                candidate.FullPath, code, answer, pass, namesAFileInInstallerFolder, recordRefusal, out var givenUp,
                out causes[i], out var notes);

            // Counted once the verdict and cause are final, and read back into no verdict.
            if (outcomes[i] == DeclaredProductOutcome.DeclaredProductInstalled)
                CountHeld(pass, code, causes[i], answer, notes, candidate);

            // The last step, and it only ever adds a hold: a file this answer lets through is
            // put to the product keys no installation accounts for.
            if (!outcomes[i].Withholds())
                outcomes[i] = PutToUnlistedKeys(
                    candidate.FullPath, code, outcomes[i], pass, namesAFileInInstallerFolder, recordRefusal,
                    out givenUp);

            if (answer.SourcesUnsettled != DeclaredProductInstalledCause.None && !outcomes[i].Withholds())
                pass.SourcesHeld.LetThroughPastUnsettled();

            // A file kept where its check stopped at a read refused for a root given up
            // counts towards that root. A patch reads no source folder, so it never does.
            if (givenUp is not null && outcomes[i].Withholds()) pass.CountKept(givenUp);
        }

        return new DeclaredProductScreening(
            outcomes, pass.GivenUp(), pass.WaitCount, pass.Census.Census(), causes, pass.OwnPerUserLists(),
            pass.UnlistedHolds(), pass.SourcesHeld.Holds());
    }

    /// <summary>
    /// Adds one file kept as <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> to the
    /// pass's counts of the files kept for sources that did not settle, a missing cached package
    /// and a package code no installation shows (<see cref="SourcesHoldTally"/>). A file kept for
    /// sources that did not settle without its package code having been read is read here, once.
    /// </summary>
    private void CountHeld(
        PassAnswers pass, string declaredCode, DeclaredProductInstalledCause cause, DeclarationAnswer answer,
        SettledNotes notes, OrphanedFile candidate)
    {
        var packageCode = notes.CandidatePackageCode;
        if (packageCode is null && notes.Part == UnsettledPart.RecordUnread && SourcesHoldTally.IsUnsettled(cause))
            packageCode = _identityReader.PackageCodeOf(candidate.FullPath);

        var place = answer.SourcesRefusal switch
        {
            SourceRefusal.RegistryDiffersAtSourceList => SourcesDifferPlace.SourceListKey,
            SourceRefusal.RegistryDiffersAtInstallProperties => SourcesDifferPlace.InstallPropertiesKey,
            SourceRefusal.RegistryDiffersAtInstallSource => SourcesDifferPlace.InstallSource,
            _ => SourcesDifferPlace.None,
        };
        pass.SourcesHeld.Kept(cause, declaredCode, place, notes.Part, packageCode, candidate.SizeBytes, notes.RecordLess);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Each list is put to <see cref="ReadListAt(string, string?, MsiInstallContext, PassAnswers, out ListedSources?)"/>, as the screen's read of a key's sources puts
    /// it (<see cref="AddRegistrySources"/>), on a pass of its own, so whether Windows follows a
    /// link reached through a network path is asked by the same code once for the count.
    /// </remarks>
    public int CountKeysWithAListUnread(
        IReadOnlyList<UnlistedProductKey> unlisted, CancellationToken cancellationToken = default)
    {
        var pass = new PassAnswers(_msi, [], cancellationToken, null, WalkPause);
        var count = 0;
        foreach (var key in unlisted)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (key.HasInstallProperties) continue;

            foreach (var (sid, context) in SourceListPlaces(key.Account))
            {
                if (ReadListAt(key.Code, sid, context, pass, out _) is not (ListReading.NotRead or ListReading.NotCompared))
                    continue;

                count++;
                break;
            }
        }

        return count;
    }

    /// <summary>
    /// What Windows holds for one declared product code, asked once per code per
    /// pass: the installations of that code, and every installation the caller listed
    /// whose cached package declares it while the installation is registered under
    /// another code.
    ///
    /// AN INSTALLATION CAN ANSWER FOR A CODE IT IS NOT REGISTERED UNDER. A program
    /// installed a second time under an instance transform is registered under the
    /// product code the transform produced, while the original package it was installed
    /// from declares the base code, and so can the package cached for it. That original
    /// can be this candidate: a file in the Installer folder which the copy's source list
    /// names. So an installation whose cached package declares the candidate's code
    /// answers for the candidate beside the installations of the code itself, each read
    /// by the code it is registered under (<see cref="LinksOf"/>).
    /// </summary>
    private DeclarationAnswer Ask(
        string code,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        Action<Exception, string>? recordRefusal)
    {
        var resolved = pass.InstancesOf(code);

        // THE ORDER OF THE ARMS IS THE WHOLE OF IT, and the unaskable one is
        // first because it is the one that reads as an answer if it is left
        // last. A call that could not be made has not shown the product to be
        // absent, and neither has an answer leaving out an installation the caller's
        // enumeration listed, whether "not installed" or a list short of it, which
        // comes back unaskable too (PassAnswers.InstancesOf). Either keeps the file.
        if (resolved.Unaskable)
            return new DeclarationAnswer(DeclaredProductOutcome.Unestablished, null);

        var links = LinksOf(pass, namesAFileInInstallerFolder, recordRefusal);

        var installations = new List<(string RegisteredCode, string? Sid, MsiInstallContext Context)>();
        foreach (var (sid, context) in resolved.Instances) installations.Add((code, sid, context));
        if (links.ByDeclaredCode.TryGetValue(code, out var linked)) installations.AddRange(linked);

        if (installations.Count == 0)
            return new DeclarationAnswer(DeclaredProductOutcome.DeclaredProductNotInstalled, null);

        var packages = PackagesOpenedBy(
            code, installations, pass, namesAFileInInstallerFolder, out var givenUp, out var cause,
            out var refusedFor);
        return new DeclarationAnswer(
            DeclaredProductOutcome.DeclaredProductInstalled, packages?.Identities, packages?.ByName, givenUp,
            packages?.Cached, cause, packages?.MissingPackageCodes, packages?.UndeclaredPackageCodes,
            packages?.SourcesUnsettled ?? DeclaredProductInstalledCause.None, packages?.UnsettledPackageCodes,
            packages is null ? refusedFor : packages.SourcesRefusal);
    }

    /// <summary>
    /// The verdict for one installation package, given the answer about the product it
    /// declares: that answer, put to the packages opened by every installation the
    /// caller could not rule out as a second copy of a program.
    ///
    /// ONLY A CANDIDATE THE ANSWER LETS THROUGH IS PUT TO THEM. A verdict that already
    /// keeps the file stands, so a file whose own product's packages cannot be seen stays
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> whatever a second
    /// copy opens.
    ///
    /// A SECOND COPY OPENS PACKAGES THAT DECLARE NO PARTICULAR CODE. A program installed
    /// under an instance transform is registered under the code the transform produced, and
    /// the package it was installed from, and the package cached for it, need not declare
    /// that code or any code the check can link it by. So the candidate is compared by file
    /// identity with every package such an installation opens, its cached package and the
    /// packages its sources name, whatever each declares, and with the packages the sources
    /// name of an installation recording no cached package whose record does not show an
    /// ordinary installation, or of an ordinary one whose recorded package code does not
    /// read as a GUID both ways. A candidate that opens as one of them is kept as
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/>, and a candidate shown
    /// to be a different file from all of them is given the answer it already had. Where
    /// those packages cannot all be seen (<see cref="PackagesSecondCopiesOpen"/>), or an
    /// installation's cached package does not say what it declares and its own record does
    /// not show an ordinary installation nor that it opens no package, nor, where it
    /// records none, that its <c>InstallProperties</c> key records none as well and every
    /// package its sources name can be seen, or an ordinary one's recorded package code does
    /// not read as a GUID both ways and its sources cannot be ruled out
    /// (<see cref="LinksOf"/>), every candidate the answer lets through is
    /// <see cref="DeclaredProductOutcome.SecondCopyUnestablished"/>.
    ///
    /// A CANDIDATE THAT COULD BE THE PACKAGE AT SOURCES THAT DID NOT SETTLE IS KEPT FIRST OF ALL.
    /// Where the answer stands for an installation's own sources that did not settle
    /// (<see cref="DeclarationAnswer.SourcesUnsettled"/>), a candidate carrying one of the package
    /// codes it gives (one that could be named by an installation's package name is kept by the
    /// comparison by name below), or whose own package code does not read, unless it has no Revision Number,
    /// is <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> for those sources
    /// (<see cref="KeptForUnsettledSources"/>), and every other candidate goes on to the steps below.
    ///
    /// A CANDIDATE THAT IS, OR COULD BE, A MISSING PACKAGE IS KEPT NEXT. Where an
    /// installation of its own product records a package that names nothing, a candidate
    /// carrying the package code that installation records, or whose own package code does
    /// not read, unless it has no Revision Number, is
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/>
    /// (<see cref="AsAMissingPackage"/>), its cause being the package of its own product it
    /// opens as where it opens as one. Every other candidate goes on to the comparisons
    /// below.
    ///
    /// A PACKAGE COMPARED BY NAME IS LOOKED AT HERE, FOR THIS CANDIDATE, and only
    /// where its package name could be this candidate's name
    /// (<see cref="WithPackagesItCouldBe"/>, <see cref="PackageByName"/>). One that cannot be
    /// ruled out keeps this candidate, with the verdict a package read for every candidate gives them all:
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> among its own
    /// product's packages, and
    /// <see cref="DeclaredProductOutcome.SecondCopyUnestablished"/> among a second copy's.
    ///
    /// THE CANDIDATE'S IDENTITY IS READ ONCE, against its own product's packages and the
    /// second copies' together, where both can be seen. A candidate whose product is not
    /// installed and which no such installation stands beside is let through without its
    /// identity being read, having nothing to be compared with.
    ///
    /// <paramref name="givenUp"/> is the root whose give-up refused the read the verdict
    /// stopped at (<see cref="ReadSourcePackage"/>), or that alone left an installation's
    /// cached package unsettled (<see cref="InstallationLinks.GivenUp"/>), and null for every
    /// other verdict, among them that of a candidate its own comparison keeps while the second
    /// copies' packages cannot be seen.
    ///
    /// <paramref name="cause"/> is why a candidate given
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> is kept, and
    /// <see cref="DeclaredProductInstalledCause.None"/> for every other verdict: the package it
    /// opens as (<see cref="CompareWithOpened"/>), a package compared by name it could be
    /// by its name (<see cref="DeclaredProductInstalledCause.ByName"/>), the missing package it is or
    /// could be where it opens as none of its own product's packages (<see cref="AsAMissingPackage"/>),
    /// or the step that could not see its own product's packages (<see cref="DeclarationAnswer.Cause"/>).
    ///
    /// LAST, A CANDIDATE THE COMPARISONS WOULD LET THROUGH is put to the package codes recorded
    /// by ordinary installations whose cached package does not say what it declares, by
    /// installations recording no cached package that their sources release, and by installations
    /// with no package to open and no <c>InstallProperties</c> key, and is kept where it carries one
    /// or where its own package code does not read, unless it has no Revision Number
    /// (<see cref="AsAnUndeclaredPackage"/>). One that carries none of them is kept where
    /// <paramref name="declaredCode"/>, the product code it declares, is that of an installation
    /// whose lost cached copy is known only by its product code
    /// (<see cref="InstallationLinks.LostCopies"/>).
    /// </summary>
    private DeclaredProductOutcome Settle(
        string candidatePath,
        string declaredCode,
        DeclarationAnswer answer,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        Action<Exception, string>? recordRefusal,
        out string? givenUp,
        out DeclaredProductInstalledCause cause,
        out SettledNotes notes)
    {
        givenUp = null;
        cause = DeclaredProductInstalledCause.None;
        notes = default;
        var candidate = new CandidateFile(candidatePath);

        IReadOnlyList<FileIdentity> recorded;
        IReadOnlyList<FileIdentity> recordedCached;
        DeclaredProductOutcome letThrough;
        switch (answer.Outcome)
        {
            case DeclaredProductOutcome.DeclaredProductInstalled when answer.RecordedPackages is { } packages:
                if (KeptForUnsettledSources(candidatePath, answer, out var part, out var unsettledCode) is var unsettled
                    && unsettled != DeclaredProductInstalledCause.None)
                {
                    givenUp = answer.GivenUp;
                    cause = unsettled;
                    notes = new SettledNotes(part, unsettledCode);
                    return DeclaredProductOutcome.DeclaredProductInstalled;
                }

                if (AsAMissingPackage(candidatePath, answer.MissingPackageCodes, out var missingCode) is var missing
                    && missing != DeclaredProductInstalledCause.None)
                {
                    notes = new SettledNotes(UnsettledPart.None, missingCode);
                    // One that opens as a package its own product's installations open is counted as that package,
                    // and any other, whose identity does not read or matches none of those packages, as the missing
                    // package it is or could be.
                    _ = CompareWithOpened(
                        candidate, packages, answer.Cached ?? [], [], [],
                        DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, out var opened);
                    cause = opened != DeclaredProductInstalledCause.None ? opened : missing;
                    return DeclaredProductOutcome.DeclaredProductInstalled;
                }

                if (WithPackagesItCouldBe(
                        candidate, packages, answer.ByName ?? [], pass, namesAFileInInstallerFolder, out givenUp)
                    is not { } own)
                {
                    cause = DeclaredProductInstalledCause.ByName;
                    return DeclaredProductOutcome.DeclaredProductInstalled;
                }

                recorded = own;
                recordedCached = answer.Cached ?? [];
                letThrough = DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile;
                break;
            case DeclaredProductOutcome.DeclaredProductNotInstalled:
                recorded = [];
                recordedCached = [];
                letThrough = DeclaredProductOutcome.DeclaredProductNotInstalled;
                break;
            default:
                givenUp = answer.GivenUp;
                if (answer.Outcome == DeclaredProductOutcome.DeclaredProductInstalled)
                {
                    cause = answer.Cause;
                    notes = new SettledNotes(UnsettledPart.RecordUnread, null);
                }

                return answer.Outcome;
        }

        IReadOnlyList<FileIdentity>? secondCopies = null;
        IReadOnlyList<FileIdentity> secondCopiesCached = [];
        string? secondCopiesGivenUp;
        var unseenByName = false;
        var links = LinksOf(pass, namesAFileInInstallerFolder, recordRefusal);
        if (links.UnreadPackageNotRuledOut)
        {
            secondCopiesGivenUp = links.GivenUp;
        }
        else if (PackagesSecondCopiesOpen(pass, links, namesAFileInInstallerFolder, out secondCopiesGivenUp) is { } second)
        {
            secondCopies = WithPackagesItCouldBe(
                candidate, second.Identities, second.ByName, pass, namesAFileInInstallerFolder, out secondCopiesGivenUp);
            secondCopiesCached = second.Cached;
            unseenByName = secondCopies is null;
        }

        if (secondCopies is null)
        {
            var verdict = recorded.Count == 0
                ? letThrough
                : CompareWithOpened(candidate, recorded, recordedCached, [], [], letThrough, out cause);
            if (verdict.Withholds()) return verdict;

            if (unseenByName) pass.Census.UnseenByName();
            givenUp = secondCopiesGivenUp;
            return DeclaredProductOutcome.SecondCopyUnestablished;
        }

        var outcome = recorded.Count == 0 && secondCopies.Count == 0
            ? letThrough
            : CompareWithOpened(
                candidate, recorded, recordedCached, secondCopies, secondCopiesCached, letThrough, out cause);
        if (outcome.Withholds()) return outcome;

        // A file let through so far can still be the package of an installation registered under
        // a code its cached package does not show, or of one with no package to open at all, by
        // the package code that installation records.
        var carried = AsAnUndeclaredPackage(
            candidatePath,
            answer.UndeclaredPackageCodes is { Count: > 0 } undeclared
                ? [.. links.RecordedPackageCodes ?? [], .. undeclared]
                : links.RecordedPackageCodes,
            out var carriedCode);
        if (carried == DeclaredProductInstalledCause.None)
        {
            // Or it can be the lost cached copy of an installation its sources release with no
            // package code to know the copy by, by the product code it declares, unless it carries the
            // package code of a package its sources hold.
            if (links.LostCopies?.Where(lost => SameCode(lost.ProductCode, declaredCode)).ToList()
                    is not { Count: > 0 } lostOf)
                return outcome;
            if (lostOf.All(lost => lost.AtSources.Count > 0)
                && _identityReader.PackageCodeOf(candidatePath) is { } candidateCode
                && lostOf.All(lost => lost.AtSources.Any(atSource => SameCode(atSource, candidateCode))))
                return outcome;

            cause = DeclaredProductInstalledCause.LostCopyByProductCode;
            return DeclaredProductOutcome.DeclaredProductInstalled;
        }

        cause = carried;
        notes = new SettledNotes(
            UnsettledPart.None, carriedCode,
            RecordLess: carriedCode is not null
                && ((answer.UndeclaredPackageCodes?.Contains(carriedCode, StringComparer.Ordinal) ?? false)
                    || (links.RecordLessPackageCodes?.Contains(carriedCode, StringComparer.Ordinal) ?? false)));
        return DeclaredProductOutcome.DeclaredProductInstalled;
    }

    /// <summary>
    /// The verdict for <paramref name="file"/>, a candidate, against every package an
    /// installation opens: those of its own product's installations, <paramref name="own"/>, and
    /// those of the installations a second copy could be, <paramref name="others"/>, each with the
    /// cached packages among them (<paramref name="ownCached"/>, <paramref name="othersCached"/>),
    /// which are compared only as members of the list they are among.
    /// <paramref name="differentFromEvery"/> where the candidate is shown to be a different file
    /// from all of them, and <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> where it
    /// opens as one of them, with <paramref name="cause"/> saying which, in this order: its own
    /// product's cached package, a package at its own product's sources, a second copy's cached
    /// package, and any other of <paramref name="others"/>. A file that is a package of both kinds
    /// takes the first. <paramref name="cause"/> is
    /// <see cref="DeclaredProductInstalledCause.None"/> for every other verdict.
    ///
    /// A CANDIDATE WHOSE OWN IDENTITY DOES NOT READ IS
    /// <see cref="DeclaredProductOutcome.CandidateIdentityUnestablished"/>, which keeps
    /// it. Every package compared with was identified, so what was not established is about
    /// this file alone. A candidate gone by the time it is read answers the same way. Do not
    /// let it through with <paramref name="differentFromEvery"/>: that verdict says the
    /// candidate is a different file from every package, and nothing at a path that names no
    /// file shows that.
    ///
    /// A check without its file identity reader compares nothing and keeps the candidate as
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> with no cause.
    /// </summary>
    private DeclaredProductOutcome CompareWithOpened(
        CandidateFile file,
        IReadOnlyList<FileIdentity> own,
        IReadOnlyList<FileIdentity> ownCached,
        IReadOnlyList<FileIdentity> others,
        IReadOnlyList<FileIdentity> othersCached,
        DeclaredProductOutcome differentFromEvery,
        out DeclaredProductInstalledCause cause)
    {
        cause = DeclaredProductInstalledCause.None;
        if (_fileIdentities is null) return DeclaredProductOutcome.DeclaredProductInstalled;
        if (file.ReadIdentity(_fileIdentities, out var candidate) != FileIdentityRead.Read)
            return DeclaredProductOutcome.CandidateIdentityUnestablished;

        // The cached packages are among the packages they sit beside, so a candidate is matched
        // against those two lists and the cached ones say which kind it matched.
        cause = own.Contains(candidate)
            ? ownCached.Contains(candidate)
                ? DeclaredProductInstalledCause.IsItsCachedPackage
                : DeclaredProductInstalledCause.IsAtItsSources
            : others.Contains(candidate)
                ? othersCached.Contains(candidate)
                    ? DeclaredProductInstalledCause.IsAnotherCachedPackage
                    : DeclaredProductInstalledCause.IsAtAnotherInstallationsSources
                : DeclaredProductInstalledCause.None;

        return cause == DeclaredProductInstalledCause.None
            ? differentFromEvery
            : DeclaredProductOutcome.DeclaredProductInstalled;
    }

    /// <summary>
    /// The cause the candidate at <paramref name="candidatePath"/> is kept for where its product's
    /// answer stands for sources that did not settle (<see cref="DeclarationAnswer.SourcesUnsettled"/>):
    /// that cause where the candidate carries one of the package codes the answer gives
    /// (<see cref="DeclarationAnswer.UnsettledPackageCodes"/>), or where its own package code
    /// (<see cref="IPackageIdentityReader.PackageCodeOf"/>) does not read, unless it has no Revision
    /// Number (<see cref="IPackageIdentityReader.HoldsNoRevisionNumber"/>), and
    /// <see cref="DeclaredProductInstalledCause.None"/> otherwise and for every other answer, the
    /// candidate's package code not being read for one.
    ///
    /// WINDOWS INSTALLER OPENS AT A SOURCE THE FILE ITS PACKAGE NAME NAMES. A repair that runs from the
    /// source and caches the package again takes that file whatever package code it carries, and
    /// records that file's code, so a package code alone does not show a file is no package of these
    /// sources. A candidate carrying one of the codes is kept here, one whose name could be the
    /// package name is kept by the comparison by name (<see cref="PackagesOpenedBy"/>), and any other
    /// goes on to be compared with every package the installations open. An answer giving no code
    /// keeps every candidate.
    /// </summary>
    private DeclaredProductInstalledCause KeptForUnsettledSources(
        string candidatePath, DeclarationAnswer answer, out UnsettledPart part, out string? candidatePackageCode)
    {
        part = UnsettledPart.None;
        candidatePackageCode = null;
        if (answer.SourcesUnsettled == DeclaredProductInstalledCause.None) return DeclaredProductInstalledCause.None;
        if (answer.UnsettledPackageCodes is not { Count: > 0 } codes)
        {
            part = UnsettledPart.RecordUnread;
            return answer.SourcesUnsettled;
        }

        var kept = CarriesOneOf(
            candidatePath, codes, answer.SourcesUnsettled, answer.SourcesUnsettled, out candidatePackageCode);
        if (kept != DeclaredProductInstalledCause.None)
            part = candidatePackageCode is null ? UnsettledPart.PackageCodeUnread : UnsettledPart.CarriesRecordedPackageCode;
        return kept;
    }

    /// <summary>
    /// Whether the candidate at <paramref name="candidatePath"/> is, or could be, the package of
    /// an installation of its product whose recorded package names nothing
    /// (<see cref="OpenedPackages.MissingPackageCodes"/>), and the cause it is kept for if so.
    /// Where there is such an installation:
    /// <see cref="DeclaredProductInstalledCause.MissingSparePackageCodeUnread"/> where the
    /// candidate's own package code (<see cref="IPackageIdentityReader.PackageCodeOf"/>) does not
    /// read, unless it has no Revision Number, and
    /// <see cref="DeclaredProductInstalledCause.MissingSpareIsIt"/> where it is one such
    /// an installation records. <see cref="DeclaredProductInstalledCause.None"/> otherwise, and the
    /// candidate is not kept here. The candidate's package code is read only where there is such
    /// an installation.
    ///
    /// WINDOWS INSTALLER RECORDS, FOR EACH INSTALLATION, THE PACKAGE CODE OF THE PACKAGE IT
    /// CACHED FOR IT. A candidate carrying that code is the missing package, and is kept. A
    /// candidate carrying another code is not that package, and goes on to be compared with
    /// the packages the installations open. Windows Installer checks the package code of the
    /// file at the recorded path against the recorded one, and ignores a file carrying another.
    /// </summary>
    private DeclaredProductInstalledCause AsAMissingPackage(
        string candidatePath, IReadOnlyList<string>? missingPackageCodes, out string? candidatePackageCode) =>
        CarriesOneOf(
            candidatePath, missingPackageCodes,
            DeclaredProductInstalledCause.MissingSpareIsIt, DeclaredProductInstalledCause.MissingSparePackageCodeUnread,
            out candidatePackageCode);

    /// <summary>
    /// Whether the candidate at <paramref name="candidatePath"/> is, or could be, the package of an
    /// ordinary installation whose cached package did not say what it declares, by the package code
    /// that installation records (<see cref="InstallationLinks.RecordedPackageCodes"/>,
    /// <see cref="KeptByItsPackageCode"/>), or the lost cached package of an installation its sources
    /// release or that has no package to open and no <c>InstallProperties</c> key, by the package code
    /// that one records (<see cref="LinksOf"/>, <see cref="DeclarationAnswer.UndeclaredPackageCodes"/>),
    /// and the cause it is kept for if so:
    /// <see cref="DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt"/> where it carries one,
    /// <see cref="DeclaredProductInstalledCause.UndeclaredPackageCodeUnread"/> where its own package
    /// code does not read, unless it has no Revision Number, and
    /// <see cref="DeclaredProductInstalledCause.None"/> otherwise. The
    /// candidate's package code is read only where there is such an installation.
    /// </summary>
    private DeclaredProductInstalledCause AsAnUndeclaredPackage(
        string candidatePath, IReadOnlyList<string>? recordedPackageCodes, out string? candidatePackageCode) =>
        CarriesOneOf(
            candidatePath, recordedPackageCodes,
            DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt,
            DeclaredProductInstalledCause.UndeclaredPackageCodeUnread,
            out candidatePackageCode);

    /// <summary>
    /// <paramref name="isIt"/> where the candidate's own package code
    /// (<see cref="IPackageIdentityReader.PackageCodeOf"/>) is one of <paramref name="packageCodes"/>,
    /// <paramref name="unread"/> where there are any and it does not read, unless the candidate has
    /// no Revision Number (<see cref="IPackageIdentityReader.HoldsNoRevisionNumber"/>), and
    /// <see cref="DeclaredProductInstalledCause.None"/> otherwise, the candidate's package code
    /// not being read where there are none.
    /// </summary>
    private DeclaredProductInstalledCause CarriesOneOf(
        string candidatePath,
        IReadOnlyList<string>? packageCodes,
        DeclaredProductInstalledCause isIt,
        DeclaredProductInstalledCause unread,
        out string? candidatePackageCode)
    {
        candidatePackageCode = null;
        if (packageCodes is not { Count: > 0 }) return DeclaredProductInstalledCause.None;

        // A file whose own package code does not read could carry the one recorded, and is kept,
        // unless it has no Revision Number, the summary property a package carries its package
        // code in. Such a file carries no package code, so it is not the package any installation
        // records (IPackageIdentityReader.HoldsNoRevisionNumber). It goes on to the comparisons
        // every other candidate is put to, and is kept where it opens as a package an
        // installation has at its sources.
        if (_identityReader.PackageCodeOf(candidatePath) is not { } read)
            return _identityReader.HoldsNoRevisionNumber(candidatePath) ? DeclaredProductInstalledCause.None : unread;
        candidatePackageCode = read;
        return packageCodes.Contains(read, StringComparer.Ordinal)
            ? isIt
            : DeclaredProductInstalledCause.None;
    }

    /// <summary>
    /// The identity of every package opened by an installation the caller listed and could not
    /// rule out as a second copy of a program
    /// (<see cref="ListedInstallation.SecondCopyNotRuledOut"/>): the cached package each
    /// records, and the original package at each folder its sources name, a package compared by
    /// name being left for each candidate whose name it could be
    /// (<see cref="OpenedPackages.ByName"/>); with them, the packages the sources name of each
    /// installation recording no cached package whose record does not show an ordinary
    /// installation, and of each ordinary one whose recorded package code does not read as a
    /// GUID both ways, read for the pass's links (<see cref="InstallationLinks.Opened"/>).
    /// Those alone where no such installation is listed, and null where any package read here
    /// cannot be seen. Read once per pass, the first time a candidate the answer lets through
    /// is put to them, and kept for every candidate after it.
    ///
    /// NULL IS THE ANSWER THAT KEEPS EVERY CANDIDATE, and every way such an
    /// installation's packages can fail to be seen reaches it: a <c>LocalPackage</c> read
    /// that failed, a value that names nothing, names a folder, will not open to an
    /// identity, or names a file that yields no product code; any source
    /// <see cref="AddSourcePackages"/> cannot rule out, another account's per-user-unmanaged
    /// context among them, an installation recording no cached package being judged by its
    /// sources alone unless it has no package to open at all (<see cref="OpensNoPackage"/>),
    /// and only where its <c>InstallProperties</c> key records none as well; and a check built
    /// without its file readers, having no way to look. One such installation is enough,
    /// because any candidate could be the package it opens.
    ///
    /// EACH INSTALLATION IS READ BY THE CODE IT IS REGISTERED UNDER, in its own account
    /// and context, and its cached package is not required to declare that code.
    ///
    /// <paramref name="givenUp"/> is the root whose give-up refused the read that made it
    /// null (<see cref="ReadSourcePackage"/>), kept for the pass with the answer, and null
    /// otherwise.
    ///
    /// Each installation read is counted in the pass's census, the one that makes it null by
    /// the step that stopped it (<see cref="CensusTally.SecondCopyRead"/>).
    /// </summary>
    private OpenedPackages? PackagesSecondCopiesOpen(
        PassAnswers pass, InstallationLinks links, Func<string, bool?>? namesAFileInInstallerFolder, out string? givenUp)
    {
        if (pass.SecondCopiesRead)
        {
            givenUp = pass.SecondCopiesGivenUp;
            return pass.SecondCopies;
        }

        givenUp = null;
        List<FileIdentity>? identities = [.. links.Opened.Identities];
        List<PackageByName> byName = [.. links.Opened.ByName];
        List<FileIdentity> cached = [.. links.Opened.Cached];
        foreach (var installation in pass.Installations)
        {
            pass.CancellationToken.ThrowIfCancellationRequested();
            if (!installation.SecondCopyNotRuledOut) continue;

            var seen = AddSecondCopyPackages(
                installation, pass, namesAFileInInstallerFolder, identities, byName, cached, out givenUp, out var reading);
            pass.Census.SecondCopyRead(reading, (MsiInstallContext)installation.Context);
            if (!seen)
            {
                identities = null;
                break;
            }
        }

        pass.SecondCopies = identities is null ? null : new OpenedPackages(identities, byName, cached);
        pass.SecondCopiesGivenUp = givenUp;
        pass.SecondCopiesRead = true;
        return pass.SecondCopies;
    }

    /// <summary>
    /// Adds to <paramref name="opened"/> the identity of the cached package one
    /// installation records, and to <paramref name="cached"/> as well, and of the package at
    /// each folder its sources name, and answers false where any of them cannot be seen. A
    /// package compared by name goes into <paramref name="byName"/> instead
    /// (<see cref="AddSourcePackages"/>, <see cref="PackageByName"/>).
    /// The cached package has to be a file that is there, that identifies, and that
    /// yields a product code: a value naming anything else shows nothing about which
    /// package the installation opens. An installation that records none adds the packages
    /// its sources name, where its <c>InstallProperties</c> key records none as well, and
    /// nothing where it has no package to open at all (<see cref="OpensNoPackage"/>). One whose package
    /// code is no GUID adds its package names alone (<see cref="HoldsByNameForItsPackageCode"/>).
    /// <paramref name="givenUp"/> is as <see cref="AddSourcePackages"/> gives it, or, where the
    /// installation records no cached package and its sources give no root, the root given up
    /// for the folder it was installed from (<see cref="OpensNoPackage"/>), and
    /// <paramref name="reading"/> says which step answered false, or
    /// <see cref="SecondCopyReading.Seen"/>.
    /// </summary>
    private bool AddSecondCopyPackages(
        ListedInstallation installation,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        List<FileIdentity> cached,
        out string? givenUp,
        out SecondCopyReading reading)
    {
        givenUp = null;
        reading = SecondCopyReading.NoReaders;
        if (_fileIdentities is null || _fileSystem is null) return false;

        var context = (MsiInstallContext)installation.Context;
        var read = InstallerQueryService.ReadProductProperty(
            _msi, installation.ProductCode, installation.UserSid, context, MsiInstallProperty.LocalPackage, pass.Restarts);
        reading = SecondCopyReading.PathUnreadable;
        if (read.Unreadable) return false;

        // An installation recording no cached package opens what its sources name, read once its
        // InstallProperties key shows it records none as well, and nothing where it has no
        // package to open at all (OpensNoPackage). One whose InstallSource keeps the file has no
        // source list, and none is read; where the folder's root is given up, that root is the one
        // the file counts towards.
        var path = read.Value.TrimEnd('\0');
        if (path.Length == 0)
        {
            if (HoldsByNameForItsPackageCode(
                    installation.ProductCode, installation.UserSid, context, pass, byName))
            {
                reading = SecondCopyReading.Seen;
                return true;
            }

            if (OpensNoPackage(installation.ProductCode, installation.UserSid, context, pass, out var noPackage))
            {
                reading = SecondCopyReading.Seen;
                return true;
            }

            if (noPackage.Answer == NoPackageAnswer.InstallSourceNotRuledOut)
            {
                givenUp = noPackage.GivenUp;
                reading = givenUp is null ? SecondCopyReading.SourceNotRuledOut : SecondCopyReading.SourcesGivenUp;
                return false;
            }

            var seen = AddSourcePackages(installation.ProductCode, installation.UserSid, context, noneRecorded: true,
                pass, namesAFileInInstallerFolder, opened, byName, out givenUp, out var noneRefusal, out _);
            reading = SecondCopyReadingOf(noneRefusal);
            return seen;
        }

        // File.Exists is false for a folder and for a path that will not parse, and the
        // identity read below opens folders too, so this is what keeps a value naming a
        // folder from standing in for a package.
        reading = SecondCopyReading.NotThere;
        if (!_fileSystem.File.Exists(path)) return false;

        reading = SecondCopyReading.WouldNotIdentify;
        if (_fileIdentities.ReadOutcome(path, out var recorded) != FileIdentityRead.Read) return false;

        var declared = _identityReader.Read(path, isPatch: false, out _, out var refusal);
        reading = declared is null && refusal == PackageReadRefusal.WouldNotRead
            ? SecondCopyReading.WouldNotRead
            : SecondCopyReading.NoProductCode;
        if (declared is null || declared.Value.IsPatch || declared.Value.Code.Length == 0) return false;

        opened.Add(recorded);
        cached.Add(recorded);

        var sourcesSeen = AddSourcePackages(installation.ProductCode, installation.UserSid, context, noneRecorded: false,
            pass, namesAFileInInstallerFolder, opened, byName, out givenUp, out var sourceRefusal, out _);
        reading = SecondCopyReadingOf(sourceRefusal);
        return sourcesSeen;
    }

    /// <summary>
    /// The step <see cref="AddSecondCopyPackages"/> counts one installation under where
    /// <see cref="AddSourcePackages"/> answered <paramref name="refusal"/> for it:
    /// <see cref="SecondCopyReading.NoneRecorded"/> where its <c>InstallProperties</c> key does not
    /// show it records no cached package, and otherwise the kind of source check that refused.
    /// </summary>
    private static SecondCopyReading SecondCopyReadingOf(SourceRefusal refusal) => refusal switch
    {
        SourceRefusal.None => SecondCopyReading.Seen,
        SourceRefusal.CachedPackageNotRuledOut => SecondCopyReading.NoneRecorded,
        SourceRefusal.PerUserUnmanaged => SecondCopyReading.PerUserUnmanaged,
        SourceRefusal.GivenUp => SecondCopyReading.SourcesGivenUp,
        _ => SecondCopyReading.SourceNotRuledOut,
    };

    /// <summary>
    /// Every installation the caller listed that is registered under a code other than
    /// the one its cached package declares, keyed by the declared code; whether an
    /// installation whose cached package did not say what it declares is not shown by its
    /// own record to be an ordinary installation nor shown to open no package, nor, where it
    /// records no cached package, shown by its <c>InstallProperties</c> key to record none as
    /// well and to open nothing but packages that can all be seen;
    /// and those packages. Each installation is counted in the pass's census by what its
    /// cached package gave, whether it opens no package, what its record showed, and, for
    /// one recording no cached package, what its sources showed (<see cref="CensusTally"/>).
    /// Read once per pass, the first time it is needed.
    ///
    /// EVERY CONTEXT IS READ, AND A FAILED READ KEEPS UNLESS THE RECORD RULES IT OUT. A
    /// link only ever adds an installation to the ones a candidate is compared with, so
    /// it can keep a file and never offer one. Where an installation's cached package
    /// does not say what it declares, nothing links it to any candidate by product code, so
    /// that installation keeps every file unless its own record shows it to be an ordinary
    /// installation (<see cref="WhatItsOwnRecordShows"/>), or it records no cached package and
    /// either a package code that is no GUID (<see cref="HoldsByNameForItsPackageCode"/>) or nothing
    /// Windows Installer could open for it (<see cref="OpensNoPackage"/>):
    /// <see cref="Settle"/> then gives every candidate the answer would let through
    /// <see cref="DeclaredProductOutcome.SecondCopyUnestablished"/>.
    ///
    /// AN ORDINARY ONE IS LINKED BY THE PACKAGE CODE IT RECORDS instead, and a candidate
    /// carrying that code is kept (<see cref="KeptByItsPackageCode"/>,
    /// <see cref="AsAnUndeclaredPackage"/>) and, where the API and the product key give two
    /// different package codes, by both. Where either gives none, its sources are read and,
    /// where they cannot be ruled out either, it keeps every file as above.
    ///
    /// AN INSTALLATION RECORDING NO CACHED PACKAGE OPENS WHAT ITS SOURCES NAME, unless its package
    /// code is no GUID, when only its package names are held and every candidate that could carry one is
    /// kept (<see cref="HoldsByNameForItsPackageCode"/>). Otherwise, where it has a
    /// package to open and its record does not show an ordinary installation, its sources are
    /// read, once its <c>InstallProperties</c> key shows it records none as well
    /// (<see cref="AddSourcePackages"/>). Where every package they name can be seen, the
    /// installation keeps no file, and every candidate the answer would let through is
    /// compared by identity with those packages instead (<see cref="PackagesSecondCopiesOpen"/>);
    /// where one cannot, or the key does not show it, it keeps every file as above. It is
    /// counted by the first of these that kept it: Windows Installer answering the question of
    /// its package name otherwise, the registry disagreeing with Windows Installer, its
    /// <c>InstallProperties</c> key among them, and its sources (<see cref="CensusTally.NoneRecordedKept"/>).
    ///
    /// ONE ITS SOURCES RELEASE, AND ONE WITH NO PACKAGE TO OPEN AT ALL AND NO
    /// <c>InstallProperties</c> KEY, ARE LINKED BY THE PACKAGE CODE THEIR RECORD HOLDS as well
    /// (<see cref="AddRecordedPackageCodes"/>): a candidate carrying it can be the installation's
    /// lost cached package, and is kept (<see cref="AsAnUndeclaredPackage"/>). Where a package code
    /// the second records does not read, nothing says which file that is, and it keeps every file
    /// as an ordinary one whose code does not read does (<see cref="SettlesByItsPackageCode"/>).
    ///
    /// ONE ITS SOURCES RELEASE WITH NO PACKAGE CODE THAT READS, AND NO PACKAGE AT THEM OR ONE THERE
    /// NOT SHOWN TO BE ITS OWN (<see cref="SourcesHoldOnlyItsOwnPackage"/>), IS LINKED BY ITS
    /// PRODUCT CODE instead, where nothing in its record can have changed that code
    /// (<see cref="NothingCanHaveChangedItsProductCode"/>): a candidate declaring it can be its lost
    /// cached package, and is kept (<see cref="InstallationLinks.LostCopies"/>). Where
    /// something can, or a read of it fails, it keeps every file as above, counted apart
    /// (<see cref="CensusTally.KeptForProductCodeThatMayDiffer"/>).
    ///
    /// A FILE KEPT HERE COUNTS TOWARDS A DRIVE OR SHARE GIVEN UP ONLY WHERE THAT IS ALL THAT KEPT
    /// IT: where every installation keeping every file does so because a read of its sources was
    /// refused for a root given up for the pass, the first such root, and otherwise none
    /// (<see cref="InstallationLinks.GivenUp"/>).
    ///
    /// The codes are compared as GUIDs, because the reader canonicalises the declared
    /// code and the listed code is in whatever spelling the caller's enumeration gave.
    /// Compared as text, an ordinary installation listed in lower case would be linked
    /// to its own code.
    /// </summary>
    private InstallationLinks LinksOf(
        PassAnswers pass, Func<string, bool?>? namesAFileInInstallerFolder, Action<Exception, string>? recordRefusal)
    {
        if (pass.Links is { } read) return read;

        var byDeclaredCode =
            new Dictionary<string, List<(string RegisteredCode, string? Sid, MsiInstallContext Context)>>(
                StringComparer.Ordinal);
        List<FileIdentity> opened = [];
        List<PackageByName> byName = [];
        List<string>? recordedPackageCodes = null;
        List<string>? recordLessPackageCodes = null;
        List<LostCopy>? lostCopies = null;
        string? unread = null;
        string? ordinaryUnread = null;
        var noneToOpenUnread = false;
        string? givenUp = null;
        var keptOtherwise = false;

        // Adds the package codes one installation records to those every candidate is put to,
        // and to those of installations with no InstallProperties key where it has none.
        void MergeRecordedCodes(List<string> added, bool recordLess)
        {
            foreach (var added1 in added)
            {
                if (!recordedPackageCodes!.Contains(added1, StringComparer.Ordinal)) recordedPackageCodes.Add(added1);
                if (recordLess && !(recordLessPackageCodes ??= []).Contains(added1, StringComparer.Ordinal))
                    recordLessPackageCodes.Add(added1);
            }
        }

        foreach (var installation in pass.Installations)
        {
            pass.CancellationToken.ThrowIfCancellationRequested();

            var context = (MsiInstallContext)installation.Context;
            var declared = CodeTheCachedPackageDeclares(
                installation.ProductCode, installation.UserSid, context, pass.Restarts, out var reading, out var detail);
            if (declared is null)
            {
                // Before anything reads its sources: none of them can name a package for it.
                if (reading == CachedPackageReading.NoneRecorded
                    && HoldsByNameForItsPackageCode(
                        installation.ProductCode, installation.UserSid, context, pass, byName))
                {
                    pass.Census.HeldByNameForUnreadablePackageCode();
                    continue;
                }

                var noPackage = reading == CachedPackageReading.NoneRecorded
                    ? NoPackageReadingOf(installation.ProductCode, installation.UserSid, context, pass)
                    : default(NoPackageReading?);
                if (noPackage is { Answer: NoPackageAnswer.OpensNone } none)
                {
                    pass.Census.OpensNoPackage();
                    recordedPackageCodes ??= [];
                    var settledBy = new List<string>();
                    var settles = SettlesByItsPackageCode(
                        installation.ProductCode, installation.UserSid, context, none, pass, settledBy);
                    MergeRecordedCodes(settledBy, none.NoInstallProperties);

                    if (!settles)
                    {
                        pass.Census.OrdinaryPackageCodeNotRuledOut();
                        noneToOpenUnread = true;
                        keptOtherwise = true;
                    }

                    continue;
                }

                var record = WhatItsOwnRecordShows(
                    installation.ProductCode, installation.UserSid, context, pass.Restarts, out var shape);
                List<string>? ordinaryCodes = null;
                if (record != RecordReading.Ordinary)
                {
                    if (noPackage is { } found)
                    {
                        // One whose InstallSource keeps the file has no source list, and none is read.
                        // One its sources release keeps a file carrying the package code its record
                        // holds, its lost cached package, where that code reads.
                        string? sourceGivenUp = null;
                        var refusal = SourceRefusal.None;
                        var itsOwnSources = false;
                        List<FileIdentity> itsPackages = [];
                        List<string> itsPackagePaths = [];
                        List<PackageByName> itsByName = [];
                        if (found.Answer != NoPackageAnswer.InstallSourceNotRuledOut
                            && AddSourcePackages(installation.ProductCode, installation.UserSid, context,
                                noneRecorded: true, pass, namesAFileInInstallerFolder, itsPackages, itsByName,
                                out sourceGivenUp, out refusal, out itsOwnSources, itsPackagePaths))
                        {
                            var releasedBy = new List<string>();
                            var codeRead = AddRecordedPackageCodes(
                                installation.ProductCode, installation.UserSid, context, pass, releasedBy);

                            // ITS LOST CACHED COPY IS NEEDED WHERE NOTHING ELSE IS LEFT. Renamed to
                            // the package name and run with a reinstall, a copy of the program's
                            // package repairs it, whatever package code it carries. Where the record
                            // holds a package code, a copy carrying it is kept by that code
                            // (AsAnUndeclaredPackage). Where every package at its sources declares its
                            // product code (SourcesHoldOnlyItsOwnPackage), a copy carrying the package
                            // code of one of them is that same package, which every route Windows
                            // Installer takes to the sources opens by itself, and the copy is a spare;
                            // a copy carrying any other package code, or one that does not read, is
                            // kept by the product code it declares. Otherwise the copy is known only by
                            // that product code, and it is the installation's own only where nothing in
                            // its record can have changed it (NothingCanHaveChangedItsProductCode).
                            // Where something can, or a read of it fails, nothing tells which file the
                            // copy is, and every installation package is kept.
                            if (!codeRead)
                            {
                                var atSources = new List<string>();
                                var ownAtSources = SourcesHoldOnlyItsOwnPackage(
                                    installation.ProductCode, itsPackagePaths, pass, atSources);
                                if (!ownAtSources) atSources.Clear();
                                if (!ownAtSources
                                    && !NothingCanHaveChangedItsProductCode(
                                        installation.ProductCode, installation.UserSid, context, pass))
                                {
                                    pass.Census.KeptForProductCodeThatMayDiffer();
                                    keptOtherwise = true;
                                    unread ??= ProductCodeMayDifferDetail;
                                    pass.Census.Undeclared(reading, record, context, shape);
                                    continue;
                                }

                                (lostCopies ??= []).Add(new LostCopy(installation.ProductCode, atSources));
                                pass.Census.HeldByProductCodeForLostCopy();
                            }

                            opened.AddRange(itsPackages);
                            byName.AddRange(itsByName);
                            recordedPackageCodes ??= [];
                            MergeRecordedCodes(releasedBy, recordLess: false);
                            pass.Census.ReleasedBySources();
                            if (itsByName.Exists(package => package.ForSourceNotCompared))
                                pass.Census.HeldByNameForForm();
                            continue;
                        }

                        var keptBy = refusal == SourceRefusal.CachedPackageNotRuledOut
                            && found.Answer is NoPackageAnswer.ListAnswered or NoPackageAnswer.NotAsked
                                ? found with { Answer = NoPackageAnswer.RegistryDisagrees }
                                : found;
                        detail = WhyItsSourcesKeep(keptBy);
                        pass.Census.NoneRecordedKept(keptBy.Answer, refusal, itsOwnSources);
                        var keptFor = sourceGivenUp ?? keptBy.GivenUp;
                        if (keptFor is null) keptOtherwise = true;
                        else givenUp ??= keptFor;
                    }
                    else
                    {
                        keptOtherwise = true;
                    }

                    unread ??= detail;
                }
                else if (reading != CachedPackageReading.NoReaders
                         && !KeptByItsPackageCode(installation.ProductCode, installation.UserSid, context,
                             noneRecorded: reading == CachedPackageReading.NoneRecorded,
                             pass, namesAFileInInstallerFolder, ordinaryCodes = [], opened, byName,
                             out var ordinaryGivenUp, out var ordinaryRefusal))
                {
                    pass.Census.OrdinaryPackageCodeNotRuledOut();
                    ordinaryUnread ??= detail + "; the package code its record holds did not read as a GUID both "
                        + "through Windows Installer and from the registry, and its sources were not ruled out ("
                        + ordinaryRefusal + ")";
                    if (ordinaryGivenUp is null) keptOtherwise = true;
                    else givenUp ??= ordinaryGivenUp;
                }

                if (ordinaryCodes is not null)
                {
                    recordedPackageCodes ??= [];
                    MergeRecordedCodes(ordinaryCodes, recordLess: false);
                }

                pass.Census.Undeclared(reading, record, context, shape);
                continue;
            }

            pass.Census.Declared();
            if (SameCode(declared, installation.ProductCode)) continue;

            if (!byDeclaredCode.TryGetValue(declared, out var linked))
                byDeclaredCode[declared] = linked = new();
            linked.Add((installation.ProductCode, installation.UserSid, context));
        }

        // Once for the pass: one installation keeps every installation package, and the
        // log says why once.
        if (unread is not null)
            recordRefusal?.Invoke(
                new InvalidOperationException(
                    "A program's cached package did not yield the product code it declares, and its own "
                    + "record did not show it to be an ordinary installation, so every installation package "
                    + "is left alone. Detail: " + unread + "."),
                LinksCause + unread);

        if (ordinaryUnread is not null)
            recordRefusal?.Invoke(
                new InvalidOperationException(
                    "A program's cached package did not yield the product code it declares, and the package "
                    + "code its record holds did not read as a GUID both through Windows Installer and from the "
                    + "registry, nor could its sources be ruled out, so every installation package is left "
                    + "alone. Detail: " + ordinaryUnread + "."),
                OrdinaryLinksCause + ordinaryUnread);

        if (noneToOpenUnread)
            recordRefusal?.Invoke(
                new InvalidOperationException(
                    "A program records no cached package and has no source list and no InstallProperties key, "
                    + "and the package code its record holds did not read as a GUID both through Windows "
                    + "Installer and from the registry, so every installation package is left alone."),
                NoPackageToOpenLinksCause + NoPackageToOpenDetail);

        var keepsEvery = unread is not null || ordinaryUnread is not null || noneToOpenUnread;
        return pass.Links = new InstallationLinks(
            byDeclaredCode,
            keepsEvery,
            new OpenedPackages(opened, byName, []),
            keepsEvery && !keptOtherwise ? givenUp : null,
            recordedPackageCodes,
            recordLessPackageCodes,
            lostCopies);
    }

    /// <summary>
    /// For an ordinary installation whose cached package did not say what product it declares
    /// (<see cref="LinksOf"/>), adds to <paramref name="packageCodes"/> the package code its
    /// record holds (<see cref="RecordedPackageCode"/>), or both where the API and the product key
    /// give two different codes (<see cref="BothPackageCodesItsRecordHolds"/>), or, where either
    /// gives none, adds to <paramref name="opened"/> and <paramref name="byName"/> the packages its
    /// sources name (<see cref="AddSourcePackages"/>). False, which keeps every installation
    /// package, where neither settles, with <paramref name="refusal"/> what refused the sources
    /// and <paramref name="givenUp"/> the root given up where they stopped at one.
    ///
    /// WHY THE PACKAGE CODE IS ENOUGH. The installation can be one made from a copy of a package
    /// in the Installer folder through a transform that gave it a new product code, so its own
    /// product code is not the one the copy declares and no other step ties the two together.
    /// Where its cached package is gone, a repair needs a package carrying the package code its
    /// record holds, whatever product that package declares, and that copy is the one that puts
    /// the installation right. Where its cached package is there, nothing is needed from the
    /// folder. So the package code is asked whether or not the cached package can be seen, and
    /// a candidate carrying it is kept (<see cref="AsAnUndeclaredPackage"/>).
    /// </summary>
    private bool KeptByItsPackageCode(
        string code,
        string? sid,
        MsiInstallContext context,
        bool noneRecorded,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        List<string> packageCodes,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        out string? givenUp,
        out SourceRefusal refusal)
    {
        givenUp = null;
        refusal = SourceRefusal.None;

        // Where the record gives a package code, or two, the sources are not read
        // (AddRecordedPackageCodes); where it gives none, they are.
        if (AddRecordedPackageCodes(code, sid, context, pass, packageCodes)) return true;

        // A false answer keeps every installation package, so what a refused read added here is
        // never compared.
        return AddSourcePackages(code, sid, context, noneRecorded, pass, namesAFileInInstallerFolder,
            opened, byName, out givenUp, out refusal, out _);
    }

    /// <summary>
    /// The detail the log gives for an installation that records no cached package and keeps
    /// every installation package, its sources not ruled out: what <paramref name="reading"/>
    /// shows kept it.
    /// </summary>
    private static string WhyItsSourcesKeep(NoPackageReading reading) => reading.Answer switch
    {
        NoPackageAnswer.OtherAnswer =>
            "the installation records no cached package, and Windows Installer answered "
            + reading.Error.ToString(CultureInfo.InvariantCulture)
            + " when asked its source list's package name",
        NoPackageAnswer.RegistryDisagrees =>
            "the installation records no cached package, and the registry does not agree: it holds a cached "
            + "package for the installation, or a source list where Windows Installer answers that it has none, "
            + "or a key would not read",
        NoPackageAnswer.InstallSourceNotRuledOut =>
            "the installation records no cached package and has no source list, and the folder it was installed "
            + "from could not be ruled out as the Installer folder",
        _ => "the installation records no cached package, and a source it names could not be ruled out",
    };

    /// <summary>
    /// What Windows answers, to this process, of the record one installation keeps of
    /// itself. <see cref="RecordReading.Ordinary"/> where its <c>PackageCode</c> reads as a
    /// value and its <c>InstanceType</c> reads as an ordinary installation, through the
    /// classification the scan's own reading uses
    /// (<see cref="InstallerQueryService.ReadInstanceType"/>), and otherwise the first of
    /// those two that did not. Both are read by the code the installation is registered
    /// under, in its account and context.
    ///
    /// A PER-USER UNMANAGED INSTALLATION HAS TO BELONG TO THE ACCOUNT THIS PROCESS RUNS AS.
    /// Such an installation keeps these properties in its own account's hive, and asked
    /// about another account's installation, an answer need not come from that account's
    /// record. So for it the installation's account is compared with
    /// <see cref="IRunningAccount.Sid"/>, without regard to case, and any other account, or
    /// no account, is <see cref="RecordReading.AnotherAccount"/> with nothing read. A
    /// per-machine installation's record is the machine's, and a per-user managed
    /// installation's is the machine's <c>Installer\Managed\{account}</c> key, which Windows
    /// Installer answers these properties from for whichever account asks, the owner's hive
    /// loaded or not; no account is compared for either, and neither is read under the local
    /// system's account (<see cref="ReadsItsOwnRecord"/>).
    ///
    /// <c>PACKAGECODE</c> IS WHAT SHOWS THE RECORD ANSWERED. A product installed from a package
    /// has a package code. The returns <see cref="InstallerQueryService.ReadProductProperty"/>
    /// reads as benign give an empty value, so an <c>InstanceType</c> that reads as
    /// ordinary looks the same whether the record carries no such value or did not answer
    /// at all. A <c>PackageCode</c> that comes back as a value tells the two apart.
    /// </summary>
    private RecordReading WhatItsOwnRecordShows(
        string code, string? sid, MsiInstallContext context, WalkRestarts restarts, out PackageCodeShape shape)
    {
        shape = PackageCodeShape.Empty;
        if (!ReadsItsOwnRecord(sid, context)) return RecordReading.AnotherAccount;

        var packageCode = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.PackageCode, restarts);
        if (packageCode.Unreadable || packageCode.Value.TrimEnd('\0').Length == 0)
        {
            shape = !packageCode.Unreadable ? PackageCodeShape.Empty
                : packageCode.Error == MsiError.BadConfiguration ? PackageCodeShape.Error1610
                : PackageCodeShape.OtherError;
            return RecordReading.PackageCodeUnanswered;
        }

        return InstallerQueryService.ReadInstanceType(_msi, code, sid, context, restarts)
            == InstallerQueryService.InstanceReading.Ordinary
            ? RecordReading.Ordinary
            : RecordReading.InstanceTypeNotOrdinary;
    }

    /// <summary>
    /// Whether an answer about one installation's own record can be taken as that record's.
    /// True per machine. Per user, only under an account that is not the local system's:
    /// managed, whose record is the machine's <c>Installer\Managed\{account}</c> key
    /// (<see cref="ProductKeyPath"/>); unmanaged, only where the installation's account is the
    /// account this process runs as (<see cref="IRunningAccount.Sid"/>), compared without regard
    /// to case. A check built without the running account answers false for every per-user
    /// unmanaged installation.
    ///
    /// NEVER UNDER THE LOCAL SYSTEM'S ACCOUNT, WHICHEVER ACCOUNT RUNS. Windows Installer's
    /// walk of programs refuses both per-user contexts under S-1-5-18 and lists no installation
    /// there, asked by an administrator or by the local system itself, so nothing shows that an
    /// answer about such an installation is its record's. The account comparison below is not
    /// enough on its own here: a scan run as the local system would pass it.
    /// </summary>
    private bool ReadsItsOwnRecord(string? sid, MsiInstallContext context) =>
        context == MsiInstallContext.Machine
        || (context is MsiInstallContext.UserManaged or MsiInstallContext.UserUnmanaged
            && sid is not null
            && !string.Equals(sid, InstallerQueryService.LocalSystemAccount, StringComparison.OrdinalIgnoreCase)
            && ((context == MsiInstallContext.UserManaged && InstallerQueryService.IsAccount(sid))
                || (_runningAccount?.Sid is { } account
                    && string.Equals(sid, account, StringComparison.OrdinalIgnoreCase))));

    /// <summary>
    /// Whether Windows Installer has no package to open for one installation that records
    /// no cached package: whether it has no source list either, by the API's answer and by
    /// the registry alike, and no <c>InstallProperties</c> key, or one recording no cached
    /// package and no folder it was installed from that could be the Installer folder. Asked
    /// only where the installation's <c>LocalPackage</c> has already read as none. An
    /// installation for which this answers false can open only what its sources name, and is
    /// judged by them where its <c>InstallProperties</c> key records no cached package either
    /// (<see cref="AddSourcePackages"/>).
    ///
    /// WINDOWS INSTALLER OPENS A PRODUCT'S PACKAGE IN TWO WAYS ONLY: the cached copy its
    /// <c>LocalPackage</c> names, and the file named by its package name in a folder on its
    /// source list. An installation with neither opens no file in the Installer folder, so
    /// it is no reason to keep one. An installation's <c>InstallProperties</c> key can record
    /// its <c>InstallSource</c>, the folder it was installed from, which the check compares
    /// with the folders on the source list wherever it reads them
    /// (<see cref="AddSourcePackages"/>). With no source list there is no package name to look
    /// for in it, so the folder itself is asked whether it is the Installer folder, and a folder
    /// that could be answers false here.
    ///
    /// TRUE ONLY WHERE ALL OF THESE HOLD, and anything short of them answers false
    /// (<see cref="NoPackageReadingOf"/> says which):
    /// - the installation is per machine, with no account;
    /// - <c>MsiSourceListGetInfo</c> answers <see cref="MsiError.BadConfiguration"/> for its
    ///   package name, and no other return;
    /// - its <c>SourceList</c> key (<see cref="SourceListKeyPath"/>) is absent, and its
    ///   <c>InstallProperties</c> key (<see cref="InstallPropertiesKeyPath"/>) is absent or
    ///   records no cached package (<see cref="RecordsNoCachedPackage"/>), a key that will not
    ///   read answering false;
    /// - <c>S-1-5-18</c> keeps no source list for its own per-user installation of the code
    ///   (<see cref="SystemKeepsNoOwnPerUserList"/>), whose record the per-machine one shares;
    /// - where that key is there, its <c>InstallSource</c>, read through the API and from the key
    ///   alike (<see cref="InstallSourceIn"/>), is none or a web address, or names a folder shown
    ///   not to be the Installer folder itself, on a local drive as on any other root
    ///   (<see cref="IsNotTheInstallerFolder"/>).
    /// The API is asked first, so a registry read is made only for an installation whose
    /// source list the API has already answered for. A check built without its registry
    /// reader answers false for every installation, and so does one without the test for the
    /// Installer folder for an installation whose <c>InstallProperties</c> key is there.
    ///
    /// THE FOLDER IS ASKED ABOUT UNDER THE RULES A SOURCE FOLDER'S PACKAGE IS READ UNDER, waited
    /// for up to <see cref="SourceFolderTimeLimit"/> and refused under a root given up for the
    /// pass (<see cref="ReadUnderRoot"/>), and its answer is kept for the pass. No file inside it
    /// is opened. <paramref name="reading"/> says what was found, its
    /// <see cref="NoPackageReading.GivenUp"/> naming the root where such a refusal answered false.
    ///
    /// AN ANSWER FINDING A PACKAGE TO OPEN STANDS FOR THE PASS, AND ONE FINDING NONE IS ASKED AGAIN
    /// AT THE NEXT CALL (<see cref="PassAnswers.OpensNoPackageOf"/>), the folder's own answer being
    /// taken from the pass. Once any step finds a package to open for an
    /// installation, whatever the case of the code's letters, every later step of the pass takes
    /// that answer, and the root it names, without asking. <see cref="LinksOf"/> and
    /// <see cref="PackagesSecondCopiesOpen"/> each reach their conclusion once in a pass, and
    /// <see cref="PackagesOpenedBy"/> once for each declared code, and every later candidate takes
    /// that conclusion without a further call. A source list that appears while the pass runs is
    /// found by the next step that asks, and that step reads the sources it names.
    /// </summary>
    private bool OpensNoPackage(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, out NoPackageReading reading)
    {
        reading = NoPackageReadingOf(code, sid, context, pass);
        return reading.Answer == NoPackageAnswer.OpensNone;
    }

    /// <summary>
    /// What <see cref="OpensNoPackage"/> finds for one installation that records no cached
    /// package: <see cref="NoPackageAnswer.OpensNone"/> where it answers true, and otherwise
    /// the first of its conditions that does not hold.
    /// </summary>
    private NoPackageReading NoPackageReadingOf(string code, string? sid, MsiInstallContext context, PassAnswers pass)
    {
        if (context != MsiInstallContext.Machine || sid is not null || _registry is null)
            return new NoPackageReading(NoPackageAnswer.NotAsked);

        return pass.OpensNoPackageOf(
            code, sid, context, () => AsksAndFindsNoPackage(code, sid, context, pass, _registry));
    }

    /// <summary>The questions <see cref="OpensNoPackage"/> puts, for one installation it has not yet asked about.</summary>
    private NoPackageReading AsksAndFindsNoPackage(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, IRegistryReader registry)
    {
        uint length = 0;
        var answered = _msi.GetSourceListInfo(code, sid, context, MsiSourceListOptions.Product,
            MsiInstallProperty.PackageName, null, ref length);
        if (answered is MsiError.Success or MsiError.MoreData)
            return new NoPackageReading(NoPackageAnswer.ListAnswered, answered);
        if (answered != MsiError.BadConfiguration)
            return new NoPackageReading(NoPackageAnswer.OtherAnswer, answered);

        if (InstallPropertiesKeyPath(code, sid, context) is not { } properties
            || SourceListKeyPath(code, sid, context) is not { } listKey)
            return new NoPackageReading(NoPackageAnswer.RegistryDisagrees, answered);

        var key = registry.LocalMachineValues(properties, pass.CancellationToken);
        if (!RecordsNoCachedPackage(key) || ValuesOf(registry, listKey, pass.CancellationToken).Presence != RegistryKeyPresence.Absent
            || !SystemKeepsNoOwnPerUserList(code, pass))
            return new NoPackageReading(NoPackageAnswer.RegistryDisagrees, answered);

        if (key.Presence == RegistryKeyPresence.Absent)
            return new NoPackageReading(NoPackageAnswer.OpensNone, answered, NoInstallProperties: true);

        // The key is there and records no cached package, and its InstallSource is read from this
        // same reading of it. An InstallSource that is none, or a web address, names no folder on
        // this PC. A folder is asked whether it is the Installer folder itself, on every root: with
        // no package name there is no file of the installation's own to compare by identity.
        var folder = InstallSourceIn(key, code, sid, context, out var refusal);
        if (folder is null)
        {
            return new NoPackageReading(
                NoPackageAnswer.InstallSourceNotRuledOut, answered, Refusal: refusal);
        }

        if (folder.Length == 0) return new NoPackageReading(NoPackageAnswer.OpensNone, answered);

        return IsNotTheInstallerFolder(folder, pass, out var givenUp)
            ? new NoPackageReading(NoPackageAnswer.OpensNone, answered)
            : new NoPackageReading(NoPackageAnswer.InstallSourceNotRuledOut, answered, givenUp,
                givenUp is null ? SourceRefusal.PackageNotRuledOut : SourceRefusal.GivenUp);
    }

    /// <summary>
    /// Whether <paramref name="folder"/>, the folder an installation with no source list was
    /// installed from, is shown not to be the Installer folder itself, by the test the pass's
    /// caller hands in (<see cref="PassAnswers.IsTheInstallerFolder"/>): true only where it
    /// answers false. Asked under the rules a source folder's package is read under, within
    /// <see cref="SourceFolderTimeLimit"/> and not under a root given up for the pass
    /// (<see cref="ReadUnderRoot"/>), and <paramref name="givenUp"/> is that root where a
    /// refusal for it answered false. A definite answer, true or false, is the read answering,
    /// however long it took; only a test that answers null counts against the folder's root as a
    /// read that failed. Asked once per folder per pass (<see cref="InstallerFolderAnswer"/>). A
    /// pass with no such test answers false.
    /// </summary>
    private bool IsNotTheInstallerFolder(string folder, PassAnswers pass, out string? givenUp)
    {
        var asked = InstallerFolderAnswer(folder, pass);
        givenUp = asked.GivenUp;
        return asked.IsIt == false;
    }

    /// <summary>
    /// What the pass's test answers about <paramref name="folder"/>: whether it is the Installer
    /// folder, null where the test did not answer or was not read, and the root whose give-up
    /// refused the read (<see cref="IsNotTheInstallerFolder"/>). Each folder is asked once per
    /// pass, by its spelling, case included, and that answer is kept for every later ask
    /// (<see cref="PassAnswers.InstallSourceFolders"/>).
    /// </summary>
    private (bool? IsIt, string? GivenUp) InstallerFolderAnswer(string folder, PassAnswers pass)
    {
        if (pass.IsTheInstallerFolder is not { } isTheInstallerFolder) return (null, null);

        // A definite answer, that the folder is the Installer folder or that it is not, is the
        // read answering, and only an answer of null counts as a read that failed under its root.
        if (!pass.InstallSourceFolders.TryGetValue(folder, out var asked))
        {
            var answered = ReadUnderRoot(
                folder,
                () => isTheInstallerFolder(folder) is { } isIt ? (true, isIt) : (false, false),
                pass,
                out var isTheFolder,
                out var refusedFor);
            pass.InstallSourceFolders[folder] = asked = (answered ? isTheFolder : null, refusedFor);
        }

        return asked;
    }

    /// <summary>
    /// Whether the registry shows that one installation records no cached package: whether its
    /// <c>InstallProperties</c> key (<see cref="InstallPropertiesKeyPath"/>) records none
    /// (<see cref="RecordsNoCachedPackage"/>). A check without its registry reader, a context or
    /// account that will not make the key's path, and a key that will not read all answer false.
    /// <see cref="AddSourcePackages"/> asks it before it reads the sources of an installation whose
    /// cached package reads as none.
    /// </summary>
    private bool RegistryRecordsNoCachedPackage(
        string code, string? sid, MsiInstallContext context, CancellationToken cancellationToken) =>
        _registry is not null
        && InstallPropertiesKeyPath(code, sid, context) is { } path
        && RecordsNoCachedPackage(_registry.LocalMachineValues(path, cancellationToken));

    /// <summary>
    /// Whether one installation whose <c>LocalPackage</c> has read as none is held by its package names
    /// rather than by its sources, and if so adds them to <paramref name="byName"/>
    /// (<see cref="AddPackageNamesToHold"/>): the registry shows no cached package either
    /// (<see cref="RegistryRecordsNoCachedPackage"/>), its package code is no GUID
    /// (<see cref="PackageCodeIsNoGuid"/>) and both package names read as plain names. Where any of them
    /// is not so, it is read as any other installation recording no cached package.
    /// </summary>
    private bool HoldsByNameForItsPackageCode(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, List<PackageByName> byName) =>
        PackageCodeIsNoGuid(code, sid, context, pass)
        && RegistryRecordsNoCachedPackage(code, sid, context, pass.CancellationToken)
        && AddPackageNamesToHold(code, sid, context, pass, givenUp: null, byName);

    /// <summary>
    /// Whether the package code one installation records is there and is no GUID, so that Windows
    /// Installer opens no package for it unless a person names one, and then only beside one carrying
    /// its package name.
    ///
    /// TRUE ONLY WHERE ALL OF THESE HOLD: its record is one this process can read
    /// (<see cref="ReadsItsOwnRecord"/>); the API answers <c>PackageCode</c> with
    /// ERROR_BAD_CONFIGURATION; its product's key (<see cref="ProductKeyPath"/>) is not there, or holds no
    /// <c>PackageCode</c> value that is a packed GUID; and, per machine, <c>S-1-5-18</c> keeps no source
    /// list for its own per-user installation of the code (<see cref="SystemKeepsNoOwnPerUserList"/>). A
    /// package code the API answers as empty, any other failed read, a key that will not read and a check
    /// without its registry reader answer false.
    /// </summary>
    private bool PackageCodeIsNoGuid(string code, string? sid, MsiInstallContext context, PassAnswers pass)
    {
        if (_registry is null || !ReadsItsOwnRecord(sid, context)
            || ProductKeyPath(code, sid, context) is not { } productKey)
            return false;

        var read = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.PackageCode, pass.Restarts);
        if (!read.Unreadable || read.Error != MsiError.BadConfiguration) return false;

        // S-1-5-18's own per-user installation of the code shares this installation's record and
        // keeps its own source list and package code, and is not listed, so its list is read with
        // this one (AddSystemsOwnPerUserSources).
        if (context == MsiInstallContext.Machine && !SystemKeepsNoOwnPerUserList(code, pass)) return false;

        var key = ValuesOf(_registry, productKey, pass.CancellationToken);
        if (key.Presence == RegistryKeyPresence.Absent) return true;
        if (key.Presence != RegistryKeyPresence.Present || key.Values is null) return false;

        var stored = ValueNamed(key.Values, MsiInstallProperty.PackageCode, out var count);
        return count == 0
            || (count == 1
                && (stored?.Text is not { } packed
                    || InstallerQueryService.UnpackRegistryProductCode(packed.TrimEnd('\0')) is not { } unpacked
                    || PackageIdentityReader.Canonicalise(unpacked) is null));
    }

    /// <summary>
    /// Whether an installation's <c>InstallProperties</c> key, <paramref name="key"/>, records no
    /// cached package: the key is not there, or it is there and holds no value of either name a
    /// cached package is recorded under (<see cref="InstallerQueryService.CachedPackageValueNames"/>),
    /// of any type and any content. A key that will not read answers false.
    /// </summary>
    private static bool RecordsNoCachedPackage(RegistryKeyValues key)
    {
        if (key.Presence == RegistryKeyPresence.Absent) return true;
        if (key.Presence != RegistryKeyPresence.Present || key.Values is null) return false;

        foreach (var name in InstallerQueryService.CachedPackageValueNames)
            if (ValueNamed(key.Values, name, out _) is not null) return false;

        return true;
    }

    /// <summary>What <see cref="OpensNoPackage"/> found for one installation (<see cref="NoPackageReadingOf"/>).</summary>
    /// <param name="Answer">Which of its conditions answered.</param>
    /// <param name="Error">
    /// What <c>MsiSourceListGetInfo</c> answered for the installation's package name, where it was asked.
    /// </param>
    /// <param name="GivenUp">
    /// The root whose give-up refused the read of the installation's <c>InstallSource</c> folder,
    /// where that is what answered (<see cref="NoPackageAnswer.InstallSourceNotRuledOut"/>), and
    /// null otherwise.
    /// </param>
    /// <param name="Refusal">
    /// Where the installation's <c>InstallSource</c> is what answered, the kind of check that kept
    /// it: the one <see cref="InstallSourceIn"/> refused it for, <see cref="SourceRefusal.GivenUp"/>
    /// where the folder's root is given up, and otherwise <see cref="SourceRefusal.PackageNotRuledOut"/>,
    /// the folder not being shown not to be the Installer folder. <see cref="SourceRefusal.None"/>
    /// for every other answer.
    /// </param>
    /// <param name="NoInstallProperties">
    /// Whether the answer is <see cref="NoPackageAnswer.OpensNone"/> for an installation with no
    /// <c>InstallProperties</c> key, whose lost cached package can still carry the package code
    /// its record holds (<see cref="SettlesByItsPackageCode"/>).
    /// </param>
    private readonly record struct NoPackageReading(
        NoPackageAnswer Answer, uint Error = MsiError.Success, string? GivenUp = null,
        SourceRefusal Refusal = SourceRefusal.None, bool NoInstallProperties = false);

    /// <summary>Which of the conditions of <see cref="OpensNoPackage"/> answered for one installation.</summary>
    private enum NoPackageAnswer
    {
        /// <summary>All of them: it has no package to open.</summary>
        OpensNone,

        /// <summary>None was asked: a per-user installation, or a check without its registry reader.</summary>
        NotAsked,

        /// <summary>
        /// <c>MsiSourceListGetInfo</c> answered the installation's package name, with
        /// <see cref="MsiError.Success"/> or <see cref="MsiError.MoreData"/>.
        /// </summary>
        ListAnswered,

        /// <summary>
        /// <c>MsiSourceListGetInfo</c> answered with an error other than
        /// <see cref="MsiError.BadConfiguration"/>.
        /// </summary>
        OtherAnswer,

        /// <summary>
        /// The registry does not show what Windows Installer answers. As <see cref="NoPackageReadingOf"/>
        /// answers it, <c>MsiSourceListGetInfo</c> answered <see cref="MsiError.BadConfiguration"/>,
        /// and the installation's <c>InstallProperties</c> key holds a cached package, or its
        /// <c>SourceList</c> key is there, or either key would not read. <see cref="LinksOf"/>
        /// counts under it as well an installation whose sources were not read because its
        /// <c>InstallProperties</c> key does not show it records none
        /// (<see cref="SourceRefusal.CachedPackageNotRuledOut"/>).
        /// </summary>
        RegistryDisagrees,

        /// <summary>
        /// <c>MsiSourceListGetInfo</c> answered <see cref="MsiError.BadConfiguration"/>, the
        /// installation's <c>SourceList</c> key is absent, and its <c>InstallProperties</c> key is
        /// there and records no cached package, but its <c>InstallSource</c> is not shown to be none,
        /// a web address or a folder other than the Installer folder: it would not read, is held
        /// otherwise than Windows Installer answers it or is in a form not compared
        /// (<see cref="InstallSourceIn"/>), the folder could be the Installer folder or is not
        /// established not to be, its read did not answer in time, or its root is given up for the
        /// pass (<see cref="NoPackageReading.GivenUp"/>), or the check has no test for the Installer
        /// folder (<see cref="IsNotTheInstallerFolder"/>).
        /// Counted with the installations its sources keep (<see cref="CensusTally.NoneRecordedKept"/>).
        /// </summary>
        InstallSourceNotRuledOut,
    }

    /// <summary>
    /// The product code the cached package of one installation declares, read by the
    /// code the installation is registered under, with <paramref name="reading"/>
    /// <see cref="CachedPackageReading.Declared"/>. Null, with what went wrong in
    /// <paramref name="reading"/> and in words in <paramref name="detail"/>, where the
    /// record names no package, the value will not read, names no file, or names a file
    /// that does not yield a product code; and for every installation where the check
    /// was built without its file readers, having no way to look.
    /// </summary>
    private string? CodeTheCachedPackageDeclares(
        string registeredCode, string? sid, MsiInstallContext context, WalkRestarts restarts,
        out CachedPackageReading reading, out string detail)
    {
        if (!ComparesRecordedPackages)
        {
            reading = CachedPackageReading.NoReaders;
            detail = NoReadersDetail;
            return null;
        }

        var read = InstallerQueryService.ReadProductProperty(
            _msi, registeredCode, sid, context, MsiInstallProperty.LocalPackage, restarts);
        if (read.Unreadable)
        {
            reading = CachedPackageReading.PathUnreadable;
            detail = "the cached package's path would not read";
            return null;
        }

        var path = read.Value.TrimEnd('\0');
        if (path.Length == 0)
        {
            reading = CachedPackageReading.NoneRecorded;
            detail = "the installation records no cached package";
            return null;
        }

        if (!_fileSystem!.File.Exists(path))
        {
            reading = CachedPackageReading.NotThere;
            detail = NotThereDetail;
            return null;
        }

        var identity = _identityReader.Read(path, isPatch: false, out var readerDetail, out var refusal);
        if (identity is null)
        {
            reading = refusal == PackageReadRefusal.WouldNotRead
                ? CachedPackageReading.WouldNotRead
                : CachedPackageReading.NoProductCode;
            detail = UnreadCachedPackageDetail(readerDetail, refusal);
            return null;
        }

        if (identity.Value.IsPatch || identity.Value.Code.Length == 0)
        {
            reading = CachedPackageReading.NoProductCode;
            detail = NoProductCodeDetail;
            return null;
        }

        reading = CachedPackageReading.Declared;
        detail = string.Empty;
        return identity.Value.Code;
    }

    /// <summary>
    /// What the log says of a cached package the reader gave no identity for: the reader's own
    /// detail where it wrote one, and otherwise which of its two refusals it was.
    /// </summary>
    private static string UnreadCachedPackageDetail(string readerDetail, PackageReadRefusal refusal) =>
        readerDetail.Length != 0 ? readerDetail
        : refusal == PackageReadRefusal.WouldNotRead ? "the cached package would not read"
        : NoProductCodeDetail;

    /// <summary>What the log says of a cached package that declares no product code.</summary>
    private const string NoProductCodeDetail = "the cached package declares no product code";

    /// <summary>What the log says where the check has no way to read a cached package.</summary>
    private const string NoReadersDetail = "no way to read a cached package";

    /// <summary>
    /// What the log says of a cached package that is there and cannot be identified. Used only
    /// for the cached package of a product key no installation accounts for
    /// (<see cref="AddCachedPackage"/>).
    /// </summary>
    private const string NotIdentifiedDetail = "the cached package could not be identified";

    /// <summary>What the log says where the check has no way to read a product key's source lists.</summary>
    private const string NoSourceReadersDetail = "no way to read a source list";

    /// <summary>What the log says of a recorded cached package that is not a file that is there.</summary>
    private const string NotThereDetail = "the cached package is not a file that is there";

    /// <summary>What an installation's cached package gave (<see cref="CodeTheCachedPackageDeclares"/>).</summary>
    private enum CachedPackageReading
    {
        /// <summary>A product code.</summary>
        Declared,

        /// <summary>Nothing, the check having no file readers to read it with.</summary>
        NoReaders,

        /// <summary>Nothing: its path would not read.</summary>
        PathUnreadable,

        /// <summary>Nothing: the installation records none.</summary>
        NoneRecorded,

        /// <summary>Nothing: its path names no file that is there.</summary>
        NotThere,

        /// <summary>Nothing: the file would not give up its product code (<see cref="PackageReadRefusal.WouldNotRead"/>).</summary>
        WouldNotRead,

        /// <summary>
        /// No product code: the file declares none, or one that is not a well-formed GUID, or
        /// reads as a patch.
        /// </summary>
        NoProductCode,
    }

    /// <summary>What an installation's own record showed (<see cref="WhatItsOwnRecordShows"/>).</summary>
    private enum RecordReading
    {
        /// <summary>An ordinary installation: a package code, and an ordinary <c>InstanceType</c>.</summary>
        Ordinary,

        /// <summary>Not read: a per-user installation whose record is not shown to be its own (<see cref="ReadsItsOwnRecord"/>).</summary>
        AnotherAccount,

        /// <summary>Its <c>PackageCode</c> did not read as a value.</summary>
        PackageCodeUnanswered,

        /// <summary>Its <c>InstanceType</c> read as a second instance, or did not read.</summary>
        InstanceTypeNotOrdinary,
    }

    /// <summary>How a <c>PackageCode</c> that did not read as a value came back.</summary>
    private enum PackageCodeShape
    {
        /// <summary>Read with no error, or as a property not set, and empty.</summary>
        Empty,

        /// <summary>ERROR_BAD_CONFIGURATION.</summary>
        Error1610,

        /// <summary>Any other failed read.</summary>
        OtherError,
    }

    /// <summary>
    /// What kept an installation recording no cached package and counted as kept by its sources
    /// (<see cref="CensusTally.NoneRecordedKept"/>). Each installation is under one.
    /// </summary>
    private enum SourcesKeptCause
    {
        /// <summary>Another account's per-user unmanaged source list, which is not read.</summary>
        AnotherAccount,

        /// <summary>No source list, and an <c>InstallSource</c> not ruled out as the Installer folder.</summary>
        InstallSourceNotRuledOut,

        /// <summary>No <c>InstallProperties</c> key and a recorded package code that does not read.</summary>
        InstallPropertiesAbsent,

        /// <summary>A read failed, or the check has no way to read the sources.</summary>
        WouldNotRead,

        /// <summary>A package name that is not the name of one file.</summary>
        FormPackageName,

        /// <summary>No <c>SourceList</c> key where the package name is answered.</summary>
        SourceListKeyAbsent,

        /// <summary>A source in a form not compared: a URL, a variable, a media path or another.</summary>
        Form,

        /// <summary>A package at a source not ruled out.</summary>
        PackageNotRuledOut,

        /// <summary>A root given up for the pass.</summary>
        GivenUp,

        /// <summary>A list <c>S-1-5-18</c> keeps for its own per-user installation of the code.</summary>
        SystemsOwnList,
    }

    /// <summary>
    /// Which step answered for one installation not ruled out as a second copy
    /// (<see cref="AddSecondCopyPackages"/>): <see cref="Seen"/> where its packages can all be
    /// seen, and otherwise the step that could not see one.
    /// </summary>
    private enum SecondCopyReading
    {
        /// <summary>
        /// Its cached package, where it records one, and the packages its sources name can all be
        /// seen, or it records no cached package and has no package to open at all.
        /// </summary>
        Seen,

        /// <summary>Not looked for, the check having no file readers.</summary>
        NoReaders,

        /// <summary>Its cached package's path would not read.</summary>
        PathUnreadable,

        /// <summary>
        /// It records no cached package and is not shown to have no package to open, and its
        /// <c>InstallProperties</c> key does not show that it records none, so no source of it is
        /// read. A source refused once the key shows it is counted by the step that refused it.
        /// </summary>
        NoneRecorded,

        /// <summary>Its cached package's path names no file that is there.</summary>
        NotThere,

        /// <summary>Its cached package's volume and file ID would not read.</summary>
        WouldNotIdentify,

        /// <summary>Its cached package would not give up its product code.</summary>
        WouldNotRead,

        /// <summary>
        /// Its cached package declares no product code, or one that is not a well-formed GUID,
        /// or reads as a patch.
        /// </summary>
        NoProductCode,

        /// <summary>
        /// It is in another account's per-user unmanaged context, whose source list is not read.
        /// </summary>
        PerUserUnmanaged,

        /// <summary>A package its sources name is under a root given up for the pass.</summary>
        SourcesGivenUp,

        /// <summary>
        /// Its sources could not be ruled out for any other reason, a check with no way to read
        /// them included (<see cref="AddSourcePackages"/>).
        /// </summary>
        SourceNotRuledOut,
    }

    /// <summary>
    /// Which kind of check answered false in <see cref="AddSourcePackages"/>, or
    /// <see cref="None"/> where it answered true.
    /// </summary>
    private enum SourceRefusal
    {
        /// <summary>Every package the sources name was read, or left to be read by name.</summary>
        None,

        /// <summary>
        /// Another account's per-user unmanaged context, whose source list is not read.
        /// </summary>
        PerUserUnmanaged,

        /// <summary>A package read refused for a root given up for the pass.</summary>
        GivenUp,

        /// <summary>
        /// The installation's cached package read as none, and its <c>InstallProperties</c> key
        /// does not show that it records none (<see cref="RegistryRecordsNoCachedPackage"/>), so
        /// no source was read.
        /// </summary>
        CachedPackageNotRuledOut,

        /// <summary>
        /// The check has no way to read the sources: no test for a file in the Installer folder,
        /// no file identity reader or no registry reader.
        /// </summary>
        NoWayToRead,

        /// <summary>
        /// The package name, the source list, a property of the list, a registry key holding them
        /// or the <c>InstallSource</c> would not read, the list holding an empty entry or not
        /// ending among them, or a key's path would not make.
        /// </summary>
        WouldNotRead,

        /// <summary>
        /// The registry holds no <c>SourceList</c> key where Windows Installer answers the package
        /// name (<see cref="KeyRefusal"/>).
        /// </summary>
        RegistryDiffersAtSourceList,

        /// <summary>
        /// The registry holds no <c>InstallProperties</c> key for an installation whose recorded
        /// package code does not read (<see cref="AddInstallSource"/>).
        /// </summary>
        RegistryDiffersAtInstallProperties,

        /// <summary>
        /// For an installation with no source list, the registry holds its <c>InstallSource</c>
        /// otherwise than Windows Installer answers it (<see cref="InstallSourceIn"/>).
        /// </summary>
        RegistryDiffersAtInstallSource,

        /// <summary>
        /// While links reached through a network path are followed: the list holds a URL other
        /// than a web address (<see cref="IsWebAddress"/>), in either reading, a value of its
        /// <c>URL</c> key that is not a string included, or the source used last is a URL source
        /// other than a web address.
        /// </summary>
        FormUrl,

        /// <summary>
        /// While Windows is set to follow a symbolic link reached through a network path
        /// (<see cref="RemoteLinksCanBeFollowed"/>): the list names a media package path, or its
        /// <c>Media</c> key holds a <c>MediaPackage</c> value that is not a string.
        /// </summary>
        FormMedia,

        /// <summary>
        /// A list entry, the source used last or the <c>InstallSource</c> holds a '%', naming a
        /// variable, while links reached through a network path are followed, or the
        /// <c>InstallSource</c> of an installation with no source list does.
        /// </summary>
        FormVariable,

        /// <summary>
        /// The package name, in either reading, is empty or holds a '\', a '/', a ':', a '%' or a
        /// null, or the <c>SourceList</c> key holds none, more than one, or one that is not a REG_SZ.
        /// </summary>
        FormPackageName,

        /// <summary>
        /// A list entry, the source used last or the <c>InstallSource</c>, in either reading, holds
        /// a null or is in a form not compared; the source used last is of a kind other than a
        /// network, URL or media source, or is a network or media source with no folder; or the
        /// registry holds a network entry, the source used last or the <c>InstallSource</c> in a
        /// value that is not a string, the source used last with fewer than two ';', or the
        /// <c>InstallSource</c> more than once or as a REG_EXPAND_SZ holding a '%'. For an
        /// installation's own sources, only while links reached through a network path are
        /// followed; a list <c>S-1-5-18</c> keeps for its own per-user installation, and the
        /// <c>InstallSource</c> of an installation with no source list, at either setting.
        /// </summary>
        FormOther,

        /// <summary>
        /// A package at a source would not identify and was not shown to be on another volume
        /// than the Installer folder, could be a file directly in the Installer folder, or could
        /// not be established not to be one; or, for an installation with no source list, the
        /// folder it was installed from was not shown not to be the Installer folder itself.
        /// </summary>
        PackageNotRuledOut,
    }

    /// <summary>
    /// The counts of a <see cref="CachedPackageCensus"/>, taken one installation at a time by
    /// <see cref="LinksOf"/> and <see cref="PackagesSecondCopiesOpen"/>, and one file at a time
    /// by <see cref="Settle"/>. An installation a check without its file readers could not look
    /// at is counted nowhere, so every installation counted as setting the hold is in exactly
    /// one count of what its cached package gave and one of what its record showed.
    /// </summary>
    private sealed class CensusTally
    {
        private readonly int[] _byReading = new int[Enum.GetValues<CachedPackageReading>().Length];
        private readonly int[] _byRecord = new int[Enum.GetValues<RecordReading>().Length];
        private readonly int[] _bySecondCopyReading = new int[Enum.GetValues<SecondCopyReading>().Length];
        private int _listedChecked;
        private int _opensNoPackage;
        private int _releasedBySources;
        private int _keptNoneRecordedOtherAnswer;
        private int _keptNoneRecordedRegistryDisagrees;
        private int _keptNoneRecordedSourcesNotRuledOut;
        private readonly int[] _bySourcesKept = new int[Enum.GetValues<SourcesKeptCause>().Length];
        private readonly int[] _byShape = new int[Enum.GetValues<PackageCodeShape>().Length];
        private int _heldByNameForUnreadablePackageCode;
        private int _heldByNameForForm;
        private int _heldByProductCodeForLostCopy;
        private int _keptNoneRecordedProductCodeMayDiffer;
        private int _keptOrdinaryPackageCodeNotRuledOut;
        private int _perMachine;
        private int _unruledChecked;
        private int _unseenPerMachine;
        private int _unseenByNameFiles;

        /// <summary>An installation whose cached package declares a product code.</summary>
        internal void Declared() => _listedChecked++;

        /// <summary>
        /// An installation that records no cached package and has no package to open at all
        /// (<see cref="OpensNoPackage"/>), whatever its record shows. Of its record only the package
        /// code is read, where it has no <c>InstallProperties</c> key, and one whose code does not
        /// read sets the hold and is counted in <see cref="OrdinaryPackageCodeNotRuledOut"/> as well.
        /// </summary>
        internal void OpensNoPackage()
        {
            _listedChecked++;
            _opensNoPackage++;
        }

        /// <summary>
        /// An installation that records no cached package and a package code that is no GUID, held by
        /// its package names alone (<see cref="HoldsByNameForItsPackageCode"/>).
        /// </summary>
        internal void HeldByNameForUnreadablePackageCode()
        {
            _listedChecked++;
            _heldByNameForUnreadablePackageCode++;
        }

        /// <summary>
        /// An installation its sources release with at least one of them held by name for its form, which
        /// is counted in <see cref="ReleasedBySources"/> as well.
        /// </summary>
        internal void HeldByNameForForm() => _heldByNameForForm++;

        /// <summary>
        /// An installation its sources release with no package code that reads, whose lost cached
        /// copy is kept by the product code it declares unless it carries the package code of a
        /// package at its sources (<see cref="InstallationLinks.LostCopies"/>), which is counted in
        /// <see cref="ReleasedBySources"/> as well.
        /// </summary>
        internal void HeldByProductCodeForLostCopy() => _heldByProductCodeForLostCopy++;

        /// <summary>
        /// An installation that records no cached package and sets the hold although its sources were
        /// all seen: no package at them shown to be its own, no package code that reads, and a record that does not
        /// show that nothing can have changed its product code
        /// (<see cref="NothingCanHaveChangedItsProductCode"/>). It is counted by what its cached package
        /// gave and its record showed as well (<see cref="Undeclared"/>).
        /// </summary>
        internal void KeptForProductCodeThatMayDiffer() => _keptNoneRecordedProductCodeMayDiffer++;

        /// <summary>
        /// An installation that records no cached package, has a package to open and a record
        /// that does not show an ordinary installation, whose <c>InstallProperties</c> key
        /// records none as well, and whose sources name packages that can all be seen, so it
        /// does not set the hold.
        /// </summary>
        internal void ReleasedBySources()
        {
            _listedChecked++;
            _releasedBySources++;
        }

        /// <summary>
        /// An installation that records no cached package and sets the hold, counted by the
        /// first of these that kept it, as <paramref name="answer"/> gives it: the source-list
        /// API answering the question of its package name with an error other than
        /// <see cref="MsiError.BadConfiguration"/>; the registry disagreeing with Windows
        /// Installer, its <c>InstallProperties</c> key holding a cached package or not being
        /// readable, or, where that API answered <see cref="MsiError.BadConfiguration"/>, its
        /// <c>SourceList</c> key being there; and otherwise a source it names that could not be
        /// ruled out, the folder it was installed from among them where it has no source list
        /// (<see cref="NoPackageAnswer.InstallSourceNotRuledOut"/>). It is counted by what its
        /// cached package gave and its record showed as well (<see cref="Undeclared"/>).
        /// One counted as a source not ruled out is counted again by what kept it
        /// (<see cref="SourcesKeptCause"/>): <paramref name="refusal"/> is what refused its
        /// sources, and <paramref name="itsOwnSources"/> whether that came from reading them.
        /// </summary>
        internal void NoneRecordedKept(NoPackageAnswer answer, SourceRefusal refusal, bool itsOwnSources)
        {
            switch (answer)
            {
                case NoPackageAnswer.OtherAnswer:
                    _keptNoneRecordedOtherAnswer++;
                    break;
                case NoPackageAnswer.RegistryDisagrees:
                    _keptNoneRecordedRegistryDisagrees++;
                    break;
                default:
                    _keptNoneRecordedSourcesNotRuledOut++;
                    _bySourcesKept[(int)SourcesKeptCauseOf(answer, refusal, itsOwnSources)]++;
                    break;
            }
        }

        private static SourcesKeptCause SourcesKeptCauseOf(
            NoPackageAnswer answer, SourceRefusal refusal, bool itsOwnSources)
        {
            if (answer == NoPackageAnswer.InstallSourceNotRuledOut) return SourcesKeptCause.InstallSourceNotRuledOut;
            if (refusal == SourceRefusal.PerUserUnmanaged) return SourcesKeptCause.AnotherAccount;
            if (refusal == SourceRefusal.NoWayToRead) return SourcesKeptCause.WouldNotRead;
            if (!itsOwnSources) return SourcesKeptCause.SystemsOwnList;
            return refusal switch
            {
                SourceRefusal.RegistryDiffersAtInstallProperties => SourcesKeptCause.InstallPropertiesAbsent,
                SourceRefusal.RegistryDiffersAtSourceList => SourcesKeptCause.SourceListKeyAbsent,
                SourceRefusal.FormPackageName => SourcesKeptCause.FormPackageName,
                SourceRefusal.FormUrl or SourceRefusal.FormMedia or SourceRefusal.FormVariable
                    or SourceRefusal.FormOther => SourcesKeptCause.Form,
                SourceRefusal.PackageNotRuledOut => SourcesKeptCause.PackageNotRuledOut,
                SourceRefusal.GivenUp => SourcesKeptCause.GivenUp,
                _ => SourcesKeptCause.WouldNotRead,
            };
        }

        /// <summary>
        /// An installation whose cached package gave <paramref name="reading"/> rather than a
        /// product code, and whose own record showed <paramref name="record"/>. Unless the check
        /// has no file readers, every one is counted as checked and by what its record showed,
        /// and only one that sets the hold for what its record showed is counted by what its
        /// cached package gave and by its context. An ordinary one that sets it all the same is
        /// counted in <see cref="OrdinaryPackageCodeNotRuledOut"/> instead.
        /// </summary>
        internal void Undeclared(
            CachedPackageReading reading, RecordReading record, MsiInstallContext context, PackageCodeShape shape)
        {
            if (reading == CachedPackageReading.NoReaders) return;

            _listedChecked++;
            _byRecord[(int)record]++;
            if (record == RecordReading.Ordinary) return;
            if (record == RecordReading.PackageCodeUnanswered) _byShape[(int)shape]++;

            _byReading[(int)reading]++;
            if (context == MsiInstallContext.Machine) _perMachine++;
        }

        /// <summary>
        /// An installation not ruled out as a second copy, whose packages gave
        /// <paramref name="reading"/>. Unless the check has no file readers, every one is counted
        /// as checked, and one whose packages could not all be seen by the step that could not
        /// see one and by its context.
        /// </summary>
        internal void SecondCopyRead(SecondCopyReading reading, MsiInstallContext context)
        {
            if (reading == SecondCopyReading.NoReaders) return;

            _unruledChecked++;
            if (reading == SecondCopyReading.Seen) return;

            _bySecondCopyReading[(int)reading]++;
            if (context == MsiInstallContext.Machine) _unseenPerMachine++;
        }

        /// <summary>
        /// A file held back because a package compared by name, which a second copy's
        /// sources name, or those of an installation released by its sources, or a package name of an
        /// installation held by name for its package code, and which the file could be by its name,
        /// could not be ruled out.
        /// </summary>
        internal void UnseenByName() => _unseenByNameFiles++;

        /// <summary>
        /// An ordinary installation whose cached package did not say what it declares, whose
        /// recorded package code did not read as a GUID both through the API and from the registry
        /// and whose sources could not be ruled out, so it keeps every installation package
        /// (<see cref="KeptByItsPackageCode"/>).
        /// It is counted as released by its record as well (<see cref="Undeclared"/>). One with no
        /// package to open and no <c>InstallProperties</c> key whose recorded package code does not
        /// read is counted here too, and as having no package to open (<see cref="OpensNoPackage"/>).
        /// </summary>
        internal void OrdinaryPackageCodeNotRuledOut() => _keptOrdinaryPackageCodeNotRuledOut++;

        /// <summary>The counts taken.</summary>
        internal CachedPackageCensus Census() => new(
            ListedChecked: _listedChecked,
            KeptPathUnreadable: _byReading[(int)CachedPackageReading.PathUnreadable],
            KeptNoneRecorded: _byReading[(int)CachedPackageReading.NoneRecorded],
            KeptNotThere: _byReading[(int)CachedPackageReading.NotThere],
            KeptWouldNotRead: _byReading[(int)CachedPackageReading.WouldNotRead],
            KeptNoProductCode: _byReading[(int)CachedPackageReading.NoProductCode],
            KeptAnotherAccount: _byRecord[(int)RecordReading.AnotherAccount],
            KeptPackageCodeUnanswered: _byRecord[(int)RecordReading.PackageCodeUnanswered],
            KeptInstanceTypeNotOrdinary: _byRecord[(int)RecordReading.InstanceTypeNotOrdinary],
            KeptPerMachine: _perMachine,
            ReleasedOrdinary: _byRecord[(int)RecordReading.Ordinary],
            UnruledChecked: _unruledChecked,
            UnseenPathUnreadable: _bySecondCopyReading[(int)SecondCopyReading.PathUnreadable],
            UnseenNoneRecorded: _bySecondCopyReading[(int)SecondCopyReading.NoneRecorded],
            UnseenNotThere: _bySecondCopyReading[(int)SecondCopyReading.NotThere],
            UnseenWouldNotIdentify: _bySecondCopyReading[(int)SecondCopyReading.WouldNotIdentify],
            UnseenWouldNotRead: _bySecondCopyReading[(int)SecondCopyReading.WouldNotRead],
            UnseenNoProductCode: _bySecondCopyReading[(int)SecondCopyReading.NoProductCode],
            UnseenPerUserUnmanaged: _bySecondCopyReading[(int)SecondCopyReading.PerUserUnmanaged],
            UnseenSourcesGivenUp: _bySecondCopyReading[(int)SecondCopyReading.SourcesGivenUp],
            UnseenSourceNotRuledOut: _bySecondCopyReading[(int)SecondCopyReading.SourceNotRuledOut],
            UnseenPerMachine: _unseenPerMachine,
            UnseenByNameFiles: _unseenByNameFiles,
            ReleasedOpensNoPackage: _opensNoPackage,
            ReleasedBySources: _releasedBySources,
            KeptNoneRecordedOtherAnswer: _keptNoneRecordedOtherAnswer,
            KeptNoneRecordedRegistryDisagrees: _keptNoneRecordedRegistryDisagrees,
            KeptNoneRecordedSourcesNotRuledOut: _keptNoneRecordedSourcesNotRuledOut,
            KeptOrdinaryPackageCodeNotRuledOut: _keptOrdinaryPackageCodeNotRuledOut,
            KeptNoneRecordedSourcesAnotherAccount: _bySourcesKept[(int)SourcesKeptCause.AnotherAccount],
            KeptNoneRecordedSourcesInstallSourceNotRuledOut: _bySourcesKept[(int)SourcesKeptCause.InstallSourceNotRuledOut],
            KeptNoneRecordedSourcesInstallPropertiesAbsent: _bySourcesKept[(int)SourcesKeptCause.InstallPropertiesAbsent],
            KeptNoneRecordedSourcesWouldNotRead: _bySourcesKept[(int)SourcesKeptCause.WouldNotRead],
            KeptNoneRecordedSourcesFormPackageName: _bySourcesKept[(int)SourcesKeptCause.FormPackageName],
            KeptNoneRecordedSourcesSourceListKeyAbsent: _bySourcesKept[(int)SourcesKeptCause.SourceListKeyAbsent],
            KeptNoneRecordedSourcesForm: _bySourcesKept[(int)SourcesKeptCause.Form],
            KeptNoneRecordedSourcesPackageNotRuledOut: _bySourcesKept[(int)SourcesKeptCause.PackageNotRuledOut],
            KeptNoneRecordedSourcesGivenUp: _bySourcesKept[(int)SourcesKeptCause.GivenUp],
            KeptNoneRecordedSourcesSystemsOwnList: _bySourcesKept[(int)SourcesKeptCause.SystemsOwnList],
            HeldByNameForUnreadablePackageCode: _heldByNameForUnreadablePackageCode,
            HeldByNameForForm: _heldByNameForForm,
            HeldByProductCodeForLostCopy: _heldByProductCodeForLostCopy,
            KeptNoneRecordedProductCodeMayDiffer: _keptNoneRecordedProductCodeMayDiffer,
            KeptPackageCodeUnansweredEmpty: _byShape[(int)PackageCodeShape.Empty],
            KeptPackageCodeUnansweredError1610: _byShape[(int)PackageCodeShape.Error1610],
            KeptPackageCodeUnansweredOtherError: _byShape[(int)PackageCodeShape.OtherError]);
    }

    /// <summary>Whether two spellings name one product code.</summary>
    private static bool SameCode(string a, string b) =>
        Guid.TryParse(a, out var first) && Guid.TryParse(b, out var second)
            ? first == second
            : string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The identity of every file the installations answering for <paramref name="code"/>
    /// open as their package: the cached package each installation records, and the
    /// original package at each folder on its source list that holds one, a package
    /// compared by name being left for each candidate whose name it could be
    /// (<see cref="OpenedPackages.ByName"/>). Null where any package read here cannot be
    /// seen.
    ///
    /// EACH INSTALLATION IS READ BY THE CODE IT IS REGISTERED UNDER, which for a second
    /// copy is not <paramref name="code"/>, and its cached package has to declare
    /// <paramref name="code"/> all the same.
    ///
    /// AN INSTALLATION RECORDING NO CACHED PACKAGE ADDS THE PACKAGES ITS SOURCES NAME, its
    /// sources being all it can open a package from, and nothing where it has no package to
    /// open at all (<see cref="OpensNoPackage"/>). Every other installation of the code is read
    /// as well.
    ///
    /// AN INSTALLATION WHOSE RECORDED PACKAGE NAMES NOTHING ADDS THE PACKAGES ITS SOURCES NAME
    /// TOO, Windows Installer having no cached package to open for it, and its package code
    /// goes into <see cref="OpenedPackages.MissingPackageCodes"/>: a candidate is kept where it
    /// carries that code or its own does not read, unless it has no Revision Number
    /// (<see cref="AsAMissingPackage"/>).
    /// The value has to be shown to name nothing (<see cref="NamesNothing"/>), the package code
    /// has to read (<see cref="RecordedPackageCode"/>), and the installation must not be in
    /// another account's per-user-unmanaged context.
    ///
    /// AN INSTALLATION WITH NO PACKAGE TO OPEN AT ALL AND NO <c>InstallProperties</c> KEY ADDS THE
    /// PACKAGE CODE ITS RECORD HOLDS to <see cref="OpenedPackages.UndeclaredPackageCodes"/>, its lost
    /// cached package carrying that code (<see cref="SettlesByItsPackageCode"/>).
    ///
    /// WHERE AN INSTALLATION'S OWN SOURCES DO NOT SETTLE, THE PACKAGE CODES CAN STAND IN FOR THEM.
    /// A refusal of its own sources for a form or a root the check does not compare, for a
    /// per-machine installation only where <c>S-1-5-18</c> keeps no per-user list for the code
    /// (<see cref="Unsettles"/>), does not make the answer null at once: every other installation is
    /// read as one whose sources settle is, the refused installation's package names are added to be
    /// compared by name (<see cref="AddPackageNamesToHold"/>), and then, where the package codes every
    /// installation records read (<see cref="AddRecordedPackageCodes"/>), the answer carries those codes and the
    /// code each cached package read here carries (<see cref="OpenedPackages.UnsettledPackageCodes"/>),
    /// the cause of the first such refusal (<see cref="OpenedPackages.SourcesUnsettled"/>) and, in
    /// <paramref name="givenUp"/>, the root it was refused for. Otherwise the answer is null for that
    /// refusal, as it is where a package name of the refused installation does not read as one plain
    /// name. Whatever was read for the refused installation stays in the answer.
    ///
    /// NULL IS THE ANSWER THAT KEEPS THE FILE, and every way an installation's package
    /// can fail to be seen reaches it: a <c>LocalPackage</c> read that failed; a value that
    /// names a folder, will not open to an identity, or names a file that does not declare
    /// <paramref name="code"/>; a value naming no file that is there where it is not shown to
    /// name nothing, where the installation is another account's per user and unmanaged, or
    /// where its package code does not read; an empty value beside an
    /// <c>InstallProperties</c> key that does not show the installation records none; an
    /// installation with no package to open whose recorded package code does not read; and any
    /// source the check cannot rule out, which <see cref="AddSourcePackages"/> sets out, where the
    /// package codes do not stand in for it. One such installation is enough, because its package
    /// is the one this candidate could be.
    /// <paramref name="givenUp"/> is the root whose give-up refused the read that made it null
    /// (<see cref="ReadSourcePackage"/>), or the drive where the check of a recorded package
    /// naming no file that is there stopped at a read the pass refused
    /// (<see cref="NamesNothing"/>), and null otherwise. <paramref name="cause"/> is the step
    /// that made it null, at the first installation whose package could not be seen, and
    /// <see cref="DeclaredProductInstalledCause.None"/> where it is not null or the check has no
    /// way to look.
    /// </summary>
    private OpenedPackages? PackagesOpenedBy(
        string code,
        IReadOnlyList<(string RegisteredCode, string? Sid, MsiInstallContext Context)> installations,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        out string? givenUp,
        out DeclaredProductInstalledCause cause,
        out SourceRefusal refusedFor)
    {
        givenUp = null;
        cause = DeclaredProductInstalledCause.None;
        refusedFor = SourceRefusal.None;
        if (_fileIdentities is null || _fileSystem is null) return null;

        var identities = new List<FileIdentity>(installations.Count);
        var byName = new List<PackageByName>();
        var cached = new List<FileIdentity>(installations.Count);
        var cachedPaths = new List<string>(installations.Count);
        List<string>? missing = null;
        List<string>? undeclared = null;
        List<(string RegisteredCode, string? Sid, MsiInstallContext Context)>? withoutACode = null;
        var unsettled = SourceRefusal.None;
        string? unsettledGivenUp = null;
        foreach (var (registeredCode, sid, context) in installations)
        {
            var read = InstallerQueryService.ReadProductProperty(
                _msi, registeredCode, sid, context, MsiInstallProperty.LocalPackage, pass.Restarts);
            if (read.Unreadable)
            {
                cause = DeclaredProductInstalledCause.PathUnreadable;
                return null;
            }

            // An installation recording no cached package adds the packages its sources name,
            // read once its InstallProperties key shows it records none as well. One whose package code is
            // no GUID is held by its package names and its sources are not read
            // (HoldsByNameForItsPackageCode). One with no
            // package to open at all (OpensNoPackage) adds none, and where it has no
            // InstallProperties key the package code its record holds is kept as its lost cached
            // package's (SettlesByItsPackageCode). One whose InstallSource keeps the file has
            // no source list, and none is read: the file is kept for what kept the
            // InstallSource, and for the folder's root where that is given up.
            var path = read.Value.TrimEnd('\0');
            if (path.Length == 0)
            {
                if (HoldsByNameForItsPackageCode(registeredCode, sid, context, pass, byName))
                {
                    (withoutACode ??= []).Add((registeredCode, sid, context));
                    continue;
                }

                if (OpensNoPackage(registeredCode, sid, context, pass, out var noPackage))
                {
                    if (!SettlesByItsPackageCode(registeredCode, sid, context, noPackage, pass, undeclared ??= []))
                    {
                        cause = DeclaredProductInstalledCause.MissingPackageCodeUnread;
                        return null;
                    }

                    continue;
                }

                if (noPackage.Answer == NoPackageAnswer.InstallSourceNotRuledOut)
                {
                    givenUp = noPackage.GivenUp;
                    cause = CauseOf(noPackage.Refusal);
                    refusedFor = noPackage.Refusal;
                    return null;
                }

                if (!AddSourcePackages(registeredCode, sid, context, noneRecorded: true,
                        pass, namesAFileInInstallerFolder, identities, byName, out var noneGivenUp, out var noneRefusal,
                        out var noneOwn)
                    && !Unsettles(noneRefusal, noneOwn, noneGivenUp, registeredCode, sid, context, pass, byName, ref unsettled, ref unsettledGivenUp))
                {
                    givenUp = noneGivenUp;
                    cause = CauseOf(noneRefusal);
                    refusedFor = noneRefusal;
                    return null;
                }

                continue;
            }

            // File.Exists is false for a folder and for a path that will not parse,
            // and the identity read below opens folders too, so this is what keeps a
            // value naming a folder from standing in for a package.
            if (!_fileSystem.File.Exists(path))
            {
                // A RECORDED PACKAGE THAT NAMES NOTHING is one Windows Installer cannot open
                // either, so the installation opens what its sources name. A candidate could
                // still be the missing package, and the package code the installation records
                // is what says which package that is (AsAMissingPackage). Anything short of a
                // recorded path shown to name nothing, a package code read two ways and
                // agreeing, and sources that can all be seen keeps every candidate, and so does
                // a per-user-unmanaged installation whose record is not read (ReadsItsOwnRecord),
                // whose sources are not read either (AddSourcePackages). The files kept are counted against a drive only where
                // the check stopped at a read the pass refused there (NamesNothing).
                string? pathGivenUp = null;
                if ((context == MsiInstallContext.UserUnmanaged && !ReadsItsOwnRecord(sid, context))
                    || !NamesNothing(path, registeredCode, sid, context, pass, out pathGivenUp))
                {
                    givenUp = pathGivenUp;
                    cause = DeclaredProductInstalledCause.NotThereUnestablished;
                    return null;
                }

                if (RecordedPackageCode(registeredCode, sid, context, pass.Restarts, pass.CancellationToken) is not { } packageCode)
                {
                    cause = DeclaredProductInstalledCause.MissingPackageCodeUnread;
                    return null;
                }

                if (!AddSourcePackages(registeredCode, sid, context, noneRecorded: false,
                        pass, namesAFileInInstallerFolder, identities, byName, out var missingGivenUp,
                        out var missingRefusal, out var missingOwn)
                    && !Unsettles(missingRefusal, missingOwn, missingGivenUp, registeredCode, sid, context, pass, byName, ref unsettled,
                        ref unsettledGivenUp))
                {
                    givenUp = missingGivenUp;
                    cause = CauseOf(missingRefusal);
                    refusedFor = missingRefusal;
                    return null;
                }

                (missing ??= []).Add(packageCode);
                continue;
            }

            if (_fileIdentities.ReadOutcome(path, out var recorded) != FileIdentityRead.Read)
            {
                cause = DeclaredProductInstalledCause.WouldNotIdentify;
                return null;
            }

            // THE RECORDED PACKAGE HAS TO DECLARE THE SAME PRODUCT. The Windows Installer
            // record says which file the installation uses and this reads the file
            // itself, so the verdict rests on the two agreeing: a value naming a file that
            // is not this product's package shows nothing about where the package is, and
            // keeps the candidate.
            var declared = _identityReader.Read(path, isPatch: false, out _, out var readRefusal);
            if (declared is null
                || declared.Value.IsPatch
                || !string.Equals(declared.Value.Code, code, StringComparison.Ordinal))
            {
                cause = declared is null && readRefusal == PackageReadRefusal.WouldNotRead
                    ? DeclaredProductInstalledCause.WouldNotRead
                    : DeclaredProductInstalledCause.NotThisProduct;
                return null;
            }

            identities.Add(recorded);
            cached.Add(recorded);
            cachedPaths.Add(path);

            if (!AddSourcePackages(registeredCode, sid, context, noneRecorded: false,
                    pass, namesAFileInInstallerFolder, identities, byName, out var sourcesGivenUp, out var refusal,
                    out var own)
                && !Unsettles(refusal, own, sourcesGivenUp, registeredCode, sid, context, pass, byName, ref unsettled, ref unsettledGivenUp))
            {
                givenUp = sourcesGivenUp;
                cause = CauseOf(refusal);
                refusedFor = refusal;
                return null;
            }
        }

        if (unsettled == SourceRefusal.None)
            return new OpenedPackages(identities, byName, cached, missing, undeclared);

        // WHERE AN INSTALLATION'S SOURCES DID NOT SETTLE, a candidate can still be shown to be
        // no package of this program, by its name and its package code together. Windows Installer
        // opens at a source only the file the package name names, and Unsettles has added that
        // installation's package names to be compared by name, so a candidate whose name cannot be
        // one of them is not the file there. The lost cached copy of an installation carries the
        // package code it records, wherever it sits, so a candidate carrying none of those codes is
        // not that copy either. The codes are taken where every installation's recorded code reads,
        // and otherwise every candidate is kept for the refusal's cause. A candidate they do not keep
        // goes on through the rest of Settle and is compared with every package gathered here, a
        // refused installation's included (KeptForUnsettledSources).
        var codes = new List<string>();
        foreach (var (registeredCode, sid, context) in installations)
        {
            // One held by name for its package code has no code to hold a candidate to.
            if (withoutACode?.Contains((registeredCode, sid, context)) == true) continue;

            if (!AddRecordedPackageCodes(registeredCode, sid, context, pass, codes))
            {
                givenUp = unsettledGivenUp;
                cause = CauseOf(unsettled);
                refusedFor = unsettled;
                return null;
            }
        }

        // A cached package's own package code is the one Windows Installer cached it under, and
        // a copy of it carries the same.
        foreach (var cachedPath in cachedPaths)
            if (_identityReader.PackageCodeOf(cachedPath) is { } cachedCode && !codes.Contains(cachedCode, StringComparer.Ordinal))
                codes.Add(cachedCode);

        givenUp = unsettledGivenUp;
        return new OpenedPackages(
            identities, byName, cached, missing, undeclared, CauseOf(unsettled), codes, unsettled);
    }

    /// <summary>
    /// Whether a refusal of one installation's sources, <paramref name="refusal"/>, is one the
    /// package codes the program's installations record can still settle
    /// (<see cref="PackagesOpenedBy"/>). Where it is, the installation's package names are added to
    /// <paramref name="byName"/> (<see cref="AddPackageNamesToHold"/>) and, where it is the first such,
    /// the refusal is recorded in <paramref name="unsettled"/> with the root it was refused for in
    /// <paramref name="unsettledGivenUp"/>.
    ///
    /// THESE REFUSALS ARE OF THE INSTALLATION'S OWN SOURCES, where the record answered and what it
    /// holds is in a form, or under a root, the check does not compare
    /// (<paramref name="itsOwnSources"/>, <see cref="AddPackagesAtSources"/>):
    /// the three <c>RegistryDiffers</c> refusals, four of the five forms, a package not ruled out, and a
    /// root given up for the pass. <see cref="SourceRefusal.RegistryDiffersAtSourceList"/> keeps every
    /// candidate all the same while the <c>SourceList</c> key is absent, the package names being read only
    /// beside that key. A package name in a form not compared is not among them: there is
    /// no name to hold by. A read that failed did not answer, and the package codes are
    /// read from the same record, so <see cref="SourceRefusal.WouldNotRead"/> is not among them,
    /// nor are a check with no way to read, another account's per-user-unmanaged list and a key
    /// that does not show an installation records no cached package. A refusal of the lists
    /// <c>S-1-5-18</c> keeps for its own per-user installation (<see cref="AddSystemsOwnPerUserSources"/>)
    /// is not among them either: that installation has a product key and a recorded package code of
    /// its own, which are not read here.
    ///
    /// A PER-MACHINE INSTALLATION'S OWN REFUSAL COUNTS ONLY WHERE <c>S-1-5-18</c> KEEPS NO PER-USER
    /// LIST FOR <paramref name="code"/> (<see cref="SystemKeepsNoOwnPerUserList"/>). Those lists are
    /// read after the installation's own, so a refusal of its own leaves them unread, and the
    /// per-user installation they belong to records a package code of its own that the codes read
    /// here do not cover.
    /// </summary>
    private bool Unsettles(
        SourceRefusal refusal, bool itsOwnSources, string? givenUp, string code, string? sid,
        MsiInstallContext context, PassAnswers pass, List<PackageByName> byName, ref SourceRefusal unsettled,
        ref string? unsettledGivenUp)
    {
        if (!itsOwnSources || refusal is not (SourceRefusal.RegistryDiffersAtSourceList
                or SourceRefusal.RegistryDiffersAtInstallProperties or SourceRefusal.RegistryDiffersAtInstallSource
                or SourceRefusal.FormUrl
                or SourceRefusal.FormMedia or SourceRefusal.FormVariable
                or SourceRefusal.FormOther or SourceRefusal.PackageNotRuledOut or SourceRefusal.GivenUp))
            return false;

        if (context == MsiInstallContext.Machine && !SystemKeepsNoOwnPerUserList(code, pass)) return false;

        if (!AddPackageNamesToHold(code, sid, context, pass, givenUp, byName)) return false;

        if (unsettled == SourceRefusal.None)
        {
            unsettled = refusal;
            unsettledGivenUp = givenUp;
        }

        return true;
    }

    /// <summary>
    /// Adds to <paramref name="packageCodes"/> the package code one installation's record holds
    /// (<see cref="RecordedPackageCode"/>), or both where the API and the product key give two
    /// different codes (<see cref="BothPackageCodesItsRecordHolds"/>), each unless it is there
    /// already. False, adding nothing, where neither gives one.
    ///
    /// WHERE BOTH READS GIVE A PACKAGE CODE AND THEY DIFFER, BOTH ARE TAKEN. The package code the
    /// record holds is the one its lost cached copy carries, and the record is what the API answers and
    /// the product key keeps, so a file carrying either code can be that copy. Where either read gives
    /// no package code, nothing is taken from the other.
    /// </summary>
    private bool AddRecordedPackageCodes(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, List<string> packageCodes)
    {
        IReadOnlyList<string> recorded =
            RecordedPackageCode(code, sid, context, pass.Restarts, pass.CancellationToken) is { } packageCode
                ? [packageCode]
                : BothPackageCodesItsRecordHolds(code, sid, context, pass.Restarts, pass.CancellationToken);
        if (recorded.Count == 0) return false;

        foreach (var one in recorded)
            if (!packageCodes.Contains(one, StringComparer.Ordinal)) packageCodes.Add(one);
        return true;
    }

    /// <summary>
    /// For an installation with no package to open at all, <paramref name="reading"/> its answer
    /// (<see cref="OpensNoPackage"/>), whether what it can keep is settled: true where it has an
    /// <c>InstallProperties</c> key, which records no cached package; and, where it has none,
    /// true once the package code its record holds is added to <paramref name="packageCodes"/>
    /// (<see cref="AddRecordedPackageCodes"/>), or where its record holds no package code at all
    /// (<see cref="RecordsNoPackageCode"/>). False, which keeps every file, where the code does not
    /// read either way.
    ///
    /// AN INSTALLATION WITH NO <c>InstallProperties</c> KEY HAS LOST ITS CACHED PACKAGE FROM THE
    /// RECORD, and Windows Installer then needs a package carrying the package code its record
    /// holds, which can be that lost copy, still in the Installer folder. A candidate carrying the
    /// code is kept (<see cref="AsAnUndeclaredPackage"/>). A record holding no package code names no
    /// package for a copy to carry.
    /// </summary>
    private bool SettlesByItsPackageCode(
        string code, string? sid, MsiInstallContext context, NoPackageReading reading, PassAnswers pass,
        List<string> packageCodes) =>
        !reading.NoInstallProperties
        || AddRecordedPackageCodes(code, sid, context, pass, packageCodes)
        || RecordsNoPackageCode(code, sid, context, pass);

    /// <summary>
    /// Whether one installation's record holds no package code at all: the API answers its
    /// <c>PackageCode</c> with an empty value, and its product's key (<see cref="ProductKeyPath"/>)
    /// is not there or holds no <c>PackageCode</c> value. A read that fails, and a check without
    /// its registry reader, answer false.
    /// </summary>
    private bool RecordsNoPackageCode(string code, string? sid, MsiInstallContext context, PassAnswers pass)
    {
        if (_registry is null || ProductKeyPath(code, sid, context) is not { } productKey) return false;

        var read = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.PackageCode, pass.Restarts);
        if (read.Unreadable || read.Value.TrimEnd('\0').Length != 0) return false;

        var key = ValuesOf(_registry, productKey, pass.CancellationToken);
        if (key.Presence == RegistryKeyPresence.Absent) return true;
        return key.Presence == RegistryKeyPresence.Present && key.Values is not null
            && ValueNamed(key.Values, MsiInstallProperty.PackageCode, out _) is null;
    }

    /// <summary>
    /// Whether the packages at one installation's sources, <paramref name="paths"/>, show that a
    /// repair of it can take its package from there: there is one at least, and every one reads,
    /// under its root's time limit (<see cref="ReadUnderRoot"/>), as an installation package that
    /// declares <paramref name="code"/>, compared as a GUID. Any other answer is false: no package,
    /// one that declares another product, a patch, and one that does not read or is not read in time.
    ///
    /// A PACKAGE AT A SOURCE IS NOT THE PROGRAM'S BECAUSE OF ITS NAME. An install point whose
    /// package has been replaced by a later build can hold, under the same name, a package that
    /// declares another product code. Windows Installer opens it all the same and runs it as that
    /// other product, so a repair from the sources does not reach this program, and it does not go
    /// on to a later source that holds the right package.
    ///
    /// <paramref name="packageCodes"/> gets the package code of each package read that declares
    /// <paramref name="code"/> and carries one (<see cref="IPackageIdentityReader.PackageCodeOf"/>),
    /// and is to be used only where the answer is true. A package that
    /// declares the program's code can still be another build of it, an install point patched in
    /// place or rebuilt as a minor update, under another package code. An ordinary repair and a
    /// removal check the source's package code against the one recorded, so only a copy carrying
    /// one of these codes is shown to be a package the sources hold
    /// (<see cref="InstallationLinks.LostCopies"/>).
    /// </summary>
    private bool SourcesHoldOnlyItsOwnPackage(
        string code, IReadOnlyList<string> paths, PassAnswers pass, List<string> packageCodes)
    {
        if (paths.Count == 0) return false;
        foreach (var path in paths)
        {
            if (!ReadUnderRoot(
                    path,
                    () =>
                    {
                        var declared = _identityReader.Read(path, isPatch: false, out _);
                        var itsOwn = declared is { IsPatch: false } package && SameCode(package.Code, code);
                        return (true, (ItsOwn: itsOwn, PackageCode: itsOwn ? _identityReader.PackageCodeOf(path) : null));
                    },
                    pass,
                    out var read,
                    out _)
                || !read.ItsOwn)
                return false;

            if (read.PackageCode is { } packageCode) packageCodes.Add(packageCode);
        }

        return true;
    }

    /// <summary>
    /// Whether nothing in one installation's record can have made the product code it is registered
    /// under differ from the one its packages declare, so that a copy of its package is known by that
    /// code (<see cref="InstallationLinks.LostCopies"/>). True only where all of these hold:
    /// its record is one this process can read (<see cref="ReadsItsOwnRecord"/>); the API answers its
    /// <c>Transforms</c> with an empty value, and its product's key (<see cref="ProductKeyPath"/>) is
    /// there and holds no <c>Transforms</c> value; its <c>InstanceType</c> reads as an ordinary
    /// installation (<see cref="InstallerQueryService.ReadInstanceType"/>); the API's enumeration of
    /// its own patches, in every state, ends at its first index; and its <c>Patches</c> key
    /// (<see cref="PatchesKeyPath"/>) is not there or has no subkey. Any other answer, a read that
    /// fails among them, and a check without its registry reader, answer false.
    ///
    /// WINDOWS INSTALLER TAKES THE PRODUCT CODE FROM THE PACKAGE'S PROPERTY TABLE AFTER THE
    /// TRANSFORMS ARE APPLIED, so a transform applied at install, an instance transform among them,
    /// can register the installation under a code no copy of its package declares, and so can a patch
    /// applied afterwards. Each is read two ways. The API answers a record that does not hold a
    /// property and a record that did not answer alike, with an empty value, so an empty
    /// <c>Transforms</c> shows nothing without the key. A patch registration is the subkey named by
    /// its packed code; the <c>AllPatches</c> value beside them is not read, as it can leave out a
    /// superseded patch. Any patch at all answers false, whether or not it changes the product code.
    /// </summary>
    private bool NothingCanHaveChangedItsProductCode(
        string code, string? sid, MsiInstallContext context, PassAnswers pass)
    {
        if (_registry is null || !ReadsItsOwnRecord(sid, context)
            || ProductKeyPath(code, sid, context) is not { } productKey
            || PatchesKeyPath(code, sid, context) is not { } patchesKey)
            return false;

        var transforms = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.Transforms, pass.Restarts);
        if (transforms.Unreadable || transforms.Value.TrimEnd('\0').Length != 0) return false;

        var key = ValuesOf(_registry, productKey, pass.CancellationToken);
        if (key.Presence != RegistryKeyPresence.Present || key.Values is null
            || ValueNamed(key.Values, MsiInstallProperty.Transforms, out _) is not null)
            return false;

        if (InstallerQueryService.ReadInstanceType(_msi, code, sid, context, pass.Restarts)
            != InstallerQueryService.InstanceReading.Ordinary)
            return false;

        // The first index alone: a row there is a patch, and an end there is none. Every other
        // return is no answer. The account is passed for a per-user installation only, as the
        // API requires.
        uint sidLength = 0;
        if (_msi.EnumPatches(code, context == MsiInstallContext.Machine ? null : sid, context, MsiPatchFilter.All, 0,
                new char[Interop.Native.Msi.GuidBufferLength], new char[Interop.Native.Msi.GuidBufferLength], out _,
                null, ref sidLength)
            != MsiError.NoMoreItems)
            return false;

        var patches = _registry.LocalMachineSubKeys(patchesKey, pass.CancellationToken);
        return patches.Presence == RegistryKeyPresence.Absent
            || (patches.Presence == RegistryKeyPresence.Present && patches.Names is { Count: 0 });
    }

    /// <summary>
    /// Whether <paramref name="path"/>, the <c>LocalPackage</c> one installation records and
    /// no file that is there, is shown to name nothing: a path on a drive Windows reports as
    /// local (<see cref="KindOf"/>, <see cref="IsLocalKind"/>), starting with its drive letter,
    /// a ':' and a '\' and holding no '%' and no null; the identity read answering that it
    /// names nothing (<see cref="FileIdentityRead.NamesNothing"/>); and the installation's
    /// <c>InstallProperties</c> key (<see cref="InstallPropertiesKeyPath"/>) holding that same
    /// text, as a REG_SZ, under every name a cached package is recorded under that it holds
    /// (<see cref="InstallerQueryService.CachedPackageValueNames"/>), and under one at least.
    ///
    /// A PATH OF ANY OTHER FORM IS NOT TAKEN TO NAME NOTHING. A variable, a long-path prefix
    /// or a path on the network can name a file Windows Installer opens while the text read
    /// here names nothing, and a read on the network can wait on a server. A key that does
    /// not read, or holds the cached package otherwise than the API answers it, does not
    /// show which package the installation records. A path on a drive the pass has given up
    /// is not read (<see cref="PassAnswers.IsGivenUp"/>). Every one of them keeps every
    /// candidate, and so does a check built without its registry reader.
    ///
    /// <paramref name="givenUp"/> is the drive where the answer stops at a read the pass
    /// refused there: the identity read, on a local drive the pass has given up, or the read
    /// of the drive's kind, on a drive given up before its kind answered
    /// (<see cref="KindOf"/>). It is null for every other answer, among them a path refused
    /// for its form or for its drive's kind, which keeps every candidate whatever the drive
    /// answers.
    /// </summary>
    private bool NamesNothing(
        string path, string code, string? sid, MsiInstallContext context, PassAnswers pass, out string? givenUp)
    {
        givenUp = null;
        if (_registry is null || _fileIdentities is null) return false;
        if (path.Length < 4 || !IsDriveLetter(path[..2]) || path[2] != '\\'
            || path.IndexOfAny(['%', '\0']) >= 0)
            return false;

        // A drive the pass has already given up is not asked its kind; the kind it answered
        // earlier in the pass is used, where it answered one.
        var root = RootOf(path);
        var kind = pass.IsGivenUp(root) ? pass.DriveKinds.GetValueOrDefault(root) : KindOf(root, pass);
        var local = kind is { } answered && IsLocalKind(answered);

        // Asked again after KindOf, which gives the drive up where its kind does not answer in
        // time or takes the drive's reads past their budget.
        var refused = pass.IsGivenUp(root);
        if (!local || refused)
        {
            if (refused && (local || kind is null)) givenUp = root;
            return false;
        }

        if (_fileIdentities.ReadOutcome(path, out _) != FileIdentityRead.NamesNothing) return false;

        if (InstallPropertiesKeyPath(code, sid, context) is not { } keyPath) return false;
        var key = _registry.LocalMachineValues(keyPath, pass.CancellationToken);
        if (key.Presence != RegistryKeyPresence.Present || key.Values is null) return false;

        var held = 0;
        foreach (var name in InstallerQueryService.CachedPackageValueNames)
        {
            var stored = ValueNamed(key.Values, name, out var count);
            if (count == 0) continue;
            if (count != 1 || stored is not { Kind: RegistryValueKind.String, Text: { } text }
                || !string.Equals(text.TrimEnd('\0'), path, StringComparison.Ordinal))
                return false;
            held++;
        }

        return held > 0;
    }

    /// <summary>
    /// The package code one installation records, in the braced upper-case form
    /// (<see cref="PackageIdentityReader.Canonicalise"/>), read two ways: through the API
    /// (<c>PackageCode</c>) and from the <c>PackageCode</c> value of the product's key in the
    /// registry (<see cref="ProductKeyPath"/>), which holds it in the packed form. Windows
    /// Installer keeps it there, apart from the cached package, so it reads whether or not
    /// that file is there.
    ///
    /// THE API'S READ IS MADE AGAIN WHERE IT FAILS (<paramref name="restarts"/>), and the key is
    /// read after it, so a value read again is compared with a key read later, never earlier.
    ///
    /// NULL where either read fails, is empty or is not a GUID, where the key holds the value
    /// more than once or as anything but a REG_SZ, where the two disagree, for a per-user
    /// installation whose record is not shown to be read (<see cref="ReadsItsOwnRecord"/>),
    /// and for a check built without its registry reader. <see cref="PackagesOpenedBy"/> keeps
    /// the candidate on a null for a recorded package that names nothing, and
    /// <see cref="AddRecordedPackageCodes"/> goes on to <see cref="BothPackageCodesItsRecordHolds"/>.
    /// </summary>
    private string? RecordedPackageCode(
        string code, string? sid, MsiInstallContext context, WalkRestarts restarts, CancellationToken cancellationToken)
    {
        if (_registry is null || !ReadsItsOwnRecord(sid, context)
            || ProductKeyPath(code, sid, context) is not { } productKey)
            return null;

        var read = InstallerQueryService.ReadProductProperty(_msi, code, sid, context, MsiInstallProperty.PackageCode, restarts);
        if (read.Unreadable || PackageIdentityReader.Canonicalise(read.Value.TrimEnd('\0')) is not { } answered)
            return null;

        var key = ValuesOf(_registry, productKey, cancellationToken);
        if (key.Presence != RegistryKeyPresence.Present || key.Values is null) return null;

        // The key holds the value under the name the API reads it by.
        var stored = ValueNamed(key.Values, MsiInstallProperty.PackageCode, out var count);
        if (count != 1 || stored is not { Kind: RegistryValueKind.String, Text: { } packed }) return null;

        return InstallerQueryService.UnpackRegistryProductCode(packed) is { } unpacked
            && PackageIdentityReader.Canonicalise(unpacked) == answered
                ? answered
                : null;
    }

    /// <summary>
    /// The two package codes one installation's record holds where they differ: the one the API
    /// answers and the one the product key holds, each in the braced upper-case form. Empty unless
    /// both read, as one REG_SZ value for the key, and both are GUIDs, so neither read is taken
    /// without the other; empty as well where <see cref="RecordedPackageCode"/> would not read the
    /// record at all. The API's read is made again where it fails, as
    /// <see cref="RecordedPackageCode"/>'s is, and the key is read after it.
    /// </summary>
    private List<string> BothPackageCodesItsRecordHolds(
        string code, string? sid, MsiInstallContext context, WalkRestarts restarts, CancellationToken cancellationToken)
    {
        if (_registry is null || !ReadsItsOwnRecord(sid, context)
            || ProductKeyPath(code, sid, context) is not { } productKey)
            return [];

        var read = InstallerQueryService.ReadProductProperty(_msi, code, sid, context, MsiInstallProperty.PackageCode, restarts);
        if (read.Unreadable || PackageIdentityReader.Canonicalise(read.Value.TrimEnd('\0')) is not { } answered)
            return [];

        var key = ValuesOf(_registry, productKey, cancellationToken);
        if (key.Presence != RegistryKeyPresence.Present || key.Values is null) return [];

        var value = ValueNamed(key.Values, MsiInstallProperty.PackageCode, out var count);
        if (count != 1 || value is not { Kind: RegistryValueKind.String, Text: { } packed }
            || InstallerQueryService.UnpackRegistryProductCode(packed) is not { } unpacked
            || PackageIdentityReader.Canonicalise(unpacked) is not { } stored)
            return [];

        return stored == answered ? [answered] : [answered, stored];
    }

    /// <summary>
    /// The cause a file declaring a product is kept for where <see cref="AddSourcePackages"/>
    /// answered <paramref name="refusal"/> for one of its installations
    /// (<see cref="PackagesOpenedBy"/>). A check with no way to read the sources gives none.
    /// </summary>
    private static DeclaredProductInstalledCause CauseOf(SourceRefusal refusal) => refusal switch
    {
        SourceRefusal.PerUserUnmanaged => DeclaredProductInstalledCause.SourcesPerUserUnmanaged,
        SourceRefusal.GivenUp => DeclaredProductInstalledCause.SourcesGivenUp,
        SourceRefusal.CachedPackageNotRuledOut => DeclaredProductInstalledCause.NoneRecordedRegistryDisagrees,
        SourceRefusal.WouldNotRead => DeclaredProductInstalledCause.SourcesWouldNotRead,
        SourceRefusal.RegistryDiffersAtSourceList or SourceRefusal.RegistryDiffersAtInstallProperties
            or SourceRefusal.RegistryDiffersAtInstallSource => DeclaredProductInstalledCause.SourcesRegistryDiffers,
        SourceRefusal.FormUrl => DeclaredProductInstalledCause.SourcesFormUrl,
        SourceRefusal.FormMedia => DeclaredProductInstalledCause.SourcesFormMedia,
        SourceRefusal.FormVariable => DeclaredProductInstalledCause.SourcesFormVariable,
        SourceRefusal.FormPackageName => DeclaredProductInstalledCause.SourcesFormPackageName,
        SourceRefusal.FormOther => DeclaredProductInstalledCause.SourcesFormOther,
        SourceRefusal.PackageNotRuledOut => DeclaredProductInstalledCause.SourcePackageNotRuledOut,
        _ => DeclaredProductInstalledCause.None,
    };

    /// <summary>
    /// Adds to <paramref name="opened"/> the identity of the original package at each
    /// folder one installation of a product has as a source, and answers false where
    /// those sources cannot be ruled out. A package compared by name is not read here and
    /// goes into <paramref name="byName"/> (<see cref="PackageByName"/>).
    ///
    /// WHAT IT COMPARES, AND WHAT KEEPS THE COPY INSTEAD. When Windows Installer needs a
    /// product's original package rather than its cached copy, a repair among other
    /// things, it tries the source it used last and then the sources on the product's
    /// source list, network folders, media and URLs, looking in each for the file named
    /// by <c>PackageName</c>. The folders compared are the network sources, the source
    /// used last where it is a network or a media source (<see cref="AddSourceUsedLast"/>),
    /// and the folder the installation records as its <c>InstallSource</c>, the one its package
    /// was installed from. Windows Installer puts that folder on the list when it
    /// installs the product, and the list can change afterwards, so the folder is
    /// compared whether or not the list still holds it (<see cref="AddInstallSource"/>).
    /// The source used last is compared whether or not the list holds it in the same
    /// spelling, case included.
    ///
    /// BOTH READINGS ARE COMPARED. Each list the API returns is read beside the key it is held in
    /// (<see cref="SourceListKeyPath"/>): every value of its <c>Net</c> key, whatever its name, joins
    /// the folders (<see cref="AddStoredFolders"/>), every value of its <c>URL</c> key is held to the
    /// terms an entry the API returns is held to (<see cref="HoldsOnlyWebAddresses"/>), and the
    /// package name the key holds joins the API's (<see cref="AddStoredPackageName"/>), the package
    /// being looked for under every name in every folder. The source used last, the media package
    /// path and the <c>InstallSource</c> are read both ways as well. A <c>SourceList</c> key that is
    /// not there leaves no registry reading, and keeps the copy.
    /// A SOURCE IN A FORM NOT COMPARED is one of these:
    /// - A URL ENTRY OTHER THAN A WEB ADDRESS (<see cref="IsWebAddress"/>). The package at a
    ///   web address is one Windows Installer downloads from a web server, so the address is
    ///   not compared and keeps nothing. A FILE address names a path in a spelling this check
    ///   does not compare, as an address of any other scheme does.
    /// - A FOLDER NAMING AN ENVIRONMENT VARIABLE, one holding a '%'. Whoever reads it may
    ///   expand the variable in its own environment, so the folder Windows Installer looks in
    ///   need not be the text read here.
    /// - A FOLDER STARTING NEITHER WITH A DRIVE LETTER, A ':' AND A '\' NOR WITH TWO '\'
    ///   (<see cref="IsOnADriveOrAShare"/>). Only those two forms are compared. A relative
    ///   path is read against the working folder of whoever reads it, and Windows
    ///   Installer's service need not have this process's, so the folder Windows Installer
    ///   looks in need not be the one compared.
    /// - A FOLDER HOLDING A NULL, which is cut short at the null wherever it is read as a path.
    /// - A REGISTRY VALUE that is not of a type a folder or an address is read from.
    /// - A SOURCE USED LAST THAT IS NEITHER A NETWORK OR MEDIA SOURCE NOR A WEB ADDRESS, in
    ///   either reading (<see cref="AddSourceUsedLast"/>).
    ///
    /// SUCH A SOURCE KEEPS EVERY CANDIDATE WHOSE NAME THE PACKAGE COULD BE, AND NO OTHER FOR IT.
    /// Windows Installer opens in a source the file named by <c>PackageName</c> and no other, so
    /// the package goes into <paramref name="byName"/> with no path under each name. A file under
    /// any other name is reached from there only through a link somebody made and gave the
    /// package's name. Every folder that is in a form compared is read all the same.
    ///
    /// WHILE WINDOWS IS SET TO FOLLOW A SYMBOLIC LINK REACHED THROUGH A NETWORK PATH
    /// (<see cref="RemoteLinksCanBeFollowed"/>), a source in a form not compared keeps every
    /// copy instead, and so does a media package path, the package's folder on its installation
    /// media (<see cref="NamesAMediaPackagePath"/>).
    ///
    /// THE MEDIA SEARCH KEEPS A CANDIDATE WHOSE NAME THE PACKAGE COULD BE. It looks on each
    /// drive it tries for the file named by <c>PackageName</c> at the media package path, which
    /// has no one folder to read, so the package goes into <paramref name="byName"/> with no
    /// path (<see cref="WithPackagesItCouldBe"/>). A list naming no media package path is given
    /// the same entry unless it is shown to hold no media source (<see cref="HasNoMediaSource"/>).
    ///
    /// A PACKAGE IN A FOLDER ON THE NETWORK IS READ ONLY FOR A CANDIDATE WHOSE NAME IT COULD BE
    /// (<see cref="WithPackagesItCouldBe"/>). Windows Installer looks in each source folder for the
    /// file named by <c>PackageName</c> and for no other. A folder on the network can be this PC's
    /// Installer folder reached through a share, and the file found there by that name is the one
    /// the name opens in the Installer folder (<see cref="CouldBe"/>). A package in a
    /// local folder is read here for every candidate, whatever name a file can carry it has
    /// (<see cref="CanNameAFile"/>), since a symbolic link there, which Windows follows by
    /// default, can carry the package's name and point at any file.
    /// So is a package on the network while Windows is set to follow a symbolic link reached
    /// through a network path to this PC or to another network path
    /// (<see cref="RemoteLinksCanBeFollowed"/>). A package under a drive letter at which Windows
    /// reports no drive to this process, or on an optical or removable drive that answers that it
    /// is not ready or has no media in it, whose folder cannot be read now, is left for a candidate
    /// whose name it could be in the same way and under the same setting
    /// (<see cref="ComparedByName"/>).
    ///
    /// A PACKAGE ON A LOCAL DRIVE IS COMPARED BY ITS IDENTITY ALONE, in the Installer folder
    /// as in any other folder (<see cref="IsLocalDrive"/>). The identity read follows a link,
    /// a short name or another spelling of the folder to the file the path opens, so the
    /// candidate that opens as that file is the one kept, and every other copy of the
    /// product goes on to the rest of the check. A package whose file opens and will not give
    /// its id is ruled out where it is on another volume than the Installer folder
    /// (<see cref="OnAnotherVolume"/>), and keeps every copy otherwise. A package read here on any other root is
    /// first put to the Installer-folder test, and one that would be a file directly in the
    /// Installer folder keeps every copy.
    ///
    /// A PER-MACHINE INSTALLATION'S SOURCES INCLUDE THE LISTS <c>S-1-5-18</c> KEEPS FOR ITS OWN
    /// PER-USER INSTALLATION OF THE SAME CODE, where it has one, read once the per-machine list
    /// is seen (<see cref="AddSystemsOwnPerUserSources"/>).
    ///
    /// THE RUNNING ACCOUNT'S OWN PER-USER-UNMANAGED LIST IS COUNTED FOR THE PASS once its read
    /// is made, by whether every package it names was read or left to be compared by name, a
    /// list whose read failed counted as kept (<see cref="PassAnswers.OwnPerUserListRead"/>). A
    /// list stopped by the gates before the read is not counted.
    ///
    /// FALSE, WHICH KEEPS THE FILE, for: no way to compare against the Installer folder
    /// or to read the registry; where <paramref name="noneRecorded"/> says the installation's
    /// cached package read as none, an <c>InstallProperties</c> key that does not show it records
    /// none (<see cref="RegistryRecordsNoCachedPackage"/>), no source then being read; a
    /// per-user-unmanaged context in an account other than the one this process runs as
    /// (<see cref="ReadsItsOwnRecord"/>), whose list is not read; a package
    /// name, a source list or a property of the list that will not read; an empty package
    /// name, or one holding a '\', a '/', a ':', a '%' or a null, in either reading, or a key
    /// that does not hold it as one REG_SZ (<see cref="AddStoredPackageName"/>); while links
    /// reached through a network path are followed, a source in a form not compared or a media
    /// package path; a <c>SourceList</c> key that is not there or will not read; a network, URL
    /// or media key that will not read; a source used last or an <c>InstallSource</c> that will
    /// not read (<see cref="AddSourceUsedLast"/>, <see cref="AddInstallSource"/>); and, for a
    /// package read
    /// here, one not on a local drive that would be a file directly in the Installer
    /// folder or where that cannot be established, one that exists and will not identify
    /// where it is not shown to be on another volume than the Installer folder, one whose
    /// read has not answered within the time limit, and one under a drive, a share
    /// or any other root (<see cref="RootOf"/>) given up for the pass
    /// (<see cref="ReadSourcePackage"/>); and, for a per-machine installation, a list
    /// <c>S-1-5-18</c> keeps for its own per-user installation of the code that does not
    /// settle (<see cref="AddSystemsOwnPerUserSources"/>). A source package that is not there
    /// is skipped, being no file.
    ///
    /// Where false is a package read refused for a root given up for the pass,
    /// <paramref name="givenUp"/> is that root (<see cref="ReadSourcePackage"/>); for every
    /// other answer it is null. <paramref name="refusal"/> says which kind of check answered
    /// false, and is <see cref="SourceRefusal.None"/> where the answer is true.
    /// <paramref name="refusedByItsOwnSources"/> is true where false came from the reads of the
    /// installation's own sources (<see cref="AddPackagesAtSources"/>), and false for every other
    /// answer, the lists <c>S-1-5-18</c> keeps for its own per-user installation included.
    /// <paramref name="openedPaths"/>, where given, gets the path of each package read at the
    /// installation's own sources whose identity goes to <paramref name="opened"/>. The packages
    /// the lists <c>S-1-5-18</c> keeps for its own per-user installation name are left out of it:
    /// they are that installation's sources, and a repair of this one does not open them.
    /// </summary>
    private bool AddSourcePackages(
        string code,
        string? sid,
        MsiInstallContext context,
        bool noneRecorded,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        out string? givenUp,
        out SourceRefusal refusal,
        out bool refusedByItsOwnSources,
        List<string>? openedPaths = null)
    {
        givenUp = null;
        refusedByItsOwnSources = false;
        if (namesAFileInInstallerFolder is null || _fileIdentities is null || _registry is null)
            return Refuse(SourceRefusal.NoWayToRead, out refusal);

        // An installation whose cached package reads as none is judged by its sources only
        // where its InstallProperties key records none as well. A key holding a cached package,
        // or one that will not read, keeps the copy, and no source of it is read. This comes
        // before the per-user-unmanaged refusal below, so such an installation is counted by
        // what its key holds whatever its context and account.
        if (noneRecorded && !RegistryRecordsNoCachedPackage(code, sid, context, pass.CancellationToken))
            return Refuse(SourceRefusal.CachedPackageNotRuledOut, out refusal);

        // ANOTHER ACCOUNT'S PER-USER-UNMANAGED SOURCE LIST IS NOT READ, AND THE COPY IS KEPT.
        // Microsoft documents, for MsiSourceListEnumSources, that an administrator cannot
        // enumerate the sources of another user's per-user-unmanaged installation, and not what
        // the call answers in their place, so a list read there with no network source on it
        // cannot be told from a list that was never read. So no answer from such a list is
        // used, and the copy is kept whatever the list would say. The same remarks document
        // that an administrator can enumerate them for its own per-user-unmanaged
        // installations, so the list of the account this process runs as is read through the
        // API and from the SourceList key in its own hive, and judged as every other list is
        // (ReadsItsOwnRecord, SourceListKeyPath).
        if (context == MsiInstallContext.UserUnmanaged && !ReadsItsOwnRecord(sid, context))
            return Refuse(SourceRefusal.PerUserUnmanaged, out refusal);

        var seen = AddPackagesAtSources(
            code, sid, context, pass, namesAFileInInstallerFolder, _registry, opened, byName, out givenUp, out refusal,
            openedPaths);
        refusedByItsOwnSources = !seen;
        if (context == MsiInstallContext.UserUnmanaged) pass.OwnPerUserListRead(code, sid, seen);
        if (seen && context == MsiInstallContext.Machine)
            seen = AddSystemsOwnPerUserSources(
                code, pass, namesAFileInInstallerFolder, opened, byName, out givenUp, out refusal);
        return seen;
    }

    /// <summary>
    /// The account <c>S-1-5-18</c>'s own per-user places for a product's source list, unmanaged in
    /// its hive and managed in HKLM: the places <see cref="SourceListPlaces"/> gives that account
    /// other than the machine's.
    /// </summary>
    private static readonly (string? Sid, MsiInstallContext Context)[] SystemsOwnPerUserPlaces =
        SourceListPlaces(DirectoryGuard.SystemSid).Where(place => place.Context != MsiInstallContext.Machine).ToArray();

    /// <summary>
    /// Whether neither of <c>S-1-5-18</c>'s own per-user places holds a source list for
    /// <paramref name="code"/>, each read as <see cref="AddSystemsOwnPerUserSources"/> reads it. A
    /// list there, one that will not read, and a hive that is not loaded each answer false.
    /// </summary>
    private bool SystemKeepsNoOwnPerUserList(string code, PassAnswers pass) =>
        SystemsOwnPerUserPlaces.All(place => ReadListAt(code, place.Sid, place.Context, pass, out _) == ListReading.NotThere);

    /// <summary>
    /// Adds the packages named by the source lists the account <c>S-1-5-18</c> keeps for its own
    /// per-user installation of <paramref name="code"/>, for a code installed per machine, read
    /// from the registry alone (<see cref="ReadListAt(string, string?, MsiInstallContext, PassAnswers, out ListedSources?)"/>, <see cref="AddPackagesInFolders"/>), as
    /// <see cref="AddRegistrySources"/> reads a product key no installation accounts for. True where
    /// neither list is there, or every package they name was read or left to be compared by name.
    ///
    /// ONE CODE CAN BE INSTALLED PER MACHINE AND PER USER UNDER <c>S-1-5-18</c> AT ONCE. Where the
    /// account installs it per user first and an administrator then installs it per machine, Windows
    /// Installer keeps one <c>UserData\S-1-5-18</c> record for both, with one cached package, and
    /// publishes each installation with its own source list. The enumeration lists the code per
    /// machine only, and a per-machine listing accounts for that record
    /// (<see cref="InstallerQueryService.UserDataAccount"/>), so the per-user list is read here. A
    /// repair of the per-user installation opens what that list names, which can be a copy of the
    /// package in the Installer folder.
    ///
    /// No API call is made for these places: the account's own reads do not tell its per-user
    /// installation from its per-machine one.
    ///
    /// FALSE, WHICH KEEPS THE FILE AS EVERY OTHER SOURCE READ OF THE INSTALLATION DOES, where a list
    /// will not read or its hive is not loaded (<see cref="SourceRefusal.WouldNotRead"/>), where it
    /// holds a value in a form this check does not compare (<see cref="SourceRefusal.FormOther"/>),
    /// and where a package it names does not settle (<see cref="SourceRefusal.PackageNotRuledOut"/>,
    /// or <see cref="SourceRefusal.GivenUp"/> with <paramref name="givenUp"/> the root given up).
    /// </summary>
    private bool AddSystemsOwnPerUserSources(
        string code,
        PassAnswers pass,
        Func<string, bool?> namesAFileInInstallerFolder,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        out string? givenUp,
        out SourceRefusal refusal)
    {
        givenUp = null;
        foreach (var (sid, context) in SystemsOwnPerUserPlaces)
        {
            var reading = ReadListAt(code, sid, context, pass, out var read);
            if (reading == ListReading.NotThere) continue;
            if (reading == ListReading.NotRead) return Refuse(SourceRefusal.WouldNotRead, out refusal);
            if (read is not { } sources) return Refuse(SourceRefusal.FormOther, out refusal);

            // The media search opens the file named by the package name on each drive it tries, so a
            // list that searches media keeps every candidate whose name the package could be.
            if (sources.MediaSearch) byName.Add(new PackageByName(null, sources.PackageName));

            if (!AddPackagesInFolders(
                    sources.Folders, sources.PackageName, pass, namesAFileInInstallerFolder, _registry!, opened, byName,
                    out givenUp))
                return Refuse(givenUp is null ? SourceRefusal.PackageNotRuledOut : SourceRefusal.GivenUp, out refusal);
        }

        refusal = SourceRefusal.None;
        return true;
    }

    /// <summary>
    /// The reads <see cref="AddSourcePackages"/> makes of an installation's sources once it is one
    /// whose list is read, answering as that does: the package names first, through the API and
    /// from <paramref name="registry"/> (<see cref="ReadPackageNames"/>), then the list both ways,
    /// every folder either gives being compared, the media package path and whether the list holds
    /// a media source (<see cref="HasNoMediaSource"/>), the source used last and the
    /// <c>InstallSource</c>, each read both ways, and the package under each name in each folder
    /// compared.
    /// </summary>
    private bool AddPackagesAtSources(
        string code,
        string? sid,
        MsiInstallContext context,
        PassAnswers pass,
        Func<string, bool?> namesAFileInInstallerFolder,
        IRegistryReader registry,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        out string? givenUp,
        out SourceRefusal refusal,
        List<string>? openedPaths = null)
    {
        givenUp = null;
        // Both package names are read before anything that can hold by them.
        var packageNames = new List<string>();
        var namesRead = ReadPackageNames(code, sid, context, pass, registry, packageNames, out var listKey, out var sourceList);
        if (namesRead != SourceRefusal.None) return Refuse(namesRead, out refusal);

        var forms = new SourceForms(() => !RemoteLinksCanBeFollowed(registry, pass));

        var sources = SourcesOf(code, sid, context, MsiSourceListOptions.Network, pass);
        if (sources is null) return Refuse(SourceRefusal.WouldNotRead, out refusal);

        var urls = SourcesOf(code, sid, context, MsiSourceListOptions.Url, pass);
        if (urls is null) return Refuse(SourceRefusal.WouldNotRead, out refusal);

        // A web address on the list is not compared, and any other URL is in a form not compared.
        // Each such source is passed over while it is held by name, and refuses while it is not.
        foreach (var url in urls)
            if (!IsWebAddress(url) && !forms.HeldByName()) return Refuse(SourceRefusal.FormUrl, out refusal);

        // An entry naming an environment variable is in a form not compared, and so is one holding
        // a null and one of any other form this check does not compare. No folder is read for it.
        var compared = new List<string>(sources.Count);
        foreach (var entry in sources)
        {
            var form = entry.Contains('%') ? SourceRefusal.FormVariable
                : entry.Contains('\0') || !IsOnADriveOrAShare(entry) ? SourceRefusal.FormOther
                : SourceRefusal.None;
            if (form == SourceRefusal.None) compared.Add(entry);
            else if (!forms.HeldByName()) return Refuse(form, out refusal);
        }

        // Text differing only in case is a folder of its own here: a folder can be case
        // sensitive, and only the filesystem can say which file each spelling opens.
        var folders = compared;
        var net = ValuesOf(registry, listKey.Below("Net"), pass.CancellationToken);
        if (!AddStoredFolders(net, folders, forms, out refusal)) return false;

        var urlKey = ValuesOf(registry, listKey.Below("URL"), pass.CancellationToken);
        if (!HoldsOnlyWebAddresses(urlKey, forms, out refusal)) return false;

        var media = ValuesOf(registry, listKey.Below("Media"), pass.CancellationToken);
        if (!NamesAMediaPackagePath(code, sid, context, media, forms, out var mediaPathNamed, out refusal)) return false;

        // The media search opens the file named by the package name at the media package path
        // on each drive it tries, so a list with a media source keeps every candidate whose name
        // the package could be, one naming no media package path among them. A list naming one
        // keeps every copy while Windows follows a symbolic link reached through a network path.
        // A MediaPackage value that is not a string counts as a media package path named.
        if (mediaPathNamed && RemoteLinksCanBeFollowed(registry, pass))
            return Refuse(SourceRefusal.FormMedia, out refusal);
        var mediaSearched = mediaPathNamed || !HasNoMediaSource(code, sid, context, media, pass);

        if (!AddSourceUsedLast(code, sid, context, sourceList, folders, forms, out refusal)) return false;
        if (!AddInstallSource(registry, code, sid, context, pass, folders, forms, out refusal)) return false;

        // WINDOWS INSTALLER OPENS IN A SOURCE THE FILE THE PACKAGE NAME NAMES, so a source in a
        // form not compared keeps every candidate whose name the package could be, as the media
        // search does. Every folder that is compared is read all the same.
        if (mediaSearched || forms.Held)
            foreach (var one in packageNames)
                byName.Add(new PackageByName(null, one, ForSourceNotCompared: forms.Held));

        foreach (var one in packageNames)
            if (!AddPackagesInFolders(
                    folders, one, pass, namesAFileInInstallerFolder, registry, opened, byName, out givenUp,
                    openedPaths))
                return Refuse(givenUp is null ? SourceRefusal.PackageNotRuledOut : SourceRefusal.GivenUp, out refusal);

        refusal = SourceRefusal.None;
        return true;
    }

    /// <summary>
    /// The package named <paramref name="packageName"/> in each of <paramref name="folders"/>:
    /// a package in a folder compared by name goes to <paramref name="byName"/>
    /// (<see cref="ComparedByName"/>), and any other is read, its identity going to
    /// <paramref name="opened"/> where it is there, and its path to <paramref name="openedPaths"/>
    /// where that is given. False where a read does not settle, with <paramref name="givenUp"/> the
    /// root whose give-up refused it, if any.
    /// </summary>
    private bool AddPackagesInFolders(
        IReadOnlyList<string> folders,
        string packageName,
        PassAnswers pass,
        Func<string, bool?> namesAFileInInstallerFolder,
        IRegistryReader registry,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        out string? givenUp,
        List<string>? openedPaths = null)
    {
        givenUp = null;
        foreach (var folder in folders)
        {
            var package = PathOfPackage(folder, packageName);

            if (ComparedByName(package, registry, pass))
            {
                byName.Add(new PackageByName(package, packageName));
                continue;
            }

            var inInstallerFolder = IsLocalDrive(RootOf(package), pass) ? null : namesAFileInInstallerFolder;
            if (!ReadSourcePackage(package, pass, inInstallerFolder, out var identity, out givenUp)) return false;

            if (identity is not { } read) continue;
            opened.Add(read);
            openedPaths?.Add(package);
        }

        return true;
    }

    /// <summary>
    /// <paramref name="name"/> in <paramref name="folder"/>, joined with one backslash.
    /// </summary>
    private static string PathOfPackage(string folder, string name) =>
        folder.EndsWith("\\", StringComparison.Ordinal) ? folder + name : folder + '\\' + name;

    /// <summary>
    /// Whether <paramref name="packageName"/> holds a '\', a '/', a ':', a '%' or a null, each of
    /// which makes it something other than the name of one file (<see cref="AddPackagesAtSources"/>).
    /// </summary>
    private static bool SpellsMoreThanAName(string packageName) =>
        packageName.IndexOfAny(['\\', '/', ':', '%', '\0']) >= 0;

    /// <summary>
    /// False, with <paramref name="refusal"/> set to <paramref name="reason"/>: the answer of a
    /// check that refuses (<see cref="AddSourcePackages"/>).
    /// </summary>
    private static bool Refuse(SourceRefusal reason, out SourceRefusal refusal)
    {
        refusal = reason;
        return false;
    }

    /// <summary>
    /// Null, with <paramref name="refusal"/> set to <paramref name="reason"/>: the answer of a
    /// read that refuses (<see cref="UsedLastFolder"/>, <see cref="InstallSourceIn"/>).
    /// </summary>
    private static string? Refused(SourceRefusal reason, out SourceRefusal refusal)
    {
        refusal = reason;
        return null;
    }

    /// <summary>
    /// <paramref name="identities"/>, the packages an installation opens that were read for
    /// every candidate, with the identity of each package in <paramref name="byName"/> this
    /// candidate could be by its name (<see cref="CouldBe"/>); null where one
    /// of those cannot be ruled out, which keeps the candidate. A package it could not be by
    /// its name is not read for it. A package with no path to read, the one the media search
    /// looks for, cannot be ruled out for a candidate it could be by its name.
    ///
    /// Each package is read once per pass (<see cref="ReadSourcePackage"/>), and its answer is
    /// kept for every candidate after it, with the root, where there is one, whose give-up
    /// refused it: <paramref name="givenUp"/> where that answer makes this null, and null
    /// otherwise.
    /// </summary>
    private IReadOnlyList<FileIdentity>? WithPackagesItCouldBe(
        CandidateFile candidate,
        IReadOnlyList<FileIdentity> identities,
        IReadOnlyList<PackageByName> byName,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        out string? givenUp)
    {
        givenUp = null;
        if (byName.Count == 0) return identities;
        if (namesAFileInInstallerFolder is null) return null;

        List<FileIdentity>? opened = null;
        foreach (var package in byName)
        {
            pass.CancellationToken.ThrowIfCancellationRequested();
            if (!CouldBe(candidate, package.Name, pass)) continue;

            // A package name with no one path to read keeps a candidate that could carry it. The file
            // is counted against the root this entry carries, the one whose give-up left that
            // installation's sources unread. An entry for a media search or for a source in a form not
            // compared carries none, and keeps the candidate whether or not any root answers.
            if (package.Path is null)
            {
                givenUp = package.GivenUpRoot;
                return null;
            }

            if (!pass.ByNameReads.TryGetValue(package.Path, out var read))
            {
                var settled = ReadSourcePackage(
                    package.Path, pass, namesAFileInInstallerFolder, out var identity, out var refusedFor);
                pass.ByNameReads[package.Path] = read = (settled, identity, refusedFor);
            }

            if (!read.Settled)
            {
                givenUp = read.GivenUp;
                return null;
            }

            if (read.Identity is { } found) (opened ??= [.. identities]).Add(found);
        }

        return opened ?? identities;
    }

    /// <summary>
    /// Reads the package at <paramref name="package"/>, a path built from a source folder,
    /// for <see cref="AddSourcePackages"/>, or for <see cref="WithPackagesItCouldBe"/> where
    /// the package is compared by name: true with its identity where it opens, true with null
    /// where no file is there, and false where the package cannot be ruled out.
    ///
    /// A PACKAGE WHOSE FILE OPENS AND WILL NOT GIVE ITS ID is true with null where it is on
    /// another volume than the Installer folder (<see cref="OnAnotherVolume"/>), being none of
    /// the candidates.
    ///
    /// FALSE for a package that exists and will not identify otherwise; a read that has not
    /// answered within <see cref="SourceFolderTimeLimit"/>; a package a file could carry the name
    /// of under a root given up for the pass, which is not read; and, where
    /// <paramref name="namesAFileInInstallerFolder"/> is given, a package that would be a file directly in the Installer folder, or where that
    /// cannot be established. It is given for every package but one on a local drive, which
    /// is compared by its identity alone (<see cref="AddSourcePackages"/>).
    ///
    /// WHAT FALSE KEEPS IS WHAT THE PACKAGE WAS READ FOR. Read for the installations answering
    /// for a product code (<see cref="PackagesOpenedBy"/>), it keeps every candidate declaring
    /// that code. Read for the installations not ruled out as second copies
    /// (<see cref="PackagesSecondCopiesOpen"/>), or for an installation recording no cached
    /// package whose record does not show an ordinary installation, or for an ordinary one whose
    /// recorded package code does not read as a GUID both ways (<see cref="LinksOf"/>), it
    /// keeps every installation package the answer about its own product would let through.
    /// Read for one candidate whose name it could be (<see cref="WithPackagesItCouldBe"/>), it
    /// keeps that candidate. Read for a product key no installation accounts for, it keeps what
    /// <see cref="ReadUnlistedKeys"/> sets out. A package on a local drive is never left to be
    /// read by name (<see cref="ComparedByName"/>), so it is read for one of the others.
    ///
    /// THE READ IS MADE UNDER ITS ROOT'S RULES (<see cref="ReadUnderRoot"/>): waited for up to the
    /// time limit, and refused for a root given up for the pass.
    ///
    /// A PACKAGE WHOSE NAME NO FILE CAN CARRY (<see cref="CanNameAFile"/>) is no file in any
    /// folder, and is true with null without being read, whatever its root. The open would
    /// answer with an invalid name rather than with no file there.
    /// </summary>
    private bool ReadSourcePackage(
        string package,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        out FileIdentity? identity,
        out string? givenUp)
    {
        if (!CanNameAFile(package[(package.LastIndexOf('\\') + 1)..]))
        {
            identity = null;
            givenUp = null;
            return true;
        }

        var identities = _fileIdentities!;
        return ReadUnderRoot(
            package,
            () =>
            {
                // Where the test is given, a package that would be a file directly in the
                // Installer folder, or where that is not established, cannot be ruled out.
                if (namesAFileInInstallerFolder is not null && namesAFileInInstallerFolder(package) is not false)
                    return (false, null);

                return identities.ReadOutcomeWithVolume(package, out var read, out var volume) switch
                {
                    FileIdentityRead.Read => (true, read),
                    FileIdentityRead.NamesNothing => (true, (FileIdentity?)null),
                    FileIdentityRead.IdentityUnavailable when OnAnotherVolume(volume, pass) =>
                        (true, (FileIdentity?)null),
                    _ => (false, null),
                };
            },
            pass,
            out identity,
            out givenUp);
    }

    /// <summary>
    /// Makes <paramref name="read"/>, a read of <paramref name="path"/>, under the rules a read
    /// under its root takes: true where it settled, with the value it gave in
    /// <paramref name="value"/>, and false where it did not, or did not answer in time, or its
    /// root is given up for the pass. A read that does not settle is a read that failed, and
    /// counts as one against its root. A source folder's package (<see cref="ReadSourcePackage"/>)
    /// and an <c>InstallSource</c> folder (<see cref="IsNotTheInstallerFolder"/>) are read this way.
    ///
    /// THE READ IS WAITED FOR UP TO THE TIME LIMIT (<see cref="AnswersWithin"/>). A source
    /// folder can be on a server that does not answer, or on a drive that does not, and an
    /// open there waits until Windows gives up; the open itself takes no time limit.
    ///
    /// A ROOT THAT DOES NOT ANSWER COSTS A PASS ONE WAIT. The root, a share, a drive or a path of
    /// any other form (<see cref="RootOf"/>), is given up for the rest of the pass once a read
    /// under it has not answered within the limit, or has answered false only after waiting longer
    /// than <see cref="SourceFolderSlowFailure"/>. Such a read waited on the root itself, as one on
    /// a server that Windows gives up on does. Every later path under a root given up answers false
    /// without being read, so no further read is started there. A drive whose kind has not answered
    /// within the limit is given up the same way (<see cref="KindOf"/>), and so is a root the
    /// pass's caller has stopped waiting for (<see cref="PassAnswers.StopFor"/>).
    ///
    /// READS THAT FAIL ADD UP. A read that answers false within
    /// <see cref="SourceFolderSlowFailure"/> adds the time it took to its root's total of
    /// reads that fail (<see cref="PassAnswers.TimeFailing"/>), however short, and the root is
    /// given up the same way once that total passes <see cref="SourceFolderFailedWaitBudget"/>.
    /// A read that fails at once adds next to nothing, so the total is the time actually spent
    /// on reads that failed.
    ///
    /// AND SO DO ALL THE READS UNDER A ROOT, WHATEVER EACH ANSWERED. Every read adds the time it
    /// took to a second total (<see cref="PassAnswers.TimeReading"/>), and the root is given up the
    /// same way once that total passes <see cref="SourceFolderReadBudget"/>
    /// (<see cref="AnswersWithin"/>). A read that settles adds to this total and not to the first,
    /// so a drive or a share slow to answer every read has its paths read one after another until
    /// those reads add up past the budget, and each wait is told to the pass's caller, which can
    /// stop waiting for the root. Cancelling the pass ends the wait at once.
    ///
    /// WHERE FALSE COMES FROM THE ROOT BEING GIVEN UP, <paramref name="givenUp"/> IS THE ROOT:
    /// for a path under a root already given up, a read that has not answered within the
    /// time limit, a read the caller's stop refused or ended before it answered, and a read
    /// that answered false only after waiting longer than <see cref="SourceFolderSlowFailure"/>,
    /// which waited on the root itself. For every other answer it is null. A read that answers
    /// false sooner gave its own answer, and so did the read that takes its root's reads past
    /// either total.
    /// </summary>
    private bool ReadUnderRoot<T>(
        string path,
        Func<(bool Settled, T Value)> read,
        PassAnswers pass,
        out T? value,
        out string? givenUp)
    {
        value = default;
        givenUp = null;

        var root = RootOf(path);
        if (pass.IsGivenUp(root))
        {
            givenUp = root;
            return false;
        }

        var answered = AnswersWithin(read, root, pass, out var answer, out var took);

        if (!answered)
        {
            givenUp = root;
            return false;
        }

        if (!answer.Settled)
        {
            if (took > SourceFolderSlowFailure)
            {
                pass.GiveUp(root, SourceRootGiveUpRoute.SlowFailure);
                givenUp = root;
                return false;
            }

            var failing = pass.TimeFailing.GetValueOrDefault(root) + took;
            pass.TimeFailing[root] = failing;
            if (failing > SourceFolderFailedWaitBudget) pass.GiveUp(root, SourceRootGiveUpRoute.FailedReadsAddUp);
        }

        value = answer.Value;
        return answer.Settled;
    }

    /// <summary>
    /// Whether <paramref name="volume"/>, the volume a package's file is on, named off the handle
    /// that read the file (<see cref="IFileIdentityReader.ReadOutcomeWithVolume"/>), is another
    /// volume than the Installer folder's (<see cref="PassAnswers.InstallerFolderVolume"/>): the
    /// two different in both their GUID paths and their serial numbers
    /// (<see cref="VolumeName.IsAnotherVolumeThan"/>). Every candidate is a file directly in the
    /// Installer folder, and a file is on one volume only, so a package on another volume is none
    /// of them. Where either volume cannot be named, or the two share a GUID path or a serial
    /// number, the answer is false.
    /// </summary>
    private static bool OnAnotherVolume(VolumeName? volume, PassAnswers pass) =>
        volume is { } packageVolume
        && pass.InstallerFolderVolume.Value is { } installerFolder
        && packageVolume.IsAnotherVolumeThan(installerFolder);

    /// <summary>
    /// Runs <paramref name="read"/>, a read under <paramref name="root"/>, on a thread of its
    /// own and waits for it up to <see cref="SourceFolderTimeLimit"/>: true with its answer
    /// where it answered in time, false where it did not, and in <paramref name="took"/> how
    /// long it was waited for. A read that answers after the limit finishes on its own thread
    /// and its answer is not used. Cancelling ends the wait at once.
    ///
    /// THE ROOT IS GIVEN UP FOR THE PASS (<see cref="PassAnswers.GiveUp"/>) where the caller has
    /// stopped waiting for it, where the read has not answered in time, and where the reads
    /// under the root in this pass, this one among them, have taken longer than
    /// <see cref="SourceFolderReadBudget"/> between them, whatever each answered
    /// (<see cref="PassAnswers.TimeReading"/>). The answer of a read that took its root past the
    /// budget is still used. What a package read answered, and how long it took, can also give
    /// its root up in <see cref="ReadSourcePackage"/>, by a route that outranks the budget's.
    ///
    /// A READ STILL WAITING AFTER <see cref="SourceFolderWaitThreshold"/> IS TOLD TO THE PASS'S
    /// CALLER (<see cref="PassAnswers.WaitingOn"/>), as a <see cref="SourceFolderWait"/> naming
    /// the root, and null is told when the wait ends, answered or not. A wait that cancelling
    /// ends is not told null: whoever shows the wait is already showing the cancel.
    ///
    /// THE CALLER CAN STOP WAITING FOR THE ROOT (<see cref="PassAnswers.StopFor"/>), through that
    /// wait or any other it was told of under the root in this pass, and the root is then given
    /// up for the pass by the stop's own route, which outranks every other the read meets
    /// (<see cref="SourceRootGiveUpRoute.StoppedWaiting"/>). A read waiting there ends at once,
    /// and its answer is used only where it has already come in. No read is started there after
    /// the stop, and a read the stop ends within the threshold is not told.
    /// </summary>
    private bool AnswersWithin<T>(Func<T> read, string root, PassAnswers pass, out T value, out TimeSpan took)
    {
        value = default!;
        took = TimeSpan.Zero;

        var stopped = pass.Stopped(root);
        if (stopped.IsCompleted)
        {
            pass.GiveUp(stopped.Result, SourceRootGiveUpRoute.StoppedWaiting);
            return false;
        }

        var answered = new TaskCompletionSource<(T Value, ExceptionDispatchInfo? Fault)>(
            TaskCreationOptions.RunContinuationsAsynchronously);

        // A background thread, so a read still waiting when the app closes does not keep
        // the process open, and not a thread-pool one, which a read that does not answer
        // would hold until Windows gives up. Nothing escapes the thread: a throw is carried
        // back and thrown again on the calling thread, as it would be from a read made
        // there.
        var reader = new Thread(() =>
        {
            try
            {
                answered.TrySetResult((read(), null));
            }
            catch (Exception ex)
            {
                answered.TrySetResult((default!, ExceptionDispatchInfo.Capture(ex)));
            }
        })
        {
            IsBackground = true,
            Name = "Source package read",
        };
        var started = Clock.GetTimestamp();
        reader.Start();

        // True where the read answers, or the caller stops waiting for the root, within the
        // timeout. Cancelling the pass throws out of the wait, so the end of a wait it ends is
        // not told.
        Task[] answerOrStop = [answered.Task, stopped];
        bool EndsWithin(TimeSpan timeout) =>
            FrameworkTask.WaitAny(answerOrStop, WholeMilliseconds(timeout), pass.CancellationToken) >= 0;

        var notice = SourceFolderWaitThreshold < SourceFolderTimeLimit ? SourceFolderWaitThreshold : SourceFolderTimeLimit;
        var ended = EndsWithin(notice);
        if (!ended && !stopped.IsCompleted)
        {
            pass.WaitCount++;
            pass.WaitingOn?.Invoke(new SourceFolderWait(root, pass.StopFor(root)));
            ended = EndsWithin(SourceFolderTimeLimit - notice);
            pass.WaitingOn?.Invoke(null);
        }

        // Where the answer and the stop have both come in, the answer is used.
        var inTime = ended && answered.Task.IsCompleted;

        took = Clock.GetElapsedTime(started);

        var reading = pass.TimeReading.GetValueOrDefault(root) + took;
        pass.TimeReading[root] = reading;

        // A read the stop ended has not answered either, and the stop's route outranks the
        // time limit's (PassAnswers.GiveUp).
        if (stopped.IsCompleted) pass.GiveUp(stopped.Result, SourceRootGiveUpRoute.StoppedWaiting);
        if (!inTime) pass.GiveUp(root, SourceRootGiveUpRoute.NoAnswer);
        if (reading > SourceFolderReadBudget) pass.GiveUp(root, SourceRootGiveUpRoute.ReadsAddUp);

        if (!inTime) return false;

        var (result, fault) = answered.Task.Result;
        fault?.Throw();
        value = result;
        return true;
    }

    /// <summary>
    /// <paramref name="timeout"/> in whole milliseconds, the unit
    /// <see cref="FrameworkTask.WaitAny(Task[], int, CancellationToken)"/> takes, held between nought and
    /// the longest wait that can be given.
    /// </summary>
    private static int WholeMilliseconds(TimeSpan timeout) => (int)Math.Clamp(timeout.TotalMilliseconds, 0, int.MaxValue);

    /// <summary>
    /// The part of <paramref name="path"/> a server or a drive answers for: <c>\\server\share</c>
    /// for a UNC path and the drive letter with its colon for a path on a drive, read through
    /// a <c>\\?\</c> or <c>\\.\</c> prefix. Any other form is its own root. The pass
    /// compares roots without case.
    /// </summary>
    private static string RootOf(string path)
    {
        if (path.StartsWith(@"\\?\", StringComparison.Ordinal) || path.StartsWith(@"\\.\", StringComparison.Ordinal))
        {
            var rest = path[4..];
            return rest.StartsWith(@"UNC\", StringComparison.OrdinalIgnoreCase)
                ? RootOf(@"\\" + rest[4..])
                : RootOf(rest);
        }

        if (path.StartsWith(@"\\", StringComparison.Ordinal))
        {
            var server = path.IndexOf('\\', 2);
            var share = server < 0 ? -1 : path.IndexOf('\\', server + 1);
            return share < 0 ? path : path[..share];
        }

        return path.Length >= 2 && char.IsAsciiLetter(path[0]) && path[1] == ':' ? path[..2] : path;
    }

    /// <summary>
    /// Whether <paramref name="root"/>, from <see cref="RootOf"/>, is a drive letter and its colon.
    /// The lines naming a drive or share the check waited for or gave up tell a drive from a
    /// share or a path of another form by this same test
    /// (<see cref="Helpers.DisplayHelpers.SourceRootName"/>), so a change here changes what they
    /// call a drive as well as which roots the check asks the kind of (<see cref="KindOf"/>).
    /// </summary>
    internal static bool IsDriveLetter(string root) =>
        root.Length == 2 && char.IsAsciiLetter(root[0]) && root[1] == ':';

    /// <summary>
    /// Whether <paramref name="root"/>, from <see cref="RootOf"/>, is a drive letter that
    /// Windows reports as a local drive (<see cref="KindOf"/>, <see cref="IsLocalKind"/>). A
    /// drive whose kind does not answer within the time limit is not, and neither is a root of
    /// any other form.
    /// </summary>
    private bool IsLocalDrive(string root, PassAnswers pass) =>
        IsDriveLetter(root) && KindOf(root, pass) is { } kind && IsLocalKind(kind);

    /// <summary>
    /// Whether a drive of <paramref name="kind"/> is a local drive: fixed, removable, an
    /// optical drive or a RAM disk.
    /// </summary>
    private static bool IsLocalKind(DriveType kind) =>
        kind is DriveType.Fixed or DriveType.Removable or DriveType.CDRom or DriveType.Ram;

    /// <summary>
    /// Whether the package at <paramref name="package"/> is left to be read for each candidate
    /// whose name it could be (<see cref="WithPackagesItCouldBe"/>): whether it is in a folder on
    /// the network, under a drive letter at which Windows reports no drive, or on an optical or
    /// removable drive that answers that it is not ready or has no media in it, and Windows is set
    /// to follow no symbolic link reached through a network path to this PC or to another network
    /// path (<see cref="RemoteLinksCanBeFollowed"/>).
    ///
    /// A FOLDER ON THE NETWORK IS A SHARE OR A NETWORK DRIVE. A share is known by its
    /// spelling, <c>\\server\share</c> in any form <see cref="RootOf"/> reads. A drive letter
    /// is on the network where Windows reports it as a network drive (<see cref="KindOf"/>).
    ///
    /// A DRIVE LETTER AT WHICH WINDOWS REPORTS NO DRIVE TO THIS PROCESS, such as a stick taken
    /// out, a disc image no longer mounted, a drive since removed, or a letter that names a
    /// drive in another logon session only, a network drive or a substituted folder mapped
    /// without elevation, has a folder that cannot be read now, and the package Windows
    /// Installer opens in a folder is the file there named by <c>PackageName</c>, so it is left
    /// for a candidate whose name it could be. So is a package on a drive Windows reports as
    /// optical or removable that answers that it is not ready or has no media in it
    /// (<see cref="IsNotReady"/>), as a disc drive with no disc in it and a card reader with no
    /// card do: its folder cannot be read now either, whatever the reason.
    ///
    /// A drive letter Windows reports as any other kind is read for every candidate, and so
    /// is a path of any other form and an optical or removable drive that gives any other
    /// answer. A drive whose kind, or whether it is ready, does not answer within the time
    /// limit is given up for the pass, and a package on it that a file could carry the name of is
    /// kept without being read.
    /// </summary>
    private bool ComparedByName(string package, IRegistryReader registry, PassAnswers pass)
    {
        var root = RootOf(package);
        var byName = root.StartsWith(@"\\", StringComparison.Ordinal)
            || (IsDriveLetter(root) && KindOf(root, pass) switch
            {
                DriveType.Network or DriveType.NoRootDirectory => true,
                DriveType.CDRom or DriveType.Removable => IsNotReady(root, pass),
                _ => false,
            });

        return byName && !RemoteLinksCanBeFollowed(registry, pass);
    }

    /// <summary>
    /// Whether the drive <paramref name="drive"/>, a drive letter and its colon, answers within
    /// the time limit that it is not ready or has no media in it
    /// (<see cref="DriveIsNotReadyOf"/>). Asked once per drive per pass, and waited for as
    /// <see cref="KindOf"/> waits: a drive that has not answered by then is given up for the
    /// rest of the pass, and answers false here.
    /// </summary>
    private bool IsNotReady(string drive, PassAnswers pass)
    {
        if (!pass.DrivesNotReady.TryGetValue(drive, out var notReady))
            pass.DrivesNotReady[drive] = notReady =
                AnswersWithin(() => DriveIsNotReadyOf(drive), drive, pass, out var answered, out _) && answered;

        return notReady;
    }

    /// <summary>
    /// Whether Windows may follow a symbolic link reached through a network path to a
    /// target on this PC or on another network path: whether
    /// <c>SymlinkRemoteToLocalEvaluation</c> or <c>SymlinkRemoteToRemoteEvaluation</c>
    /// turns either on, in this PC's own setting or in the policy that sets it
    /// (<see cref="LinkEvaluationKeys"/>). A value that is not there, and one holding 0,
    /// turn nothing on. Any other number, a value of another type and one that will not
    /// read all answer true. Read once per pass.
    ///
    /// WHILE IT ANSWERS TRUE, A PACKAGE ON THE NETWORK IS READ FOR EVERY CANDIDATE. A
    /// symbolic link on a share can carry a program's package name and point at a file in
    /// this PC's Installer folder and, where Windows follows it, that file is the package
    /// whatever its own name.
    /// </summary>
    private static bool RemoteLinksCanBeFollowed(IRegistryReader registry, PassAnswers pass)
    {
        return pass.RemoteLinksFollowed ??= AnyTurnedOn();

        bool AnyTurnedOn()
        {
            foreach (var key in LinkEvaluationKeys)
                foreach (var value in RemoteLinkEvaluationValues)
                {
                    var setting = registry.LocalMachineDwordValue(key, value);
                    if (setting.State == RegistryDwordState.Absent) continue;
                    if (setting is { State: RegistryDwordState.Read, Value: 0 }) continue;
                    return true;
                }

            return false;
        }
    }

    /// <summary>
    /// The keys <see cref="RemoteLinksCanBeFollowed"/> reads: this PC's own setting, and
    /// the policy "Selectively allow the evaluation of a symbolic link", which holds the
    /// same values under the policies key.
    /// </summary>
    private static readonly string[] LinkEvaluationKeys =
    [
        @"SYSTEM\CurrentControlSet\Control\FileSystem",
        @"SOFTWARE\Policies\Microsoft\Windows\Filesystems\NTFS",
    ];

    /// <summary>
    /// The two values that turn on following a symbolic link reached through a network
    /// path: to a target on this PC, and to a target on another network path.
    /// </summary>
    private static readonly string[] RemoteLinkEvaluationValues =
        ["SymlinkRemoteToLocalEvaluation", "SymlinkRemoteToRemoteEvaluation"];

    /// <summary>
    /// What <see cref="DriveKindOf"/> answers within the time limit for
    /// <paramref name="drive"/>, a drive letter and its colon, or null where it has not
    /// answered by then. Asked once per drive per pass, and waited for as a package read
    /// under the drive is (<see cref="AnswersWithin"/>): a drive whose kind has not answered
    /// is given up for the rest of the pass, so none of its packages is read, and the time
    /// it took to answer counts towards <see cref="SourceFolderReadBudget"/> with the drive's
    /// package reads.
    /// </summary>
    private DriveType? KindOf(string drive, PassAnswers pass)
    {
        if (!pass.DriveKinds.TryGetValue(drive, out var kind))
            pass.DriveKinds[drive] = kind =
                AnswersWithin(() => DriveKindOf(drive), drive, pass, out var answered, out _)
                    ? answered
                    : null;

        return kind;
    }

    /// <summary>
    /// The kind of drive the drive letter <c>X:</c> given is, as Windows reports it to this
    /// process.
    /// </summary>
    internal Func<string, DriveType> DriveKindOf { get; init; } = drive =>
        StorageHelpers.GetDriveKind(drive + @"\");

    /// <summary>
    /// Whether the drive letter <c>X:</c> given names a drive that answers that it is not ready
    /// or has no media in it, as Windows reports it to this process
    /// (<see cref="StorageHelpers.IsNotReady"/>).
    /// </summary>
    internal Func<string, bool> DriveIsNotReadyOf { get; init; } = drive =>
        StorageHelpers.IsNotReady(drive + @"\");

    /// <summary>
    /// How long <see cref="ReadSourcePackage"/> waits for one source folder's package to
    /// answer, and <see cref="KindOf"/> for a drive's kind, before the root is given up for
    /// the pass and what depended on it kept. Shorten it and a drive or a server that is
    /// only slow to answer, a hard disk waking from standby among them, has every copy that
    /// depends on it kept in the pass it is slow in. Lengthen it and a root that does not
    /// answer at all costs each pass that much longer.
    /// </summary>
    internal TimeSpan SourceFolderTimeLimit { get; init; } = Durations.FromSeconds(30);

    /// <summary>
    /// How long a source folder's package read can take to answer false before its root is
    /// given up for the pass as well (<see cref="ReadSourcePackage"/>). Raise it and a
    /// server that Windows gives up on sooner is left to be read again, so later packages
    /// under it can wait as long, until the reads that failed there add up to
    /// <see cref="SourceFolderFailedWaitBudget"/>. Lower it and a root that is only slow to
    /// answer that one package will not open is given up with every package under it.
    /// </summary>
    internal TimeSpan SourceFolderSlowFailure { get; init; } = Durations.FromSeconds(5);

    /// <summary>
    /// How long, in one pass, the package reads under one root that each answered false can
    /// add up to before the root is given up for the rest of the pass
    /// (<see cref="ReadSourcePackage"/>). Every such read adds the time it took, however
    /// short. A read that opens its package, or finds no file there, adds nothing to this
    /// total, however long it took, and counts towards <see cref="SourceFolderReadBudget"/>
    /// alone. Lower it and a root whose reads fail is given up sooner, so a copy that depends
    /// on a later package there that would have opened is kept; raise it and such a root
    /// costs each pass that much longer, up to <see cref="SourceFolderReadBudget"/>, which
    /// counts these reads too.
    /// </summary>
    internal TimeSpan SourceFolderFailedWaitBudget { get; init; } = Durations.FromMinutes(1);

    /// <summary>
    /// How long, in one pass, all the reads under one root can add up to before the root is
    /// given up for the rest of the pass (<see cref="AnswersWithin"/>). Every read adds the
    /// time it took, whatever it answered and however short, the read asking a drive its kind
    /// among them (<see cref="KindOf"/>). The read that takes the total past still has its
    /// answer used. Lower it and a root slow to answer every read is given up sooner, so more
    /// of the copies that depend on it are kept; raise it and such a root holds each pass that
    /// much longer.
    /// </summary>
    internal TimeSpan SourceFolderReadBudget { get; init; } = Durations.FromMinutes(5);

    /// <summary>
    /// How long a read under a root can take before it is a wait, and the pass's caller is
    /// told what it is waiting on (<see cref="AnswersWithin"/>). So a read that answers
    /// promptly is never shown. A read is waited for up to <see cref="SourceFolderTimeLimit"/>
    /// whatever this is. Raise it and a read waits that much longer before the caller is
    /// told; lower it and a read that is only not instant flashes a line on screen.
    /// </summary>
    internal TimeSpan SourceFolderWaitThreshold { get; init; } = Durations.FromSeconds(1);

    /// <summary>
    /// The clock <see cref="AnswersWithin"/> times each read on. Every read adds the time it
    /// took on this clock towards <see cref="SourceFolderReadBudget"/>. A package read that
    /// answers false after longer than <see cref="SourceFolderSlowFailure"/> on this clock
    /// gives its root up, and one that answers false sooner adds the time it took on this
    /// clock towards <see cref="SourceFolderFailedWaitBudget"/> (<see cref="ReadSourcePackage"/>).
    /// The waits themselves are timed by the thread that waits, whatever this clock says.
    /// </summary>
    internal TimeProvider Clock { get; init; } = TimeProvider.System;

    /// <summary>
    /// The wait before a Windows Installer list is walked again
    /// (<see cref="WalkRestarts"/>). Null waits on the pass's own token, so a cancel ends
    /// the wait; a test hands in one that records the wait.
    /// </summary>
    internal Action<TimeSpan>? WalkPause { get; init; }

    /// <summary>
    /// The lists a pass walks the patch lists one at a time with
    /// (<see cref="InstallerQueryService.PatchListsOneAtATime"/>): the registry's, unless a test
    /// gives its own.
    /// </summary>
    internal IProductLists ProductLists { get; init; } = RegistryProductLists.Instance;

    /// <summary>
    /// The entries on one installation's source list, network or URL as
    /// <paramref name="sourceType"/> says, in the order Windows lists them, or null where
    /// the list did not read to its end.
    ///
    /// A WALK THAT AN ERROR STOPS IS MADE AGAIN FROM THE FIRST INDEX
    /// (<see cref="WalkRestarts.KeyedWalk"/>), and the first walk that reaches the end is
    /// the list. A walk that ends without an error and short of the end
    /// (<see cref="WalkSources"/>) is taken as it is, a second walk meeting the same entry.
    /// Null, which keeps the file, is the answer wherever the walk taken did not reach the end.
    /// A list that no walk read is walked once each time the pass asks for it again.
    /// </summary>
    private IReadOnlyList<string>? SourcesOf(
        string code, string? sid, MsiInstallContext context, uint sourceType, PassAnswers pass)
    {
        var list = (code, sid, context, sourceType);
        if (pass.SourceListsNoWalkRead.Contains(list)) return WalkSources(code, sid, context, sourceType).Sources;

        var walk = pass.Restarts.KeyedWalk(
            () => WalkSources(code, sid, context, sourceType), walked => !walked.StoppedAtAnError);
        if (walk.StoppedAtAnError) pass.SourceListsNoWalkRead.Add(list);
        return walk.Sources;
    }

    /// <summary>
    /// One walk of a source list from index 0, for <see cref="SourcesOf"/>: the entries, or
    /// null where the walk did not read the list to its end. <c>StoppedAtAnError</c> is true
    /// where an error return ended the walk.
    ///
    /// ONE CALL PER ENTRY, WITH THE BUFFER. Windows keeps the position of the walk
    /// between calls. A call at index 0 starts the walk again, a call at the position
    /// is answered, and a call at any other index answers ERROR_INVALID_PARAMETER. A
    /// success moves the position on by one, and a call made to learn the length alone
    /// is a success too, so do not split a read into that call and a second one at the
    /// same index: the second is then out of sequence at every index after the first.
    /// Microsoft requires every call of one walk to come from the same thread, and this
    /// loop makes them all with nothing awaited between them.
    ///
    /// ONLY <see cref="MsiError.NoMoreItems"/> ENDS THE LIST. Every other return ends the
    /// walk with the list unread, and so does a list that runs past
    /// <see cref="MaxSourceIndex"/> without ending, since what lies beyond it is unread.
    /// The index moves on only after a success, so no entry is passed over.
    ///
    /// <see cref="MsiError.MoreData"/> from an entry longer than the buffer, an entry that
    /// reads as empty and a list that runs past <see cref="MaxSourceIndex"/> are not
    /// errors a second walk gets past: the entry is the same on every walk.
    /// </summary>
    private (IReadOnlyList<string>? Sources, bool StoppedAtAnError) WalkSources(
        string code, string? sid, MsiInstallContext context, uint sourceType)
    {
        var options = MsiSourceListOptions.Product | sourceType;
        var sources = new List<string>();
        var buffer = new char[SourceBufferLength];

        for (uint index = 0; index < MaxSourceIndex; index++)
        {
            // Cleared per entry, so a length reported longer than what was written
            // reads as nulls and not as the tail of the entry before.
            Array.Clear(buffer);

            uint length = (uint)buffer.Length;
            var error = _msi.EnumSources(code, sid, context, options, index, buffer, ref length);
            if (error == MsiError.NoMoreItems) return (sources, false);
            if (error == MsiError.MoreData) return (null, false);
            if (error != MsiError.Success) return (null, true);

            var source = new string(buffer, 0, (int)Math.Min(length, (uint)buffer.Length)).TrimEnd('\0');
            if (source.Length == 0) return (null, false);
            sources.Add(source);
        }

        return (null, false);
    }

    /// <summary>
    /// Whether an installation's source list names a media package path, the package's folder on
    /// its installation media, answered in <paramref name="named"/>: true where the API's answer
    /// for <see cref="MsiInstallProperty.MediaPackagePath"/> is not empty, or the
    /// <c>MediaPackage</c> value of the list's <c>Media</c> key, <paramref name="media"/>, holds
    /// text, a key that is not there naming none. Only whether a path is named is used
    /// (<see cref="AddPackagesAtSources"/>), and its text is not read as a folder, so either
    /// reading naming one is enough.
    ///
    /// FALSE, WHICH KEEPS THE FILE, for a read of the property that fails and a key that will not
    /// read (<see cref="SourceRefusal.WouldNotRead"/>), and for a <c>MediaPackage</c> value of a
    /// type other than a string where <paramref name="forms"/> refuses it
    /// (<see cref="SourceRefusal.FormMedia"/>); where it does not, such a value counts as a path
    /// named. <paramref name="refusal"/>
    /// says which kind of check answered false, and is <see cref="SourceRefusal.None"/> where the
    /// answer is true.
    /// </summary>
    private bool NamesAMediaPackagePath(
        string code, string? sid, MsiInstallContext context, RegistryKeyValues media, SourceForms forms,
        out bool named, out SourceRefusal refusal)
    {
        named = false;

        // Read once, beside the list's keys just read: a read made again after an error would be
        // made while the record may be changing.
        var answered = InstallerQueryService.ReadSourceListProperty(
            _msi, code, sid, context, MsiSourceListOptions.Product, MsiInstallProperty.MediaPackagePath,
            WalkRestarts.ReadsOnce);
        if (answered.Unreadable) return Refuse(SourceRefusal.WouldNotRead, out refusal);

        named = answered.Value.TrimEnd('\0').Length > 0;
        if (media.Presence != RegistryKeyPresence.Absent)
        {
            if (media.Presence != RegistryKeyPresence.Present || media.Values is null)
                return Refuse(SourceRefusal.WouldNotRead, out refusal);

            var value = ValueNamed(media.Values, "MediaPackage", out var count);
            if (count != 0)
            {
                if (value?.Text is { } stored) named |= stored.Length > 0;
                else if (forms.HeldByName()) named = true;
                else return Refuse(SourceRefusal.FormMedia, out refusal);
            }
        }

        refusal = SourceRefusal.None;
        return true;
    }

    /// <summary>
    /// Whether one installation's source list is shown to hold no media source, the disks the
    /// media search looks on: its <c>Media</c> key, <paramref name="media"/>, is not there or
    /// holds no disk entry, a value named by a number, and <c>MsiSourceListEnumMediaDisks</c>
    /// answers that there is no disk at the first index. Any other answer from either, and the
    /// two disagreeing, is false, and the list keeps every candidate the package could be by
    /// its name (<see cref="AddSourcePackages"/>). A key that will not read does not reach
    /// here, its media package path having already kept the file (<see cref="NamesAMediaPackagePath"/>).
    /// An answer that is neither a disk nor the end of the list is asked for again
    /// (<see cref="WalkRestarts.KeyedWalk"/>), and the first that is one of those is taken.
    /// </summary>
    private bool HasNoMediaSource(
        string code, string? sid, MsiInstallContext context, RegistryKeyValues media, PassAnswers pass)
    {
        if (media.Presence != RegistryKeyPresence.Absent)
        {
            if (media.Presence != RegistryKeyPresence.Present || media.Values is null) return false;
            foreach (var value in media.Values)
                if (value.Name.Length > 0 && value.Name.All(char.IsAsciiDigit)) return false;
        }

        return pass.Restarts.KeyedWalk(
            () => _msi.EnumMediaDisks(code, sid, context, MsiSourceListOptions.Product, 0, out _),
            answer => answer is MsiError.NoMoreItems or MsiError.Success) == MsiError.NoMoreItems;
    }

    /// <summary>
    /// Adds to <paramref name="folders"/> the folder Windows Installer used last as the source of
    /// one installation of a product, the one it tries first, as the API answers it and as the
    /// <c>SourceList</c> key's values, <paramref name="sourceList"/>, hold it, each unless the same
    /// text is already among them. Neither reading adds a folder where it names no source used
    /// last, Windows Installer then going straight to the list, or names a web address
    /// (<see cref="IsWebAddress"/>), which has no folder to compare.
    ///
    /// THE API ANSWERS THE TYPE AND THE TEXT AS TWO PROPERTIES, AND THE REGISTRY HOLDS THEM AS ONE
    /// VALUE, <c>LastUsedSource</c>: the source's type, its index on the list and its text, each
    /// followed by a ';' but the last. The value is split at its first two ';' alone, since the
    /// folder after them can hold one. Windows Installer finds the source used last by that index
    /// on the list, whose folders are compared as well, and the text of each reading is compared
    /// beside them as a folder of its own.
    ///
    /// THE FOLDER IS NOT LOOKED FOR ON THE LIST. Its package is compared in
    /// <see cref="AddPackagesAtSources"/> like that of a folder on the list, so whichever
    /// spelling Windows Installer recorded, case included, the file that path opens is the
    /// one compared.
    ///
    /// FALSE, WHICH KEEPS THE FILE, for: a read through the API that fails
    /// (<see cref="SourceRefusal.WouldNotRead"/>); and, where <paramref name="forms"/> refuses it,
    /// a <c>LastUsedSource</c> value that is not a string or holds fewer than two ';'
    /// (<see cref="SourceRefusal.FormOther"/>), and a reading that is neither a web address nor a
    /// folder compared (<see cref="UsedLastFolder"/>). Where it does not, none of those adds a
    /// folder.
    /// <paramref name="refusal"/> says which kind of check answered false, and is
    /// <see cref="SourceRefusal.None"/> where the answer is true.
    /// </summary>
    private bool AddSourceUsedLast(
        string code,
        string? sid,
        MsiInstallContext context,
        IReadOnlyList<RegistryValue> sourceList,
        List<string> folders,
        SourceForms forms,
        out SourceRefusal refusal)
    {
        // Read once, beside the list's keys just read: a read made again after an error would be
        // made while the record may be changing.
        var source = InstallerQueryService.ReadSourceListProperty(
            _msi, code, sid, context, MsiSourceListOptions.Product, MsiInstallProperty.LastUsedSource,
            WalkRestarts.ReadsOnce);
        var type = InstallerQueryService.ReadSourceListProperty(
            _msi, code, sid, context, MsiSourceListOptions.Product, MsiInstallProperty.LastUsedType,
            WalkRestarts.ReadsOnce);
        if (source.Unreadable || type.Unreadable) return Refuse(SourceRefusal.WouldNotRead, out refusal);

        var answeredFolder = source.Value.TrimEnd('\0');
        var answeredType = type.Value.TrimEnd('\0');
        if (answeredFolder.Length != 0 || answeredType.Length != 0)
        {
            if (UsedLastFolder(answeredType, answeredFolder, out var form) is { } folder) AddFolder(folders, folder);
            else if (!forms.HeldByName()) return Refuse(form, out refusal);
        }

        var stored = ValueNamed(sourceList, MsiInstallProperty.LastUsedSource, out var count);
        if (count > 0 && stored?.Text is null)
        {
            if (!forms.HeldByName()) return Refuse(SourceRefusal.FormOther, out refusal);
        }
        else if (stored?.Text is { Length: > 0 } text)
        {
            var parts = text.Split(';', 3);
            var form = SourceRefusal.FormOther;
            if (parts.Length == 3 && UsedLastFolder(parts[0], parts[2], out form) is { } folder) AddFolder(folders, folder);
            else if (!forms.HeldByName()) return Refuse(form, out refusal);
        }

        refusal = SourceRefusal.None;
        return true;
    }

    /// <summary>
    /// The folder one reading of the source used last names, given its type and its text: an
    /// empty string for a URL source that is a web address (<see cref="IsWebAddress"/>), the text
    /// for a network or a media source, each naming a folder, where it is in a form compared; or
    /// null, for a source in a form not compared: a URL source other than a web address
    /// (<see cref="SourceRefusal.FormUrl"/>), a source of any other kind, a network or media source
    /// with no text, and a folder holding a null or starting neither with a drive letter, a ':'
    /// and a '\' nor with two '\' (<see cref="SourceRefusal.FormOther"/>), and a folder holding a
    /// '%' (<see cref="SourceRefusal.FormVariable"/>), for the reasons a list entry like it is not
    /// compared. <paramref name="refusal"/> says which, and is <see cref="SourceRefusal.None"/>
    /// for every other answer.
    /// </summary>
    private static string? UsedLastFolder(string type, string text, out SourceRefusal refusal)
    {
        if (string.Equals(type, "u", StringComparison.Ordinal) && IsWebAddress(text))
        {
            refusal = SourceRefusal.None;
            return string.Empty;
        }

        // A media source names a folder too, on the disc or stick the installation came from,
        // and it is compared as a network source's folder is.
        if (type is not ("n" or "m"))
            return Refused(type == "u" ? SourceRefusal.FormUrl : SourceRefusal.FormOther, out refusal);

        if (text.Contains('%')) return Refused(SourceRefusal.FormVariable, out refusal);
        if (text.Length == 0 || text.Contains('\0') || !IsOnADriveOrAShare(text))
            return Refused(SourceRefusal.FormOther, out refusal);

        refusal = SourceRefusal.None;
        return text;
    }

    /// <summary>
    /// Adds to <paramref name="folders"/> the folder one installation of a product records as its
    /// <c>InstallSource</c>, the one its package was installed from, as the API answers it and as
    /// the installation's <c>InstallProperties</c> key (<see cref="InstallPropertiesKeyPath"/>)
    /// holds it, each unless the same text is already among them. Windows Installer puts that
    /// folder on the list when it installs the product, and the list can change afterwards, so
    /// the folder is compared whether or not the list still holds it. A reading that is empty
    /// adds none, and so does one that is a web address (<see cref="IsWebAddress"/>), which has no
    /// folder to compare.
    ///
    /// THE KEY HOLDS IT AS ONE VALUE, a REG_SZ, or a REG_EXPAND_SZ whose text holds no '%', which
    /// expansion leaves as it stands, and a key holding no <c>InstallSource</c> names none.
    ///
    /// A KEY THAT IS NOT THERE NAMES NONE ONLY FOR AN INSTALLATION WHOSE RECORDED PACKAGE CODE
    /// READS (<see cref="RecordedPackageCode"/>, <see cref="BothPackageCodesItsRecordHolds"/>).
    /// Such an installation has no cached package on record, and Windows Installer opens what its
    /// sources name. Its lost cached package carries that code, and a file carrying it is kept as
    /// the one that can put the installation right (<see cref="LinksOf"/>,
    /// <see cref="AsAnUndeclaredPackage"/>).
    ///
    /// FALSE, WHICH KEEPS THE FILE, for: a read through the API that fails, a key that will not
    /// read, and a context or account that will not make its path
    /// (<see cref="SourceRefusal.WouldNotRead"/>); a key that is not there where the recorded
    /// package code does not read (<see cref="SourceRefusal.RegistryDiffersAtInstallProperties"/>);
    /// and, where <paramref name="forms"/> refuses it, a key holding the value more than once, as
    /// another type, or as a REG_EXPAND_SZ holding a '%' (<see cref="SourceRefusal.FormOther"/>),
    /// and a reading holding a '%' (<see cref="SourceRefusal.FormVariable"/>) or a null, or
    /// starting neither with a drive letter, a ':' and a '\' nor with two '\'
    /// (<see cref="SourceRefusal.FormOther"/>). Only those two forms of folder are compared, so a
    /// URL other than a web address and any form not named here add no folder. <paramref
    /// name="refusal"/> says which kind of check answered false, and is
    /// <see cref="SourceRefusal.None"/> where the answer is true.
    /// </summary>
    private bool AddInstallSource(
        IRegistryReader registry,
        string code,
        string? sid,
        MsiInstallContext context,
        PassAnswers pass,
        List<string> folders,
        SourceForms forms,
        out SourceRefusal refusal)
    {
        // Read once, beside the list's keys just read: a read made again after an error would be
        // made while the record may be changing.
        var read = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.InstallSource, WalkRestarts.ReadsOnce);
        if (read.Unreadable) return Refuse(SourceRefusal.WouldNotRead, out refusal);

        if (InstallPropertiesKeyPath(code, sid, context) is not { } path)
            return Refuse(SourceRefusal.WouldNotRead, out refusal);

        var key = registry.LocalMachineValues(path, pass.CancellationToken);
        var stored = string.Empty;
        if (key.Presence == RegistryKeyPresence.Absent)
        {
            if (RecordedPackageCode(code, sid, context, pass.Restarts, pass.CancellationToken) is null
                && BothPackageCodesItsRecordHolds(code, sid, context, pass.Restarts, pass.CancellationToken).Count == 0)
                return Refuse(SourceRefusal.RegistryDiffersAtInstallProperties, out refusal);
        }
        else if (key.Presence != RegistryKeyPresence.Present || key.Values is null)
        {
            return Refuse(SourceRefusal.WouldNotRead, out refusal);
        }
        else if (ValueNamed(key.Values, MsiInstallProperty.InstallSource, out var count) is var value && count != 0)
        {
            if (count == 1 && value is { Text: { } text } held
                && (held.Kind == RegistryValueKind.String
                    || (held.Kind == RegistryValueKind.ExpandString && !text.Contains('%'))))
                stored = text;
            else if (!forms.HeldByName()) return Refuse(SourceRefusal.FormOther, out refusal);
        }

        return AddInstallSourceFolder(read.Value.TrimEnd('\0'), folders, forms, out refusal)
            && AddInstallSourceFolder(stored, folders, forms, out refusal);
    }

    /// <summary>
    /// Adds <paramref name="reading"/>, one reading of an installation's <c>InstallSource</c>, to
    /// <paramref name="folders"/> as <see cref="AddInstallSource"/> takes it: nothing for an empty
    /// reading or a web address, nothing for one holding a '%', a null or in a form not compared
    /// where <paramref name="forms"/> does not refuse it, and false, which keeps the file, where
    /// it does.
    /// </summary>
    private static bool AddInstallSourceFolder(
        string reading, List<string> folders, SourceForms forms, out SourceRefusal refusal)
    {
        if (reading.Length == 0 || IsWebAddress(reading))
        {
            refusal = SourceRefusal.None;
            return true;
        }

        var form = reading.Contains('%') ? SourceRefusal.FormVariable
            : reading.Contains('\0') || !IsOnADriveOrAShare(reading) ? SourceRefusal.FormOther
            : SourceRefusal.None;
        if (form == SourceRefusal.None) AddFolder(folders, reading);
        else if (!forms.HeldByName()) return Refuse(form, out refusal);

        refusal = SourceRefusal.None;
        return true;
    }

    /// <summary>
    /// Adds <paramref name="folder"/> to <paramref name="folders"/> where it is not empty and the
    /// same text, compared ordinally, is not already among them.
    /// </summary>
    private static void AddFolder(List<string> folders, string folder)
    {
        if (folder.Length > 0 && !folders.Contains(folder, StringComparer.Ordinal)) folders.Add(folder);
    }

    /// <summary>
    /// The folder an installation with no source list records as its <c>InstallSource</c>, read
    /// through the API and from its <c>InstallProperties</c> key, already read as
    /// <paramref name="properties"/> (<see cref="AsksAndFindsNoPackage"/>): the folder; an empty
    /// string where the two agree that there is none, or that it is a web address
    /// (<see cref="IsWebAddress"/>), which has no folder to compare; or null, which keeps the file.
    ///
    /// NULL for: a read through the API that fails; a key that is not there or will not read; a
    /// key whose <c>InstallSource</c> is not one REG_SZ holding the API's text, or which holds one
    /// where the API answers none; a folder holding a '%' or a null; and a folder that starts
    /// neither with a drive letter, a ':' and a '\' nor with two '\'. A REG_EXPAND_SZ is refused
    /// even where its text is the same, being a value its reader may expand in the reader's own
    /// environment. Only those two forms of folder are compared, so a URL other than a web address
    /// and any form not named here keep the file. A web address is taken as one only where the key
    /// agrees with the API. <paramref name="refusal"/> says which kind of check answered null, and
    /// is <see cref="SourceRefusal.None"/> for every other answer.
    /// </summary>
    private string? InstallSourceIn(
        RegistryKeyValues properties, string code, string? sid, MsiInstallContext context, out SourceRefusal refusal)
    {
        // Read once: the answer is compared with registry keys read before it, so a value
        // read again after an error would be compared with keys read while the record may
        // have been changing.
        var read = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.InstallSource, WalkRestarts.ReadsOnce);
        if (read.Unreadable) return Refused(SourceRefusal.WouldNotRead, out refusal);

        var folder = read.Value.TrimEnd('\0');

        if (properties.Presence != RegistryKeyPresence.Present || properties.Values is null)
            return Refused(KeyRefusal(properties, SourceRefusal.RegistryDiffersAtInstallProperties), out refusal);

        var stored = ValueNamed(properties.Values, MsiInstallProperty.InstallSource, out var count);
        var agrees = count == 0
            ? folder.Length == 0
            : count == 1
                && stored is { Kind: RegistryValueKind.String } value
                && string.Equals(value.Text, folder, StringComparison.Ordinal);
        if (!agrees) return Refused(SourceRefusal.RegistryDiffersAtInstallSource, out refusal);

        if (IsWebAddress(folder))
        {
            refusal = SourceRefusal.None;
            return string.Empty;
        }

        if (folder.Contains('%')) return Refused(SourceRefusal.FormVariable, out refusal);
        if (folder.Length > 0 && (folder.Contains('\0') || !IsOnADriveOrAShare(folder)))
            return Refused(SourceRefusal.FormOther, out refusal);

        refusal = SourceRefusal.None;
        return folder;
    }

    /// <summary>
    /// The kind of check a registry key, <paramref name="key"/>, failed for
    /// <see cref="AddSourcePackages"/>: <see cref="SourceRefusal.WouldNotRead"/> where it would
    /// not read, and otherwise <paramref name="differs"/>, the key being absent
    /// or holding what it holds otherwise than Windows Installer answers.
    /// </summary>
    private static SourceRefusal KeyRefusal(
        RegistryKeyValues key, SourceRefusal differs = SourceRefusal.RegistryDiffersAtSourceList) =>
        key.Presence == RegistryKeyPresence.Absent
        || (key.Presence == RegistryKeyPresence.Present && key.Values is not null)
            ? differs
            : SourceRefusal.WouldNotRead;

    /// <summary>
    /// Whether <paramref name="folder"/> starts with a drive letter, a ':' and a '\', or
    /// with two '\': the two forms of folder this check compares, on a source list, as the
    /// source used last and as an <c>InstallSource</c> alike.
    /// </summary>
    private static bool IsOnADriveOrAShare(string folder) =>
        (folder.Length >= 3 && char.IsAsciiLetter(folder[0]) && folder[1] == ':' && folder[2] == '\\')
        || folder.StartsWith(@"\\", StringComparison.Ordinal);

    /// <summary>
    /// Whether <paramref name="source"/> is a web address: text starting with "http://" or
    /// "https://", the scheme's letters in either case and ASCII only. Windows Installer
    /// downloads the package at such an address to a cache location of its own before it
    /// uses it (Microsoft, "Downloading an Installation from the Internet"), so the package
    /// is whatever the web server there sends, and no folder is compared for it. A '%' or a
    /// null after the scheme leaves it an address on a web server, so neither is tested for
    /// here. Text in any other form is not one, a FILE address included, which is a path in
    /// another spelling.
    /// </summary>
    private static bool IsWebAddress(string source) =>
        StartsWithAsciiIgnoringCase(source, "http://") || StartsWithAsciiIgnoringCase(source, "https://");

    /// <summary>
    /// Whether <paramref name="text"/> starts with <paramref name="prefix"/>, ASCII letters
    /// compared without case and every other character as it is, so only a scheme spelt in
    /// ASCII matches.
    /// </summary>
    private static bool StartsWithAsciiIgnoringCase(string text, string prefix) =>
        text.Length >= prefix.Length && Ascii.EqualsIgnoreCase(text.AsSpan(0, prefix.Length), prefix);

    /// <summary>
    /// Adds to <paramref name="folders"/> the text of every value of a source list's <c>Net</c>
    /// key, <paramref name="net"/>, whatever its name, each unless the same text is already among
    /// them. Windows Installer tries a value past a gap in the numbering and a value whose name is
    /// not a number, neither of which the API's walk of the list returns, so every value is taken.
    /// A key that is not there adds none. The text is compared as stored.
    ///
    /// A value is held to the terms an entry the API returns is held to
    /// (<see cref="AddPackagesAtSources"/>), and one in a form not compared adds no folder: one
    /// holding a '%' (<see cref="SourceRefusal.FormVariable"/>), and one that is not a REG_SZ or a
    /// REG_EXPAND_SZ, holds a null or starts neither with a drive letter, a ':' and a '\' nor with
    /// two '\' (<see cref="SourceRefusal.FormOther"/>).
    ///
    /// FALSE, WHICH KEEPS THE FILE, for a key that will not read
    /// (<see cref="SourceRefusal.WouldNotRead"/>), and for such a value where
    /// <paramref name="forms"/> refuses it. <paramref name="refusal"/> says which kind of check
    /// answered false, and is <see cref="SourceRefusal.None"/> where the answer is true.
    /// </summary>
    private static bool AddStoredFolders(
        RegistryKeyValues net, List<string> folders, SourceForms forms, out SourceRefusal refusal)
    {
        refusal = SourceRefusal.None;
        if (net.Presence == RegistryKeyPresence.Absent) return true;
        if (net.Presence != RegistryKeyPresence.Present || net.Values is null)
            return Refuse(SourceRefusal.WouldNotRead, out refusal);

        foreach (var value in net.Values)
        {
            var entry = value.Kind is RegistryValueKind.String or RegistryValueKind.ExpandString ? value.Text : null;
            var form = entry is null ? SourceRefusal.FormOther
                : entry.Contains('%') ? SourceRefusal.FormVariable
                : entry.Contains('\0') || !IsOnADriveOrAShare(entry) ? SourceRefusal.FormOther
                : SourceRefusal.None;
            if (form == SourceRefusal.None) AddFolder(folders, entry!);
            else if (!forms.HeldByName()) return Refuse(form, out refusal);
        }

        return true;
    }

    /// <summary>
    /// Whether every value of a source list's <c>URL</c> key, <paramref name="urlKey"/>, whatever
    /// its name, is a web address (<see cref="IsWebAddress"/>), which is not compared and keeps
    /// nothing, as an entry the API returns is read. A key that is not there holds none. False,
    /// which keeps the file, for a key that will not read
    /// (<see cref="SourceRefusal.WouldNotRead"/>), and, where <paramref name="forms"/> refuses it,
    /// for a value that is not a string or holds any other text
    /// (<see cref="SourceRefusal.FormUrl"/>). <paramref name="refusal"/> says which, and is
    /// <see cref="SourceRefusal.None"/> where the answer is true.
    /// </summary>
    private static bool HoldsOnlyWebAddresses(
        RegistryKeyValues urlKey, SourceForms forms, out SourceRefusal refusal)
    {
        refusal = SourceRefusal.None;
        if (urlKey.Presence == RegistryKeyPresence.Absent) return true;
        if (urlKey.Presence != RegistryKeyPresence.Present || urlKey.Values is null)
            return Refuse(SourceRefusal.WouldNotRead, out refusal);

        foreach (var value in urlKey.Values)
            if ((value.Text is not { } url || !IsWebAddress(url)) && !forms.HeldByName())
                return Refuse(SourceRefusal.FormUrl, out refusal);

        return true;
    }

    /// <summary>
    /// Adds to <paramref name="packageNames"/> the package name the values of the
    /// <c>SourceList</c> key, <paramref name="sourceList"/>, hold, unless the same text is already
    /// there. False, which keeps the file, where they hold no <c>PackageName</c> value, more than
    /// one, or one of any type but REG_SZ, and where the name is empty or holds a '\', a '/', a
    /// ':', a '%' or a null (<see cref="SpellsMoreThanAName"/>), as the API's name is held to.
    ///
    /// A REG_EXPAND_SZ IS NOT TAKEN, even where its text is the API's. With the name stored that
    /// way, Windows Installer looks for a file named by what <c>MsiSourceListGetInfo</c> answers,
    /// which is not what <c>MsiGetProductInfoEx</c>, the API's reading here, gives, so neither
    /// reading is the name looked for.
    /// </summary>
    private static bool AddStoredPackageName(IReadOnlyList<RegistryValue> sourceList, List<string> packageNames)
    {
        var stored = ValueNamed(sourceList, MsiInstallProperty.PackageName, out var count);
        if (count != 1 || stored is not { Kind: RegistryValueKind.String, Text: { Length: > 0 } name }
            || SpellsMoreThanAName(name))
            return false;

        if (!packageNames.Contains(name, StringComparer.Ordinal)) packageNames.Add(name);
        return true;
    }

    /// <summary>
    /// What one read of an installation's sources does with a source in a form not compared: held by
    /// the package name where <paramref name="byName"/> answers true, and otherwise refused. It is asked
    /// only where such a source is met.
    /// </summary>
    private sealed class SourceForms(Func<bool> byName)
    {
        /// <summary>Whether any source has been held by name.</summary>
        internal bool Held { get; private set; }

        /// <summary>True where the source met is held by name, false where it refuses.</summary>
        internal bool HeldByName()
        {
            var held = byName();
            Held |= held;
            return held;
        }
    }

    /// <summary>
    /// Adds to <paramref name="names"/> every package name one installation's record gives: the API's
    /// <c>PackageName</c> and the <c>SourceList</c> key's (<see cref="AddStoredPackageName"/>), with the
    /// key and what it holds in <paramref name="listKey"/> and <paramref name="sourceList"/>. Answers
    /// <see cref="SourceRefusal.None"/> only where each name is one plain name
    /// (<see cref="SpellsMoreThanAName"/>), and otherwise what kept them from being read.
    /// </summary>
    private SourceRefusal ReadPackageNames(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, IRegistryReader registry,
        List<string> names, out KeyAt listKey, out IReadOnlyList<RegistryValue> sourceList)
    {
        listKey = default!;
        sourceList = [];
        var name = InstallerQueryService.ReadProductProperty(
            _msi, code, sid, context, MsiInstallProperty.PackageName, pass.Restarts);
        if (name.Unreadable) return SourceRefusal.WouldNotRead;

        // A package name holding a '\', a '/' or a ':' names a folder, a drive or a stream
        // as well as a file, so the file it opens need not be the one its last part spells.
        // A package name holding a '%' names a variable, which whoever reads the name may expand
        // in its own environment, and one holding a null is cut short at the null wherever it is
        // read as a path.
        var packageName = name.Value.TrimEnd('\0');
        if (packageName.Length == 0 || SpellsMoreThanAName(packageName)) return SourceRefusal.FormPackageName;

        if (SourceListKeyPath(code, sid, context) is not { } key) return SourceRefusal.WouldNotRead;

        // A SourceList key that is not there leaves no registry list to read beside the API's
        // answer (KeyRefusal).
        var stored = ValuesOf(registry, key, pass.CancellationToken);
        if (stored.Presence != RegistryKeyPresence.Present || stored.Values is null) return KeyRefusal(stored);

        // The API and the key can hold a name differently, and Windows Installer can look where only
        // one of them says, so each name either gives is taken.
        names.Add(packageName);
        if (!AddStoredPackageName(stored.Values, names)) return SourceRefusal.FormPackageName;

        listKey = key;
        sourceList = stored.Values;
        return SourceRefusal.None;
    }

    /// <summary>
    /// Adds to <paramref name="byName"/> every package name one installation's record gives
    /// (<see cref="ReadPackageNames"/>), to be compared by name alone (<see cref="PackageByName"/>).
    /// False, which the caller answers by keeping every candidate, where there is no registry reader or
    /// the names are not read.
    ///
    /// WINDOWS INSTALLER OPENS AT A SOURCE THE FILE THE PACKAGE NAME NAMES, so where an
    /// installation's sources are not all read, a candidate that could carry that name is one it could
    /// open there.
    /// </summary>
    private bool AddPackageNamesToHold(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, string? givenUp,
        List<PackageByName> byName)
    {
        var names = new List<string>();
        if (_registry is null
            || ReadPackageNames(code, sid, context, pass, _registry, names, out _, out _) != SourceRefusal.None)
            return false;

        foreach (var one in names) byName.Add(new PackageByName(null, one, givenUp));
        return true;
    }

    /// <summary>
    /// The value named <paramref name="name"/> among <paramref name="values"/>, or null
    /// where none is, and in <paramref name="count"/> how many values carry that name,
    /// compared without case as the registry compares value names.
    /// </summary>
    private static RegistryValue? ValueNamed(IReadOnlyList<RegistryValue> values, string name, out int count)
    {
        RegistryValue? found = null;
        count = 0;
        foreach (var value in values)
        {
            if (!string.Equals(value.Name, name, StringComparison.OrdinalIgnoreCase)) continue;
            found = value;
            count++;
        }

        return found;
    }

    /// <summary>
    /// Where this check reads a product's <c>SourceList</c> key from, in one account and
    /// context: the product's key (<see cref="ProductKeyPath"/>), then <c>SourceList</c>.
    /// The network entries are read from its <c>Net</c> key and the URL entries from its
    /// <c>URL</c> key, each value named by the entry's number from 1. A key not found there
    /// keeps the file. Null, which keeps the file, wherever <see cref="ProductKeyPath"/> is.
    /// </summary>
    private static KeyAt? SourceListKeyPath(string code, string? sid, MsiInstallContext context) =>
        ProductKeyPath(code, sid, context)?.Below("SourceList");

    /// <summary>
    /// Where the key a product is published under is, in one account and context, which
    /// holds its <c>PackageCode</c> and its <c>SourceList</c> key
    /// (<see cref="SourceListKeyPath"/>). Per machine, in HKLM,
    /// <c>SOFTWARE\Classes\Installer\Products</c> and the code in its packed form; per user
    /// and managed, the same below
    /// <c>SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\&lt;SID&gt;\Installer</c>
    /// in HKLM; per user and unmanaged, <c>Software\Microsoft\Installer\Products</c> and the
    /// code in its packed form in the account's own hive, which Windows Installer keeps there
    /// and not in HKLM.
    ///
    /// NULL, WHICH KEEPS THE FILE, for any other context, per machine with an account, per
    /// user without one, and a code or an account that will not make a key name. An account is
    /// taken only as 'S-' followed by digits and hyphens, so no account names a key outside its
    /// own. Which account's hive is read is not decided here. For an installation the caller's
    /// enumeration listed, a per-user-unmanaged key is read only for the account this process
    /// runs as (<see cref="AddSourcePackages"/>, <see cref="RecordedPackageCode"/>). For a product
    /// key no installation accounts for, it is read in the hive of the account the key sits
    /// under, where that hive is loaded (<see cref="SourceListAt"/>).
    /// </summary>
    private static KeyAt? ProductKeyPath(string code, string? sid, MsiInstallContext context)
    {
        var packed = InstallerQueryService.PackRegistryCode(code);
        if (packed is null) return null;

        if (context == MsiInstallContext.Machine && sid is null)
            return new KeyAt(null, $@"SOFTWARE\Classes\Installer\Products\{packed}");

        if (context == MsiInstallContext.UserManaged && InstallerQueryService.IsAccount(sid))
            return new KeyAt(
                null, $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\{sid}\Installer\Products\{packed}");

        if (context == MsiInstallContext.UserUnmanaged && InstallerQueryService.IsAccount(sid))
            return new KeyAt(sid, $@"Software\Microsoft\Installer\Products\{packed}");

        return null;
    }

    /// <summary>
    /// A registry key this check reads: <see cref="Path"/> in HKLM where <see cref="Account"/> is
    /// null, and in that account's own hive, under HKEY_USERS, where it is not
    /// (<see cref="ValuesOf"/>).
    /// </summary>
    private readonly record struct KeyAt(string? Account, string Path)
    {
        /// <summary>The subkey <paramref name="name"/> of this key, in the same hive.</summary>
        public KeyAt Below(string name) => this with { Path = Path + @"\" + name };
    }

    /// <summary>
    /// Every value of <paramref name="key"/>, read through <paramref name="registry"/> from HKLM
    /// or from its account's hive as it says.
    /// </summary>
    private static RegistryKeyValues ValuesOf(IRegistryReader registry, KeyAt key, CancellationToken cancellationToken) =>
        key.Account is null
            ? registry.LocalMachineValues(key.Path, cancellationToken)
            : registry.UserValues(key.Account, key.Path, cancellationToken);

    /// <summary>
    /// The HKLM path this check reads a product installation's <c>InstallProperties</c>
    /// key from: <c>SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData</c>, then
    /// the account subtree <see cref="InstallerQueryService.UserDataAccount"/> names,
    /// <c>S-1-5-18</c> per machine or the account per user, then <c>Products</c>, the code
    /// in its packed form and <c>InstallProperties</c>. A key not found at this path keeps
    /// the file.
    ///
    /// NULL, WHICH KEEPS THE FILE, per machine with an account, per user without one, and
    /// for a code or an account that will not make a key name. A per-user unmanaged
    /// installation's key is here in HKLM, whichever account it is in:
    /// <see cref="AddSourcePackages"/> reads it where its cached package reads as none, and for
    /// another account's installation keeps the file before it reads an <c>InstallSource</c>.
    /// </summary>
    private static string? InstallPropertiesKeyPath(string code, string? sid, MsiInstallContext context) =>
        UserDataProductKeyPath(code, sid, context) is { } product ? product + @"\InstallProperties" : null;

    /// <summary>
    /// The HKLM path of the key Windows Installer registers a product installation's patches under,
    /// beside its <c>InstallProperties</c> key (<see cref="InstallPropertiesKeyPath"/>): one subkey for
    /// each patch, named by its packed code. Null where that path is.
    /// </summary>
    private static string? PatchesKeyPath(string code, string? sid, MsiInstallContext context) =>
        UserDataProductKeyPath(code, sid, context) is { } product ? product + @"\Patches" : null;

    /// <summary>
    /// <c>SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData</c>, the account subtree
    /// <see cref="InstallerQueryService.UserDataAccount"/> names, <c>Products</c> and the code in its
    /// packed form; null where the account or the code will not make a key name.
    /// </summary>
    private static string? UserDataProductKeyPath(string code, string? sid, MsiInstallContext context)
    {
        var packed = InstallerQueryService.PackRegistryCode(code);
        if (packed is null) return null;

        var account = InstallerQueryService.UserDataAccount(sid, context);

        return account is null
            ? null
            : $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\{account}\Products\{packed}";
    }

    /// <summary>
    /// The length in characters of the buffer a source entry is read into: the longest
    /// path the Windows API takes, 32,767 characters, and a terminator.
    /// </summary>
    private const int SourceBufferLength = 32_768;

    /// <summary>
    /// How many entries of one source list are read before the list is taken as not
    /// having ended. A source list holds a handful of folders; the bound is there so an
    /// answer that never reports an end cannot hold the scan.
    /// </summary>
    private const uint MaxSourceIndex = 1024;

    /// <summary>
    /// The verdict for one patch copy: whether Windows holds a registration of the patch
    /// it declares, and if so whether this file is shown to be a different file from the
    /// cached copy every registration records.
    /// </summary>
    private DeclaredProductOutcome ScreenPatch(string path, PassAnswers pass, Action<Exception, string>? recordRefusal)
    {
        var identity = _identityReader.Read(path, isPatch: true, out var detail);

        // FOUR READINGS LEAVE NOTHING TO ASK ABOUT, and each of them is the file
        // failing to give this pass a patch code and the products to put it to. Null is
        // the reader's own "nothing here to ask". An empty code is the same outcome
        // reached without a null, which the seam's do-nothing implementations produce.
        // A reading not marked as a patch did not answer the question asked. And a
        // patch naming no product gives the keyed patch read no installation to ask.
        if (identity is null
            || identity.Value.Code.Length == 0
            || !identity.Value.IsPatch
            || identity.Value.TargetProductCodes.Count == 0)
        {
            // ONLY THE NULL READING HAS A DETAIL TO KEEP, for the reason given at the
            // product half's arm: the other three are answers the reader gave rather
            // than failures it had, and it wrote nothing down about them.
            if (identity is null)
                recordRefusal?.Invoke(
                    new InvalidOperationException(
                        "A cached patch did not yield the patch code and target products it "
                        + "declares, so it is left alone. Reader detail: "
                        + (detail.Length == 0 ? "none given" : detail) + "."),
                    PatchCause + detail);

            return DeclaredProductOutcome.DeclaredPatchUnestablished;
        }

        var code = identity.Value.Code;
        var targets = identity.Value.TargetProductCodes;

        // KEYED BY THE TARGET LIST AS WELL AS THE CODE. The keyed patch read asks the
        // products the file names, so two files carrying one patch code with different
        // lists put different questions, and each is answered from its own list.
        var key = code + "|" + string.Join(";", targets);
        if (!pass.Patches.TryGetValue(key, out var answer))
        {
            answer = AskAboutPatch(code, targets, pass);
            pass.Patches[key] = answer;
        }

        // As for a product: the registrations are shared by every copy declaring the
        // patch, and whether the copies they record are OTHER files is asked per file.
        var verdict = answer.Outcome == DeclaredProductOutcome.DeclaredPatchRegistered
            && answer.RecordedPackages is { } recorded
                ? CompareWithRecorded(path, recorded)
                : answer.Outcome;

        return verdict.Withholds() ? verdict : PutPatchToUnlistedKeys(code, verdict, pass);
    }

    /// <summary>
    /// A patch file <paramref name="letThrough"/> would let through, put to the
    /// <c>Patches</c> listing of every product key no installation accounts for. A listing
    /// naming the patch keeps the file, and so does a listing that was not established, which
    /// may name it. A listing that does not name it adds nothing.
    /// </summary>
    private static DeclaredProductOutcome PutPatchToUnlistedKeys(
        string patchCode, DeclaredProductOutcome letThrough, PassAnswers pass)
    {
        var listings = pass.UnlistedListings ??= (
            ListingsOf(pass.UnlistedKeys.Where(key => key.HasInstallProperties)),
            ListingsOf(pass.UnlistedKeys.Where(key => !key.HasInstallProperties)));

        if (listings.With.CouldName(patchCode))
            return pass.KeptForAKey(DeclaredProductOutcome.DeclaredPatchUnestablished, withInstallProperties: true);

        return listings.Without.CouldName(patchCode)
            ? pass.KeptForAKey(DeclaredProductOutcome.DeclaredPatchUnestablished, withInstallProperties: false)
            : letThrough;
    }

    /// <summary>What the <c>Patches</c> listings of <paramref name="keys"/> say, taken together.</summary>
    private static UnlistedListings ListingsOf(IEnumerable<UnlistedProductKey> keys)
    {
        var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var notEstablished = false;
        foreach (var key in keys)
        {
            if (key.PatchCodes is null) notEstablished = true;
            else named.UnionWith(key.PatchCodes);
        }

        return new UnlistedListings(named, notEstablished);
    }

    /// <summary>
    /// An installation package <paramref name="letThrough"/> would let through, put to the
    /// product keys no installation accounts for (<see cref="ReadUnlistedKeys"/>): a candidate
    /// declaring a code they give is kept; where they leave a second copy not ruled out, or a key
    /// without an <c>InstallProperties</c> key leaves its source lists not all read, every
    /// candidate is kept; where they give a package or a package name to compare with, a
    /// candidate whose own identity will not read is kept; and a candidate that is a package they
    /// open, or that a package name reaches (<see cref="ReachedByName"/>), is kept. Each file kept
    /// is counted for the kind of key that kept it (<see cref="PassAnswers.KeptForAKey"/>), a key
    /// with an <c>InstallProperties</c> key first.
    ///
    /// <paramref name="givenUp"/> is the root whose give-up alone left the keys not all seen.
    /// </summary>
    private DeclaredProductOutcome PutToUnlistedKeys(
        string candidatePath,
        string code,
        DeclaredProductOutcome letThrough,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        Action<Exception, string>? recordRefusal,
        out string? givenUp)
    {
        givenUp = null;
        if (pass.UnlistedKeys.Count == 0) return letThrough;

        var read = pass.UnlistedRead ??= ReadUnlistedKeys(pass, namesAFileInInstallerFolder, recordRefusal);

        if (read.Codes.Contains(code))
            return pass.KeptForAKey(DeclaredProductOutcome.Unestablished, withInstallProperties: true);

        if (read.NotAllSeen)
        {
            givenUp = read.GivenUp;
            pass.KeptForKeysNotAllSeen();
            return pass.KeptForAKey(DeclaredProductOutcome.SecondCopyUnestablished, withInstallProperties: true);
        }

        if (read.KeysWithoutUnread)
        {
            givenUp = read.GivenUp;
            return pass.KeptForAKey(DeclaredProductOutcome.SecondCopyUnestablished, withInstallProperties: false);
        }

        var comparedWith = read.Packages.Count > 0 || read.PackageNames.Count > 0;
        var comparedWithout = read.PackagesOfKeysWithout.Count > 0 || read.PackageNamesOfKeysWithout.Count > 0;
        if ((!comparedWith && !comparedWithout) || _fileIdentities is null)
            return letThrough;

        if (_fileIdentities.ReadOutcome(candidatePath, out var candidate) != FileIdentityRead.Read)
            return pass.KeptForAKey(DeclaredProductOutcome.CandidateIdentityUnestablished, comparedWith);

        if (read.Packages.Contains(candidate) || ReachedByName(candidatePath, candidate, read.PackageNames, pass))
            return pass.KeptForAKey(DeclaredProductOutcome.Unestablished, withInstallProperties: true);

        return read.PackagesOfKeysWithout.Contains(candidate)
            || ReachedByName(candidatePath, candidate, read.PackageNamesOfKeysWithout, pass)
            ? pass.KeptForAKey(DeclaredProductOutcome.Unestablished, withInstallProperties: false)
            : letThrough;
    }

    /// <summary>
    /// Whether one of <paramref name="packageNames"/> reaches the candidate in its own folder
    /// (<see cref="Reaches"/>).
    /// </summary>
    private bool ReachedByName(
        string candidatePath, FileIdentity candidate, IReadOnlyCollection<string> packageNames, PassAnswers pass)
    {
        foreach (var name in packageNames)
            if (CanNameAFile(name) && Reaches(candidatePath, candidate, name, pass))
                return true;

        return false;
    }

    /// <summary>
    /// Whether a package named <paramref name="packageName"/> could be this candidate by its
    /// name: whether Windows Installer, opening that name in the candidate's folder, could
    /// reach the candidate (<see cref="Reaches"/>).
    ///
    /// A NAME EMPTY ONCE TRAILING DOTS AND SPACES ARE TAKEN OFF COULD BE ANY CANDIDATE'S. A name
    /// of dots alone, '.' and '..' among them, can stand for the source's own folder or the one
    /// above it rather than for a file in it, and either can be a file's path. Opened in the
    /// candidate's folder it reaches a folder, and would read as another file than the candidate.
    ///
    /// A NAME NO FILE CAN CARRY IS NO CANDIDATE'S (<see cref="CanNameAFile"/>). For any other
    /// name, a candidate whose own identity does not read could be the file it reaches.
    /// </summary>
    private bool CouldBe(CandidateFile candidate, string packageName, PassAnswers pass)
    {
        if (packageName.AsSpan().TrimEnd(". ").IsEmpty) return true;
        if (!CanNameAFile(packageName)) return false;
        if (_fileIdentities is null) return true;
        if (candidate.ReadIdentity(_fileIdentities, out var identity) != FileIdentityRead.Read) return true;

        return Reaches(candidate.FilePath, identity, packageName, pass);
    }

    /// <summary>
    /// Whether a file can be opened under <paramref name="packageName"/> at all: it holds no
    /// '"', '*', '&lt;', '&gt;', '?', '|' or control character, which Windows refuses in a file
    /// name, and is no longer than a file name can be once trailing dots and spaces are taken off.
    /// Windows answers an open of any other name with an invalid name rather than with no file
    /// there, and a read takes that answer to keep what it was made for.
    /// </summary>
    private static bool CanNameAFile(string packageName) =>
        packageName.AsSpan().TrimEnd(". ").Length <= MaxFileNameLength
        && !packageName.Any(c => c < ' ' || c is '"' or '*' or '<' or '>' or '?' or '|');

    /// <summary>The longest name a file can carry, in UTF-16 code units.</summary>
    private const int MaxFileNameLength = 255;

    /// <summary>
    /// Whether <paramref name="packageName"/>, opened in the folder the candidate is in, could
    /// reach the candidate.
    ///
    /// THE FILESYSTEM ANSWERS, by the file that name opens there, so the volume's own case
    /// table, short names and treatment of trailing dots decide and this process's do not. No
    /// comparison of the names as text stands in for it: a volume's case table need not be this
    /// process's, a short name is not in the path, and a comparison by language takes a letter
    /// written as two characters for the same letter written as one, which a file system does
    /// not.
    ///
    /// A name opening nothing there, or a different file, does not reach the candidate. Any
    /// other answer keeps this candidate. Each path is read once per pass.
    ///
    /// THE NAME HOLDS NO '\', '/', ':', '%' OR NULL, each reader of a package name having
    /// refused one that does. It is joined to the folder as it stands, so one holding a
    /// separator would be opened somewhere else, and finding nothing there would let the
    /// candidate go.
    /// </summary>
    private bool Reaches(string candidatePath, FileIdentity candidate, string packageName, PassAnswers pass)
    {
        var path = candidatePath[..(candidatePath.LastIndexOfAny(['\\', '/']) + 1)] + packageName;
        if (!pass.NamedFileReads.TryGetValue(path, out var answer))
        {
            var outcome = _fileIdentities!.ReadOutcome(path, out var named);
            pass.NamedFileReads[path] = answer = (outcome, named);
        }

        if (answer.Outcome == FileIdentityRead.NamesNothing) return false;
        return answer.Outcome != FileIdentityRead.Read || answer.Identity == candidate;
    }

    /// <summary>
    /// What the product keys no installation accounts for say, read once for the pass, on the
    /// first package let through, so a pass with none reads nothing.
    ///
    /// A KEY WITH AN <c>InstallProperties</c> KEY gives its code, what its cached packages
    /// declare and the packages its sources open. Its sources are read from the registry alone
    /// (<see cref="AddRegistrySources"/>), which can keep a file and never release one.
    ///
    /// SUCH A KEY LEAVES A SECOND COPY NOT RULED OUT, WHICH KEEPS EVERY INSTALLATION PACKAGE:
    /// - where a cached package it records does not say what it is;
    /// - where it records one and its sources will not read;
    /// - where it records one, has no source list, and was installed from a folder not shown not
    ///   to be the Installer folder;
    /// - where its <c>InstallProperties</c> key will not read, or holds a cached package value
    ///   with no path in it, by the test a listed installation is put to
    ///   (<see cref="RecordsNoCachedPackage"/>);
    /// - and where it records none and was installed from the Installer folder, with no source
    ///   list naming its package or with a source list that did not read, so any file there
    ///   could be the one it opens.
    ///
    /// A KEY WITHOUT ONE gives the package it names at a folder on its source lists, read by
    /// identity, and its package name where a folder on a list is compared by name or the list
    /// searches media (<see cref="AddPackagesAtListedFolders"/>). SUCH A KEY KEEPS EVERY
    /// INSTALLATION PACKAGE where a list does not read, its account's hive not loaded among the
    /// reasons, where a list holds a value in a form not compared, where the read of a package on
    /// a list does not settle, and where the check has no way to read source lists.
    ///
    /// Where only roots given up for the pass refused the reads that keep every installation
    /// package, for keys of either kind, the files kept are counted towards the first of those
    /// roots, and otherwise towards none.
    ///
    /// Where a key keeps every installation package, the log says why once, for the first such
    /// key, as <see cref="LinksOf"/> does for a listed installation.
    /// </summary>
    private UnlistedKeysRead ReadUnlistedKeys(
        PassAnswers pass, Func<string, bool?>? namesAFileInInstallerFolder, Action<Exception, string>? recordRefusal)
    {
        var codes = new HashSet<string>(StringComparer.Ordinal);
        var packages = new List<FileIdentity>();
        var advertised = new List<FileIdentity>();
        var advertisedNames = new List<string>();
        var byName = new List<PackageByName>();
        var notAllSeen = false;
        var keysWithoutUnread = false;
        var keptOtherwise = false;
        string? firstGivenUp = null;
        string? why = null;
        var keyCounts = new UnlistedKeyCounts();

        foreach (var key in pass.UnlistedKeys)
        {
            pass.CancellationToken.ThrowIfCancellationRequested();

            if (!key.HasInstallProperties)
            {
                // Where every installation package is already kept and no root given up accounts
                // for that alone, nothing a key without one names changes what any file is given,
                // so its lists are not read: a read of a package on one can wait out the time limit.
                if ((notAllSeen || keysWithoutUnread) && keptOtherwise) continue;

                if (!AddPackagesAtListedFolders(
                        key, pass, namesAFileInInstallerFolder, advertised, advertisedNames, out var listGivenUp,
                        out var listUnsaid))
                {
                    keysWithoutUnread = true;
                    if (listGivenUp is null) keptOtherwise = true;
                    else firstGivenUp ??= listGivenUp;

                    ReasonGiven(listUnsaid);
                    why ??= listUnsaid ?? "a read of the key did not settle";
                }

                continue;
            }

            codes.Add(PackageIdentityReader.Canonicalise(key.Code) ?? key.Code);

            // A key gone since the walk reads as absent, and a path the walk read still counts.
            var properties = InstallPropertiesOf(key, pass.CancellationToken);
            var recordsNone = key.CachedPackages.Count == 0 && RecordsNoCachedPackage(properties);

            var cachedSaid = key.CachedPackages.Count > 0 || recordsNone;
            var cachedUnsaid = cachedSaid
                ? null
                : "the key's InstallProperties key would not read, or holds a cached package value the scan read "
                  + "no path from";
            // The first thing that left the cached half unsaid, as the key counts name it.
            var cachedFirst = key.CachedPackages.Count == 0 && !recordsNone
                ? UnlistedCachedHalf.RecordUnsaid
                : UnlistedCachedHalf.Said;
            var cachedIsAFolder = false;
            foreach (var path in key.CachedPackages)
            {
                if (AddCachedPackage(path, packages, codes, out var unsaid, out var namesNothing)) continue;

                cachedSaid = false;
                cachedUnsaid ??= unsaid;
                cachedIsAFolder |= !namesNothing && IsAFolder(path);
                if (cachedFirst == UnlistedCachedHalf.Said)
                    cachedFirst = namesNothing ? UnlistedCachedHalf.PackageGone : UnlistedCachedHalf.PackageUnsaid;
            }

            var sourcesSeen = AddRegistrySources(
                key, properties, recordsNone, pass, namesAFileInInstallerFolder, packages, byName, out var givenUp,
                out var sourcesUnsaid, out var sourcesRefused);

            keyCounts.Add(cachedFirst, sourcesSeen, sourcesRefused.SettledByInstallerFolder, sourcesRefused.HiveNotLoaded, cachedSaid,
                cachedIsAFolder);

            if (cachedSaid && sourcesSeen) continue;

            notAllSeen = true;
            if (!cachedSaid || givenUp is null) keptOtherwise = true;
            else firstGivenUp ??= givenUp;

            var reason = cachedSaid ? sourcesUnsaid : cachedUnsaid;
            ReasonGiven(reason);
            why ??= reason ?? "a read of the key did not settle";
        }

        if (why is not null)
            recordRefusal?.Invoke(
                new InvalidOperationException(
                    "A product key no installation Windows lists accounts for did not show which package it "
                    + "opens, so every installation package is left alone. Detail: " + why + "."),
                UnlistedKeyCause + why);

        return new UnlistedKeysRead(
            codes, packages, byName.Select(package => package.Name).ToHashSet(StringComparer.Ordinal),
            advertised, advertisedNames.ToHashSet(StringComparer.Ordinal), notAllSeen,
            keptOtherwise ? null : firstGivenUp, keysWithoutUnread, keyCounts);
    }

    /// <summary>
    /// What the refusal log's cause starts with for a candidate package the reader gave no
    /// identity for, ahead of the reader's detail.
    /// </summary>
    /// <remarks>
    /// EACH STEP OF THE CHECK LOGS UNDER A CAUSE OF ITS OWN. The log writes a cause it has
    /// already seen only while its budget lasts, and the steps share wording, so two steps under
    /// one cause would leave the second counted rather than written once the budget is spent.
    /// </remarks>
    internal const string CandidateCause = "declared-product/";

    /// <summary>
    /// What the refusal log's cause starts with for a candidate patch the reader gave no
    /// identity for, ahead of the reader's detail. A prefix of its own, for the reason on
    /// <see cref="CandidateCause"/>.
    /// </summary>
    internal const string PatchCause = "declared-patch/";

    /// <summary>
    /// What the refusal log's cause starts with for a listed installation keeping every
    /// installation package, ahead of what kept them, as <see cref="LinksOf"/> writes it. A
    /// prefix of its own, for the reason on <see cref="CandidateCause"/>.
    /// </summary>
    internal const string LinksCause = "installation-links/";

    /// <summary>
    /// What the refusal log's cause starts with for an ordinary installation keeping every
    /// installation package because the package code its record holds did not read two ways and
    /// agree and its sources were not ruled out (<see cref="KeptByItsPackageCode"/>): under
    /// <see cref="LinksCause"/>, the same step, and apart from every other installation it logs.
    /// </summary>
    internal const string OrdinaryLinksCause = LinksCause + "ordinary-package-code/";

    /// <summary>
    /// What the refusal log's cause starts with for an installation with no package to open, no
    /// source list and no <c>InstallProperties</c> key, keeping every installation package because
    /// the package code its record holds did not read two ways and agree
    /// (<see cref="SettlesByItsPackageCode"/>): under <see cref="LinksCause"/>, the same step, and
    /// apart from every other installation it logs.
    /// </summary>
    internal const string NoPackageToOpenLinksCause = LinksCause + "no-package-to-open/";

    /// <summary>
    /// The detail the log gives after <see cref="LinksCause"/> for an installation its sources release
    /// with no package at them shown to be its own, whose record holds no package code that reads, and whose record
    /// does not show that nothing can have changed its product code
    /// (<see cref="NothingCanHaveChangedItsProductCode"/>).
    /// </summary>
    internal const string ProductCodeMayDifferDetail =
        "the installation records no cached package and no package code that reads, no source holds a "
        + "package shown to be its own, and its record does not show that no transform, instance or patch changed its product "
        + "code, so its lost cached copy cannot be told by the product code it declares";

    /// <summary>What the log says after <see cref="NoPackageToOpenLinksCause"/>.</summary>
    internal const string NoPackageToOpenDetail = "the package code its record holds did not read";

    /// <summary>
    /// What the refusal log's cause starts with for a product key no installation accounts for
    /// keeping every installation package, ahead of what kept them, as
    /// <see cref="ReadUnlistedKeys"/> writes it. A prefix of its own, for the reason on
    /// <see cref="CandidateCause"/>.
    /// </summary>
    internal const string UnlistedKeyCause = "unlisted-key/";

    /// <summary>
    /// Fails a Debug build where a false answer of <see cref="AddCachedPackage"/> or
    /// <see cref="AddRegistrySources"/> reached the log with no reason, so a return added to
    /// either without one fails a test. A Release build compiles the call out, and the entry is
    /// still written.
    /// </summary>
    [Conditional("DEBUG")]
    private static void ReasonGiven(string? reason)
    {
#if DEBUG
        if (reason is null)
            throw new InvalidOperationException(
                "A product key's read answered that it did not settle without saying why.");
#endif
    }

    /// <summary>
    /// The identity of the cached package at <paramref name="path"/> and the product code it
    /// declares. False where it is gone, will not read or declares no product code, with
    /// <paramref name="unsaid"/> saying which for the log, and <paramref name="namesNothing"/> true
    /// where the file is gone, in the words
    /// <see cref="CodeTheCachedPackageDeclares"/> gives a listed installation's wherever it has
    /// them. Only a file that is there and cannot be identified has words of its own, because a
    /// listed installation's cached package is checked for being there and never put to the
    /// file-identity reader.
    /// </summary>
    private bool AddCachedPackage(
        string path, List<FileIdentity> packages, HashSet<string> codes, out string? unsaid, out bool namesNothing)
    {
        namesNothing = false;
        if (_fileIdentities is null)
        {
            unsaid = NoReadersDetail;
            return false;
        }

        var outcome = _fileIdentities.ReadOutcome(path, out var identity);
        if (outcome != FileIdentityRead.Read)
        {
            namesNothing = outcome == FileIdentityRead.NamesNothing;
            unsaid = outcome == FileIdentityRead.NamesNothing
                ? NotThereDetail
                : NotIdentifiedDetail;
            return false;
        }

        var declared = _identityReader.Read(path, isPatch: false, out var detail, out var refusal);
        if (declared is null || declared.Value.Code.Length == 0 || declared.Value.IsPatch)
        {
            unsaid = declared is null ? UnreadCachedPackageDetail(detail, refusal) : NoProductCodeDetail;
            return false;
        }

        unsaid = null;
        packages.Add(identity);
        codes.Add(declared.Value.Code);
        return true;
    }

    /// <summary>
    /// Whether <paramref name="path"/> names a folder, for the report alone: false where the
    /// check has no file system or the question throws. It decides nothing.
    /// </summary>
    private bool IsAFolder(string path)
    {
        try
        {
            return _fileSystem?.Directory.Exists(path) == true;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// The places a product key's source list can be, by the account subtree the key sits
    /// under: per machine and per user for <c>S-1-5-18</c>, per user for any other account.
    /// </summary>
    private static (string? Sid, MsiInstallContext Context)[] SourceListPlaces(string account) =>
        string.Equals(account, DirectoryGuard.SystemSid, StringComparison.OrdinalIgnoreCase)
            ?
            [
                (null, MsiInstallContext.Machine),
                (account, MsiInstallContext.UserUnmanaged),
                (account, MsiInstallContext.UserManaged),
            ]
            : [(account, MsiInstallContext.UserUnmanaged), (account, MsiInstallContext.UserManaged)];

    /// <summary>
    /// The sources of a key no installation accounts for, read from the registry alone, as
    /// <see cref="AddPackagesAtSources"/> reads a listed installation's with the comparison
    /// with the API left out, because no API call is put to such a key. A key without an
    /// <c>InstallProperties</c> key is read here too, with <paramref name="properties"/> absent
    /// and <paramref name="recordsNone"/> false (<see cref="AddPackagesAtListedFolders"/>).
    /// False where they cannot be read, with <paramref name="givenUp"/> the root whose give-up
    /// refused a read, if any: an account whose hive is not loaded, a key that will not read, a
    /// value in a form this check does not compare, and a package that does not settle. A
    /// refusal in one place leaves every other place read, so what the key does name still keeps
    /// a file. A check that cannot read sources answers false for every key.
    ///
    /// A LIST THAT IS NOT THERE, under a hive that is loaded, names nothing to compare. A key
    /// recording a cached package, with no list and an <c>InstallSource</c>, has no package name
    /// to look for there, so that folder has to be shown not to be the Installer folder.
    ///
    /// WITH <paramref name="recordsNone"/>, FOR A KEY RECORDING NO CACHED PACKAGE, what is
    /// collected stays and the answer is narrower: where the sources are read at all, false only
    /// where the key was installed from the Installer folder
    /// (<see cref="WasInstalledFromTheInstallerFolder"/>) and either no place gave a package name
    /// or a place's source list did not read, which may name a package no other list names.
    /// Otherwise the answer is true. Where a place did give a name, the name keeps a file
    /// carrying it where the list searches media for it, where its folder is compared by name
    /// or did not settle, and where the key's <c>InstallSource</c>, in a form not compared,
    /// expands to the Installer folder. A package read at a folder by its identity keeps that
    /// file.
    ///
    /// <paramref name="unsaid"/> is what the log says of a false answer: the first read that did
    /// not settle, or, for a key recording no cached package, that it was installed from the
    /// Installer folder, with no list naming its package or the first source list that did not
    /// read, followed by the first source read that did not settle where the entry has not
    /// already named it.
    /// </summary>
    private bool AddRegistrySources(
        UnlistedProductKey key,
        RegistryKeyValues properties,
        bool recordsNone,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        List<FileIdentity> opened,
        List<PackageByName> byName,
        out string? givenUp,
        out string? unsaid,
        out SourcesRefused refused)
    {
        givenUp = null;
        unsaid = null;
        refused = default;
        if (namesAFileInInstallerFolder is null || _fileIdentities is null || _registry is null)
        {
            unsaid = NoSourceReadersDetail;
            return false;
        }

        var allRead = RecordedInstallSource(properties, out var installSource);
        var keptOtherwise = !allRead;
        string? firstGivenUp = null;
        var formUnsaid = allRead ? null
            : properties.Presence is RegistryKeyPresence.Present or RegistryKeyPresence.Absent
                ? "the key's InstallSource is in a form the check does not compare"
                : "the key's InstallProperties key would not read";

        string? firstUnsaid = null;
        void NotRead(string? root, string why)
        {
            allRead = false;
            firstUnsaid ??= why;
            if (root is null) keptOtherwise = true;
            else firstGivenUp ??= root;
        }

        var listFound = false;
        var packageNames = new List<string>();
        string? listUnread = null;
        void ListNotRead(string why)
        {
            listUnread ??= why;
            NotRead(null, why);
        }

        var hiveNotLoaded = false;
        foreach (var (sid, context) in SourceListPlaces(key.Account))
        {
            var reading = ReadListAt(key.Code, sid, context, pass, out var read, out var listRefusal);
            if (reading == ListReading.NotRead)
            {
                if (listRefusal == SourceListRefusal.HiveNotLoaded) hiveNotLoaded = true;
                ListNotRead("a source list could not be read, its key not reading or its account's hive not loaded");
                continue;
            }

            if (reading == ListReading.NotThere) continue;

            listFound = true;
            if (reading == ListReading.NotCompared || read is not { } sources)
            {
                ListNotRead("a source list holds a value in a form the check does not compare");
                continue;
            }

            packageNames.Add(sources.PackageName);
            if (sources.MediaSearch) byName.Add(new PackageByName(null, sources.PackageName));

            var folders = sources.Folders;
            if (installSource.Length > 0 && !folders.Contains(installSource, StringComparer.Ordinal))
                folders.Add(installSource);

            // Each folder on its own, so one that does not settle leaves the others read, and
            // its package name goes on keeping a file that carries it.
            foreach (var folder in folders)
            {
                if (AddPackagesInFolders(
                        [folder], sources.PackageName, pass, namesAFileInInstallerFolder, _registry, opened, byName,
                        out var refusedFor))
                    continue;

                byName.Add(new PackageByName(null, sources.PackageName));
                NotRead(refusedFor, refusedFor is null
                    ? "a package at a folder on its source list could not be ruled out"
                    : "a package at a folder on its source list was not read, its root given up for the pass");
            }
        }

        if (recordsNone)
        {
            if (packageNames.Count == 0)
            {
                if (!WasInstalledFromTheInstallerFolder(installSource, properties, pass))
                {
                    refused = new SourcesRefused(false, hiveNotLoaded);
                    return true;
                }

                unsaid = "the key records no cached package, no source list that read names its package, and the "
                    + "folder it was installed from is the Installer folder"
                    + (firstUnsaid is null ? string.Empty : "; also, " + firstUnsaid);
                refused = new SourcesRefused(true, hiveNotLoaded, SettledByInstallerFolder: true);
                return false;
            }

            // A list that did not read may name another package, so a name from a list that
            // did read does not settle a key installed from the Installer folder.
            if (listUnread is not null && WasInstalledFromTheInstallerFolder(installSource, properties, pass))
            {
                unsaid = "the key records no cached package, " + listUnread
                    + ", and the folder it was installed from is the Installer folder"
                    + (firstUnsaid == listUnread ? string.Empty : "; also, " + firstUnsaid);
                refused = new SourcesRefused(true, hiveNotLoaded, SettledByInstallerFolder: true);
                return false;
            }

            // An InstallSource in a form this check does not compare is on no list of folders,
            // so where it expands to the Installer folder a name found on a list keeps the file
            // carrying it.
            if (installSource.Length == 0 && WasInstalledFromTheInstallerFolder(installSource, properties, pass))
                byName.AddRange(packageNames.Select(name => new PackageByName(null, name)));

            refused = new SourcesRefused(false, hiveNotLoaded);
            return true;
        }

        if (!listFound && installSource.Length > 0 && InstallerFolderAnswer(installSource, pass) is { IsIt: not false } installedFrom)
            NotRead(installedFrom.GivenUp, installedFrom.IsIt == true
                ? "the key has no source list, and the folder it was installed from is the Installer folder"
                : "the key has no source list, and the folder it was installed from could not be ruled out as the "
                  + "Installer folder");

        givenUp = keptOtherwise ? null : firstGivenUp;
        unsaid = formUnsaid ?? firstUnsaid;
        refused = new SourcesRefused(!allRead, hiveNotLoaded);
        return allRead;
    }

    /// <summary>
    /// What <see cref="AddRegistrySources"/> refused, beside its answer. <paramref name="NotSettled"/>
    /// is whether it answered false; <paramref name="HiveNotLoaded"/> whether a place's list was
    /// refused because its account's hive is not loaded, wherever that was met, though the answer
    /// may be true; <paramref name="SettledByInstallerFolder"/> whether the false answer is the one
    /// a key recording no cached package gets from the folder it was installed from.
    /// </summary>
    private readonly record struct SourcesRefused(
        bool NotSettled, bool HiveNotLoaded, bool SettledByInstallerFolder = false);

    /// <summary>
    /// What a key with no <c>InstallProperties</c> key names on its source lists, read by
    /// <see cref="AddRegistrySources"/> as the lists of a key with one are, with no
    /// <c>InstallSource</c> to add and without the narrower answer for a key recording no cached
    /// package. The package at each folder on a list is read by its identity and goes to
    /// <paramref name="packages"/>. The package name goes to <paramref name="packageNames"/>
    /// where the list searches media for it, where a folder on it is compared by name
    /// (<see cref="ComparedByName"/>) and where the read of a package on it does not settle, so
    /// the file that name opens in the Installer folder is kept (<see cref="ReachedByName"/>).
    ///
    /// FALSE, WHICH KEEPS EVERY INSTALLATION PACKAGE, where a list does not read, its account's
    /// hive not loaded among the reasons; where a list holds a value in a form this check does
    /// not compare; where the read of a package on a list does not settle; and where the check has
    /// no way to read source lists. A list nobody has read may name any file in the Installer
    /// folder. <paramref name="givenUp"/> and <paramref name="unsaid"/> are as
    /// <see cref="AddRegistrySources"/> gives them.
    ///
    /// A LIST THAT IS NOT THERE, under a hive that is loaded, names nothing and keeps nothing. A
    /// patch file its <c>Patches</c> listing could name is kept by
    /// <see cref="PutPatchToUnlistedKeys"/>.
    /// </summary>
    private bool AddPackagesAtListedFolders(
        UnlistedProductKey key,
        PassAnswers pass,
        Func<string, bool?>? namesAFileInInstallerFolder,
        List<FileIdentity> packages,
        List<string> packageNames,
        out string? givenUp,
        out string? unsaid)
    {
        var byName = new List<PackageByName>();
        var allRead = AddRegistrySources(
            key, new RegistryKeyValues(RegistryKeyPresence.Absent), recordsNone: false, pass,
            namesAFileInInstallerFolder, packages, byName, out givenUp, out unsaid, out _);
        packageNames.AddRange(byName.Select(package => package.Name));
        return allRead;
    }

    /// <summary>What reading one of a key's source lists from the registry gave (<see cref="ReadListAt(string, string?, MsiInstallContext, PassAnswers, out ListedSources?)"/>).</summary>
    private enum ListReading
    {
        /// <summary>The list is not there, under a hive that is loaded.</summary>
        NotThere,

        /// <summary>The list read, in a form this check compares.</summary>
        Read,

        /// <summary>The list was not read: its key name cannot be made, its account's hive is not loaded, or its key will not read.</summary>
        NotRead,

        /// <summary>The list holds a value in a form this check does not compare.</summary>
        NotCompared,
    }

    /// <summary>
    /// A key's source list in one account and context, read from the registry alone
    /// (<see cref="SourceListAt"/>, <see cref="ReadSourceList"/>), with
    /// <paramref name="sources"/> what it names where it read. No package is read.
    /// </summary>
    private ListReading ReadListAt(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, out ListedSources? sources) =>
        ReadListAt(code, sid, context, pass, out sources, out _);

    /// <inheritdoc cref="ReadListAt(string, string?, MsiInstallContext, PassAnswers, out ListedSources?)"/>
    /// <param name="refusal">What <see cref="SourceListAt"/> refused for, where the list was not read.</param>
    private ListReading ReadListAt(
        string code, string? sid, MsiInstallContext context, PassAnswers pass, out ListedSources? sources,
        out SourceListRefusal refusal)
    {
        sources = null;
        if (!SourceListAt(code, sid, context, pass.CancellationToken, out var listKey, out var values, out refusal))
            return ListReading.NotRead;
        if (values is null) return ListReading.NotThere;

        sources = ReadSourceList(listKey, values, pass);
        return sources is null ? ListReading.NotCompared : ListReading.Read;
    }

    /// <summary>
    /// Where a key's <c>SourceList</c> key is in one account and context, and its values, which
    /// are null where the key is not there. False where that is not established: a key name
    /// that cannot be made, an account whose hive is not loaded, and a key that will not read.
    /// </summary>
    private bool SourceListAt(
        string code, string? sid, MsiInstallContext context, CancellationToken cancellationToken,
        out KeyAt listKey, out IReadOnlyList<RegistryValue>? values, out SourceListRefusal refusal)
    {
        listKey = default;
        values = null;
        refusal = SourceListRefusal.None;
        if (_registry is null || SourceListKeyPath(code, sid, context) is not { } path)
        {
            refusal = SourceListRefusal.PathNotMade;
            return false;
        }

        listKey = path;
        if (path.Account is { } account)
        {
            var hive = _registry.UserHivePresence(account);
            if (hive != RegistryKeyPresence.Present)
            {
                refusal = hive == RegistryKeyPresence.Absent
                    ? SourceListRefusal.HiveNotLoaded
                    : SourceListRefusal.HiveUnreadable;
                return false;
            }
        }

        var list = ValuesOf(_registry, path, cancellationToken);
        if (list.Presence == RegistryKeyPresence.Absent) return true;
        if (list.Presence != RegistryKeyPresence.Present || list.Values is null)
        {
            refusal = SourceListRefusal.ListKeyNotRead;
            return false;
        }

        values = list.Values;
        return true;
    }

    /// <summary>Why <see cref="SourceListAt"/> did not establish where a list is or what it holds.</summary>
    private enum SourceListRefusal
    {
        None,

        /// <summary>The check has no registry reader, or the key's name cannot be made.</summary>
        PathNotMade,

        /// <summary>The list's account has no hive loaded.</summary>
        HiveNotLoaded,

        /// <summary>The list's account's hive would not read.</summary>
        HiveUnreadable,

        /// <summary>The list's key would not read.</summary>
        ListKeyNotRead,
    }

    /// <summary>
    /// A key's <c>InstallProperties</c> key, under the account subtree the key itself sits in
    /// (the first of <see cref="SourceListPlaces"/>), which is
    /// <see cref="RegistryKeyPresence.Unreadable"/> where a check has no registry reader or the
    /// key's path cannot be made.
    /// </summary>
    private RegistryKeyValues InstallPropertiesOf(UnlistedProductKey key, CancellationToken cancellationToken)
    {
        var (sid, context) = SourceListPlaces(key.Account)[0];
        return _registry is not null && InstallPropertiesKeyPath(key.Code, sid, context) is { } path
            ? _registry.LocalMachineValues(path, cancellationToken)
            : default;
    }

    /// <summary>
    /// Whether the test for the Installer folder answers true of the folder a key was installed
    /// from: <paramref name="installSource"/>, or, where that is empty, the folder its
    /// <c>InstallSource</c> names once expanded (<see cref="ExpandedInstallSource"/>). A null
    /// answer, and a root given up, are not a true one.
    /// </summary>
    private bool WasInstalledFromTheInstallerFolder(
        string installSource, RegistryKeyValues properties, PassAnswers pass)
    {
        var folder = installSource.Length > 0 ? installSource : ExpandedInstallSource(properties);
        return folder is not null && InstallerFolderAnswer(folder, pass).IsIt == true;
    }

    /// <summary>
    /// The folder an <c>InstallSource</c> value holding a variable, or stored as REG_EXPAND_SZ,
    /// names once expanded from this process's environment, or null where it is not one string
    /// expanding to a path on a drive or a share.
    ///
    /// THIS ANSWER ONLY EVER KEEPS A FILE. It is put to the test for the Installer folder and no
    /// package is read at it. Do not compare a package with it.
    /// </summary>
    private static string? ExpandedInstallSource(RegistryKeyValues properties)
    {
        if (properties.Values is null) return null;

        var stored = ValueNamed(properties.Values, MsiInstallProperty.InstallSource, out var count);
        if (count != 1
            || stored is not { Kind: RegistryValueKind.String or RegistryValueKind.ExpandString, Text: { } text }
            || text.Contains('\0'))
            return null;

        var expanded = InstallerCacheHelpers.ExpandRecordedPath(text);
        return IsOnADriveOrAShare(expanded) ? expanded : null;
    }

    /// <summary>
    /// The folder <paramref name="properties"/>, a key's <c>InstallProperties</c> key, records as
    /// its <c>InstallSource</c>, empty where the key or the value is not there or the value is
    /// empty or a web address. False where that is not established, or the value is in a form
    /// this check does not compare, by the form rules of <see cref="InstallSourceIn"/>. No API is
    /// asked about such a key, so there is no answer for the registry to agree with.
    /// </summary>
    private static bool RecordedInstallSource(RegistryKeyValues properties, out string folder)
    {
        folder = string.Empty;
        if (properties.Presence == RegistryKeyPresence.Absent) return true;
        if (properties.Presence != RegistryKeyPresence.Present || properties.Values is null) return false;

        var stored = ValueNamed(properties.Values, MsiInstallProperty.InstallSource, out var count);
        if (count == 0) return true;
        if (count != 1 || stored is not { Kind: RegistryValueKind.String, Text: { } text }) return false;

        if (IsWebAddress(text)) return true;
        if (text.Contains('%') || text.Contains('\0')) return false;
        if (text.Length > 0 && !IsOnADriveOrAShare(text)) return false;

        folder = text;
        return true;
    }

    /// <summary>
    /// A <c>SourceList</c> key read from the registry alone, by the form tests
    /// <see cref="AddPackagesAtSources"/> applies, or null where a value is not in a form this
    /// check compares. A <c>Net</c> entry and a <c>LastUsedSource</c> are stored as REG_EXPAND_SZ
    /// and read unexpanded, so the '%' test is what keeps one naming a variable.
    /// </summary>
    private ListedSources? ReadSourceList(KeyAt listKey, IReadOnlyList<RegistryValue> values, PassAnswers pass)
    {
        var name = ValueNamed(values, MsiInstallProperty.PackageName, out var nameCount);
        if (nameCount != 1
            || name is not { Kind: RegistryValueKind.String, Text: { } packageName }
            || !IsAFileName(packageName))
            return null;

        var net = ValuesOf(_registry!, listKey.Below("Net"), pass.CancellationToken);
        var folders = new List<string>();
        if (net.Presence != RegistryKeyPresence.Absent)
        {
            if (net.Presence != RegistryKeyPresence.Present || net.Values is null) return null;

            foreach (var value in net.Values)
            {
                if (value.Name.Length == 0 || !value.Name.All(char.IsAsciiDigit)) return null;
                if (value.Text is not { } entry || !IsAComparedFolder(entry)) return null;
                folders.Add(entry);
            }
        }

        var urls = ValuesOf(_registry!, listKey.Below("URL"), pass.CancellationToken);
        if (urls.Presence != RegistryKeyPresence.Absent)
        {
            if (urls.Presence != RegistryKeyPresence.Present || urls.Values is null) return null;

            foreach (var value in urls.Values)
                if (value.Text is not { } url || !IsWebAddress(url)) return null;
        }

        var mediaSearch = false;
        var media = ValuesOf(_registry!, listKey.Below("Media"), pass.CancellationToken);
        if (media.Presence != RegistryKeyPresence.Absent)
        {
            if (media.Presence != RegistryKeyPresence.Present || media.Values is null) return null;

            var mediaPath = ValueNamed(media.Values, "MediaPackage", out var pathCount);
            if (pathCount != 0 && mediaPath?.Text is null) return null;

            var hasPath = pathCount != 0 && mediaPath!.Value.Text!.Length > 0;
            if (hasPath && RemoteLinksCanBeFollowed(_registry!, pass)) return null;

            mediaSearch = hasPath
                || media.Values.Any(value => value.Name.Length > 0 && value.Name.All(char.IsAsciiDigit));
        }

        var last = ValueNamed(values, MsiInstallProperty.LastUsedSource, out var lastCount);
        if (lastCount > 0 && last?.Text is null) return null;

        if (last?.Text is { Length: > 0 } lastUsed)
        {
            var parts = lastUsed.Split(';', 3);
            if (parts.Length != 3) return null;

            if (parts[0] == "u")
            {
                if (!IsWebAddress(parts[2])) return null;
            }
            else
            {
                if (parts[0] is not ("n" or "m") || !IsAComparedFolder(parts[2])) return null;
                if (!folders.Contains(parts[2], StringComparer.Ordinal)) folders.Add(parts[2]);
            }
        }

        return new ListedSources(packageName, folders, mediaSearch);
    }

    /// <summary>
    /// Whether <paramref name="folder"/> is in a form this check compares: on a drive or a
    /// share, with no '%' and no null.
    /// </summary>
    private static bool IsAComparedFolder(string folder) =>
        !folder.Contains('%') && !folder.Contains('\0') && IsOnADriveOrAShare(folder);

    /// <summary>
    /// Whether <paramref name="name"/> can be the name of a file on Windows: it spells nothing
    /// more than a name, it is not empty once trailing dots and spaces are taken off, as
    /// Windows takes them off a path's last component, and it holds none of the characters
    /// Windows refuses in a file name. No package carries any other name.
    /// </summary>
    private static bool IsAFileName(string name) =>
        !SpellsMoreThanAName(name)
        && !name.AsSpan().TrimEnd(". ").IsEmpty
        && name.IndexOfAny(['*', '?', '"', '<', '>', '|']) < 0;

    /// <summary>
    /// What Windows holds for one declared patch, asked once per patch code and target
    /// list per pass: every registration the machine-wide patch enumeration lists for
    /// the code, unioned with every installation of a named target product, and every
    /// installation the caller's enumeration listed, that answers the keyed patch read
    /// with a state or with no value at all.
    ///
    /// THE UNION IS WHY IT IS ALL THREE. The enumeration names a registration against a
    /// product the patch's Template does not list; the keyed read reaches an
    /// installation of a listed product the enumeration does not name; and put to every
    /// installation the caller listed, it reaches one that holds the patch whether or
    /// not the Template names its product or the enumeration lists it. Each can only add
    /// a registration.
    ///
    /// AND ANY OF THEM FAILING KEEPS THE FILE. An enumeration that did not run to its
    /// end, where walking the lists one at a time did not account for every list, or that
    /// listed this patch with no program, a named product whose installations would not list or were listed without
    /// one the caller's enumeration listed, and an installation that would not answer
    /// the keyed read each leave registrations unfound, and the answer is
    /// <see cref="DeclaredProductOutcome.DeclaredPatchUnestablished"/>. The enumeration
    /// is made once per pass so, where it fails, every patch copy the pass asks about
    /// is kept.
    /// </summary>
    private DeclarationAnswer AskAboutPatch(string code, IReadOnlyList<string> targets, PassAnswers pass)
    {
        var holders = pass.PatchHolders;
        // A patch the list returned with no program has a holder nobody can name
        // (InstallerQueryService.PatchHolderMap.Unnamed), which no read below can find.
        if (holders is null || holders.Unnamed.Contains(code))
            return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchUnestablished, null);

        var registrations = new List<(string ProductCode, string? Sid, MsiInstallContext Context)>();
        if (holders.Named.TryGetValue(code, out var listed)) registrations.AddRange(listed);

        // False where the installation gave no answer that can be used.
        bool AskInstallation(string productCode, string? sid, MsiInstallContext context)
        {
            // Already a registration: the enumeration listed it, and its copy is read
            // below whatever the keyed read would say.
            if (IsListed(registrations, productCode, sid, context)) return true;

            var state = pass.PatchStateOf(code, productCode, sid, context);

            // ONLY THE INSTALLATION ANSWERING THAT IT HOLDS NO RECORD OF THE PATCH IS
            // SKIPPED, and that answer is read first because it is marked unreadable as
            // well, for the other readers of the same call. An answer that the
            // installation's product is not installed is not that answer: the keyed
            // product enumeration, or the caller's own, listed this installation in this
            // account and context, so it contradicts what the pass established and keeps
            // the file with every other read that did not answer.
            if (state.PatchNotHeld) return true;
            if (state.Unreadable) return false;

            registrations.Add((productCode, sid, context));
            return true;
        }

        foreach (var target in targets)
        {
            pass.CancellationToken.ThrowIfCancellationRequested();

            var resolved = pass.InstancesOf(target);
            if (resolved.Unaskable)
                return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchUnestablished, null);

            foreach (var (sid, context) in resolved.Instances)
                if (!AskInstallation(target, sid, context))
                    return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchUnestablished, null);
        }

        // WHERE A REGISTRATION FOUND SO FAR RECORDS A COPY THAT CANNOT BE SEEN, EVERY COPY
        // OF THE PATCH IS ALREADY KEPT, and the reads below could only add registrations,
        // so they are not made.
        IReadOnlyList<FileIdentity>? copies = null;
        if (registrations.Count > 0)
        {
            copies = CopiesRecordedBy(code, registrations, pass.Restarts);
            if (copies is null)
                return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchRegistered, null);
        }

        // AND EVERY INSTALLATION THE CALLER'S ENUMERATION LISTED, PUT THE SAME QUESTION.
        // The Template names the products that can accept the patch, and a registration
        // against a product it does not name is not ruled out: Windows documents applying
        // a patch to one instance of a program by that instance's own product code, and
        // does not say that code has to be in the Template. An installation holding the
        // patch answers by the patch's code whatever the Template says, and its copy is
        // compared like any other registration's. Most installations answer in one call
        // that they hold no record of the patch, and each answer is kept for the pass, so
        // a second copy declaring the same patch asks nothing again.
        var found = registrations.Count;
        foreach (var installation in pass.Installations)
        {
            pass.CancellationToken.ThrowIfCancellationRequested();

            if (!AskInstallation(installation.ProductCode, installation.UserSid, (MsiInstallContext)installation.Context))
                return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchUnestablished, null);
        }

        if (registrations.Count == 0)
            return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchNotRegistered, null);

        if (registrations.Count == found)
            return new DeclarationAnswer(DeclaredProductOutcome.DeclaredPatchRegistered, copies);

        var more = CopiesRecordedBy(code, registrations.GetRange(found, registrations.Count - found), pass.Restarts);
        return new DeclarationAnswer(
            DeclaredProductOutcome.DeclaredPatchRegistered,
            more is null ? null : [.. copies ?? [], .. more]);
    }

    /// <summary>
    /// Whether <paramref name="registrations"/> already holds the installation of
    /// <paramref name="productCode"/> in <paramref name="sid"/> and
    /// <paramref name="context"/>. Codes and accounts are compared without case, the
    /// enumeration and the product walk each handing back their own spelling; the
    /// context is compared exactly.
    /// </summary>
    private static bool IsListed(
        List<(string ProductCode, string? Sid, MsiInstallContext Context)> registrations,
        string productCode,
        string? sid,
        MsiInstallContext context)
    {
        foreach (var registration in registrations)
            if (registration.Context == context
                && string.Equals(registration.ProductCode, productCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(registration.Sid, sid, StringComparison.OrdinalIgnoreCase))
                return true;

        return false;
    }

    /// <summary>
    /// The identity of the cached copy every registration of <paramref name="code"/>
    /// records, or null where any of them cannot be seen.
    ///
    /// NULL IS THE ANSWER THAT KEEPS THE FILE, as it is for
    /// <see cref="PackagesOpenedBy"/>, and every way a registration's copy can fail to
    /// be seen reaches it: a <c>LocalPackage</c> read that failed or came back empty, a
    /// value that names nothing, names a folder, will not open to an identity, or names
    /// a file that does not read as patch <paramref name="code"/>. One such registration
    /// is enough, because its copy is the one this candidate could be.
    ///
    /// NO SOURCE LIST OF THE PATCH IS READ, for the reason
    /// <see cref="IDeclaredProductCheck"/> gives: a registration whose cached copy is not
    /// there already keeps the file.
    ///
    /// A READ ANSWERING THAT THE PATCH IS NOT THERE KEEPS THE FILE LIKE ANY OTHER
    /// FAILED READ. Every registration here was named by one of the two routes moments
    /// earlier, so that answer contradicts it, and which copy the registration records
    /// is then not known.
    ///
    /// Several registrations can record one copy, so each path is looked at once.
    /// </summary>
    private IReadOnlyList<FileIdentity>? CopiesRecordedBy(
        string code,
        IReadOnlyList<(string ProductCode, string? Sid, MsiInstallContext Context)> registrations,
        WalkRestarts restarts)
    {
        if (_fileIdentities is null || _fileSystem is null) return null;

        var identities = new List<FileIdentity>(registrations.Count);
        var looked = new Dictionary<string, FileIdentity>(StringComparer.Ordinal);

        foreach (var (productCode, sid, context) in registrations)
        {
            var read = InstallerQueryService.GetPatchProperty(
                _msi, code, productCode, sid, context, MsiInstallProperty.LocalPackage, restarts,
                InstallerQueryService.PropertyRead.StandsWhereListedAsHeld);
            if (read.Unreadable) return null;

            var path = read.Value.TrimEnd('\0');
            if (path.Length == 0) return null;

            if (!looked.TryGetValue(path, out var recorded))
            {
                // File.Exists is false for a folder and for a path that will not parse,
                // and the identity read below opens folders too, so this is what keeps a
                // value naming a folder from standing in for a copy.
                if (!_fileSystem.File.Exists(path)) return null;

                if (_fileIdentities.ReadOutcome(path, out recorded) != FileIdentityRead.Read)
                    return null;

                // THE RECORDED COPY HAS TO READ AS THE SAME PATCH, for the reason the
                // product half's recorded package has to declare the same product: the
                // verdict rests on the record and the file agreeing.
                var declared = _identityReader.Read(path, isPatch: true, out _);
                if (declared is null
                    || !declared.Value.IsPatch
                    || !string.Equals(declared.Value.Code, code, StringComparison.Ordinal))
                    return null;

                looked[path] = recorded;
            }

            identities.Add(recorded);
        }

        return identities;
    }

    /// <summary>
    /// The verdict for the patch copy at <paramref name="candidatePath"/> against every
    /// file in <paramref name="recorded"/>, the cached copy every registration of its patch
    /// records: <see cref="DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile"/> where
    /// the copy is shown to be a different file from all of them,
    /// <see cref="DeclaredProductOutcome.DeclaredPatchRegistered"/> where it opens as one of
    /// them, and <see cref="DeclaredProductOutcome.CandidateIdentityUnestablished"/> where its
    /// own identity does not read, as <see cref="CompareWithOpened"/> answers for an
    /// installation package.
    /// </summary>
    private DeclaredProductOutcome CompareWithRecorded(string candidatePath, IReadOnlyList<FileIdentity> recorded)
    {
        var verdict = CompareWithOpened(
            new CandidateFile(candidatePath), recorded, [], [], [],
            DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, out _);
        return verdict == DeclaredProductOutcome.DeclaredProductInstalled
            ? DeclaredProductOutcome.DeclaredPatchRegistered
            : verdict;
    }

    /// <param name="Outcome">The verdict the declared code alone gives.</param>
    /// <param name="RecordedPackages">
    /// For an installed product, the identity of every file an installation opens as
    /// its package; for a registered patch, the identity of the cached copy every
    /// registration records. Null where any of them could not be seen, and null for every
    /// other verdict.
    /// </param>
    /// <param name="ByName">
    /// Beside <paramref name="RecordedPackages"/> for an installed product, every package an
    /// installation opens that is compared by name, looked at only for a candidate whose name
    /// it could be (<see cref="OpenedPackages.ByName"/>). Null for every other verdict.
    /// </param>
    /// <param name="GivenUp">
    /// For an installed product whose <paramref name="RecordedPackages"/> is null because a
    /// package read was refused for a root given up for the pass, that root
    /// (<see cref="PackagesOpenedBy"/>); and beside <paramref name="SourcesUnsettled"/>, the root
    /// the first refusal it stands for was refused for, where it was one. Null for every other
    /// answer.
    /// </param>
    /// <param name="Cached">
    /// Beside <paramref name="RecordedPackages"/> for an installed product, the cached packages
    /// among them (<see cref="OpenedPackages.Cached"/>). Null for every other verdict.
    /// </param>
    /// <param name="Cause">
    /// For an installed product whose <paramref name="RecordedPackages"/> is null, the step that
    /// could not see a package (<see cref="PackagesOpenedBy"/>), which every candidate declaring
    /// the product is kept for. <see cref="DeclaredProductInstalledCause.None"/> for every other
    /// answer.
    /// </param>
    /// <param name="MissingPackageCodes">
    /// Beside <paramref name="RecordedPackages"/> for an installed product, the package code
    /// of every installation whose recorded package names nothing
    /// (<see cref="OpenedPackages.MissingPackageCodes"/>). Null where there is none, and for
    /// every other verdict.
    /// </param>
    /// <param name="UndeclaredPackageCodes">
    /// Beside <paramref name="RecordedPackages"/> for an installed product, the package code of
    /// every installation of it that has no package to open at all
    /// (<see cref="OpenedPackages.UndeclaredPackageCodes"/>). Null where there is none, and for
    /// every other verdict.
    /// </param>
    /// <param name="SourcesUnsettled">
    /// Beside <paramref name="RecordedPackages"/> for an installed product, the cause a file is kept
    /// for where an installation's own sources did not settle and it could be one of the program's
    /// packages by its package code (<see cref="OpenedPackages.SourcesUnsettled"/>), and
    /// <see cref="DeclaredProductInstalledCause.None"/> otherwise.
    /// </param>
    /// <param name="UnsettledPackageCodes">
    /// Beside <paramref name="SourcesUnsettled"/>, the package codes that, with the package names in
    /// <paramref name="ByName"/>, stand in for those sources (<see cref="OpenedPackages.UnsettledPackageCodes"/>).
    /// </param>
    /// <param name="SourcesRefusal">
    /// The refusal of an installation's own sources that <paramref name="Cause"/> or
    /// <paramref name="SourcesUnsettled"/> stands for, where either is one of the source refusals
    /// (<see cref="OpenedPackages.SourcesRefusal"/>); <see cref="SourceRefusal.None"/> otherwise.
    /// </param>
    private readonly record struct DeclarationAnswer(
        DeclaredProductOutcome Outcome,
        IReadOnlyList<FileIdentity>? RecordedPackages,
        IReadOnlyList<PackageByName>? ByName = null,
        string? GivenUp = null,
        IReadOnlyList<FileIdentity>? Cached = null,
        DeclaredProductInstalledCause Cause = DeclaredProductInstalledCause.None,
        IReadOnlyList<string>? MissingPackageCodes = null,
        IReadOnlyList<string>? UndeclaredPackageCodes = null,
        DeclaredProductInstalledCause SourcesUnsettled = DeclaredProductInstalledCause.None,
        IReadOnlyList<string>? UnsettledPackageCodes = null,
        SourceRefusal SourcesRefusal = SourceRefusal.None);

    /// <param name="Part">Why Part 2 did not release a file kept for sources that did not settle.</param>
    /// <param name="CandidatePackageCode">The candidate's own package code, where the settling read it and it read.</param>
    /// <param name="RecordLess">The candidate carries the code of an installation with no <c>InstallProperties</c> key.</param>
    private readonly record struct SettledNotes(UnsettledPart Part, string? CandidatePackageCode, bool RecordLess = false);

    /// <param name="Identities">The identity of every package read for every candidate.</param>
    /// <param name="ByName">
    /// Every package compared by name, looked at only for a candidate whose name it could be
    /// (<see cref="WithPackagesItCouldBe"/>).
    /// </param>
    /// <param name="Cached">
    /// The cached packages among <paramref name="Identities"/>, each the <c>LocalPackage</c> an
    /// installation records. The rest are packages its sources name.
    /// </param>
    /// <param name="MissingPackageCodes">
    /// The package code each installation records whose recorded package names nothing, read
    /// for <see cref="PackagesOpenedBy"/> (<see cref="RecordedPackageCode"/>). Null where there
    /// is none.
    /// </param>
    /// <param name="UndeclaredPackageCodes">
    /// The package code each installation records that has no package to open at all
    /// (<see cref="OpensNoPackage"/>), read for <see cref="PackagesOpenedBy"/>
    /// (<see cref="AddRecordedPackageCodes"/>), which a candidate is kept for carrying
    /// (<see cref="AsAnUndeclaredPackage"/>). Null where there is none.
    /// </param>
    /// <param name="SourcesUnsettled">
    /// Where an installation's own sources did not settle and the package codes the program's
    /// installations record, with its package names, stand in for them (<see cref="PackagesOpenedBy"/>), the cause a file is
    /// kept for where it could be one of their packages, that of the first such refusal; and
    /// <see cref="DeclaredProductInstalledCause.None"/> otherwise.
    /// </param>
    /// <param name="UnsettledPackageCodes">
    /// Beside <paramref name="SourcesUnsettled"/>, every package code the program's installations
    /// record and every one their cached packages carry (<see cref="KeptForUnsettledSources"/>).
    /// Null where <paramref name="SourcesUnsettled"/> is <see cref="DeclaredProductInstalledCause.None"/>.
    /// </param>
    /// <param name="SourcesRefusal">
    /// Beside <paramref name="SourcesUnsettled"/>, the first refusal it stands for
    /// (<see cref="SourceRefusal"/>), which says which place a registry reading differed at.
    /// <see cref="SourceRefusal.None"/> where <paramref name="SourcesUnsettled"/> is
    /// <see cref="DeclaredProductInstalledCause.None"/>.
    /// </param>
    private sealed record OpenedPackages(
        IReadOnlyList<FileIdentity> Identities,
        IReadOnlyList<PackageByName> ByName,
        IReadOnlyList<FileIdentity> Cached,
        IReadOnlyList<string>? MissingPackageCodes = null,
        IReadOnlyList<string>? UndeclaredPackageCodes = null,
        DeclaredProductInstalledCause SourcesUnsettled = DeclaredProductInstalledCause.None,
        IReadOnlyList<string>? UnsettledPackageCodes = null,
        SourceRefusal SourcesRefusal = SourceRefusal.None);

    /// <summary>
    /// A package compared by name: only a candidate whose name could be
    /// <paramref name="Name"/> can be it, so it is looked at for such a candidate alone
    /// (<see cref="WithPackagesItCouldBe"/>). A package in a folder on the network, under a drive
    /// letter this process finds no drive at, or on an optical or removable drive that answers that
    /// it is not ready or has no media in it, has a <paramref name="Path"/> to read
    /// (<see cref="ComparedByName"/>). The package the media search opens has none
    /// (<see cref="NamesAMediaPackagePath"/>), and keeps every candidate whose name it could be.
    /// </summary>
    /// <param name="Path">
    /// The path Windows Installer opens, the source folder and the package name; null for the
    /// package the media search looks for at the list's media package path on each drive it
    /// tries, for a package of a source in a form not compared, and for a package of sources
    /// that did not settle.
    /// </param>
    /// <param name="Name">The package name.</param>
    /// <param name="GivenUpRoot">
    /// Where the name is held for sources that did not settle, the root whose give-up left them
    /// unread, and null where none did (<see cref="AddPackageNamesToHold"/>).
    /// </param>
    /// <param name="ForSourceNotCompared">
    /// Whether the entry is there, at least in part, for a source in a form the check does not
    /// compare (<see cref="AddPackagesAtSources"/>).
    /// </param>
    private readonly record struct PackageByName(
        string? Path, string Name, string? GivenUpRoot = null, bool ForSourceNotCompared = false);

    /// <summary>
    /// What a <c>SourceList</c> key read from the registry holds (<see cref="ReadSourceList"/>).
    /// </summary>
    /// <param name="PackageName">The package name.</param>
    /// <param name="Folders">The list's folders, and the folder used last where it is one.</param>
    /// <param name="MediaSearch">
    /// Whether the list has a media source or a media package path, either of which sends
    /// Windows Installer looking for the package by its name on the drives it tries.
    /// </param>
    private readonly record struct ListedSources(string PackageName, List<string> Folders, bool MediaSearch);

    /// <summary>
    /// What the product keys no installation accounts for say (<see cref="ReadUnlistedKeys"/>).
    /// </summary>
    /// <param name="Codes">The product codes that keep a candidate declaring one.</param>
    /// <param name="Packages">
    /// The packages the keys with an <c>InstallProperties</c> key open, by identity.
    /// </param>
    /// <param name="PackageNames">
    /// Every package name the keys with an <c>InstallProperties</c> key give to compare by name.
    /// </param>
    /// <param name="PackagesOfKeysWithout">
    /// The packages at the folders on the source lists of keys without one, by identity.
    /// </param>
    /// <param name="PackageNamesOfKeysWithout">
    /// The package names the source lists of keys without one give to compare by name: a list
    /// searching media, a folder compared by name, and a package whose read did not settle
    /// (<see cref="AddPackagesAtListedFolders"/>).
    /// </param>
    /// <param name="NotAllSeen">
    /// Whether a key left a second copy not ruled out (<see cref="ReadUnlistedKeys"/>).
    /// </param>
    /// <param name="GivenUp">
    /// Where <paramref name="NotAllSeen"/> or <paramref name="KeysWithoutUnread"/> is true only
    /// because reads were refused for roots given up for the pass, the first of those roots, and
    /// null otherwise.
    /// </param>
    /// <param name="KeysWithoutUnread">
    /// Whether a key without an <c>InstallProperties</c> key left its source lists not all read
    /// (<see cref="AddPackagesAtListedFolders"/>), which keeps every installation package.
    /// </param>
    /// <param name="KeyCounts">
    /// How the keys with an <c>InstallProperties</c> key that were not all seen were not seen
    /// (<see cref="UnlistedKeyCounts"/>).
    /// </param>
    private sealed record UnlistedKeysRead(
        HashSet<string> Codes,
        List<FileIdentity> Packages,
        HashSet<string> PackageNames,
        List<FileIdentity> PackagesOfKeysWithout,
        HashSet<string> PackageNamesOfKeysWithout,
        bool NotAllSeen,
        string? GivenUp,
        bool KeysWithoutUnread,
        UnlistedKeyCounts KeyCounts);

    /// <summary>
    /// What the <c>Patches</c> listings of a set of product keys say
    /// (<see cref="ListingsOf"/>).
    /// </summary>
    /// <param name="Named">Every patch code a listing names.</param>
    /// <param name="NotEstablished">Whether a listing was not established, so may name any patch.</param>
    private sealed record UnlistedListings(HashSet<string> Named, bool NotEstablished)
    {
        /// <summary>Whether these listings could name <paramref name="patchCode"/>.</summary>
        internal bool CouldName(string patchCode) => NotEstablished || Named.Contains(patchCode);
    }

    /// <summary>
    /// One candidate's path, and the identity of the file there, read the first time it is
    /// asked for and once.
    /// </summary>
    private sealed class CandidateFile(string path)
    {
        private (FileIdentityRead Outcome, FileIdentity Identity)? _read;

        internal string FilePath { get; } = path;

        /// <summary>
        /// What <paramref name="identities"/> answers for <see cref="FilePath"/>, with the identity
        /// where it reads.
        /// </summary>
        internal FileIdentityRead ReadIdentity(IFileIdentityReader identities, out FileIdentity identity)
        {
            if (_read is null)
            {
                var outcome = identities.ReadOutcome(FilePath, out var read);
                _read = (outcome, read);
            }

            identity = _read.Value.Identity;
            return _read.Value.Outcome;
        }
    }

    /// <param name="ByDeclaredCode">
    /// Every listed installation registered under a code other than the one its cached
    /// package declares, keyed by the declared code.
    /// </param>
    /// <param name="UnreadPackageNotRuledOut">
    /// Whether an installation whose cached package did not say what it declares is not
    /// shown by its own record to be an ordinary installation, nor shown to open no package
    /// (<see cref="OpensNoPackage"/>), nor, where it records no cached package, shown by its
    /// <c>InstallProperties</c> key to record none as well and to open nothing but packages that
    /// can all be seen; or one shown to open no package that has no <c>InstallProperties</c> key and
    /// a recorded package code that does not read (<see cref="SettlesByItsPackageCode"/>).
    /// </param>
    /// <param name="Opened">
    /// The packages the sources of each installation recording no cached package name, where
    /// its record does not show an ordinary installation, or of an ordinary one whose recorded
    /// package code does not read as a GUID both ways, and every one of them was seen, which
    /// every candidate the answer would let through is compared with.
    /// </param>
    /// <param name="GivenUp">
    /// Where <paramref name="UnreadPackageNotRuledOut"/> is true only because reads of sources
    /// were refused for roots given up for the pass, the first of those roots, and null
    /// otherwise (<see cref="LinksOf"/>).
    /// </param>
    /// <param name="RecordedPackageCodes">
    /// The package code each ordinary installation records whose cached package did not say what
    /// it declares, read through the API and from the product key, and both codes where the two
    /// differ (<see cref="KeptByItsPackageCode"/>); and the same of each installation recording no
    /// cached package that its sources release, and of each with no package to open and no
    /// <c>InstallProperties</c> key (<see cref="AddRecordedPackageCodes"/>). Every candidate the
    /// answer would let through is put to them (<see cref="AsAnUndeclaredPackage"/>). Null or empty
    /// where there is none.
    /// </param>
    /// <param name="RecordLessPackageCodes">
    /// Among <paramref name="RecordedPackageCodes"/>, the package code each installation with no
    /// package to open and no <c>InstallProperties</c> key records. Null where there is none.
    /// </param>
    /// <param name="LostCopies">
    /// Each installation its sources release that records no cached package and no package code that
    /// reads, where every package at its sources declares its product code
    /// (<see cref="SourcesHoldOnlyItsOwnPackage"/>), or where none is found or one does not and
    /// nothing in its record can have changed that code (<see cref="NothingCanHaveChangedItsProductCode"/>).
    /// A candidate the answer would let through that declares its code is kept as its lost cached
    /// copy (<see cref="DeclaredProductInstalledCause.LostCopyByProductCode"/>), unless the candidate's
    /// package code reads and is among those of the packages at its sources. Null where there is none.
    /// </param>
    private sealed record InstallationLinks(
        Dictionary<string, List<(string RegisteredCode, string? Sid, MsiInstallContext Context)>> ByDeclaredCode,
        bool UnreadPackageNotRuledOut,
        OpenedPackages Opened,
        string? GivenUp,
        IReadOnlyList<string>? RecordedPackageCodes = null,
        IReadOnlyList<string>? RecordLessPackageCodes = null,
        IReadOnlyList<LostCopy>? LostCopies = null);

    /// <summary>
    /// One installation's lost cached copy (<see cref="InstallationLinks.LostCopies"/>): the code it is
    /// registered under, and the package codes of the packages at its sources, empty where none
    /// was found or every package there declares another product.
    /// </summary>
    private sealed record LostCopy(string ProductCode, IReadOnlyList<string> AtSources);

    /// <summary>
    /// What one pass has asked Windows about installations and patch registrations,
    /// kept so that nothing outlives the pass and nothing is asked twice inside it, except
    /// whether an installation has no package to open, which is asked again until one is
    /// found (<see cref="OpensNoPackageOf"/>).
    /// </summary>
    private sealed class PassAnswers
    {
        private readonly IMsiApi _msi;
        private readonly Dictionary<string, (IReadOnlyList<(string? Sid, MsiInstallContext Context)> Instances, bool Unaskable)>
            _instances = new(StringComparer.Ordinal);

        private readonly Dictionary<string, List<(string? Sid, MsiInstallContext Context)>> _listed;

        private InstallerQueryService.PatchHolderMap? _holders;
        private bool _holdersRead;


        internal PassAnswers(
            IMsiApi msi,
            IReadOnlyList<ListedInstallation> installations,
            CancellationToken cancellationToken,
            Action<SourceFolderWait?>? waitingOn,
            Action<TimeSpan>? walkPause)
        {
            _msi = msi;
            Restarts = WalkRestarts.For(cancellationToken, walkPause);
            _listed = InstallerQueryService.InstallationsByCode(
                installations.Select(i => (i.ProductCode, i.UserSid, (MsiInstallContext)i.Context)));
            Installations = installations;
            CancellationToken = cancellationToken;
            WaitingOn = waitingOn;
        }

        internal CancellationToken CancellationToken { get; }

        /// <summary>
        /// What <see cref="PatchHolders"/> walks the patch lists one at a time with, where the
        /// walk of every list at once stops at a row that did not read: null where the caller
        /// handed in no account whose keys with no code are all accounted for.
        /// </summary>
        internal InstallerQueryService.PatchListsOneAtATime? PatchListsOneAtATime { get; init; }

        /// <summary>
        /// The restarts the pass shares among the Windows Installer lists it walks and the
        /// properties it reads (<see cref="WalkRestarts.KeyedRead"/>).
        /// </summary>
        internal WalkRestarts Restarts { get; }

        /// <summary>
        /// The source lists an error stopped every walk of, so the pass walks each once where
        /// it asks for it again (<see cref="SourcesOf"/>).
        /// </summary>
        internal HashSet<(string Code, string? Sid, MsiInstallContext Context, uint SourceType)> SourceListsNoWalkRead { get; } = [];

        /// <summary>
        /// Told each wait a read makes, naming the root it is under, and null when that wait
        /// ends (<see cref="AnswersWithin"/>).
        /// </summary>
        internal Action<SourceFolderWait?>? WaitingOn { get; }

        /// <summary>
        /// How many waits the pass has made, each told to <see cref="WaitingOn"/> where one is
        /// set (<see cref="AnswersWithin"/>, <see cref="DeclaredProductScreening.WaitCount"/>).
        /// </summary>
        internal int WaitCount { get; set; }

        /// <summary>
        /// For each root the pass has read under or been told to stop waiting for, a task
        /// completed once the caller stops waiting for it, with the root as the caller spelled
        /// it, keyed by root without case. A stop comes from the caller's thread and is looked
        /// for on the pass's, so this is the concurrent kind.
        /// </summary>
        private readonly ConcurrentDictionary<string, TaskCompletionSource<string>> _stops =
            new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// An action that stops waiting for <paramref name="root"/> for the rest of the pass, from
        /// any thread (<see cref="SourceFolderWait.StopWaiting"/>): a wait there ends at once, and
        /// the read that sees the stop gives the root up (<see cref="AnswersWithin"/>), under the
        /// spelling of the wait the caller stopped. A second stop is the same as the first.
        ///
        /// The action holds that root's stop and that spelling and nothing else, so a window still
        /// holding the wait after the pass has ended does not keep the pass alive.
        /// </summary>
        internal Action StopFor(string root)
        {
            var stop = StopOf(root);
            return () => stop.TrySetResult(root);
        }

        /// <summary>
        /// The task the action from <see cref="StopFor"/> completes for <paramref name="root"/>,
        /// with the root as the first stop spelled it.
        /// </summary>
        internal Task<string> Stopped(string root) => StopOf(root).Task;

        // Made to run its continuations asynchronously, so code that continues from a stop runs
        // on the thread pool and not on the caller's thread, which completes it. The pass waits
        // on it with FrameworkTask.WaitAny, on the task's wait handle, which the caller's thread
        // sets as it completes the task.
        private TaskCompletionSource<string> StopOf(string root) =>
            _stops.GetOrAdd(root, _ => new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously));

        /// <summary>
        /// The volume the Installer folder is on, from its final path as the scan resolved it,
        /// asked the first time a package read here needs it and kept for the pass; null where
        /// the folder was not resolved or its volume cannot be named
        /// (<see cref="IFileIdentityReader.VolumeOf"/>). Its value is made once even where reads
        /// on two threads ask for it together.
        /// </summary>
        internal Lazy<VolumeName?> InstallerFolderVolume { get; init; } = new(() => null);

        /// <summary>
        /// Whether a folder, not yet resolved, is the Installer folder itself: true, false, or null
        /// where that was not established; null where the pass's caller gave no such test
        /// (<see cref="DeclaredProductCheck.IsNotTheInstallerFolder"/>).
        /// </summary>
        internal Func<string, bool?>? IsTheInstallerFolder { get; init; }

        /// <summary>
        /// Each <c>InstallSource</c> folder the pass has asked about, by its spelling, case
        /// included: whether it is the Installer folder, null where that was not answered, and
        /// the root whose give-up refused it where that is what answered
        /// (<see cref="DeclaredProductCheck.InstallerFolderAnswer"/>).
        /// </summary>
        internal Dictionary<string, (bool? IsIt, string? GivenUp)> InstallSourceFolders { get; } =
            new(StringComparer.Ordinal);

        /// <summary>The pass's links, once the first declared code has been asked about.</summary>
        internal InstallationLinks? Links { get; set; }

        /// <summary>
        /// The running account's own per-user-unmanaged installations whose lists the pass has
        /// read, each keyed by its code and account joined by a space, which neither holds, and
        /// compared without case, as codes and accounts are; with whether every package its
        /// sources name was read or left to be compared by name the first time it was read.
        /// </summary>
        private readonly Dictionary<string, bool> _ownPerUserLists = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Counts one of the running account's own per-user-unmanaged lists as read
        /// (<see cref="AddSourcePackages"/>), with <paramref name="seen"/>, whether every package
        /// its sources name was read or left to be compared by name (<see cref="PackageByName"/>).
        /// An installation read again in the pass, for another declared code or as a second copy,
        /// is counted by its first reading only.
        /// </summary>
        internal void OwnPerUserListRead(string code, string? sid, bool seen) =>
            _ownPerUserLists.TryAdd(code + " " + sid, seen);

        /// <summary>
        /// The running account's own per-user-unmanaged lists the pass read
        /// (<see cref="OwnPerUserListRead"/>), by whether every package each names was read or
        /// left to be compared by name.
        /// </summary>
        internal OwnPerUserSourceLists OwnPerUserLists() => new(
            Read: _ownPerUserLists.Values.Count(seen => seen),
            Kept: _ownPerUserLists.Values.Count(seen => !seen));

        /// <summary>
        /// Counts one file kept for a product key no installation accounts for, and answers
        /// <paramref name="kept"/>, the verdict that keeps it.
        /// </summary>
        internal DeclaredProductOutcome KeptForAKey(DeclaredProductOutcome kept, bool withInstallProperties)
        {
            if (withInstallProperties) _heldForKeysWith++;
            else _heldForKeysWithout++;

            return kept;
        }

        /// <summary>The files counted so far (<see cref="KeptForAKey"/>).</summary>
        internal UnlistedKeyHolds UnlistedHolds() => new(_heldForKeysWith, _heldForKeysWithout)
        {
            NotAllSeen = _heldForKeysNotAllSeen,
            KeysRecordUnsaid = UnlistedRead?.KeyCounts.RecordUnsaid ?? 0,
            KeysCachedPackageGone = UnlistedRead?.KeyCounts.PackageGone ?? 0,
            KeysCachedPackageUnsaid = UnlistedRead?.KeyCounts.PackageUnsaid ?? 0,
            KeysHiveNotLoaded = UnlistedRead?.KeyCounts.HiveNotLoaded ?? 0,
            KeysSourcesUnread = UnlistedRead?.KeyCounts.SourcesUnread ?? 0,
            KeysNoCachedPackageInstallerFolder = UnlistedRead?.KeyCounts.NoCachedPackageInstallerFolder ?? 0,
            KeysCachedPackageIsAFolder = UnlistedRead?.KeyCounts.PackageIsAFolder ?? 0,
        };

        /// <summary>
        /// Counts one file kept because the product keys no installation accounts for were not all
        /// seen, which <see cref="KeptForAKey"/> counts as well.
        /// </summary>
        internal void KeptForKeysNotAllSeen() => _heldForKeysNotAllSeen++;

        private int _heldForKeysNotAllSeen;

        /// <summary>
        /// The files kept for sources that did not settle, a missing cached package and a package
        /// code no installation shows, counted as each is settled (<see cref="SourcesHoldTally"/>).
        /// </summary>
        internal SourcesHoldTally SourcesHeld { get; } = new();

        /// <summary>
        /// What the pass has found about the two conditions that hold back every installation
        /// package it would otherwise let through (<see cref="CachedPackageCensus"/>).
        /// </summary>
        internal CensusTally Census { get; } = new();

        /// <summary>
        /// The packages opened by the installations not ruled out as second copies, or
        /// null where those read for every candidate could not all be seen, once
        /// <see cref="SecondCopiesRead"/>.
        /// </summary>
        internal OpenedPackages? SecondCopies { get; set; }

        /// <summary>Whether <see cref="SecondCopies"/> has been read for this pass.</summary>
        internal bool SecondCopiesRead { get; set; }

        /// <summary>
        /// The root whose give-up refused the read that left <see cref="SecondCopies"/> null,
        /// and null otherwise (<see cref="PackagesSecondCopiesOpen"/>).
        /// </summary>
        internal string? SecondCopiesGivenUp { get; set; }

        /// <summary>Every installation the caller's enumeration listed.</summary>
        internal IReadOnlyList<ListedInstallation> Installations { get; }

        private readonly Dictionary<(string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context),
            InstallerQueryService.PropertyRead> _patchStates = new();

        private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), NoPackageReading>
            _hasAPackage = new();

        /// <summary>
        /// What one installation was found to have to open
        /// (<see cref="DeclaredProductCheck.NoPackageReadingOf"/>): the answer of an earlier ask in
        /// this pass that found a package, without asking again, and otherwise
        /// <paramref name="ask"/>'s answer, one finding a package being kept for the rest of the
        /// pass. The code and the account compare without case, as <see cref="PatchStateOf"/>'s do.
        ///
        /// Only an answer finding a package is remembered, so an installation with none is asked
        /// again at the next call and a source list that appears while the pass runs is found
        /// there (<see cref="DeclaredProductCheck.OpensNoPackage"/>).
        /// </summary>
        internal NoPackageReading OpensNoPackageOf(
            string productCode, string? sid, MsiInstallContext context, Func<NoPackageReading> ask)
        {
            var key = (productCode.ToUpperInvariant(), sid?.ToUpperInvariant(), context);
            if (_hasAPackage.TryGetValue(key, out var found)) return found;

            var answer = ask();
            if (answer.Answer != NoPackageAnswer.OpensNone) _hasAPackage[key] = answer;
            return answer;
        }

        /// <summary>
        /// One installation's answer to the keyed read of a patch's <c>State</c>, asked
        /// once per pass whichever copy of the patch, and whichever of its target lists,
        /// asks. The codes and the account compare without case.
        /// </summary>
        internal InstallerQueryService.PropertyRead PatchStateOf(
            string patchCode, string productCode, string? sid, MsiInstallContext context)
        {
            var key = (patchCode.ToUpperInvariant(), productCode.ToUpperInvariant(), sid?.ToUpperInvariant(), context);
            if (!_patchStates.TryGetValue(key, out var read))
                _patchStates[key] = read = InstallerQueryService.GetPatchProperty(
                    _msi, patchCode, productCode, sid, context, MsiInstallProperty.State, Restarts);

            return read;
        }

        /// <summary>Every root given up for this pass, keyed by root without case.</summary>
        private readonly Dictionary<string, RootGivenUp> _givenUp = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The same roots, in the order the pass gave them up.</summary>
        private readonly List<RootGivenUp> _givenUpInOrder = [];

        /// <summary>
        /// Whether <paramref name="root"/> is given up for this pass, so that no package under
        /// it is read (<see cref="ReadSourcePackage"/>).
        /// </summary>
        internal bool IsGivenUp(string root) => _givenUp.ContainsKey(root);

        /// <summary>
        /// Gives <paramref name="root"/> up for the rest of the pass, by
        /// <paramref name="route"/>: a root under which a read has not answered within the time
        /// limit (<see cref="AnswersWithin"/>), one under which a package read has answered
        /// false only after waiting longer than <see cref="SourceFolderSlowFailure"/>, one whose
        /// package reads that answered false have taken longer than
        /// <see cref="SourceFolderFailedWaitBudget"/> between them (<see cref="TimeFailing"/>),
        /// one whose reads have taken longer than <see cref="SourceFolderReadBudget"/> between
        /// them, whatever each answered (<see cref="TimeReading"/>), and one the caller has
        /// stopped waiting for (<see cref="StopFor"/>). The reads under a drive include the one
        /// that asks its kind (<see cref="KindOf"/>).
        ///
        /// A ROOT GIVEN UP AGAIN TAKES WHICHEVER OF ITS ROUTES IS DECLARED FIRST IN
        /// <see cref="SourceRootGiveUpRoute"/>, so a read meeting more than one condition gives
        /// its root the first of them, whatever order they are checked in. The spelling kept is
        /// the one it was first given up under, which for a root the caller stopped waiting for
        /// is the spelling of the wait it stopped (<see cref="StopFor"/>).
        ///
        /// It runs on the pass's thread alone. A stop made on the caller's thread gives its root
        /// up here through the read that sees it (<see cref="AnswersWithin"/>).
        /// </summary>
        internal void GiveUp(string root, SourceRootGiveUpRoute route)
        {
            if (_givenUp.TryGetValue(root, out var given))
            {
                if (route < given.Route) given.Route = route;
                return;
            }

            given = new RootGivenUp(root, route);
            _givenUp[root] = given;
            _givenUpInOrder.Add(given);
        }

        /// <summary>
        /// Counts one more candidate kept where its check stopped at a read refused for
        /// <paramref name="root"/>, a root given up for this pass (<see cref="Screen"/>).
        /// </summary>
        internal void CountKept(string root) => _givenUp[root].FilesKept++;

        /// <summary>Every root given up for this pass, in the order it gave them up.</summary>
        internal IReadOnlyList<SourceRootGivenUp> GivenUp() =>
            _givenUpInOrder.Select(given => new SourceRootGivenUp(given.Root, given.Route, given.FilesKept)).ToList();

        /// <summary>
        /// How long the package reads under each root that answered false, each within
        /// <see cref="SourceFolderSlowFailure"/>, have taken in this pass, keyed by root without
        /// case (<see cref="ReadSourcePackage"/>).
        /// </summary>
        internal Dictionary<string, TimeSpan> TimeFailing { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// How long all the reads under each root have taken in this pass, whatever each
        /// answered, the read asking a drive its kind among them, keyed by root without case
        /// (<see cref="AnswersWithin"/>).
        /// </summary>
        internal Dictionary<string, TimeSpan> TimeReading { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Each drive's kind, or null where it did not answer within the time limit, once
        /// asked (<see cref="KindOf"/>). Keyed by the drive letter and its colon, without
        /// case.
        /// </summary>
        internal Dictionary<string, DriveType?> DriveKinds { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Whether each optical or removable drive asked about answered that it is not ready or
        /// has no media in it, by its letter and colon
        /// (<see cref="DeclaredProductCheck.IsNotReady"/>).
        /// </summary>
        internal Dictionary<string, bool> DrivesNotReady { get; } = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Whether Windows may follow a symbolic link reached through a network path, once
        /// read (<see cref="RemoteLinksCanBeFollowed"/>).
        /// </summary>
        internal bool? RemoteLinksFollowed { get; set; }

        /// <summary>
        /// Each package compared by name read for a candidate, keyed by its path, with what
        /// <see cref="ReadSourcePackage"/> answered and the root whose give-up refused it,
        /// where one did.
        /// </summary>
        internal Dictionary<string, (bool Settled, FileIdentity? Identity, string? GivenUp)> ByNameReads { get; } =
            new(StringComparer.Ordinal);

        /// <summary>Each declared patch's answer, keyed by patch code and target list.</summary>
        internal Dictionary<string, DeclarationAnswer> Patches { get; } = new(StringComparer.Ordinal);

        /// <summary>The product keys no installation accounts for.</summary>
        internal IReadOnlyList<UnlistedProductKey> UnlistedKeys { get; init; } = [];

        private int _heldForKeysWith;
        private int _heldForKeysWithout;

        /// <summary>What those keys say, read once (<see cref="ReadUnlistedKeys"/>).</summary>
        internal UnlistedKeysRead? UnlistedRead { get; set; }

        /// <summary>
        /// What the <c>Patches</c> listings of those keys say, for the keys with an
        /// <c>InstallProperties</c> key and the keys without one, gathered once
        /// (<see cref="PutPatchToUnlistedKeys"/>).
        /// </summary>
        internal (UnlistedListings With, UnlistedListings Without)? UnlistedListings { get; set; }

        /// <summary>What each path a package name opens read as (<see cref="ReachedByName"/>).</summary>
        internal Dictionary<string, (FileIdentityRead Outcome, FileIdentity Identity)> NamedFileReads { get; } =
            new(StringComparer.Ordinal);

        /// <summary>
        /// Every installation of one product code, asked once per pass whichever half
        /// asks.
        ///
        /// AN ANSWER LEAVING OUT AN INSTALLATION THE CALLER'S ENUMERATION LISTED COMES
        /// BACK UNASKABLE, the answer for a question that could not be put
        /// (<see cref="InstallerQueryService.HoldsEveryListedInstallation"/>). Held
        /// against that list, every installation the run knows of is asked about or the
        /// file is kept.
        /// </summary>
        internal (IReadOnlyList<(string? Sid, MsiInstallContext Context)> Instances, bool Unaskable)
            InstancesOf(string productCode)
        {
            if (!_instances.TryGetValue(productCode, out var resolved))
            {
                resolved = InstallerQueryService.ResolveProductInstances(_msi, productCode, Restarts);
                if (!resolved.Unaskable
                    && !InstallerQueryService.HoldsEveryListedInstallation(_listed, productCode, resolved.Instances))
                    resolved = (Array.Empty<(string?, MsiInstallContext)>(), true);

                _instances[productCode] = resolved;
            }

            return resolved;
        }

        /// <summary>
        /// Every patch registration the machine-wide enumeration lists, keyed by patch
        /// code, with the codes it listed with no program, or null where the enumeration did
        /// not run to its end and walking the lists one at a time
        /// (<see cref="PatchListsOneAtATime"/>) did not account for every list. Walked the first time a patch asks, and not at all on a pass
        /// holding none.
        /// </summary>
        internal InstallerQueryService.PatchHolderMap? PatchHolders
        {
            get
            {
                if (!_holdersRead)
                {
                    _holders = InstallerQueryService.EnumeratePatchHoldersAcrossAllProducts(_msi, Restarts,
                        CancellationToken, PatchListsOneAtATime);
                    _holdersRead = true;
                }

                return _holders;
            }
        }

        /// <summary>One root given up for the pass, as <see cref="GiveUp"/> and <see cref="CountKept"/> leave it.</summary>
        private sealed class RootGivenUp(string root, SourceRootGiveUpRoute route)
        {
            internal string Root { get; } = root;

            internal SourceRootGiveUpRoute Route { get; set; } = route;

            internal int FilesKept { get; set; }
        }
    }
}
