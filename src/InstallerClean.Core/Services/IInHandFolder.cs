using InstallerClean.Helpers;

namespace InstallerClean.Services;

/// <summary>
/// The app's own folder inside the Installer folder, where a file being removed has a
/// second name for a moment. A Move or Delete opens each file so that nothing else can
/// open it to read or write, gives it a second name in the batch's folder here
/// (<see cref="InHandFolders.SecondNamesFolderName"/>), marks its
/// name in the Installer folder for deletion so that Windows refuses every open of that
/// name, looks once more at whether Windows Installer is busy or its records have changed,
/// and only then lets the file go or sends it on. Where that look says no, the mark comes
/// off and the second name goes, and the file is in its place. It never leaves it.
///
/// WHY A FILE IS MARKED BEFORE THE LAST LOOK. Windows Installer takes up a cached file only
/// where it finds the file at its recorded path, and writes its record of the use before it
/// looks. A marked name answers every open, Windows Installer's included, as no usable file.
/// So a file whose name has been marked, with the records then read unchanged, has not been
/// taken up, however long the app's own calls took. An operation that meets the marked name
/// goes on as it would with no file there: a repair can drop its record of a patch whose file
/// it could not open. The last look then reads the records changed and the file goes back,
/// as a file that record no longer names.
///
/// AT MOST ONE FILE IS EVER MARKED, and only for the calls that remove it.
///
/// THE SECOND NAME IS FOR A PROCESS KILLED WHILE A NAME IS MARKED. Windows then closes the
/// app's handles and the marked name goes, before the last look has been acted on; the file
/// is whole under its second name here, and the next scan gives it its name back. A power
/// cut forgets the mark, and leaves the file in its place.
///
/// <see cref="HandleInHandFolder"/> is the way the app does it, on file handles;
/// <see cref="ByPathInHandFolder"/> is the one the test seams use, where the filesystem
/// is a substitute.
/// </summary>
public interface IInHandFolder
{
    /// <summary>
    /// Makes a folder for one batch inside <see cref="InHandFolders.FolderName"/> in
    /// <paramref name="installerFolder"/>, and keeps it open until the batch is disposed
    /// of. Null where it could not be made, with the Windows error in
    /// <paramref name="failureCode"/>; nothing has been touched then.
    /// </summary>
    IInHandBatch? OpenBatch(string installerFolder, out int failureCode);

    /// <summary>
    /// Opens what earlier batches left in <see cref="InHandFolders.FolderName"/> inside
    /// <paramref name="installerFolder"/>: the batches' folders that are there, and the
    /// files in each. Null where there is no such folder, or it does not open as a folder
    /// of its own, and there is then nothing this can put back.
    ///
    /// <paramref name="unopened"/> is true where the answer is null and a folder may be
    /// there with files in it: it, or the Installer folder, would not open or list. It is
    /// false where the folder is not there or is being removed, as one is whose last batch
    /// has just ended, and where the answer is not null.
    ///
    /// A BATCH THAT ENDS LEAVES NOTHING. A process killed with a file's name marked leaves
    /// that one file in its batch's folder, whole, under its second name, and a file Windows
    /// would not let a batch put back stays the same way. A power cut can leave a second name
    /// there of a file that is in its place. The scan deals with each before it lists
    /// anything (<see cref="IInHandRecovery"/>).
    /// </summary>
    ILeftInHand? OpenLeft(string installerFolder, out bool unopened);
}

/// <summary>Names the app's own folder inside the Installer folder.</summary>
public static class InHandFolders
{
    /// <summary>
    /// The folder inside the Installer folder that holds each batch's own. The scan lists
    /// only the files directly in the Installer folder, so nothing in here is ever listed.
    /// </summary>
    public const string FolderName = "InstallerClean-temp";

    /// <summary>
    /// The full path of <see cref="FolderName"/> as a person reads it, in the Installer folder
    /// spelt as it is on disk (<see cref="InstallerCacheHelpers.InstallerFolderAsShown"/>).
    /// </summary>
    internal static string FolderAsShown => PathText.Combine(InstallerCacheHelpers.InstallerFolderAsShown, FolderName);

