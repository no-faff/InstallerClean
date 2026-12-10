using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

public class SettingsServiceTests : IDisposable
{
    private readonly string _tempFile;

    // A mutex of this test's own, so no test takes the one the app takes.
    private readonly string _lockName = @"Global\InstallerClean_SettingsTest_" + Guid.NewGuid().ToString("N");

    private SettingsService Service(string file, TimeSpan? lockWait = null) =>
        new(file, _lockName, lockWait ?? TimeSpan.FromSeconds(30));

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
        var svc = Service(_tempFile);

        var settings = svc.Load();

        Assert.Equal(string.Empty, settings.MoveDestination);
    }

    [Fact]
    public void Save_then_Load_round_trips()
    {
        var svc = Service(_tempFile);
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
        var svc = Service(_tempFile);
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
        var svc = Service(_tempFile);

        var saved = svc.TrySave(new AppSettings { MoveDestination = @"D:\Backup" });

        Assert.False(saved);
        Assert.Empty(Directory.GetFiles(
            TestTemp.Run, Path.GetFileName(_tempFile) + ".*.tmp"));
    }

    [Fact]
    public void Load_returns_defaults_when_file_is_corrupt()
    {
        File.WriteAllText(_tempFile, "this is not valid json {{{");
        var svc = Service(_tempFile);

        var settings = svc.Load();

        Assert.Equal(string.Empty, settings.MoveDestination);
    }

    [Fact]
    public void Load_renames_corrupt_file_to_dot_bad()
    {
        File.WriteAllText(_tempFile, "this is not valid json {{{");
        var svc = Service(_tempFile);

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
        var svc = Service(_tempFile);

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
        Assert.True(Service(_tempFile).TrySave(written));

        using (File.Open(_tempFile, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            var settings = Service(_tempFile).Load();
            Assert.Equal(string.Empty, settings.MoveDestination);
        }

        Assert.True(File.Exists(_tempFile), "A file that could not be read must still be there");
        Assert.False(File.Exists(_tempFile + ".bad"), "An unreadable file is not a corrupt one");
        Assert.Equal(@"D:\backup", Service(_tempFile).Load().MoveDestination);
    }

    [Fact]
    public void Update_refuses_to_write_over_a_file_it_could_not_read()
    {
        // The worse half of the same fault: Update is a read-modify-write, so a
        // read that answered with defaults would write every other field back
        // at its default. Refusing is what the bool return has always been for.
        var written = new AppSettings { MoveDestination = @"D:\backup", Language = "fr-FR" };
        Assert.True(Service(_tempFile).TrySave(written));

        using (File.Open(_tempFile, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Assert.False(Service(_tempFile).Update(s => s.AutoUpdateCheck = false));
        }

        var after = Service(_tempFile).Load();
        Assert.Equal(@"D:\backup", after.MoveDestination);
        Assert.Equal("fr-FR", after.Language);
    }

    [Fact]
    public void TrySave_returns_true_on_success()
    {
        var svc = Service(_tempFile);

        var result = svc.TrySave(new AppSettings { MoveDestination = @"D:\Backup" });

        Assert.True(result);
        Assert.True(File.Exists(_tempFile));
    }

    [Fact]
    public void TrySave_returns_false_when_path_is_invalid()
    {
        var invalidPath = Path.Combine(_tempFile, "sub", "settings.json");
        File.WriteAllText(_tempFile, "not a directory");
        var svc = Service(invalidPath);

        var result = svc.TrySave(new AppSettings());

        Assert.False(result);
    }

    [Fact]
    public void TrySave_never_throws_even_when_target_is_unreachable()
    {
        var invalidPath = Path.Combine(_tempFile, "sub", "settings.json");
        File.WriteAllText(_tempFile, "not a directory");
        var svc = Service(invalidPath);

        var ex = Record.Exception(() => svc.TrySave(new AppSettings()));

        Assert.Null(ex);
    }

    [Fact]
    public void Language_defaults_to_null_for_a_file_without_it()
    {
        // An older settings.json predating the field must deserialise
        // cleanly to null (Automatic), never trip the .bad recovery.
        File.WriteAllText(_tempFile, "{\"moveDestination\":\"D:\\\\Backup\"}");
        var svc = Service(_tempFile);

        var loaded = svc.Load();

        Assert.Null(loaded.Language);
        Assert.Equal(@"D:\Backup", loaded.MoveDestination);
    }

    [Fact]
    public void Language_round_trips()
    {
        var svc = Service(_tempFile);

        svc.TrySave(new AppSettings { Language = "it" });
        var loaded = svc.Load();

        Assert.Equal("it", loaded.Language);
    }

    [Fact]
    public void A_claim_read_back_from_the_file_is_the_one_that_was_made()
    {
        // A claim is handed back by the time it carries, so the time has to come back from
        // the file to the tick.
        Assert.True(Service(_tempFile).Update(s => s.ReportSendPending = true));
        var claim = DateTime.UtcNow;
        Assert.Equal(ReportClaim.Claimed, ConsoleReportOffer.TryClaimSend(Service(_tempFile), claim));
        Assert.Equal(claim, Service(_tempFile).Load().ReportSendClaimedUtc);

        ConsoleReportOffer.ReleaseClaim(Service(_tempFile), claim);

        Assert.Null(Service(_tempFile).Load().ReportSendClaimedUtc);
    }

    // The window and the command line are separate processes, each with its own service.
    // Two services here stand for the two, and each runs on a thread of its own.

    [Fact]
    public void A_save_made_while_another_is_in_hand_keeps_both_changes()
    {
        Assert.True(Service(_tempFile).TrySave(new AppSettings()));
        using var firstIsInside = new ManualResetEventSlim();
        using var letFirstFinish = new ManualResetEventSlim();
        var firstSaved = false;
        var secondSaved = false;

        var first = new Thread(() => firstSaved = Service(_tempFile).Update(s =>
        {
            firstIsInside.Set();
            letFirstFinish.Wait(TimeSpan.FromSeconds(30));
            s.Language = "it";
        }));
        var second = new Thread(() => secondSaved = Service(_tempFile).Update(
            s => s.MoveDestination = @"D:\second"));

        first.Start();
        Assert.True(firstIsInside.Wait(TimeSpan.FromSeconds(30)));
        second.Start();
        // Long enough for a second save that does not wait for the first to be made.
        second.Join(TimeSpan.FromSeconds(1));
        letFirstFinish.Set();
        Assert.True(first.Join(TimeSpan.FromSeconds(30)));
        Assert.True(second.Join(TimeSpan.FromSeconds(30)));

        Assert.True(firstSaved);
        Assert.True(secondSaved);
        var after = Service(_tempFile).Load();
        Assert.Equal("it", after.Language);
        Assert.Equal(@"D:\second", after.MoveDestination);
    }

    [Fact]
    public void Update_answers_false_where_the_lock_is_held_past_the_wait()
    {
        Assert.True(Service(_tempFile).TrySave(new AppSettings { Language = "it" }));
        using var log = TestCrashLog.OwnFolder();

        using (HoldLockElsewhere())
            Assert.False(Service(_tempFile, TimeSpan.FromMilliseconds(200)).Update(s => s.Language = "fr"));

        Assert.Contains("settings.json was not saved", TestCrashLog.Text());

        Assert.Equal("it", Service(_tempFile).Load().Language);
    }

    [Fact]
    public void The_lock_is_named_for_the_account_the_process_runs_as()
    {
        // Each account has its own settings.json, so each takes a mutex of its own.
        using var identity = WindowsIdentity.GetCurrent();

        Assert.Equal(
            @"Global\InstallerClean_Settings_" + identity.User!.Value, SettingsService.AccountLockName());
    }

    [Fact]
    public void A_service_given_no_name_takes_the_account_s_lock()
    {
        // Constructing it takes nothing: the mutex is opened by a load or a save.
        Assert.Equal(SettingsService.AccountLockName(), new SettingsService(_tempFile).MutexName);
        using var identity = WindowsIdentity.GetCurrent();
        Assert.EndsWith("_" + identity.User!.Value, new SettingsService(_tempFile).MutexName);
    }

    [Fact]
    public void A_save_does_not_wait_for_a_lock_of_another_name()
    {
        using (HoldLockElsewhere())
        {
            var other = new SettingsService(
                _tempFile, _lockName + "_other", TimeSpan.FromMilliseconds(200));

            Assert.True(other.Update(s => s.Language = "it"));
        }

        Assert.Equal("it", Service(_tempFile).Load().Language);
    }

    [Fact]
    public void A_corrupt_file_is_not_renamed_aside_by_a_load_that_did_not_get_the_lock()
    {
        File.WriteAllText(_tempFile, "not json");

        using (HoldLockElsewhere())
        {
            var read = Service(_tempFile, TimeSpan.FromMilliseconds(200)).TryLoad(out _);
            Assert.False(read);
        }

        Assert.True(File.Exists(_tempFile));
        Assert.False(File.Exists(_tempFile + ".bad"));
    }

    [Fact]
    public void A_lock_its_holder_ended_without_releasing_is_taken()
    {
        // Kept open for the length of the test: a mutex with no handle left is gone, and
        // nothing is then abandoned.
        using var mutex = new Mutex(false, _lockName);
        var holder = new Thread(() => mutex.WaitOne());
        holder.Start();
        Assert.True(holder.Join(TimeSpan.FromSeconds(30)));

        Assert.True(Service(_tempFile).Update(s => s.Language = "it"));
        Assert.Equal("it", Service(_tempFile).Load().Language);
    }

    [Fact]
    public void A_save_is_refused_while_a_read_of_the_file_is_open()
    {
        // The read shares delete, and Windows still refuses to rename another file onto the
        // one it has open, so a load in one copy can stop a save in the other.
        Assert.True(Service(_tempFile).TrySave(new AppSettings { Language = "it" }));

        using (var read = StorageHelpers.OpenAtomic(
            _tempFile, FileAccess.Read, StorageHelpers.AtomicOpenMode.OpenExisting))
        {
            Assert.NotNull(read);
            Assert.False(Service(_tempFile).TrySave(new AppSettings { Language = "fr" }));
        }

        Assert.Equal("it", Service(_tempFile).Load().Language);
    }

    /// <summary>Takes this test's mutex on a thread of its own until the answer is disposed.</summary>
    private IDisposable HoldLockElsewhere() => new LockHolder(_lockName);

    private sealed class LockHolder : IDisposable
    {
        private readonly ManualResetEventSlim _taken = new();
        private readonly ManualResetEventSlim _release = new();
        private readonly Thread _thread;

        public LockHolder(string name)
        {
            _thread = new Thread(() =>
            {
                using var mutex = new Mutex(false, name);
                mutex.WaitOne();
                _taken.Set();
                _release.Wait(TimeSpan.FromSeconds(60));
                mutex.ReleaseMutex();
            }) { IsBackground = true };
            _thread.Start();
            Assert.True(_taken.Wait(TimeSpan.FromSeconds(30)));
        }

        public void Dispose()
        {
            _release.Set();
            _thread.Join(TimeSpan.FromSeconds(30));
            _taken.Dispose();
            _release.Dispose();
        }
    }
}
