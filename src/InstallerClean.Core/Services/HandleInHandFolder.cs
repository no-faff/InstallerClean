using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Services;

/// <summary>
/// The app's <see cref="IInHandFolder"/>: every act on a file is made through a handle
/// opened on that file, so what is renamed, put back or deleted is the file that was
/// opened and checked, whatever has happened to its name since.
/// </summary>
internal sealed class HandleInHandFolder : IInHandFolder
{
    private const int STATUS_OBJECT_NAME_COLLISION = unchecked((int)0xC0000035);

    // The answers Windows gives while a folder is being removed, or once it has gone.
    private const int STATUS_OBJECT_NAME_NOT_FOUND = unchecked((int)0xC0000034);
    private const int STATUS_OBJECT_PATH_NOT_FOUND = unchecked((int)0xC000003A);
    private const int STATUS_DELETE_PENDING = unchecked((int)0xC0000056);
    private const int STATUS_FILE_DELETED = unchecked((int)0xC0000123);

    // The answer to an open of a non-directory file where a folder has the name.
    private const int STATUS_FILE_IS_A_DIRECTORY = unchecked((int)0xC00000BA);

    /// <summary>
    /// How many times <see cref="OpenBatch"/> makes the temporary folder and the batch's
    /// folder inside it, and how long it waits between two tries.
    ///
    /// A SCAN IN ANOTHER PROCESS REMOVES THE TEMPORARY FOLDER WHERE IT FINDS IT EMPTY
    /// (<see cref="OpenLeft"/>), and can find it so between this making it and this
    /// making the batch's folder inside it. The batch's folder then fails to be made, for
    /// no reason of the batch's own, and both are made again.
    /// </summary>
    internal const int OpenBatchTries = 3;
    private static readonly TimeSpan BetweenOpenBatchTries = Durations.FromMilliseconds(15);

    /// <summary>
    /// Null in the app. A test sets it to act between the opening of the temporary folder and
    /// the making of the batch's folder inside it, as a scan in another process can.
    /// </summary>
    internal Action? BeforeTheBatchsFolderForTests { get; set; }

    public IInHandBatch? OpenBatch(string installerFolder, out int failureCode)
    {
        var installer = DirectoryGuard.OpenDirectoryFollow(installerFolder, out failureCode);
        if (installer is null) return null;

        try
        {
            for (var attempt = 1; ; attempt++)
            {
                var batch = TryOpenBatch(
                    installer, installerFolder, BeforeTheBatchsFolderForTests, out failureCode, out var removedMeanwhile);
                if (batch is not null) return batch;
                if (!removedMeanwhile || attempt == OpenBatchTries)
                {
                    installer.Dispose();
                    return null;
                }
                Thread.Sleep(BetweenOpenBatchTries);
            }
        }
        catch
        {
            installer.Dispose();
            throw;
        }
    }

