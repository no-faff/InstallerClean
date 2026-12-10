using System.IO.Abstractions;
using InstallerClean.Helpers;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Services;

/// <summary>
/// What one Move has made on the way to its destination: the folders to take away again if
/// the Move places nothing, and the folder that was there before it, which they are all
/// made in or below.
/// </summary>
public sealed class MadeFolders : IDisposable
{
    /// <summary>The folders the Move made: the destination first, the top-most last.</summary>
    internal List<string> Folders { get; } = [];

    /// <summary>The nearest folder above the destination that was there before the Move, null where nothing was missing.</summary>
    internal string? ExistingAncestor { get; set; }

    /// <summary>The handle on <see cref="ExistingAncestor"/>, where the guard holds one.</summary>
    internal SafeFileHandle? Ancestor { get; set; }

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
    /// Creates <paramref name="destination"/> and every missing folder above it, and adds
    /// to <paramref name="folders"/> the folders <paramref name="guard"/> said it made, in
    /// the order <see cref="RemoveWhileEmpty"/> takes them: the destination first, the
    /// top-most last. Nothing is listed that a create did not say it made.
    /// <para>
    /// Each missing folder is created on its own, top-most first. One the guard says was
    /// already there was not made by the Move, so it is not listed, and neither is any
    /// folder made above it, which holds it. One the guard says failed ends the creating
    /// and is not listed either, nor is any folder below it; the folders made above it
    /// stay listed. Where nothing was missing, or the creating ended on a failure, the
    /// destination is then created through <paramref name="fileSystem"/>, which makes
    /// whatever is left or throws the failure, with the folders already made listed.
    /// </para>
    /// </summary>
    internal static FolderCreation Create(
        IFileSystem fileSystem, IDestinationGuard guard, string destination, MadeFolders folders)
    {
        var candidates = MissingOnPath(fileSystem, destination);
        if (candidates.Count > 0)
            folders.ExistingAncestor = PathText.GetDirectoryName(candidates[candidates.Count - 1]);
        var made = new List<string>();
        var ended = false;
        try
        {
            for (var level = candidates.Count - 1; level >= 0; level--)
            {
                var created = guard.TryCreateFolder(candidates[level], folders, out _);
                if (created == FolderCreation.Made)
                {
                    made.Add(candidates[level]);
                }
                else if (created == FolderCreation.AlreadyThere)
                {
                    made.Clear();
                }
                else
                {
                    ended = true;
                    break;
                }
            }
        }
        finally
        {
            made.Reverse();
            folders.Folders.AddRange(made);
        }

        if (candidates.Count == 0 || ended)
            fileSystem.Directory.CreateDirectory(destination);
        return FolderCreation.Made;
    }

    /// <summary>
    /// Removes <paramref name="folders"/> in the order given, each through
    /// <paramref name="guard"/> and so only where it is empty. The list is the one
    /// <see cref="Create"/> leaves: each folder's parent is the next in it, and the
    /// parent of the last is a folder that was there before the Move, which the guard is
    /// told as the existing ancestor. A folder that is no longer there is passed over;
    /// the first that is there and will not go ends the removal, so a folder holding
    /// anything keeps every folder above it. A failure of the removal itself ends it too
    /// and is not thrown, so it never replaces the error a caller is about to report.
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
