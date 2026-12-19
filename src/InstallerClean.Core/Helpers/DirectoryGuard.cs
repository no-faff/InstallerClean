using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using InstallerClean.Interop.Native;
using InstallerClean.Services;

namespace InstallerClean.Helpers;

/// <summary>
/// Opens a folder and reaches the children inside it through handles rather than
/// paths, for a folder that sits where another account, or an unelevated process of the
/// same one, can add entries. The app runs elevated, so a delete it makes by a path lands
/// wherever the path leads; whatever can write the folder can, between the moment the path
/// is checked and the moment it is used, put a link in the folder's place whose last
/// component carries a child's name and points anywhere. Reached through a handle instead,
/// a child is resolved against the directory the handle already names, so a folder swapped
/// in under the same name afterwards is not on the route the kernel walks.
/// </summary>
/// <remarks>
/// Three steps make that hold. A folder is opened with
/// <see cref="Kernel32.FILE_FLAG_OPEN_REPARSE_POINT"/>, so a link put in its place
/// opens as the link and is refused, never followed. Its owner and list are read off
/// that handle and checked against what the caller expects, so a folder another account
/// made is told apart from the app's own. Each child is opened relative to the folder
/// handle through <see cref="Ntdll.NtCreateFile"/> and removed through its own handle,
/// so no name is resolved against a path a second time.
/// </remarks>
internal static class DirectoryGuard
{
    /// <summary>The SID of SYSTEM, one of the two the app's own folders grant.</summary>
    internal const string SystemSid = "S-1-5-18";

    /// <summary>The SID of the Administrators group, the other.</summary>
    internal const string AdministratorsSid = "S-1-5-32-544";

    /// <summary>
    /// What a folder's owner and list must be for it to count as the app's own: an
    /// owner drawn from <see cref="OwnerSids"/>, a list naming only SIDs from
    /// <see cref="DaclSids"/>, and, where <see cref="RequireProtected"/>, a list sealed
    /// against inheritance. The two sets are SYSTEM and Administrators for a real folder;
    /// a test that cannot create a folder owned by either adds its own account.
    /// </summary>
    internal readonly struct FolderExpectation
    {
        internal FolderExpectation(HashSet<string> ownerSids, HashSet<string> daclSids, bool requireProtected)
        {
            OwnerSids = ownerSids;
            DaclSids = daclSids;
            RequireProtected = requireProtected;
        }

        internal HashSet<string> OwnerSids { get; }
        internal HashSet<string> DaclSids { get; }
        internal bool RequireProtected { get; }

        /// <summary>A real folder: owned by SYSTEM or Administrators, granting only those two, sealed.</summary>
        internal static FolderExpectation AppOwned { get; } = new(
            new HashSet<string> { SystemSid, AdministratorsSid },
            new HashSet<string> { SystemSid, AdministratorsSid },
            requireProtected: true);
    }

    /// <summary>
    /// Opens <paramref name="path"/> as a directory handle, following a link in its
    /// final component, so a folder that is a volume mount point or a directory junction
    /// resolves to the directory it stands for: a folder the user chose for a Move, as the
    /// Move's own path resolution and the file move do, and the %ProgramData% an update
    /// makes its staging folder in and later cleans, as a folder made by its path would
    /// be. The children of the handle are still
    /// reached without following a link in each child's name, which is what keeps a
    /// child swapped for a link from redirecting an act. Null where the open fails or
    /// what opened is not a directory, with the Win32 cause in
    /// <paramref name="failureCode"/>.
    /// </summary>
    internal static SafeFileHandle? OpenDirectoryFollow(string path, out int failureCode) =>
        OpenDirectoryFollow(path, Kernel32.GENERIC_READ, out failureCode);

    /// <summary>
    /// The same, asking for <paramref name="access"/>. A handle that is only made folders
    /// through asks for no more than <c>FILE_READ_ATTRIBUTES</c>, so a folder that takes new
    /// folders and will not be listed opens too.
    /// </summary>
    internal static SafeFileHandle? OpenDirectoryFollow(string path, uint access, out int failureCode)
    {
        failureCode = 0;
        if (string.IsNullOrEmpty(path)) return null;

        var handle = Kernel32.CreateFile(
            FullPaths.ForWindowsCall(path), access, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_BACKUP_SEMANTICS, IntPtr.Zero);
        if (handle.IsInvalid)
        {
            failureCode = Marshal.GetLastWin32Error();
            return null;
        }

        if (!Kernel32.GetFileInformationByHandle(handle, out var info))
        {
            failureCode = Marshal.GetLastWin32Error();
            handle.Dispose();
            return null;
        }

        // The read succeeded, so the last error says nothing about this path.
        if ((info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_DIRECTORY) == 0)
        {
            failureCode = Kernel32.ERROR_DIRECTORY;
            handle.Dispose();
            return null;
        }
        return handle;
    }

    /// <summary>
    /// Whether the folder <paramref name="handle"/> names has the owner and list
    /// <paramref name="expected"/> describes. False on any read failure or any
    /// mismatch, so a folder that cannot be vouched for is never acted on.
    /// </summary>
    internal static bool IsExpectedFolder(SafeFileHandle handle, FolderExpectation expected)
    {
        var rc = Advapi32.GetSecurityInfo(
            handle, Advapi32.SE_FILE_OBJECT,
            Advapi32.OWNER_SECURITY_INFORMATION | Advapi32.DACL_SECURITY_INFORMATION,
            out var owner, out _, out var dacl, out _, out var descriptor);
        if (rc != 0) return false;

        try
        {
            var ownerSid = SidToString(owner);
            if (ownerSid is null || !expected.OwnerSids.Contains(ownerSid)) return false;

            if (!Advapi32.GetSecurityDescriptorControl(descriptor, out var control, out _)) return false;
            if ((control & Advapi32.SE_DACL_PRESENT) == 0) return false;
            if (expected.RequireProtected && (control & Advapi32.SE_DACL_PROTECTED) == 0) return false;

            // A null list pointer grants everyone, so it is never the app's own.
            if (dacl == IntPtr.Zero) return false;
            return EveryAceSidIsExpected(dacl, expected.DaclSids);
        }
        finally
        {
            if (descriptor != IntPtr.Zero) Kernel32.LocalFree(descriptor);
        }
    }

