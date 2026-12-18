using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Interop.Native;
using InstallerClean.Models;
using InstallerClean.Resources;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The steps <see cref="MoveFilesService"/> makes on each file, on both of its ways: by a
/// rename, where a rename reaches the destination, and by a copy made first, where it
/// does not. What follows a look that is not clean, a step Windows refuses, a file that
/// changes under a copy, and a copy whose original then stays.
///
/// The filesystem is a substitute and the hand acts on it by path
/// (<see cref="ScriptedInHandFolder"/>), which answers that a rename reaches a
/// destination on the Installer folder's drive letter and not one on another.
/// </summary>
public class MoveFilesServiceStepsTests
{
    private const string Dir = @"C:\Windows\Installer";
    private const string SameDrive = @"C:\ic-test-backup";
    private const string OtherDrive = @"D:\ic-test-backup";
    private static readonly string A = $@"{Dir}\a.msi";
    private static readonly string B = $@"{Dir}\b.msi";
    private static readonly string C = $@"{Dir}\c.msi";
    private static readonly string InHand = $@"{Dir}\{InHandFolders.FolderName}";

    private readonly MockFileSystem _fs = new();
    private readonly ScriptedInHandFolder _hand;
    private readonly ScriptedSignals _signals = new();
    private readonly ScriptedBatchCheck _checks = new();
    private readonly FakeRecordsWatch _watch = new();

    public MoveFilesServiceStepsTests()
    {
        _fs.AddFile(A, new MockFileData("payload a"));
        _fs.AddFile(B, new MockFileData("payload b"));
        _fs.AddFile(C, new MockFileData("payload c"));
        _hand = new ScriptedInHandFolder(_fs);
    }

    private readonly List<OperationProgress> _reports = [];

    private Task<MoveResult> Move(
        string destination, IReadOnlyList<string>? files = null, CancellationToken token = default,
        Func<string, bool>? mayAct = null, IDestinationGuard? guard = null,
        IReadOnlyDictionary<string, FileStamp>? reading = null, TimeSpan[]? discardWaits = null) =>
        new MoveFilesService(_fs, _signals, _checks, _hand, guard, installerFolderOverride: null)
        {
            DiscardWaits = discardWaits ?? [],
        }.MoveFilesAsync(
            StandingChecks.Of(files ?? [A, B, C], _watch, baseline: reading), destination,
            new SyncProgress<OperationProgress>(_reports.Add), cancellationToken: token, mayAct: mayAct);

    /// <summary>Makes the batch's first watch read as changed at one read of it, counted from one.</summary>
    private void RecordsChangeAtRead(int read) =>
        _watch.OnRead = (watch, n) =>
        {
            if (n == read) watch.Reading = RecordsWatchReading.Changed;
        };

    private string At(string destination, string name) => _fs.Path.Combine(destination, name);

    // By a rename.

    [Fact]
    public async Task Where_a_rename_reaches_the_destination_each_file_is_held_taken_and_renamed_on()
    {
        var result = await Move(SameDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(["hold a.msi", "take a.msi", "move-into a.msi"], _hand.Steps.Take(3));
        Assert.DoesNotContain(_hand.Steps, step => step.StartsWith("copy-open", StringComparison.Ordinal));
        Assert.Equal("payload a", _fs.File.ReadAllText(At(SameDrive, "a.msi")));
        Assert.False(_fs.File.Exists(A));
        Assert.Equal(6, _watch.Reads);
        Assert.Equal(6, _signals.BusyReads);
        Assert.False(_fs.Directory.Exists(InHand));
        Assert.True(_watch.Disposed);
    }

    [Fact]
    public async Task By_rename_a_second_look_that_is_not_clean_puts_the_file_back_checks_again_and_then_moves_it()
    {
        RecordsChangeAtRead(2);

        var result = await Move(SameDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(
            ["hold a.msi", "take a.msi", "put-back a.msi", "hold a.msi", "take a.msi", "move-into a.msi"],
            _hand.Steps.Take(6));
        Assert.Equal([A, B, C], Assert.Single(_checks.Calls));
    }

    [Theory]
    [InlineData(Kernel32.ERROR_NOT_SAME_DEVICE, typeof(IOFailure))]
    [InlineData(Kernel32.ERROR_ACCESS_DENIED, typeof(AccessDenied))]
    [InlineData(Kernel32.ERROR_ALREADY_EXISTS, typeof(DestinationCollision))]
    [InlineData(1117, typeof(IOFailure))]
    public async Task A_refused_rename_into_the_destination_puts_the_file_back_and_the_batch_goes_on(
        int windowsError, Type expected)
    {
        _hand.Refuse("move-into", A, windowsError);

        var result = await Move(SameDrive);

        var error = Assert.Single(result.Errors);
        Assert.IsType(expected, error);
        Assert.Equal(A, error.FilePath);
        Assert.Equal(["hold a.msi", "take a.msi", "move-into a.msi", "put-back a.msi"], _hand.Steps.Take(4));
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(SameDrive, "a.msi")));
        Assert.Equal(2, result.MovedCount);
        Assert.Null(result.Ended);
        Assert.False(_fs.Directory.Exists(InHand));
    }

    [Fact]
    public async Task A_file_that_will_not_go_back_after_a_refused_rename_on_is_filed_with_the_folder_it_is_in()
    {
        _hand.Refuse("move-into", A, Kernel32.ERROR_ACCESS_DENIED).Refuse("put-back", A, Kernel32.ERROR_ACCESS_DENIED);

        var result = await Move(SameDrive);

        var error = Assert.IsType<FileLeftInHand>(Assert.Single(result.Errors));
        Assert.Equal(_hand.BatchFolder, error.InHandFolder);
        Assert.True(_fs.File.Exists(At(_hand.BatchFolder!, "a.msi")));
        Assert.Equal(2, result.MovedCount);
    }

