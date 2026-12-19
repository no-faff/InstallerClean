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
            if (made is null && status != Ntdll.STATUS_OBJECT_NAME_COLLISION)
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

            // The folder the batch makes second names in, held as the batch's folder is, so
            // that nothing removes or renames it while the batch runs.
            var secondNames = DirectoryGuard.CreateChildFolderHeld(
                batch, InHandFolders.SecondNamesFolderName, IntPtr.Zero, out var secondNamesStatus);
            if (secondNames is null)
            {
                failureCode = (int)Ntdll.RtlNtStatusToDosError(secondNamesStatus);
                batch.Dispose();
                DirectoryGuard.TryRemoveEmptyChildFolder(inHand, name);
                inHand.Dispose();
                DirectoryGuard.TryRemoveEmptyChildFolder(installer, InHandFolders.FolderName);
                return null;
            }

            failureCode = 0;
            return new Batch(
                installer, inHand, batch, secondNames, name,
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

                // The batch's own files, and those in its folder of second names. A folder of
                // second names that is there and will not open or list makes the batch's
                // folder one not listed.
                var files = new List<LeftFile>();
                var secondNamesListed = true;
                foreach (var file in inside)
                {
                    if (!file.IsFolder)
                    {
                        files.Add(new LeftFile(entry.Name, file.Name, file.Length, (FileAttributes)file.Attributes));
                        continue;
                    }
                    if (!file.Name.Equals(InHandFolders.SecondNamesFolderName, StringComparison.OrdinalIgnoreCase)) continue;

                    using var secondNames = DirectoryGuard.OpenChildFolderNoFollow(
                        folder!, file.Name, Ntdll.FILE_GENERIC_READ, out var secondNamesStatus);
                    var named = secondNames is null ? null : DirectoryGuard.ListChildren(secondNames);
                    if (named is null)
                    {
                        if (secondNames is null ? !IsBeingRemoved(secondNamesStatus) : !IsGoneNow(folder!, file.Name))
                            secondNamesListed = false;
                        continue;
                    }
                    foreach (var name in named)
                        if (!name.IsFolder)
                            files.Add(new LeftFile(
                                entry.Name, name.Name, name.Length, (FileAttributes)name.Attributes, AsSecondName: true));
                }
                if (!secondNamesListed)
                {
                    unlisted.Add(entry.Name);
                    continue;
                }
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

    /// <summary>The folder a left file is in, open, with the batch's folder above it held open where that is a different one.</summary>
    private sealed class FolderOfLeftFile(SafeFileHandle folder, SafeFileHandle? batch) : IDisposable
    {
        public SafeFileHandle Handle { get; } = folder;

        public void Dispose()
        {
            Handle.Dispose();
            batch?.Dispose();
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
            using var folder = OpenFolderOf(file, out var parent, out var status);
            if (folder is null) return IsBeingRemoved(status);
            var inside = DirectoryGuard.ListChildren(folder.Handle);
            return inside is null
                ? IsGoneNow(parent, LeafOf(file))
                : !inside.Any(child => child.Name.Equals(file.Name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Opens the folder <paramref name="file"/> is in: its batch's folder, or that folder's
        /// folder of second names, each opened relative to the one above it and never through
        /// a link. <paramref name="parent"/> is the handle on the folder above the one opened,
        /// valid until the answer is disposed of, and <paramref name="status"/> the NTSTATUS
        /// of the open that failed where the answer is null.
        /// </summary>
        private FolderOfLeftFile? OpenFolderOf(LeftFile file, out SafeFileHandle parent, out int status)
        {
            parent = _inHand;
            var batch = DirectoryGuard.OpenChildFolderNoFollow(_inHand, file.Batch, Ntdll.FILE_GENERIC_READ, out status);
            if (batch is null) return null;
            if (!file.AsSecondName) return new FolderOfLeftFile(batch, null);

            var secondNames = DirectoryGuard.OpenChildFolderNoFollow(
                batch, InHandFolders.SecondNamesFolderName, Ntdll.FILE_GENERIC_READ, out status);
            if (secondNames is null)
            {
                batch.Dispose();
                return null;
            }
            parent = batch;
            return new FolderOfLeftFile(secondNames, batch);
        }

        private static string LeafOf(LeftFile file) => file.AsSecondName ? InHandFolders.SecondNamesFolderName : file.Batch;

        public bool IsASecondName(LeftFile file)
        {
            using var folder = OpenFolderOf(file, out _, out _);
            if (folder is null) return false;
            using var here = DirectoryGuard.OpenChildNoFollow(
                folder.Handle, file.Name, Kernel32.FILE_READ_ATTRIBUTES, Ntdll.FILE_OPEN,
                Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
            using var there = DirectoryGuard.OpenChildNoFollow(
                _installer, file.Name, Kernel32.FILE_READ_ATTRIBUTES, Ntdll.FILE_OPEN,
                Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
            return here is not null && there is not null
                && DirectoryGuard.IdOf(here) is { } a && DirectoryGuard.IdOf(there) is { } b && a == b;
        }

        public FileHold Hold(LeftFile file)
        {
            using var folder = OpenFolderOf(file, out _, out _);
            if (folder is null) return new FileHold(HoldOutcome.Gone);

            // Opened relative to its folder, itself opened relative to the folders above it,
            // so the file held is the one that was listed, whatever any path names by now. Renaming needs the right to delete. The right to read the file's
            // bytes is for the comparison with a file that has taken its name, and the right
            // to write attributes, for a read-only file alone, is for the delete that follows
            // where the two are the same.
            var access = LeftHoldAccess;
            if ((file.Attributes & FileAttributes.ReadOnly) != 0) access |= Kernel32.FILE_WRITE_ATTRIBUTES;
            var handle = DirectoryGuard.OpenChildFileAlone(folder.Handle, file.Name, access, out var status);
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

            return new FileHold(
                HoldOutcome.Held,
                new LeftHeldFile(
                    handle, PathText.Combine(_installerFolder, file.Name), info.dwFileAttributes, _installer));
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // Each batch's folder of second names, and then the batch's folder, goes where it
            // is empty and nothing has it open, and then the folder above them on the same
            // terms, as a batch that ends removes its own.
            foreach (var name in _folders)
            {
                DirectoryGuard.TryRemoveEmptyDescendantFolder(_inHand, [name, InHandFolders.SecondNamesFolderName]);
                DirectoryGuard.TryRemoveEmptyChildFolder(_inHand, name);
            }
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
        private readonly SafeFileHandle _secondNames;
        private readonly string _name;
        private bool _disposed;

        public Batch(
            SafeFileHandle installer, SafeFileHandle inHand, SafeFileHandle batch, SafeFileHandle secondNames,
            string name, string folder)
        {
            _installer = installer;
            _inHand = inHand;
            _batch = batch;
            _secondNames = secondNames;
            _name = name;
            Folder = folder;
        }

        public string Folder { get; }

        public string SecondNamesFolder => PathText.Combine(Folder, InHandFolders.SecondNamesFolderName);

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

            var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path), AccessFor(byPath.dwFileAttributes), Kernel32.FILE_SHARE_DELETE, IntPtr.Zero,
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

            // The name the handle has now, which the take reads again once the name is
            // marked (InPlaceFile.TakeOut).
            if (DirectoryGuard.NameOf(handle) is not { } name)
            {
                var error = Marshal.GetLastWin32Error();
                handle.Dispose();
                return new FileHold(HoldOutcome.Refused, WindowsError: error);
            }

            return new FileHold(HoldOutcome.Held, new InPlaceFile(handle, path, _secondNames, info.dwFileAttributes, name));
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
            var reach = Rename(probe, destination, leaf, out failureCode)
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

        public FileIdentity? IdentityAt(string path)
        {
            using var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path), Kernel32.FILE_READ_ATTRIBUTES,
                Kernel32.FILE_SHARE_READ | Kernel32.FILE_SHARE_WRITE | Kernel32.FILE_SHARE_DELETE, IntPtr.Zero,
                Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
            return handle.IsInvalid ? null : IdentityOfPlainFile(handle);
        }

        public FileIdentity? IdentityAt(DestinationFolder destination, string name)
        {
            if (destination.Handle is not { } folder) return IdentityAt(PathText.Combine(destination.Path, name));
            using var handle = DirectoryGuard.OpenChildNoFollow(
                folder, name, Kernel32.FILE_READ_ATTRIBUTES, Ntdll.FILE_OPEN,
                Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
            return handle is null ? null : IdentityOfPlainFile(handle);
        }

        private static FileIdentity? IdentityOfPlainFile(SafeFileHandle handle) =>
            Kernel32.GetFileInformationByHandle(handle, out var info)
            && (info.dwFileAttributes & (Kernel32.FILE_ATTRIBUTE_REPARSE_POINT | Kernel32.FILE_ATTRIBUTE_DIRECTORY)) == 0
                ? DirectoryGuard.IdOf(handle)
                : null;

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            // The folder of second names is let go and removed through the batch's folder,
            // the batch's folder then through the folder above it, and that folder through
            // the Installer folder, each only where it is empty: a file that could not be put
            // back stays, with every folder above it, until a scan puts it back.
            _secondNames.Dispose();
            DirectoryGuard.TryRemoveEmptyChildFolder(_batch, InHandFolders.SecondNamesFolderName);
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

    /// <summary>
    /// What <see cref="InPlaceFile.TakeOut"/> answers where something other than the app
    /// renamed the file, or put another file under its second name, while the app held it:
    /// the answer to an open refused because another program has the file in use, so the
    /// batch tries the file once more after its last, from the checks made on it in its
    /// place, and files it as in use if that try meets the same.
    /// </summary>
    internal const int ChangedWhileHeld = Kernel32.ERROR_SHARING_VIOLATION;

    /// <summary>
    /// A file a batch holds where it stands (<see cref="IInHandBatch.Hold"/>), on one handle
    /// opened on it there sharing deletion alone. <see cref="TakeOut"/> makes it unusable
    /// without moving it: it gives the file a second name in the batch's folder of second
    /// names (<see cref="InHandFolders.SecondNamesFolderName"/>), opens a
    /// second handle on that name, and marks the name in the Installer folder for deletion
    /// through the first. From then on Windows refuses every open of that name, Windows
    /// Installer's own included, while the file is whole under both.
    ///
    /// <see cref="Delete"/> then removes the second name and leaves the marked name to go as
    /// the first handle closes; <see cref="MoveInto"/> renames the second name into the
    /// destination and leaves the marked name to go the same way. <see cref="PutBack"/> takes
    /// the mark off and removes the second name, and the file is in its place as it was but
    /// for its change time and its archive attribute, which making the second name moves and
    /// sets.
    ///
    /// WHAT A PROCESS CUT SHORT LEAVES. The mark is held in memory and nowhere on disk, so a
    /// power cut forgets it, and the file is in its place after the restart, with at most a
    /// second name beside it in that folder. A process killed with the mark on has its
    /// handles closed by Windows, the marked name goes, and the file is whole under its
    /// second name. The next scan finds either in that folder and puts it right
    /// (<see cref="IInHandRecovery"/>). The second name is made before the mark for that
    /// reason: made after a kill, it would be too late.
    ///
    /// THE MARK IS NEVER LEFT ON BY DISPOSING. A file disposed of without a
    /// <see cref="Delete"/> or <see cref="MoveInto"/> that went through is put back first.
    /// </summary>
    private sealed class InPlaceFile : IHeldFile
    {
        private readonly SafeFileHandle _file;
        private readonly SafeFileHandle _secondNames;
        private readonly uint _attributes;
        private readonly string _nameAtHold;

        // The handle on the second name, while there is one open. The second name can be there
        // with no handle on it, where the open of it failed, and then stays for the next scan.
        private SafeFileHandle? _spare;

        private DeleteMark _mark;
        private State _state;
        private bool _disposed;

        private enum State
        {
            // Not marked: in its place and usable, or not yet taken.
            InPlace,

            // The name in the Installer folder is marked; the second name and its handle are there.
            Marked,

            // A Delete or a Move went through: closing the handles finishes it.
            Finished,

            // The mark would not come off, the marked name has gone, and the second name would
            // not go back to the recorded path. The file is whole under its second name.
            LeftUnderSecondName,
        }

        /// <param name="file">The handle on the file at <paramref name="recordedPath"/>, sharing deletion alone.</param>
        /// <param name="secondNames">
        /// The batch's <see cref="InHandFolders.SecondNamesFolderName"/> folder, open for as long as the
        /// batch runs, where the second name is made.
        /// </param>
        /// <param name="attributes">The file's attributes, read through <paramref name="file"/>.</param>
        /// <param name="nameAtHold">The name <paramref name="file"/> had when it was opened (<see cref="DirectoryGuard.NameOf"/>).</param>
        public InPlaceFile(
            SafeFileHandle file, string recordedPath, SafeFileHandle secondNames, uint attributes, string nameAtHold)
        {
            _file = file;
            RecordedPath = recordedPath;
            _secondNames = secondNames;
            _attributes = attributes;
            _nameAtHold = nameAtHold;
        }

        public string RecordedPath { get; }

        public bool IsOut => _state is State.Marked or State.LeftUnderSecondName;

        private string Leaf => PathText.GetFileName(RecordedPath);

        private bool ReadOnlyAtHold => (_attributes & Kernel32.FILE_ATTRIBUTE_READONLY) != 0;

        public bool TryReadStamp(out FileStamp stamp)
        {
            stamp = default;
            // The file's own handle is closed only where the mark would not come off, and the
            // second name's then holds the file.
            var handle = _file.IsClosed ? _spare : _file;
            return handle is not null
                && Kernel32.GetFileInformationByHandle(handle, out var info) && TryStamp(handle, info, out stamp);
        }

        public bool TakeOut(out int failureCode)
        {
            if (_state != State.InPlace)
                throw new InvalidOperationException("Only a file in its place, not yet taken, is taken.");

            // The second name, in the batch's folder of second names, through the file's own handle.
            if (!DirectoryGuard.LinkByHandle(_file, _secondNames, Leaf, out failureCode)) return false;

            // The handle on the second name, asking for what the first asks for and sharing
            // the same, which the first lets in only because each shares deletion. Where it
            // will not open, the second name stays, beside a file in its place, until the next
            // scan removes it.
            _spare = DirectoryGuard.OpenChildFileSharingDelete(_secondNames, Leaf, AccessFor(_attributes), out var status);
            if (_spare is null)
            {
                failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
                return false;
            }
            if (DirectoryGuard.IdOf(_spare) is not { } spare || DirectoryGuard.IdOf(_file) is not { } file || spare != file)
            {
                // Not the file the app named: it is left as it is, and not acted on.
                _spare.Dispose();
                _spare = null;
                failureCode = ChangedWhileHeld;
                return false;
            }

            if (!DirectoryGuard.MarkForDelete(_file, _attributes, out _mark))
            {
                failureCode = Marshal.GetLastWin32Error();
                RemoveSecondName();
                return false;
            }
            _state = State.Marked;

            // The share of deletion lets another program rename the file between the hold and
            // the mark. The name the handle has now is read again, and a file whose name has
            // moved is put back and let go: it is not the file at the path the checks read.
            if (!string.Equals(DirectoryGuard.NameOf(_file), _nameAtHold, StringComparison.Ordinal))
            {
                failureCode = PutBack(out var backError) ? ChangedWhileHeld : backError;
                return false;
            }

            failureCode = 0;
            return true;
        }

        public bool PutBack(out int failureCode)
        {
            failureCode = 0;
            switch (_state)
            {
                case State.Marked:
                    break;
                case State.LeftUnderSecondName:
                    return false;
                default:
                    return true;
            }

            if (DirectoryGuard.ClearDeleteMark(_file, _mark))
            {
                // The mark comes off before the second name is marked, so no moment has the
                // file marked under every name it has: a kill then leaves it in its place.
                _mark = DeleteMark.None;
                _state = State.InPlace;
                RemoveSecondName();
                return true;
            }

            // The mark would not come off. It is not left on: the handle is closed, which
            // removes the marked name, and the second name is renamed back to the recorded
            // path through its own handle, replacing nothing. Windows also refuses the clear
            // where another program has deleted the file by its name in the Installer folder,
            // which the share of deletion lets in before the mark and which removes that name
            // at once. The rename back then brings back a file that program deleted: it is
            // kept, and a later scan judges it again.
            failureCode = Marshal.GetLastWin32Error();
            _file.Dispose();
            if (!DirectoryGuard.RenameByHandle(_spare!, null, FullPaths.ForWindowsCall(RecordedPath), out failureCode))
            {
                _state = State.LeftUnderSecondName;
                return false;
            }

            _mark = DeleteMark.None;
            _state = State.InPlace;
            PutReadOnlyBackIfCleared(_spare!);
            return true;
        }

        public bool Delete(out int failureCode)
        {
            failureCode = 0;
            switch (_state)
            {
                case State.InPlace:
                    // Not taken: the mark alone, and closing the handle deletes the file.
                    if (!DirectoryGuard.MarkForDelete(_file, _attributes, out _mark))
                    {
                        failureCode = Marshal.GetLastWin32Error();
                        return false;
                    }
                    _state = State.Finished;
                    return true;
                case State.Marked:
                    break;
                default:
                    throw new InvalidOperationException("A file already finished with, or left under its second name, is not deleted.");
            }

            if (!StillMarked(out failureCode)) return false;

            // The second name goes first, marked and closed while the name in the Installer
            // folder is still marked, and that name then goes as its handle closes.
            if (!MarkSecondName(out failureCode)) return false;
            _spare!.Dispose();
            _spare = null;
            return CloseMarkedName(out failureCode);
        }

        public bool MoveInto(DestinationFolder destination, string name, out int failureCode)
        {
            switch (_state)
            {
                case State.InPlace:
                    if (!Rename(_file, destination, name, out failureCode)) return false;
                    _state = State.Finished;
                    return true;
                case State.Marked:
                    break;
                default:
                    throw new InvalidOperationException("A file already finished with, or left under its second name, is not moved.");
            }

            if (!StillMarked(out failureCode)) return false;

            // The second name is renamed into the destination, and the marked name in the
            // Installer folder then goes as its handle closes. Where the rename is refused, the
            // file never left its place.
            if (!Rename(_spare!, destination, name, out failureCode)) return false;
            if (CloseMarkedName(out failureCode)) return true;

            // The name in the Installer folder stayed, so the file is in its place and at the
            // destination, one file under both names. The name at the destination is taken
            // off through its own handle, so that the backup is not the cached file itself:
            // a change made to one would be made to the other.
            MarkSecondName(out _);
            _spare!.Dispose();
            _spare = null;
            return false;
        }

        /// <summary>
        /// Whether the name in the Installer folder is still marked, read through its own
        /// handle just before the finish. Another program that opened the file asking to
        /// delete it, before the mark, can take the mark off through its own handle: the name
        /// was then usable during the last look, and closing the handle would delete nothing.
        /// Where the mark is not on, or Windows will not say, the answer is false with
        /// <see cref="ChangedWhileHeld"/>, and the file is put back and filed as in use.
        /// </summary>
        private bool StillMarked(out int failureCode)
        {
            failureCode = 0;
            if (DirectoryGuard.IsMarkedForDelete(_file) == true) return true;
            failureCode = ChangedWhileHeld;
            return false;
        }

        /// <summary>
        /// Closes the handle on the name in the Installer folder, whose mark removes that name
        /// as it closes, and answers whether the name went. The mark can still be taken off
        /// between <see cref="StillMarked"/> and the close, so the recorded path is opened
        /// afterwards: where it holds this same file, nothing was deleted, the file is in its
        /// place with no handle of the app's on that name, and the answer is false with
        /// <see cref="ChangedWhileHeld"/>.
        /// </summary>
        private bool CloseMarkedName(out int failureCode)
        {
            var id = DirectoryGuard.IdOf(_file);
            _file.Dispose();
            if (StillAtItsPlace(id))
            {
                _mark = DeleteMark.None;
                _state = State.InPlace;
                failureCode = ChangedWhileHeld;
                return false;
            }

            _state = State.Finished;
            failureCode = 0;
            return true;
        }

        /// <summary>
        /// Whether the file <paramref name="id"/> names is at the recorded path, read by an
        /// open asking only to read attributes and sharing everything, which Windows lets in
        /// beside any other open. Under the POSIX form a marked name has gone once its handle
        /// closes, and under the older form a name still to go refuses every open, so either
        /// reads as not there, as does another file under the name. Where the identity was
        /// not read, any file at the path counts as this one.
        /// </summary>
        private bool StillAtItsPlace(FileIdentity? id)
        {
            using var there = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(RecordedPath), Kernel32.FILE_READ_ATTRIBUTES,
                Kernel32.FILE_SHARE_READ | Kernel32.FILE_SHARE_WRITE | Kernel32.FILE_SHARE_DELETE, IntPtr.Zero,
                Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
            if (there.IsInvalid) return false;
            return id is null || DirectoryGuard.IdOf(there) is not { } found || found == id;
        }

        public CopyInPlace RemoveIfItsPlaceHoldsTheSameFile(CancellationToken cancellationToken, out int failureCode) =>
            throw new InvalidOperationException("Only a file an earlier batch left, out of its place, is compared with the file in its place.");

        /// <summary>
        /// Removes the second name, where there is a handle on it, by marking that handle and
        /// closing it. Where that is refused, the second name stays beside a file in its
        /// place, and the next scan removes it. Called with the name in the Installer folder
        /// not marked.
        /// </summary>
        private void RemoveSecondName()
        {
            if (_spare is null) return;
            MarkSecondName(out _);
            _spare.Dispose();
            _spare = null;
            PutReadOnlyBackIfCleared(_file);
        }

        /// <summary>Marks the second name to go as its handle closes, in the attributes the file has now.</summary>
        private bool MarkSecondName(out int failureCode)
        {
            failureCode = 0;
            if (!Kernel32.GetFileInformationByHandle(_spare!, out var info)
                || !DirectoryGuard.MarkForDelete(_spare!, info.dwFileAttributes, out _))
            {
                failureCode = Marshal.GetLastWin32Error();
                return false;
            }
            return true;
        }

        /// <summary>
        /// Puts back, through <paramref name="handle"/>, the read-only attribute of a file that
        /// had it when it was held and has lost it to the older form of the mark. Made once no
        /// name of the file is still to be marked, since marking a read-only name in that form
        /// clears the attribute again. A refusal leaves the file whole without it.
        /// </summary>
        private void PutReadOnlyBackIfCleared(SafeFileHandle handle)
        {
            if (!ReadOnlyAtHold) return;
            if (!Kernel32.GetFileInformationByHandle(handle, out var info)) return;
            if ((info.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_READONLY) != 0) return;
            DirectoryGuard.PutReadOnlyBack(handle);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            if (_state == State.Marked) PutBack(out _);

            // The name in the Installer folder first, so a Move that went through leaves the
            // file at its destination alone, and then the second name's handle.
            _file.Dispose();
            if (_state == State.Finished && _spare is not null) PutReadOnlyBackIfCleared(_spare);
            _spare?.Dispose();
        }
    }

    /// <summary>
    /// What <see cref="Batch.Hold"/> asks for: <see cref="HoldAccess"/>, and the right to
    /// write attributes for a read-only file, whose attribute the older form of the mark
    /// clears and the take puts back.
    /// </summary>
    private static uint AccessFor(uint attributes) =>
        (attributes & Kernel32.FILE_ATTRIBUTE_READONLY) != 0 ? HoldAccess | Kernel32.FILE_WRITE_ATTRIBUTES : HoldAccess;

    /// <summary>
    /// A file an earlier batch left in its batch's folder, held where it lies
    /// (<see cref="ILeftInHand.Hold"/>), sharing nothing: out of its place, and put back by
    /// a rename into the Installer folder through its own handle.
    /// </summary>
    private sealed class LeftHeldFile : IHeldFile
    {
        private readonly SafeFileHandle _handle;
        private readonly uint _attributes;
        private readonly SafeFileHandle _home;

        /// <param name="home">The Installer folder's open handle, which <see cref="PutBack"/> renames the file into.</param>
        public LeftHeldFile(SafeFileHandle handle, string recordedPath, uint attributes, SafeFileHandle home)
        {
            _handle = handle;
            RecordedPath = recordedPath;
            _attributes = attributes;
            _home = home;
        }

        public string RecordedPath { get; }

        public bool IsOut { get; private set; } = true;

        public bool TryReadStamp(out FileStamp stamp)
        {
            stamp = default;
            return Kernel32.GetFileInformationByHandle(_handle, out var info) && TryStamp(_handle, info, out stamp);
        }

        public bool TakeOut(out int failureCode) =>
            throw new InvalidOperationException("A file an earlier batch left is already out of its place.");

        public bool PutBack(out int failureCode)
        {
            // Windows lets a rename that replaces nothing through onto another name of the same
            // file, and the name renamed then goes. A second name beside the file in its place
            // is answered as a name taken, so that it is removed as a second name
            // (RemoveIfItsPlaceHoldsTheSameFile) and never counted as a file put back. This
            // hold shares nothing, so no name of the file can be made between the look and the
            // rename.
            if (IsTheFileInItsPlace(PathText.GetFileName(RecordedPath)))
            {
                failureCode = Kernel32.ERROR_ALREADY_EXISTS;
                return false;
            }

            if (!DirectoryGuard.RenameByHandle(_handle, _home, PathText.GetFileName(RecordedPath), out failureCode))
                return false;
            IsOut = false;
            return true;
        }

        /// <summary>
        /// Whether the name <paramref name="leaf"/> in the Installer folder is this very file,
        /// its identity read through an open that asks only to read attributes and shares
        /// everything, which Windows lets in beside this hold, where any open to read the bytes
        /// would be refused as the same file in use.
        /// </summary>
        private bool IsTheFileInItsPlace(string leaf)
        {
            using var there = DirectoryGuard.OpenChildNoFollow(
                _home, leaf, Kernel32.FILE_READ_ATTRIBUTES, Ntdll.FILE_OPEN,
                Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
            return there is not null && DirectoryGuard.IdOf(there) is { } inPlace
                && DirectoryGuard.IdOf(_handle) is { } here && inPlace == here;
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

        public bool MoveInto(DestinationFolder destination, string name, out int failureCode) =>
            throw new InvalidOperationException("A file an earlier batch left is put back, never moved.");

        public CopyInPlace RemoveIfItsPlaceHoldsTheSameFile(CancellationToken cancellationToken, out int failureCode)
        {
            failureCode = 0;
            if (!IsOut)
                throw new InvalidOperationException("Only a file an earlier batch left, out of its place, is compared with the file in its place.");

            var leaf = PathText.GetFileName(RecordedPath);

            // The name in the Installer folder may be this very file: a batch cut short by a
            // power cut leaves the file in its place and its second name here.
            if (IsTheFileInItsPlace(leaf)) return RemoveSecondName(leaf, out failureCode);

            // Shares reading alone, so nothing can write, rename or delete the file in the
            // Installer folder while it is compared, nor before this hold has closed on the
            // delete below.
            using var inPlaceFile = DirectoryGuard.OpenChildFileSharingRead(
                _home, leaf, Ntdll.FILE_GENERIC_READ, out var status);
            if (inPlaceFile is null)
            {
                // A folder under the name is refused by the open as a non-directory file,
                // and is not the same file.
                if (status == STATUS_FILE_IS_A_DIRECTORY) return CopyInPlace.Different;
                failureCode = (int)Ntdll.RtlNtStatusToDosError(status);
                return CopyInPlace.Unread;
            }

            if (!Kernel32.GetFileInformationByHandle(inPlaceFile, out var thereInfo)
                || !Kernel32.GetFileInformationByHandle(_handle, out var hereInfo))
            {
                failureCode = Marshal.GetLastWin32Error();
                return CopyInPlace.Unread;
            }
            if ((thereInfo.dwFileAttributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0) return CopyInPlace.Different;
            if (thereInfo.nFileSizeHigh != hereInfo.nFileSizeHigh || thereInfo.nFileSizeLow != hereInfo.nFileSizeLow)
                return CopyInPlace.Different;

            var length = ((long)hereInfo.nFileSizeHigh << 32) | hereInfo.nFileSizeLow;
            switch (SameBytes(_handle, inPlaceFile, length, cancellationToken, out failureCode))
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
        /// Removes this name, a second name of the file that stands at
        /// <paramref name="leaf"/> in the Installer folder, leaving that file as it is. The
        /// mark asks Windows to ignore a read-only attribute; where it cannot and the older
        /// form clears the attribute, the attribute is put back through the name in the
        /// Installer folder once this one has gone.
        /// </summary>
        private CopyInPlace RemoveSecondName(string leaf, out int failureCode)
        {
            failureCode = 0;
            if (!DirectoryGuard.MarkForDelete(_handle, _attributes, out var mark))
            {
                failureCode = Marshal.GetLastWin32Error();
                return CopyInPlace.SecondNameStayed;
            }
            _handle.Dispose();

            if (mark == DeleteMark.Older && (_attributes & Kernel32.FILE_ATTRIBUTE_READONLY) != 0)
            {
                // An open asking to write attributes alone, which no share mode refuses.
                using var inPlace = DirectoryGuard.OpenChildNoFollow(
                    _home, leaf, Kernel32.FILE_READ_ATTRIBUTES | Kernel32.FILE_WRITE_ATTRIBUTES, Ntdll.FILE_OPEN,
                    Ntdll.FILE_OPEN_REPARSE_POINT | Ntdll.FILE_NON_DIRECTORY_FILE);
                if (inPlace is not null) DirectoryGuard.PutReadOnlyBack(inPlace);
            }
            return CopyInPlace.SecondName;
        }

        public void Dispose() => _handle.Dispose();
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
}
