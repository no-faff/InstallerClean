using System.Runtime.InteropServices;
using System.Security.AccessControl;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The app's own <see cref="HandleInHandFolder"/> and the copy half of
/// <see cref="HandleDestinationGuard"/> against real files, with a temp folder standing
/// in for the Installer folder and a second one for a Move's destination. What Windows
/// refuses while a file is held, and while its name is marked for deletion with a second
/// name in the batch's folder of second names, is the subject, which no substitute filesystem can show.
/// </summary>
public sealed class InHandFolderTests : IDisposable
{
    private readonly string _installer = TestTemp.NewFolder("ic-inhand-");
    private readonly string _destination = TestTemp.NewFolder("ic-inhand-dest-");
    private readonly HandleInHandFolder _hand = new();
    private readonly HandleDestinationGuard _guard = new();

    public void Dispose()
    {
        TestTemp.Delete(_installer);
        TestTemp.Delete(_destination);
    }

    private string Cached(string name, FileAttributes attributes = FileAttributes.Normal)
    {
        var path = Path.Combine(_installer, name);
        File.WriteAllBytes(path, [1, 2, 3, 4, 5]);
        File.SetAttributes(path, attributes);
        return path;
    }

    /// <summary>
    /// The file's stamp, creation time, attributes and number of names, read by path through
    /// an open that asks only to read attributes and shares everything, which Windows lets in
    /// beside a hold and beside a file whose name is marked through the hold's own handle.
    /// </summary>
    private static (FileStamp Stamp, long Created, uint Attributes, uint Names) StateOf(string path)
    {
        using var handle = Kernel32.CreateFile(
            path, Kernel32.FILE_READ_ATTRIBUTES, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        Assert.False(handle.IsInvalid, $"{path} would not open to be read: {Marshal.GetLastWin32Error()}");
        Assert.True(Kernel32.GetFileInformationByHandle(handle, out var info));
        Assert.True(FileStampReader.TryStamp(handle, info, out var stamp));
        var created = ((long)info.ftCreationTime.dwHighDateTime << 32) | info.ftCreationTime.dwLowDateTime;
        return (stamp, created, info.dwFileAttributes, info.nNumberOfLinks);
    }

    /// <summary>The Windows error a read of the file's attributes by path is answered with, or 0.</summary>
    private static int AttributesError(string path) =>
        Kernel32.GetFileAttributesEx(path, Kernel32.GetFileExInfoStandard, out _) ? 0 : Marshal.GetLastWin32Error();

    /// <summary>
    /// Whether <paramref name="act"/> is refused as Windows refuses an act on a name that is
    /// marked for deletion: an access refusal or an I/O error, never success.
    /// </summary>
    private static void AssertRefused(Action act)
    {
        var refusal = Record.Exception(act);
        Assert.True(refusal is IOException or UnauthorizedAccessException, $"expected a refusal, got {refusal?.GetType().Name ?? "success"}");
    }

    /// <summary>
    /// Opens the file at <paramref name="path"/> as a batch holds it, asking for what a hold asks
    /// for and sharing deletion alone, so a test can give it a second name by hand.
    /// </summary>
    private static SafeFileHandle OpenToLink(string path, bool readOnly)
    {
        var handle = Kernel32.CreateFile(
            path, HandleInHandFolder.HoldAccess | (readOnly ? Kernel32.FILE_WRITE_ATTRIBUTES : 0),
            Kernel32.FILE_SHARE_DELETE, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        var error = Marshal.GetLastWin32Error();
        Assert.False(handle.IsInvalid, $"the open of {path} was refused: {error}");
        return handle;
    }

    /// <summary>
    /// Makes the file at <paramref name="path"/> a second name in <paramref name="folder"/>, as
    /// a take does and a power cut can leave: one file under two names, with no handle on it
    /// when this answers.
    /// </summary>
    private static void GiveASecondName(string path, string folder, bool readOnly = false)
    {
        using var file = OpenToLink(path, readOnly);
        using var directory = DirectoryGuard.OpenDirectoryFollow(folder, out var folderError);
        Assert.True(directory is not null, $"{folder} would not open: {folderError}");
        Assert.True(
            DirectoryGuard.LinkByHandle(file, directory, Path.GetFileName(path), out var error),
            $"the second name was refused: {error}");
    }

    /// <summary>
    /// Making a file's second name moves its change time, which is why a check made straight
    /// after a put-back waits first (<see cref="InHandPause.AfterAPutBack"/>): the full check
    /// passes a file no record names only where its change time is before the check's
    /// clock. The put-back leaves it moved; the file's other times are as they were.
    /// </summary>
    [Fact]
    public void A_file_taken_out_and_put_back_carries_a_later_change_time()
    {
        var path = Cached("put-back.msi");
        var times = new FileTimesReader();
        Assert.Equal(FileTimesRead.Read, times.ReadOutcome(path, out var before));
        Thread.Sleep(50);

        using (var batch = OpenBatch())
        {
            var held = Held(batch, path);
            Assert.True(held.TakeOut(out _));
            Assert.True(held.PutBack(out _));
            held.Dispose();
        }

        Assert.Equal(FileTimesRead.Read, times.ReadOutcome(path, out var after));
        Assert.True(after.ChangeUtc > before.ChangeUtc, $"change time {after.ChangeUtc:O} is not after {before.ChangeUtc:O}");
        Assert.Equal(before.LastWriteUtc, after.LastWriteUtc);
        Assert.Equal(before.CreationUtc, after.CreationUtc);
    }

    // ---- What an earlier batch left ----

    /// <summary>
    /// Leaves <paramref name="name"/> as a batch whose process died leaves the file it had
    /// out of its place: in the batch's folder of second names, whole, with no handle on it.
    /// Answers that folder.
    /// </summary>
    private string LeaveInHand(string name, FileAttributes attributes = FileAttributes.Normal) =>
        LeaveAway(Cached(name, attributes));

    /// <summary>
    /// Moves the file at <paramref name="path"/> by its path into the folder of second names of a
    /// batch that is then disposed of, which leaves the folder where it holds the file: what a process killed
    /// with the file's name marked leaves, since a batch that ends otherwise never leaves a
    /// file out of its place. Answers that folder.
    /// </summary>
    private string LeaveAway(string path)
    {
        using var batch = OpenBatch();
        File.Move(path, Path.Combine(batch.SecondNamesFolder, Path.GetFileName(path)));
        return batch.SecondNamesFolder;
    }

    private string InHand => Path.Combine(_installer, InHandFolders.FolderName);

    [Fact]
    public void An_Installer_folder_with_no_in_hand_folder_has_nothing_left()
    {
        Cached("a.msp");

        Assert.Null(_hand.OpenLeft(_installer, out _));
    }

    [Fact]
    public void A_file_standing_under_the_in_hand_folders_name_is_not_opened_as_what_was_left()
    {
        File.WriteAllBytes(InHand, []);

        Assert.Null(_hand.OpenLeft(_installer, out var unopened));
        Assert.True(unopened);
        Assert.True(File.Exists(InHand));
    }

    [Fact]
    public void An_in_hand_folder_being_removed_is_nothing_left_and_is_not_reported_unopened()
    {
        Directory.CreateDirectory(InHand);
        using var removing = Kernel32.CreateFile(
            InHand, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_BACKUP_SEMANTICS, IntPtr.Zero);
        Assert.False(removing.IsInvalid);
        // The older disposition leaves the folder delete-pending until this handle closes.
        Assert.True(Kernel32.SetFileDispositionInfo(removing, Kernel32.FileDispositionInfo,
            new Kernel32.FILE_DISPOSITION_INFO { DeleteFile = 1 },
            (uint)Marshal.SizeOf<Kernel32.FILE_DISPOSITION_INFO>()));

        Assert.Null(_hand.OpenLeft(_installer, out var unopened));
        Assert.False(unopened);
    }

    [Fact]
    public void A_file_a_dead_batch_left_is_listed_held_alone_and_put_back_and_both_folders_go()
    {
        var folder = LeaveInHand("a.msp");
        var away = Path.Combine(folder, "a.msp");
        var home = Path.Combine(_installer, "a.msp");
        Assert.True(File.Exists(away));
        Assert.False(File.Exists(home));

        using (var left = _hand.OpenLeft(_installer, out _))
        {
            Assert.NotNull(left);
            var batch = Assert.Single(left.Batches);
            Assert.Equal(Path.GetFileName(Path.GetDirectoryName(folder)), batch.Name);
            var file = Assert.Single(batch.Files);
            Assert.Equal(("a.msp", 5L, false), (file.Name, file.Length, file.IsProbe));
            Assert.True(file.AsSecondName);

            var hold = left.Hold(file);
            Assert.Equal(HoldOutcome.Held, hold.Outcome);
            using var held = hold.File!;
            Assert.True(held.IsOut);
            Assert.Equal(home, held.RecordedPath);
            Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
                OpenError(away, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));

            Assert.True(held.PutBack(out var code), $"the put-back was refused: {code}");
            Assert.False(held.IsOut);
        }

        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(home));
        Assert.False(Directory.Exists(folder));
        Assert.False(Directory.Exists(Path.GetDirectoryName(folder)));
        Assert.False(Directory.Exists(InHand));
    }

