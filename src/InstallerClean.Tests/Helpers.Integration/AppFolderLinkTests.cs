using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// The app's own files where the folder they go in, or the NoFaff folder holding it, is a
/// junction. The app runs elevated and the account's unelevated processes can put a junction
/// there, so nothing is written through one, and the Application log says why. A junction
/// higher up is followed, and files are read through one wherever it is. The tests run on
/// Windows.
/// </summary>
public class AppFolderLinkTests : IDisposable
{
    private readonly string _root = TestTemp.NewFolder("ic-appfolder-link-");
    private readonly string _folder;
    private readonly string _noFaff;
    private readonly string _decoy;
    private readonly List<string> _links = [];
    private readonly string? _logFolder = CrashLog.FolderForTests;

    public AppFolderLinkTests()
    {
        _folder = Path.Combine(_root, "InstallerClean");
        _noFaff = Path.Combine(_root, "NoFaff");
        _decoy = Path.Combine(_root, "decoy");
        Directory.CreateDirectory(_decoy);
        AppDataFolder.ForgetLinkNotice();
        EventLogRecorder.Clear();
    }

    public void Dispose()
    {
        CrashLog.FolderForTests = _logFolder;
        // A junction is removed as a junction, so what it leads to is never followed into.
        foreach (var link in _links)
        {
            try { Directory.Delete(link); }
            catch (Exception) { }
        }
        TestTemp.Delete(_root);
    }

    private void Junction(string link, string target)
    {
        AppDataFolderMoveTests.MakeLink("/J", link, target);
        _links.Add(link);
    }

    private static string[] Names(string folder) =>
        Directory.EnumerateFileSystemEntries(folder).Select(e => Path.GetFileName(e)!)
            .OrderBy(n => n, StringComparer.Ordinal).ToArray();

    private static SettingsService Settings(string folder) =>
        new(Path.Combine(folder, "settings.json"),
            @"Global\InstallerClean_SettingsTest_" + Guid.NewGuid().ToString("N"), SettingsService.LockWait);

    private static ResultLogService Reports(string folder) =>
        new(Path.Combine(folder, "last-run.json"));

    private static CrashLogEntry WriteCrashLog(string folder)
    {
        CrashLog.FolderForTests = folder;
        return CrashLog.TryWrite(new InvalidOperationException("An entry."));
    }

    private static ResultLogEntry SampleReport() =>
        ResultLogEntry.ForScanOnly(
            new ScanResult(Array.Empty<OrphanedFile>(), Array.Empty<RegisteredPackage>(), 0),
            scanDurationMs: 1234,
            windowsRegion: "GB",
            host: ReportHost.Window,
            copy: AppCopyKind.Setup);

    private static string[] LinkNotices() =>
        EventLogRecorder.Entries.Select(e => e.Text)
            .Where(t => t.Contains("junction or symbolic link"))
            .ToArray();

    private static void AssertOneNoticeNaming(string linked) =>
        Assert.Equal(
            [$"InstallerClean didn't save its settings, report or crash log, because {linked} is a junction or symbolic link."],
            LinkNotices());

    [Fact]
    public void Settings_are_not_saved_through_a_junction_at_the_folder()
    {
        if (!OperatingSystem.IsWindows()) return;
        Junction(_folder, _decoy);

        Assert.False(Settings(_folder).TrySave(new AppSettings()));

        Assert.Empty(Names(_decoy));
        AssertOneNoticeNaming(_folder);
    }

    [Fact]
    public async Task A_report_is_not_saved_through_a_junction_at_the_folder()
    {
        if (!OperatingSystem.IsWindows()) return;
        Junction(_folder, _decoy);

        Assert.False(await Reports(_folder).WriteAsync(SampleReport()));

        Assert.Empty(Names(_decoy));
        AssertOneNoticeNaming(_folder);
    }

    [Fact]
    public void The_crash_log_is_not_written_through_a_junction_at_the_folder()
    {
        if (!OperatingSystem.IsWindows()) return;
        Junction(_folder, _decoy);

        Assert.False(WriteCrashLog(_folder).Written);

        Assert.Empty(Names(_decoy));
        AssertOneNoticeNaming(_folder);
    }

