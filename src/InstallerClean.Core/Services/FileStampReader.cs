using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Services;

/// <summary>Reads a file's <see cref="FileStamp"/> where it stands.</summary>
public interface IFileStampReader
{
    /// <summary>
    /// The stamp of the file at <paramref name="path"/>. False where the file could not be
    /// opened or any part of the stamp could not be read.
    /// </summary>
    bool TryRead(string path, out FileStamp stamp);
}

/// <summary>
/// The app's <see cref="IFileStampReader"/>, and the one place a <see cref="FileStamp"/> is
/// read from a handle.
/// </summary>
public sealed class FileStampReader : IFileStampReader
{
    public bool TryRead(string path, out FileStamp stamp)
    {
        stamp = default;
        if (string.IsNullOrEmpty(path)) return false;
        try
        {
            return Read(path, out stamp);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // A reading that throws is a reading that failed: the file is left out of the
            // check's reading, and the batch goes on.
            stamp = default;
            return false;
        }
    }

    private static bool Read(string path, out FileStamp stamp)
    {
        stamp = default;

        // FILE_READ_ATTRIBUTES and every share flag, as FileTimesReader opens: the right is
        // outside the data-sharing check, so the open neither waits on nor excludes any other
        // opener, Windows Installer included. FILE_FLAG_OPEN_REPARSE_POINT so a link is read
        // as itself; FILE_FLAG_BACKUP_SEMANTICS so a folder at the path opens rather than
        // failing, and is told apart later by the hold, which refuses it.
        using var handle = Kernel32.CreateFile(
            FullPaths.ForWindowsCall(path),
            Kernel32.FILE_READ_ATTRIBUTES,
            Kernel32.FILE_SHARE_ALL,
            IntPtr.Zero,
            Kernel32.OPEN_EXISTING,
            Kernel32.FILE_FLAG_OPEN_REPARSE_POINT | Kernel32.FILE_FLAG_BACKUP_SEMANTICS,
            IntPtr.Zero);
        if (handle.IsInvalid) return false;
        return Kernel32.GetFileInformationByHandle(handle, out var info) && TryStamp(handle, info, out stamp);
    }

    /// <summary>
    /// The stamp of the file <paramref name="handle"/> names, with <paramref name="info"/>
    /// read from the same handle. The change time is read through the same handle, from
    /// FILE_BASIC_INFO, which BY_HANDLE_FILE_INFORMATION does not carry.
    /// </summary>
    internal static bool TryStamp(SafeFileHandle handle, Kernel32.BY_HANDLE_FILE_INFORMATION info, out FileStamp stamp)
    {
        stamp = default;
        if (DirectoryGuard.IdOf(handle) is not { } identity) return false;
        if (!Kernel32.GetFileBasicInfoByHandle(
                handle, Kernel32.FileBasicInfo, out var basic, (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.FILE_BASIC_INFO>()))
            return false;

        stamp = new FileStamp(
            identity,
            ((long)info.nFileSizeHigh << 32) | info.nFileSizeLow,
            ((long)info.ftLastWriteTime.dwHighDateTime << 32) | info.ftLastWriteTime.dwLowDateTime,
            basic.ChangeTime);
        return true;
    }
}