    [Fact]
    public async Task A_batch_that_ends_in_a_later_check_reports_what_it_moved()
    {
        RecordsChangeAtRead(3);
        _checks.ThenEnds(BatchEndReason.WaitBoundReached, PendingRebootResult.Block(PendingRebootReason.MsiExecuteMutexHeld));

        var result = await Move(SameDrive);

        Assert.Equal(BatchEndReason.WaitBoundReached, result.Ended!.Reason);
        Assert.Equal(1, result.MovedCount);
        Assert.True(_fs.File.Exists(At(SameDrive, "a.msi")));
        Assert.True(_fs.File.Exists(B));
        Assert.True(_fs.File.Exists(C));
    }

    [Fact]
    public async Task A_batch_that_moves_nothing_removes_the_folders_it_made()
    {
        var destination = $@"{SameDrive}\made\by-the-move";
        RecordsChangeAtRead(1);
        _checks.ThenStands(A, B, C);

        var result = await Move(destination);

        Assert.Equal(0, result.MovedCount);
        Assert.Equal([A, B, C], result.HeldBack);
        Assert.False(_fs.Directory.Exists(destination));
        Assert.False(_fs.Directory.Exists(SameDrive));
    }

    [Fact]
    public async Task A_batch_that_moves_a_file_keeps_the_folders_it_made()
    {
        var destination = $@"{SameDrive}\made";

        await Move(destination);

        Assert.True(_fs.File.Exists(At(destination, "a.msi")));
    }

