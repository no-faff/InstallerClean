using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;
using Microsoft.Win32;
using Xunit;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The last step of <see cref="DeclaredProductCheck.Screen"/>: a file the check would let
/// through, put to the product keys no installation accounts for.
///
/// EVERY FIXTURE SETS UP THE REAL SHAPE. The key is handed in, the keyed walk answers
/// ERROR_NO_MORE_ITEMS for its code, and every registry read the check makes is scripted,
/// so the outcome rests on what the key holds and not on a default of the fake.
/// </summary>
public class DeclaredProductCheckUnlistedKeyTests
{
    private const string System = "S-1-5-18";
    private const string User = "S-1-5-21-9-9-9-1001";
    private const string KeyCode = "{11111111-1111-1111-1111-111111111111}";
    private const string OtherCode = "{22222222-2222-2222-2222-222222222222}";
    private const string ThirdCode = "{33333333-3333-3333-3333-333333333333}";
    private const string PatchCode = "{44444444-4444-4444-4444-444444444444}";
    private const string Folder = @"C:\Windows\Installer\";
    private const string First = @"C:\Windows\Installer\a.msi";
    private const string Second = @"C:\Windows\Installer\c.msi";
    private const string Cached = @"C:\Windows\Installer\b.msi";
    private const string Spare = @"C:\Windows\Installer\s.msp";
    private const string Setup = @"D:\Setup\";
    private const string SetupName = "setup.msi";
    private const string SetupPackage = @"D:\Setup\setup.msi";
    private const string Share = @"\\server\share\";

    private static OrphanedFile Package(string path) =>
        new(path, 100, IsPatch: false, IsRemovablePatch: false, IsObsoleted: false, Reason: "orphaned");

    private static OrphanedFile Patch(string path) =>
        new(path, 100, IsPatch: true, IsRemovablePatch: false, IsObsoleted: false, Reason: "orphaned");

    private static bool? InInstallerFolder(string path) =>
        path.StartsWith(Folder, StringComparison.OrdinalIgnoreCase)
        && path.IndexOf('\\', Folder.Length) < 0;

    private static string Packed(string code) => InstallerQueryService.PackRegistryCode(code)!;

    private static string MachineList(string code) => $@"SOFTWARE\Classes\Installer\Products\{Packed(code)}\SourceList";

    private static string HiveList(string account, string code) =>
        ScriptedSourceListRegistry.InHive(account, $@"Software\Microsoft\Installer\Products\{Packed(code)}\SourceList");

    private static string ManagedList(string account, string code) =>
        $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\{account}\Installer\Products\{Packed(code)}\SourceList";

    private static string Properties(string account, string code) =>
        $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\{account}\Products\{Packed(code)}\InstallProperties";

    private static UnlistedProductKey Installed(string account = System, string code = KeyCode, params string[] cached) =>
        new(account, code, [], cached, HasInstallProperties: true);

    private static UnlistedProductKey NoProperties(string account = System, string code = KeyCode) =>
        new(account, code, [], [], HasInstallProperties: false);

    /// <summary>
    /// A PC where <see cref="First"/> and <see cref="Second"/> are two different files declaring
    /// <see cref="OtherCode"/> and <see cref="ThirdCode"/>, neither of which Windows lists, and
    /// the key's account has its hive loaded and no source list anywhere.
    /// </summary>
    private sealed class Pc
    {
        public ScriptedPackageIdentities Packages { get; } = new();
        public ScriptedMsiProducts Msi { get; } = new();
        public ScriptedFileIdentities Files { get; } = new();
        public MockFileSystem Disk { get; } = new();
        public ScriptedSourceListRegistry Registry => Msi.Registry;

        /// <summary>The test for the Installer folder, which the scan hands every pass.</summary>
        public Func<string, bool?> IsTheInstallerFolder { get; set; } = folder => folder == Folder;

        /// <summary>The kind of each drive, which a test can make slow to answer.</summary>
        public Func<string, DriveType> DriveKindOf { get; set; } = _ => DriveType.Fixed;

        /// <summary>How long the check waits for a read under one root.</summary>
        public TimeSpan SourceFolderTimeLimit { get; set; } = TimeSpan.FromSeconds(30);

        public Pc(string account = System)
        {
            Packages.Declares(First, OtherCode);
            Packages.Declares(Second, ThirdCode);
            Msi.NotInstalled(OtherCode, MsiError.NoMoreItems);
            Msi.NotInstalled(ThirdCode, MsiError.NoMoreItems);
            Msi.NotInstalled(KeyCode, MsiError.NoMoreItems);
            Files.Opens(First, 1);
            Files.Opens(Second, 2);
            Disk.AddFile(First, new MockFileData(new byte[100]));
            Disk.AddFile(Second, new MockFileData(new byte[100]));

            Registry.HiveIs(account, RegistryKeyPresence.Present);
            if (account == System) Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Absent);
            Registry.Answers(HiveList(account, KeyCode), RegistryKeyPresence.Absent);
            Registry.Answers(ManagedList(account, KeyCode), RegistryKeyPresence.Absent);
            Registry.Answers(Properties(account, KeyCode), RegistryKeyPresence.Absent);
        }

        /// <summary>The source list at <paramref name="list"/>, as a real one reads.</summary>
        public void HasList(string list, string packageName, string folder)
        {
            Registry.Holds(
                list,
                new RegistryValue("PackageName", RegistryValueKind.String, packageName),
                new RegistryValue("LastUsedSource", RegistryValueKind.ExpandString, "n;1;" + folder));
            Registry.Holds(list + @"\Net", new RegistryValue("1", RegistryValueKind.ExpandString, folder));
            Registry.Answers(list + @"\URL", RegistryKeyPresence.Absent);
            Registry.Holds(list + @"\Media", new RegistryValue("1", RegistryValueKind.String, ";"));
        }

        /// <summary>The key's <c>InstallProperties</c> key, recording this <c>InstallSource</c>.</summary>
        public void InstalledFrom(
            string folder, string account = System, RegistryValueKind kind = RegistryValueKind.String) =>
            Registry.Holds(Properties(account, KeyCode), new RegistryValue("InstallSource", kind, folder));

        public void CachedPackageDeclares(string code)
        {
            Packages.Declares(Cached, code);
            Files.Opens(Cached, 3);
        }

        public DeclaredProductOutcome[] Screen(IReadOnlyList<UnlistedProductKey> keys, params OrphanedFile[] files) =>
            ScreeningOf(keys, files).Outcomes.ToArray();

        public DeclaredProductScreening ScreeningOf(
            IReadOnlyList<UnlistedProductKey> keys, OrphanedFile[] files, Action<Exception, string>? recordRefusal = null,
            CancellationToken cancellationToken = default) =>
            Check().Screen(files, [], keys, cancellationToken, recordRefusal, InInstallerFolder, isTheInstallerFolder: IsTheInstallerFolder);

