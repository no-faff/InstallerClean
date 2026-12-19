using System.IO.Abstractions;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>
/// Makes each act by path through an injected <see cref="IFileSystem"/>, for the test
/// seam where that filesystem is a substitute, so a test of a Move or a Delete follows a
/// file out of its place, back, onward or away. The app never uses it: the production
/// path takes <see cref="HandleInHandFolder"/>, which a wiring test holds.
///
/// IT SHOWS THE ORDER OF THE STEPS AND NOTHING ABOUT WHAT WINDOWS REFUSES. A substitute
/// has no handles and no sharing, so a file held here can be opened by anything. What an
/// open that shares nothing keeps out is shown by the tests of the app's own, on Windows.
/// </summary>
internal sealed class ByPathInHandFolder(IFileSystem fileSystem) : IInHandFolder
{
    private readonly IFileSystem _fs = fileSystem;

    public IInHandBatch? OpenBatch(string installerFolder, out int failureCode)
    {
        failureCode = 0;
        var folder = PathText.Combine(
            PathText.Combine(installerFolder, InHandFolders.FolderName), Guid.NewGuid().ToString("N"));
        try
        {
            _fs.Directory.CreateDirectory(PathText.Combine(folder, InHandFolders.SecondNamesFolderName));
            return new Batch(_fs, folder);
        }
        catch (Exception ex)
        {
            failureCode = ByPathDestinationGuard.Win32CodeOf(ex);
            return null;
        }
    }

    // The listings below are allowed here as the by-path destination guard's own reads
    // are: they read only through the filesystem a test substitutes.
#pragma warning disable RS0030
    public ILeftInHand? OpenLeft(string installerFolder, out bool unopened)
    {
        unopened = false;
        var inHand = PathText.Combine(installerFolder, InHandFolders.FolderName);
        try
        {
            if (!_fs.Directory.Exists(inHand)) return null;

            var batches = new List<LeftBatch>();
            foreach (var folder in _fs.Directory.GetDirectories(inHand))
            {
                var name = PathText.GetFileName(folder);
                var files = new List<LeftFile>();
                foreach (var file in _fs.Directory.GetFiles(folder))
                {
                    var info = _fs.FileInfo.New(file);
                    files.Add(new LeftFile(name, PathText.GetFileName(file), info.Length, info.Attributes));
                }
                var secondNames = PathText.Combine(folder, InHandFolders.SecondNamesFolderName);
                if (_fs.Directory.Exists(secondNames))
                    foreach (var file in _fs.Directory.GetFiles(secondNames))
                    {
                        var info = _fs.FileInfo.New(file);
                        files.Add(new LeftFile(name, PathText.GetFileName(file), info.Length, info.Attributes, AsSecondName: true));
                    }
                batches.Add(new LeftBatch(name, files));
            }
            return new Left(_fs, installerFolder, inHand, batches);
        }
        catch
        {
            unopened = true;
            return null;
        }
    }

