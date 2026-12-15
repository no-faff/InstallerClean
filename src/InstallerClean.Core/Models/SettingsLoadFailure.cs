namespace InstallerClean.Models;

/// <summary>Why a read of settings.json answered defaults for a file it could not read.</summary>
public enum SettingsLoadFailure
{
    /// <summary>The file was read, or there is none to read.</summary>
    None,

    /// <summary>The file is there and could not be read, for a reason other than the two below.</summary>
    Unreadable,

    /// <summary>
    /// Windows refused the path because it goes through a junction or symbolic link made
    /// without administrator rights, in a process that has RedirectionGuard turned on
    /// (<see cref="Helpers.UntrustedMountPoint"/>).
    /// </summary>
    RefusedLink,
}
