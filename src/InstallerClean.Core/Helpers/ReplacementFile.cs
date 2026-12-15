using InstallerClean.Interop.Native;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Helpers;

/// <summary>
/// A file written under a name of its own, in a folder held by handle, and then renamed onto
/// the file it replaces. The file is made, renamed and deleted through its own handle, so
/// none of the three goes by a path.
/// </summary>
internal sealed class ReplacementFile : IDisposable
{
    private readonly SafeFileHandle _folder;
    private readonly SafeFileHandle _file;
    private readonly string _path;
    private bool _renamed;

    private ReplacementFile(SafeFileHandle folder, SafeFileHandle file, string path)
    {
        _folder = folder;
        _file = file;
        _path = path;
        Stream = new FileStream(file, FileAccess.Write);
    }

    /// <summary>What the new contents are written through.</summary>
    internal FileStream Stream { get; }

    /// <summary>
    /// A new file in <paramref name="folder"/>, to replace the file <paramref name="path"/>
    /// names inside it. Throws where it cannot be made.
    /// </summary>
    internal static ReplacementFile Create(SafeFileHandle folder, string path)
    {
        var name = PathText.GetFileName(path) + "." + Path.GetRandomFileName() + ".tmp";
        var file = DirectoryGuard.CreateChildFileHeld(
            folder, name, Kernel32.GENERIC_WRITE | Ntdll.DELETE, out var status)
            ?? throw Win32Marshal.GetExceptionForWin32Error((int)Ntdll.RtlNtStatusToDosError(status), path);
        try
        {
            return new ReplacementFile(folder, file, path);
        }
        catch
        {
            DirectoryGuard.TryDeleteFile(file, out _);
            file.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Renames the new file onto the one it replaces. A link at that name is replaced rather
    /// than followed. Throws where Windows refuses.
    /// </summary>
    internal void Commit()
    {
        Stream.Flush();
        if (!DirectoryGuard.RenameByHandle(
                _file, _folder, PathText.GetFileName(_path), out var failureCode, replace: true))
            throw Win32Marshal.GetExceptionForWin32Error(failureCode, _path);
        _renamed = true;
    }

    /// <summary>Closes the file, deleting it first where it was not renamed.</summary>
    public void Dispose()
    {
        if (!_renamed) DirectoryGuard.TryDeleteFile(_file, out _);
        Stream.Dispose();
    }
}