    /// <summary>
    /// One try at <see cref="OpenBatch"/>'s two folders. <paramref name="removedMeanwhile"/>
    /// is true where it failed because the temporary folder went, or was going, under it.
    /// </summary>
    private static Batch? TryOpenBatch(
        SafeFileHandle installer, string installerFolder, Action? beforeTheBatchsFolder,
        out int failureCode, out bool removedMeanwhile)
    {
        removedMeanwhile = false;

        // The folder that holds every batch's own is made where it is not there, and
        // opened as itself either way: a link or a file under its name opens as
        // nothing, and the batch is refused.
        using (var made = DirectoryGuard.CreateChildFolderHeld(
                   installer, InHandFolders.FolderName, IntPtr.Zero, out var status))
        {
            if (made is null && status != STATUS_OBJECT_NAME_COLLISION)
            {
                removedMeanwhile = IsBeingRemoved(status);
                failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
                return null;
            }
        }

        var inHand = DirectoryGuard.OpenChildFolderNoFollow(
            installer, InHandFolders.FolderName, Ntdll.FILE_GENERIC_READ, out var openStatus);
        if (inHand is null)
        {
            removedMeanwhile = IsBeingRemoved(openStatus);
            failureCode = Kernel32.ERROR_DIRECTORY;
            return null;
        }

        try
        {
            beforeTheBatchsFolder?.Invoke();

            var name = Guid.NewGuid().ToString("N");
            var batch = DirectoryGuard.CreateChildFolderHeld(inHand, name, IntPtr.Zero, out var batchStatus);
            if (batch is null)
            {
                removedMeanwhile = IsBeingRemoved(batchStatus);
                failureCode = (int)Ntdll.RtlNtStatusToDosError(batchStatus);
                inHand.Dispose();
                DirectoryGuard.TryRemoveEmptyChildFolder(installer, InHandFolders.FolderName);
                return null;
            }

            failureCode = 0;
            return new Batch(
                installer, inHand, batch, name,
                PathText.Combine(PathText.Combine(installerFolder, InHandFolders.FolderName), name));
        }
        catch
        {
            inHand.Dispose();
            throw;
        }
    }

    private static bool IsBeingRemoved(int status) =>
        status is STATUS_OBJECT_NAME_NOT_FOUND or STATUS_OBJECT_PATH_NOT_FOUND
            or STATUS_DELETE_PENDING or STATUS_FILE_DELETED;

    /// <summary>
    /// Whether the folder <paramref name="leaf"/> in <paramref name="parent"/> is gone or
    /// being removed, asked of a folder that opened and then would not list: a batch ending
    /// in another process can remove it between the two.
    /// </summary>
    private static bool IsGoneNow(SafeFileHandle parent, string leaf)
    {
        using var again = DirectoryGuard.OpenChildFolderNoFollow(parent, leaf, Ntdll.FILE_GENERIC_READ, out var status);
        return again is null && IsBeingRemoved(status);
    }

    public ILeftInHand? OpenLeft(string installerFolder, out bool unopened)
    {
        unopened = false;
        var installer = DirectoryGuard.OpenDirectoryFollow(installerFolder, out var installerError);
        if (installer is null)
        {
            unopened = installerError is not Kernel32.ERROR_FILE_NOT_FOUND and not Kernel32.ERROR_PATH_NOT_FOUND;
            return null;
        }

        SafeFileHandle? inHand = null;
        try
        {
            inHand = DirectoryGuard.OpenChildFolderNoFollow(
                installer, InHandFolders.FolderName, Ntdll.FILE_GENERIC_READ, out var inHandStatus);
            var entries = inHand is null ? null : DirectoryGuard.ListChildren(inHand);
            if (entries is null)
            {
                // The status is read and not the Win32 error, which answers access denied
                // for a folder that is being removed and for one that refuses the open alike.
                unopened = inHand is null ? !IsBeingRemoved(inHandStatus) : !IsGoneNow(installer, InHandFolders.FolderName);
                inHand?.Dispose();
                installer.Dispose();
                return null;
            }

            var folders = new List<string>();
            var batches = new List<LeftBatch>();
            var unlisted = new List<string>();
            foreach (var entry in entries)
            {
                if (!entry.IsFolder) continue;
                folders.Add(entry.Name);

                // A folder that has gone since the listing, or will not open or list, is
                // left out: a batch that has just ended removes its own. One that is there
                // and will not open or list is named (UnlistedBatches).
                using var folder = DirectoryGuard.OpenChildFolderNoFollow(
                    inHand!, entry.Name, Ntdll.FILE_GENERIC_READ, out var folderStatus);
                var inside = folder is null ? null : DirectoryGuard.ListChildren(folder);
                if (inside is null)
                {
                    if (folder is null ? !IsBeingRemoved(folderStatus) : !IsGoneNow(inHand!, entry.Name))
                        unlisted.Add(entry.Name);
                    continue;
                }

                var files = new List<LeftFile>();
                foreach (var file in inside)
                    if (!file.IsFolder)
                        files.Add(new LeftFile(entry.Name, file.Name, file.Length, (FileAttributes)file.Attributes));
                batches.Add(new LeftBatch(entry.Name, files));
            }

            return new Left(installer, inHand!, installerFolder, folders, batches) { UnlistedBatches = unlisted };
        }
        catch
        {
            inHand?.Dispose();
            installer.Dispose();
            throw;
        }
    }

