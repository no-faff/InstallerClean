namespace InstallerClean.Helpers;

/// <summary>
/// The folder a junction or symbolic link leads to, read from the REPARSE_DATA_BUFFER
/// Windows writes for it (<c>FSCTL_GET_REPARSE_POINT</c>). The bytes alone are read: nothing
/// here touches the disk.
///
/// The buffer is a header of the tag (4 bytes), the data length (2) and 2 reserved, then for
/// a junction (<c>IO_REPARSE_TAG_MOUNT_POINT</c>) four 2-byte fields (substitute name offset
/// and length, print name offset and length) and the path buffer at byte 16, and for a
/// symbolic link (<c>IO_REPARSE_TAG_SYMLINK</c>) the same four fields, then 4 bytes of flags
/// and the path buffer at byte 20. Offsets are from the start of the path buffer and lengths
/// are in bytes; the names are UTF-16.
/// </summary>
internal static class ReparseTarget
{
    internal const uint MountPointTag = 0xA0000003;
    internal const uint SymbolicLinkTag = 0xA000000C;

    // SYMLINK_FLAG_RELATIVE: the substitute name is relative to the folder holding the link.
    private const uint RelativeFlag = 1;

    private const int HeaderLength = 8;
    private const int MountPointPathBuffer = 16;
    private const int SymbolicLinkPathBuffer = 20;

    /// <summary>Whether <paramref name="tag"/> is a junction's or a symbolic link's.</summary>
    internal static bool IsLinkTag(uint tag) => tag is MountPointTag or SymbolicLinkTag;

    /// <summary>
    /// The folder the link leads to, as a drive path (<c>C:\x</c>) or a share path
    /// (<c>\\server\share\x</c>) with no trailing separator except a root's. Null where there
    /// is no folder to name: the tag is neither kind, the buffer is cut short or its names
    /// point outside it, or the target is a volume reached by its <c>Volume{GUID}</c> name
    /// and not a drive letter.
    /// </summary>
    /// <param name="buffer">The bytes DeviceIoControl wrote.</param>
    /// <param name="length">How many of them it wrote.</param>
    /// <param name="linkParent">
    /// The folder holding the link, as text. A relative symbolic link is resolved against it,
    /// collapsing <c>.</c> and <c>..</c>, with no call to Windows. Null where that folder is not
    /// known as it is, in which case a relative link has no folder to name.
    /// </param>
    internal static string? Read(byte[] buffer, int length, string? linkParent)
    {
        if (length > buffer.Length) length = buffer.Length;
        if (length < HeaderLength + 8) return null;

        var tag = BitConverter.ToUInt32(buffer, 0);
        int pathBuffer;
        var relative = false;
        if (tag == MountPointTag)
        {
            pathBuffer = MountPointPathBuffer;
        }
        else if (tag == SymbolicLinkTag)
        {
            pathBuffer = SymbolicLinkPathBuffer;
            if (length < pathBuffer) return null;
            relative = (BitConverter.ToUInt32(buffer, 16) & RelativeFlag) != 0;
        }
        else
        {
            return null;
        }

        int offset = BitConverter.ToUInt16(buffer, 8);
        int nameLength = BitConverter.ToUInt16(buffer, 10);
        var start = (long)pathBuffer + offset;
        if (nameLength == 0 || nameLength % 2 != 0 || start + nameLength > length) return null;

        var substitute = System.Text.Encoding.Unicode.GetString(buffer, (int)start, nameLength);
        return relative ? ResolveRelative(substitute, linkParent) : Absolute(substitute);
    }

    private static string? Absolute(string substitute)
    {
        var text = substitute;
        if (text.StartsWith(@"\??\", StringComparison.Ordinal) || text.StartsWith(@"\\?\", StringComparison.Ordinal))
            text = text.Substring(4);
        else
            return null;

        if (text.StartsWith("Volume{", StringComparison.OrdinalIgnoreCase)) return null;
        if (text.StartsWith(@"UNC\", StringComparison.OrdinalIgnoreCase)) text = @"\\" + text.Substring(4);
        else if (!(text.Length >= 2 && IsDriveLetter(text[0]) && text[1] == ':')) return null;

        return TrimTrailingSeparator(text);
    }

    private static string? ResolveRelative(string relative, string? linkParent)
    {
        if (linkParent is null) return null;
        if (relative.Length == 0 || relative[0] == '\\' || relative[0] == '/') return null;
        if (relative.Length >= 2 && relative[1] == ':') return null;

        var parent = linkParent.Replace('/', '\\');
        var rootLength = RootLength(parent);
        if (rootLength == 0) return null;

        var root = parent.Substring(0, rootLength);
        var parts = new List<string>();
        foreach (var part in parent.Substring(rootLength).Split(['\\'], StringSplitOptions.RemoveEmptyEntries))
            parts.Add(part);

        foreach (var part in relative.Replace('/', '\\').Split(['\\'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".") continue;
            if (part == "..")
            {
                if (parts.Count == 0) return null;
                parts.RemoveAt(parts.Count - 1);
                continue;
            }
            parts.Add(part);
        }

        return parts.Count == 0 ? root : root.TrimEnd('\\') + "\\" + string.Join("\\", parts);
    }

    // The length of C:\ or of \\server\share\, where the text starts with one; 0 otherwise.
    private static int RootLength(string path)
    {
        if (path.Length >= 2 && IsDriveLetter(path[0]) && path[1] == ':')
            return path.Length >= 3 && path[2] == '\\' ? 3 : 2;
        if (path.StartsWith(@"\\", StringComparison.Ordinal))
        {
            var server = path.IndexOf('\\', 2);
            if (server < 0) return 0;
            var share = path.IndexOf('\\', server + 1);
            return share < 0 ? path.Length : share + 1;
        }
        return 0;
    }

    private static bool IsDriveLetter(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

    private static string TrimTrailingSeparator(string path)
    {
        var rootLength = RootLength(path);
        var end = path.Length;
        while (end > rootLength && end > 0 && path[end - 1] == '\\') end--;
        return end == path.Length ? path : path.Substring(0, end);
    }
}
