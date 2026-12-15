using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>What one read of a recorded cached-package path showed.</summary>
internal enum RecordedFileState
{
    /// <summary>A file is at the path.</summary>
    There,

    /// <summary>A folder is at the path.</summary>
    NotAFile,

    /// <summary>
    /// Nothing is at the path, or the text is not a name any file can have. Windows
    /// Installer opening the same text meets the same answer, so the record names no
    /// cached file.
    /// </summary>
    Gone,

    /// <summary>
    /// Windows was asked and did not say, or the drive or share the name is on did not
    /// answer. A file may be there.
    /// </summary>
    NotShownGone,
}

/// <summary>
/// Whether the cached file a registry record names is shown to be gone. A file that
/// cannot be read is not shown to be gone: only the answers that say nothing is at the
/// name, or that no file can have the name, are.
/// </summary>
internal static class RecordedCacheFile
{
    private const int ErrorSuccess = 0;
    private const int ErrorFileNotFound = 2;
    private const int ErrorPathNotFound = 3;
    private const int ErrorAccessDenied = 5;
    private const int ErrorInvalidParameter = 87;
    private const int ErrorInvalidName = 123;
    private const int ErrorBadPathname = 161;
    private const int ErrorFilenameExcedRange = 206;

    /// <summary>
    /// What the attribute read of a path showed, from the Windows error it ended in (0 for
    /// success) and the attributes it returned.
    ///
    /// The errors that mean "gone" are written out one by one. Do not use
    /// <c>FrameworkFileSystem.IsPathUnreachableError</c> in their place: it groups the
    /// answers where nothing can be reached (a drive that is not ready, a share that does
    /// not answer, an invalid handle) with the answers where nothing is there, and a
    /// recorded file on a drive that did not answer is not shown to be gone.
    /// </summary>
    internal static RecordedFileState Classify(int error, uint attributes)
    {
        if (error == ErrorSuccess)
            return (attributes & Kernel32.FILE_ATTRIBUTE_DIRECTORY) != 0
                ? RecordedFileState.NotAFile
                : RecordedFileState.There;

        return error switch
        {
            // Nothing is at the name.
            ErrorFileNotFound or ErrorPathNotFound => RecordedFileState.Gone,
            // The text is not a name any file can have.
            ErrorInvalidParameter or ErrorInvalidName or ErrorBadPathname
                or ErrorFilenameExcedRange => RecordedFileState.Gone,
            _ => RecordedFileState.NotShownGone,
        };
    }

    /// <summary>
    /// Reads the attributes of the recorded path. A null or empty path, text that is not a
    /// name, and a path ending in a separator name no file. A path Windows will not make a
    /// full path for any other reason is not shown to be gone.
    /// </summary>
    internal static (int Error, uint Attributes) ReadAttributes(string? path)
    {
        if (path is null || path.Length == 0)
            return (ErrorFileNotFound, 0);

        string fullPath;
        try
        {
            fullPath = FullPaths.GetFullPath(path);
        }
        catch (ArgumentException)
        {
            // The text is not a name any file can have.
            return (ErrorInvalidName, 0);
        }
        catch (FileNotFoundException)
        {
            return (ErrorFileNotFound, 0);
        }
        catch (DirectoryNotFoundException)
        {
            return (ErrorPathNotFound, 0);
        }
        catch (PathTooLongException)
        {
            return (ErrorFilenameExcedRange, 0);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
            or OperationCanceledException)
        {
            // Windows refused the read for another reason (an operation it aborted is
            // OperationCanceledException here), which does not show the file gone.
            return (ErrorAccessDenied, 0);
        }

        // The read takes one separator off the end, which could then answer for a file of
        // that name.
        if (fullPath.Length > 0 && PathText.IsDirectorySeparator(fullPath[fullPath.Length - 1]))
            return (ErrorInvalidName, 0);

        var error = FrameworkFileSystem.FillAttributeInfo(fullPath, out var data);
        return (error, data.dwFileAttributes);
    }
}