    private sealed class Left : ILeftInHand
    {
        private readonly SafeFileHandle _installer;
        private readonly SafeFileHandle _inHand;
        private readonly string _installerFolder;
        private readonly IReadOnlyList<string> _folders;
        private bool _disposed;

        public Left(
            SafeFileHandle installer, SafeFileHandle inHand, string installerFolder,
            IReadOnlyList<string> folders, IReadOnlyList<LeftBatch> batches)
        {
            _installer = installer;
            _inHand = inHand;
            _installerFolder = installerFolder;
            _folders = folders;
            Batches = batches;
        }

        public IReadOnlyList<LeftBatch> Batches { get; }

        public bool EveryBatchListed => UnlistedBatches.Count == 0;

        public IReadOnlyList<string> UnlistedBatches { get; init; } = Array.Empty<string>();

        public bool BatchFolderHeld(string batch)
        {
            using var folder = DirectoryGuard.OpenChildFolderToRemove(_inHand, batch, out var heldElsewhere, out _);
            return heldElsewhere;
        }

        public bool IsGone(LeftFile file)
        {
            using var folder = DirectoryGuard.OpenChildFolderNoFollow(
                _inHand, file.Batch, Ntdll.FILE_GENERIC_READ, out var status);
            if (folder is null) return IsBeingRemoved(status);
            var inside = DirectoryGuard.ListChildren(folder);
            return inside is null
                ? IsGoneNow(_inHand, file.Batch)
                : !inside.Any(child => child.Name.Equals(file.Name, StringComparison.OrdinalIgnoreCase));
        }

        public FileHold Hold(LeftFile file)
        {
            using var folder = DirectoryGuard.OpenChildFolderNoFollow(_inHand, file.Batch);
            if (folder is null) return new FileHold(HoldOutcome.Gone);

            // Opened relative to the batch's folder, itself opened relative to the temporary
            // folder, so the file held is the one that was listed, whatever any path names
            // by now. Renaming needs the right to delete. The right to read the file's
            // bytes is for the comparison with a file that has taken its name, and the right
            // to write attributes, for a read-only file alone, is for the delete that follows
            // where the two are the same.
            var access = LeftHoldAccess;
            if ((file.Attributes & FileAttributes.ReadOnly) != 0) access |= Kernel32.FILE_WRITE_ATTRIBUTES;
            var handle = DirectoryGuard.OpenChildFileAlone(folder, file.Name, access, out var status);
            if (handle is null)
            {
                // A file being deleted, by a batch in another process among others, is gone:
                // the status says so before it is turned into an access refusal.
                if (IsBeingRemoved(status)) return new FileHold(HoldOutcome.Gone);
                var error = (int)Ntdll.RtlNtStatusToDosError(status);
                return new FileHold(OutcomeOf(error), WindowsError: error);
            }

            if (!Kernel32.GetFileInformationByHandle(handle, out var info))
            {
                var error = Marshal.GetLastWin32Error();
                handle.Dispose();
                return new FileHold(HoldOutcome.Refused, WindowsError: error);
            }

            if ((info.dwFileAttributes & (Kernel32.FILE_ATTRIBUTE_REPARSE_POINT | Kernel32.FILE_ATTRIBUTE_DIRECTORY)) != 0)
            {
                handle.Dispose();
                return new FileHold(HoldOutcome.NotAPlainFile);
            }

            var batchFolder = PathText.Combine(PathText.Combine(_installerFolder, InHandFolders.FolderName), file.Batch);
            return new FileHold(
                HoldOutcome.Held,
                new HeldFile(
                    handle, PathText.Combine(_installerFolder, file.Name), batchFolder, info.dwFileAttributes,
                    home: _installer));
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Each batch's folder goes where it is empty and nothing has it open, and then
            // the folder above them on the same terms, as a batch that ends removes its own.
            foreach (var name in _folders) DirectoryGuard.TryRemoveEmptyChildFolder(_inHand, name);
            _inHand.Dispose();
            DirectoryGuard.TryRemoveEmptyChildFolder(_installer, InHandFolders.FolderName);
            _installer.Dispose();
        }
    }