    [Fact]
    public void A_full_crash_log_is_not_moved_aside_through_a_junction_at_the_folder()
    {
        if (!OperatingSystem.IsWindows()) return;
        var log = Path.Combine(_decoy, "crash.log");
        File.WriteAllBytes(log, new byte[CrashLog.MaxBytes]);
        Junction(_folder, _decoy);

        Assert.False(WriteCrashLog(_folder).Written);

        Assert.Equal(["crash.log"], Names(_decoy));
        Assert.Equal(CrashLog.MaxBytes, new FileInfo(log).Length);
    }

    [Fact]
    public void A_corrupt_settings_file_is_not_renamed_through_a_junction_at_the_folder()
    {
        if (!OperatingSystem.IsWindows()) return;
        File.WriteAllText(Path.Combine(_decoy, "settings.json"), "not json");
        Junction(_folder, _decoy);

        Settings(_folder).Load();

        Assert.Equal(["settings.json"], Names(_decoy));
        AssertOneNoticeNaming(_folder);
    }

    [Fact]
    public async Task Nothing_is_written_where_NoFaff_is_a_junction_and_one_entry_says_so()
    {
        if (!OperatingSystem.IsWindows()) return;
        var behind = Path.Combine(_decoy, "InstallerClean");
        Directory.CreateDirectory(behind);
        Junction(_noFaff, _decoy);
        var folder = Path.Combine(_noFaff, "InstallerClean");

        Assert.False(Settings(folder).TrySave(new AppSettings()));
        Assert.False(await Reports(folder).WriteAsync(SampleReport()));
        Assert.False(WriteCrashLog(folder).Written);

        Assert.Empty(Names(behind));
        AssertOneNoticeNaming(_noFaff);
    }

    [Fact]
    public async Task Files_are_read_through_a_junction_at_the_folder()
    {
        if (!OperatingSystem.IsWindows()) return;
        File.WriteAllText(Path.Combine(_decoy, "settings.json"), "{ \"moveDestination\": \"D:\\\\Backup\" }");
        File.WriteAllText(Path.Combine(_decoy, "last-run.json"), "{}");
        Junction(_folder, _decoy);

        Assert.Equal(@"D:\Backup", Settings(_folder).Load().MoveDestination);
        Assert.Equal("{}", await Reports(_folder).ReadLastLogAsync());
        Assert.Empty(LinkNotices());
    }

    [Fact]
    public async Task A_junction_above_the_folder_is_followed()
    {
        if (!OperatingSystem.IsWindows()) return;
        var local = Path.Combine(_root, "local");
        Junction(local, _decoy);
        var folder = Path.Combine(local, "InstallerClean");

        Assert.True(Settings(folder).TrySave(new AppSettings()));
        Assert.True(await Reports(folder).WriteAsync(SampleReport()));
        Assert.True(WriteCrashLog(folder).Written);

        Assert.Equal(
            ["crash.log", "last-run.json", "settings.json"],
            Names(Path.Combine(_decoy, "InstallerClean")));
        Assert.Empty(LinkNotices());
    }

    [Fact]
    public async Task Both_folders_are_made_where_neither_is_there_and_a_second_save_replaces_the_first()
    {
        if (!OperatingSystem.IsWindows()) return;
        var folder = Path.Combine(_noFaff, "InstallerClean");

        Assert.True(Settings(folder).TrySave(new AppSettings { MoveDestination = @"D:\first" }));
        Assert.True(Settings(folder).TrySave(new AppSettings { MoveDestination = @"D:\second" }));
        Assert.True(await Reports(folder).WriteAsync(SampleReport()));
        Assert.True(await Reports(folder).WriteAsync(SampleReport()));

        Assert.Equal(@"D:\second", Settings(folder).Load().MoveDestination);
        Assert.Equal(["last-run.json", "settings.json"], Names(folder));
    }

    [Fact]
    public void A_file_where_the_folder_belongs_is_no_link_and_gets_no_entry()
    {
        if (!OperatingSystem.IsWindows()) return;
        File.WriteAllText(_folder, "not a folder");

        Assert.False(Settings(_folder).TrySave(new AppSettings()));
        Assert.False(WriteCrashLog(_folder).Written);

        Assert.Equal("not a folder", File.ReadAllText(_folder));
        Assert.Empty(LinkNotices());
    }
}