    /// <summary>
    /// The folder inside each batch's folder where the batch gives a file its second name.
    ///
    /// A SECOND NAME IS MADE ONE FOLDER DOWN, OUT OF REACH OF THE PUT-BACK TASK OF
    /// INSTALLERCLEAN 3.9.0 AND 3.9.1, which a PC that ran either can still have registered.
    /// That task moves each .msi and .msp file directly in a batch's folder into the
    /// Installer folder by its path, wherever Windows PowerShell's Test-Path answers that its
    /// name there is free. Test-Path answers so for a marked name, and Windows lets the move
    /// of a second name onto the marked name of the same file through: the second name goes,
    /// and the name in the Installer folder is an ordinary one again. The file would then be
    /// usable during the last look, deleted with what the batch holds as its second name, and
    /// deleted by a kill with no other name to keep it. That task, and those versions' own
    /// put-back, list only the files directly in each batch's folder.
    ///
    /// So a file a killed batch left under its second name is put back by a scan or an
    /// uninstall of a copy of the app that reads this folder. A copy of 3.9.0 or 3.9.1
    /// leaves it where it is, whole, and the next scan of this version or a later one puts it
    /// back.
    /// </summary>
    public const string SecondNamesFolderName = "marked";

    private const string ProbePrefix = "InstallerClean-";
    private const string ProbeSuffix = ".tmp";

    /// <summary>
    /// A new name for the empty file a batch makes in its own folder to ask whether a
    /// rename reaches a destination (<see cref="IInHandBatch.ReachOf"/>).
    /// </summary>
    internal static string NewProbeName() => ProbePrefix + Guid.NewGuid().ToString("N") + ProbeSuffix;

    /// <summary>
    /// Whether <paramref name="name"/> is one <see cref="NewProbeName"/> gives. No cached
    /// file has such a name: Windows Installer names its cached files with the extensions
    /// .msi and .msp.
    /// </summary>
    internal static bool IsProbeName(string name)
    {
        if (name.Length != ProbePrefix.Length + 32 + ProbeSuffix.Length
            || !name.StartsWith(ProbePrefix, StringComparison.OrdinalIgnoreCase)
            || !name.EndsWith(ProbeSuffix, StringComparison.OrdinalIgnoreCase))
            return false;

        for (var i = ProbePrefix.Length; i < ProbePrefix.Length + 32; i++)
        {
            var c = name[i];
            if (c is not ((>= '0' and <= '9') or (>= 'a' and <= 'f') or (>= 'A' and <= 'F'))) return false;
        }
        return true;
    }
}

/// <summary>
/// What earlier batches left in the app's own folder, as it stood when this was opened.
/// Disposing of it removes each batch's folder that is empty, and the folder above them
/// where that is empty; a folder a running batch has open stays, as Windows refuses to
/// remove it.
///
/// A FILE HERE IS REACHED THROUGH <see cref="Hold"/> AND NEVER BY ITS PATH. A batch running
/// in another process has its file open so that nothing else can open it, so the hold of
/// that file answers <see cref="HoldOutcome.InUse"/> and the file is not touched. A
/// rename by path would take it out from under that batch.
/// </summary>
public interface ILeftInHand : IDisposable
{
    /// <summary>Each batch's folder that was there and could be listed, with what it holds.</summary>
    IReadOnlyList<LeftBatch> Batches { get; }

    /// <summary>
    /// Whether every batch's folder that was there is in <see cref="Batches"/>. False where one
    /// would not open or list, so that what it holds is not known; a folder that went between
    /// the listing and its own open is not counted against it.
    /// </summary>
    bool EveryBatchListed { get; }

    /// <summary>
    /// The names of the batch folders <see cref="EveryBatchListed"/> is false for: there,
    /// and not to be opened or listed. The put-back says which it did not see into and does
    /// nothing with them.
    /// </summary>
    IReadOnlyList<string> UnlistedBatches { get; }