    /// <summary>
    /// What the take asks for on a file: the right to delete it, which a rename through
    /// the handle needs too, and to read its attributes. The right to write attributes is
    /// added for a read-only file alone, whose attribute is cleared before it is deleted.
    /// </summary>
    internal const uint HoldAccess = Ntdll.DELETE | Kernel32.FILE_READ_ATTRIBUTES | Ntdll.SYNCHRONIZE;

    /// <summary>
    /// What the hold of a file an earlier batch left asks for: <see cref="HoldAccess"/>,
    /// and the right to read the file's bytes. The open shares nothing either way, so the
    /// added right refuses no open that <see cref="HoldAccess"/> alone would let in.
    /// </summary>
    internal const uint LeftHoldAccess = HoldAccess | Ntdll.FILE_READ_DATA;

    /// <summary>How many bytes of each file the comparison of a left file with the file in its place reads at a time.</summary>
    internal const int CompareBlock = 64 * 1024;

    private sealed class Batch : IInHandBatch
    {
        private readonly SafeFileHandle _installer;
        private readonly SafeFileHandle _inHand;
        private readonly SafeFileHandle _batch;
        private readonly string _name;
        private bool _disposed;

        public Batch(SafeFileHandle installer, SafeFileHandle inHand, SafeFileHandle batch, string name, string folder)
        {
            _installer = installer;
            _inHand = inHand;
            _batch = batch;
            _name = name;
            Folder = folder;
        }

        public string Folder { get; }

        public string Name => _name;

        public bool FolderRemoved { get; private set; }

        public FileHold Hold(string path)
        {
            // The attributes by path first, for the one thing they decide: whether the
            // open asks for the right to write them. What is acted on is what the handle
            // reads below.
            if (!Kernel32.GetFileAttributesEx(
                    FullPaths.ForWindowsCall(path), Kernel32.GetFileExInfoStandard, out var byPath))
                return Failed(Marshal.GetLastWin32Error());

            // A folder is answered from here: the open below is one Windows refuses a
            // folder outright, with an error that says nothing of what was at the path.
            if ((byPath.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_DIRECTORY) != 0)
                return new FileHold(HoldOutcome.NotAPlainFile);

            var access = HoldAccess;
            if ((byPath.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_READONLY) != 0)
                access |= Kernel32.FILE_WRITE_ATTRIBUTES;

            var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path), access, 0, IntPtr.Zero,
                Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
            if (handle.IsInvalid)
            {
                var error = Marshal.GetLastWin32Error();
                handle.Dispose();
                return Failed(error);
            }

            if (!Kernel32.GetFileInformationByHandle(handle, out var info))
            {
                var error = Marshal.GetLastWin32Error();
                handle.Dispose();
                return new FileHold(HoldOutcome.Refused, WindowsError: error);
            }

            // The refusal of a link, made again on what the handle holds, so the file
            // acted on is the one the checks before the take looked at.
            if ((info.dwFileAttributes & (Kernel32.FILE_ATTRIBUTE_REPARSE_POINT | Kernel32.FILE_ATTRIBUTE_DIRECTORY)) != 0)
            {
                handle.Dispose();
                return new FileHold(HoldOutcome.NotAPlainFile);
            }