    [Fact]
    public void A_read_only_file_a_dead_batch_left_goes_back_with_its_attribute()
    {
        var path = Path.Combine(_installer, "a.msp");
        var folder = LeaveInHand("a.msp", FileAttributes.ReadOnly);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            using var held = left.Hold(left.Batches[0].Files[0]).File!;
            Assert.True(held.PutBack(out var code), $"the put-back was refused: {code}");
        }

        Assert.True(File.GetAttributes(path).HasFlag(FileAttributes.ReadOnly));
        File.SetAttributes(path, FileAttributes.Normal);
        Assert.False(Directory.Exists(folder));
    }

    [Fact]
    public void A_file_being_deleted_in_the_apps_folder_answers_gone_and_is_not_refused()
    {
        // A batch in another process that deletes a file by the older disposition leaves it
        // delete-pending until its handle closes. The hold reads that as gone, so the scan
        // neither counts nor names it as a file it could not put back.
        var folder = LeaveInHand("a.msp");
        var away = Path.Combine(folder, "a.msp");
        // The disposition is set through a handle opened with the right to delete, which a
        // FileStream opened for reading and writing does not ask for.
        using var deleting = new FileStream(away, FileMode.Open,
            FileSystemRights.Delete | FileSystemRights.ReadData, FileShare.ReadWrite | FileShare.Delete,
            4096, FileOptions.None);
        Assert.True(Kernel32.SetFileDispositionInfo(deleting.SafeFileHandle, Kernel32.FileDispositionInfo,
            new Kernel32.FILE_DISPOSITION_INFO { DeleteFile = 1 },
            (uint)Marshal.SizeOf<Kernel32.FILE_DISPOSITION_INFO>()));

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var file = Assert.Single(Assert.Single(left.Batches).Files);
            Assert.Equal(HoldOutcome.Gone, left.Hold(file).Outcome);
        }
    }

    [Fact]
    public void A_running_batchs_folder_reads_as_held_and_the_batch_goes_on_unharmed()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        var running = Held(batch, path);
        Assert.True(running.TakeOut(out _));

        using (var left = _hand.OpenLeft(_installer, out _)!)
            Assert.True(left.BatchFolderHeld(batch.Name));

        // Asked about, the running batch has lost nothing: its file goes back, whole.
        Assert.True(running.PutBack(out _));
        running.Dispose();
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Fact]
    public void A_batchs_folder_nothing_holds_reads_as_not_held_and_one_that_has_gone_too()
    {
        var name = Guid.NewGuid().ToString("N");
        var folder = Path.Combine(_installer, InHandFolders.FolderName, name);
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, "a.msi"), [1, 2, 3]);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            Assert.False(left.BatchFolderHeld(name));
            Assert.False(left.BatchFolderHeld(Guid.NewGuid().ToString("N")));
        }
        Assert.True(Directory.Exists(folder));
    }

    [Fact]
    public void A_running_batchs_second_name_is_not_gone_while_the_batch_has_the_file_taken_out()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        using var running = Held(batch, path);
        Assert.True(running.TakeOut(out _));

        using (var left = _hand.OpenLeft(_installer, out _)!)
            Assert.False(left.IsGone(Assert.Single(Assert.Single(left.Batches).Files)));

        Assert.True(running.PutBack(out _));
    }

    [Fact]
    public void A_running_batchs_file_not_taken_out_is_in_its_place_and_its_batchs_folder_lists_nothing()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        using var running = Held(batch, path);

        using var left = _hand.OpenLeft(_installer, out _)!;
        Assert.Empty(Assert.Single(left.Batches).Files);
        Assert.True(left.BatchFolderHeld(batch.Name));
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void A_file_is_gone_once_it_or_its_batchs_folder_is_removed_and_not_before_at_any_length_of_path()
    {
        var folder = Path.Combine(InHand, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var longName = Path.Combine(folder, new string('a', 240) + ".msi");
        var shortName = Path.Combine(folder, "b.msp");
        File.WriteAllBytes(@"\\?\" + longName, [1, 2, 3]);
        File.WriteAllBytes(shortName, [1, 2, 3]);
        Assert.True(longName.Length > 300);

        using var left = _hand.OpenLeft(_installer, out _)!;
        var files = Assert.Single(left.Batches).Files.OrderBy(file => file.Name, StringComparer.Ordinal).ToList();
        var (longFile, shortFile) = (files[0], files[1]);
        Assert.False(left.IsGone(longFile));
        Assert.False(left.IsGone(shortFile));

        File.Delete(@"\\?\" + longName);
        Assert.True(left.IsGone(longFile));
        Assert.False(left.IsGone(shortFile));

        File.Delete(shortName);
        Directory.Delete(folder);
        Assert.True(left.IsGone(shortFile));
    }

    [Fact]
    public async Task A_file_something_else_holds_in_a_folder_no_batch_holds_is_named_and_goes_back_once_it_is_let_go()
    {
        var name = Guid.NewGuid().ToString("N");
        var folder = Path.Combine(_installer, InHandFolders.FolderName, name);
        Directory.CreateDirectory(folder);
        var lying = Path.Combine(folder, "a.msi");
        File.WriteAllBytes(lying, [1, 2, 3]);
        using var crashLog = TestCrashLog.OwnFolder();
        var recovery = new InHandRecovery(_hand);

        InHandRecoveryResult whileHeld;
        using (new FileStream(lying, FileMode.Open, FileAccess.Read, FileShare.None))
            whileHeld = await recovery.RecoverAsync(_installer, CancellationToken.None);

        Assert.Equal([lying], whileHeld.LeftForALaterScan);
        Assert.Equal(1, whileHeld.LeftInUse);
        Assert.True(File.Exists(lying));
        Assert.False(File.Exists(Path.Combine(_installer, "a.msi")));

        var afterwards = await recovery.RecoverAsync(_installer, CancellationToken.None);

        Assert.Equal([Path.Combine(_installer, "a.msi")], afterwards.PutBack);
        Assert.Empty(afterwards.LeftForALaterScan);
        Assert.False(Directory.Exists(folder));
    }

    [Fact]
    public void A_second_name_a_running_batch_has_made_is_listed_and_its_hold_answers_in_use()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        var running = Held(batch, path);
        Assert.True(running.TakeOut(out _));

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var file = Assert.Single(Assert.Single(left.Batches).Files);
            Assert.Equal("a.msp", file.Name);
            Assert.Equal(HoldOutcome.InUse, left.Hold(file).Outcome);
        }

        // The running batch has lost nothing: its file is in its place, with its second name
        // here, and goes back whole.
        Assert.True(File.Exists(Path.Combine(batch.SecondNamesFolder, "a.msp")));
        Assert.True(running.PutBack(out _));
        running.Dispose();
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Fact]
    public void A_running_batchs_empty_folder_stays_and_one_nobody_has_open_goes()
    {
        using var batch = OpenBatch();
        var abandoned = Path.Combine(InHand, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(abandoned);

        using (var left = _hand.OpenLeft(_installer, out _)!)
            Assert.Equal(2, left.Batches.Count);

        Assert.False(Directory.Exists(abandoned));
        Assert.True(Directory.Exists(batch.Folder));
    }

    [Fact]
    public void A_file_left_whose_name_has_been_taken_is_not_put_back_and_stays_with_its_folders()
    {
        var folder = LeaveInHand("a.msp");
        var home = Path.Combine(_installer, "a.msp");
        File.WriteAllBytes(home, [9]);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            using var held = left.Hold(left.Batches[0].Files[0]).File!;
            Assert.False(held.PutBack(out var code));
            Assert.Equal(Kernel32.ERROR_ALREADY_EXISTS, code);
            Assert.True(held.IsOut);
        }

        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(Path.Combine(folder, "a.msp")));
        Assert.Equal([9], File.ReadAllBytes(home));
    }

    [Fact]
    public void The_empty_file_a_dead_Move_left_in_its_folder_is_told_apart_and_removed_through_its_hold()
    {
        var folder = Path.Combine(InHand, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var probe = InHandFolders.NewProbeName();
        File.WriteAllBytes(Path.Combine(folder, probe), []);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var file = Assert.Single(Assert.Single(left.Batches).Files);
            Assert.True(file.IsProbe);
            var hold = left.Hold(file);
            Assert.Equal(HoldOutcome.Held, hold.Outcome);
            Assert.True(hold.File!.Delete(out var code), $"the delete was refused: {code}");
            hold.File.Dispose();
        }

        Assert.False(Directory.Exists(InHand));
        Assert.Empty(Directory.EnumerateFileSystemEntries(_installer));
    }

    [Fact]
    public void A_folder_or_a_file_that_has_gone_since_the_listing_answers_gone()
    {
        var folder = LeaveInHand("a.msp");

        using var left = _hand.OpenLeft(_installer, out _)!;
        var file = left.Batches[0].Files[0];
        File.Delete(Path.Combine(folder, "a.msp"));
        Assert.Equal(HoldOutcome.Gone, left.Hold(file).Outcome);

        Directory.Delete(folder);
        Assert.Equal(HoldOutcome.Gone, left.Hold(file).Outcome);
    }

    /// <summary>
    /// The whole recovery over real files: the file a dead batch left is back in its place
    /// with a later change time, which is why the recovery waits before the scan reads its
    /// clock (<see cref="InHandPause.AfterAPutBack"/>), and the Application log says so.
    /// </summary>
    [Fact]
    public async Task A_recovery_puts_a_dead_batchs_file_back_in_its_place_and_says_so()
    {
        var path = Cached("put-back.msi");
        var times = new FileTimesReader();
        Assert.Equal(FileTimesRead.Read, times.ReadOutcome(path, out var before));
        Thread.Sleep(50);
        LeaveAway(path);
        Assert.False(File.Exists(path));
        EventLogRecorder.Clear();

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Equal([path], result.PutBack);
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.False(Directory.Exists(InHand));
        Assert.Equal(FileTimesRead.Read, times.ReadOutcome(path, out var after));
        Assert.True(after.ChangeUtc > before.ChangeUtc, $"change time {after.ChangeUtc:O} is not after {before.ChangeUtc:O}");
        Assert.Equal(before.LastWriteUtc, after.LastWriteUtc);
        var entry = Assert.Single(EventLogRecorder.Entries);
        Assert.Equal(InstallerClean.Helpers.CliEventClass.ScanPutBackNotice, entry.Class);
        Assert.Contains("put-back.msi", entry.Text, StringComparison.Ordinal);
        EventLogRecorder.Clear();
    }

    // ---- A file whose name is taken in the Installer folder ----

    [Theory]
    [InlineData(FileAttributes.Normal)]
    [InlineData(FileAttributes.ReadOnly)]
    public async Task A_recovery_deletes_the_copy_of_a_file_put_back_by_hand_and_leaves_the_file_in_its_place(
        FileAttributes attributes)
    {
        var folder = LeaveInHand("a.msi", attributes);
        var home = Path.Combine(_installer, "a.msi");
        // What a person copying the file back by hand makes: the same bytes, under its name.
        File.WriteAllBytes(home, [1, 2, 3, 4, 5]);
        EventLogRecorder.Clear();

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Equal([home], result.PutBack);
        Assert.Equal(1, result.RemovedAsCopies);
        Assert.Equal(0, result.LeftNameTaken);
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(home));
        Assert.False(File.Exists(Path.Combine(folder, "a.msi")));
        Assert.False(Directory.Exists(InHand));
        EventLogRecorder.Clear();
    }

    [Fact]
    public async Task A_recovery_leaves_a_file_whose_name_a_different_file_of_the_same_length_has_taken()
    {
        var folder = LeaveInHand("a.msi");
        var home = Path.Combine(_installer, "a.msi");
        File.WriteAllBytes(home, [1, 2, 3, 4, 6]);

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Empty(result.PutBack);
        Assert.Equal(1, result.LeftNameTaken);
        Assert.Equal([Path.Combine(folder, "a.msi")], result.LeftForALaterScan);
        Assert.Equal([1, 2, 3, 4, 6], File.ReadAllBytes(home));
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(Path.Combine(folder, "a.msi")));
        EventLogRecorder.Clear();
    }

    // Files several times the comparison's block, so that bytes are read at offsets past
    // the first block and in a last block that is not whole.
    private const int Block = HandleInHandFolder.CompareBlock;
    private const int LargeLength = 3 * Block + Block / 2;

    public static TheoryData<int> ADifferingByte() =>
    [
        0,              // the first byte of the first block
        Block,          // the first byte of the second block
        2 * Block + 7,  // inside the third block
        3 * Block,      // the first byte of the last, partial block
        LargeLength - 1 // the last byte
    ];

    /// <summary>
    /// Leaves a file of <see cref="LargeLength"/> bytes in a batch's folder, and puts under
    /// its name in the Installer folder the same bytes with the byte at
    /// <paramref name="differAt"/> changed, or no byte changed where it is negative. Answers
    /// the batch's folder, the bytes left there and the bytes in the Installer folder.
    /// </summary>
    private (string Folder, byte[] Left, byte[] InPlace) LeaveLargeWithItsNameTaken(int differAt)
    {
        var left = new byte[LargeLength];
        for (var i = 0; i < left.Length; i++) left[i] = (byte)(i * 7 + i / 251);
        var home = Path.Combine(_installer, "large.msi");
        File.WriteAllBytes(home, left);
        var folder = LeaveAway(home);
        var inPlace = (byte[])left.Clone();
        if (differAt >= 0) inPlace[differAt] ^= 0xFF;
        File.WriteAllBytes(home, inPlace);
        return (folder, left, inPlace);
    }

    [Fact]
    public async Task A_recovery_deletes_the_copy_of_a_file_larger_than_one_read_put_back_by_hand()
    {
        var (folder, _, inPlace) = LeaveLargeWithItsNameTaken(-1);
        var home = Path.Combine(_installer, "large.msi");

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Equal([home], result.PutBack);
        Assert.Equal(1, result.RemovedAsCopies);
        Assert.Empty(result.LeftForALaterScan);
        Assert.Equal(inPlace, File.ReadAllBytes(home));
        Assert.False(File.Exists(Path.Combine(folder, "large.msi")));
        Assert.False(Directory.Exists(InHand));
        EventLogRecorder.Clear();
    }

    [Theory]
    [MemberData(nameof(ADifferingByte))]
    public void The_comparison_finds_a_file_larger_than_one_read_different_by_one_byte_anywhere(int differAt)
    {
        var (folder, left, inPlace) = LeaveLargeWithItsNameTaken(differAt);
        var home = Path.Combine(_installer, "large.msi");

        using (var hand = _hand.OpenLeft(_installer, out _))
        {
            Assert.NotNull(hand);
            var file = Assert.Single(Assert.Single(hand.Batches).Files);
            using var held = hand.Hold(file).File!;
            Assert.False(held.PutBack(out var code));
            Assert.Equal(Kernel32.ERROR_ALREADY_EXISTS, code);
            Assert.Equal(CopyInPlace.Different, held.RemoveIfItsPlaceHoldsTheSameFile(CancellationToken.None, out _));
        }

        Assert.Equal(inPlace, File.ReadAllBytes(home));
        Assert.Equal(left, File.ReadAllBytes(Path.Combine(folder, "large.msi")));
    }

    [Theory]
    [MemberData(nameof(ADifferingByte))]
    public async Task A_recovery_leaves_the_copy_of_a_file_larger_than_one_read_that_differs_by_one_byte(int differAt)
    {
        var (folder, left, inPlace) = LeaveLargeWithItsNameTaken(differAt);
        var home = Path.Combine(_installer, "large.msi");

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Empty(result.PutBack);
        Assert.Equal(0, result.RemovedAsCopies);
        Assert.Equal(1, result.LeftNameTaken);
        Assert.Equal([Path.Combine(folder, "large.msi")], result.LeftForALaterScan);
        Assert.Equal(inPlace, File.ReadAllBytes(home));
        Assert.Equal(left, File.ReadAllBytes(Path.Combine(folder, "large.msi")));
        EventLogRecorder.Clear();
    }

    [Fact]
    public async Task A_recovery_leaves_a_file_whose_name_a_folder_has_taken()
    {
        var folder = LeaveInHand("a.msi");
        var home = Path.Combine(_installer, "a.msi");
        Directory.CreateDirectory(home);

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Empty(result.PutBack);
        Assert.Equal(1, result.LeftNameTaken);
        Assert.True(Directory.Exists(home));
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(Path.Combine(folder, "a.msi")));
        EventLogRecorder.Clear();
    }

    [Fact]
    public void A_comparison_with_a_different_file_lets_go_of_the_file_in_its_place()
    {
        LeaveInHand("a.msi");
        var home = Path.Combine(_installer, "a.msi");
        File.WriteAllBytes(home, [1, 2, 3, 4, 6]);

        using var left = _hand.OpenLeft(_installer, out _);
        Assert.NotNull(left);
        var file = Assert.Single(Assert.Single(left.Batches).Files);
        var hold = left.Hold(file);
        Assert.Equal(HoldOutcome.Held, hold.Outcome);
        using var held = hold.File!;

        Assert.False(held.PutBack(out var code));
        Assert.Equal(Kernel32.ERROR_ALREADY_EXISTS, code);
        Assert.Equal(CopyInPlace.Different, held.RemoveIfItsPlaceHoldsTheSameFile(CancellationToken.None, out _));
        // The comparison has closed its open of the file in its place.
        File.Delete(home);
        Assert.False(File.Exists(home));
    }

    // ---- A scan in another process beside a batch that is starting ----

    [Fact]
    public void A_batch_makes_the_in_hand_folder_again_where_it_was_removed_before_the_batchs_own_was_made()
    {
        var removed = 0;
        var hand = new HandleInHandFolder();
        hand.BeforeTheBatchsFolderForTests = () =>
        {
            // What a scan in another process does where it finds the temporary folder empty.
            if (removed++ == 0) Directory.Delete(InHand);
        };

        using var batch = hand.OpenBatch(_installer, out var code);

        Assert.True(batch is not null, $"the batch's folder could not be made: {code}");
        Assert.Equal(2, removed);
        Assert.True(Directory.Exists(batch.Folder));
    }

    [Fact]
    public void A_batch_gives_up_where_the_in_hand_folder_is_removed_under_it_every_time()
    {
        var tries = 0;
        var hand = new HandleInHandFolder();
        hand.BeforeTheBatchsFolderForTests = () =>
        {
            tries++;
            Directory.Delete(InHand);
        };

        var batch = hand.OpenBatch(_installer, out var code);

        Assert.Null(batch);
        Assert.NotEqual(0, code);
        Assert.Equal(HandleInHandFolder.OpenBatchTries, tries);
    }

    private IInHandBatch OpenBatch()
    {
        var batch = _hand.OpenBatch(_installer, out var code);
        Assert.True(batch is not null, $"the batch's folder could not be made: {code}");
        return batch;
    }

    private static IHeldFile Held(IInHandBatch batch, string path)
    {
        var hold = batch.Hold(path);
        Assert.Equal(HoldOutcome.Held, hold.Outcome);
        return hold.File!;
    }

    private static int OpenError(string path, FileAccess access, FileShare share)
    {
        try
        {
            using var _ = new FileStream(path, FileMode.Open, access, share);
            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.HResult & 0xFFFF;
        }
    }

    [Fact]
    public void A_batch_makes_its_own_folder_inside_the_in_hand_folder_and_removes_both_when_it_ends()
    {
        var inHand = Path.Combine(_installer, InHandFolders.FolderName);
        string folder;
        using (var batch = OpenBatch())
        {
            folder = batch.Folder;
            Assert.True(Directory.Exists(folder));
            Assert.Equal(inHand, Path.GetDirectoryName(folder));
        }

        Assert.False(Directory.Exists(folder));
        Assert.False(Directory.Exists(inHand));
    }

    [Fact]
    public void Two_batches_have_folders_of_their_own_and_the_in_hand_folder_stays_while_one_is_open()
    {
        using var first = OpenBatch();
        string second;
        using (var other = OpenBatch())
        {
            second = other.Folder;
            Assert.NotEqual(first.Folder, second);
        }

        Assert.False(Directory.Exists(second));
        Assert.True(Directory.Exists(first.Folder));
    }

    [Fact]
    public void A_file_standing_under_the_in_hand_folders_name_refuses_the_batch()
    {
        File.WriteAllBytes(Path.Combine(_installer, InHandFolders.FolderName), []);

        var batch = _hand.OpenBatch(_installer, out var code);

        Assert.Null(batch);
        Assert.NotEqual(0, code);
    }

    [Fact]
    public void A_held_file_refuses_every_open_to_read_or_write_and_is_open_to_all_again_once_it_is_disposed_of()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();

        using (var held = Held(batch, path))
        {
            Assert.False(held.IsOut);
            Assert.True(File.Exists(path));
            Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
                OpenError(path, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
            Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
                OpenError(path, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete));
            Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
                OpenError(path, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete));
        }

        Assert.Equal(0, OpenError(path, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
    }

    /// <summary>
    /// The hold shares deletion so that the take can open a second handle on the file's second
    /// name beside it: an open that asks only for delete access is let in, and none that asks
    /// for more is.
    /// </summary>
    [Fact]
    public void A_held_file_lets_in_an_open_asking_only_to_delete_and_the_file_is_in_its_place_whole()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();

        using (var held = Held(batch, path))
        {
            using var deleting = Kernel32.CreateFile(
                path, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
                Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
            Assert.False(deleting.IsInvalid, $"the open to delete was refused: {Marshal.GetLastWin32Error()}");
            Assert.False(held.IsOut);
            Assert.Equal(1u, StateOf(path).Names);
        }

        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Theory]
    [InlineData(FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)]
    [InlineData(FileAccess.Read, FileShare.Read)]
    [InlineData(FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete)]
    public void A_file_anything_has_open_is_in_use_and_is_held_once_it_is_let_go(FileAccess access, FileShare share)
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();

        using (new FileStream(path, FileMode.Open, access, share))
        {
            var refused = batch.Hold(path);
            Assert.Equal(HoldOutcome.InUse, refused.Outcome);
            Assert.Null(refused.File);
        }

        using var held = Held(batch, path);
        Assert.True(File.Exists(path));
    }

    [Fact]
    public void A_path_with_nothing_at_it_is_gone_and_a_folder_is_not_a_plain_file()
    {
        using var batch = OpenBatch();
        Directory.CreateDirectory(Path.Combine(_installer, "folder.msp"));

        Assert.Equal(HoldOutcome.Gone, batch.Hold(Path.Combine(_installer, "absent.msp")).Outcome);
        Assert.Equal(HoldOutcome.NotAPlainFile, batch.Hold(Path.Combine(_installer, "folder.msp")).Outcome);
        Assert.Equal(HoldOutcome.NotAPlainFile, batch.OpenToCopy(Path.Combine(_installer, "folder.msp")).Outcome);
    }

    [Fact]
    public void Taking_a_file_out_marks_it_in_its_place_with_a_second_name_in_the_batchs_folder_and_putting_it_back_restores_it()
    {
        var path = Cached("a.msp");
        var before = StateOf(path);
        Thread.Sleep(50);
        using var batch = OpenBatch();
        var held = Held(batch, path);
        var second = Path.Combine(batch.SecondNamesFolder, "a.msp");

        Assert.True(held.TakeOut(out var takeCode), $"the take was refused: {takeCode}");
        Assert.True(held.IsOut);
        // The name is still listed, and is the one file: every open of it is refused, and the
        // second name beside it is the same file, which its attributes read.
        Assert.Contains(path, Directory.GetFiles(_installer), StringComparer.OrdinalIgnoreCase);
        Assert.True(File.Exists(path));
        var inBatch = StateOf(second);
        Assert.Equal(before.Stamp.Identity, inBatch.Stamp.Identity);
        Assert.Equal(before.Stamp.Length, inBatch.Stamp.Length);
        Assert.Equal(2u, inBatch.Names);

        Assert.True(held.PutBack(out var backCode), $"the put-back was refused: {backCode}");
        Assert.False(held.IsOut);
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
        var after = StateOf(path);
        Assert.Equal(before.Stamp.Identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Names);
        Assert.True(after.Stamp.ChangeTime > before.Stamp.ChangeTime, "the second name did not move the change time");
        Assert.Equal(before.Stamp with { ChangeTime = 0 }, after.Stamp with { ChangeTime = 0 });
        Assert.Equal(before.Created, after.Created);

        held.Dispose();
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
    }

    /// <summary>
    /// What a take does to the name in the Installer folder: Windows refuses every other open of
    /// it and every read of its attributes, whoever asks, while the folder still lists it.
    /// </summary>
    [Fact]
    public void The_name_of_a_file_taken_out_refuses_every_other_open_and_a_rename_and_is_still_listed()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        using var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));

        Assert.Equal(Kernel32.ERROR_ACCESS_DENIED, AttributesError(path));
        Assert.Equal(Kernel32.ERROR_ACCESS_DENIED,
            OpenError(path, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
        Assert.Equal(Kernel32.ERROR_ACCESS_DENIED,
            OpenError(path, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete));
        AssertRefused(() => File.Move(path, Path.Combine(_installer, "elsewhere.msp")));
        AssertRefused(() => File.Delete(path));
        Assert.Contains(path, Directory.GetFiles(_installer), StringComparer.OrdinalIgnoreCase);
        Assert.False(File.Exists(Path.Combine(_installer, "elsewhere.msp")));

        Assert.True(held.PutBack(out _));
        Assert.Equal(0, AttributesError(path));
    }

    [Fact]
    public void The_second_name_of_a_file_taken_out_refuses_an_open_to_read_or_write()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        using var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));
        var second = Path.Combine(batch.SecondNamesFolder, "a.msp");

        Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
            OpenError(second, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
        Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
            OpenError(second, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete));

        Assert.True(held.PutBack(out _));
    }

    [Fact]
    public void A_file_taken_out_cannot_have_its_name_written_over_and_goes_back_whole()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));

        AssertRefused(() => File.WriteAllBytes(path, [9]));

        Assert.True(held.PutBack(out var code), $"the put-back was refused: {code}");
        Assert.False(held.IsOut);
        held.Dispose();
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    /// <summary>
    /// A batch that ends with a file taken out and neither deleted nor moved leaves nothing
    /// of it: the file is put back first, so no second name stays in the batch's folder of second names.
    /// </summary>
    [Fact]
    public void Disposing_of_a_file_taken_out_and_neither_deleted_nor_moved_puts_it_back_with_no_second_name_left()
    {
        var path = Cached("a.msp");
        var before = StateOf(path);
        var batch = OpenBatch();
        var folder = batch.Folder;
        var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));

        held.Dispose();

        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
        batch.Dispose();
        Assert.True(batch.FolderRemoved);
        var after = StateOf(path);
        Assert.Equal(before.Stamp.Identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Names);
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.False(Directory.Exists(folder));
        Assert.False(Directory.Exists(InHand));
    }

    [Theory]
    [InlineData(FileAttributes.Normal)]
    [InlineData(FileAttributes.ReadOnly)]
    [InlineData(FileAttributes.ReadOnly | FileAttributes.Hidden)]
    public void A_file_taken_out_is_deleted_by_Delete_its_second_name_at_once_and_its_name_as_its_hold_ends(FileAttributes attributes)
    {
        var path = Cached("a.msp", attributes);
        using var batch = OpenBatch();
        var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));

        Assert.True(held.Delete(out var code), $"the delete was refused: {code}");

        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
        held.Dispose();
        Assert.False(File.Exists(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Fact]
    public void A_file_held_and_not_taken_out_is_deleted_as_its_hold_ends()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        var held = Held(batch, path);

        Assert.True(held.Delete(out var code), $"the delete was refused: {code}");
        held.Dispose();

        Assert.False(File.Exists(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Fact]
    public void A_file_taken_out_is_sent_on_into_the_destination_under_its_name_and_its_own_name_goes_as_its_hold_ends()
    {
        var path = Cached("a.msp", FileAttributes.ReadOnly);
        var before = StateOf(path);
        using var batch = OpenBatch();
        using var destination = _guard.Open(_destination, out _);
        Assert.NotNull(destination);
        using (var held = Held(batch, path))
        {
            Assert.True(held.TakeOut(out _));
            Assert.True(held.MoveInto(destination, "a.msp", out var code), $"the rename was refused: {code}");
            Assert.False(held.IsOut);
            Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
        }

        var moved = Path.Combine(_destination, "a.msp");
        Assert.False(File.Exists(path));
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(moved));
        Assert.True(File.GetAttributes(moved).HasFlag(FileAttributes.ReadOnly));
        var after = StateOf(moved);
        Assert.Equal(before.Stamp.Identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Names);
        File.SetAttributes(moved, FileAttributes.Normal);
    }

    [Fact]
    public void A_name_already_in_the_destination_refuses_the_file_which_stays_in_its_place_and_can_be_put_back()
    {
        var path = Cached("a.msp");
        File.WriteAllBytes(Path.Combine(_destination, "a.msp"), [9]);
        using var batch = OpenBatch();
        using var destination = _guard.Open(_destination, out _);
        var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));

        Assert.False(held.MoveInto(destination!, "a.msp", out var code));
        Assert.Equal(Kernel32.ERROR_ALREADY_EXISTS, code);
        Assert.True(held.IsOut);
        Assert.Equal([9], File.ReadAllBytes(Path.Combine(_destination, "a.msp")));
        Assert.True(File.Exists(Path.Combine(batch.SecondNamesFolder, "a.msp")));

        Assert.True(held.PutBack(out _));
        held.Dispose();
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    /// <summary>
    /// The file lands in the folder the destination's handle was opened on, where the
    /// path it was opened by has since come to name another folder.
    /// </summary>
    [Fact]
    public void A_file_sent_on_lands_in_the_folder_that_was_opened_whatever_its_path_names_since()
    {
        var path = Cached("a.msp");
        var chosen = Path.Combine(_destination, "chosen");
        var aside = Path.Combine(_destination, "aside");
        Directory.CreateDirectory(chosen);
        using var batch = OpenBatch();
        using (var destination = _guard.Open(chosen, out _))
        {
            Assert.NotNull(destination);
            Directory.Move(chosen, aside);
            Directory.CreateDirectory(chosen);
            using var held = Held(batch, path);
            Assert.True(held.TakeOut(out _));

            Assert.True(held.MoveInto(destination, "a.msp", out var code), $"the rename was refused: {code}");
        }

        Assert.True(File.Exists(Path.Combine(aside, "a.msp")));
        Assert.False(File.Exists(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(chosen));
    }

    // ---- A second name left beside a file that is in its place ----

    /// <summary>
    /// What a power cut can leave: the mark is forgotten, so the file is in its place and its
    /// second name is still in its batch's folder of second names. The recovery must remove that name and leave
    /// the file as it is, and not take the name for a copy of the file or put it back.
    /// </summary>
    [Theory]
    [InlineData(FileAttributes.Normal)]
    [InlineData(FileAttributes.ReadOnly)]
    public void A_left_name_that_is_a_second_name_of_the_file_in_its_place_is_removed_and_the_file_is_untouched(
        FileAttributes attributes)
    {
        var path = Cached("a.msi", attributes);
        var before = StateOf(path);
        var folder = LeaveASecondName(path, attributes.HasFlag(FileAttributes.ReadOnly));
        Assert.Equal(2u, StateOf(path).Names);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var file = Assert.Single(Assert.Single(left.Batches).Files);
            Assert.True(left.IsASecondName(file));
            var hold = left.Hold(file);
            Assert.Equal(HoldOutcome.Held, hold.Outcome);
            using var held = hold.File!;

            var answer = held.RemoveIfItsPlaceHoldsTheSameFile(CancellationToken.None, out var code);

            Assert.True(answer == CopyInPlace.SecondName, $"{answer}, {code}");
        }

        var after = StateOf(path);
        Assert.Equal(before.Stamp.Identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Names);
        Assert.Equal(attributes.HasFlag(FileAttributes.ReadOnly), File.GetAttributes(path).HasFlag(FileAttributes.ReadOnly));
        File.SetAttributes(path, FileAttributes.Normal);
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.False(Directory.Exists(folder));
        Assert.False(Directory.Exists(InHand));
    }

    [Fact]
    public async Task A_recovery_removes_a_second_name_left_beside_the_file_in_its_place_and_does_not_count_it_a_copy()
    {
        var path = Cached("a.msi");
        var folder = LeaveASecondName(path, readOnly: false);
        EventLogRecorder.Clear();

        var result = await new InHandRecovery(_hand).RecoverAsync(_installer, CancellationToken.None);

        Assert.Empty(result.PutBack);
        Assert.Equal(1, result.SecondNamesRemoved);
        Assert.Equal(0, result.RemovedAsCopies);
        Assert.Equal(0, result.LeftNameTaken);
        Assert.Empty(result.LeftForALaterScan);
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Equal(1u, StateOf(path).Names);
        Assert.False(File.Exists(Path.Combine(folder, "a.msi")));
        Assert.False(Directory.Exists(InHand));
        EventLogRecorder.Clear();
    }

    [Fact]
    public void A_left_name_is_not_a_second_name_where_the_Installer_folder_holds_a_separate_copy_or_nothing()
    {
        LeaveInHand("a.msi");

        using (var left = _hand.OpenLeft(_installer, out _)!)
            Assert.False(left.IsASecondName(Assert.Single(Assert.Single(left.Batches).Files)));

        File.WriteAllBytes(Path.Combine(_installer, "a.msi"), [1, 2, 3, 4, 5]);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var file = Assert.Single(Assert.Single(left.Batches).Files);
            Assert.False(left.IsASecondName(file));
            using var held = left.Hold(file).File!;
            Assert.Equal(CopyInPlace.Removed, held.RemoveIfItsPlaceHoldsTheSameFile(CancellationToken.None, out _));
        }

        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(Path.Combine(_installer, "a.msi")));
    }

    /// <summary>
    /// Makes the file at <paramref name="path"/> a second name in the folder of second names of a
    /// batch that then ends, which leaves the folder where it holds that name. Answers the folder.
    /// </summary>
    private string LeaveASecondName(string path, bool readOnly)
    {
        using var batch = OpenBatch();
        GiveASecondName(path, batch.SecondNamesFolder, readOnly);
        return batch.SecondNamesFolder;
    }

    // ---- Where a batch makes second names ----

    private static string MarkedFolderOf(IInHandBatch batch) =>
        Path.Combine(batch.Folder, InHandFolders.SecondNamesFolderName);

    [Fact]
    public void A_take_makes_the_second_name_in_the_batchs_folder_of_second_names_and_none_directly_in_the_batchs_folder()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        using var held = Held(batch, path);

        Assert.True(held.TakeOut(out var code), $"the take was refused: {code}");

        var second = Path.Combine(MarkedFolderOf(batch), "a.msp");
        Assert.Equal(MarkedFolderOf(batch), batch.SecondNamesFolder, ignoreCase: true);
        Assert.Equal([MarkedFolderOf(batch)], Directory.EnumerateFileSystemEntries(batch.Folder));
        Assert.Equal([second], Directory.EnumerateFileSystemEntries(MarkedFolderOf(batch)));
        Assert.Equal(StateOf(path).Stamp.Identity, StateOf(second).Stamp.Identity);
        Assert.Equal(2u, StateOf(second).Names);

        Assert.True(held.PutBack(out _));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_batch_that_ends_normally_after_a_delete_or_a_put_back_removes_its_folders_and_the_temporary_folder(
        bool delete)
    {
        var path = Cached("a.msp");
        var batch = OpenBatch();
        var folder = batch.Folder;
        var marked = batch.SecondNamesFolder;
        var held = Held(batch, path);
        Assert.True(held.TakeOut(out _));
        Assert.True(Directory.Exists(marked));

        int code;
        if (delete) Assert.True(held.Delete(out code), $"the delete was refused: {code}");
        else Assert.True(held.PutBack(out code), $"the put-back was refused: {code}");
        held.Dispose();
        batch.Dispose();

        Assert.True(batch.FolderRemoved);
        Assert.False(Directory.Exists(marked));
        Assert.False(Directory.Exists(folder));
        Assert.False(Directory.Exists(InHand));
        Assert.Equal(!delete, File.Exists(path));
    }

    /// <summary>
    /// A file directly in a batch's folder is what a copy of the app that has no folder of second
    /// names left; one in that folder is what this one leaves. Both are listed and go back.
    /// </summary>
    [Fact]
    public void A_file_directly_in_a_batchs_folder_and_one_in_its_folder_of_second_names_are_both_listed_and_put_back()
    {
        var batchFolder = Path.Combine(InHand, Guid.NewGuid().ToString("N"));
        var marked = Path.Combine(batchFolder, InHandFolders.SecondNamesFolderName);
        Directory.CreateDirectory(marked);
        File.WriteAllBytes(Path.Combine(batchFolder, "older.msp"), [1, 2, 3]);
        File.WriteAllBytes(Path.Combine(marked, "newer.msi"), [4, 5, 6, 7]);

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var files = Assert.Single(left.Batches).Files.OrderBy(file => file.Name, StringComparer.Ordinal).ToList();
            Assert.Equal(["newer.msi", "older.msp"], files.Select(file => file.Name));
            Assert.Equal([true, false], files.Select(file => file.AsSecondName));
            Assert.Equal(
                [InHandFolders.FolderName + "\\" + Path.GetFileName(batchFolder) + "\\" + InHandFolders.SecondNamesFolderName,
                    InHandFolders.FolderName + "\\" + Path.GetFileName(batchFolder)],
                files.Select(file => file.Folder));

            foreach (var file in files)
            {
                var hold = left.Hold(file);
                Assert.Equal(HoldOutcome.Held, hold.Outcome);
                using var held = hold.File!;
                Assert.True(held.PutBack(out var code), $"the put-back of {file.Name} was refused: {code}");
            }
        }

        Assert.Equal([1, 2, 3], File.ReadAllBytes(Path.Combine(_installer, "older.msp")));
        Assert.Equal([4, 5, 6, 7], File.ReadAllBytes(Path.Combine(_installer, "newer.msi")));
        Assert.False(Directory.Exists(marked));
        Assert.False(Directory.Exists(batchFolder));
        Assert.False(Directory.Exists(InHand));
    }

    [Fact]
    public void A_left_file_in_a_folder_of_second_names_is_a_second_name_where_it_is_a_link_of_the_file_in_its_place_and_not_where_it_is_a_copy()
    {
        var linked = Cached("linked.msp");
        var copied = Cached("copied.msp");
        string folder;
        using (var batch = OpenBatch())
        {
            folder = batch.SecondNamesFolder;
            GiveASecondName(linked, batch.SecondNamesFolder);
            File.Copy(copied, Path.Combine(batch.SecondNamesFolder, "copied.msp"));
        }

        using (var left = _hand.OpenLeft(_installer, out _)!)
        {
            var files = Assert.Single(left.Batches).Files.OrderBy(file => file.Name, StringComparer.Ordinal).ToList();
            Assert.All(files, file => Assert.True(file.AsSecondName));
            Assert.Equal(["copied.msp", "linked.msp"], files.Select(file => file.Name));
            Assert.False(left.IsASecondName(files[0]));
            Assert.True(left.IsASecondName(files[1]));
        }

        Assert.True(File.Exists(Path.Combine(folder, "linked.msp")));
        Assert.True(File.Exists(Path.Combine(folder, "copied.msp")));
    }

    // ---- A mark another program took off ----

    /// <summary>
    /// The hold shares deletion, so another program can open the file asking to delete it before
    /// the take, and take the mark off through that handle. The delete then answers
    /// <see cref="HandleInHandFolder.ChangedWhileHeld"/>, as the name was usable during the last
    /// look, and the file goes back whole with no second name left.
    /// </summary>
    [Fact]
    public void A_delete_answers_changed_while_held_where_another_open_took_the_mark_off_and_the_file_goes_back_whole()
    {
        var path = Cached("a.msp");
        var before = StateOf(path);
        using var batch = OpenBatch();
        var held = Held(batch, path);
        var other = Kernel32.CreateFile(
            path, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        Assert.False(other.IsInvalid, $"the open to delete was refused: {Marshal.GetLastWin32Error()}");
        Assert.True(held.TakeOut(out var takeCode), $"the take was refused: {takeCode}");

        Assert.True(
            DirectoryGuard.ClearDeleteMark(other, DeleteMark.Posix) || DirectoryGuard.ClearDeleteMark(other, DeleteMark.Older),
            $"the mark would not come off: {Marshal.GetLastWin32Error()}");
        Assert.Equal(0, AttributesError(path));

        Assert.False(held.Delete(out var code));
        Assert.Equal(HandleInHandFolder.ChangedWhileHeld, code);
        other.Dispose();
        Assert.True(held.IsOut);
        Assert.True(held.PutBack(out var backCode), $"the put-back was refused: {backCode}");
        held.Dispose();

        var after = StateOf(path);
        Assert.Equal(before.Stamp.Identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Names);
        Assert.Equal([1, 2, 3, 4, 5], File.ReadAllBytes(path));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Fact]
    public void Two_names_of_one_file_have_one_identity_and_two_files_have_two()
    {
        var path = Cached("a.msi");
        var link = Path.Combine(_destination, "a.msi");
        Assert.True(Kernel32.CreateHardLink(link, path, IntPtr.Zero));
        var separate = Cached("b.msi");
        using var batch = OpenBatch();

        var first = batch.IdentityAt(path);
        Assert.NotNull(first);
        Assert.Equal(first, batch.IdentityAt(link));
        Assert.NotEqual(first, batch.IdentityAt(separate));
        Assert.Equal(StateOf(path).Stamp.Identity, first);
    }

    [Fact]
    public void A_folder_and_a_path_with_nothing_there_have_no_identity()
    {
        using var batch = OpenBatch();

        Assert.Null(batch.IdentityAt(_destination));
        Assert.Null(batch.IdentityAt(Path.Combine(_installer, "missing.msi")));
    }

    [Fact]
    public void The_identity_read_beside_a_destination_folder_is_the_one_read_by_path()
    {
        var path = Cached("a.msi");
        var link = Path.Combine(_destination, "a.msi");
        Assert.True(Kernel32.CreateHardLink(link, path, IntPtr.Zero));
        using var batch = OpenBatch();
        using var destination = _guard.Open(_destination, out _);

        var beside = batch.IdentityAt(destination!, "a.msi");

        Assert.NotNull(beside);
        Assert.Equal(batch.IdentityAt(link), beside);
        Assert.Equal(batch.IdentityAt(path), beside);
        Assert.Null(batch.IdentityAt(destination!, "missing.msi"));
    }

    [Fact]
    public void A_destination_on_the_same_volume_is_reached_by_a_rename_and_the_question_leaves_nothing_behind()
    {
        using var batch = OpenBatch();
        using var destination = _guard.Open(_destination, out _);

        var reach = batch.ReachOf(destination!, out var code);

        Assert.True(reach == RenameReach.SameVolume, $"{reach}, {code}");
        Assert.Empty(Directory.EnumerateFileSystemEntries(_destination));
        Assert.Equal([MarkedFolderOf(batch)], Directory.EnumerateFileSystemEntries(batch.Folder));
        Assert.Empty(Directory.EnumerateFileSystemEntries(batch.SecondNamesFolder));
    }

    [Fact]
    public void A_file_open_for_a_copy_can_be_read_by_others_and_not_written_and_gives_the_stamp_a_hold_gives()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        FileStamp copied;
        using (var open = batch.OpenToCopy(path).Source!)
        {
            copied = open.Stamp;
            var bytes = new byte[8];
            Assert.Equal(5, open.Content.Read(bytes, 0, bytes.Length));
            Assert.Equal(0, OpenError(path, FileAccess.Read, FileShare.Read));
            Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION,
                OpenError(path, FileAccess.ReadWrite, FileShare.ReadWrite | FileShare.Delete));
        }

        using var held = Held(batch, path);
        Assert.True(held.TryReadStamp(out var taken));
        Assert.Equal(copied, taken);
        Assert.Equal(5, taken.Length);
    }

    [Fact]
    public void A_file_written_again_after_it_was_copied_gives_a_different_stamp()
    {
        var path = Cached("a.msp");
        using var batch = OpenBatch();
        FileStamp copied;
        using (var open = batch.OpenToCopy(path).Source!) copied = open.Stamp;

        File.WriteAllBytes(path, [1, 2, 3, 4, 5, 6]);

        using var held = Held(batch, path);
        Assert.True(held.TryReadStamp(out var taken));
        Assert.NotEqual(copied, taken);
    }

    [Fact]
    public void A_finished_copy_is_whole_under_its_real_name_with_the_attributes_and_time_it_was_given()
    {
        var written = new DateTime(2020, 3, 4, 5, 6, 7, DateTimeKind.Utc);
        using var destination = _guard.Open(_destination, out _);
        using (var copy = _guard.CreateCopy(destination!, out var created))
        {
            Assert.True(copy is not null, $"the copy could not be created: {created}");
            copy.Content.Write([1, 2, 3], 0, 3);
            Assert.Single(Directory.EnumerateFiles(_destination, "*.tmp"));

            var finish = copy.Finish("a.msp", 3, FileAttributes.ReadOnly | FileAttributes.Archive, written.ToFileTimeUtc(), out var code);

            Assert.True(finish == CopyFinish.Finished, $"{finish}, {code}");
        }

        var path = Path.Combine(_destination, "a.msp");
        Assert.Equal([path], Directory.EnumerateFileSystemEntries(_destination));
        Assert.Equal([1, 2, 3], File.ReadAllBytes(path));
        Assert.Equal(written, File.GetLastWriteTimeUtc(path));
        Assert.Equal(FileAttributes.ReadOnly | FileAttributes.Archive, File.GetAttributes(path));
        File.SetAttributes(path, FileAttributes.Normal);
    }

    [Fact]
    public void A_copy_that_is_not_finished_is_removed_when_it_is_disposed_of()
    {
        using var destination = _guard.Open(_destination, out _);
        using (var copy = _guard.CreateCopy(destination!, out _))
        {
            Assert.NotNull(copy);
            copy.Content.Write([1, 2, 3], 0, 3);
        }

        Assert.Empty(Directory.EnumerateFileSystemEntries(_destination));
    }

    [Fact]
    public void A_copy_of_the_wrong_length_or_onto_a_taken_name_is_not_finished_and_leaves_nothing_of_its_own()
    {
        File.WriteAllBytes(Path.Combine(_destination, "taken.msp"), [9]);
        using var destination = _guard.Open(_destination, out _);
        using (var copy = _guard.CreateCopy(destination!, out _))
        {
            Assert.NotNull(copy);
            copy.Content.Write([1, 2, 3], 0, 3);

            Assert.Equal(CopyFinish.LengthDiffers, copy.Finish("a.msp", 4, FileAttributes.Normal, DateTime.UtcNow.ToFileTimeUtc(), out _));
            Assert.Equal(CopyFinish.NameTaken, copy.Finish("taken.msp", 3, FileAttributes.ReadOnly, DateTime.UtcNow.ToFileTimeUtc(), out _));
        }

        Assert.Equal([Path.Combine(_destination, "taken.msp")], Directory.EnumerateFileSystemEntries(_destination));
        Assert.Equal([9], File.ReadAllBytes(Path.Combine(_destination, "taken.msp")));
    }
}
