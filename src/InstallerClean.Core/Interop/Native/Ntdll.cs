using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Interop.Native;

/// <summary>
/// P/Invoke surface for ntdll.dll, declared as <see cref="Kernel32"/>'s are, and loaded
/// from System32 like every other library here.
/// </summary>
/// <remarks>
/// Declared because the Win32 CreateFile cannot open a child by a name resolved
/// against an already-open directory handle: it takes a full path and resolves every
/// component of it afresh. <see cref="NtCreateFile"/> takes a leaf name and a
/// RootDirectory handle in its <see cref="OBJECT_ATTRIBUTES"/>, so the kernel resolves
/// the leaf against the directory the handle already names rather than against a path
/// string. A caller that opened the directory, read its owner and list, and found them
/// its own can then reach each child through that handle, and a folder put in the
/// directory's place under its name afterwards is not on the path the kernel walks.
///
/// <see cref="NtQueryMutant"/> is declared because Win32 reads a mutex's state only by
/// waiting on it, and a wait that succeeds owns the mutex.
/// </remarks>
internal static class Ntdll
{
    private const string Library = "ntdll.dll";

    /// <summary>
    /// Opens or creates a file or directory. The handle comes back as a raw value the
    /// caller wraps in a <see cref="SafeFileHandle"/>. The return value is an NTSTATUS,
    /// zero or above for success and negative for a failure the caller treats as "not
    /// opened".
    /// </summary>
    [DllImport(Library, EntryPoint = "NtCreateFile", ExactSpelling = true)]
    public static extern int NtCreateFile(
        out IntPtr FileHandle,
        uint DesiredAccess,
        in OBJECT_ATTRIBUTES ObjectAttributes,
        out IO_STATUS_BLOCK IoStatusBlock,
        IntPtr AllocationSize,
        uint FileAttributes,
        uint ShareAccess,
        uint CreateDisposition,
        uint CreateOptions,
        IntPtr EaBuffer,
        uint EaLength);

    /// <summary>
    /// Sets one class of information on the file <paramref name="FileHandle"/> names.
    /// Declared for <see cref="FileRenameInformation"/> and <see cref="FileLinkInformation"/>,
    /// whose buffers hold a handle to the directory the new name is relative to: the Win32
    /// call that takes a rename's buffer turns the name into a full path first, and has no
    /// class for a link at all, so only this one renames a file into, or makes a second
    /// name for it in, the directory a handle names. The return value is an NTSTATUS.
    /// </summary>
    [DllImport(Library, EntryPoint = "NtSetInformationFile", ExactSpelling = true)]
    public static extern int NtSetInformationFile(
        SafeFileHandle FileHandle,
        out IO_STATUS_BLOCK IoStatusBlock,
        IntPtr FileInformation,
        uint Length,
        int FileInformationClass);

    /// <summary>FileRenameInformation of FILE_INFORMATION_CLASS.</summary>
    public const int FileRenameInformation = 10;

    /// <summary>FileLinkInformation of FILE_INFORMATION_CLASS.</summary>
    public const int FileLinkInformation = 11;

    /// <summary>
    /// Fills <paramref name="FileInformation"/> with the next entries of the folder
    /// <paramref name="FileHandle"/> lists, as records of the kind
    /// <paramref name="FileInformationClass"/> names, each pointing at the next. The return
    /// value is an NTSTATUS: <see cref="STATUS_NO_MORE_FILES"/> once the listing is done.
    /// </summary>
    [DllImport(Library, EntryPoint = "NtQueryDirectoryFile", ExactSpelling = true)]
    public static extern int NtQueryDirectoryFile(
        SafeFileHandle FileHandle,
        IntPtr Event,
        IntPtr ApcRoutine,
        IntPtr ApcContext,
        out IO_STATUS_BLOCK IoStatusBlock,
        IntPtr FileInformation,
        uint Length,
        int FileInformationClass,
        byte ReturnSingleEntry,
        IntPtr FileName,
        byte RestartScan);

    /// <summary>The record kind of <see cref="FILE_FULL_DIR_INFORMATION"/> (FILE_INFORMATION_CLASS).</summary>
    public const int FileFullDirectoryInformation = 2;

    public const int STATUS_SUCCESS = 0;
    public const int STATUS_NO_MORE_FILES = unchecked((int)0x80000006);
    public const int STATUS_FILE_NOT_FOUND = unchecked((int)0xC000000F);

    /// <summary>
    /// One entry of a folder listing as <see cref="NtQueryDirectoryFile"/> writes it: the
    /// times are FILETIMEs, the name is <see cref="FileNameLength"/> bytes of UTF-16 starting
    /// at <see cref="FileName"/>, and the next record is <see cref="NextEntryOffset"/> bytes
    /// on, or none where it is 0.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct FILE_FULL_DIR_INFORMATION
    {
        public uint NextEntryOffset;
        public uint FileIndex;
        public long CreationTime;
        public long LastAccessTime;
        public long LastWriteTime;
        public long ChangeTime;
        public long EndOfFile;
        public long AllocationSize;
        public uint FileAttributes;
        public uint FileNameLength;
        public uint EaSize;
        public ushort FileName;
    }

