using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Models;
using InstallerClean.Services;
using NSubstitute;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The split of why a scan kept each file back, driven through real scans rather
/// than built by hand.
///
/// THE POINT IS THE COMPLETENESS ASSERTION AND NOT THE INDIVIDUAL COUNTS. Four
/// decisions put a file on the withheld list, and the nine counts are a partition of
/// it. A partition stays one until somebody adds a branch, and a tenth arm arriving
/// later would appear in none of the nine while the list grew underneath them: nine
/// counts that no longer sum to the list are the only thing that says so. Every test
/// here asserts the sum as well as its own arm, so a fixture reaching a new decision
/// fails whichever arm it was written for.
///
/// EACH ARM IS REACHED ON ITS OWN, WHICH IS WHAT THE DECISIONS MAKE POSSIBLE. The
/// wholesale arm skips the per-file screen and the age check entirely, so no one scan
/// can exercise all nine, and a fixture claiming to would be describing a machine that
/// cannot exist.
/// </summary>
public class WithholdingSplitTests
{
    private const string Folder = @"C:\Windows\Installer";
    private const string ProductA = "{11111111-1111-1111-1111-111111111111}";
    private const string ProductB = "{22222222-2222-2222-2222-222222222222}";
    private const string PatchQ = "{33333333-3333-3333-3333-333333333333}";

    /// <summary>
    /// The one thing every test here asserts beside its own arm: the arms account for
    /// the list exactly. Named rather than inlined so a test that forgets it is
    /// visible as a test that does not call it.
    /// </summary>
    private static void AssertPartitions(ScanResult result)
    {
        Assert.Equal(result.WithheldFiles?.Count ?? 0, result.WithheldBy.Total);
    }

    [Fact]
    public async Task A_candidate_the_identity_read_gave_up_on_is_counted_as_its_own_arm()
    {
        // The registration identifies cleanly, so the wholesale arm does not fire and
        // this candidate is kept back on its own account. A fixture whose registration
        // also failed would withhold everything at once and this arm would read zero
        // while the test still passed, which is the shape this pairing avoids.
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\gaveup.msi" },
            registered: new[] { $@"{Folder}\a.msi" },
            identities: Reader(
                ($@"{Folder}\a.msi", FileIdentityRead.Read),
                ($@"{Folder}\gaveup.msi", FileIdentityRead.OpenRefused)));