    [Fact]
    public async Task A_batch_whose_folder_cannot_be_made_ends_with_nothing_touched_and_no_destination_left()
    {
        _hand.OpenBatchError = Kernel32.ERROR_DIRECTORY;

        var result = await Move(SameDrive);

        Assert.Equal(BatchEndReason.InHandFolderUnavailable, result.Ended!.Reason);
        Assert.Equal(Kernel32.ERROR_DIRECTORY, result.Ended.WindowsError);
        Assert.Equal(0, result.MovedCount);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.Directory.Exists(SameDrive));
    }

    [Fact]
    public async Task A_destination_that_will_not_open_for_the_batch_is_refused_before_any_file_and_leaves_no_folder()
    {
        var guard = new GuardThatWillNotOpen(new ByPathDestinationGuard(_fs));

        var thrown = await Assert.ThrowsAsync<LocalisedAccessException>(() => Move(SameDrive, guard: guard));

        Assert.IsType<System.ComponentModel.Win32Exception>(thrown.InnerException);
        Assert.Empty(_hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.Directory.Exists(SameDrive));
        Assert.False(_fs.Directory.Exists(InHand));
    }

    // By a copy.

    [Fact]
    public async Task Where_a_rename_does_not_reach_the_destination_the_copy_is_made_before_the_file_is_taken()
    {
        var result = await Move(OtherDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(
            ["copy-open a.msi", "hold a.msi", "stamp a.msi", "take a.msi", "delete a.msi"], _hand.Steps.Take(5));
        Assert.DoesNotContain(_hand.Steps, step => step.StartsWith("move-into", StringComparison.Ordinal));
        Assert.Equal("payload a", _fs.File.ReadAllText(At(OtherDrive, "a.msi")));
        Assert.False(_fs.File.Exists(A));
        Assert.Equal(["a.msi", "b.msi", "c.msi"], _fs.Directory.GetFiles(OtherDrive).Select(_fs.Path.GetFileName).OrderBy(n => n));
        Assert.False(_fs.Directory.Exists(InHand));
    }

    [Fact]
    public async Task By_copy_there_is_a_look_before_the_copy_after_it_and_with_the_file_out_of_its_place()
    {
        await Move(OtherDrive, [A]);

        Assert.Equal(3, _watch.Reads);
        Assert.Equal(3, _signals.BusyReads);
    }

    [Fact]
    public async Task By_copy_a_check_before_a_files_copy_that_reported_is_followed_by_the_line_saying_the_batch_goes_on_with_it()
    {
        // a's three looks are reads 1 to 3; b's look before its copy is read 4.
        RecordsChangeAtRead(4);
        _checks.Reports = [new BatchCheckProgress(BatchCheckStage.Checking)];

        var result = await Move(OtherDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(
            [("a.msi", 1, 3, false, false), ("b.msi", 2, 3, false, false), ("", 2, 3, true, false),
                ("b.msi", 2, 3, false, true), ("c.msi", 3, 3, false, false)],
            _reports.Select(r => (r.CurrentFileName, r.CurrentFile, r.TotalFiles, r.Check is not null, r.Resumed)));
    }

    [Fact]
    public async Task A_file_moved_at_its_second_try_is_named_again_without_moving_the_count()
    {
        _hand.InUse(A, times: 1);

        var result = await Move(SameDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(
            [("a.msi", 1, 3, false), ("b.msi", 2, 3, false), ("c.msi", 3, 3, false), ("a.msi", 3, 3, true)],
            _reports.Select(r => (r.CurrentFileName, r.CurrentFile, r.TotalFiles, r.Resumed)));
    }

    [Fact]
    public async Task A_destination_whose_reach_was_not_established_is_copied_to()
    {
        _hand.Reach = RenameReach.Unestablished;

        var result = await Move(SameDrive, [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Contains("copy-open a.msi", _hand.Steps);
        Assert.Equal("payload a", _fs.File.ReadAllText(At(SameDrive, "a.msi")));
    }

    [Fact]
    public async Task By_copy_a_look_before_the_copy_that_is_not_clean_checks_again_before_anything_is_copied()
    {
        RecordsChangeAtRead(1);

        var result = await Move(OtherDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Single(_checks.Calls);
        Assert.Equal(1, _hand.Steps.Count(step => step == "copy-open a.msi"));
    }

    [Fact]
    public async Task By_copy_a_check_made_after_the_copy_keeps_the_copy_and_does_not_make_it_twice()
    {
        // The second read of the watch is the look after the copy.
        RecordsChangeAtRead(2);

        var result = await Move(OtherDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(1, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.Equal("payload a", _fs.File.ReadAllText(At(OtherDrive, "a.msi")));
        Assert.False(_fs.File.Exists(A));
    }

    [Fact]
    public async Task By_copy_a_look_with_the_file_out_that_is_not_clean_puts_it_back_and_finishes_without_copying_again()
    {
        // The third read of the watch is the look with the original out of its place.
        RecordsChangeAtRead(3);

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(
            ["copy-open a.msi", "hold a.msi", "stamp a.msi", "take a.msi", "put-back a.msi",
             "hold a.msi", "stamp a.msi", "take a.msi", "delete a.msi"],
            _hand.Steps);
        Assert.False(_fs.File.Exists(A));
        Assert.True(_fs.File.Exists(At(OtherDrive, "a.msi")));
    }

    [Fact]
    public async Task A_copy_whose_file_a_later_check_drops_is_removed_and_the_file_stays()
    {
        RecordsChangeAtRead(2);
        _checks.ThenStands(A);

        var result = await Move(OtherDrive);

        Assert.Equal(2, result.MovedCount);
        Assert.Equal([A], result.HeldBack);
        Assert.Empty(result.Errors);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(OtherDrive, "a.msi")));
    }

    [Fact]
    public async Task A_copy_made_before_the_batch_ended_is_removed_and_the_file_stays()
    {
        RecordsChangeAtRead(2);
        _checks.ThenEnds(BatchEndReason.RecordsKeptChanging);

        var result = await Move(OtherDrive);

        Assert.Equal(BatchEndReason.RecordsKeptChanging, result.Ended!.Reason);
        Assert.Equal(0, result.MovedCount);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.Directory.Exists(OtherDrive));
    }

    [Fact]
    public async Task A_copy_the_host_then_stops_the_batch_at_is_removed_and_the_file_stays()
    {
        var asks = 0;

        // The first ask comes before the copy; the second is the one before the take.
        var result = await Move(OtherDrive, [A], mayAct: _ => ++asks < 2);

        Assert.True(result.Cancelled);
        Assert.Equal(0, result.MovedCount);
        Assert.Contains("copy-open a.msi", _hand.Steps);
        Assert.DoesNotContain("hold a.msi", _hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.Directory.Exists(OtherDrive));
    }

    [Fact]
    public async Task A_file_that_changed_between_the_copy_and_the_take_is_copied_again()
    {
        var changed = false;
        _hand.OnStep = (step, path) =>
        {
            if (step != "hold" || changed) return;
            changed = true;
            _fs.File.WriteAllText(path, "a longer payload, written after the copy");
        };

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(2, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.DoesNotContain("take a.msi", _hand.Steps.Take(3));
        Assert.Equal("a longer payload, written after the copy", _fs.File.ReadAllText(At(OtherDrive, "a.msi")));
        Assert.False(_fs.File.Exists(A));
    }

    // The comparison at the take.

    private Dictionary<string, FileStamp> ReadingWithALongerA(params string[] files)
    {
        var reading = new Dictionary<string, FileStamp>(StandingChecks.ReadingOf(_fs, files), StringComparer.OrdinalIgnoreCase);
        reading[A] = reading[A] with { Length = reading[A].Length + 1 };
        return reading;
    }

    [Fact]
    public async Task By_rename_a_file_held_that_is_not_as_the_check_read_it_is_let_go_in_its_place_and_the_batch_checks_again()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);

        var result = await Move(SameDrive, [A], reading: ReadingWithALongerA(A));

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(["hold a.msi", "stamp a.msi", "hold a.msi", "stamp a.msi", "take a.msi", "move-into a.msi"], _hand.Steps);
        Assert.Equal(new BatchRunCounts(Settles: 1, SettlesForChangedSinceCheck: 1), result.Counts);
    }

    [Fact]
    public async Task By_copy_a_file_that_is_not_as_the_check_read_it_when_opened_is_not_copied_and_the_batch_checks_again()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);

        var result = await Move(OtherDrive, [A], reading: ReadingWithALongerA(A));

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(["copy-open a.msi", "copy-open a.msi", "hold a.msi", "stamp a.msi", "take a.msi"], _hand.Steps.Take(5));
        Assert.Equal(1, result.Counts.SettlesForChangedSinceCheck);
        Assert.Equal([A], Assert.Single(_checks.Calls));
    }

    /// <summary>The check's reading of <paramref name="files"/>, with <paramref name="file"/> read with a change time it never has.</summary>
    private Dictionary<string, FileStamp> UnlikeReading(string file, IReadOnlyList<string> files)
    {
        var reading = new Dictionary<string, FileStamp>(StandingChecks.ReadingOf(_fs, files), StringComparer.OrdinalIgnoreCase);
        if (reading.TryGetValue(file, out var stamp)) reading[file] = stamp with { ChangeTime = 1 };
        return reading;
    }

    [Fact]
    public async Task By_rename_a_file_held_unlike_the_check_the_third_time_is_let_go_and_filed_as_one_that_kept_changing()
    {
        _checks.Reading = files => UnlikeReading(A, files);

        var result = await Move(SameDrive, [A, B], reading: UnlikeReading(A, [A, B]));

        Assert.IsType<FileKeptChanging>(Assert.Single(result.Errors));
        Assert.Equal(1, result.MovedCount);
        Assert.True(_fs.File.Exists(A));
        Assert.Equal(3, _hand.Steps.Count(step => step == "hold a.msi"));
        Assert.DoesNotContain("take a.msi", _hand.Steps);
        Assert.Equal(
            new BatchRunCounts(Settles: 2, SettlesForChangedSinceCheck: 2, FilesRefusedChangedAtTake: 1),
            result.Counts);
    }

    [Fact]
    public async Task By_copy_a_file_opened_unlike_the_check_the_third_time_is_let_go_with_no_copy_and_filed_as_one_that_kept_changing()
    {
        _checks.Reading = files => UnlikeReading(A, files);

        var result = await Move(OtherDrive, [A], reading: UnlikeReading(A, [A]));

        Assert.IsType<FileKeptChanging>(Assert.Single(result.Errors));
        Assert.Equal(0, result.MovedCount);
        Assert.Equal(3, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.DoesNotContain("hold a.msi", _hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(OtherDrive, "a.msi")));
        Assert.Equal(
            new BatchRunCounts(Settles: 2, SettlesForChangedSinceCheck: 2, FilesRefusedChangedAtTake: 1),
            result.Counts);
    }

    [Fact]
    public async Task By_copy_a_file_whose_stamp_does_not_read_at_the_hold_has_its_copy_removed_and_settles_then_is_filed_with_no_copy_left()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);
        _hand.StampUnread(A, times: 2);

        var result = await Move(OtherDrive, [A], reading: StandingChecks.ReadingOf(_fs, [A]));

        Assert.IsType<IOFailure>(Assert.Single(result.Errors));
        Assert.Equal(0, result.MovedCount);
        Assert.DoesNotContain("take a.msi", _hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(OtherDrive, "a.msi")));
        Assert.Equal(
            new BatchRunCounts(Settles: 1, SettlesForChangedSinceCheck: 1, FilesRefusedUnreadAtTake: 1),
            result.Counts with { MovedByCopy = 0, CopiesMadeAgain = 0 });
    }

    [Fact]
    public async Task By_copy_a_file_the_check_did_not_read_whose_stamp_does_not_read_at_the_hold_is_dealt_with_the_same()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);
        _hand.StampUnread(A, times: 2);

        var result = await Move(OtherDrive, [A]);

        Assert.IsType<IOFailure>(Assert.Single(result.Errors));
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(OtherDrive, "a.msi")));
        Assert.Equal(1, result.Counts.FilesRefusedUnreadAtTake);
    }

    [Fact]
    public async Task By_copy_a_file_whose_stamp_does_not_read_when_opened_to_copy_settles_once_and_is_then_copied()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);
        _hand.CopyStampUnread(A, times: 1);

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(2, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.Equal(1, result.Counts.SettlesForChangedSinceCheck);
        Assert.Equal(0, result.Counts.CopiesMadeAgain);
    }

    [Fact]
    public async Task By_copy_a_file_whose_stamp_does_not_read_when_opened_to_copy_twice_is_filed_and_left_with_no_copy()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);
        _hand.CopyStampUnread(A, times: 2);

        var result = await Move(OtherDrive, [A]);

        Assert.IsType<IOFailure>(Assert.Single(result.Errors));
        Assert.Equal(0, result.MovedCount);
        Assert.Equal(1, result.Counts.FilesRefusedUnreadAtTake);
        Assert.DoesNotContain("hold a.msi", _hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(OtherDrive, "a.msi")));
    }

    [Fact]
    public async Task A_copy_begun_again_after_the_hold_found_the_file_unreadable_is_not_counted_as_made_again()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);
        _hand.StampUnread(A, times: 1);

        var result = await Move(OtherDrive, [A], reading: StandingChecks.ReadingOf(_fs, [A]));

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(0, result.Counts.CopiesMadeAgain);
        Assert.Equal(2, _hand.Steps.Count(step => step == "copy-open a.msi"));
    }

    [Fact]
    public async Task A_copy_begun_again_after_each_hold_found_the_file_unlike_the_check_is_not_counted_as_made_again()
    {
        _checks.Reading = files => StandingChecks.ReadingOf(_fs, files);
        var writes = 0;
        _hand.OnStep = (step, path) =>
        {
            // Changes the file before each of the first two holds' stamps is read, so the hold finds
            // it unlike the check's reading and the copy made just before is discarded for that
            // reason. A third difference would let the file go.
            if (step == "hold" && writes < 2) _fs.File.WriteAllText(path, new string('x', 20 + ++writes));
        };

        var result = await Move(OtherDrive, [A], reading: StandingChecks.ReadingOf(_fs, [A]));

        Assert.Equal(1, result.MovedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(0, result.Counts.CopiesMadeAgain);
    }

    [Fact]
    public async Task By_copy_a_copy_kept_across_a_put_back_whose_rename_moved_the_change_time_is_still_taken()
    {
        _hand.PutBackMovesChangeTime = true;
        RecordsChangeAtRead(3);

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(1, result.Counts.PutBacks);
        Assert.Equal(1, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.Equal(0, result.Counts.CopiesMadeAgain);
    }

    [Fact]
    public async Task By_copy_a_change_time_that_moved_with_no_put_back_discards_the_copy_and_a_new_one_is_made()
    {
        var moved = false;
        _hand.OnStep = (step, path) =>
        {
            if (step != "hold" || moved) return;
            moved = true;
            _hand.MoveChangeTime(path);
        };

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(1, result.MovedCount);
        Assert.Equal(2, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.Equal(1, result.Counts.CopiesMadeAgain);
    }

    [Fact]
    public async Task A_file_that_changes_after_every_copy_is_filed_after_three_and_stays_with_no_copy_left()
    {
        var writes = 0;
        _hand.OnStep = (step, path) =>
        {
            if (step == "hold") _fs.File.WriteAllText(path, new string('x', 20 + ++writes));
        };

        var result = await Move(OtherDrive, [A]);

        Assert.IsType<FileKeptChanging>(Assert.Single(result.Errors));
        Assert.Equal(0, result.MovedCount);
        Assert.Equal(3, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.DoesNotContain("take a.msi", _hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.Directory.Exists(OtherDrive));
    }

    [Fact]
    public async Task By_copy_a_refused_delete_of_the_original_puts_it_back_and_removes_the_copy()
    {
        _hand.Refuse("delete", A, Kernel32.ERROR_ACCESS_DENIED);

        var result = await Move(OtherDrive);

        var error = Assert.IsType<AccessDenied>(Assert.Single(result.Errors));
        Assert.Equal(A, error.FilePath);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.File.Exists(At(OtherDrive, "a.msi")));
        Assert.Equal(2, result.MovedCount);
        Assert.Contains("put-back a.msi", _hand.Steps);
    }

    [Fact]
    public async Task By_copy_a_file_in_use_when_it_is_opened_to_copy_is_tried_once_more_after_the_last_file()
    {
        _hand.InUse(A, times: 1);

        var result = await Move(OtherDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Empty(result.Errors);
        Assert.Equal(2, _hand.Steps.Count(step => step == "copy-open a.msi"));
        Assert.Equal("delete a.msi", _hand.Steps[^1]);
    }

    [Fact]
    public async Task By_copy_a_file_in_use_at_the_take_has_its_copy_removed_and_is_tried_once_more()
    {
        _hand.InUseAtTheHold(A, times: 2);

        var result = await Move(OtherDrive, [A]);

        Assert.IsType<FileInUse>(Assert.Single(result.Errors));
        Assert.Equal(["copy-open a.msi", "hold a.msi", "copy-open a.msi", "hold a.msi"], _hand.Steps);
        Assert.True(_fs.File.Exists(A));
        Assert.False(_fs.Directory.Exists(OtherDrive));
    }

    // The counts the batch keeps for the opt-in report (BatchRunCounts).

    [Fact]
    public async Task A_move_by_rename_with_every_look_clean_counts_nothing()
    {
        var result = await Move(SameDrive);

        Assert.Equal(default, result.Counts);
    }

    [Fact]
    public async Task Each_file_moved_by_a_copy_is_counted()
    {
        var result = await Move(OtherDrive);

        Assert.Equal(new BatchRunCounts(MovedByCopy: 3), result.Counts);
    }

    [Fact]
    public async Task A_file_copied_to_a_destination_whose_reach_was_not_established_is_counted_as_moved_by_copy()
    {
        _hand.Reach = RenameReach.Unestablished;

        var result = await Move(SameDrive, [A]);

        Assert.Equal(new BatchRunCounts(MovedByCopy: 1), result.Counts);
    }

    [Fact]
    public async Task A_copy_begun_again_because_the_file_changed_is_counted()
    {
        var changed = false;
        _hand.OnStep = (step, path) =>
        {
            if (step != "hold" || changed) return;
            changed = true;
            _fs.File.WriteAllText(path, "a longer payload, written after the copy");
        };

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(new BatchRunCounts(MovedByCopy: 1, CopiesMadeAgain: 1), result.Counts);
    }

    [Fact]
    public async Task A_file_that_changes_after_every_copy_counts_the_two_copies_begun_again_and_no_move()
    {
        var writes = 0;
        _hand.OnStep = (step, path) =>
        {
            if (step == "hold") _fs.File.WriteAllText(path, new string('x', 20 + ++writes));
        };

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(new BatchRunCounts(CopiesMadeAgain: 2, FilesRefusedCopyKeptChanging: 1), result.Counts);
    }

    [Fact]
    public async Task A_copy_made_afresh_at_the_second_try_is_not_counted_as_made_again()
    {
        _hand.InUseAtTheHold(A, times: 2);

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(new BatchRunCounts(InUseAtTake: 1), result.Counts);
    }

    [Fact]
    public async Task By_copy_a_file_put_back_after_the_look_with_it_out_is_counted()
    {
        RecordsChangeAtRead(3);

        var result = await Move(OtherDrive, [A]);

        Assert.Equal(
            new BatchRunCounts(Settles: 1, SettlesForRecordsChanged: 1, PutBacks: 1, MovedByCopy: 1),
            result.Counts);
    }

    [Fact]
    public async Task By_copy_a_look_before_the_copy_that_is_not_clean_puts_nothing_back()
    {
        RecordsChangeAtRead(1);

        var result = await Move(OtherDrive);

        Assert.Equal(new BatchRunCounts(Settles: 1, SettlesForRecordsChanged: 1, MovedByCopy: 3), result.Counts);
    }

    [Fact]
    public async Task A_move_that_ended_before_its_first_file_moved_counts_every_file_as_not_finished()
    {
        RecordsChangeAtRead(2);
        _checks.ThenEnds(BatchEndReason.RecordsKeptChanging);

        var result = await Move(OtherDrive);

        Assert.Equal(new BatchRunCounts(Settles: 1, SettlesForRecordsChanged: 1, FilesNotFinished: 3), result.Counts);
    }

    [Fact]
    public async Task By_rename_a_file_in_use_once_is_counted_as_in_use_and_as_taken_at_the_second_try()
    {
        _hand.InUse(A, times: 1);

        var result = await Move(SameDrive);

        Assert.Equal(new BatchRunCounts(InUseAtTake: 1, InUseTakenAtSecondTry: 1), result.Counts);
    }

    /// <summary>A destination guard that does everything the by-path one does and refuses the open for the batch.</summary>
    private sealed class GuardThatWillNotOpen(IDestinationGuard inner) : IDestinationGuard
    {
        public FolderCreation TryCreateFolder(string folder, MadeFolders made, out Exception? failure) =>
            inner.TryCreateFolder(folder, made, out failure);

        public bool TryProbeWritable(string folder, out int failureCode, out WriteProbeRefusal refusal) =>
            inner.TryProbeWritable(folder, out failureCode, out refusal);

        public bool TryDiscardCopy(DestinationFolder destination, string name, out int failureCode) =>
            inner.TryDiscardCopy(destination, name, out failureCode);

        public bool TryRemoveEmptyFolder(string folder, MadeFolders made) =>
            inner.TryRemoveEmptyFolder(folder, made);

        public DestinationFolder? Open(string folder, out int failureCode)
        {
            failureCode = Kernel32.ERROR_ACCESS_DENIED;
            return null;
        }

        public ICopyTarget? CreateCopy(DestinationFolder destination, out int failureCode) =>
            inner.CreateCopy(destination, out failureCode);

        public void ClearLeftovers(DestinationFolder destination) => inner.ClearLeftovers(destination);
    }

    /// <summary>A destination guard that does what the one it wraps does and adds each of its calls that matters to a shared list.</summary>
    private sealed class RecordingGuard(IDestinationGuard inner, List<string> order) : IDestinationGuard
    {
        public FolderCreation TryCreateFolder(string folder, MadeFolders made, out Exception? failure) =>
            inner.TryCreateFolder(folder, made, out failure);

        public bool TryProbeWritable(string folder, out int failureCode, out WriteProbeRefusal refusal) =>
            inner.TryProbeWritable(folder, out failureCode, out refusal);

        public bool TryDiscardCopy(DestinationFolder destination, string name, out int failureCode) =>
            inner.TryDiscardCopy(destination, name, out failureCode);

        public bool TryRemoveEmptyFolder(string folder, MadeFolders made) =>
            inner.TryRemoveEmptyFolder(folder, made);

        public DestinationFolder? Open(string folder, out int failureCode)
        {
            order.Add("open");
            return inner.Open(folder, out failureCode);
        }

        public ICopyTarget? CreateCopy(DestinationFolder destination, out int failureCode)
        {
            order.Add("create-copy");
            return inner.CreateCopy(destination, out failureCode);
        }

        public void ClearLeftovers(DestinationFolder destination)
        {
            order.Add("clear-leftovers");
            inner.ClearLeftovers(destination);
        }
    }

    // The handle a Move holds on the folder its destination's folders are made in.

    /// <summary>A destination guard that stands a handle in for the one the app's guard holds, so a test can ask whether it was closed.</summary>
    private sealed class HandleHoldingGuard(IDestinationGuard inner) : IDestinationGuard
    {
        public SafeFileHandle Held { get; } = new(IntPtr.Zero, ownsHandle: false);

        public FolderCreation TryCreateFolder(string folder, MadeFolders made, out Exception? failure)
        {
            made.Ancestor = Held;
            return inner.TryCreateFolder(folder, made, out failure);
        }

        public bool TryProbeWritable(string folder, out int failureCode, out WriteProbeRefusal refusal) =>
            inner.TryProbeWritable(folder, out failureCode, out refusal);

        public bool TryDiscardCopy(DestinationFolder destination, string name, out int failureCode) =>
            inner.TryDiscardCopy(destination, name, out failureCode);

        public bool TryRemoveEmptyFolder(string folder, MadeFolders made) =>
            inner.TryRemoveEmptyFolder(folder, made);

        public DestinationFolder? Open(string folder, out int failureCode) => inner.Open(folder, out failureCode);

        public ICopyTarget? CreateCopy(DestinationFolder destination, out int failureCode) =>
            inner.CreateCopy(destination, out failureCode);

        public void ClearLeftovers(DestinationFolder destination) => inner.ClearLeftovers(destination);
    }

    [Fact]
    public async Task A_Move_that_makes_its_destination_leaves_no_handle_on_the_folder_above_it()
    {
        var guard = new HandleHoldingGuard(new ByPathDestinationGuard(_fs));

        var result = await Move(OtherDrive, guard: guard);

        Assert.Equal(3, result.MovedCount);
        Assert.True(guard.Held.IsClosed);
    }

    // A copy Windows will not let the app delete.

    private static readonly TimeSpan[] NoWait = [TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero];

    /// <summary>A destination guard whose delete of a copy refuses the first <c>refusals</c> calls, or every call where that is negative.</summary>
    private sealed class GuardThatRefusesTheDelete(IDestinationGuard inner, int refusals, Action? onRefusal = null)
        : IDestinationGuard
    {
        public int DiscardCalls { get; private set; }

        public FolderCreation TryCreateFolder(string folder, MadeFolders made, out Exception? failure) =>
            inner.TryCreateFolder(folder, made, out failure);

        public bool TryProbeWritable(string folder, out int failureCode, out WriteProbeRefusal refusal) =>
            inner.TryProbeWritable(folder, out failureCode, out refusal);

        public bool TryDiscardCopy(DestinationFolder destination, string name, out int failureCode)
        {
            DiscardCalls++;
            if (refusals < 0 || DiscardCalls <= refusals)
            {
                failureCode = Kernel32.ERROR_ACCESS_DENIED;
                onRefusal?.Invoke();
                return false;
            }
            return inner.TryDiscardCopy(destination, name, out failureCode);
        }

        public bool TryRemoveEmptyFolder(string folder, MadeFolders made) =>
            inner.TryRemoveEmptyFolder(folder, made);

        public DestinationFolder? Open(string folder, out int failureCode) => inner.Open(folder, out failureCode);

        public ICopyTarget? CreateCopy(DestinationFolder destination, out int failureCode) =>
            inner.CreateCopy(destination, out failureCode);

        public void ClearLeftovers(DestinationFolder destination) => inner.ClearLeftovers(destination);
    }

    [Fact]
    public async Task A_copy_whose_delete_is_refused_twice_is_removed_at_the_third_attempt_and_no_spare_copy_is_left()
    {
        _hand.Refuse("delete", A, Kernel32.ERROR_ACCESS_DENIED);
        var guard = new GuardThatRefusesTheDelete(new ByPathDestinationGuard(_fs), refusals: 2);

        var result = await Move(OtherDrive, [A], guard: guard, discardWaits: NoWait);

        Assert.Equal(3, guard.DiscardCalls);
        Assert.Empty(result.SpareCopiesLeft);
        Assert.False(_fs.File.Exists($@"{OtherDrive}\a.msi"));
        Assert.True(_fs.File.Exists(A));
    }

    [Fact]
    public async Task A_copy_whose_delete_is_always_refused_is_tried_five_times_and_listed_as_a_spare_copy()
    {
        _hand.Refuse("delete", A, Kernel32.ERROR_ACCESS_DENIED);
        var guard = new GuardThatRefusesTheDelete(new ByPathDestinationGuard(_fs), refusals: -1);

        var result = await Move(OtherDrive, [A], guard: guard, discardWaits: NoWait);

        Assert.Equal(5, guard.DiscardCalls);
        Assert.Equal([$@"{OtherDrive}\a.msi"], result.SpareCopiesLeft);
        Assert.True(_fs.File.Exists(A));
        Assert.True(_fs.File.Exists($@"{OtherDrive}\a.msi"));
    }

    [Fact]
    public async Task A_batch_waits_for_three_copies_and_gives_each_later_one_a_single_attempt_and_lists_them_all()
    {
        _fs.AddFile($@"{Dir}\d.msi", new MockFileData("payload d"));
        _fs.AddFile($@"{Dir}\e.msi", new MockFileData("payload e"));
        var files = new[] { A, B, C, $@"{Dir}\d.msi", $@"{Dir}\e.msi" };
        foreach (var file in files) _hand.Refuse("delete", file, Kernel32.ERROR_ACCESS_DENIED);
        var guard = new GuardThatRefusesTheDelete(new ByPathDestinationGuard(_fs), refusals: -1);

        var result = await Move(OtherDrive, files, guard: guard, discardWaits: NoWait);

        Assert.Equal(0, result.MovedCount);
        Assert.Equal(3 * 5 + 2, guard.DiscardCalls);
        Assert.Equal(
            new[] { "a.msi", "b.msi", "c.msi", "d.msi", "e.msi" }.Select(name => $@"{OtherDrive}\{name}").ToList(),
            result.SpareCopiesLeft.ToList());
    }

    [Fact]
    public async Task A_batch_the_host_stops_tries_a_copy_that_will_not_go_once_and_lists_it()
    {
        var guard = new GuardThatRefusesTheDelete(new ByPathDestinationGuard(_fs), refusals: -1);
        var asks = 0;

        var result = await Move(OtherDrive, [A], mayAct: _ => ++asks < 2, guard: guard, discardWaits: NoWait);

        Assert.True(result.Cancelled);
        Assert.Equal(1, guard.DiscardCalls);
        Assert.Equal([$@"{OtherDrive}\a.msi"], result.SpareCopiesLeft);
    }

    [Fact]
    public async Task A_cancel_during_the_wait_ends_it_and_makes_one_last_attempt()
    {
        using var cancel = new CancellationTokenSource();
        _hand.Refuse("delete", A, Kernel32.ERROR_ACCESS_DENIED);
        var guard = new GuardThatRefusesTheDelete(
            new ByPathDestinationGuard(_fs), refusals: -1, onRefusal: () => cancel.Cancel());

        var result = await Move(
            OtherDrive, [A], token: cancel.Token, guard: guard,
            discardWaits: [TimeSpan.FromSeconds(30), TimeSpan.FromSeconds(30)]);

        Assert.Equal(2, guard.DiscardCalls);
        Assert.Equal([$@"{OtherDrive}\a.msi"], result.SpareCopiesLeft);
    }

    [Fact]
    public async Task A_copy_that_stays_when_its_file_changed_is_listed_and_the_file_is_filed_as_not_moved_for_that_copy()
    {
        var changed = false;
        _hand.OnStep = (step, path) =>
        {
            if (step != "hold" || changed) return;
            changed = true;
            _fs.File.WriteAllText(path, "a longer payload, written after the copy");
        };
        var guard = new GuardThatRefusesTheDelete(new ByPathDestinationGuard(_fs), refusals: -1);

        var result = await Move(OtherDrive, [A], guard: guard, discardWaits: NoWait);

        var error = Assert.IsType<SpareCopyStayed>(Assert.Single(result.Errors));
        Assert.Equal(A, error.FilePath);
        Assert.Equal(0, result.MovedCount);
        Assert.Equal([$@"{OtherDrive}\a.msi"], result.SpareCopiesLeft);
        Assert.True(_fs.File.Exists(A));
        Assert.True(_fs.File.Exists($@"{OtherDrive}\a.msi"));
    }

    [Fact]
    public async Task A_file_in_use_whose_copy_then_stays_is_filed_for_that_copy_when_it_is_tried_again()
    {
        _hand.InUseAtTheHold(A, times: 2);
        var guard = new GuardThatRefusesTheDelete(new ByPathDestinationGuard(_fs), refusals: -1);

        var result = await Move(OtherDrive, [A], guard: guard, discardWaits: NoWait);

        Assert.IsType<SpareCopyStayed>(Assert.Single(result.Errors));
        Assert.Equal([$@"{OtherDrive}\a.msi"], result.SpareCopiesLeft);
    }

    [Fact]
    public async Task A_file_of_the_same_name_already_in_the_backup_folder_keeps_the_name_clash_line_and_a_spare_copy_gets_its_own()
    {
        _fs.AddFile($@"{OtherDrive}\a.msi", new MockFileData("somebody else's file"));

        var clash = await Move(OtherDrive, [A]);

        var clashError = Assert.IsType<DestinationCollision>(Assert.Single(clash.Errors));
        Assert.Empty(clash.SpareCopiesLeft);

        var spare = new SpareCopyStayed(A);

        Assert.NotEqual(clashError.LocalisedMessage, spare.LocalisedMessage);
        Assert.DoesNotContain("already", spare.LocalisedMessage);
        Assert.Equal(Strings.Error_SpareCopyStayed_Singular, spare.LocalisedMessage);
    }

    [Fact]
    public async Task A_move_where_every_discarded_copy_goes_lists_no_spare_copy()
    {
        RecordsChangeAtRead(2);
        _checks.ThenStands(A);

        var result = await Move(OtherDrive);

        Assert.Empty(result.SpareCopiesLeft);
    }

    // What an earlier Move left in the destination.

    [Fact]
    public async Task A_move_clears_the_destinations_leftovers_once_after_opening_it_and_before_the_first_hold()
    {
        var order = new List<string>();
        _hand.OnStep = (step, path) => order.Add(step + " " + _fs.Path.GetFileName(path));
        var guard = new RecordingGuard(new ByPathDestinationGuard(_fs), order);

        var result = await Move(SameDrive, guard: guard);

        Assert.Equal(3, result.MovedCount);
        Assert.Single(order, entry => entry == "clear-leftovers");
        Assert.Equal(["open", "clear-leftovers"], order.Take(2));
        Assert.Equal("hold a.msi", order[2]);
    }

    [Fact]
    public async Task A_move_by_copy_clears_the_destinations_leftovers_before_the_first_copy_is_created()
    {
        var order = new List<string>();
        var guard = new RecordingGuard(new ByPathDestinationGuard(_fs), order);

        var result = await Move(OtherDrive, guard: guard);

        Assert.Equal(3, result.MovedCount);
        Assert.Single(order, entry => entry == "clear-leftovers");
        Assert.True(order.IndexOf("open") < order.IndexOf("clear-leftovers"));
        Assert.True(order.IndexOf("clear-leftovers") < order.IndexOf("create-copy"));
    }

    [Fact]
    public async Task A_leftover_copy_in_the_destination_is_gone_by_the_time_the_move_has_run()
    {
        var leftover = At(SameDrive, "InstallerClean-copying-" + new string('a', 32) + ".tmp");
        _fs.AddFile(leftover, new MockFileData("half a copy"));

        var result = await Move(SameDrive, guard: new ByPathDestinationGuard(_fs));

        Assert.Equal(3, result.MovedCount);
        Assert.False(_fs.File.Exists(leftover));
    }

    // The put-back task each batch makes.

    [Fact]
    public async Task The_batchs_put_back_task_is_made_after_its_folder_is_opened_and_before_the_first_hold_and_removed_once_the_folder_is_gone()
    {
        var order = new List<string>();
        _hand.OnStep = (step, path) =>
        {
            if (step == "hold") order.Add("hold " + _fs.Path.GetFileName(path));
        };
        var tasks = new RecordingPutBackTasks(order) { InstallerFolder = Dir };
        var folderThereAtMake = false;
        bool? folderThereAtRemove = null;
        tasks.OnMake = _ => folderThereAtMake = _hand.BatchFolder is { } folder && _fs.Directory.Exists(folder);
        tasks.OnRemove = _ => folderThereAtRemove = _fs.Directory.Exists(_hand.BatchFolder!);

        var result = await new MoveFilesService(_fs, _signals, _checks, _hand, null, Dir, tasks).MoveFilesAsync(
            StandingChecks.Of([A, B, C], _watch), SameDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Equal(new PutBackTaskMade(PutBackTaskOutcome.MadePowerShell), result.PutBackTask);
        var name = _fs.Path.GetFileName(_hand.BatchFolder!);
        Assert.Equal("make " + name, order[0]);
        Assert.Equal("hold a.msi", order[1]);
        Assert.Equal(["make " + name], tasks.Made);
        Assert.Equal([Dir], tasks.Begun);
        Assert.True(folderThereAtMake);
        Assert.Equal(["remove " + name], tasks.Removed);
        Assert.False(folderThereAtRemove);
        Assert.Equal("remove " + name, order[^1]);
    }

    [Fact]
    public async Task A_batch_with_a_file_left_in_its_folder_keeps_its_task()
    {
        _hand.Refuse("move-into", A, Kernel32.ERROR_ACCESS_DENIED).Refuse("put-back", A, Kernel32.ERROR_ACCESS_DENIED);
        var tasks = new RecordingPutBackTasks { InstallerFolder = Dir };

        var result = await new MoveFilesService(_fs, _signals, _checks, _hand, null, Dir, tasks).MoveFilesAsync(
            StandingChecks.Of([A, B, C], _watch), SameDrive);

        Assert.IsType<FileLeftInHand>(Assert.Single(result.Errors));
        Assert.Single(tasks.Made);
        Assert.Empty(tasks.Removed);
    }

    [Fact]
    public async Task A_task_that_fails_does_not_stop_the_batch_and_a_batch_whose_folder_cannot_be_made_makes_none()
    {
        var failing = new RecordingPutBackTasks { InstallerFolder = Dir, Answer = new(PutBackTaskOutcome.Failed, 5) };

        var result = await new MoveFilesService(_fs, _signals, _checks, _hand, null, Dir, failing).MoveFilesAsync(
            StandingChecks.Of([A, B, C], _watch), SameDrive);

        Assert.Equal(3, result.MovedCount);
        Assert.Empty(failing.Removed);
        Assert.Equal(new PutBackTaskMade(PutBackTaskOutcome.Failed, 5), result.PutBackTask);

        _hand.OpenBatchError = Kernel32.ERROR_DIRECTORY;
        var unopened = new RecordingPutBackTasks { InstallerFolder = Dir };
        await new MoveFilesService(_fs, _signals, _checks, _hand, null, Dir, unopened).MoveFilesAsync(
            StandingChecks.Of([A], new FakeRecordsWatch()), SameDrive);

        Assert.Empty(unopened.Steps);
    }
}
