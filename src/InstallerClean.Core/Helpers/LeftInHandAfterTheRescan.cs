using InstallerClean.Models;
using InstallerClean.Services;

namespace InstallerClean.Helpers;

/// <summary>
/// A batch's per-file errors as they stand once the window's scan after the batch has
/// run. That scan puts back first what any batch left in the app's own folder inside the
/// Installer folder (<see cref="IInHandRecovery"/>), so a file the batch could not put
/// back can be in its place again before the finished screen is shown, and the main
/// window behind the screen then names it as put back.
/// </summary>
internal static class LeftInHandAfterTheRescan
{
    /// <summary>
    /// <paramref name="errors"/>, with each <see cref="FileLeftInHand"/> whose file
    /// <paramref name="rescan"/> put back given as the <see cref="IOFailure"/> it now is:
    /// Windows refused the batch's rename back, and the file is in its place. Every other
    /// error, and a file the rescan left where it lies, is as the batch filed it.
    /// </summary>
    /// <remarks>
    /// A FILE IS TAKEN AS PUT BACK ONLY WHERE THE RESCAN PUT BACK A FILE OF ITS NAME, LEFT
    /// NONE, AND THE BATCH'S OWN FOLDER NO LONGER HOLDS IT (<paramref name="exists"/>). Two
    /// batches can each have left a file of one name, and the scan neither counts nor names
    /// a file it finds in use in the folder of a running batch, so a name alone cannot say
    /// which of them went back. Names
    /// are compared without their folders, as Windows compares them, because the batch's
    /// error carries the path as Windows Installer recorded it and the rescan the path it
    /// put the file back to.
    ///
    /// A null <paramref name="rescan"/> is a scan that reported no put-back, or no scan
    /// after the batch, and changes nothing. The count of errors is unchanged
    /// either way, so the card's headings and counts read as they did.
    /// </remarks>
    internal static IReadOnlyList<FileOperationError> Errors(
        IReadOnlyList<FileOperationError> errors, InHandRecoveryResult? rescan, Func<string, bool> exists)
    {
        if (rescan is null || rescan.PutBack.Count == 0 || !errors.OfType<FileLeftInHand>().Any())
            return errors;

        var putBack = new HashSet<string>(rescan.PutBack.Select(path => PathText.GetFileName(path)), StringComparer.OrdinalIgnoreCase);
        putBack.ExceptWith(rescan.LeftForALaterScan.Select(path => PathText.GetFileName(path)));

        return errors
            .Select(error => error is FileLeftInHand left && PutBack(left)
                ? new IOFailure(left.FilePath)
                : error)
            .ToList();

        bool PutBack(FileLeftInHand left)
        {
            var name = PathText.GetFileName(left.FilePath);
            return putBack.Contains(name) && !exists(PathText.Combine(left.InHandFolder, name));
        }
    }
}