    /// <summary>
    /// Opens <paramref name="file"/> where it lies so that nothing else can open it,
    /// without following a link. The held file is out of its place
    /// (<see cref="IHeldFile.IsOut"/>), its <see cref="IHeldFile.RecordedPath"/> is its
    /// own name directly in the Installer folder, and <see cref="IHeldFile.PutBack"/>
    /// renames it there, replacing nothing. Where that name is taken,
    /// <see cref="IHeldFile.RemoveIfItsPlaceHoldsTheSameFile"/> tells whether the two are
    /// one file under two names, and otherwise compares them.
    /// </summary>
    FileHold Hold(LeftFile file);

    /// <summary>
    /// Whether something holds the folder of the batch named <paramref name="batch"/> so that
    /// it cannot be deleted: Windows refuses an open of it asking for delete access, sharing
    /// everything, as a sharing violation. A running batch holds its folder that way for as
    /// long as it runs (<see cref="IInHandBatch"/>), and so does a process whose working folder
    /// it is, a command prompt among them. The open shares everything and is closed at once;
    /// while it lasts, the one open it refuses is another sharing no delete on the same
    /// folder, which no batch makes on a folder it is not running in, and a batch ending at
    /// that moment leaves the temporary folder for the next put-back to remove. False where
    /// the folder opens, is gone or will not open for any other reason.
    /// </summary>
    bool BatchFolderHeld(string batch);

    /// <summary>
    /// Whether <paramref name="file"/>, one this listing holds, is no longer in its batch's
    /// folder. True only where that folder is gone or being removed, or lists and holds no
    /// entry of that name; false where it will not open or list for any other reason. The
    /// file itself is not opened, so a batch running in another process, which holds its
    /// file sharing nothing, is not disturbed.
    /// </summary>
    bool IsGone(LeftFile file);

    /// <summary>
    /// Whether <paramref name="file"/>, one this listing holds, is a second name of the file
    /// that stands under its name directly in the Installer folder: the two names are one
    /// file on one volume. Each name is opened asking only to read attributes and sharing
    /// everything, which Windows lets in beside any other open, so it answers where the file
    /// is in use and a hold of it is refused. False where either will not open or the two are
    /// different files.
    /// </summary>
    bool IsASecondName(LeftFile file);
}

/// <summary>One batch's folder as an earlier batch left it.</summary>
/// <param name="Name">The folder's name inside <see cref="InHandFolders.FolderName"/>.</param>
/// <param name="Files">
/// The files in it, and those in its <see cref="InHandFolders.SecondNamesFolderName"/> folder.
/// No other folder in it is listed: no batch makes one.
/// </param>
public sealed record LeftBatch(string Name, IReadOnlyList<LeftFile> Files);

/// <summary>One file in a batch's folder, or in that folder's <see cref="InHandFolders.SecondNamesFolderName"/> folder.</summary>
/// <param name="Batch">The name of the batch's folder it is in.</param>
/// <param name="Name">The file's name, which is its name in the Installer folder.</param>
/// <param name="Length">Its length in bytes, as the folder's listing gave it.</param>
/// <param name="Attributes">Its attributes, as the folder's listing gave them.</param>
/// <param name="AsSecondName">
/// Whether it is in the batch's <see cref="InHandFolders.SecondNamesFolderName"/> folder, where a
/// batch gives a file its second name. A file directly in the batch's folder is one an older
/// copy of the app moved out of its place, or the empty file of <see cref="IsProbe"/>.
/// </param>
public sealed record LeftFile(
    string Batch, string Name, long Length, FileAttributes Attributes = default, bool AsSecondName = false)
{
    /// <summary>
    /// The folder the file is in, from the Installer folder down: the app's folder, the
    /// batch's, and its <see cref="InHandFolders.SecondNamesFolderName"/> folder where the file is in that.
    /// </summary>
    public string Folder => AsSecondName
        ? InHandFolders.FolderName + "\\" + Batch + "\\" + InHandFolders.SecondNamesFolderName
        : InHandFolders.FolderName + "\\" + Batch;

    /// <summary>
    /// Whether this is the empty file a batch makes to ask whether a rename reaches a
    /// destination, left by a process that died before removing it. It was never in the
    /// Installer folder and is removed, never put there.
    /// </summary>
    public bool IsProbe => Length == 0 && InHandFolders.IsProbeName(Name);
}

