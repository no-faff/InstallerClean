using System.Text.Json;
using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Models;

namespace InstallerClean.Services;

public sealed class SettingsService : ISettingsService
{
    // 64KB read cap. The schema is a shallow object and the file is
    // normally a few hundred bytes. An oversize settings.json would
    // otherwise be loaded into a single managed string at startup
    // and could OOM the elevated WPF process before MainWindow opens;
    // the cap turns oversize into a clean InvalidDataException that
    // the catch block routes to the .bad-rename recovery path.
    internal const int MaxReadBytes = 64 * 1024;

    // Internal for the config-pin test in SettingsServiceConfigTests.
    internal static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        // Defence in depth against deeply-nested JSON parsed by the
        // elevated process. The schema is shallow; eight levels covers
        // the deepest expected nesting plus headroom.
        MaxDepth = 8,
    };

    private readonly string _settingsFile;

    /// <summary>The settings' file name in the app's folder (<see cref="AppDataFolder"/>).</summary>
    internal const string FileName = "settings.json";

    /// <summary>
    /// What the name of an account's settings mutex starts with. Global, as one account's
    /// window and its scheduled run can be in different sessions.
    /// </summary>
    private const string LockNamePrefix = @"Global\InstallerClean_Settings_";

    /// <summary>
    /// The name of the mutex a load and a save of settings.json take, so that the window, the
    /// command line and the threads of each take the file in turn (<see cref="SharedMutex"/>).
    /// It ends with the SID of the account this process runs as: each account has a
    /// settings.json of its own, so a save held up in one account holds up no other's.
    /// <see cref="Update"/> holds it from its load to its save, and a load holds it so that
    /// no save is refused for the load's open handle on the file.
    /// </summary>
    internal static string AccountLockName()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return LockNamePrefix + identity.User!.Value;
    }

    /// <summary>
    /// How long a load or a save waits for the mutex. The window's thread makes some of them,
    /// so this stays well short of the five seconds after which Windows marks a window as not
    /// responding (<see cref="HandleWait"/>).
    /// </summary>
    internal static readonly TimeSpan LockWait = Durations.FromSeconds(2);

    // Asked for as each lock is taken and not as the service is built. A token Windows will
    // not open leaves that load or save without the lock: the save is not made, and the load
    // reads and renames nothing.
    private readonly Func<string> _lockName;
    private readonly TimeSpan _lockWait;

    public SettingsService() : this(PathText.Combine(AppDataFolder.Location, FileName)) { }

    /// <summary>The app's own mutex and wait, over <paramref name="settingsFile"/>.</summary>
    internal SettingsService(string settingsFile) : this(settingsFile, AccountLockName, LockWait) { }

    /// <summary>The name of the mutex this service takes.</summary>
    internal string MutexName => _lockName();

    internal SettingsService(string settingsFile, string lockName, TimeSpan lockWait)
        : this(settingsFile, () => lockName, lockWait) { }

    private SettingsService(string settingsFile, Func<string> lockName, TimeSpan lockWait)
    {
        _settingsFile = settingsFile;
        _lockName = lockName;
        _lockWait = lockWait;
    }

    public AppSettings Load()
    {
        TryLoad(out var settings);
        return settings;
    }

    public bool TryLoad(out AppSettings settings)
    {
        // A load that cannot have the mutex still reads: the file is replaced whole, so
        // what is read is one save or another. It renames nothing.
        var held = TakeLock(out _);
        try
        {
            return TryLoadCore(out settings, mayRenameAside: held is not null);
        }
        finally
        {
            Release(held);
        }
    }

    /// <summary>
    /// The mutex, held by this thread, or null where it was not had within the wait or could
    /// not be opened or waited on, with the exception in <paramref name="failure"/> for the
    /// last two. The caller hands it to <see cref="Release"/> on the same thread, so nothing
    /// between the two may await. The wait dispatches nothing meanwhile
    /// (<see cref="HandleWait"/>). A mutex its last holder ended without releasing is taken.
    /// </summary>
    private Mutex? TakeLock(out Exception? failure)
    {
        failure = null;
        Mutex? mutex = null;
        try
        {
            mutex = SharedMutex.Open(_lockName());
            if (HandleWait.One(mutex.SafeWaitHandle, _lockWait) is not HandleWaitResult.TimedOut)
                return mutex;
        }
        catch (Exception ex)
        {
            failure = ex;
        }
        mutex?.Dispose();
        return null;
    }

    private static void Release(Mutex? held)
    {
        if (held is null) return;
        try { held.ReleaseMutex(); }
        catch (Exception ex) { CrashLog.TryWrite(ex); }
        held.Dispose();
    }

    /// <summary>
    /// Loads the settings, and separately reports whether the file was actually
    /// read. False means the answer is defaults because the file could not be
    /// read, not because there was nothing in it to read, and a caller about to
    /// write must not write.
    ///
    /// The distinction is the difference between recovering a corrupt file and
    /// destroying a good one. A settings.json that is locked, momentarily
    /// unreadable, or on a profile a roaming or OneDrive-redirected setup has
    /// taken away throws IOException or UnauthorizedAccessException, which is
    /// not evidence of corruption; treating it as corruption loses the chosen
    /// language, the backup folder, the update opt-out and the record that a
    /// report has already been sent, and the last of those re-asks a user who
    /// has already answered. Only a file that parsed as something other than
    /// this schema is corrupt, and only that is renamed aside.
    /// </summary>
    /// <param name="settings">What was read, or the defaults.</param>
    /// <param name="mayRenameAside">
    /// True where this thread holds the mutex. A corrupt file is renamed aside only then:
    /// without it another process may have replaced the file with a good one since it was
    /// read, and the rename would take that one away. A corrupt file left in place answers
    /// false, so nothing writes over it.
    /// </param>
    private bool TryLoadCore(out AppSettings settings, bool mayRenameAside)
    {
        try
        {
            using var handle = StorageHelpers.OpenAtomic(
                _settingsFile, FileAccess.Read, StorageHelpers.AtomicOpenMode.OpenExisting);
            if (handle is null)
            {
                settings = new AppSettings();
                return !RefusedRatherThanAbsent(_settingsFile);
            }

            using var fs = new FileStream(handle, FileAccess.Read);
            if (fs.Length > MaxReadBytes)
                throw new InvalidDataException("settings.json exceeds the read cap");

            using var reader = new StreamReader(fs);
            var json = reader.ReadToEnd();
            settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions) ?? new AppSettings();
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidDataException)
        {
            // Corrupt: the bytes are there and are not this schema, so keeping
            // them costs the user every future save. Renamed rather than
            // deleted so the evidence survives one round, and the run carries
            // on with defaults, which is the only thing left to carry on with.
            // Other types (OutOfMemoryException, StackOverflow) propagate:
            // renaming on those would destroy a recoverable file in response to
            // a system-wide problem.
            if (mayRenameAside) RenameAside();
            settings = new AppSettings();
            return mayRenameAside;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            settings = new AppSettings();
            return false;
        }
    }

    /// <summary>
    /// Renames the settings file to the same name with .bad after it, replacing what is
    /// there, where its folder is no link. Never throws.
    /// </summary>
    private void RenameAside()
    {
        try
        {
            using var folder = AppDataFolder.OpenFolderToWrite(_settingsFile);
            if (folder is null) return;
            var name = PathText.GetFileName(_settingsFile);
            using var file = DirectoryGuard.OpenChildFileNoFollow(
                folder, name, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, Ntdll.FILE_OPEN, out _);
            if (file is not null)
                DirectoryGuard.RenameByHandle(file, folder, name + ".bad", out _, replace: true);
        }
        catch (Exception)
        {
            // Left where it is for the next read.
        }
    }

    /// <summary>
    /// Whether an open that came back null was refused rather than answering
    /// that there is nothing there.
    ///
    /// <see cref="StorageHelpers.OpenAtomic"/> returns null for three states and
    /// only one of them is a read failure: the file is missing, so defaults ARE
    /// the settings; a reparse point sits at the name, which
    /// <see cref="TrySave"/> deliberately replaces rather than follows, so a
    /// save must still go ahead; or the open was refused, which is the
    /// transient case a save would write over. Attributes that cannot be read
    /// answer the same way as a refusal, a question that could not be put
    /// having no better answer than the cautious one.
    /// </summary>
    private static bool RefusedRatherThanAbsent(string path) =>
        FrameworkFile.Exists(path)
        && StorageHelpers.CheckReparsePoint(path, out _) != StorageHelpers.ReparseCheck.Yes;

    /// <summary>Persists settings via write-temp-then-rename. Returns true on
    /// success. Never throws (disk full / OneDrive lock / read-only profile /
    /// a linked folder all return false). It takes no mutex: in the app only
    /// <see cref="Update"/> calls it, holding one, and a save of settings loaded
    /// earlier would write over what has been saved since.</summary>
    internal bool TrySave(AppSettings settings)
    {
        try
        {
            using var folder = AppDataFolder.OpenFolderToWrite(_settingsFile);
            if (folder is null) return false;

            // Written under a random name and renamed onto the settings file in one step,
            // which replaces a symlink at that name rather than following it.
            using var replacement = ReplacementFile.Create(folder, _settingsFile);
            JsonSerializer.Serialize(replacement.Stream, settings, JsonOptions);
            replacement.Commit();
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    /// <remarks>
    /// <paramref name="mutate"/> runs with the mutex held, so it only sets fields: a slow one
    /// keeps every other load and save waiting, and a load or save made from inside it would
    /// not wait, the mutex being this thread's already.
    /// </remarks>
    public bool Update(Action<AppSettings> mutate)
    {
        var held = TakeLock(out var failure);
        if (held is null)
        {
            CrashLog.TryWrite(failure ?? new TimeoutException(
                "settings.json was not saved: its lock was held past the wait."));
            return false;
        }
        try
        {
            // A read that failed makes this a read-modify-write with no read in
            // it: every field but the one being set would be written back at its
            // default, which is the same loss as deleting the file and is why
            // the load's success is asked for here. Reporting the save as failed
            // is the truth and every caller already handles it.
            if (!TryLoadCore(out var settings, mayRenameAside: true)) return false;
            mutate(settings);
            return TrySave(settings);
        }
        catch (Exception ex)
        {
            CrashLog.TryWrite(ex);
            return false;
        }
        finally
        {
            Release(held);
        }
    }
}
