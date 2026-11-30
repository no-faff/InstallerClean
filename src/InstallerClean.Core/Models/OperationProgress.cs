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
/// file already reached a second time and names it. A host puts back the heading a check
/// took, and prints or announces nothing new for it.
/// </param>
public sealed record OperationProgress(
    int CurrentFile,
    int TotalFiles,
    string CurrentFileName,
    BatchCheckProgress? Check = null,
    bool Resumed = false);