/// <summary>
/// One batch's folder, open for as long as the batch runs. Disposing of it removes the
/// folder, and the folder above it, each only where it is empty.
///
/// A FOLDER FOR EACH BATCH, so a file a killed batch left behind can never stand in the
/// way of a later batch taking a file Windows has since cached under the same name.
/// </summary>
public interface IInHandBatch : IDisposable
{
    /// <summary>The batch's folder, as a full path.</summary>
    string Folder { get; }

    /// <summary>
    /// The batch's folder of second names (<see cref="InHandFolders.SecondNamesFolderName"/>), as a
    /// full path: where a file the batch could not put back is left.
    /// </summary>
    string SecondNamesFolder { get; }

    /// <summary>The batch's folder's own name inside <see cref="InHandFolders.FolderName"/>: 32 hex digits.</summary>
    string Name { get; }

    /// <summary>
    /// Whether disposing of the batch removed its folder, which it does only where nothing is
    /// left in it. False until then, and false where a file stayed or the folder would not go.
    /// </summary>
    bool FolderRemoved { get; }

    /// <summary>
    /// Opens the file at <paramref name="path"/> where it stands, so that nothing else
    /// can open it to read, write or run it, without following a link. The file has not
    /// moved.
    ///
    /// THE OPEN SHARES DELETION AND NOTHING ELSE, so Windows refuses it whenever anything
    /// has the file open to read, write or run it, and that refusal is
    /// <see cref="HoldOutcome.InUse"/>: an answer from Windows that something is using the
    /// file at this moment. It is what keeps a file whose installer has a window open and
    /// has raised no other sign. Deletion is shared because the take opens a second handle
    /// on the file's second name, with the right to delete it, beside this one, and Windows
    /// lets that in only where each handle shares deletion. It lets in an open by another
    /// program that asks only to delete or rename the file too, and the take reads the
    /// file's name again once it is marked for that reason. Sharing reading or writing would
    /// let Windows Installer open the file beside the hold; share nothing more. Two batches
    /// never hold one file: the single-instance lock keeps two batches from running at once.
    /// </summary>
    FileHold Hold(string path);

    /// <summary>
    /// Opens the file at <paramref name="path"/> to read it for a copy, sharing reading
    /// and nothing else, without following a link. Windows Installer's own opens of a
    /// cached file succeed beside this handle, so an installation that runs while a
    /// copy is being made is not disturbed by it.
    /// </summary>
    CopySourceOpen OpenToCopy(string path);

    /// <summary>
    /// Whether a file can be renamed from this batch's folder into
    /// <paramref name="destination"/>, asked of Windows by renaming an empty file of the
    /// app's own there and removing it. A Move must know before it takes any file: the take
    /// sends a file on by renaming its second name, made in this folder, into the
    /// destination, and a file that cannot go by a rename is copied first, with the original
    /// untouched in its place.
    /// </summary>
    RenameReach ReachOf(DestinationFolder destination, out int failureCode);

    /// <summary>
    /// Which file is at <paramref name="path"/>, read by an open that asks only to read
    /// attributes and shares everything, so it neither waits on nor keeps out any other
    /// open, without following a link. Null where nothing opens there, what opens is a link
    /// or a folder, or the identity will not read, and wherever files have no identity to
    /// read, as on a substitute filesystem.
    /// </summary>
    FileIdentity? IdentityAt(string path);

    /// <summary>
    /// Which file is under <paramref name="name"/> in <paramref name="destination"/>, read as
    /// <see cref="IdentityAt(string)"/> reads it, relative to the destination's own handle
    /// where it has one.
    /// </summary>
    FileIdentity? IdentityAt(DestinationFolder destination, string name);
}

/// <summary>Whether a rename from the batch's folder reaches a destination.</summary>
public enum RenameReach
{
    /// <summary>
    /// The question was not answered, so nothing is established. First member so that it
    /// is what the type's own zero carries. A Move treats it as
    /// <see cref="AnotherVolume"/>: a copy made first is right on any volume.
    /// </summary>
    Unestablished,