    private sealed class Left(IFileSystem fs, string installerFolder, string inHand, IReadOnlyList<LeftBatch> batches)
        : ILeftInHand
    {
        public IReadOnlyList<LeftBatch> Batches { get; } = batches;

        public bool EveryBatchListed => true;

        public IReadOnlyList<string> UnlistedBatches => Array.Empty<string>();

        // A substitute filesystem has no handles, so nothing holds a folder.
        public bool BatchFolderHeld(string batch) => false;

        // Nor second names: each path is a file of its own.
        public bool IsASecondName(LeftFile file) => false;

        public bool IsGone(LeftFile file)
        {
            var path = PathText.Combine(FolderOf(file), file.Name);
            return !fs.File.Exists(path) && !fs.Directory.Exists(path);
        }

        public FileHold Hold(LeftFile file)
        {
            var folder = FolderOf(file);
            var path = PathText.Combine(folder, file.Name);
            try
            {
                if (!fs.File.Exists(path))
                    return new FileHold(fs.Directory.Exists(path) ? HoldOutcome.NotAPlainFile : HoldOutcome.Gone);
                if (fs.File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
                    return new FileHold(HoldOutcome.NotAPlainFile);
                return new FileHold(
                    HoldOutcome.Held,
                    new HeldFile(fs, PathText.Combine(installerFolder, file.Name), folder, lyingAt: path));
            }
            catch (Exception ex)
            {
                var error = ByPathDestinationGuard.Win32CodeOf(ex);
                return new FileHold(HandleInHandFolder.OutcomeOf(error), WindowsError: error);
            }
        }

        private string FolderOf(LeftFile file) => file.AsSecondName
            ? PathText.Combine(PathText.Combine(inHand, file.Batch), InHandFolders.SecondNamesFolderName)
            : PathText.Combine(inHand, file.Batch);

        public void Dispose()
        {
            // Each folder goes only where it is empty, as the app's own does.
            try
            {
                foreach (var batch in Batches)
                {
                    var folder = PathText.Combine(inHand, batch.Name);
                    foreach (var each in new[] { PathText.Combine(folder, InHandFolders.SecondNamesFolderName), folder })
                        if (fs.Directory.Exists(each) && !fs.Directory.EnumerateFileSystemEntries(each).Any())
                            fs.Directory.Delete(each);
                }
                if (fs.Directory.Exists(inHand) && !fs.Directory.EnumerateFileSystemEntries(inHand).Any())
                    fs.Directory.Delete(inHand);
            }
            catch
            {
            }
        }
    }
#pragma warning restore RS0030

    private sealed class Batch(IFileSystem fs, string folder) : IInHandBatch
    {
        public string Folder { get; } = folder;

        public string SecondNamesFolder => PathText.Combine(Folder, InHandFolders.SecondNamesFolderName);

        public string Name => PathText.GetFileName(Folder);

        public bool FolderRemoved { get; private set; }

        public FileHold Hold(string path)
        {
            try
            {
                if (!fs.File.Exists(path))
                    return new FileHold(fs.Directory.Exists(path) ? HoldOutcome.NotAPlainFile : HoldOutcome.Gone);
                var attributes = fs.File.GetAttributes(path);
                if (attributes.HasFlag(FileAttributes.ReparsePoint)) return new FileHold(HoldOutcome.NotAPlainFile);
                return new FileHold(HoldOutcome.Held, new HeldFile(fs, path, SecondNamesFolder));
            }
            catch (Exception ex)
            {
                var error = ByPathDestinationGuard.Win32CodeOf(ex);
                return new FileHold(HandleInHandFolder.OutcomeOf(error), WindowsError: error);
            }
        }

        public CopySourceOpen OpenToCopy(string path)
        {
            try
            {
                if (!fs.File.Exists(path))
                    return new CopySourceOpen(fs.Directory.Exists(path) ? HoldOutcome.NotAPlainFile : HoldOutcome.Gone);
                var attributes = fs.File.GetAttributes(path);
                if (attributes.HasFlag(FileAttributes.ReparsePoint)) return new CopySourceOpen(HoldOutcome.NotAPlainFile);

                // Allowed here as the by-path destination guard's own reads are: this
                // reads only through the filesystem a test substitutes.
#pragma warning disable RS0030
                var content = fs.File.Open(path, FileMode.Open, FileAccess.Read, FileShare.Read);
#pragma warning restore RS0030
                return new CopySourceOpen(
                    HoldOutcome.Held, new CopySource(content, StampOf(fs, path, content.Length), attributes));
            }
            catch (Exception ex)
            {
                var error = ByPathDestinationGuard.Win32CodeOf(ex);
                return new CopySourceOpen(HandleInHandFolder.OutcomeOf(error), WindowsError: error);
            }
        }

        /// <summary>The same drive or share answers that a rename reaches it, as a volume does for the app's own.</summary>
        public RenameReach ReachOf(DestinationFolder destination, out int failureCode)
        {
            failureCode = 0;
            return string.Equals(
                PathText.GetPathRoot(Folder), PathText.GetPathRoot(destination.Path), StringComparison.OrdinalIgnoreCase)
                ? RenameReach.SameVolume
                : RenameReach.AnotherVolume;
        }

        // A substitute filesystem keeps no file identities.
        public FileIdentity? IdentityAt(string path) => null;

        public FileIdentity? IdentityAt(DestinationFolder destination, string name) => null;

        public void Dispose()
        {
            // Each folder goes only where it is empty, as the app's own does.
            foreach (var each in new[] { SecondNamesFolder, Folder, PathText.GetDirectoryName(Folder) })
            {
                try
                {
                    if (each is not null && fs.Directory.Exists(each)) fs.Directory.Delete(each);
                }
                catch
                {
                    return;
                }
                if (each == Folder) FolderRemoved = true;
            }
        }
    }

    /// <summary>
    /// A stamp from what a path gives: the length and the last-write time. A substitute
    /// keeps no file IDs and no change times, so every file's identity here is the same
    /// empty one and every change time nought.
    /// </summary>
#pragma warning disable RS0030
    private static FileStamp StampOf(IFileSystem fs, string path, long length) =>
        new(default, length, fs.File.GetLastWriteTimeUtc(path).ToFileTimeUtc(), 0);
#pragma warning restore RS0030

    private sealed class CopySource(Stream content, FileStamp stamp, FileAttributes attributes) : ICopySource
    {
        public Stream Content { get; } = content;
        public FileStamp Stamp { get; } = stamp;
        public bool StampRead => true;
        public FileAttributes Attributes { get; } = attributes;

        public void Dispose() => Content.Dispose();
    }

    /// <param name="secondNames">The batch's folder of second names, where <see cref="TakeOut"/> moves the file.</param>
    /// <param name="lyingAt">
    /// For a file an earlier batch left: where it lies, in that batch's folder or its folder
    /// of second names. Null for a file held in its place.
    /// </param>
    private sealed class HeldFile(IFileSystem fs, string recordedPath, string secondNames, string? lyingAt = null)
        : IHeldFile
    {
        private string _current = lyingAt ?? recordedPath;

        public string RecordedPath { get; } = recordedPath;

        public bool IsOut { get; private set; } = lyingAt is not null;

        public bool TryReadStamp(out FileStamp stamp)
        {
            stamp = default;
            try
            {
                stamp = StampOf(fs, _current, fs.FileInfo.New(_current).Length);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool TakeOut(out int failureCode)
        {
            if (!Move(PathText.Combine(secondNames, PathText.GetFileName(RecordedPath)), out failureCode)) return false;
            IsOut = true;
            return true;
        }

        public bool PutBack(out int failureCode)
        {
            if (!Move(RecordedPath, out failureCode)) return false;
            IsOut = false;
            return true;
        }

        public bool MoveInto(DestinationFolder destination, string name, out int failureCode)
        {
            if (!Move(PathText.Combine(destination.Path, name), out failureCode)) return false;
            IsOut = false;
            return true;
        }

        public bool Delete(out int failureCode)
        {
            failureCode = 0;
            FileAttributes? cleared = null;
            try
            {
                var attributes = fs.File.GetAttributes(_current);
                if (attributes.HasFlag(FileAttributes.ReadOnly))
                {
                    fs.File.SetAttributes(_current, attributes & ~FileAttributes.ReadOnly);
                    cleared = attributes;
                }
                fs.File.Delete(_current);
                return true;
            }
            catch (Exception ex)
            {
                failureCode = ByPathDestinationGuard.Win32CodeOf(ex);
                if (cleared is { } original)
                {
                    try { fs.File.SetAttributes(_current, original); } catch { }
                }
                return false;
            }
        }

        public CopyInPlace RemoveIfItsPlaceHoldsTheSameFile(CancellationToken cancellationToken, out int failureCode)
        {
            failureCode = 0;
            if (lyingAt is null || !IsOut)
                throw new InvalidOperationException("Only a file an earlier batch left, out of its place, is compared with the file in its place.");
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                if (fs.Directory.Exists(RecordedPath)) return CopyInPlace.Different;
                if (fs.File.GetAttributes(RecordedPath).HasFlag(FileAttributes.ReparsePoint)) return CopyInPlace.Different;
                // Allowed here as the by-path destination guard's own reads are: these
                // read only through the filesystem a test substitutes.
#pragma warning disable RS0030
                var there = fs.File.ReadAllBytes(RecordedPath);
                var here = fs.File.ReadAllBytes(_current);
#pragma warning restore RS0030
                if (!Enumerable.SequenceEqual(there, here)) return CopyInPlace.Different;
            }
            catch (Exception ex)
            {
                failureCode = ByPathDestinationGuard.Win32CodeOf(ex);
                return CopyInPlace.Unread;
            }
            return Delete(out failureCode) ? CopyInPlace.Removed : CopyInPlace.DeleteRefused;
        }

        // A name already taken refuses the rename, as it does for the app's own.
        private bool Move(string to, out int failureCode)
        {
            failureCode = 0;
            try
            {
                if (fs.File.Exists(to) || fs.Directory.Exists(to))
                {
                    failureCode = Kernel32.ERROR_ALREADY_EXISTS;
                    return false;
                }
                fs.File.Move(_current, to);
                _current = to;
                return true;
            }
            catch (Exception ex)
            {
                failureCode = ByPathDestinationGuard.Win32CodeOf(ex);
                return false;
            }
        }

        public void Dispose() { }
    }
}
