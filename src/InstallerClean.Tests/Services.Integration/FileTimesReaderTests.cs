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

    [Fact]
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
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
                CachedFileAge.Judge(FileTimesRead.Read, times, DateTimeOffset.UtcNow.AddDays(1), reading));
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

    [Fact]
    public void A_file_whose_three_times_are_set_old_after_the_journal_is_read_is_not_before_the_clock()
    {
        // The times alone read as before the clock; the record of the change to them does not.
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
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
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
            Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, CachedFileAge.Judge(FileTimesRead.Read, times, clock, reading));
        }
        finally
        {
            File.Delete(source);
            File.Delete(destination);
        }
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

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetFileInformationByHandle(
        Microsoft.Win32.SafeHandles.SafeFileHandle hFile,
        int fileInformationClass,
        ref FileBasicInfo lpFileInformation,
        uint dwBufferSize);
}