    /// <summary>The rename worked: the destination is on the Installer folder's volume.</summary>
    SameVolume,

    /// <summary>Windows answered that the destination is on another volume.</summary>
    AnotherVolume,
}

/// <summary>What <see cref="IInHandBatch.Hold"/> found.</summary>
public enum HoldOutcome
{
    /// <summary>
    /// The open failed for a reason no other member names; the Windows error is in
    /// <see cref="FileHold.WindowsError"/>. First member so that it is what the type's
    /// own zero carries.
    /// </summary>
    Refused,

    /// <summary>The file is open to the app alone, in its place.</summary>
    Held,

    /// <summary>Something else has the file open.</summary>
    InUse,

    /// <summary>Nothing is at the path.</summary>
    Gone,

    /// <summary>What is at the path is a link or a folder, which the app does not act on.</summary>
    NotAPlainFile,
}

/// <summary>The answer to <see cref="IInHandBatch.Hold"/>: the outcome, and the held file where there is one.</summary>
public readonly record struct FileHold(HoldOutcome Outcome, IHeldFile? File = null, int WindowsError = 0);

/// <summary>
/// The answer to <see cref="IInHandBatch.OpenToCopy"/>, with the outcomes
/// <see cref="IInHandBatch.Hold"/> has: <see cref="HoldOutcome.Held"/> is an open source,
/// which holds the file only against being written or deleted.
/// </summary>
public readonly record struct CopySourceOpen(HoldOutcome Outcome, ICopySource? Source = null, int WindowsError = 0);

/// <summary>
/// What tells one state of one file from any other: which file it is, how long it is,
/// when it was last written and when it last changed. The change time moves on any write,
/// any rename, any new name and any change of its attributes or permissions, and not on a
/// read. A copy is made from one open of a file and the file is then taken through
/// another; the two opens are of the same bytes where their stamps are equal. The full
/// check's reading of each file (<see cref="StandingCheck.Baseline"/>) is compared with the
/// file as it is held, before it is given its second name.
/// </summary>
public readonly record struct FileStamp(FileIdentity Identity, long Length, long LastWriteTime, long ChangeTime);

/// <summary>A file open for a copy to be read from.</summary>
public interface ICopySource : IDisposable
{
    /// <summary>The file's bytes, from the start.</summary>
    Stream Content { get; }

    /// <summary>The file's stamp, read from the open handle, where <see cref="StampRead"/> says it was read.</summary>
    FileStamp Stamp { get; }

    /// <summary>Whether <see cref="Stamp"/> could be read. A copy is made only of a file whose stamp was read.</summary>
    bool StampRead { get; }

    /// <summary>The file's attributes, read from the open handle, for the copy to carry.</summary>
    FileAttributes Attributes { get; }
}

/// <summary>
/// A file the app has open so that nothing else can open it to read, write or run it, and
/// every act on it is made through its own handles. A file a batch holds is in its place,
/// usable or out of use (<see cref="IsOut"/>); a file an earlier batch left is in that
/// batch's folder.
///
/// DISPOSING OF A FILE A BATCH HOLDS NEVER LEAVES IT MARKED: one taken out of use and not
/// deleted or moved is put back first. A file an earlier batch left stays where it lies
/// until a scan puts it back (<see cref="IInHandRecovery"/>).
/// </summary>
public interface IHeldFile : IDisposable
{
    /// <summary>The path the file was held at, which <see cref="PutBack"/> returns it to.</summary>
    string RecordedPath { get; }

    /// <summary>
    /// Whether the file is out of use: for a file a batch holds, its name in the Installer
    /// folder is marked for deletion, or the file could not be put back and lies under its
    /// second name in the batch's folder; for a file an earlier batch left, it is not yet
    /// back in the Installer folder.
    /// </summary>
    bool IsOut { get; }

    /// <summary>The file's stamp, read from the handle. False where it could not be read.</summary>
    bool TryReadStamp(out FileStamp stamp);