            return new FileHold(HoldOutcome.Held, new HeldFile(handle, path, Folder, info.dwFileAttributes));
        }

        private static FileHold Failed(int error) => new(OutcomeOf(error), WindowsError: error);

        public CopySourceOpen OpenToCopy(string path)
        {
            var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path), Kernel32.GENERIC_READ, Kernel32.FILE_SHARE_READ, IntPtr.Zero,
                Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
            if (handle.IsInvalid)
            {
                var error = Marshal.GetLastWin32Error();
                handle.Dispose();

                // Windows refuses this open of a folder with an error that does not say
                // so, and the attributes by path do.
                if (Kernel32.GetFileAttributesEx(
                        FullPaths.ForWindowsCall(path), Kernel32.GetFileExInfoStandard, out var byPath)
                    && (byPath.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_DIRECTORY) != 0)
                    return new CopySourceOpen(HoldOutcome.NotAPlainFile);
                return new CopySourceOpen(OutcomeOf(error), WindowsError: error);
            }

            if (!Kernel32.GetFileInformationByHandle(handle, out var info))
            {
                var error = Marshal.GetLastWin32Error();
                handle.Dispose();
                return new CopySourceOpen(HoldOutcome.Refused, WindowsError: error);
            }

            if ((info.dwFileAttributes & (Kernel32.FILE_ATTRIBUTE_REPARSE_POINT | Kernel32.FILE_ATTRIBUTE_DIRECTORY)) != 0)
            {
                handle.Dispose();
                return new CopySourceOpen(HoldOutcome.NotAPlainFile);
            }

