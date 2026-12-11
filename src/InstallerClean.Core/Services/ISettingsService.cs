using InstallerClean.Models;

namespace InstallerClean.Services;

/// <summary>
/// Reads and writes <see cref="AppSettings"/>. Persistence uses
/// write-temp-then-rename so a crash mid-save can't leave a half-
/// written settings.json. A corrupt file detected during
/// <see cref="Load"/> is renamed to <c>settings.json.bad</c> before
/// the loader returns defaults. A symlink at the settings file's path
/// can't redirect a read or a write under elevation, and nothing is
/// written where the app's folder, or the NoFaff folder holding it, is
/// a junction or symbolic link.
/// </summary>
public interface ISettingsService
{
    /// <summary>Read settings.json. Returns defaults on failure; never throws.</summary>
    AppSettings Load();

    /// <summary>
    /// Reads settings.json and says whether it was read. True with defaults where
    /// there is no file; false with defaults where a file is there and could not be
    /// read, which is not a fresh account and must not be written back as one. Waits
    /// its turn behind a save, in this process or another, and reads all the same
    /// where it cannot have its turn. Never throws.
    /// </summary>
    bool TryLoad(out AppSettings settings);

    /// <summary>
    /// <see cref="TryLoad(out AppSettings)"/>, and where it answers false, why:
    /// <see cref="SettingsLoadFailure.RefusedLink"/> where Windows refused the path because
    /// it goes through a link made without administrator rights, otherwise
    /// <see cref="SettingsLoadFailure.Unreadable"/>. <see cref="SettingsLoadFailure.None"/>
    /// where it answers true.
    /// </summary>
    bool TryLoad(out AppSettings settings, out SettingsLoadFailure failure);

    /// <summary>
    /// Loads, applies <paramref name="mutate"/> and saves, with no other save in
    /// between from this process or another, so that no writer loses another's
    /// change: the window and the command line are separate processes, and each saves
    /// from more than one thread. True where the settings were saved; false where
    /// another save held the file past the wait, or the file could not be read or
    /// written. Never throws.
    /// </summary>
    bool Update(Action<AppSettings> mutate);
}