    private static unsafe bool EveryAceSidIsExpected(IntPtr dacl, HashSet<string> allowed)
    {
        // The ACL header carries its entry count in its third field; each entry begins
        // with a four-byte header, then a four-byte mask, then the SID. An entry whose
        // type is neither "allow" nor "deny" has a different shape, so a folder carrying
        // one is not read further and not taken for the app's own. A list with no entries
        // grants nobody and is not how the app's own folders are made, so it is refused.
        ushort aceCount = *(ushort*)((byte*)dacl + 4);
        if (aceCount == 0) return false;
        for (uint i = 0; i < aceCount; i++)
        {
            if (!Advapi32.GetAce(dacl, i, out var ace)) return false;
            var aceType = *(byte*)ace;
            if (aceType > 1) return false;
            var sid = SidToString(ace + 8);
            if (sid is null || !allowed.Contains(sid)) return false;
        }
        return true;
    }

    private static string? SidToString(IntPtr sid)
    {
        if (sid == IntPtr.Zero) return null;
        if (!Advapi32.ConvertSidToStringSid(sid, out var text)) return null;
        try
        {
            return Marshal.PtrToStringUni(text);
        }
        finally
        {
            Kernel32.LocalFree(text);
        }
    }

    /// <summary>
    /// Opens the child <paramref name="leaf"/> inside the directory
    /// <paramref name="directory"/> names, resolved against that handle and never a
    /// path, without following a link in <paramref name="leaf"/>. Null on any failure.
    /// </summary>
    internal static SafeFileHandle? OpenChildNoFollow(
        SafeFileHandle directory, string leaf, uint access, uint disposition, uint options) =>
        OpenChildNoFollow(directory, leaf, access, disposition, options, out _);

    /// <summary>
    /// The same, reporting the NTSTATUS the open returned in <paramref name="status"/>,
    /// so a caller can tell a child that is absent from one it could not act on. Zero
    /// where a handle came back.
    /// </summary>
    internal static SafeFileHandle? OpenChildNoFollow(
        SafeFileHandle directory, string leaf, uint access, uint disposition, uint options, out int status) =>
        OpenChildNoFollow(directory, leaf, access, Kernel32.FILE_SHARE_ALL, disposition, options, IntPtr.Zero, out status);

    /// <summary>
    /// Creates the folder <paramref name="leaf"/> inside <paramref name="directory"/>, with
    /// <paramref name="securityDescriptor"/> as its descriptor, and answers a handle on it
    /// opened in the same call. The handle shares reading and writing but not delete, so
    /// while it is open no handle can be opened on the folder to delete or rename it. It
    /// asks for no delete access itself, because a process started with the folder as its
    /// working folder opens it sharing no delete, and that open would be refused beside a
    /// handle holding delete access. Null where the create fails, a name already there
    /// among the causes, with the NTSTATUS in <paramref name="status"/>.
    /// </summary>
    internal static SafeFileHandle? CreateChildFolderHeld(
        SafeFileHandle directory, string leaf, IntPtr securityDescriptor, out int status) =>
        OpenChildNoFollow(
            directory, leaf, Ntdll.FILE_GENERIC_READ, Kernel32.FILE_SHARE_READ | Kernel32.FILE_SHARE_WRITE,
            Ntdll.FILE_CREATE, Ntdll.FILE_DIRECTORY_FILE, securityDescriptor, out status);

    /// <summary>
    /// Creates the file <paramref name="leaf"/> inside <paramref name="directory"/>, where
    /// nothing has that name, and answers a handle on it with <paramref name="access"/>,
    /// shared for reading alone, so nothing else writes, renames or deletes the file while
    /// the handle is open. Null where the create fails, a name already there among the
    /// causes, with the NTSTATUS in <paramref name="status"/>.
    /// </summary>
    internal static SafeFileHandle? CreateChildFileHeld(
        SafeFileHandle directory, string leaf, uint access, out int status) =>
        OpenChildNoFollow(
            directory, leaf, access, Kernel32.FILE_SHARE_READ,
            Ntdll.FILE_CREATE, Ntdll.FILE_NON_DIRECTORY_FILE, IntPtr.Zero, out status);

    /// <summary>
    /// Opens the file <paramref name="leaf"/> inside <paramref name="directory"/> with
    /// <paramref name="access"/> and no sharing, resolved against that handle and without
    /// following a link in <paramref name="leaf"/>, so Windows refuses the open while
    /// anything else has the file open and nothing else can open it afterwards. Null
    /// where the open fails, a folder under that name among the causes, with the NTSTATUS
    /// in <paramref name="status"/>.
    /// </summary>
    internal static SafeFileHandle? OpenChildFileAlone(
        SafeFileHandle directory, string leaf, uint access, out int status) =>
        OpenChildNoFollow(
            directory, leaf, access, 0,
            Ntdll.FILE_OPEN, Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE, IntPtr.Zero, out status);

    /// <summary>
    /// Opens the file <paramref name="leaf"/> inside <paramref name="directory"/> with
    /// <paramref name="access"/>, sharing deletion and nothing else, resolved against that
    /// handle and without following a link in <paramref name="leaf"/>. Windows refuses it
    /// while anything has the file open to read, write or run it, under any of its names,
    /// and while it is open refuses every such open; an open asking only to delete or rename
    /// is let in beside it. Null where the open fails, with the NTSTATUS in
    /// <paramref name="status"/>.
    /// </summary>
    internal static SafeFileHandle? OpenChildFileSharingDelete(
        SafeFileHandle directory, string leaf, uint access, out int status) =>
        OpenChildNoFollow(
            directory, leaf, access, Kernel32.FILE_SHARE_DELETE,
            Ntdll.FILE_OPEN, Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE, IntPtr.Zero, out status);

    /// <summary>
    /// Opens the file <paramref name="leaf"/> inside <paramref name="directory"/> with
    /// <paramref name="access"/>, sharing reading and nothing else, resolved against that
    /// handle and without following a link in <paramref name="leaf"/>. While it is open
    /// nothing can write, rename or delete the file. Null where the open fails, with the
    /// NTSTATUS in <paramref name="status"/>.
    /// </summary>
    internal static SafeFileHandle? OpenChildFileSharingRead(
        SafeFileHandle directory, string leaf, uint access, out int status) =>
        OpenChildNoFollow(
            directory, leaf, access, Kernel32.FILE_SHARE_READ,
            Ntdll.FILE_OPEN, Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE, IntPtr.Zero, out status);