        Assert.Equal(1, result.WithheldBy.IdentityUnestablishedCount);
        Assert.Equal(0, result.WithheldBy.WholesaleCount);
        AssertPartitions(result);
    }

    [Fact]
    public async Task A_walk_offer_withheld_in_one_go_is_counted_as_its_own_arm()
    {
        // The census says the registry names a product the scan could not ask about,
        // which is one of the three conditions that keep the whole walk-derived offer
        // back. The screen is never reached on this path, so its arms must read zero.
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" },
            registered: Array.Empty<string>(),
            census: new EnumerationCensus(UnansweredProductCount: 1));

        Assert.Equal(2, result.WithheldBy.WholesaleCount);
        Assert.Equal(0, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(0, result.WithheldBy.DeclaredProductUnestablishedCount);
        Assert.Equal(0, result.WithheldBy.DeclaredPatchRegisteredCount);
        AssertPartitions(result);
    }

    [Fact]
    public async Task The_screens_withholding_verdicts_are_each_counted_apart()
    {
        // All four arms in one scan, because the screen answers per file and the
        // four answers are different findings: Windows positively holding the
        // product, nothing having been settled about a package, Windows holding a
        // registration of the patch a patch copy declares, and nothing having been
        // settled about a patch copy. A single count over any two would state a cause
        // that is false of one of them.
        var identities = new ScriptedPackageIdentities();
        identities.Declares($@"{Folder}\held.msi", ProductA);
        identities.DeclaresPatch($@"{Folder}\patch.msp", PatchQ, ProductA);
        // The second file has to be scripted as yielding nothing rather than left
        // unscripted. An unscripted path throws by design, so the arm this test is
        // named for would never be reached; YieldsNothing is the reader answering
        // that it had nothing to read, which is the answer the Unestablished count
        // is about.
        identities.YieldsNothing($@"{Folder}\unreadable.msi");
        identities.YieldsNothing($@"{Folder}\unreadable.msp");

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsPatch(PatchQ, ProductA, null, InstallerClean.Interop.MsiInstallContext.Machine);

        var result = await Scan(
            walked: new[]
            {
                $@"{Folder}\held.msi", $@"{Folder}\unreadable.msi", $@"{Folder}\patch.msp",
                $@"{Folder}\unreadable.msp",
            },
            registered: Array.Empty<string>(),
            screen: new DeclaredProductCheck(msi, identities));

        Assert.Equal(1, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(1, result.WithheldBy.DeclaredProductUnestablishedCount);
        Assert.Equal(1, result.WithheldBy.DeclaredPatchRegisteredCount);
        Assert.Equal(1, result.WithheldBy.DeclaredPatchUnestablishedCount);
        Assert.Equal(0, result.WithheldBy.WholesaleCount);
        AssertPartitions(result);
    }

    [Fact]
    public async Task A_screen_that_answered_about_a_different_number_of_files_is_counted_apart()
    {
        // A screen answering a different number of candidates than it was handed has
        // answered about none of them, so every candidate is kept and no verdict in it
        // may be read positionally. It is a third fact rather than a member of either
        // verdict above: filing it under one of them would attach a cause the screen
        // never reached.
        var screen = Substitute.For<IDeclaredProductCheck>();
        screen.Screen(Arg.Any<IReadOnlyList<OrphanedFile>>(), Arg.Any<IReadOnlyList<ListedInstallation>>(), Arg.Any<IReadOnlyList<UnlistedProductKey>>(),
                Arg.Any<CancellationToken>(), Arg.Any<Action<Exception, string>?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<Action<int>?>(), Arg.Any<Action<SourceFolderWait?>?>(), Arg.Any<string?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<IReadOnlyDictionary<string, int>?>())
            .Returns(new DeclaredProductScreening([DeclaredProductOutcome.DeclaredProductNotInstalled], [], WaitCount: 0));

        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi", $@"{Folder}\c.msi" },
            registered: Array.Empty<string>(),
            screen: screen);

        Assert.Equal(3, result.WithheldBy.ScreenUnansweredCount);
        Assert.Equal(0, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(0, result.WithheldBy.DeclaredProductUnestablishedCount);
        AssertPartitions(result);
    }

    [Fact]
    public async Task The_screen_is_handed_the_keys_the_scans_enumeration_left_unlisted()
    {
        var key = new UnlistedProductKey("S-1-5-18", ProductA, [], [], HasInstallProperties: true);
        var screen = Substitute.For<IDeclaredProductCheck>();
        screen.Screen(Arg.Any<IReadOnlyList<OrphanedFile>>(), Arg.Any<IReadOnlyList<ListedInstallation>>(), Arg.Any<IReadOnlyList<UnlistedProductKey>>(),
                Arg.Any<CancellationToken>(), Arg.Any<Action<Exception, string>?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<Action<int>?>(), Arg.Any<Action<SourceFolderWait?>?>(), Arg.Any<string?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<IReadOnlyDictionary<string, int>?>())
            .Returns(new DeclaredProductScreening([DeclaredProductOutcome.DeclaredProductNotInstalled], [], WaitCount: 0));

        await Scan(walked: new[] { $@"{Folder}\a.msi" }, registered: Array.Empty<string>(), screen: screen, unlisted: [key]);

        var handed = (IReadOnlyList<UnlistedProductKey>)screen.ReceivedCalls()
            .Single(call => call.GetMethodInfo().Name == nameof(IDeclaredProductCheck.Screen)).GetArguments()[2]!;
        Assert.Equal([key], handed);
    }

    /// <summary>A screen answering <paramref name="outcomes"/> and reporting two files held for keys.</summary>
    private static IDeclaredProductCheck ScreenHoldingForKeys(params DeclaredProductOutcome[] outcomes)
    {
        var screen = Substitute.For<IDeclaredProductCheck>();
        screen.Screen(Arg.Any<IReadOnlyList<OrphanedFile>>(), Arg.Any<IReadOnlyList<ListedInstallation>>(), Arg.Any<IReadOnlyList<UnlistedProductKey>>(),
                Arg.Any<CancellationToken>(), Arg.Any<Action<Exception, string>?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<Action<int>?>(), Arg.Any<Action<SourceFolderWait?>?>(), Arg.Any<string?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<IReadOnlyDictionary<string, int>?>())
            .Returns(new DeclaredProductScreening(outcomes, [], WaitCount: 0, UnlistedHolds: new UnlistedKeyHolds(1, 1)));
        return screen;
    }

    private static readonly UnlistedProductKey[] KeysOfBothKinds =
    [
        new("S-1-5-18", ProductA, [], [], HasInstallProperties: true),
        new("S-1-5-18", ProductB, [], [], HasInstallProperties: false),
        new("S-1-5-21-1-2-3-1001", ProductB, [], [], HasInstallProperties: false),
    ];

    [Fact]
    public async Task The_keys_and_what_the_screen_held_for_them_reach_the_result()
    {
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, registered: Array.Empty<string>(),
            screen: ScreenHoldingForKeys(DeclaredProductOutcome.Unestablished, DeclaredProductOutcome.Unestablished),
            unlisted: KeysOfBothKinds);

        Assert.Equal(1, result.UnlistedKeysWithInstallProperties);
        Assert.Equal(2, result.UnlistedKeysWithoutInstallProperties);
        Assert.Equal(new UnlistedKeyHolds(1, 1), result.UnlistedKeyHolds);
    }

    /// <summary>
    /// <paramref name="screen"/>, answering that two of the keys it is asked about have a source
    /// list that did not read.
    /// </summary>
    private static IDeclaredProductCheck CountingTwoListsUnread(IDeclaredProductCheck screen)
    {
        screen.CountKeysWithAListUnread(Arg.Any<IReadOnlyList<UnlistedProductKey>>(), Arg.Any<CancellationToken>())
            .Returns(2);
        return screen;
    }

    [Fact]
    public async Task The_keys_whose_list_did_not_read_reach_the_result_asked_of_the_scans_keys()
    {
        var screen = CountingTwoListsUnread(
            ScreenHoldingForKeys(DeclaredProductOutcome.Unestablished, DeclaredProductOutcome.Unestablished));

        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, registered: Array.Empty<string>(),
            screen: screen, unlisted: KeysOfBothKinds);

        Assert.Equal(2, result.UnlistedKeysWithoutInstallPropertiesListUnread);
        var asked = (IReadOnlyList<UnlistedProductKey>)screen.ReceivedCalls()
            .Single(call => call.GetMethodInfo().Name == nameof(IDeclaredProductCheck.CountKeysWithAListUnread))
            .GetArguments()[0]!;
        Assert.Equal(KeysOfBothKinds, asked);
    }

    [Fact]
    public async Task The_keys_whose_list_did_not_read_are_counted_on_a_scan_with_no_file_to_screen()
    {
        var screen = CountingTwoListsUnread(ScreenHoldingForKeys());

        var result = await Scan(
            walked: Array.Empty<string>(), registered: Array.Empty<string>(), screen: screen,
            unlisted: KeysOfBothKinds);

        Assert.DoesNotContain(
            screen.ReceivedCalls(), call => call.GetMethodInfo().Name == nameof(IDeclaredProductCheck.Screen));
        Assert.Equal(2, result.UnlistedKeysWithoutInstallPropertiesListUnread);
    }

    [Fact]
    public async Task A_screen_whose_answer_is_not_used_holds_nothing_for_a_key_and_the_keys_are_still_counted()
    {
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, registered: Array.Empty<string>(),
            screen: ScreenHoldingForKeys(DeclaredProductOutcome.Unestablished),
            unlisted: KeysOfBothKinds);

        Assert.Equal(1, result.UnlistedKeysWithInstallProperties);
        Assert.Equal(2, result.UnlistedKeysWithoutInstallProperties);
        Assert.Equal(UnlistedKeyHolds.None, result.UnlistedKeyHolds);
    }

    /// <summary>
    /// A screen that keeps every file it is handed as one whose program is installed, and
    /// reports a share given up with as many files kept at it as it was handed, three waits,
    /// <see cref="ACensus"/> and <see cref="SomeOwnLists"/>, answering about
    /// <paramref name="answered"/> files where that is given.
    /// </summary>
    private static IDeclaredProductCheck ScreenGivingUpAShare(int? answered = null)
    {
        var screen = Substitute.For<IDeclaredProductCheck>();
        screen.Screen(Arg.Any<IReadOnlyList<OrphanedFile>>(), Arg.Any<IReadOnlyList<ListedInstallation>>(), Arg.Any<IReadOnlyList<UnlistedProductKey>>(),
                Arg.Any<CancellationToken>(), Arg.Any<Action<Exception, string>?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<Action<int>?>(), Arg.Any<Action<SourceFolderWait?>?>(), Arg.Any<string?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<IReadOnlyDictionary<string, int>?>())
            .Returns(call =>
            {
                var handed = call.ArgAt<IReadOnlyList<OrphanedFile>>(0).Count;
                return new DeclaredProductScreening(
                    [.. Enumerable.Repeat(DeclaredProductOutcome.DeclaredProductInstalled, answered ?? handed)],
                    [new SourceRootGivenUp(@"\\nas\apps", SourceRootGiveUpRoute.NoAnswer, handed)],
                    WaitCount: 3,
                    CachedPackages: ACensus,
                    OwnPerUserLists: SomeOwnLists);
            });
        return screen;
    }

    /// <summary>What the screen above says it read of the running account's own per-user lists.</summary>
    private static readonly OwnPerUserSourceLists SomeOwnLists = new(Read: 4, Kept: 5);

    /// <summary>
    /// What the screen above says it found of the listed installations: one installation setting
    /// the hold, which keeps nothing more where every file is already kept for its own program,
    /// so the second condition is not read.
    /// </summary>
    private static readonly CachedPackageCensus ACensus = new(
        ListedChecked: 64, KeptPathUnreadable: 0, KeptNoneRecorded: 1, KeptNotThere: 0, KeptWouldNotRead: 0,
        KeptNoProductCode: 0, KeptAnotherAccount: 0, KeptPackageCodeUnanswered: 1, KeptInstanceTypeNotOrdinary: 0,
        KeptPerMachine: 1, ReleasedOrdinary: 2, UnruledChecked: 0, UnseenPathUnreadable: 0, UnseenNoneRecorded: 0,
        UnseenNotThere: 0, UnseenWouldNotIdentify: 0, UnseenWouldNotRead: 0, UnseenNoProductCode: 0,
        UnseenPerUserUnmanaged: 0, UnseenSourcesGivenUp: 0, UnseenSourceNotRuledOut: 0, UnseenPerMachine: 0,
        UnseenByNameFiles: 0, ReleasedOpensNoPackage: 0, ReleasedBySources: 0,
        KeptNoneRecordedOtherAnswer: 0, KeptNoneRecordedRegistryDisagrees: 0, KeptNoneRecordedSourcesNotRuledOut: 0,
        KeptOrdinaryPackageCodeNotRuledOut: 0,
        KeptNoneRecordedSourcesAnotherAccount: 0, KeptNoneRecordedSourcesInstallSourceNotRuledOut: 0,
        KeptNoneRecordedSourcesInstallPropertiesAbsent: 0, KeptNoneRecordedSourcesWouldNotRead: 0,
        KeptNoneRecordedSourcesFormPackageName: 0, KeptNoneRecordedSourcesSourceListKeyAbsent: 0,
        KeptNoneRecordedSourcesForm: 0, KeptNoneRecordedSourcesPackageNotRuledOut: 0,
        KeptNoneRecordedSourcesGivenUp: 0, KeptNoneRecordedSourcesSystemsOwnList: 0,
        HeldByNameForUnreadablePackageCode: 0, HeldByNameForForm: 0, HeldByProductCodeForLostCopy: 0,
        KeptNoneRecordedProductCodeMayDiffer: 0, KeptPackageCodeUnansweredEmpty: 0,
        KeptPackageCodeUnansweredError1610: 0, KeptPackageCodeUnansweredOtherError: 0);

    [Fact]
    public async Task The_drives_and_shares_the_screen_gave_up_and_its_waits_travel_on_the_result_beside_the_split()
    {
        // The files kept at the share are counted under the screen's own verdict, so the list
        // adds nothing to the split.
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" },
            registered: Array.Empty<string>(),
            screen: ScreenGivingUpAShare());

        Assert.Equal([new SourceRootGivenUp(@"\\nas\apps", SourceRootGiveUpRoute.NoAnswer, 2)], result.SourceRootsGivenUp);
        Assert.Equal(3, result.SourceWaitCount);
        Assert.Equal(ACensus, result.CachedPackageCensus);
        Assert.Equal(SomeOwnLists, result.OwnPerUserSourceLists);
        Assert.Equal(2, result.WithheldBy.DeclaredProductInstalledCount);
        AssertPartitions(result);
    }

    [Fact]
    public async Task What_the_screen_read_of_the_second_copies_travels_on_the_result()
    {
        var screen = Substitute.For<IDeclaredProductCheck>();
        screen.Screen(Arg.Any<IReadOnlyList<OrphanedFile>>(), Arg.Any<IReadOnlyList<ListedInstallation>>(), Arg.Any<IReadOnlyList<UnlistedProductKey>>(),
                Arg.Any<CancellationToken>(), Arg.Any<Action<Exception, string>?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<Action<int>?>(), Arg.Any<Action<SourceFolderWait?>?>(), Arg.Any<string?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<IReadOnlyDictionary<string, int>?>())
            .Returns(call => new DeclaredProductScreening(
                [.. Enumerable.Repeat(DeclaredProductOutcome.SecondCopyUnestablished,
                    call.ArgAt<IReadOnlyList<OrphanedFile>>(0).Count)],
                [],
                WaitCount: 0,
                CachedPackages: ASecondCopyCensus));

        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi" },
            registered: Array.Empty<string>(),
            screen: screen);

        Assert.Equal(ASecondCopyCensus, result.CachedPackageCensus);
        Assert.Equal(1, result.WithheldBy.SecondCopyUnestablishedCount);
        AssertPartitions(result);
    }

    /// <summary>
    /// A screen keeping a.msi to c.msi because the product each declares is installed and d.msi
    /// with nothing settled, giving <paramref name="causes"/> beside those verdicts.
    /// </summary>
    private static IDeclaredProductCheck ScreenGivingCauses(IReadOnlyList<DeclaredProductInstalledCause> causes)
    {
        var screen = Substitute.For<IDeclaredProductCheck>();
        screen.Screen(Arg.Any<IReadOnlyList<OrphanedFile>>(), Arg.Any<IReadOnlyList<ListedInstallation>>(), Arg.Any<IReadOnlyList<UnlistedProductKey>>(),
                Arg.Any<CancellationToken>(), Arg.Any<Action<Exception, string>?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<Action<int>?>(), Arg.Any<Action<SourceFolderWait?>?>(), Arg.Any<string?>(),
                Arg.Any<Func<string, bool?>?>(), Arg.Any<IReadOnlyDictionary<string, int>?>())
            .Returns(new DeclaredProductScreening(
                [
                    DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductInstalled,
                    DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.Unestablished,
                ],
                [],
                WaitCount: 0,
                InstalledCauses: causes));
        return screen;
    }

    private static readonly string[] FourFiles =
        [$@"{Folder}\a.msi", $@"{Folder}\b.msi", $@"{Folder}\c.msi", $@"{Folder}\d.msi"];

    [Fact]
    public async Task Why_the_screen_kept_each_file_whose_program_is_installed_travels_on_the_result()
    {
        var result = await Scan(
            walked: FourFiles,
            registered: Array.Empty<string>(),
            screen: ScreenGivingCauses(
            [
                DeclaredProductInstalledCause.SourcesGivenUp, DeclaredProductInstalledCause.ByName,
                DeclaredProductInstalledCause.SourcesGivenUp, DeclaredProductInstalledCause.None,
            ]));

        Assert.Equal(3, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(
            DeclaredProductInstalledCauses.None with { SourcesGivenUp = 2, ByName = 1 },
            result.WithheldDeclaredProductInstalledCauses);
        var info = ScanInfo.From(result, 10);
        Assert.Equal(2, info.DeclaredInstalledSourcesGivenUpCount);
        Assert.Equal(1, info.DeclaredInstalledByNameCount);
        AssertPartitions(result);
    }

    [Fact]
    public async Task A_screen_giving_causes_for_some_of_its_verdicts_only_has_none_of_them_counted()
    {
        // Two causes beside four verdicts cannot be lined up with the files they are about, so
        // none is read, and the files are counted in the arm and under no cause.
        var result = await Scan(
            walked: FourFiles,
            registered: Array.Empty<string>(),
            screen: ScreenGivingCauses(
                [DeclaredProductInstalledCause.SourcesGivenUp, DeclaredProductInstalledCause.ByName]));

        Assert.Equal(3, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(DeclaredProductInstalledCauses.None, result.WithheldDeclaredProductInstalledCauses);
        AssertPartitions(result);
    }

    /// <summary>
    /// What a screen holding a file because a second copy's packages could not all be seen says
    /// it found: no installation setting the hold on every installation package, three second
    /// copies checked, and the read of one per-machine copy stopped at its sources.
    /// </summary>
    private static readonly CachedPackageCensus ASecondCopyCensus = new(
        ListedChecked: 64, KeptPathUnreadable: 0, KeptNoneRecorded: 0, KeptNotThere: 0, KeptWouldNotRead: 0,
        KeptNoProductCode: 0, KeptAnotherAccount: 0, KeptPackageCodeUnanswered: 0, KeptInstanceTypeNotOrdinary: 0,
        KeptPerMachine: 0, ReleasedOrdinary: 2, UnruledChecked: 3, UnseenPathUnreadable: 0, UnseenNoneRecorded: 0,
        UnseenNotThere: 0, UnseenWouldNotIdentify: 0, UnseenWouldNotRead: 0, UnseenNoProductCode: 0,
        UnseenPerUserUnmanaged: 0, UnseenSourcesGivenUp: 0, UnseenSourceNotRuledOut: 1, UnseenPerMachine: 1,
        UnseenByNameFiles: 0, ReleasedOpensNoPackage: 0, ReleasedBySources: 0,
        KeptNoneRecordedOtherAnswer: 0, KeptNoneRecordedRegistryDisagrees: 0, KeptNoneRecordedSourcesNotRuledOut: 0,
        KeptOrdinaryPackageCodeNotRuledOut: 0,
        KeptNoneRecordedSourcesAnotherAccount: 0, KeptNoneRecordedSourcesInstallSourceNotRuledOut: 0,
        KeptNoneRecordedSourcesInstallPropertiesAbsent: 0, KeptNoneRecordedSourcesWouldNotRead: 0,
        KeptNoneRecordedSourcesFormPackageName: 0, KeptNoneRecordedSourcesSourceListKeyAbsent: 0,
        KeptNoneRecordedSourcesForm: 0, KeptNoneRecordedSourcesPackageNotRuledOut: 0,
        KeptNoneRecordedSourcesGivenUp: 0, KeptNoneRecordedSourcesSystemsOwnList: 0,
        HeldByNameForUnreadablePackageCode: 0, HeldByNameForForm: 0, HeldByProductCodeForLostCopy: 0,
        KeptNoneRecordedProductCodeMayDiffer: 0, KeptPackageCodeUnansweredEmpty: 0,
        KeptPackageCodeUnansweredError1610: 0, KeptPackageCodeUnansweredOtherError: 0);

    [Fact]
    public async Task A_screen_that_answered_about_a_different_number_of_files_gives_up_nothing_the_result_carries_and_its_waits_still_travel()
    {
        // The waits were shown whatever the screen answered, so they travel where its answer
        // does not. What it says it read of the cached packages and of the running account's own
        // lists is part of its answer, so neither travels.
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" },
            registered: Array.Empty<string>(),
            screen: ScreenGivingUpAShare(answered: 1));

        Assert.Equal(2, result.WithheldBy.ScreenUnansweredCount);
        Assert.Empty(result.SourceRootsGivenUp);
        Assert.Equal(3, result.SourceWaitCount);
        Assert.Equal(CachedPackageCensus.None, result.CachedPackageCensus);
        Assert.Equal(OwnPerUserSourceLists.None, result.OwnPerUserSourceLists);
    }

    [Fact]
    public async Task A_scan_that_withheld_nothing_reports_every_count_at_zero()
    {
        // The state the great majority of machines are in, and the one a partition can
        // satisfy by accident: every count is zero and so is the list, so the sum
        // agrees for the wrong reason. It is asserted anyway, because a split that
        // reported a figure on a machine that kept nothing back would be wrong in a
        // way the other tests here cannot see.
        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi" },
            registered: Array.Empty<string>());

        Assert.Empty(result.WithheldFiles!);
        Assert.Equal(default, result.WithheldBy);
        Assert.Equal(0, result.WithheldBy.Total);
        AssertPartitions(result);
    }

    [Fact]
    public async Task Two_arms_firing_on_one_scan_still_account_for_the_list()
    {
        // The identity arm takes one file and the screen takes another, in the same
        // pass. It is the case a per-arm test cannot reach and the one where a shared
        // counter or a double count would show: each file is on the list once and is
        // counted under one arm only.
        var identities = new ScriptedPackageIdentities();
        identities.Declares($@"{Folder}\held.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);

        var result = await Scan(
            walked: new[] { $@"{Folder}\a.msi", $@"{Folder}\gaveup.msi", $@"{Folder}\held.msi" },
            registered: new[] { $@"{Folder}\a.msi" },
            identities: Reader(
                ($@"{Folder}\a.msi", FileIdentityRead.Read),
                ($@"{Folder}\gaveup.msi", FileIdentityRead.OpenRefused),
                ($@"{Folder}\held.msi", FileIdentityRead.Read)),
            screen: new DeclaredProductCheck(msi, identities));

        Assert.Equal(1, result.WithheldBy.IdentityUnestablishedCount);
        Assert.Equal(1, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(2, result.WithheldFiles!.Count);
        AssertPartitions(result);
    }

    [Fact]
    public async Task The_age_check_is_counted_as_its_own_arm_beside_the_screens()
    {
        // The screen keeps held.msi, and lets fresh.msi and old.msi through; the age
        // check then keeps fresh.msi and lets old.msi through. Three decisions on one
        // pass, each file counted once.
        var identities = new ScriptedPackageIdentities();
        identities.Declares($@"{Folder}\held.msi", ProductA);
        identities.Declares($@"{Folder}\fresh.msi", ProductB);
        identities.Declares($@"{Folder}\old.msi", ProductB);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.NotInstalled(ProductB, InstallerClean.Interop.MsiError.UnknownProduct);

        var clock = new DateTimeOffset(2030, 6, 15, 12, 0, 0, TimeSpan.Zero);
        var times = new ScriptedFileTimes();
        var recent = clock.UtcDateTime.AddSeconds(5);
        var old = clock.UtcDateTime.AddDays(-2);
        times.Reads($@"{Folder}\fresh.msi", recent, recent, recent);
        times.Reads($@"{Folder}\old.msi", old, old, old);

        var result = await Scan(
            walked: new[] { $@"{Folder}\held.msi", $@"{Folder}\fresh.msi", $@"{Folder}\old.msi" },
            registered: Array.Empty<string>(),
            screen: new DeclaredProductCheck(msi, identities),
            times: times,
            clock: new FixedClock(clock));

        Assert.Equal(1, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        AssertPartitions(result);
    }

    // ---- fixtures ----

    /// <summary>
    /// An identity reader answering from a map, with anything unnamed refused. The
    /// refusal is deliberate: a fixture that quietly read every unnamed file cleanly
    /// would let a file the scan never asked about pass as identified.
    /// </summary>
    private static IFileIdentityReader Reader(params (string Path, FileIdentityRead Answer)[] answers)
    {
        var map = answers.ToDictionary(a => a.Path, a => a.Answer, StringComparer.OrdinalIgnoreCase);
        var ids = map.Keys.OrderBy(k => k, StringComparer.Ordinal).ToList();

        var reader = Substitute.For<IFileIdentityReader>();
        reader.ReadOutcome(Arg.Any<string>(), out Arg.Any<FileIdentity>())
            .Returns(call =>
            {
                var path = (string?)call[0] ?? string.Empty;
                var answer = map.TryGetValue(path, out var a) ? a : FileIdentityRead.OpenRefused;

                // Only a clean read fills the identity, which is the production
                // contract: a fake filling it on a failure would let a caller that
                // read the value without checking the outcome pass on a fixture.
                call[1] = answer == FileIdentityRead.Read
                    ? new FileIdentity(VolumeSerialNumber: 1, FileIdLow: (ulong)(ids.IndexOf(path) + 1), FileIdHigh: 0)
                    : default(FileIdentity);
                return answer;
            });
        return reader;
    }

    private static Task<ScanResult> Scan(
        string[] walked,
        string[] registered,
        IFileIdentityReader? identities = null,
        IDeclaredProductCheck? screen = null,
        EnumerationCensus census = default,
        IFileTimesReader? times = null,
        TimeProvider? clock = null,
        IReadOnlyList<UnlistedProductKey>? unlisted = null)
    {
        var fs = new MockFileSystem();
        fs.AddDirectory(Folder);
        foreach (var path in walked.Concat(registered).Distinct())
            fs.AddFile(path, new MockFileData(new byte[100]));

        var packages = registered
            .Select(p => new RegisteredPackage(ProductName: "P", ProductCode: ProductA, LocalPackagePath: p))
            .ToList();

        var query = Substitute.For<IInstallerQueryService>();
        query.GetRegisteredPackagesAsync(
                Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(packages.AsReadOnly(), Census: census, UnlistedProductKeys: unlisted));

        return new FileSystemScanService(query, fs, null, walked, null, identities, screen, times, clock)
            .ScanAsync();
    }
}
