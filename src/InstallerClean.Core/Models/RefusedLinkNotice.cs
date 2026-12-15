using InstallerClean.Helpers;
using InstallerClean.Resources;

namespace InstallerClean.Models;

/// <summary>
/// A folder Windows refused because it is behind a junction or symbolic link made without
/// administrator rights (<see cref="UntrustedMountPoint"/>), and the folder the link leads to
/// where that can be named.
/// </summary>
internal sealed class RefusedLinkNotice
{
    internal RefusedLinkNotice(string folder, string? realFolder)
    {
        Folder = folder;
        RealFolder = realFolder;
    }

    /// <summary>The folder as the person gave it.</summary>
    internal string Folder { get; }

    /// <summary>The folder it really is, or null where there is none to name.</summary>
    internal string? RealFolder { get; }

    /// <summary>The notice for <paramref name="folder"/>, naming the real folder where <paramref name="finder"/> finds it.</summary>
    internal static RefusedLinkNotice For(string folder, ILinkFinder finder)
    {
        // The search only adds the real folder to a message that is true without it, so a
        // search that fails any way at all leaves the message with no folder to name.
        try
        {
            return new RefusedLinkNotice(folder, finder.Find(folder)?.RealFolder);
        }
        catch (Exception)
        {
            return new RefusedLinkNotice(folder, null);
        }
    }

    /// <summary>The window's message: the real folder is named as the one to choose.</summary>
    internal string ForWindow() => RealFolder is null
        ? string.Format(Strings.Error_DestinationLinkRefusedNoFolder, Folder)
        : string.Format(Strings.Error_DestinationLinkRefused, Folder, RealFolder);

    /// <summary>The command line's message: the real folder is named as the one to use.</summary>
    internal string ForCommandLine() => RealFolder is null
        ? string.Format(Strings.Cli_DestinationLinkRefusedNoFolder, Folder)
        : string.Format(Strings.Cli_DestinationLinkRefused, Folder, RealFolder);
}
