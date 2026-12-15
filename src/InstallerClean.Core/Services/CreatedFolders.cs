using System.IO.Abstractions;
using InstallerClean.Helpers;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Services;

/// <summary>
/// What one Move has made on the way to its destination: the folders to take away again if
/// the Move places nothing, and the folder that was there before it, which they are all
/// made in or below. Disposing of it lets go of the handle held on that folder, and
/// <see cref="Release"/> lets go of it while keeping what a later removal needs.
/// </summary>
public sealed class MadeFolders : IDisposable
{
    /// <summary>The folders the Move made: the destination first, the top-most last.</summary>
    internal List<string> Folders { get; } = [];

    /// <summary>The nearest folder above the destination that was there before the Move, null where nothing was missing.</summary>
    internal string? ExistingAncestor { get; set; }

    /// <summary>The handle on <see cref="ExistingAncestor"/>, where the guard holds one.</summary>
    internal SafeFileHandle? Ancestor { get; set; }

    /// <summary>The final path of the released ancestor, null where it was not released or Windows did not give one.</summary>
    internal string? ReleasedPath { get; private set; }

    /// <summary>The file id of the released ancestor, null where it was not released or the volume gives none.</summary>
    internal FileIdentity? ReleasedIdentity { get; private set; }

    /// <summary>Whether <see cref="Release"/> let go of a handle.</summary>
    internal bool Released { get; private set; }

    /// <summary>
    /// Lets go of the handle on the existing ancestor, so that nothing is held while a
    /// person is asked something: an open handle stops every folder above it being renamed.
    /// What the handle names is read first, and a removal afterwards acts only where the
    /// folder it opens by path answers the same.
    /// </summary>
    internal void Release()
    {
        if (Ancestor is not { } held) return;
        ReleasedPath = InstallerCacheHelpers.TryFinalPathOf(held, out var final) ? final : null;
        ReleasedIdentity = DirectoryGuard.IdOf(held);
        Released = true;
        held.Dispose();
        Ancestor = null;
    }

    /// <summary>
    /// Whether <paramref name="opened"/> is the folder that was released: its final path and
    /// its file id are each the one read then, where one was read, and at least one was.
    /// </summary>
    internal bool IsReleasedFolder(SafeFileHandle opened) =>
        (ReleasedPath is not null || ReleasedIdentity is not null)
        && (ReleasedPath is null
            || (InstallerCacheHelpers.TryFinalPathOf(opened, out var final)
                && string.Equals(final, ReleasedPath, StringComparison.OrdinalIgnoreCase)))
        && (ReleasedIdentity is null || DirectoryGuard.IdOf(opened) == ReleasedIdentity);

    public void Dispose() => Ancestor?.Dispose();
}

/// <summary>
/// The folders a Move makes on the way to the destination it was given. Creating the
/// destination also creates every missing folder above it, so a Move that is then
/// abandoned has more than one folder to take away. The folders to take away are those
/// <see cref="Create"/> lists, and each is removed only while it is empty.
/// </summary>
internal static class CreatedFolders
{
    /// <summary>
    /// The folders on the way to <paramref name="destination"/> that look absent, the
    /// destination first and the top-most last, each spelled as its full path so a
    /// <c>..</c> in the destination names the folders a create would make. Empty where the
    /// destination is there already. A drive root is never listed. Whether a listed folder
    /// was made by the Move is for <see cref="Create"/> to say, from the create.
    /// </summary>
    internal static IReadOnlyList<string> MissingOnPath(IFileSystem fileSystem, string destination)
    {
        var missing = new List<string>();
        string folder;
        try
        {
            folder = PathText.TrimEndingDirectorySeparator(FullPaths.GetFullPath(destination));
        }
        catch
        {
            // A destination that cannot be spelled as a full path cannot be created either.
            return missing;
        }
        while (folder is { Length: > 0 } && !fileSystem.Directory.Exists(folder))
        {
            var parent = PathText.GetDirectoryName(folder);
            if (parent is not { Length: > 0 }) break;
            missing.Add(folder);
            folder = parent;
        }
        return missing;
    }

    /// <summary>
    /// Creates <paramref name="destination"/> and every missing folder above it, and records
    /// in <paramref name="made"/> the folder that was there before them and the folders
    /// <paramref name="guard"/> said it made, in the order <see cref="RemoveWhileEmpty"/>
    /// takes them: the destination first, the top-most last. Nothing is listed that a create
    /// did not say it made, and nothing is created where the destination is there already. A
    /// root that is not there throws as <paramref name="fileSystem"/> says it.
    /// <para>
    /// Each missing folder is created on its own, top-most first. One the guard says was
    /// already there was not made by the Move, so it is not listed, and neither is any
    /// folder made above it, which holds it. One the guard says failed ends the creating
    /// with the guard's own failure thrown, the folders made above it staying listed. One the
    /// guard refuses as inside the Installer folder or a system folder ends it too: the
    /// folders made above it are removed again, and the answer says which refusal it was.
    /// Otherwise the answer is <see cref="FolderCreation.Made"/>: the destination is there.
    /// </para>
    /// </summary>
    internal static FolderCreation Create(
        IFileSystem fileSystem, IDestinationGuard guard, string destination, MadeFolders made)
    {
        var candidates = MissingOnPath(fileSystem, destination);
        if (candidates.Count == 0)
        {
            // A root is never listed. One that is not there is asked of the filesystem,
            // which cannot make a root and throws where it is missing. Nothing else
            // is created here, so a folder gone since the look is not made by path.
            if (PathText.GetDirectoryName(destination) is not { Length: > 0 }
                && !fileSystem.Directory.Exists(destination))
                fileSystem.Directory.CreateDirectory(destination);
            return FolderCreation.Made;
        }
        made.ExistingAncestor = PathText.GetDirectoryName(candidates[candidates.Count - 1]);

        var listed = new List<string>();
        var refused = FolderCreation.Made;
        try
        {
            for (var level = candidates.Count - 1; level >= 0 && refused == FolderCreation.Made; level--)
            {
                var created = guard.TryCreateFolder(candidates[level], made, out var failure);
                switch (created)
                {
                    case FolderCreation.Made:
                        listed.Add(candidates[level]);
                        break;
                    case FolderCreation.AlreadyThere:
                        listed.Clear();
                        break;
                    case FolderCreation.InsideInstallerFolder:
                    case FolderCreation.InsideSystemFolder:
                        refused = created;
                        break;
                    default:
                        throw failure ?? new IOException($"The folder '{candidates[level]}' could not be made.");
                }
            }
        }
        finally
        {
            listed.Reverse();
            made.Folders.AddRange(listed);
        }

        if (refused != FolderCreation.Made) RemoveWhileEmpty(fileSystem, guard, made);
        return refused;
    }

    /// <summary>
    /// Removes the folders <paramref name="made"/> lists, in the order it lists them, each
    /// through <paramref name="guard"/> and so only where it is empty. A folder that is no
    /// longer there is passed over; the first that is there and will not go ends the removal,
    /// so a folder holding anything keeps every folder above it. A failure of the removal
    /// itself ends it too and is not thrown, so it never replaces the error a caller is about
    /// to report.
    /// </summary>
    internal static void RemoveWhileEmpty(
        IFileSystem fileSystem, IDestinationGuard guard, MadeFolders made)
    {
        try
        {
            foreach (var folder in made.Folders)
            {
                if (guard.TryRemoveEmptyFolder(folder, made)) continue;
                if (fileSystem.Directory.Exists(folder)) return;
            }
        }
        catch
        {
        }
    }
}