    /// <summary>
    /// Takes a file a batch holds out of use where it stands: gives it a second name in the
    /// batch's folder, the name it has, replacing nothing, and marks its name in the
    /// Installer folder for deletion, so that Windows refuses every open of that name while
    /// the file stays whole. False where Windows refused, with the file in its place and
    /// not marked; where the file could not be put back after a refusal, it is out of its
    /// place, under its second name (<see cref="IsOut"/>).
    /// <see cref="Interop.Native.Kernel32.ERROR_SHARING_VIOLATION"/> says something other than
    /// the app renamed the file, or put another under its second name, while it was held.
    /// </summary>
    bool TakeOut(out int failureCode);

    /// <summary>
    /// Puts the file back in use at <see cref="RecordedPath"/>. For a file a batch holds,
    /// the mark comes off and the second name goes; where the mark will not come off, the
    /// marked name is let go and the second name renamed back, replacing nothing. For a file
    /// an earlier batch left, it is renamed back, replacing nothing. False where Windows
    /// refused, with the file in the batch's folder: something now stands under its name, or
    /// the rename failed.
    /// </summary>
    bool PutBack(out int failureCode);

    /// <summary>
    /// Asks for the file to be deleted when its handle closes. For a file a batch has taken
    /// out of use, its second name goes now and its marked name as the handle closes. True
    /// means disposing of this now deletes the file. False where Windows refused, with the
    /// file as it was.
    /// </summary>
    bool Delete(out int failureCode);

    /// <summary>
    /// Renames the file to <paramref name="name"/> in <paramref name="destination"/>,
    /// replacing nothing: for a file a batch has taken out of use, its second name is
    /// renamed, and its marked name goes as the handle closes. False where Windows refused,
    /// with the file where it was; <see cref="Interop.Native.Kernel32.ERROR_NOT_SAME_DEVICE"/>
    /// says the destination is on another volume.
    /// </summary>
    bool MoveInto(DestinationFolder destination, string name, out int failureCode);

    /// <summary>
    /// For a file an earlier batch left (<see cref="ILeftInHand.Hold"/>) whose name is
    /// taken in the Installer folder: where the file at <see cref="RecordedPath"/> is this
    /// very file under its other name, removes this name
    /// (<see cref="CopyInPlace.SecondName"/>); otherwise compares this file with that one,
    /// byte for byte, and deletes this one where the two are the same. The file at <see cref="RecordedPath"/> is opened so that nothing can
    /// write, rename or delete it until this file's delete is done, so the two are never
    /// both gone. On <see cref="CopyInPlace.Removed"/> this hold is closed and the file
    /// gone; on any other answer both files are as they were, with the Windows error in
    /// <paramref name="failureCode"/> where there is one. A cancel of
    /// <paramref name="cancellationToken"/> between two reads throws, with both files as
    /// they were. It throws as well for a file that is not out of its place
    /// (<see cref="IsOut"/>), which would be compared with itself.
    /// </summary>
    CopyInPlace RemoveIfItsPlaceHoldsTheSameFile(CancellationToken cancellationToken, out int failureCode);
}

/// <summary>What <see cref="IHeldFile.RemoveIfItsPlaceHoldsTheSameFile"/> found and did.</summary>
public enum CopyInPlace
{
    /// <summary>
    /// The two files could not be compared: an open or a read failed. First member so
    /// that it is what the type's own zero carries.
    /// </summary>
    Unread,

    /// <summary>The file in the Installer folder is the same file, and the held copy is deleted.</summary>
    Removed,

    /// <summary>The two differ, or what has the name in the Installer folder is a link or a folder.</summary>
    Different,

    /// <summary>The two are the same, and Windows refused the held copy's delete.</summary>
    DeleteRefused,

    /// <summary>
    /// The file in the Installer folder is the held file itself, under its other name: the
    /// held name was only a second name, and it is removed, with the file untouched in its
    /// place.
    /// </summary>
    SecondName,

    /// <summary>
    /// The file in the Installer folder is the held file itself, under its other name, and
    /// Windows refused the removal of the held name. The file is in its place either way.
    /// </summary>
    SecondNameStayed,
}
