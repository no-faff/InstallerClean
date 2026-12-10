using System.Text.Json;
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

    // Serialises Update's read-modify-write, and every read with it, so no read
    // in this process lands while a save is renaming the file into place.
    // SettingsService is a DI singleton (CoreComposition), so one gate covers
    // every settings writer in the process: the debounced MoveDestination save
    // and the report's saves on thread-pool threads, and the language pick and
    // the update-check opt-out on the dispatcher.
    private readonly object _ioGate = new();

    /// <summary>The settings' file name in the app's folder (<see cref="AppDataFolder"/>).</summary>
    internal const string FileName = "settings.json";

    /// <summary>The name of settings.json's mutex.</summary>
    internal const string LockName = @"Global\InstallerClean_Settings";

    /// <summary>
    /// The wait for the mutex. The window's thread loads and saves settings, so this stays
    /// well short of the five seconds after which Windows marks a window as not
    /// responding (<see cref="HandleWait"/>).
    /// </summary>
    internal static readonly TimeSpan LockWait = Durations.FromSeconds(2);

    private readonly string _lockName;
    private readonly TimeSpan _lockWait;

    public SettingsService()
        : this(PathText.Combine(AppDataFolder.Location, FileName), LockName, LockWait) { }

    internal SettingsService(string settingsFile, string lockName, TimeSpan lockWait)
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
        lock (_ioGate)
            return TryLoadCore(out settings);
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
    private bool TryLoadCore(out AppSettings settings)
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
            RenameAside();
            settings = new AppSettings();
            return true;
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
    /// a linked folder all return false).</summary>
    public bool TrySave(AppSettings settings)
    {
        try
        {
            using var folder = AppDataFolder.OpenFolderToWrite(_settingsFile);
            if (folder is null) return false;

            // Written under a random name and renamed onto the settings file in one step,
            // which replaces a symlink at that name rather than following it. The
            // single-instance mutex already prevents GUI and CLI /d|/m racing this file.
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

    public bool Update(Action<AppSettings> mutate)
    {
        lock (_ioGate)
        {
            // A read that failed makes this a read-modify-write with no read in
            // it: every field but the one being set would be written back at its
            // default, which is the same loss as deleting the file and is why
            // the load's success is asked for here. Reporting the save as failed
            // is the truth and every caller already handles it.
            if (!TryLoadCore(out var settings)) return false;
            mutate(settings);
            return TrySave(settings);
        }
    }
}
