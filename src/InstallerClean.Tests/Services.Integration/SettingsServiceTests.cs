using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

public class SettingsServiceTests : IDisposable
{
    private readonly string _tempFile;

    public SettingsServiceTests()
    {
        _tempFile = TestTemp.NewFilePath("settings-test-", ".json");
    }

    public void Dispose()
    {
        if (File.Exists(_tempFile))
            File.Delete(_tempFile);
        // A_failed_save_leaves_no_temp_file_behind puts a directory at this path.
        if (Directory.Exists(_tempFile))
            Directory.Delete(_tempFile, recursive: true);
        var badFile = _tempFile + ".bad";
        if (File.Exists(badFile))
            File.Delete(badFile);
    }

    [Fact]
    public void Load_returns_defaults_when_no_file_exists()
    {
        var svc = new SettingsService(_tempFile);

        var settings = svc.Load();

        Assert.Equal(string.Empty, settings.MoveDestination);
    }

    [Fact]
    public void Save_then_Load_round_trips()
    {
        var svc = new SettingsService(_tempFile);
        var original = new AppSettings
        {
            MoveDestination = @"D:\Backup"
        };

        svc.TrySave(original);
        var loaded = svc.Load();

        Assert.Equal(@"D:\Backup", loaded.MoveDestination);
    }

    [Fact]
    public void The_main_windows_place_round_trips_and_is_absent_from_an_older_file()
    {
        var svc = new SettingsService(_tempFile);
        File.WriteAllText(_tempFile, "{ \"moveDestination\": \"D:\\\\Backup\" }");
        Assert.Null(svc.Load().MainWindowPlacement);

        svc.TrySave(new AppSettings
        {
            MainWindowPlacement = new WindowPlacement { Left = -1500, Top = 40, Right = -300, Bottom = 800, Maximised = true },
        });
        var loaded = svc.Load().MainWindowPlacement;

        Assert.NotNull(loaded);
        Assert.Equal((-1500, 40, -300, 800, true),
            (loaded!.Left, loaded.Top, loaded.Right, loaded.Bottom, loaded.Maximised));
    }

    [Fact]
    public void A_failed_save_leaves_no_temp_file_behind()
    {
        // A directory standing where settings.json belongs makes the closing
        // rename fail with the temp file already written and serialised, which
        // is the state a full disk or a locked profile also ends in. Every
        // attempt names a fresh temp file, so one left behind is never reused
        // or overwritten: it is permanent litter in the folder settings.json
        // and last-run.json share.
        Directory.CreateDirectory(_tempFile);
        var svc = new SettingsService(_tempFile);

        var saved = svc.TrySave(new AppSettings { MoveDestination = @"D:\Backup" });

        Assert.False(saved);
        Assert.Empty(Directory.GetFiles(
            TestTemp.Run, Path.GetFileName(_tempFile) + ".*.tmp"));
    }

    [Fact]
    public void Load_returns_defaults_when_file_is_corrupt()
    {
        File.WriteAllText(_tempFile, "this is not valid json {{{");
        var svc = new SettingsService(_tempFile);

        var settings = svc.Load();

        Assert.Equal(string.Empty, settings.MoveDestination);
    }

    [Fact]
    public void Load_renames_corrupt_file_to_dot_bad()
    {
        File.WriteAllText(_tempFile, "this is not valid json {{{");
        var svc = new SettingsService(_tempFile);

        svc.Load();

        Assert.False(File.Exists(_tempFile), "Corrupt file should have been moved away");
        Assert.True(File.Exists(_tempFile + ".bad"), "Corrupt content should be preserved in a .bad file for recovery");
    }

    [Fact]
    public void Load_overwrites_existing_bad_file()
    {
        var badFile = _tempFile + ".bad";
        File.WriteAllText(badFile, "previous bad");
        File.WriteAllText(_tempFile, "new corrupt {{{");
        var svc = new SettingsService(_tempFile);

        svc.Load();

        Assert.True(File.Exists(badFile));
        Assert.Equal("new corrupt {{{", File.ReadAllText(badFile));
    }

    [Fact]
    public void A_file_that_cannot_be_read_is_not_renamed_aside()
    {
        // A lock is the everyday shape of a transient read failure, and it is
        // not corruption. What treating it as corruption costs is on TryLoad,
        // where the branch that has to keep them apart is. Real filesystem,
        // because sharing modes are a Windows behaviour.
        var written = new AppSettings { MoveDestination = @"D:\backup" };
        Assert.True(new SettingsService(_tempFile).TrySave(written));

        using (File.Open(_tempFile, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var settings = new SettingsService(_tempFile).Load();
            Assert.Equal(string.Empty, settings.MoveDestination);
        }

        Assert.True(File.Exists(_tempFile), "A file that could not be read must still be there");
        Assert.False(File.Exists(_tempFile + ".bad"), "An unreadable file is not a corrupt one");
        Assert.Equal(@"D:\backup", new SettingsService(_tempFile).Load().MoveDestination);
    }

    [Fact]
    public void Update_refuses_to_write_over_a_file_it_could_not_read()
    {
        // The worse half of the same fault: Update is a read-modify-write, so a
        // read that answered with defaults would write every other field back
        // at its default. Refusing is what the bool return has always been for.
        var written = new AppSettings { MoveDestination = @"D:\backup", Language = "fr-FR" };
        Assert.True(new SettingsService(_tempFile).TrySave(written));

        using (File.Open(_tempFile, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.False(new SettingsService(_tempFile).Update(s => s.AutoUpdateCheck = false));
        }

        var after = new SettingsService(_tempFile).Load();
        Assert.Equal(@"D:\backup", after.MoveDestination);
        Assert.Equal("fr-FR", after.Language);
    }

    [Fact]
    public void TrySave_returns_true_on_success()
    {
        var svc = new SettingsService(_tempFile);

        var result = svc.TrySave(new AppSettings { MoveDestination = @"D:\Backup" });

        Assert.True(result);
        Assert.True(File.Exists(_tempFile));
    }

    [Fact]
    public void TrySave_returns_false_when_path_is_invalid()
    {
        var invalidPath = Path.Combine(_tempFile, "sub", "settings.json");
        File.WriteAllText(_tempFile, "not a directory");
        var svc = new SettingsService(invalidPath);

        var result = svc.TrySave(new AppSettings());

        Assert.False(result);
    }

    [Fact]
    public void TrySave_never_throws_even_when_target_is_unreachable()
    {
        var invalidPath = Path.Combine(_tempFile, "sub", "settings.json");
        File.WriteAllText(_tempFile, "not a directory");
        var svc = new SettingsService(invalidPath);

        var ex = Record.Exception(() => svc.TrySave(new AppSettings()));

        Assert.Null(ex);
    }

    [Fact]
    public void Language_defaults_to_null_for_a_file_without_it()
    {
        // An older settings.json predating the field must deserialise
        // cleanly to null (Automatic), never trip the .bad recovery.
        File.WriteAllText(_tempFile, "{\"moveDestination\":\"D:\\\\Backup\"}");
        var svc = new SettingsService(_tempFile);

        var loaded = svc.Load();

        Assert.Null(loaded.Language);
        Assert.Equal(@"D:\Backup", loaded.MoveDestination);
    }

    [Fact]
    public void Language_round_trips()
    {
        var svc = new SettingsService(_tempFile);

        svc.TrySave(new AppSettings { Language = "it" });
        var loaded = svc.Load();

        Assert.Equal("it", loaded.Language);
    }
}
