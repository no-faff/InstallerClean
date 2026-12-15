using System.IO.Abstractions.TestingHelpers;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

public class FileSystemScanServiceTests
{
    private static RegisteredPackage Registered(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}");

    /// <summary>
    /// A patch Windows reports superseded whose per-product condition the scan could
    /// NOT settle: the state on the row and no removable verdict, the verdict
    /// defaulting to unestablished. That is a machine the app cannot clear the file
    /// on, so it is kept and, where its file has gone, its absence is reported.
    ///
    /// IT IS ONE OF THE TWO SUPERSEDED SHAPES. The query service also emits a
    /// superseded row carrying IsRemovable: a positively read Superseded state with a
    /// positively read Uninstallable of zero, or with its own record holding no
    /// Uninstallable value, grants the verdict, and the per-product
    /// pass leaves it standing where every product sharing the patch was shown to hold
    /// nothing that could be uninstalled. See <see cref="SupersededAndOffered"/> and
    /// <see cref="SupersededAndCleared"/>.
    /// </summary>
    private static RegisteredPackage Superseded(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}", PatchState: 2);

    /// <summary>
    /// A superseded patch in the one shape that reaches the OFFER: the condition
    /// positively established clean, so the verdict survived, so the row still
    /// carries the removable flag when the scan finds its file on the disk.
    ///
    /// THE THREE FIELDS GO TOGETHER AND SEPARATING THEM WOULD MODEL A MACHINE THAT
    /// CANNOT EXIST. A removable verdict is granted from a Superseded state, and the
    /// per-product pass takes it away again unless the condition read
    /// AllNonRemovable, so a row carrying IsRemovable and an unestablished verdict
    /// is one no enumeration can produce.
    /// </summary>
    private static RegisteredPackage SupersededAndOffered(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}", PatchState: 2,
            IsRemovable: true, ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable);

    /// <summary>
    /// A superseded row whose per-product condition WAS established clean, which is
    /// the only shape that lands in the unaffected half.
    ///
    /// <see cref="Superseded"/> is not that shape and the difference is easy to miss:
    /// the verdict defaults to unestablished, deliberately, so a row built without one
    /// models a scan that could not settle the question and its absence is reported.
    /// </summary>
    private static RegisteredPackage SupersededAndCleared(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}", PatchState: 2,
            ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable);

    private static RegisteredPackage Obsoleted(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}", PatchState: 4);

    /// <summary>
    /// An obsoleted row whose per-product condition WAS established clean, which is
    /// the second arm of the silent side of the missing-file split.
    ///
    /// THE SPLIT'S SILENT SIDE IS A CONJUNCTION WITH TWO STATES UNDER IT, because
    /// the state test is "superseded OR obsoleted". <see cref="SupersededAndCleared"/>
    /// covers one. This covers the other, and production really does produce it: the
    /// per-product pass writes a verdict onto every claimed patch path it can judge
    /// without looking at which of the two states the patch is in, so an obsoleted
    /// patch on a clean product comes out of a real scan carrying AllNonRemovable.
    ///
    /// THE VERDICT IS WHAT PUTS IT ON THE SILENT SIDE. A row from
    /// <see cref="Obsoleted"/> carries no verdict, so where its file is absent it is
    /// reported, as An_obsoleted_patch_the_condition_could_not_clear_is_missing_and_affected
    /// shows; this one carries AllNonRemovable.
    /// </summary>
    private static RegisteredPackage ObsoletedAndCleared(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}", PatchState: 4,
            ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable);

    /// <summary>
    /// A superseded patch carrying the withheld flag: a row whose removable verdict the
    /// enumeration took away because it could not establish that nothing still needs
    /// the file.
    /// </summary>
    private static RegisteredPackage Withheld(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}",
            PatchState: 2, IsRemovable: false, RemovableWithheld: true);

    /// <summary>
    /// A patch whose State or Uninstallable read failed, so no verdict was ever
    /// established for it. Kept like the row above and for the opposite reason:
    /// that one the records called removable, this one they said nothing about.
    /// </summary>
    private static RegisteredPackage Unjudged(string path) =>
        new(path, "Test Product", "{00000000-0000-0000-0000-000000000001}",
            IsRemovable: false, VerdictUnreadable: true);

    private static IInstallerQueryService QueryReturning(InstallerQueryResult result)
    {
        var q = Substitute.For<IInstallerQueryService>();
        q.GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(result);
        return q;
    }

    /// <summary>
    /// A scan of one orphan against <paramref name="present"/> registered files
    /// on disk and <paramref name="missing"/> that Windows still names but are
    /// gone: the two numbers the correlation gate weighs against each other.
    /// </summary>
    private static Task<ScanResult> ScanWithRegisteredSplit(int present, int missing)
    {
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        var packages = new List<RegisteredPackage>();
        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));

        for (var i = 0; i < present; i++)
        {
            var path = $@"C:\Windows\Installer\present{i}.msi";
            packages.Add(Registered(path));
            fs.AddFile(path, new MockFileData("x"));
        }
        for (var i = 0; i < missing; i++)
            packages.Add(Registered($@"C:\Windows\Installer\gone{i}.msi"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));
        return new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync();
    }

    [Fact]
    public async Task ScanAsync_does_not_let_a_registered_file_outside_the_folder_hold_the_survivor_count_up()
    {
        // The survivor count is what disarms the gate, so it counts only a
        // registered path inside the walked folder. Packages cached under a user
        // profile, which is where Windows Installer caches a per-user unmanaged
        // install, exist and are registered and say nothing whatever about the
        // folder this scan walked. COUNTING THEM WOULD HOLD THE COUNT PAST THE
        // ABSOLUTE BOUND and disarm the gate on a machine whose folder
        // correlation is wholly broken.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        var packages = new List<RegisteredPackage>();
        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));

        for (var i = 0; i < 3; i++)
        {
            var elsewhere = $@"C:\Users\someone\AppData\Local\Package Cache\p{i}.msi";
            packages.Add(Registered(elsewhere));
            fs.AddFile(elsewhere, new MockFileData("x"));
        }
        // Enough in-folder registrations that the gate has something to ask
        // about, all of them gone from disk, which is the collapse it is for.
        for (var i = 0; i < 20; i++)
            packages.Add(Registered($@"C:\Windows\Installer\gone{i}.msi"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync());

        Assert.Equal(StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanCorrelationFailed), ex.Message);
    }

    [Fact]
    public async Task ScanAsync_does_not_weigh_a_missing_file_the_folder_never_held_against_the_folder()
    {
        // The other half of the same measurement. Both counts ask about
        // registrations naming this folder. AN ABSENT REGISTRATION THAT WAS NEVER
        // IN THE FOLDER MUST NOT COUNT AGAINST THE CORRELATION: it says nothing
        // about it and could never answer back on the survivor side. This
        // machine's folder correlation is perfect, two of two present, and forty
        // needed files registered elsewhere have gone.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        var packages = new List<RegisteredPackage>();
        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));

        for (var i = 0; i < 2; i++)
        {
            var here = $@"C:\Windows\Installer\present{i}.msi";
            packages.Add(Registered(here));
            fs.AddFile(here, new MockFileData("x"));
        }
        for (var i = 0; i < 40; i++)
            packages.Add(Registered($@"C:\Users\someone\AppData\Local\Package Cache\gone{i}.msi"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));
        var result = await new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync();

        Assert.Single(result.RemovableFiles);
        // And the banner is untouched, which is the reason the gate got its own
        // counter instead of this one being narrowed: a needed file registered
        // anywhere and now gone is exactly as much of a problem, so the alarm
        // still fires on all forty.
        Assert.Equal(40, result.MissingAffectedCount);
    }

    [Fact]
    public async Task ScanAsync_refuses_when_no_record_names_a_file_in_the_folder_it_walked()
    {
        // The question a survivor count cannot ask. Every registration here names
        // a file on a drive the walk never touched, which is what an image
        // restore that moved the system volume's letter leaves behind, so nothing
        // in the folder can be matched against anything and the whole of it would
        // otherwise be offered. Five missing rows is below the proportional
        // clause's twenty, so the numeric gate cannot see this machine at all.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        var packages = new List<RegisteredPackage>();
        for (var i = 0; i < 5; i++)
            packages.Add(Registered($@"D:\Windows\Installer\needed{i}.msi"));

        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync());

        Assert.Equal(StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanNoRegisteredFileInFolder), ex.Message);
    }

    [Fact]
    public async Task ScanAsync_still_scans_when_the_records_name_the_folder_and_the_files_are_simply_gone()
    {
        // The control that separates the two machines, and the reason the check
        // above ignores existence. This one had its cache emptied by another
        // tool: not one registered file is on disk either, and every one of them
        // still names the folder, so the comparison worked and the orphans are
        // real. Four missing rows keeps the numeric gate out of it.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        var packages = new List<RegisteredPackage>();
        for (var i = 0; i < 4; i++)
            packages.Add(Registered($@"C:\Windows\Installer\gone{i}.msi"));

        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));
        var result = await new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync();

        Assert.Single(result.RemovableFiles);
        Assert.Equal(4, result.MissingAffectedCount);
    }

    [Fact]
    public async Task ScanAsync_does_not_refuse_a_registered_set_it_was_handed_none_of()
    {
        // Nothing can be asked of no rows. An empty registered set is the
        // installer database being unreadable, which InstallerQueryService
        // refuses on its own before the scan sees it, and a gate here reporting a
        // mismatch it never measured would be the fault this project keeps
        // naming: a section that could not measure printing the sentence somebody
        // would be glad to see.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));

        var query = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));
        var result = await new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync();

        Assert.Single(result.RemovableFiles);
    }

    [Fact]
    public async Task ScanAsync_refuses_a_correlation_that_one_surviving_package_would_have_disarmed()
    {
        // The finding: testing for a total collapse meant a single registered
        // file still on disk disarmed the gate entirely, and a mismatch that
        // spares one path in two hundred is the same fault as one that spares
        // none.
        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            ScanWithRegisteredSplit(present: 1, missing: 30));

        Assert.Equal(StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanCorrelationFailed), ex.Message);
    }

    [Fact]
    public async Task ScanAsync_weighs_a_missing_superseded_registration_in_the_correlation_gate()
    {
        // THE MISSING SIDE COUNTS SUPERSEDED ROWS, PINNED SO NOBODY READS IT AS AN
        // ACCIDENT. Both sides of the gate's proportion ask about one population, the
        // registrations naming a file directly in the walked folder: the survivor side
        // counts every such registration whose file is there, superseded ones included,
        // and the missing side every such registration whose file has gone, superseded
        // ones included. A superseded file having gone is not read as its expected end
        // state.
        //
        // So this machine reaches the bound: one registered file present in the folder,
        // twenty absent and all of them superseded, and an offer with something in it.
        // Refusing is the safe direction, and the shape is not one a healthy machine
        // takes.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        const string present = @"C:\Windows\Installer\present.msi";
        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));
        fs.AddFile(present, new MockFileData("x"));

        var packages = new List<RegisteredPackage> { Registered(present) };
        for (var i = 0; i < 20; i++)
            packages.Add(Superseded($@"C:\Windows\Installer\gone{i}.msp"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync());

        Assert.Equal(StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanCorrelationFailed), ex.Message);
    }

    [Fact]
    public async Task ScanAsync_does_not_refuse_a_machine_that_has_merely_lost_most_of_its_cache()
    {
        // Machines with most of their registered files gone are real: another
        // tool emptying the folder is exactly what the missing-from-disk banner
        // exists for, and refusing that scan would take away a list they can act
        // on. Three survivors is past the absolute bound and stays a scan.
        var result = await ScanWithRegisteredSplit(present: 3, missing: 30);

        Assert.Single(result.RemovableFiles);
        Assert.Equal(30, result.MissingAffectedCount);
    }

    [Fact]
    public async Task ScanAsync_counts_a_superseded_file_on_disk_as_a_registered_file_on_disk()
    {
        // A real run in the result logs sits exactly here: 52 registered files,
        // more missing than registered once the superseded ones are counted, and
        // ten superseded patches found on disk and offered. Those ten are
        // registered paths that resolved to real files, so the two halves of
        // the scan demonstrably line up, and a gate that only looked at the
        // non-removable rows would have refused that machine its scan.
        //
        // THE ROW HAS TO BE A REMOVABLE ONE OR THIS TEST CANNOT FAIL AT ITS OWN
        // SUBJECT. Built with the plain superseded helper it is not offered, so it is
        // one of the non-removable rows, and the gate this test exists to hold would
        // count it whether or not it counted the removable ones. The offer count
        // below is what says the row was really on the removable side.
        const string orphan = @"C:\Windows\Installer\orphan.msi";
        const string needed = @"C:\Windows\Installer\needed.msi";
        const string superseded = @"C:\Windows\Installer\superseded.msp";
        var packages = new List<RegisteredPackage> { Registered(needed), SupersededAndOffered(superseded) };
        for (var i = 0; i < 30; i++)
            packages.Add(Registered($@"C:\Windows\Installer\gone{i}.msi"));

        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));
        fs.AddFile(needed, new MockFileData("x"));
        fs.AddFile(superseded, new MockFileData("x"));

        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly()));
        var result = await new FileSystemScanService(query, fs, new[] { orphan }, null).ScanAsync();

        Assert.Equal(2, result.RemovableFiles.Count);
        Assert.Equal(30, result.MissingAffectedCount);
    }

    [Fact]
    public async Task ScanAsync_does_not_refuse_a_small_machine_where_two_survivors_are_a_tenth_of_it()
    {
        // The proportional bound doing its own work: two present out of twenty
        // is a tenth of the registrations, which is nothing like a collapse, and
        // without it the absolute bound alone would refuse this scan.
        var result = await ScanWithRegisteredSplit(present: 2, missing: 18);

        Assert.Single(result.RemovableFiles);
    }

    // The proportional clause reduces to 19P < M with P floored at one so, for
    // each P the absolute bound admits, the answer changes between M = 19P and
    // one more than it, and no survivors answers on one survivor's threshold.
    // Both sides of each are pinned here because the clause is written as
    // P * 20 < P + M, which invites being "simplified" into a percentage, and a
    // percentage moves the bound by one without failing anything else. The
    // (0, 1) row is the floor's own: without it a single registered file missing
    // from a machine with one orphan in the folder refused the entire scan.
    [Theory]
    [InlineData(0, 1, false)]
    [InlineData(0, 19, false)]
    [InlineData(0, 20, true)]
    [InlineData(1, 19, false)]
    [InlineData(1, 20, true)]
    [InlineData(2, 38, false)]
    [InlineData(2, 39, true)]
    public async Task The_proportional_bound_is_pinned_on_both_sides(int present, int missing, bool refuses)
    {
        if (!refuses)
        {
            Assert.Single((await ScanWithRegisteredSplit(present, missing)).RemovableFiles);
            return;
        }

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            ScanWithRegisteredSplit(present, missing));
        Assert.Equal(StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanCorrelationFailed), ex.Message);
    }

    [Fact]
    public async Task ScanAsync_refuses_when_the_root_never_resolved_and_nothing_survived_the_guard()
    {
        // A path on a drive letter nothing is mounted on gives the resolver no
        // existing ancestor to open, which is the degraded root: every candidate
        // is then measured against a spelling rather than a location, every one
        // is refused, and the run would otherwise report the folder as clean.
        var unmounted = Helpers.TestHost.FirstUnmountedDriveLetter();
        if (unmounted is null)
            return; // every letter is in use on this host

        var root = $@"{unmounted}:\Windows\Installer";
        var orphan = $@"{root}\orphan.msi";
        var needed = $@"{root}\needed.msi";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(needed) }.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(orphan, new MockFileData("x"));
        fs.AddFile(needed, new MockFileData("x"));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, fs, new[] { orphan }, root).ScanAsync());

        Assert.Equal(StopMessages.NothingRemoved(InstallerClean.Resources.Strings.Error_ScanCacheRootUnresolved), ex.Message);
    }

    [Fact]
    public async Task ScanAsync_does_not_refuse_when_a_resolved_root_simply_refused_a_candidate()
    {
        // The other half of the pair, and the reason the gate needs both: a
        // refusal against a root the kernel did expand is a real answer about a
        // real file, however many of them there are. %TEMP% stands in for the
        // cache root because it exists, so it resolves; the candidate sits
        // somewhere else, so it is refused. It is spelled as the kernel spells
        // it, as a cache folder the scan accepts is: the scan stops before its
        // walk where Windows reports the folder at another path.
        var root = InstallerCacheHelpers.ResolveFinalPath(Path.GetTempPath())
            .TrimEnd(Path.DirectorySeparatorChar);
        const string elsewhere = @"C:\Windows\Installer\elsewhere.msi";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(Path.Combine(root, "needed.msi")) }.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(elsewhere, new MockFileData("x"));
        fs.AddFile(Path.Combine(root, "needed.msi"), new MockFileData("x"));

        var result = await new FileSystemScanService(query, fs, new[] { elsewhere }, root).ScanAsync();

        Assert.Empty(result.RemovableFiles);
    }

    [Fact]
    public async Task ScanAsync_holds_back_and_counts_a_candidate_the_containment_check_refused()
    {
        // The fixture above: %TEMP% stands in for a cache root that resolved, and the
        // candidate sits somewhere else, so the containment check refuses it. It is kept
        // on the withheld list, which puts it on the left-alone line and in the Details
        // window, counted under the check's refusals, and the finished screen counts it
        // among the files held back rather than giving the all-clear.
        var root = InstallerCacheHelpers.ResolveFinalPath(Path.GetTempPath())
            .TrimEnd(Path.DirectorySeparatorChar);
        const string elsewhere = @"C:\Windows\Installer\elsewhere.msi";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(Path.Combine(root, "needed.msi")) }.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(elsewhere, new MockFileData(new byte[300]));
        fs.AddFile(Path.Combine(root, "needed.msi"), new MockFileData("x"));

        var result = await new FileSystemScanService(query, fs, new[] { elsewhere }, root).ScanAsync();

        Assert.Empty(result.RemovableFiles);
        var held = Assert.Single(result.WithheldFiles!);
        Assert.Equal(elsewhere, held.FullPath);
        Assert.Equal(300, held.SizeBytes);
        Assert.Equal(1, result.WithheldBy.ContainmentRefusedCount);
        Assert.Equal(0, result.WithheldBy.ContainmentUnestablishedCount);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
        Assert.Equal(1, result.UnsettledHeldBackCount);
        Assert.True(result.HasUnsettledHeldBack);
    }

    [Fact]
    public async Task ScanAsync_keeps_a_superseded_patch_the_containment_check_refused_and_counts_it_held_back()
    {
        // A superseded row that carried its removable verdict to the offer, whose path
        // the containment check refuses: %TEMP% stands in for a cache root that
        // resolved, and the path sits somewhere else. The row stays a registered file,
        // so the left-alone line has it already. It is counted by the check's verdict
        // and among the superseded files held back, so a run holding nothing else back
        // is not given the all-clear.
        var root = InstallerCacheHelpers.ResolveFinalPath(Path.GetTempPath())
            .TrimEnd(Path.DirectorySeparatorChar);
        const string patch = @"C:\Windows\Installer\refused.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { SupersededAndOffered(patch) }.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(patch, new MockFileData(new byte[500]));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), root).ScanAsync();

        Assert.Empty(result.RemovableFiles);
        Assert.Equal(patch, Assert.Single(result.RegisteredPackages).LocalPackagePath);
        Assert.Empty(result.WithheldFiles!);
        Assert.Equal(1, result.SupersededContainmentRefusedCount);
        Assert.Equal(0, result.SupersededContainmentUnestablishedCount);
        // The refused row stays on the kept list, so its size is still in the kept bytes.
        Assert.Equal(500, result.RegisteredSupersededBytes);
        Assert.Equal(0, result.WithheldCount);
        Assert.Equal(1, result.SupersededHeldBackCount);
        Assert.Equal(1, result.UnsettledHeldBackCount);
        Assert.True(result.HasUnsettledHeldBack);
    }

    [Fact]
    public async Task ScanAsync_never_offers_a_withheld_patch_for_removal()
    {
        const string patch = @"C:\Windows\Installer\withheld.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Withheld(patch) }.AsReadOnly(), UnaccountedProductCount: 1));

        var fs = new MockFileSystem();
        fs.AddFile(patch, new MockFileData("x"));

        var result = await new FileSystemScanService(query, fs, new[] { patch }, null).ScanAsync();

        Assert.Empty(result.RemovableFiles);
        Assert.Single(result.RegisteredPackages);
        Assert.Equal(1, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task ScanAsync_partitions_the_files_it_keeps_by_what_is_true_of_them()
    {
        // The list the window shows holds three different findings and reads as
        // one. Only the first is a file a registration claims; the second the
        // records called REMOVABLE and this scan would not act on; about the third
        // nothing was established at all. Counted apart, each can be described in
        // words that are true of it; counted together, any sentence naming a need
        // is false of two of them.
        const string claimed = @"C:\Windows\Installer\claimed.msi";
        const string withheld = @"C:\Windows\Installer\withheld.msp";
        const string unjudged = @"C:\Windows\Installer\unjudged.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(claimed), Withheld(withheld), Unjudged(unjudged) }
                .AsReadOnly(),
            UnaccountedProductCount: 1));

        var fs = new MockFileSystem();
        fs.AddFile(claimed, new MockFileData(new byte[3]));
        fs.AddFile(withheld, new MockFileData(new byte[5]));
        fs.AddFile(unjudged, new MockFileData(new byte[7]));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(3, result.RegisteredPackages.Count);
        Assert.Equal(1, result.RegisteredClaimedCount);
        Assert.Equal(1, result.RegisteredWithheldCount);
        Assert.Equal(1, result.RegisteredUnjudgedCount);
        // The size travels beside the count and is read with it, so it covers the
        // same files: the whole 15 bytes against a count of one would put the
        // other two files' space behind a sentence about the first.
        Assert.Equal(15, result.RegisteredTotalBytes);
        Assert.Equal(3, result.RegisteredClaimedBytes);
    }

    [Fact]
    public async Task ScanAsync_leaves_no_kept_file_outside_the_three_counts()
    {
        // A partition rather than three tallies that happen to be near the total.
        // Missing files are in it too, because what the three partition is the kept
        // list itself, in rows and not in files on the disk, and a member that
        // dropped a row whose file has gone would leave a hole in it.
        //
        // AND ONE WITHHELD ROW'S FILE HAS GONE, WHICH IS THE FIXTURE AND NOT THE
        // ASSERTION. The withheld count is the one member of the partition that a
        // second, narrower figure is also computed from, and a fixture with no
        // withheld-and-missing row stays green whichever population either count
        // takes.
        var packages = new List<RegisteredPackage>
        {
            Registered(@"C:\Windows\Installer\a.msi"),
            Registered(@"C:\Windows\Installer\b.msi"),
            Registered(@"C:\Windows\Installer\gone.msi"),
            Withheld(@"C:\Windows\Installer\w1.msp"),
            Withheld(@"C:\Windows\Installer\w2.msp"),
            Withheld(@"C:\Windows\Installer\w-gone.msp"),
            Unjudged(@"C:\Windows\Installer\u1.msp"),
        };
        var query = QueryReturning(new InstallerQueryResult(packages.AsReadOnly(), UnaccountedProductCount: 1));

        var fs = new MockFileSystem();
        foreach (var p in packages.Where(p =>
                     !p.LocalPackagePath.EndsWith(@"\gone.msi", StringComparison.Ordinal)
                     && !p.LocalPackagePath.EndsWith(@"\w-gone.msp", StringComparison.Ordinal)))
            fs.AddFile(p.LocalPackagePath, new MockFileData("x"));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(7, result.RegisteredPackages.Count);
        Assert.Equal(
            result.RegisteredPackages.Count,
            result.RegisteredClaimedCount + result.RegisteredWithheldCount + result.RegisteredUnjudgedCount);
        Assert.Equal(3, result.RegisteredClaimedCount);
        Assert.Equal(3, result.RegisteredWithheldCount);
        Assert.Equal(1, result.RegisteredUnjudgedCount);
        // The cost figure is the other count over the same flag and it leaves the
        // missing row out, which is what the partition must survive.
        Assert.Equal(2, result.WithheldCount);
    }

    [Fact]
    public async Task ScanAsync_on_a_machine_that_read_cleanly_claims_every_file_it_keeps()
    {
        // The control the two above need. On an ordinary machine the partition is
        // one population and the other two are empty, so a surface built on the
        // claimed count says exactly what the old one said and the change is
        // invisible to everybody it should be invisible to.
        const string claimed = @"C:\Windows\Installer\claimed.msi";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(claimed) }.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(claimed, new MockFileData(new byte[42]));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(1, result.RegisteredClaimedCount);
        Assert.Equal(0, result.RegisteredWithheldCount);
        Assert.Equal(0, result.RegisteredUnjudgedCount);
        Assert.Equal(result.RegisteredTotalBytes, result.RegisteredClaimedBytes);
    }

    [Fact]
    public async Task The_withheld_count_reports_the_flagged_rows_on_an_incomplete_run()
    {
        // AN INCOMPLETE RUN REPORTS THE ROWS ACTUALLY CARRYING THE FLAG, and the field
        // does not go quiet on such a run.
        //
        // BOTH FILES ARE PRESENT, SO THE TWO COUNTS OVER THE FLAG AGREE HERE. The cost
        // figure takes the on-disk term and the partition member does not; the row
        // whose file has gone is tested next door, which is where the two come apart.
        const string first = @"C:\Windows\Installer\withheld-one.msp";
        const string second = @"C:\Windows\Installer\withheld-two.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Withheld(first), Withheld(second) }.AsReadOnly(),
            UnaccountedProductCount: 2));

        var fs = new MockFileSystem();
        fs.AddFile(first, new MockFileData("x"));
        fs.AddFile(second, new MockFileData("yy"));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(2, result.WithheldCount);
        // The other count over the same flag. On a machine whose cache is intact the
        // two are equal, and this fixture is that machine.
        Assert.Equal(2, result.RegisteredWithheldCount);
        Assert.Equal(2, result.UnaccountedProductCount);
    }

    [Fact]
    public async Task A_withheld_row_whose_file_has_gone_cost_the_run_nothing_and_is_still_a_row()
    {
        // THE TWO COUNTS OVER ONE FLAG, AND THE ONE CASE THAT TELLS THEM APART.
        // WithheldCount answers what the withholding COST this run, and an absent
        // file cost nothing: the branch that offers a superseded row is gated on the
        // file being there, so such a row was never offerable and holding it back
        // took nothing away. RegisteredWithheldCount is a member of the partition of
        // the kept list, which holds that row like any other, so leaving it out would
        // leave a hole in the partition.
        //
        // THE DIRECTION MATTERS. This count travels in the opt-in report, where it is
        // what says how much the withholding costs, the command line prints it and the
        // window's finished screen counts it. Counting rows that cost nothing would
        // overstate all three.
        const string present = @"C:\Windows\Installer\withheld-present.msp";
        const string gone = @"C:\Windows\Installer\withheld-gone.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Withheld(present), Withheld(gone) }.AsReadOnly(),
            UnaccountedProductCount: 1));

        var fs = new MockFileSystem();
        fs.AddFile(present, new MockFileData("x"));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(1, result.WithheldCount);
        Assert.Equal(2, result.RegisteredWithheldCount);
        // And the missing one is accounted for where a missing row belongs, rather
        // than having quietly left the scan.
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task The_size_of_the_superseded_files_kept_counts_withheld_and_unwithheld_rows_and_not_the_claimed_package()
    {
        // Every file on the disk carries a different size, so a sum over a wider or
        // narrower population lands on a figure the assertion rejects: the superseded
        // rows kept, withheld or not, are in RegisteredSupersededBytes, and the claimed
        // package is not. The row whose file has gone is sized at zero by the scan, and
        // WithheldCount leaves it out.
        const string heldOne = @"C:\Windows\Installer\held-one.msp";
        const string heldTwo = @"C:\Windows\Installer\held-two.msp";
        const string heldGone = @"C:\Windows\Installer\held-gone.msp";
        const string supersededKept = @"C:\Windows\Installer\superseded-kept.msp";
        const string claimed = @"C:\Windows\Installer\claimed.msi";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage>
            {
                Withheld(heldOne), Withheld(heldTwo), Withheld(heldGone),
                Superseded(supersededKept), Registered(claimed),
            }.AsReadOnly(),
            UnaccountedProductCount: 1));

        var fs = new MockFileSystem();
        fs.AddFile(heldOne, new MockFileData(new byte[1000]));
        fs.AddFile(heldTwo, new MockFileData(new byte[3000]));
        fs.AddFile(supersededKept, new MockFileData(new byte[5000]));
        fs.AddFile(claimed, new MockFileData(new byte[7000]));

        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(2, result.WithheldCount);
        Assert.Equal(9000, result.RegisteredSupersededBytes);
    }

    [Fact]
    public async Task A_superseded_patch_the_condition_cleared_is_missing_but_unaffected()
    {
        // THE OTHER HALF OF THE SPLIT, which nothing exercised. The row is superseded
        // AND the per-product condition positively established that nothing sharing it
        // could be uninstalled and roll back onto its file, so its absence is the one
        // case this scan can call harmless and the missing-files line does not speak
        // for it. Without this, every test here sat on one side and a split that had
        // collapsed to a single answer would have passed the lot.
        const string cleared = @"C:\Windows\Installer\cleared-gone.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { SupersededAndCleared(cleared) }.AsReadOnly()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(0, result.MissingAffectedCount);
        Assert.Equal(1, result.MissingUnaffectedCount);
        // The total still counts it: the split is data, and both hosts speak the sum.
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task An_obsoleted_patch_the_condition_cleared_is_missing_but_unaffected()
    {
        // THE SECOND ARM OF THE SAME SILENT SIDE, AND NOTHING IN THIS SUITE REACHED IT.
        // The state test is "superseded or obsoleted", so the conjunction that keeps the
        // missing-files line quiet has two states under it and the superseded one had a
        // fixture to itself. This is the obsoleted one. It is not hypothetical: the
        // per-product pass writes its verdict onto every claimed patch path it can judge
        // without asking which state the patch is in, so an obsoleted patch on a clean
        // product comes out of a real scan in exactly this shape.
        //
        // WHAT GOES UNDETECTED WITHOUT IT. Narrow that state test to superseded alone,
        // in any later tidy of the expression, and every missing obsoleted registration
        // moves into the banner's population. That banner exists to say something could
        // still reach for a file that has gone, and an obsoleted patch is not offered
        // for a policy reason rather than a dangerous one, so what the narrowing
        // produces is an alarm at past users about files this app itself removed. The
        // suite would have stayed green through it: the only obsoleted rows it held were
        // present on the disk, so neither of them reached this split at all.
        const string cleared = @"C:\Windows\Installer\obsoleted-cleared-gone.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { ObsoletedAndCleared(cleared) }.AsReadOnly()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(0, result.MissingAffectedCount);
        Assert.Equal(1, result.MissingUnaffectedCount);
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task An_obsoleted_patch_the_condition_could_not_clear_is_missing_and_affected()
    {
        // THE MUST-FAIL CONTROL FOR THE TEST ABOVE, and it is the half that stops that
        // one passing for the wrong reason. The two fixtures differ in one field, the
        // per-product verdict, so a split that had collapsed to a single answer fails
        // one of them whichever answer it collapsed to. Without this, a conjunction
        // that had lost its verdict clause entirely would still pass the first test.
        //
        // And the direction is the one the whole split argues for: what is unshown here
        // is that the file's absence was harmless, so it is reported. The app refusing
        // to claim what it has not established is the same rule that keeps a file OFF
        // the offer, pointing the other way.
        const string gone = @"C:\Windows\Installer\obsoleted-gone.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Obsoleted(gone) }.AsReadOnly()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Equal(0, result.MissingUnaffectedCount);
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    /// <summary>
    /// THE LAST CONJUNCT OF THE SPLIT, TESTED DIRECTLY ON THE PREDICATE. It reports a row
    /// withheld for some cause OTHER than its own unread file, whatever its verdict says.
    /// On a run whose machine-wide patch enumeration refused, no superseded or obsoleted
    /// row carries the AllNonRemovable verdict, so the verdict test reports such a row on
    /// its own, and a scan-driven test of that run cannot show whether the conjunct is
    /// there.
    ///
    /// THE CONJUNCT IS THE MARKER'S CONTRACT RATHER THAN A ROUTE. Delete it and the app
    /// depends on the verdict alone to report such a row, with nothing going red if the
    /// verdict ever stops carrying it.
    ///
    /// THESE TWO BUILD THEIR ROWS BY HAND, WHICH THE INTEGRATION TESTS ABOVE DELIBERATELY
    /// DO NOT. They are about the expression and make no claim that a scan produces either
    /// combination; the tests above are where the machine is the subject.
    /// </summary>
    [Fact]
    public void A_missing_row_withheld_for_something_other_than_its_unread_file_is_affected()
    {
        var row = new RegisteredPackage(
            @"C:\Windows\Installer\hand-built.msp", "Test Product", "{A}",
            PatchState: 2, IsRemovable: false, RemovableWithheld: true,
            ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable,
            FileExists: false, WithheldOnUnreadableFile: false);

        Assert.True(MissingFilesReport.Affected(row));
    }

    [Fact]
    public void The_same_row_marked_as_withheld_only_on_its_unread_file_is_unaffected()
    {
        // THE MUST-MISS CONTROL, differing in that one field. Without it, a predicate that
        // had lost its benign half entirely would satisfy the test above.
        var row = new RegisteredPackage(
            @"C:\Windows\Installer\hand-built.msp", "Test Product", "{A}",
            PatchState: 2, IsRemovable: false, RemovableWithheld: true,
            ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable,
            FileExists: false, WithheldOnUnreadableFile: true);

        Assert.False(MissingFilesReport.Affected(row));
    }

    private const string ProductFile = @"C:\Windows\Installer\product.msi";
    private const string PatchFile = @"C:\Windows\Installer\superseded-lost.msp";

    /// <summary>
    /// An identity reader backed by the filesystem the scan is given, so a file that is
    /// there yields an identity and a file that is not yields null. What the production
    /// reader does, in one line.
    ///
    /// IT IS HERE BECAUSE THE DEFAULT ANSWERS A QUESTION THE REAL ONE CANNOT.
    /// InstallerQueryService binds NoPackageIdentity when no reader is given, and that
    /// returns a NON-NULL identity declaring no targets. Its own parameter documentation
    /// called that "the same as the file being absent", and it is the opposite: an absent
    /// file yields null, which sets the unread-file flag and withholds the row. So a
    /// fixture that builds a MISSING patch row without a reader is describing a machine
    /// that cannot exist, and every assertion taken on it is about that machine. That is
    /// how a warning about a file the app had just correctly removed reached the main
    /// window with a green suite behind it.
    ///
    /// MATCHED ON THE LEAF, because the service normalises a recorded path before the
    /// reader ever sees it and normalisation does different things on different hosts.
    /// The set it is matched against is still the filesystem's own, so removing the file
    /// from the fixture is what removes the answer: the indirection is in the spelling
    /// and not in the fact.
    /// </summary>
    private sealed class IdentitiesFromTheFilesystem : IPackageIdentityReader
    {
        private readonly MockFileSystem _fs;
        private readonly HashSet<string> _presentButUnreadable = new(StringComparer.OrdinalIgnoreCase);

        internal IdentitiesFromTheFilesystem(MockFileSystem fs) => _fs = fs;

        /// <summary>A file that is on the disk and still will not say what it is.</summary>
        internal void WillNotBeRead(string path) => _presentButUnreadable.Add(Path.GetFileName(path));

        public PackageIdentity? Read(string filePath, bool isPatch, out string detail, out PackageReadRefusal refusal)
        {
            detail = string.Empty;
            refusal = PackageReadRefusal.WouldNotRead;
            var leaf = Path.GetFileName(filePath);
            if (_presentButUnreadable.Contains(leaf)) return null;
            var onDisk = _fs.AllFiles.Any(f =>
                Path.GetFileName(f).Equals(leaf, StringComparison.OrdinalIgnoreCase));
            return onDisk ? new PackageIdentity(string.Empty, isPatch, Array.Empty<string>()) : null;
        }

        public string? PackageCodeOf(string filePath) => null;

        public bool HoldsNoRevisionNumber(string filePath) => false;
    }

    private static void PutOnDisk(MockFileSystem fs, string path)
    {
        if (!fs.File.Exists(path)) fs.AddFile(path, new MockFileData("x"));
    }

    /// <summary>Removes every spelling of one leaf, which is what the app's own Move does.</summary>
    private static void TakeOffDisk(MockFileSystem fs, string path)
    {
        var leaf = Path.GetFileName(path);
        foreach (var f in fs.AllFiles
            .Where(f => Path.GetFileName(f).Equals(leaf, StringComparison.OrdinalIgnoreCase))
            .ToList())
            fs.RemoveFile(f);
    }

    /// <summary>
    /// Builds the state a scan reaches, through the real enumeration rather than by
    /// writing the row out here, because the row's shape is the whole subject:
    /// superseded, withheld, and carrying a CLEAN per-product verdict at the same time,
    /// wherever the machine-wide patch enumeration answers.
    /// A hand-built row would let a later reader assume the combination is hypothetical.
    /// It is what the query service emits.
    ///
    /// THE READER IS PASSED IN AND IS NOT OPTIONAL, for the reason its own summary gives:
    /// the default one answers about a machine that cannot exist, and the file's presence
    /// is the single lever every test below pulls.
    /// </summary>
    /// <param name="routeARefusesWith">
    /// A return code for the machine-wide patch enumeration, the call made about no product
    /// in particular. Null leaves it answering as it does on a healthy machine. It is here
    /// because that call not answering is the one remaining way a MISSING row can be
    /// withheld without the unread-file marker, and therefore the only thing that still
    /// separates the two sides of the missing-files split for this fixture.
    /// </param>
    private static async Task<InstallerQueryResult> EnumerateWithSupersededPatch(
        bool aClaimWasLost, IPackageIdentityReader reader, uint? routeARefusesWith = null)
    {
        var msi = new FakeMsiApi();
        msi.AddProduct("{A}");
        msi.SetProductProperty("{A}", "LocalPackage", ProductFile);
        msi.SetProductProperty("{A}", "ProductName", "Test Product");
        msi.AddPatch("{A}", "{P}", PatchFile, state: "2", uninstallable: "0");
        if (routeARefusesWith is { } routeA) msi.RouteAResult = routeA;

        var sets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase)
        {
            ["{A}"] = ProductPatchSet.AllNonRemovable,
        };
        return await new InstallerQueryService(msi, (_, _) => new InstallerQueryService.FallbackRead(
                0, 0, UnclaimedPatchFileCodes: aClaimWasLost ? [null] : null, ProductPatchSets: sets),
                crashLogSink: null, identityReader: reader)
            .GetRegisteredPackagesAsync();
    }

    /// <summary>
    /// The machine these run against: the product's own package on the disk and the
    /// superseded patch's file gone, which is where a scan finds itself the moment after
    /// this app has done what it offered to do.
    /// </summary>
    private static (MockFileSystem Fs, IdentitiesFromTheFilesystem Reader) MachineWithThePatchFileGone()
    {
        var fs = new MockFileSystem();
        PutOnDisk(fs, ProductFile);
        return (fs, new IdentitiesFromTheFilesystem(fs));
    }

    /// <summary>
    /// The scan that goes with it: every registered file present except the patch, whose
    /// row is the one under test. Paths are put on disk from the rows rather than spelled
    /// again, so the fixture says the same thing whatever the normalisation made of them.
    /// </summary>
    private static Task<ScanResult> ScanWithThePatchFileGone(
        InstallerQueryResult enumerated, MockFileSystem fs)
    {
        foreach (var row in enumerated.Packages)
            if (row.PatchState != 2) PutOnDisk(fs, row.LocalPackagePath);
        return new FileSystemScanService(
            QueryReturning(enumerated), fs, Array.Empty<string>(), null).ScanAsync();
    }

    [Fact]
    public async Task A_superseded_patch_the_scan_accounted_for_is_unaffected_even_on_a_run_that_lost_a_claim()
    {
        // THE QUESTION THIS SETTLES: what is the point of the app deleting a file that
        // it is going to say is missing next time it runs. This row is the answer.
        //
        // A run that loses a claim withholds the whole removable class AND LEAVES THE
        // UNREAD-FILE MARKER ALONE on rows the per-product pass has already judged clean.
        // Clearing it would put such a row under a banner saying a repair, update or
        // uninstall could fail on the file, which is the exact claim the offer's own
        // condition ruled out before the file was ever offered.
        //
        // WHAT FIRED IT WAS NOTHING TO DO WITH THIS FILE. Here it is a cached patch file
        // the enumeration never claimed and the scan could not match to any program it
        // asks about, which is not "a holder of this patch went unseen". Where it holds,
        // this run removes no superseded patch at all, which the sibling test below pins.
        var (fs, reader) = MachineWithThePatchFileGone();
        var enumerated = await EnumerateWithSupersededPatch(aClaimWasLost: true, reader);

        // THE FIXTURE IS THE SUBJECT HERE, so it is asserted before the behaviour. A
        // change that stopped producing this combination would otherwise leave the
        // test green while testing nothing.
        var row = enumerated.Packages.Single(p => p.PatchState == 2);
        Assert.True(row.RemovableWithheld);
        Assert.Equal(ProductPatchSet.AllNonRemovable, row.ProductPatchSetVerdict);
        Assert.False(row.IsRemovable);
        // AND THE MARKER STANDS, WHICH IS NOT BELT AND BRACES. The confirmation pass reads
        // the patch file, and a file that has gone cannot be read by anybody on any
        // machine ever, so a missing superseded row arrives here already withheld and
        // already marked. The marker says that unread file was the only reason, and for
        // this row that is a tautology rather than a finding.
        Assert.True(row.WithheldOnUnreadableFile);

        var result = await ScanWithThePatchFileGone(enumerated, fs);

        Assert.Equal(1, result.MissingFromDiskCount);
        Assert.Equal(0, result.MissingAffectedCount);
        Assert.Equal(1, result.MissingUnaffectedCount);
        // And no program is named, which is the half a count assertion cannot see: what
        // reached the main window was a sentence carrying the program's name.
        Assert.Empty(MissingFilesReport.Products(result.RegisteredPackages));
    }

    [Fact]
    public async Task The_same_row_on_a_run_that_lost_a_claim_is_still_not_offered()
    {
        // THE HALF THAT MUST NOT MOVE, PINNED SEPARATELY BECAUSE THE TEST ABOVE CANNOT SEE
        // IT. Silencing the banner for that row is only defensible while the run it
        // happens on is still withholding everything it could act on. This is the same
        // machine with the file PRESENT, so there is something to offer, and the run that
        // lost a claim must refuse to offer it.
        //
        // Without this, a change that took the scan-wide withholding out altogether would
        // leave the test above green: the row would be unaffected for the wrong reason,
        // and the app would be removing superseded patches on exactly the runs where it
        // has least reason to trust its own product set.
        var fs = new MockFileSystem();
        var reader = new IdentitiesFromTheFilesystem(fs);
        PutOnDisk(fs, ProductFile);
        PutOnDisk(fs, PatchFile);

        var lostAClaim = await EnumerateWithSupersededPatch(aClaimWasLost: true, reader);
        var withheld = lostAClaim.Packages.Single(p => p.PatchState == 2);
        Assert.False(withheld.IsRemovable);
        Assert.True(withheld.RemovableWithheld);

        // THE MUST-HIT BESIDE IT: the same machine losing nothing DOES offer the file, so
        // a fixture that could never offer anything cannot pass for a withholding.
        var lostNothing = await EnumerateWithSupersededPatch(aClaimWasLost: false, reader);
        Assert.True(lostNothing.Packages.Single(p => p.PatchState == 2).IsRemovable);
    }

    [Fact]
    public async Task A_superseded_patch_is_affected_when_the_machine_wide_enumeration_did_not_answer()
    {
        // THE CONTROL THAT KEEPS THE TWO SIDES OF THE SPLIT APART. A run that lost a claim
        // and a run that lost nothing answer the same about a missing row, so without this
        // case a split with nothing left to separate it would collapse to one answer and
        // every test would still pass.
        //
        // IN THIS FIXTURE IT IS THE ONE WAY A MISSING ROW IS WITHHELD WITHOUT THE
        // UNREAD-FILE MARKER. When the machine-wide patch enumeration does not answer, the
        // confirmation pass downgrades every removable path before the patch file is read,
        // setting no unread-file marker, so the row reaches the split withheld without it.
        // The condition is on the whole machine, but it bears on THIS patch: a holder of
        // it may have gone unseen. A cached patch file the scan could not attribute, the
        // condition the run that lost a claim meets here, does not, and that is the
        // difference the split exists to draw.
        //
        // ERROR_ACCESS_DENIED is one of the returns that call can make. Nothing here turns
        // on which: the code treats any answer that is not a clean end as a refusal.
        var (fs, reader) = MachineWithThePatchFileGone();
        var enumerated = await EnumerateWithSupersededPatch(
            aClaimWasLost: false, reader, routeARefusesWith: 5);

        var row = enumerated.Packages.Single(p => p.PatchState == 2);
        Assert.True(row.RemovableWithheld);
        Assert.False(row.WithheldOnUnreadableFile);
        // AND THE VERDICT SAYS UNESTABLISHED RATHER THAN CLEAN, which is the judging pass
        // refusing to read a clean answer off a product set it has just been told is short
        // by an unknown amount. The row is reported by the withheld clause and by the
        // verdict clause, and the two are not the same statement. Without this assertion a
        // verdict that went back to clean here would leave the test green, because the row
        // is still reported either way.
        Assert.Equal(ProductPatchSet.Unestablished, row.ProductPatchSetVerdict);

        var result = await ScanWithThePatchFileGone(enumerated, fs);

        Assert.Equal(1, result.MissingFromDiskCount);
        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Equal(0, result.MissingUnaffectedCount);
        // And the program IS named here, which is the half a count cannot see.
        var named = Assert.Single(MissingFilesReport.Products(result.RegisteredPackages));
        Assert.Equal("Test Product", named.ProductName);
    }

    [Fact]
    public async Task The_scan_after_a_superseded_patch_is_removed_says_nothing_about_it()
    {
        // WHAT THIS PINS NEEDS TWO SCANS AND CANNOT BE SEEN IN ONE: a superseded patch
        // is offered, the file goes, and the scan after it must say nothing about the
        // file. A single-scan test cannot reach that claim at all.
        //
        // ONE FILESYSTEM AND ONE READER ACROSS BOTH SCANS, because the fixture has to
        // change in exactly the way the machine does: a file leaves the disk and every
        // question about it answers differently afterwards.
        var fs = new MockFileSystem();
        var reader = new IdentitiesFromTheFilesystem(fs);
        PutOnDisk(fs, ProductFile);
        PutOnDisk(fs, PatchFile);

        // SCAN ONE, AND ITS ASSERTIONS ARE THE CONTROL RATHER THAN THE SUBJECT. Without
        // them a fixture that never offered anything would pass every assertion below by
        // having nothing to report, and zero findings over an empty set reads exactly
        // like a clean result.
        var before = await EnumerateWithSupersededPatch(aClaimWasLost: false, reader);
        var offered = before.Packages.Single(p => p.PatchState == 2);
        Assert.True(offered.IsRemovable);
        Assert.False(offered.RemovableWithheld);
        Assert.False(offered.WithheldOnUnreadableFile);
        Assert.Equal(ProductPatchSet.AllNonRemovable, offered.ProductPatchSetVerdict);

        // THE ACT. Move and Delete differ only in where the file goes, and nothing from
        // here on reads a destination.
        TakeOffDisk(fs, PatchFile);

        // SCAN TWO, through the same production enumeration rather than a re-served
        // result, because the row's flags are what move and only the real service moves
        // them.
        var after = await EnumerateWithSupersededPatch(aClaimWasLost: false, reader);
        var row = after.Packages.Single(p => p.PatchState == 2);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnreadableFile);
        Assert.Equal(ProductPatchSet.AllNonRemovable, row.ProductPatchSetVerdict);

        var result = await ScanWithThePatchFileGone(after, fs);

        Assert.Equal(1, result.MissingFromDiskCount);
        Assert.Equal(0, result.MissingAffectedCount);
        Assert.Equal(1, result.MissingUnaffectedCount);
        // And no program is named, which is the half a count cannot see: what was on the
        // screen was a sentence carrying the program's name.
        Assert.Empty(MissingFilesReport.Products(result.RegisteredPackages));
    }

    [Fact]
    public async Task A_patch_file_that_is_there_and_will_not_be_read_is_withheld_and_marked()
    {
        // THE CONTROL THAT PINS THE DISTINCTION THE WHOLE CARVE-OUT TURNS ON, and it is
        // the one a fix could most easily lose. A file that is ABSENT tells the app
        // nothing because there is nothing to open, and no machine anywhere can ever
        // answer that read. A file that is PRESENT and will not give up an identity is
        // the app unable to establish something it could have established, on this
        // machine, today. Only the first is a tautology. A fix that stopped withholding
        // on both would put a file whose own declaration was never read back on the
        // silent side, and that is a claim of harmlessness nothing supports.
        var fs = new MockFileSystem();
        var reader = new IdentitiesFromTheFilesystem(fs);
        PutOnDisk(fs, ProductFile);
        PutOnDisk(fs, PatchFile);
        reader.WillNotBeRead(PatchFile);

        var enumerated = await EnumerateWithSupersededPatch(aClaimWasLost: false, reader);

        var row = enumerated.Packages.Single(p => p.PatchState == 2);
        Assert.False(row.IsRemovable);
        Assert.True(row.RemovableWithheld);
        Assert.True(row.WithheldOnUnreadableFile);

        // AND THE FILE IS STILL ON THE DISK, so nothing here reaches the missing-files
        // split at all. That is the whole of what this test claims.
        //
        // WHAT IT DELIBERATELY DOES NOT CLAIM, because nobody has ruled on it: what the
        // split should say if this file then went missing between the enumeration and
        // the scan's own stat of it. The marker would stand, the row would be missing,
        // and the split would read it as established harmless on the strength of a read
        // that failed for a reason that was NOT the file's absence. A test pinning that
        // would pin behaviour nobody has decided.
        Assert.True(fs.File.Exists(PatchFile));
    }

    [Fact]
    public async Task ScanAsync_reports_a_superseded_patch_missing_from_disk()
    {
        // THIS TEST'S CLAIM IS THE REVERSE OF THE ONE IT REPLACES, which asserted
        // that such a row stayed off the missing-files report because the file
        // having gone was its expected end state. Windows opens every registered
        // patch's cached file whether it has been superseded or not, so the record
        // is exactly as much of a problem as any other and the report speaks for
        // it. The argument, and why no single consequence may be named, is on
        // RegisteredPackage.IsMissingFromDisk.
        const string gone = @"C:\Windows\Installer\superseded-gone.msp";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Superseded(gone) }.AsReadOnly()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Equal(0, result.MissingUnaffectedCount);
        // The split is data and the total is what both hosts speak.
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task ScanAsync_counts_a_missing_file_with_no_patch_state_apart_from_the_superseded_ones()
    {
        // The other side of the split. Same total, different half, and no host
        // says anything different about the two.
        const string gone = @"C:\Windows\Installer\needed-gone.msi";
        var query = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(gone) }.AsReadOnly()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Equal(0, result.MissingUnaffectedCount);
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task ScanAsync_returns_files_not_in_registered_set()
    {
        var registered = new List<RegisteredPackage>
        {
            Registered(@"C:\Windows\Installer\aaa.msi"),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fakeFiles = new[]
        {
            @"C:\Windows\Installer\aaa.msi",   // registered, should NOT appear
            @"C:\Windows\Installer\bbb.msi",   // orphaned, should appear
        };

        // The registered file is present on disk, so the correlation gate
        // (every registered package missing while files on disk are orphaned)
        // does not fire on this small scenario.
        var fs = new MockFileSystem();
        fs.AddFile(@"C:\Windows\Installer\aaa.msi", new MockFileData("x"));
        fs.AddFile(@"C:\Windows\Installer\bbb.msi", new MockFileData("x"));

        var svc = new FileSystemScanService(mockQuery, fs, fakeFiles, null);

        var result = await svc.ScanAsync();

        Assert.Single(result.RemovableFiles);
        Assert.Equal(@"C:\Windows\Installer\bbb.msi", result.RemovableFiles[0].FullPath);
    }

    [Fact]
    public async Task ScanAsync_scans_the_root_only_and_ignores_subdirectory_files()
    {
        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        // Only root-level files are candidates. A registered LocalPackage path
        // never sits in a subdirectory, so the API can say nothing about a file
        // there. That puts a payload .msp under $PatchCache$ (the patch engine's
        // baseline copy) and every other subfolder file out of scope: neither
        // offered nor counted as left alone. The containment check would keep a
        // subfolder file off the offer on its own, so the count is what shows the
        // walk never reached it.
        var fs = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [@"C:\Windows\Installer\bbb.msi"] = new("x"),                                     // root: a candidate
            [@"C:\Windows\Installer\$PatchCache$\Managed\abc\1.0.0\payload.msp"] = new("x"),  // subdir: not
            [@"C:\Windows\Installer\SomeVendor\leftover.msi"] = new("x"),                     // subdir: not
        });

        var svc = new FileSystemScanService(mockQuery, fs);

        var result = await svc.ScanAsync();

        Assert.Equal(0, result.WithheldCount);
        Assert.Empty(result.WithheldFiles ?? Array.Empty<OrphanedFile>());
        Assert.Equal(0, result.LeftAloneCount);
        Assert.Single(result.RemovableFiles);
        Assert.Equal(@"C:\Windows\Installer\bbb.msi", result.RemovableFiles[0].FullPath);
    }

    [Fact]
    public async Task ScanAsync_does_not_offer_a_reparse_point_at_the_cache_root()
    {
        // A symbolic link sitting at the root, which can point at a file anywhere on
        // the machine. The walk marks it off its directory entry and the classification
        // keeps it back without opening it: it is on the withheld list, which puts it on
        // the left-alone line, counted among the containment check's refusals, and never
        // on the offer. The walk reads the attribute in managed code rather than through
        // EnumerationOptions.AttributesToSkip, which MockFileSystem ignores and which
        // would leave this unassertable.
        const string plain = @"C:\Windows\Installer\plain.msi";
        const string link = @"C:\Windows\Installer\link.msi";
        var mockQuery = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var fs = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [plain] = new("x"),
            [link] = new("x")
            {
                Attributes = FileAttributes.Normal | FileAttributes.ReparsePoint,
            },
        });

        var result = await new FileSystemScanService(mockQuery, fs).ScanAsync();

        Assert.Equal(plain, Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal(link, Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(1, result.WithheldBy.ContainmentRefusedCount);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
    }

    [Fact]
    public async Task ScanAsync_marks_only_a_cache_file_and_leaves_one_a_registration_names_to_it()
    {
        // Only an entry the walk would take as a cache file is marked, so a reparse
        // point of any other kind is not listed at all. And a marked file a
        // registration names by path is that registration's file: the path comparison
        // claims it first, so it is counted once, as a registered file, and is not held
        // back beside it.
        //
        // link.msi is what makes the two absences mean something. It is marked and no
        // registration names it, so it being held back shows the walk listed and marked
        // entries in this run; a walk that listed nothing would satisfy every other
        // assertion here.
        const string claimed = @"C:\Windows\Installer\claimed.msi";
        const string link = @"C:\Windows\Installer\link.msi";
        var mockQuery = QueryReturning(new InstallerQueryResult(
            new List<RegisteredPackage> { Registered(claimed) }.AsReadOnly()));

        var fs = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [claimed] = new("x") { Attributes = FileAttributes.Normal | FileAttributes.ReparsePoint },
            [link] = new("x") { Attributes = FileAttributes.Normal | FileAttributes.ReparsePoint },
            [@"C:\Windows\Installer\notes.txt"] = new("x")
            {
                Attributes = FileAttributes.Normal | FileAttributes.ReparsePoint,
            },
        });

        var result = await new FileSystemScanService(mockQuery, fs).ScanAsync();

        Assert.Empty(result.RemovableFiles);
        Assert.Equal(link, Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(new WithholdingSplit(ContainmentRefusedCount: 1), result.WithheldBy);
        Assert.Equal(claimed, Assert.Single(result.RegisteredPackages).LocalPackagePath);
    }

    [Fact]
    public async Task ScanAsync_still_offers_hidden_and_system_cache_files()
    {
        // Real cache entries sometimes carry Hidden or System, and those two are
        // .NET's default AttributesToSkip, so the walk lists with nothing skipped.
        var mockQuery = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var fs = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [@"C:\Windows\Installer\hidden.msi"] = new("x") { Attributes = FileAttributes.Hidden },
            [@"C:\Windows\Installer\system.msp"] = new("x") { Attributes = FileAttributes.System },
        });

        var result = await new FileSystemScanService(mockQuery, fs).ScanAsync();

        Assert.Equal(2, result.RemovableFiles.Count);
    }

    [Fact]
    public async Task A_missing_Installer_folder_stops_the_scan_before_the_records_are_asked()
    {
        // Nothing is added to the file system, so the folder the walk lists is not
        // there, while Windows holds a record naming a file in it.
        var query = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>
        {
            Registered(Path.Combine(InstallerCacheHelpers.InstallerFolder, "a.msi")),
        }.AsReadOnly()));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, new MockFileSystem()).ScanAsync());

        Assert.Equal(StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanInstallerFolderNotFound), ex.Message);
        Assert.IsAssignableFrom<DirectoryNotFoundException>(ex.InnerException);
        await query.DidNotReceive().GetRegisteredPackagesAsync(
            Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// What .NET raises when a listing fails, each with whether it is Windows saying
    /// the folder cannot be found, which is the one case that gets the message saying
    /// the folder doesn't exist. An OperationCanceledException from the listing is a
    /// read Windows aborted, the enumeration taking no token.
    /// </summary>
    public static TheoryData<Exception, bool> ListingFailures => new()
    {
        { new UnauthorizedAccessException("refused"), false },
        { new IOException("failed"), false },
        { new OperationCanceledException(), false },
        { new DirectoryNotFoundException("not found"), true },
    };

    [Theory]
    [MemberData(nameof(ListingFailures))]
    public async Task A_listing_that_fails_as_the_folder_is_opened_stops_the_scan(
        Exception failure, bool saysNotFound)
    {
        // The listing throws as it is asked for, which is where .NET reports a folder
        // it cannot open. The folder holds a cache file, so a walk that got past the
        // failure would have something to offer.
        var fs = new FailingListingFileSystem(failure, afterEntries: false);
        fs.AddFile(Path.Combine(InstallerCacheHelpers.InstallerFolder, "a.msi"), new MockFileData("x"));
        var query = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, fs).ScanAsync());

        Assert.Equal(StopFor(saysNotFound), ex.Message);
        Assert.Same(failure, ex.InnerException);
        await query.DidNotReceive().GetRegisteredPackagesAsync(
            Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(ListingFailures))]
    public async Task A_listing_that_fails_part_way_through_the_folder_stops_the_scan(
        Exception failure, bool saysNotFound)
    {
        // The listing gives both cache files and then fails, so the walk has files in
        // hand when the read fails. None of them goes any further.
        var fs = new FailingListingFileSystem(failure, afterEntries: true);
        fs.AddFile(Path.Combine(InstallerCacheHelpers.InstallerFolder, "a.msi"), new MockFileData("x"));
        fs.AddFile(Path.Combine(InstallerCacheHelpers.InstallerFolder, "b.msp"), new MockFileData("x"));
        var query = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var ex = await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() =>
            new FileSystemScanService(query, fs).ScanAsync());

        Assert.Equal(StopFor(saysNotFound), ex.Message);
        Assert.Same(failure, ex.InnerException);
        await query.DidNotReceive().GetRegisteredPackagesAsync(
            Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>());
    }

    private static string StopFor(bool saysNotFound) => saysNotFound
        ? StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanInstallerFolderNotFound)
        : StopMessages.NothingOfferedNothingRemoved(InstallerClean.Resources.Strings.Error_ScanInstallerFolderListFailed);

    [Fact]
    public async Task A_walk_cancelled_part_way_ends_as_a_cancellation()
    {
        // The walk reports its running count every thousand files, and the report at
        // the thousandth cancels the scan, so the walk is part-way through the folder
        // when the token is cancelled. The scan ends cancelled, not stopped.
        using var cts = new CancellationTokenSource();
        var fs = new MockFileSystem();
        for (var i = 0; i < 1_001; i++)
            fs.AddFile(Path.Combine(InstallerCacheHelpers.InstallerFolder, $"f{i}.msi"), new MockFileData("x"));
        var progress = new SyncProgress<ScanProgressUpdate>(update =>
        {
            if (update.Position == 1_000) cts.Cancel();
        });
        var query = QueryReturning(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new FileSystemScanService(query, fs).ScanAsync(progress, cts.Token));

        await query.DidNotReceive().GetRegisteredPackagesAsync(
            Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ScanAsync_path_comparison_is_case_insensitive()
    {
        var registered = new List<RegisteredPackage>
        {
            Registered(@"C:\Windows\Installer\AAA.MSI"),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fakeFiles = new[] { @"C:\Windows\Installer\aaa.msi" };

        var svc = new FileSystemScanService(mockQuery, fakeFiles);
        var result = await svc.ScanAsync();

        Assert.Empty(result.RemovableFiles);
    }

    [Fact]
    public async Task ScanAsync_registered_packages_contains_all_api_packages()
    {
        // One registered package present on disk, one missing: the missing one
        // must still be listed (registered packages are included regardless of
        // disk presence), while the present one keeps the correlation gate from
        // firing on this small scenario.
        var registered = new List<RegisteredPackage>
        {
            Registered(@"C:\Windows\Installer\aaa.msi"),  // present
            Registered(@"C:\Windows\Installer\bbb.msi"),  // missing on disk
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(@"C:\Windows\Installer\aaa.msi", new MockFileData(new byte[100]));
        var fakeFiles = new[] { @"C:\Windows\Installer\ccc.msi" }; // orphan

        var svc = new FileSystemScanService(mockQuery, fs, fakeFiles, null);
        var result = await svc.ScanAsync();

        // Both API packages are included, even the one missing from disk.
        Assert.Equal(2, result.RegisteredPackages.Count);
        // Only the present package contributes bytes; the missing one is excluded.
        Assert.Equal(100, result.RegisteredTotalBytes);
        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Single(result.RemovableFiles);
    }

    [Fact]
    public async Task ScanAsync_never_offers_a_superseded_patch()
    {
        // THE CHANGE ITSELF, AND THE TEST THAT REPLACES ITS OPPOSITE. The one it
        // supersedes asserted that a superseded patch appeared in the removable
        // list with Reason "Superseded". Microsoft's own engineer documented in
        // 2008 that Windows opens every patch registered to a product whether or
        // not it has been superseded, so a file Windows holds a live registration
        // for is not this app's to remove whatever state that registration
        // carries. The citation, and why no single consequence may be named, is on
        // RegisteredPackage.IsMissingFromDisk.
        var registered = new List<RegisteredPackage>
        {
            Registered(@"C:\Windows\Installer\applied.msp"),
            Superseded(@"C:\Windows\Installer\superseded.msp"),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(@"C:\Windows\Installer\applied.msp", new MockFileData(new byte[100]));
        fs.AddFile(@"C:\Windows\Installer\superseded.msp", new MockFileData(new byte[200]));

        var svc = new FileSystemScanService(mockQuery, fs, Array.Empty<string>(), null);
        var result = await svc.ScanAsync();

        Assert.Empty(result.RemovableFiles);
        // Both rows are kept, and the superseded one's bytes are in the kept
        // total: it is a file still sitting in the folder, and a total that left
        // it out would account for less of the folder than is there.
        Assert.Equal(2, result.RegisteredPackages.Count);
        Assert.Equal(300, result.RegisteredTotalBytes);
    }

    [Fact]
    public async Task ScanAsync_never_offers_an_obsoleted_patch_either()
    {
        // Obsoleted (PatchState 4) goes with superseded (2) and NOT because it is
        // rare, which it is: Microsoft's wording for it is "applied in this
        // product instance but obsolete", so it carries the same word as its
        // sibling and the same reasoning reaches it.
        var registered = new List<RegisteredPackage>
        {
            Obsoleted(@"C:\Windows\Installer\obsoleted.msp"),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fs = new MockFileSystem();
        fs.AddFile(@"C:\Windows\Installer\obsoleted.msp", new MockFileData(new byte[150]));

        var svc = new FileSystemScanService(mockQuery, fs, Array.Empty<string>(), null);
        var result = await svc.ScanAsync();

        Assert.Empty(result.RemovableFiles);
        Assert.Single(result.RegisteredPackages);
    }

    [Fact]
    public async Task ScanAsync_counts_the_superseded_patches_it_is_keeping()
    {
        // The two figures nobody had. The field data records superseded patches
        // by count only and never by size, so how much space the class occupies
        // on a real machine has only ever been estimated; these are what a report
        // can carry instead. Files on disk only, the missing ones having no space
        // to give back and their own count already.
        var registered = new List<RegisteredPackage>
        {
            Superseded(@"C:\Windows\Installer\here.msp"),
            Obsoleted(@"C:\Windows\Installer\also-here.msp"),
            Superseded(@"C:\Windows\Installer\gone.msp"),
            Registered(@"C:\Windows\Installer\applied.msi"),
        };

        var fs = new MockFileSystem();
        fs.AddFile(@"C:\Windows\Installer\here.msp", new MockFileData(new byte[200]));
        fs.AddFile(@"C:\Windows\Installer\also-here.msp", new MockFileData(new byte[50]));
        fs.AddFile(@"C:\Windows\Installer\applied.msi", new MockFileData(new byte[10]));

        var query = QueryReturning(new InstallerQueryResult(registered.AsReadOnly()));
        var result = await new FileSystemScanService(query, fs, Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(2, result.RegisteredSupersededCount);
        Assert.Equal(250, result.RegisteredSupersededBytes);
        Assert.Equal(1, result.MissingAffectedCount);
    }

    [Fact]
    public async Task ScanAsync_keeps_a_superseded_patch_whose_file_has_gone_in_the_registered_list()
    {
        // Windows lists a patch as superseded and the file is not there. It is
        // reported as a missing registration, and the ROW stays in the registered
        // list, which is the visible half of the change: the window has to be able
        // to name the program it belongs to, and a row taken out of that list to
        // be offered for removal cannot be named there.
        var registered = new List<RegisteredPackage>
        {
            Superseded(@"C:\Windows\Installer\ghost.msp"),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        // Empty MockFileSystem: ghost.msp is registered but not present.
        var fs = new MockFileSystem();

        var svc = new FileSystemScanService(mockQuery, fs, Array.Empty<string>(), null);
        var result = await svc.ScanAsync();

        Assert.Empty(result.RemovableFiles);
        Assert.Single(result.RegisteredPackages);
        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Equal(0, result.MissingUnaffectedCount);
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task ScanAsync_counts_a_missing_product_package_on_the_other_side_of_the_split()
    {
        // A registered package with no patch state whose file has gone. Same
        // condition and same total as its superseded neighbour above; only the
        // sub-count differs, and no surface reads the sub-counts.
        var registered = new List<RegisteredPackage>
        {
            Registered(@"C:\Windows\Installer\ghost.msi"),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fs = new MockFileSystem();

        var svc = new FileSystemScanService(mockQuery, fs, Array.Empty<string>(), null);
        var result = await svc.ScanAsync();

        Assert.Empty(result.RemovableFiles);
        Assert.Single(result.RegisteredPackages);
        Assert.Equal(1, result.MissingAffectedCount);
        Assert.Equal(0, result.MissingUnaffectedCount);
        Assert.Equal(1, result.MissingFromDiskCount);
    }

    [Fact]
    public async Task ScanAsync_registry_fallback_entries_are_not_removable()
    {
        // Simulate a registry-fallback entry: PatchState=0, IsRemovable=false
        var registered = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\fallback.msi", "", ""),
        };

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        // The file is on disk, so the row reaches the branch that offers a registered
        // row, and only its IsRemovable keeps it off the offer.
        var fs = new MockFileSystem(new Dictionary<string, MockFileData>
        {
            [@"C:\Windows\Installer\fallback.msi"] = new("x"),
        });

        var svc = new FileSystemScanService(mockQuery, fs);
        var result = await svc.ScanAsync();

        // Fallback entries (PatchState=0, IsRemovable=false) stay in registered, not removable
        Assert.Empty(result.RemovableFiles);
        Assert.Equal(@"C:\Windows\Installer\fallback.msi", Assert.Single(result.RegisteredPackages).LocalPackagePath);
    }

    [Fact]
    public async Task ScanAsync_handles_10000_orphaned_files()
    {
        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var fakeFiles = Enumerable.Range(0, 10_000)
            .Select(i => $@"C:\Windows\Installer\orphan{i:D5}.msi")
            .ToArray();

        var svc = new FileSystemScanService(mockQuery, fakeFiles);
        var result = await svc.ScanAsync();

        Assert.Equal(10_000, result.RemovableFiles.Count);
        Assert.Empty(result.RegisteredPackages);
    }

    [Fact]
    public async Task ScanAsync_handles_10000_files_with_mixed_registered_and_orphaned()
    {
        // 5000 registered, 5000 orphaned
        var registered = Enumerable.Range(0, 5_000)
            .Select(i => Registered($@"C:\Windows\Installer\reg{i:D5}.msi"))
            .ToList();

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fakeFiles = Enumerable.Range(0, 5_000)
            .Select(i => $@"C:\Windows\Installer\reg{i:D5}.msi")
            .Concat(Enumerable.Range(0, 5_000)
                .Select(i => $@"C:\Windows\Installer\orphan{i:D5}.msi"))
            .ToArray();

        // The 5000 registered packages are present on disk, so the correlation
        // gate does not fire (it would if every registered package were missing).
        var fs = new MockFileSystem();
        for (int i = 0; i < 5_000; i++)
            fs.AddFile($@"C:\Windows\Installer\reg{i:D5}.msi", new MockFileData("x"));

        var svc = new FileSystemScanService(mockQuery, fs, fakeFiles, null);
        var result = await svc.ScanAsync();

        Assert.Equal(5_000, result.RemovableFiles.Count);
        Assert.Equal(5_000, result.RegisteredPackages.Count);
    }

    [Fact]
    public async Task ScanAsync_handles_cancellation_during_large_scan()
    {
        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var fakeFiles = Enumerable.Range(0, 10_000)
            .Select(i => $@"C:\Windows\Installer\orphan{i:D5}.msi")
            .ToArray();

        var cts = new CancellationTokenSource();
        cts.Cancel(); // cancel immediately

        var svc = new FileSystemScanService(mockQuery, fakeFiles);
        await Assert.ThrowsAsync<OperationCanceledException>(
            () => svc.ScanAsync(cancellationToken: cts.Token));
    }

    [Fact]
    public async Task ScanAsync_ignores_non_msi_msp_files()
    {
        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(new List<RegisteredPackage>().AsReadOnly()));

        var fakeFiles = new[]
        {
            @"C:\Windows\Installer\legit.msi",
            @"C:\Windows\Installer\patch.msp",
            @"C:\Windows\Installer\readme.txt",
            @"C:\Windows\Installer\data.dat",
            @"C:\Windows\Installer\script.exe",
        };

        var svc = new FileSystemScanService(mockQuery, fakeFiles);
        var result = await svc.ScanAsync();

        Assert.Equal(2, result.RemovableFiles.Count);
        Assert.All(result.RemovableFiles, f =>
            Assert.True(f.FullPath.EndsWith(".msi") || f.FullPath.EndsWith(".msp")));
    }

    [Fact]
    public async Task ScanAsync_query_service_throws_propagates_exception()
    {
        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .ThrowsAsync(new UnauthorizedAccessException("Access denied"));

        var svc = new FileSystemScanService(mockQuery, Array.Empty<string>());

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => svc.ScanAsync());
    }

    [Fact]
    public async Task ScanAsync_refuses_a_collapsed_correlation()
    {
        // The collapse signature: every registered (non-removable) package is
        // missing from disk while the walk still yields orphan candidates. A
        // path-form mismatch, a collapsed enumeration or the wrong folder all
        // produce it; no healthy machine does. The scan must refuse rather than
        // offer the whole cache for removal.
        var registered = Enumerable.Range(0, 30)
            .Select(i => Registered($@"C:\Windows\Installer\reg{i:D2}.msi"))
            .ToList();

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        // Empty filesystem: none of the registered files exist on disk.
        var fs = new MockFileSystem();
        var orphans = new[] { @"C:\Windows\Installer\o1.msi", @"C:\Windows\Installer\o2.msi" };

        var svc = new FileSystemScanService(mockQuery, fs, orphans, null);

        await Assert.ThrowsAsync<LocalisedInvalidOperationException>(() => svc.ScanAsync());
    }

    [Fact]
    public async Task ScanAsync_classifies_the_orphans_when_the_registered_files_are_on_disk()
    {
        // The gate weighs whether Windows and the folder agree, not how much of
        // the cache is missing: a machine whose registrations resolve to real
        // files is scanned, and its orphans are judged on their own merits.
        var registered = Enumerable.Range(0, 30)
            .Select(i => Registered($@"C:\Windows\Installer\reg{i:D2}.msi"))
            .ToList();

        var mockQuery = Substitute.For<IInstallerQueryService>();
        mockQuery
            .GetRegisteredPackagesAsync(Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered.AsReadOnly()));

        var fs = new MockFileSystem();
        for (var i = 0; i < 28; i++)
            fs.AddFile($@"C:\Windows\Installer\reg{i:D2}.msi", new MockFileData("x"));
        var orphans = new[] { @"C:\Windows\Installer\o1.msi", @"C:\Windows\Installer\o2.msi" };

        var svc = new FileSystemScanService(mockQuery, fs, orphans, null);
        var result = await svc.ScanAsync();

        Assert.Equal(2, result.RemovableFiles.Count);
        Assert.Equal(2, result.MissingAffectedCount);
    }

    [Fact]
    public async Task ScanAsync_carries_the_enumeration_census_through_untouched()
    {
        // The scan does not compute any of these and must not start: they are the
        // enumeration's own measurements and the scan is a courier. Distinct
        // values throughout so a transposition between two fields fails rather
        // than cancelling out.
        var census = new EnumerationCensus(
            UnreadableProducts: 1, SkippedProductRows: 2, RegistryProductKeys: 3,
            UnclaimedProductFiles: 4, UnclaimedPatchFiles: 5,
            NonStringLocalPackageValues: 6, UnreadablePatchStates: 7,
            ProductCount: 8, PatchClaimCount: 9, LongLeafStemCount: 10);
        var query = QueryReturning(new InstallerQueryResult(
            Array.Empty<RegisteredPackage>(), Census: census));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(census, result.Census);
    }

    [Fact]
    public async Task ScanAsync_reports_the_machines_short_name_policy()
    {
        var probe = Substitute.For<IShortNameCreationProbe>();
        probe.Read().Returns(ShortNameCreationLabels.SystemVolumeOnly);
        var query = QueryReturning(new InstallerQueryResult(Array.Empty<RegisteredPackage>()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), probe,
            Array.Empty<string>(), null, null).ScanAsync();

        Assert.Equal(ShortNameCreationLabels.SystemVolumeOnly, result.ShortNameCreation);
    }

    [Fact]
    public async Task A_scan_with_no_probe_reports_the_policy_as_unreadable_rather_than_guessing()
    {
        // The control for the row above, and the one that matters: a default of
        // any real setting would put a figure nobody measured into the one payload
        // that exists to measure, and it would look exactly like a measurement.
        var query = QueryReturning(new InstallerQueryResult(Array.Empty<RegisteredPackage>()));

        var result = await new FileSystemScanService(
            query, new MockFileSystem(), Array.Empty<string>(), null).ScanAsync();

        Assert.Equal(ShortNameCreationLabels.Unreadable, result.ShortNameCreation);
    }
}
