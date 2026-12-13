using InstallerClean.Services;

namespace InstallerClean.Models;

/// <summary>One report from a Move or a Delete while it runs.</summary>
/// <param name="CurrentFile">How many files the batch has reached, the one named among them.</param>
/// <param name="TotalFiles">How many files are in the batch now. A check made in the middle of a batch can drop some.</param>
/// <param name="CurrentFileName">The file the batch has just reached. Empty where <paramref name="Check"/> is set.</param>
/// <param name="Check">
/// Set where the report is not of a file: the batch is waiting for Windows Installer, is
/// making its check again, or that check is waiting on a source folder. Null for a file's
/// own line.
/// </param>
/// <param name="Resumed">
/// True where the line is not of a file newly reached and the count has not moved: the
/// batch goes on after a check in the middle of it that reported, naming the file it goes
/// on with where that file is still in the batch and not finished with, and nothing where
/// no file is in hand, or it tries a
/// file already reached a second time and names it, or a Move by copy is partway through the
/// file it names (<paramref name="BytesDone"/> has moved on and the count has not). A host
/// puts back the heading a check took, and prints or announces nothing new for it.
/// </param>
/// <param name="BytesDone">
/// Where a Move copies its files to another volume: the bytes of the files finished with,
/// and of the file in hand as far as it has been copied, never fewer than an earlier
/// report of the batch gave and never more than <paramref name="BytesTotal"/>. -1 where the
/// batch is counted in files only, as a Delete and a Move by rename are.
/// </param>
/// <param name="BytesTotal">
/// The bytes of the files still in the batch, which a check made in the middle of it can
/// lower. -1 where <paramref name="BytesDone"/> is.
/// </param>
public sealed record OperationProgress(
    int CurrentFile,
    int TotalFiles,
    string CurrentFileName,
    BatchCheckProgress? Check = null,
    bool Resumed = false,
    long BytesDone = -1,
    long BytesTotal = -1);