            // A stamp that will not read is answered by the batch (BatchRun.CompareAtTake),
            // which lets the file go before any byte is copied.
            var stampRead = TryStamp(handle, info, out var stamp);
            return new CopySourceOpen(
                HoldOutcome.Held,
                new CopySource(new FileStream(handle, FileAccess.Read), stamp, stampRead, (FileAttributes)info.dwFileAttributes));
        }

        public RenameReach ReachOf(DestinationFolder destination, out int failureCode)
        {
            failureCode = 0;
            var leaf = InHandFolders.NewProbeName();
            using var probe = DirectoryGuard.CreateChildFileHeld(
                _batch, leaf, Ntdll.DELETE | Kernel32.FILE_READ_ATTRIBUTES, out var status);
            if (probe is null)
            {
                failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
                return RenameReach.Unestablished;
            }

            // The empty file is removed through its handle wherever the rename left it.
            var reach = HeldFile.Rename(probe, destination, leaf, out failureCode)
                ? RenameReach.SameVolume
                : failureCode == Kernel32.ERROR_NOT_SAME_DEVICE ? RenameReach.AnotherVolume : RenameReach.Unestablished;
            if (!DirectoryGuard.DeleteClearingReadOnly(probe, 0) && reach == RenameReach.SameVolume)
            {
                failureCode = Marshal.GetLastWin32Error();
                return RenameReach.Unestablished;
            }

            if (reach != RenameReach.Unestablished) failureCode = 0;
            return reach;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // The batch's folder is let go and then removed through the folder above it,
            // and that folder through the Installer folder, each only where it is empty: a
            // file that could not be put back stays, with both folders, until a scan puts
            // it back.
            _batch.Dispose();
            FolderRemoved = DirectoryGuard.TryRemoveEmptyChildFolder(_inHand, _name);
            _inHand.Dispose();
            DirectoryGuard.TryRemoveEmptyChildFolder(_installer, InHandFolders.FolderName);
            _installer.Dispose();
        }
    }

    /// <summary>What a failed open says about the file, from the Windows error.</summary>
    internal static HoldOutcome OutcomeOf(int error) => error switch
    {
        Kernel32.ERROR_SHARING_VIOLATION or Kernel32.ERROR_LOCK_VIOLATION => HoldOutcome.InUse,
        Kernel32.ERROR_FILE_NOT_FOUND or Kernel32.ERROR_PATH_NOT_FOUND => HoldOutcome.Gone,
        _ => HoldOutcome.Refused,
    };

    private static bool TryStamp(SafeFileHandle handle, Kernel32.BY_HANDLE_FILE_INFORMATION info, out FileStamp stamp) =>
        FileStampReader.TryStamp(handle, info, out stamp);

    private sealed class CopySource(FileStream content, FileStamp stamp, bool stampRead, FileAttributes attributes) : ICopySource
    {
        public Stream Content { get; } = content;
        public FileStamp Stamp { get; } = stamp;
        public bool StampRead { get; } = stampRead;
        public FileAttributes Attributes { get; } = attributes;

        public void Dispose() => Content.Dispose();
    }

    private sealed class HeldFile : IHeldFile
    {
        private readonly SafeFileHandle _handle;
        private readonly string _batchFolder;
        private readonly uint _attributes;
        private readonly SafeFileHandle? _home;

        /// <param name="home">
        /// For a file an earlier batch left, held where it lies: the Installer folder's
        /// open handle, which <see cref="PutBack"/> renames it into. Null for a file held
        /// in its place, which goes back to the path it was held at.
        /// </param>
        public HeldFile(
            SafeFileHandle handle, string recordedPath, string batchFolder, uint attributes,
            SafeFileHandle? home = null)
        {
            _handle = handle;
            RecordedPath = recordedPath;
            _batchFolder = batchFolder;
            _attributes = attributes;
            _home = home;
            IsOut = home is not null;
        }

        public string RecordedPath { get; }

        public bool IsOut { get; private set; }

        public bool TryReadStamp(out FileStamp stamp)
        {
            stamp = default;
            return Kernel32.GetFileInformationByHandle(_handle, out var info) && TryStamp(_handle, info, out stamp);
        }

        public bool TakeOut(out int failureCode)
        {
            var away = PathText.Combine(_batchFolder, PathText.GetFileName(RecordedPath));
            if (!DirectoryGuard.RenameByHandle(_handle, null, FullPaths.ForWindowsCall(away), out failureCode))
                return false;
            IsOut = true;
            return true;
        }

        public bool PutBack(out int failureCode)
        {
            var back = _home is null
                ? DirectoryGuard.RenameByHandle(_handle, null, FullPaths.ForWindowsCall(RecordedPath), out failureCode)
                : DirectoryGuard.RenameByHandle(_handle, _home, PathText.GetFileName(RecordedPath), out failureCode);
            if (!back) return false;
            IsOut = false;
            return true;
        }

        public bool Delete(out int failureCode)
        {
            // The disposition that takes effect as the handle closes, which this handle,
            // sharing nothing, is the only one to do. A read-only file has its attribute
            // cleared for it and put back where the request is refused.
            failureCode = 0;
            if (DirectoryGuard.DeleteClearingReadOnly(_handle, _attributes)) return true;
            failureCode = Marshal.GetLastWin32Error();
            return false;
        }

        public bool MoveInto(DestinationFolder destination, string name, out int failureCode)
        {
            if (!Rename(_handle, destination, name, out failureCode)) return false;
            IsOut = false;
            return true;
        }

        public CopyInPlace RemoveIfItsPlaceHoldsTheSameFile(CancellationToken cancellationToken, out int failureCode)
        {
            failureCode = 0;
            if (_home is null || !IsOut)
                throw new InvalidOperationException("Only a file an earlier batch left, out of its place, is compared with the file in its place.");

            // Shares reading alone, so nothing can write, rename or delete the file in the
            // Installer folder while it is compared, nor before this hold has closed on the
            // delete below.
            using var inPlace = DirectoryGuard.OpenChildFileSharingRead(
                _home, PathText.GetFileName(RecordedPath), Ntdll.FILE_GENERIC_READ, out var status);
            if (inPlace is null)
            {
                // A folder under the name is refused by the open as a non-directory file,
                // and is not the same file.
                if (status == STATUS_FILE_IS_A_DIRECTORY) return CopyInPlace.Different;
                failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
                return CopyInPlace.Unread;
            }

            if (!Kernel32.GetFileInformationByHandle(inPlace, out var there)
                || !Kernel32.GetFileInformationByHandle(_handle, out var here))
            {
                failureCode = Marshal.GetLastWin32Error();
                return CopyInPlace.Unread;
            }
            if ((there.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0) return CopyInPlace.Different;
            if (there.nFileSizeHigh != here.nFileSizeHigh || there.nFileSizeLow != here.nFileSizeLow)
                return CopyInPlace.Different;

            var length = ((long)here.nFileSizeHigh << 32) | here.nFileSizeLow;
            switch (SameBytes(_handle, inPlace, length, cancellationToken, out failureCode))
            {
                case null: return CopyInPlace.Unread;
                case false: return CopyInPlace.Different;
            }

            if (!Delete(out failureCode)) return CopyInPlace.DeleteRefused;

            // The copy goes as its handle closes, with the file in the Installer folder still
            // open against any delete.
            _handle.Dispose();
            return CopyInPlace.Removed;
        }

        /// <summary>
        /// Whether the first <paramref name="length"/> bytes of the two files are the same,
        /// each read from its start at the offset given to every read. Null where a read
        /// fails or ends short, with the Windows error in <paramref name="failureCode"/>.
        /// A cancel is taken before each block.
        /// </summary>
        private static unsafe bool? SameBytes(
            SafeFileHandle a, SafeFileHandle b, long length, CancellationToken cancellationToken, out int failureCode)
        {
            failureCode = 0;
            var first = new byte[CompareBlock];
            var second = new byte[CompareBlock];
            for (long offset = 0; offset < length; offset += CompareBlock)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var count = (int)Math.Min(CompareBlock, length - offset);
                if (!ReadAt(a, first, count, offset, out failureCode) || !ReadAt(b, second, count, offset, out failureCode))
                    return null;
                fixed (byte* x = first, y = second)
                {
                    for (var i = 0; i < count; i++)
                        if (x[i] != y[i]) return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Reads <paramref name="count"/> bytes at <paramref name="offset"/> into the start
        /// of <paramref name="buffer"/>. A handle opened for synchronous use reads at the
        /// offset in the structure passed and returns once the read is done. False where the
        /// read fails or returns fewer bytes, with the Windows error in <paramref name="failureCode"/>.
        /// </summary>
        private static unsafe bool ReadAt(SafeFileHandle handle, byte[] buffer, int count, long offset, out int failureCode)
        {
            failureCode = 0;
            var at = new NativeOverlapped
            {
                OffsetLow = unchecked((int)offset),
                OffsetHigh = (int)(offset >> 32),
            };
            fixed (byte* bytes = buffer)
            {
                if (!Kernel32.ReadFile(handle, bytes, (uint)count, out var read, &at))
                {
                    failureCode = Marshal.GetLastWin32Error();
                    return false;
                }
                if (read == count) return true;
                failureCode = Kernel32.ERROR_HANDLE_EOF;
                return false;
            }
        }

        /// <summary>
        /// Renames a file into <paramref name="destination"/> under <paramref name="name"/>,
        /// relative to the handle the destination was opened on where it has one.
        /// </summary>
        internal static bool Rename(SafeFileHandle file, DestinationFolder destination, string name, out int failureCode) =>
            destination.Handle is { } folder
                ? DirectoryGuard.RenameByHandle(file, folder, name, out failureCode)
                : DirectoryGuard.RenameByHandle(
                    file, null, FullPaths.ForWindowsCall(PathText.Combine(destination.Path, name)), out failureCode);

        public void Dispose() => _handle.Dispose();
    }
}
