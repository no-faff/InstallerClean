using System.ComponentModel;
using System.Runtime.InteropServices;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The production <see cref="FileTimesReader"/> against the real filesystem, in the
/// test run's temp folder, which on the machines the suite runs on is a local NTFS volume.
///
/// TWO TESTS HOLD THE AGE CHECK'S FOOTING ON THE TIMES AS WELL AS THE READER:
/// A_file_given_old_creation_and_last_write_times_is_still_dated_by_a_time_of_its_own and
/// A_copy_of_a_file_whose_three_times_are_old_is_dated_by_a_time_of_its_own. The check
/// dates a file by the latest of its creation, last-write and change times, so a copy has
/// to come out of each way of making one with at least one of those three its own. Setting
/// a file's older times and copying a file are the two ways these tests can make one.
///
/// THE TESTS THAT READ THE CHANGE JOURNAL'S RECORDS ARE ADMINISTRATOR FACTS: the records are read
/// on a handle to the volume opened for reading, which Windows gives only to an administrator.
/// </summary>
public class FileTimesReaderTests
{
    private static readonly DateTime LongAgo = new(2015, 3, 17, 8, 42, 22, DateTimeKind.Utc);

    [Fact]
    public void A_new_file_in_the_temp_folder_reads_with_times_from_now()
    {
        var path = NewFile();
        try
        {
            var before = DateTime.UtcNow.AddMinutes(-5);

            var outcome = new FileTimesReader().ReadOutcome(path, out var times);

            Assert.Equal(FileTimesRead.Read, outcome);
            Assert.True(times.ChangeUtc > before, $"change time {times.ChangeUtc:O}");
            Assert.True(times.CreationUtc > before, $"creation time {times.CreationUtc:O}");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void A_path_with_nothing_at_it_names_nothing()
    {
        var path = TestTemp.NewFilePath("ic-times-absent-", ".msi");

        Assert.Equal(FileTimesRead.NamesNothing, new FileTimesReader().ReadOutcome(path, out _));
    }

    [Fact]
    public void A_directory_is_not_a_plain_file()
    {
        var path = TestTemp.NewFilePath("ic-times-dir-");
        Directory.CreateDirectory(path);
        try
        {
            Assert.Equal(FileTimesRead.NotAPlainFile, new FileTimesReader().ReadOutcome(path, out _));
        }
        finally
        {
            Directory.Delete(path);
        }
    }

    [Fact]
    public void A_file_given_old_creation_and_last_write_times_is_still_dated_by_a_time_of_its_own()
    {
        var path = NewFile();
        try
        {
            File.SetCreationTimeUtc(path, LongAgo);
            File.SetLastWriteTimeUtc(path, LongAgo);
            var before = DateTime.UtcNow.AddMinutes(-5);

            var outcome = new FileTimesReader().ReadOutcome(path, out var times);

            Assert.Equal(FileTimesRead.Read, outcome);
            Assert.Equal(LongAgo, times.CreationUtc);
            Assert.Equal(LongAgo, times.LastWriteUtc);
            Assert.True(CachedFileAge.Latest(times) > before,
                $"creation {times.CreationUtc:O}, last write {times.LastWriteUtc:O}, change {times.ChangeUtc:O}");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void A_file_whose_three_times_are_all_set_old_reads_as_old()
    {
        // The control for the tests around it: every other test here expects a recent
        // time, and a reader that answered the present for everything would pass them.
        var path = NewFile();
        try
        {
            SetAllTimes(path, LongAgo);

            var outcome = new FileTimesReader().ReadOutcome(path, out var times);

            Assert.Equal(FileTimesRead.Read, outcome);
            Assert.Equal(new FileTimes(LongAgo, LongAgo, LongAgo), times with { Journal = null });
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void A_copy_of_a_file_whose_three_times_are_old_is_dated_by_a_time_of_its_own()
    {
        // File.Copy is CopyFile underneath. The source's three times are all set old
        // first, so whatever the copy takes from its source is old, and a recent
        // latest time can only be one the copy has of its own.
        var source = NewFile();
        var copy = source + ".copy";
        try
        {
            SetAllTimes(source, LongAgo);
            Assert.Equal(FileTimesRead.Read, new FileTimesReader().ReadOutcome(source, out var sourceTimes));
            Assert.Equal(LongAgo, CachedFileAge.Latest(sourceTimes));
            var before = DateTime.UtcNow.AddMinutes(-5);

            File.Copy(source, copy);
            var outcome = new FileTimesReader().ReadOutcome(copy, out var times);

            Assert.Equal(FileTimesRead.Read, outcome);
            Assert.True(CachedFileAge.Latest(times) > before,
                $"creation {times.CreationUtc:O}, last write {times.LastWriteUtc:O}, change {times.ChangeUtc:O}");
        }
        finally
        {
            File.Delete(source);
            if (File.Exists(copy)) File.Delete(copy);
        }
    }

    [AdministratorFact]
    public void A_file_made_after_the_journal_is_read_carries_a_record_at_or_after_its_next_number()
    {
        var folder = Path.GetDirectoryName(TestTemp.NewFilePath("ic-times-journal-", ".msi"))!;
        var reader = new FileTimesReader();
        var reading = reader.ReadJournal(folder);
        Assert.True(reading is not null, $"the change journal of the volume holding {folder} did not read");

        var path = NewFile();
        try
        {
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var times));

            var place = Assert.NotNull(times.Journal);
            Assert.Equal(reading!.Value.JournalId, place.JournalId);
            Assert.True(place.Usn >= reading.Value.NextUsn, $"record {place.Usn}, next number {reading.Value.NextUsn}");

            // Its records after the reading begin with its creation.
            var records = RecordsOf(reader, path, reading.Value, times);
            Assert.NotEqual(0u, records[place.FileReference][0].Reason & FileCreate);
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, DateTimeOffset.UtcNow.AddDays(1), reading, records));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void A_file_whose_contents_are_read_keeps_its_record_number_below_a_reading_taken_before()
    {
        // Read as the scan reads a candidate: its bytes, and an open through Windows Installer,
        // which this file, not being a package, refuses after opening it.
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            var settled = SettledRecord(reader, path);
            var reading = Assert.NotNull(reader.ReadJournal(path));

            _ = File.ReadAllBytes(path);
            var opened = InstallerClean.Interop.Native.Msi.MsiOpenDatabase(path, InstallerClean.Interop.MsiDbOpen.ReadOnly, out var database);
            if (opened == 0) InstallerClean.Interop.Native.Msi.MsiCloseHandle(database);
            Thread.Sleep(1000);

            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var again));

            Assert.Equal(settled, Assert.NotNull(again.Journal));
            Assert.True(settled.Usn < reading.NextUsn, $"record {settled.Usn}, next number {reading.NextUsn}");
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_file_whose_three_times_are_set_old_after_the_journal_is_read_is_left_to_its_times()
    {
        // The times alone read as before the clock, and the records after the reading bring in
        // a change to its times and nothing else: its contents and name are those it had before.
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            var settled = SettledRecord(reader, path);
            var reading = Assert.NotNull(reader.ReadJournal(path));
            Assert.True(settled.Usn < reading.NextUsn, $"record {settled.Usn}, next number {reading.NextUsn}");
            var clock = DateTimeOffset.UtcNow;

            SetAllTimes(path, LongAgo);
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var times));

            Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, CachedFileAge.Judge(FileTimesRead.Read, times, clock));
            Assert.True(CachedFileAge.NeedsItsRecords(FileTimesRead.Read, times, clock, reading));
            Assert.Equal(CachedFileAgeVerdict.BeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading, RecordsOf(reader, path, reading, times)));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_copy_over_an_existing_file_takes_times_from_before_the_clock_and_a_record_after_the_journal_reading()
    {
        // CopyFile over an existing file keeps the destination's creation time and takes the
        // source's last-write and change times, so all three are old.
        var source = NewFile();
        var destination = NewFile();
        try
        {
            SetAllTimes(source, LongAgo);
            SetAllTimes(destination, LongAgo);
            var reader = new FileTimesReader();
            var settled = SettledRecord(reader, destination);
            var reading = Assert.NotNull(reader.ReadJournal(destination));
            Assert.True(settled.Usn < reading.NextUsn, $"record {settled.Usn}, next number {reading.NextUsn}");
            var clock = DateTimeOffset.UtcNow;

            File.Copy(source, destination, overwrite: true);
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(destination, out var times));

            Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, CachedFileAge.Judge(FileTimesRead.Read, times, clock));
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, CachedFileAge.Judge(
                FileTimesRead.Read, times, clock, reading, RecordsOf(reader, destination, reading, times)));
        }
        finally
        {
            File.Delete(source);
            File.Delete(destination);
        }
    }

    [AdministratorFact]
    public void A_file_renamed_before_the_reading_whose_last_handle_closes_after_it_is_left_to_its_times()
    {
        // A put-back's rename with another handle open on the file, opened for its attributes
        // alone: NTFS writes the rename's close record when that handle closes, after the reading.
        var path = NewFile();
        var renamed = path + ".renamed";
        try
        {
            var reader = new FileTimesReader();
            _ = SettledRecord(reader, path);
            var clock = DateTimeOffset.UtcNow.AddDays(1);

            ChangeJournalReading reading;
            using (var other = OpenForAttributes(path))
            {
                File.Move(path, renamed);
                reading = Assert.NotNull(reader.ReadJournal(renamed));
            }

            var times = SettledTimes(reader, renamed);
            var place = Assert.NotNull(times.Journal);
            Assert.True(place.Usn >= reading.NextUsn, $"record {place.Usn}, next number {reading.NextUsn}");
            var records = RecordsOf(reader, renamed, reading, times);
            var own = records[place.FileReference];
            Assert.Contains(own, record => record.Usn < reading.NextUsn && (record.Reason & RenameNewName) != 0);

            Assert.Equal(CachedFileAgeVerdict.BeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading, records));
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading, records: null));
        }
        finally
        {
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(renamed)) File.Delete(renamed);
        }
    }

    [AdministratorFact]
    public void A_file_written_after_the_reading_is_not_before_the_clock()
    {
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            _ = SettledRecord(reader, path);
            var reading = Assert.NotNull(reader.ReadJournal(path));
            var clock = DateTimeOffset.UtcNow.AddDays(1);

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Write))
                stream.Write(new byte[] { 1, 2, 3, 4 }, 0, 4);
            var times = SettledTimes(reader, path);

            Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, CachedFileAge.Judge(FileTimesRead.Read, times, clock));
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading, RecordsOf(reader, path, reading, times)));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_hard_link_made_after_the_reading_is_not_before_the_clock()
    {
        var existing = NewFile();
        var link = existing + ".link";
        try
        {
            var reader = new FileTimesReader();
            _ = SettledRecord(reader, existing);
            var reading = Assert.NotNull(reader.ReadJournal(existing));
            var clock = DateTimeOffset.UtcNow.AddDays(1);

            if (!CreateHardLink(link, existing, IntPtr.Zero)) throw new Win32Exception(Marshal.GetLastWin32Error());
            var times = SettledTimes(reader, link);

            Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, CachedFileAge.Judge(FileTimesRead.Read, times, clock));
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading, RecordsOf(reader, link, reading, times)));
        }
        finally
        {
            if (File.Exists(link)) File.Delete(link);
            File.Delete(existing);
        }
    }

    [AdministratorFact]
    public void The_records_of_another_journal_do_not_read()
    {
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            var reading = Assert.NotNull(reader.ReadJournal(path));
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var times));
            var reference = Assert.NotNull(times.Journal).FileReference;

            Assert.NotNull(reader.ReadRecords(Path.GetDirectoryName(path)!, reading, new[] { reference }, CancellationToken.None));
            Assert.Null(reader.ReadRecords(
                Path.GetDirectoryName(path)!, reading with { JournalId = reading.JournalId + 1 }, new[] { reference }, CancellationToken.None));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_cancel_ends_the_read_of_the_records()
    {
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            var reading = Assert.NotNull(reader.ReadJournal(path));
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var times));
            using var cancelled = new CancellationTokenSource();
            cancelled.Cancel();

            Assert.ThrowsAny<OperationCanceledException>(() => reader.ReadRecords(
                Path.GetDirectoryName(path)!, reading, new[] { Assert.NotNull(times.Journal).FileReference }, cancelled.Token));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_close_record_for_a_file_nobody_has_open_carries_the_close_alone_and_changes_no_time()
    {
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            var before = SettledTimes(reader, path);
            var place = Assert.NotNull(before.Journal);
            var reading = Assert.NotNull(reader.ReadJournal(path));

            var usn = Assert.NotNull(reader.WriteCloseRecord(path, place));

            Assert.True(usn >= reading.NextUsn, $"close record {usn}, next number {reading.NextUsn}");
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var after));
            Assert.Equal(usn, Assert.NotNull(after.Journal).Usn);
            Assert.Equal(before with { Journal = null }, after with { Journal = null });
            var record = Assert.Single(RecordsOf(reader, path, reading, before)[place.FileReference], r => r.Usn == usn);
            Assert.Equal(InstallerClean.Interop.Native.Kernel32.USN_REASON_CLOSE, record.Reason);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_close_record_for_a_file_a_writer_holds_open_carries_the_write_made_before_the_journal_reading()
    {
        // The writer's first write is recorded before the reading and its second writes no record,
        // being of a kind the open already gathered. The close record carries what was gathered.
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            _ = SettledRecord(reader, path);
            using var writer = new FileStream(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
            writer.Seek(0, SeekOrigin.End);
            writer.WriteByte(1);
            writer.Flush(flushToDisk: true);
            var before = SettledTimes(reader, path);
            var place = Assert.NotNull(before.Journal);
            var reading = Assert.NotNull(reader.ReadJournal(path));
            writer.WriteByte(2);
            writer.Flush(flushToDisk: true);

            var usn = Assert.NotNull(reader.WriteCloseRecord(path, place));

            var record = Assert.Single(RecordsOf(reader, path, reading, before)[place.FileReference], r => r.Usn == usn);
            Assert.NotEqual(0u, record.Reason & DataExtend);
            Assert.NotEqual(0u, record.Reason & InstallerClean.Interop.Native.Kernel32.USN_REASON_CLOSE);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_close_record_is_not_written_for_another_journal_or_another_file_made_under_the_name()
    {
        // The call is made for the file as it is first, so each refusal after it is the check's.
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var first));
            var place = Assert.NotNull(first.Journal);
            Assert.NotNull(reader.WriteCloseRecord(path, place));
            Assert.Null(reader.WriteCloseRecord(path, place with { JournalId = place.JournalId + 1 }));

            File.Delete(path);
            File.WriteAllBytes(path, new byte[16]);
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var second));
            Assert.NotEqual(place.FileReference, Assert.NotNull(second.Journal).FileReference);

            Assert.Null(reader.WriteCloseRecord(path, place));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [AdministratorFact]
    public void A_close_record_carries_a_write_made_through_a_mapped_view_that_was_never_flushed()
    {
        // A write through a mapped view moves no time of the file and reaches the journal only when
        // Windows writes the page out. The close record writes it out first, so it carries the write.
        var path = NewFile();
        try
        {
            var reader = new FileTimesReader();
            var before = SettledTimes(reader, path);
            var place = Assert.NotNull(before.Journal);
            var reading = Assert.NotNull(reader.ReadJournal(path));
            using (var mapped = System.IO.MemoryMappedFiles.MemoryMappedFile.CreateFromFile(
                       path, FileMode.Open, null, 0, System.IO.MemoryMappedFiles.MemoryMappedFileAccess.ReadWrite))
            using (var view = mapped.CreateViewAccessor(0, 16))
            {
                view.Write(3, (byte)0x5A);

                var usn = Assert.NotNull(reader.WriteCloseRecord(path, place));

                var records = RecordsOf(reader, path, reading, before)[place.FileReference];
                Assert.Contains(records, r => r.Usn >= reading.NextUsn && r.Usn <= usn && (r.Reason & DataOverwrite) != 0);
                Assert.False(CachedFileAge.UnchangedSinceTheReading(records, reading.NextUsn, usn));
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void A_close_record_is_not_written_for_a_path_with_nothing_at_it()
    {
        var path = TestTemp.NewFilePath("ic-times-absent-", ".msi");

        Assert.Null(new FileTimesReader().WriteCloseRecord(path, new FileJournalPosition(1, 1, 1)));
    }

    private const uint DataOverwrite = 0x1;
    private const uint DataExtend = 0x2;
    private const uint FileCreate = 0x100;
    private const uint RenameNewName = 0x2000;

    /// <summary>
    /// The journal's records for the file whose times are <paramref name="times"/>, read from the
    /// volume holding the folder of <paramref name="path"/>, failing the test where they do not read.
    /// </summary>
    private static IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>> RecordsOf(
        FileTimesReader reader, string path, ChangeJournalReading reading, FileTimes times)
    {
        var reference = Assert.NotNull(times.Journal).FileReference;
        var records = reader.ReadRecords(Path.GetDirectoryName(path)!, reading, new[] { reference }, CancellationToken.None);
        Assert.True(records is not null, $"the change journal's records did not read for {path}");
        return records!;
    }

    /// <summary>The file's times once its place in the journal has settled (<see cref="SettledRecord"/>).</summary>
    private static FileTimes SettledTimes(FileTimesReader reader, string path)
    {
        var settled = SettledRecord(reader, path);
        Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var times));
        Assert.Equal(settled, times.Journal);
        return times;
    }

    /// <summary>A handle on the file opened for its attributes alone, with every share flag.</summary>
    private static Microsoft.Win32.SafeHandles.SafeFileHandle OpenForAttributes(string path)
    {
        var handle = InstallerClean.Interop.Native.Kernel32.CreateFile(
            path,
            InstallerClean.Interop.Native.Kernel32.FILE_READ_ATTRIBUTES,
            InstallerClean.Interop.Native.Kernel32.FILE_SHARE_ALL,
            IntPtr.Zero,
            InstallerClean.Interop.Native.Kernel32.OPEN_EXISTING,
            0,
            IntPtr.Zero);
        if (handle.IsInvalid) throw new Win32Exception(Marshal.GetLastWin32Error());
        return handle;
    }

    /// <summary>
    /// The file's place in the journal once two reads half a second apart agree, up to thirty
    /// seconds. A file just written can be opened by another process, a scanner among them, and
    /// NTFS writes the close record for it when the last handle on it closes.
    /// </summary>
    private static FileJournalPosition SettledRecord(FileTimesReader reader, string path)
    {
        FileJournalPosition? last = null;
        for (var i = 0; i < 60; i++)
        {
            Assert.Equal(FileTimesRead.Read, reader.ReadOutcome(path, out var times));
            var now = Assert.NotNull(times.Journal);
            if (last == now) return now;
            last = now;
            Thread.Sleep(500);
        }

        throw new Xunit.Sdk.XunitException($"the record number of {path} did not settle");
    }

    private static string NewFile()
    {
        var path = TestTemp.NewFilePath("ic-times-", ".msi");
        File.WriteAllBytes(path, new byte[16]);
        return path;
    }

    /// <summary>
    /// Sets the file's creation, last-access, last-write and change times to
    /// <paramref name="at"/> in one call. The change time can only be set this way,
    /// by naming it; the framework's setters leave it to the file system.
    /// </summary>
    private static void SetAllTimes(string path, DateTime at)
    {
        using var handle = File.OpenHandle(path, FileMode.Open, FileAccess.ReadWrite);
        var time = at.ToFileTimeUtc();
        var info = new FileBasicInfo
        {
            CreationTime = time,
            LastAccessTime = time,
            LastWriteTime = time,
            ChangeTime = time,
            FileAttributes = 0,
        };
        if (!SetFileInformationByHandle(handle, FileBasicInfoClass, ref info,
                (uint)Marshal.SizeOf<FileBasicInfo>()))
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    private const int FileBasicInfoClass = 0;

    [StructLayout(LayoutKind.Sequential)]
    private struct FileBasicInfo
    {
        public long CreationTime;
        public long LastAccessTime;
        public long LastWriteTime;
        public long ChangeTime;
        public uint FileAttributes;
    }

    [DllImport("kernel32.dll", EntryPoint = "CreateHardLinkW", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool CreateHardLink(string lpFileName, string lpExistingFileName, IntPtr lpSecurityAttributes);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetFileInformationByHandle(
        Microsoft.Win32.SafeHandles.SafeFileHandle hFile,
        int fileInformationClass,
        ref FileBasicInfo lpFileInformation,
        uint dwBufferSize);
}