    /// <summary>
    /// Reads the state of the mutex <paramref name="MutantHandle"/> names into
    /// <paramref name="MutantInformation"/>, without waiting on it, so the caller does not
    /// come to own the mutex. The handle carries the right 0x0001, which the Win32 headers
    /// name MUTEX_MODIFY_STATE and <c>Mutex.OpenExisting</c> asks for. The return value is
    /// an NTSTATUS, zero or above for success.
    /// </summary>
    [DllImport(Library, EntryPoint = "NtQueryMutant", ExactSpelling = true)]
    public static extern int NtQueryMutant(
        SafeWaitHandle MutantHandle,
        int MutantInformationClass,
        out MUTANT_BASIC_INFORMATION MutantInformation,
        uint MutantInformationLength,
        IntPtr ReturnLength);

    /// <summary>The record kind of <see cref="MUTANT_BASIC_INFORMATION"/> (MUTANT_INFORMATION_CLASS).</summary>
    public const int MutantBasicInformation = 0;

    /// <summary>
    /// A mutex's state as <see cref="NtQueryMutant"/> writes it.
    /// <see cref="CurrentCount"/> is 1 while no thread owns the mutex and 0 or below while
    /// one does, falling by one each time the owner takes it again.
    /// <see cref="OwnedByCaller"/> is nonzero where the owner is the calling thread, and
    /// <see cref="AbandonedState"/> where the last owner ended without releasing it.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct MUTANT_BASIC_INFORMATION
    {
        public int CurrentCount;
        public byte OwnedByCaller;
        public byte AbandonedState;
    }

    /// <summary>What a create that takes only a free name answers where something has the name.</summary>
    public const int STATUS_OBJECT_NAME_COLLISION = unchecked((int)0xC0000035);

    /// <summary>The Win32 error a failing NTSTATUS maps to, so a handle open that an
    /// NTSTATUS refused is recorded with a cause the rest of the code reads.</summary>
    [DllImport(Library, EntryPoint = "RtlNtStatusToDosError", ExactSpelling = true)]
    public static extern uint RtlNtStatusToDosError(int Status);

    /// <summary>
    /// A counted UTF-16 string, as ntdll takes names. <see cref="Buffer"/> points at
    /// memory the caller keeps alive and pinned for the call; the two lengths are byte
    /// counts, the terminator excluded.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct UNICODE_STRING
    {
        public ushort Length;
        public ushort MaximumLength;
        public IntPtr Buffer;
    }

    /// <summary>
    /// What an ntdll open is told to resolve against. <see cref="RootDirectory"/> is
    /// the directory handle a relative name is resolved from, and
    /// <see cref="ObjectName"/> points at the <see cref="UNICODE_STRING"/> leaf. The
    /// two descriptor pointers are left null here.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct OBJECT_ATTRIBUTES
    {
        public uint Length;
        public IntPtr RootDirectory;
        public IntPtr ObjectName;
        public uint Attributes;
        public IntPtr SecurityDescriptor;
        public IntPtr SecurityQualityOfService;
    }

    /// <summary>The result block an ntdll call fills; its fields are not read here.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct IO_STATUS_BLOCK
    {
        public IntPtr StatusOrPointer;
        public IntPtr Information;
    }

    /// <summary>Names match without regard to case, as the file system does.</summary>
    public const uint OBJ_CASE_INSENSITIVE = 0x00000040;

    /// <summary>Open the object where it exists, and fail where it does not.</summary>
    public const uint FILE_OPEN = 0x00000001;

    /// <summary>Create the object, and fail where one already has the name.</summary>
    public const uint FILE_CREATE = 0x00000002;

    /// <summary>Open the object where it exists, and create it where it does not.</summary>
    public const uint FILE_OPEN_IF = 0x00000003;

    /// <summary>Open the object as itself where it is a reparse point, never its target.</summary>
    public const uint FILE_OPEN_REPARSE_POINT = 0x00200000;

    /// <summary>Fail unless the object is a directory.</summary>
    public const uint FILE_DIRECTORY_FILE = 0x00000001;

    /// <summary>Fail where the object is a directory.</summary>
    public const uint FILE_NON_DIRECTORY_FILE = 0x00000040;

    /// <summary>Complete the call before returning, so the handle can be used at once.</summary>
    public const uint FILE_SYNCHRONOUS_IO_NONALERT = 0x00000020;

    /// <summary>Remove the object when the handle that created it closes.</summary>
    public const uint FILE_DELETE_ON_CLOSE = 0x00001000;

    /// <summary>The right to delete, and the right synchronous use needs.</summary>
    public const uint DELETE = 0x00010000;
    public const uint SYNCHRONIZE = 0x00100000;

    /// <summary>The right to write a file's bytes, which the write probe's create takes.</summary>
    public const uint FILE_WRITE_DATA = 0x00000002;

    /// <summary>The right to read a file's bytes.</summary>
    public const uint FILE_READ_DATA = 0x00000001;

    /// <summary>
    /// The rights GENERIC_READ maps to on a file: its bytes, its extended attributes,
    /// its attributes, its security descriptor other than the audit list, and SYNCHRONIZE.
    /// </summary>
    public const uint FILE_GENERIC_READ = 0x00120089;
}
