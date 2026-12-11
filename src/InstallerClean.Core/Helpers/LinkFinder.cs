using Microsoft.Win32.SafeHandles;
using InstallerClean.Interop.Native;

namespace InstallerClean.Helpers;

/// <summary>A junction or symbolic link in a path, and where it leads.</summary>
internal sealed class FoundLink
{
    internal FoundLink(string linkPath, string? target, string? realFolder)
    {
        LinkPath = linkPath;
        Target = target;
        RealFolder = realFolder;
    }

    /// <summary>The path up to and including the link, as the destination spelt it.</summary>
    internal string LinkPath { get; }

    /// <summary>The folder the link leads to, or null where there is none to name.</summary>
    internal string? Target { get; }

    /// <summary>
    /// <see cref="Target"/> with the parts of the destination below the link after it, or
    /// null where there is no target.
    /// </summary>
    internal string? RealFolder { get; }
}

/// <summary>Finds the link a destination goes through, for the message about a refused one.</summary>
internal interface ILinkFinder
{
    /// <summary>
    /// The link <paramref name="destination"/> goes through that Windows refuses to follow, or
    /// null where there is none to find.
    /// </summary>
    FoundLink? Find(string destination);
}

/// <summary>
/// <see cref="ILinkFinder"/> over the real filesystem. It walks the destination from its
/// root, one part at a time, opening each part that exists as itself
/// (<c>FILE_FLAG_OPEN_REPARSE_POINT</c>) so that no link is followed, and reads the
/// attributes from the handle. For a junction or symbolic link it asks Windows whether the
/// path can be opened through it; where Windows answers with the refusal of
/// <see cref="UntrustedMountPoint"/> that link is the one, and its target is read from the
/// link's own data. A link Windows follows is walked past, so a link made with administrator
/// rights above the refused one is not named. It is asked only after a destination failed with
/// that refusal, never as a check made before a Move.
/// </summary>
internal sealed class LinkFinder : ILinkFinder
{
    // Whether Windows refuses to open the path through the link; replaced in tests, since a
    // link made on a runner with administrator rights is trusted and never refused.
    private readonly Func<string, bool> _isRefused;

    internal LinkFinder() : this(OpenedThroughLinkIsRefused) { }

    internal LinkFinder(Func<string, bool> isRefused)
    {
        _isRefused = isRefused;
    }

    /// <inheritdoc />
    public FoundLink? Find(string destination)
    {
        try
        {
            return Walk(destination);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
    }

    private FoundLink? Walk(string destination)
    {
        if (!TryParts(destination, out var root, out var parts)) return null;

        var current = root;
        for (var i = 0; i < parts.Count; i++)
        {
            current = current.TrimEnd('\\') + "\\" + parts[i];
            using var handle = OpenAsItself(current);
            if (handle is null)
            {
                // Nothing there, or a part Windows will not open: nothing below it can be found.
                return null;
            }

            if (!Kernel32.GetFileInformationByHandle(handle, out var info)) return null;
            if ((info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) == 0) continue;

            var data = new byte[Kernel32.MaximumReparseDataBufferSize];
            if (!Kernel32.GetReparsePoint(
                    handle, Kernel32.FSCTL_GET_REPARSE_POINT, IntPtr.Zero, 0, data, (uint)data.Length,
                    out var written, IntPtr.Zero))
                continue;
            if (written < 4 || !ReparseTarget.IsLinkTag(BitConverter.ToUInt32(data, 0))) continue;
            if (!_isRefused(current)) continue;

            var parent = current.Substring(0, current.LastIndexOf('\\'));
            var target = ReparseTarget.Read(data, (int)written, parent.Length == 2 ? parent + "\\" : parent);
            var below = parts.GetRange(i + 1, parts.Count - i - 1);
            return new FoundLink(current, target, target is null ? null : Join(target, below));
        }
        return null;
    }

    /// <summary>
    /// The folder <paramref name="destination"/> comes to when the link at
    /// <paramref name="linkPath"/> is replaced by <paramref name="target"/>: the target with the
    /// parts of the destination below the link after it. Parts are compared without regard to
    /// case and a trailing or doubled separator is ignored. Null where the link is not at the
    /// start of the destination.
    /// </summary>
    internal static string? RealFolder(string destination, string linkPath, string target)
    {
        if (!TryParts(destination, out var root, out var parts)) return null;
        if (!TryParts(linkPath, out var linkRoot, out var linkParts)) return null;
        if (!string.Equals(root, linkRoot, StringComparison.OrdinalIgnoreCase)) return null;
        if (linkParts.Count > parts.Count) return null;
        for (var i = 0; i < linkParts.Count; i++)
            if (!string.Equals(parts[i], linkParts[i], StringComparison.OrdinalIgnoreCase)) return null;

        return Join(target, parts.GetRange(linkParts.Count, parts.Count - linkParts.Count));
    }

    private static string Join(string folder, List<string> below)
    {
        var result = folder;
        foreach (var part in below) result = result.TrimEnd('\\') + "\\" + part;
        return result;
    }

    // The root (C:\ or \\server\share\) and the parts after it, empty parts dropped. False for a
    // path that is not rooted at a drive or a share, or that has a . or .. part, which no link
    // is looked for in.
    private static bool TryParts(string path, out string root, out List<string> parts)
    {
        root = "";
        parts = new List<string>();
        if (string.IsNullOrWhiteSpace(path)) return false;

        var text = path.Replace('/', '\\');
        int rootLength;
        if (text.Length >= 3 && IsDriveLetter(text[0]) && text[1] == ':' && text[2] == '\\') rootLength = 3;
        else if (text.Length == 2 && IsDriveLetter(text[0]) && text[1] == ':') rootLength = 2;
        else if (text.StartsWith(@"\\", StringComparison.Ordinal) && !text.StartsWith(@"\\?\", StringComparison.Ordinal)
                 && !text.StartsWith(@"\\.\", StringComparison.Ordinal))
        {
            var server = text.IndexOf('\\', 2);
            if (server < 0) return false;
            var share = text.IndexOf('\\', server + 1);
            rootLength = share < 0 ? text.Length : share + 1;
        }
        else return false;

        root = text.Substring(0, rootLength);
        if (root.Length == 2) root += "\\";
        foreach (var part in text.Substring(rootLength).Split(['\\'], StringSplitOptions.RemoveEmptyEntries))
        {
            // A path with . or .. in it is not walked: the folder it comes to is not the parts
            // below the link joined to the target.
            if (part is "." or "..") return false;
            parts.Add(part);
        }
        return true;
    }

    private static bool IsDriveLetter(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

    private static SafeFileHandle? OpenAsItself(string path)
    {
        var handle = Kernel32.CreateFile(
            FullPaths.ForWindowsCall(path), Kernel32.FILE_READ_ATTRIBUTES, Kernel32.FILE_SHARE_ALL,
            IntPtr.Zero, Kernel32.OPEN_EXISTING,
            Kernel32.FILE_FLAG_BACKUP_SEMANTICS | Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        if (!handle.IsInvalid) return handle;
        handle.Dispose();
        return null;
    }

    private static bool OpenedThroughLinkIsRefused(string linkPath)
    {
        // No access is asked for: the open is only to see whether Windows lets the path through.
        using var handle = Kernel32.CreateFile(
            FullPaths.ForWindowsCall(linkPath), 0, Kernel32.FILE_SHARE_ALL,
            IntPtr.Zero, Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_BACKUP_SEMANTICS, IntPtr.Zero);
        if (!handle.IsInvalid) return false;
        return UntrustedMountPoint.IsError(System.Runtime.InteropServices.Marshal.GetLastWin32Error());
    }
}