    /// <summary>
    /// Opens the file <paramref name="leaf"/> inside <paramref name="directory"/> with
    /// <paramref name="access"/> and <paramref name="share"/>, resolved against that handle
    /// and without following a link in <paramref name="leaf"/>.
    /// <paramref name="disposition"/> says whether a file that is not there is made. Null
    /// where the open fails, a folder under that name among the causes, or what opened is a
    /// reparse point, with the Win32 cause in <paramref name="failureCode"/>.
    /// </summary>
    internal static SafeFileHandle? OpenChildFileNoFollow(
        SafeFileHandle directory, string leaf, uint access, uint share, uint disposition, out int failureCode)
    {
        failureCode = 0;
        var child = OpenChildNoFollow(
            directory, leaf, access | Kernel32.FILE_READ_ATTRIBUTES, share, disposition,
            Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE, IntPtr.Zero, out var status);
        if (child is null)
        {
            failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
            return null;
        }

        if (!Kernel32.GetFileInformationByHandle(child, out var info))
            failureCode = Marshal.GetLastWin32Error();
        else if ((info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0)
            failureCode = Kernel32.ERROR_REPARSE_POINT_ENCOUNTERED;
        else
            return child;

        child.Dispose();
        return null;
    }

    /// <summary>
    /// Whether <paramref name="directory"/> holds a file, or a link to one, named
    /// <paramref name="leaf"/>. A folder of that name, or a link to a folder, is not one.
    /// </summary>
    internal static bool HasChildFile(SafeFileHandle directory, string leaf)
    {
        using var child = OpenChildNoFollow(
            directory, leaf, Kernel32.FILE_READ_ATTRIBUTES, Ntdll.FILE_OPEN,
            Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
        return child is not null;
    }

    /// <summary>
    /// Deletes the file <paramref name="file"/> names, through that handle, which has delete
    /// access. A read-only file is refused. False where Windows refuses, with its error in
    /// <paramref name="failureCode"/>.
    /// </summary>
    internal static bool TryDeleteFile(SafeFileHandle file, out int failureCode)
    {
        failureCode = 0;
        if (DeleteByHandle(file)) return true;
        failureCode = Marshal.GetLastWin32Error();
        return false;
    }

    /// <summary>One entry of a folder as <see cref="ListChildren(SafeFileHandle)"/> reads it.</summary>
    internal readonly record struct ChildEntry(string Name, uint Attributes, long Length)
    {
        /// <summary>Whether the entry is a folder.</summary>
        internal bool IsFolder => (Attributes & Kernel32.FILE_ATTRIBUTE_DIRECTORY) != 0;
    }

    /// <summary>
    /// Every entry of the folder <paramref name="directory"/> names but <c>.</c> and
    /// <c>..</c>, read through that handle from the folder's first entry, so what is
    /// listed is the folder the handle was opened on. Null where Windows refuses the
    /// listing. The handle carries the right to list, which
    /// <see cref="Ntdll.FILE_GENERIC_READ"/> includes.
    /// </summary>
    internal static IReadOnlyList<ChildEntry>? ListChildren(SafeFileHandle directory) =>
        ListChildren(directory, pattern: null);

    /// <summary>
    /// <see cref="ListChildren(SafeFileHandle)"/>, with the Win32 error of a refused listing
    /// in <paramref name="failureCode"/>.
    /// </summary>
    internal static IReadOnlyList<ChildEntry>? ListChildren(SafeFileHandle directory, out int failureCode)
    {
        var entries = List(directory, pattern: null, out var status);
        failureCode = entries is null ? (int)Ntdll.RtlNtStatusToDosError(status) : 0;
        return entries;
    }

    /// <summary>
    /// <see cref="ListChildren(SafeFileHandle)"/>, of the entries whose names match
    /// <paramref name="pattern"/> alone, where one is given: a name with <c>*</c> and
    /// <c>?</c> as Windows matches them, which the file system applies, so a folder of many
    /// entries hands back only those.
    /// </summary>
    internal static IReadOnlyList<ChildEntry>? ListChildren(SafeFileHandle directory, string? pattern) =>
        List(directory, pattern, out _);

    private static unsafe IReadOnlyList<ChildEntry>? List(SafeFileHandle directory, string? pattern, out int status)
    {
        const int BufferSize = 64 * 1024;
        var buffer = Marshal.AllocHGlobal(BufferSize);
        fixed (char* patternText = pattern)
        {
            var filter = new Ntdll.UNICODE_STRING
            {
                Length = (ushort)((pattern?.Length ?? 0) * sizeof(char)),
                MaximumLength = (ushort)((pattern?.Length ?? 0) * sizeof(char)),
                Buffer = (IntPtr)patternText,
            };
            var fileName = pattern is null ? IntPtr.Zero : (IntPtr)(&filter);
            try
            {
                return Read(fileName, out status);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        IReadOnlyList<ChildEntry>? Read(IntPtr fileName, out int status)
        {
            var entries = new List<ChildEntry>();
            byte restart = 1;
            while (true)
            {
                status = Ntdll.NtQueryDirectoryFile(
                    directory, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, out _, buffer, BufferSize,
                    Ntdll.FileFullDirectoryInformation, ReturnSingleEntry: 0, fileName, RestartScan: restart);
                restart = 0;
                if (status == Ntdll.STATUS_NO_MORE_FILES) return entries;
                if (status != Ntdll.STATUS_SUCCESS) return null;

                var entry = (Ntdll.FILE_FULL_DIR_INFORMATION*)buffer;
                while (true)
                {
                    var name = new string((char*)&entry->FileName, 0, (int)(entry->FileNameLength / sizeof(char)));
                    if (name != "." && name != "..")
                        entries.Add(new ChildEntry(name, entry->FileAttributes, entry->EndOfFile));
                    if (entry->NextEntryOffset == 0) break;
                    entry = (Ntdll.FILE_FULL_DIR_INFORMATION*)((byte*)entry + entry->NextEntryOffset);
                }
            }
        }
    }

    /// <summary>
    /// Renames the file <paramref name="file"/> names to <paramref name="name"/>, through
    /// its handle, replacing nothing unless <paramref name="replace"/> is true, where a file
    /// or a link already at the name is replaced. <paramref name="name"/> is a leaf inside the
    /// directory <paramref name="relativeTo"/> names where that is given, so the file lands
    /// in the directory that handle was opened on and not in one put in its place under
    /// the same name; with no directory it is a full path. False where Windows refuses,
    /// with its error in <paramref name="failureCode"/>.
    ///
    /// A NAME RELATIVE TO A DIRECTORY GOES THROUGH NTDLL. The Win32 call completes a name
    /// that is not a full path from the process's current directory before the kernel
    /// sees it, so it cannot carry a leaf beside a directory handle; the ntdll call takes
    /// the buffer as it is. A full path goes through the Win32 call, which turns it into
    /// the form the kernel reads.
    /// </summary>
    internal static bool RenameByHandle(
        SafeFileHandle file, SafeFileHandle? relativeTo, string name, out int failureCode, bool replace = false)
    {
        failureCode = 0;
        var buffer = NameInformation(name, replace, out var size);
        var directoryHeld = false;
        try
        {
            if (relativeTo is not null)
            {
                relativeTo.DangerousAddRef(ref directoryHeld);
                Marshal.WriteIntPtr(buffer, NameInformationDirectoryOffset, relativeTo.DangerousGetHandle());
                var status = Ntdll.NtSetInformationFile(
                    file, out _, buffer, (uint)size, Ntdll.FileRenameInformation);
                if (status >= 0) return true;
                failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
                return false;
            }

            if (Kernel32.SetFileRenameInfo(file, Kernel32.FileRenameInfo, buffer, (uint)size)) return true;
            failureCode = Marshal.GetLastWin32Error();
            return false;
        }
        finally
        {
            if (directoryHeld) relativeTo!.DangerousRelease();
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>
    /// Gives the file <paramref name="file"/> names a second name, <paramref name="leaf"/>
    /// inside the directory <paramref name="directory"/> names, through the file's handle,
    /// replacing nothing. The file is then one file under two names: no byte is copied, and
    /// removing either name leaves it whole under the other, since Windows keeps a file for
    /// as long as any name points to it. A handle opened with
    /// <see cref="HandleInHandFolder.HoldAccess"/> is enough. Making the name moves the
    /// file's change time, as a rename does, and sets its archive attribute where it was not
    /// set; its other times and attributes are as they were.
    ///
    /// False where Windows refuses, with its error in <paramref name="failureCode"/>:
    /// <see cref="Kernel32.ERROR_ALREADY_EXISTS"/> where anything has the name,
    /// <see cref="Kernel32.ERROR_NOT_SAME_DEVICE"/> where the directory is on another volume,
    /// and another refusal on a file system that has no second names.
    /// </summary>
    internal static bool LinkByHandle(SafeFileHandle file, SafeFileHandle directory, string leaf, out int failureCode)
    {
        failureCode = 0;
        var buffer = NameInformation(leaf, replace: false, out var size);
        var directoryHeld = false;
        try
        {
            directory.DangerousAddRef(ref directoryHeld);
            Marshal.WriteIntPtr(buffer, NameInformationDirectoryOffset, directory.DangerousGetHandle());
            var status = Ntdll.NtSetInformationFile(file, out _, buffer, (uint)size, Ntdll.FileLinkInformation);
            if (status >= 0) return true;
            failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
            return false;
        }
        finally
        {
            if (directoryHeld) directory.DangerousRelease();
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>
    /// The name the file <paramref name="handle"/> names has through that handle: the one it
    /// was opened through, or the one a rename through any handle has since given it, as a
    /// path from the root of its volume without the volume itself. A second name made for
    /// the file leaves it as it was. Null where Windows will not give it.
    /// </summary>
    internal static string? NameOf(SafeFileHandle handle)
    {
        // FILE_NAME_INFO: the name's length in bytes, then the name. A path inside the
        // Installer folder fits the first size; a longer one is read again at its own.
        var size = 1024;
        for (var attempt = 0; attempt < 2; attempt++)
        {
            var buffer = Marshal.AllocHGlobal(size);
            try
            {
                if (Kernel32.GetFileNameInfoByHandle(handle, Kernel32.FileNameInfo, buffer, (uint)size))
                {
                    var bytes = Marshal.ReadInt32(buffer);
                    return Marshal.PtrToStringUni(buffer + sizeof(int), bytes / sizeof(char));
                }
                if (Marshal.GetLastWin32Error() != Kernel32.ERROR_MORE_DATA) return null;
                size = sizeof(int) + Marshal.ReadInt32(buffer) + sizeof(char);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        return null;
    }

    // FILE_RENAME_INFORMATION and FILE_LINK_INFORMATION share one layout, as the x64 headers
    // lay it out: the replace flag at byte 0, the directory handle at 8, the name's length in
    // bytes at 16 and the name from 20.
    private const int NameInformationDirectoryOffset = 8;
    private const int NameInformationLengthOffset = 16;
    private const int NameInformationNameOffset = 20;

    /// <summary>
    /// A buffer laid out as FILE_RENAME_INFORMATION and FILE_LINK_INFORMATION are, holding
    /// <paramref name="name"/> and, where <paramref name="replace"/> is true, the flag saying
    /// that a file or link already at the name is replaced. It starts zeroed, which is the
    /// flag saying that nothing is replaced and a null directory handle; a caller with a
    /// directory writes its handle in. The caller frees it.
    /// </summary>
    private static unsafe IntPtr NameInformation(string name, bool replace, out int size)
    {
        var nameBytes = name.Length * sizeof(char);
        size = Math.Max(
            NameInformationNameOffset + nameBytes + sizeof(char),
            NameInformationNameOffset + sizeof(int) + IntPtr.Size);
        var buffer = Marshal.AllocHGlobal(size);
        new Span<byte>((void*)buffer, size).Clear();
        if (replace) Marshal.WriteByte(buffer, 1);
        Marshal.WriteInt32(buffer, NameInformationLengthOffset, nameBytes);
        fixed (char* characters = name)
            Buffer.MemoryCopy(characters, (byte*)buffer + NameInformationNameOffset, nameBytes, nameBytes);
        return buffer;
    }

    /// <summary>
    /// Opens the child folder <paramref name="leaf"/> inside <paramref name="directory"/>
    /// to remove it: for listing and reading its owner and list, and with delete access,
    /// resolved against that handle and without following a link in <paramref name="leaf"/>.
    /// Null where it cannot be opened, is not a folder, or is a reparse point.
    /// <paramref name="heldElsewhere"/> is true where the open was refused because another
    /// handle on the folder shares no delete, as <see cref="CreateChildFolderHeld"/>'s does,
    /// and <paramref name="absent"/> where nothing is at the name.
    /// </summary>
    internal static SafeFileHandle? OpenChildFolderToRemove(
        SafeFileHandle directory, string leaf, out bool heldElsewhere, out bool absent)
    {
        var child = OpenChildFolderNoFollow(directory, leaf, Ntdll.FILE_GENERIC_READ | Ntdll.DELETE, out var status);
        heldElsewhere = status == STATUS_SHARING_VIOLATION;
        absent = status == STATUS_OBJECT_NAME_NOT_FOUND;
        return child;
    }

    private const int STATUS_SHARING_VIOLATION = unchecked((int)0xC0000043);

    /// <summary>
    /// Removes the folder <paramref name="folder"/> names, through that handle, where it is
    /// empty, the handle having been opened with delete access. Answers false where
    /// anything is still inside it or Windows refuses.
    /// </summary>
    internal static bool TryRemoveEmptyFolder(SafeFileHandle folder) => DeleteByHandle(folder);

    /// <summary>
    /// The volume serial number and 128-bit file ID of the file or folder
    /// <paramref name="handle"/> names (<see cref="FileIdentity"/>), which tell it from every
    /// other on its volume while it exists, ReFS included, where the 64-bit index
    /// <see cref="Kernel32.GetFileInformationByHandle"/> gives does not. Null where they
    /// cannot be read.
    /// </summary>
    internal static FileIdentity? IdOf(SafeFileHandle handle) =>
        Kernel32.GetFileInformationByHandleEx(
            handle, Kernel32.FileIdInfo, out var info,
            (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.FILE_ID_INFO>())
            ? new FileIdentity(info.VolumeSerialNumber, info.FileIdLow, info.FileIdHigh)
            : null;

    private static unsafe SafeFileHandle? OpenChildNoFollow(
        SafeFileHandle directory, string leaf, uint access, uint share, uint disposition, uint options,
        IntPtr securityDescriptor, out int status)
    {
        status = 0;
        if (string.IsNullOrEmpty(leaf)) return null;

        var refTaken = false;
        try
        {
            directory.DangerousAddRef(ref refTaken);
            var root = directory.DangerousGetHandle();

            fixed (char* buffer = leaf)
            {
                var name = new Ntdll.UNICODE_STRING
                {
                    Length = (ushort)(leaf.Length * sizeof(char)),
                    MaximumLength = (ushort)(leaf.Length * sizeof(char)),
                    Buffer = (IntPtr)buffer,
                };
                var attributes = new Ntdll.OBJECT_ATTRIBUTES
                {
                    Length = (uint)sizeof(Ntdll.OBJECT_ATTRIBUTES),
                    RootDirectory = root,
                    ObjectName = (IntPtr)(&name),
                    Attributes = Ntdll.OBJ_CASE_INSENSITIVE,
                    SecurityDescriptor = securityDescriptor,
                    SecurityQualityOfService = IntPtr.Zero,
                };

                status = Ntdll.NtCreateFile(
                    out var child, access | Ntdll.SYNCHRONIZE, in attributes, out _, IntPtr.Zero,
                    0, share, disposition,
                    options | Ntdll.FILE_SYNCHRONOUS_IO_NONALERT, IntPtr.Zero, 0);
                return status < 0 ? null : new SafeFileHandle(child, ownsHandle: true);
            }
        }
        finally
        {
            if (refTaken) directory.DangerousRelease();
        }
    }

    /// <summary>
    /// Removes the plain file <paramref name="leaf"/> inside <paramref name="directory"/>
    /// through a handle. Leaves, and answers false, where the child cannot be opened,
    /// its attributes cannot be read, or it is a reparse point; removes it and answers
    /// true otherwise.
    /// </summary>
    internal static bool TryRemoveChildFile(SafeFileHandle directory, string leaf)
    {
        using var child = OpenChildNoFollow(
            directory, leaf,
            Ntdll.DELETE | Kernel32.FILE_READ_ATTRIBUTES, Ntdll.FILE_OPEN,
            Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
        if (child is null) return false;

        if (!Kernel32.GetFileInformationByHandle(child, out var info)
            || (info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0)
            return false;

        return DeleteByHandle(child);
    }

    /// <summary>
    /// Removes the child folder <paramref name="leaf"/> inside <paramref name="directory"/>
    /// through a handle, where it is empty. Answers false where it cannot be opened or
    /// anything is still inside it.
    /// </summary>
    internal static bool TryRemoveEmptyChildFolder(SafeFileHandle directory, string leaf)
    {
        using var child = OpenChildFolderNoFollow(
            directory, leaf, Ntdll.DELETE | Kernel32.FILE_READ_ATTRIBUTES, out _);
        return child is not null && DeleteByHandle(child);
    }

    /// <summary>
    /// Opens the child folder <paramref name="leaf"/> inside <paramref name="directory"/>
    /// for listing, resolved against that handle and without following a link in
    /// <paramref name="leaf"/>. Null where it cannot be opened, is not a folder, or is a
    /// reparse point.
    /// </summary>
    internal static SafeFileHandle? OpenChildFolderNoFollow(SafeFileHandle directory, string leaf) =>
        OpenChildFolderNoFollow(directory, leaf, Ntdll.FILE_GENERIC_READ, out _);

    /// <summary>
    /// The same, with <paramref name="access"/>, reporting the NTSTATUS the open returned in
    /// <paramref name="status"/>.
    /// </summary>
    internal static SafeFileHandle? OpenChildFolderNoFollow(SafeFileHandle directory, string leaf, uint access, out int status)
    {
        var child = OpenChildNoFollow(
            directory, leaf, access, Ntdll.FILE_OPEN,
            Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_DIRECTORY_FILE, out status);
        if (child is null) return null;

        if (!Kernel32.GetFileInformationByHandle(child, out var info)
            || (info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0)
        {
            child.Dispose();
            return null;
        }
        return child;
    }

    /// <summary>
    /// Opens the child folder <paramref name="leaf"/> inside <paramref name="directory"/>
    /// for listing, as <see cref="OpenChildFolderNoFollow(SafeFileHandle, string)"/> does,
    /// and with <paramref name="create"/> makes it where nothing is at the name. Null with
    /// <paramref name="isLink"/> true where a reparse point is at the name, and otherwise
    /// null with the Win32 cause in <paramref name="failureCode"/> where the open fails.
    /// </summary>
    internal static SafeFileHandle? OpenOrMakeChildFolderNoFollow(
        SafeFileHandle directory, string leaf, bool create, out bool isLink, out int failureCode)
    {
        isLink = false;
        failureCode = 0;
        var child = OpenChildNoFollow(
            directory, leaf, Ntdll.FILE_GENERIC_READ, create ? Ntdll.FILE_OPEN_IF : Ntdll.FILE_OPEN,
            Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_DIRECTORY_FILE, out var status);
        if (child is null)
        {
            failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
            return null;
        }

        if (!Kernel32.GetFileInformationByHandle(child, out var info))
            failureCode = Marshal.GetLastWin32Error();
        else if ((info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0)
            isLink = true;
        else
            return child;

        child.Dispose();
        return null;
    }

    /// <summary>
    /// Removes the folder at the end of <paramref name="names"/>, found by walking
    /// <paramref name="names"/> down from <paramref name="directory"/>: each name is
    /// opened relative to the folder before it, never by a path and never through a link,
    /// and the last is removed through <see cref="TryRemoveEmptyChildFolder"/>. Answers
    /// false, and removes nothing, where any folder on the way is absent, is a reparse
    /// point or is not a folder, or the last has anything in it.
    /// </summary>
    internal static bool TryRemoveEmptyDescendantFolder(SafeFileHandle directory, IReadOnlyList<string> names)
    {
        if (names.Count == 0) return false;

        var held = new List<SafeFileHandle>();
        try
        {
            var current = directory;
            for (var i = 0; i < names.Count - 1; i++)
            {
                var next = OpenChildFolderNoFollow(current, names[i]);
                if (next is null) return false;
                held.Add(next);
                current = next;
            }
            return TryRemoveEmptyChildFolder(current, names[^1]);
        }
        finally
        {
            foreach (var handle in held) handle.Dispose();
        }
    }

    /// <summary>The access the write probe's create asks for: to write the file and to delete it.</summary>
    internal const uint ProbeAccess = Ntdll.FILE_WRITE_DATA | Ntdll.DELETE;

    /// <summary>The options the write probe's create passes: a file, removed as its handle closes.</summary>
    internal const uint ProbeOptions = Ntdll.FILE_NON_DIRECTORY_FILE | Ntdll.FILE_DELETE_ON_CLOSE;

    /// <summary>
    /// The access the write probe's second open asks for: the rights GENERIC_READ maps
    /// to on a file. So the file's bytes are asked for, not its attributes alone, which
    /// any account that can list the folder is granted on every file in it.
    /// </summary>
    internal const uint ReadBackAccess = Ntdll.FILE_GENERIC_READ;

    /// <summary>The options the write probe's second open passes: a file, opened as itself where it is a link.</summary>
    internal const uint ReadBackOptions = Ntdll.FILE_NON_DIRECTORY_FILE | Ntdll.FILE_OPEN_REPARSE_POINT;

    /// <summary>
    /// Whether <paramref name="folder"/> accepts a file and lets it be read back, tested
    /// through a handle opened on the folder. A random-named child is created relative
    /// to that handle, asking for the right to write it and the right to delete it, and
    /// is removed as the handle closes, so the probe leaves nothing behind. While that
    /// handle is open the child is opened a second time for reading, asking for
    /// <see cref="ReadBackAccess"/>.
    /// <para>
    /// The create is granted whatever the new file's inherited list says, because a
    /// create receives the access it asks for once the folder allows the add. The
    /// second open is checked against that list, which is the one a file copied into
    /// the folder from another volume takes. So a folder whose files cannot be read
    /// fails at the second open, and a folder whose files can be read and not deleted
    /// passes.
    /// </para>
    /// False where the folder cannot be opened, the create is refused, or the second
    /// open fails for any cause, with <paramref name="refusal"/> naming the step and
    /// whether Windows refused access there. Only STATUS_ACCESS_DENIED counts as a
    /// refusal of access; any other failure, such as a sharing violation from another
    /// program that opened the new file first, is named as a failure of that step.
    /// </summary>
    internal static bool TryProbeWritable(string folder, out int failureCode, out WriteProbeRefusal refusal)
    {
        refusal = WriteProbeRefusal.None;
        using var dir = OpenDirectoryFollow(folder, out failureCode);
        if (dir is null)
        {
            refusal = WriteProbeRefusal.FolderOpen;
            return false;
        }

        var leaf = Path.GetRandomFileName();
        using var probe = OpenChildNoFollow(
            dir, leaf, ProbeAccess, Ntdll.FILE_CREATE, ProbeOptions, out var status);
        if (probe is null)
        {
            failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
            refusal = IsAccessRefusal(status)
                ? WriteProbeRefusal.CreateRefusedAccess : WriteProbeRefusal.CreateFailed;
            return false;
        }

        using var readBack = OpenChildNoFollow(
            dir, leaf, ReadBackAccess, Ntdll.FILE_OPEN, ReadBackOptions, out status);
        if (readBack is null)
        {
            failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
            refusal = IsAccessRefusal(status)
                ? WriteProbeRefusal.ReadBackRefusedAccess : WriteProbeRefusal.ReadBackFailed;
            return false;
        }
        return true;
    }

    /// <summary>
    /// Whether the NTSTATUS a failed step of the probe returned says Windows refused the
    /// account access. Only STATUS_ACCESS_DENIED does; a sharing violation or any other
    /// failure says nothing about the folder's permissions.
    /// </summary>
    internal static bool IsAccessRefusal(int status) => status == STATUS_ACCESS_DENIED;

    /// <summary>The access the discard's open of the copy asks for: to delete it and to read and write its attributes.</summary>
    internal const uint DiscardAccess = Ntdll.DELETE | Kernel32.FILE_READ_ATTRIBUTES | Kernel32.FILE_WRITE_ATTRIBUTES;

    /// <summary>The options the discard's open passes: a file, opened as itself where it is a link.</summary>
    internal const uint DiscardOptions = Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE;

    /// <summary>
    /// Removes the plain file <paramref name="leaf"/> inside <paramref name="folder"/>,
    /// opening the folder first and removing the file through that handle
    /// (<see cref="TryDiscardChildCopy(SafeFileHandle, string, out int)"/>). False where
    /// the folder will not open.
    /// </summary>
    internal static bool TryDiscardChildCopy(string folder, string leaf, out int failureCode)
    {
        using var dir = OpenDirectoryFollow(folder, out failureCode);
        return dir is not null && TryDiscardChildCopy(dir, leaf, out failureCode);
    }

    /// <summary>
    /// Removes the plain file <paramref name="leaf"/> inside the folder
    /// <paramref name="dir"/> is open on, a read-only one included. The system is asked to ignore the
    /// read-only attribute, so the copy goes without its attributes being touched and a
    /// delete that fails leaves it as it was; where the system does not take that form,
    /// the attribute is cleared for the older delete and put back if that delete fails.
    /// Answers true where the file is gone, which includes where it was not there to
    /// begin with, so a copy that was never made is not reported as a copy that would
    /// not go. False where the file is present and could not be removed, is a reparse
    /// point, or is a folder, which is left in place.
    /// </summary>
    internal static bool TryDiscardChildCopy(SafeFileHandle dir, string leaf, out int failureCode) =>
        TryDiscardChild(dir, leaf, onlyIfEmpty: false, out failureCode);

    /// <summary>
    /// <see cref="TryDiscardChildCopy(SafeFileHandle, string, out int)"/>, removing the file
    /// only where it is empty: one that holds anything is left, and answered false with
    /// ERROR_FILE_EXISTS.
    /// </summary>
    internal static bool TryDiscardEmptyChild(SafeFileHandle dir, string leaf, out int failureCode) =>
        TryDiscardChild(dir, leaf, onlyIfEmpty: true, out failureCode);

    private static bool TryDiscardChild(SafeFileHandle dir, string leaf, bool onlyIfEmpty, out int failureCode)
    {
        failureCode = 0;
        // A file removed only where it is empty is held sharing reading alone, so nothing
        // writes to it between its size being read and its removal.
        using var child = OpenChildNoFollow(
            dir, leaf, DiscardAccess, onlyIfEmpty ? Kernel32.FILE_SHARE_READ : Kernel32.FILE_SHARE_ALL,
            Ntdll.FILE_OPEN, DiscardOptions, IntPtr.Zero, out var status);
        if (child is null)
        {
            if (status == STATUS_OBJECT_NAME_NOT_FOUND || status == STATUS_OBJECT_PATH_NOT_FOUND)
                return true;
            // A folder at the copy's name is recorded as ERROR_DIRECTORY_NOT_SUPPORTED
            // rather than the access-denied code the open's status maps to.
            failureCode = status == STATUS_FILE_IS_A_DIRECTORY
                ? Kernel32.ERROR_DIRECTORY_NOT_SUPPORTED
                : (int)Ntdll.RtlNtStatusToDosError(status);
            return false;
        }

        if (!Kernel32.GetFileInformationByHandle(child, out var info))
        {
            failureCode = Marshal.GetLastWin32Error();
            return false;
        }

        // The read succeeded, so the last error says nothing about this child.
        if ((info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0)
        {
            failureCode = Kernel32.ERROR_REPARSE_POINT_ENCOUNTERED;
            return false;
        }

        // Read through the handle the delete goes through, so the file judged is the file removed.
        if (onlyIfEmpty && (info.nFileSizeHigh != 0 || info.nFileSizeLow != 0))
        {
            failureCode = Kernel32.ERROR_FILE_EXISTS;
            return false;
        }

        if (DeleteByHandle(child, info.dwFileAttributes)) return true;

        // The cause the disposition call itself left.
        failureCode = Marshal.GetLastWin32Error();
        return false;
    }

    private static unsafe bool SetAttributesByHandle(SafeFileHandle handle, uint attributes)
    {
        // Only the attributes SetFileAttributes can set are written. A FILE_BASIC_INFO
        // FileAttributes of zero leaves the attributes unchanged so, where nothing is
        // left to set, the file is marked normal instead.
        attributes &= FILE_ATTRIBUTE_VALID_SET_FLAGS;
        if (attributes == 0) attributes = FILE_ATTRIBUTE_NORMAL;
        var basic = new Kernel32.FILE_BASIC_INFO { FileAttributes = attributes };
        return Kernel32.SetFileBasicInfoByHandle(
            handle, Kernel32.FileBasicInfo, in basic, (uint)sizeof(Kernel32.FILE_BASIC_INFO));
    }

    private const uint FILE_ATTRIBUTE_READONLY = 0x00000001;
    private const uint FILE_ATTRIBUTE_NORMAL = 0x00000080;

    /// <summary>Archive, hidden, normal, not content indexed, offline, read-only, system and temporary.</summary>
    private const uint FILE_ATTRIBUTE_VALID_SET_FLAGS = 0x000031A7;
    private const int STATUS_OBJECT_NAME_NOT_FOUND = unchecked((int)0xC0000034);
    private const int STATUS_OBJECT_PATH_NOT_FOUND = unchecked((int)0xC000003A);
    private const int STATUS_ACCESS_DENIED = unchecked((int)0xC0000022);
    private const int STATUS_FILE_IS_A_DIRECTORY = unchecked((int)0xC00000BA);

    /// <summary>
    /// Whether <paramref name="error"/>, the answer to the POSIX disposition, says the
    /// system or the file system does not take that form, so that the older one is
    /// tried. Every other answer is a refusal.
    /// </summary>
    internal static bool PosixFormIsNotTaken(int error) =>
        error is Kernel32.ERROR_INVALID_PARAMETER or Kernel32.ERROR_NOT_SUPPORTED or Kernel32.ERROR_INVALID_FUNCTION;

    /// <summary>
    /// Deletes the file or empty folder <paramref name="handle"/> names. Where
    /// <paramref name="fileAttributes"/> is given, the file may be read-only and these
    /// are its attributes: for a read-only file the POSIX form asks the system to ignore
    /// the attribute, and the older form has it cleared and put back if the delete fails.
    /// </summary>
    private static bool DeleteByHandle(SafeFileHandle handle, uint? fileAttributes = null) =>
        MarkByHandle(handle, fileAttributes, out _);

    /// <summary>
    /// Marks the name <paramref name="handle"/> was opened through to go when that handle
    /// closes. From then on Windows refuses every new open of that name, a read of its
    /// attributes by path included, while a listing of the folder, or a search for the name,
    /// still shows it and the file is whole, until the mark is taken off
    /// (<see cref="ClearDeleteMark"/>) or the handle closes. The mark is held in memory and nowhere on disk, so a power cut forgets it and
    /// the file is in its place after the restart. A process that ends with the mark on, a
    /// killed one included, has its handles closed by Windows, and the name then goes as if
    /// the handle had been closed.
    ///
    /// <paramref name="attributes"/> are the file's, read through the handle. The POSIX form
    /// is tried first, asking Windows to ignore the read-only attribute of a read-only file.
    /// Where Windows or the file system does not take it, or Windows does not take the
    /// flag that ignores read-only, which came after the form, the older form is set, with a
    /// read-only attribute cleared for it and put back if the mark is refused. The cleared
    /// attribute stays cleared while that mark stands and after it is taken off; the caller
    /// puts it back (<see cref="PutReadOnlyBack"/>) once no other name of the file is still to
    /// be marked, since marking a read-only name in the older form clears it again.
    ///
    /// <paramref name="mark"/> says which form was set, and is <see cref="DeleteMark.None"/>
    /// where the answer is false. The last error after a false answer is the mark's own.
    /// </summary>
    internal static bool MarkForDelete(SafeFileHandle handle, uint attributes, out DeleteMark mark) =>
        MarkByHandle(handle, attributes, out mark);

    /// <summary>
    /// Takes off a mark <see cref="MarkForDelete"/> set in the form <paramref name="mark"/>,
    /// through the same handle, so that the name stays when the handle closes, and Windows
    /// lets in opens of it again at once, as far as the handle's sharing allows. Nothing on
    /// disk changes: the file's bytes, times and
    /// attributes are as they were before the mark, except a read-only attribute the older
    /// form cleared, which <see cref="PutReadOnlyBack"/> puts back. True for
    /// <see cref="DeleteMark.None"/>, which has nothing to take off. The last error after a
    /// false answer is the call's own, with the mark still on.
    /// </summary>
    internal static unsafe bool ClearDeleteMark(SafeFileHandle handle, DeleteMark mark)
    {
        switch (mark)
        {
            case DeleteMark.Posix:
                var posix = new Kernel32.FILE_DISPOSITION_INFO_EX { Flags = 0 };
                return Kernel32.SetFileDispositionInfoEx(
                    handle, Kernel32.FileDispositionInfoEx, in posix, (uint)sizeof(Kernel32.FILE_DISPOSITION_INFO_EX));
            case DeleteMark.Older:
                var plain = new Kernel32.FILE_DISPOSITION_INFO { DeleteFile = 0 };
                return Kernel32.SetFileDispositionInfo(
                    handle, Kernel32.FileDispositionInfo, in plain, (uint)sizeof(Kernel32.FILE_DISPOSITION_INFO));
            default:
                return true;
        }
    }

    /// <summary>
    /// Whether a delete is pending on the name <paramref name="handle"/> was opened through:
    /// true while a mark set through any handle on that name is on, and false once it has been
    /// taken off, through this handle or another one opened on the name with the right to
    /// delete. Null where Windows will not say.
    /// </summary>
    internal static bool? IsMarkedForDelete(SafeFileHandle handle) =>
        Kernel32.GetFileStandardInfoByHandle(
            handle, Kernel32.FileStandardInfo, out var info,
            (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.FILE_STANDARD_INFO>())
            ? info.DeletePending != 0
            : null;

    /// <summary>
    /// Sets the read-only attribute of the file <paramref name="handle"/> names, keeping
    /// the attributes it has now, for a file whose attribute the older form of
    /// <see cref="MarkForDelete"/> cleared. The handle needs the right to write attributes.
    /// False where Windows refuses, with its error as the last error.
    /// </summary>
    internal static bool PutReadOnlyBack(SafeFileHandle handle)
    {
        if (!Kernel32.GetFileInformationByHandle(handle, out var info)) return false;
        return SetAttributesByHandle(handle, (info.dwFileAttributes & ~FILE_ATTRIBUTE_NORMAL) | FILE_ATTRIBUTE_READONLY);
    }

    private static unsafe bool MarkByHandle(SafeFileHandle handle, uint? fileAttributes, out DeleteMark mark)
    {
        mark = DeleteMark.None;
        var flags = Kernel32.FILE_DISPOSITION_FLAG_DELETE | Kernel32.FILE_DISPOSITION_FLAG_POSIX_SEMANTICS;
        if (fileAttributes is { } given && (given & FILE_ATTRIBUTE_READONLY) != 0)
            flags |= Kernel32.FILE_DISPOSITION_FLAG_IGNORE_READONLY_ATTRIBUTE;
        var posix = new Kernel32.FILE_DISPOSITION_INFO_EX { Flags = flags };
        if (Kernel32.SetFileDispositionInfoEx(
                handle, Kernel32.FileDispositionInfoEx, in posix, (uint)sizeof(Kernel32.FILE_DISPOSITION_INFO_EX)))
        {
            mark = DeleteMark.Posix;
            return true;
        }

        // A Windows build or file system that does not take the POSIX form is
        // answered with one of the codes below, and the older form is tried. Any other
        // answer is a refusal and stays one: the older form takes effect when the last
        // handle closes, so with another program holding the file open it would answer
        // success while the name is still there.
        if (!PosixFormIsNotTaken(Marshal.GetLastWin32Error())) return false;

        var older = fileAttributes is { } attributes
            ? DeleteClearingReadOnly(handle, attributes)
            : DeleteByPlainForm(handle);
        if (older) mark = DeleteMark.Older;
        return older;
    }

    private static unsafe bool DeleteByPlainForm(SafeFileHandle handle)
    {
        var plain = new Kernel32.FILE_DISPOSITION_INFO { DeleteFile = 1 };
        return Kernel32.SetFileDispositionInfo(
            handle, Kernel32.FileDispositionInfo, in plain, (uint)sizeof(Kernel32.FILE_DISPOSITION_INFO));
    }

    /// <summary>
    /// The older delete of a file whose attributes are <paramref name="attributes"/>,
    /// with the read-only attribute cleared for it and put back if the delete call
    /// fails. The last error after a false answer is the delete's own.
    /// </summary>
    internal static bool DeleteClearingReadOnly(SafeFileHandle handle, uint attributes)
    {
        if ((attributes & FILE_ATTRIBUTE_READONLY) == 0) return DeleteByPlainForm(handle);

        SetAttributesByHandle(handle, attributes & ~FILE_ATTRIBUTE_READONLY);
        if (DeleteByPlainForm(handle)) return true;

        var error = Marshal.GetLastWin32Error();
        // The attributes as they are now, with read-only put back.
        var current = Kernel32.GetFileInformationByHandle(handle, out var info)
            ? info.dwFileAttributes : attributes & ~FILE_ATTRIBUTE_READONLY;
        SetAttributesByHandle(handle, (current & ~FILE_ATTRIBUTE_NORMAL) | FILE_ATTRIBUTE_READONLY);
        Kernel32.SetLastError(unchecked((uint)error));
        return false;
    }
}

/// <summary>The form in which <see cref="DirectoryGuard.MarkForDelete"/> marked a name to go.</summary>
internal enum DeleteMark
{
    /// <summary>No mark is on. First member so that it is what the type's own zero carries.</summary>
    None,

    /// <summary>
    /// The POSIX form: the name goes as the marking handle closes, whatever other handles
    /// are open on the file.
    /// </summary>
    Posix,

    /// <summary>
    /// The older form, for a Windows build or file system that does not take the POSIX form:
    /// the name goes once the last handle opened through it has closed.
    /// </summary>
    Older,
}