        public DeclaredProductCheck Check() =>
            new(Msi, Packages, Files, Disk, Registry, null)
            {
                DriveKindOf = DriveKindOf,
                SourceFolderTimeLimit = SourceFolderTimeLimit,
            };
    }

    private const DeclaredProductOutcome LetThrough = DeclaredProductOutcome.DeclaredProductNotInstalled;

    /// <summary>The reason a product key's log cause gives, once its own prefix is checked and taken off.</summary>
    private static string ReasonIn(string cause)
    {
        Assert.StartsWith(DeclaredProductCheck.UnlistedKeyCause, cause, StringComparison.Ordinal);
        return cause[DeclaredProductCheck.UnlistedKeyCause.Length..];
    }

    // ---------------------------------------------------------------- with no keys

    [Fact]
    public void With_no_key_every_file_is_let_through_and_no_source_is_read()
    {
        var pc = new Pc();

        Assert.Equal([LetThrough, LetThrough], pc.Screen([], Package(First), Package(Second)));
        Assert.Empty(pc.Registry.Reads);
    }

    [Fact]
    public void A_pass_of_patches_reads_no_key_source()
    {
        var pc = new Pc();
        pc.Packages.DeclaresPatch(Spare, PatchCode, OtherCode);
        pc.Msi.HoldsNoPatches();

        Assert.Equal(
            [DeclaredProductOutcome.DeclaredPatchNotRegistered],
            pc.Screen([Installed()], Patch(Spare)));
        Assert.DoesNotContain(MachineList(KeyCode), pc.Registry.Reads);
    }

    [Fact]
    public void A_keys_sources_are_read_once_however_many_files_are_let_through()
    {
        var pc = new Pc();

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed()], Package(First), Package(Second)));
        Assert.Single(pc.Registry.Reads, MachineList(KeyCode));
    }

    // ---------------------------------------------------------------- a key with InstallProperties

    [Fact]
    public void A_file_declaring_a_keys_code_is_kept_and_another_is_let_through()
    {
        var pc = new Pc();
        pc.Packages.Declares(First, KeyCode);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_declaring_what_a_keys_cached_package_declares_is_kept()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(OtherCode);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_code_listed_under_one_account_with_a_second_key_under_another_keeps_the_file()
    {
        // The listed installation alone lets the file through as another file than its cached
        // package. The key under the other account is what keeps it.
        var pc = new Pc(User);
        pc.Packages.Declares(First, KeyCode);
        pc.CachedPackageDeclares(KeyCode);
        pc.Disk.AddFile(Cached, new MockFileData(new byte[100]));
        pc.Msi.Installed(KeyCode);
        pc.Msi.RecordsPackage(KeyCode, null, MsiInstallContext.Machine, Cached);
        pc.Msi.RecordsSources(KeyCode, null, MsiInstallContext.Machine, SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);

        Assert.Equal(
            DeclaredProductOutcome.DeclaredProductCachedAsAnotherFile,
            pc.Screen([], Package(First))[0]);
        Assert.Equal(
            DeclaredProductOutcome.Unestablished,
            pc.Screen([Installed(User)], Package(First))[0]);
    }

    [Fact]
    public void A_file_opening_as_the_package_at_a_keys_source_is_kept_per_machine_and_another_is_let_through()
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_opening_as_the_package_at_a_keys_source_is_kept_per_user()
    {
        var pc = new Pc(User);
        pc.HasList(HiveList(User, KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed(User)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_cached_package_that_does_not_say_keeps_every_file_as_a_second_copy()
    {
        var pc = new Pc();
        pc.Files.Answers(Cached, FileIdentityRead.NamesNothing);

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_recording_a_cached_package_whose_sources_will_not_read_keeps_every_file()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_recording_no_cached_package_whose_sources_will_not_read_keeps_only_a_file_declaring_its_code()
    {
        var pc = new Pc();
        pc.Packages.Declares(First, KeyCode);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_keeping_every_file_is_logged_once_for_the_pass_with_why()
    {
        var pc = new Pc();
        pc.Files.Answers(Cached, FileIdentityRead.NamesNothing);
        var recorded = new List<(Exception Error, string Detail)>();

        var check = pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (ex, detail) => recorded.Add((ex, detail)));

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            check.Outcomes);
        var entry = Assert.Single(recorded);
        Assert.Equal("the cached package is not a file that is there", ReasonIn(entry.Detail));
        Assert.Contains("every installation package is left alone", entry.Error.Message);
        Assert.DoesNotContain(Cached, entry.Error.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void A_key_whose_sources_will_not_read_is_logged_as_that()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["a source list could not be read, its key not reading or its account's hive not loaded"], recorded);
    }

    [Fact]
    public void A_key_whose_cached_package_will_not_read_is_logged_with_the_readers_detail()
    {
        var pc = new Pc();
        pc.Files.Opens(Cached, 3);
        pc.Packages.YieldsNothing(Cached, "the Property table would not open");
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["the Property table would not open"], recorded);
    }

    [Fact]
    public void A_key_whose_cached_package_declares_no_code_is_logged_as_that()
    {
        var pc = new Pc();
        pc.Files.Opens(Cached, 3);
        pc.Packages.DeclaresNoCode(Cached);
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["the cached package declares no product code"], recorded);
    }

    /// <summary>
    /// A key's reads, each listed once and then made the read a cancel ends: the screen stops
    /// as that same exception, with nothing in the refusal record or the crash log, at every
    /// one of them, the key's InstallProperties and source list reads among them.
    /// </summary>
    [Fact]
    public void A_scan_cancelled_at_any_of_a_keys_registry_reads_stops_as_a_cancel_and_records_nothing()
    {
        var scenarios = new (string Name, Action<Pc> Script)[]
        {
            ("with nothing recorded", _ => { }),
            ("installed from a folder", pc => pc.InstalledFrom(Setup)),
            ("with a source list", pc =>
            {
                pc.HasList(MachineList(KeyCode), SetupName, Setup);
                pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
                pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);
            }),
        };
        var reached = new SortedSet<string>(StringComparer.Ordinal);

        foreach (var (name, script) in scenarios)
        {
            var dry = new Pc();
            script(dry);
            dry.Registry.TracksCallers();
            _ = dry.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, _) => { });
            Assert.True(dry.Registry.Reads.Count > 0, $"{name}: the screen read no key.");
            reached.UnionWith(dry.Registry.Callers);

            for (var read = 0; read < dry.Registry.Reads.Count; read++)
            {
                var pc = new Pc();
                script(pc);
                using var cts = new CancellationTokenSource();
                pc.Registry.CancelsAtRead(read, cts);
                var refusals = new List<string>();
                using var crashLog = TestCrashLog.OwnFolder();

                var thrown = Record.Exception(() => pc.ScreeningOf(
                    [Installed()], [Package(First), Package(Second)], (_, what) => refusals.Add(what), cts.Token));

                var at = $"{name}, read {read} ({pc.Registry.Reads[read]} by {pc.Registry.Callers[read]})";
                Assert.True(thrown is not null && ReferenceEquals(thrown, pc.Registry.Thrown),
                    $"{at}: not the read's own cancel: {thrown?.ToString() ?? "nothing thrown"}");
                Assert.True(refusals.Count == 0, $"{at}: refusals recorded: {string.Join(", ", refusals)}");
                Assert.True(TestCrashLog.Text().Length == 0, $"{at}: the crash log was written: {TestCrashLog.Text()}");
            }
        }

        Assert.Equal(["InstallPropertiesOf", "ValuesOf"], reached.Where(m => m != "(not the check)").ToArray());
    }

    [Fact]
    public void A_key_whose_InstallProperties_will_not_read_is_logged_as_that()
    {
        var pc = new Pc();
        pc.Registry.Answers(Properties(System, KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        var check = pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            check.Outcomes);
        Assert.Equal(
            ["the key's InstallProperties key would not read, or holds a cached package value the scan read no "
             + "path from"],
            recorded);
    }

    [Fact]
    public void A_key_recording_no_cached_package_installed_from_the_Installer_folder_is_logged_as_that()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        var recorded = new List<string>();

        pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key records no cached package, no source list that read names its package, and the folder it "
             + "was installed from is the Installer folder"],
            recorded);
    }

    [Fact]
    public void A_key_with_no_list_installed_from_the_Installer_folder_is_logged_as_that()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(Folder);
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key has no source list, and the folder it was installed from is the Installer folder"], recorded);
    }

    [Fact]
    public void A_key_with_no_list_whose_install_folder_the_test_cannot_answer_is_logged_as_not_ruled_out()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(Setup);
        pc.IsTheInstallerFolder = _ => null;
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key has no source list, and the folder it was installed from could not be ruled out as the "
             + "Installer folder"],
            recorded);
    }

    [Fact]
    public void A_key_recording_a_cached_package_whose_InstallProperties_will_not_read_is_logged_as_that()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.Registry.Answers(Properties(System, KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["the key's InstallProperties key would not read"], recorded);
    }

    [Fact]
    public void A_key_whose_InstallSource_names_a_variable_is_logged_as_a_form_not_compared()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(@"%SystemRoot%\Installer\");
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["the key's InstallSource is in a form the check does not compare"], recorded);
    }

    [Fact]
    public void A_key_whose_list_holds_a_folder_naming_a_variable_is_logged_as_a_form_not_compared()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.HasList(MachineList(KeyCode), SetupName, @"%SystemRoot%\Installer\");
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["a source list holds a value in a form the check does not compare"], recorded);
    }

    [Fact]
    public void A_cached_package_that_is_there_and_will_not_identify_is_logged_as_that()
    {
        var pc = new Pc();
        pc.Files.Answers(Cached, FileIdentityRead.OpenRefused);
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(["the cached package could not be identified"], recorded);
    }

    [Fact]
    public void An_Installer_folder_hold_on_an_expanded_InstallSource_names_no_source_read()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder, kind: RegistryValueKind.ExpandString);
        var recorded = new List<string>();

        pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key records no cached package, no source list that read names its package, and the folder it "
             + "was installed from is the Installer folder"],
            recorded);
    }

    [Fact]
    public void An_Installer_folder_hold_on_an_expanded_InstallSource_names_the_list_that_would_not_read()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder, kind: RegistryValueKind.ExpandString);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key records no cached package, no source list that read names its package, and the folder it "
             + "was installed from is the Installer folder; also, a source list could not be read, its key not "
             + "reading or its account's hive not loaded"],
            recorded);
    }

    [Fact]
    public void An_Installer_folder_hold_after_a_list_that_would_not_read_names_both()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key records no cached package, no source list that read names its package, and the folder it "
             + "was installed from is the Installer folder; also, a source list could not be read, its key not "
             + "reading or its account's hive not loaded"],
            recorded);
    }

    [Fact]
    public void A_keys_entry_is_written_past_the_budget_where_the_listed_installations_cause_has_the_same_words()
    {
        var pc = new Pc();
        pc.Files.Answers(Cached, FileIdentityRead.NamesNothing);
        var written = new List<Exception>();
        var log = new PerItemFailureLog("Scan", "trail", written.Add);
        for (var i = 0; i < 20; i++)
            log.Record(
                new InvalidOperationException("listed " + i),
                DeclaredProductCheck.LinksCause + "the cached package is not a file that is there");

        pc.ScreeningOf([Installed(System, KeyCode, Cached)], [Package(First), Package(Second)], log.Record);

        Assert.Equal(21, written.Count);
        Assert.Contains("every installation package is left alone", written[20].Message);
    }

    [Fact]
    public void A_key_that_shows_its_package_logs_nothing()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        var recorded = new List<string>();

        pc.ScreeningOf(
            [Installed(System, KeyCode, Cached)], [Package(First), Package(Second)],
            (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Empty(recorded);
    }

    [Fact]
    public void An_account_whose_hive_is_not_loaded_cannot_have_its_sources_read()
    {
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            pc.Screen([Installed(User, KeyCode, Cached)], Package(First), Package(Second)));
        Assert.DoesNotContain(HiveList(User, KeyCode), pc.Registry.Reads);
    }

    [Fact]
    public void An_unloaded_hive_holds_nothing_for_a_key_recording_no_cached_package()
    {
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed(User)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_list_and_an_InstallSource_in_the_Installer_folder_holds_when_it_records_a_cached_package()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(Folder);

        var check = pc.ScreeningOf([Installed(System, KeyCode, Cached)], [Package(First), Package(Second)]);

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            check.Outcomes);
    }

    [Fact]
    public void A_key_recording_a_cached_package_with_no_list_installed_from_another_folder_keeps_nothing()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(Setup);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_recording_a_cached_package_whose_InstallProperties_hold_no_InstallSource_keeps_nothing()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.Registry.Holds(
            Properties(System, KeyCode),
            new RegistryValue("DisplayName", RegistryValueKind.String, "Example"));

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Theory]
    [InlineData("http://example.com/setup/")]
    [InlineData("HTTPS://example.com/setup/")]
    public void A_key_recording_a_cached_package_installed_from_a_web_address_keeps_nothing(string address)
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(address);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Theory]
    [InlineData(Setup)]
    [InlineData(Share)]
    public void A_key_recording_a_cached_package_installed_from_a_drive_or_share_beside_a_list_that_reads_keeps_nothing(
        string installSource)
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(installSource);
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    // ---------------------------------------------------------------- recording no cached package

    private static readonly DeclaredProductOutcome[] EveryFileKept =
        [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished];

    private static readonly DeclaredProductOutcome[] NothingKept = [LetThrough, LetThrough];

    [Fact]
    public void A_key_installed_from_the_Installer_folder_with_no_list_keeps_every_file()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);

        var check = pc.ScreeningOf([Installed()], [Package(First), Package(Second)]);

        Assert.Equal(EveryFileKept, check.Outcomes);
        Assert.Empty(check.RootsGivenUp);
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_whose_list_will_not_read_keeps_every_file()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_whose_list_will_not_read_counts_in_the_sources_half_and_not_for_an_unloaded_hive()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.Registry.Answers(MachineList(KeyCode), RegistryKeyPresence.Unreadable);

        var holds = HoldsOf(pc, [Installed()], Package(First), Package(Second));

        Assert.Equal(
            (1, 0, 0), (holds.KeysSourcesUnread + holds.KeysNoCachedPackageInstallerFolder, holds.KeysHiveNotLoaded, holds.KeysRecordUnsaid));
        Assert.Equal(2, holds.NotAllSeen);
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_whose_list_holds_a_name_no_file_can_carry_keeps_every_file()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.HasList(MachineList(KeyCode), "...", Setup);

        Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_under_an_unloaded_hive_keeps_every_file()
    {
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.InstalledFrom(Folder, User);

        Assert.Equal(EveryFileKept, pc.Screen([Installed(User)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_declaring_the_code_of_a_key_installed_from_the_Installer_folder_is_kept_for_that_code()
    {
        var pc = new Pc();
        pc.Packages.Declares(First, KeyCode);
        pc.InstalledFrom(Folder);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_whose_list_names_a_package_keeps_that_package_alone()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_whose_other_list_will_not_read_keeps_every_file()
    {
        // The machine's list names a.msi, and the account's own list, which may name another
        // package, will not read.
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_whose_other_list_holds_a_form_not_compared_keeps_every_file()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);
        pc.HasList(HiveList(System, KeyCode), "...", Setup);

        Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_whose_account_hive_is_not_loaded_beside_a_managed_list_naming_a_package_keeps_every_file()
    {
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.InstalledFrom(Folder, User);
        pc.HasList(ManagedList(User, KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);

        Assert.Equal(EveryFileKept, pc.Screen([Installed(User)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_whose_other_list_will_not_read_and_whose_InstallSource_expands_to_the_Installer_folder_keeps_every_file()
    {
        Environment.SetEnvironmentVariable(RootVariable, @"C:\Windows");
        try
        {
            var pc = new Pc();
            pc.InstalledFrom("%" + RootVariable + @"%\Installer\", kind: RegistryValueKind.ExpandString);
            pc.HasList(MachineList(KeyCode), "a.msi", Setup);
            pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);
            pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);

            Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
        }
        finally
        {
            Environment.SetEnvironmentVariable(RootVariable, null);
        }
    }

    [Fact]
    public void An_unread_list_beside_an_earlier_folder_that_did_not_settle_names_both()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.OpenRefused);
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key records no cached package, a source list could not be read, its key not reading or its "
             + "account's hive not loaded, and the folder it was installed from is the Installer folder; also, a "
             + "package at a folder on its source list could not be ruled out"],
            recorded);
    }

    [Fact]
    public void A_key_installed_from_another_folder_whose_other_list_will_not_read_keeps_only_what_its_name_reaches()
    {
        var pc = new Pc();
        pc.InstalledFrom(Setup);
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_installed_from_the_Installer_folder_whose_other_list_will_not_read_names_that_list()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);
        var recorded = new List<string>();

        pc.ScreeningOf([Installed()], [Package(First), Package(Second)], (_, detail) => recorded.Add(ReasonIn(detail)));

        Assert.Equal(
            ["the key records no cached package, a source list could not be read, its key not reading or its "
             + "account's hive not loaded, and the folder it was installed from is the Installer folder"],
            recorded);
    }

    [Fact]
    public void A_key_installed_from_another_folder_keeps_nothing()
    {
        var pc = new Pc();
        pc.InstalledFrom(Setup);

        Assert.Equal(NothingKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_whose_InstallSource_the_folder_test_does_not_answer_for_keeps_nothing()
    {
        var pc = new Pc { IsTheInstallerFolder = _ => null };
        pc.InstalledFrom(Folder);

        Assert.Equal(NothingKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    /// <summary>A variable of this test's own, so the expansion does not rest on the host.</summary>
    private const string RootVariable = "IC_UNLISTED_KEY_TEST_ROOT";

    private static DeclaredProductOutcome[] ScreenExpanding(RegistryValueKind kind, string installSource)
    {
        Environment.SetEnvironmentVariable(RootVariable, @"C:\Windows");
        try
        {
            var pc = new Pc();
            pc.InstalledFrom(installSource, kind: kind);
            return pc.Screen([Installed()], Package(First), Package(Second));
        }
        finally
        {
            Environment.SetEnvironmentVariable(RootVariable, null);
        }
    }

    [Theory]
    [InlineData(RegistryValueKind.String, "%" + RootVariable + @"%\Installer\")]
    [InlineData(RegistryValueKind.ExpandString, "%" + RootVariable + @"%\Installer\")]
    [InlineData(RegistryValueKind.ExpandString, Folder)]
    public void A_key_whose_InstallSource_expands_to_the_Installer_folder_keeps_every_file(
        RegistryValueKind kind, string installSource) =>
        Assert.Equal(EveryFileKept, ScreenExpanding(kind, installSource));

    [Theory]
    [InlineData(RegistryValueKind.String, "%" + RootVariable + @"%\Other\")]
    [InlineData(RegistryValueKind.ExpandString, Setup)]
    [InlineData(RegistryValueKind.String, @"%IC_UNLISTED_KEY_TEST_NOT_SET%\Installer\")]
    public void A_key_whose_InstallSource_does_not_expand_to_the_Installer_folder_keeps_nothing(
        RegistryValueKind kind, string installSource) =>
        Assert.Equal(NothingKept, ScreenExpanding(kind, installSource));

    [Fact]
    public void A_key_whose_InstallSource_expands_to_the_Installer_folder_keeps_the_package_its_list_names()
    {
        Environment.SetEnvironmentVariable(RootVariable, @"C:\Windows");
        try
        {
            var pc = new Pc();
            pc.InstalledFrom("%" + RootVariable + @"%\Installer\");
            pc.HasList(MachineList(KeyCode), "a.msi", Setup);
            pc.Registry.Answers(MachineList(KeyCode) + @"\Media", RegistryKeyPresence.Absent);
            pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);

            Assert.Equal(
                [DeclaredProductOutcome.Unestablished, LetThrough],
                pc.Screen([Installed()], Package(First), Package(Second)));
        }
        finally
        {
            Environment.SetEnvironmentVariable(RootVariable, null);
        }
    }

    [Fact]
    public void An_InstallSource_expanding_to_no_drive_or_share_is_not_put_to_the_folder_test()
    {
        var pc = new Pc { IsTheInstallerFolder = _ => true };
        pc.InstalledFrom(@"Installer\", kind: RegistryValueKind.ExpandString);

        Assert.Equal(NothingKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_recording_a_cached_package_with_a_list_that_will_not_read_asks_nothing_about_its_InstallSource()
    {
        var asked = 0;
        var pc = new Pc
        {
            IsTheInstallerFolder = _ =>
            {
                asked++;
                return false;
            },
        };
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.InstalledFrom(Setup);
        pc.HasList(MachineList(KeyCode), "...", Setup);

        Assert.Equal(EveryFileKept, pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
        Assert.Equal(0, asked);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_nothing_for_an_InstallSource()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);

        Assert.Equal(NothingKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Theory]
    [InlineData("LocalPackage", RegistryValueKind.String, "")]
    [InlineData("ManagedLocalPackage", RegistryValueKind.String, "")]
    [InlineData("LocalPackage", RegistryValueKind.DWord, null)]
    public void A_key_holding_a_cached_package_value_with_no_path_in_it_keeps_every_file(
        string name, RegistryValueKind kind, string? text)
    {
        var pc = new Pc();
        pc.Registry.Holds(Properties(System, KeyCode), new RegistryValue(name, kind, text));

        Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_whose_InstallProperties_will_not_read_keeps_every_file()
    {
        var pc = new Pc();
        pc.Registry.Answers(Properties(System, KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(EveryFileKept, pc.Screen([Installed()], Package(First), Package(Second)));
    }

    // ---------------------------------------------------------------- names, asked of the filesystem

    [Theory]
    [InlineData("安装.msi")]
    [InlineData("установка.msi")]
    [InlineData("SETUP~1.MSI")]
    [InlineData(SetupName)]
    public void A_package_name_opening_nothing_beside_a_file_keeps_nothing_whatever_it_spells(string name)
    {
        // The list has a numbered Media entry, so the name reaches the check, which opens it in
        // the Installer folder whatever letters it holds.
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), name, Setup);
        pc.Files.Answers(Setup + name, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + name, FileIdentityRead.NamesNothing);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed()], Package(First), Package(Second)));
        Assert.Contains(Folder + name, pc.Files.Reads);
    }

    [Fact]
    public void A_key_recording_a_cached_package_is_not_held_class_wide_by_a_name_outside_ASCII()
    {
        const string name = "安装.msi";
        var pc = new Pc();
        pc.CachedPackageDeclares(KeyCode);
        pc.HasList(MachineList(KeyCode), name, Setup);
        pc.Files.Answers(Setup + name, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + name, FileIdentityRead.NamesNothing);

        Assert.Equal(
            [LetThrough, LetThrough],
            pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_carrying_a_package_name_is_kept_and_another_is_let_through()
    {
        const string name = "安装.msi";
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), name, Setup);
        pc.Files.Answers(Setup + name, FileIdentityRead.NamesNothing);
        pc.Files.Opens(Folder + name, 2);

        Assert.Equal(
            [LetThrough, DeclaredProductOutcome.Unestablished],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_name_the_filesystem_will_not_settle_keeps_each_file_it_was_asked_for_alone()
    {
        const string name = "安装.msi";
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), name, Setup);
        pc.Files.Answers(Setup + name, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + name, FileIdentityRead.OpenRefused);

        var kept = pc.Screen([Installed()], Package(First));

        Assert.Equal([DeclaredProductOutcome.Unestablished], kept);
    }

    [Fact]
    public void A_remote_folder_on_a_list_keeps_nothing_beyond_the_file_carrying_its_name()
    {
        const string name = "安装.msi";
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), name, Share);
        pc.Files.Answers(Folder + name, FileIdentityRead.NamesNothing);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_folder_that_does_not_settle_leaves_the_next_folder_read_and_keeps_a_file_carrying_the_name()
    {
        // No cached package, so nothing is held class-wide, and what the key names still keeps
        // a file: the package in the second folder by identity, and the file carrying the name.
        const string name = "pkg.msi";
        var pc = new Pc();
        pc.Registry.Holds(
            MachineList(KeyCode),
            new RegistryValue("PackageName", RegistryValueKind.String, name));
        pc.Registry.Holds(
            MachineList(KeyCode) + @"\Net",
            new RegistryValue("1", RegistryValueKind.ExpandString, @"D:\One\"),
            new RegistryValue("2", RegistryValueKind.ExpandString, Setup));
        pc.Registry.Answers(MachineList(KeyCode) + @"\URL", RegistryKeyPresence.Absent);
        pc.Registry.Answers(MachineList(KeyCode) + @"\Media", RegistryKeyPresence.Absent);
        pc.Files.Answers(@"D:\One\" + name, FileIdentityRead.OpenRefused);
        pc.Files.Opens(Setup + name, 1);
        pc.Files.Opens(Folder + name, 2);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, DeclaredProductOutcome.Unestablished],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void An_InstallSource_in_a_form_not_compared_leaves_the_keys_list_read()
    {
        var pc = new Pc();
        pc.Registry.Holds(
            Properties(System, KeyCode),
            new RegistryValue("InstallSource", RegistryValueKind.String, "%TEMP%"));
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_package_name_is_read_once_beside_a_folder_of_files()
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        pc.Screen([Installed()], Package(First), Package(Second));

        Assert.Single(pc.Files.Reads, Folder + SetupName);
    }

    // A name no file can carry is refused as a form, so no read of a file's folder and that
    // name can keep every file.
    [Theory]
    [InlineData("...")]
    [InlineData(". .")]
    [InlineData("se*up.msi")]
    [InlineData("se?up.msi")]
    [InlineData("se<up.msi")]
    [InlineData("se|up.msi")]
    [InlineData("a/b.msi")]
    [InlineData("%TEMP%.msi")]
    public void A_name_no_file_can_carry_holds_nothing_for_a_key_recording_no_cached_package(string name)
    {
        var pc = new Pc();
        pc.Registry.Holds(MachineList(KeyCode), new RegistryValue("PackageName", RegistryValueKind.String, name));

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed()], Package(First), Package(Second)));
        Assert.DoesNotContain(Folder + name, pc.Files.Reads);
    }

    [Theory]
    [InlineData("...")]
    [InlineData("se*up.msi")]
    public void A_name_no_file_can_carry_is_a_list_that_will_not_read_for_a_key_recording_a_cached_package(string name)
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Packages.Declares(Second, OtherCode);
        pc.Registry.Holds(MachineList(KeyCode), new RegistryValue("PackageName", RegistryValueKind.String, name));

        Assert.Equal(
            [DeclaredProductOutcome.SecondCopyUnestablished, DeclaredProductOutcome.SecondCopyUnestablished],
            pc.Screen([Installed(System, KeyCode, Cached)], Package(First), Package(Second)));
    }

    public static TheoryData<string> NamesTooLongOrHoldingAControlCharacter => new()
    {
        "se\u0001up.msi",
        new string('a', 252) + ".msi",
    };

    // The folder on the list is on a share, so the name is all that is compared. Opening it in
    // the Installer folder would answer with an invalid name, which would keep every file.
    [Theory]
    [MemberData(nameof(NamesTooLongOrHoldingAControlCharacter))]
    public void A_listed_name_no_file_can_carry_keeps_nothing_and_is_not_opened(string name)
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), name, Share);
        pc.Files.Answers(Folder + name, FileIdentityRead.OpenRefused);

        Assert.Equal([LetThrough, LetThrough], pc.Screen([Installed()], Package(First), Package(Second)));
        Assert.DoesNotContain(Folder + name, pc.Files.Reads);
    }

    // ---------------------------------------------------------------- a key with no InstallProperties

    [Fact]
    public void A_file_declaring_the_code_of_a_key_holding_Features_alone_is_let_through()
    {
        var pc = new Pc();
        pc.Packages.Declares(First, KeyCode);

        Assert.Equal(
            [LetThrough, LetThrough],
            pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_the_package_at_a_local_folder_on_its_list_by_identity()
    {
        // The package's name opens nothing in the Installer folder, so the identity read
        // of the package on the list is the only thing that can keep First.
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(
            [DeclaredProductOutcome.Unestablished, LetThrough],
            pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_the_file_its_package_name_opens_where_its_list_searches_media()
    {
        // The filesystem answers which file the name, here one outside ASCII, opens in the
        // Installer folder.
        const string name = "安装.msi";
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), name, Setup);
        pc.Files.Answers(Setup + name, FileIdentityRead.NamesNothing);
        pc.Files.Opens(Folder + name, 2);

        var screening = pc.ScreeningOf([NoProperties()], [Package(First), Package(Second)]);

        Assert.Equal([LetThrough, DeclaredProductOutcome.Unestablished], screening.Outcomes);
        Assert.Equal(new UnlistedKeyHolds(0, 1), screening.UnlistedHolds);
    }

    private const string ListUnread =
        "a source list could not be read, its key not reading or its account's hive not loaded";

    /// <summary>
    /// What <paramref name="pc"/> answers for <paramref name="keys"/>, with every reason the log
    /// is given for a product key, its prefix checked and taken off.
    /// </summary>
    private static (DeclaredProductScreening Screening, List<string> Reasons) ScreenedWithReasons(
        Pc pc, params UnlistedProductKey[] keys)
    {
        var reasons = new List<string>();
        var screening = pc.ScreeningOf(
            keys, [Package(First), Package(Second)], (_, detail) => reasons.Add(ReasonIn(detail)));
        return (screening, reasons);
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public void A_key_with_no_InstallProperties_under_a_hive_not_loaded_keeps_every_file(RegistryKeyPresence hive)
    {
        // A program another account advertised per user from a copy in the Installer folder,
        // that account signed out: its key holds Patches alone, and its source list is in its
        // own hive, which is not loaded. The copy declares the program's own code.
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, hive);
        pc.Packages.Declares(First, KeyCode);

        var (screening, reasons) = ScreenedWithReasons(
            pc, new UnlistedProductKey(User, KeyCode, [], [], HasInstallProperties: false));

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal(new UnlistedKeyHolds(0, 2), screening.UnlistedHolds);
        Assert.Empty(screening.RootsGivenUp);
        Assert.Equal([ListUnread], reasons);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_after_one_that_keeps_every_file_is_not_read()
    {
        var pc = new Pc();
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.Registry.Answers(ManagedList(User, KeyCode), RegistryKeyPresence.Absent);
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);

        var (screening, reasons) = ScreenedWithReasons(pc, NoProperties(User), NoProperties());

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal([ListUnread], reasons);
        Assert.DoesNotContain(SetupPackage, pc.Files.Reads);
        Assert.DoesNotContain(HiveList(System, KeyCode), pc.Registry.Reads);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_every_file_where_its_list_will_not_read()
    {
        var pc = new Pc();
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);

        var (screening, reasons) = ScreenedWithReasons(pc, NoProperties());

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal([ListUnread], reasons);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_every_file_where_its_list_holds_a_value_in_a_form_not_compared()
    {
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, @"D:\%Folder%\");

        var (screening, reasons) = ScreenedWithReasons(pc, NoProperties());

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal(["a source list holds a value in a form the check does not compare"], reasons);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_every_file_where_the_read_of_its_package_does_not_settle()
    {
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.OpenRefused);

        var (screening, reasons) = ScreenedWithReasons(pc, NoProperties());

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Empty(screening.RootsGivenUp);
        Assert.Equal(["a package at a folder on its source list could not be ruled out"], reasons);
    }

    /// <summary>
    /// A PC whose key has its list at <see cref="Setup"/>, on a drive whose kind does not answer
    /// within the time limit, so the drive is given up and the package there is not read.
    /// </summary>
    private static Pc PcWithItsPackageOnADriveGivenUp()
    {
        var pc = new Pc
        {
            SourceFolderTimeLimit = TimeSpan.FromMilliseconds(100),
            DriveKindOf = drive =>
            {
                if (drive.StartsWith('D')) Thread.Sleep(TimeSpan.FromSeconds(5));
                return DriveType.Fixed;
            },
        };
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        return pc;
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_package_is_on_a_drive_given_up_keeps_every_file_and_counts_them_there()
    {
        var pc = PcWithItsPackageOnADriveGivenUp();

        var (screening, reasons) = ScreenedWithReasons(pc, NoProperties());

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal([("D:", 2)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
        Assert.Equal(["a package at a folder on its source list was not read, its root given up for the pass"], reasons);
        Assert.DoesNotContain(SetupPackage, pc.Files.Reads);
    }

    [Fact]
    public void A_file_a_second_key_keeps_for_another_reason_is_not_counted_towards_a_drive_given_up()
    {
        var pc = PcWithItsPackageOnADriveGivenUp();
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.Registry.Answers(ManagedList(User, KeyCode), RegistryKeyPresence.Absent);

        var (screening, _) = ScreenedWithReasons(pc, NoProperties(), NoProperties(User));

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal([("D:", 0)], screening.RootsGivenUp.Select(given => (given.Root, given.FilesKept)));
    }

    [Theory]
    [InlineData("registry reader")]
    [InlineData("file-identity reader")]
    [InlineData("test for a file in the Installer folder")]
    public void A_key_with_no_InstallProperties_keeps_every_file_where_the_check_cannot_read_its_list(string missing)
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        var check = new DeclaredProductCheck(
            pc.Msi, pc.Packages, missing == "file-identity reader" ? null : pc.Files, pc.Disk,
            missing == "registry reader" ? null : pc.Registry, null)
        {
            DriveKindOf = _ => DriveType.Fixed,
        };

        var recorded = new List<string>();

        var screening = check.Screen(
            [Package(First), Package(Second)], [], [NoProperties()], default,
            (_, detail) => recorded.Add(ReasonIn(detail)),
            missing == "test for a file in the Installer folder" ? null : InInstallerFolder,
            isTheInstallerFolder: pc.IsTheInstallerFolder);

        Assert.Equal(EveryFileKept, screening.Outcomes);
        Assert.Equal(new UnlistedKeyHolds(0, 2), screening.UnlistedHolds);
        Assert.Equal(["no way to read a source list"], recorded);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_the_check_reads_keeps_nothing_it_does_not_open()
    {
        // The fixture the missing-reader theory above uses, with every reader there. Its list
        // searches media, so the package name is looked for in the Installer folder as well.
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(NothingKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_has_a_media_package_path_keeps_nothing_while_Windows_follows_no_such_link()
    {
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Registry.Holds(
            HiveList(System, KeyCode) + @"\Media",
            new RegistryValue("MediaPackage", RegistryValueKind.String, @"\sub\"));
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(NothingKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_was_last_used_at_a_web_address_keeps_nothing()
    {
        var list = HiveList(System, KeyCode);
        var pc = new Pc();
        pc.HasList(list, SetupName, Setup);
        pc.Registry.Holds(
            list,
            new RegistryValue("PackageName", RegistryValueKind.String, SetupName),
            new RegistryValue("LastUsedSource", RegistryValueKind.ExpandString, "u;1;http://example.com/setup/"));
        pc.Registry.Holds(list + @"\URL", new RegistryValue("1", RegistryValueKind.ExpandString, "http://example.com/setup/"));
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(NothingKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_was_last_used_at_a_media_source_reads_that_folder_and_keeps_nothing()
    {
        const string mediaFolder = @"E:\Media\";
        var list = HiveList(System, KeyCode);
        var pc = new Pc();
        pc.HasList(list, SetupName, Setup);
        pc.Registry.Holds(
            list,
            new RegistryValue("PackageName", RegistryValueKind.String, SetupName),
            new RegistryValue("LastUsedSource", RegistryValueKind.ExpandString, "m;1;" + mediaFolder));
        pc.Files.Answers(SetupPackage, FileIdentityRead.NamesNothing);
        pc.Files.Answers(mediaFolder + SetupName, FileIdentityRead.NamesNothing);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(NothingKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
        Assert.Contains(mediaFolder + SetupName, pc.Files.Reads);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_has_no_Net_key_names_no_folder_and_keeps_nothing()
    {
        var list = HiveList(System, KeyCode);
        var pc = new Pc();
        pc.Registry.Holds(list, new RegistryValue("PackageName", RegistryValueKind.String, SetupName));
        pc.Registry.Answers(list + @"\Net", RegistryKeyPresence.Absent);
        pc.Registry.Answers(list + @"\URL", RegistryKeyPresence.Absent);
        pc.Registry.Answers(list + @"\Media", RegistryKeyPresence.Absent);

        Assert.Equal(NothingKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_reads_its_package_by_the_rules_of_every_source_read()
    {
        // Only the source read asks a volume of a path that gives no file id.
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.IdentityUnavailable);

        pc.Screen([NoProperties()], Package(First));

        Assert.Contains(SetupPackage, pc.Files.VolumeReads);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_keeps_the_file_its_package_name_opens_where_its_folder_is_remote()
    {
        // A list with no media source, so the folder on the share alone gives the name.
        var list = HiveList(System, KeyCode);
        var pc = new Pc();
        pc.Registry.Holds(list, new RegistryValue("PackageName", RegistryValueKind.String, SetupName));
        pc.Registry.Holds(list + @"\Net", new RegistryValue("1", RegistryValueKind.ExpandString, Share));
        pc.Registry.Answers(list + @"\URL", RegistryKeyPresence.Absent);
        pc.Registry.Answers(list + @"\Media", RegistryKeyPresence.Absent);
        pc.Files.Opens(Folder + SetupName, 2);

        var screening = pc.ScreeningOf([NoProperties()], [Package(First), Package(Second)]);

        Assert.Equal([LetThrough, DeclaredProductOutcome.Unestablished], screening.Outcomes);
        Assert.Equal(new UnlistedKeyHolds(0, 1), screening.UnlistedHolds);
        Assert.DoesNotContain(Share + SetupName, pc.Files.Reads);
    }

    // ---------------------------------------------------------------- the spare patch

    private static Pc PcWithASparePatch()
    {
        var pc = new Pc();
        pc.Packages.DeclaresPatch(Spare, PatchCode, OtherCode);
        pc.Msi.HoldsNoPatches();
        return pc;
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_spare_patch_a_keys_listing_names_is_kept_with_or_without_InstallProperties(bool properties)
    {
        var pc = PcWithASparePatch();
        var key = new UnlistedProductKey(System, KeyCode, [PatchCode.ToLowerInvariant()], [], properties);

        Assert.Equal([DeclaredProductOutcome.DeclaredPatchUnestablished], pc.Screen([key], Patch(Spare)));
    }

    [Fact]
    public void A_spare_patch_is_kept_where_a_keys_listing_was_not_established()
    {
        var pc = PcWithASparePatch();
        var key = new UnlistedProductKey(System, KeyCode, null, [], false);

        Assert.Equal([DeclaredProductOutcome.DeclaredPatchUnestablished], pc.Screen([key], Patch(Spare)));
    }

    [Fact]
    public void A_listing_not_naming_a_spare_patch_adds_nothing()
    {
        var pc = PcWithASparePatch();
        var key = new UnlistedProductKey(System, KeyCode, [OtherCode], [], true);

        Assert.Equal([DeclaredProductOutcome.DeclaredPatchNotRegistered], pc.Screen([key], Patch(Spare)));
    }

    // ---------------------------------------------------------------- what the report counts

    private const string SecondKey = "{55555555-5555-5555-5555-555555555555}";

    private static UnlistedKeyHolds HoldsOf(Pc pc, IReadOnlyList<UnlistedProductKey> keys, params OrphanedFile[] files) =>
        pc.ScreeningOf(keys, files).UnlistedHolds;

    [Fact]
    public void A_pass_with_no_key_counts_nothing()
    {
        Assert.Equal(UnlistedKeyHolds.None, HoldsOf(new Pc(), [], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_declaring_a_keys_code_counts_for_a_key_with_InstallProperties()
    {
        var pc = new Pc();
        pc.Packages.Declares(First, KeyCode);

        Assert.Equal(new UnlistedKeyHolds(1, 0), HoldsOf(pc, [Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void Every_file_a_key_keeps_counts_once()
    {
        var pc = new Pc();
        pc.InstalledFrom(Folder);

        Assert.Equal(
            new UnlistedKeyHolds(2, 0) { NotAllSeen = 2, KeysNoCachedPackageInstallerFolder = 1 },
            HoldsOf(pc, [Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_key_recording_no_cached_package_installed_from_the_Installer_folder_under_an_unloaded_hive_counts_for_both()
    {
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.InstalledFrom(Folder, User);

        var holds = HoldsOf(pc, [Installed(User)], Package(First), Package(Second));

        // The folder test settles the key and the hive was met on the way, so it counts under both.
        Assert.Equal(
            new UnlistedKeyHolds(2, 0)
            {
                NotAllSeen = 2, KeysNoCachedPackageInstallerFolder = 1, KeysHiveNotLoaded = 1,
            },
            holds);
    }

    [Fact]
    public void A_key_whose_cached_package_is_gone_counts_once_in_the_cached_half()
    {
        var pc = new Pc();
        pc.Files.Answers(Cached, FileIdentityRead.NamesNothing);

        var holds = HoldsOf(pc, [Installed(System, KeyCode, Cached)], Package(First), Package(Second));

        Assert.Equal((1, 0, 0), (holds.KeysCachedPackageGone, holds.KeysRecordUnsaid, holds.KeysCachedPackageUnsaid));
        Assert.Equal(2, holds.NotAllSeen);
    }

    [Fact]
    public void A_key_whose_cached_package_will_not_identify_counts_once_in_the_cached_half()
    {
        var pc = new Pc();
        pc.Files.Answers(Cached, FileIdentityRead.OpenRefused);

        var holds = HoldsOf(pc, [Installed(System, KeyCode, Cached)], Package(First), Package(Second));

        Assert.Equal((0, 0, 1), (holds.KeysCachedPackageGone, holds.KeysRecordUnsaid, holds.KeysCachedPackageUnsaid));
        Assert.Equal(0, holds.KeysCachedPackageIsAFolder);
    }

    [Fact]
    public void A_key_whose_cached_package_names_a_folder_is_counted_as_one()
    {
        var pc = new Pc();
        pc.Disk.AddDirectory(Cached);
        pc.Files.Answers(Cached, FileIdentityRead.OpenRefused);

        var holds = HoldsOf(pc, [Installed(System, KeyCode, Cached)], Package(First), Package(Second));

        Assert.Equal(1, holds.KeysCachedPackageUnsaid);
        Assert.Equal(1, holds.KeysCachedPackageIsAFolder);
        Assert.Equal(2, holds.NotAllSeen);
    }

    [Fact]
    public void A_key_whose_record_names_no_path_and_does_not_say_it_records_none_counts_in_the_cached_half()
    {
        var pc = new Pc();
        pc.Registry.Answers(Properties(System, KeyCode), RegistryKeyPresence.Unreadable);

        var holds = HoldsOf(pc, [Installed()], Package(First), Package(Second));

        Assert.Equal((0, 1, 0), (holds.KeysCachedPackageGone, holds.KeysRecordUnsaid, holds.KeysCachedPackageUnsaid));
        Assert.Equal(2, holds.NotAllSeen);
    }

    [Fact]
    public void The_cached_half_counts_hold_no_more_keys_than_there_are_and_a_key_seen_whole_counts_nothing()
    {
        var pc = new Pc();
        pc.CachedPackageDeclares(ThirdCode);
        pc.Registry.Holds(Properties(System, KeyCode));

        var holds = HoldsOf(pc, [Installed(System, KeyCode, Cached)], Package(First), Package(Second));

        Assert.Equal(
            (0, 0, 0, 0, 0, 0),
            (holds.KeysRecordUnsaid, holds.KeysCachedPackageGone, holds.KeysCachedPackageUnsaid,
                holds.KeysHiveNotLoaded, holds.KeysSourcesUnread, holds.KeysNoCachedPackageInstallerFolder));
        Assert.Equal(0, holds.NotAllSeen);
    }

    [Fact]
    public void A_file_reached_by_a_keys_package_name_counts_for_a_key_with_InstallProperties()
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), "a.msi", Setup);
        pc.Files.Answers(Setup + "a.msi", FileIdentityRead.NamesNothing);

        Assert.Equal(new UnlistedKeyHolds(1, 0), HoldsOf(pc, [Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_whose_identity_will_not_read_counts_for_the_kind_of_key_comparing_it()
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);
        pc.Files.Answers(First, FileIdentityRead.OpenRefused);

        Assert.Equal(new UnlistedKeyHolds(0, 1), HoldsOf(pc, [NoProperties()], Package(First), Package(Second)));
        Assert.Equal(new UnlistedKeyHolds(1, 0), HoldsOf(pc, [Installed()], Package(First), Package(Second)));
    }

    [Fact]
    public void The_package_at_a_key_with_no_InstallProperties_counts_for_that_kind()
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(new UnlistedKeyHolds(0, 1), HoldsOf(pc, [NoProperties()], Package(First), Package(Second)));
    }

    [Fact]
    public void A_file_kept_for_both_kinds_of_key_counts_for_a_key_with_InstallProperties()
    {
        var pc = new Pc();
        pc.HasList(MachineList(KeyCode), SetupName, Setup);
        pc.HasList(MachineList(SecondKey), SetupName, Setup);
        pc.Registry.Answers(HiveList(System, SecondKey), RegistryKeyPresence.Absent);
        pc.Registry.Answers(ManagedList(System, SecondKey), RegistryKeyPresence.Absent);
        pc.Files.Opens(SetupPackage, 1);
        pc.Files.Answers(Folder + SetupName, FileIdentityRead.NamesNothing);

        Assert.Equal(
            new UnlistedKeyHolds(1, 0),
            HoldsOf(pc, [Installed(), NoProperties(System, SecondKey)], Package(First), Package(Second)));
    }

    [Theory]
    [InlineData(true, 1, 0)]
    [InlineData(false, 0, 1)]
    public void A_spare_patch_a_listing_names_counts_for_that_keys_kind(bool properties, int with, int without)
    {
        var key = new UnlistedProductKey(System, KeyCode, [PatchCode], [], properties);

        Assert.Equal(new UnlistedKeyHolds(with, without), HoldsOf(PcWithASparePatch(), [key], Patch(Spare)));
    }

    [Theory]
    [InlineData(true, 1, 0)]
    [InlineData(false, 0, 1)]
    public void A_spare_patch_a_listing_not_established_may_name_counts_for_that_keys_kind(
        bool properties, int with, int without)
    {
        var key = new UnlistedProductKey(System, KeyCode, null, [], properties);

        Assert.Equal(new UnlistedKeyHolds(with, without), HoldsOf(PcWithASparePatch(), [key], Patch(Spare)));
    }

    [Fact]
    public void A_spare_patch_both_kinds_of_key_name_counts_for_a_key_with_InstallProperties()
    {
        UnlistedProductKey[] keys =
        [
            new(System, SecondKey, [PatchCode], [], false),
            new(System, KeyCode, [PatchCode], [], true),
        ];

        Assert.Equal(new UnlistedKeyHolds(1, 0), HoldsOf(PcWithASparePatch(), keys, Patch(Spare)));
    }

    [Fact]
    public void A_listing_not_naming_a_spare_patch_counts_nothing()
    {
        var key = new UnlistedProductKey(System, KeyCode, [OtherCode], [], true);

        Assert.Equal(UnlistedKeyHolds.None, HoldsOf(PcWithASparePatch(), [key], Patch(Spare)));
    }

    [Fact]
    public void A_patch_Windows_holds_a_registration_of_keeps_that_answer_whatever_a_listing_says()
    {
        var pc = new Pc();
        pc.Packages.DeclaresPatch(Spare, PatchCode, OtherCode);
        pc.Msi.HoldsPatch(PatchCode, OtherCode, null, MsiInstallContext.Machine);
        pc.Msi.RecordsPatchPackage(PatchCode, OtherCode, null, MsiInstallContext.Machine, Spare);
        pc.Files.Opens(Spare, 9);
        var key = new UnlistedProductKey(System, KeyCode, [PatchCode], [], true);

        Assert.Equal([DeclaredProductOutcome.DeclaredPatchRegistered], pc.Screen([key], Patch(Spare)));
    }

    // ---------------------------------------------------------------- the keys whose list did not read

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public void A_key_with_no_InstallProperties_under_a_hive_not_loaded_is_counted(RegistryKeyPresence hive)
    {
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, hive);

        Assert.Equal(1, pc.Check().CountKeysWithAListUnread([NoProperties(User)]));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_will_not_read_is_counted()
    {
        var pc = new Pc();
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(1, pc.Check().CountKeysWithAListUnread([NoProperties()]));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_holds_a_value_in_a_form_not_compared_is_counted()
    {
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, @"D:\%Folder%\");

        Assert.Equal(1, pc.Check().CountKeysWithAListUnread([NoProperties()]));
    }

    [Fact]
    public void A_list_with_a_media_package_path_is_counted_while_Windows_follows_links_reached_through_a_network_path()
    {
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Registry.Holds(
            HiveList(System, KeyCode) + @"\Media",
            new RegistryValue("MediaPackage", RegistryValueKind.String, @"\sub\"));
        pc.Registry.HoldsLinkSetting(ScriptedSourceListRegistry.LinkSettingsKey,
            ScriptedSourceListRegistry.RemoteToLocal, new RegistryDwordRead(RegistryDwordState.Read, 1));

        Assert.Equal(1, pc.Check().CountKeysWithAListUnread([NoProperties()]));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_list_reads_is_not_counted_and_no_package_is_read()
    {
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Files.Opens(SetupPackage, 1);

        Assert.Equal(0, pc.Check().CountKeysWithAListUnread([NoProperties()]));
        Assert.Empty(pc.Files.Reads);
    }

    [Fact]
    public void A_key_with_no_InstallProperties_whose_package_does_not_settle_is_not_counted()
    {
        // The screen keeps every installation package for this key, and the count is of lists.
        var pc = new Pc();
        pc.HasList(HiveList(System, KeyCode), SetupName, Setup);
        pc.Files.Answers(SetupPackage, FileIdentityRead.OpenRefused);

        Assert.Equal(EveryFileKept, pc.Screen([NoProperties()], Package(First), Package(Second)));
        Assert.Equal(0, pc.Check().CountKeysWithAListUnread([NoProperties()]));
    }

    [Fact]
    public void A_key_with_no_InstallProperties_and_no_list_under_a_hive_that_is_loaded_is_not_counted()
    {
        Assert.Equal(0, new Pc().Check().CountKeysWithAListUnread([NoProperties()]));
    }

    [Fact]
    public void A_key_with_InstallProperties_is_not_counted_and_its_lists_are_not_read()
    {
        var pc = new Pc();
        pc.Registry.Answers(HiveList(System, KeyCode), RegistryKeyPresence.Unreadable);

        Assert.Equal(0, pc.Check().CountKeysWithAListUnread([Installed()]));
        Assert.Empty(pc.Registry.Reads);
    }

    [Fact]
    public void Every_key_whose_list_did_not_read_is_counted_though_the_screen_stops_reading_at_the_first()
    {
        // Two programs advertised by one account, signed out. The screen keeps every file at the
        // first key and reads no list of the second.
        var pc = new Pc(User);
        pc.Registry.HiveIs(User, RegistryKeyPresence.Absent);
        pc.Registry.Answers(ManagedList(User, SecondKey), RegistryKeyPresence.Absent);
        UnlistedProductKey[] keys = [NoProperties(User), NoProperties(User, SecondKey)];

        Assert.Equal(EveryFileKept, pc.Screen(keys, Package(First), Package(Second)));
        Assert.DoesNotContain(ManagedList(User, SecondKey), pc.Registry.Reads);
        Assert.Equal(2, pc.Check().CountKeysWithAListUnread(keys));
    }

    [Fact]
    public void A_check_with_no_registry_reader_counts_every_key_with_no_InstallProperties()
    {
        var pc = new Pc();
        var check = new DeclaredProductCheck(pc.Msi, pc.Packages, pc.Files, pc.Disk, null, null);

        Assert.Equal(2, check.CountKeysWithAListUnread([NoProperties(), Installed(), NoProperties(System, SecondKey)]));
    }
}
