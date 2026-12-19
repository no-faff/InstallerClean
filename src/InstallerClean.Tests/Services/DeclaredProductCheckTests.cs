using System.Collections.Concurrent;
using System.Globalization;
using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using System.Text.RegularExpressions;
using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;
using Microsoft.Win32;
using Microsoft.Extensions.DependencyInjection;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The scan's screen of what a cached file says it is: the product an installation
/// package declares it belongs to, or the patch a patch file declares it is, put to
/// Windows.
///
/// IT IS THE ONLY THING IN THE TREE THAT STARTS AT THE FILE. Every other way the
/// scan decides a cached file is spare starts at a registration and looks for the
/// file it names, so where the records hold no usable path there is nothing for any
/// of them to work from. That is the class this reaches, and the tests below are
/// about the direction it fails in. For a package two answers let a file through: a
/// POSITIVE answer that Windows does not hold the declared product, and every
/// installation of that product recording a package that is present and is another
/// file, with none of them per user and unmanaged and no source of it reaching the
/// file. Every source list read has to be held in the registry as the API returns it and
/// hold no URL but http or https addresses. For a patch the same two: a POSITIVE answer that Windows holds no
/// registration of the declared patch, and every registration of it recording a cached
/// copy that is present and is another file. Every inability keeps the file.
///
/// THE FAKES THROW ON ANYTHING NO TEST SCRIPTED, which is the point of them rather
/// than strictness. A fake answering an unscripted question with a plausible default
/// is how a test comes to pass without ever reaching its own subject, and the
/// questions here have a permissive answer each: "Windows does not hold that
/// product", "no product holds that patch" and "there was nothing to read". Any of
/// them as a default would let a test assert the file was offered while proving
/// nothing about why.
/// </summary>
public class DeclaredProductCheckTests
{
    private const string ProductA = "{11111111-1111-1111-1111-111111111111}";
    private const string ProductB = "{22222222-2222-2222-2222-222222222222}";

    private static OrphanedFile Package(string path) =>
        new(path, 100, IsPatch: false, IsRemovablePatch: false, IsObsoleted: false, Reason: "orphaned");

    private static OrphanedFile Patch(string path) =>
        new(path, 100, IsPatch: true, IsRemovablePatch: false, IsObsoleted: false, Reason: "orphaned");

    /// <summary>
    /// The check as the tests here build it, with the part that asks the machine
    /// scripted: every drive letter answers as a fixed drive (<see cref="FixedDrive"/>). No
    /// test reads the drives or the Installer folder of the machine it runs on; a test that
    /// sets its own options sets this as well.
    /// </summary>
    private static DeclaredProductCheck ScriptedCheck(
        IMsiApi msi,
        IPackageIdentityReader identityReader,
        IFileIdentityReader? fileIdentities = null,
        IFileSystem? fileSystem = null,
        IRegistryReader? registry = null,
        IRunningAccount? runningAccount = null) =>
        new(msi, identityReader, fileIdentities, fileSystem, registry, runningAccount)
        {
            DriveKindOf = FixedDrive,
        };

    /// <summary>Every drive letter as a fixed drive.</summary>
    private static DriveType FixedDrive(string drive) => DriveType.Fixed;

    // ---- The keeping arm: Windows still holds the declared product ----

    [Fact]
    public void A_package_whose_declared_product_Windows_holds_is_kept_back()
    {
        // THE WHOLE POINT OF THE CHECK. Nothing registered names this file, so
        // every other mechanism in the scan has already let it through; the file
        // itself says which product it belongs to, and Windows still has that
        // product. Built without the file readers, the check cannot look at what
        // the product records, which is the section further down.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);

        var outcomes = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcomes[0]);
        Assert.True(outcomes[0].Withholds());
    }

    // ---- The one permitting arm, which is the must-miss control for the above ----

    [Fact]
    public void A_package_Windows_says_it_does_not_hold_is_left_where_it_was()
    {
        // The must-miss half. Without it the test above passes just as well
        // against a check that keeps every file back, which is a check that has
        // emptied the offer and looks identical from the outside.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);

        var outcomes = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcomes[0]);
        Assert.False(outcomes[0].Withholds());
    }

    [Fact]
    public void NoMoreItems_is_the_other_return_that_means_the_product_is_not_there()
    {
        // Two returns are allowed to mean absence and the code has to accept both,
        // so pinning only the obvious one would leave the second free to be
        // dropped: a keyed enumeration that runs out of rows has answered, and
        // reading that as an inability would keep every file on every machine.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.NoMoreItems);

        var outcomes = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcomes[0]);
    }

    // ---- Every inability keeps the file, which is the half easiest to get wrong ----

    [Fact]
    public void A_return_that_is_not_on_the_absence_allowlist_keeps_the_file()
    {
        // THE ARM THAT DECIDES WHETHER THIS CHECK IS WORTH HAVING. A call that
        // could not be made has not shown the product to be absent. Treating any
        // non-success as "no product" would offer the file on the strength of a
        // question that was never really put, which is the exact collapse the
        // check exists to prevent, and it would look like a working check.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Answers(ProductA, MsiError.AccessDenied);

        var outcomes = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);
        Assert.True(outcomes[0].Withholds());
    }

    [Fact]
    public void A_package_that_will_not_yield_an_identity_is_kept_back()
    {
        // A file that would not open, a database with no Property table, a
        // ProductCode that is not a GUID: the reader reports all of them as
        // nothing to ask about, and none of them is evidence that the file is
        // spare. This is the outcome an earlier design of this work got backwards.
        var identities = new ScriptedPackageIdentities();
        identities.YieldsNothing(@"C:\Windows\Installer\a.msi");

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);
        Assert.True(outcomes[0].Withholds());
    }

    [Fact]
    public void A_reading_that_yields_an_empty_code_is_kept_back()
    {
        // Not the same shape as the test above and not redundant with it. A
        // do-nothing reader hands back an identity carrying no code rather than a
        // null, which is a value that would reach a keyed enumeration and be
        // answered about nothing.
        var identities = new ScriptedPackageIdentities();
        identities.Yields(@"C:\Windows\Installer\a.msi",
            new PackageIdentity(string.Empty, IsPatch: false, Array.Empty<string>()));

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);
    }

    [Fact]
    public void A_reading_that_comes_back_marked_as_a_patch_is_kept_back()
    {
        // The product reading was asked for and something else came back. A patch
        // code put to a keyed PRODUCT enumeration is a question about nothing, and
        // the answer would be an absence that means only that the wrong thing was
        // asked.
        var identities = new ScriptedPackageIdentities();
        identities.Yields(@"C:\Windows\Installer\a.msi",
            new PackageIdentity(ProductA, IsPatch: true, new[] { ProductB }));

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);
    }

    // ---- A patch and a package in one pass ----

    /// <summary>
    /// The machine-wide patch enumeration names <c>PatchR</c> with no program. A copy of
    /// <c>PatchR</c> has a holder nobody can name and is kept; a copy of <c>PatchQ</c>, which
    /// no program holds, is answered on its own registrations and let through.
    /// </summary>
    [Fact]
    public void A_patch_the_enumeration_lists_with_no_program_keeps_only_its_own_copies()
    {
        var identities = new ScriptedPackageIdentities();
        identities.DeclaresPatch(@"C:\Windows\Installer\q.msp", PatchQ, ProductB);
        identities.DeclaresPatch(@"C:\Windows\Installer\r.msp", PatchR, ProductB);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        msi.HoldsPatch(PatchR, "", null, MsiInstallContext.Machine);

        var outcomes = ScriptedCheck(msi, identities).Screen(new[]
        {
            Patch(@"C:\Windows\Installer\q.msp"),
            Patch(@"C:\Windows\Installer\r.msp"),
        }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchNotRegistered, outcomes[0]);
        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcomes[1]);
    }

    [Fact]
    public void A_patch_and_a_package_in_one_pass_are_each_screened_on_their_own_terms()
    {
        // Same list, same pass, opposite outcomes. The package declares an installed
        // product and is kept; the patch declares a patch no product holds and is let
        // through. Each verdict answers its own file, and the patch is read as a patch.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);
        identities.DeclaresPatch(@"C:\Windows\Installer\p.msp", PatchQ, ProductB);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        msi.HoldsNoPatches();

        var outcomes = ScriptedCheck(msi, identities).Screen(new[]
        {
            Patch(@"C:\Windows\Installer\p.msp"),
            Package(@"C:\Windows\Installer\a.msi"),
        }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchNotRegistered, outcomes[0]);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcomes[1]);
        Assert.Equal(new[] { @"C:\Windows\Installer\p.msp" }, identities.PatchReads);
    }

    // ---- A product code the machine holds more than once ----

    [Fact]
    public void A_package_whose_declared_product_is_installed_twice_is_kept_back()
    {
        // One code, two installations: per machine and for a user at once. Built
        // without the file readers, the screen asks only whether the machine holds the
        // code the file declares, so the answer is the same as for one installation,
        // and this pins that a walk over several rows still reaches it.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            ("S-1-5-21-9-9-9-1001", MsiInstallContext.UserUnmanaged));

        var outcomes = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcomes[0]);
        Assert.True(outcomes[0].Withholds());
    }

    [Fact]
    public void A_package_whose_declared_product_has_a_row_Windows_will_not_read_is_kept_back()
    {
        // The first row says the machine holds the code and the second will not
        // answer. The file is kept back as unestablished rather than on the first
        // row's word, because what the rest of the scan does with the answer is put
        // keyed questions to each instance, and one of them is missing.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            ("S-1-5-21-9-9-9-1001", MsiInstallContext.UserUnmanaged));
        msi.AnswersAtRow(ProductA, index: 1, MsiError.AccessDenied);

        var outcomes = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], []).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);
        Assert.True(outcomes[0].Withholds());
    }

    // ---- The pass's own contract ----

    [Fact]
    public void The_verdicts_line_up_with_the_candidates_they_answer()
    {
        // Positional, so a caller reads verdict i as candidate i's. Three
        // candidates with three different answers, deliberately not in the order
        // the enum declares them, so a check that returned a fixed sequence or
        // sorted its output would fail here.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\gone.msi", ProductA);
        identities.YieldsNothing(@"C:\Windows\Installer\unreadable.msi");
        identities.Declares(@"C:\Windows\Installer\held.msi", ProductB);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        msi.Installed(ProductB);

        var outcomes = ScriptedCheck(msi, identities).Screen(new[]
        {
            Package(@"C:\Windows\Installer\gone.msi"),
            Package(@"C:\Windows\Installer\unreadable.msi"),
            Package(@"C:\Windows\Installer\held.msi"),
        }, [], []).Outcomes;

        Assert.Equal(new[]
        {
            DeclaredProductOutcome.DeclaredProductNotInstalled,
            DeclaredProductOutcome.Unestablished,
            DeclaredProductOutcome.DeclaredProductInstalled,
        }, outcomes);
    }

    [Fact]
    public void One_product_code_is_put_to_Windows_once_however_many_files_declare_it()
    {
        // A folder holding six cached packages of one program declares one product
        // code six times. The cache is what keeps the pass proportional to the
        // number of PRODUCTS rather than to the number of files, and it must not
        // change any verdict: all three files here get the same answer.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\v1.msi", ProductA);
        identities.Declares(@"C:\Windows\Installer\v2.msi", ProductA);
        identities.Declares(@"C:\Windows\Installer\v3.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);

        var outcomes = ScriptedCheck(msi, identities).Screen(new[]
        {
            Package(@"C:\Windows\Installer\v1.msi"),
            Package(@"C:\Windows\Installer\v2.msi"),
            Package(@"C:\Windows\Installer\v3.msi"),
        }, [], []).Outcomes;

        Assert.All(outcomes, o => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, o));
        Assert.Equal(new[] { ProductA }, msi.Asked);
        // Every file is still opened: two packages declaring one code is the
        // ordinary case, and the only way to know a file declares that code is to
        // read it.
        Assert.Equal(3, identities.Reads.Count);
    }

    /// <summary>
    /// Every fixture below with a copy beside an installation, screened once to list the
    /// key reads it makes and then once per read with the scan cancelled at that read.
    /// Nothing in the check turns an exception from a key read into anything, so a cancel
    /// there must leave the screen as that same exception: no verdict comes back, and nothing
    /// reaches the refusal record or the crash log on the way out. The reads come from the
    /// methods that read a key's values or subkeys for an installation the API lists, three of them
    /// reached only through an installation that records no cached package; the one for a key
    /// it does not list, InstallPropertiesOf, is DeclaredProductCheckUnlistedKeyTests'. A patch
    /// copy is decided through Windows Installer's own answers and reads no key, as the patch
    /// tests further down assert, so none is screened here.
    /// </summary>
    [Fact]
    public void A_scan_cancelled_at_any_registry_read_stops_as_a_cancel_and_records_nothing()
    {
        var scenarios = new (string Name, Func<(ScriptedPackageIdentities, ScriptedMsiProducts, ScriptedFileIdentities, MockFileSystem, ListedInstallation[])> Make, IRunningAccount? Account)[]
        {
            ("beside the recorded package", () => NoneListed(ACopyBesideTheRecordedPackage()), null),
            ("beside a recorded package naming nothing", () => NoneListed(ACopyBesideARecordedPackageThatNamesNothing()), null),
            ("beside a per-user installation", () => NoneListed(ACopyBesideAPerUserUnmanagedInstallation()), new Account(UserSid)),
            ("installed from drive E, by its list", () => NoneListed(ACopyInstalledFromDriveE("list", SetupName)), null),
            ("installed from drive E, by its install source", () => NoneListed(ACopyInstalledFromDriveE("install source", SetupName)), null),
            ("installed from drive E, by the source used last", () => NoneListed(ACopyInstalledFromDriveE("used last", SetupName)), null),
            ("with a media source used last", () => NoneListed(WithAnotherFileUsedLast(ACopyWithAMediaSourceUsedLast(OtherFolder))), null),
            ("with the source used last", () => NoneListed(WithAnotherFileUsedLast(ACopyWithTheSourceUsedLast(OtherFolder))), null),
            ("beside an installation with no cached package", () => ACopyBesideAnInstallationWithNoCachedPackage(), TheOwner),
            ("beside Office's feature registration", () => ACopyBesideOfficesFeatureRegistration(), TheOwner),
            ("beside a registration with no source list and a package code", () =>
            {
                var f = ACopyBesideOfficesFeatureRegistration();
                RecordsAPackageCode(f.Msi, OfficeFeatures);
                return f;
            }, TheOwner),
        };
        var reached = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var (name, make, account) in scenarios)
        {
            var dry = make();
            dry.Item2.Registry.TracksCallers();
            ScreenWith(dry, account, CancellationToken.None, (_, _) => { });
            Assert.True(dry.Item2.Registry.Reads.Count > 0, $"{name}: the screen read no key.");
            reached.UnionWith(dry.Item2.Registry.Callers);

            for (var read = 0; read < dry.Item2.Registry.Reads.Count; read++)
            {
                var f = make();
                using var cts = new CancellationTokenSource();
                f.Item2.Registry.CancelsAtRead(read, cts);
                var refusals = new List<string>();
                using var crashLog = TestCrashLog.OwnFolder();

                var thrown = Record.Exception(() =>
                    ScreenWith(f, account, cts.Token, (_, what) => refusals.Add(what)));

                var at = $"{name}, read {read} ({f.Item2.Registry.Reads[read]} by {f.Item2.Registry.Callers[read]})";
                Assert.True(thrown is not null && ReferenceEquals(thrown, f.Item2.Registry.Thrown),
                    $"{at}: not the read's own cancel: {thrown?.ToString() ?? "nothing thrown"}");
                Assert.True(refusals.Count == 0, $"{at}: refusals recorded: {string.Join(", ", refusals)}");
                Assert.True(TestCrashLog.Text().Length == 0, $"{at}: the crash log was written: {TestCrashLog.Text()}");
            }
        }

        Assert.Equal(
            ["AddInstallSource", "AsksAndFindsNoPackage", "NamesNothing", "NothingCanHaveChangedItsProductCode",
                "RegistryRecordsNoCachedPackage", "ValuesOf"],
            reached.Where(m => m != "(not the check)").ToArray());
    }

    /// <summary>
    /// <paramref name="f"/> with the package in the folder used last, OtherPackage, opening as
    /// a file other than the copy, so the copy is let through.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi, ScriptedFileIdentities Files, MockFileSystem Disk) WithAnotherFileUsedLast(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi, ScriptedFileIdentities Files, MockFileSystem Disk) f)
    {
        f.Files.Opens(OtherPackage, 9);
        return f;
    }

    private static void ScreenWith(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi, ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        IRunningAccount? account, CancellationToken token, Action<Exception, string> recordRefusal) =>
        _ = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, account)
            .Screen([Package(Candidate)], f.Listed, [], token, recordRefusal, InInstallerFolder).Outcomes;

    private static (ScriptedPackageIdentities, ScriptedMsiProducts, ScriptedFileIdentities, MockFileSystem, ListedInstallation[]) NoneListed(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi, ScriptedFileIdentities Files, MockFileSystem Disk) f) =>
        (f.Packages, f.Msi, f.Files, f.Disk, []);

    [Fact]
    public void A_cancelled_scan_stops_the_pass()
    {
        // The pass opens a database per candidate, so on a folder of any size it
        // is the part of a scan a user is most likely to cancel during.
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        Assert.Throws<OperationCanceledException>(() =>
            ScriptedCheck(new ScriptedMsiProducts(), new ScriptedPackageIdentities())
                .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], [], cts.Token).Outcomes);
    }

    // ---- An installed product whose recorded package is another file ----
    //
    // Windows Installer opens a product's cached package through the LocalPackage
    // value each installation records. A copy in the folder that no such value names,
    // and that no source reaches, is let through, and only when EVERY installation's
    // recorded package is present and is another file. Each test after the first is
    // one way an installation's package can fail to be seen, and every one of them
    // keeps the file. The sources have their own tests further down.

    private const string Candidate = @"C:\Windows\Installer\a.msi";
    private const string Recorded = @"C:\Windows\Installer\b.msi";
    private const string UserSid = "S-1-5-21-9-9-9-1001";
    private const string OtherUserSid = "S-1-5-21-9-9-9-1002";
    private const string InstallerFolder = @"C:\Windows\Installer";
    private const string SetupFolder = @"D:\Setup\";
    private const string SetupName = "setup.msi";
    private const string SetupPackage = @"D:\Setup\setup.msi";

    /// <summary>
    /// The scan's answer to whether a path names a file directly in the Installer
    /// folder, on the spelling alone, which is all a scripted path has.
    /// </summary>
    private static bool? InInstallerFolder(string path) =>
        path.StartsWith(InstallerFolder + @"\", StringComparison.OrdinalIgnoreCase)
        && path.IndexOf('\\', InstallerFolder.Length + 1) < 0;

    /// <summary>
    /// Product A installed once per machine, recording <see cref="Recorded"/>, with
    /// both files on disk as two different files that both declare product A, and
    /// installed from <see cref="SetupPackage"/>, which is no longer there. Each test
    /// changes one thing.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyBesideTheRecordedPackage()
    {
        var packages = new ScriptedPackageIdentities();
        packages.Declares(Candidate, ProductA);
        packages.Declares(Recorded, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, Recorded);
        msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder);

        var files = new ScriptedFileIdentities();
        files.Opens(Candidate, 1);
        files.Opens(Recorded, 2);
        files.Answers(SetupPackage, FileIdentityRead.NamesNothing);

        var disk = new MockFileSystem();
        disk.AddFile(Candidate, new MockFileData(new byte[100]));
        disk.AddFile(Recorded, new MockFileData(new byte[100]));

        RecordsAPackageCode(msi, packages, ProductA, Recorded, Candidate);
        return (packages, msi, files, disk);
    }

    /// <summary>The package code <see cref="RecordsAPackageCode(ScriptedMsiProducts, ScriptedPackageIdentities, string, string, string[])"/> gives an installation of <paramref name="productCode"/>.</summary>
    private static string PackageCodeOfTheFixture(string productCode) => "{C0DE" + productCode.Substring(5);

    /// <summary>
    /// The per-machine installation of <paramref name="productCode"/> records a package code, through
    /// the API and in its product key alike (<see cref="PackageCodeOfTheFixture"/>), which its cached
    /// package <paramref name="cached"/> carries, and so does each of <paramref name="copies"/>, copies
    /// of that package. Where the installation's sources do not settle, a copy carrying it is kept for
    /// what refused them, the cause a keeping test is named for.
    /// </summary>
    private static void RecordsAPackageCode(
        ScriptedMsiProducts msi, ScriptedPackageIdentities packages, string productCode, string cached,
        params string[] copies) =>
        RecordsAPackageCode(msi, packages, productCode, cached, null, MsiInstallContext.Machine, copies);

    /// <summary>
    /// <see cref="RecordsAPackageCode(ScriptedMsiProducts, ScriptedPackageIdentities, string, string, string[])"/>
    /// for the installation of <paramref name="productCode"/> in the account and context given.
    /// </summary>
    private static void RecordsAPackageCode(
        ScriptedMsiProducts msi, ScriptedPackageIdentities packages, string productCode, string cached,
        string? sid, MsiInstallContext context, params string[] copies)
    {
        var packageCode = PackageCodeOfTheFixture(productCode);
        msi.PackageCodeAnswers(productCode, sid, context, MsiError.Success, packageCode);
        packages.CarriesPackageCode(cached, packageCode);
        foreach (var copy in copies) packages.CarriesPackageCode(copy, packageCode);
    }

    private static DeclaredProductOutcome ScreenTheCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        Func<string, bool?>? namesAFileInInstallerFolder = null,
        IReadOnlyList<ListedInstallation>? installations = null,
        IRunningAccount? runningAccount = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, runningAccount)
            .Screen(new[] { Package(Candidate) }, installations ?? [], [], default, null,
                namesAFileInInstallerFolder ?? InInstallerFolder).Outcomes[0];

    /// <summary>
    /// Screens the copy as <see cref="ScreenTheCopy"/> does and asserts it is kept as
    /// <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/> for <paramref name="cause"/>.
    /// </summary>
    private static void AssertKeptFor(
        DeclaredProductInstalledCause cause,
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        Func<string, bool?>? namesAFileInInstallerFolder = null,
        IReadOnlyList<ListedInstallation>? installations = null,
        IRunningAccount? runningAccount = null)
    {
        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, runningAccount)
            .Screen(new[] { Package(Candidate) }, installations ?? [], [], default, null,
                namesAFileInInstallerFolder ?? InInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, cause),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    /// <summary>
    /// Sets Windows to follow a symbolic link reached through a network path, so that a source
    /// in a form not compared refuses.
    /// </summary>
    private static void FollowsRemoteLinks(ScriptedMsiProducts msi) =>
        msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
            ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

    /// <summary>A second copy of product A under <see cref="SetupName"/>, the name its sources give its package.</summary>
    private const string NamedAsThePackage = @"C:\Windows\Installer\setup.msi";

    /// <summary>
    /// For <paramref name="f"/> holding a source in a form not compared: beside
    /// <see cref="NamedAsThePackage"/>, the copy is let through and the one named as the package is
    /// kept by name. While Windows follows a symbolic link reached through a network path, both
    /// are kept for <paramref name="cause"/>.
    /// </summary>
    private static void AssertHeldByNameFor(
        DeclaredProductInstalledCause cause,
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        IRunningAccount? runningAccount = null,
        IReadOnlyList<ListedInstallation>? installations = null)
    {
        f.Packages.Declares(NamedAsThePackage, ProductA);
        f.Packages.CarriesPackageCode(NamedAsThePackage, PackageCodeOfTheFixture(ProductA));
        f.Files.Opens(NamedAsThePackage, 9);
        f.Disk.AddFile(NamedAsThePackage, new MockFileData(new byte[100]));

        DeclaredProductScreening Screen() =>
            ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, runningAccount)
                .Screen(new[] { Package(Candidate), Package(NamedAsThePackage) }, installations ?? [], [],
                    default, null, InInstallerFolder);

        var byName = Screen();
        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            byName.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, byName.InstalledCauses);

        FollowsRemoteLinks(f.Msi);
        var followed = Screen();
        Assert.Equal(new[] { cause, cause }, followed.InstalledCauses);
    }

    [Fact]
    public void Every_verdict_but_installed_has_no_cause()
    {
        // One screen gives the copy beside the recorded package its let-through verdict, a copy
        // declaring a product that is not installed its own, a copy that declares nothing and a
        // patch that declares nothing theirs, and a copy that opens as the recorded package
        // the one verdict with a cause.
        const string NotInstalledCopy = @"C:\Windows\Installer\b2.msi";
        const string Unreadable = @"C:\Windows\Installer\c3.msi";
        const string UnreadablePatch = @"C:\Windows\Installer\d4.msp";
        const string RecordedAgain = @"C:\Windows\Installer\A~1.MSI";
        var f = ACopyBesideTheRecordedPackage();
        f.Packages.Declares(NotInstalledCopy, ProductB);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        f.Packages.YieldsNothing(Unreadable);
        f.Packages.YieldsNothing(UnreadablePatch);
        f.Packages.Declares(RecordedAgain, ProductA);
        f.Files.Opens(RecordedAgain, 2);
        f.Disk.AddFile(RecordedAgain, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(
                [Package(Candidate), Package(NotInstalledCopy), Package(Unreadable), Patch(UnreadablePatch),
                    Package(RecordedAgain)],
                [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[]
            {
                DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
                DeclaredProductOutcome.DeclaredProductNotInstalled,
                DeclaredProductOutcome.Unestablished,
                DeclaredProductOutcome.DeclaredPatchUnestablished,
                DeclaredProductOutcome.DeclaredProductInstalled,
            },
            screening.Outcomes);
        Assert.Equal(
            new[]
            {
                DeclaredProductInstalledCause.None,
                DeclaredProductInstalledCause.None,
                DeclaredProductInstalledCause.None,
                DeclaredProductInstalledCause.None,
                DeclaredProductInstalledCause.IsItsCachedPackage,
            },
            screening.InstalledCauses);
    }

    [Fact]
    public void A_copy_beside_the_package_its_installed_product_records_is_let_through()
    {
        var f = ACopyBesideTheRecordedPackage();

        var outcome = ScreenTheCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
        // Both files were identified, which is what the verdict rests on.
        Assert.Contains(Recorded, f.Files.Reads);
        Assert.Contains(Candidate, f.Files.Reads);
    }

    /// <summary>The key S-1-5-18's own per-user-unmanaged source list of product A is held in.</summary>
    private static readonly string SystemsOwnListOfA = ScriptedSourceListRegistry.InHive(
        DirectoryGuard.SystemSid, @"Software\Microsoft\Installer\Products\11111111111111111111111111111111\SourceList");

    /// <summary>The key S-1-5-18's own per-user-managed source list of product A is held in.</summary>
    private const string SystemsOwnManagedListOfA =
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\S-1-5-18\Installer\Products\11111111111111111111111111111111\SourceList";

    [Theory]
    [InlineData(MsiInstallContext.UserUnmanaged)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void A_copy_the_systems_own_per_user_installation_of_a_product_installed_per_machine_has_as_its_source_is_kept(
        MsiInstallContext context)
    {
        // S-1-5-18 installed product A per user from this copy in the Installer folder, and an
        // administrator then installed it per machine from the setup folder. The per-machine
        // installation's cached package and sources are other files, and the per-user installation
        // opens this copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, DirectoryGuard.SystemSid, context, "a.msi", InstallerFolder + @"\");

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_copy_is_let_through_where_the_systems_own_per_user_installation_has_its_source_elsewhere()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, DirectoryGuard.SystemSid, MsiInstallContext.UserUnmanaged, "other.msi", SetupFolder);
        f.Files.Answers(SetupFolder + "other.msi", FileIdentityRead.NamesNothing);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(SystemsOwnListOfA, f.Msi.Registry.Reads);
        Assert.Contains(SetupFolder + "other.msi", f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_let_through_where_the_system_has_no_per_user_installation_of_the_product()
    {
        var f = ACopyBesideTheRecordedPackage();

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(SystemsOwnListOfA, f.Msi.Registry.Reads);
    }

    [Fact]
    public void Every_copy_is_kept_where_the_systems_own_per_user_source_list_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(SystemsOwnListOfA, RegistryKeyPresence.Unreadable);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void Every_copy_is_kept_where_the_systems_hive_is_not_loaded()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.HiveIs(DirectoryGuard.SystemSid, RegistryKeyPresence.Absent);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void Every_copy_is_kept_where_the_systems_own_per_user_source_list_names_a_variable()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(SystemsOwnListOfA,
            new RegistryValue(MsiInstallProperty.PackageName, RegistryValueKind.String, "a.msi"));
        f.Msi.Registry.Holds(SystemsOwnListOfA + @"\Net",
            new RegistryValue("1", RegistryValueKind.ExpandString, @"%SystemRoot%\Installer\"));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    [Fact]
    public void A_copy_is_let_through_when_every_installation_records_another_present_package()
    {
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
        f.Packages.Declares(UsersPackage, ProductA);
        f.Files.Opens(UsersPackage, 3);
        f.Disk.AddFile(UsersPackage, new MockFileData(new byte[100]));

        var outcome = ScreenTheCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Equal(2, f.Msi.PackageReads.Count);
        Assert.Equal(2, f.Msi.SourceListWalks.Count);
    }

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> with a second installation of product A, per
    /// user and unmanaged in <see cref="UserSid"/>'s account, recording another present package
    /// declaring the product, and with a source list pointing only at a folder holding no package.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyBesideAPerUserUnmanagedInstallation()
    {
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserUnmanaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserUnmanaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserUnmanaged, SetupName, SetupFolder);
        f.Packages.Declares(UsersPackage, ProductA);
        f.Files.Opens(UsersPackage, 3);
        f.Disk.AddFile(UsersPackage, new MockFileData(new byte[100]));
        RecordsAPackageCode(f.Msi, f.Packages, ProductA, UsersPackage, UserSid, MsiInstallContext.UserUnmanaged);
        return f;
    }

    /// <summary>
    /// The <c>SourceList</c> key of product A per user and unmanaged, in <see cref="UserSid"/>'s
    /// own hive, as the scripted registry spells it.
    /// </summary>
    private static readonly string UsersSourceList = ScriptedSourceListRegistry.InHive(
        UserSid, @"Software\Microsoft\Installer\Products\11111111111111111111111111111111\SourceList");

    [Fact]
    public void A_copy_is_let_through_beside_a_per_user_unmanaged_installation_of_the_running_account()
    {
        // The copy that is let through above, with the second installation per user and
        // unmanaged in the account the check runs as. Its list is read through the API and from
        // the SourceList key in that account's own hive, and every package it names is seen.
        var f = ACopyBesideAPerUserUnmanagedInstallation();

        var outcome = ScreenTheCopy(f, runningAccount: new Account(UserSid));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        var both = new[]
        {
            (ProductA, (string?)null, MsiInstallContext.Machine),
            (ProductA, (string?)UserSid, MsiInstallContext.UserUnmanaged),
        };
        Assert.Equal(both, f.Msi.PackageNameReads);
        Assert.Equal(both, f.Msi.SourceListWalks);
        Assert.Contains(UsersSourceList, f.Msi.Registry.Reads);
        Assert.Contains(UsersSourceList + @"\Net", f.Msi.Registry.Reads);
        Assert.Contains(UsersSourceList + @"\URL", f.Msi.Registry.Reads);
        Assert.Contains(UsersSourceList + @"\Media", f.Msi.Registry.Reads);
    }

    [Theory]
    [InlineData(OtherUserSid)]
    [InlineData(null)]
    public void A_copy_is_kept_beside_another_accounts_per_user_unmanaged_installation_whatever_its_source_list_holds(
        string? runningAs)
    {
        // The same installation, with the check running as another account, as it does under
        // elevation with another administrator's credentials, or knowing no account. That list
        // is not read, so the package the installation opens cannot be ruled out and this copy
        // is kept.
        var f = ACopyBesideAPerUserUnmanagedInstallation();

        AssertKeptFor(DeclaredProductInstalledCause.SourcesPerUserUnmanaged, f,
            runningAccount: runningAs is null ? null : new Account(runningAs));
        // The machine's list was read and the user's was not, through the API or the registry.
        var machineOnly = new[] { (ProductA, (string?)null, MsiInstallContext.Machine) };
        Assert.Equal(machineOnly, f.Msi.PackageNameReads);
        Assert.Equal(machineOnly, f.Msi.SourceListWalks);
        Assert.DoesNotContain(f.Msi.Registry.Reads,
            read => read.StartsWith("HKEY_USERS", StringComparison.Ordinal)
                && !read.StartsWith(ScriptedSourceListRegistry.InHive(DirectoryGuard.SystemSid, string.Empty), StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent, DeclaredProductInstalledCause.SourcesRegistryDiffers)]
    [InlineData(RegistryKeyPresence.Unreadable, DeclaredProductInstalledCause.SourcesWouldNotRead)]
    public void A_copy_is_kept_when_the_running_accounts_own_hive_does_not_hold_its_source_list(
        RegistryKeyPresence presence, DeclaredProductInstalledCause cause)
    {
        // The API answers the list, and the account's own hive has no key there, as a hive that
        // is not loaded reads, or will not read.
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        f.Msi.Registry.Answers(UsersSourceList, presence);

        AssertKeptFor(cause, f, runningAccount: new Account(UserSid));
    }

    [Fact]
    public void A_copy_is_compared_with_a_folder_the_running_accounts_own_hive_holds_on_its_source_list()
    {
        // The account's key holds a folder the API does not return, and the package there is
        // the copy kept beside the candidate.
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        f.Msi.Registry.Holds(UsersSourceList + @"\Net", ExpandSz("1", @"E:\Elsewhere\"));

        AssertLetThroughBesideAKeptCopy(f, @"E:\Elsewhere\setup.msi", runningAccount: new Account(UserSid));
    }

    [Fact]
    public void A_copy_is_let_through_when_the_running_accounts_own_source_list_holds_a_web_address()
    {
        // The list is judged as any other is once it is read, and a web address on it is not
        // compared.
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        f.Msi.RecordsUrls(ProductA, isPatch: false, UserSid, MsiInstallContext.UserUnmanaged, "https://example.com/setup/");

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            ScreenTheCopy(f, runningAccount: new Account(UserSid)));
    }

    // ---- The running account's own per-user source lists, counted for the report ----

    /// <summary>
    /// Screens the copy beside <paramref name="f"/>'s installations as the account
    /// <paramref name="runningAs"/>, handing the screen <paramref name="installations"/>.
    /// </summary>
    private static DeclaredProductScreening ScreenAs(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        string? runningAs,
        IReadOnlyList<ListedInstallation>? installations = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry,
                runningAs is null ? null : new Account(runningAs))
            .Screen(new[] { Package(Candidate) }, installations ?? [], [], default, null, InInstallerFolder);

    [Fact]
    public void The_running_accounts_own_list_read_with_every_package_seen_is_counted_as_read()
    {
        var screening = ScreenAs(ACopyBesideAPerUserUnmanagedInstallation(), UserSid);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Equal(new OwnPerUserSourceLists(Read: 1, Kept: 0), screening.OwnPerUserLists);
    }

    [Fact]
    public void The_running_accounts_own_list_that_keeps_the_copy_is_counted_as_kept()
    {
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        FollowsRemoteLinks(f.Msi);
        f.Msi.RecordsUrls(ProductA, isPatch: false, UserSid, MsiInstallContext.UserUnmanaged, "file:///D:/Other/");

        var screening = ScreenAs(f, UserSid);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[0]);
        Assert.Equal(new OwnPerUserSourceLists(Read: 0, Kept: 1), screening.OwnPerUserLists);
    }

    [Theory]
    [InlineData(OtherUserSid)]
    [InlineData(null)]
    public void Another_accounts_list_is_counted_neither_way(string? runningAs)
    {
        var screening = ScreenAs(ACopyBesideAPerUserUnmanagedInstallation(), runningAs);

        Assert.Equal(OwnPerUserSourceLists.None, screening.OwnPerUserLists);
    }

    [Fact]
    public void A_per_machine_list_is_counted_neither_way()
    {
        var screening = ScreenAs(ACopyBesideTheRecordedPackage(), UserSid);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Equal(OwnPerUserSourceLists.None, screening.OwnPerUserLists);
    }

    [Fact]
    public void The_running_accounts_own_list_read_twice_in_a_pass_is_counted_once()
    {
        // Listed as not ruled out as a second copy, so its sources are read for product A's
        // answer and again as a second copy's.
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        var listed = new[]
        {
            new ListedInstallation(ProductA, null, (int)MsiInstallContext.Machine, SecondCopyNotRuledOut: false),
            new ListedInstallation(ProductA, UserSid, (int)MsiInstallContext.UserUnmanaged, SecondCopyNotRuledOut: true),
        };

        var screening = ScreenAs(f, UserSid, listed);

        Assert.Equal(2, f.Msi.SourceListWalks.Count(walk => walk.Context == MsiInstallContext.UserUnmanaged));
        Assert.Equal(new OwnPerUserSourceLists(Read: 1, Kept: 0), screening.OwnPerUserLists);
    }

    [Fact]
    public void A_copy_is_kept_when_the_running_accounts_own_source_list_holds_a_url_that_is_no_web_address()
    {
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        f.Msi.RecordsUrls(ProductA, isPatch: false, UserSid, MsiInstallContext.UserUnmanaged, "file:///D:/Other/");

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormUrl, f, runningAccount: new Account(UserSid));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_copy_is_kept_beside_a_per_user_unmanaged_installation_recording_no_package_for_what_its_key_holds(
        bool keyHoldsOne)
    {
        // The copy that is let through above, with the second installation per user and
        // unmanaged and recording no cached package. Its InstallProperties key is read first,
        // and its source list, in that context, is not read at all.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserUnmanaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserUnmanaged, string.Empty);
        var usersProperties = InstallPropertiesKey("11111111111111111111111111111111", UserSid);
        if (keyHoldsOne) PropertiesShow(f.Msi.Registry, usersProperties, PropertiesFault.HoldsACachedPackage);
        else f.Msi.Registry.Holds(usersProperties);

        AssertKeptFor(
            keyHoldsOne
                ? DeclaredProductInstalledCause.NoneRecordedRegistryDisagrees
                : DeclaredProductInstalledCause.SourcesPerUserUnmanaged,
            f);
    }

    [Fact]
    public void A_copy_is_kept_when_one_installation_records_no_package_and_its_sources_cannot_be_ruled_out()
    {
        // The per-machine installation records another file; the per-user one records
        // nothing and its package name will not read, so the package that installation
        // opens cannot be seen and this copy could be it.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, "");
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.AccessDenied);
        f.Msi.Registry.Holds(InstallPropertiesKey("11111111111111111111111111111111", UserSid));
        f.Msi.PackageNameAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_let_through_when_one_installation_records_no_package_and_its_sources_name_another_file()
    {
        // The must-miss half of the test above: the per-user installation's sources name a
        // package that is no longer there, which is all it can open.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, "");
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.AccessDenied);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    /// <summary>
    /// Product A's only installation records no package: an empty value, or ERROR_UNKNOWN_PROPERTY,
    /// a record that never carried the value, which reads as an empty value rather than a failure.
    /// </summary>
    private static void RecordsNoPackage(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        uint answer)
    {
        if (answer == MsiError.Success) f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, "");
        else f.Msi.PackageReadAnswers(ProductA, null, MsiInstallContext.Machine, answer);
    }

    [Theory]
    [InlineData(MsiError.Success)]
    [InlineData(MsiError.UnknownProperty)]
    public void A_copy_is_let_through_when_the_only_installation_records_no_package_and_its_sources_name_another_file(
        uint answer)
    {
        // An installation recording no package opens what its sources name, here a package
        // that is no longer there.
        var f = ACopyBesideTheRecordedPackage();
        RecordsNoPackage(f, answer);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Theory]
    [InlineData(MsiError.Success)]
    [InlineData(MsiError.UnknownProperty)]
    public void A_copy_is_kept_when_the_only_installation_records_no_package_and_its_sources_cannot_be_ruled_out(
        uint answer)
    {
        var f = ACopyBesideTheRecordedPackage();
        RecordsNoPackage(f, answer);
        f.Msi.SourceListAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.PackageReadAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.PathUnreadable, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_is_not_on_disk_and_its_path_still_identifies()
    {
        // The file is not there and the identity fake still answers for the recorded path, so
        // nothing shows that the path names nothing.
        var f = ACopyBesideTheRecordedPackage();
        f.Disk.RemoveFile(Recorded);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
    }

    // ---- An installed product whose recorded package names nothing ----
    //
    // Windows Installer cannot open a cached package that is not there, so the
    // installation opens what its sources name. A copy could still be the missing package,
    // and the package code the installation records says which package that is: a copy
    // carrying it, or whose own does not read, is kept,
    // and a copy carrying another goes on to be compared with everything else. The
    // fixture lets the copy through; each keeping test changes one thing.

    private const string MissingPackageCode = "{B8DCB621-9BA2-4A82-8656-2E865819D497}";
    private const string AnotherPackageCode = "{0F1E2D3C-4B5A-6978-8796-A5B4C3D2E1F0}";

    /// <summary>
    /// <see cref="MissingPackageCode"/> as Windows Installer writes it in a product's key:
    /// each of the first three fields backwards, and the last eight bytes as swapped pairs.
    /// </summary>
    private const string MissingPackageCodePacked = "126BCD8B2AB928A46865E26885914D79";

    /// <summary>The product key product A is published under per machine.</summary>
    private static readonly string ProductAPublishedKey =
        @"SOFTWARE\Classes\Installer\Products\" + ScriptedMsiProducts.PackedForTheFake(ProductA);

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> with the recorded package gone, the identity
    /// read answering that its path names nothing, the installation recording
    /// <see cref="MissingPackageCode"/>, which its product key holds as well, and the copy
    /// carrying <see cref="AnotherPackageCode"/>.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyBesideARecordedPackageThatNamesNothing()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Disk.RemoveFile(Recorded);
        f.Files.Answers(Recorded, FileIdentityRead.NamesNothing);
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.Success, MissingPackageCode);
        CarriesPackageCode(f.Packages, Candidate, AnotherPackageCode);
        return f;
    }

    private static void CarriesPackageCode(ScriptedPackageIdentities packages, string path, string? packageCode) =>
        packages.CarriesPackageCode(path, packageCode);

    [Fact]
    public void A_copy_carrying_another_package_code_than_a_missing_recorded_package_is_let_through()
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();

        var outcome = ScreenTheCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
        // The package code was read both ways, and the installation's sources were read.
        Assert.Contains((MsiInstallProperty.PackageCode, ProductA, (string?)null, MsiInstallContext.Machine), f.Msi.RecordReads);
        Assert.Contains(ProductAPublishedKey, f.Msi.Registry.Reads);
        Assert.Contains(SetupPackage, f.Files.Reads);
        // It carries a package code, so whether it has a Revision Number is not asked.
        Assert.Empty(f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_copy_carrying_the_package_code_of_a_missing_recorded_package_is_kept()
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);

        AssertKeptFor(DeclaredProductInstalledCause.MissingSpareIsIt, f);
        Assert.Empty(f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_copy_is_kept_beside_a_missing_recorded_package_when_its_own_package_code_does_not_read()
    {
        // The copy is not shown to have no Revision Number, and that was asked.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        CarriesPackageCode(f.Packages, Candidate, null);

        AssertKeptFor(DeclaredProductInstalledCause.MissingSparePackageCodeUnread, f);
        Assert.Equal([Candidate], f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_recorded_package_code_in_lower_case_is_the_same_code_as_the_copy_s()
    {
        // The API's answer is compared in the braced upper-case form the reader gives the
        // copy's code in, so a lower-case answer naming the same code keeps the copy.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.Success,
            MissingPackageCode.ToLowerInvariant());
        f.Msi.Registry.Holds(ProductAPublishedKey, new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, MissingPackageCodePacked));
        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);

        AssertKeptFor(DeclaredProductInstalledCause.MissingSpareIsIt, f);
    }

    [Fact]
    public void Every_copy_is_kept_when_the_recorded_package_names_a_file_that_is_not_there_and_will_not_identify()
    {
        // Not there by File.Exists, and the identity read does not answer that the path
        // names nothing, so nothing shows Windows Installer cannot open a package there.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Files.Answers(Recorded, FileIdentityRead.OpenRefused);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
        Assert.DoesNotContain(ProductAPublishedKey, f.Msi.Registry.Reads);
    }

    [Fact]
    public void Every_copy_is_kept_beside_a_missing_recorded_package_whose_package_code_will_not_read()
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.MissingPackageCodeUnread, f);
    }

    [Theory]
    [InlineData(MsiError.Success, "")]
    [InlineData(MsiError.UnknownProperty, "")]
    [InlineData(MsiError.Success, "not-a-guid")]
    [InlineData(MsiError.Success, "B8DCB621-9BA2-4A82-8656-2E865819D497")]
    public void Every_copy_is_kept_beside_a_missing_recorded_package_whose_package_code_reads_as_no_GUID(
        uint answer, string value)
    {
        // ERROR_UNKNOWN_PROPERTY reads as an empty value rather than a failure, and an empty
        // value names no package.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, answer, value);
        f.Msi.Registry.Holds(ProductAPublishedKey, new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, ScriptedMsiProducts.PackedForTheFake(MissingPackageCode)));

        AssertKeptFor(DeclaredProductInstalledCause.MissingPackageCodeUnread, f);
    }

    [Fact]
    public void The_product_key_s_package_code_is_read_in_the_packed_form_Windows_Installer_writes()
    {
        // The key holds the text as written on a real PC, not the fake's own packing of it,
        // so a packing the wrong way round fails here.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Holds(ProductAPublishedKey, new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, MissingPackageCodePacked));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));

        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);
        AssertKeptFor(DeclaredProductInstalledCause.MissingSpareIsIt, f);
    }

    [Fact]
    public void Every_copy_is_kept_when_the_product_key_holds_another_package_code_than_the_API_answers()
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Holds(ProductAPublishedKey, new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, ScriptedMsiProducts.PackedForTheFake(AnotherPackageCode)));

        AssertKeptFor(DeclaredProductInstalledCause.MissingPackageCodeUnread, f);
    }

    public static TheoryData<RegistryValue[]> ProductKeysNotHoldingOnePackageCode => new()
    {
        Array.Empty<RegistryValue>(),
        new[] { new RegistryValue(MsiInstallProperty.PackageCode, RegistryValueKind.ExpandString,
            ScriptedMsiProducts.PackedForTheFake(MissingPackageCode)) },
        new[]
        {
            new RegistryValue(MsiInstallProperty.PackageCode, RegistryValueKind.String,
                ScriptedMsiProducts.PackedForTheFake(MissingPackageCode)),
            new RegistryValue("packagecode", RegistryValueKind.String, ScriptedMsiProducts.PackedForTheFake(MissingPackageCode)),
        },
        new[] { new RegistryValue(MsiInstallProperty.PackageCode, RegistryValueKind.String, "not packed") },
    };

    [Theory]
    [MemberData(nameof(ProductKeysNotHoldingOnePackageCode))]
    public void Every_copy_is_kept_when_the_product_key_does_not_hold_the_package_code_once_as_a_REG_SZ(
        RegistryValue[] values)
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Holds(ProductAPublishedKey, values);

        AssertKeptFor(DeclaredProductInstalledCause.MissingPackageCodeUnread, f);
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public void Every_copy_is_kept_when_the_product_key_is_not_read(RegistryKeyPresence presence)
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Answers(ProductAPublishedKey, presence);

        AssertKeptFor(DeclaredProductInstalledCause.MissingPackageCodeUnread, f);
    }

    [Fact]
    public void Every_copy_is_kept_beside_a_missing_recorded_package_whose_sources_cannot_be_ruled_out()
    {
        // The package codes differ, and the installation's source list will not read, so
        // the package it opens from its sources could be this copy.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.SourceListAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_carrying_another_package_code_than_a_missing_recorded_package_is_kept_where_a_source_opens_as_it()
    {
        // The package codes differ, and the installation's source in the Installer folder is
        // this very copy, which Windows Installer opens from there.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "a.msi", InstallerFolder + @"\");

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_copy_with_no_revision_number_is_kept_beside_a_missing_recorded_package_where_a_source_opens_as_it()
    {
        // It carries no package code, so it is not the missing package, and the installation's
        // source in the Installer folder is this very copy, which keeps it.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        CarriesPackageCode(f.Packages, Candidate, null);
        f.Packages.HasNoRevisionNumber(Candidate);
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "a.msi", InstallerFolder + @"\");

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
        Assert.Equal([Candidate], f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_copy_is_let_through_beside_a_missing_per_user_managed_package_whose_codes_read_from_its_own_key()
    {
        const string ManagedKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\" + UserSid
            + @"\Installer\Products\";
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, @"C:\Windows\Installer\c.msi");
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.Success, MissingPackageCode);
        f.Files.Answers(@"C:\Windows\Installer\c.msi", FileIdentityRead.NamesNothing);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            ScreenTheCopy(f, runningAccount: new Account(UserSid)));
        Assert.Contains(ManagedKey + ScriptedMsiProducts.PackedForTheFake(ProductA), f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_missing_per_user_managed_package_of_another_account_is_judged_by_its_codes_as_its_owners_is()
    {
        // A managed installation's package code is read from the machine's Installer\Managed
        // key whichever account the check runs as, or none, so the copy is let through as it
        // is for the owner.
        const string ManagedKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\" + UserSid
            + @"\Installer\Products\";
        foreach (var account in new IRunningAccount?[] { new Account(OtherUserSid), null })
        {
            var f = ACopyBesideARecordedPackageThatNamesNothing();
            f.Msi.Installed(ProductA,
                (null, MsiInstallContext.Machine),
                (UserSid, MsiInstallContext.UserManaged));
            f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, @"C:\Windows\Installer\c.msi");
            f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
            f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.Success, MissingPackageCode);
            f.Files.Answers(@"C:\Windows\Installer\c.msi", FileIdentityRead.NamesNothing);

            Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
                ScreenTheCopy(f, runningAccount: account));
            Assert.Contains(ManagedKey + ScriptedMsiProducts.PackedForTheFake(ProductA), f.Msi.Registry.Reads);
        }
    }

    [Fact]
    public void Every_copy_is_kept_beside_a_missing_package_of_another_accounts_per_user_unmanaged_installation()
    {
        // The check runs as no account it knows, so the per-user unmanaged installation is
        // another account's: its product key is not read, and its source list is not read either.
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserUnmanaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserUnmanaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserUnmanaged, SetupName, SetupFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserUnmanaged, MsiError.Success, MissingPackageCode);
        f.Files.Answers(UsersPackage, FileIdentityRead.NamesNothing);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
    }

    [Fact]
    public void A_missing_package_of_the_running_accounts_per_user_unmanaged_installation_is_judged_by_its_package_code()
    {
        // The same installation in the account the check runs as. Its package code is read
        // through the API and from the product's key in that account's own hive, and its sources
        // are read, so a copy carrying another package code goes on and one carrying that code is
        // kept as the missing package.
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserUnmanaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserUnmanaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserUnmanaged, SetupName, SetupFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserUnmanaged, MsiError.Success, MissingPackageCode);
        f.Files.Answers(UsersPackage, FileIdentityRead.NamesNothing);
        var owner = new Account(UserSid);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f, runningAccount: owner));
        Assert.Contains(
            ScriptedSourceListRegistry.InHive(
                UserSid, @"Software\Microsoft\Installer\Products\" + ScriptedMsiProducts.PackedForTheFake(ProductA)),
            f.Msi.Registry.Reads);
        Assert.Contains(UsersSourceList, f.Msi.Registry.Reads);

        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);
        AssertKeptFor(DeclaredProductInstalledCause.MissingSpareIsIt, f, runningAccount: owner);
    }

    [Fact]
    public void A_copy_is_kept_when_it_carries_the_package_code_of_one_of_two_missing_recorded_packages()
    {
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.Success, AnotherPackageCode);
        f.Files.Answers(UsersPackage, FileIdentityRead.NamesNothing);

        AssertKeptFor(DeclaredProductInstalledCause.MissingSpareIsIt, f, runningAccount: new Account(UserSid));
        Assert.Contains(Candidate, f.Packages.PackageCodeReads);
    }

    [Fact]
    public void A_copy_carrying_another_package_code_than_a_missing_recorded_package_is_kept_where_it_is_another_installation_s_cached_package()
    {
        // The per-user installation records this very copy as its cached package.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, Candidate);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);

        AssertKeptFor(DeclaredProductInstalledCause.IsItsCachedPackage, f);
    }

    [Fact]
    public void A_copy_carrying_the_package_code_of_a_missing_recorded_package_is_kept_beside_another_present_package()
    {
        // One installation's package is there and is another file, and the other's names
        // nothing and records the package code this copy carries.
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.Success, MissingPackageCode);
        f.Files.Answers(UsersPackage, FileIdentityRead.NamesNothing);
        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);
        var owner = new Account(UserSid);

        AssertKeptFor(DeclaredProductInstalledCause.MissingSpareIsIt, f, runningAccount: owner);

        CarriesPackageCode(f.Packages, Candidate, AnotherPackageCode);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f, runningAccount: owner));
    }

    [Fact]
    public void A_copy_carrying_the_package_code_of_a_missing_recorded_package_is_counted_as_the_present_package_it_opens_as()
    {
        // The per-machine installation records this very file under another spelling, and the
        // per-user one's package names nothing and records the package code this copy carries.
        const string ShortName = @"C:\Windows\Installer\A~1.MSI";
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, ShortName);
        f.Packages.Declares(ShortName, ProductA);
        f.Files.Opens(ShortName, 1);
        f.Disk.AddFile(ShortName, new MockFileData(new byte[100]));
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.Success, MissingPackageCode);
        f.Files.Answers(UsersPackage, FileIdentityRead.NamesNothing);
        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);

        AssertKeptFor(DeclaredProductInstalledCause.IsItsCachedPackage, f, runningAccount: new Account(UserSid));
    }

    [Fact]
    public void A_copy_carrying_the_package_code_of_a_present_recorded_package_is_decided_by_its_identity_alone()
    {
        // The package code is asked only of an installation whose recorded package names
        // nothing. Beside a present package, a copy carrying the same code is another file
        // and is let through, as before, and no package code is read.
        var f = ACopyBesideTheRecordedPackage();
        CarriesPackageCode(f.Packages, Candidate, MissingPackageCode);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.DoesNotContain(f.Msi.RecordReads, read => read.Property == MsiInstallProperty.PackageCode);
        Assert.Empty(f.Packages.PackageCodeReads);
    }

    /// <summary>
    /// <see cref="ACopyBesideARecordedPackageThatNamesNothing"/> with the installation recording
    /// <paramref name="localPackage"/> instead, which names nothing by the identity read.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ARecordedPackageNamingNothingAt(string localPackage)
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, localPackage);
        f.Files.Answers(localPackage, FileIdentityRead.NamesNothing);
        return f;
    }

    [Theory]
    [InlineData(@"%SystemRoot%\Installer\b.msi")]
    [InlineData(@"\\?\C:\Windows\Installer\b.msi")]
    [InlineData(@"\\server\share\b.msi")]
    [InlineData(@"C:b.msi")]
    [InlineData(@"Installer\b.msi")]
    public void Every_copy_is_kept_when_a_recorded_package_naming_nothing_is_not_a_plain_path_on_a_drive(string localPackage)
    {
        // Windows Installer can open a file through a variable, a prefix or a share while the
        // text read here names nothing.
        var f = ARecordedPackageNamingNothingAt(localPackage);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
        Assert.DoesNotContain(ProductAPublishedKey, f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_recorded_package_naming_nothing_on_another_local_drive_is_judged_by_its_package_code()
    {
        var f = ARecordedPackageNamingNothingAt(@"E:\Windows\Installer\b.msi");

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    /// <summary>
    /// The copy screened beside a recorded package that names nothing on drive E:, with E:
    /// answering <paramref name="kindOfE"/> and every other drive as fixed.
    /// </summary>
    private static DeclaredProductOutcome ScreenBesideARecordedPackageNamingNothingOnDriveE(DriveType kindOfE)
    {
        var f = ARecordedPackageNamingNothingAt(@"E:\Windows\Installer\b.msi");

        return new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            DriveKindOf = drive => drive.StartsWith('E') ? kindOfE : DriveType.Fixed,
        }.Screen(new[] { Package(Candidate) }, [], [], default, null, InInstallerFolder).Outcomes[0];
    }

    [Fact]
    public void A_recorded_package_naming_nothing_on_a_removable_drive_is_judged_by_its_package_code()
    {
        Assert.Equal(
            DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            ScreenBesideARecordedPackageNamingNothingOnDriveE(DriveType.Removable));
    }

    [Fact]
    public void A_recorded_package_naming_nothing_on_an_optical_drive_is_judged_by_its_package_code()
    {
        Assert.Equal(
            DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            ScreenBesideARecordedPackageNamingNothingOnDriveE(DriveType.CDRom));
    }

    [Fact]
    public void A_recorded_package_naming_nothing_on_a_RAM_disk_is_judged_by_its_package_code()
    {
        Assert.Equal(
            DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            ScreenBesideARecordedPackageNamingNothingOnDriveE(DriveType.Ram));
    }

    [Fact]
    public void A_copy_kept_beside_a_recorded_package_naming_nothing_on_a_drive_that_does_not_answer_is_counted_against_it()
    {
        var f = ARecordedPackageNamingNothingAt(@"E:\Windows\Installer\b.msi");

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            SourceFolderTimeLimit = ShortLimit,
            DriveKindOf = drive =>
            {
                if (drive.StartsWith('E')) Thread.Sleep(HeldFor);
                return DriveType.Fixed;
            },
        }.Screen(new[] { Package(Candidate) }, [], [], default, null, InInstallerFolder);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NotThereUnestablished),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([("E:", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Fact]
    public void A_recorded_package_naming_nothing_on_a_drive_already_given_up_is_not_read()
    {
        const string RecordedOnE = @"E:\Windows\Installer\b.msi";

        var (screening, reads) = ScreenedAfterEIsGivenUp(RecordedOnE, FixedDrive);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NotThereUnestablished),
            (screening.Outcomes[1], screening.InstalledCauses[1]));
        Assert.DoesNotContain(RecordedOnE, reads);
        Assert.Equal([("E:", 2)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Theory]
    [InlineData(@"\\?\E:\Windows\Installer\b.msi", DriveType.Fixed)]
    [InlineData(@"\\.\E:\Windows\Installer\b.msi", DriveType.Fixed)]
    [InlineData(@"E:\Windows\%Folder%\b.msi", DriveType.Fixed)]
    [InlineData(@"E:\Windows\Installer\b.msi", DriveType.Network)]
    [InlineData(@"E:\Windows\Installer\b.msi", DriveType.Unknown)]
    [InlineData(@"E:\Windows\Installer\b.msi", DriveType.NoRootDirectory)]
    public void A_copy_kept_for_a_recorded_package_naming_nothing_that_its_form_or_drive_kind_keeps_is_not_counted_against_a_drive_given_up(
        string recordedOnE, DriveType kindOfE)
    {
        // The path's form, or E: being a drive of another kind than local, keeps every copy of
        // product A whatever E: answers, so only product B's copy, whose check stopped at the
        // source read refused on E:, is counted there.
        var (screening, _) = ScreenedAfterEIsGivenUp(
            recordedOnE, drive => drive.StartsWith('E') ? kindOfE : DriveType.Fixed);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NotThereUnestablished),
            (screening.Outcomes[1], screening.InstalledCauses[1]));
        Assert.Equal([("E:", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Fact]
    public void Every_copy_kept_for_a_recorded_package_naming_nothing_on_a_drive_whose_kind_did_not_answer_is_counted_against_it()
    {
        // Product B's recorded package on E: is asked about first, and E:'s kind does not answer
        // within the limit, so E: is given up there. Product A's recorded package on E: is asked
        // about after it, and E: is not asked its kind again.
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        const string OtherRecorded = @"E:\Windows\Installer\b4.msi";
        var f = ARecordedPackageNamingNothingAt(@"E:\Windows\Installer\b.msi");
        f.Msi.Installed(ProductB);
        f.Msi.RecordsPackage(ProductB, null, MsiInstallContext.Machine, OtherRecorded);
        f.Files.Answers(OtherRecorded, FileIdentityRead.NamesNothing);
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Files.Opens(OtherCandidate, 3);
        f.Disk.AddFile(OtherCandidate, new MockFileData(new byte[100]));
        var kindReadsOfE = 0;

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            SourceFolderTimeLimit = ShortLimit,
            DriveKindOf = drive =>
            {
                if (!drive.StartsWith('E')) return DriveType.Fixed;
                Interlocked.Increment(ref kindReadsOfE);
                Thread.Sleep(HeldFor);
                return DriveType.Fixed;
            },
        }.Screen([Package(OtherCandidate), Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.All(
            screening.Outcomes.Zip(screening.InstalledCauses),
            verdict => Assert.Equal(
                (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NotThereUnestablished),
                verdict));
        Assert.Equal(1, kindReadsOfE);
        Assert.Equal([("E:", 2)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Fact]
    public void A_copy_kept_for_a_recorded_package_naming_nothing_on_a_local_drive_its_kind_read_takes_past_its_budget_is_counted_against_it()
    {
        // E:'s kind answers fixed at once, and the read takes E:'s reads past their budget on the
        // check's clock, so E: is given up and the recorded package there is not read.
        const string RecordedOnE = @"E:\Windows\Installer\b.msi";
        var f = ARecordedPackageNamingNothingAt(RecordedOnE);
        var clock = new SteppedClock();
        using var files = new HeldFileIdentities(f.Files);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
        {
            Clock = clock,
            SourceFolderReadBudget = TimeSpan.FromSeconds(20),
            DriveKindOf = drive =>
            {
                if (drive.StartsWith('E')) clock.Advance(TimeSpan.FromSeconds(25));
                return DriveType.Fixed;
            },
        }.Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NotThereUnestablished),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.DoesNotContain(RecordedOnE, files.Calls);
        Assert.Equal([new("E:", SourceRootGiveUpRoute.ReadsAddUp, 1)], GivenUp(screening));
    }

    /// <summary>
    /// A copy of product B and then <see cref="Candidate"/>, screened in that order. Product B's
    /// source, E:\setup\b2.msi, is held past the time limit, so E: is given up before product
    /// A's recorded package, <paramref name="recordedOnE"/>, which names nothing, is asked about.
    /// Every drive's kind is <paramref name="driveKindOf"/>'s answer. Also every path a file
    /// identity read was started for, in order.
    /// </summary>
    private static (DeclaredProductScreening Screening, string[] Reads) ScreenedAfterEIsGivenUp(
        string recordedOnE, Func<string, DriveType> driveKindOf)
    {
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        const string OtherRecorded = @"C:\Windows\Installer\b3.msi";
        const string HeldSource = @"E:\setup\b2.msi";
        var f = ARecordedPackageNamingNothingAt(recordedOnE);
        f.Msi.Installed(ProductB);
        f.Msi.RecordsPackage(ProductB, null, MsiInstallContext.Machine, OtherRecorded);
        f.Msi.RecordsSources(ProductB, null, MsiInstallContext.Machine, "b2.msi", @"E:\setup\");
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Packages.Declares(OtherRecorded, ProductB);
        f.Files.Opens(OtherCandidate, 3);
        f.Files.Opens(OtherRecorded, 4);
        f.Disk.AddFile(OtherCandidate, new MockFileData(new byte[100]));
        f.Disk.AddFile(OtherRecorded, new MockFileData(new byte[100]));
        RecordsAPackageCode(f.Msi, f.Packages, ProductB, OtherRecorded, OtherCandidate);
        using var held = new HeldFileIdentities(f.Files);
        held.Holds(HeldSource, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, held, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = driveKindOf }
            .Screen([Package(OtherCandidate), Package(Candidate)], [], [], default, null, InInstallerFolder);

        return (screening, [.. held.Calls]);
    }

    [Theory]
    [InlineData(DriveType.Network)]
    [InlineData(DriveType.Unknown)]
    [InlineData(DriveType.NoRootDirectory)]
    public void Every_copy_is_kept_when_a_recorded_package_naming_nothing_is_on_a_drive_Windows_reports_as_not_local(
        DriveType kind)
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            DriveKindOf = drive => drive.StartsWith('C') ? kind : DriveType.Fixed,
        }.Screen(new[] { Package(Candidate) }, [], [], default, null, InInstallerFolder);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NotThereUnestablished),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.DoesNotContain(ProductAPublishedKey, f.Msi.Registry.Reads);
    }

    /// <summary>The InstallSource the fixture's installation records, as its key holds it.</summary>
    private static readonly RegistryValue TheInstallSource =
        new(MsiInstallProperty.InstallSource, RegistryValueKind.String, SetupFolder);

    public static TheoryData<RegistryValue[]> InstallPropertiesNotHoldingTheRecordedPath => new()
    {
        Array.Empty<RegistryValue>(),
        new[] { new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String, @"C:\Windows\Installer\x.msi") },
        new[] { new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.ExpandString, Recorded) },
        new[] { new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String, Recorded.ToUpperInvariant()) },
        new[]
        {
            new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String, Recorded),
            new RegistryValue("ManagedLocalPackage", RegistryValueKind.String, @"C:\Windows\Installer\x.msi"),
        },
        new[]
        {
            new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String, Recorded),
            new RegistryValue("localpackage", RegistryValueKind.String, Recorded),
        },
    };

    [Theory]
    [MemberData(nameof(InstallPropertiesNotHoldingTheRecordedPath))]
    public void Every_copy_is_kept_when_the_InstallProperties_key_does_not_hold_the_recorded_path_as_the_API_answers_it(
        RegistryValue[] values)
    {
        // The key holds the installation's InstallSource as the API answers it, so the cached
        // package's values are the one thing that differs.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Holds(ProductAProperties, [.. values, TheInstallSource]);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public void Every_copy_is_kept_when_the_InstallProperties_key_is_not_read(RegistryKeyPresence presence)
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Answers(ProductAProperties, presence);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
    }

    [Fact]
    public void A_copy_is_let_through_where_the_InstallProperties_key_holds_the_recorded_path_under_both_names()
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Holds(ProductAProperties,
            new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String, Recorded),
            new RegistryValue("ManagedLocalPackage", RegistryValueKind.String, Recorded),
            TheInstallSource);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(ProductAProperties, f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_copy_is_let_through_where_the_InstallProperties_key_holds_the_recorded_path_under_names_of_another_case()
    {
        // The registry compares value names without case.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.Registry.Holds(ProductAProperties,
            new RegistryValue("localpackage", RegistryValueKind.String, Recorded),
            new RegistryValue("MANAGEDLOCALPACKAGE", RegistryValueKind.String, Recorded),
            TheInstallSource);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(ProductAProperties, f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_path_names_a_folder()
    {
        // A folder opens to an identity like a file does, so without the file test a
        // value naming a folder would read as another package.
        const string AFolder = @"C:\Windows\Installer\{11111111-1111-1111-1111-111111111111}";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, AFolder);
        f.Files.Opens(AFolder, 4);
        f.Disk.AddDirectory(AFolder);

        AssertKeptFor(DeclaredProductInstalledCause.NotThereUnestablished, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_opens_as_the_copy_itself()
    {
        // The record names this very file under another spelling: a short name, a
        // long-path prefix, a link. The two paths open to one file ID.
        const string ShortName = @"C:\Windows\Installer\A~1.MSI";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, ShortName);
        f.Packages.Declares(ShortName, ProductA);
        f.Files.Opens(ShortName, 1);
        f.Disk.AddFile(ShortName, new MockFileData(new byte[100]));

        AssertKeptFor(DeclaredProductInstalledCause.IsItsCachedPackage, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_will_not_identify()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Files.Answers(Recorded, FileIdentityRead.OpenRefused);

        AssertKeptFor(DeclaredProductInstalledCause.WouldNotIdentify, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_declares_another_product()
    {
        // The Windows Installer record names a present file, and that file is not
        // product A's package, so the record shows nothing about where A's package is.
        var f = ACopyBesideTheRecordedPackage();
        f.Packages.Declares(Recorded, ProductB);

        AssertKeptFor(DeclaredProductInstalledCause.NotThisProduct, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_reads_as_a_patch()
    {
        // The recorded file carries product A's code and reads as a patch, so it is not
        // product A's installation package, and the record shows nothing about where
        // that package is.
        var f = ACopyBesideTheRecordedPackage();
        f.Packages.Yields(Recorded, new PackageIdentity(ProductA, IsPatch: true, Array.Empty<string>()));

        AssertKeptFor(DeclaredProductInstalledCause.NotThisProduct, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_recorded_package_declares_nothing()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Packages.YieldsNothing(Recorded, "no Property table");

        AssertKeptFor(DeclaredProductInstalledCause.WouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_as_unidentified_when_the_copy_itself_will_not_identify()
    {
        // Every package the installation opens was seen and identified, so what the
        // comparison lacks is the copy's own identity, and the verdict says that rather
        // than that the program is installed.
        var f = ACopyBesideTheRecordedPackage();
        f.Files.Answers(Candidate, FileIdentityRead.IdentityUnavailable);

        var outcome = ScreenTheCopy(f);

        Assert.Equal(DeclaredProductOutcome.CandidateIdentityUnestablished, outcome);
        Assert.True(outcome.Withholds());
    }

    [Fact]
    public void A_copy_gone_by_the_time_its_identity_is_read_is_kept_as_unidentified()
    {
        // The copy declares product A and then names nothing when the check reads its
        // identity, as a file removed between the two reads does. Nothing at the path
        // shows it to be a different file from the package A records, so it is kept,
        // under the verdict for a copy whose identity did not read.
        var f = ACopyBesideTheRecordedPackage();
        f.Files.Answers(Candidate, FileIdentityRead.NamesNothing);

        var outcome = ScreenTheCopy(f);

        Assert.Equal(DeclaredProductOutcome.CandidateIdentityUnestablished, outcome);
        Assert.True(outcome.Withholds());
    }

    // ---- The installation's sources ----
    //
    // When Windows Installer needs a product's original package rather than its
    // cached copy, it looks for the package name in the folders on the product's
    // source list. A copy in the Installer folder that such a source can reach is
    // kept, and so is one whose sources cannot be ruled out. Each keeping test is
    // the fixture above, which lets the copy through, with one thing changed.

    [Fact]
    public void A_source_in_the_Installer_folder_keeps_the_copy_it_opens_as_and_lets_another_copy_through()
    {
        // Product A installed from c.msi in the Installer folder, which is the second copy.
        // The first copy is another file and goes on to the rest of the check. The
        // Installer-folder test is not asked about a package on a local drive.
        var asked = new List<string>();
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", InstallerFolder + @"\");
        AddSecondCandidate(f);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, path =>
            {
                asked.Add(path);
                return InInstallerFolder(path);
            });

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtItsSources }, screening.InstalledCauses);
        Assert.Empty(asked);
    }

    [Theory]
    [InlineData(@"C:\WINDOWS\Installer\", "a.msi")]
    [InlineData(@"C:\WINDOWS\INSTAL~1\", "a.msi")]
    [InlineData(@"\\?\C:\Windows\Installer\", "a.msi")]
    [InlineData(@"C:\Windows\Installer\", "A~1.MSI")]
    [InlineData(@"C:\Windows\Installer\", "c.msi")]
    [InlineData(@"D:\Linked\", "a.msi")]
    [InlineData(@"D:\Setup\", "c.msi")]
    public void A_package_on_a_local_drive_that_opens_as_the_copy_keeps_it_however_its_folder_and_name_are_spelled(
        string folder, string packageName)
    {
        // The Installer folder in capitals, by its short name and through the long-path
        // prefix; the copy by its short name; a name in the Installer folder that opens as
        // the copy through a link; a folder elsewhere linked to the Installer folder; and a
        // file elsewhere linked to the copy. The Installer-folder test answers that each
        // package is in it, and the file the package opens as decides.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, folder);
        f.Files.Opens(folder + packageName, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f, _ => true);
        Assert.Contains(folder + packageName, f.Files.Reads);
    }

    [Fact]
    public void A_source_in_the_Installer_folder_holding_no_file_by_its_package_name_keeps_no_copy()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", InstallerFolder + @"\");
        f.Files.Answers(InstallerFolder + @"\c.msi", FileIdentityRead.NamesNothing);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    [Theory]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.IdentityUnavailable)]
    [InlineData(FileIdentityRead.Faulted)]
    [InlineData(FileIdentityRead.NotAPath)]
    public void Every_copy_is_kept_when_the_package_in_the_Installer_folder_its_product_was_installed_from_will_not_identify(
        FileIdentityRead outcome)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", InstallerFolder + @"\");
        AddSecondCandidate(f);
        f.Files.Answers(SecondCandidate, outcome);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes, o => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, o));
        Assert.All(screening.InstalledCauses, cause => Assert.Equal(DeclaredProductInstalledCause.SourcePackageNotRuledOut, cause));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public void A_package_on_a_local_drive_is_compared_by_its_identity_whatever_the_Installer_folder_test_would_answer(
        bool? answer)
    {
        var asked = new List<string>();
        var f = ACopyBesideTheRecordedPackage();

        var outcome = ScreenTheCopy(f, path =>
        {
            asked.Add(path);
            return answer;
        });

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Empty(asked);
    }

    [Fact]
    public void A_copy_is_kept_when_a_source_package_is_the_copy_itself()
    {
        // A source outside the folder whose package opens as this file.
        var f = ACopyBesideTheRecordedPackage();
        f.Files.Opens(SetupPackage, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_screen_has_no_Installer_folder_to_compare_against()
    {
        var f = ACopyBesideTheRecordedPackage();

        // The check has no way to look, so it gives the verdict no cause.
        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Package(Candidate) }, [], []);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.None),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_copy_is_kept_when_the_source_list_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.SourceListAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_source_list_does_not_end()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.SourceListNeverEnds(ProductA, null, MsiInstallContext.Machine);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_a_source_entry_is_empty()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, "");

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_a_source_entry_holds_a_variable_that_is_not_set()
    {
        // Read as it stands, the path finds no file and would be skipped.
        const string Variable = "INSTALLERCLEAN_TEST_UNSET_SOURCE";
        Assert.Null(Environment.GetEnvironmentVariable(Variable));
        var entry = $@"%{Variable}%\Setup\";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, entry);
        f.Files.Answers(entry + SetupName, FileIdentityRead.NamesNothing);

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormVariable, f);
    }

    [Fact]
    public void Beside_a_source_in_a_form_not_compared_a_folder_that_is_compared_is_still_read()
    {
        // The package in the other folder opens as the copy, whose own name is not the package's,
        // as a link there under the package name would.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, @"%TEMP%\Setup\", OtherFolder);
        f.Files.Opens(OtherPackage, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_source_in_a_form_not_compared_keeps_a_copy_its_package_name_could_be_by_the_copy_s_short_name()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, @"%TEMP%\Setup\");

        // The package name is the copy's short name, so it opens the copy.
        f.Files.Opens(InstallerFolder + @"\" + SetupName, 1);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductInstalledCause.ByName, screening.InstalledCauses[0]);
    }

    [Fact]
    public void A_source_in_a_form_not_compared_keeps_a_copy_named_as_either_package_name()
    {
        // The SourceList key holds another package name than the one the API answers.
        const string NamedAsTheKeyHoldsIt = @"C:\Windows\Installer\stored.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, @"%TEMP%\Setup\");
        f.Msi.Registry.Holds(ProductAKey, Sz(MsiInstallProperty.PackageName, "stored.msi"));
        foreach (var (copy, id) in new[] { (NamedAsThePackage, 9), (NamedAsTheKeyHoldsIt, 10) })
        {
            f.Packages.Declares(copy, ProductA);
            f.Packages.CarriesPackageCode(copy, PackageCodeOfTheFixture(ProductA));
            f.Files.Opens(copy, (byte)id);
            f.Disk.AddFile(copy, new MockFileData(new byte[100]));
        }

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(NamedAsThePackage), Package(NamedAsTheKeyHoldsIt)], [], [], default,
                null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName, DeclaredProductInstalledCause.ByName },
            screening.InstalledCauses);
    }

    [Fact]
    public void A_source_list_with_no_key_keeps_every_copy_whatever_form_its_entries_are_in()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, @"%TEMP%\Setup\");
        f.Msi.Registry.Answers(ProductAKey, RegistryKeyPresence.Absent);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesRegistryDiffers, f);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_installation_with_no_cached_package_and_a_source_in_a_form_not_compared_is_counted_by_what_it_held(
        bool remoteLinksFollowed)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, SetupName, @"%TEMP%\Setup\");
        f.Packages.Declares(NamedAsThePackage, ProductA);
        f.Packages.CarriesPackageCode(NamedAsThePackage, AnotherPackageCode);
        f.Files.Opens(NamedAsThePackage, 9);
        f.Disk.AddFile(NamedAsThePackage, new MockFileData(new byte[100]));
        if (remoteLinksFollowed) FollowsRemoteLinks(f.Msi);

        var screening = ScreenBesideIt(f, [Package(Candidate), Package(NamedAsThePackage)]);

        Assert.Equal(
            remoteLinksFollowed
                ? new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished }
                : new[] { DeclaredProductOutcome.DeclaredProductNotInstalled, DeclaredProductOutcome.SecondCopyUnestablished },
            screening.Outcomes);
        Assert.Equal(
            remoteLinksFollowed
                ? Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesForm: 1)
                : Census(releasedBySources: 1, heldByNameForForm: 1, unseenByName: 1, heldByProductCodeForLostCopy: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_name_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.PackageNameAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_name_is_empty()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "", SetupFolder);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormPackageName, f);
    }

    [Fact]
    public void A_copy_is_kept_when_a_source_package_will_not_identify()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Files.Answers(SetupPackage, FileIdentityRead.OpenRefused);

        AssertKeptFor(DeclaredProductInstalledCause.SourcePackageNotRuledOut, f);
    }

    [Fact]
    public void A_copy_is_let_through_when_its_source_package_is_another_file()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Files.Opens(SetupPackage, 9);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_let_through_when_its_product_records_no_network_source()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    // ---- A source list of more than one entry ----
    //
    // The list is read one entry per call, in the order Windows lists them, to the end
    // Windows reports. The fake keeps the position of the walk between calls as Windows
    // does, so once a call at an index past the first has succeeded, a second call at
    // that index is refused, as it is on Windows.

    private const string MediaFolder = @"E:\Media\";
    private const string MediaPackage = @"E:\Media\setup.msi";

    [Fact]
    public void A_copy_is_let_through_when_both_sources_on_its_list_are_ruled_out()
    {
        // The first source holds no package and the second holds another file, so the
        // copy is ruled out only by reading the list to its end.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, MediaFolder);
        f.Files.Opens(MediaPackage, 9);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(MediaPackage, f.Files.Reads);
    }

    [Fact]
    public void A_second_source_in_the_Installer_folder_keeps_the_copy_it_opens_as_and_lets_another_copy_through()
    {
        // The first source holds no package, so the list's first entry alone would let both
        // copies through. The second is the Installer folder, whose package is the second
        // copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi",
            SetupFolder, InstallerFolder + @"\");
        f.Files.Answers(SetupFolder + "c.msi", FileIdentityRead.NamesNothing);
        AddSecondCandidate(f);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtItsSources }, screening.InstalledCauses);
        Assert.Contains(SetupFolder + "c.msi", f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_an_entry_after_the_first_will_not_read()
    {
        // The first entry reads and holds no package. The second answers
        // ERROR_INVALID_PARAMETER, which is not the end of the list, so what the rest
        // of the list holds is unread.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, MediaFolder);
        f.Msi.SourceListEntryAnswers(ProductA, null, MsiInstallContext.Machine, 1,
            ScriptedMsiProducts.InvalidParameter);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    /// <summary>
    /// Screens the one copy with a pause that records its waits, and answers what the copy
    /// came out as, the waits, and how many times the product's source lists were walked.
    /// </summary>
    private static ((DeclaredProductOutcome Outcome, DeclaredProductInstalledCause Cause) Verdict,
        List<TimeSpan> Pauses, int Walks) ScreenTheCopyCountingWalks(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f)
    {
        var pauses = new List<TimeSpan>();
        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            DriveKindOf = FixedDrive,
            WalkPause = pauses.Add,
        }.Screen(new[] { Package(Candidate) }, [], [], default, null, InInstallerFolder);

        return ((screening.Outcomes[0], screening.InstalledCauses[0]), pauses, f.Msi.SourceListWalks.Count);
    }

    [Theory]
    [InlineData(0u, 1, false)]
    [InlineData(1u, 1, false)]
    [InlineData(1u, 2, false)]
    [InlineData(0u, 1, true)]
    [InlineData(0u, 2, true)]
    public void A_source_entry_that_will_not_read_on_one_walk_and_reads_on_a_later_one_leaves_the_copy_as_a_clean_list_does(
        uint index, int calls, bool url)
    {
        // The same list twice, the second with an error that passes planted on one entry.
        // The control beside this is the test above: the same error staying keeps the copy
        // because its sources would not read.
        var clean = ACopyBesideTheRecordedPackage();
        clean.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, MediaFolder);
        var planted = ACopyBesideTheRecordedPackage();
        planted.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, MediaFolder);
        clean.Files.Answers(MediaFolder + SetupName, FileIdentityRead.NamesNothing);
        planted.Files.Answers(MediaFolder + SetupName, FileIdentityRead.NamesNothing);
        planted.Msi.SourceListEntryAnswersOnce(ProductA, null, MsiInstallContext.Machine, index,
            MsiError.BadConfiguration, calls, url);

        var cleanScreen = ScreenTheCopyCountingWalks(clean);
        var plantedScreen = ScreenTheCopyCountingWalks(planted);

        Assert.Equal(cleanScreen.Verdict, plantedScreen.Verdict);
        Assert.NotEqual(DeclaredProductInstalledCause.SourcesWouldNotRead, plantedScreen.Verdict.Cause);
        Assert.Empty(cleanScreen.Pauses);
        Assert.Equal(calls, plantedScreen.Pauses.Count);

        // The planted list, network or URL, was walked once more for each error.
        Assert.Equal(cleanScreen.Walks + (url ? 0 : calls), plantedScreen.Walks);
        Assert.Equal(clean.Msi.UrlSourceListWalks + (url ? calls : 0), planted.Msi.UrlSourceListWalks);
    }

    [Fact]
    public void A_source_entry_that_never_reads_keeps_the_copy_after_three_walks()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, MediaFolder);
        f.Msi.SourceListEntryAnswers(ProductA, null, MsiInstallContext.Machine, 1, MsiError.BadConfiguration);

        var screen = ScreenTheCopyCountingWalks(f);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesWouldNotRead),
            screen.Verdict);
        Assert.Equal(WalkRestarts.Attempts, screen.Walks);
        Assert.Equal(new[] { TimeSpan.FromMilliseconds(50), TimeSpan.FromMilliseconds(250) }, screen.Pauses);
    }

    [Fact]
    public void A_source_list_that_never_ends_keeps_the_copy_after_one_walk()
    {
        // Every entry read, so there is no error for a second walk to get past.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.SourceListNeverEnds(ProductA, null, MsiInstallContext.Machine);

        var screen = ScreenTheCopyCountingWalks(f);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesWouldNotRead),
            screen.Verdict);
        Assert.Equal(1, screen.Walks);
        Assert.Empty(screen.Pauses);
    }

    [Fact]
    public void A_copy_is_kept_when_a_source_entry_is_longer_than_any_path()
    {
        // An entry longer than the longest path the Windows API takes does not fit the
        // buffer it is read into. Nothing is at the package it names, so only its length
        // keeps the copy.
        var entry = @"D:\" + new string('a', 32_765) + @"\";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, entry);
        f.Files.Answers(entry + SetupName, FileIdentityRead.NamesNothing);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_a_source_entry_holds_a_variable_that_is_set()
    {
        // The variable is set and the folder it names holds no package, so only the
        // variable keeps the copy.
        const string Variable = "INSTALLERCLEAN_TEST_SET_SOURCE";
        var entry = $@"%{Variable}%\";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, entry);
        f.Files.Answers(entry + SetupName, FileIdentityRead.NamesNothing);

        Environment.SetEnvironmentVariable(Variable, @"D:\Setup");
        try
        {
            AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormVariable, f);
        }
        finally
        {
            Environment.SetEnvironmentVariable(Variable, null);
        }
    }

    [Theory]
    [InlineData(@"..\Installer\")]
    [InlineData(@"Other\")]
    [InlineData(@"D:Other\")]
    [InlineData(@"\Other\")]
    [InlineData("D:/Other/")]
    [InlineData("file:///D:/Other/")]
    public void A_copy_is_kept_when_a_source_entry_starts_neither_with_a_drive_letter_a_colon_and_a_backslash_nor_with_two_backslashes(
        string entry)
    {
        // Each is the list's second entry and names no package the file reader knows of. No
        // package is read at an entry in a form not compared.
        var package = (entry.EndsWith('\\') ? entry : entry + @"\") + SetupName;
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, entry);
        f.Files.Answers(package, FileIdentityRead.NamesNothing);

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormOther, f);
        Assert.DoesNotContain(package, f.Files.Reads);
    }

    [Theory]
    [InlineData(@"Windows\Installer\setup.msi")]
    [InlineData("../setup.msi")]
    [InlineData("C:setup.msi")]
    [InlineData("%SETUP%.msi")]
    public void A_copy_is_kept_when_the_package_name_names_more_than_a_file(string packageName)
    {
        // The source folder holds no package under any of these names, so only the name
        // keeps the copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, SetupFolder);
        f.Files.Answers(SetupFolder + packageName, FileIdentityRead.NamesNothing);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormPackageName, f);
    }

    // ---- The registry key holding the list ----
    //
    // Every list the API returns is compared with the registry key that holds it, and so
    // are the package name and the source used last. The fake's registry holds by default
    // what the fake's API was scripted with, as Windows holds it and in the same value
    // types, so the fixture lets the copy through, which the first test pins with the keys
    // it reads. Each test after it changes one thing on one side, and every keeping test
    // is kept by that change alone.

    private const string ProductAKey =
        @"SOFTWARE\Classes\Installer\Products\11111111111111111111111111111111\SourceList";

    private const string ProductAProperties =
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\S-1-5-18\Products\"
        + @"11111111111111111111111111111111\InstallProperties";

    /// <summary>
    /// The InstallProperties key of an installation, by its code in the packed form the registry
    /// holds it under and the account subtree it is in, <c>S-1-5-18</c> per machine.
    /// </summary>
    private static string InstallPropertiesKey(string packedCode, string account = "S-1-5-18") =>
        $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\{account}\Products\{packedCode}\InstallProperties";

    /// <summary>A REG_SZ value, the type a source list's package name and media entries have.</summary>
    private static RegistryValue Sz(string name, string text) => new(name, RegistryValueKind.String, text);

    /// <summary>A REG_EXPAND_SZ value, the type a network entry and the source used last have.</summary>
    private static RegistryValue ExpandSz(string name, string text) => new(name, RegistryValueKind.ExpandString, text);

    /// <summary>A REG_DWORD value, which reads with no text.</summary>
    private static RegistryValue Dword(string name) => new(name, RegistryValueKind.DWord, null);

    /// <summary>A copy of product A in the Installer folder beside <see cref="Candidate"/>.</summary>
    private const string KeptCopy = @"C:\Windows\Installer\kept.msi";

    /// <summary>
    /// Screens <see cref="Candidate"/> beside <paramref name="keptCopy"/>, a copy of product A that
    /// opens as the same file as <paramref name="opensAs"/> where that is given, and asserts that
    /// the candidate is let through and the copy kept for <paramref name="keptFor"/>. A fixture
    /// that lets the candidate through still compares the package the copy is.
    /// </summary>
    private static void AssertLetThroughBesideAKeptCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        string? opensAs,
        DeclaredProductInstalledCause keptFor = DeclaredProductInstalledCause.IsAtItsSources,
        string keptCopy = KeptCopy,
        IRunningAccount? runningAccount = null)
    {
        f.Packages.Declares(keptCopy, ProductA);
        f.Files.Opens(keptCopy, 7);
        if (opensAs is not null) f.Files.Opens(opensAs, 7);
        f.Disk.AddFile(keptCopy, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, runningAccount)
            .Screen([Package(Candidate), Package(keptCopy)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
                (DeclaredProductOutcome.DeclaredProductInstalled, keptFor),
            },
            screening.Outcomes.Zip(screening.InstalledCauses, (outcome, cause) => (outcome, cause)).ToArray());
    }

    [Fact]
    public void A_copy_is_let_through_when_the_registry_holds_the_list_the_API_returned()
    {
        var f = ACopyBesideTheRecordedPackage();

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Equal(
            new[]
            {
                ProductAKey, ProductAKey + @"\Net", ProductAKey + @"\URL", ProductAKey + @"\Media", ProductAProperties,
                SystemsOwnListOfA, SystemsOwnManagedListOfA,
            },
            f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_copy_is_let_through_when_the_list_s_keys_are_written_out_value_by_value_as_Windows_holds_them()
    {
        // Every key written out rather than left to the fake: the package name and the
        // media entry a REG_SZ, the network entry and the source used last a
        // REG_EXPAND_SZ, and no URL key.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, SetupName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder));
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder));
        f.Msi.Registry.Answers(ProductAKey + @"\URL", RegistryKeyPresence.Absent);
        f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    [Theory]
    [InlineData("other.msi")]
    [InlineData("Other.MSI")]
    public void A_copy_is_compared_under_both_package_names_where_the_list_s_key_holds_another(string stored)
    {
        // The API answers the fixture's own name and the key another, and the package under
        // each is looked for in every folder. The package under the key's name is the copy
        // kept beside the candidate.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, stored),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder));

        AssertLetThroughBesideAKeptCopy(f, SetupFolder + stored);
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Theory]
    [InlineData("")]
    [InlineData(@"Windows\Installer\setup.msi")]
    [InlineData("Windows/setup.msi")]
    [InlineData("C:setup.msi")]
    [InlineData("%SETUP%.msi")]
    [InlineData("setup.msi\0")]
    public void A_copy_is_kept_when_the_list_s_key_holds_a_package_name_that_names_more_than_a_file(string stored)
    {
        // The API answers the fixture's own name, so only the name the key holds keeps the
        // copy, held to the test the API's name is held to.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, stored),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormPackageName, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_list_s_key_holds_no_package_name()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey, ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormPackageName, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_list_s_key_holds_the_package_name_as_a_REG_EXPAND_SZ()
    {
        // The API's own text, so only the type keeps the copy: with the name stored that way,
        // Windows Installer looks for a name neither reading gives.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            ExpandSz(MsiInstallProperty.PackageName, SetupName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormPackageName, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_list_s_key_holds_the_package_name_as_a_value_of_another_type()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            Dword(MsiInstallProperty.PackageName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormPackageName, f);
    }

    [Fact]
    public void A_copy_is_compared_with_an_entry_the_list_s_key_holds_past_a_gap()
    {
        // The API returned the first entry. The key also holds the Installer folder,
        // numbered 3, which the API's walk does not reach and Windows Installer tries. The
        // package there is the copy kept beside the candidate.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net",
            ExpandSz("1", SetupFolder), ExpandSz("3", InstallerFolder + @"\"));

        AssertLetThroughBesideAKeptCopy(f, InstallerFolder + @"\" + SetupName);
    }

    [Fact]
    public void A_copy_is_compared_with_an_entry_the_list_s_key_holds_beyond_the_API_s_list()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net",
            ExpandSz("1", SetupFolder), ExpandSz("2", MediaFolder));

        AssertLetThroughBesideAKeptCopy(f, MediaPackage);
    }

    [Fact]
    public void A_copy_is_compared_with_an_entry_the_API_returns_and_the_list_s_key_does_not_hold()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder, MediaFolder);
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder));

        AssertLetThroughBesideAKeptCopy(f, MediaPackage);
    }

    [Theory]
    [InlineData("2")]
    [InlineData("01")]
    [InlineData("x")]
    [InlineData("")]
    public void A_copy_is_compared_with_a_network_value_of_any_name(string name)
    {
        // The empty name is the key's default value. Windows Installer tries a value whose name
        // is not a number, and the API's walk does not return it.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder), ExpandSz(name, OtherFolder));

        AssertLetThroughBesideAKeptCopy(f, OtherPackage);
    }

    [Theory]
    [InlineData(@"D:\Other\")]
    [InlineData(@"d:\setup\")]
    [InlineData(@"D:\Setup")]
    public void A_copy_is_compared_with_the_text_the_list_s_key_holds_beside_the_API_s(string text)
    {
        // Each spelling is a folder of its own, read as it is spelt.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", text));
        var package = (text.EndsWith('\\') ? text : text + @"\") + SetupName;

        AssertLetThroughBesideAKeptCopy(f, package);
        Assert.Contains(package, f.Files.Reads);
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_a_network_value_is_not_a_string()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder), Dword("2"));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public void A_copy_is_kept_when_the_source_list_key_is_not_read(RegistryKeyPresence presence)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey, presence);

        // A key that is not there holds otherwise than the API answers, and one that will not
        // read was not read.
        AssertKeptFor(presence == RegistryKeyPresence.Absent
            ? DeclaredProductInstalledCause.SourcesRegistryDiffers
            : DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_network_key_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey + @"\Net", RegistryKeyPresence.Unreadable);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_compared_with_the_API_s_entry_where_the_network_key_is_not_there()
    {
        // The key adds no folder, and the API's entry is compared all the same.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey + @"\Net", RegistryKeyPresence.Absent);

        AssertLetThroughBesideAKeptCopy(f, SetupPackage);
    }

    [Fact]
    public void A_copy_is_let_through_when_the_network_key_is_empty_and_the_API_returned_nothing()
    {
        // Beside the product recording no network source, where the key is not there at
        // all.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName);
        f.Msi.Registry.Holds(ProductAKey + @"\Net");

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    [Theory]
    [InlineData("http://localhost/setup/")]
    [InlineData("https://example.com/setup/")]
    [InlineData("HTTPS://Example.com/Setup/")]
    [InlineData("Http://server/set%20up/")]
    [InlineData("http://server/set\0up/")]
    public void A_copy_is_let_through_when_its_list_holds_a_web_address(string url)
    {
        // A web address is not compared and no package is read for it, so the copy is decided
        // by the rest of its sources.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsUrls(ProductA, isPatch: false, null, MsiInstallContext.Machine, url);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.DoesNotContain(f.Files.Reads, read => read.Contains("//", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("file:///D:/Other/")]
    [InlineData("file://localhost/C:/Windows/Installer/")]
    [InlineData("ftp://server/setup/")]
    [InlineData("gopher://server/setup/")]
    [InlineData("http:/server/setup/")]
    [InlineData("http:\\server\\setup\\")]
    [InlineData(" http://server/setup/")]
    [InlineData("http\u017F://server/setup/")]
    [InlineData(@"\\server\setup\")]
    public void A_copy_is_kept_when_its_list_holds_a_URL_that_is_no_web_address(string url)
    {
        // The last but one is "https" with a long s, which only a case rule beyond ASCII would
        // read as an "s". The last is a share's spelling on the URL list.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsUrls(ProductA, isPatch: false, null, MsiInstallContext.Machine, url);

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormUrl, f);
    }

    [Fact]
    public void A_copy_is_kept_when_its_list_holds_a_web_address_and_a_URL_that_is_no_web_address()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsUrls(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            "https://example.com/setup/", "file:///D:/Other/");

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormUrl, f);
    }

    [Fact]
    public void A_copy_is_let_through_when_its_list_holds_two_web_addresses()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsUrls(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            "http://localhost/setup/", "https://example.com/setup/");

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    [Fact]
    public void A_copy_is_kept_when_its_list_holds_a_web_address_and_the_folder_it_was_installed_from_holds_the_copy()
    {
        // The web address keeps nothing, so the rest of the sources are read as they are for
        // any list, and the package in the folder it was installed from is the copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsUrls(ProductA, isPatch: false, null, MsiInstallContext.Machine, "https://example.com/setup/");
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, OtherFolder);
        f.Files.Opens(OtherPackage, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_copy_is_kept_when_its_URL_entries_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.UrlListAnswers(ProductA, isPatch: false, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_URL_key_holds_an_entry_the_API_did_not_return_that_is_no_web_address()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\URL", ExpandSz("2", "file:///C:/Windows/Installer/"));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormUrl, f);
    }

    [Theory]
    [InlineData("https://example.com/setup/")]
    [InlineData(null)]
    public void A_URL_value_the_API_did_not_return_keeps_nothing_where_it_is_a_web_address_and_keeps_the_copy_otherwise(
        string? text)
    {
        // Null is a value of a type other than a string. The web address is compared nowhere,
        // and the rest of the list still is.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\URL", text is null ? Dword("2") : ExpandSz("2", text));

        if (text is null) AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormUrl, f);
        else AssertLetThroughBesideAKeptCopy(f, SetupPackage);
    }

    [Theory]
    [InlineData(MsiInstallProperty.LastUsedSource)]
    [InlineData(MsiInstallProperty.LastUsedType)]
    [InlineData(MsiInstallProperty.MediaPackagePath)]
    public void A_copy_is_kept_when_a_property_of_its_list_will_not_read(string property)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListPropertyAnswers(ProductA, isPatch: false, null, MsiInstallContext.Machine, property,
            MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_kept_when_neither_property_of_the_source_used_last_will_read()
    {
        // The key holds no source used last, which is how a list with none reads, so only
        // the two failed reads keep the copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListPropertyAnswers(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, MsiError.AccessDenied);
        f.Msi.ListPropertyAnswers(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, MsiError.AccessDenied);
        f.Msi.Registry.Holds(ProductAKey, Sz(MsiInstallProperty.PackageName, SetupName));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Theory]
    [InlineData("u", "file:///D:/Other/", DeclaredProductInstalledCause.SourcesFormUrl)]
    [InlineData("u", "ftp://server/setup/", DeclaredProductInstalledCause.SourcesFormUrl)]
    [InlineData("u", SetupFolder, DeclaredProductInstalledCause.SourcesFormUrl)]
    [InlineData("x", SetupFolder, DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData("n", "http://localhost/setup/", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData("m", "http://localhost/setup/", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData("m", "ftp://server/setup/", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData("m", @"%TEMP%\Setup\", DeclaredProductInstalledCause.SourcesFormVariable)]
    public void A_copy_is_kept_when_the_source_used_last_is_no_folder_the_check_compares_nor_a_web_address(
        string type, string source, DeclaredProductInstalledCause cause)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, type);
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, source);

        AssertHeldByNameFor(cause, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_source_used_last_is_a_media_source_with_no_text()
    {
        // The key holds the type and the index with no text after them, as the API answers it,
        // so only the missing folder keeps the copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "m");
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, "");
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, SetupName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "m;1;"));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    [Theory]
    [InlineData("http://localhost/setup/")]
    [InlineData("HTTPS://Example.com/Set%20up/")]
    public void A_copy_is_let_through_when_the_source_used_last_is_a_web_address(string source)
    {
        // No folder is compared for it, so no package is read there.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "u");
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, source);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.DoesNotContain(f.Files.Reads, read => read.Contains("//", StringComparison.Ordinal));
    }

    [Fact]
    public void A_copy_is_let_through_when_the_registry_holds_a_web_address_used_last_other_than_the_API_s()
    {
        // Neither web address names a folder, and the list is compared all the same.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "u");
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, "http://localhost/setup/");
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, SetupName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "u;1;http://elsewhere/setup/"));

        AssertLetThroughBesideAKeptCopy(f, SetupPackage);
        Assert.DoesNotContain(f.Files.Reads, read => read.Contains("//", StringComparison.Ordinal));
    }

    [Fact]
    public void A_copy_is_let_through_when_there_is_no_source_used_last()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, "");
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "");

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    // ---- The folder used last, compared like a folder on the list ----
    //
    // The source used last is a network source, and its folder is not looked for on the
    // list. Its package is compared as a list entry's is, so each test below sets it to a
    // folder the list does not hold, OtherFolder unless it says otherwise, and scripts the
    // file that folder's package name opens where the test reads it.

    /// <summary>The fixture with <paramref name="folder"/> as the source used last.</summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyWithTheSourceUsedLast(string folder)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, folder);
        return f;
    }

    [Fact]
    public void A_copy_is_let_through_when_the_package_in_the_folder_used_last_is_another_file()
    {
        var f = WithAnotherFileUsedLast(ACopyWithTheSourceUsedLast(OtherFolder));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(OtherPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_let_through_when_the_folder_used_last_holds_no_package()
    {
        var f = ACopyWithTheSourceUsedLast(OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.NamesNothing);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(OtherPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_in_the_folder_used_last_is_the_copy_itself()
    {
        var f = ACopyWithTheSourceUsedLast(OtherFolder);
        f.Files.Opens(OtherPackage, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_in_the_folder_used_last_will_not_identify()
    {
        var f = ACopyWithTheSourceUsedLast(OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        AssertKeptFor(DeclaredProductInstalledCause.SourcePackageNotRuledOut, f);
    }

    [Theory]
    [InlineData(@"%TEMP%\Setup\", DeclaredProductInstalledCause.SourcesFormVariable)]
    [InlineData("D:\\Set\0up\\", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData(@"Setup\", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData(@"D:Setup\", DeclaredProductInstalledCause.SourcesFormOther)]
    public void A_copy_is_kept_when_the_folder_used_last_is_one_the_check_does_not_compare(
        string folder, DeclaredProductInstalledCause cause)
    {
        // A folder naming an environment variable, one holding a null, a relative folder
        // and one relative to a drive's current folder. The package in none of them is
        // scripted, and the fake's file reader throws on a path no test scripted, so the
        // copy is kept without any of them being read.
        var f = ACopyWithTheSourceUsedLast(folder);

        AssertHeldByNameFor(cause, f);
    }

    [Fact]
    public void The_Installer_folder_as_the_folder_used_last_keeps_the_copy_it_opens_as()
    {
        // The package there is setup.msi, a second copy of product A; the first copy is
        // another file. On a local drive the package is compared by identity alone, as a
        // list entry naming the Installer folder is.
        const string Named = @"C:\Windows\Installer\setup.msi";
        var f = ACopyWithTheSourceUsedLast(InstallerFolder + @"\");
        f.Packages.Declares(Named, ProductA);
        f.Files.Opens(Named, 5);
        f.Disk.AddFile(Named, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(Named)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtItsSources }, screening.InstalledCauses);
    }

    [Fact]
    public void A_package_in_a_network_folder_used_last_named_otherwise_than_the_copy_is_not_read()
    {
        var f = ACopyWithTheSourceUsedLast(NasFolder);
        f.Files.Answers(NasFolder + SetupName, FileIdentityRead.OpenRefused);

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(NasFolder + SetupName, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_in_a_network_folder_used_last_carries_its_name_and_is_the_copy()
    {
        // The package name is the copy's own, so the package on the share is read for it.
        const string CopysName = "a.msi";
        var f = ACopyWithTheSourceUsedLast(NasFolder);
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CopysName, SetupFolder);
        f.Files.Answers(SetupFolder + CopysName, FileIdentityRead.NamesNothing);
        f.Files.Opens(NasFolder + CopysName, 1);

        var screening = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtItsSources),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Contains(NasFolder + CopysName, f.Files.Reads);
    }

    // A record of the Office 16 Click-to-Run Extensibility Component in which the list's
    // one network entry and the InstallSource spell the folder in mixed case and the
    // source used last spells the same folder in lower case. An Office update can leave
    // the earlier build's copy of its package in the Installer folder.

    private const string Extensibility = "{90160000-008C-0000-1000-0000000FF1CE}";

    private const string ExtensibilitySourceList =
        @"SOFTWARE\Classes\Installer\Products\00006109C80000000100000000F01FEC\SourceList";

    private const string IntegrationFolder = @"C:\Program Files\Microsoft Office\root\Integration\";
    private const string IntegrationFolderUsedLast = @"c:\program files\microsoft office\root\integration\";
    private const string IntegrationPackageName = "C2RInt.16.msi";

    [Fact]
    public void An_older_copy_of_Offices_Extensibility_Component_is_let_through_with_its_folder_used_last_in_lower_case()
    {
        const string OlderCopy = @"C:\Windows\Installer\55749af.msi";
        const string Cached = @"C:\Windows\Installer\12a583.msi";

        var packages = new ScriptedPackageIdentities();
        packages.Declares(OlderCopy, Extensibility);
        packages.Declares(Cached, Extensibility);

        var msi = new ScriptedMsiProducts();
        msi.Installed(Extensibility);
        msi.RecordsPackage(Extensibility, null, MsiInstallContext.Machine, Cached);
        msi.RecordsSources(Extensibility, null, MsiInstallContext.Machine, IntegrationPackageName, IntegrationFolder);
        msi.ListProperty(Extensibility, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, IntegrationFolderUsedLast);

        // The list's keys value by value, in the types Windows writes them.
        msi.Registry.Holds(ExtensibilitySourceList,
            Sz(MsiInstallProperty.PackageName, IntegrationPackageName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + IntegrationFolderUsedLast));
        msi.Registry.Holds(ExtensibilitySourceList + @"\Net", ExpandSz("1", IntegrationFolder));
        msi.Registry.Answers(ExtensibilitySourceList + @"\URL", RegistryKeyPresence.Absent);
        msi.Registry.Holds(ExtensibilitySourceList + @"\Media",
            Sz("DiskPrompt", "Office 16 Click-to-Run Extensibility Component"), Sz("1", "OFFICE16;1"));

        // The package in the integration folder is present under either spelling, and is
        // neither the older copy nor the cached package.
        var files = new ScriptedFileIdentities();
        files.Opens(OlderCopy, 1);
        files.Opens(Cached, 2);
        files.Opens(IntegrationFolder + IntegrationPackageName, 3);

        var disk = new MockFileSystem();
        disk.AddFile(OlderCopy, new MockFileData(new byte[100]));
        disk.AddFile(Cached, new MockFileData(new byte[100]));

        var outcome = ScriptedCheck(msi, packages, files, disk, msi.Registry)
            .Screen([Package(OlderCopy)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Contains(IntegrationFolderUsedLast + IntegrationPackageName, files.Reads);
        Assert.Contains(IntegrationFolder + IntegrationPackageName, files.Reads);
    }

    [Theory]
    [InlineData(@"n;1;C:\Windows\Installer\", @"C:\Windows\Installer\setup.msi")]
    [InlineData(@"m;2;D:\Other\", OtherPackage)]
    [InlineData(@"n;1;D:\Odd;Name\", @"D:\Odd;Name\setup.msi")]
    public void A_copy_is_compared_with_the_folder_the_registry_holds_as_the_source_used_last_beside_the_API_s(
        string stored, string package)
    {
        // The API answers the fixture's own entry, of type "n", and the key another folder, a
        // ';' in a folder included. The package there is the copy kept beside the candidate.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, SetupName),
            ExpandSz(MsiInstallProperty.LastUsedSource, stored));

        AssertLetThroughBesideAKeptCopy(f, package);
    }

    [Theory]
    [InlineData(@"u;1;D:\Setup\", DeclaredProductInstalledCause.SourcesFormUrl)]
    [InlineData(@"x;1;D:\Setup\", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData(@"n;1;%TEMP%\Setup\", DeclaredProductInstalledCause.SourcesFormVariable)]
    [InlineData("n;1", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData("n", DeclaredProductInstalledCause.SourcesFormOther)]
    [InlineData(null, DeclaredProductInstalledCause.SourcesFormOther)]
    public void A_copy_is_kept_when_the_registry_holds_a_source_used_last_that_is_no_folder_the_check_compares(
        string? stored, DeclaredProductInstalledCause cause)
    {
        // The API answers the fixture's own entry, of type "n". Null is a value of a type
        // other than a string, and fewer than three parts hold no folder.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, SetupName),
            stored is null
                ? Dword(MsiInstallProperty.LastUsedSource)
                : ExpandSz(MsiInstallProperty.LastUsedSource, stored));

        AssertHeldByNameFor(cause, f);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_copy_is_compared_with_the_API_s_source_used_last_where_the_registry_holds_none(bool emptyValue)
    {
        // The API answers a folder off the list as the source used last, and the key holds no
        // LastUsedSource value, or an empty one. The package in the API's folder is compared.
        var f = ACopyWithTheSourceUsedLast(OtherFolder);
        f.Msi.Registry.Holds(ProductAKey, emptyValue
            ? new[] { Sz(MsiInstallProperty.PackageName, SetupName), ExpandSz(MsiInstallProperty.LastUsedSource, "") }
            : new[] { Sz(MsiInstallProperty.PackageName, SetupName) });

        AssertLetThroughBesideAKeptCopy(f, OtherPackage);
    }

    [Fact]
    public void A_copy_is_compared_with_the_registry_s_source_used_last_where_the_API_answers_none()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, "");
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "");
        f.Msi.Registry.Holds(ProductAKey,
            Sz(MsiInstallProperty.PackageName, SetupName),
            ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + OtherFolder));

        AssertLetThroughBesideAKeptCopy(f, OtherPackage);
    }

    /// <summary>The copy of product A in the Installer folder named as the fixture's package.</summary>
    private const string CopyNamedAsThePackage = @"C:\Windows\Installer\setup.msi";

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_media_package_path_the_API_alone_answers_keeps_the_copy_named_as_the_package(bool keyThere)
    {
        // The registry's Media key names none, or is not there, and the API's answer names one,
        // so the media search keeps the copy whose name the package could be, and lets the
        // candidate, named otherwise, through.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.MediaPackagePath, "disk1");
        if (keyThere) f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"));
        else f.Msi.Registry.Answers(ProductAKey + @"\Media", RegistryKeyPresence.Absent);

        AssertLetThroughBesideAKeptCopy(f, null, DeclaredProductInstalledCause.ByName, CopyNamedAsThePackage);
    }

    [Fact]
    public void A_media_package_path_both_readings_name_in_other_text_keeps_the_copy_named_as_the_package()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.MediaPackagePath, @"\disk1\");
        f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"), Sz("MediaPackage", @"\disk2\"));

        AssertLetThroughBesideAKeptCopy(f, null, DeclaredProductInstalledCause.ByName, CopyNamedAsThePackage);
    }

    [Fact]
    public void A_media_package_path_the_media_key_alone_holds_keeps_the_copy_named_as_the_package()
    {
        // The API answers none, and the registry's value names one.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"), Sz("MediaPackage", "disk1"));

        AssertLetThroughBesideAKeptCopy(f, null, DeclaredProductInstalledCause.ByName, CopyNamedAsThePackage);
    }

    [Fact]
    public void A_copy_is_kept_when_the_media_key_holds_a_media_package_path_that_is_not_a_string()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"), Dword("MediaPackage"));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormMedia, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_media_key_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey + @"\Media", RegistryKeyPresence.Unreadable);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_copy_is_let_through_when_there_is_no_media_key()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey + @"\Media", RegistryKeyPresence.Absent);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    [Fact]
    public void A_copy_the_package_name_could_be_is_let_through_when_the_media_key_holds_no_disk_and_the_list_holds_none()
    {
        // The media key is there and names no disk, and no media package path, so the list's
        // media disks are asked for and there is none.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", SetupFolder);
        f.Files.Answers(SetupFolder + "c.msi", FileIdentityRead.NamesNothing);
        AddSecondCandidate(f);
        f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("MediaPackage", ""));
        f.Msi.HoldsNoMediaDisk(ProductA, null, MsiInstallContext.Machine);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile },
            screening.Outcomes);
    }

    // ---- A disc or a stick: a media source, a media package path, and a drive letter with no drive ----
    //
    // A program installed from a disc or a stick records the folder it came from as its source
    // used last, of the media type, and as its InstallSource, and the folder's path below the
    // drive's root as its media package path. The folder used last is compared as a network
    // source's folder is. The media package path names no one folder, so it keeps only a copy
    // whose name the package name could be, and so does a list with a media source and no media
    // package path. A drive letter at which Windows reports no drive, a stick taken out or a
    // disc image no longer mounted among them, and an optical or removable drive that answers
    // that it is not ready or has no media in it, are compared by name as a folder on the
    // network is.

    private const string DiscFolder = @"E:\sub\";

    /// <summary>
    /// The check over <paramref name="f"/>, with E: answering <paramref name="eKind"/>, and that
    /// it is not ready where <paramref name="eNotReady"/>, and every other drive as fixed and
    /// ready. Every drive asked whether it is ready is added to <paramref name="askedIfReady"/>.
    /// </summary>
    private static DeclaredProductCheck CheckWithDriveE(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        DriveType eKind,
        bool eNotReady = false,
        List<string>? askedIfReady = null) =>
        new(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            DriveKindOf = drive => drive.StartsWith('E') ? eKind : DriveType.Fixed,
            DriveIsNotReadyOf = drive =>
            {
                askedIfReady?.Add(drive);
                return drive.StartsWith('E') && eNotReady;
            },
        };

    /// <summary>
    /// The scan's answer for a path under a drive letter with no drive: whether it names a file
    /// in the Installer folder cannot be established, as a path with no existing folder above it
    /// resolves to nothing. Every other path as <see cref="InInstallerFolder"/>.
    /// </summary>
    private static bool? InInstallerFolderWithNoDriveE(string path) =>
        path.StartsWith("E:", StringComparison.OrdinalIgnoreCase) ? null : InInstallerFolder(path);

    /// <summary><see cref="ACopyBesideTheRecordedPackage"/> with the media source used last <paramref name="folder"/>.</summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyWithAMediaSourceUsedLast(string folder)
    {
        var f = ACopyWithTheSourceUsedLast(folder);
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "m");
        return f;
    }

    [Fact]
    public void A_copy_is_let_through_when_the_package_in_a_media_folder_used_last_is_another_file()
    {
        var f = WithAnotherFileUsedLast(ACopyWithAMediaSourceUsedLast(OtherFolder));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(OtherPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_in_a_media_folder_used_last_is_the_copy_itself()
    {
        var f = ACopyWithAMediaSourceUsedLast(OtherFolder);
        f.Files.Opens(OtherPackage, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> installed under the package name c.msi, with
    /// the media package path <paramref name="mediaPath"/>, and <see cref="SecondCandidate"/>,
    /// named c.msi, a second copy of product A.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) TwoCopiesBesideAMediaPackagePath(string mediaPath)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", SetupFolder);
        f.Files.Answers(SetupFolder + "c.msi", FileIdentityRead.NamesNothing);
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.MediaPackagePath, mediaPath);
        AddSecondCandidate(f);
        return f;
    }

    [Theory]
    [InlineData(@"\sub\")]
    [InlineData(@"\Windows\Installer\")]
    public void A_media_package_path_keeps_only_the_copy_the_package_could_be_by_its_name(string mediaPath)
    {
        // Nothing at a media package path is read, on any drive. The list holds no media disk,
        // so the path alone keeps the copy named like the package.
        var f = TwoCopiesBesideAMediaPackagePath(mediaPath);
        f.Msi.HoldsNoMediaDisk(ProductA, null, MsiInstallContext.Machine);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
        Assert.DoesNotContain(f.Files.Reads, read => read.Contains(@"\sub\", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void A_media_package_path_keeps_a_copy_its_package_name_could_be_by_the_copy_s_short_name()
    {
        // The list holds no media disk, so the path alone keeps the copy.
        var f = TwoCopiesBesideAMediaPackagePath(@"\sub\");
        f.Msi.HoldsNoMediaDisk(ProductA, null, MsiInstallContext.Machine);
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "SETUP~1.MSI", SetupFolder);
        f.Files.Answers(SetupFolder + "SETUP~1.MSI", FileIdentityRead.NamesNothing);

        // The package name is the second copy's short name, so it opens that copy.
        f.Files.Opens(InstallerFolder + @"\SETUP~1.MSI", 5);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
    }

    [Fact]
    public void A_media_package_path_keeps_every_copy_while_Windows_follows_links_reached_through_a_network_path()
    {
        var f = TwoCopiesBesideAMediaPackagePath(@"\sub\");
        f.Msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
            ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.All(screening.InstalledCauses, cause => Assert.Equal(DeclaredProductInstalledCause.SourcesFormMedia, cause));
    }

    /// <summary>One way a list naming no media package path shows a media source, or does not show it has none.</summary>
    public enum MediaSourceShown
    {
        BothHoldADisk,
        OnlyTheKeyHoldsADisk,
        OnlyTheApiAnswersADisk,
        TheApiAnswersAnError,
    }

    [Theory]
    [InlineData(MediaSourceShown.BothHoldADisk)]
    [InlineData(MediaSourceShown.OnlyTheKeyHoldsADisk)]
    [InlineData(MediaSourceShown.OnlyTheApiAnswersADisk)]
    [InlineData(MediaSourceShown.TheApiAnswersAnError)]
    public void A_list_with_a_media_source_and_no_media_package_path_keeps_only_the_copy_the_package_could_be_by_its_name(
        MediaSourceShown shown)
    {
        // A media source of disk 1 with no label and no prompt, "1" = ";" in the Media key.
        var f = TwoCopiesBesideAMediaPackagePath(string.Empty);
        const MsiInstallContext Machine = MsiInstallContext.Machine;
        switch (shown)
        {
            case MediaSourceShown.BothHoldADisk:
                f.Msi.HoldsMediaDisk(ProductA, null, Machine);
                break;
            case MediaSourceShown.OnlyTheKeyHoldsADisk:
                f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"));
                break;
            case MediaSourceShown.OnlyTheApiAnswersADisk:
                f.Msi.HoldsMediaDisk(ProductA, null, Machine);
                f.Msi.Registry.Answers(ProductAKey + @"\Media", RegistryKeyPresence.Absent);
                break;
            case MediaSourceShown.TheApiAnswersAnError:
                f.Msi.MediaDisksAnswer(ProductA, null, Machine, MsiError.AccessDenied);
                break;
        }

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 3)]
    public void A_media_disk_answer_that_is_an_error_once_and_then_the_end_of_the_list_keeps_no_copy_by_its_name(
        int errors, int asks)
    {
        // The list holds no media source. The control beside this is the theory above: the
        // same error staying keeps the copy the package could be by its name.
        var f = TwoCopiesBesideAMediaPackagePath(string.Empty);
        f.Msi.MediaDisksAnswerOnce(ProductA, null, MsiInstallContext.Machine, MsiError.BadConfiguration, errors);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Equal(asks, f.Msi.MediaDiskAsks);
    }

    [Fact]
    public void A_media_disk_answer_that_stays_an_error_is_asked_for_three_times()
    {
        var f = TwoCopiesBesideAMediaPackagePath(string.Empty);
        f.Msi.MediaDisksAnswer(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
        Assert.Equal(WalkRestarts.Attempts, f.Msi.MediaDiskAsks);
    }

    [Fact]
    public void A_list_shown_to_hold_no_media_source_keeps_no_copy_by_its_name()
    {
        var f = TwoCopiesBesideAMediaPackagePath(string.Empty);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
    }

    [Fact]
    public void A_list_with_a_media_source_and_no_media_package_path_keeps_no_more_while_Windows_follows_links_reached_through_a_network_path()
    {
        var f = TwoCopiesBesideAMediaPackagePath(string.Empty);
        f.Msi.HoldsMediaDisk(ProductA, null, MsiInstallContext.Machine);
        f.Msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
            ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
    }

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> installed from <see cref="DiscFolder"/> under
    /// <paramref name="packageName"/>, the folder recorded at <paramref name="where"/>: on the
    /// list, as the InstallSource alone, or as the media source used last alone. The package there
    /// will not identify, so a read of it keeps the copy.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyInstalledFromDriveE(string where, string packageName)
    {
        var f = ACopyBesideTheRecordedPackage();
        switch (where)
        {
            case "list":
                f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, DiscFolder);
                break;
            case "install source":
                f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, SetupFolder);
                f.Files.Answers(SetupFolder + packageName, FileIdentityRead.NamesNothing);
                f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, DiscFolder);
                break;
            default:
                f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, SetupFolder);
                f.Files.Answers(SetupFolder + packageName, FileIdentityRead.NamesNothing);
                f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
                    MsiInstallProperty.LastUsedSource, DiscFolder);
                f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
                    MsiInstallProperty.LastUsedType, "m");
                break;
        }

        f.Files.Answers(DiscFolder + packageName, FileIdentityRead.OpenRefused);
        return f;
    }

    [Theory]
    [InlineData("list")]
    [InlineData("install source")]
    [InlineData("used last")]
    public void A_package_under_a_drive_letter_with_no_drive_named_otherwise_than_the_copy_is_not_read(string where)
    {
        var f = ACopyInstalledFromDriveE(where, SetupName);

        var outcome = CheckWithDriveE(f, DriveType.NoRootDirectory)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolderWithNoDriveE).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(DiscFolder + SetupName, f.Files.Reads);
    }

    [Theory]
    [InlineData("list")]
    [InlineData("install source")]
    [InlineData("used last")]
    public void A_package_under_a_drive_letter_with_no_drive_keeps_only_the_copy_it_could_be_by_its_name(string where)
    {
        var f = ACopyInstalledFromDriveE(where, "c.msi");
        AddSecondCandidate(f);

        var screening = CheckWithDriveE(f, DriveType.NoRootDirectory)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
        Assert.Empty(screening.RootsGivenUp);
    }

    [Fact]
    public void A_package_under_a_drive_letter_with_no_drive_keeps_every_copy_while_Windows_follows_links_reached_through_a_network_path()
    {
        var f = ACopyInstalledFromDriveE("list", "c.msi");
        AddSecondCandidate(f);
        f.Msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
            ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        var screening = CheckWithDriveE(f, DriveType.NoRootDirectory)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.All(screening.InstalledCauses, cause => Assert.Equal(DeclaredProductInstalledCause.SourcePackageNotRuledOut, cause));
    }

    [Theory]
    [InlineData(DriveType.Unknown)]
    [InlineData(DriveType.CDRom)]
    [InlineData(DriveType.Removable)]
    public void A_package_on_a_drive_of_another_kind_that_will_not_answer_keeps_every_copy(DriveType eKind)
    {
        // A drive Windows reports as of no kind it names, and a disc drive or card reader that is
        // ready, whose package will not identify.
        var f = ACopyInstalledFromDriveE("list", "c.msi");
        AddSecondCandidate(f);

        var screening = CheckWithDriveE(f, eKind)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.All(screening.InstalledCauses, cause => Assert.Equal(DeclaredProductInstalledCause.SourcePackageNotRuledOut, cause));
    }

    [Theory]
    [InlineData("list", DriveType.CDRom)]
    [InlineData("install source", DriveType.CDRom)]
    [InlineData("used last", DriveType.CDRom)]
    [InlineData("list", DriveType.Removable)]
    public void A_package_on_an_empty_disc_drive_or_card_reader_named_otherwise_than_the_copy_is_not_read(
        string where, DriveType eKind)
    {
        var f = ACopyInstalledFromDriveE(where, SetupName);

        var outcome = CheckWithDriveE(f, eKind, eNotReady: true)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolderWithNoDriveE).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(DiscFolder + SetupName, f.Files.Reads);
    }

    [Theory]
    [InlineData(DriveType.CDRom)]
    [InlineData(DriveType.Removable)]
    public void An_empty_disc_drive_or_card_reader_keeps_only_the_copy_its_package_could_be_by_its_name(DriveType eKind)
    {
        // Two packages under E:, on the list and as the folder used last, and the drive is asked
        // once whether it is ready.
        var f = ACopyInstalledFromDriveE("list", "c.msi");
        AddSecondCandidate(f);
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedSource, @"E:\other\");
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.LastUsedType, "m");
        var asked = new List<string>();

        var screening = CheckWithDriveE(f, eKind, eNotReady: true, askedIfReady: asked)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
        Assert.Equal(["E:"], asked);
        Assert.Empty(screening.RootsGivenUp);
    }

    [Theory]
    [InlineData(DriveType.Fixed)]
    [InlineData(DriveType.Unknown)]
    public void A_drive_of_another_kind_is_not_asked_whether_it_is_ready_and_is_read_for_every_copy(DriveType eKind)
    {
        var f = ACopyInstalledFromDriveE("list", "c.msi");
        AddSecondCandidate(f);
        var asked = new List<string>();

        var screening = CheckWithDriveE(f, eKind, eNotReady: true, askedIfReady: asked)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.All(screening.InstalledCauses, cause => Assert.Equal(DeclaredProductInstalledCause.SourcePackageNotRuledOut, cause));
        Assert.Empty(asked);
    }

    [Fact]
    public void An_empty_disc_drive_keeps_every_copy_while_Windows_follows_links_reached_through_a_network_path()
    {
        var f = ACopyInstalledFromDriveE("list", "c.msi");
        AddSecondCandidate(f);
        f.Msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
            ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        var screening = CheckWithDriveE(f, DriveType.CDRom, eNotReady: true)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.All(screening.InstalledCauses, cause => Assert.Equal(DeclaredProductInstalledCause.SourcePackageNotRuledOut, cause));
    }

    [Fact]
    public void A_disc_drive_that_does_not_say_within_the_time_limit_whether_it_is_ready_is_given_up()
    {
        var f = ACopyInstalledFromDriveE("list", SetupName);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            SourceFolderTimeLimit = ShortLimit,
            DriveKindOf = drive => drive.StartsWith('E') ? DriveType.CDRom : DriveType.Fixed,
            DriveIsNotReadyOf = drive =>
            {
                if (drive.StartsWith('E')) Thread.Sleep(HeldFor);
                return true;
            },
        }.Screen([Package(Candidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesGivenUp),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([("E:", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
        Assert.DoesNotContain(DiscFolder + SetupName, f.Files.Reads);
    }

    [Fact]
    public void A_disc_put_back_before_the_check_made_just_before_a_Move_is_read_for_every_copy()
    {
        // The scan finds no drive at E: and lets the copy through; the next pass finds the disc
        // in, whose package is the copy itself, and keeps it.
        var f = ACopyInstalledFromDriveE("list", SetupName);

        var scan = CheckWithDriveE(f, DriveType.NoRootDirectory)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolderWithNoDriveE);
        f.Files.Opens(DiscFolder + SetupName, 1);
        var check = CheckWithDriveE(f, DriveType.CDRom)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, scan.Outcomes[0]);
        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtItsSources),
            (check.Outcomes[0], check.InstalledCauses[0]));
    }

    [Fact]
    public void A_file_kept_beside_a_second_copy_installed_from_a_drive_letter_with_no_drive_is_counted_by_name()
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, CandidateName, DiscFolder);
        f.Files.Answers(DiscFolder + CandidateName, FileIdentityRead.OpenRefused);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            {
                DriveKindOf = drive => drive.StartsWith('E') ? DriveType.NoRootDirectory : DriveType.Fixed,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolderWithNoDriveE);

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(Census(unruled: 1, unseenByName: 1), screening.CachedPackages);
    }

    // ---- A package in the drive whose file opens and gives no file id ----
    //
    // Such a package is ruled out where it is on another volume than the Installer folder,
    // both named by their GUID paths and serial numbers and the two different in both, and
    // keeps every copy otherwise.

    private const string InstallerVolume = @"\\?\Volume{0c0c0c0c-0000-0000-0000-000000000001}\";
    private const string DiscVolume = @"\\?\Volume{0e0e0e0e-0000-0000-0000-000000000002}\";
    private const uint InstallerSerial = 0x11111111;
    private const uint DiscSerial = 0x22222222;

    /// <summary>
    /// <see cref="ACopyInstalledFromDriveE"/> with E: in the drive, its package giving
    /// <paramref name="answer"/>, on the volume <paramref name="discVolume"/> with the serial
    /// number <paramref name="discSerial"/>, and the Installer folder on
    /// <paramref name="installerVolume"/> with <see cref="InstallerSerial"/>. A volume given as
    /// null is one the reader cannot name.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyBesideADiscInTheDrive(
        string where, string packageName, FileIdentityRead answer, string? discVolume, string? installerVolume,
        uint discSerial = DiscSerial)
    {
        var f = ACopyInstalledFromDriveE(where, packageName);
        f.Files.Answers(DiscFolder + packageName, answer);
        if (discVolume is not null) f.Files.OnVolume(DiscFolder + packageName, new VolumeName(discVolume, discSerial));
        if (installerVolume is not null) f.Files.OnVolume(InstallerFolder, new VolumeName(installerVolume, InstallerSerial));
        return f;
    }

    [Theory]
    [InlineData("list", DriveType.CDRom)]
    [InlineData("install source", DriveType.CDRom)]
    [InlineData("used last", DriveType.CDRom)]
    [InlineData("list", DriveType.Removable)]
    public void A_package_in_the_drive_that_gives_no_file_id_on_another_volume_lets_the_copy_through(
        string where, DriveType eKind)
    {
        var f = ACopyBesideADiscInTheDrive(where, SetupName, FileIdentityRead.IdentityUnavailable, DiscVolume, InstallerVolume);

        var outcome = CheckWithDriveE(f, eKind)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder, installerFolder: InstallerFolder)
            .Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Contains(DiscFolder + SetupName, f.Files.VolumeReads);
        Assert.Contains(InstallerFolder, f.Files.VolumeReads);
    }

    [Theory]
    [InlineData(InstallerVolume, InstallerVolume, DiscSerial)]
    [InlineData(@"\\?\volume{0c0c0c0c-0000-0000-0000-000000000001}\", InstallerVolume, DiscSerial)]
    [InlineData(DiscVolume, InstallerVolume, InstallerSerial)]
    [InlineData(null, InstallerVolume, DiscSerial)]
    [InlineData(DiscVolume, null, DiscSerial)]
    public void A_package_in_the_drive_that_gives_no_file_id_keeps_every_copy_unless_shown_on_another_volume(
        string? discVolume, string? installerVolume, uint discSerial)
    {
        // The same GUID path, in either spelling, with another serial number; another GUID path
        // with the same serial number; and a volume that cannot be named on either side.
        var f = ACopyBesideADiscInTheDrive(
            "list", SetupName, FileIdentityRead.IdentityUnavailable, discVolume, installerVolume, discSerial);

        var screening = CheckWithDriveE(f, DriveType.CDRom)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder, installerFolder: InstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcePackageNotRuledOut),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_package_in_the_drive_that_gives_no_file_id_keeps_every_copy_where_the_Installer_folder_is_not_given()
    {
        var f = ACopyBesideADiscInTheDrive("list", SetupName, FileIdentityRead.IdentityUnavailable, DiscVolume, InstallerVolume);

        var screening = CheckWithDriveE(f, DriveType.CDRom)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcePackageNotRuledOut),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.DoesNotContain(InstallerFolder, f.Files.VolumeReads);
    }

    [Theory]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.Faulted)]
    [InlineData(FileIdentityRead.NotAPath)]
    public void A_package_in_the_drive_that_will_not_open_keeps_every_copy_whatever_volume_it_is_on(FileIdentityRead answer)
    {
        var f = ACopyBesideADiscInTheDrive("list", SetupName, answer, DiscVolume, InstallerVolume);

        var screening = CheckWithDriveE(f, DriveType.CDRom)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder, installerFolder: InstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcePackageNotRuledOut),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(f.Files.VolumeReads);
    }

    [Fact]
    public void A_disc_in_the_drive_lets_every_copy_through_but_the_one_named_like_the_package()
    {
        // Installed from the disc, whose package gives no file id, with a media package path;
        // the second copy carries the package's own name. The list holds no media disk, so the
        // media package path alone keeps that copy.
        var f = ACopyBesideADiscInTheDrive("list", "c.msi", FileIdentityRead.IdentityUnavailable, DiscVolume, InstallerVolume);
        f.Msi.ListProperty(ProductA, isPatch: false, null, MsiInstallContext.Machine,
            MsiInstallProperty.MediaPackagePath, @"\sub\");
        f.Msi.HoldsNoMediaDisk(ProductA, null, MsiInstallContext.Machine);
        AddSecondCandidate(f);

        var screening = CheckWithDriveE(f, DriveType.CDRom)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder,
                installerFolder: InstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.ByName }, screening.InstalledCauses);
    }

    [Fact]
    public void A_per_user_managed_installation_s_list_is_read_under_its_account()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA, (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, Recorded);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);

        const string Key =
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\S-1-5-21-9-9-9-1001\Installer\Products\"
            + @"11111111111111111111111111111111\SourceList";
        const string Properties =
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\S-1-5-21-9-9-9-1001\Products\"
            + @"11111111111111111111111111111111\InstallProperties";
        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Equal(new[] { Key, Key + @"\Net", Key + @"\URL", Key + @"\Media", Properties }, f.Msi.Registry.Reads);
    }

    [Theory]
    [InlineData(@"S-1-5-21-9-9-9-1001\..\..")]
    [InlineData("s-1-5-21-9-9-9-1001")]
    [InlineData("S-")]
    public void A_copy_is_kept_when_its_account_will_not_make_a_key_name(string sid)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA, (sid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, sid, MsiInstallContext.UserManaged, Recorded);
        f.Msi.RecordsSources(ProductA, sid, MsiInstallContext.UserManaged, SetupName, SetupFolder);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
        Assert.Empty(f.Msi.Registry.Reads);
    }

    [Fact]
    public void Without_the_registry_reader_a_copy_is_kept_and_no_key_is_read()
    {
        var f = ACopyBesideTheRecordedPackage();

        // The check has no way to look, so it gives the verdict no cause.
        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk)
            .Screen(new[] { Package(Candidate) }, [], [], default, null, InInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.None),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(f.Msi.Registry.Reads);
    }

    [Fact]
    public void The_composition_root_gives_the_check_its_registry_reader()
    {
        using var services = new ServiceCollection().AddInstallerCleanCore().BuildServiceProvider();

        var check = Assert.IsType<DeclaredProductCheck>(services.GetRequiredService<IDeclaredProductCheck>());

        Assert.True(check.ReadsSourceListKeys);
    }

    [Fact]
    public void Without_the_file_readers_no_recorded_package_is_read()
    {
        // The same fixture as the tests above, which scripts every read, handed to a
        // check built without its two file readers. Nothing may be read: the
        // assertions below are that the package reads and the identity reads never
        // happened.
        var f = ACopyBesideTheRecordedPackage();

        // The check has no way to look, so it gives the verdict no cause.
        var screening = ScriptedCheck(f.Msi, f.Packages)
            .Screen(new[] { Package(Candidate) }, [], []);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.None),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(f.Msi.PackageReads);
        Assert.Empty(f.Files.Reads);
    }

    [Fact]
    public void Two_copies_of_one_product_ask_Windows_once_and_are_each_compared()
    {
        const string SecondCopy = @"C:\Windows\Installer\a2.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Packages.Declares(SecondCopy, ProductA);
        f.Files.Opens(SecondCopy, 5);
        f.Disk.AddFile(SecondCopy, new MockFileData(new byte[100]));

        var outcomes = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Package(Candidate), Package(SecondCopy) }, [], [], default, null, InInstallerFolder).Outcomes;

        Assert.All(outcomes, o => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, o));
        Assert.Single(f.Msi.Asked);
        Assert.Single(f.Msi.PackageReads);
        Assert.Contains(Candidate, f.Files.Reads);
        Assert.Contains(SecondCopy, f.Files.Reads);
    }

    [Fact]
    public void The_composition_root_gives_the_check_both_file_readers()
    {
        // Constructed by hand everywhere else in this file. Without both readers the
        // check keeps every copy of an installed product, and nothing on any screen
        // would show that it had stopped comparing.
        using var services = new ServiceCollection().AddInstallerCleanCore().BuildServiceProvider();

        var check = Assert.IsType<DeclaredProductCheck>(services.GetRequiredService<IDeclaredProductCheck>());

        Assert.True(check.ComparesRecordedPackages);
    }

    // ---- The folder the installation was installed from ----
    //
    // Each installation of a product records the folder its package was installed from
    // as its InstallSource, and the check compares that folder as one more source
    // whether or not the list still holds it, read through the API and from the
    // installation's InstallProperties key. In the fixture it is the list's own first
    // entry, which is how Windows Installer records it at install, and the copy is let
    // through. Each test below changes one thing and leaves the list holding the
    // fixture's entry alone, so every keeping test is kept by the InstallSource.

    private const string OtherFolder = @"D:\Other\";
    private const string OtherPackage = @"D:\Other\setup.msi";

    [Fact]
    public void The_Installer_folder_as_the_folder_its_product_was_installed_from_keeps_the_copy_it_opens_as()
    {
        // The package there is setup.msi, a second copy of product A; the first copy is
        // another file.
        const string Named = @"C:\Windows\Installer\setup.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, InstallerFolder + @"\");
        f.Packages.Declares(Named, ProductA);
        f.Files.Opens(Named, 5);
        f.Disk.AddFile(Named, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(Named)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtItsSources }, screening.InstalledCauses);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_in_the_folder_its_product_was_installed_from_is_the_copy_itself()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, OtherFolder);
        f.Files.Opens(OtherPackage, 1);

        AssertKeptFor(DeclaredProductInstalledCause.IsAtItsSources, f);
    }

    [Fact]
    public void A_copy_is_kept_when_the_package_in_the_folder_its_product_was_installed_from_will_not_identify()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        AssertKeptFor(DeclaredProductInstalledCause.SourcePackageNotRuledOut, f);
    }

    [Fact]
    public void A_copy_is_let_through_when_the_package_in_the_folder_its_product_was_installed_from_is_another_file()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, OtherFolder);
        f.Files.Opens(OtherPackage, 9);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(OtherPackage, f.Files.Reads);
    }

    [Theory]
    [InlineData(OtherFolder)]
    [InlineData(@"D:\Other")]
    public void A_copy_is_let_through_when_the_folder_its_product_was_installed_from_holds_no_package(string folder)
    {
        // A folder on a drive, and the same folder without its closing '\'. A folder on
        // the network is read by name, in the tests at the end.
        var package = (folder.EndsWith('\\') ? folder : folder + @"\") + SetupName;
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, folder);
        f.Files.Answers(package, FileIdentityRead.NamesNothing);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(package, f.Files.Reads);
    }

    [Fact]
    public void The_package_in_the_folder_its_product_was_installed_from_is_read_once_where_the_list_holds_the_folder()
    {
        var f = ACopyBesideTheRecordedPackage();

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Single(f.Files.Reads, path => path == SetupPackage);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_copy_is_let_through_when_the_installation_records_no_InstallSource(bool asAnEmptyValue)
    {
        // The API answers an empty value, or that the record does not carry the property,
        // and the key holds no InstallSource.
        var f = ACopyBesideTheRecordedPackage();
        if (asAnEmptyValue)
            f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, "");
        else
            f.Msi.InstallSourceAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.UnknownProperty);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(ProductAProperties, f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_the_InstallSource_will_not_read()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.InstallSourceAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public void A_copy_is_kept_when_the_InstallProperties_key_is_not_read(RegistryKeyPresence presence)
    {
        // The package code the installation records does not read, so a key that is not there
        // is not taken as one holding no InstallSource, and one that will not read was not read.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAProperties, presence);
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.UnknownProperty);

        AssertKeptFor(presence == RegistryKeyPresence.Absent
            ? DeclaredProductInstalledCause.SourcesRegistryDiffers
            : DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Theory]
    [InlineData(OtherFolder)]
    [InlineData(@"d:\setup\")]
    [InlineData(@"D:\Setup")]
    [InlineData("")]
    public void A_copy_is_compared_with_the_InstallSource_the_InstallProperties_key_holds_beside_the_API_s(string stored)
    {
        // The API answers the fixture's own folder, and the key another or none. The package
        // in each folder named is compared.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAProperties, Sz(MsiInstallProperty.InstallSource, stored));
        var package = stored.Length == 0 ? SetupPackage : (stored.EndsWith('\\') ? stored : stored + @"\") + SetupName;

        AssertLetThroughBesideAKeptCopy(f, package);
        Assert.Contains(package, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_compared_with_the_API_s_InstallSource_where_the_InstallProperties_key_holds_none()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, OtherFolder);
        f.Msi.Registry.Holds(ProductAProperties);

        AssertLetThroughBesideAKeptCopy(f, OtherPackage);
    }

    [Theory]
    [InlineData(OtherFolder)]
    [InlineData("http://localhost/setup/")]
    public void A_copy_is_compared_with_an_InstallSource_the_InstallProperties_key_holds_as_a_REG_EXPAND_SZ_with_no_variable(
        string folder)
    {
        // Expansion leaves text holding no '%' as it stands, so the key's text is the folder,
        // and a web address names none.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, folder);
        f.Msi.Registry.Holds(ProductAProperties, ExpandSz(MsiInstallProperty.InstallSource, folder));

        AssertLetThroughBesideAKeptCopy(f, folder == OtherFolder ? OtherPackage : SetupPackage);
    }

    [Fact]
    public void A_copy_is_kept_when_the_InstallProperties_key_holds_the_InstallSource_as_a_REG_EXPAND_SZ_naming_a_variable()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAProperties, ExpandSz(MsiInstallProperty.InstallSource, @"%SystemDrive%\Setup\"));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    [Theory]
    [InlineData("http://localhost/setup/")]
    [InlineData("https://server/set%25up/")]
    public void A_copy_is_let_through_when_the_folder_its_product_was_installed_from_is_a_web_address(string folder)
    {
        // No folder is compared for it, so no package is read there.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, folder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.DoesNotContain(f.Files.Reads, read => read.Contains("//", StringComparison.Ordinal));
    }

    [Fact]
    public void A_copy_is_kept_when_the_InstallProperties_key_holds_the_InstallSource_as_a_value_of_another_type()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAProperties, Dword(MsiInstallProperty.InstallSource));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    [Fact]
    public void A_copy_is_compared_with_the_InstallSource_the_InstallProperties_key_holds_where_the_API_answers_none()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.InstallSourceAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.UnknownProperty);
        f.Msi.Registry.Holds(ProductAProperties, Sz(MsiInstallProperty.InstallSource, OtherFolder));

        AssertLetThroughBesideAKeptCopy(f, OtherPackage);
    }

    [Theory]
    [InlineData(@"D:\%SETUP%\", DeclaredProductInstalledCause.SourcesFormVariable)]
    [InlineData("D:\\Set\0up\\", DeclaredProductInstalledCause.SourcesFormOther)]
    public void A_copy_is_kept_when_the_folder_its_product_was_installed_from_holds_a_variable_or_a_null(
        string folder, DeclaredProductInstalledCause cause)
    {
        // Each is a folder on a drive holding no package, so only the '%' or the null keeps
        // the copy.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, folder);
        f.Files.Answers(folder + SetupName, FileIdentityRead.NamesNothing);

        AssertHeldByNameFor(cause, f);
    }

    [Theory]
    [InlineData("file:///D:/Other/")]
    [InlineData("ftp://server/setup/")]
    [InlineData(@"Other\")]
    [InlineData(@"D:Other\")]
    [InlineData(@"\Other\")]
    [InlineData("D:/Other/")]
    public void A_copy_is_kept_when_the_folder_its_product_was_installed_from_starts_neither_with_a_drive_letter_a_colon_and_a_backslash_nor_with_two_backslashes(
        string folder)
    {
        // Each names no package the file reader knows of, so only its form keeps the copy.
        var package = (folder.EndsWith('\\') ? folder : folder + @"\") + SetupName;
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, folder);
        f.Files.Answers(package, FileIdentityRead.NamesNothing);

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    // ---- Both readings of a source list, carried together ----
    //
    // Where the API and the registry hold a program's sources differently, every folder and
    // every package name either reading gives is compared. Each test below sets up one shape
    // only the registry reading names, or one that keeps the copy whichever reading holds it.

    [Fact]
    public void A_copy_is_kept_where_a_network_value_whose_name_is_not_a_number_holds_the_folder_its_package_is_in()
    {
        const string OtherCopy = @"C:\Windows\Installer\other.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder), ExpandSz("x", OtherFolder));
        f.Files.Opens(OtherPackage, 1);
        f.Packages.Declares(OtherCopy, ProductA);
        f.Files.Opens(OtherCopy, 8);
        f.Disk.AddFile(OtherCopy, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(OtherCopy)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.IsAtItsSources, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
    }

    [Fact]
    public void A_copy_named_as_the_package_in_a_network_folder_the_key_holds_past_a_gap_is_kept_by_its_name()
    {
        // The package name is the candidate's own, and the folder on the share is the third
        // value of the network key with no second, which the API's walk does not reach. The
        // package there does not open, so the candidate it could be is kept, and a copy named
        // otherwise is let through without it being read.
        const string NamedOtherwise = @"C:\Windows\Installer\other.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, SetupFolder);
        f.Files.Answers(SetupFolder + CandidateName, FileIdentityRead.NamesNothing);
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder), ExpandSz("3", NasFolder));
        f.Files.Answers(NasFolder + CandidateName, FileIdentityRead.OpenRefused);
        f.Packages.Declares(NamedOtherwise, ProductA);
        f.Files.Opens(NamedOtherwise, 8);
        f.Disk.AddFile(NamedOtherwise, new MockFileData(new byte[100]));

        var screening = CheckBesideASource(f)
            .Screen([Package(Candidate), Package(NamedOtherwise)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.ByName, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
    }

    [Fact]
    public void A_copy_is_kept_when_a_network_value_the_API_does_not_return_names_a_variable()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder), ExpandSz("2", @"%SystemDrive%\Setup\"));

        AssertHeldByNameFor(DeclaredProductInstalledCause.SourcesFormVariable, f);
    }

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> with product A's installation listed, recording
    /// no cached package, with no <c>InstallProperties</c> key, and its record answering with
    /// <see cref="OrdinaryRecordedPackageCode"/> and the InstanceType given, both through the API
    /// and in its product key. The copy carries <see cref="AnotherPackageCode"/>.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ACopyBesideAnInstallationWithNoInstallPropertiesKey(
        string instanceType = "0")
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, string.Empty);
        f.Msi.Registry.Answers(ProductAProperties, RegistryKeyPresence.Absent);
        f.Msi.AnswersItsOwnRecord(ProductA, null, MsiInstallContext.Machine, instanceType);
        f.Packages.CarriesPackageCode(Candidate, AnotherPackageCode);
        return f;
    }

    /// <summary>Product A's one installation, per machine, as the scan lists it.</summary>
    private static readonly ListedInstallation[] ProductAListed =
        [new ListedInstallation(ProductA, null, (int)MsiInstallContext.Machine, false)];

    /// <summary>
    /// Screens <see cref="Candidate"/> beside <see cref="KeptCopy"/>, a copy of product A carrying
    /// <paramref name="keptCopysCode"/>, with <paramref name="listed"/> as the scan's list, and
    /// returns the two verdicts and causes.
    /// </summary>
    private static (DeclaredProductOutcome, DeclaredProductInstalledCause)[] ScreenBesideACopyCarrying(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        string? keptCopysCode,
        IReadOnlyList<ListedInstallation> listed)
    {
        f.Packages.Declares(KeptCopy, ProductA);
        f.Packages.CarriesPackageCode(KeptCopy, keptCopysCode);
        f.Files.Opens(KeptCopy, 7);
        f.Disk.AddFile(KeptCopy, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(KeptCopy)], listed, [], default, null, InInstallerFolder);
        return screening.Outcomes.Zip(screening.InstalledCauses, (outcome, cause) => (outcome, cause)).ToArray();
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    public void An_installation_with_no_InstallProperties_key_keeps_the_copy_carrying_its_recorded_package_code_alone(
        string instanceType)
    {
        // Its recorded package code reads through the API and from its product key, so the
        // absent key is read as holding no InstallSource and its sources are compared. Its lost
        // cached package carries that code, and the copy carrying it is kept, an ordinary
        // installation by its record and one of another InstanceType once its sources release it.
        var f = ACopyBesideAnInstallationWithNoInstallPropertiesKey(instanceType);

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
                (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt),
            },
            ScreenBesideACopyCarrying(f, OrdinaryRecordedPackageCode, ProductAListed));
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    // ---- The files kept because sources did not settle, counted for the report ----

    private static SourcesHolds HoldsOfTheCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        IReadOnlyList<ListedInstallation>? installations = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Package(Candidate) }, installations ?? [], [], default, null, InInstallerFolder).SourcesHolds;

    [Fact]
    public void A_file_kept_for_a_source_list_key_that_is_not_there_is_counted_at_that_place()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey, RegistryKeyPresence.Absent);

        var holds = HoldsOfTheCopy(f);

        Assert.Equal((1, 0, 0), (holds.DifferAtSourceListKey, holds.DifferAtInstallPropertiesKey, holds.DifferAtInstallSource));
        Assert.Equal(1, holds.UnsettledPrograms);
        // Every file kept for sources that did not settle lands in one of the three parts.
        Assert.Equal(1, holds.UnsettledRecordUnread + holds.UnsettledCarriesRecordedPackageCode + holds.UnsettledPackageCodeUnread);
    }

    [Fact]
    public void A_file_kept_because_the_source_list_would_not_read_is_in_none_of_the_sources_counts()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Answers(ProductAKey, RegistryKeyPresence.Unreadable);

        var holds = HoldsOfTheCopy(f);

        // A read that failed did not answer, and is not one of the refusals of an installation's own sources.
        Assert.Equal((0, 0, 0), (holds.DifferAtSourceListKey, holds.DifferAtInstallPropertiesKey, holds.DifferAtInstallSource));
        Assert.Equal(0, holds.UnsettledPrograms);
    }

    [Fact]
    public void Files_kept_for_a_missing_install_properties_key_are_counted_at_that_place_and_the_record_less_one_carries_its_code()
    {
        var f = ACopyBesideAnInstallationWithNoInstallPropertiesKey();
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);
        f.Msi.Registry.Holds(ProductAPublishedKey);

        var holds = HoldsOfTheCopy(f, ProductAListed);

        Assert.Equal((0, 1, 0), (holds.DifferAtSourceListKey, holds.DifferAtInstallPropertiesKey, holds.DifferAtInstallSource));
        Assert.Equal(1, holds.UnsettledPrograms);
        Assert.Equal(1, holds.UnsettledRecordUnread);
        Assert.Equal(0, holds.UndeclaredPackageCodes);
    }

    [Fact]
    public void A_file_kept_because_an_installation_with_no_source_list_holds_another_InstallSource_than_Windows_answers_is_counted_at_that_place()
    {
        // The installation records no cached package and has no source list, so its InstallSource
        // is read through the API and from its InstallProperties key, and the two differ.
        var f = ARegistrationWithNoSourceListInstalledFrom(SetupFolder);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);
        f.Msi.Registry.Holds(OfficeFeaturesInstallProperties,
            Sz("DisplayName", "Office"), Sz(MsiInstallProperty.InstallSource, OtherFolder));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);
        var holds = screening.SourcesHolds;

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesRegistryDiffers),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal((0, 0, 1), (holds.DifferAtSourceListKey, holds.DifferAtInstallPropertiesKey, holds.DifferAtInstallSource));
        // The three places add up to the files kept because the registry differs.
        Assert.Equal(
            screening.InstalledCauses.Count(c => c == DeclaredProductInstalledCause.SourcesRegistryDiffers),
            holds.DifferAtSourceListKey + holds.DifferAtInstallPropertiesKey + holds.DifferAtInstallSource);
        Assert.Equal(1, holds.UnsettledPrograms);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    public void A_file_kept_for_the_package_code_of_an_installation_with_a_record_is_counted_with_its_code_and_length_and_is_not_record_less(
        string instanceType)
    {
        var f = ACopyBesideAnInstallationWithNoInstallPropertiesKey(instanceType);
        f.Packages.Declares(KeptCopy, ProductA);
        f.Packages.CarriesPackageCode(KeptCopy, OrdinaryRecordedPackageCode);
        f.Files.Opens(KeptCopy, 7);
        f.Disk.AddFile(KeptCopy, new MockFileData(new byte[100]));

        var holds = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate), Package(KeptCopy)], ProductAListed, [], default, null, InInstallerFolder)
            .SourcesHolds;

        // The installation is found by what its record shows, and the check does not read its InstallProperties key.
        Assert.Equal((1, 1, 0), (holds.UndeclaredPackageCodes, holds.UndeclaredPackageCodesAndSizes, holds.UndeclaredRecordLess));
        Assert.Equal(0, holds.UnsettledPrograms);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void An_installation_with_no_InstallProperties_key_keeps_every_copy_where_its_recorded_package_code_does_not_read(
        bool throughTheApi)
    {
        // The API's read of the package code fails, or the product key holds none.
        var f = ACopyBesideAnInstallationWithNoInstallPropertiesKey();
        if (throughTheApi) f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);
        else f.Msi.Registry.Holds(ProductAPublishedKey);

        Assert.All(
            ScreenBesideACopyCarrying(f, AnotherPackageCode, ProductAListed),
            verdict => Assert.Equal(
                (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesRegistryDiffers),
                verdict));
    }

    [Fact]
    public void A_copy_is_let_through_beside_an_installation_whose_InstallProperties_key_holds_nothing()
    {
        // The key is there and holds no value, so it names no InstallSource, and the API's is
        // compared.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Registry.Holds(ProductAProperties);

        AssertLetThroughBesideAKeptCopy(f, SetupPackage);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_registration_with_no_package_to_open_keeps_the_copy_carrying_its_recorded_package_code(bool listed)
    {
        // Office's feature registration, answering with a package code through the API and in its
        // product key. Its lost cached package carries the code, and only that copy is kept, whether
        // the registration is found through the scan's list or answers for the copy's own code.
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Msi.PackageCodeAnswers(OfficeFeatures, null, MsiInstallContext.Machine, MsiError.Success,
            OrdinaryRecordedPackageCode);
        const string Carrying = @"C:\Windows\Installer\kept.msi";
        f.Packages.Declares(Carrying, listed ? ProductA : OfficeFeatures);
        f.Packages.CarriesPackageCode(Carrying, OrdinaryRecordedPackageCode);
        f.Files.Opens(Carrying, 7);
        f.Disk.AddFile(Carrying, new MockFileData(new byte[100]));
        if (!listed)
        {
            f.Packages.Declares(Candidate, OfficeFeatures);
            f.Msi.Installed(OfficeFeatures);
        }

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate), Package(Carrying)], listed ? f.Listed : [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[]
            {
                listed ? DeclaredProductOutcome.DeclaredProductNotInstalled : DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
                DeclaredProductOutcome.DeclaredProductInstalled,
            },
            screening.Outcomes);
        Assert.Equal(DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt, screening.InstalledCauses[1]);

        // The registration has no package to open and no InstallProperties key, and the copy carries its code.
        var holds = screening.SourcesHolds;
        Assert.Equal((1, 1, 1), (holds.UndeclaredPackageCodes, holds.UndeclaredPackageCodesAndSizes, holds.UndeclaredRecordLess));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_registration_with_no_package_to_open_keeps_every_copy_where_its_recorded_package_code_does_not_read(
        bool listed)
    {
        // The API's read fails, so nothing says which copy is its lost cached package. A record
        // that holds no package code at all keeps nothing (Offices_feature_registration_keeps_nothing).
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Msi.PackageCodeAnswers(OfficeFeatures, null, MsiInstallContext.Machine, MsiError.AccessDenied);
        if (!listed)
        {
            f.Packages.Declares(Candidate, OfficeFeatures);
            f.Msi.Installed(OfficeFeatures);
        }

        var recorded = new List<string>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], listed ? f.Listed : [], [], default, (_, cause) => recorded.Add(cause),
                InInstallerFolder);

        Assert.Equal(
            listed
                ? (DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductInstalledCause.None)
                : (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.MissingPackageCodeUnread),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        if (listed)
            Assert.Equal(
                new[] { DeclaredProductCheck.NoPackageToOpenLinksCause + DeclaredProductCheck.NoPackageToOpenDetail },
                recorded);
    }

    [Fact]
    public void A_registration_with_no_package_to_open_keeps_every_copy_where_its_two_package_codes_do_not_both_read()
    {
        // The API answers a package code and the product key holds one that is no GUID.
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Msi.PackageCodeAnswers(OfficeFeatures, null, MsiInstallContext.Machine, MsiError.Success,
            OrdinaryRecordedPackageCode);
        f.Msi.Registry.Holds(@"SOFTWARE\Classes\Installer\Products\99E80CA9B0328E74791254777B1F42AE",
            Sz(MsiInstallProperty.PackageCode, "not a code"));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
    }

    // ---- The package code and the package name, where a program's sources do not settle ----
    //
    // Windows Installer opens at a source only the file the package name names, whatever package code
    // it carries, and the lost cached copy of an installation carries the code it records. So where
    // the sources do not settle, a copy carrying a recorded code is kept, so is one that could be named
    // as a package name of the refused installation, and any other is let through from that hold and
    // goes on to every other comparison. Where the package names do not read as plain names, every copy
    // is kept. Each fixture refuses the sources for one reason and records a package code that reads.

    /// <summary>The <c>Patches</c> key of the key <paramref name="code"/> is published under per machine.</summary>
    private static string PublishedPatchesKey(string code) =>
        @"SOFTWARE\Classes\Installer\Products\" + ScriptedMsiProducts.PackedForTheFake(code) + @"\Patches";

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> with product A's sources refused for
    /// <paramref name="shape"/>, its installation recording <see cref="OrdinaryRecordedPackageCode"/>,
    /// which its cached package carries as well. The copy carries
    /// <see cref="AnotherPackageCode"/>. The cause the sources are refused for is returned.
    /// </summary>
    private static DeclaredProductInstalledCause RefuseTheSources(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        string shape)
    {
        f.Msi.AnswersItsOwnRecord(ProductA, null, MsiInstallContext.Machine);
        f.Packages.CarriesPackageCode(Recorded, OrdinaryRecordedPackageCode);
        f.Packages.CarriesPackageCode(Candidate, AnotherPackageCode);
        var usedLast = ExpandSz(MsiInstallProperty.LastUsedSource, "n;1;" + SetupFolder);
        if (shape is "InstallSource a REG_DWORD" or "a network value naming a variable"
            or "a URL that is no web address" or "a media package path that is not a string")
            FollowsRemoteLinks(f.Msi);
        switch (shape)
        {
            case "package name a REG_EXPAND_SZ":
                f.Msi.Registry.Holds(ProductAKey, ExpandSz(MsiInstallProperty.PackageName, SetupName), usedLast);
                return DeclaredProductInstalledCause.SourcesFormPackageName;
            case "no package name":
                f.Msi.Registry.Holds(ProductAKey, usedLast);
                return DeclaredProductInstalledCause.SourcesFormPackageName;
            case "package name a REG_DWORD":
                f.Msi.Registry.Holds(ProductAKey, Dword(MsiInstallProperty.PackageName), usedLast);
                return DeclaredProductInstalledCause.SourcesFormPackageName;
            case "InstallSource a REG_DWORD":
                f.Msi.Registry.Holds(ProductAProperties, Dword(MsiInstallProperty.InstallSource));
                return DeclaredProductInstalledCause.SourcesFormOther;
            case "a network value naming a variable":
                f.Msi.Registry.Holds(ProductAKey + @"\Net", ExpandSz("1", SetupFolder), ExpandSz("2", @"%TEMP%\Setup\"));
                return DeclaredProductInstalledCause.SourcesFormVariable;
            case "a URL that is no web address":
                f.Msi.RecordsUrls(ProductA, isPatch: false, null, MsiInstallContext.Machine, "ftp://server/setup/");
                return DeclaredProductInstalledCause.SourcesFormUrl;
            case "a media package path that is not a string":
                f.Msi.Registry.Holds(ProductAKey + @"\Media", Sz("1", ";"), Dword("MediaPackage"));
                return DeclaredProductInstalledCause.SourcesFormMedia;
            case "a package name holding a folder":
                f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, @"sub\" + SetupName, SetupFolder);
                return DeclaredProductInstalledCause.SourcesFormPackageName;
            case "a package name naming a variable":
                f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "%PACKAGE%.msi", SetupFolder);
                return DeclaredProductInstalledCause.SourcesFormPackageName;
            case "no SourceList key":
                f.Msi.Registry.Answers(ProductAKey, RegistryKeyPresence.Absent);
                return DeclaredProductInstalledCause.SourcesRegistryDiffers;
            case "a package that will not identify":
                f.Files.Answers(SetupPackage, FileIdentityRead.OpenRefused);
                return DeclaredProductInstalledCause.SourcePackageNotRuledOut;
            case "nothing else":
                return DeclaredProductInstalledCause.None;
            default:
                throw new ArgumentOutOfRangeException(nameof(shape), shape, null);
        }
    }

    [Theory]
    [InlineData("InstallSource a REG_DWORD")]
    [InlineData("a network value naming a variable")]
    [InlineData("a URL that is no web address")]
    [InlineData("a media package path that is not a string")]
    [InlineData("a package that will not identify")]
    public void Where_the_sources_do_not_settle_a_copy_carrying_another_package_code_is_let_through_and_one_carrying_the_recorded_code_is_kept(
        string shape)
    {
        var f = ACopyBesideTheRecordedPackage();
        var cause = RefuseTheSources(f, shape);

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
                (DeclaredProductOutcome.DeclaredProductInstalled, cause),
            },
            ScreenBesideACopyCarrying(f, OrdinaryRecordedPackageCode, []));
    }

    [Theory]
    [InlineData("package name a REG_EXPAND_SZ")]
    [InlineData("no package name")]
    [InlineData("package name a REG_DWORD")]
    [InlineData("a package name holding a folder")]
    [InlineData("a package name naming a variable")]
    [InlineData("no SourceList key")]
    public void Where_the_sources_do_not_settle_and_the_package_names_are_not_plain_names_every_copy_is_kept(
        string shape)
    {
        var f = ACopyBesideTheRecordedPackage();
        var cause = RefuseTheSources(f, shape);

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductInstalled, cause),
                (DeclaredProductOutcome.DeclaredProductInstalled, cause),
            },
            ScreenBesideACopyCarrying(f, OrdinaryRecordedPackageCode, []));
    }

    [Theory]
    [InlineData("InstallSource a REG_DWORD")]
    [InlineData("a network value naming a variable")]
    [InlineData("a URL that is no web address")]
    [InlineData("a media package path that is not a string")]
    [InlineData("a package that will not identify")]
    public void Where_the_sources_do_not_settle_a_copy_named_as_the_package_is_kept_whatever_its_package_code(
        string shape)
    {
        var f = ACopyBesideTheRecordedPackage();
        RefuseTheSources(f, shape);
        // The copy's short name is the package name, so the name opens the copy.
        f.Files.Opens(InstallerFolder + @"\" + SetupName, 1);
        var check = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry);

        var screening = check.Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Theory]
    [InlineData("a.msi", true)]
    [InlineData("other.msi", false)]
    public void Where_the_Installer_folder_is_not_read_for_a_root_given_up_a_copy_named_as_the_package_is_kept(
        string packageName, bool kept)
    {
        // The source list names a folder on C: that does not answer, and the Installer folder, which is
        // on C: as well and so is not read. A source that a repair runs from can be the copy itself,
        // whatever package code it carries.
        var f = ACopyBesideTheRecordedPackage();
        RefuseTheSources(f, "nothing else");
        const string HeldFolder = @"C:\Setup\";
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, HeldFolder, InstallerFolder + @"\");
        using var held = new HeldFileIdentities(f.Files);
        held.Holds(HeldFolder + packageName, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, held, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            kept
                ? (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName)
                : (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([("C:", kept ? 1 : 0)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
        Assert.Equal(kept ? 0 : 1, screening.SourcesHolds.UnsettledLetThrough);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Where_the_sources_do_not_settle_a_copy_whose_package_code_does_not_read_is_kept_unless_it_has_no_Revision_Number(
        bool noRevisionNumber)
    {
        var f = ACopyBesideTheRecordedPackage();
        RefuseTheSources(f, "a network value naming a variable");
        f.Packages.CarriesPackageCode(Candidate, null);
        if (noRevisionNumber) f.Packages.HasNoRevisionNumber(Candidate);

        if (noRevisionNumber) Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        else AssertKeptFor(DeclaredProductInstalledCause.SourcesFormVariable, f);
    }

    [Fact]
    public void Where_the_sources_do_not_settle_a_copy_carrying_the_package_code_its_cached_package_carries_is_kept()
    {
        // The cached package carries another code than the record holds, and both are kept.
        const string CachedCode = "{CAC4ED00-0000-0000-0000-00000000C0DE}";
        var f = ACopyBesideTheRecordedPackage();
        RefuseTheSources(f, "a network value naming a variable");
        f.Packages.CarriesPackageCode(Recorded, CachedCode);

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
                (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesFormVariable),
            },
            ScreenBesideACopyCarrying(f, CachedCode, []));
    }

    [Fact]
    public void Where_the_sources_do_not_settle_every_copy_is_kept_while_any_installation_s_recorded_package_code_does_not_read()
    {
        // Two installations of product A, the second per user in the account the check runs as,
        // whose record holds no package code that reads.
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        RefuseTheSources(f, "a network value naming a variable");
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserUnmanaged, MsiError.UnknownProperty);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormVariable, f, runningAccount: new Account(UserSid));
        Assert.Contains((MsiInstallProperty.PackageCode, ProductA, (string?)UserSid, MsiInstallContext.UserUnmanaged),
            f.Msi.RecordReads);
    }

    [Fact]
    public void Where_the_sources_do_not_settle_a_patched_installation_s_recorded_package_code_stands_in_for_them_as_any_other_s()
    {
        // A patch is registered for the installation, to Windows Installer and in its published
        // Patches key. The recorded package code stands for the lost cached copy whether or not a
        // patch is applied, and neither copy is named as the package, so the copy carrying another
        // code is let through and the one carrying the recorded code is kept, and no patch is asked
        // about.
        const string PackedPatch = "0A1B2C3D4E5F60718293A4B5C6D7E8F9";
        var f = ACopyBesideTheRecordedPackage();
        var cause = RefuseTheSources(f, "a network value naming a variable");
        f.Msi.InstallationsPatchesAnswer(ProductA, null, MsiInstallContext.Machine, MsiError.Success);
        // A patch planted in the published Patches key, which the check never reads.
        f.Msi.Registry.Holds(PublishedPatchesKey(ProductA),
            Sz(PackedPatch, ""), new RegistryValue("Patches", RegistryValueKind.MultiString, null));

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
                (DeclaredProductOutcome.DeclaredProductInstalled, cause),
            },
            ScreenBesideACopyCarrying(f, OrdinaryRecordedPackageCode, []));
        Assert.Empty(f.Msi.InstallationPatchAsks);
        Assert.DoesNotContain(PublishedPatchesKey(ProductA), f.Msi.Registry.Reads);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Where_the_sources_do_not_settle_the_package_codes_stand_in_for_them_only_where_the_system_keeps_no_per_user_list(
        bool systemsListThere)
    {
        // The per-machine installation's own list refuses, so S-1-5-18's own per-user list of the
        // code, read after it, is not read, and the per-user installation it belongs to records a
        // package code and patches the codes read here do not cover.
        var f = ACopyBesideTheRecordedPackage();
        var cause = RefuseTheSources(f, "a network value naming a variable");
        if (systemsListThere)
        {
            f.Msi.Registry.Holds(SystemsOwnListOfA, Sz(MsiInstallProperty.PackageName, "a.msi"));
            foreach (var key in new[] { "Net", "URL", "Media" })
                f.Msi.Registry.Answers(SystemsOwnListOfA + @"\" + key, RegistryKeyPresence.Absent);
        }

        if (systemsListThere) AssertKeptFor(cause, f);
        else Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(SystemsOwnListOfA, f.Msi.Registry.Reads);
    }

    [Fact]
    public void Where_the_systems_own_per_user_source_list_does_not_settle_every_copy_is_kept_whatever_its_package_code()
    {
        // That installation has a product key and a recorded package code of its own, which are
        // not read.
        var f = ACopyBesideTheRecordedPackage();
        RefuseTheSources(f, "nothing else");
        f.Msi.Registry.Holds(SystemsOwnListOfA, Sz(MsiInstallProperty.PackageName, "a.msi"));
        f.Msi.Registry.Holds(SystemsOwnListOfA + @"\Net", ExpandSz("1", @"%SystemRoot%\Installer\"));

        AssertKeptFor(DeclaredProductInstalledCause.SourcesFormOther, f);
    }

    [Theory]
    [InlineData("a network key that will not read")]
    [InlineData("another account's per-user unmanaged installation")]
    [InlineData("an InstallProperties key holding a cached package")]
    public void Where_the_sources_did_not_answer_every_copy_is_kept_whatever_its_package_code(string shape)
    {
        var f = shape == "another account's per-user unmanaged installation"
            ? ACopyBesideAPerUserUnmanagedInstallation()
            : ACopyBesideTheRecordedPackage();
        RefuseTheSources(f, "nothing else");
        var cause = DeclaredProductInstalledCause.SourcesWouldNotRead;
        switch (shape)
        {
            case "a network key that will not read":
                f.Msi.Registry.Answers(ProductAKey + @"\Net", RegistryKeyPresence.Unreadable);
                break;
            case "another account's per-user unmanaged installation":
                // Its record is not read either, so no package code of its stands in for its
                // sources.
                cause = DeclaredProductInstalledCause.SourcesPerUserUnmanaged;
                break;
            default:
                f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, string.Empty);
                PropertiesShow(f.Msi.Registry, ProductAProperties, PropertiesFault.HoldsACachedPackage);
                cause = DeclaredProductInstalledCause.NoneRecordedRegistryDisagrees;
                break;
        }

        AssertKeptFor(cause, f);
    }

    [Fact]
    public void A_copy_let_through_where_the_sources_do_not_settle_is_kept_where_a_second_copy_caches_it()
    {
        // Product A's sources do not settle and the copy carries another code, so that hold lets
        // it through. The second copy's cached package is the copy, and that keeps it.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        var withoutTheList = (f.Packages, f.Msi, f.Files, f.Disk);
        RefuseTheSources(withoutTheList, "a network value naming a variable");
        f.Files.Opens(Candidate, 2);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAnotherCachedPackage),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void Where_one_installation_s_sources_do_not_settle_a_copy_is_still_compared_with_what_the_others_open()
    {
        // The per-machine installation's sources are refused; the per-user one's are read, and
        // its source folder holds the copy kept beside the candidate. Its cached package is
        // another file, and the candidate carries neither installation's code.
        var f = ACopyBesideAPerUserUnmanagedInstallation();
        RefuseTheSources(f, "a network value naming a variable");
        const string UsersFolder = @"D:\UsersSetup\";
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserUnmanaged, SetupName, UsersFolder);
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserUnmanaged, MsiError.Success, MissingPackageCode);
        f.Packages.CarriesPackageCode(@"C:\Windows\Installer\c.msi", MissingPackageCode);
        f.Packages.Declares(KeptCopy, ProductA);
        f.Packages.CarriesPackageCode(KeptCopy, AnotherPackageCode);
        f.Files.Opens(KeptCopy, 7);
        f.Files.Opens(UsersFolder + SetupName, 7);
        f.Disk.AddFile(KeptCopy, new MockFileData(new byte[100]));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, new Account(UserSid))
            .Screen([Package(Candidate), Package(KeptCopy)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtItsSources },
            screening.InstalledCauses);
    }

    [Fact]
    public void Where_the_sources_stop_at_a_drive_given_up_a_copy_carrying_another_package_code_is_let_through_and_not_counted_against_it()
    {
        // The copy carrying the recorded code is kept for the drive, and counted against it.
        var f = ACopyInstalledFromDriveE("list", SetupName);
        RefuseTheSources(f, "nothing else");
        f.Packages.Declares(KeptCopy, ProductA);
        f.Packages.CarriesPackageCode(KeptCopy, OrdinaryRecordedPackageCode);
        f.Files.Opens(KeptCopy, 7);
        f.Disk.AddFile(KeptCopy, new MockFileData(new byte[100]));

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            SourceFolderTimeLimit = ShortLimit,
            DriveKindOf = drive => drive.StartsWith('E') ? DriveType.CDRom : DriveType.Fixed,
            DriveIsNotReadyOf = drive =>
            {
                if (drive.StartsWith('E')) Thread.Sleep(HeldFor);
                return true;
            },
        }.Screen([Package(Candidate), Package(KeptCopy)], [], [], default, null, InInstallerFolderWithNoDriveE);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.SourcesGivenUp },
            screening.InstalledCauses);
        Assert.Equal([("E:", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    // ---- A patch copy and its patch's registrations ----
    //
    // A cached patch declares its own patch code and the products it may be applied to.
    // Windows Installer opens a registered patch's cached copy through the LocalPackage
    // value each registration records. A copy in the folder that no such value names is
    // let through only when EVERY registration of the patch records a copy that is
    // present, is another file and declares the same patch. Each test after the first is
    // the fixture with one thing changed.

    private const string PatchQ = "{33333333-3333-3333-3333-333333333333}";
    private const string PatchR = "{44444444-4444-4444-4444-444444444444}";
    private const string PatchCopy = @"C:\Windows\Installer\copy.msp";
    private const string RecordedPatch = @"C:\Windows\Installer\cached.msp";

    /// <summary>
    /// Patch Q, declaring product A as its target, registered against A's one
    /// per-machine installation and recording <see cref="RecordedPatch"/>, with both
    /// files on disk as two different files that both declare patch Q. The machine-wide
    /// patch enumeration lists that registration. Nothing about the patch's own source
    /// list is scripted, and the fake throws on a read nothing scripted, so a test using
    /// this fixture fails if the check reads that list. Each test changes one thing.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) APatchCopyBesideTheRecordedCopy()
    {
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);
        packages.DeclaresPatch(RecordedPatch, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsPatch(PatchQ, ProductA, null, MsiInstallContext.Machine);
        msi.RecordsPatchPackage(PatchQ, ProductA, null, MsiInstallContext.Machine, RecordedPatch);

        var files = new ScriptedFileIdentities();
        files.Opens(PatchCopy, 1);
        files.Opens(RecordedPatch, 2);

        var disk = new MockFileSystem();
        disk.AddFile(PatchCopy, new MockFileData(new byte[100]));
        disk.AddFile(RecordedPatch, new MockFileData(new byte[100]));

        return (packages, msi, files, disk);
    }

    private static DeclaredProductOutcome ScreenThePatchCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        Func<string, bool?>? namesAFileInInstallerFolder = null,
        IReadOnlyList<ListedInstallation>? installations = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Patch(PatchCopy) }, installations ?? [], [], default, null,
                namesAFileInInstallerFolder ?? InInstallerFolder).Outcomes[0];

    [Fact]
    public void A_patch_copy_beside_the_copy_its_registration_records_is_let_through()
    {
        var f = APatchCopyBesideTheRecordedCopy();

        var outcome = ScreenThePatchCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
        // Both files were identified and both were read as patches, which is what the
        // verdict rests on.
        Assert.Contains(RecordedPatch, f.Files.Reads);
        Assert.Contains(PatchCopy, f.Files.Reads);
        Assert.Equal(new[] { PatchCopy, RecordedPatch }, f.Packages.PatchReads);
        // The registration the machine-wide enumeration listed is read for its copy and
        // not asked about again.
        Assert.Empty(f.Msi.PatchStateReads);
    }

    [Fact]
    public void A_patch_copy_is_kept_when_its_registration_records_no_copy()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.RecordsPatchPackage(PatchQ, ProductA, null, MsiInstallContext.Machine, "");

        var outcome = ScreenThePatchCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, outcome);
        Assert.True(outcome.Withholds());
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_registration_carries_no_package_property_at_all()
    {
        // ERROR_UNKNOWN_PROPERTY is a record that does not carry the value. It reads as
        // an empty value, and an empty value names no copy.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchPackageReadAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.UnknownProperty);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_will_not_read()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchPackageReadAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_a_listed_registration_answers_that_the_patch_is_not_there()
    {
        // The enumeration listed the registration and the keyed read of its copy answers
        // that the patch is not registered against that product. The two answers
        // disagree, so which copy that registration records is not known.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchPackageReadAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.UnknownPatch);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_is_not_on_disk()
    {
        // The identity fake still answers for the recorded path, so this is decided by
        // the file being absent and not by an identity that would not read.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Disk.RemoveFile(RecordedPatch);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_path_names_a_folder()
    {
        // A folder opens to an identity like a file does, so without the file test a
        // value naming a folder would read as another copy.
        const string AFolder = @"C:\Windows\Installer\{33333333-3333-3333-3333-333333333333}";
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.RecordsPatchPackage(PatchQ, ProductA, null, MsiInstallContext.Machine, AFolder);
        f.Files.Opens(AFolder, 4);
        f.Disk.AddDirectory(AFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_opens_as_the_copy_itself()
    {
        // The registration names this very file under another spelling: a short name, a
        // long-path prefix, a link. The two paths open to one file ID.
        const string ShortName = @"C:\Windows\Installer\COPY~1.MSP";
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.RecordsPatchPackage(PatchQ, ProductA, null, MsiInstallContext.Machine, ShortName);
        f.Packages.DeclaresPatch(ShortName, PatchQ, ProductA);
        f.Files.Opens(ShortName, 1);
        f.Disk.AddFile(ShortName, new MockFileData(new byte[100]));

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_will_not_identify()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Files.Answers(RecordedPatch, FileIdentityRead.OpenRefused);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_declares_another_patch()
    {
        // The registration names a present file, and that file is not patch Q, so the
        // record shows nothing about where Q's cached copy is.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Packages.DeclaresPatch(RecordedPatch, PatchR, ProductA);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_declares_nothing()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Packages.YieldsNothing(RecordedPatch, "patch summary stream would not open");

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_recorded_copy_reads_as_something_other_than_a_patch()
    {
        // The reading carries patch Q's code and is not marked as a patch, so it is not
        // the reading that was asked for and shows nothing about the file.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Packages.Yields(RecordedPatch, new PackageIdentity(PatchQ, IsPatch: false, Array.Empty<string>()));

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_as_unidentified_when_the_copy_itself_will_not_identify()
    {
        // As for an installation package: every copy the registration opens was seen and
        // identified, and it is the copy's own identity that did not read.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Files.Answers(PatchCopy, FileIdentityRead.IdentityUnavailable);

        var outcome = ScreenThePatchCopy(f);

        Assert.Equal(DeclaredProductOutcome.CandidateIdentityUnestablished, outcome);
        Assert.True(outcome.Withholds());
    }

    [Theory]
    [InlineData(MsiInstallContext.UserManaged)]
    [InlineData(MsiInstallContext.UserUnmanaged)]
    public void A_patch_copy_is_kept_when_a_second_registration_records_no_copy(MsiInstallContext context)
    {
        // Product B holds patch Q as well, for a user, and records nothing, so the copy
        // that registration opens cannot be seen and this copy could be it. B is not in
        // the patch's own target list: the machine-wide enumeration is what names it.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.HoldsPatch(PatchQ, ProductB, UserSid, context);
        f.Msi.RecordsPatchPackage(PatchQ, ProductB, UserSid, context, "");

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_let_through_when_every_registration_records_the_same_present_copy()
    {
        // A patch is cached once and shared by the products holding it, so two
        // registrations name one file. Each registration's value is read and the file
        // they name is identified once.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.HoldsPatch(PatchQ, ProductB, UserSid, MsiInstallContext.UserManaged);
        f.Msi.RecordsPatchPackage(PatchQ, ProductB, UserSid, MsiInstallContext.UserManaged, RecordedPatch);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, ScreenThePatchCopy(f));
        Assert.Equal(2, f.Msi.PatchPackageReads.Count);
        Assert.Single(f.Files.Reads, p => p == RecordedPatch);
    }

    [Fact]
    public void A_patch_copy_is_let_through_when_a_registration_is_per_user_unmanaged()
    {
        // The copy that is let through above, with the second registration per user and
        // unmanaged. That registration's cached copy is read in its own account and
        // context like any other's, and it is the same present copy.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.HoldsPatch(PatchQ, ProductB, UserSid, MsiInstallContext.UserUnmanaged);
        f.Msi.RecordsPatchPackage(PatchQ, ProductB, UserSid, MsiInstallContext.UserUnmanaged, RecordedPatch);

        var outcome = ScreenThePatchCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
        Assert.Contains((PatchQ, ProductB, (string?)UserSid, MsiInstallContext.UserUnmanaged), f.Msi.PatchPackageReads);
    }

    [Fact]
    public void A_patch_registration_in_a_user_account_is_read_in_that_account()
    {
        // The only registration is per user. Its copy is asked for in that account and
        // context, and the fake answers nothing else, so a read in any other place fails
        // the test rather than being answered.
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);
        packages.DeclaresPatch(RecordedPatch, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA, (UserSid, MsiInstallContext.UserManaged));
        msi.HoldsPatch(PatchQ, ProductA, UserSid, MsiInstallContext.UserManaged);
        msi.RecordsPatchPackage(PatchQ, ProductA, UserSid, MsiInstallContext.UserManaged, RecordedPatch);

        var files = new ScriptedFileIdentities();
        files.Opens(PatchCopy, 1);
        files.Opens(RecordedPatch, 2);

        var disk = new MockFileSystem();
        disk.AddFile(PatchCopy, new MockFileData(new byte[100]));
        disk.AddFile(RecordedPatch, new MockFileData(new byte[100]));

        var outcome = ScreenThePatchCopy((packages, msi, files, disk));

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.Equal(
            new[] { (PatchQ, ProductA, (string?)UserSid, MsiInstallContext.UserManaged) },
            msi.PatchPackageReads);
    }

    // ---- The patch's own source list ----
    //
    // A patch has a source list of its own. Microsoft documents that Windows Installer
    // needs the patch's source for an installation or a reinstallation when the cached
    // copy is missing. A registration whose cached copy is not there already keeps the
    // file, so the check does not read that list. Each test gives the check a reason a
    // source list would keep the copy, and the copy is let through.

    [Fact]
    public void A_patch_copy_is_let_through_when_its_patch_was_applied_from_it_in_the_Installer_folder()
    {
        // The patch's source is the Installer folder and its package name is this copy's
        // own name, so the source list names this file and no registration does.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.RecordsPatchSources(PatchQ, null, MsiInstallContext.Machine, "copy.msp", InstallerFolder + @"\");

        var outcome = ScreenThePatchCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
        Assert.Empty(f.Msi.PatchPackageNameReads);
        Assert.Empty(f.Msi.PatchSourceListWalks);
        Assert.Empty(f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_patch_copy_is_let_through_when_the_screen_has_no_Installer_folder_to_compare_against()
    {
        // The Installer folder is what a source is compared against, and no source of the
        // patch is compared.
        var f = APatchCopyBesideTheRecordedCopy();

        var outcome = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
    }

    [Fact]
    public void Without_the_registry_reader_a_patch_copy_is_let_through_and_no_key_is_read()
    {
        // The registry reader is what a source list is checked against, and no source list
        // of the patch is read.
        var f = APatchCopyBesideTheRecordedCopy();

        var outcome = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk)
            .Screen(new[] { Patch(PatchCopy) }, [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.Empty(f.Msi.Registry.Reads);
    }

    // ---- Finding the registrations ----
    //
    // Two ways, unioned. The machine-wide patch enumeration lists every registration it
    // will name. The keyed question puts the patch to each installation of each product
    // the patch declares it may be applied to, which reaches an installation the
    // enumeration does not list. Either can only add a registration.

    [Fact]
    public void A_patch_Windows_holds_no_registration_of_is_left_where_it_was()
    {
        // The must-miss half. Product A is installed and answers that patch Q is not
        // registered against it, and the enumeration lists nothing.
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsNoPatches();
        msi.PatchStateAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.UnknownPatch);

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchNotRegistered, outcome);
        Assert.False(outcome.Withholds());
        Assert.Single(msi.PatchStateReads);
    }

    [Fact]
    public void A_patch_whose_target_products_are_not_installed_is_left_where_it_was()
    {
        // No installation of product A to ask, so the keyed question is not put at all.
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        msi.HoldsNoPatches();

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchNotRegistered, outcome);
        Assert.Empty(msi.PatchStateReads);
    }

    [Fact]
    public void A_registration_only_the_keyed_question_finds_keeps_the_copy_like_any_other()
    {
        // The enumeration lists nothing and product A answers that patch Q is registered
        // against it, recording no copy. The test above is this one with A answering the
        // other way.
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsNoPatches();
        msi.PatchState(PatchQ, ProductA, null, MsiInstallContext.Machine, "1");
        msi.RecordsPatchPackage(PatchQ, ProductA, null, MsiInstallContext.Machine, "");

        var outcome = ScriptedCheck(msi, packages, new ScriptedFileIdentities(), new MockFileSystem(), msi.Registry)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, outcome);
        Assert.True(outcome.Withholds());
    }

    [Fact]
    public void Copies_declaring_one_patch_for_different_products_are_each_asked_about_their_own()
    {
        // Two files carrying patch Q's code with different target lists. The keyed
        // question for the first finds nothing on product A; the second's target, product
        // B, holds the patch and records no copy. Each file is answered from its own
        // target list.
        const string OtherCopy = @"C:\Windows\Installer\other.msp";
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);
        packages.DeclaresPatch(OtherCopy, PatchQ, ProductB);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.Installed(ProductB);
        msi.HoldsNoPatches();
        msi.PatchStateAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.UnknownPatch);
        msi.PatchState(PatchQ, ProductB, null, MsiInstallContext.Machine, "1");
        msi.RecordsPatchPackage(PatchQ, ProductB, null, MsiInstallContext.Machine, "");

        var outcomes = ScriptedCheck(msi, packages, new ScriptedFileIdentities(), new MockFileSystem(), msi.Registry)
            .Screen(new[] { Patch(PatchCopy), Patch(OtherCopy) }, [], []).Outcomes;

        Assert.Equal(new[]
        {
            DeclaredProductOutcome.DeclaredPatchNotRegistered,
            DeclaredProductOutcome.DeclaredPatchRegistered,
        }, outcomes);
    }

    [Fact]
    public void Two_copies_of_one_patch_ask_Windows_once_and_are_each_compared()
    {
        const string SecondCopy = @"C:\Windows\Installer\copy2.msp";
        var f = APatchCopyBesideTheRecordedCopy();
        f.Packages.DeclaresPatch(SecondCopy, PatchQ, ProductA);
        f.Files.Opens(SecondCopy, 5);
        f.Disk.AddFile(SecondCopy, new MockFileData(new byte[100]));

        var outcomes = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Patch(PatchCopy), Patch(SecondCopy) }, [], [], default, null, InInstallerFolder).Outcomes;

        Assert.All(outcomes, o => Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, o));
        Assert.Equal(1, f.Msi.PatchEnumerations);
        Assert.Single(f.Msi.Asked);
        Assert.Single(f.Msi.PatchPackageReads);
        Assert.Contains(PatchCopy, f.Files.Reads);
        Assert.Contains(SecondCopy, f.Files.Reads);
    }

    [Fact]
    public void One_pass_walks_the_machine_wide_patch_enumeration_once_for_every_patch()
    {
        // Two different patches. The enumeration lists every patch on the machine, so the
        // second patch is answered from the same walk.
        const string OtherPatchCopy = @"C:\Windows\Installer\r.msp";
        var f = APatchCopyBesideTheRecordedCopy();
        f.Packages.DeclaresPatch(OtherPatchCopy, PatchR, ProductB);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);

        var outcomes = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Patch(PatchCopy), Patch(OtherPatchCopy) }, [], [], default, null, InInstallerFolder).Outcomes;

        Assert.Equal(new[]
        {
            DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile,
            DeclaredProductOutcome.DeclaredPatchNotRegistered,
        }, outcomes);
        Assert.Equal(1, f.Msi.PatchEnumerations);
    }

    [Fact]
    public void Without_the_file_readers_a_registered_patch_s_copy_is_kept_and_nothing_is_read()
    {
        // The fixture that lets the copy through, handed to a check built without its two
        // file readers. The copy is kept, and neither the recorded copy nor any file's
        // identity is read.
        var f = APatchCopyBesideTheRecordedCopy();

        var outcome = ScriptedCheck(f.Msi, f.Packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, outcome);
        Assert.Empty(f.Msi.PatchPackageReads);
        Assert.Empty(f.Files.Reads);
    }

    // ---- A patch whose registrations the check cannot establish ----
    //
    // Each of these is the file failing to give the check a patch code and the products
    // to put it to, or Windows failing to answer one of the questions that find the
    // patch's registrations. Every one of them keeps the file, under the patch half's
    // own verdict rather than the product half's.

    [Fact]
    public void A_patch_that_will_not_yield_its_code_is_kept_back()
    {
        var packages = new ScriptedPackageIdentities();
        packages.YieldsNothing(PatchCopy, "patch summary stream would not open (1627)");

        var outcome = ScriptedCheck(new ScriptedMsiProducts(), packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
        Assert.True(outcome.Withholds());
        Assert.Equal(new[] { PatchCopy }, packages.PatchReads);
    }

    [Fact]
    public void A_patch_reading_with_an_empty_code_is_kept_back()
    {
        var packages = new ScriptedPackageIdentities();
        packages.Yields(PatchCopy, new PackageIdentity(string.Empty, IsPatch: true, new[] { ProductA }));

        var outcome = ScriptedCheck(new ScriptedMsiProducts(), packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
    }

    [Fact]
    public void A_patch_reading_that_comes_back_as_a_product_is_kept_back()
    {
        // The reading names a product, so the only thing stopping it is that it is not
        // marked as a patch.
        var packages = new ScriptedPackageIdentities();
        packages.Yields(PatchCopy, new PackageIdentity(PatchQ, IsPatch: false, new[] { ProductA }));

        var outcome = ScriptedCheck(new ScriptedMsiProducts(), packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
    }

    [Fact]
    public void A_patch_reading_that_names_no_target_is_kept_back()
    {
        // With no product named, there is no installation to put the keyed question to.
        var packages = new ScriptedPackageIdentities();
        packages.Yields(PatchCopy, new PackageIdentity(PatchQ, IsPatch: true, Array.Empty<string>()));

        var outcome = ScriptedCheck(new ScriptedMsiProducts(), packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_patch_enumeration_will_not_start()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchEnumerationAnswersAt(0, MsiError.AccessDenied);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_patch_enumeration_stops_part_way()
    {
        // One row, then a return that is not the end of the list: what lies past it is
        // unread.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchEnumerationAnswersAt(1, MsiError.AccessDenied);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, ScreenThePatchCopy(f));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_patch_walk_that_stops_at_a_key_with_no_code_is_read_one_list_at_a_time_for_an_account_accounted_for(
        bool accountedFor)
    {
        // The walk of every patch list returns patch Q's registration against product A, then
        // stops at a key with no code under an account whose own unmanaged list stops at its
        // first row. With that account's keys accounted for, the lists are walked one at a
        // time, the account's list is read through its installations (it has none here), and
        // the copy is let through as the walk of every list would let it through. Without, the
        // copy is kept.
        const string Account = "S-1-5-21-100-200-300-1001";
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchEnumerationAnswersAt(1, 234);
        f.Msi.PatchListsWalkAlone((Account, MsiInstallContext.UserUnmanaged, 0, 234));
        var lists = new FakeProductLists(new FakeMsiApi());
        lists.AccountsInstead[MsiInstallContext.UserManaged] = [];
        lists.AccountsInstead[MsiInstallContext.UserUnmanaged] = [Account];
        lists.RecordNamesInstead[Account] = ["ICTRIPZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZZ"];
        var check = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
        {
            DriveKindOf = FixedDrive,
            ProductLists = lists,
        };

        var outcome = check.Screen(new[] { Patch(PatchCopy) }, [], [], default, null, InInstallerFolder,
            patchListsReadByInstallation: accountedFor ? new Dictionary<string, int> { [Account] = 1 } : []).Outcomes[0];

        Assert.Equal(accountedFor
                ? DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile
                : DeclaredProductOutcome.DeclaredPatchUnestablished,
            outcome);
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_patch_enumeration_does_not_end()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchEnumerationNeverEnds(PatchR, ProductB);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_a_target_s_installations_will_not_list()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.Answers(ProductA, MsiError.AccessDenied);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, ScreenThePatchCopy(f));
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_keyed_question_is_not_answered()
    {
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsNoPatches();
        msi.PatchStateAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
    }

    [Fact]
    public void A_patch_copy_is_kept_when_a_listed_installation_answers_that_its_product_is_not_installed()
    {
        // The keyed product enumeration lists product A's one installation, and the keyed
        // patch read put to that same installation answers that the product is not
        // installed. That contradicts the listing, so nothing about the patch has been
        // established. A_patch_Windows_holds_no_registration_of_is_left_where_it_was is
        // this fixture with the installation answering that it holds no record of the
        // patch, which is the answer that lets the copy through.
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsNoPatches();
        msi.PatchStateAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.UnknownProduct);

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, [], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
        Assert.True(outcome.Withholds());

        // The answer contradicts the listing, so it is read again, and it never changes.
        Assert.Equal(WalkRestarts.Attempts, msi.PatchStateReads.Count);
    }

    [Fact]
    public void A_patch_enumeration_that_fails_keeps_every_patch_copy_on_the_pass()
    {
        // Two copies declaring different patches for different products. The enumeration
        // is made once for the pass, in as many walks as a list that does not read is
        // given, and its failure keeps both, each without the keyed question being put. A
        // package in the same pass is screened on its own terms.
        const string OtherPatchCopy = @"C:\Windows\Installer\r.msp";
        const string ThePackage = @"C:\Windows\Installer\a.msi";
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);
        packages.DeclaresPatch(OtherPatchCopy, PatchR, ProductB);
        packages.Declares(ThePackage, ProductB);

        var msi = new ScriptedMsiProducts();
        msi.PatchEnumerationAnswersAt(0, MsiError.AccessDenied);
        msi.NotInstalled(ProductB, MsiError.UnknownProduct);

        var outcomes = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy), Package(ThePackage), Patch(OtherPatchCopy) }, [], []).Outcomes;

        Assert.Equal(new[]
        {
            DeclaredProductOutcome.DeclaredPatchUnestablished,
            DeclaredProductOutcome.DeclaredProductNotInstalled,
            DeclaredProductOutcome.DeclaredPatchUnestablished,
        }, outcomes);
        Assert.Equal(WalkRestarts.Attempts, msi.PatchEnumerations);
        Assert.Empty(msi.PatchStateReads);
    }

    [Fact]
    public void A_patch_that_yields_no_identity_hands_on_the_reader_s_own_note()
    {
        var packages = new ScriptedPackageIdentities();
        packages.YieldsNothing(PatchCopy, note: "patch names no target product");

        var recorded = new List<(Exception Ex, string Cause)>();

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), packages)
            .Screen(new[] { Patch(PatchCopy) }, [], [],
                recordRefusal: (ex, cause) => recorded.Add((ex, cause))).Outcomes;

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcomes[0]);

        var only = Assert.Single(recorded);
        Assert.Equal(DeclaredProductCheck.PatchCause + "patch names no target product", only.Cause);
        Assert.Contains("patch names no target product", only.Ex.Message, StringComparison.Ordinal);

        // No path, for the reason the product half's test gives.
        Assert.DoesNotContain("copy.msp", only.Ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void A_patch_reading_that_answers_but_answers_nothing_useful_records_nothing()
    {
        // The three readings that stop the patch half without a null. Each is an answer
        // the reader gave, so it wrote no note about it and a log entry saying the file
        // "did not yield the patch code and target products it declares" would be untrue
        // of a file that yielded a reading.
        const string EmptyCode = @"C:\Windows\Installer\e.msp";
        const string AsAProduct = @"C:\Windows\Installer\p.msp";
        const string NoTarget = @"C:\Windows\Installer\n.msp";
        var packages = new ScriptedPackageIdentities();
        packages.Yields(EmptyCode, new PackageIdentity(string.Empty, IsPatch: true, new[] { ProductA }));
        packages.Yields(AsAProduct, new PackageIdentity(PatchQ, IsPatch: false, new[] { ProductA }));
        packages.Yields(NoTarget, new PackageIdentity(PatchQ, IsPatch: true, Array.Empty<string>()));

        var recorded = new List<Exception>();

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), packages)
            .Screen(new[] { Patch(EmptyCode), Patch(AsAProduct), Patch(NoTarget) }, [], [],
                recordRefusal: (ex, _) => recorded.Add(ex)).Outcomes;

        Assert.All(outcomes, o => Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, o));
        Assert.Empty(recorded);
    }

    [Fact]
    public void A_patch_that_yields_an_identity_records_nothing()
    {
        // The must-miss control for the two tests above. A screen that recorded on every
        // patch would satisfy the first while saying nothing about the refusal path.
        var f = APatchCopyBesideTheRecordedCopy();
        var recorded = new List<Exception>();

        var outcome = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(new[] { Patch(PatchCopy) }, [], [], default, (ex, _) => recorded.Add(ex), InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.Empty(recorded);
    }

    // ---- Every answer about a product, held against the caller's own enumeration ----
    //
    // The caller has listed the installations it found before the screen runs,
    // and the screen asks Windows for the installations of one product at a time. An
    // answer leaving out an installation the caller listed keeps the file: "not
    // installed" for a listed product, and a list short of a listed installation, for a
    // package's own product and for a product a patch names. Each keeping test has a
    // test beside it where the same answer agrees with the list and the file is let
    // through, so neither verdict can be the fixture's.

    /// <summary>A code whose hex digits are letters, so that its spelling has a case.</summary>
    private const string LetteredProduct = "{AAAABBBB-CCCC-DDDD-EEEE-FFFFAAAABBBB}";

    private static ListedInstallation ListedPerMachine(string productCode) =>
        new(productCode, null, (int)MsiInstallContext.Machine, SecondCopyNotRuledOut: false);

    [Theory]
    [InlineData(MsiError.NoMoreItems)]
    [InlineData(MsiError.UnknownProduct)]
    public void A_package_whose_listed_product_is_answered_not_installed_is_kept_back(uint absence)
    {
        // NoMoreItems_is_the_other_return_that_means_the_product_is_not_there and
        // A_package_Windows_says_it_does_not_hold_is_left_where_it_was are this answer
        // for a product nothing listed.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, absence);

        var outcome = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [ListedPerMachine(ProductA)], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcome);
        Assert.True(outcome.Withholds());
    }

    [Fact]
    public void A_package_whose_product_the_caller_did_not_list_is_answered_not_installed_as_before()
    {
        // The caller listed product B, so an answer that product A is not installed
        // contradicts nothing. Built without its file readers, the check reads no cached
        // package, so product B's own record is what shows it to be no second copy.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        msi.AnswersItsOwnRecord(ProductB, null, MsiInstallContext.Machine);

        var outcome = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [ListedPerMachine(ProductB)], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome);
        Assert.False(outcome.Withholds());
    }

    [Fact]
    public void A_listed_code_spelled_in_another_case_is_held_against_the_answer_all_the_same()
    {
        // The caller hands back its own spelling of a code and the reader its own, so the
        // listed code here is in lower case and the file declares it in upper case.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", LetteredProduct);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(LetteredProduct, MsiError.NoMoreItems);

        var outcome = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") },
                [ListedPerMachine(LetteredProduct.ToLowerInvariant())], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcome);
    }

    [Fact]
    public void A_copy_is_kept_when_the_answer_leaves_out_an_installation_the_caller_listed()
    {
        // Product A answers with its one per-machine installation, and the caller listed a
        // per-user one besides. That installation's package is not read, and the copy
        // could be it.
        var f = ACopyBesideTheRecordedPackage();

        var outcome = ScreenTheCopy(f, installations:
        [
            ListedPerMachine(ProductA),
            new ListedInstallation(ProductA, UserSid, (int)MsiInstallContext.UserManaged, SecondCopyNotRuledOut: false),
        ]);

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcome);
        Assert.Empty(f.Msi.PackageReads);
    }

    [Fact]
    public void A_copy_is_let_through_when_the_answer_holds_every_installation_the_caller_listed()
    {
        // The test above with product A answering both installations. The account is
        // listed in lower case, and is the same account. Each listed installation's cached
        // package is read once under the listed spelling, to see which code it declares,
        // and once under the answered spelling, to be compared with the copy.
        const string UsersPackage = @"C:\Windows\Installer\c.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, UsersPackage);
        f.Msi.RecordsPackage(ProductA, UserSid.ToLowerInvariant(), MsiInstallContext.UserManaged, UsersPackage);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, SetupName, SetupFolder);
        f.Packages.Declares(UsersPackage, ProductA);
        f.Files.Opens(UsersPackage, 3);
        f.Disk.AddFile(UsersPackage, new MockFileData(new byte[100]));

        var outcome = ScreenTheCopy(f, installations:
        [
            ListedPerMachine(ProductA),
            new ListedInstallation(ProductA, UserSid.ToLowerInvariant(), (int)MsiInstallContext.UserManaged,
                SecondCopyNotRuledOut: false),
        ]);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Equal(4, f.Msi.PackageReads.Count);
    }

    [Fact]
    public void An_installation_listed_in_one_context_is_not_found_in_an_answer_in_another()
    {
        // One account, listed per user and managed, answered per user and unmanaged. An
        // installation in that context keeps the file on its own, as
        // DeclaredProductInstalled; this answer is the other verdict.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA, (UserSid, MsiInstallContext.UserUnmanaged));

        var outcome = ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") },
                [new ListedInstallation(ProductA, UserSid, (int)MsiInstallContext.UserManaged, SecondCopyNotRuledOut: false)], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcome);
    }

    [Fact]
    public void A_patch_whose_listed_target_is_answered_not_installed_is_kept_back()
    {
        // A_patch_whose_target_products_are_not_installed_is_left_where_it_was with the
        // caller having listed product A.
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        msi.HoldsNoPatches();

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, [ListedPerMachine(ProductA)], []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
        Assert.True(outcome.Withholds());
        Assert.Empty(msi.PatchStateReads);
    }

    [Fact]
    public void A_patch_copy_is_kept_when_the_answer_about_its_target_leaves_out_an_installation_the_caller_listed()
    {
        var f = APatchCopyBesideTheRecordedCopy();

        var outcome = ScreenThePatchCopy(f, installations:
        [
            ListedPerMachine(ProductA),
            new ListedInstallation(ProductA, UserSid, (int)MsiInstallContext.UserManaged, SecondCopyNotRuledOut: false),
        ]);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
    }

    [Fact]
    public void A_patch_copy_is_let_through_when_the_answer_about_its_target_holds_every_installation_the_caller_listed()
    {
        var f = APatchCopyBesideTheRecordedCopy();

        var outcome = ScreenThePatchCopy(f, installations: [ListedPerMachine(ProductA)]);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
    }

    // ---- Every installation the caller listed, asked about the patch ----
    //
    // A patch's Template names the products that can accept it, and the machine-wide
    // enumeration need not list every registration. Product B below is an installation
    // the caller listed that neither names: the keyed read put to it is the only way to
    // hear that it holds the patch.

    /// <summary>
    /// Patch Q, naming product A, which answers that it holds no record of Q. The
    /// machine-wide enumeration lists nothing. The caller listed A and B.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi)
        APatchOnlyAnUnnamedInstallationCanHold()
    {
        var packages = new ScriptedPackageIdentities();
        packages.DeclaresPatch(PatchCopy, PatchQ, ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.HoldsNoPatches();
        msi.PatchStateAnswers(PatchQ, ProductA, null, MsiInstallContext.Machine, MsiError.UnknownPatch);

        return (packages, msi);
    }

    private static readonly ListedInstallation[] ListedAAndB =
        [ListedPerMachine(ProductA), ListedPerMachine(ProductB)];

    /// <summary>
    /// <see cref="APatchOnlyAnUnnamedInstallationCanHold"/> with B holding the patch and
    /// recording <paramref name="recordedByB"/> as its copy, and every file reader there:
    /// <see cref="PatchCopy"/> and <see cref="RecordedPatch"/> on disk as two different
    /// files that both declare patch Q.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) APatchAnUnnamedInstallationHolds(string recordedByB)
    {
        var (packages, msi) = APatchOnlyAnUnnamedInstallationCanHold();
        packages.DeclaresPatch(RecordedPatch, PatchQ, ProductA);
        msi.PatchState(PatchQ, ProductB, null, MsiInstallContext.Machine, "1");
        msi.RecordsPatchPackage(PatchQ, ProductB, null, MsiInstallContext.Machine, recordedByB);

        var files = new ScriptedFileIdentities();
        files.Opens(PatchCopy, 1);
        files.Opens(RecordedPatch, 2);

        var disk = new MockFileSystem();
        disk.AddFile(PatchCopy, new MockFileData(new byte[100]));
        disk.AddFile(RecordedPatch, new MockFileData(new byte[100]));

        return (packages, msi, files, disk);
    }

    [Fact]
    public void A_listed_installation_the_patch_does_not_name_is_asked_and_its_registration_keeps_the_copy()
    {
        // B records a copy that is not on disk, so which copy B holds cannot be seen.
        var f = APatchAnUnnamedInstallationHolds(@"C:\Windows\Installer\gone.msp");

        var outcome = ScreenThePatchCopy(f, installations: ListedAAndB);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, outcome);
        Assert.True(outcome.Withholds());
        Assert.Contains((PatchQ, ProductB, (string?)null, MsiInstallContext.Machine), f.Msi.PatchStateReads);
    }

    [Fact]
    public void A_listed_installation_the_patch_does_not_name_recording_another_copy_lets_the_copy_through()
    {
        var f = APatchAnUnnamedInstallationHolds(RecordedPatch);

        var outcome = ScreenThePatchCopy(f, installations: ListedAAndB);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
    }

    [Fact]
    public void A_listed_installation_the_patch_does_not_name_recording_this_copy_keeps_it_beside_the_listed_registration()
    {
        // The enumeration lists A holding the patch with RecordedPatch as its copy; B, which
        // the Template does not name, records the candidate itself.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.PatchState(PatchQ, ProductB, null, MsiInstallContext.Machine, "1");
        f.Msi.RecordsPatchPackage(PatchQ, ProductB, null, MsiInstallContext.Machine, PatchCopy);

        var outcome = ScreenThePatchCopy(f, installations: ListedAAndB);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, outcome);
        Assert.True(outcome.Withholds());
    }

    [Fact]
    public void The_same_installation_holding_no_record_of_the_patch_leaves_the_copy_where_it_was()
    {
        var (packages, msi) = APatchOnlyAnUnnamedInstallationCanHold();
        msi.PatchStateAnswers(PatchQ, ProductB, null, MsiInstallContext.Machine, MsiError.UnknownPatch);

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, ListedAAndB, []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchNotRegistered, outcome);
        Assert.Contains((PatchQ, ProductB, (string?)null, MsiInstallContext.Machine), msi.PatchStateReads);
    }

    [Fact]
    public void The_same_installation_giving_no_answer_keeps_the_copy()
    {
        var (packages, msi) = APatchOnlyAnUnnamedInstallationCanHold();
        msi.PatchStateAnswers(PatchQ, ProductB, null, MsiInstallContext.Machine, 1610);

        var outcome = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy) }, ListedAAndB, []).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchUnestablished, outcome);
    }

    [Fact]
    public void Copies_of_one_patch_naming_different_products_ask_each_installation_once()
    {
        // Two target lists put two questions about the patch, and each installation's
        // answer about it is the same whichever list asks.
        const string SecondCopy = @"C:\Windows\Installer\copy2.msp";
        var (packages, msi) = APatchOnlyAnUnnamedInstallationCanHold();
        packages.DeclaresPatch(SecondCopy, PatchQ, ProductA, ProductB);
        msi.Installed(ProductB);
        msi.PatchStateAnswers(PatchQ, ProductB, null, MsiInstallContext.Machine, MsiError.UnknownPatch);

        var outcomes = ScriptedCheck(msi, packages)
            .Screen(new[] { Patch(PatchCopy), Patch(SecondCopy) }, ListedAAndB, []).Outcomes;

        Assert.All(outcomes, o => Assert.Equal(DeclaredProductOutcome.DeclaredPatchNotRegistered, o));
        Assert.Equal(2, msi.PatchStateReads.Count);
    }

    [Fact]
    public void Where_a_registration_already_keeps_every_copy_the_other_installations_are_not_asked()
    {
        // The registration the enumeration lists records no copy, so every copy of the
        // patch is kept whatever else holds it. B is left unscripted, and a read put to it
        // would throw.
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.RecordsPatchPackage(PatchQ, ProductA, null, MsiInstallContext.Machine, "");

        var outcome = ScreenThePatchCopy(f, installations: ListedAAndB);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, outcome);
        Assert.Empty(f.Msi.PatchStateReads);
    }

    // ---- What the outcomes mean, pinned over the whole enum ----

    [Fact]
    public void Exactly_four_outcomes_let_a_file_through_and_an_unset_verdict_does_not()
    {
        // The rule is written as "anything but these four" so that a member added
        // later withholds rather than silently not withholding. This pins the
        // permitting set by name, so adding one that permits has to be a
        // deliberate edit here as well as there.
        var permitting = Enum.GetValues<DeclaredProductOutcome>()
            .Where(o => !o.Withholds())
            .ToArray();

        Assert.Equal(
            new[]
            {
                DeclaredProductOutcome.DeclaredProductNotInstalled,
                DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
                DeclaredProductOutcome.DeclaredPatchNotRegistered,
                DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile,
            },
            permitting);

        // And the value a verdict nobody set carries. An array of these is
        // allocated before anything fills it, so the zero has to keep the file.
        Assert.True(default(DeclaredProductOutcome).Withholds());
    }

    [Fact]
    public void A_file_that_yields_no_identity_hands_on_the_reader_s_own_note()
    {
        var identities = new ScriptedPackageIdentities();
        identities.YieldsNothing(@"C:\Windows\Installer\a.msi", note: "no Property table");

        var recorded = new List<(Exception Ex, string Cause)>();

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], [],
                recordRefusal: (ex, cause) => recorded.Add((ex, cause))).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);

        var only = Assert.Single(recorded);
        Assert.Equal(DeclaredProductCheck.CandidateCause + "no Property table", only.Cause);
        Assert.Contains("no Property table", only.Ex.Message, StringComparison.Ordinal);

        // The path is not named, for the reason the reader's own contract gives: the
        // app runs elevated and this is read long after a report about another file.
        Assert.DoesNotContain(@"a.msi", only.Ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void A_reading_that_answers_but_answers_nothing_useful_records_nothing()
    {
        // THE DISTINCTION THE ARM'S COMMENT IS ABOUT, and without this nothing held it.
        // Three refusals share one arm. Only the first is the reader failing; the other
        // two are answers it gave, so it wrote no note about them and a log entry saying
        // the file "did not yield the product code it declares" would be untrue of a file
        // that yielded one. Moving the record outside the null test passes every other
        // test in this file.
        var identities = new ScriptedPackageIdentities();
        identities.Yields(@"C:\Windows\Installer\a.msi",
            new PackageIdentity(string.Empty, IsPatch: false, Array.Empty<string>()));

        var recorded = new List<Exception>();

        var outcomes = ScriptedCheck(new ScriptedMsiProducts(), identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], [],
                recordRefusal: (ex, _) => recorded.Add(ex)).Outcomes;

        Assert.Equal(DeclaredProductOutcome.Unestablished, outcomes[0]);
        Assert.Empty(recorded);
    }

    [Fact]
    public void A_file_that_yields_an_identity_records_nothing()
    {
        // The must-miss control for the test above. A screen that recorded on every
        // candidate would satisfy it while saying nothing about the refusal path.
        var identities = new ScriptedPackageIdentities();
        identities.Declares(@"C:\Windows\Installer\a.msi", ProductA);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);

        var recorded = new List<Exception>();

        ScriptedCheck(msi, identities)
            .Screen(new[] { Package(@"C:\Windows\Installer\a.msi") }, [], [],
                recordRefusal: (ex, _) => recorded.Add(ex));

        Assert.Empty(recorded);
    }

    // ---- An installation registered under a code its cached package does not declare ----
    //
    // A second copy of a program, installed under an instance transform, is registered
    // under the product code the transform produced, while the original package it was
    // installed from declares the base code, and so can the package cached for it. That
    // original can be a file in the Installer folder that the copy's source list names. A
    // copy declaring a code is therefore put to every installation whose cached package
    // declares that code as well as to the installations of the code itself, and each of
    // those installations is read by the code it is registered under.

    private const string SecondCopy = "{33333333-3333-3333-3333-333333333333}";
    private const string SecondCopysPackage = @"C:\Windows\Installer\copy.msi";

    /// <summary>
    /// Product A is installed nowhere under its own code. One installation, in the
    /// context given and another user's account where the context has one, is registered
    /// as <see cref="SecondCopy"/>, and the package cached for it declares product A. The
    /// candidate declares product A. Each test changes one thing.
    ///
    /// THE INSTALLATION IS LISTED AS RULED OUT AS A SECOND COPY unless
    /// <paramref name="marked"/> says otherwise, as the scan lists one whose InstanceType
    /// read as ordinary. Another user's per-user installation can read that way, its
    /// InstanceType answering as absent to this process.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        ACopyBesideASecondCopy(
            MsiInstallContext context = MsiInstallContext.UserUnmanaged, bool marked = false, string owner = OtherUserSid)
    {
        var sid = context == MsiInstallContext.Machine ? null : owner;

        var packages = new ScriptedPackageIdentities();
        packages.Declares(Candidate, ProductA);
        packages.Declares(SecondCopysPackage, ProductA);
        // Where the installation answers as an ordinary one it records {55555555-...}, as
        // AnswersItsOwnRecord scripts it, so a copy carrying another package code is let through.
        packages.CarriesPackageCode(Candidate, AnotherPackageCode);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        msi.RecordsPackage(SecondCopy, sid, context, SecondCopysPackage);

        var files = new ScriptedFileIdentities();
        files.Opens(Candidate, 1);
        files.Opens(SecondCopysPackage, 2);

        var disk = new MockFileSystem();
        disk.AddFile(Candidate, new MockFileData(new byte[100]));
        disk.AddFile(SecondCopysPackage, new MockFileData(new byte[100]));

        return (packages, msi, files, disk, [new ListedInstallation(SecondCopy, sid, (int)context, marked)]);
    }

    private static IReadOnlyList<DeclaredProductOutcome> ScreenBesideTheSecondCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        OrphanedFile[]? candidates = null,
        Action<Exception, string>? recordRefusal = null,
        IRunningAccount? account = null) =>
        ScreeningBesideTheSecondCopy(f, candidates, recordRefusal, account).Outcomes;

    /// <summary>The whole screening <see cref="ScreenBesideTheSecondCopy"/> takes the verdicts from.</summary>
    private static DeclaredProductScreening ScreeningBesideTheSecondCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        OrphanedFile[]? candidates = null,
        Action<Exception, string>? recordRefusal = null,
        IRunningAccount? account = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, account)
            .Screen(candidates ?? [Package(Candidate)], f.Listed, [], default, recordRefusal, InInstallerFolder);

    /// <summary>A running account as a test names it.</summary>
    private sealed class Account(string? sid) : IRunningAccount
    {
        public string? Sid => sid;
    }

    /// <summary>The account the second copy's fixture puts a per-user installation in.</summary>
    private static readonly IRunningAccount TheOwner = new Account(OtherUserSid);

    /// <summary>An account other than the one the fixture puts a per-user installation in.</summary>
    private static readonly IRunningAccount SomebodyElse = new Account(UserSid);

    [Fact]
    public void A_copy_declaring_the_code_another_users_second_copy_caches_is_kept()
    {
        // THE SHAPE THIS SECTION IS FOR. Nothing is installed under product A, so the
        // code the candidate declares has no installation of its own, and the second copy
        // that was installed from it is registered under another code. The copy is per
        // user and unmanaged, whose source list is not read, so the candidate is kept.
        var f = ACopyBesideASecondCopy();

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.True(outcome.Withholds());
        // Read by the code it is registered under, and never by the code its package
        // declares. Inside this context the verdict is the same either way, so the reads
        // are what show which code was used.
        Assert.Contains((SecondCopy, (string?)OtherUserSid, MsiInstallContext.UserUnmanaged), f.Msi.PackageReads);
        Assert.DoesNotContain(f.Msi.PackageReads, read => read.ProductCode == ProductA);
    }

    [Fact]
    public void A_copy_is_let_through_where_the_other_installations_cached_package_declares_its_own_code()
    {
        // The must-miss half of the test above: the same installation, whose cached
        // package declares the code it is registered under. It is no second copy of
        // product A, and product A is not installed.
        var f = ACopyBesideASecondCopy();
        f.Packages.Declares(SecondCopysPackage, SecondCopy);

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome);
        Assert.False(outcome.Withholds());
    }

    [Fact]
    public void A_copy_declaring_a_code_no_installation_caches_is_let_through_beside_a_second_copy()
    {
        // The second copy is put to the files declaring product A and to no others, so a
        // machine holding one keeps its offer of everything else.
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        var f = ACopyBesideASecondCopy();
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcomes[0]);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcomes[1]);
    }

    [Fact]
    public void A_second_copy_in_any_context_is_asked_about_its_sources_by_the_code_it_is_registered_under()
    {
        // A per-machine second copy installed from the candidate, in the Installer folder.
        // Its source list is read, by its own code, and its package there is the candidate,
        // so the candidate is kept. The fake answers no read of product A, so a source read
        // by the declared code fails the test rather than passing it.
        var f = ACopyBesideASecondCopy(MsiInstallContext.Machine);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, "a.msi", InstallerFolder + @"\");

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Equal(new[] { (SecondCopy, (string?)null, MsiInstallContext.Machine) }, f.Msi.PackageNameReads);
    }

    [Fact]
    public void A_per_machine_second_copy_installed_from_elsewhere_lets_the_copy_through()
    {
        // The must-miss half of the test above: the second copy was installed from a
        // folder that no longer holds its package, and its cached package is another
        // file, so nothing it opens is the candidate.
        var f = ACopyBesideASecondCopy(MsiInstallContext.Machine);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, SetupFolder);
        f.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
    }

    [Fact]
    public void An_installation_listed_in_another_case_is_not_taken_for_a_second_copy_of_itself()
    {
        // The code the cached package declares comes back in the reader's own spelling
        // and the listed code in the caller's. Compared as text, an ordinary installation
        // would look registered under a code its package does not declare, and would be
        // asked about a second time under the listed spelling, which the fake does not
        // answer for its sources.
        var f = ACopyBesideASecondCopy(MsiInstallContext.Machine);
        f.Packages.Declares(Candidate, LetteredProduct);
        f.Packages.Declares(SecondCopysPackage, LetteredProduct);
        f.Msi.Installed(LetteredProduct);
        f.Msi.RecordsPackage(LetteredProduct, null, MsiInstallContext.Machine, SecondCopysPackage);
        f.Msi.RecordsPackage(LetteredProduct.ToLowerInvariant(), null, MsiInstallContext.Machine, SecondCopysPackage);
        f.Msi.RecordsSources(LetteredProduct, null, MsiInstallContext.Machine, SetupName, SetupFolder);
        f.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        f = f with { Listed = [ListedPerMachine(LetteredProduct.ToLowerInvariant())] };

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
    }

    /// <summary>
    /// The ways an installation's cached package can fail to say what it declares. NoIdentity
    /// is a file the reader could not read; MalformedCode is one it read and found declaring
    /// no product code it could use, a ProductCode that is not a well-formed GUID among them.
    /// </summary>
    public enum CachedPackageFault { ReadFails, NamesNoPackage, NotAFile, NoIdentity, APatch, NoCode, MalformedCode }

    /// <summary>
    /// The InstallProperties key of the installation under <see cref="SecondCopy"/> in
    /// <paramref name="sid"/>'s account, or per machine where it is null.
    /// </summary>
    private static string SecondCopysProperties(string? sid) =>
        InstallPropertiesKey("33333333333333333333333333333333", sid ?? "S-1-5-18");

    private static void Break(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        CachedPackageFault fault, string? sid, MsiInstallContext context)
    {
        switch (fault)
        {
            case CachedPackageFault.ReadFails:
                f.Msi.PackageReadAnswers(SecondCopy, sid, context, MsiError.AccessDenied);
                break;
            case CachedPackageFault.NamesNoPackage:
                // Its InstallProperties key records no cached package either. The fake holds that
                // key as the API answers it per machine and per user managed, and an unmanaged
                // installation's is scripted here.
                f.Msi.RecordsPackage(SecondCopy, sid, context, string.Empty);
                if (context == MsiInstallContext.UserUnmanaged) f.Msi.Registry.Holds(SecondCopysProperties(sid));
                break;
            case CachedPackageFault.NotAFile:
                f.Disk.RemoveFile(SecondCopysPackage);
                break;
            case CachedPackageFault.NoIdentity:
                f.Packages.YieldsNothing(SecondCopysPackage);
                break;
            case CachedPackageFault.APatch:
                f.Packages.DeclaresPatch(SecondCopysPackage, "{44444444-4444-4444-4444-444444444444}", ProductA);
                break;
            case CachedPackageFault.NoCode:
                f.Packages.Yields(SecondCopysPackage, new PackageIdentity(string.Empty, IsPatch: false, []));
                break;
            case CachedPackageFault.MalformedCode:
                f.Packages.DeclaresNoCode(SecondCopysPackage);
                break;
        }
    }

    [Theory]
    [InlineData(CachedPackageFault.ReadFails)]
    [InlineData(CachedPackageFault.NamesNoPackage)]
    [InlineData(CachedPackageFault.NotAFile)]
    [InlineData(CachedPackageFault.NoIdentity)]
    [InlineData(CachedPackageFault.APatch)]
    [InlineData(CachedPackageFault.NoCode)]
    [InlineData(CachedPackageFault.MalformedCode)]
    public void Every_installation_package_is_kept_while_another_accounts_cached_package_does_not_say_what_it_declares(
        CachedPackageFault fault)
    {
        // That installation could be a second copy of any program, and the candidate its
        // original package, so no candidate can be put to it or ruled out. It belongs to
        // an account other than the one this process runs as, so its own record is not
        // asked. The second candidate declares a code no installation holds, and is kept
        // all the same. The refusal is recorded once for the pass, not once per file.
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        var f = ACopyBesideASecondCopy();
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        Break(f, fault, OtherUserSid, MsiInstallContext.UserUnmanaged);
        var recorded = new List<Exception>();

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)],
            (ex, _) => recorded.Add(ex), SomebodyElse);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Single(recorded);
        Assert.Empty(f.Msi.RecordReads);
    }

    [Theory]
    [InlineData(CachedPackageFault.NoIdentity, "the cached package would not read")]
    [InlineData(CachedPackageFault.MalformedCode, "the cached package declares no product code")]
    public void A_cached_package_the_reader_wrote_no_note_about_is_logged_by_what_the_reader_answered(
        CachedPackageFault fault, string cause)
    {
        var f = ACopyBesideASecondCopy();
        Break(f, fault, OtherUserSid, MsiInstallContext.UserUnmanaged);
        var recorded = new List<string>();

        ScreenBesideTheSecondCopy(f, recordRefusal: (_, detail) => recorded.Add(detail), account: SomebodyElse);

        Assert.Equal(new[] { DeclaredProductCheck.LinksCause + cause }, recorded);
    }

    [Fact]
    public void A_listed_installations_entry_is_written_past_the_budget_behind_a_candidate_package_in_the_same_words()
    {
        var f = ACopyBesideASecondCopy();
        Break(f, CachedPackageFault.NoIdentity, OtherUserSid, MsiInstallContext.UserUnmanaged);
        var unreadable = Enumerable.Range(0, 20)
            .Select(i => Package($@"C:\Windows\Installer\unread{i}.msi"))
            .ToArray();
        foreach (var file in unreadable) f.Packages.YieldsNothing(file.FullPath, "the cached package would not read");
        var written = new List<Exception>();
        var log = new PerItemFailureLog("Scan", "trail", written.Add);

        ScreenBesideTheSecondCopy(f, [.. unreadable, Package(Candidate)], log.Record, SomebodyElse);

        Assert.Equal(21, written.Count);
        Assert.Contains("every installation package is left alone", written[20].Message);
    }

    [Fact]
    public void Each_step_of_the_check_logs_under_a_cause_of_its_own()
    {
        string[] causes =
        [
            DeclaredProductCheck.CandidateCause, DeclaredProductCheck.PatchCause,
            DeclaredProductCheck.LinksCause, DeclaredProductCheck.UnlistedKeyCause,
        ];

        foreach (var cause in causes)
            Assert.Single(causes, other => other.StartsWith(cause, StringComparison.Ordinal)
                || cause.StartsWith(other, StringComparison.Ordinal));

        // The links step's two kinds of installation keeping every package log under it, apart.
        string[] links = [DeclaredProductCheck.OrdinaryLinksCause, DeclaredProductCheck.NoPackageToOpenLinksCause];
        Assert.All(links, cause => Assert.StartsWith(DeclaredProductCheck.LinksCause, cause));
        Assert.False(links[0].StartsWith(links[1], StringComparison.Ordinal)
            || links[1].StartsWith(links[0], StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(CachedPackageFault.ReadFails)]
    [InlineData(CachedPackageFault.NamesNoPackage)]
    [InlineData(CachedPackageFault.NotAFile)]
    [InlineData(CachedPackageFault.NoIdentity)]
    [InlineData(CachedPackageFault.APatch)]
    [InlineData(CachedPackageFault.NoCode)]
    [InlineData(CachedPackageFault.MalformedCode)]
    public void A_per_machine_cached_package_that_does_not_say_what_it_declares_keeps_nothing_where_its_record_shows_an_ordinary_installation(
        CachedPackageFault fault)
    {
        // The must-miss half of the theory above: the same faults on a per-machine
        // installation whose record answers, with a package code and an ordinary
        // InstanceType. No account is compared for a per-machine installation, so it is
        // the same whether the check knows the account it runs as or not.
        foreach (var account in new[] { TheOwner, null })
        {
            var f = ACopyBesideASecondCopy(MsiInstallContext.Machine);
            Break(f, fault, null, MsiInstallContext.Machine);
            f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);
            var recorded = new List<Exception>();

            var outcome = ScreenBesideTheSecondCopy(f, recordRefusal: (ex, _) => recorded.Add(ex),
                account: account)[0];

            Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome);
            Assert.Empty(recorded);
        }
    }

    // ---- The installation's own record, where its cached package does not read ----
    //
    // Each test below breaks the cached package of the second copy's installation the
    // same way, so nothing links it, and changes one thing about what its own record
    // answers or whose it is.

    /// <summary>
    /// The second copy's fixture in the context given, its cached package unread, the
    /// installation belonging to <paramref name="owner"/> (by default <see cref="TheOwner"/>)
    /// where the context has an account.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        AnUnreadCachedPackage(MsiInstallContext context = MsiInstallContext.UserUnmanaged, string owner = OtherUserSid)
    {
        var f = ACopyBesideASecondCopy(context, owner: owner);
        Break(f, CachedPackageFault.ReadFails, f.Listed[0].UserSid, context);
        return f;
    }

    [Fact]
    public void The_running_accounts_own_installation_whose_record_reads_ordinary_keeps_nothing()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);
        var recorded = new List<Exception>();

        var outcome = ScreenBesideTheSecondCopy(f, recordRefusal: (ex, _) => recorded.Add(ex),
            account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome);
        Assert.Empty(recorded);
        // Read by the code the installation is registered under, in its own account and
        // context: its record, then the package code it records, once more, for the set a
        // candidate is put to.
        Assert.Equal(
            new[]
            {
                (MsiInstallProperty.PackageCode, SecondCopy, (string?)OtherUserSid, MsiInstallContext.UserUnmanaged),
                (MsiInstallProperty.InstanceType, SecondCopy, (string?)OtherUserSid, MsiInstallContext.UserUnmanaged),
                (MsiInstallProperty.PackageCode, SecondCopy, (string?)OtherUserSid, MsiInstallContext.UserUnmanaged),
            },
            f.Msi.RecordReads);
    }

    [Fact]
    public void A_record_without_an_InstanceType_value_is_an_ordinary_installation()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged, instanceType: null);

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome);
    }

    [Fact]
    public void The_account_is_compared_without_regard_to_case()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);

        var outcome = ScreenBesideTheSecondCopy(f, account: new Account(OtherUserSid.ToLowerInvariant()))[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome);
    }

    [Fact]
    public void A_record_showing_a_second_copy_keeps_every_installation_package()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged, instanceType: "1");

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
    }

    [Fact]
    public void An_InstanceType_that_will_not_read_keeps_every_installation_package()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);
        f.Msi.InstanceTypeAnswers(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged, MsiError.AccessDenied);

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
    }

    [Theory]
    [InlineData(MsiError.UnknownProperty, "")]
    [InlineData(MsiError.AccessDenied, "")]
    [InlineData(MsiError.Success, "")]
    public void A_package_code_that_does_not_come_back_as_a_value_keeps_every_installation_package(
        uint error, string value)
    {
        // ERROR_UNKNOWN_PROPERTY is what a record that did not answer gives, and it reads
        // as an empty value, as an InstanceType the record does not carry does.
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);
        f.Msi.PackageCodeAnswers(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged, error, value);

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
    }

    [Fact]
    public void Without_the_running_account_a_per_user_installation_keeps_every_installation_package()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);

        var withNoCheckAccount = ScreenBesideTheSecondCopy(f)[0];
        var withAnAccountNotRead = ScreenBesideTheSecondCopy(f, account: new Account(null))[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, withNoCheckAccount);
        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, withAnAccountNotRead);
        Assert.Empty(f.Msi.RecordReads);
    }

    [Fact]
    public void A_per_user_managed_installation_is_judged_by_its_own_record_whichever_account_asks()
    {
        // Its record is the machine's Installer\Managed key, which Windows Installer answers from
        // for any account: the owner, another administrator, the local system, or a check that
        // knows no account.
        foreach (var account in new IRunningAccount?[] { TheOwner, SomebodyElse, new Account("S-1-5-18"), null })
        {
            var f = AnUnreadCachedPackage(MsiInstallContext.UserManaged);
            f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserManaged);

            Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled,
                ScreenBesideTheSecondCopy(f, account: account)[0]);
        }
    }

    [Fact]
    public void Another_accounts_per_user_unmanaged_installation_is_not_read_whichever_account_asks()
    {
        // Windows Installer answers another account's request for its package code and
        // InstanceType with ERROR_UNKNOWN_PROPERTY, so its record is not read.
        foreach (var account in new IRunningAccount?[] { SomebodyElse, new Account("S-1-5-18"), null })
        {
            var f = AnUnreadCachedPackage(MsiInstallContext.UserUnmanaged);
            f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);

            Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished,
                ScreenBesideTheSecondCopy(f, account: account)[0]);
            Assert.Empty(f.Msi.RecordReads);
        }
    }

    [Theory]
    [InlineData(MsiInstallContext.UserManaged)]
    [InlineData(MsiInstallContext.UserUnmanaged)]
    public void A_per_user_installation_under_the_local_systems_account_is_not_read_whichever_account_asks(
        MsiInstallContext context)
    {
        // Windows Installer's walk of programs refuses both per-user contexts under S-1-5-18,
        // the local system asking included, so nothing shows an answer there is the
        // installation's record.
        foreach (var account in new IRunningAccount?[] { new Account("S-1-5-18"), new Account("s-1-5-18"), SomebodyElse, null })
        {
            var f = AnUnreadCachedPackage(context, owner: "S-1-5-18");
            f.Msi.AnswersItsOwnRecord(SecondCopy, "S-1-5-18", context);

            Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished,
                ScreenBesideTheSecondCopy(f, account: account)[0]);
            Assert.Empty(f.Msi.RecordReads);
        }
    }

    [Fact]
    public void A_per_machine_installation_whose_record_does_not_answer_keeps_every_installation_package()
    {
        var f = AnUnreadCachedPackage(MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);
        f.Msi.PackageCodeAnswers(SecondCopy, null, MsiInstallContext.Machine, MsiError.UnknownProperty);

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
    }

    // ---- A copy carrying the package code an ordinary installation records ----
    //
    // An installation whose cached package does not say what it declares, and whose own record
    // shows an ordinary installation, can be one made from a copy in the Installer folder
    // through a transform that gave it a new product code, so no declared code ties it to that
    // copy. The package code it records does: a repair needs a package carrying it. A copy the
    // rest of the check would let through is put to those package codes, and is kept where it
    // carries one or where its own package code does not read. Most tests below start from
    // AnOrdinaryInstallationWhoseCachedPackageDoesNotRead: the second copy's fixture with its
    // cached package broken as the fault says and its record answering as an ordinary
    // installation, recording <see cref="OrdinaryRecordedPackageCode"/> in the API and in its
    // product key (the fake mirrors the one in the other), and the candidate carrying whatever
    // the test scripts.

    /// <summary>The package code <see cref="ScriptedMsiProducts.AnswersItsOwnRecord"/> scripts.</summary>
    private const string OrdinaryRecordedPackageCode = "{55555555-5555-5555-5555-555555555555}";

    /// <summary>
    /// The second copy's fixture in the context given, its cached package broken as
    /// <paramref name="fault"/> says, and its record answering as an ordinary installation of
    /// <see cref="TheOwner"/> where the context has an account.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault fault, MsiInstallContext context)
    {
        var f = ACopyBesideASecondCopy(context);
        var sid = f.Listed[0].UserSid;
        Break(f, fault, sid, context);
        f.Msi.AnswersItsOwnRecord(SecondCopy, sid, context);
        return f;
    }

    /// <summary>The registry key the installation under <see cref="SecondCopy"/> is published under.</summary>
    private static string SecondCopysProductKey(string? sid, MsiInstallContext context)
    {
        var packed = ScriptedMsiProducts.PackedForTheFake(SecondCopy);
        return context switch
        {
            MsiInstallContext.Machine => @"SOFTWARE\Classes\Installer\Products\" + packed,
            MsiInstallContext.UserManaged =>
                $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\{sid}\Installer\Products\{packed}",
            _ => ScriptedSourceListRegistry.InHive(sid!, @"Software\Microsoft\Installer\Products\" + packed),
        };
    }

    [Theory]
    [InlineData(CachedPackageFault.ReadFails, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NamesNoPackage, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NotAFile, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NoIdentity, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.APatch, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NoCode, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.MalformedCode, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.ReadFails, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NamesNoPackage, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NotAFile, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NoIdentity, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.APatch, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NoCode, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.MalformedCode, MsiInstallContext.UserUnmanaged)]
    public void A_copy_carrying_the_package_code_an_ordinary_installation_records_is_kept_where_its_cached_package_does_not_read(
        CachedPackageFault fault, MsiInstallContext context)
    {
        // Per machine, and the running account's own per-user installation. The copy declares
        // product A, which is installed nowhere, so nothing else keeps it.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(fault, context);
        f.Packages.CarriesPackageCode(Candidate, OrdinaryRecordedPackageCode);
        var recorded = new List<Exception>();

        var screening = ScreeningBesideTheSecondCopy(f, recordRefusal: (ex, _) => recorded.Add(ex), account: TheOwner);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(recorded);
        Assert.Equal([Candidate], f.Packages.PackageCodeReads);
        Assert.Empty(f.Packages.NoRevisionNumberReads);
    }

    [Theory]
    [InlineData(CachedPackageFault.ReadFails, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NamesNoPackage, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NotAFile, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NoIdentity, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.APatch, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.NoCode, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.MalformedCode, MsiInstallContext.Machine)]
    [InlineData(CachedPackageFault.ReadFails, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NamesNoPackage, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NotAFile, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NoIdentity, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.APatch, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.NoCode, MsiInstallContext.UserUnmanaged)]
    [InlineData(CachedPackageFault.MalformedCode, MsiInstallContext.UserUnmanaged)]
    public void A_copy_carrying_another_package_code_than_an_ordinary_installation_records_is_let_through(
        CachedPackageFault fault, MsiInstallContext context)
    {
        // The must-miss half of the theory above: the same installation, and the copy carries
        // a package code that installation does not record. Its own package code was read, and
        // nothing is logged.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(fault, context);
        f.Packages.CarriesPackageCode(Candidate, AnotherPackageCode);
        var recorded = new List<Exception>();

        var screening = ScreeningBesideTheSecondCopy(f, recordRefusal: (ex, _) => recorded.Add(ex), account: TheOwner);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(DeclaredProductInstalledCause.None, screening.InstalledCauses[0]);
        Assert.Empty(recorded);
        Assert.Equal([Candidate], f.Packages.PackageCodeReads);
        Assert.Empty(f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_copy_whose_own_package_code_does_not_read_is_kept_beside_an_ordinary_installation_whose_cached_package_does_not_read()
    {
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, MsiInstallContext.Machine);
        f.Packages.CarriesPackageCode(Candidate, null);

        var screening = ScreeningBesideTheSecondCopy(f, account: TheOwner);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.UndeclaredPackageCodeUnread),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_package_code_the_API_answers_in_lower_case_is_the_code_the_copy_carries()
    {
        // The API's answer is compared in the braced upper-case form the reader gives the
        // copy's code in, as it is beside a missing recorded package. The product key holds the
        // packed form Windows Installer writes, as on a real PC.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, MsiInstallContext.Machine);
        f.Msi.PackageCodeAnswers(SecondCopy, null, MsiInstallContext.Machine, MsiError.Success,
            MissingPackageCode.ToLowerInvariant());
        f.Msi.Registry.Holds(SecondCopysProductKey(null, MsiInstallContext.Machine), new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, MissingPackageCodePacked));
        f.Packages.CarriesPackageCode(Candidate, MissingPackageCode);

        var screening = ScreeningBesideTheSecondCopy(f, account: TheOwner);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void An_installation_neither_of_whose_package_code_reads_is_a_GUID_is_judged_by_its_sources(
        MsiInstallContext context)
    {
        // The API answers text that is not a GUID and the product key a value that does not
        // unpack, so no package code is taken. Its sources are read instead: the Installer folder
        // is among them, and names c.msi, which one candidate opens as and the other does not.
        const string Named = @"C:\Windows\Installer\c.msi";
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, context);
        var sid = f.Listed[0].UserSid;
        f.Msi.PackageCodeAnswers(SecondCopy, sid, context, MsiError.Success, "not a package code");
        f.Msi.Registry.Holds(SecondCopysProductKey(sid, context), new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, "not packed"));
        f.Msi.RecordsSources(SecondCopy, sid, context, "c.msi", InstallerFolder + @"\");
        f.Packages.Declares(Named, ProductA);
        f.Files.Opens(Named, 5);
        f.Disk.AddFile(Named, new MockFileData(new byte[100]));
        var recorded = new List<Exception>();

        var screening = ScreeningBesideTheSecondCopy(
            f, [Package(Candidate), Package(Named)], (ex, _) => recorded.Add(ex), TheOwner);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductNotInstalled, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(
            new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtAnotherInstallationsSources },
            screening.InstalledCauses);
        Assert.Empty(recorded);
        // No package code was recorded for a copy to be put to, so no copy's own was read.
        Assert.Empty(f.Packages.PackageCodeReads);
        // The API's answer is not a GUID, so the product key is not asked for a code to set beside it.
        Assert.DoesNotContain(SecondCopysProductKey(sid, context), f.Msi.Registry.Reads);
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void An_installation_whose_product_key_gives_no_package_code_is_judged_by_its_sources_whatever_the_API_answers(
        MsiInstallContext context)
    {
        // The API answers {55555555-...}, a GUID, and the product key a value that does not
        // unpack, so neither read is taken without the other and no package code is set. Its
        // sources are read instead, as where neither read gives a GUID.
        const string Named = @"C:\Windows\Installer\c.msi";
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, context);
        var sid = f.Listed[0].UserSid;
        f.Msi.Registry.Holds(SecondCopysProductKey(sid, context), new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, "not packed"));
        f.Msi.RecordsSources(SecondCopy, sid, context, "c.msi", InstallerFolder + @"\");
        f.Packages.Declares(Named, ProductA);
        f.Files.Opens(Named, 5);
        f.Disk.AddFile(Named, new MockFileData(new byte[100]));
        var recorded = new List<Exception>();

        var screening = ScreeningBesideTheSecondCopy(
            f, [Package(Candidate), Package(Named)], (ex, _) => recorded.Add(ex), TheOwner);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductNotInstalled, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(
            new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtAnotherInstallationsSources },
            screening.InstalledCauses);
        Assert.Empty(recorded);
        // No package code was recorded for a copy to be put to, so no copy's own was read.
        Assert.Empty(f.Packages.PackageCodeReads);
        Assert.Contains(SecondCopysProductKey(sid, context), f.Msi.Registry.Reads);
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void Every_installation_package_is_kept_where_neither_read_of_an_ordinary_installations_package_code_is_a_GUID_and_its_sources_cannot_be_ruled_out(
        MsiInstallContext context)
    {
        // Neither the API nor the product key gives a GUID, and the installation's source list
        // will not read, so the package it opens from its sources could be any candidate.
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, context);
        var sid = f.Listed[0].UserSid;
        f.Msi.PackageCodeAnswers(SecondCopy, sid, context, MsiError.Success, "not a package code");
        f.Msi.Registry.Holds(SecondCopysProductKey(sid, context), new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String, "not packed"));
        f.Msi.RecordsSources(SecondCopy, sid, context, SetupName, SetupFolder);
        f.Msi.SourceListAnswers(SecondCopy, sid, context, MsiError.AccessDenied);
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        var recorded = new List<(Exception Exception, string Cause)>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default,
                (ex, cause) => recorded.Add((ex, cause)), InInstallerFolder);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        // Refused once for the pass, under the cause of the installations' links.
        var refusal = Assert.Single(recorded);
        Assert.StartsWith(DeclaredProductCheck.OrdinaryLinksCause, refusal.Cause);
        Assert.Contains("did not read as a GUID both through Windows Installer and from the registry", refusal.Exception.Message);
        // Still released by its record, and counted as one that kept every installation package.
        Assert.Equal(Census(released: 1, keptOrdinaryPackageCodeNotRuledOut: 1), screening.CachedPackages);
        Assert.Empty(f.Packages.PackageCodeReads);
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void Where_the_API_and_the_product_key_disagree_on_the_package_code_a_copy_carrying_either_is_kept_and_no_source_is_read(
        MsiInstallContext context)
    {
        // The API answers {55555555-...} and the product key holds AnotherPackageCode. A copy
        // carrying either is kept; one carrying a third code is let through; the sources, which
        // are scripted to refuse, are never read, so nothing is logged and nothing else is kept.
        const string SecondCandidate = @"C:\Windows\Installer\b2.msi";
        const string ThirdCandidate = @"C:\Windows\Installer\b3.msi";
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, context);
        var sid = f.Listed[0].UserSid;
        f.Msi.Registry.Holds(SecondCopysProductKey(sid, context), new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String,
            ScriptedMsiProducts.PackedForTheFake(AnotherPackageCode)));
        f.Msi.SourceListAnswers(SecondCopy, sid, context, MsiError.AccessDenied);
        f.Packages.CarriesPackageCode(Candidate, OrdinaryRecordedPackageCode);
        f.Packages.Declares(SecondCandidate, ProductA);
        f.Packages.CarriesPackageCode(SecondCandidate, AnotherPackageCode);
        f.Packages.Declares(ThirdCandidate, ProductA);
        f.Packages.CarriesPackageCode(ThirdCandidate, MissingPackageCode);
        var recorded = new List<Exception>();

        var screening = ScreeningBesideTheSecondCopy(
            f, [Package(Candidate), Package(SecondCandidate), Package(ThirdCandidate)], (ex, _) => recorded.Add(ex), TheOwner);

        Assert.Equal(
            new[]
            {
                DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductInstalled,
                DeclaredProductOutcome.DeclaredProductNotInstalled,
            },
            screening.Outcomes);
        Assert.Equal(
            new[]
            {
                DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt, DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt,
                DeclaredProductInstalledCause.None,
            },
            screening.InstalledCauses);
        Assert.Empty(recorded);
        Assert.Equal(Census(released: 1), screening.CachedPackages);
    }

    /// <summary>
    /// The same disagreement, beside an installation whose cached package is not on the disk,
    /// where the package code the check reads beside the product key's meets an error once. A
    /// cached package whose record will not read at all leaves every later read of that
    /// installation made once, so that fault is not the one used here. It is read again, and the copies are
    /// judged as a clean read judges them, with no source read.
    /// </summary>
    [Theory]
    [InlineData(MsiError.BadConfiguration, MsiInstallContext.Machine)]
    [InlineData(MsiError.AccessDenied, MsiInstallContext.Machine)]
    [InlineData(MsiError.BadConfiguration, MsiInstallContext.UserManaged)]
    public void Where_the_API_and_the_product_key_disagree_a_package_code_read_that_meets_an_error_once_leaves_the_copies_as_a_clean_read_does(
        uint error, MsiInstallContext context)
    {
        const string SecondCandidate = @"C:\Windows\Installer\b2.msi";
        const string ThirdCandidate = @"C:\Windows\Installer\b3.msi";
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.NotAFile, context);
        var sid = f.Listed[0].UserSid;
        f.Msi.Registry.Holds(SecondCopysProductKey(sid, context), new RegistryValue(
            MsiInstallProperty.PackageCode, RegistryValueKind.String,
            ScriptedMsiProducts.PackedForTheFake(AnotherPackageCode)));
        f.Msi.SourceListAnswers(SecondCopy, sid, context, MsiError.AccessDenied);
        f.Msi.ReadMeetsError("product", SecondCopy, null, sid, context, MsiInstallProperty.PackageCode, error, after: PackageCodeReadsBeforeBoth);
        f.Packages.CarriesPackageCode(Candidate, OrdinaryRecordedPackageCode);
        f.Packages.Declares(SecondCandidate, ProductA);
        f.Packages.CarriesPackageCode(SecondCandidate, AnotherPackageCode);
        f.Packages.Declares(ThirdCandidate, ProductA);
        f.Packages.CarriesPackageCode(ThirdCandidate, MissingPackageCode);
        var recorded = new List<Exception>();

        var screening = ScreeningBesideTheSecondCopy(
            f, [Package(Candidate), Package(SecondCandidate), Package(ThirdCandidate)], (ex, _) => recorded.Add(ex), TheOwner);

        Assert.Equal(
            new[]
            {
                DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductInstalled,
                DeclaredProductOutcome.DeclaredProductNotInstalled,
            },
            screening.Outcomes);
        Assert.Equal(
            new[]
            {
                DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt, DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt,
                DeclaredProductInstalledCause.None,
            },
            screening.InstalledCauses);
        Assert.Empty(recorded);
        Assert.Equal(Census(released: 1), screening.CachedPackages);
        // The error was met, by the read beside the product key's: the reads before it, then that
        // read, the read made again and the read that confirms it.
        Assert.Equal(0, f.Msi.ReadErrorsToCome("product", SecondCopy, null, sid, context, MsiInstallProperty.PackageCode));
        Assert.Equal(PackageCodeReadsBeforeBoth + 3,
            f.Msi.RecordReads.Count(r => r.Property == MsiInstallProperty.PackageCode && r.ProductCode == SecondCopy));
    }

    /// <summary>
    /// How many times the package code of an ordinary installation whose cached package does not
    /// read is read before the read beside its product key's: once to find the installation
    /// ordinary and once more for its recorded package code.
    /// </summary>
    private const int PackageCodeReadsBeforeBoth = 2;

    [Fact]
    public void A_copy_with_no_revision_number_is_let_through_beside_an_ordinary_installation_whose_cached_package_does_not_read()
    {
        // Its package code does not read because its summary holds no Revision Number, so it
        // carries no package code and is no installation's source.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, MsiInstallContext.Machine);
        f.Packages.CarriesPackageCode(Candidate, null);
        f.Packages.HasNoRevisionNumber(Candidate);

        var screening = ScreeningBesideTheSecondCopy(f, recordRefusal: null, account: TheOwner);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductNotInstalled, DeclaredProductInstalledCause.None),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([Candidate], f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_copy_whose_package_code_does_not_read_and_which_has_a_revision_number_is_still_kept()
    {
        // The other half of the test above: no package code, and not shown to have no Revision
        // Number.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, MsiInstallContext.Machine);
        f.Packages.CarriesPackageCode(Candidate, null);

        var screening = ScreeningBesideTheSecondCopy(f, recordRefusal: null, account: TheOwner);

        Assert.Equal(
            (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.UndeclaredPackageCodeUnread),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([Candidate], f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void A_copy_with_no_revision_number_is_let_through_beside_a_missing_recorded_package()
    {
        // The same on the path for an installation of the copy's own program whose recorded
        // package names nothing.
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        CarriesPackageCode(f.Packages, Candidate, null);
        f.Packages.HasNoRevisionNumber(Candidate);

        var outcome = ScreenTheCopy(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Equal([Candidate], f.Packages.NoRevisionNumberReads);
    }

    [Fact]
    public void No_candidates_package_code_is_read_where_no_ordinary_installation_has_a_cached_package_that_does_not_read()
    {
        // The installation's cached package declares a code, so it links to the candidate's own
        // and sets no package code to put a copy to.
        var f = ACopyBesideASecondCopy(MsiInstallContext.Machine);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, SetupFolder);
        f.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);

        var screening = ScreeningBesideTheSecondCopy(f, account: TheOwner);

        // Let through as another file than the installation's cached package, which it declares.
        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Empty(f.Packages.PackageCodeReads);
        Assert.Empty(f.Msi.RecordReads);
    }

    [Fact]
    public void No_candidates_package_code_is_read_where_a_record_does_not_show_an_ordinary_installation()
    {
        // The record shows a second instance, so nothing is taken from it, and every
        // installation package is kept without the package code being asked.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(CachedPackageFault.ReadFails, MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine, instanceType: "1");

        var screening = ScreeningBesideTheSecondCopy(f, account: TheOwner);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Empty(f.Packages.PackageCodeReads);
    }

    [Fact]
    public void A_copy_whose_own_product_is_installed_is_kept_where_it_carries_the_package_code_an_ordinary_installation_records()
    {
        // Product A is installed per machine and caches another file than the copy, which alone
        // lets the copy through as another file. An installation under another code, whose cached
        // package does not read and whose record is ordinary, records the package code the copy
        // carries.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsPackage(SecondCopy, null, MsiInstallContext.Machine, SecondCopysPackage);
        f.Msi.PackageReadAnswers(SecondCopy, null, MsiInstallContext.Machine, MsiError.AccessDenied);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);
        ListedInstallation[] listed = [new(SecondCopy, null, (int)MsiInstallContext.Machine, false)];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            ScreenTheCopyBesideAnOrdinaryInstallation(f, listed, AnotherPackageCode));
        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled,
            ScreenTheCopyBesideAnOrdinaryInstallation(f, listed, OrdinaryRecordedPackageCode));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], listed, [], default, null, InInstallerFolder);
        Assert.Equal(DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt, screening.InstalledCauses[0]);
    }

    private static DeclaredProductOutcome ScreenTheCopyBesideAnOrdinaryInstallation(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        ListedInstallation[] listed, string copysPackageCode)
    {
        f.Packages.CarriesPackageCode(Candidate, copysPackageCode);
        return ScreenTheCopy(f, installations: listed, runningAccount: TheOwner);
    }

    [Fact]
    public void Another_accounts_per_user_unmanaged_installation_adds_no_package_code_to_put_a_copy_to()
    {
        // Its record is not read, being another account's and unmanaged, so it keeps every
        // installation package, and neither its package code nor any copy's is read.
        var f = AnOrdinaryInstallationWhoseCachedPackageDoesNotRead(
            CachedPackageFault.ReadFails, MsiInstallContext.UserUnmanaged);
        f.Packages.CarriesPackageCode(Candidate, OrdinaryRecordedPackageCode);

        var screening = ScreeningBesideTheSecondCopy(f, account: SomebodyElse);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(DeclaredProductInstalledCause.None, screening.InstalledCauses[0]);
        Assert.Empty(f.Packages.PackageCodeReads);
        Assert.Empty(f.Msi.RecordReads);
        Assert.DoesNotContain(f.Msi.Registry.Reads,
            read => read.Contains(ScriptedMsiProducts.PackedForTheFake(SecondCopy), StringComparison.Ordinal)
                && !read.EndsWith("InstallProperties", StringComparison.Ordinal));
    }

    // ---- What the pass counts of the cached packages and records it read ----
    //
    // The census the screening carries, which the report sends. Each test reads the census
    // of one pass over the second copy's fixture.

    private static CachedPackageCensus CensusBesideTheSecondCopy(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        IRunningAccount? account = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, account)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

    private static CachedPackageCensus Census(
        int read = 1, int pathUnreadable = 0, int noneRecorded = 0, int notThere = 0, int wouldNotRead = 0,
        int noProductCode = 0, int anotherAccount = 0, int packageCodeUnanswered = 0,
        int instanceTypeNotOrdinary = 0, int perMachine = 0, int released = 0,
        int unruled = 0, int unseenPathUnreadable = 0, int unseenNoneRecorded = 0, int unseenNotThere = 0,
        int unseenWouldNotIdentify = 0, int unseenWouldNotRead = 0, int unseenNoProductCode = 0,
        int unseenPerUserUnmanaged = 0, int unseenSourcesGivenUp = 0, int unseenSourceNotRuledOut = 0,
        int unseenPerMachine = 0, int unseenByName = 0, int opensNoPackage = 0, int releasedBySources = 0,
        int keptOtherAnswer = 0, int keptRegistryDisagrees = 0, int keptSourcesNotRuledOut = 0,
        int keptOrdinaryPackageCodeNotRuledOut = 0,
        int sourcesAnotherAccount = 0, int sourcesInstallSource = 0, int sourcesInstallProperties = 0,
        int sourcesWouldNotRead = 0, int sourcesFormPackageName = 0, int sourcesSourceListKey = 0,
        int sourcesForm = 0, int sourcesPackage = 0, int sourcesGivenUp = 0, int sourcesSystemsOwn = 0,
        int heldByNameForUnreadablePackageCode = 0, int heldByNameForForm = 0,
        int heldByProductCodeForLostCopy = 0, int keptProductCodeMayDiffer = 0,
        int? unansweredEmpty = null, int unanswered1610 = 0, int unansweredOther = 0) =>
        new(read, pathUnreadable, noneRecorded, notThere, wouldNotRead, noProductCode,
            anotherAccount, packageCodeUnanswered, instanceTypeNotOrdinary, perMachine, released,
            unruled, unseenPathUnreadable, unseenNoneRecorded, unseenNotThere, unseenWouldNotIdentify,
            unseenWouldNotRead, unseenNoProductCode, unseenPerUserUnmanaged, unseenSourcesGivenUp,
            unseenSourceNotRuledOut, unseenPerMachine, unseenByName, opensNoPackage, releasedBySources,
            keptOtherAnswer, keptRegistryDisagrees, keptSourcesNotRuledOut, keptOrdinaryPackageCodeNotRuledOut,
            sourcesAnotherAccount, sourcesInstallSource, sourcesInstallProperties, sourcesWouldNotRead,
            sourcesFormPackageName, sourcesSourceListKey, sourcesForm, sourcesPackage, sourcesGivenUp,
            sourcesSystemsOwn, heldByNameForUnreadablePackageCode, heldByNameForForm,
            heldByProductCodeForLostCopy, keptProductCodeMayDiffer,
            unansweredEmpty ?? packageCodeUnanswered - unanswered1610 - unansweredOther,
            unanswered1610, unansweredOther);

    [Theory]
    [InlineData(CachedPackageFault.ReadFails)]
    [InlineData(CachedPackageFault.NamesNoPackage)]
    [InlineData(CachedPackageFault.NotAFile)]
    [InlineData(CachedPackageFault.NoIdentity)]
    [InlineData(CachedPackageFault.APatch)]
    [InlineData(CachedPackageFault.NoCode)]
    [InlineData(CachedPackageFault.MalformedCode)]
    public void An_installation_keeping_every_installation_package_is_counted_by_what_its_cached_package_gave(
        CachedPackageFault fault)
    {
        // Another account's installation, whose record is not read. It is counted once by what
        // its cached package gave and once by why its record did not settle it.
        var f = ACopyBesideASecondCopy();
        Break(f, fault, OtherUserSid, MsiInstallContext.UserUnmanaged);

        var census = CensusBesideTheSecondCopy(f, SomebodyElse);

        var expected = fault switch
        {
            CachedPackageFault.ReadFails => Census(pathUnreadable: 1, anotherAccount: 1),
            CachedPackageFault.NamesNoPackage => Census(noneRecorded: 1, anotherAccount: 1, keptSourcesNotRuledOut: 1,
                sourcesAnotherAccount: 1),
            CachedPackageFault.NotAFile => Census(notThere: 1, anotherAccount: 1),
            CachedPackageFault.NoIdentity => Census(wouldNotRead: 1, anotherAccount: 1),
            _ => Census(noProductCode: 1, anotherAccount: 1),
        };
        Assert.Equal(expected, census);
    }

    [Fact]
    public void A_per_machine_installation_whose_package_code_does_not_answer_is_counted_as_per_machine()
    {
        var f = AnUnreadCachedPackage(MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);
        f.Msi.PackageCodeAnswers(SecondCopy, null, MsiInstallContext.Machine, MsiError.UnknownProperty);

        Assert.Equal(
            Census(pathUnreadable: 1, packageCodeUnanswered: 1, perMachine: 1),
            CensusBesideTheSecondCopy(f, TheOwner));
    }

    [Fact]
    public void The_running_accounts_own_installation_read_as_a_second_instance_is_counted_by_its_InstanceType()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged, instanceType: "1");

        Assert.Equal(
            Census(pathUnreadable: 1, instanceTypeNotOrdinary: 1),
            CensusBesideTheSecondCopy(f, TheOwner));
    }

    [Fact]
    public void An_InstanceType_that_will_not_read_is_counted_with_one_read_as_a_second_instance()
    {
        var f = AnUnreadCachedPackage();
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);
        f.Msi.InstanceTypeAnswers(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged, MsiError.AccessDenied);

        Assert.Equal(
            Census(pathUnreadable: 1, instanceTypeNotOrdinary: 1),
            CensusBesideTheSecondCopy(f, TheOwner));
    }

    [Fact]
    public void An_installation_whose_record_shows_it_ordinary_is_counted_as_keeping_nothing()
    {
        var f = AnUnreadCachedPackage(MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);

        Assert.Equal(Census(released: 1), CensusBesideTheSecondCopy(f, TheOwner));
    }

    [Fact]
    public void An_installation_whose_cached_package_declares_a_code_is_counted_as_read_and_nothing_else()
    {
        // Linked under the code its cached package declares, so it keeps nothing.
        var f = ACopyBesideASecondCopy();

        Assert.Equal(Census(), CensusBesideTheSecondCopy(f, SomebodyElse));
    }

    [Fact]
    public void Every_listed_installation_is_counted_once_in_a_pass_of_many_candidates()
    {
        // The installations are read once for the pass, whichever candidate reaches them
        // first, so a second candidate adds nothing to the counts. The second candidate
        // declares a product that is not installed and not listed, so it reaches the
        // installations after the first, and the hold they set keeps it.
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        const string ProductD = "{77777777-7777-7777-7777-777777777777}";
        var f = ACopyBesideASecondCopy();
        f.Packages.Declares(OtherCandidate, ProductD);
        f.Msi.NotInstalled(ProductD, MsiError.UnknownProduct);
        f.Msi.RecordsPackage(ProductB, null, MsiInstallContext.Machine, string.Empty);
        f.Msi.PackageCodeAnswers(ProductB, null, MsiInstallContext.Machine, MsiError.UnknownProperty);
        f.Msi.InstanceTypeAnswers(ProductB, null, MsiInstallContext.Machine, MsiError.UnknownProperty);
        f.Msi.Registry.Holds(InstallPropertiesKey("22222222222222222222222222222222"));
        f.Msi.PackageNameAnswers(ProductB, null, MsiInstallContext.Machine, MsiError.UnknownProduct);
        KeyHoldsAPackageCode(f.Msi, ProductB);
        f = f with { Listed = [.. f.Listed, ListedPerMachine(ProductB)] };

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, SomebodyElse)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[1]);
        Assert.Equal(Census(read: 2, noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptOtherAnswer: 1),
            screening.CachedPackages);
        // Read by the check for a package code and by the read of what the record shows, once
        // each for the pass.
        Assert.Equal(2, f.Msi.RecordReads.Count(
            read => read == (MsiInstallProperty.PackageCode, ProductB, (string?)null, MsiInstallContext.Machine)));
    }

    [Fact]
    public void A_pass_in_which_no_installation_package_reaches_the_installations_counts_nothing()
    {
        // The only candidate yields no product code of its own, so the pass never asks about
        // a product and never reads an installation's cached package. A census of zeros then
        // says the step did not run, where one read installation says it ran.
        var f = ACopyBesideASecondCopy();
        f.Packages.YieldsNothing(Candidate);

        Assert.Equal(CachedPackageCensus.None, CensusBesideTheSecondCopy(f, SomebodyElse));
        Assert.Empty(f.Msi.PackageReads);
    }

    [Fact]
    public void A_check_without_its_file_readers_counts_no_installation()
    {
        // It reads no cached package, so it has no reason to give for one, and it counts the
        // installation nowhere rather than under a reason it did not meet. Every installation
        // package is kept all the same.
        var f = ACopyBesideASecondCopy();

        var screening = ScriptedCheck(f.Msi, f.Packages, runningAccount: SomebodyElse)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(CachedPackageCensus.None, screening.CachedPackages);
        Assert.True(screening.Outcomes[0].Withholds());
    }

    // ---- An installation with no package to open ----
    //
    // Office Click-to-Run can register Office's features with Windows Installer as a product
    // of its own, per machine, recording no cached package, no package code and no source
    // list. Windows Installer has nothing to open for it, so it sets no hold. Where any one
    // of the answers that show it changes, its sources are read instead and, as they cannot be
    // ruled out, it keeps every installation package.
    // The tests after the first change those answers one at a time, or set the registration
    // beside a copy declaring its own code, beside other installations, or beside a source
    // list that appears or goes while the pass runs.

    /// <summary>The product code Office Click-to-Run registers Office's features under.</summary>
    private const string OfficeFeatures = "{9AC08E99-230B-47e8-9721-4577B7F124EA}";

    /// <summary>
    /// Its <c>SourceList</c> key, the code in the packed form the registry holds it under.
    /// </summary>
    private const string OfficeFeaturesSourceList =
        @"SOFTWARE\Classes\Installer\Products\99E80CA9B0328E74791254777B1F42AE\SourceList";

    /// <summary>Its <c>InstallProperties</c> key.</summary>
    private const string OfficeFeaturesInstallProperties =
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\S-1-5-18\Products\"
        + @"99E80CA9B0328E74791254777B1F42AE\InstallProperties";

    /// <summary>
    /// The candidate declares product A, which is not installed. The one installation listed
    /// is Office's feature registration, per machine, answering as Windows answers for it: no
    /// LocalPackage or InstallSource (ERROR_UNKNOWN_PROPERTY), an empty PackageCode and
    /// InstanceType, its package name ERROR_UNKNOWN_PRODUCT as a product property and
    /// ERROR_BAD_CONFIGURATION off the source list, and neither its InstallProperties key nor
    /// its SourceList key there. Each test starts from it.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        ACopyBesideOfficesFeatureRegistration(bool marked = false)
    {
        var packages = new ScriptedPackageIdentities();
        packages.Declares(Candidate, ProductA);
        // A test that makes the registration answer as an ordinary installation has it record
        // {55555555-...}, so the copy carries another package code and is let through.
        packages.CarriesPackageCode(Candidate, AnotherPackageCode);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        AnswersAsOfficesFeatureRegistration(msi, OfficeFeatures);
        msi.Registry.Answers(OfficeFeaturesSourceList, RegistryKeyPresence.Absent);
        msi.Registry.Answers(OfficeFeaturesInstallProperties, RegistryKeyPresence.Absent);

        var files = new ScriptedFileIdentities();
        files.Opens(Candidate, 1);

        var disk = new MockFileSystem();
        disk.AddFile(Candidate, new MockFileData(new byte[100]));

        return (packages, msi, files, disk,
            [new ListedInstallation(OfficeFeatures, null, (int)MsiInstallContext.Machine, marked)]);
    }

    /// <summary>
    /// The API's answers for Office's feature registration, per machine, under
    /// <paramref name="code"/>. The registry keys are scripted by the caller.
    /// </summary>
    private static void AnswersAsOfficesFeatureRegistration(ScriptedMsiProducts msi, string code)
    {
        msi.PackageReadAnswers(code, null, MsiInstallContext.Machine, MsiError.UnknownProperty);
        msi.PackageCodeAnswers(code, null, MsiInstallContext.Machine, MsiError.Success);
        msi.InstanceTypeAnswers(code, null, MsiInstallContext.Machine, MsiError.Success);
        msi.PackageNameAnswers(code, null, MsiInstallContext.Machine, MsiError.UnknownProduct);
        msi.InstallSourceAnswers(code, null, MsiInstallContext.Machine, MsiError.UnknownProperty);
        msi.SourceListPackageNameAnswers(code, null, MsiInstallContext.Machine, MsiError.BadConfiguration);
    }

    [Fact]
    public void Offices_feature_registration_keeps_nothing()
    {
        var f = ACopyBesideOfficesFeatureRegistration();
        RecordsAPackageCode(f.Msi, OfficeFeatures);
        var recorded = new List<Exception>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, (ex, _) => recorded.Add(ex), InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Empty(recorded);
        Assert.Equal(Census(opensNoPackage: 1), screening.CachedPackages);
        // Read by the API and at both keys, the keys by the spelling the registry holds.
        Assert.Equal(new[] { (OfficeFeatures, (string?)null, MsiInstallContext.Machine) },
            f.Msi.SourceListPackageNameReads);
        Assert.Contains(OfficeFeaturesSourceList, f.Msi.Registry.Reads);
        Assert.Contains(OfficeFeaturesInstallProperties, f.Msi.Registry.Reads);
    }

    /// <summary>One answer about Office's feature registration that does not show it has no package to open.</summary>
    public enum NoPackageFault
    {
        InstallPropertiesThere,
        InstallPropertiesUnreadable,
        SourceListThere,
        SourceListUnreadable,
        PackageNameUnknownProduct,
        PackageNameAccessDenied,
        PackageNameEmpty,
        PackageNameRead,
        LocalPackageUnreadable,
        SystemsOwnListThere,
    }

    private static void Break(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        NoPackageFault fault)
    {
        const MsiInstallContext Machine = MsiInstallContext.Machine;
        switch (fault)
        {
            case NoPackageFault.InstallPropertiesThere:
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties,
                    new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String,
                        @"C:\Windows\Installer\gone.msi"));
                break;
            case NoPackageFault.InstallPropertiesUnreadable:
                f.Msi.Registry.Answers(OfficeFeaturesInstallProperties, RegistryKeyPresence.Unreadable);
                break;
            case NoPackageFault.SourceListThere:
                f.Msi.Registry.Holds(OfficeFeaturesSourceList);
                break;
            case NoPackageFault.SourceListUnreadable:
                f.Msi.Registry.Answers(OfficeFeaturesSourceList, RegistryKeyPresence.Unreadable);
                break;
            case NoPackageFault.PackageNameUnknownProduct:
                f.Msi.SourceListPackageNameAnswers(OfficeFeatures, null, Machine, MsiError.UnknownProduct);
                break;
            case NoPackageFault.PackageNameAccessDenied:
                f.Msi.SourceListPackageNameAnswers(OfficeFeatures, null, Machine, MsiError.AccessDenied);
                break;
            case NoPackageFault.PackageNameEmpty:
                f.Msi.SourceListPackageNameAnswers(OfficeFeatures, null, Machine, MsiError.Success);
                break;
            case NoPackageFault.PackageNameRead:
                // A package name that reads as a value, which is the answer a source list gives.
                f.Msi.RecordsSources(OfficeFeatures, null, Machine, SetupName, SetupFolder);
                f.Msi.SourceListPackageNameAnswers(OfficeFeatures, null, Machine, MsiError.MoreData);
                break;
            case NoPackageFault.LocalPackageUnreadable:
                f.Msi.PackageReadAnswers(OfficeFeatures, null, Machine, MsiError.AccessDenied);
                break;
            case NoPackageFault.SystemsOwnListThere:
            {
                // S-1-5-18's own per-user installation of the code keeps a source list.
                var list = ScriptedSourceListRegistry.InHive(DirectoryGuard.SystemSid,
                    @"Software\Microsoft\Installer\Products\99E80CA9B0328E74791254777B1F42AE\SourceList");
                f.Msi.Registry.Holds(list, new RegistryValue(MsiInstallProperty.PackageName, RegistryValueKind.String, "a.msi"));
                foreach (var below in new[] { @"\Net", @"\URL", @"\Media" })
                    f.Msi.Registry.Answers(list + below, RegistryKeyPresence.Absent);
                break;
            }
        }
    }

    [Theory]
    [InlineData(NoPackageFault.InstallPropertiesThere)]
    [InlineData(NoPackageFault.InstallPropertiesUnreadable)]
    [InlineData(NoPackageFault.SourceListThere)]
    [InlineData(NoPackageFault.SourceListUnreadable)]
    [InlineData(NoPackageFault.PackageNameUnknownProduct)]
    [InlineData(NoPackageFault.PackageNameAccessDenied)]
    [InlineData(NoPackageFault.PackageNameEmpty)]
    [InlineData(NoPackageFault.PackageNameRead)]
    [InlineData(NoPackageFault.LocalPackageUnreadable)]
    [InlineData(NoPackageFault.SystemsOwnListThere)]
    public void A_registration_not_shown_to_have_no_package_to_open_keeps_every_installation_package(
        NoPackageFault fault)
    {
        var f = ACopyBesideOfficesFeatureRegistration();
        KeyHoldsAPackageCode(f.Msi, OfficeFeatures);
        Break(f, fault);
        var recorded = new List<Exception>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, (ex, _) => recorded.Add(ex), InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Single(recorded);
        // Each is counted by the answer that kept it: one that shows a source list, or none
        // where the registry disagrees or the API answers otherwise. Its sources are read all
        // the same and cannot be ruled out.
        var keptBy = fault switch
        {
            NoPackageFault.PackageNameUnknownProduct or NoPackageFault.PackageNameAccessDenied =>
                Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptOtherAnswer: 1),
            // Where no package name reads, the read of the sources stops there; where one does, it
            // stops at the SourceList key that is not there.
            NoPackageFault.PackageNameEmpty =>
                Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1,
                    sourcesWouldNotRead: 1),
            NoPackageFault.PackageNameRead =>
                Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1,
                    sourcesSourceListKey: 1),
            NoPackageFault.LocalPackageUnreadable => Census(pathUnreadable: 1, packageCodeUnanswered: 1, perMachine: 1),
            _ => Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptRegistryDisagrees: 1),
        };
        Assert.Equal(keptBy, screening.CachedPackages);
    }

    [Fact]
    public void A_per_user_registration_answering_the_same_keeps_every_installation_package()
    {
        // Per user and managed, in the running account, so its own record is read. Whether it
        // has a source list is not asked, and its sources do not read.
        const MsiInstallContext Managed = MsiInstallContext.UserManaged;
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Msi.PackageReadAnswers(OfficeFeatures, OtherUserSid, Managed, MsiError.UnknownProperty);
        f.Msi.PackageCodeAnswers(OfficeFeatures, OtherUserSid, Managed, MsiError.AccessDenied);
        f.Msi.Registry.Holds(InstallPropertiesKey("99E80CA9B0328E74791254777B1F42AE", OtherUserSid));
        f.Msi.PackageNameAnswers(OfficeFeatures, OtherUserSid, Managed, MsiError.UnknownProduct);
        f.Msi.SourceListPackageNameAnswers(OfficeFeatures, OtherUserSid, Managed, MsiError.BadConfiguration);
        f = f with { Listed = [new ListedInstallation(OfficeFeatures, OtherUserSid, (int)Managed, false)] };

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
        Assert.Empty(f.Msi.SourceListPackageNameReads);
    }

    [Fact]
    public void Without_the_registry_reader_the_registration_keeps_every_installation_package()
    {
        var f = ACopyBesideOfficesFeatureRegistration();

        var outcome = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, runningAccount: TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
    }

    [Fact]
    public void Every_such_registration_on_the_machine_has_to_show_it_has_no_package_to_open()
    {
        // Two registrations of the same shape keep nothing between them; one of them with its
        // SourceList key there keeps every installation package.
        const string Other = "{AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE}";
        const string OtherPacked = "AAAAAAAABBBBCCCCDDDDEEEEEEEEEEEE";
        foreach (var otherHasNoSources in new[] { true, false })
        {
            var f = ACopyBesideOfficesFeatureRegistration();
            AnswersAsOfficesFeatureRegistration(f.Msi, Other);
            RecordsAPackageCode(f.Msi, OfficeFeatures);
            if (otherHasNoSources) RecordsAPackageCode(f.Msi, Other);
            else KeyHoldsAPackageCode(f.Msi, Other);
            f.Msi.Registry.Answers(
                $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\S-1-5-18\Products\{OtherPacked}\InstallProperties",
                RegistryKeyPresence.Absent);
            if (otherHasNoSources)
                f.Msi.Registry.Answers($@"SOFTWARE\Classes\Installer\Products\{OtherPacked}\SourceList",
                    RegistryKeyPresence.Absent);
            else
                f.Msi.Registry.Holds($@"SOFTWARE\Classes\Installer\Products\{OtherPacked}\SourceList");
            f = f with { Listed = [.. f.Listed, ListedPerMachine(Other)] };

            var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
                .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

            Assert.Equal(
                otherHasNoSources
                    ? DeclaredProductOutcome.DeclaredProductNotInstalled
                    : DeclaredProductOutcome.SecondCopyUnestablished,
                screening.Outcomes[0]);
            Assert.Equal(
                otherHasNoSources
                    ? Census(read: 2, opensNoPackage: 2)
                    : Census(read: 2, noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, opensNoPackage: 1,
                        keptRegistryDisagrees: 1),
                screening.CachedPackages);
        }
    }

    [Fact]
    public void A_copy_declaring_the_registrations_own_code_is_let_through()
    {
        // The registration answers for the code the candidate declares, and opens nothing it
        // could be, so the candidate goes on to everything else.
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.False(outcome.Withholds());
    }

    [Fact]
    public void A_copy_declaring_the_registrations_code_is_kept_where_its_source_list_is_there()
    {
        // The must-miss half of the test above.
        var f = ACopyBesideOfficesFeatureRegistration();
        RecordsAPackageCode(f.Msi, OfficeFeatures);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.Registry.Holds(OfficeFeaturesSourceList);

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_ordinary_registration_with_no_package_to_open_is_counted_as_one(bool noSources)
    {
        // The registration's record reads as ordinary, so it sets no hold either way. With no
        // package to open it lets the copy declaring its code through and is counted as having
        // none; with its source list there it keeps the copy and is counted as ordinary.
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);
        if (!noSources) f.Msi.Registry.Holds(OfficeFeaturesSourceList);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(
            noSources
                ? DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile
                : DeclaredProductOutcome.DeclaredProductInstalled,
            screening.Outcomes[0]);
        Assert.Equal(noSources ? Census(opensNoPackage: 1) : Census(released: 1), screening.CachedPackages);
    }

    [Fact]
    public void Every_other_installation_of_the_registrations_code_is_still_read()
    {
        // A second installation of the same code, in another account's per-user unmanaged
        // context, whose source list is not read, so the candidate is kept for it whatever the
        // registration opens.
        const string OthersPackage = @"C:\Windows\Installer\other.msi";
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Packages.Declares(OthersPackage, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures, (null, MsiInstallContext.Machine), (UserSid, MsiInstallContext.UserUnmanaged));
        f.Msi.RecordsPackage(OfficeFeatures, UserSid, MsiInstallContext.UserUnmanaged, OthersPackage);
        f.Files.Opens(OthersPackage, 2);
        f.Disk.AddFile(OthersPackage, new MockFileData(new byte[100]));
        f = f with
        {
            Listed = [.. f.Listed, new ListedInstallation(OfficeFeatures, UserSid, (int)MsiInstallContext.UserUnmanaged, false)],
        };

        var outcome = ScreenBesideTheSecondCopy(f, account: TheOwner)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Contains((OfficeFeatures, (string?)UserSid, MsiInstallContext.UserUnmanaged), f.Msi.PackageReads);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void An_installation_not_ruled_out_as_a_second_copy_opens_nothing_where_it_has_no_package_to_open(
        bool noSources)
    {
        // Its record reads as ordinary, so it sets no hold, and it is listed as not ruled out
        // as a second copy, so its packages are read for every candidate.
        var f = ACopyBesideOfficesFeatureRegistration(marked: true);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);
        if (!noSources) f.Msi.Registry.Holds(OfficeFeaturesSourceList);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(
            noSources ? DeclaredProductOutcome.DeclaredProductNotInstalled : DeclaredProductOutcome.SecondCopyUnestablished,
            screening.Outcomes[0]);
        Assert.Equal(
            noSources
                ? Census(opensNoPackage: 1, unruled: 1)
                : Census(released: 1, unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void A_source_list_found_after_the_hold_was_settled_keeps_the_copy_declaring_the_code()
    {
        // The registration has no source list when the hold's step asks and has one when the
        // step reading the installations of the candidate's own code asks.
        var f = ACopyBesideOfficesFeatureRegistration();
        RecordsAPackageCode(f.Msi, OfficeFeatures);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.SourceListPackageNameAnswersInTurn(OfficeFeatures, null, MsiInstallContext.Machine,
            MsiError.BadConfiguration, MsiError.Success);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(opensNoPackage: 1), screening.CachedPackages);
        Assert.Equal(2, f.Msi.SourceListPackageNameReads.Count);
    }

    [Fact]
    public void A_source_list_found_after_the_hold_was_settled_keeps_the_copies_beside_a_possible_second_copy()
    {
        // The same, where the registration is not ruled out as a second copy and its packages
        // are read for the candidate after the hold's step.
        var f = ACopyBesideOfficesFeatureRegistration(marked: true);
        RecordsAPackageCode(f.Msi, OfficeFeatures);
        f.Msi.SourceListPackageNameAnswersInTurn(OfficeFeatures, null, MsiInstallContext.Machine,
            MsiError.BadConfiguration, MsiError.Success);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(opensNoPackage: 1, unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1),
            screening.CachedPackages);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_package_found_to_open_stands_for_the_rest_of_the_pass(bool declaredInUpperCase)
    {
        // The registration's record reads as ordinary. The hold's step finds a package for it
        // to open, and the step reading the installations of the candidate's own code takes
        // that answer without asking, in either spelling of the code, though an ask would now
        // find none.
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);
        f.Msi.SourceListPackageNameAnswersInTurn(OfficeFeatures, null, MsiInstallContext.Machine,
            MsiError.Success, MsiError.BadConfiguration);
        var declared = OfficeFeatures;
        if (declaredInUpperCase)
        {
            declared = OfficeFeatures.ToUpperInvariant();
            Assert.NotEqual(OfficeFeatures, declared);
            AnswersAsOfficesFeatureRegistration(f.Msi, declared);
        }
        f.Packages.Declares(Candidate, declared);
        f.Msi.Installed(declared);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(released: 1), screening.CachedPackages);
        Assert.Contains((declared, (string?)null, MsiInstallContext.Machine), f.Msi.PackageReads);
        Assert.Equal(new[] { (OfficeFeatures, (string?)null, MsiInstallContext.Machine) },
            f.Msi.SourceListPackageNameReads);
    }

    [Fact]
    public void The_composition_root_gives_the_check_the_running_account()
    {
        using var services = new ServiceCollection().AddInstallerCleanCore().BuildServiceProvider();

        var check = Assert.IsType<DeclaredProductCheck>(services.GetRequiredService<IDeclaredProductCheck>());

        Assert.True(check.KnowsTheRunningAccount);
    }

    // ---- A registration with no source list whose InstallProperties key records no cached package ----
    //
    // The key can hold the folder the program was installed from. With no source list there is
    // no package name to look for in it, so the folder is put to the Installer-folder test
    // through a path inside it, and the registration has no package to open where its
    // InstallSource is none, a web address or a folder shown not to be the Installer folder.
    // Anything short of that keeps every installation package, as its sources do.

    /// <summary>
    /// <see cref="ACopyBesideOfficesFeatureRegistration"/> with the registration's
    /// InstallProperties key there and recording no cached package, and its InstallSource
    /// <paramref name="folder"/>, through the API and in the key alike, or none where it is null.
    /// No file inside the folder is scripted, so a read of one throws.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        ARegistrationWithNoSourceListInstalledFrom(string? folder, bool marked = false)
    {
        var f = ACopyBesideOfficesFeatureRegistration(marked);
        KeyHoldsAPackageCode(f.Msi, OfficeFeatures);
        RegistryValue[] values = [Sz("DisplayName", "Office")];
        if (folder is not null)
        {
            f.Msi.RecordsInstallSource(OfficeFeatures, null, MsiInstallContext.Machine, folder);
            values = [.. values, Sz(MsiInstallProperty.InstallSource, folder)];
        }

        f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, values);
        return f;
    }

    /// <summary>
    /// The scan's answer to whether a folder is the Installer folder itself, on the spelling
    /// alone, a trailing '\' or not.
    /// </summary>
    private static bool? IsInstallerFolder(string folder) =>
        folder.TrimEnd('\\').Equals(InstallerFolder, StringComparison.OrdinalIgnoreCase);

    /// <summary>A share whose every read waits <see cref="HeldFor"/> before the Installer-folder test answers.</summary>
    private const string StalledShare = @"\\nas\setup\";

    /// <summary>
    /// <see cref="InInstallerFolder"/>, waiting <see cref="HeldFor"/> first for a path on
    /// <see cref="StalledShare"/>.
    /// </summary>
    private static bool? InInstallerFolderWithAStalledShare(string path)
    {
        if (path.StartsWith(StalledShare, StringComparison.OrdinalIgnoreCase)) Thread.Sleep(HeldFor);
        return InInstallerFolder(path);
    }

    /// <summary>
    /// <see cref="IsInstallerFolder"/>, waiting <see cref="HeldFor"/> first for a folder on
    /// <see cref="StalledShare"/>.
    /// </summary>
    private static bool? IsInstallerFolderWithAStalledShare(string folder)
    {
        if (folder.StartsWith(StalledShare, StringComparison.OrdinalIgnoreCase)) Thread.Sleep(HeldFor);
        return IsInstallerFolder(folder);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("https://example.com/setup/")]
    [InlineData("http://localhost/setup")]
    [InlineData(SetupFolder)]
    [InlineData(@"D:\Setup")]
    [InlineData(@"\\server\share\setup\")]
    public void A_registration_with_no_source_list_installed_from_a_folder_that_is_not_the_Installer_folder_keeps_nothing(
        string? folder)
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(folder);
        var recorded = new List<Exception>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, (ex, _) => recorded.Add(ex), InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Empty(recorded);
        Assert.Equal(Census(opensNoPackage: 1), screening.CachedPackages);
        // Its sources are not read, having no package to open, and no file in the folder is opened.
        Assert.Empty(f.Msi.PackageNameReads);
        Assert.Empty(f.Files.Reads);
    }

    [Theory]
    [InlineData(InstallerFolder + @"\")]
    [InlineData(InstallerFolder)]
    [InlineData(@"c:\windows\installer\")]
    public void A_registration_with_no_source_list_installed_from_the_Installer_folder_keeps_every_installation_package(
        string folder)
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(folder);
        var recorded = new List<string>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, (_, note) => recorded.Add(note), InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesInstallSource: 1),
            screening.CachedPackages);
        Assert.Equal(
            new[]
            {
                DeclaredProductCheck.LinksCause
                + "the installation records no cached package and has no source list, and the folder it was "
                + "installed from could not be ruled out as the Installer folder",
            },
            recorded);
        Assert.Empty(screening.RootsGivenUp);
    }

    [Fact]
    public void A_registration_with_no_source_list_installed_from_a_folder_the_test_cannot_place_keeps_every_installation_package()
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(SetupFolder);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, _ => null, isTheInstallerFolder: _ => null);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesInstallSource: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void A_registration_with_no_source_list_installed_from_a_drive_letter_with_no_drive_keeps_every_installation_package()
    {
        // A folder under a letter at which Windows reports no drive resolves to nothing, so
        // whether it is the Installer folder is not established, and with no package name there
        // is nothing to compare by name.
        var f = ARegistrationWithNoSourceListInstalledFrom(@"E:\Setup\");

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder,
                isTheInstallerFolder: folder => folder.StartsWith("E:", StringComparison.OrdinalIgnoreCase)
                    ? null
                    : IsInstallerFolder(folder));

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesInstallSource: 1),
            screening.CachedPackages);
        Assert.Empty(f.Files.Reads);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    [InlineData(null)]
    public void A_folder_test_that_answers_after_a_wait_gives_its_root_up_only_where_it_did_not_say(bool? isIt)
    {
        // A definite answer, that the folder is the Installer folder or that it is not, is the
        // read answering, however long it took; an answer of null is a read that failed, and a
        // slow one gives its root up.
        var f = ARegistrationWithNoSourceListInstalledFrom(InstallerFolder + @"\");

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            { SourceFolderSlowFailure = TimeSpan.Zero, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder,
                isTheInstallerFolder: _ =>
                {
                    Thread.Sleep(20);
                    return isIt;
                });

        Assert.Equal(
            isIt is false ? DeclaredProductOutcome.DeclaredProductNotInstalled : DeclaredProductOutcome.SecondCopyUnestablished,
            screening.Outcomes[0]);
        if (isIt is null) Assert.Equal(["C:"], screening.RootsGivenUp.Select(given => given.Root));
        else Assert.Empty(screening.RootsGivenUp);
    }

    [Fact]
    public void A_registration_with_no_source_list_is_asked_about_the_folder_it_was_installed_from_once_in_a_pass()
    {
        // The registration is read for the pass's links and again for the code its copy
        // declares, and the folder is asked about once.
        var f = ARegistrationWithNoSourceListInstalledFrom(SetupFolder);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);
        var asked = new List<string>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder,
                isTheInstallerFolder: folder =>
                {
                    asked.Add(folder);
                    return IsInstallerFolder(folder);
                });

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Equal([SetupFolder], asked);
    }

    /// <summary>
    /// One way the registration's InstallSource falls short of being none, a web address or a
    /// folder other than the Installer folder.
    /// </summary>
    public enum InstallSourceFault
    {
        WillNotRead,
        KeyHoldsItAsExpandSz,
        KeyHoldsOtherText,
        KeyHoldsNoneWhileTheApiAnswersOne,
        KeyHoldsOneWhileTheApiAnswersNone,
        NamesAVariable,
        Relative,
    }

    [Theory]
    [InlineData(InstallSourceFault.WillNotRead)]
    [InlineData(InstallSourceFault.KeyHoldsItAsExpandSz)]
    [InlineData(InstallSourceFault.KeyHoldsOtherText)]
    [InlineData(InstallSourceFault.KeyHoldsNoneWhileTheApiAnswersOne)]
    [InlineData(InstallSourceFault.KeyHoldsOneWhileTheApiAnswersNone)]
    [InlineData(InstallSourceFault.NamesAVariable)]
    [InlineData(InstallSourceFault.Relative)]
    public void A_registration_with_no_source_list_whose_InstallSource_is_not_settled_keeps_every_installation_package(
        InstallSourceFault fault)
    {
        var f = ACopyBesideOfficesFeatureRegistration();
        KeyHoldsAPackageCode(f.Msi, OfficeFeatures);
        const MsiInstallContext Machine = MsiInstallContext.Machine;
        var name = Sz("DisplayName", "Office");
        switch (fault)
        {
            case InstallSourceFault.WillNotRead:
                f.Msi.InstallSourceAnswers(OfficeFeatures, null, Machine, MsiError.AccessDenied);
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name);
                break;
            case InstallSourceFault.KeyHoldsItAsExpandSz:
                f.Msi.RecordsInstallSource(OfficeFeatures, null, Machine, SetupFolder);
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name,
                    ExpandSz(MsiInstallProperty.InstallSource, SetupFolder));
                break;
            case InstallSourceFault.KeyHoldsOtherText:
                f.Msi.RecordsInstallSource(OfficeFeatures, null, Machine, SetupFolder);
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name,
                    Sz(MsiInstallProperty.InstallSource, OtherFolder));
                break;
            case InstallSourceFault.KeyHoldsNoneWhileTheApiAnswersOne:
                f.Msi.RecordsInstallSource(OfficeFeatures, null, Machine, SetupFolder);
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name);
                break;
            case InstallSourceFault.KeyHoldsOneWhileTheApiAnswersNone:
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name,
                    Sz(MsiInstallProperty.InstallSource, SetupFolder));
                break;
            case InstallSourceFault.NamesAVariable:
                f.Msi.RecordsInstallSource(OfficeFeatures, null, Machine, @"%SystemDrive%\Setup\");
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name,
                    Sz(MsiInstallProperty.InstallSource, @"%SystemDrive%\Setup\"));
                break;
            case InstallSourceFault.Relative:
                f.Msi.RecordsInstallSource(OfficeFeatures, null, Machine, @"Setup\");
                f.Msi.Registry.Holds(OfficeFeaturesInstallProperties, name,
                    Sz(MsiInstallProperty.InstallSource, @"Setup\"));
                break;
        }

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesInstallSource: 1),
            screening.CachedPackages);
        Assert.Empty(f.Files.Reads);
    }

    [Fact]
    public void A_copy_declaring_the_code_of_a_registration_with_no_source_list_installed_from_another_folder_is_let_through()
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(SetupFolder);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Equal(Census(opensNoPackage: 1), screening.CachedPackages);
    }

    [Fact]
    public void A_copy_declaring_the_code_of_a_registration_with_no_source_list_installed_from_the_Installer_folder_is_kept()
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(InstallerFolder + @"\");
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcePackageNotRuledOut),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(screening.RootsGivenUp);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Theory]
    [InlineData(@"%SystemDrive%\Setup\", DeclaredProductInstalledCause.SourcesFormVariable)]
    [InlineData(@"Setup\", DeclaredProductInstalledCause.SourcesFormOther)]
    public void A_copy_declaring_the_code_of_a_registration_with_no_source_list_is_kept_for_what_its_InstallSource_holds(
        string folder, DeclaredProductInstalledCause cause)
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(folder);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder, isTheInstallerFolder: IsInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, cause),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Fact]
    public void A_copy_declaring_the_code_of_a_registration_installed_from_a_share_that_does_not_answer_is_counted_against_it()
    {
        var f = ARegistrationWithNoSourceListInstalledFrom(StalledShare);
        f.Packages.Declares(Candidate, OfficeFeatures);
        f.Msi.Installed(OfficeFeatures);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolderWithAStalledShare, isTheInstallerFolder: IsInstallerFolderWithAStalledShare);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesGivenUp),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([(@"\\nas\setup", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Fact]
    public void A_registration_installed_from_a_share_that_does_not_answer_keeps_every_installation_package_for_it()
    {
        // Its record does not show an ordinary installation, so it sets the hold, and the root
        // given up is all that kept it.
        var f = ARegistrationWithNoSourceListInstalledFrom(StalledShare);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolderWithAStalledShare, isTheInstallerFolder: IsInstallerFolderWithAStalledShare);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesInstallSource: 1),
            screening.CachedPackages);
        Assert.Equal([(@"\\nas\setup", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Theory]
    [InlineData(SetupFolder)]
    [InlineData(InstallerFolder + @"\")]
    [InlineData(StalledShare)]
    public void A_possible_second_copy_with_no_source_list_is_judged_by_the_folder_it_was_installed_from(string folder)
    {
        // Its record reads as ordinary, so it sets no hold, and it is listed as not ruled out as
        // a second copy, so its packages are read for every candidate.
        var f = ARegistrationWithNoSourceListInstalledFrom(folder, marked: true);
        f.Msi.AnswersItsOwnRecord(OfficeFeatures, null, MsiInstallContext.Machine);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolderWithAStalledShare, isTheInstallerFolder: IsInstallerFolderWithAStalledShare);

        switch (folder)
        {
            case SetupFolder:
                Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
                Assert.Equal(Census(opensNoPackage: 1, unruled: 1), screening.CachedPackages);
                break;
            case StalledShare:
                Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
                Assert.Equal(
                    Census(released: 1, unruled: 1, unseenSourcesGivenUp: 1, unseenPerMachine: 1),
                    screening.CachedPackages);
                Assert.Equal([(@"\\nas\setup", 1)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
                break;
            default:
                Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
                Assert.Equal(
                    Census(released: 1, unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1),
                    screening.CachedPackages);
                Assert.Empty(screening.RootsGivenUp);
                break;
        }
    }

    [Theory]
    [InlineData("LocalPackage")]
    [InlineData("ManagedLocalPackage")]
    [InlineData("localpackage")]
    public void An_InstallProperties_key_holding_a_cached_package_keeps_every_installation_package(string valueName)
    {
        // The API answers that the registration records no cached package and the registry
        // holds one, so the two do not agree that it has none.
        var f = ACopyBesideOfficesFeatureRegistration();
        f.Msi.Registry.Holds(OfficeFeaturesInstallProperties,
            new RegistryValue(valueName, RegistryValueKind.String, @"C:\Windows\Installer\gone.msi"));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptRegistryDisagrees: 1),
            screening.CachedPackages);
    }

    [Theory]
    [InlineData(NoPackageFault.PackageNameUnknownProduct,
        "the installation records no cached package, and Windows Installer answered 1605 when asked its "
        + "source list's package name")]
    [InlineData(NoPackageFault.SourceListThere,
        "the installation records no cached package, and the registry does not agree: it holds a cached "
        + "package for the installation, or a source list where Windows Installer answers that it has none, "
        + "or a key would not read")]
    [InlineData(NoPackageFault.PackageNameRead,
        "the installation records no cached package, and a source it names could not be ruled out")]
    public void A_registration_with_no_cached_package_is_logged_by_the_answer_that_kept_it(
        NoPackageFault fault, string detail)
    {
        var f = ACopyBesideOfficesFeatureRegistration();
        KeyHoldsAPackageCode(f.Msi, OfficeFeatures);
        Break(f, fault);
        var recorded = new List<string>();

        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, (_, note) => recorded.Add(note), InInstallerFolder);

        Assert.Equal(new[] { DeclaredProductCheck.LinksCause + detail }, recorded);
    }

    // ---- An installation with no cached package, judged by its sources ----
    //
    // An installation that records no cached package, and is not shown to have no package to
    // open, can open only what its source list names, so its sources are read once its
    // InstallProperties key shows it records none as well. Where every package they name is
    // seen, the installation sets no hold, and every installation package is compared with
    // those packages instead. Where one cannot be ruled out, or the key holds a cached package
    // or will not read, the installation keeps every installation package. Each test starts
    // from the fixture below and changes one thing.

    /// <summary>The code the installation recording no cached package is registered under.</summary>
    private const string NoCachedPackage = "{99999999-9999-9999-9999-999999999999}";

    /// <summary>A second installation of the same shape, registered under another code.</summary>
    private const string AnotherWithNoCachedPackage = "{BBBBBBBB-BBBB-BBBB-BBBB-BBBBBBBBBBBB}";

    /// <summary>A URL entry that is no web address, which no source list read here can rule out.</summary>
    private const string SetupUrl = "ftp://example.com/setup/";

    /// <summary>
    /// The candidate declares product A, which is not installed. The one installation listed is
    /// registered per machine under <see cref="NoCachedPackage"/>, records no cached package
    /// (ERROR_UNKNOWN_PROPERTY) and answers an empty PackageCode, so its record does not show an
    /// ordinary installation, while its product key holds one, so it records a package code. It was installed from <see cref="SetupPackage"/>, which is no
    /// longer there. Its source list and its InstallProperties key are held in the registry as
    /// the API answers them, the key holding its InstallSource and no cached package.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        ACopyBesideAnInstallationWithNoCachedPackage(bool marked = false)
    {
        var packages = new ScriptedPackageIdentities();
        packages.Declares(Candidate, ProductA);
        // A test that makes the installation answer as an ordinary one has it record
        // {55555555-...}, so the copy carries another package code and is let through.
        packages.CarriesPackageCode(Candidate, AnotherPackageCode);

        var msi = new ScriptedMsiProducts();
        msi.NotInstalled(ProductA, MsiError.UnknownProduct);
        RecordsNoCachedPackage(msi, NoCachedPackage);

        var files = new ScriptedFileIdentities();
        files.Opens(Candidate, 1);
        files.Answers(SetupPackage, FileIdentityRead.NamesNothing);

        var disk = new MockFileSystem();
        disk.AddFile(Candidate, new MockFileData(new byte[100]));

        return (packages, msi, files, disk,
            [new ListedInstallation(NoCachedPackage, null, (int)MsiInstallContext.Machine, marked)]);
    }

    /// <summary>
    /// The answers of a per-machine installation under <paramref name="code"/> that records no
    /// cached package, answers an empty PackageCode and InstanceType while its product key holds a
    /// package code, and was installed from <see cref="SetupFolder"/>.
    /// </summary>
    private static void RecordsNoCachedPackage(ScriptedMsiProducts msi, string code)
    {
        const MsiInstallContext Machine = MsiInstallContext.Machine;
        msi.PackageReadAnswers(code, null, Machine, MsiError.UnknownProperty);
        msi.PackageCodeAnswers(code, null, Machine, MsiError.Success);
        msi.InstanceTypeAnswers(code, null, Machine, MsiError.Success);
        msi.RecordsSources(code, null, Machine, SetupName, SetupFolder);
        msi.TransformsAnswers(code, null, Machine, MsiError.UnknownProperty);
        msi.InstallationsPatchesAnswer(code, null, Machine, MsiError.NoMoreItems);
        KeyHoldsAPackageCode(msi, code);
    }

    /// <summary>A package code the fixtures put in a product's record, which no candidate carries.</summary>
    private const string KeyPackageCode = "{66666666-6666-6666-6666-666666666666}";

    /// <summary>
    /// The per-machine product key of <paramref name="code"/> holds a package code, so the
    /// installation records one although the API answers an empty value, and its sources are read.
    /// </summary>
    private static void KeyHoldsAPackageCode(ScriptedMsiProducts msi, string code) =>
        msi.Registry.Holds(
            @"SOFTWARE\Classes\Installer\Products\" + ScriptedMsiProducts.PackedForTheFake(code),
            Sz(MsiInstallProperty.PackageCode, ScriptedMsiProducts.PackedForTheFake(KeyPackageCode)));

    /// <summary>
    /// The per-machine installation under <paramref name="code"/> records a package code, the API
    /// and its product key agreeing on it.
    /// </summary>
    private static void RecordsAPackageCode(ScriptedMsiProducts msi, string code)
    {
        msi.PackageCodeAnswers(code, null, MsiInstallContext.Machine, MsiError.Success, KeyPackageCode);
        KeyHoldsAPackageCode(msi, code);
    }

    private static DeclaredProductScreening ScreenBesideIt(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f,
        OrphanedFile[]? candidates = null,
        Action<Exception, string>? recordRefusal = null) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen(candidates ?? [Package(Candidate)], f.Listed, [], default, recordRefusal, InInstallerFolder);

    [Fact]
    public void An_installation_with_no_cached_package_whose_sources_are_all_seen_keeps_no_other_programs_package()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        var recorded = new List<Exception>();

        var screening = ScreenBesideIt(f, recordRefusal: (ex, _) => recorded.Add(ex));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Empty(recorded);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_its_source_in_the_Installer_folder_opens_as_is_kept_and_another_copy_let_through()
    {
        // Installed from a.msi in the Installer folder, which is the candidate. The other
        // candidate declares another product and is another file, so it goes on to the rest of
        // the check. The candidate declares a product other than the installation's, so it does
        // not show the source holds the installation's own package, and the hold for its lost
        // copy is set as well.
        const string OtherCandidate = @"C:\Windows\Installer\b2.msi";
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, CandidateName, InstallerFolder + @"\");
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        f.Files.Opens(OtherCandidate, 2);
        f.Disk.AddFile(OtherCandidate, new MockFileData(new byte[100]));

        var screening = ScreenBesideIt(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.IsAtAnotherInstallationsSources, DeclaredProductInstalledCause.None }, screening.InstalledCauses);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
    }

    [Fact]
    public void An_installation_with_no_cached_package_and_a_source_not_ruled_out_keeps_every_installation_package()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        FollowsRemoteLinks(f.Msi);
        f.Msi.RecordsUrls(NoCachedPackage, isPatch: false, null, MsiInstallContext.Machine, SetupUrl);
        var recorded = new List<Exception>();

        var screening = ScreenBesideIt(f, recordRefusal: (ex, _) => recorded.Add(ex));

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Single(recorded);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1, sourcesForm: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void An_ordinary_installation_with_no_cached_package_keeps_nothing_and_its_sources_are_not_read()
    {
        // Its record shows an ordinary installation, so it sets no hold, and a URL on its list
        // would keep every installation package if its sources were read for the hold.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Msi.RecordsUrls(NoCachedPackage, isPatch: false, null, MsiInstallContext.Machine, SetupUrl);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(released: 1), screening.CachedPackages);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Fact]
    public void Every_installation_with_no_cached_package_is_counted_by_what_its_sources_showed()
    {
        // The first installation's sources are all seen and the second's hold a URL, so the
        // second keeps every installation package and both are counted.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        FollowsRemoteLinks(f.Msi);
        RecordsNoCachedPackage(f.Msi, AnotherWithNoCachedPackage);
        f.Msi.RecordsUrls(AnotherWithNoCachedPackage, isPatch: false, null, MsiInstallContext.Machine, SetupUrl);
        f = f with { Listed = [.. f.Listed, ListedPerMachine(AnotherWithNoCachedPackage)] };

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(
            Census(read: 2, noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, releasedBySources: 1,
                keptSourcesNotRuledOut: 1, sourcesForm: 1, heldByProductCodeForLostCopy: 1),
            screening.CachedPackages);
    }

    // ---- The lost cached copy of an installation its sources release with nothing at them ----
    //
    // Windows Installer repairs such an installation from a copy of its package renamed to the
    // package name, whatever package code the copy carries, so the copy left in the Installer folder
    // can be the only one there is. With no package code to know it by, it is known by the product
    // code it declares where nothing in the record can have changed that code, and otherwise every
    // installation package is kept. Each test starts from the fixture below.

    /// <summary>The installation's lost cached copy, which declares its product code.</summary>
    private const string LostCopy = @"C:\Windows\Installer\168e9.msi";

    /// <summary>
    /// <see cref="ACopyBesideAnInstallationWithNoCachedPackage"/>, its installation enumerated under its
    /// own code as well, with its lost cached copy <see cref="LostCopy"/> in the Installer folder. Its
    /// record holds no package code that reads (the API answers it empty), no source holds a package,
    /// no transform is recorded, its InstanceType is ordinary and no patch is registered to it.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) ALostCopyBesideItsInstallation()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Msi.Installed(NoCachedPackage);
        f.Packages.Declares(LostCopy, NoCachedPackage);
        f.Packages.CarriesPackageCode(LostCopy, AnotherPackageCode);
        f.Files.Opens(LostCopy, 7);
        f.Disk.AddFile(LostCopy, new MockFileData(new byte[100]));
        return f;
    }

    /// <summary>The installation's product key, which holds its package code and any Transforms value.</summary>
    private static readonly string NoCachedPackageProductKey =
        @"SOFTWARE\Classes\Installer\Products\" + ScriptedMsiProducts.PackedForTheFake(NoCachedPackage);

    /// <summary>The installation's Patches key under UserData.</summary>
    private static readonly string NoCachedPackagePatches =
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\S-1-5-18\Products\"
        + ScriptedMsiProducts.PackedForTheFake(NoCachedPackage) + @"\Patches";

    [Fact]
    public void A_lost_copy_declaring_the_code_of_an_installation_with_nothing_at_its_sources_is_kept()
    {
        var f = ALostCopyBesideItsInstallation();
        var recorded = new List<Exception>();

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)], (ex, _) => recorded.Add(ex));

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(
            new[] { DeclaredProductInstalledCause.LostCopyByProductCode, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
        Assert.Empty(recorded);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
        Assert.Contains(NoCachedPackagePatches, f.Msi.Registry.Reads);
    }

    [Fact]
    public void A_lost_copy_is_kept_where_the_installation_has_no_Patches_key()
    {
        var f = ALostCopyBesideItsInstallation();
        f.Msi.Registry.HoldsSubKeys(NoCachedPackagePatches, new RegistrySubKeys(RegistryKeyPresence.Absent));

        var screening = ScreenBesideIt(f, [Package(LostCopy)]);

        Assert.Equal(DeclaredProductInstalledCause.LostCopyByProductCode, screening.InstalledCauses[0]);
    }

    [Fact]
    public void A_lost_copy_of_an_installation_listed_in_lower_case_is_kept()
    {
        var f = ALostCopyBesideItsInstallation();
        var lower = NoCachedPackage.ToLowerInvariant();
        RecordsNoCachedPackage(f.Msi, lower);
        f.Msi.Installed(NoCachedPackage);
        f = f with { Listed = [new ListedInstallation(lower, null, (int)MsiInstallContext.Machine, false)] };

        var screening = ScreenBesideIt(f, [Package(LostCopy)]);

        Assert.Equal(DeclaredProductInstalledCause.LostCopyByProductCode, screening.InstalledCauses[0]);
    }

    [Fact]
    public void A_lost_copy_carrying_the_package_code_of_the_package_at_its_source_is_let_through_and_nothing_more_is_read()
    {
        // The package at the source is the same package as the copy: every route to the sources
        // opens it by itself.
        var f = ALostCopyBesideItsInstallation();
        f.Files.Opens(SetupPackage, 9);
        f.Packages.Declares(SetupPackage, NoCachedPackage);
        f.Packages.CarriesPackageCode(SetupPackage, AnotherPackageCode);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
        Assert.Contains(SetupPackage, f.Packages.Reads);
        Assert.DoesNotContain(f.Msi.RecordReads, read => read.Property == MsiInstallProperty.Transforms);
        Assert.Empty(f.Msi.InstallationPatchAsks);
    }

    /// <summary>What package code the copy and the package at its source carry, where they are not shown to match.</summary>
    public enum PackageCodeDoubt
    {
        AnotherAtTheSource,
        UnreadAtTheSource,
        UnreadOnTheCopy,
    }

    [Theory]
    [InlineData(PackageCodeDoubt.AnotherAtTheSource)]
    [InlineData(PackageCodeDoubt.UnreadAtTheSource)]
    [InlineData(PackageCodeDoubt.UnreadOnTheCopy)]
    public void A_lost_copy_beside_its_own_package_at_the_source_is_kept_where_their_package_codes_are_not_shown_to_match(
        PackageCodeDoubt doubt)
    {
        // An install point patched in place or rebuilt as a minor update holds the program's product
        // code under another package code, which an ordinary repair and a removal refuse.
        var f = ALostCopyBesideItsInstallation();
        f.Files.Opens(SetupPackage, 9);
        f.Packages.Declares(SetupPackage, NoCachedPackage);
        f.Packages.CarriesPackageCode(SetupPackage, doubt switch
        {
            PackageCodeDoubt.AnotherAtTheSource => KeyPackageCode,
            PackageCodeDoubt.UnreadAtTheSource => null,
            _ => AnotherPackageCode,
        });
        if (doubt == PackageCodeDoubt.UnreadOnTheCopy) f.Packages.CarriesPackageCode(LostCopy, null);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(
            new[] { DeclaredProductInstalledCause.LostCopyByProductCode, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
        Assert.DoesNotContain(f.Msi.RecordReads, read => read.Property == MsiInstallProperty.Transforms);
    }

    /// <summary>A second source folder of the installation, beside <see cref="SetupFolder"/>.</summary>
    private const string OtherSetupFolder = @"D:\Other\";

    /// <summary>The package under the package name in <see cref="OtherSetupFolder"/>.</summary>
    private const string OtherSetupPackage = @"D:\Other\setup.msi";

    /// <summary>What the package at the installation's source is, where it is not shown to be its own.</summary>
    public enum SourcePackageDoubt
    {
        AnotherProduct,
        DeclaresNoCode,
        YieldsNothing,
        APatch,
        AnotherBesideItsOwn,
    }

    [Theory]
    [InlineData(SourcePackageDoubt.AnotherProduct)]
    [InlineData(SourcePackageDoubt.DeclaresNoCode)]
    [InlineData(SourcePackageDoubt.YieldsNothing)]
    [InlineData(SourcePackageDoubt.APatch)]
    [InlineData(SourcePackageDoubt.AnotherBesideItsOwn)]
    public void A_lost_copy_is_kept_where_a_package_at_the_source_is_not_shown_to_be_its_own(SourcePackageDoubt doubt)
    {
        // An install point whose package was replaced by a later build holds, under the package
        // name, a package declaring another product code.
        var f = ALostCopyBesideItsInstallation();
        f.Files.Opens(SetupPackage, 9);
        switch (doubt)
        {
            case SourcePackageDoubt.AnotherProduct:
                f.Packages.Declares(SetupPackage, ProductA);
                break;
            case SourcePackageDoubt.DeclaresNoCode:
                f.Packages.DeclaresNoCode(SetupPackage);
                break;
            case SourcePackageDoubt.YieldsNothing:
                f.Packages.YieldsNothing(SetupPackage);
                break;
            case SourcePackageDoubt.APatch:
                f.Packages.DeclaresPatch(SetupPackage, "{77777777-7777-7777-7777-777777777777}", NoCachedPackage);
                break;
            default:
                f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, SetupName, SetupFolder,
                    OtherSetupFolder);
                f.Packages.Declares(SetupPackage, NoCachedPackage);
                f.Packages.CarriesPackageCode(SetupPackage, AnotherPackageCode);
                f.Files.Opens(OtherSetupPackage, 10);
                f.Packages.Declares(OtherSetupPackage, ProductA);
                break;
        }

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(
            new[] { DeclaredProductInstalledCause.LostCopyByProductCode, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
        Assert.Contains(SetupPackage, f.Packages.Reads);
    }

    [Fact]
    public void A_lost_copy_is_kept_where_only_the_systems_own_per_user_list_names_a_package_of_its_code()
    {
        // S-1-5-18's own per-user installation of the code shares the record, and its list names a
        // package declaring the code. A repair of the per-machine installation opens its own list,
        // which names nothing that is there.
        const string SystemsFolder = @"D:\Systems\";
        const string SystemsPackage = @"D:\Systems\setup.msi";
        var list = ScriptedSourceListRegistry.InHive(DirectoryGuard.SystemSid,
            @"Software\Microsoft\Installer\Products\" + ScriptedMsiProducts.PackedForTheFake(NoCachedPackage)
            + @"\SourceList");
        var f = ALostCopyBesideItsInstallation();
        f.Msi.Registry.Holds(list, Sz(MsiInstallProperty.PackageName, SetupName));
        f.Msi.Registry.Holds(list + @"\Net", Sz("1", SystemsFolder));
        foreach (var key in new[] { "URL", "Media" })
            f.Msi.Registry.Answers(list + @"\" + key, RegistryKeyPresence.Absent);
        f.Files.Opens(SystemsPackage, 11);
        f.Packages.Declares(SystemsPackage, NoCachedPackage);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Contains(SystemsPackage, f.Files.Reads);
        Assert.Equal(
            new[] { DeclaredProductInstalledCause.LostCopyByProductCode, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
    }

    [Fact]
    public void Where_the_package_at_the_source_is_another_products_and_a_transform_is_recorded_every_package_is_kept()
    {
        var f = ALostCopyBesideItsInstallation();
        f.Files.Opens(SetupPackage, 9);
        f.Packages.Declares(SetupPackage, ProductA);
        f.Msi.TransformsAnswers(NoCachedPackage, null, MsiInstallContext.Machine, MsiError.Success, ":inst1.mst");

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished },
            screening.Outcomes);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptProductCodeMayDiffer: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void An_installation_recording_an_empty_package_name_keeps_every_package_before_a_lost_copy_is_looked_for()
    {
        // With no package name recorded, a copy of the package under any name repairs the program,
        // so every copy is needed and the lost copy is never told by the code it declares.
        var f = ALostCopyBesideItsInstallation();
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, "", SetupFolder);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.SecondCopyUnestablished },
            screening.Outcomes);
        Assert.Equal(DeclaredProductInstalledCause.SourcesFormPackageName, screening.InstalledCauses[0]);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1,
                sourcesFormPackageName: 1),
            screening.CachedPackages);
        Assert.DoesNotContain(f.Msi.RecordReads, read => read.Property == MsiInstallProperty.Transforms);
        Assert.Empty(f.Msi.InstallationPatchAsks);
    }

    [Fact]
    public void A_lost_copy_is_kept_by_the_package_code_its_record_holds_and_the_product_code_is_not_read()
    {
        // A second instance whose package code reads: its sources release it and the code it records
        // is what its lost copy carries.
        var f = ALostCopyBesideItsInstallation();
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine, "1");
        RecordsAPackageCode(f.Msi, NoCachedPackage);
        f.Packages.CarriesPackageCode(LostCopy, KeyPackageCode);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt, DeclaredProductInstalledCause.None },
            screening.InstalledCauses);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[1]);
        Assert.DoesNotContain(f.Msi.RecordReads, read => read.Property == MsiInstallProperty.Transforms);
        Assert.Empty(f.Msi.InstallationPatchAsks);
    }

    [Theory]
    [InlineData("C")]
    [InlineData("D")]
    public void A_candidate_beside_a_lost_copy_that_gives_no_product_code_is_kept(string how)
    {
        var f = ALostCopyBesideItsInstallation();
        if (how == "C") f.Packages.DeclaresNoCode(Candidate);
        else f.Packages.YieldsNothing(Candidate);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.Unestablished },
            screening.Outcomes);
    }

    /// <summary>What in the installation's record can have changed its product code, or did not read.</summary>
    public enum ProductCodeDoubt
    {
        TransformThroughTheApi,
        TransformInTheKey,
        TransformsUnread,
        ProductKeyUnread,
        ProductKeyAbsent,
        SecondInstance,
        InstanceTypeUnread,
        PatchThroughTheApi,
        PatchInTheKey,
        PatchesUnread,
        PatchesKeyUnread,
    }

    [Theory]
    [InlineData(ProductCodeDoubt.TransformThroughTheApi)]
    [InlineData(ProductCodeDoubt.TransformInTheKey)]
    [InlineData(ProductCodeDoubt.TransformsUnread)]
    [InlineData(ProductCodeDoubt.ProductKeyUnread)]
    [InlineData(ProductCodeDoubt.ProductKeyAbsent)]
    [InlineData(ProductCodeDoubt.SecondInstance)]
    [InlineData(ProductCodeDoubt.InstanceTypeUnread)]
    [InlineData(ProductCodeDoubt.PatchThroughTheApi)]
    [InlineData(ProductCodeDoubt.PatchInTheKey)]
    [InlineData(ProductCodeDoubt.PatchesUnread)]
    [InlineData(ProductCodeDoubt.PatchesKeyUnread)]
    public void Where_the_product_code_may_differ_every_installation_package_is_kept(ProductCodeDoubt doubt)
    {
        const MsiInstallContext Machine = MsiInstallContext.Machine;
        var f = ALostCopyBesideItsInstallation();
        var noPatchKeys = new RegistrySubKeys(RegistryKeyPresence.Present, []);
        switch (doubt)
        {
            case ProductCodeDoubt.TransformThroughTheApi:
                // The key, scripted by the fixture, holds no Transforms value.
                f.Msi.TransformsAnswers(NoCachedPackage, null, Machine, MsiError.Success, @"C:\WINDOWS\Installer\{QA}\qa.mst");
                break;
            case ProductCodeDoubt.TransformInTheKey:
                f.Msi.Registry.Holds(NoCachedPackageProductKey,
                    Sz(MsiInstallProperty.PackageCode, ScriptedMsiProducts.PackedForTheFake(KeyPackageCode)),
                    Sz(MsiInstallProperty.Transforms, ":inst1.mst"));
                break;
            case ProductCodeDoubt.TransformsUnread:
                f.Msi.TransformsAnswers(NoCachedPackage, null, Machine, MsiError.AccessDenied);
                break;
            case ProductCodeDoubt.ProductKeyUnread:
                f.Msi.Registry.Answers(NoCachedPackageProductKey, RegistryKeyPresence.Unreadable);
                break;
            case ProductCodeDoubt.ProductKeyAbsent:
                f.Msi.Registry.Answers(NoCachedPackageProductKey, RegistryKeyPresence.Absent);
                break;
            case ProductCodeDoubt.SecondInstance:
                f.Msi.InstanceTypeIs(NoCachedPackage, null, Machine, "1");
                break;
            case ProductCodeDoubt.InstanceTypeUnread:
                f.Msi.InstanceTypeAnswers(NoCachedPackage, null, Machine, MsiError.AccessDenied);
                break;
            case ProductCodeDoubt.PatchThroughTheApi:
                f.Msi.InstallationsPatchesAnswer(NoCachedPackage, null, Machine, MsiError.Success);
                f.Msi.Registry.HoldsSubKeys(NoCachedPackagePatches, noPatchKeys);
                break;
            case ProductCodeDoubt.PatchInTheKey:
                f.Msi.Registry.HoldsSubKeys(NoCachedPackagePatches,
                    new RegistrySubKeys(RegistryKeyPresence.Present, ["F1E2D3C4B5A6978812345678ABCDEF01"]));
                break;
            case ProductCodeDoubt.PatchesUnread:
                f.Msi.InstallationsPatchesAnswer(NoCachedPackage, null, Machine, MsiError.AccessDenied);
                f.Msi.Registry.HoldsSubKeys(NoCachedPackagePatches, noPatchKeys);
                break;
            default:
                f.Msi.Registry.HoldsSubKeys(NoCachedPackagePatches, new RegistrySubKeys(RegistryKeyPresence.Unreadable));
                break;
        }

        var recorded = new List<string>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(LostCopy), Package(Candidate)], f.Listed, [], default, (_, note) => recorded.Add(note),
                InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductCheck.LinksCause + DeclaredProductCheck.ProductCodeMayDifferDetail }, recorded);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptProductCodeMayDiffer: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void An_installation_with_no_InstallProperties_key_still_keeps_every_package_and_its_record_is_not_read_for_it()
    {
        var f = ALostCopyBesideItsInstallation();
        f.Msi.Registry.Answers(NoCachedPackageProperties, RegistryKeyPresence.Absent);

        var screening = ScreenBesideIt(f, [Package(LostCopy), Package(Candidate)]);

        Assert.All(screening.Outcomes, outcome => Assert.NotEqual(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome));
        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[1]);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1)
                with { KeptNoneRecordedSourcesInstallPropertiesAbsent = 1 },
            screening.CachedPackages);
        Assert.DoesNotContain(f.Msi.RecordReads, read => read.Property == MsiInstallProperty.Transforms);
        Assert.Empty(f.Msi.InstallationPatchAsks);
    }

    /// <summary>What stops the read of one installation's sources, for the count of what kept it.</summary>
    public enum SourcesStop
    {
        InstallPropertiesAbsent,
        PackageNameNotOneFile,
        PackageNotRuledOut,
        SystemsOwnListUnformed,
    }

    [Theory]
    [InlineData(SourcesStop.InstallPropertiesAbsent)]
    [InlineData(SourcesStop.PackageNameNotOneFile)]
    [InlineData(SourcesStop.PackageNotRuledOut)]
    [InlineData(SourcesStop.SystemsOwnListUnformed)]
    public void An_installation_its_sources_keep_is_counted_by_what_stopped_the_read(SourcesStop stop)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        var expected = Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1);
        switch (stop)
        {
            case SourcesStop.InstallPropertiesAbsent:
                f.Msi.Registry.Answers(NoCachedPackageProperties, RegistryKeyPresence.Absent);
                // A recorded package code that does not read is what keeps such an installation.
                expected = expected with { KeptNoneRecordedSourcesInstallPropertiesAbsent = 1 };
                break;
            case SourcesStop.PackageNameNotOneFile:
                f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, @"x\a.msi", SetupFolder);
                expected = expected with { KeptNoneRecordedSourcesFormPackageName = 1 };
                break;
            case SourcesStop.PackageNotRuledOut:
                f.Files.Answers(SetupPackage, FileIdentityRead.OpenRefused);
                expected = expected with { KeptNoneRecordedSourcesPackageNotRuledOut = 1 };
                break;
            default:
                var list = ScriptedSourceListRegistry.InHive(DirectoryGuard.SystemSid,
                    @"Software\Microsoft\Installer\Products\99999999999999999999999999999999\SourceList");
                f.Msi.Registry.Holds(list, Sz(MsiInstallProperty.PackageName, "a.msi"));
                f.Msi.Registry.Holds(list + @"\Net", Sz("1", @"%SETUP%\"));
                foreach (var key in new[] { "URL", "Media" })
                    f.Msi.Registry.Answers(list + @"\" + key, RegistryKeyPresence.Absent);
                expected = expected with { KeptNoneRecordedSourcesSystemsOwnList = 1 };
                break;
        }

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(expected, screening.CachedPackages);
    }

    [Fact]
    public void An_installation_stopped_at_a_drive_given_up_is_counted_as_given_up()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Files.Opens(SetupPackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry, TheOwner)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptSourcesNotRuledOut: 1,
                sourcesGivenUp: 1),
            screening.CachedPackages);
    }

    [Theory]
    [InlineData(MsiError.BadConfiguration, 1, 0)]
    [InlineData(MsiError.AccessDenied, 0, 1)]
    public void A_package_code_that_fails_to_read_is_counted_by_the_error_it_answered(
        uint error, int with1610, int other)
    {
        var f = AnUnreadCachedPackage(MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);
        f.Msi.PackageCodeAnswers(SecondCopy, null, MsiInstallContext.Machine, error);

        Assert.Equal(
            Census(pathUnreadable: 1, packageCodeUnanswered: 1, perMachine: 1,
                unanswered1610: with1610, unansweredOther: other),
            CensusBesideTheSecondCopy(f, TheOwner));
    }

    [Theory]
    [InlineData(MsiError.BadConfiguration)]
    [InlineData(MsiError.UnknownProduct)]
    public void A_property_read_that_stops_at_an_error_carries_it(uint error)
    {
        var msi = new ScriptedMsiProducts();
        msi.PackageCodeAnswers(NoCachedPackage, null, MsiInstallContext.Machine, error);

        var read = InstallerQueryService.ReadProductProperty(
            msi, NoCachedPackage, null, MsiInstallContext.Machine, MsiInstallProperty.PackageCode,
            WalkRestarts.ReadsOnce);

        Assert.Equal(error, read.Error);
    }

    // ---- An installation recording no cached package and no package code that reads ----

    /// <summary>The product key of the per-machine installation under <see cref="NoCachedPackage"/>.</summary>
    private const string NoCachedPackageKey =
        @"SOFTWARE\Classes\Installer\Products\99999999999999999999999999999999";

    /// <summary>What an installation's record holds where its package code is in question.</summary>
    public enum PackageCodeRecord
    {
        /// <summary>The API answers an empty value and the product key is not there.</summary>
        EmptyAndNoKey,

        /// <summary>The API answers an empty value and the product key holds no PackageCode.</summary>
        EmptyAndNoValue,

        /// <summary>The API answers ERROR_BAD_CONFIGURATION and the key holds no packed GUID.</summary>
        BadConfigurationAndNotPacked,

        EmptyAndKeyHoldsACode,
        BadConfigurationAndKeyHoldsACode,
        ReadFailsWithAccessDenied,
        ReadFailsWithUnknownProduct,
        ReadFailsWithInstallSourceAbsent,
        KeyWillNotRead,
    }

    private static void Records(ScriptedMsiProducts msi, PackageCodeRecord record)
    {
        const MsiInstallContext Machine = MsiInstallContext.Machine;
        var held = Sz(MsiInstallProperty.PackageCode, ScriptedMsiProducts.PackedForTheFake(KeyPackageCode));
        msi.Registry.Answers(NoCachedPackageKey, RegistryKeyPresence.Absent);
        switch (record)
        {
            case PackageCodeRecord.EmptyAndNoKey:
                break;
            case PackageCodeRecord.EmptyAndNoValue:
                msi.Registry.Holds(NoCachedPackageKey);
                break;
            case PackageCodeRecord.BadConfigurationAndNotPacked:
                msi.PackageCodeAnswers(NoCachedPackage, null, Machine, MsiError.BadConfiguration);
                msi.Registry.Holds(NoCachedPackageKey, Sz(MsiInstallProperty.PackageCode, "NOTAGUID"));
                break;
            case PackageCodeRecord.EmptyAndKeyHoldsACode:
                msi.Registry.Holds(NoCachedPackageKey, held);
                break;
            case PackageCodeRecord.BadConfigurationAndKeyHoldsACode:
                msi.PackageCodeAnswers(NoCachedPackage, null, Machine, MsiError.BadConfiguration);
                msi.Registry.Holds(NoCachedPackageKey, held);
                break;
            case PackageCodeRecord.ReadFailsWithAccessDenied:
                msi.PackageCodeAnswers(NoCachedPackage, null, Machine, MsiError.AccessDenied);
                break;
            case PackageCodeRecord.ReadFailsWithUnknownProduct:
                msi.PackageCodeAnswers(NoCachedPackage, null, Machine, MsiError.UnknownProduct);
                break;
            case PackageCodeRecord.ReadFailsWithInstallSourceAbsent:
                msi.PackageCodeAnswers(NoCachedPackage, null, Machine, 1612);
                break;
            case PackageCodeRecord.KeyWillNotRead:
                msi.Registry.Answers(NoCachedPackageKey, RegistryKeyPresence.Unreadable);
                break;
        }
    }

    [Theory]
    [InlineData(PackageCodeRecord.EmptyAndNoKey)]
    [InlineData(PackageCodeRecord.EmptyAndNoValue)]
    public void An_installation_recording_an_empty_package_code_is_judged_by_its_sources(PackageCodeRecord record)
    {
        // Installed from the candidate in the Installer folder. A repair that caches the package again
        // takes it from there and writes a package code back. The candidate declares the
        // installation's own product code, so the source holds its package.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, record);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, CandidateName, InstallerFolder + @"\");
        f.Packages.Declares(Candidate, NoCachedPackage);
        f.Msi.Installed(NoCachedPackage);

        var screening = ScreenBesideIt(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtItsSources),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal(Census(releasedBySources: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
    }

    [Theory]
    [InlineData(CandidateName, true)]
    [InlineData("other.msi", false)]
    [InlineData("Configuraci\u00f3n.msi", false)]
    public void An_installation_whose_package_code_is_no_GUID_keeps_the_copy_named_as_its_package_alone(
        string packageName, bool kept)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.BadConfigurationAndNotPacked);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, packageName, SetupFolder);
        var recorded = new List<Exception>();

        var screening = ScreenBesideIt(f, recordRefusal: (ex, _) => recorded.Add(ex));

        Assert.Equal(
            kept ? DeclaredProductOutcome.SecondCopyUnestablished : DeclaredProductOutcome.DeclaredProductNotInstalled,
            screening.Outcomes[0]);
        Assert.Empty(recorded);
        Assert.Equal(Census(heldByNameForUnreadablePackageCode: 1, unseenByName: kept ? 1 : 0), screening.CachedPackages);
        // Its sources are not read.
        Assert.DoesNotContain(SetupFolder + packageName, f.Files.Reads);
    }

    [Theory]
    [InlineData(CandidateName, "other.msi")]
    [InlineData("other.msi", CandidateName)]
    public void An_installation_whose_package_code_is_no_GUID_keeps_a_copy_named_as_either_package_name(
        string answered, string stored)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.BadConfigurationAndNotPacked);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, answered, SetupFolder);
        f.Msi.Registry.Holds(SourceListOf(NoCachedPackageKey), Sz(MsiInstallProperty.PackageName, stored));

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
    }

    [Fact]
    public void An_installation_whose_package_code_is_no_GUID_keeps_a_copy_whose_short_name_is_the_package_name()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.BadConfigurationAndNotPacked);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, SetupName, SetupFolder);

        // The package name is the copy's short name, so it opens the copy.
        f.Files.Opens(InstallerFolder + @"\" + SetupName, 1);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
    }

    [Theory]
    [InlineData("a folder")]
    [InlineData("REG_EXPAND_SZ")]
    public void An_installation_whose_package_code_is_no_GUID_keeps_every_copy_where_its_package_names_are_not_plain(
        string shape)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.BadConfigurationAndNotPacked);
        if (shape == "a folder")
            f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, @"sub\" + SetupName, SetupFolder);
        else
            f.Msi.Registry.Holds(SourceListOf(NoCachedPackageKey), ExpandSz(MsiInstallProperty.PackageName, SetupName));

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(0, screening.CachedPackages.HeldByNameForUnreadablePackageCode);
    }

    /// <summary>The <c>SourceList</c> key below the product key <paramref name="productKey"/>.</summary>
    private static string SourceListOf(string productKey) => productKey + @"\SourceList";

    [Theory]
    [InlineData(PackageCodeRecord.EmptyAndKeyHoldsACode)]
    [InlineData(PackageCodeRecord.BadConfigurationAndKeyHoldsACode)]
    [InlineData(PackageCodeRecord.ReadFailsWithAccessDenied)]
    [InlineData(PackageCodeRecord.ReadFailsWithUnknownProduct)]
    [InlineData(PackageCodeRecord.ReadFailsWithInstallSourceAbsent)]
    [InlineData(PackageCodeRecord.KeyWillNotRead)]
    public void An_installation_whose_package_code_is_not_shown_to_be_missing_is_judged_by_its_sources(
        PackageCodeRecord record)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, record);
        // A source that cannot be ruled out, so that judging by the sources keeps the file.
        f.Files.Answers(SetupPackage, FileIdentityRead.OpenRefused);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(0, screening.CachedPackages.HeldByNameForUnreadablePackageCode);
    }

    [Theory]
    [InlineData("LocalPackage")]
    [InlineData("ManagedLocalPackage")]
    public void An_installation_with_no_package_code_whose_key_holds_a_cached_package_keeps_every_installation_package(
        string valueName)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.EmptyAndNoKey);
        PropertiesShow(f.Msi.Registry, NoCachedPackageProperties, PropertiesFault.HoldsACachedPackage, valueName);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(0, screening.CachedPackages.HeldByNameForUnreadablePackageCode);
    }

    [Fact]
    public void An_installation_with_no_package_code_is_judged_by_its_sources_where_the_system_keeps_its_own_list()
    {
        // S-1-5-18's own per-user installation of the code shares the per-machine record, is not
        // listed, and names the candidate's folder. Only the per-machine installation reads it.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.EmptyAndNoKey);
        var list = ScriptedSourceListRegistry.InHive(DirectoryGuard.SystemSid,
            @"Software\Microsoft\Installer\Products\99999999999999999999999999999999\SourceList");
        f.Msi.Registry.Holds(list, Sz(MsiInstallProperty.PackageName, CandidateName));
        f.Msi.Registry.Holds(list + @"\Net", Sz("1", InstallerFolder + @"\"));
        foreach (var key in new[] { "URL", "Media" })
            f.Msi.Registry.Answers(list + @"\" + key, RegistryKeyPresence.Absent);
        var screening = ScreenBesideIt(f);

        Assert.NotEqual(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(0, screening.CachedPackages.HeldByNameForUnreadablePackageCode);
    }

    [Fact]
    public void An_installation_held_by_name_for_its_package_code_gives_no_code_and_takes_none_from_the_others()
    {
        // The per-machine installation's sources are refused for a form, so its recorded package
        // code stands in for them. The per-user one records no cached package
        // and a package code that is no GUID.
        var f = ACopyBesideTheRecordedPackage();
        var cause = RefuseTheSources(f, "a URL that is no web address");
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, "");
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.BadConfiguration);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, "other.msi", SetupFolder);
        f.Msi.Registry.Holds(InstallPropertiesKey("11111111111111111111111111111111", UserSid));

        Assert.Equal(
            new[]
            {
                (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
                (DeclaredProductOutcome.DeclaredProductInstalled, cause),
            },
            ScreenBesideACopyCarrying(f, OrdinaryRecordedPackageCode, []));
    }

    [Fact]
    public void A_second_copy_recording_no_cached_package_and_a_package_code_that_is_no_GUID_adds_no_package()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage(marked: true);
        Records(f.Msi, PackageCodeRecord.BadConfigurationAndNotPacked);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(heldByNameForUnreadablePackageCode: 1, unruled: 1), screening.CachedPackages);
        Assert.DoesNotContain(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_product_s_installation_held_by_name_for_its_package_code_adds_no_source_package()
    {
        // The per-machine installation records another file; the per-user one records no cached
        // package and a package code that is no GUID, so its sources are not read and only its
        // package name is held.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.Installed(ProductA,
            (null, MsiInstallContext.Machine),
            (UserSid, MsiInstallContext.UserManaged));
        f.Msi.RecordsPackage(ProductA, UserSid, MsiInstallContext.UserManaged, "");
        f.Msi.PackageCodeAnswers(ProductA, UserSid, MsiInstallContext.UserManaged, MsiError.BadConfiguration);
        f.Msi.RecordsSources(ProductA, UserSid, MsiInstallContext.UserManaged, "other.msi", SetupFolder);
        f.Msi.Registry.Holds(InstallPropertiesKey("11111111111111111111111111111111", UserSid));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.DoesNotContain(SetupFolder + "other.msi", f.Files.Reads);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_hold_set_at_a_drive_given_up_counts_its_files_there_only_where_nothing_else_set_it(
        bool heldOtherwiseToo)
    {
        // The installation's source package on drive D: does not answer within the time limit.
        // Where a second installation, read after it, keeps every installation package for a
        // URL on its list, the file is kept whatever the drive answers, so it is not counted
        // towards the drive.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Files.Opens(SetupPackage, 9);
        if (heldOtherwiseToo)
        {
            FollowsRemoteLinks(f.Msi);
            RecordsNoCachedPackage(f.Msi, AnotherWithNoCachedPackage);
            f.Msi.RecordsUrls(AnotherWithNoCachedPackage, isPatch: false, null, MsiInstallContext.Machine, SetupUrl);
            f = f with { Listed = [.. f.Listed, ListedPerMachine(AnotherWithNoCachedPackage)] };
        }
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry, TheOwner)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.NoAnswer, heldOtherwiseToo ? 0 : 1)], GivenUp(screening));
    }

    [Fact]
    public void A_copy_declaring_the_code_of_an_installation_with_no_cached_package_is_let_through_where_its_sources_are_another_file()
    {
        // The candidate declares the installation's own code. Its record reads ordinary, so the
        // installation sets no hold, and the candidate is compared with what its sources name.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Packages.Declares(Candidate, NoCachedPackage);
        f.Msi.Installed(NoCachedPackage);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Files.Opens(SetupPackage, 9);

        var outcome = ScreenBesideIt(f).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_declaring_the_code_of_an_installation_with_no_cached_package_is_kept_where_its_source_is_the_copy()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Packages.Declares(Candidate, NoCachedPackage);
        f.Msi.Installed(NoCachedPackage);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, CandidateName, InstallerFolder + @"\");

        var screening = ScreenBesideIt(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtItsSources),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_copy_declaring_the_code_of_an_installation_with_no_cached_package_whose_source_is_not_ruled_out_is_kept_where_it_carries_the_recorded_code(
        bool carriesTheRecordedCode)
    {
        // The source not ruled out is a URL that is no web address, and the package code the
        // installation records stands in for it: only a copy carrying that code can be taken there.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        FollowsRemoteLinks(f.Msi);
        f.Packages.Declares(Candidate, NoCachedPackage);
        f.Msi.Installed(NoCachedPackage);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Msi.RecordsUrls(NoCachedPackage, isPatch: false, null, MsiInstallContext.Machine, SetupUrl);
        f.Packages.CarriesPackageCode(Candidate, carriesTheRecordedCode ? OrdinaryRecordedPackageCode : AnotherPackageCode);

        var screening = ScreenBesideIt(f);

        Assert.Equal(
            carriesTheRecordedCode
                ? (DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesFormUrl)
                : (DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductInstalledCause.None),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_possible_second_copy_with_no_cached_package_opens_what_its_sources_name()
    {
        // Its record reads ordinary, so it sets no hold, and it is listed as not ruled out as a
        // second copy, so its packages are read for every candidate.
        var f = ACopyBesideAnInstallationWithNoCachedPackage(marked: true);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(released: 1, unruled: 1), screening.CachedPackages);
    }

    [Fact]
    public void A_possible_second_copy_with_no_cached_package_keeps_the_copy_its_source_opens_as()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage(marked: true);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, CandidateName, InstallerFolder + @"\");

        var screening = ScreenBesideIt(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtAnotherInstallationsSources),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_possible_second_copy_with_no_cached_package_and_a_source_not_ruled_out_keeps_every_installation_package()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage(marked: true);
        FollowsRemoteLinks(f.Msi);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Msi.RecordsUrls(NoCachedPackage, isPatch: false, null, MsiInstallContext.Machine, SetupUrl);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(released: 1, unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1),
            screening.CachedPackages);
    }

    [Fact]
    public void An_installation_with_no_cached_package_read_by_both_steps_keeps_the_copy_its_source_opens_as()
    {
        // Its record does not show an ordinary installation and it is listed as not ruled out
        // as a second copy, so its sources are read for the hold and again as a second copy's. The
        // candidate at its source declares another product, so the hold for its lost copy is set.
        var f = ACopyBesideAnInstallationWithNoCachedPackage(marked: true);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, CandidateName, InstallerFolder + @"\");

        var screening = ScreenBesideIt(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtAnotherInstallationsSources),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal(Census(releasedBySources: 1, unruled: 1, heldByProductCodeForLostCopy: 1), screening.CachedPackages);
    }

    /// <summary>The InstallProperties key of the per-machine installation under <see cref="NoCachedPackage"/>.</summary>
    private const string NoCachedPackageProperties =
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\S-1-5-18\Products\"
        + @"99999999999999999999999999999999\InstallProperties";

    /// <summary>
    /// The InstallProperties key of the installation under <see cref="NoCachedPackage"/> per user and
    /// managed in <see cref="UserSid"/>'s account, which is not the account the check runs as.
    /// </summary>
    private const string NoCachedPackageUsersProperties =
        @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\" + UserSid + @"\Products\"
        + @"99999999999999999999999999999999\InstallProperties";

    /// <summary>What an installation's InstallProperties key is scripted to show against an empty LocalPackage.</summary>
    public enum PropertiesFault
    {
        /// <summary>The key holds a cached package beside its InstallSource.</summary>
        HoldsACachedPackage,

        /// <summary>The key will not read.</summary>
        WillNotRead,
    }

    /// <summary>
    /// The InstallProperties key at <paramref name="key"/> shows <paramref name="fault"/>. A key
    /// holding a cached package holds the installation's InstallSource as the API answers it too, so
    /// the InstallSource agrees and the cached package is all that differs.
    /// </summary>
    private static void PropertiesShow(ScriptedSourceListRegistry registry, string key, PropertiesFault fault,
        string valueName = MsiInstallProperty.LocalPackage)
    {
        if (fault == PropertiesFault.WillNotRead)
        {
            registry.Answers(key, RegistryKeyPresence.Unreadable);
            return;
        }

        registry.Holds(key,
            new RegistryValue(MsiInstallProperty.InstallSource, RegistryValueKind.String, SetupFolder),
            new RegistryValue(valueName, RegistryValueKind.String, @"C:\Windows\Installer\gone.msi"));
    }

    [Theory]
    [InlineData("LocalPackage")]
    [InlineData("ManagedLocalPackage")]
    [InlineData("localpackage")]
    public void An_installation_with_no_cached_package_whose_key_holds_one_keeps_every_installation_package(
        string valueName)
    {
        // Windows Installer answers that it records no cached package and its InstallProperties
        // key holds one, so the two do not agree that it records none, and its sources are not
        // read.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        PropertiesShow(f.Msi.Registry, NoCachedPackageProperties, PropertiesFault.HoldsACachedPackage, valueName);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptRegistryDisagrees: 1),
            screening.CachedPackages);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Fact]
    public void An_installation_with_no_cached_package_whose_key_will_not_read_keeps_every_installation_package()
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        PropertiesShow(f.Msi.Registry, NoCachedPackageProperties, PropertiesFault.WillNotRead);
        var recorded = new List<string>();

        var screening = ScreenBesideIt(f, recordRefusal: (_, note) => recorded.Add(note));

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(
            Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptRegistryDisagrees: 1),
            screening.CachedPackages);
        Assert.Equal(
            new[]
            {
                DeclaredProductCheck.LinksCause
                + "the installation records no cached package, and the registry does not agree: it holds a cached "
                + "package for the installation, or a source list where Windows Installer answers that it has "
                + "none, or a key would not read",
            },
            recorded);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Theory]
    [InlineData(PropertiesFault.HoldsACachedPackage)]
    [InlineData(PropertiesFault.WillNotRead)]
    public void A_copy_declaring_the_code_of_an_installation_with_no_cached_package_is_kept_where_its_key_does_not_agree(
        PropertiesFault fault)
    {
        // The must-hit pair of the copy let through where its sources are another file: the same
        // installation, with its InstallProperties key not showing that it records no cached package.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Packages.Declares(Candidate, NoCachedPackage);
        f.Msi.Installed(NoCachedPackage);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Files.Opens(SetupPackage, 9);
        PropertiesShow(f.Msi.Registry, NoCachedPackageProperties, fault);

        var screening = ScreenBesideIt(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.NoneRecordedRegistryDisagrees),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Theory]
    [InlineData(PropertiesFault.HoldsACachedPackage)]
    [InlineData(PropertiesFault.WillNotRead)]
    public void A_possible_second_copy_with_no_cached_package_whose_key_does_not_agree_keeps_every_installation_package(
        PropertiesFault fault)
    {
        var f = ACopyBesideAnInstallationWithNoCachedPackage(marked: true);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, null, MsiInstallContext.Machine);
        PropertiesShow(f.Msi.Registry, NoCachedPackageProperties, fault);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(released: 1, unruled: 1, unseenNoneRecorded: 1, unseenPerMachine: 1),
            screening.CachedPackages);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Another_accounts_managed_installation_with_no_cached_package_is_judged_by_its_own_record(
        bool keyHoldsOne)
    {
        // Per user and managed, in an account the check does not run as. Its own record is the
        // machine's Installer\Managed key and is read, and it shows an ordinary installation, so
        // it sets no hold whatever its InstallProperties key holds, and its sources are not read.
        const MsiInstallContext Managed = MsiInstallContext.UserManaged;
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        f.Msi.PackageReadAnswers(NoCachedPackage, UserSid, Managed, MsiError.UnknownProperty);
        f.Msi.RecordsSources(NoCachedPackage, UserSid, Managed, SetupName, SetupFolder);
        f.Msi.AnswersItsOwnRecord(NoCachedPackage, UserSid, Managed);
        f = f with { Listed = [new ListedInstallation(NoCachedPackage, UserSid, (int)Managed, false)] };
        if (keyHoldsOne)
            PropertiesShow(f.Msi.Registry, NoCachedPackageUsersProperties, PropertiesFault.HoldsACachedPackage,
                "ManagedLocalPackage");

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(released: 1), screening.CachedPackages);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    // ---- An installation the caller could not rule out as a second copy ----
    //
    // The caller lists every installation with whether its InstanceType read as an
    // ordinary installation. One that did not read that way could be a second copy of
    // any program, installed from a package declaring no code the check can link it by,
    // so every candidate installation package is compared with every package it opens:
    // its cached package and the package in each folder its sources name. A candidate
    // that opens as one of them is kept, one shown to be another file from all of them
    // keeps the answer its own code gave, and where they cannot all be seen every
    // candidate that answer would let through is kept.

    private const string OtherCandidate = @"C:\Windows\Installer\b2.msi";

    /// <summary>
    /// The second copy's fixture listed as not ruled out as a second copy, in the context
    /// given. Its cached package declares the code it is registered under, so nothing
    /// links it to product A, and it was installed from <see cref="SetupPackage"/>, which
    /// is no longer there. <see cref="Candidate"/> declares product A and
    /// <see cref="OtherCandidate"/> product B, and neither product is installed. Each test
    /// changes one thing.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed)
        AMarkedSecondCopy(MsiInstallContext context = MsiInstallContext.Machine)
    {
        var f = ACopyBesideASecondCopy(context, marked: true);
        f.Packages.Declares(SecondCopysPackage, SecondCopy);
        f.Msi.RecordsSources(SecondCopy, f.Listed[0].UserSid, context, SetupName, SetupFolder);
        f.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);

        f.Packages.Declares(OtherCandidate, ProductB);
        f.Packages.CarriesPackageCode(OtherCandidate, AnotherPackageCode);
        f.Msi.NotInstalled(ProductB, MsiError.UnknownProduct);
        f.Files.Opens(OtherCandidate, 3);
        f.Disk.AddFile(OtherCandidate, new MockFileData(new byte[100]));
        return f;
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void A_candidate_beside_a_second_copy_installed_from_elsewhere_is_let_through(MsiInstallContext context)
    {
        var f = AMarkedSecondCopy(context);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductNotInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            outcomes);
        // The second copy's packages were read, by the code it is registered under, in
        // its own account and context, and both candidates were compared with them.
        Assert.Equal(new[] { (SecondCopy, f.Listed[0].UserSid, context) }, f.Msi.PackageNameReads);
        Assert.Contains(SetupPackage, f.Files.Reads);
        Assert.Contains(Candidate, f.Files.Reads);
        Assert.Contains(OtherCandidate, f.Files.Reads);
    }

    [Fact]
    public void A_second_copy_whose_cached_package_declares_the_code_it_was_installed_from_is_compared_all_the_same()
    {
        // The cached package declares product A and not the code the copy is registered
        // under. The candidate declaring product A is compared with the copy's packages
        // through that code as well, and neither candidate is the copy's package.
        var f = AMarkedSecondCopy();
        f.Packages.Declares(SecondCopysPackage, ProductA);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(
            new[]
            {
                DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
                DeclaredProductOutcome.DeclaredProductNotInstalled,
            },
            outcomes);
    }

    [Fact]
    public void A_source_list_no_walk_read_is_walked_again_for_a_later_candidate_and_that_walk_is_taken()
    {
        // The first candidate asks for the second copy's network list while it is linked to
        // product A, and every walk meets an error, so that candidate is kept. The second
        // candidate asks for the same list as a package a second copy opens, and a walk that
        // reaches the end is the list.
        var f = AMarkedSecondCopy();
        f.Packages.Declares(SecondCopysPackage, ProductA);
        f.Msi.SourceListEntryAnswersOnce(SecondCopy, f.Listed[0].UserSid, MsiInstallContext.Machine, 0,
            MsiError.BadConfiguration, WalkRestarts.Attempts);

        var screening = ScreeningBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(DeclaredProductInstalledCause.SourcesWouldNotRead, screening.InstalledCauses[0]);
        Assert.Equal(WalkRestarts.Attempts + 1, f.Msi.SourceListWalks.Count);
    }

    [Fact]
    public void A_candidate_that_opens_as_a_second_copys_cached_package_is_kept()
    {
        var f = AMarkedSecondCopy();
        f.Files.Opens(OtherCandidate, 2);

        var screening = ScreeningBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[1]);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAnotherCachedPackage }, screening.InstalledCauses);
    }

    [Fact]
    public void A_candidate_that_opens_as_a_second_copys_source_package_is_kept()
    {
        var f = AMarkedSecondCopy();
        f.Files.Opens(SetupPackage, 3);

        var screening = ScreeningBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[1]);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtAnotherInstallationsSources }, screening.InstalledCauses);
    }

    [Fact]
    public void A_second_copy_installed_from_the_Installer_folder_keeps_the_installation_package_it_opens_as()
    {
        // Installed from c.msi in the Installer folder, a third candidate. The other two are
        // other files and keep the answers their own codes gave.
        const string Named = @"C:\Windows\Installer\c.msi";
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, "c.msi", InstallerFolder + @"\");
        f.Packages.Declares(Named, ProductA);
        f.Files.Opens(Named, 5);
        f.Disk.AddFile(Named, new MockFileData(new byte[100]));

        var screening = ScreeningBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate), Package(Named)]);

        Assert.Equal(
            new[]
            {
                DeclaredProductOutcome.DeclaredProductNotInstalled,
                DeclaredProductOutcome.DeclaredProductNotInstalled,
                DeclaredProductOutcome.DeclaredProductInstalled,
            },
            screening.Outcomes);
        Assert.Equal(new[] { DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.None, DeclaredProductInstalledCause.IsAtAnotherInstallationsSources }, screening.InstalledCauses);
    }

    [Fact]
    public void Every_installation_package_is_kept_beside_a_per_user_unmanaged_second_copy()
    {
        // Its source list is not read in that context, in any account.
        var f = AMarkedSecondCopy(MsiInstallContext.UserUnmanaged);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Theory]
    [InlineData(CachedPackageFault.ReadFails)]
    [InlineData(CachedPackageFault.NotAFile)]
    [InlineData(CachedPackageFault.NoIdentity)]
    [InlineData(CachedPackageFault.APatch)]
    [InlineData(CachedPackageFault.NoCode)]
    [InlineData(CachedPackageFault.MalformedCode)]
    public void Every_installation_package_is_kept_beside_a_second_copy_whose_cached_package_does_not_say_what_it_declares(
        CachedPackageFault fault)
    {
        // The installation's own record answers as an ordinary installation, so its
        // cached package failing to read keeps nothing through the links. The caller
        // listed it as not ruled out as a second copy, and that is what keeps every file.
        // One recording no cached package opens what its sources name (the test after this).
        var f = AMarkedSecondCopy();
        Break(f, fault, null, MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
    }

    [Theory]
    [InlineData(MsiInstallContext.Machine)]
    [InlineData(MsiInstallContext.UserManaged)]
    public void A_second_copy_recording_no_cached_package_opens_what_its_sources_name(MsiInstallContext context)
    {
        // Its own record answers as an ordinary installation, so it sets no hold, and its
        // sources name a package that is no longer there, so every candidate goes on.
        var f = AMarkedSecondCopy(context);
        var sid = f.Listed[0].UserSid;
        Break(f, CachedPackageFault.NamesNoPackage, sid, context);
        f.Msi.AnswersItsOwnRecord(SecondCopy, sid, context);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductNotInstalled, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(Census(released: 1, unruled: 1), screening.CachedPackages);
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_check_built_without_its_file_readers_keeps_every_installation_package_beside_a_second_copy()
    {
        // Such a check cannot see what the second copy opens. Its own record answers as
        // an ordinary installation, so the links keep nothing.
        var f = AMarkedSecondCopy();
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);

        var outcomes = ScriptedCheck(f.Msi, f.Packages)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, []).Outcomes;

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Empty(f.Files.Reads);
    }

    [Fact]
    public void A_candidate_whose_product_caches_another_file_is_kept_where_a_second_copy_opens_it()
    {
        // Product A is installed and caches another file, which alone lets the candidate
        // through. The second copy's cached package is the candidate.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        f.Files.Opens(Candidate, 2);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAnotherCachedPackage),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_candidate_whose_product_caches_another_file_is_let_through_beside_a_second_copy_opening_other_files()
    {
        // The must-miss half of the test above. The candidate is compared with its own
        // product's packages and the second copy's in one read of its identity.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Single(f.Files.Reads, read => read == Candidate);
        Assert.Contains((SecondCopy, (string?)null, MsiInstallContext.Machine), f.Msi.PackageNameReads);
    }

    [Fact]
    public void A_candidate_that_is_its_own_products_cached_package_and_a_second_copys_is_counted_as_its_own()
    {
        // Its own product's cached package and the second copy's both open as the candidate.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        f.Files.Opens(Recorded, 1);
        f.Files.Opens(SecondCopysPackage, 1);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsItsCachedPackage),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_candidate_at_its_own_products_sources_and_a_second_copys_cached_package_is_counted_as_its_own()
    {
        // The package both products were installed from and the second copy's cached package
        // open as the candidate, and its own product's cached package does not.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        f.Files.Opens(SetupPackage, 1);
        f.Files.Opens(SecondCopysPackage, 1);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAtItsSources),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_candidate_at_a_second_copys_sources_and_its_cached_package_is_counted_as_its_cached_package()
    {
        var f = AMarkedSecondCopy();
        f.Files.Opens(SetupPackage, 1);
        f.Files.Opens(SecondCopysPackage, 1);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsAnotherCachedPackage),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    /// <summary>
    /// Product A installed once per machine, caching <see cref="Recorded"/>, a file of its
    /// own declaring product A, and installed from <see cref="SetupPackage"/>.
    /// </summary>
    private static void AlsoInstallProductA(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) f)
    {
        f.Msi.Installed(ProductA);
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, Recorded);
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, SetupFolder);
        f.Packages.Declares(Recorded, ProductA);
        f.Files.Opens(Recorded, 5);
        f.Disk.AddFile(Recorded, new MockFileData(new byte[100]));
    }

    [Fact]
    public void The_second_of_two_second_copies_can_be_the_one_that_opens_the_candidate()
    {
        // Every such installation is read, and the first opening other files does not
        // settle the candidate.
        const string ThirdCopy = "{66666666-6666-6666-6666-666666666666}";
        const string ThirdCopysPackage = @"C:\Windows\Installer\copy3.msi";
        var f = AMarkedSecondCopy();
        f.Msi.RecordsPackage(ThirdCopy, null, MsiInstallContext.Machine, ThirdCopysPackage);
        f.Msi.RecordsSources(ThirdCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Packages.Declares(ThirdCopysPackage, ThirdCopy);
        f.Files.Opens(ThirdCopysPackage, 6);
        f.Files.Opens(OtherPackage, 1);
        f.Disk.AddFile(ThirdCopysPackage, new MockFileData(new byte[100]));
        f = f with { Listed = [.. f.Listed, new ListedInstallation(ThirdCopy, null, (int)MsiInstallContext.Machine, true)] };

        var screening = ScreeningBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[0]);
        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[1]);
        Assert.Equal(new[] { DeclaredProductInstalledCause.IsAtAnotherInstallationsSources, DeclaredProductInstalledCause.None }, screening.InstalledCauses);
    }

    [Fact]
    public void A_candidate_its_own_product_keeps_stays_kept_for_that_where_a_second_copys_packages_cannot_be_seen()
    {
        // Product A is installed, records no cached package and its package name will not
        // read, so the candidate is kept on its own product's answer whatever the second copy
        // opens.
        var f = AMarkedSecondCopy();
        f.Msi.Installed(ProductA);
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, string.Empty);
        f.Msi.PackageCodeAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);
        f.Msi.Registry.Holds(ProductAProperties);
        f.Msi.PackageNameAnswers(ProductA, null, MsiInstallContext.Machine, MsiError.AccessDenied);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.SourcesWouldNotRead),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_candidate_its_own_product_would_let_through_is_kept_where_a_second_copys_packages_cannot_be_seen()
    {
        // The other half of the test above: product A caches another file, which alone
        // lets the candidate through. The second copy's source package will not identify.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        var outcome = ScreenBesideTheSecondCopy(f)[0];

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome);
    }

    [Fact]
    public void A_candidate_its_own_product_opens_is_kept_as_installed_where_a_second_copys_packages_cannot_be_seen()
    {
        // Product A's cached package is the candidate, which keeps it whatever the second
        // copy opens.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        f.Files.Opens(Recorded, 1);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        var screening = ScreeningBesideTheSecondCopy(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.IsItsCachedPackage),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Fact]
    public void A_second_copys_packages_are_read_once_for_every_candidate_in_the_pass()
    {
        const string ThirdCandidate = @"C:\Windows\Installer\a3.msi";
        var f = AMarkedSecondCopy();
        f.Packages.Declares(ThirdCandidate, ProductA);
        f.Files.Opens(ThirdCandidate, 7);
        f.Disk.AddFile(ThirdCandidate, new MockFileData(new byte[100]));

        var outcomes = ScreenBesideTheSecondCopy(f,
            [Package(Candidate), Package(OtherCandidate), Package(ThirdCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome));
        Assert.Equal(new[] { (SecondCopy, (string?)null, MsiInstallContext.Machine) }, f.Msi.PackageNameReads);
        Assert.Single(f.Files.Reads, read => read == SetupPackage);
    }

    // ---- What the pass counts of the second copies' packages ----
    //
    // Read only where no installation sets the hold through its cached package and record.
    // The read stops at the first installation whose packages cannot all be seen, and the
    // census says which step stopped it and whether that installation is per-machine.

    [Fact]
    public void A_second_copy_whose_packages_are_all_seen_is_counted_as_checked_and_nothing_else()
    {
        var f = AMarkedSecondCopy();

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder)
            .CachedPackages;

        Assert.Equal(Census(unruled: 1), census);
    }

    [Theory]
    [InlineData(CachedPackageFault.ReadFails)]
    [InlineData(CachedPackageFault.NotAFile)]
    [InlineData(CachedPackageFault.NoIdentity)]
    [InlineData(CachedPackageFault.APatch)]
    [InlineData(CachedPackageFault.NoCode)]
    [InlineData(CachedPackageFault.MalformedCode)]
    public void A_second_copy_whose_cached_package_cannot_be_seen_is_counted_by_what_its_cached_package_gave(
        CachedPackageFault fault)
    {
        // Its own record shows an ordinary installation, so it does not set the hold through
        // the links, and the read of its packages stops at its cached package. One recording no
        // cached package is read on to its sources, and its count is under "An installation
        // with no cached package, judged by its sources".
        var f = AMarkedSecondCopy();
        Break(f, fault, null, MsiInstallContext.Machine);
        f.Msi.AnswersItsOwnRecord(SecondCopy, null, MsiInstallContext.Machine);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Equal(
            fault switch
            {
                CachedPackageFault.ReadFails => Census(released: 1, unruled: 1, unseenPathUnreadable: 1, unseenPerMachine: 1),
                CachedPackageFault.NotAFile => Census(released: 1, unruled: 1, unseenNotThere: 1, unseenPerMachine: 1),
                CachedPackageFault.NoIdentity => Census(released: 1, unruled: 1, unseenWouldNotRead: 1, unseenPerMachine: 1),
                _ => Census(released: 1, unruled: 1, unseenNoProductCode: 1, unseenPerMachine: 1),
            },
            screening.CachedPackages);
    }

    [Fact]
    public void A_second_copy_is_counted_as_a_source_not_ruled_out_by_a_check_with_no_registry_reader()
    {
        // Such a check reads the cached package and cannot read the sources, so every
        // installation package is kept and the step that stopped it is counted.
        var f = AMarkedSecondCopy();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, registry: null, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1), screening.CachedPackages);
    }

    [Fact]
    public void A_second_copy_is_counted_as_a_source_not_ruled_out_by_a_screen_with_no_Installer_folder_test()
    {
        // The sources are not read without the test of whether a package could be a file in the
        // Installer folder, so every installation package is kept and the step that stopped it is
        // counted.
        var f = AMarkedSecondCopy();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, namesAFileInInstallerFolder: null);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(Census(unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1), screening.CachedPackages);
    }

    [Fact]
    public void A_second_copy_whose_cached_package_will_not_identify_is_counted_as_that()
    {
        // The links read what the cached package declares and not its volume and file ID, so
        // the cached package declares a code there, and the read of its packages stops at
        // the identity.
        var f = AMarkedSecondCopy();
        f.Files.Answers(SecondCopysPackage, FileIdentityRead.OpenRefused);

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

        Assert.Equal(Census(unruled: 1, unseenWouldNotIdentify: 1, unseenPerMachine: 1), census);
    }

    [Fact]
    public void A_per_user_unmanaged_second_copy_is_counted_as_that_and_not_as_per_machine()
    {
        // Another account's, whose source list is not read.
        var f = AMarkedSecondCopy(MsiInstallContext.UserUnmanaged);

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, SomebodyElse)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

        Assert.Equal(Census(unruled: 1, unseenPerUserUnmanaged: 1), census);
    }

    [Fact]
    public void A_per_user_unmanaged_second_copy_of_the_running_account_has_its_packages_compared()
    {
        // The same second copy in the account the check runs as. Its source list is read from its
        // own hive, every package it opens is seen, and the candidate, being none of them, goes on.
        var f = AMarkedSecondCopy(MsiInstallContext.UserUnmanaged);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Equal(Census(unruled: 1), screening.CachedPackages);
        Assert.Contains(f.Msi.Registry.Reads, read => read.StartsWith(@"HKEY_USERS\" + OtherUserSid, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_per_user_unmanaged_installation_with_no_cached_package_is_counted_by_what_its_key_holds(
        bool keyHoldsOne)
    {
        // Another account's installation, whose record is not read and whose source list is not
        // read in that context, so it keeps every installation package whatever its key holds.
        var f = ACopyBesideASecondCopy();
        Break(f, CachedPackageFault.NamesNoPackage, OtherUserSid, MsiInstallContext.UserUnmanaged);
        if (keyHoldsOne)
            PropertiesShow(f.Msi.Registry, SecondCopysProperties(OtherUserSid), PropertiesFault.HoldsACachedPackage);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, SomebodyElse)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Equal(
            keyHoldsOne
                ? Census(noneRecorded: 1, anotherAccount: 1, keptRegistryDisagrees: 1)
                : Census(noneRecorded: 1, anotherAccount: 1, keptSourcesNotRuledOut: 1, sourcesAnotherAccount: 1),
            screening.CachedPackages);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_per_user_unmanaged_second_copy_of_the_running_account_with_no_cached_package_is_read_by_its_sources(
        bool keyHoldsOne)
    {
        // The account the check runs as owns it and its record reads as ordinary, so it sets no
        // hold and its packages are read for every candidate. Where its key records no cached
        // package either, its sources are read from its own hive, every package they name is seen
        // and the candidate, being none of them, goes on; where the key holds one, it is kept.
        var f = AMarkedSecondCopy(MsiInstallContext.UserUnmanaged);
        Break(f, CachedPackageFault.NamesNoPackage, OtherUserSid, MsiInstallContext.UserUnmanaged);
        f.Msi.AnswersItsOwnRecord(SecondCopy, OtherUserSid, MsiInstallContext.UserUnmanaged);
        if (keyHoldsOne)
            PropertiesShow(f.Msi.Registry, SecondCopysProperties(OtherUserSid), PropertiesFault.HoldsACachedPackage);
        else
            f.Msi.Registry.Holds(SecondCopysProperties(OtherUserSid), Sz(MsiInstallProperty.InstallSource, SetupFolder));

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(
            keyHoldsOne ? DeclaredProductOutcome.SecondCopyUnestablished : DeclaredProductOutcome.DeclaredProductNotInstalled,
            screening.Outcomes[0]);
        Assert.Equal(
            keyHoldsOne
                ? Census(released: 1, unruled: 1, unseenNoneRecorded: 1)
                : Census(released: 1, unruled: 1),
            screening.CachedPackages);
    }


    [Fact]
    public void A_per_user_managed_second_copy_whose_source_package_will_not_identify_is_not_counted_as_per_machine()
    {
        var f = AMarkedSecondCopy(MsiInstallContext.UserManaged);
        f.Msi.RecordsSources(SecondCopy, OtherUserSid, MsiInstallContext.UserManaged, SetupName, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, SomebodyElse)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

        Assert.Equal(Census(unruled: 1, unseenSourceNotRuledOut: 1), census);
    }

    [Fact]
    public void A_second_copy_whose_source_package_will_not_identify_is_counted_as_a_source_not_ruled_out()
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

        Assert.Equal(Census(unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1), census);
    }

    [Fact]
    public void A_second_copy_whose_source_package_does_not_answer_is_counted_as_a_source_given_up()
    {
        var f = AMarkedSecondCopy();
        f.Files.Opens(SetupPackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var census = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder)
            .CachedPackages;

        Assert.Equal(Census(unruled: 1, unseenSourcesGivenUp: 1, unseenPerMachine: 1), census);
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 1)]
    public void The_read_stops_at_the_first_second_copy_whose_packages_cannot_be_seen(bool unseenFirst, int checkedCount)
    {
        // A second per-machine copy whose source package will not identify, listed after the
        // first copy, whose packages are all seen, or before it. The read stops at it either
        // way, so the first copy is checked only where it comes first.
        const string ThirdCopy = "{66666666-6666-6666-6666-666666666666}";
        const string ThirdCopysPackage = @"C:\Windows\Installer\copy3.msi";
        var f = AMarkedSecondCopy();
        f.Msi.RecordsPackage(ThirdCopy, null, MsiInstallContext.Machine, ThirdCopysPackage);
        f.Msi.RecordsSources(ThirdCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Packages.Declares(ThirdCopysPackage, ThirdCopy);
        f.Files.Opens(ThirdCopysPackage, 6);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);
        f.Disk.AddFile(ThirdCopysPackage, new MockFileData(new byte[100]));
        var third = new ListedInstallation(ThirdCopy, null, (int)MsiInstallContext.Machine, true);
        f = f with { Listed = unseenFirst ? [third, .. f.Listed] : [.. f.Listed, third] };

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

        Assert.Equal(Census(read: 2, unruled: checkedCount, unseenSourceNotRuledOut: 1, unseenPerMachine: 1), census);
    }

    [Fact]
    public void The_second_copies_are_counted_once_in_a_pass_of_many_candidates()
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Files.Answers(OtherPackage, FileIdentityRead.OpenRefused);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Equal(Census(unruled: 1, unseenSourceNotRuledOut: 1, unseenPerMachine: 1), screening.CachedPackages);
    }

    [Fact]
    public void No_second_copy_is_read_where_an_installation_sets_the_hold_through_its_cached_package_and_record()
    {
        // The per-machine copy's cached package path will not read and its PackageCode does
        // not answer, so the links hold every candidate and its packages are not read again.
        var f = AMarkedSecondCopy();
        Break(f, CachedPackageFault.ReadFails, null, MsiInstallContext.Machine);
        f.Msi.PackageCodeAnswers(SecondCopy, null, MsiInstallContext.Machine, MsiError.UnknownProperty);

        var census = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder).CachedPackages;

        Assert.Equal(Census(pathUnreadable: 1, packageCodeUnanswered: 1, perMachine: 1), census);
        Assert.Empty(f.Msi.PackageNameReads);
    }

    [Fact]
    public void A_file_kept_for_a_second_copys_package_on_the_network_is_counted_and_the_file_it_is_not_named_as_is_not()
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Answers(SharePackage, FileIdentityRead.OpenRefused);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            { DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.DeclaredProductNotInstalled },
            screening.Outcomes);
        Assert.Equal(Census(unruled: 1, unseenByName: 1), screening.CachedPackages);
    }

    // ---- A source package that does not answer in time ----
    //
    // A source folder can be on a server that does not answer, where an open waits until
    // Windows gives up on it. The check waits for each source package's read up to its
    // time limit, and a read that has not answered by then keeps the copy as a read that
    // failed does. A drive or a share where one read has not answered, or has answered
    // false only after a long wait, is not read again in the pass. Each test holds a read
    // back for longer than the limit, and the answer it gives once released is the one that
    // lets the copy through. A package on a share carries the name of the candidate it is
    // read for, a package of another name there not being read for it (the tests after
    // these).

    /// <summary>The time limit the tests below give the check.</summary>
    private static readonly TimeSpan ShortLimit = TimeSpan.FromMilliseconds(100);

    /// <summary>How long a held read is held for at most, far past <see cref="ShortLimit"/>.</summary>
    private static readonly TimeSpan HeldFor = TimeSpan.FromSeconds(5);

    private const string ShareFolder = @"\\nas\share\a\";
    private const string CandidateName = "a.msi";
    private const string SharePackage = @"\\nas\share\a\a.msi";

    [Fact]
    public void A_copy_is_kept_when_a_source_package_of_its_product_does_not_answer_within_the_time_limit()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SharePackage, HeldFor);

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        // A package on a share is read for the candidate whose name it could be.
        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.True(clock.Elapsed < HeldFor, $"the screen took {clock.Elapsed}");
        Assert.Contains(SharePackage, files.Started);
    }

    [Fact]
    public void A_copy_is_let_through_when_a_source_package_answers_within_the_time_limit()
    {
        // The read is held back, and for less than the limit.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SharePackage, TimeSpan.FromMilliseconds(200));

        var outcome = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = HeldFor, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Contains(SharePackage, f.Files.Reads);
    }

    [Fact]
    public void A_copy_is_kept_when_whether_a_source_is_in_the_Installer_folder_does_not_answer_within_the_time_limit()
    {
        // The answer, once given, is that the source is outside the folder. The package's
        // identity is not read.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var released = new ManualResetEventSlim();

        bool? HeldInInstallerFolder(string path)
        {
            released.Wait(HeldFor);
            return InInstallerFolder(path);
        }

        var outcome = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], [], [], default, null, HeldInInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.DoesNotContain(SharePackage, f.Files.Reads);
        released.Set();
    }

    [Fact]
    public void Every_installation_package_is_kept_beside_a_second_copy_whose_source_package_does_not_answer_within_the_time_limit()
    {
        // The second copy's package is in a local folder, so it is read for every candidate.
        var f = AMarkedSecondCopy();
        f.Files.Opens(SetupPackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var outcomes = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder).Outcomes;

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Single(files.Started, read => read == SetupPackage);
    }

    [Fact]
    public void Cancelling_the_pass_ends_the_wait_for_a_source_package()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SharePackage, HeldFor);
        using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

        var clock = System.Diagnostics.Stopwatch.StartNew();
        Assert.ThrowsAny<OperationCanceledException>(() =>
            new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
                { SourceFolderTimeLimit = TimeSpan.FromMinutes(1), DriveKindOf = FixedDrive }
                .Screen([Package(Candidate)], [], [], cts.Token, null, InInstallerFolder).Outcomes);

        Assert.True(clock.Elapsed < HeldFor, $"the screen took {clock.Elapsed}");
    }

    /// <summary>
    /// Product A installed from <paramref name="heldFolder"/>, whose package is held past the
    /// limit, and product B installed from <paramref name="otherFolder"/>, whose package
    /// opens as another file. <see cref="Candidate"/> declares A and
    /// <see cref="OtherCandidate"/> B, each package carries the name of the candidate
    /// declaring its product, and B's candidate is let through only where B's source is
    /// read.
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, HeldFileIdentities Held, string OtherPackage)
        TwoProductsBesideAHeldSource(string heldFolder, string otherFolder)
    {
        const string OtherRecorded = @"C:\Windows\Installer\b3.msi";
        const string OtherName = "b2.msi";
        var heldPackage = heldFolder + CandidateName;
        var otherPackage = otherFolder + OtherName;
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, heldFolder);
        f.Files.Opens(heldPackage, 9);
        f.Msi.Installed(ProductB);
        f.Msi.RecordsPackage(ProductB, null, MsiInstallContext.Machine, OtherRecorded);
        f.Msi.RecordsSources(ProductB, null, MsiInstallContext.Machine, OtherName, otherFolder);
        f.Packages.Declares(OtherCandidate, ProductB);
        f.Packages.Declares(OtherRecorded, ProductB);
        f.Files.Opens(OtherCandidate, 3);
        f.Files.Opens(OtherRecorded, 4);
        f.Files.Opens(otherPackage, 10);
        f.Disk.AddFile(OtherCandidate, new MockFileData(new byte[100]));
        f.Disk.AddFile(OtherRecorded, new MockFileData(new byte[100]));
        RecordsAPackageCode(f.Msi, f.Packages, ProductB, OtherRecorded, OtherCandidate);
        var held = new HeldFileIdentities(f.Files);
        held.Holds(heldPackage, HeldFor);
        return (f, held, otherPackage);
    }

    private static IReadOnlyList<DeclaredProductOutcome> ScreenBothCandidates(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        HeldFileIdentities files,
        Func<string, DriveType> driveKind) =>
        new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = driveKind }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder).Outcomes;

    /// <summary>How long a read can take to answer false before its root is given up, in the tests of a slow answer.</summary>
    private static readonly TimeSpan SlowFailure = TimeSpan.FromMilliseconds(500);

    /// <summary>A read held for longer than <see cref="SlowFailure"/> and far less than <see cref="HeldFor"/>.</summary>
    private static readonly TimeSpan SlowAnswer = TimeSpan.FromSeconds(1);

    /// <summary>
    /// <see cref="ScreenBothCandidates"/> with the time limit at <see cref="HeldFor"/>, so a
    /// held read answers within it, and a read answering false after <see cref="SlowFailure"/>
    /// giving its root up.
    /// </summary>
    private static IReadOnlyList<DeclaredProductOutcome> ScreenBothCandidatesAnsweringSlowly(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        HeldFileIdentities files) =>
        new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = HeldFor,
                SourceFolderSlowFailure = SlowFailure,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder).Outcomes;

    [Theory]
    [InlineData(@"\\nas\share\b\", false)]
    [InlineData(@"\\NAS\SHARE\b\", false)]
    [InlineData(@"\\nas\other\", true)]
    public void A_source_package_under_a_share_that_has_not_answered_is_kept_for_the_rest_of_the_pass_without_being_read(
        string otherFolder, bool read)
    {
        // A share is on the network by its spelling, so no drive is asked about.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(ShareFolder, otherFolder);
        using var _ = files;

        var outcomes = ScreenBothCandidates(f, files,
            drive => throw new InvalidOperationException($"the check asked about drive {drive}"));

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcomes[0]);
        Assert.Equal(
            read ? DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile : DeclaredProductOutcome.DeclaredProductInstalled,
            outcomes[1]);
        Assert.Equal(read, files.Calls.Contains(otherPackage));
    }

    [Theory]
    [InlineData(DriveType.Fixed)]
    [InlineData(DriveType.Removable)]
    [InlineData(DriveType.CDRom)]
    [InlineData(DriveType.Ram)]
    public void A_source_package_under_a_local_drive_that_has_not_answered_is_kept_for_the_rest_of_the_pass_without_being_read(
        DriveType driveKind)
    {
        // The second program's folder is on the same drive, its letter in lower case.
        var asked = new ConcurrentQueue<string>();
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"d:\Setup\b\");
        using var _ = files;

        var outcomes = ScreenBothCandidates(f, files, drive =>
        {
            asked.Enqueue(drive);
            return driveKind;
        });

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.DoesNotContain(otherPackage, files.Calls);
        Assert.Equal(new[] { "D:" }, asked);
    }

    [Fact]
    public void A_source_package_on_another_drive_is_read_as_usual_after_a_drive_has_not_answered()
    {
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"E:\Setup\b\");
        using var _ = files;

        var outcomes = ScreenBothCandidates(f, files, FixedDrive);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile },
            outcomes);
        Assert.Contains(otherPackage, files.Calls);
    }

    [Fact]
    public void A_local_drive_kept_for_the_rest_of_one_pass_is_read_again_in_the_next()
    {
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var _ = files;
        var check = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive };

        check.Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder);
        Assert.DoesNotContain(otherPackage, files.Calls);

        var outcome = check.Screen([Package(OtherCandidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Contains(otherPackage, files.Calls);
    }

    [Fact]
    public void A_drive_that_has_not_answered_for_a_second_copy_is_not_read_for_a_program_later_in_the_pass()
    {
        // The second copy was installed from D:\Setup\, where its package is held, and
        // product C from D:\Setup\c\, where its package opens as a file other than its copy
        // and its cached package. The second copy's package is read first, for the candidate
        // declaring product B, which is not installed.
        const string ProductC = "{44444444-4444-4444-4444-444444444444}";
        const string CopyOfC = @"C:\Windows\Installer\c3.msi";
        const string CachedC = @"C:\Windows\Installer\c4.msi";
        const string PackageOfC = @"D:\Setup\c\c2.msi";
        var f = AMarkedSecondCopy();
        f.Msi.Installed(ProductC);
        f.Msi.RecordsPackage(ProductC, null, MsiInstallContext.Machine, CachedC);
        f.Msi.RecordsSources(ProductC, null, MsiInstallContext.Machine, "c2.msi", @"D:\Setup\c\");
        f.Packages.Declares(CopyOfC, ProductC);
        f.Packages.Declares(CachedC, ProductC);
        f.Files.Opens(CopyOfC, 11);
        f.Files.Opens(CachedC, 12);
        f.Files.Opens(PackageOfC, 13);
        f.Disk.AddFile(CopyOfC, new MockFileData(new byte[100]));
        f.Disk.AddFile(CachedC, new MockFileData(new byte[100]));
        RecordsAPackageCode(f.Msi, f.Packages, ProductC, CachedC, CopyOfC);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var outcomes = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(OtherCandidate), Package(CopyOfC)], f.Listed, [], default, null, InInstallerFolder).Outcomes;

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.DeclaredProductInstalled },
            outcomes);
        Assert.Single(files.Started, read => read == SetupPackage);
        Assert.DoesNotContain(PackageOfC, files.Calls);
    }

    [Theory]
    [InlineData(@"D:\Setup\a\", @"D:\Setup\b\")]
    [InlineData(@"\\nas\share\a\", @"\\nas\share\b\")]
    public void A_root_whose_source_package_is_refused_only_after_a_long_wait_is_kept_for_the_rest_of_the_pass_without_being_read(
        string heldFolder, string otherFolder)
    {
        // The held package answers, within the time limit, that it will not open.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(heldFolder, otherFolder);
        using var _ = files;
        f.Files.Answers(heldFolder + CandidateName, FileIdentityRead.OpenRefused);
        files.Holds(heldFolder + CandidateName, SlowAnswer);

        var outcomes = ScreenBothCandidatesAnsweringSlowly(f, files);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.DoesNotContain(otherPackage, files.Calls);
    }

    [Theory]
    [InlineData(@"D:\Setup\a\", @"D:\Setup\b\")]
    [InlineData(@"\\nas\share\a\", @"\\nas\share\b\")]
    public void A_root_whose_source_package_is_refused_at_once_still_has_its_next_source_package_read(
        string heldFolder, string otherFolder)
    {
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(heldFolder, otherFolder);
        using var _ = files;
        f.Files.Answers(heldFolder + CandidateName, FileIdentityRead.OpenRefused);
        files.Holds(heldFolder + CandidateName, TimeSpan.Zero);

        var outcomes = ScreenBothCandidatesAnsweringSlowly(f, files);

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile },
            outcomes);
        Assert.Contains(otherPackage, files.Calls);
    }

    [Theory]
    [InlineData(@"D:\Setup\a\", @"D:\Setup\b\")]
    [InlineData(@"\\nas\share\a\", @"\\nas\share\b\")]
    public void A_root_whose_source_package_opens_after_a_long_wait_still_has_its_next_source_package_read(
        string heldFolder, string otherFolder)
    {
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(heldFolder, otherFolder);
        using var _ = files;
        files.Holds(heldFolder + CandidateName, SlowAnswer);

        var outcomes = ScreenBothCandidatesAnsweringSlowly(f, files);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Contains(otherPackage, files.Calls);
    }

    // ---- A root that answers slowly ----
    //
    // A read that opens its package within the time limit leaves its root to be read until
    // the reads under it add up past the check's budget for one root. So every package under
    // a root slow to answer each read is read, one after another, until then, and each wait
    // is told to the caller.

    /// <summary>How long a read can take before the check tells its caller it is waiting, in the tests below.</summary>
    private static readonly TimeSpan WaitThreshold = TimeSpan.FromMilliseconds(200);

    /// <summary>A read held for longer than <see cref="WaitThreshold"/> and far less than <see cref="HeldFor"/>.</summary>
    private static readonly TimeSpan SlowRead = TimeSpan.FromMilliseconds(600);

    /// <summary>
    /// How long a source package read takes on the check's clock in the tests below: longer than
    /// the check's own slow-failure bar, and long enough that six reads come to more than its
    /// budget for reads that fail. Neither applies to a read that opens. Twelve reads come to its
    /// budget for every read under one root, which is not past it. The time limit is waited out
    /// in real time by the thread that waits, so this clock does not bring a read any nearer to
    /// it.
    /// </summary>
    private static readonly TimeSpan ReadOnTheClock = TimeSpan.FromSeconds(25);

    /// <summary>
    /// <paramref name="count"/> programs, each installed from a folder of its own under
    /// <paramref name="folder"/> (<see cref="ProgramsInstalledFromFoldersUnder(IReadOnlyList{string})"/>).
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, string[] Copies, string[] SourcePackages)
        ProgramsInstalledFromFoldersUnder(string folder, int count) =>
        ProgramsInstalledFromFoldersUnder([.. Enumerable.Repeat(folder, count)]);

    /// <summary>
    /// One program for each of <paramref name="folders"/>, installed once per machine from a
    /// folder of its own under that one, and each with a copy in the Installer folder beside
    /// its cached package. A program's package carries the name of its copy and opens as a
    /// third file, so the copy is let through only where that package is read. Returns the
    /// copies and the packages, in the order of the programs.
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, string[] Copies, string[] SourcePackages)
        ProgramsInstalledFromFoldersUnder(IReadOnlyList<string> folders)
    {
        var count = folders.Count;
        var packages = new ScriptedPackageIdentities();
        var msi = new ScriptedMsiProducts();
        var files = new ScriptedFileIdentities();
        var disk = new MockFileSystem();
        var copies = new string[count];
        var sourcePackages = new string[count];

        for (var n = 0; n < count; n++)
        {
            var code = $"{{{n + 1:D8}-AAAA-AAAA-AAAA-AAAAAAAAAAAA}}";
            var name = $"p{n}.msi";
            var copy = $@"C:\Windows\Installer\{name}";
            var cached = $@"C:\Windows\Installer\cached{n}.msi";
            var programFolder = $@"{folders[n]}p{n}\";
            copies[n] = copy;
            sourcePackages[n] = programFolder + name;

            msi.Installed(code);
            msi.RecordsPackage(code, null, MsiInstallContext.Machine, cached);
            msi.RecordsSources(code, null, MsiInstallContext.Machine, name, programFolder);
            packages.Declares(copy, code);
            packages.Declares(cached, code);
            files.Opens(copy, (ulong)(100 + 3 * n));
            files.Opens(cached, (ulong)(101 + 3 * n));
            files.Opens(sourcePackages[n], (ulong)(102 + 3 * n));
            disk.AddFile(copy, new MockFileData(new byte[100]));
            disk.AddFile(cached, new MockFileData(new byte[100]));
            RecordsAPackageCode(msi, packages, code, cached, copy);
        }

        return ((packages, msi, files, disk), copies, sourcePackages);
    }

    [Theory]
    [InlineData(@"D:\Setup\", "D:")]
    [InlineData(@"\\nas\share\", @"\\nas\share")]
    public void Every_source_package_under_a_root_slow_to_answer_each_read_is_read_within_its_budget_and_each_wait_is_told_and_counted(
        string folder, string root)
    {
        // Each read is held for SlowRead, so it is a wait the caller is told of, and takes
        // ReadOnTheClock on the clock the check times reads by, so the six come to two and a
        // half minutes, within the check's budget for one root. The time limit is the check's
        // own.
        const int Programs = 6;
        var (f, copies, sourcePackages) = ProgramsInstalledFromFoldersUnder(folder, Programs);
        using var files = new HeldFileIdentities(f.Files);
        foreach (var package in sourcePackages) files.Holds(package, SlowRead);
        var clock = new SteppedClock();
        files.TakesOnTheClock(clock, ReadOnTheClock);
        var told = new List<string?>();

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderWaitThreshold = WaitThreshold,
                Clock = clock,
                DriveKindOf = FixedDrive,
            }
            .Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder, waitingOn: wait => told.Add(wait?.Root));

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Equal(sourcePackages, files.Started);
        Assert.Equal(Enumerable.Repeat(new[] { root, null }, Programs).SelectMany(wait => wait), told);
        Assert.Equal(Programs, screening.WaitCount);
    }

    // ---- A root whose reads fail ----
    //
    // A package read that answers false adds the time it took to its root's total of reads
    // that fail, however short, and once that passes the check's budget for them no later
    // package under the root is read in the pass. A read that finds no file there adds nothing
    // to it. Every read here answers at once and takes the time the test gives it on the
    // check's clock alone, so the tests run on the check's own slow-failure bar and budgets.

    /// <summary>
    /// How long a source package read that does not open takes on the check's clock in the
    /// tests below: shorter than the check's own slow-failure bar.
    /// </summary>
    private static readonly TimeSpan UnopenedReadOnTheClock = TimeSpan.FromSeconds(3);

    /// <summary>
    /// The programs <see cref="ProgramsInstalledFromFoldersUnder(IReadOnlyList{string})"/>
    /// builds for <paramref name="folders"/>, every one of their packages refusing at once to
    /// open, and each read of one moving the returned clock on by <paramref name="each"/>.
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, HeldFileIdentities Files, SteppedClock Clock,
        string[] Copies, string[] SourcePackages)
        ProgramsWhosePackagesAreRefused(IReadOnlyList<string> folders, TimeSpan each) =>
        ProgramsWhosePackagesAnswer(folders, FileIdentityRead.OpenRefused, each);

    /// <summary>
    /// <see cref="ProgramsWhosePackagesOpen"/>, every one of the packages answering
    /// <paramref name="answer"/> instead.
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, HeldFileIdentities Files, SteppedClock Clock,
        string[] Copies, string[] SourcePackages)
        ProgramsWhosePackagesAnswer(IReadOnlyList<string> folders, FileIdentityRead answer, TimeSpan each)
    {
        var programs = ProgramsWhosePackagesOpen(folders, each);
        foreach (var package in programs.SourcePackages) programs.F.Files.Answers(package, answer);
        return programs;
    }

    /// <summary>
    /// The programs <see cref="ProgramsInstalledFromFoldersUnder(IReadOnlyList{string})"/>
    /// builds for <paramref name="folders"/>, every one of their packages opening at once, and
    /// each read of one moving the returned clock on by <paramref name="each"/>.
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, HeldFileIdentities Files, SteppedClock Clock,
        string[] Copies, string[] SourcePackages)
        ProgramsWhosePackagesOpen(IReadOnlyList<string> folders, TimeSpan each)
    {
        var (f, copies, sourcePackages) = ProgramsInstalledFromFoldersUnder(folders);
        var files = new HeldFileIdentities(f.Files);
        foreach (var package in sourcePackages) files.Holds(package, TimeSpan.Zero);

        var clock = new SteppedClock();
        files.TakesOnTheClock(clock, each);
        return (f, files, clock, copies, sourcePackages);
    }

    /// <summary>
    /// The check timing its reads on <paramref name="clock"/>, with its own time limit,
    /// threshold, slow-failure bar and budgets.
    /// </summary>
    private static DeclaredProductCheck CheckOnTheClock(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        HeldFileIdentities files,
        SteppedClock clock) =>
        new(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { Clock = clock, DriveKindOf = FixedDrive };

    private static IReadOnlyList<DeclaredProductOutcome> ScreenEvery(DeclaredProductCheck check, IEnumerable<string> copies) =>
        check.Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder).Outcomes;

    [Theory]
    [InlineData(@"D:\Setup\")]
    [InlineData(@"\\nas\share\")]
    public void A_root_whose_refused_reads_add_up_past_a_minute_is_kept_for_the_rest_of_the_pass_without_being_read(
        string folder)
    {
        // Twenty reads of three seconds come to a minute, which is not past it. The
        // twenty-first takes the root past, and no package under it is read after that.
        const int Programs = 24, Reads = 21;
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesAreRefused([.. Enumerable.Repeat(folder, Programs)], UnopenedReadOnTheClock);
        using var _ = files;

        var outcomes = ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.Equal(sourcePackages.Slice(..Reads), files.Started);
    }

    [Theory]
    [InlineData(@"D:\Setup\")]
    [InlineData(@"\\nas\share\")]
    public void Refused_reads_too_quick_to_be_waits_add_up_the_same_way(string folder)
    {
        // Each read takes half a second on the check's clock, less than its threshold for a
        // wait. A hundred and twenty come to a minute, which is not past it, and the hundred
        // and twenty-first takes the root past.
        const int Programs = 130, Reads = 121;
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesAreRefused([.. Enumerable.Repeat(folder, Programs)], TimeSpan.FromMilliseconds(500));
        using var _ = files;

        var outcomes = ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.Equal(sourcePackages.Slice(..Reads), files.Started);
    }

    [Theory]
    [InlineData(@"D:\Setup\")]
    [InlineData(@"\\nas\share\")]
    public void Reads_that_find_no_file_do_not_count_towards_the_budget_for_reads_that_fail(string folder)
    {
        // Each read finds no package and takes three seconds, and the twenty-four come to
        // seventy-two seconds, past the budget for reads that fail and within the one for every
        // read.
        const int Programs = 24;
        var (f, files, clock, copies, sourcePackages) = ProgramsWhosePackagesAnswer(
            [.. Enumerable.Repeat(folder, Programs)], FileIdentityRead.NamesNothing, UnopenedReadOnTheClock);
        using var _ = files;

        var outcomes = ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Equal(sourcePackages, files.Started);
    }

    [Fact]
    public void Two_roots_add_up_their_refused_reads_apart()
    {
        // D: is given up at its twenty-first read. E:'s twenty reads come to a minute, which
        // is not past it, and the total for D: and E: together is.
        string[] folders = [.. Enumerable.Repeat(@"D:\Setup\", 24), .. Enumerable.Repeat(@"E:\Setup\", 20)];
        var (f, files, clock, copies, sourcePackages) = ProgramsWhosePackagesAreRefused(folders, UnopenedReadOnTheClock);
        using var _ = files;

        ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.Equal(sourcePackages.Slice(..21).Concat(sourcePackages.Slice(24..)), files.Started);
    }

    [Fact]
    public void A_root_given_up_for_its_refused_reads_in_one_pass_is_read_again_in_the_next()
    {
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesAreRefused([.. Enumerable.Repeat(@"D:\Setup\", 24)], UnopenedReadOnTheClock);
        using var _ = files;
        var check = CheckOnTheClock(f, files, clock);

        ScreenEvery(check, copies);
        Assert.Equal(sourcePackages.Slice(..21), files.Started);

        ScreenEvery(check, copies.Slice(21..));

        Assert.Equal(sourcePackages, files.Started);
    }

    // ---- A root whose reads add up ----
    //
    // Every read under a root adds the time it took to a second total, whatever it answered
    // and however short, the read asking a drive its kind among them, and once that passes the
    // check's budget for one root no later package under the root is read in the pass. The
    // read that takes the total past still has its answer used. Every read here answers at
    // once and takes the time the test gives it on the check's clock alone, so the tests run on
    // the check's own budgets.

    [Theory]
    [InlineData(@"D:\Setup\")]
    [InlineData(@"\\nas\share\")]
    public void A_root_whose_reads_add_up_past_five_minutes_is_kept_for_the_rest_of_the_pass_without_being_read(
        string folder)
    {
        // Every package opens. Twelve reads of twenty-five seconds come to five minutes, which
        // is not past it. The thirteenth takes the root past and its copy is still let through,
        // and no package under the root is read after it.
        const int Programs = 16, Reads = 13;
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesOpen([.. Enumerable.Repeat(folder, Programs)], ReadOnTheClock);
        using var _ = files;

        var outcomes = ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.Equal(sourcePackages.Slice(..Reads), files.Started);
        Assert.All(outcomes.Take(Reads),
            outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.All(outcomes.Skip(Reads), outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
    }

    [Theory]
    [InlineData(@"D:\Setup\")]
    [InlineData(@"\\nas\share\")]
    public void Reads_too_quick_to_be_waits_add_up_towards_five_minutes_the_same_way(string folder)
    {
        // Each read opens its package and takes half a second on the check's clock, less than
        // its threshold for a wait. Six hundred come to five minutes, which is not past it, and
        // the six hundred and first takes the root past.
        const int Programs = 610, Reads = 601;
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesOpen([.. Enumerable.Repeat(folder, Programs)], TimeSpan.FromMilliseconds(500));
        using var _ = files;

        var outcomes = ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.Equal(sourcePackages.Slice(..Reads), files.Started);
        Assert.All(outcomes.Skip(Reads), outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
    }

    [Theory]
    [InlineData(@"D:\Setup\")]
    [InlineData(@"\\nas\share\")]
    public void Reads_that_fail_or_find_no_file_add_up_towards_five_minutes_too(string folder)
    {
        // Every read takes four seconds. The first fourteen packages refuse to open, fifty-six
        // seconds in all, which is within the budget for reads that fail, and the rest are not
        // there. Seventy-five reads come to five minutes, which is not past it, and the
        // seventy-sixth takes the root past.
        const int Programs = 100, Refused = 14, Reads = 76;
        var (f, files, clock, copies, sourcePackages) = ProgramsWhosePackagesAnswer(
            [.. Enumerable.Repeat(folder, Programs)], FileIdentityRead.NamesNothing, TimeSpan.FromSeconds(4));
        using var _ = files;
        foreach (var package in sourcePackages.Slice(..Refused)) f.Files.Answers(package, FileIdentityRead.OpenRefused);

        var outcomes = ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.Equal(sourcePackages.Slice(..Reads), files.Started);
        Assert.All(outcomes.Take(Refused), outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.All(outcomes.Take(Reads).Skip(Refused),
            outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.All(outcomes.Skip(Reads), outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
    }

    [Fact]
    public void The_read_asking_a_drive_its_kind_counts_towards_five_minutes_with_the_package_reads()
    {
        // The drive takes twenty-five seconds on the check's clock to say what kind it is, as
        // each package read does. With eleven package reads that comes to five minutes, and the
        // twelfth takes the drive past.
        const int Programs = 16, Reads = 12;
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesOpen([.. Enumerable.Repeat(@"D:\Setup\", Programs)], ReadOnTheClock);
        using var _ = files;
        var check = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                Clock = clock,
                DriveKindOf = _ =>
                {
                    clock.Advance(ReadOnTheClock);
                    return DriveType.Fixed;
                },
            };

        ScreenEvery(check, copies);

        Assert.Equal(sourcePackages.Slice(..Reads), files.Started);
    }

    [Fact]
    public void Two_roots_add_up_their_reads_apart()
    {
        // D: is given up at its thirteenth read. E:'s twelve reads come to five minutes, which
        // is not past it, and the total for D: and E: together is.
        string[] folders = [.. Enumerable.Repeat(@"D:\Setup\", 16), .. Enumerable.Repeat(@"E:\Setup\", 12)];
        var (f, files, clock, copies, sourcePackages) = ProgramsWhosePackagesOpen(folders, ReadOnTheClock);
        using var _ = files;

        ScreenEvery(CheckOnTheClock(f, files, clock), copies);

        Assert.Equal(sourcePackages.Slice(..13).Concat(sourcePackages.Slice(16..)), files.Started);
    }

    [Fact]
    public void A_root_given_up_for_the_time_its_reads_took_in_one_pass_is_read_again_in_the_next()
    {
        var (f, files, clock, copies, sourcePackages) =
            ProgramsWhosePackagesOpen([.. Enumerable.Repeat(@"D:\Setup\", 16)], ReadOnTheClock);
        using var _ = files;
        var check = CheckOnTheClock(f, files, clock);

        ScreenEvery(check, copies);
        Assert.Equal(sourcePackages.Slice(..13), files.Started);

        var outcomes = ScreenEvery(check, copies.Slice(13..));

        Assert.Equal(sourcePackages, files.Started);
        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
    }

    // ---- What the check tells its caller while a read waits ----
    //
    // A read still waiting once it has taken longer than the check's threshold is told to
    // the caller with the root it is under, and null is told when the wait ends, whether
    // the read answered or the root was given up. A read that answers sooner is told
    // nothing. The caller is told on the thread the pass runs on, and the pass counts each
    // wait it tells (DeclaredProductScreening.WaitCount).

    /// <summary>
    /// The check over two programs, A's package held as the test says, with its threshold at
    /// <see cref="WaitThreshold"/> and its time limit at <paramref name="limit"/>, telling
    /// <paramref name="told"/> each wait.
    /// </summary>
    private static DeclaredProductScreening ScreenTellingWaits(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        HeldFileIdentities files,
        TimeSpan limit,
        List<string?> told,
        CancellationToken cancellationToken = default) =>
        new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = limit,
                SourceFolderWaitThreshold = WaitThreshold,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], cancellationToken, null, InInstallerFolder,
                waitingOn: wait => told.Add(wait?.Root));

    [Theory]
    [InlineData(@"D:\Setup\a\", @"D:\Setup\b\", "D:")]
    [InlineData(@"\\nas\share\a\", @"\\nas\share\b\", @"\\nas\share")]
    public void A_read_that_waits_past_the_threshold_is_told_with_its_root_and_then_its_end_and_counted(
        string heldFolder, string otherFolder, string root)
    {
        var (f, files, _) = TwoProductsBesideAHeldSource(heldFolder, otherFolder);
        using var held = files;
        files.Holds(heldFolder + CandidateName, SlowRead);
        var told = new List<string?>();

        var screening = ScreenTellingWaits(f, files, HeldFor, told);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Equal(new[] { root, null }, told);
        Assert.Equal(1, screening.WaitCount);
    }

    [Fact]
    public void A_read_that_answers_within_the_threshold_is_not_told_or_counted()
    {
        var (f, files, _) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        files.Holds(@"D:\Setup\a\" + CandidateName, TimeSpan.Zero);
        var told = new List<string?>();

        var screening = ScreenTellingWaits(f, files, HeldFor, told);

        Assert.Empty(told);
        Assert.Equal(0, screening.WaitCount);
    }

    [Fact]
    public void A_read_that_does_not_answer_is_told_and_its_end_is_told_when_its_drive_is_given_up()
    {
        // The limit is past the threshold and well short of the hold. The second program's
        // package is under the drive given up, so it is not read and nothing more is told.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        var told = new List<string?>();

        var screening = ScreenTellingWaits(f, files, SlowRead, told);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.Equal(new[] { "D:", null }, told);
        Assert.Equal(1, screening.WaitCount);
        Assert.DoesNotContain(otherPackage, files.Calls);
    }

    [Fact]
    public void A_wait_that_cancelling_ends_is_told_and_its_end_is_not()
    {
        var (f, files, _) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        var told = new List<string?>();
        using var cts = new CancellationTokenSource(SlowRead);

        Assert.ThrowsAny<OperationCanceledException>(
            () => ScreenTellingWaits(f, files, TimeSpan.FromMinutes(1), told, cts.Token));

        Assert.Equal(new[] { "D:" }, told);
    }

    [Fact]
    public void A_wait_for_a_drive_to_say_what_kind_it_is_is_told_like_a_read_of_a_package()
    {
        var (f, files, _) = TwoProductsBesideAHeldSource(@"Z:\Setup\a\", @"Z:\Setup\b\");
        using var held = files;
        files.Holds(@"Z:\Setup\a\" + CandidateName, TimeSpan.Zero);
        var told = new List<string?>();

        new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = HeldFor,
                SourceFolderWaitThreshold = WaitThreshold,
                DriveKindOf = _ =>
                {
                    Thread.Sleep(SlowRead);
                    return DriveType.Fixed;
                },
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder,
                waitingOn: wait => told.Add(wait?.Root));

        Assert.Equal(new[] { "Z:", null }, told);
    }

    [Fact]
    public void A_drive_Windows_reports_as_a_network_drive_is_kept_for_the_rest_of_the_pass_like_a_share()
    {
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"Z:\Setup\a\", @"z:\Setup\b\");
        using var _ = files;

        var outcomes = ScreenBothCandidates(f, files, _ => DriveType.Network);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.DoesNotContain(otherPackage, files.Calls);
    }

    [Fact]
    public void A_drive_whose_kind_does_not_answer_within_the_time_limit_is_kept_for_the_rest_of_the_pass_without_being_read()
    {
        using var released = new ManualResetEventSlim();
        var asked = new ConcurrentQueue<string>();
        var (f, files, _) = TwoProductsBesideAHeldSource(@"Z:\Setup\a\", @"Z:\Setup\b\");
        using var held = files;

        var outcomes = ScreenBothCandidates(f, files, drive =>
        {
            asked.Enqueue(drive);
            released.Wait(HeldFor);
            return DriveType.Fixed;
        });

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.DoesNotContain(files.Calls, read => read.StartsWith(@"Z:\", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(new[] { "Z:" }, asked);
        released.Set();
    }

    [Fact]
    public void A_share_that_has_not_answered_is_read_again_in_the_next_pass()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SharePackage, HeldFor);
        var check = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive };

        check.Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);
        check.Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(2, files.Started.Count(read => read == SharePackage));
    }

    // ---- Stopping a wait ----
    //
    // The caller can stop waiting for the drive or share of a wait it was told of. A wait
    // there in progress ends at once. The root is then given up for the rest of the pass, as
    // it is where a read has not answered within the time limit: what depended on the read is
    // kept, and no later read under the root is started in the pass. A read that has answered
    // keeps its answer. Each pass has its own stops, and a stop does not change what cancelling
    // does. The root is listed with the others the pass gave up, as stopped, in the spelling of
    // the wait the caller stopped, and every file kept where its check stopped at a read the
    // stop refused or ended before it answered counts towards it. The time limit here is a
    // minute and each read is held for at most HeldFor, so a pass ending sooner than that has
    // had its wait stopped.

    /// <summary>
    /// The check over two programs, A's package held as the test says, with its threshold at
    /// <see cref="WaitThreshold"/> and its time limit at a minute, telling
    /// <paramref name="waitingOn"/> each wait and <paramref name="candidateReached"/> each
    /// candidate reached.
    /// </summary>
    private static DeclaredProductScreening ScreenStoppingWaits(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        HeldFileIdentities files,
        Action<SourceFolderWait?> waitingOn,
        Action<int>? candidateReached = null) =>
        new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = TimeSpan.FromMinutes(1),
                SourceFolderWaitThreshold = WaitThreshold,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder,
                candidateReached, waitingOn);

    [Theory]
    [InlineData(@"D:\Setup\a\", @"d:\Setup\b\", "D:")]
    [InlineData(@"\\nas\share\a\", @"\\NAS\SHARE\b\", @"\\nas\share")]
    public void A_wait_stopped_as_it_is_told_ends_at_once_and_its_root_is_kept_for_the_rest_of_the_pass_without_being_read(
        string heldFolder, string otherFolder, string root)
    {
        // The stop is made inside the call telling the wait, on the pass's own thread, before
        // the wait it names has begun. The second program's folder is under the same root,
        // spelled in another case.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(heldFolder, otherFolder);
        using var held = files;
        var told = new List<string?>();

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var screening = ScreenStoppingWaits(f, files, wait =>
        {
            told.Add(wait?.Root);
            wait?.StopWaiting();
        });

        Assert.True(clock.Elapsed < HeldFor, $"the screen took {clock.Elapsed}");
        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.Equal(new[] { root, null }, told);
        Assert.DoesNotContain(otherPackage, files.Calls);
        Assert.Equal([new(root, SourceRootGiveUpRoute.StoppedWaiting, 2)], GivenUp(screening));

        // The wait stopped was still told, so it counts, and the read not started after it
        // makes none.
        Assert.Equal(1, screening.WaitCount);
    }

    [Fact]
    public async Task A_wait_stopped_from_another_thread_ends_at_once()
    {
        // The caller is handed the wait on the pass's thread and stops it from a thread of its
        // own a moment later, as a window does, once the wait has begun.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        var told = new List<string?>();
        Task? stopping = null;

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var screening = ScreenStoppingWaits(f, files, wait =>
        {
            told.Add(wait?.Root);
            if (wait is not null)
                stopping = Task.Run(async () =>
                {
                    await Task.Delay(WaitThreshold);
                    wait.StopWaiting();
                });
        });

        Assert.True(clock.Elapsed < HeldFor, $"the screen took {clock.Elapsed}");
        Assert.NotNull(stopping);
        await stopping;
        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.Equal(new[] { "D:", null }, told);
        Assert.DoesNotContain(otherPackage, files.Calls);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.StoppedWaiting, 2)], GivenUp(screening));
    }

    [Fact]
    public void A_stop_gives_up_only_the_root_it_names()
    {
        // The second program's folder is on another drive, so its package is read and its copy
        // let through.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"E:\Setup\b\");
        using var held = files;

        var screening = ScreenStoppingWaits(f, files, wait => wait?.StopWaiting());

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile },
            screening.Outcomes);
        Assert.Contains(otherPackage, files.Calls);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.StoppedWaiting, 1)], GivenUp(screening));
    }

    [Fact]
    public void Every_installation_package_is_kept_beside_a_second_copy_whose_source_the_caller_stopped_waiting_for()
    {
        // The second copy's package is in a local folder, so it is read for every candidate.
        var f = AMarkedSecondCopy();
        f.Files.Opens(SetupPackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = TimeSpan.FromMinutes(1),
                SourceFolderWaitThreshold = WaitThreshold,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder,
                waitingOn: wait => wait?.StopWaiting());

        Assert.True(clock.Elapsed < HeldFor, $"the screen took {clock.Elapsed}");
        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Single(files.Started, read => read == SetupPackage);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.StoppedWaiting, 2)], GivenUp(screening));
    }

    [Fact]
    public void A_wait_for_a_drive_to_say_what_kind_it_is_can_be_stopped_and_nothing_under_the_drive_is_read()
    {
        using var released = new ManualResetEventSlim();
        var (f, files, _) = TwoProductsBesideAHeldSource(@"Z:\Setup\a\", @"Z:\Setup\b\");
        using var held = files;
        var told = new List<string?>();

        var clock = System.Diagnostics.Stopwatch.StartNew();
        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = TimeSpan.FromMinutes(1),
                SourceFolderWaitThreshold = WaitThreshold,
                DriveKindOf = _ =>
                {
                    released.Wait(HeldFor);
                    return DriveType.Fixed;
                },
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder,
                waitingOn: wait =>
                {
                    told.Add(wait?.Root);
                    wait?.StopWaiting();
                });

        Assert.True(clock.Elapsed < HeldFor, $"the screen took {clock.Elapsed}");
        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.Equal(new[] { "Z:", null }, told);
        Assert.DoesNotContain(files.Calls, read => read.StartsWith(@"Z:\", StringComparison.OrdinalIgnoreCase));
        Assert.Equal([new("Z:", SourceRootGiveUpRoute.StoppedWaiting, 2)], GivenUp(screening));
        released.Set();
    }

    [Fact]
    public void A_stop_made_as_a_wait_ends_leaves_the_read_its_answer_and_keeps_its_root_for_the_rest_of_the_pass()
    {
        // A's package answers after a wait. The stop is made in the call telling the wait's
        // end, once the read has answered, with the wait the caller was handed as it began.
        // A's copy is let through on that answer, so only B's copy counts towards the root.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        files.Holds(@"D:\Setup\a\" + CandidateName, SlowRead);
        SourceFolderWait? shown = null;
        var told = new List<string?>();

        var screening = ScreenStoppingWaits(f, files, wait =>
        {
            told.Add(wait?.Root);
            if (wait is null) shown?.StopWaiting();
            else shown = wait;
        });

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { "D:", null }, told);
        Assert.DoesNotContain(otherPackage, files.Calls);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.StoppedWaiting, 1)], GivenUp(screening));
    }

    [Theory]
    [InlineData(true, 1000, 500, 60_000, 300_000, false, SourceRootGiveUpRoute.SlowFailure, 2)]
    [InlineData(true, 1000, 500, 60_000, 300_000, true, SourceRootGiveUpRoute.StoppedWaiting, 2)]
    [InlineData(true, 600, 5_000, 200, 300_000, false, SourceRootGiveUpRoute.FailedReadsAddUp, 1)]
    [InlineData(true, 600, 5_000, 200, 300_000, true, SourceRootGiveUpRoute.StoppedWaiting, 1)]
    [InlineData(false, 600, 5_000, 60_000, 200, false, SourceRootGiveUpRoute.ReadsAddUp, 1)]
    [InlineData(false, 600, 5_000, 60_000, 200, true, SourceRootGiveUpRoute.StoppedWaiting, 1)]
    public void A_root_whose_read_saw_the_stop_is_listed_as_stopped_whatever_else_that_read_met(
        bool refused, int heldMs, int slowFailureMs, int failedBudgetMs, int readBudgetMs, bool stop,
        SourceRootGiveUpRoute route, int kept)
    {
        // A's package is held past the threshold and answers within the limit: refused after a
        // second, past the slow-failure bar, so A's copy counts too; refused sooner, taking the
        // failed reads past their budget; or opening, taking all the reads past theirs. A row
        // with no stop shows the route the read meets on its own. A row with one makes it in
        // the call telling the wait's end, once the read has answered. B's copy is not read.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        if (refused) f.Files.Answers(@"D:\Setup\a\" + CandidateName, FileIdentityRead.OpenRefused);
        files.Holds(@"D:\Setup\a\" + CandidateName, TimeSpan.FromMilliseconds(heldMs));
        SourceFolderWait? shown = null;

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = HeldFor,
                SourceFolderWaitThreshold = WaitThreshold,
                SourceFolderSlowFailure = TimeSpan.FromMilliseconds(slowFailureMs),
                SourceFolderFailedWaitBudget = TimeSpan.FromMilliseconds(failedBudgetMs),
                SourceFolderReadBudget = TimeSpan.FromMilliseconds(readBudgetMs),
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder,
                waitingOn: wait =>
                {
                    if (wait is not null) shown = wait;
                    else if (stop) shown?.StopWaiting();
                });

        Assert.NotNull(shown);
        Assert.DoesNotContain(otherPackage, files.Calls);
        Assert.Equal([new("D:", route, kept)], GivenUp(screening));
    }

    [Fact]
    public void A_stop_made_between_reads_keeps_the_next_read_under_its_root_from_starting()
    {
        // A's package answers after a wait. The stop is made, with the wait the caller was
        // handed for it, as the pass reaches the second candidate, before B's package is read.
        // B's folder spells the drive in lower case, and the root is listed as the wait the
        // caller stopped spelled it.
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"d:\Setup\b\");
        using var held = files;
        files.Holds(@"D:\Setup\a\" + CandidateName, SlowRead);
        SourceFolderWait? shown = null;
        var told = new List<string?>();

        var screening = ScreenStoppingWaits(f, files,
            wait =>
            {
                told.Add(wait?.Root);
                shown ??= wait;
            },
            reached =>
            {
                if (reached == 2) shown!.StopWaiting();
            });

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { "D:", null }, told);
        Assert.DoesNotContain(otherPackage, files.Calls);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.StoppedWaiting, 1)], GivenUp(screening));
    }

    [Fact]
    public void A_stop_made_as_a_later_read_under_its_root_starts_ends_that_read_at_once_and_tells_nothing_of_it()
    {
        // Both packages are under D: and each is held past the threshold, a second here. The
        // stop is made, with the wait the caller was handed for A's read, as B's read starts,
        // so it lands inside B's threshold, and B's read is timed from its start.
        var threshold = TimeSpan.FromSeconds(1);
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        files.Holds(@"D:\Setup\a\" + CandidateName, threshold + SlowRead);
        files.Holds(otherPackage, HeldFor);
        SourceFolderWait? shown = null;
        System.Diagnostics.Stopwatch? sinceBStarted = null;
        files.OnStart(otherPackage, () =>
        {
            sinceBStarted = System.Diagnostics.Stopwatch.StartNew();
            shown!.StopWaiting();
        });
        var told = new List<string?>();

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = TimeSpan.FromMinutes(1),
                SourceFolderWaitThreshold = threshold,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder,
                waitingOn: wait =>
                {
                    told.Add(wait?.Root);
                    shown ??= wait;
                });

        Assert.NotNull(sinceBStarted);
        Assert.True(sinceBStarted.Elapsed < Durations.Times(threshold, 0.5), $"B's read went on for {sinceBStarted.Elapsed} after it started");
        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
        Assert.Equal(new[] { "D:", null }, told);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.StoppedWaiting, 1)], GivenUp(screening));
    }

    [Fact]
    public void A_stop_made_once_its_pass_has_ended_changes_nothing_in_the_next()
    {
        var (f, files, otherPackage) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        files.Holds(@"D:\Setup\a\" + CandidateName, SlowRead);
        var check = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = HeldFor,
                SourceFolderWaitThreshold = WaitThreshold,
                DriveKindOf = FixedDrive,
            };
        SourceFolderWait? shown = null;

        check.Screen([Package(Candidate)], [], [], default, null, InInstallerFolder, waitingOn: wait => shown ??= wait);
        Assert.NotNull(shown);
        shown.StopWaiting();
        var screening = check.Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Contains(otherPackage, files.Calls);
        Assert.Empty(screening.RootsGivenUp);
    }

    // ---- The drives and shares a pass gives up ----
    //
    // Every root the pass gives up comes back once, in the order it was given up, with how it
    // came to be and how many files the pass kept at it: files whose check stopped at a read
    // the pass refused for the root, because the root had been given up, the caller's stop
    // refused it or ended it before it answered, the read did not answer within the time
    // limit, or the read answered false only after a long wait. A read whose own answer was
    // used counts nothing, and neither does a file its own comparison keeps. The tests of a
    // root the caller stopped waiting for are under "Stopping a wait".

    /// <summary>The roots a screening gave up, for comparing with what a test expects.</summary>
    private static SourceRootGivenUp[] GivenUp(DeclaredProductScreening screening) => [.. screening.RootsGivenUp];

    [Fact]
    public void A_share_whose_package_does_not_answer_is_given_up_with_the_copy_kept_at_it()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SharePackage, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Equal([new(@"\\nas\share", SourceRootGiveUpRoute.NoAnswer, 1)], GivenUp(screening));
    }

    [Fact]
    public void Every_copy_of_a_program_whose_source_does_not_answer_is_counted_towards_its_drive()
    {
        // Two copies declare product A, whose source package on drive D: does not answer. The
        // answer about product A is asked once and kept for both copies.
        const string AnotherCopy = @"C:\Windows\Installer\a3.msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Packages.Declares(AnotherCopy, ProductA);
        f.Packages.CarriesPackageCode(AnotherCopy, PackageCodeOfTheFixture(ProductA));
        f.Files.Opens(AnotherCopy, 7);
        f.Disk.AddFile(AnotherCopy, new MockFileData(new byte[100]));
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(AnotherCopy)], [], [], default, null, InInstallerFolder);

        // Each copy kept for a drive given up is one of the files counted towards it.
        Assert.All(screening.Outcomes,
            outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.All(screening.InstalledCauses,
            cause => Assert.Equal(DeclaredProductInstalledCause.SourcesGivenUp, cause));
        Assert.Equal([new("D:", SourceRootGiveUpRoute.NoAnswer, 2)], GivenUp(screening));
        Assert.Single(files.Started, read => read == SetupPackage);
    }

    [Theory]
    [InlineData(@"D:\Setup\a\", @"D:\Setup\b\", "D:")]
    [InlineData(@"\\nas\share\a\", @"\\nas\share\b\", @"\\nas\share")]
    public void A_root_given_up_for_a_read_refused_only_after_a_long_wait_counts_that_copy_and_the_one_after_it(
        string heldFolder, string otherFolder, string root)
    {
        var (f, files, _) = TwoProductsBesideAHeldSource(heldFolder, otherFolder);
        using var held = files;
        f.Files.Answers(heldFolder + CandidateName, FileIdentityRead.OpenRefused);
        files.Holds(heldFolder + CandidateName, SlowAnswer);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = HeldFor,
                SourceFolderSlowFailure = SlowFailure,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new(root, SourceRootGiveUpRoute.SlowFailure, 2)], GivenUp(screening));
    }

    [Fact]
    public void A_read_refused_at_once_is_its_own_answer_and_gives_nothing_up()
    {
        var (f, files, _) = TwoProductsBesideAHeldSource(@"D:\Setup\a\", @"D:\Setup\b\");
        using var held = files;
        f.Files.Answers(@"D:\Setup\a\" + CandidateName, FileIdentityRead.OpenRefused);
        files.Holds(@"D:\Setup\a\" + CandidateName, TimeSpan.Zero);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = HeldFor,
                SourceFolderSlowFailure = SlowFailure,
                DriveKindOf = FixedDrive,
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, screening.Outcomes[0]);
        Assert.Empty(screening.RootsGivenUp);
    }

    [Theory]
    [InlineData(@"D:\Setup\", "D:", 24, 3)]
    [InlineData(@"\\nas\share\", @"\\nas\share", 24, 3)]
    [InlineData(@"D:\Setup\", "D:", 21, 0)]
    [InlineData(@"\\nas\share\", @"\\nas\share", 21, 0)]
    public void A_root_whose_refused_reads_add_up_past_a_minute_counts_only_the_copies_left_unread(
        string folder, string root, int programs, int kept)
    {
        // Twenty-one reads of three seconds take the root past a minute. The twenty-first is the
        // read's own answer, and only a program after it is refused for the root.
        var (f, files, clock, copies, _) =
            ProgramsWhosePackagesAreRefused([.. Enumerable.Repeat(folder, programs)], UnopenedReadOnTheClock);
        using var held = files;

        var screening = CheckOnTheClock(f, files, clock)
            .Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new(root, SourceRootGiveUpRoute.FailedReadsAddUp, kept)], GivenUp(screening));
    }

    [Theory]
    [InlineData(@"D:\Setup\", "D:", 16, 3)]
    [InlineData(@"\\nas\share\", @"\\nas\share", 16, 3)]
    [InlineData(@"D:\Setup\", "D:", 13, 0)]
    [InlineData(@"\\nas\share\", @"\\nas\share", 13, 0)]
    public void A_root_whose_reads_add_up_past_five_minutes_counts_only_the_copies_left_unread(
        string folder, string root, int programs, int kept)
    {
        // Thirteen reads of twenty-five seconds take the root past five minutes. The thirteenth
        // opens its package and its copy is let through.
        var (f, files, clock, copies, _) =
            ProgramsWhosePackagesOpen([.. Enumerable.Repeat(folder, programs)], ReadOnTheClock);
        using var held = files;

        var screening = CheckOnTheClock(f, files, clock)
            .Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new(root, SourceRootGiveUpRoute.ReadsAddUp, kept)], GivenUp(screening));
    }

    [Fact]
    public void A_read_refused_after_a_long_wait_that_also_takes_its_root_past_its_budget_gives_it_up_as_a_slow_failure()
    {
        // The first read is refused after twenty-five seconds on the check's clock, past the
        // slow-failure bar, and the budget for every read under the root is twenty seconds.
        var (f, files, clock, copies, _) =
            ProgramsWhosePackagesAreRefused([.. Enumerable.Repeat(@"D:\Setup\", 3)], ReadOnTheClock);
        using var held = files;

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                Clock = clock,
                SourceFolderReadBudget = TimeSpan.FromSeconds(20),
                DriveKindOf = FixedDrive,
            }
            .Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new("D:", SourceRootGiveUpRoute.SlowFailure, 3)], GivenUp(screening));
    }

    [Fact]
    public void A_read_that_takes_both_totals_past_their_budgets_gives_its_root_up_for_the_reads_that_failed()
    {
        // Every read is refused after three seconds on the check's clock, and both budgets are
        // a minute, so the twenty-first read takes both totals past at once.
        var (f, files, clock, copies, _) =
            ProgramsWhosePackagesAreRefused([.. Enumerable.Repeat(@"D:\Setup\", 24)], UnopenedReadOnTheClock);
        using var held = files;

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                Clock = clock,
                SourceFolderReadBudget = TimeSpan.FromMinutes(1),
                DriveKindOf = FixedDrive,
            }
            .Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new("D:", SourceRootGiveUpRoute.FailedReadsAddUp, 3)], GivenUp(screening));
    }

    [Fact]
    public void A_drive_whose_kind_does_not_answer_is_given_up_with_every_copy_kept_at_it()
    {
        using var released = new ManualResetEventSlim();
        var (f, files, _) = TwoProductsBesideAHeldSource(@"Z:\Setup\a\", @"Z:\Setup\b\");
        using var held = files;

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            {
                SourceFolderTimeLimit = ShortLimit,
                DriveKindOf = _ =>
                {
                    released.Wait(HeldFor);
                    return DriveType.Fixed;
                },
            }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new("Z:", SourceRootGiveUpRoute.NoAnswer, 2)], GivenUp(screening));
        released.Set();
    }

    [Fact]
    public void A_root_is_given_up_once_under_the_spelling_it_was_first_given_up_under()
    {
        // The second program's folder is the same share spelled in capitals.
        var (f, files, _) = TwoProductsBesideAHeldSource(ShareFolder, @"\\NAS\SHARE\b\");
        using var held = files;

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal([new(@"\\nas\share", SourceRootGiveUpRoute.NoAnswer, 2)], GivenUp(screening));
    }

    [Fact]
    public void Roots_are_given_back_in_the_order_the_pass_gave_them_up()
    {
        var (f, copies, sourcePackages) = ProgramsInstalledFromFoldersUnder([@"\\one\apps\", @"\\two\apps\"]);
        using var files = new HeldFileIdentities(f.Files);
        foreach (var package in sourcePackages) files.Holds(package, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([.. copies.Select(Package)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            [
                new(@"\\one\apps", SourceRootGiveUpRoute.NoAnswer, 1),
                new(@"\\two\apps", SourceRootGiveUpRoute.NoAnswer, 1),
            ],
            GivenUp(screening));
    }

    [Fact]
    public void Every_copy_kept_beside_a_second_copy_whose_source_does_not_answer_is_counted_towards_its_drive()
    {
        // The second copies' packages are read once, for the first copy, and their answer is
        // kept for the pass.
        var f = AMarkedSecondCopy();
        f.Files.Opens(SetupPackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SetupPackage, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.All(screening.Outcomes,
            outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
        Assert.Equal([new("D:", SourceRootGiveUpRoute.NoAnswer, 2)], GivenUp(screening));
    }

    [Theory]
    [InlineData(false, DeclaredProductOutcome.SecondCopyUnestablished, 1)]
    [InlineData(true, DeclaredProductOutcome.DeclaredProductInstalled, 0)]
    public void A_copy_its_own_program_keeps_is_not_counted_towards_a_second_copys_drive(
        bool opensAsTheCachedPackage, DeclaredProductOutcome expected, int kept)
    {
        // Product A is installed too and its own source on D: finds no file, so its answer
        // alone would let the copy through, unless the copy opens as product A's cached
        // package. The second copy was installed from D:\Other, which does not answer.
        var f = AMarkedSecondCopy();
        AlsoInstallProductA(f);
        if (opensAsTheCachedPackage) f.Files.Opens(Recorded, 1);
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, OtherFolder);
        f.Files.Opens(OtherPackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(OtherPackage, HeldFor);

        var screening = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(expected, screening.Outcomes[0]);
        Assert.Equal([new("D:", SourceRootGiveUpRoute.NoAnswer, kept)], GivenUp(screening));
    }

    [Fact]
    public void A_pass_that_reads_every_source_it_needs_gives_nothing_up()
    {
        var f = ACopyBesideTheRecordedPackage();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Empty(screening.RootsGivenUp);
    }

    // ---- A package name compared by name ----
    //
    // A package with no one path to read, here one at a source in a form not compared, is
    // compared with a candidate by its name alone: the name is opened in the candidate's own
    // folder, and the file it opens there is compared with the candidate by identity.

    private const string SourceNotCompared = @"%TEMP%\Setup\";
    private const string Accented = "Configuración.msi";

    private static string Beside(string name) => InstallerFolder + @"\" + name;

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> with product A installed under
    /// <paramref name="packageName"/> from a source in a form not compared, and
    /// <see cref="Candidate"/> carrying another package code than the installation records, so
    /// the package name is all that can keep it.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) ANameBesideItsOwnProduct(string packageName)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, SourceNotCompared);
        f.Packages.CarriesPackageCode(Candidate, AnotherPackageCode);
        return f;
    }

    /// <summary>
    /// <see cref="AMarkedSecondCopy"/> with the second copy installed under
    /// <paramref name="packageName"/> from a source in a form not compared.
    /// </summary>
    private static (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk, ListedInstallation[] Listed) ANameBesideASecondCopy(
        string packageName)
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, f.Listed[0].UserSid, MsiInstallContext.Machine, packageName, SourceNotCompared);
        return f;
    }

    private static DeclaredProductScreening ScreenAlone(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        params OrphanedFile[] candidates) =>
        ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            .Screen(candidates.Length == 0 ? [Package(Candidate)] : candidates, [], [], default, null, InInstallerFolder);

    // The long name outside ASCII, the long name in ASCII and a short name.
    [Theory]
    [InlineData(Accented)]
    [InlineData(SetupName)]
    [InlineData("CONFIG~1.MSI")]
    public void A_package_name_that_opens_a_copy_of_its_own_product_keeps_it(string packageName)
    {
        var f = ANameBesideItsOwnProduct(packageName);
        f.Files.Opens(Beside(packageName), 1);

        var screening = ScreenAlone(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Contains(Beside(packageName), f.Files.Reads);
    }

    [Theory]
    [InlineData(Accented)]
    [InlineData(SetupName)]
    [InlineData("CONFIG~1.MSI")]
    public void A_second_copys_package_name_that_opens_a_candidate_keeps_that_one_alone(string packageName)
    {
        var f = ANameBesideASecondCopy(packageName);
        f.Files.Opens(Beside(packageName), 1);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.DeclaredProductNotInstalled },
            outcomes);
        Assert.Contains(Beside(packageName), f.Files.Reads);
    }

    [Theory]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.IdentityUnavailable)]
    [InlineData(FileIdentityRead.Faulted)]
    public void A_package_name_whose_open_beside_a_copy_of_its_own_product_does_not_settle_keeps_it(
        FileIdentityRead answer)
    {
        var f = ANameBesideItsOwnProduct(Accented);
        f.Files.Answers(Beside(Accented), answer);

        var screening = ScreenAlone(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Theory]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.IdentityUnavailable)]
    [InlineData(FileIdentityRead.Faulted)]
    public void A_second_copys_package_name_whose_open_does_not_settle_keeps_the_candidate_it_was_opened_beside(
        FileIdentityRead answer)
    {
        var f = ANameBesideASecondCopy(Accented);
        f.Files.Answers(Beside(Accented), answer);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
    }

    [Theory]
    [InlineData(FileIdentityRead.NamesNothing)]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.IdentityUnavailable)]
    [InlineData(FileIdentityRead.Faulted)]
    public void A_copy_of_its_own_product_whose_identity_does_not_read_is_kept_beside_a_package_name(
        FileIdentityRead answer)
    {
        var f = ANameBesideItsOwnProduct(Accented);
        f.Files.Answers(Candidate, answer);

        var screening = ScreenAlone(f);

        Assert.True(screening.Outcomes[0].Withholds());
        Assert.DoesNotContain(Beside(Accented), f.Files.Reads);
    }

    [Theory]
    [InlineData(FileIdentityRead.NamesNothing)]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.IdentityUnavailable)]
    [InlineData(FileIdentityRead.Faulted)]
    public void A_candidate_whose_identity_does_not_read_is_kept_beside_a_second_copys_package_name(
        FileIdentityRead answer)
    {
        var f = ANameBesideASecondCopy(Accented);
        f.Files.Answers(Candidate, answer);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate)]);

        Assert.True(outcomes[0].Withholds());
        Assert.DoesNotContain(Beside(Accented), f.Files.Reads);
    }

    // '.' and '..' stand for a folder, so opening one beside the candidate would answer with
    // another identity than the candidate's.
    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData(". .")]
    [InlineData(" ")]
    public void A_package_name_empty_once_dots_and_spaces_are_trimmed_keeps_a_copy_of_its_own_product(
        string packageName)
    {
        var f = ANameBesideItsOwnProduct(packageName);
        f.Files.Opens(Beside(packageName), 99);

        var screening = ScreenAlone(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
    }

    [Theory]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData(". .")]
    [InlineData(" ")]
    public void A_second_copys_package_name_empty_once_trimmed_keeps_every_candidate(string packageName)
    {
        var f = ANameBesideASecondCopy(packageName);
        f.Files.Opens(Beside(packageName), 99);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, outcome));
    }

    [Fact]
    public void A_name_outside_ASCII_opening_nothing_releases_a_copy_of_a_program_whose_sources_did_not_settle()
    {
        var f = ANameBesideItsOwnProduct(Accented);

        var screening = ScreenAlone(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.Contains(Beside(Accented), f.Files.Reads);
    }

    [Fact]
    public void A_second_copys_name_outside_ASCII_opening_nothing_releases_every_candidate()
    {
        var f = ANameBesideASecondCopy(Accented);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome));
        Assert.Contains(Beside(Accented), f.Files.Reads);
    }

    [Fact]
    public void A_name_outside_ASCII_at_a_media_search_opening_nothing_releases_a_candidate()
    {
        // An installation recording no cached package, released by its sources, whose record
        // does not show an ordinary installation and whose list holds a media disk.
        var f = ACopyBesideAnInstallationWithNoCachedPackage();
        Records(f.Msi, PackageCodeRecord.EmptyAndKeyHoldsACode);
        f.Msi.RecordsSources(NoCachedPackage, null, MsiInstallContext.Machine, Accented, SetupFolder);
        f.Msi.HoldsMediaDisk(NoCachedPackage, null, MsiInstallContext.Machine);
        f.Files.Answers(SetupFolder + Accented, FileIdentityRead.NamesNothing);

        var screening = ScreenBesideIt(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Contains(Beside(Accented), f.Files.Reads);
    }

    [Fact]
    public void A_name_outside_ASCII_that_opens_one_copy_of_its_own_product_keeps_that_one_alone()
    {
        var f = ANameBesideItsOwnProduct(Accented);
        AddSecondCandidate(f);
        f.Packages.CarriesPackageCode(SecondCandidate, AnotherPackageCode);
        f.Files.Opens(Beside(Accented), 5);

        var screening = ScreenAlone(f, Package(Candidate), Package(SecondCandidate));

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            screening.Outcomes);
    }

    public static TheoryData<string> NamesNoFileCanCarry => new()
    {
        "Configuraci?n.msi",
        "se*up.msi",
        "se\"up.msi",
        "se<up.msi",
        "se>up.msi",
        "se|up.msi",
        "se\u0001up.msi",
        new string('a', 252) + ".msi",
    };

    // Opening one of these answers with an invalid name, which would keep every candidate it
    // was opened beside.
    [Theory]
    [MemberData(nameof(NamesNoFileCanCarry))]
    public void A_package_name_no_file_can_carry_releases_a_copy_of_its_own_product_unread(string packageName)
    {
        var f = ANameBesideItsOwnProduct(packageName);
        f.Files.Answers(Beside(packageName), FileIdentityRead.OpenRefused);

        var screening = ScreenAlone(f);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, screening.Outcomes[0]);
        Assert.DoesNotContain(Beside(packageName), f.Files.Reads);
    }

    [Theory]
    [MemberData(nameof(NamesNoFileCanCarry))]
    public void A_second_copys_package_name_no_file_can_carry_releases_every_candidate_unread(string packageName)
    {
        var f = ANameBesideASecondCopy(packageName);
        f.Files.Answers(Beside(packageName), FileIdentityRead.OpenRefused);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome));
        Assert.DoesNotContain(Beside(packageName), f.Files.Reads);
    }

    // The longest name a file can carry, and the same with the trailing dot and space that
    // Windows takes off.
    [Theory]
    [InlineData("")]
    [InlineData(". ")]
    public void A_package_name_of_the_longest_length_a_file_can_carry_is_opened(string trailing)
    {
        var packageName = new string('a', 251) + ".msi" + trailing;
        var f = ANameBesideItsOwnProduct(packageName);
        f.Files.Opens(Beside(packageName), 1);

        var screening = ScreenAlone(f);

        Assert.Equal((DeclaredProductOutcome.DeclaredProductInstalled, DeclaredProductInstalledCause.ByName),
            (screening.Outcomes[0], screening.InstalledCauses[0]));
        Assert.Contains(Beside(packageName), f.Files.Reads);
    }

    // A package in a local folder is read for every candidate, and no file there can have one
    // of these names.
    [Theory]
    [MemberData(nameof(NamesNoFileCanCarry))]
    public void A_name_no_file_can_carry_in_a_local_source_folder_releases_a_copy_unread(string packageName)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, SetupFolder);
        f.Files.Answers(SetupFolder + packageName, FileIdentityRead.OpenRefused);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.DoesNotContain(SetupFolder + packageName, f.Files.Reads);
    }

    [Theory]
    [MemberData(nameof(NamesNoFileCanCarry))]
    public void A_second_copys_name_no_file_can_carry_in_a_local_source_folder_releases_every_candidate_unread(
        string packageName)
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, packageName, SetupFolder);
        f.Files.Answers(SetupFolder + packageName, FileIdentityRead.OpenRefused);

        var outcomes = ScreenBesideTheSecondCopy(f, [Package(Candidate), Package(OtherCandidate)]);

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome));
        Assert.DoesNotContain(SetupFolder + packageName, f.Files.Reads);
    }

    [Fact]
    public void A_name_of_the_longest_length_in_a_local_source_folder_is_read()
    {
        var packageName = new string('a', 251) + ".msi";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, SetupFolder);
        f.Files.Answers(SetupFolder + packageName, FileIdentityRead.OpenRefused);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, ScreenTheCopy(f));
        Assert.Contains(SetupFolder + packageName, f.Files.Reads);
    }

    // A dotless i is not an i to a volume, and a name holding one opens only its own file.
    [Theory]
    [InlineData("a.msı")]
    [InlineData(Accented)]
    public void A_package_on_the_network_whose_name_outside_ASCII_opens_nothing_is_not_read(string packageName)
    {
        var (f, package) = ACopyBesideASource(NasFolder, packageName);

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(package, f.Files.Reads);
    }

    // ---- A package in a folder on the network ----
    //
    // Windows Installer looks in a source folder for the file named by the package name
    // and for no other. A package in a folder on the network, a share or a drive Windows
    // reports as a network drive, is read only for a candidate the package name opens in
    // the candidate's own folder, and a package in any other folder is read for every
    // candidate. While Windows is set to follow a symbolic link reached through a network
    // path, every package is read for every candidate. Each package here will not
    // identify, so a read of it keeps the copy, and a package not read lets it through.

    private const string NasFolder = @"\\nas\apps\";
    private const string SecondCandidate = @"C:\Windows\Installer\c.msi";

    /// <summary>
    /// <see cref="ACopyBesideTheRecordedPackage"/> with product A installed from
    /// <paramref name="folder"/> alone, under the package name
    /// <paramref name="packageName"/>, whose package will not identify.
    /// </summary>
    private static ((ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
        ScriptedFileIdentities Files, MockFileSystem Disk) F, string Package)
        ACopyBesideASource(string folder, string packageName)
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, packageName, folder);
        var package = folder + packageName;
        f.Files.Answers(package, FileIdentityRead.OpenRefused);
        return (f, package);
    }

    /// <summary>A second copy of product A in the Installer folder, <see cref="SecondCandidate"/>.</summary>
    private static void AddSecondCandidate(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f)
    {
        f.Packages.Declares(SecondCandidate, ProductA);
        f.Packages.CarriesPackageCode(SecondCandidate, PackageCodeOfTheFixture(ProductA));
        f.Files.Opens(SecondCandidate, 5);
        f.Disk.AddFile(SecondCandidate, new MockFileData(new byte[100]));
    }

    /// <summary>
    /// The check over <paramref name="f"/>, with every drive letter answering
    /// <paramref name="driveKind"/>.
    /// </summary>
    private static DeclaredProductCheck CheckBesideASource(
        (ScriptedPackageIdentities Packages, ScriptedMsiProducts Msi,
            ScriptedFileIdentities Files, MockFileSystem Disk) f,
        DriveType driveKind = DriveType.Fixed) =>
        new(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry) { DriveKindOf = _ => driveKind };

    [Theory]
    [InlineData(@"\\nas\apps\", DriveType.Fixed)]
    [InlineData(@"\\?\UNC\nas\apps\", DriveType.Fixed)]
    [InlineData(@"\\.\UNC\nas\apps\", DriveType.Fixed)]
    [InlineData(@"Z:\apps\", DriveType.Network)]
    public void A_package_on_the_network_named_otherwise_than_the_copy_is_not_read_and_the_copy_is_let_through(
        string folder, DriveType driveKind)
    {
        var (f, package) = ACopyBesideASource(folder, SetupName);

        var outcome = CheckBesideASource(f, driveKind)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(package, f.Files.Reads);
    }

    [Fact]
    public void A_package_in_the_network_folder_a_program_was_installed_from_named_otherwise_is_not_read()
    {
        // The folder is the InstallSource alone, and the list holds a local folder, whose
        // package is read.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsInstallSource(ProductA, null, MsiInstallContext.Machine, NasFolder);
        f.Files.Answers(NasFolder + SetupName, FileIdentityRead.OpenRefused);

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(NasFolder + SetupName, f.Files.Reads);
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_second_copys_package_on_the_network_is_not_read_for_candidates_named_otherwise()
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, SetupName, NasFolder);
        f.Files.Answers(NasFolder + SetupName, FileIdentityRead.OpenRefused);

        var outcomes = new DeclaredProductCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry)
            { DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder).Outcomes;

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, outcome));
        Assert.DoesNotContain(NasFolder + SetupName, f.Files.Reads);
    }

    [Fact]
    public void A_package_on_the_network_that_will_not_identify_keeps_only_the_copy_it_is_named_as()
    {
        var (f, package) = ACopyBesideASource(NasFolder, "c.msi");
        AddSecondCandidate(f);

        var outcomes = CheckBesideASource(f)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder).Outcomes;

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            outcomes);
        Assert.Single(f.Files.Reads, read => read == package);
    }

    [Fact]
    public void A_second_copys_package_on_the_network_that_does_not_answer_keeps_only_the_candidate_it_is_named_as()
    {
        var f = AMarkedSecondCopy();
        f.Msi.RecordsSources(SecondCopy, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        using var files = new HeldFileIdentities(f.Files);
        files.Holds(SharePackage, HeldFor);

        var outcomes = new DeclaredProductCheck(f.Msi, f.Packages, files, f.Disk, f.Msi.Registry)
            { SourceFolderTimeLimit = ShortLimit, DriveKindOf = FixedDrive }
            .Screen([Package(Candidate), Package(OtherCandidate)], f.Listed, [], default, null, InInstallerFolder).Outcomes;

        Assert.Equal(
            new[] { DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.DeclaredProductNotInstalled },
            outcomes);
        Assert.Single(files.Started, read => read == SharePackage);
    }

    [Fact]
    public void A_share_onto_the_Installer_folder_keeps_the_copy_its_package_name_names_and_lets_another_copy_through()
    {
        // The Installer folder reached through this PC's admin share counts as the folder
        // itself, as the scan's comparison by folder identity answers.
        const string AdminShare = @"\\localhost\C$\Windows\Installer\";
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", AdminShare);
        AddSecondCandidate(f);
        var asked = new List<string>();

        var outcomes = CheckBesideASource(f).Screen(
            [Package(Candidate), Package(SecondCandidate)], [], [], default, null, path =>
            {
                asked.Add(path);
                return path.StartsWith(AdminShare, StringComparison.OrdinalIgnoreCase) ? true : InInstallerFolder(path);
            }).Outcomes;

        Assert.Equal(
            new[] { DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, DeclaredProductOutcome.DeclaredProductInstalled },
            outcomes);
        Assert.Equal(new[] { AdminShare + "c.msi" }, asked);
    }

    [Theory]
    [InlineData(@"\\localhost\C$\Windows\Installer\", DriveType.Fixed, true)]
    [InlineData(@"Z:\", DriveType.Network, true)]
    [InlineData(@"Z:\", DriveType.Unknown, false)]
    [InlineData(@"Z:\", DriveType.NoRootDirectory, true)]
    [InlineData(@"\\?\GLOBALROOT\Device\Mup\localhost\C$\Windows\Installer\", DriveType.Fixed, false)]
    public void Every_copy_is_kept_when_a_package_read_for_every_copy_and_not_on_a_local_drive_is_in_the_Installer_folder(
        string folder, DriveType driveKind, bool remoteLinksFollowed)
    {
        // A share onto the Installer folder, a network drive and a drive letter with no drive,
        // while Windows may follow a link reached through a network path; a drive Windows
        // reports as neither local nor on the network; and a path through the network
        // redirector's device. Each package is read
        // for every copy, is in the Installer folder as the scan's test answers, and opens as
        // the second copy. The first copy is kept as well, and the package is not opened.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, "c.msi", folder);
        AddSecondCandidate(f);
        f.Files.Opens(folder + "c.msi", 5);
        if (remoteLinksFollowed)
            f.Msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
                ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        var outcomes = CheckBesideASource(f, driveKind).Screen(
            [Package(Candidate), Package(SecondCandidate)], [], [], default, null,
            path => path.StartsWith(folder, StringComparison.OrdinalIgnoreCase) ? true : InInstallerFolder(path)).Outcomes;

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome));
        Assert.DoesNotContain(folder + "c.msi", f.Files.Reads);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_copy_is_kept_when_whether_a_package_on_the_network_is_in_the_Installer_folder_is_not_established(
        bool remoteLinksFollowed)
    {
        // The package is read for this copy by its name, or for every copy while Windows may
        // follow a link reached through a network path. It would open as another file.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, CandidateName, ShareFolder);
        f.Files.Opens(SharePackage, 9);
        if (remoteLinksFollowed)
            f.Msi.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
                ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, _ => null).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.DoesNotContain(SharePackage, f.Files.Reads);
    }

    [Theory]
    [InlineData("a.msi::$DATA")]
    [InlineData(@"C:\Windows\Installer\a.msi")]
    [InlineData(@"sub\..\a.msi")]
    [InlineData("sub/../a.msi")]
    [InlineData("a.msi\0x")]
    public void A_package_name_holding_a_colon_a_separator_or_a_null_keeps_the_copy_whatever_network_folder_it_is_in(
        string packageName)
    {
        // A stream of the copy, a rooted path to it, a relative path ending in its name, and
        // its name cut short by a null.
        var (f, package) = ACopyBesideASource(NasFolder, packageName);

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.DoesNotContain(package, f.Files.Reads);
    }

    [Theory]
    [InlineData("a.msi")]
    [InlineData("A.MSI")]
    [InlineData("a.msi.")]
    [InlineData("a.msi ")]
    [InlineData("a.msi . .")]
    [InlineData(".")]
    [InlineData("..")]
    [InlineData("...")]
    public void A_package_on_the_network_whose_name_could_be_the_copys_is_read(string packageName)
    {
        // The copy's own name in any case, or with trailing dots or spaces, each of which opens
        // the copy, and a name of dots alone.
        var (f, package) = ACopyBesideASource(NasFolder, packageName);
        if (packageName.TrimEnd('.', ' ').Length > 0) f.Files.Opens(InstallerFolder + @"\" + packageName, 1);

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Contains(package, f.Files.Reads);
    }

    [Theory]
    [InlineData("setup.msi", "SETUP.MSI")]
    [InlineData("a~1.msi", "A~1.MSI")]
    public void A_package_on_the_network_named_as_the_copys_short_name_is_read(string packageName, string shortName)
    {
        // A short name given by hand need not carry a '~'. The volume opens the copy under it
        // in any case.
        var (f, package) = ACopyBesideASource(NasFolder, packageName);
        f.Files.Opens(InstallerFolder + @"\" + shortName, 1);

        var outcome = CheckBesideASource(f)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Contains(package, f.Files.Reads);
    }

    [Theory]
    [InlineData(FileIdentityRead.OpenRefused)]
    [InlineData(FileIdentityRead.IdentityUnavailable)]
    [InlineData(FileIdentityRead.Faulted)]
    public void Every_package_on_the_network_is_read_for_a_copy_beside_which_its_name_does_not_settle(
        FileIdentityRead answer)
    {
        var (f, package) = ACopyBesideASource(NasFolder, SetupName);
        f.Files.Answers(InstallerFolder + @"\" + SetupName, answer);

        var outcome = CheckBesideASource(f)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Contains(package, f.Files.Reads);
    }

    [Fact]
    public void A_package_on_the_network_is_read_once_in_a_pass_for_every_copy_it_could_be()
    {
        // The package name does not settle beside the copies, so it could open either.
        var (f, package) = ACopyBesideASource(NasFolder, SetupName);
        f.Files.Opens(package, 9);
        f.Files.Answers(InstallerFolder + @"\" + SetupName, FileIdentityRead.OpenRefused);
        AddSecondCandidate(f);

        var outcomes = CheckBesideASource(f)
            .Screen([Package(Candidate), Package(SecondCandidate)], [], [], default, null, InInstallerFolder).Outcomes;

        Assert.All(outcomes, outcome => Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome));
        Assert.Single(f.Files.Reads, read => read == package);
        Assert.Single(f.Files.Reads, read => read == InstallerFolder + @"\" + SetupName);
    }

    [Theory]
    [InlineData(DriveType.Fixed)]
    [InlineData(DriveType.Removable)]
    [InlineData(DriveType.Unknown)]
    [InlineData(DriveType.CDRom)]
    public void A_package_on_a_drive_Windows_does_not_report_as_a_network_drive_is_read_whatever_its_name(
        DriveType driveKind)
    {
        var (f, package) = ACopyBesideASource(@"Z:\apps\", SetupName);

        var outcome = CheckBesideASource(f, driveKind)
            .Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Contains(package, f.Files.Reads);
    }

    [Theory]
    [InlineData(ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToLocal, RegistryDwordState.Read, 1)]
    [InlineData(ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToRemote, RegistryDwordState.Read, 1)]
    [InlineData(ScriptedSourceListRegistry.LinkPolicyKey, ScriptedSourceListRegistry.RemoteToLocal, RegistryDwordState.Read, 1)]
    [InlineData(ScriptedSourceListRegistry.LinkPolicyKey, ScriptedSourceListRegistry.RemoteToRemote, RegistryDwordState.Read, 1)]
    [InlineData(ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToLocal, RegistryDwordState.Read, 2)]
    [InlineData(ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToLocal, RegistryDwordState.WrongType, 0)]
    [InlineData(ScriptedSourceListRegistry.LinkPolicyKey, ScriptedSourceListRegistry.RemoteToRemote, RegistryDwordState.Unreadable, 0)]
    public void Every_package_on_the_network_is_read_while_Windows_may_follow_a_link_reached_through_a_network_path(
        string key, string value, RegistryDwordState state, int number)
    {
        var (f, package) = ACopyBesideASource(NasFolder, SetupName);
        f.Msi.Registry.HoldsLinkSetting(key, value, new RegistryDwordRead(state, number));

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductInstalled, outcome);
        Assert.Contains(package, f.Files.Reads);
    }

    [Theory]
    [InlineData(ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToLocal)]
    [InlineData(ScriptedSourceListRegistry.LinkPolicyKey, ScriptedSourceListRegistry.RemoteToRemote)]
    public void A_link_setting_holding_0_leaves_a_package_on_the_network_read_by_name(string key, string value)
    {
        var (f, package) = ACopyBesideASource(NasFolder, SetupName);
        f.Msi.Registry.HoldsLinkSetting(key, value, new RegistryDwordRead(RegistryDwordState.Read, 0));

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.DoesNotContain(package, f.Files.Reads);
    }

    [Fact]
    public void The_link_settings_are_read_once_in_a_pass()
    {
        const string MoreFolder = @"\\nas\more\";
        var (f, _) = ACopyBesideASource(NasFolder, SetupName);
        f.Msi.RecordsSources(ProductA, null, MsiInstallContext.Machine, SetupName, NasFolder, MoreFolder);

        CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder);

        Assert.Equal(
            new[]
            {
                (ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToLocal),
                (ScriptedSourceListRegistry.LinkSettingsKey, ScriptedSourceListRegistry.RemoteToRemote),
                (ScriptedSourceListRegistry.LinkPolicyKey, ScriptedSourceListRegistry.RemoteToLocal),
                (ScriptedSourceListRegistry.LinkPolicyKey, ScriptedSourceListRegistry.RemoteToRemote),
            },
            f.Msi.Registry.LinkSettingReads);
    }

    [Fact]
    public void No_link_setting_is_read_where_no_package_is_on_the_network()
    {
        var f = ACopyBesideTheRecordedPackage();

        var outcome = CheckBesideASource(f).Screen([Package(Candidate)], [], [], default, null, InInstallerFolder).Outcomes[0];

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, outcome);
        Assert.Empty(f.Msi.Registry.LinkSettingReads);
    }

    // ---- Keyed reads made again where one read fails (WalkRestarts.KeyedRead) ----

    [Theory]
    [InlineData(MsiError.BadConfiguration)]
    [InlineData(MsiError.AccessDenied)]
    [InlineData(MsiError.UnknownProduct)]
    public void A_recorded_package_read_that_meets_an_error_once_leaves_the_copy_as_a_clean_read_does(uint error)
    {
        var clean = ACopyBesideTheRecordedPackage();
        var cleanOutcome = ScreenTheCopy(clean);

        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ReadMeetsError("product", ProductA, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.LocalPackage, error);

        Assert.Equal(cleanOutcome, ScreenTheCopy(f));
        Assert.Equal(clean.Msi.PackageReads.Count + 2, f.Msi.PackageReads.Count);
    }

    [Fact]
    public void A_recorded_package_read_that_meets_an_error_on_every_read_keeps_the_copy()
    {
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ReadMeetsError("product", ProductA, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.LocalPackage, MsiError.BadConfiguration, calls: WalkRestarts.Attempts);

        AssertKeptFor(DeclaredProductInstalledCause.PathUnreadable, f);
    }

    [Fact]
    public void A_recorded_package_read_as_none_after_an_error_keeps_the_copy()
    {
        // After the error the installation reads as recording no package, which would send
        // the check to its sources.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.RecordsPackage(ProductA, null, MsiInstallContext.Machine, "");
        f.Msi.ReadMeetsError("product", ProductA, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.LocalPackage, MsiError.BadConfiguration);

        AssertKeptFor(DeclaredProductInstalledCause.PathUnreadable, f);
    }

    [Fact]
    public void A_package_name_read_that_meets_an_error_once_leaves_the_sources_read_as_a_clean_read_does()
    {
        var f = ACopyBesideTheRecordedPackage();
        RecordsNoPackage(f, MsiError.Success);
        f.Msi.ReadMeetsError("product", ProductA, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.PackageName, MsiError.BadConfiguration);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
        Assert.Contains(SetupPackage, f.Files.Reads);
    }

    [Fact]
    public void A_package_name_read_that_meets_an_error_on_every_read_keeps_the_copy()
    {
        var f = ACopyBesideTheRecordedPackage();
        RecordsNoPackage(f, MsiError.Success);
        f.Msi.ReadMeetsError("product", ProductA, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.PackageName, MsiError.BadConfiguration, calls: WalkRestarts.Attempts);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void Offices_feature_registration_asked_once_answers_that_it_has_no_source_list_on_that_read_alone()
    {
        var f = ACopyBesideOfficesFeatureRegistration();
        RecordsAPackageCode(f.Msi, OfficeFeatures);

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, null, InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductNotInstalled, screening.Outcomes[0]);
        Assert.Single(f.Msi.SourceListPackageNameReads);
    }

    [Fact]
    public void Offices_feature_registration_answering_an_error_where_it_is_asked_for_a_source_list_keeps_the_copy()
    {
        // The answer that it has no source list, which leads towards offering, is taken from
        // a first read alone, so the question is put once.
        var f = ACopyBesideOfficesFeatureRegistration();
        KeyHoldsAPackageCode(f.Msi, OfficeFeatures);
        f.Msi.ReadMeetsError("source list", OfficeFeatures, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.PackageName, MsiError.AccessDenied);
        var recorded = new List<Exception>();

        var screening = ScriptedCheck(f.Msi, f.Packages, f.Files, f.Disk, f.Msi.Registry, TheOwner)
            .Screen([Package(Candidate)], f.Listed, [], default, (ex, _) => recorded.Add(ex), InInstallerFolder);

        Assert.Equal(DeclaredProductOutcome.SecondCopyUnestablished, screening.Outcomes[0]);
        Assert.Single(recorded);
        Assert.Equal(Census(noneRecorded: 1, packageCodeUnanswered: 1, perMachine: 1, keptOtherAnswer: 1),
            screening.CachedPackages);
        Assert.Single(f.Msi.SourceListPackageNameReads);
    }

    [Theory]
    [InlineData("source list", MsiInstallProperty.LastUsedSource)]
    [InlineData("source list", MsiInstallProperty.LastUsedType)]
    [InlineData("source list", MsiInstallProperty.MediaPackagePath)]
    [InlineData("product", MsiInstallProperty.InstallSource)]
    public void A_property_compared_with_the_registry_is_read_once_and_an_error_there_keeps_the_copy(
        string kind, string property)
    {
        // Each is compared with registry keys read before it, so it is not read again.
        var f = ACopyBesideTheRecordedPackage();
        f.Msi.ReadMeetsError(kind, ProductA, null, null, MsiInstallContext.Machine, property, MsiError.AccessDenied);

        AssertKeptFor(DeclaredProductInstalledCause.SourcesWouldNotRead, f);
    }

    [Fact]
    public void A_package_code_read_that_meets_an_error_once_leaves_the_copy_let_through()
    {
        var f = ACopyBesideARecordedPackageThatNamesNothing();
        f.Msi.ReadMeetsError("product", ProductA, null, null, MsiInstallContext.Machine,
            MsiInstallProperty.PackageCode, MsiError.BadConfiguration);

        Assert.Equal(DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile, ScreenTheCopy(f));
    }

    [Theory]
    [InlineData(MsiError.BadConfiguration)]
    [InlineData(MsiError.UnknownPatch)]
    public void A_patch_copy_read_that_meets_an_error_once_is_let_through_as_a_clean_read_is(uint error)
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.ReadMeetsError("patch", PatchQ, ProductA, null, MsiInstallContext.Machine,
            MsiInstallProperty.LocalPackage, error);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchCachedAsAnotherFile, ScreenThePatchCopy(f));
        Assert.Equal(3, f.Msi.PatchPackageReads.Count);
    }

    [Fact]
    public void A_patch_copy_read_that_meets_an_error_on_every_read_keeps_the_copy()
    {
        var f = APatchCopyBesideTheRecordedCopy();
        f.Msi.ReadMeetsError("patch", PatchQ, ProductA, null, MsiInstallContext.Machine,
            MsiInstallProperty.LocalPackage, MsiError.BadConfiguration, calls: WalkRestarts.Attempts);

        Assert.Equal(DeclaredProductOutcome.DeclaredPatchRegistered, ScreenThePatchCopy(f));
    }
}

/// <summary>
/// A scripted <see cref="IPackageIdentityReader"/>. Shared with
/// <see cref="FileSystemScanServiceDeclaredProductTests"/>, which drives the real
/// check through the real scan.
///
/// AN UNSCRIPTED PATH THROWS RATHER THAN YIELDING NOTHING. "Nothing to read" is
/// one of the two answers under test and it is the one that keeps a file, so a
/// fake handing it back by default would let a test assert a withholding that the
/// fixture, not the code, produced.
/// </summary>
internal sealed class ScriptedPackageIdentities : IPackageIdentityReader
{
    private readonly Dictionary<string, PackageIdentity?> _byPath = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, string> _notes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Every path this reader was asked about, in order.</summary>
    public List<string> Reads { get; } = new();

    /// <summary>
    /// Every path this reader was asked to take the patch reading of, in order. The real
    /// reader opens a patch's summary stream and an installation package's database, and
    /// a patch read the other way yields nothing, so which reading was asked for is part
    /// of what a test pins.
    /// </summary>
    public List<string> PatchReads { get; } = new();

    public void Declares(string path, string productCode) =>
        Yields(path, new PackageIdentity(productCode, IsPatch: false, Array.Empty<string>()));

    /// <summary>The file is a patch declaring its own code and the products it may be applied to.</summary>
    public void DeclaresPatch(string path, string patchCode, params string[] targets) =>
        Yields(path, new PackageIdentity(patchCode, IsPatch: true, targets));

    public void Yields(string path, PackageIdentity identity)
    {
        _byPath[path] = identity;
        _notes.Remove(path);
        _declaresNoCode.Remove(path);
    }

    /// <summary>
    /// The file would not give up an identity at all. The note is what the real
    /// reader writes to say WHICH of its refusals this was, and it is the thing the
    /// screen is meant to pass on rather than drop.
    /// </summary>
    public void YieldsNothing(string path, string note = "")
    {
        _byPath[path] = null;
        _notes[path] = note;
        _declaresNoCode.Remove(path);
    }

    /// <summary>
    /// The file read and declares no code the reader could use, as the real reader answers for
    /// a ProductCode that is missing, empty or not a well-formed GUID.
    /// </summary>
    public void DeclaresNoCode(string path)
    {
        _byPath[path] = null;
        _notes.Remove(path);
        _declaresNoCode.Add(path);
    }

    private readonly HashSet<string> _declaresNoCode = new(StringComparer.OrdinalIgnoreCase);

    private readonly Dictionary<string, string?> _packageCodes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Every path this reader was asked the package code of, in order.</summary>
    public List<string> PackageCodeReads { get; } = new();

    /// <summary>
    /// The file's package code reads as <paramref name="packageCode"/>, or does not read
    /// where it is null.
    /// </summary>
    public void CarriesPackageCode(string path, string? packageCode) => _packageCodes[path] = packageCode;

    private readonly HashSet<string> _noRevisionNumber = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Scripts the file at the path as one whose summary holds no Revision Number.</summary>
    public void HasNoRevisionNumber(string path) => _noRevisionNumber.Add(path);

    /// <summary>Every path asked whether it has no Revision Number, in order.</summary>
    public List<string> NoRevisionNumberReads { get; } = [];

    /// <summary>Whether the path was scripted with no Revision Number (<see cref="HasNoRevisionNumber"/>).</summary>
    public bool HoldsNoRevisionNumber(string filePath)
    {
        NoRevisionNumberReads.Add(filePath);
        return _noRevisionNumber.Contains(filePath);
    }

    /// <summary>
    /// The package code scripted for the path. AN UNSCRIPTED PATH THROWS, for the reason
    /// <see cref="Read"/> does: a package code read is asked only beside an installation
    /// whose cached package is missing, and a code other than that installation's is the
    /// answer that lets a copy through.
    /// </summary>
    public string? PackageCodeOf(string filePath)
    {
        PackageCodeReads.Add(filePath);
        if (!_packageCodes.TryGetValue(filePath, out var code))
            throw new InvalidOperationException(
                $"the fake reader was asked for the package code of {filePath}, which no test scripted");
        return code;
    }

    public PackageIdentity? Read(string filePath, bool isPatch, out string detail, out PackageReadRefusal refusal)
    {
        Reads.Add(filePath);
        if (isPatch) PatchReads.Add(filePath);
        detail = _notes.TryGetValue(filePath, out var note) ? note : string.Empty;
        refusal = _declaresNoCode.Contains(filePath) ? PackageReadRefusal.DeclaresNoCode : PackageReadRefusal.WouldNotRead;
        if (!_byPath.TryGetValue(filePath, out var identity))
            throw new InvalidOperationException(
                $"the fake reader was asked to read {filePath}, which no test scripted");
        return identity;
    }
}

/// <summary>
/// A scripted <see cref="IMsiApi"/> answering the questions this area asks: the keyed
/// product enumeration, the LocalPackage, PackageName and InstallSource each
/// installation records, each installation's network source list, the machine-wide
/// patch enumeration, the State and LocalPackage a patch records against each product
/// holding it, and the package name and network source list a patch has in each
/// account and context.
///
/// AN UNSCRIPTED CODE THROWS, for the reason the reader's does: "Windows does not
/// hold that product" is the single answer that lets a file through, so a fake
/// giving it by default would let a test assert an offer nothing established. The
/// patch questions throw on anything unscripted for the same reason: "no registration
/// of that patch" is the answer that lets a patch copy through.
/// </summary>
internal sealed class ScriptedMsiProducts : IMsiApi
{
    public ScriptedMsiProducts() => Registry = new ScriptedSourceListRegistry(this);

    /// <summary>
    /// The registry keys holding the source lists this API was scripted with, which hold
    /// by default what the API answers.
    /// </summary>
    public ScriptedSourceListRegistry Registry { get; }

    private readonly Dictionary<string, uint> _answers = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (string? Sid, MsiInstallContext Context)[]> _instances =
        new(StringComparer.Ordinal);
    private readonly Dictionary<(string ProductCode, uint Index), uint> _rowAnswers = new();

    /// <summary>
    /// Every product code this API was asked about, in order, once each. Recorded at
    /// index 0, because the walk over a code's rows is one question about one code.
    /// </summary>
    public List<string> Asked { get; } = new();

    /// <summary>
    /// Every keyed row this API answered, ending row included, so a test can pin that
    /// the walk stops where the rows do rather than at a number.
    /// </summary>
    public int Rows { get; private set; }

    /// <summary>
    /// Installed as one ordinary per-machine instance, which is what a fixture with
    /// nothing to say about instances means.
    /// </summary>
    public void Installed(string productCode) =>
        Installed(productCode, (null, MsiInstallContext.Machine));

    /// <summary>
    /// Installed as the instances given, in enumeration order. One product code can
    /// name more than one installation, per machine and per user at once or under two
    /// accounts, and each is its own row with its own account and context.
    /// </summary>
    public void Installed(string productCode, params (string? Sid, MsiInstallContext Context)[] instances)
    {
        _answers[productCode] = MsiError.Success;
        _instances[productCode] = instances;
    }

    /// <summary>
    /// What one ROW of a code's enumeration returns, keyed by index. It wins over the
    /// per-code answer, which is what builds a walk that reads an instance and then
    /// meets a return it cannot read.
    /// </summary>
    public void AnswersAtRow(string productCode, uint index, uint error) =>
        _rowAnswers[(productCode, index)] = error;

    /// <param name="absence">
    /// Which of the returns that mean absence to give. Named by the caller rather
    /// than picked here, because which returns are allowed to carry that meaning
    /// is the thing under test.
    /// </param>
    public void NotInstalled(string productCode, uint absence) => _answers[productCode] = absence;

    public void Answers(string productCode, uint error) => _answers[productCode] = error;

    public uint EnumProducts(string? productCode, string? userSid, MsiInstallContext context, uint index,
        char[]? installedProductCode, out MsiInstallContext installedContext, char[]? sid, ref uint sidLength)
    {
        installedContext = MsiInstallContext.Machine;

        if (productCode is null)
            throw new InvalidOperationException(
                "the fake was asked to walk every product; this area only asks keyed questions");

        Rows++;
        if (index == 0) Asked.Add(productCode);

        if (!_answers.TryGetValue(productCode, out var result))
            throw new InvalidOperationException(
                $"the fake was asked about {productCode}, which no test scripted");

        if (_rowAnswers.TryGetValue((productCode, index), out var row)) return row;
        if (result != MsiError.Success) return result;

        // A code scripted to succeed with nothing said about instances is one ordinary
        // per-machine instance, which is what Installed(code) means and what every
        // fixture that never mentions them is describing.
        var instances = _instances.TryGetValue(productCode, out var scripted)
            ? scripted
            : new[] { ((string?)null, MsiInstallContext.Machine) };
        if (index >= instances.Length) return MsiError.NoMoreItems;

        // The buffer is written on success because the real API does, and a fake that
        // leaves it empty is a fake with a shape the code has never met. The caller
        // reads the SID back only outside the machine context, which is the rule the
        // real API's own output follows.
        if (installedProductCode is not null)
            for (var i = 0; i < productCode.Length && i < installedProductCode.Length - 1; i++)
                installedProductCode[i] = productCode[i];

        var (instanceSid, instanceContext) = instances[(int)index];
        installedContext = instanceContext;
        if (instanceSid is not null && sid is not null)
        {
            for (var i = 0; i < instanceSid.Length && i < sid.Length; i++) sid[i] = instanceSid[i];
            sidLength = (uint)instanceSid.Length;
        }

        return MsiError.Success;
    }

    private readonly List<(string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context)> _patchRows = new();
    private readonly Dictionary<uint, uint> _patchRowAnswers = new();
    private bool _patchRowsScripted;
    private bool _patchRowsEndless;

    /// <summary>
    /// How many times the machine-wide patch enumeration was started, counted at its
    /// first index, so a test can pin that one pass walks it once.
    /// </summary>
    public int PatchEnumerations { get; private set; }

    /// <summary>
    /// One row of the machine-wide patch enumeration: the patch is registered against
    /// the product in that account and context. Rows come back in the order scripted.
    /// </summary>
    public void HoldsPatch(string patchCode, string productCode, string? sid, MsiInstallContext context)
    {
        _patchRowsScripted = true;
        _patchRows.Add((patchCode, productCode, sid, context));
    }

    /// <summary>The machine-wide patch enumeration ends at once, naming no registration.</summary>
    public void HoldsNoPatches() => _patchRowsScripted = true;

    /// <summary>What one index of the machine-wide patch enumeration returns instead of a row.</summary>
    public void PatchEnumerationAnswersAt(uint index, uint error)
    {
        _patchRowsScripted = true;
        _patchRowAnswers[index] = error;
    }

    private readonly Dictionary<(string? Sid, MsiInstallContext Context, uint Index), uint> _patchListAnswers = new();
    private bool _patchListsScripted;

    /// <summary>
    /// The patch lists may be walked one at a time: each gives the rows of
    /// <see cref="HoldsPatch"/> in its account and context, the per-machine list those with no
    /// account, and <paramref name="stops"/> names an index of one list that answers with an
    /// error instead of a row.
    /// </summary>
    public void PatchListsWalkAlone(params (string? Sid, MsiInstallContext Context, uint Index, uint Error)[] stops)
    {
        _patchListsScripted = true;
        foreach (var (sid, context, index, error) in stops) _patchListAnswers[(sid, context, index)] = error;
    }

    private uint PatchListRowAt(string? userSid, MsiInstallContext context, uint index, char[]? patchCode,
        char[]? targetProductCode, out MsiInstallContext targetProductContext, char[]? targetUserSid,
        ref uint targetUserSidLength)
    {
        targetProductContext = context;
        if (_patchListAnswers.TryGetValue((userSid, context, index), out var error)) return error;
        var rows = _patchRows.Where(row => row.Context == context
            && (context == MsiInstallContext.Machine || string.Equals(row.Sid, userSid, StringComparison.OrdinalIgnoreCase)))
            .ToList();
        if (index >= rows.Count) return MsiError.NoMoreItems;

        var (rowPatch, rowProduct, rowSid, _) = rows[(int)index];
        if (patchCode is not null)
            for (var i = 0; i < rowPatch.Length && i < patchCode.Length - 1; i++) patchCode[i] = rowPatch[i];
        if (targetProductCode is not null)
            for (var i = 0; i < rowProduct.Length && i < targetProductCode.Length - 1; i++)
                targetProductCode[i] = rowProduct[i];
        if (rowSid is not null && targetUserSid is not null)
        {
            for (var i = 0; i < rowSid.Length && i < targetUserSid.Length; i++) targetUserSid[i] = rowSid[i];
            targetUserSidLength = (uint)rowSid.Length;
        }
        else targetUserSidLength = 0;

        return MsiError.Success;
    }

    /// <summary>A machine-wide patch enumeration whose every index answers with one row, and which never ends.</summary>
    public void PatchEnumerationNeverEnds(string patchCode, string productCode)
    {
        _patchRowsScripted = true;
        _patchRowsEndless = true;
        _patchRows.Add((patchCode, productCode, null, MsiInstallContext.Machine));
    }

    /// <summary>
    /// Answers the machine-wide patch enumeration, the one call made with no product
    /// code, one scripted row per index and <see cref="MsiError.NoMoreItems"/> past the
    /// last, and one installation's own patches, asked by its code, account and context
    /// (<see cref="InstallationsPatchesAnswer"/>). Anything else is a question this area does
    /// not ask, and throws.
    ///
    /// AN UNSCRIPTED ENUMERATION THROWS. A machine holding no patch registration is an
    /// answer that lets a patch copy through, so a fake giving it by default would let a
    /// test assert an offer nothing established.
    /// </summary>
    public uint EnumPatches(string? productCode, string? userSid, MsiInstallContext context, MsiPatchFilter filter,
        uint index, char[]? patchCode, char[]? targetProductCode, out MsiInstallContext targetProductContext,
        char[]? targetUserSid, ref uint targetUserSidLength)
    {
        targetProductContext = MsiInstallContext.Machine;

        if (productCode is not null) return InstallationsPatchesAt(productCode, userSid, context, filter, index);

        var oneList = context != MsiInstallContext.All;
        if (oneList && _patchListsScripted && filter == MsiPatchFilter.All
            && (context == MsiInstallContext.Machine ? userSid is null : userSid is not null))
            return PatchListRowAt(userSid, context, index, patchCode, targetProductCode, out targetProductContext,
                targetUserSid, ref targetUserSidLength);

        if (userSid != "S-1-1-0"
            || context != MsiInstallContext.All || filter != MsiPatchFilter.All)
            throw new InvalidOperationException(
                "the declared-product check enumerates every patch of every product in every account, "
                + $"and was asked for {productCode ?? "every product"} as {userSid ?? "the current user"} "
                + $"in {context} with filter {filter}");

        if (!_patchRowsScripted)
            throw new InvalidOperationException(
                "the fake was asked for the machine's patch registrations, which no test scripted");

        if (index == 0) PatchEnumerations++;

        if (_patchRowAnswers.TryGetValue(index, out var error)) return error;
        if (!_patchRowsEndless && index >= _patchRows.Count) return MsiError.NoMoreItems;

        var (rowPatch, rowProduct, rowSid, rowContext) = _patchRows[_patchRowsEndless ? 0 : (int)index];

        // Both GUID buffers and the account are written, because the real API writes
        // them and the caller reads the account back only outside the machine context.
        if (patchCode is not null)
            for (var i = 0; i < rowPatch.Length && i < patchCode.Length - 1; i++) patchCode[i] = rowPatch[i];
        if (targetProductCode is not null)
            for (var i = 0; i < rowProduct.Length && i < targetProductCode.Length - 1; i++)
                targetProductCode[i] = rowProduct[i];

        targetProductContext = rowContext;
        if (rowSid is not null && targetUserSid is not null)
        {
            for (var i = 0; i < rowSid.Length && i < targetUserSid.Length; i++) targetUserSid[i] = rowSid[i];
            targetUserSidLength = (uint)rowSid.Length;
        }
        else targetUserSidLength = 0;

        return MsiError.Success;
    }

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), Queue<uint>>
        _installationsPatches = new();

    /// <summary>Every installation whose own patches were asked for, in order, once per call.</summary>
    public List<(string ProductCode, string? Sid, MsiInstallContext Context)> InstallationPatchAsks { get; } = new();

    /// <summary>
    /// What the first index of one installation's own patch enumeration answers, one answer per
    /// call in the order given, the last repeating: <see cref="MsiError.NoMoreItems"/> for an
    /// installation with no patch registered, <see cref="MsiError.Success"/> for one with a patch.
    /// </summary>
    public void InstallationsPatchesAnswer(string productCode, string? sid, MsiInstallContext context,
        params uint[] answers) =>
        _installationsPatches[(productCode, sid, context)] = new Queue<uint>(answers);

    /// <summary>
    /// Answers one installation's own patch enumeration at its first index, as scripted, so a
    /// fixture can register a patch for it and pin that nothing decides by it
    /// (<see cref="InstallationPatchAsks"/>). AN UNSCRIPTED INSTALLATION THROWS, and so do any other
    /// index and any filter but every state.
    /// </summary>
    private uint InstallationsPatchesAt(string productCode, string? userSid, MsiInstallContext context,
        MsiPatchFilter filter, uint index)
    {
        if (filter != MsiPatchFilter.All || index != 0)
            throw new InvalidOperationException(
                $"the declared-product check asks for the first patch of {productCode} in every state, "
                + $"and was asked at index {index} with filter {filter}");

        InstallationPatchAsks.Add((productCode, userSid, context));
        if (!_installationsPatches.TryGetValue((productCode, userSid, context), out var answers))
            throw new InvalidOperationException(
                $"the fake was asked for the patches of {productCode} for {userSid ?? "the machine"} in {context}, "
                + "which no test scripted");
        return answers.Count > 1 ? answers.Dequeue() : answers.Peek();
    }

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _localPackages = new();

    /// <summary>Every LocalPackage read this API answered, in order.</summary>
    public List<(string ProductCode, string? Sid, MsiInstallContext Context)> PackageReads { get; } = new();

    /// <summary>
    /// The LocalPackage value one installation of a product records. An empty value is
    /// a record that names no package, which the real API returns for a record that
    /// never carried the property.
    /// </summary>
    public void RecordsPackage(string productCode, string? sid, MsiInstallContext context, string localPackage) =>
        _localPackages[(productCode, sid, context)] = (MsiError.Success, localPackage);

    /// <summary>What reading one installation's LocalPackage returns instead of a value.</summary>
    public void PackageReadAnswers(string productCode, string? sid, MsiInstallContext context, uint error) =>
        _localPackages[(productCode, sid, context)] = (error, string.Empty);

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _packageNames = new();

    /// <summary>
    /// One network source list as a test scripts it: the folders in list order, what
    /// every index answers instead where the list will not read, whether it never ends,
    /// and one index that answers an error of its own where the rest read.
    /// </summary>
    private sealed record SourceList(
        string[] Folders,
        uint Error = MsiError.Success,
        bool Endless = false,
        uint? FailingIndex = null,
        uint FailingError = MsiError.Success);

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), SourceList>
        _sources = new();

    /// <summary>Every product PackageName read this API answered, in order.</summary>
    public List<(string ProductCode, string? Sid, MsiInstallContext Context)> PackageNameReads { get; } = new();

    /// <summary>
    /// Every walk of a product's source list this API started, in order, recorded at
    /// the call at index 0 that carries a buffer.
    /// </summary>
    public List<(string ProductCode, string? Sid, MsiInstallContext Context)> SourceListWalks { get; } = new();

    /// <summary>
    /// The package name and the network source folders one installation records, in
    /// list order.
    /// </summary>
    public void RecordsSources(string productCode, string? sid, MsiInstallContext context,
        string packageName, params string[] folders)
    {
        _packageNames[(productCode, sid, context)] = (MsiError.Success, packageName);
        _sources[(productCode, sid, context)] = new SourceList(folders);
        _urlSources[(productCode, sid, context)] = new SourceList(Array.Empty<string>());
    }

    /// <summary>What reading one installation's PackageName returns instead of a value.</summary>
    public void PackageNameAnswers(string productCode, string? sid, MsiInstallContext context, uint error) =>
        _packageNames[(productCode, sid, context)] = (error, string.Empty);

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), uint>
        _sourceListPackageNames = new();

    /// <summary>Every product PackageName read off the source list this API answered, in order.</summary>
    public List<(string ProductCode, string? Sid, MsiInstallContext Context)> SourceListPackageNameReads { get; } = new();

    /// <summary>
    /// What reading one installation's PackageName off its source list returns, in place of
    /// what <see cref="GetProductInfo"/> answers for it.
    /// </summary>
    public void SourceListPackageNameAnswers(string productCode, string? sid, MsiInstallContext context, uint error) =>
        _sourceListPackageNames[(productCode, sid, context)] = error;

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), Queue<uint>>
        _sourceListPackageNameTurns = new();

    /// <summary>
    /// What successive reads of one installation's PackageName off its source list return, one
    /// answer per read in the order given, the last repeating: a source list that appears or
    /// goes while a pass runs. It wins over <see cref="SourceListPackageNameAnswers"/>.
    /// </summary>
    public void SourceListPackageNameAnswersInTurn(string productCode, string? sid, MsiInstallContext context,
        params uint[] errors) =>
        _sourceListPackageNameTurns[(productCode, sid, context)] = new Queue<uint>(errors);

    /// <summary>What reading one installation's source list returns instead of an entry.</summary>
    public void SourceListAnswers(string productCode, string? sid, MsiInstallContext context, uint error) =>
        _sources[(productCode, sid, context)] = new SourceList(Array.Empty<string>(), error);

    /// <summary>
    /// What one index of an installation's scripted source list returns instead of its
    /// entry. The entries before it read.
    /// </summary>
    public void SourceListEntryAnswers(string productCode, string? sid, MsiInstallContext context,
        uint index, uint error) =>
        _sources[(productCode, sid, context)] = _sources[(productCode, sid, context)] with
        {
            FailingIndex = index,
            FailingError = error,
        };

    private readonly Dictionary<(string Kind, string ProductCode, string? Sid, MsiInstallContext Context, uint Index), (uint Error, int Calls)>
        _passingSourceErrors = new();

    /// <summary>
    /// An error that passes: the next <paramref name="calls"/> calls for this index of the
    /// installation's network source list, or of its URL list where <paramref name="url"/>
    /// is true, answer <paramref name="error"/>, and every call after them answers as the
    /// list is scripted.
    /// </summary>
    public void SourceListEntryAnswersOnce(string productCode, string? sid, MsiInstallContext context,
        uint index, uint error, int calls = 1, bool url = false) =>
        _passingSourceErrors[(url ? "product URL" : "product", productCode, sid, context, index)] = (error, calls);

    /// <summary>How many times any product's URL source list was asked for its first entry.</summary>
    public int UrlSourceListWalks { get; private set; }

    /// <summary>A source list whose every index answers with another folder, and which never ends.</summary>
    public void SourceListNeverEnds(string productCode, string? sid, MsiInstallContext context) =>
        _sources[(productCode, sid, context)] = new SourceList(new[] { @"D:\Somewhere\" }, Endless: true);

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _installSources = new();

    /// <summary>
    /// The InstallSource one installation records, in place of what its scripted source
    /// list gives: the list's first network entry, or none where it has no network entry.
    /// </summary>
    public void RecordsInstallSource(string productCode, string? sid, MsiInstallContext context, string folder) =>
        _installSources[(productCode, sid, context)] = (MsiError.Success, folder);

    /// <summary>What reading one installation's InstallSource returns instead of a value.</summary>
    public void InstallSourceAnswers(string productCode, string? sid, MsiInstallContext context, uint error) =>
        _installSources[(productCode, sid, context)] = (error, string.Empty);

    /// <summary>
    /// The answer for one installation's InstallSource: as scripted, or else the first
    /// network entry of its scripted list. AN UNSCRIPTED LIST THROWS, for the reason every
    /// other read here does.
    /// </summary>
    private (uint Error, string Value) InstallSourceFor(string productCode, string? sid, MsiInstallContext context)
    {
        if (_installSources.TryGetValue((productCode, sid, context), out var scripted)) return scripted;

        if (!_sources.TryGetValue((productCode, sid, context), out var list))
            throw new InvalidOperationException(
                $"the fake was asked for the InstallSource {productCode} records for {sid ?? "the machine"} "
                + $"in {context}, whose source list no test scripted");

        return (MsiError.Success, list.Folders.Length > 0 ? list.Folders[0] : string.Empty);
    }

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _packageCodes = new();

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _instanceTypes = new();

    /// <summary>Every PackageCode and InstanceType read this API answered, in order, with the property.</summary>
    public List<(string Property, string ProductCode, string? Sid, MsiInstallContext Context)> RecordReads { get; } = new();

    /// <summary>
    /// The record one installation keeps of itself answers, with a package code and the
    /// InstanceType given. A null InstanceType is a record that does not carry the value,
    /// which the real API answers with ERROR_UNKNOWN_PROPERTY.
    /// </summary>
    public void AnswersItsOwnRecord(string productCode, string? sid, MsiInstallContext context,
        string? instanceType = "0")
    {
        _packageCodes[(productCode, sid, context)] = (MsiError.Success, "{55555555-5555-5555-5555-555555555555}");
        _instanceTypes[(productCode, sid, context)] = instanceType is null
            ? (MsiError.UnknownProperty, string.Empty)
            : (MsiError.Success, instanceType);
    }

    /// <summary>What reading one installation's PackageCode returns instead of a package code.</summary>
    public void PackageCodeAnswers(string productCode, string? sid, MsiInstallContext context, uint error,
        string value = "") =>
        _packageCodes[(productCode, sid, context)] = (error, value);

    private readonly Dictionary<(string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _transforms = new();

    /// <summary>
    /// What reading one installation's Transforms returns: <paramref name="value"/> where
    /// <paramref name="error"/> is a success. ERROR_UNKNOWN_PROPERTY is a record holding none. A
    /// transform answered here is held in the product's mirrored key as well
    /// (<see cref="MirroredKey"/>).
    /// </summary>
    public void TransformsAnswers(string productCode, string? sid, MsiInstallContext context, uint error,
        string value = "") =>
        _transforms[(productCode, sid, context)] = (error, value);

    /// <summary>One installation's InstanceType reads as <paramref name="value"/>.</summary>
    public void InstanceTypeIs(string productCode, string? sid, MsiInstallContext context, string value) =>
        _instanceTypes[(productCode, sid, context)] = (MsiError.Success, value);

    /// <summary>What reading one installation's InstanceType returns instead of a value.</summary>
    public void InstanceTypeAnswers(string productCode, string? sid, MsiInstallContext context, uint error) =>
        _instanceTypes[(productCode, sid, context)] = (error, string.Empty);

    private readonly Dictionary<(string Kind, string Code, string? ProductCode, string? Sid, MsiInstallContext Context, string Property), (int After, int Calls, uint Error)>
        _passingReads = new();

    /// <summary>
    /// An error that passes, on a property read: after <paramref name="after"/> reads of
    /// <paramref name="property"/> answered as the fixture scripts it, the next
    /// <paramref name="calls"/> answer <paramref name="error"/>, and every read after them
    /// answers as the fixture scripts it. <paramref name="kind"/> is "product", "source list",
    /// "patch source list" or "patch"; <paramref name="productCode"/> is the product a patch
    /// read names, and null for the others.
    /// </summary>
    public void ReadMeetsError(string kind, string code, string? productCode, string? sid,
        MsiInstallContext context, string property, uint error, int calls = 1, int after = 0) =>
        _passingReads[(kind, code, productCode, sid, context, property)] = (after, calls, error);

    /// <summary>
    /// How many of the reads <see cref="ReadMeetsError"/> scripted are still to come, those it
    /// lets answer first included, so a test can show its error was met.
    /// </summary>
    public int ReadErrorsToCome(string kind, string code, string? productCode, string? sid,
        MsiInstallContext context, string property) =>
        _passingReads.TryGetValue((kind, code, productCode, sid, context, property), out var passing)
            ? passing.After + passing.Calls
            : 0;

    // A passing error answers a sizing call, so the value call after it is never made.
    private bool PassingErrorAt(string kind, string code, string? productCode, string? sid,
        MsiInstallContext context, string property, char[]? value, out uint error)
    {
        var key = (kind, code, productCode, sid, context, property);
        error = MsiError.Success;
        if (value is not null || !_passingReads.TryGetValue(key, out var passing) || passing.Calls <= 0) return false;
        if (passing.After > 0)
        {
            _passingReads[key] = (passing.After - 1, passing.Calls, passing.Error);
            return false;
        }

        _passingReads[key] = (0, passing.Calls - 1, passing.Error);
        error = passing.Error;
        return true;
    }

    /// <summary>
    /// Answers LocalPackage, PackageName, InstallSource, PackageCode and InstanceType, the
    /// product properties the check reads, with the real API's two-call shape: a null
    /// buffer is answered with the length, a buffer with the value.
    ///
    /// AN UNSCRIPTED INSTALLATION THROWS. A recorded package that is present and is
    /// another file is the answer that lets a file through, so a fake inventing one
    /// would let a test assert an offer nothing established. So is a record answering
    /// that an installation is ordinary, and a package code that stands in for sources that did not
    /// settle.
    /// </summary>
    public uint GetProductInfo(string productCode, string? userSid, MsiInstallContext context, string property,
        char[]? value, ref uint valueLength)
    {
        (uint Error, string Value) scripted;
        if (property == MsiInstallProperty.InstallSource)
        {
            scripted = InstallSourceFor(productCode, userSid, context);
        }
        else
        {
            var table = property switch
            {
                MsiInstallProperty.LocalPackage => _localPackages,
                MsiInstallProperty.PackageName => _packageNames,
                MsiInstallProperty.PackageCode => _packageCodes,
                MsiInstallProperty.InstanceType => _instanceTypes,
                MsiInstallProperty.Transforms => _transforms,
                _ => throw new InvalidOperationException(
                    "the declared-product check reads LocalPackage, PackageName, InstallSource, PackageCode, "
                    + $"InstanceType and Transforms, and was asked for {property}"),
            };

            if (!table.TryGetValue((productCode, userSid, context), out scripted))
                throw new InvalidOperationException(
                    $"the fake was asked for the {property} {productCode} records for {userSid ?? "the machine"} "
                    + $"in {context}, which no test scripted");
        }

        if (value is null && property == MsiInstallProperty.LocalPackage) PackageReads.Add((productCode, userSid, context));
        if (value is null && property == MsiInstallProperty.PackageName) PackageNameReads.Add((productCode, userSid, context));
        if (value is null && property is MsiInstallProperty.PackageCode or MsiInstallProperty.InstanceType
                or MsiInstallProperty.Transforms)
            RecordReads.Add((property, productCode, userSid, context));
        if (PassingErrorAt("product", productCode, null, userSid, context, property, value, out var passing))
            return passing;
        if (scripted.Error != MsiError.Success) return scripted.Error;

        if (value is not null)
            for (var i = 0; i < scripted.Value.Length && i < value.Length; i++) value[i] = scripted.Value[i];
        valueLength = (uint)scripted.Value.Length;
        return MsiError.Success;
    }

    private readonly Dictionary<(string PatchCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _patchPackageNames = new();

    private readonly Dictionary<(string PatchCode, string? Sid, MsiInstallContext Context), SourceList>
        _patchSources = new();

    /// <summary>Every patch PackageName read this API answered, in order.</summary>
    public List<(string PatchCode, string? Sid, MsiInstallContext Context)> PatchPackageNameReads { get; } = new();

    /// <summary>
    /// Every walk of a patch's source list this API started, in order, recorded at the
    /// call at index 0 that carries a buffer.
    /// </summary>
    public List<(string PatchCode, string? Sid, MsiInstallContext Context)> PatchSourceListWalks { get; } = new();

    /// <summary>
    /// The package name and the network source folders a patch has in one account and
    /// context, in list order.
    /// </summary>
    public void RecordsPatchSources(string patchCode, string? sid, MsiInstallContext context,
        string packageName, params string[] folders)
    {
        _patchPackageNames[(patchCode, sid, context)] = (MsiError.Success, packageName);
        _patchSources[(patchCode, sid, context)] = new SourceList(folders);
        _patchUrlSources[(patchCode, sid, context)] = new SourceList(Array.Empty<string>());
    }

    private readonly Dictionary<(string Code, string? Sid, MsiInstallContext Context), SourceList>
        _urlSources = new();

    private readonly Dictionary<(string Code, string? Sid, MsiInstallContext Context), SourceList>
        _patchUrlSources = new();

    /// <summary>
    /// The URL entries on an installation's or a patch's source list, in list order. A
    /// list scripted with <see cref="RecordsSources"/> or <see cref="RecordsPatchSources"/>
    /// holds none until this says otherwise.
    /// </summary>
    public void RecordsUrls(string code, bool isPatch, string? sid, MsiInstallContext context, params string[] urls) =>
        (isPatch ? _patchUrlSources : _urlSources)[(code, sid, context)] = new SourceList(urls);

    /// <summary>What reading an installation's or a patch's URL entries returns instead of an entry.</summary>
    public void UrlListAnswers(string code, bool isPatch, string? sid, MsiInstallContext context, uint error) =>
        (isPatch ? _patchUrlSources : _urlSources)[(code, sid, context)] =
            new SourceList(Array.Empty<string>(), error);

    private readonly Dictionary<(string Code, bool IsPatch, string? Sid, MsiInstallContext Context, string Property),
        (uint Error, string Value)> _listProperties = new();

    /// <summary>
    /// What an installation's or a patch's source list answers for
    /// <see cref="MsiInstallProperty.LastUsedSource"/>,
    /// <see cref="MsiInstallProperty.LastUsedType"/> or
    /// <see cref="MsiInstallProperty.MediaPackagePath"/>, in place of what the scripted
    /// list gives: its first network entry as the source used last, of type "n", no source
    /// used last where it has no network entry, and no media package path.
    /// </summary>
    public void ListProperty(string code, bool isPatch, string? sid, MsiInstallContext context,
        string property, string value) =>
        _listProperties[(code, isPatch, sid, context, property)] = (MsiError.Success, value);

    private readonly Dictionary<(string Code, string? Sid, MsiInstallContext Context), uint> _mediaDisks = new();

    /// <summary>
    /// The product's source list holds a media source, disk 1 with no label and no prompt: its
    /// <c>Media</c> key holds "1" = ";", and <see cref="EnumMediaDisks"/> answers disk 1 at the
    /// first index. A list with a media package path holds it without this; any other list holds
    /// no media source.
    /// </summary>
    public void HoldsMediaDisk(string code, string? sid, MsiInstallContext context) =>
        _mediaDisks[(code, sid, context)] = MsiError.Success;

    /// <summary>
    /// The product's source list holds no media source although it names a media package path:
    /// its <c>Media</c> key holds the path alone, and <see cref="EnumMediaDisks"/> answers the
    /// end of the list at the first index.
    /// </summary>
    public void HoldsNoMediaDisk(string code, string? sid, MsiInstallContext context) =>
        _mediaDisks[(code, sid, context)] = MsiError.NoMoreItems;

    /// <summary>What <see cref="EnumMediaDisks"/> answers at the first index for the product, in place of a disk.</summary>
    public void MediaDisksAnswer(string code, string? sid, MsiInstallContext context, uint error) =>
        _mediaDisks[(code, sid, context)] = error;

    private readonly Dictionary<(string Code, string? Sid, MsiInstallContext Context), (uint Error, int Calls)>
        _passingMediaDiskErrors = new();

    /// <summary>
    /// An error that passes: the next <paramref name="calls"/> asks for the product's first
    /// media disk answer <paramref name="error"/>, and every ask after them answers as scripted.
    /// </summary>
    public void MediaDisksAnswerOnce(string code, string? sid, MsiInstallContext context, uint error, int calls = 1) =>
        _passingMediaDiskErrors[(code, sid, context)] = (error, calls);

    /// <summary>How many times the first media disk of any product was asked for.</summary>
    public int MediaDiskAsks { get; private set; }

    /// <summary>Whether the product's source list holds a media source, as <see cref="HoldsMediaDisk"/> says.</summary>
    private bool HasAMediaDisk(string code, string? sid, MsiInstallContext context) =>
        _mediaDisks.TryGetValue((code, sid, context), out var answer)
            ? answer == MsiError.Success
            : ListPropertyOf(code, isPatch: false, sid, context, MsiInstallProperty.MediaPackagePath) is
                { Error: MsiError.Success, Value.Length: > 0 };

    public uint DeterminePatchSequence(string productCode, string? userSid, MsiInstallContext context,
        string patchFilePath, out uint order, out uint status) =>
        throw new InvalidOperationException("the declared-product check asks for no patch sequence");

    /// <summary>
    /// Answers whether the product's source list holds a disk at <paramref name="index"/>: disk 1
    /// at the first index where it holds a media source (<see cref="HoldsMediaDisk"/>), the
    /// scripted error where <see cref="MediaDisksAnswer"/> gives one, and the end of the list
    /// otherwise. AN UNSCRIPTED LIST THROWS, as every other read of it does.
    /// </summary>
    public uint EnumMediaDisks(string productCodeOrPatchCode, string? userSid, MsiInstallContext context,
        uint options, uint index, out uint diskId)
    {
        diskId = 0;
        if (options != MsiSourceListOptions.Product)
            throw new InvalidOperationException(
                $"the declared-product check reads a product's media disks, and was asked with options {options}");

        MediaDiskAsks++;
        if (_passingMediaDiskErrors.TryGetValue((productCodeOrPatchCode, userSid, context), out var passing)
            && passing.Calls > 0)
        {
            _passingMediaDiskErrors[(productCodeOrPatchCode, userSid, context)] = (passing.Error, passing.Calls - 1);
            return passing.Error;
        }

        if (_mediaDisks.TryGetValue((productCodeOrPatchCode, userSid, context), out var scripted)
            && scripted != MsiError.Success)
            return scripted;

        if (index > 0 || !HasAMediaDisk(productCodeOrPatchCode, userSid, context)) return MsiError.NoMoreItems;
        diskId = 1;
        return MsiError.Success;
    }

    /// <summary>What reading one of those three properties returns instead of a value.</summary>
    public void ListPropertyAnswers(string code, bool isPatch, string? sid, MsiInstallContext context,
        string property, uint error) =>
        _listProperties[(code, isPatch, sid, context, property)] = (error, string.Empty);

    /// <summary>
    /// The answer for one of the three properties <see cref="ListProperty"/> names.
    /// AN UNSCRIPTED LIST THROWS, for the reason every other read here does.
    /// </summary>
    private (uint Error, string Value) ListPropertyOf(string code, bool isPatch, string? sid,
        MsiInstallContext context, string property)
    {
        if (_listProperties.TryGetValue((code, isPatch, sid, context, property), out var scripted)) return scripted;

        if (!(isPatch ? _patchSources : _sources).TryGetValue((code, sid, context), out var list))
            throw new InvalidOperationException(
                $"the fake was asked for the {property} of {(isPatch ? "patch" : "product")} {code} "
                + $"for {sid ?? "the machine"} in {context}, whose source list no test scripted");

        var first = list.Folders.Length > 0 ? list.Folders[0] : string.Empty;
        return property switch
        {
            MsiInstallProperty.LastUsedSource => (MsiError.Success, first),
            MsiInstallProperty.LastUsedType => (MsiError.Success, first.Length > 0 ? "n" : string.Empty),
            MsiInstallProperty.MediaPackagePath => (MsiError.Success, string.Empty),
            _ => throw new InvalidOperationException($"the fake scripts no source-list property {property}"),
        };
    }

    /// <summary>
    /// Where a product or patch is published: per machine, per user and managed under the
    /// account (<c>sid</c>), both in HKLM, or per user and unmanaged in the account's own hive
    /// (<c>owner</c>), which <see cref="ScriptedSourceListRegistry.UserValues"/> spells from
    /// <c>HKEY_USERS</c>.
    /// </summary>
    private const string PublishedUnder =
        @"^(?:SOFTWARE\\(?:Classes\\Installer|Microsoft\\Windows\\CurrentVersion\\Installer\\Managed\\(?<sid>S-[0-9-]+)\\Installer)"
        + @"|HKEY_USERS\\(?<owner>S-[0-9-]+)\\Software\\Microsoft\\Installer)";

    /// <summary>
    /// A <c>SourceList</c> key, or its <c>Net</c>, <c>URL</c> or <c>Media</c> key, per
    /// machine, per user and managed, or per user and unmanaged.
    /// </summary>
    private static readonly Regex SourceListKey = new(
        PublishedUnder
        + @"\\(?<kind>Products|Patches)\\(?<packed>[0-9A-F]{32})\\SourceList(?:\\(?<key>Net|URL|Media))?$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// The key a product is published under, per machine, per user and managed, or per user
    /// and unmanaged, which holds its <c>PackageCode</c>.
    /// </summary>
    private static readonly Regex ProductKey = new(
        PublishedUnder + @"\\Products\\(?<packed>[0-9A-F]{32})$",
        RegexOptions.CultureInvariant);

    /// <summary>The account and context a key <see cref="PublishedUnder"/> belongs to.</summary>
    private static (string? Sid, MsiInstallContext Context) PublishedFor(Match key) =>
        key.Groups["owner"].Success ? (key.Groups["owner"].Value, MsiInstallContext.UserUnmanaged)
        : key.Groups["sid"].Success ? (key.Groups["sid"].Value, MsiInstallContext.UserManaged)
        : (null, MsiInstallContext.Machine);

    /// <summary>
    /// The per-user context an account's <c>InstallProperties</c> key under <c>UserData</c>
    /// belongs to, which the key's path does not say: per user and unmanaged where the product
    /// is installed for <paramref name="sid"/> in that context, or a test scripted its cached
    /// package or its InstallSource there, and per user and managed otherwise.
    /// </summary>
    private MsiInstallContext PerUserContextOf(string productCode, string sid)
    {
        var unmanaged = (productCode, (string?)sid, MsiInstallContext.UserUnmanaged);
        return (_instances.TryGetValue(productCode, out var listed)
                && listed.Any(i => i.Context == MsiInstallContext.UserUnmanaged
                    && string.Equals(i.Sid, sid, StringComparison.OrdinalIgnoreCase)))
            || _localPackages.ContainsKey(unmanaged)
            || _installSources.ContainsKey(unmanaged)
                ? MsiInstallContext.UserUnmanaged
                : MsiInstallContext.UserManaged;
    }

    /// <summary>
    /// An installation's <c>InstallProperties</c> key, per machine under <c>S-1-5-18</c>
    /// or per user under the account (<see cref="PerUserContextOf"/>).
    /// </summary>
    private static readonly Regex InstallPropertiesKey = new(
        @"^SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\(?<sid>S-[0-9-]+)"
        + @"\\Products\\(?<packed>[0-9A-F]{32})\\InstallProperties$",
        RegexOptions.CultureInvariant);

    /// <summary>
    /// What the registry key at <paramref name="path"/> holds for the list this API was
    /// scripted with, as Windows holds it: the package name as a REG_SZ; the source used
    /// last as a REG_EXPAND_SZ holding its type, the index 1 and its text, each followed
    /// by a ';' but the last; each network entry as a REG_EXPAND_SZ named by its number
    /// from 1, and each URL entry the same way, a key with none being absent; and a
    /// <c>Media</c> key holding the REG_SZ "1" where the list holds a media disk
    /// (<see cref="HasAMediaDisk"/>) and the media package path where there is one, a key
    /// with neither being absent. An installation's <c>InstallProperties</c> key holds its InstallSource as a
    /// REG_SZ where it has one, and the cached package it records as a REG_SZ named
    /// <c>LocalPackage</c> where it records one. A product's key holds the package code its
    /// record answers, packed, as a REG_SZ named <c>PackageCode</c> where the record answers
    /// a GUID, and nothing otherwise. A path that names no scripted list, or a product key
    /// whose package code no test scripted, throws.
    /// </summary>
    /// <summary>
    /// An installation's <c>Patches</c> key under <c>UserData</c>, as its own patch enumeration was
    /// scripted (<see cref="InstallationsPatchesAnswer"/>): there with no subkey where the enumeration
    /// ends at once, as Windows keeps it for a program with no patch, and with one subkey where it
    /// answers a patch. Any other path, or an installation whose patches no test scripted, throws.
    /// </summary>
    internal RegistrySubKeys PatchesKeyMirrored(string path)
    {
        var key = PatchesKey.Match(path);
        if (!key.Success)
            throw new InvalidOperationException($"the fake registry was asked for the subkeys of {path}");

        var account = key.Groups["sid"].Value;
        var code = UnpackedForTheFake(key.Groups["packed"].Value);
        var (sid, context) = account == "S-1-5-18"
            ? ((string?)null, MsiInstallContext.Machine)
            : (account, PerUserContextOf(code, account));
        if (!_installationsPatches.TryGetValue((code, sid, context), out var answers))
            throw new InvalidOperationException($"the fake registry was asked for {path}, whose patches no test scripted");

        return answers.Peek() switch
        {
            MsiError.NoMoreItems => new RegistrySubKeys(RegistryKeyPresence.Present, []),
            MsiError.Success => new RegistrySubKeys(RegistryKeyPresence.Present, ["F1E2D3C4B5A6978812345678ABCDEF01"]),
            _ => throw new InvalidOperationException($"the fake registry was asked for {path}, whose patches read as an error"),
        };
    }

    /// <summary>An installation's <c>Patches</c> key under <c>UserData</c>.</summary>
    private static readonly Regex PatchesKey = new(
        @"^SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Installer\\UserData\\(?<sid>S-[0-9-]+)"
        + @"\\Products\\(?<packed>[0-9A-F]{32})\\Patches$",
        RegexOptions.CultureInvariant);

    internal RegistryKeyValues MirroredKey(string path)
    {
        var product = ProductKey.Match(path);
        if (product.Success)
        {
            var (productSid, productContext) = PublishedFor(product);
            // A product code is one code however it is spelt, so the key found for it is matched
            // without regard to case, as Windows matches it.
            var productCode = UnpackedForTheFake(product.Groups["packed"].Value);
            var scriptedKey = _packageCodes.Keys.Cast<(string ProductCode, string? Sid, MsiInstallContext Context)?>()
                .FirstOrDefault(key => key!.Value.Sid == productSid && key.Value.Context == productContext
                    && string.Equals(key.Value.ProductCode, productCode, StringComparison.OrdinalIgnoreCase));
            if (scriptedKey is not { } found)
                throw new InvalidOperationException(
                    $"the fake registry was asked for {path}, whose package code no test scripted");
            var scripted = _packageCodes[found];

            var recorded = scripted.Error == MsiError.Success && Guid.TryParseExact(scripted.Value, "B", out _)
                ? scripted.Value
                : null;

            var held = new List<RegistryValue>();
            if (recorded is not null)
                held.Add(new RegistryValue(MsiInstallProperty.PackageCode, RegistryValueKind.String, PackedForTheFake(recorded)));
            if (_transforms.TryGetValue(found, out var transforms) && transforms.Error == MsiError.Success
                && transforms.Value.Length > 0)
                held.Add(new RegistryValue(MsiInstallProperty.Transforms, RegistryValueKind.String, transforms.Value));
            return new RegistryKeyValues(RegistryKeyPresence.Present, held);
        }

        var properties = InstallPropertiesKey.Match(path);
        if (properties.Success)
        {
            var account = properties.Groups["sid"].Value;
            var installedCode = UnpackedForTheFake(properties.Groups["packed"].Value);
            var (installSid, installContext) = account == "S-1-5-18"
                ? ((string?)null, MsiInstallContext.Machine)
                : (account, PerUserContextOf(installedCode, account));
            var values = new List<RegistryValue>();
            if (_localPackages.TryGetValue((installedCode, installSid, installContext), out var localPackage)
                && localPackage.Error == MsiError.Success && localPackage.Value.Length > 0)
                values.Add(new RegistryValue(MsiInstallProperty.LocalPackage, RegistryValueKind.String, localPackage.Value));

            var installSource = InstallSourceFor(installedCode, installSid, installContext);
            if (installSource.Error == MsiError.Success && installSource.Value.Length > 0)
                values.Add(new RegistryValue(MsiInstallProperty.InstallSource, RegistryValueKind.String, installSource.Value));

            return new RegistryKeyValues(RegistryKeyPresence.Present, values);
        }

        var match = SourceListKey.Match(path);
        if (!match.Success)
            throw new InvalidOperationException(
                $"the fake registry was asked for {path}, which is neither a source-list key nor an InstallProperties key");

        var isPatch = match.Groups["kind"].Value == "Patches";
        var (sid, context) = PublishedFor(match);
        var code = UnpackedForTheFake(match.Groups["packed"].Value);

        if (!(isPatch ? _patchSources : _sources).TryGetValue((code, sid, context), out var list))
        {
            // S-1-5-18 has no per-user installation of a code installed per machine unless a test
            // scripts one, so its own per-user list, which the check reads for every such code, is
            // not there. For any other code an unscripted list still throws.
            if (!isPatch && sid == DirectoryGuard.SystemSid && !match.Groups["key"].Success
                && _localPackages.Keys.Any(key => key.Context == MsiInstallContext.Machine && key.Sid is null
                    && string.Equals(key.ProductCode, code, StringComparison.OrdinalIgnoreCase)))
                return new RegistryKeyValues(RegistryKeyPresence.Absent);

            throw new InvalidOperationException(
                $"the fake registry was asked for {path}, whose list no test scripted");
        }

        switch (match.Groups["key"].Value)
        {
            case "Net":
                return Numbered(list.Folders);
            case "URL":
                return Numbered((isPatch ? _patchUrlSources : _urlSources).TryGetValue((code, sid, context), out var urls)
                    ? urls.Folders
                    : Array.Empty<string>());
            case "Media":
            {
                if (isPatch) return new RegistryKeyValues(RegistryKeyPresence.Absent, null);
                var packagePath = ListPropertyOf(code, isPatch, sid, context, MsiInstallProperty.MediaPackagePath);
                var hasPath = packagePath.Error == MsiError.Success && packagePath.Value.Length > 0;
                var hasDisk = HasAMediaDisk(code, sid, context);
                if (!hasPath && !hasDisk) return new RegistryKeyValues(RegistryKeyPresence.Absent, null);
                var media = new List<RegistryValue>();
                if (hasDisk) media.Add(new RegistryValue("1", RegistryValueKind.String, ";"));
                if (hasPath) media.Add(new RegistryValue("MediaPackage", RegistryValueKind.String, packagePath.Value));
                return new RegistryKeyValues(RegistryKeyPresence.Present, media);
            }
            default:
            {
                var values = new List<RegistryValue>();
                if ((isPatch ? _patchPackageNames : _packageNames).TryGetValue((code, sid, context), out var name)
                    && name.Error == MsiError.Success)
                    values.Add(new RegistryValue(MsiInstallProperty.PackageName, RegistryValueKind.String, name.Value));

                var source = ListPropertyOf(code, isPatch, sid, context, MsiInstallProperty.LastUsedSource);
                var type = ListPropertyOf(code, isPatch, sid, context, MsiInstallProperty.LastUsedType);
                if (source.Error == MsiError.Success && type.Error == MsiError.Success && source.Value.Length > 0)
                    values.Add(new RegistryValue(MsiInstallProperty.LastUsedSource, RegistryValueKind.ExpandString,
                        $"{type.Value};1;{source.Value}"));
                return new RegistryKeyValues(RegistryKeyPresence.Present, values);
            }
        }
    }

    private static RegistryKeyValues Numbered(string[] entries) =>
        entries.Length == 0
            ? new RegistryKeyValues(RegistryKeyPresence.Absent)
            : new RegistryKeyValues(RegistryKeyPresence.Present,
                entries.Select((entry, i) => new RegistryValue(
                        (i + 1).ToString(CultureInfo.InvariantCulture), RegistryValueKind.ExpandString, entry))
                    .ToArray());

    /// <summary>
    /// A packed code turned back into its braced GUID through the GUID's bytes: each pair
    /// of characters is one byte in the GUID's own byte order, written low digit first.
    /// Worked out apart from the production code's field-by-field form, so the two are
    /// not one mistake made twice.
    /// </summary>
    private static string UnpackedForTheFake(string packed)
    {
        var bytes = new byte[16];
        for (var i = 0; i < 16; i++)
            bytes[i] = byte.Parse(string.Concat(packed[2 * i + 1], packed[2 * i]),
                NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return new Guid(bytes).ToString("B").ToUpperInvariant();
    }

    /// <summary>
    /// A braced code in the packed form, the inverse of <see cref="UnpackedForTheFake"/>: each
    /// of the GUID's bytes in its own byte order, written low digit first.
    /// </summary>
    internal static string PackedForTheFake(string code) =>
        string.Concat(Guid.ParseExact(code, "B").ToByteArray().Select(b =>
        {
            var hex = b.ToString("X2", CultureInfo.InvariantCulture);
            return string.Concat(hex[1], hex[0]);
        }));

    /// <summary>ERROR_INVALID_PARAMETER, which a source-list call out of sequence answers.</summary>
    internal const uint InvalidParameter = 87;

    /// <summary>
    /// Where the source-list walk stands between calls: besides 0, the one index the
    /// next call may ask for.
    /// </summary>
    private uint _sourcePosition;

    /// <summary>
    /// Answers a network or a URL source list the way Windows does, one entry per index
    /// and <see cref="MsiError.NoMoreItems"/> past the last: a product's when the options
    /// say the code is a product code, and a patch's when they say it is a patch code.
    /// Each kind is looked up only among what was scripted for that kind, so a product
    /// code asked about as a patch, or a patch code as a product, throws. Only a network
    /// walk is recorded in <see cref="SourceListWalks"/> or
    /// <see cref="PatchSourceListWalks"/>.
    ///
    /// IT KEEPS THE POSITION OF THE WALK BETWEEN CALLS. A call at index 0 starts the
    /// walk again, a call at the position is answered, and a call at any other index
    /// answers ERROR_INVALID_PARAMETER. A success moves the position on by one, a call
    /// with a null buffer included. A buffer too small for the entry and its terminator
    /// answers <see cref="MsiError.MoreData"/> with the entry's length and leaves the
    /// position where it was.
    ///
    /// AN UNSCRIPTED INSTALLATION THROWS. An empty list is an answer that lets a file
    /// through, so a fake giving one by default would let a test assert an offer
    /// nothing established.
    /// </summary>
    public uint EnumSources(string productCodeOrPatchCode, string? userSid, MsiInstallContext context, uint options,
        uint index, char[]? source, ref uint sourceLength)
    {
        var (table, kind) = options switch
        {
            MsiSourceListOptions.Product | MsiSourceListOptions.Network => (_sources, "product"),
            MsiSourceListOptions.Patch | MsiSourceListOptions.Network => (_patchSources, "patch"),
            MsiSourceListOptions.Product | MsiSourceListOptions.Url => (_urlSources, "product URL"),
            MsiSourceListOptions.Patch | MsiSourceListOptions.Url => (_patchUrlSources, "patch URL"),
            _ => throw new InvalidOperationException(
                "the declared-product check reads a product's or a patch's network and URL sources, "
                + $"and was asked with options {options}"),
        };

        if (!table.TryGetValue((productCodeOrPatchCode, userSid, context), out var scripted))
            throw new InvalidOperationException(
                $"the fake was asked for the sources of {kind} {productCodeOrPatchCode} "
                + $"for {userSid ?? "the machine"} in {context}, which no test scripted");

        if (index == 0)
        {
            _sourcePosition = 0;
            if (source is not null && kind == "product")
                SourceListWalks.Add((productCodeOrPatchCode, userSid, context));
            else if (source is not null && kind == "patch")
                PatchSourceListWalks.Add((productCodeOrPatchCode, userSid, context));
        }
        else if (index != _sourcePosition)
        {
            return InvalidParameter;
        }

        if (index == 0 && source is not null && kind == "product URL") UrlSourceListWalks++;
        if (_passingSourceErrors.TryGetValue((kind, productCodeOrPatchCode, userSid, context, index), out var passing)
            && passing.Calls > 0)
        {
            _passingSourceErrors[(kind, productCodeOrPatchCode, userSid, context, index)] = (passing.Error, passing.Calls - 1);
            return passing.Error;
        }

        if (scripted.Error != MsiError.Success) return scripted.Error;
        if (index == scripted.FailingIndex) return scripted.FailingError;
        if (!scripted.Endless && index >= scripted.Folders.Length) return MsiError.NoMoreItems;

        var folder = scripted.Folders[scripted.Endless ? 0 : (int)index];
        if (source is not null)
        {
            if (sourceLength <= (uint)folder.Length)
            {
                sourceLength = (uint)folder.Length;
                return MsiError.MoreData;
            }

            folder.CopyTo(0, source, 0, folder.Length);
            source[folder.Length] = '\0';
        }

        sourceLength = (uint)folder.Length;
        _sourcePosition = index + 1;
        return MsiError.Success;
    }

    /// <summary>
    /// Answers the source-list properties the check reads, with the real API's two-call
    /// shape: PackageName for a patch, and for a product as scripted with
    /// <see cref="SourceListPackageNameAnswers"/> or else as <see cref="GetProductInfo"/>
    /// answers it; and for either kind the three <see cref="ListProperty"/> names. Anything
    /// else throws.
    ///
    /// AN UNSCRIPTED PATCH OR LIST THROWS. A package name naming no file at any source is
    /// an answer that lets a patch copy through, so a fake inventing one would let a test
    /// assert an offer nothing established. A product whose package name nothing scripted
    /// answers ERROR_UNKNOWN_PRODUCT, which keeps the file.
    /// </summary>
    public uint GetSourceListInfo(string productCodeOrPatchCode, string? userSid, MsiInstallContext context,
        uint options, string property, char[]? value, ref uint valueLength)
    {
        var isPatch = options switch
        {
            MsiSourceListOptions.Patch => true,
            MsiSourceListOptions.Product => false,
            _ => throw new InvalidOperationException(
                $"the declared-product check reads a source-list property with a product or a patch code, "
                + $"and was asked with options {options}"),
        };

        // A passing error answers before any scripted answer is taken, so it uses none up.
        if (property == MsiInstallProperty.PackageName && !isPatch
            && PassingErrorAt("source list", productCodeOrPatchCode, null, userSid, context, property, value,
                out var passingName))
        {
            SourceListPackageNameReads.Add((productCodeOrPatchCode, userSid, context));
            return passingName;
        }

        (uint Error, string Value) scripted;
        if (property == MsiInstallProperty.PackageName && !isPatch)
        {
            var key = (productCodeOrPatchCode, userSid, context);
            if (value is null) SourceListPackageNameReads.Add(key);
            scripted = _sourceListPackageNameTurns.TryGetValue(key, out var turns)
                    ? (turns.Count > 1 ? turns.Dequeue() : turns.Peek(), string.Empty)
                : _sourceListPackageNames.TryGetValue(key, out var error) ? (error, string.Empty)
                : _packageNames.TryGetValue(key, out var name) ? name
                : (MsiError.UnknownProduct, string.Empty);
        }
        else if (property == MsiInstallProperty.PackageName)
        {
            if (!_patchPackageNames.TryGetValue((productCodeOrPatchCode, userSid, context), out scripted))
                throw new InvalidOperationException(
                    $"the fake was asked for the PackageName patch {productCodeOrPatchCode} has "
                    + $"for {userSid ?? "the machine"} in {context}, which no test scripted");

            if (value is null) PatchPackageNameReads.Add((productCodeOrPatchCode, userSid, context));
        }
        else if (property is MsiInstallProperty.LastUsedSource or MsiInstallProperty.LastUsedType
                 or MsiInstallProperty.MediaPackagePath)
        {
            scripted = ListPropertyOf(productCodeOrPatchCode, isPatch, userSid, context, property);
        }
        else
        {
            throw new InvalidOperationException(
                $"the declared-product check reads no source-list property {property}");
        }

        if (PassingErrorAt(isPatch ? "patch source list" : "source list", productCodeOrPatchCode, null, userSid,
                context, property, value, out var passing))
            return passing;
        if (scripted.Error != MsiError.Success) return scripted.Error;

        if (value is not null)
            for (var i = 0; i < scripted.Value.Length && i < value.Length; i++) value[i] = scripted.Value[i];
        valueLength = (uint)scripted.Value.Length;
        return MsiError.Success;
    }

    private readonly Dictionary<(string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _patchStates = new();

    private readonly Dictionary<(string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context), (uint Error, string Value)>
        _patchPackages = new();

    /// <summary>Every patch State read this API answered, in order.</summary>
    public List<(string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context)> PatchStateReads { get; } = new();

    /// <summary>Every patch LocalPackage read this API answered, in order.</summary>
    public List<(string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context)> PatchPackageReads { get; } = new();

    /// <summary>
    /// The State a patch has against one installation of a product: a value where the
    /// patch is registered against it.
    /// </summary>
    public void PatchState(string patchCode, string productCode, string? sid, MsiInstallContext context, string state) =>
        _patchStates[(patchCode, productCode, sid, context)] = (MsiError.Success, state);

    /// <summary>
    /// What reading a patch's State against one installation returns instead of a value.
    /// <see cref="MsiError.UnknownPatch"/> is the answer for an installation the patch is
    /// not registered against.
    /// </summary>
    public void PatchStateAnswers(string patchCode, string productCode, string? sid, MsiInstallContext context, uint error) =>
        _patchStates[(patchCode, productCode, sid, context)] = (error, string.Empty);

    /// <summary>
    /// The LocalPackage value one registration of a patch records. An empty value is a
    /// registration that names no cached copy.
    /// </summary>
    public void RecordsPatchPackage(string patchCode, string productCode, string? sid, MsiInstallContext context,
        string localPackage) =>
        _patchPackages[(patchCode, productCode, sid, context)] = (MsiError.Success, localPackage);

    /// <summary>What reading one registration's LocalPackage returns instead of a value.</summary>
    public void PatchPackageReadAnswers(string patchCode, string productCode, string? sid, MsiInstallContext context,
        uint error) =>
        _patchPackages[(patchCode, productCode, sid, context)] = (error, string.Empty);

    /// <summary>
    /// Answers State and LocalPackage, the two patch properties the check reads, with the
    /// real API's two-call shape: a null buffer is answered with the length, a buffer
    /// with the value.
    ///
    /// AN UNSCRIPTED PAIRING THROWS. "The patch is not registered against this product"
    /// is an answer that lets a patch copy through, and a recorded copy that is present
    /// and is another file is the other, so a fake inventing either would let a test
    /// assert an offer nothing established.
    /// </summary>
    public uint GetPatchInfo(string patchCode, string productCode, string? userSid, MsiInstallContext context,
        string property, char[]? value, ref uint valueLength)
    {
        var (table, reads) = property switch
        {
            MsiInstallProperty.State => (_patchStates, PatchStateReads),
            MsiInstallProperty.LocalPackage => (_patchPackages, PatchPackageReads),
            _ => throw new InvalidOperationException(
                $"the declared-product check reads a patch's State and LocalPackage, and was asked for {property}"),
        };

        if (!table.TryGetValue((patchCode, productCode, userSid, context), out var scripted))
            throw new InvalidOperationException(
                $"the fake was asked for the {property} patch {patchCode} records against {productCode} "
                + $"for {userSid ?? "the machine"} in {context}, which no test scripted");

        if (value is null) reads.Add((patchCode, productCode, userSid, context));
        if (PassingErrorAt("patch", patchCode, productCode, userSid, context, property, value, out var passing))
            return passing;
        if (scripted.Error != MsiError.Success) return scripted.Error;

        if (value is not null)
            for (var i = 0; i < scripted.Value.Length && i < value.Length; i++) value[i] = scripted.Value[i];
        valueLength = (uint)scripted.Value.Length;
        return MsiError.Success;
    }
}

/// <summary>
/// A scripted <see cref="IFileIdentityReader"/>, standing in for the volume and file
/// ID a path opens.
///
/// AN UNSCRIPTED PATH THROWS. "A different file from the candidate" is the answer
/// that lets a file through, and a fake handing out fresh identities by default would
/// make every recorded package look like another file.
///
/// ONE FOLDER ANSWERS AS A VOLUME DOES. A package name compared by name is opened beside
/// each candidate, so a path directly in the Installer folder that no test scripted names
/// nothing, and <see cref="Opens"/> makes a name reach a file there.
/// </summary>
internal sealed class ScriptedFileIdentities : IFileIdentityReader
{
    private const string CandidatesFolder = @"C:\Windows\Installer\";

    private readonly Dictionary<string, (FileIdentityRead Outcome, FileIdentity Identity)> _byPath =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Every path this reader was asked about, in order.</summary>
    public List<string> Reads { get; } = new();

    /// <summary>
    /// The path opens as the file numbered <paramref name="fileId"/>. Two paths given
    /// the same number are one file under two spellings.
    /// </summary>
    public void Opens(string path, ulong fileId) =>
        _byPath[path] = (FileIdentityRead.Read, new FileIdentity(1, fileId, 0));

    public void Answers(string path, FileIdentityRead outcome) => _byPath[path] = (outcome, default);

    private readonly Dictionary<string, VolumeName> _volumes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Every path this reader was asked the volume of, in order.</summary>
    public List<string> VolumeReads { get; } = new();

    /// <summary>The path is on the volume <paramref name="volume"/> names.</summary>
    public void OnVolume(string path, VolumeName volume) => _volumes[path] = volume;

    /// <summary>
    /// <see cref="ReadOutcome"/>, with the scripted volume where the path gives no file id, as
    /// <see cref="VolumeOf"/> answers it and counted among its reads.
    /// </summary>
    public FileIdentityRead ReadOutcomeWithVolume(string path, out FileIdentity identity, out VolumeName? volume)
    {
        var outcome = ReadOutcome(path, out identity);
        volume = outcome == FileIdentityRead.IdentityUnavailable ? VolumeOf(path) : null;
        return outcome;
    }

    /// <summary>The scripted volume, or null, which names none, for a path no test scripted one for.</summary>
    public VolumeName? VolumeOf(string path)
    {
        VolumeReads.Add(path);
        return _volumes.TryGetValue(path, out var volume) ? volume : null;
    }

    public FileIdentityRead ReadOutcome(string path, out FileIdentity identity)
    {
        Reads.Add(path);
        if (!_byPath.TryGetValue(path, out var scripted))
        {
            if (path.StartsWith(CandidatesFolder, StringComparison.OrdinalIgnoreCase)
                && path.IndexOf('\\', CandidatesFolder.Length) < 0)
            {
                identity = default;
                return FileIdentityRead.NamesNothing;
            }

            throw new InvalidOperationException(
                $"the fake identity reader was asked about {path}, which no test scripted");
        }

        identity = scripted.Identity;
        return scripted.Outcome;
    }
}

/// <summary>
/// A <see cref="ScriptedFileIdentities"/> whose answer for the paths a test holds comes only
/// once the test releases it or the hold runs out, standing in for a source folder on a
/// server that is slow to answer. Disposing it releases every read still held, and a read
/// released after its test has finished answers into a fixture nothing reads any more.
/// </summary>
internal sealed class HeldFileIdentities(ScriptedFileIdentities answers) : IFileIdentityReader, IDisposable
{
    private readonly ConcurrentDictionary<string, TimeSpan> _holds = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, Action> _onStart = new(StringComparer.OrdinalIgnoreCase);
    private readonly ManualResetEventSlim _released = new();
    private (SteppedClock Clock, TimeSpan Each)? _onTheClock;

    /// <summary>Every path a read was started for, held or not, in order.</summary>
    public ConcurrentQueue<string> Calls { get; } = new();

    /// <summary>Every held path a read was started for, in order.</summary>
    public ConcurrentQueue<string> Started { get; } = new();

    /// <summary>A read of <paramref name="path"/> answers after <paramref name="hold"/>, or on release.</summary>
    public void Holds(string path, TimeSpan hold) => _holds[path] = hold;

    /// <summary>Every held read moves <paramref name="clock"/> on by <paramref name="each"/> as it starts.</summary>
    public void TakesOnTheClock(SteppedClock clock, TimeSpan each) => _onTheClock = (clock, each);

    /// <summary>A read of <paramref name="path"/> runs <paramref name="action"/> as it starts, on the read's own thread.</summary>
    public void OnStart(string path, Action action) => _onStart[path] = action;

    public FileIdentityRead ReadOutcome(string path, out FileIdentity identity)
    {
        Calls.Enqueue(path);
        if (_onStart.TryGetValue(path, out var onStart)) onStart();
        if (_holds.TryGetValue(path, out var hold))
        {
            Started.Enqueue(path);
            if (_onTheClock is { } onTheClock) onTheClock.Clock.Advance(onTheClock.Each);
            _released.Wait(hold);
        }

        return answers.ReadOutcome(path, out identity);
    }

    public VolumeName? VolumeOf(string path) => answers.VolumeOf(path);

    public FileIdentityRead ReadOutcomeWithVolume(string path, out FileIdentity identity, out VolumeName? volume)
    {
        var outcome = ReadOutcome(path, out identity);
        volume = outcome == FileIdentityRead.IdentityUnavailable ? answers.VolumeOf(path) : null;
        return outcome;
    }

    public void Dispose() => _released.Set();
}

/// <summary>
/// A clock that stands still until a test moves it on, for a check that reads how long a
/// read took off <see cref="DeclaredProductCheck.Clock"/>.
/// </summary>
internal sealed class SteppedClock : TimeProvider
{
    private long _ticks;

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => Interlocked.Read(ref _ticks);

    /// <summary>Moves the clock on by <paramref name="by"/>.</summary>
    public void Advance(TimeSpan by) => Interlocked.Add(ref _ticks, by.Ticks);
}

/// <summary>
/// A scripted <see cref="IRegistryReader"/> for the keys holding source lists and each
/// installation's InstallSource. By default each key holds what the
/// <see cref="ScriptedMsiProducts"/> it belongs to was scripted with, so the registry and
/// the API agree (<see cref="ScriptedMsiProducts.MirroredKey"/>).
/// A key a test scripts here answers as scripted instead, which is how a test makes the
/// two disagree. The scripted keys are matched by their exact spelling, so a test
/// scripting one also pins the path the check reads.
///
/// A PATH NAMING NO SCRIPTED LIST THROWS, and so does every read other than a key's
/// values and the four symbolic link settings, which are not there unless a test scripts
/// them (<see cref="HoldsLinkSetting"/>).
/// </summary>
internal sealed class ScriptedSourceListRegistry : IRegistryReader
{
    private readonly ScriptedMsiProducts _msi;
    private readonly Dictionary<string, RegistryKeyValues> _keys = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Key, string Value), RegistryDwordRead> _linkSettings = new();
    private readonly Dictionary<string, RegistryKeyPresence> _hives = new(StringComparer.Ordinal);

    /// <summary>The hive of account <paramref name="sid"/> answers <paramref name="presence"/>.</summary>
    public void HiveIs(string sid, RegistryKeyPresence presence) => _hives[sid] = presence;

    /// <inheritdoc />
    public RegistryKeyPresence UserHivePresence(string sid) =>
        _hives.TryGetValue(sid, out var presence)
            ? presence
            : throw new InvalidOperationException($"A hive this test did not script was read: {sid}");

    /// <summary>This PC's own symbolic link settings.</summary>
    public const string LinkSettingsKey = @"SYSTEM\CurrentControlSet\Control\FileSystem";

    /// <summary>The policy's symbolic link settings.</summary>
    public const string LinkPolicyKey = @"SOFTWARE\Policies\Microsoft\Windows\Filesystems\NTFS";

    /// <summary>The setting that turns on following a link on a network path to this PC.</summary>
    public const string RemoteToLocal = "SymlinkRemoteToLocalEvaluation";

    /// <summary>The setting that turns on following a link on a network path to another network path.</summary>
    public const string RemoteToRemote = "SymlinkRemoteToRemoteEvaluation";

    /// <summary>Every symbolic link setting this reader was asked for, in order.</summary>
    public List<(string Key, string Value)> LinkSettingReads { get; } = new();

    /// <summary>One of the four symbolic link settings reads as <paramref name="read"/>.</summary>
    public void HoldsLinkSetting(string keyPath, string valueName, RegistryDwordRead read) =>
        _linkSettings[(keyPath, valueName)] = read;

    /// <summary>
    /// A registry over <paramref name="msi"/>'s scripted records, in which the hive of
    /// <c>S-1-5-18</c> is loaded, as it is on every running Windows; a test can script it otherwise
    /// (<see cref="HiveIs"/>).
    /// </summary>
    internal ScriptedSourceListRegistry(ScriptedMsiProducts msi)
    {
        _msi = msi;
        _hives[DirectoryGuard.SystemSid] = RegistryKeyPresence.Present;
    }

    /// <summary>Every key path this reader was asked for, in order, spelled as asked.</summary>
    public List<string> Reads { get; } = new();

    /// <summary>The key is there and holds these values.</summary>
    public void Holds(string keyPath, params RegistryValue[] values) =>
        _keys[keyPath] = new RegistryKeyValues(RegistryKeyPresence.Present, values);

    /// <summary>The key is not there, or will not read.</summary>
    public void Answers(string keyPath, RegistryKeyPresence presence) =>
        _keys[keyPath] = new RegistryKeyValues(presence);

    public RegistryKeyValues LocalMachineValues(string keyPath, CancellationToken cancellationToken)
    {
        Read(keyPath, cancellationToken);
        return _keys.TryGetValue(keyPath, out var scripted) ? scripted : _msi.MirroredKey(keyPath);
    }

    /// <summary>
    /// Records one read of <paramref name="keyPath"/>, and where it is the read
    /// <see cref="CancelsAtRead"/> names, cancels and throws as a read the cancel ends does.
    /// </summary>
    private void Read(string keyPath, CancellationToken cancellationToken)
    {
        Reads.Add(keyPath);
        if (_tracksCallers) Callers.Add(CheckMethodReading());
        if (Reads.Count - 1 == _cancelAt)
        {
            // As RegistryNames' pause answers a cancel: through the token the read was given.
            _cancel!.Cancel();
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
            }
            catch (OperationCanceledException ex)
            {
                Thrown = ex;
                throw;
            }
            throw new InvalidOperationException($"The read of {keyPath} was not given the scan's token.");
        }
    }

    private int _cancelAt = -1;
    private CancellationTokenSource? _cancel;
    private bool _tracksCallers;

    /// <summary>
    /// The read numbered <paramref name="read"/>, counted from nought in <see cref="Reads"/>,
    /// cancels <paramref name="source"/> and then throws as a key read the cancel ends does,
    /// keeping what it threw in <see cref="Thrown"/>. Callers are tracked from here on.
    /// </summary>
    public void CancelsAtRead(int read, CancellationTokenSource source)
    {
        (_cancelAt, _cancel) = (read, source);
        TracksCallers();
    }

    /// <summary>The exception the read <see cref="CancelsAtRead"/> names threw, once it has.</summary>
    public OperationCanceledException? Thrown { get; private set; }

    /// <summary>Records the reading method of every read from here on, in <see cref="Callers"/>.</summary>
    public void TracksCallers() => _tracksCallers = true;

    /// <summary>
    /// For each read in <see cref="Reads"/> made while callers are tracked, the name of the
    /// DeclaredProductCheck method that made it.
    /// </summary>
    public List<string> Callers { get; } = new();

    private static string CheckMethodReading()
    {
        foreach (var frame in new System.Diagnostics.StackTrace().GetFrames() ?? [])
        {
            var method = frame.GetMethod();
            for (var type = method?.DeclaringType; type is not null; type = type.DeclaringType)
                if (type == typeof(DeclaredProductCheck)) return method!.Name;
        }
        return "(not the check)";
    }

    /// <summary>
    /// A key in an account's own hive, spelled from <c>HKEY_USERS</c> (<see cref="InHive"/>) in
    /// <see cref="Reads"/>, in a scripted key's path and in the path mirrored.
    /// </summary>
    public RegistryKeyValues UserValues(string sid, string keyPath, CancellationToken cancellationToken) =>
        LocalMachineValues(InHive(sid, keyPath), cancellationToken);

    /// <summary>The spelling of <paramref name="keyPath"/> in the hive of <paramref name="sid"/>.</summary>
    public static string InHive(string sid, string keyPath) => $@"HKEY_USERS\{sid}\{keyPath}";

    public RegistryKeyPresence LocalMachineKeyPresence(string relativePath) =>
        throw new InvalidOperationException($"the declared-product check reads values, and was asked whether {relativePath} is there");

    private readonly Dictionary<string, RegistrySubKeys> _subKeys = new(StringComparer.Ordinal);

    /// <summary>The key's subkeys read as <paramref name="subKeys"/>.</summary>
    public void HoldsSubKeys(string keyPath, RegistrySubKeys subKeys) => _subKeys[keyPath] = subKeys;

    /// <summary>
    /// The subkeys of a key a test scripted (<see cref="HoldsSubKeys"/>), and otherwise of an
    /// installation's <c>Patches</c> key as its own patch enumeration was scripted
    /// (<see cref="ScriptedMsiProducts.PatchesKeyMirrored"/>). Recorded in <see cref="Reads"/>.
    /// </summary>
    public RegistrySubKeys LocalMachineSubKeys(string keyPath, CancellationToken cancellationToken)
    {
        Read(keyPath, cancellationToken);
        return _subKeys.TryGetValue(keyPath, out var scripted) ? scripted : _msi.PatchesKeyMirrored(keyPath);
    }

    public RegistryMultiStringRead LocalMachineMultiStringValue(string keyPath, string valueName) =>
        throw new InvalidOperationException($"the declared-product check reads no string array, and was asked for {keyPath} {valueName}");

    public RegistryDwordRead LocalMachineDwordValue(string keyPath, string valueName)
    {
        if (keyPath is not (LinkSettingsKey or LinkPolicyKey) || valueName is not (RemoteToLocal or RemoteToRemote))
            throw new InvalidOperationException(
                $"the declared-product check reads no number but the symbolic link settings, and was asked for {keyPath} {valueName}");

        LinkSettingReads.Add((keyPath, valueName));
        return _linkSettings.TryGetValue((keyPath, valueName), out var scripted)
            ? scripted
            : new RegistryDwordRead(RegistryDwordState.Absent);
    }
}
