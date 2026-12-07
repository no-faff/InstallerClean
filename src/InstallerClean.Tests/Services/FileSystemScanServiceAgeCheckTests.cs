using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The age check driven through a real scan: the real
/// <see cref="FileSystemScanService"/> and <see cref="CachedFileAge"/>, with the
/// file times and Windows Installer's in-progress signals scripted.
/// <see cref="CachedFileAgeTests"/> pins the rule; these pin that the scan asks it, of
/// which files, against which clock, after which reading of the signals, and accounts
/// for what it keeps back.
///
/// READ THIS BEFORE COPYING A FIXTURE HERE. The times reader is an OPTIONAL
/// collaborator and the scan's test constructor defaults it to null, which runs no
/// age check at all. So an assertion that a file was offered proves nothing on its
/// own: it passes against a reader that let the file through and against a scan with
/// no reader. Every test below that asserts an offer injects a reader and shows the
/// same reader keeping a file back in the same scan.
/// </summary>
public class FileSystemScanServiceAgeCheckTests
{
    private const string Folder = @"C:\Windows\Installer";
    private const string LeftPath = Folder + @"\InstallerClean-temp\0123456789abcdef0123456789abcdef\left.msi";
    private const string ProductA = "{11111111-1111-1111-1111-111111111111}";
    private const string ProductB = "{22222222-2222-2222-2222-222222222222}";

    private static readonly DateTimeOffset Now = new(2030, 6, 15, 12, 0, 0, TimeSpan.Zero);
    private static readonly DateTime Old = Now.UtcDateTime.AddDays(-2);
    private static readonly DateTime Late = Now.UtcDateTime.AddSeconds(5);

    // ---- The change journal beside the times ----

    private const ulong Journal = 0x01d8a67509cb6ac2;
    private static readonly ChangeJournalReading AtTheClock = new(Journal, NextUsn: 5_000);

    private const uint Close = 0x80000000;
    private const uint DataOverwrite = 0x1;
    private const uint DataExtend = 0x2;
    private const uint FileCreate = 0x100;
    private const uint RenameNewName = 0x2000;
    private const uint BasicInfoChange = 0x8000;

    [Fact]
    public async Task A_file_whose_times_are_before_the_clock_and_whose_contents_changed_after_the_journal_reading_is_kept()
    {
        // Written while the clock stood back, or copied over an older file: its times are old
        // and its record is not.
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\old.msi", Old, Old, Old, Journal, 4_000);
        times.ReadsWithRecord($@"{Folder}\new.msi", Old, Old, Old, Journal, 5_000);
        times.RecordsOf($@"{Folder}\new.msi", (4_900, BasicInfoChange | Close), (5_000, DataOverwrite | Close));

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\new.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        var kept = Assert.Single(result.WithheldFiles!);
        Assert.Equal($@"{Folder}\new.msi", kept.FullPath);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(1, result.WithheldByTheJournalCount);
        Assert.Equal(AgeCheckJournal.Read, result.AgeCheckJournal);
        Assert.Equal(kept.SizeBytes, result.WithheldNotBeforeTheClockBytes);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);

        // Asked once, of the folder's volume, for the one file whose last record is after the reading.
        var asked = Assert.Single(times.RecordsAsked);
        Assert.Equal(Folder, asked.Folder, ignoreCase: true);
        Assert.Equal(AtTheClock, asked.Reading);
        Assert.Equal(new[] { times.ReferenceOf($@"{Folder}\new.msi") }, asked.References);
    }

    [Fact]
    public async Task A_file_whose_only_record_after_the_journal_reading_is_a_close_is_offered_beside_one_created_after_it()
    {
        // late.msi's last handle, opened before the reading, closed after it; made.msi was
        // created after it.
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\late.msi", Old, Old, Old, Journal, 5_100);
        times.ReadsWithRecord($@"{Folder}\made.msi", Old, Old, Old, Journal, 5_300);
        times.RecordsOf($@"{Folder}\late.msi", (4_000, DataExtend), (5_100, DataExtend | Close));
        times.RecordsOf($@"{Folder}\made.msi", (5_200, FileCreate), (5_300, FileCreate | DataExtend | Close));

        var result = await Scan(new[] { $@"{Folder}\late.msi", $@"{Folder}\made.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\late.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\made.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(1, result.WithheldByTheJournalCount);
        Assert.Equal(AgeCheckJournal.Read, result.AgeCheckJournal);
    }

    [Fact]
    public async Task A_file_whose_records_after_its_times_were_read_show_a_change_is_kept()
    {
        // Both files' last record when their times were read is 5,100. written.msi's open, which
        // wrote before the reading, closes after its times were read carrying the write; put.msi was
        // renamed into place by an open whose last handle closes after its times were read.
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\written.msi", Old, Old, Old, Journal, 5_100);
        times.ReadsWithRecord($@"{Folder}\put.msi", Old, Old, Old, Journal, 5_100);
        times.RecordsOf($@"{Folder}\written.msi",
            (4_900, DataOverwrite), (5_100, DataOverwrite | BasicInfoChange), (5_300, DataOverwrite | BasicInfoChange | Close));
        times.RecordsOf($@"{Folder}\put.msi",
            (4_900, RenameNewName), (5_100, RenameNewName | BasicInfoChange), (5_300, RenameNewName | BasicInfoChange | Close));

        var result = await Scan(new[] { $@"{Folder}\written.msi", $@"{Folder}\put.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\put.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\written.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(1, result.WithheldByTheJournalCount);
        Assert.Equal(0, result.WithheldByTheJournalWithNoEarlierRecordCount);
        Assert.Equal(AgeCheckJournal.Read, result.AgeCheckJournal);
    }

    [Fact]
    public async Task A_file_kept_on_its_first_record_in_the_journal_alone_is_counted_apart()
    {
        // gone.msi's records before the reading are no longer in the journal, and its first record
        // after it closes an open with a write; made.msi was created after the reading, empty, so
        // its creation is the only change its one record carries.
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\gone.msi", Old, Old, Old, Journal, 5_100);
        times.ReadsWithRecord($@"{Folder}\made.msi", Old, Old, Old, Journal, 5_300);
        times.RecordsOf($@"{Folder}\gone.msi", (5_100, DataOverwrite | Close));
        times.RecordsOf($@"{Folder}\made.msi", (5_300, FileCreate | Close));

        var result = await Scan(new[] { $@"{Folder}\gone.msi", $@"{Folder}\made.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal(new[] { $@"{Folder}\gone.msi", $@"{Folder}\made.msi" }, result.WithheldFiles!.Select(f => f.FullPath));
        Assert.Equal(2, result.WithheldByTheJournalCount);
        Assert.Equal(1, result.WithheldByTheJournalWithNoEarlierRecordCount);
    }

    [Fact]
    public async Task Where_the_records_after_the_journal_reading_do_not_read_every_file_with_a_record_after_it_is_kept()
    {
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\old.msi", Old, Old, Old, Journal, 4_000);
        times.ReadsWithRecord($@"{Folder}\a.msi", Old, Old, Old, Journal, 5_100);
        times.ReadsWithRecord($@"{Folder}\b.msi", Old, Old, Old, Journal, 5_200);
        times.RecordsDoNotRead();

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal(new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, result.WithheldFiles!.Select(f => f.FullPath));
        Assert.Equal(2, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(2, result.WithheldByTheJournalCount);
        Assert.Equal(AgeCheckJournal.RecordsNotRead, result.AgeCheckJournal);
    }

    [Fact]
    public async Task A_record_in_another_journal_or_no_record_leaves_the_file_to_its_times()
    {
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\other.msi", Old, Old, Old, Journal + 1, 9_000);
        times.Reads($@"{Folder}\none.msi", Old, Old, Old);
        times.Reads($@"{Folder}\late.msi", Old, Old, Late);

        var result = await Scan(new[] { $@"{Folder}\other.msi", $@"{Folder}\none.msi", $@"{Folder}\late.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\late.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(2, result.RemovableFiles.Count);
        Assert.Equal(0, result.WithheldByTheJournalCount);
        Assert.Equal(AgeCheckJournal.Read, result.AgeCheckJournal);
        Assert.Empty(times.RecordsAsked);
    }

    [Fact]
    public async Task A_journal_that_did_not_read_leaves_a_file_with_a_late_record_to_its_times()
    {
        var times = new ScriptedFileTimes();
        times.JournalReads(new ChangeJournalReading?[] { null });
        times.ReadsWithRecord($@"{Folder}\other.msi", Old, Old, Old, Journal, 9_000);
        times.ReadsWithRecord($@"{Folder}\none.msi", Old, Old, Old, Journal, 9_000);
        times.Reads($@"{Folder}\late.msi", Old, Old, Late);

        var result = await Scan(new[] { $@"{Folder}\other.msi", $@"{Folder}\none.msi", $@"{Folder}\late.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\late.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(2, result.RemovableFiles.Count);
        Assert.Equal(AgeCheckJournal.NotRead, result.AgeCheckJournal);
        Assert.Empty(times.RecordsAsked);
    }

    [Fact]
    public async Task A_file_the_scan_put_back_whose_only_record_after_the_reading_is_the_rename_s_close_is_offered()
    {
        // back.msi's rename back has its close record written after the journal reading, where
        // another handle was open on it; new.msi, created after the reading, is held beside it.
        var clock = new FixedClock(Now);
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\back.msi", Old, Old, Old, Journal, 5_000);
        times.ReadsWithRecord($@"{Folder}\new.msi", Old, Old, Old, Journal, 5_100);
        times.RecordsOf($@"{Folder}\back.msi", (4_900, RenameNewName), (5_000, RenameNewName | Close));
        times.RecordsOf($@"{Folder}\new.msi", (5_050, FileCreate), (5_100, FileCreate | DataExtend | Close));

        var result = await Scan(new[] { $@"{Folder}\back.msi", $@"{Folder}\new.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean),
            recovery: new ScriptedRecovery(new InHandRecoveryResult([$@"{Folder}\back.msi"]), clock));

        Assert.Equal($@"{Folder}\new.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal($@"{Folder}\back.msi", Assert.Single(result.RemovableFiles).FullPath);
    }

    [Fact]
    public async Task A_clock_set_back_during_the_scan_lets_through_only_the_files_the_journal_alone_shows_unchanged()
    {
        // a.msi: last recorded before the reading, its close record written now carries the close
        // alone: let through. d.msi: held open across the reading by a writer that had written, so
        // its close record carries the write: kept. c.msi: put back with a handle open across the
        // reading, its rename carried by the close after it: kept, though a steady clock lets it
        // through. b.msi: changed after the reading, kept on the journal as on a steady clock.
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\a.msi", Old, Old, Old, Journal, 10);
        times.ReadsWithRecord($@"{Folder}\b.msi", Old, Old, Old, Journal, 5_000);
        times.ReadsWithRecord($@"{Folder}\c.msi", Old, Old, Old, Journal, 5_100);
        times.ReadsWithRecord($@"{Folder}\d.msi", Old, Old, Old, Journal, 4_800);
        times.RecordsOf($@"{Folder}\a.msi", (10, Close), (5_200, Close));
        times.RecordsOf($@"{Folder}\b.msi", (5_000, DataOverwrite | Close));
        times.RecordsOf($@"{Folder}\c.msi", (4_900, RenameNewName), (5_100, RenameNewName | Close), (5_220, Close));
        times.RecordsOf($@"{Folder}\d.msi", (4_800, DataExtend), (5_210, DataExtend | Close));
        times.ClosesWith($@"{Folder}\a.msi", 5_200);
        times.ClosesWith($@"{Folder}\c.msi", 5_220);
        times.ClosesWith($@"{Folder}\d.msi", 5_210);
        var clock = new SteppingClock(Now, TimeSpan.FromSeconds(-8), TimeSpan.FromSeconds(2));

        var result = await Scan(
            new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi", $@"{Folder}\c.msi", $@"{Folder}\d.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\a.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal(new[] { $@"{Folder}\b.msi", $@"{Folder}\c.msi", $@"{Folder}\d.msi" },
            result.WithheldFiles!.Select(f => f.FullPath));
        Assert.Equal(2, result.WithheldBy.ClockSetBackCount);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(1, result.WithheldByTheJournalCount);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
        Assert.Equal(new[] { $@"{Folder}\a.msi", $@"{Folder}\c.msi", $@"{Folder}\d.msi" },
            times.CloseRecordsAsked.Select(asked => asked.Path));
        Assert.Equal(AgeCheckJournal.Read, result.AgeCheckJournal);
        Assert.Equal(1, result.ReleasedAfterClockStepCount);
    }

    [Fact]
    public async Task A_clock_set_back_during_the_scan_keeps_every_walked_file_where_the_records_do_not_read_again()
    {
        // The first read of the records answers; the second, after the close records, does not.
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\a.msi", Old, Old, Old, Journal, 10);
        times.ReadsWithRecord($@"{Folder}\b.msi", Old, Old, Old, Journal, 5_100);
        times.RecordsOf($@"{Folder}\a.msi", (10, Close), (5_200, Close));
        times.RecordsOf($@"{Folder}\b.msi", (4_900, Close), (5_100, BasicInfoChange | Close), (5_210, Close));
        times.ClosesWith($@"{Folder}\a.msi", 5_200);
        times.ClosesWith($@"{Folder}\b.msi", 5_210);
        times.RecordsDoNotReadFrom(2);
        var clock = new SteppingClock(Now, TimeSpan.FromSeconds(-8), TimeSpan.FromSeconds(2));

        var result = await Scan(new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Empty(result.RemovableFiles);
        Assert.Equal(2, result.WithheldBy.ClockSetBackCount);
        Assert.Equal(2, times.RecordsAsked.Count);
        Assert.Equal(AgeCheckJournal.RecordsNotRead, result.AgeCheckJournal);
        Assert.Equal(0, result.ReleasedAfterClockStepCount);
    }

    [Fact]
    public async Task A_clock_set_back_during_the_scan_keeps_a_file_whose_close_record_was_not_written()
    {
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\a.msi", Old, Old, Old, Journal, 10);
        times.RecordsOf($@"{Folder}\a.msi", (10, Close));
        times.ClosesWith($@"{Folder}\a.msi", null);
        var clock = new SteppingClock(Now, TimeSpan.FromSeconds(-8), TimeSpan.FromSeconds(2));

        var result = await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Empty(result.RemovableFiles);
        Assert.Equal(1, result.WithheldBy.ClockSetBackCount);
        Assert.Empty(times.RecordsAsked);
    }

    [Fact]
    public async Task Where_a_signal_is_set_no_records_are_read_and_the_journal_reads_as_read()
    {
        var times = new ScriptedFileTimes();
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\a.msi", Old, Old, Old, Journal, 5_100);

        var result = await Scan(new[] { $@"{Folder}\a.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Block(PendingRebootReason.MsiExecuteMutexHeld)));

        Assert.Equal($@"{Folder}\a.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(1, result.WithheldBy.ScanSignalCount);
        Assert.Equal(0, result.WithheldByTheJournalCount);
        Assert.Equal(AgeCheckJournal.Read, result.AgeCheckJournal);
        Assert.Empty(times.RecordsAsked);
    }

    [Fact]
    public async Task The_journal_is_read_once_for_the_folder_before_the_wall_clock_and_the_scan_s_clock()
    {
        var clock = new FixedClock(Now);
        var times = new ScriptedFileTimes(clock);
        times.JournalReads(AtTheClock);
        times.ReadsWithRecord($@"{Folder}\a.msi", Old, Old, Old, Journal, 10);

        await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal(new[] { (0, 0) }, times.ClockReadsAtEachJournalRead);
        Assert.Equal(Folder, Assert.Single(times.JournalAsked), ignoreCase: true);
    }

    // ---- The check keeps a file back, and lets one through, in the same scan ----

    [Fact]
    public async Task A_file_changed_after_the_clock_is_kept_beside_one_from_before_it_that_is_offered()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        times.Reads($@"{Folder}\new.msi", Old, Old, Late);

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\new.msi" }, times);

        var offered = Assert.Single(result.RemovableFiles);
        Assert.Equal($@"{Folder}\old.msi", offered.FullPath);

        var kept = Assert.Single(result.WithheldFiles!);
        Assert.Equal($@"{Folder}\new.msi", kept.FullPath);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(0, result.WithheldBy.AgeUnestablishedCount);
        Assert.Equal(kept.SizeBytes, result.WithheldNotBeforeTheClockBytes);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
    }

    [Fact]
    public async Task A_file_changed_an_hour_before_the_clock_is_offered()
    {
        // Its times are before the clock and the signals were clear just after it, which
        // is all the check asks. Beside it, the same reader keeps a file changed after the
        // clock.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\hour.msi", Old, Now.UtcDateTime.AddHours(-1), Old);
        times.Reads($@"{Folder}\new.msi", Late, Late, Late);

        var result = await Scan(new[] { $@"{Folder}\hour.msi", $@"{Folder}\new.msi" }, times,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal($@"{Folder}\hour.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\new.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(0, result.WithheldBy.ScanSignalCount);
        Assert.True(result.HasRecentChangeLine);
        Assert.Same(PendingRebootResult.Clean, result.InstallerActivityAtScan);
    }

    [Fact]
    public async Task Times_too_far_ahead_of_the_clock_are_counted_apart_from_times_after_it()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        times.Reads($@"{Folder}\new.msi", Old, Late, Old);
        times.Reads($@"{Folder}\ahead.msi", Old, Old, Now.UtcDateTime.AddDays(3));

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\new.msi", $@"{Folder}\ahead.msi" }, times);

        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(1, result.WithheldBy.AgeUnestablishedCount);
    }

    // ---- Windows Installer's in-progress signals ----

    [Theory]
    [InlineData(PendingRebootReason.MsiExecuteMutexHeld)]
    [InlineData(PendingRebootReason.InstallerInProgress)]
    [InlineData(PendingRebootReason.InstallerInProgressMarker)]
    [InlineData(PendingRebootReason.PendingRenameInCache)]
    [InlineData(PendingRebootReason.RegistryCheckUnreadable)]
    [InlineData(PendingRebootReason.MsiExecuteMutexUnreadable)]
    public async Task A_signal_set_just_after_the_clock_keeps_every_walked_file_and_reads_no_times(
        PendingRebootReason reason)
    {
        // Both files would be offered on their times, and the reader throws on any path, so
        // this fails if the times are read at all.
        var times = new ScriptedFileTimes();
        var signal = PendingRebootResult.Block(reason);

        var result = await Scan(new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msp" }, times,
            activity: new ScriptedInstallerActivity(signal));

        Assert.Empty(times.Asked);
        Assert.Empty(result.RemovableFiles);
        Assert.Equal(2, result.WithheldFiles!.Count);
        Assert.Equal(2, result.WithheldBy.ScanSignalCount);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
        Assert.Same(signal, result.InstallerActivityAtScan);
        Assert.True(result.InstallerActivityAtScanBlocked);

        // Spoken of through the signal's reason, so the line about times does not count
        // them and the command line's held-back Application log entries do.
        Assert.False(result.HasRecentChangeLine);
        Assert.Equal(0, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(0, result.WithheldNotBeforeTheClockBytes);
        Assert.Equal(2, result.UnestablishedWithheldCount);
        Assert.Equal(WithholdingAccount.PerFile, result.Withholding);
        Assert.True(result.HasWithholdingToReport);
    }

    [Fact]
    public async Task A_signal_set_leaves_a_superseded_patch_on_the_offer()
    {
        // It reaches the offer from its own registration, not from the walk.
        var registered = new List<RegisteredPackage>
        {
            new($@"{Folder}\superseded.msp", "Product A", ProductA, PatchState: 2, IsRemovable: true),
        };
        var times = new ScriptedFileTimes();

        var result = await Scan(new[] { $@"{Folder}\a.msi" }, times, registered,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Block(PendingRebootReason.MsiExecuteMutexHeld)));

        Assert.Equal($@"{Folder}\superseded.msp", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\a.msi", Assert.Single(result.WithheldFiles!).FullPath);
    }

    [Fact]
    public async Task The_signals_are_read_once_and_after_the_clock()
    {
        var clock = new FixedClock(Now);
        var activity = new ScriptedInstallerActivity(PendingRebootResult.Clean, clock);
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\a.msi", Old, Old, Old);

        await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: clock, activity: activity);

        Assert.Equal(new[] { 1 }, activity.ClockReadsAtEachCheck);
    }

    [Fact]
    public async Task The_wall_clock_is_read_for_the_clock_check_before_the_scan_s_clock()
    {
        var clock = new FixedClock(Now);
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\a.msi", Old, Old, Old);

        await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Equal(1, clock.PreciseReadsBeforeTheFirstRead);
        Assert.Equal(1, clock.Reads);
    }

    [Fact]
    public async Task A_file_kept_for_its_times_owes_no_notice()
    {
        // The treatment files kept for an installed program get: counted among the
        // files left alone and left out of the command line's held-back Application log
        // entries.
        // The line about recently changed files speaks for it instead.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\new.msi", Late, Late, Late);

        var result = await Scan(new[] { $@"{Folder}\new.msi" }, times);

        Assert.Empty(result.RemovableFiles);
        Assert.Single(result.WithheldFiles!);
        Assert.Equal(0, result.UnestablishedWithheldCount);
        Assert.Equal(WithholdingAccount.KeptWithoutNotice, result.Withholding);
        Assert.False(result.HasWithholdingToReport);
    }

    [Fact]
    public async Task A_new_creation_time_keeps_a_file_whose_other_times_are_old()
    {
        // A copy carrying its source's last-write and change times and a creation
        // time of its own. Beside it, a file with all three old is offered.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        times.Reads($@"{Folder}\copied.msi", Late, Old.AddYears(-3), Old.AddYears(-3));

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\copied.msi" }, times);

        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\copied.msi", Assert.Single(result.WithheldFiles!).FullPath);
    }

    [Theory]
    [InlineData(FileTimesRead.NotNtfs)]
    [InlineData(FileTimesRead.NotAFixedVolume)]
    [InlineData(FileTimesRead.VolumeUnestablished)]
    [InlineData(FileTimesRead.TimesUnavailable)]
    [InlineData(FileTimesRead.OpenRefused)]
    [InlineData(FileTimesRead.NotAPlainFile)]
    [InlineData(FileTimesRead.NamesNothing)]
    [InlineData(FileTimesRead.Faulted)]
    public async Task A_file_whose_times_could_not_be_vouched_for_is_kept_and_spoken_of(FileTimesRead answer)
    {
        // Kept like a file whose times are not before the clock, and counted apart from
        // one: its times were not established, so it is among the files the held-back
        // sentence counts.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        times.Answers($@"{Folder}\unvouched.msi", answer);

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\unvouched.msi" }, times);

        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        var kept = Assert.Single(result.WithheldFiles!);
        Assert.Equal($@"{Folder}\unvouched.msi", kept.FullPath);
        Assert.Equal(1, result.WithheldBy.AgeUnestablishedCount);
        Assert.Equal(0, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);
        Assert.Equal(1, result.UnestablishedWithheldCount);
        Assert.Equal(WithholdingAccount.PerFile, result.Withholding);
    }

    [Fact]
    public async Task A_patch_file_is_put_to_the_age_check_like_a_package()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msp", Old, Old, Old);
        times.Reads($@"{Folder}\new.msp", Late, Late, Late);

        var result = await Scan(new[] { $@"{Folder}\old.msp", $@"{Folder}\new.msp" }, times);

        Assert.Equal($@"{Folder}\old.msp", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\new.msp", Assert.Single(result.WithheldFiles!).FullPath);
    }

    // ---- Which files it is asked about ----

    [Fact]
    public async Task The_age_check_reads_only_what_the_installed_program_check_let_through()
    {
        // held.msi declares an installed product that records no package, so the
        // screen keeps it; gone.msi declares a product Windows does not hold, so the
        // screen lets it through. Only gone.msi reaches the age check, and held.msi
        // stays counted where the screen put it.
        var identities = new ScriptedPackageIdentities();
        identities.Declares($@"{Folder}\held.msi", ProductA);
        identities.Declares($@"{Folder}\gone.msi", ProductB);

        var msi = new ScriptedMsiProducts();
        msi.Installed(ProductA);
        msi.NotInstalled(ProductB, MsiError.UnknownProduct);

        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\gone.msi", Late, Late, Late);

        var files = new[] { $@"{Folder}\held.msi", $@"{Folder}\gone.msi" };
        var result = await new FileSystemScanService(
            QueryReturning(Array.Empty<RegisteredPackage>()), FolderHolding(files), null,
            files, null, null,
            new DeclaredProductCheck(msi, identities),
            times, new FixedClock(Now))
            .ScanAsync();

        Assert.Equal(new[] { $@"{Folder}\gone.msi" }, times.Asked);
        Assert.Empty(result.RemovableFiles);
        Assert.Equal(1, result.WithheldBy.DeclaredProductInstalledCount);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(2, result.WithheldBy.Total);
        Assert.Equal(WithholdingAccount.KeptWithoutNotice, result.Withholding);
    }

    [Fact]
    public async Task A_machine_whose_walk_offer_is_withheld_wholesale_reads_no_times()
    {
        // Every candidate is already kept back, so the age check is not run. The
        // reader throws on any path, so this fails if it runs at all.
        var census = new EnumerationCensus(PathNormalisationRefusedAtEmbeddedNullCount: 1);
        var query = Substitute.For<IInstallerQueryService>();
        query.GetRegisteredPackagesAsync(
                Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(Array.Empty<RegisteredPackage>(), Census: census));

        var times = new ScriptedFileTimes();

        var result = await new FileSystemScanService(
            query, FolderHolding($@"{Folder}\a.msi"), null,
            new[] { $@"{Folder}\a.msi" }, null, null, null,
            times, new FixedClock(Now))
            .ScanAsync();

        Assert.Empty(times.Asked);
        Assert.Equal(1, result.WithheldBy.WholesaleCount);
        Assert.Equal(0, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(0, result.WithheldBy.AgeUnestablishedCount);
    }

    [Fact]
    public async Task A_registered_superseded_patch_is_offered_without_being_put_to_the_age_check()
    {
        // It reaches the offer from its own registration, which names the file. The
        // reader throws on anything unscripted, and the walked orphan beside it is
        // kept by the same reader in the same scan.
        var registered = new List<RegisteredPackage>
        {
            new($@"{Folder}\superseded.msp", "Product A", ProductA, PatchState: 2, IsRemovable: true),
        };

        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\new.msi", Late, Late, Late);

        var result = await Scan(new[] { $@"{Folder}\new.msi" }, times, registered);

        Assert.Equal($@"{Folder}\superseded.msp", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\new.msi", Assert.Single(result.WithheldFiles!).FullPath);
        Assert.Equal(new[] { $@"{Folder}\new.msi" }, times.Asked);
    }

    // ---- The clock ----

    [Fact]
    public async Task The_age_is_taken_against_the_scan_clock()
    {
        // Times two days before a clock set years ahead. Against that clock the file
        // is two days old and offered; against the system clock the same times lie
        // in the future and keep it. So the offer can only come from the injected
        // clock being the one used.
        var future = new DateTimeOffset(2090, 1, 1, 0, 0, 0, TimeSpan.Zero);
        var twoDaysBeforeIt = future.UtcDateTime.AddDays(-2);

        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\a.msi", twoDaysBeforeIt, twoDaysBeforeIt, twoDaysBeforeIt);

        var injected = await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: new FixedClock(future));
        var system = await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: TimeProvider.System);

        Assert.Single(injected.RemovableFiles);
        Assert.Empty(system.RemovableFiles);
        Assert.Single(system.WithheldFiles!);
        // Decades after the system clock, which is not a time the scan can place, so the
        // file is kept as one whose times were not established and the held-back
        // sentence counts it.
        Assert.Equal(1, system.WithheldBy.AgeUnestablishedCount);
        Assert.Equal(1, system.UnestablishedWithheldCount);
    }

    [Fact]
    public async Task Every_candidate_is_judged_against_the_clock_the_scan_read_first()
    {
        // One instant for every candidate, so no candidate is judged against a later
        // clock than another. A later reading of the wall clock here stands a day on, with
        // the monotonic clock a day on too, so the clock kept pace; judged against that
        // reading, both files would be offered.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\a.msi", Late, Late, Late);
        times.Reads($@"{Folder}\b.msi", Old, Late, Old);
        var clock = new SteppingClock(Now, TimeSpan.FromDays(1), TimeSpan.FromDays(1));

        var result = await Scan(new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi" }, times, clock: clock);

        Assert.Empty(result.RemovableFiles);
        Assert.Equal(2, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(0, result.WithheldBy.ClockSetBackCount);
    }

    // ---- The clock going back while the scan reads the times ----

    [Fact]
    public async Task A_clock_set_back_during_the_scan_keeps_every_walked_file_in_walk_order()
    {
        // Ten seconds behind after two seconds: the wall clock was set back. The files whose
        // times kept them keep their own arms; the ones their times passed are counted for
        // the clock.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\a.msi", Old, Old, Old);
        times.Reads($@"{Folder}\b.msi", Late, Late, Late);
        times.Reads($@"{Folder}\c.msp", Old, Old, Old);
        times.Answers($@"{Folder}\d.msi", FileTimesRead.NotNtfs);
        var clock = new SteppingClock(Now, TimeSpan.FromSeconds(-8), TimeSpan.FromSeconds(2));

        var result = await Scan(
            new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi", $@"{Folder}\c.msp", $@"{Folder}\d.msi" },
            times, clock: clock, activity: new ScriptedInstallerActivity(PendingRebootResult.Clean));

        Assert.Empty(result.RemovableFiles);
        Assert.Equal(
            new[] { $@"{Folder}\a.msi", $@"{Folder}\b.msi", $@"{Folder}\c.msp", $@"{Folder}\d.msi" },
            result.WithheldFiles!.Select(f => f.FullPath));
        Assert.Equal(2, result.WithheldBy.ClockSetBackCount);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(1, result.WithheldBy.AgeUnestablishedCount);
        Assert.Equal(0, result.WithheldBy.ScanSignalCount);
        Assert.Equal(result.WithheldFiles!.Count, result.WithheldBy.Total);

        // Counted by the command line's held-back Application log entries: the clock's own
        // line speaks for the files it kept.
        Assert.Equal(3, result.UnestablishedWithheldCount);
        Assert.Equal(WithholdingAccount.PerFile, result.Withholding);
    }

    [Fact]
    public async Task A_wall_clock_that_ran_ahead_during_the_scan_offers_as_before()
    {
        // An hour ahead after two seconds: a time stamped after the step is later still.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        times.Reads($@"{Folder}\new.msi", Late, Late, Late);
        var clock = new SteppingClock(Now, TimeSpan.FromHours(1), TimeSpan.FromSeconds(2));

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\new.msi" }, times, clock: clock);

        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal(1, result.WithheldBy.NotBeforeTheClockCount);
        Assert.Equal(0, result.WithheldBy.ClockSetBackCount);
    }

    [Fact]
    public async Task A_wall_clock_within_the_allowance_offers_as_before()
    {
        // Half a millisecond behind after one second, inside a thousandth of it.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        times.Reads($@"{Folder}\new.msi", Late, Late, Late);
        var clock = new SteppingClock(Now, TimeSpan.FromTicks(9_995_000), TimeSpan.FromSeconds(1));

        var result = await Scan(new[] { $@"{Folder}\old.msi", $@"{Folder}\new.msi" }, times, clock: clock);

        Assert.Equal($@"{Folder}\old.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal(0, result.WithheldBy.ClockSetBackCount);
    }

    [Fact]
    public async Task A_signal_set_keeps_its_own_arm_whatever_the_clock_did()
    {
        // No time is read where a signal was set, so nothing is left for the clock to keep.
        var times = new ScriptedFileTimes();
        var clock = new SteppingClock(Now, TimeSpan.FromSeconds(-8), TimeSpan.FromSeconds(2));

        var result = await Scan(new[] { $@"{Folder}\a.msi" }, times, clock: clock,
            activity: new ScriptedInstallerActivity(PendingRebootResult.Block(PendingRebootReason.MsiExecuteMutexHeld)));

        Assert.Equal(1, result.WithheldBy.ScanSignalCount);
        Assert.Equal(0, result.WithheldBy.ClockSetBackCount);
    }

    [Fact]
    public async Task A_scan_cancelled_before_its_signal_read_ends_as_a_cancel_and_reads_nothing()
    {
        var times = new ScriptedFileTimes();
        var activity = new ScriptedInstallerActivity(PendingRebootResult.Clean);
        using var cancelled = new CancellationTokenSource();
        cancelled.Cancel();
        var files = new[] { $@"{Folder}\a.msi" };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            new FileSystemScanService(
                QueryReturning(Array.Empty<RegisteredPackage>()), FolderHolding(files), null,
                files, null, null, null, times, new FixedClock(Now), activity)
                .ScanAsync(cancellationToken: cancelled.Token));

        Assert.Empty(activity.ClockReadsAtEachCheck);
        Assert.Empty(times.Asked);
    }

    // ---- What a scan with no reader does, and what production wires ----

    [Fact]
    public async Task A_scan_built_without_a_times_reader_runs_no_age_check()
    {
        // THIS TEST'S ONLY JOB IS TO FAIL IF THE DEFAULT EVER STOPS BEING NULL. The
        // suite's other scan tests omit the reader and assert offers of files that
        // have no times at all.
        var result = await new FileSystemScanService(
            QueryReturning(Array.Empty<RegisteredPackage>()), FolderHolding($@"{Folder}\a.msi"), null,
            new[] { $@"{Folder}\a.msi" }, null, null)
            .ScanAsync();

        Assert.Single(result.RemovableFiles);
        Assert.Empty(result.WithheldFiles!);
    }

    [Fact]
    public void The_scan_the_hosts_build_runs_the_age_check_reads_the_signals_and_puts_back_what_a_killed_batch_left()
    {
        // Constructed by hand everywhere else in this file, where the default is no
        // reader. The container is what the hosts use.
        using var services = new ServiceCollection().AddInstallerCleanCore().BuildServiceProvider();

        var scan = Assert.IsType<FileSystemScanService>(services.GetRequiredService<IFileSystemScanService>());

        Assert.True(scan.ChecksAge);
        Assert.True(scan.ReadsInstallerActivity);
        Assert.True(scan.JudgesOnTheFileStampClock);
        Assert.True(scan.PutsBackWhatWasLeftInHand);
    }

    // ---- What a killed batch left goes back before the clock ----

    [Fact]
    public async Task What_a_killed_batch_left_is_put_back_before_the_wall_clock_or_the_clock_is_read()
    {
        // A rename moves a file's change time and the age check keeps a file changed at or
        // after the clock, so the put-back has to be over before either reading is taken.
        var clock = new FixedClock(Now);
        var putBack = new InHandRecoveryResult([$@"{Folder}\back.msi"], LeftNameTaken: 1, LeftForALaterScan: [LeftPath]);
        var recovery = new ScriptedRecovery(putBack, clock);
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\back.msi", Old, Old, Old);
        times.Reads($@"{Folder}\new.msi", Old, Old, Late);

        var result = await Scan(
            new[] { $@"{Folder}\back.msi", $@"{Folder}\new.msi" }, times, clock: clock, recovery: recovery);

        Assert.Equal([(0, 0)], recovery.ClockAndPreciseReadsAtEachCall);
        Assert.Same(putBack, result.PutBack);
        // The scan went on to walk and judge as it always does, with the same reader
        // keeping the file changed after the clock.
        Assert.Equal($@"{Folder}\back.msi", Assert.Single(result.RemovableFiles).FullPath);
        Assert.Equal($@"{Folder}\new.msi", Assert.Single(result.WithheldFiles!).FullPath);
    }

    [Fact]
    public async Task What_was_put_back_is_reported_to_the_host_before_any_other_progress()
    {
        var putBack = new InHandRecoveryResult([$@"{Folder}\back.msi"]);
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\back.msi", Old, Old, Old);
        var progress = new RecordedProgress();

        await Scan(new[] { $@"{Folder}\back.msi" }, times,
            recovery: new ScriptedRecovery(putBack, new FixedClock(Now)), progress: progress);

        Assert.Same(putBack, progress.Updates[0].PutBack);
        Assert.False(progress.Updates[0].IsMilestone);
        Assert.Equal(string.Empty, progress.Updates[0].Message);
        Assert.Single(progress.Updates, u => u.PutBack is not null);
        Assert.True(progress.Updates.Count > 1);
    }

    [Fact]
    public async Task A_put_back_waiting_for_its_turn_is_reported_as_a_wait_with_no_stop_and_then_as_ended()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var progress = new RecordedProgress();

        await Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(InHandRecoveryResult.None, new FixedClock(Now)) { Waits = true },
            progress: progress);

        var waits = progress.Updates.Where(u => u.IsPutBackWait).ToList();
        Assert.Equal(2, waits.Count);
        Assert.Same(waits[0], progress.Updates[0]);
        Assert.Same(waits[1], progress.Updates[1]);
        Assert.All(waits, u => Assert.True(u.IsWait));
        Assert.All(waits, u => Assert.False(u.IsMilestone));
        Assert.All(waits, u => Assert.Null(u.Wait));
        Assert.Equal(InstallerClean.Resources.Strings.Status_WaitingForAPutBack, waits[0].Message);
        Assert.Equal(string.Empty, waits[1].Message);
    }

    [Fact]
    public async Task A_scan_whose_put_back_never_waited_reports_no_wait()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var progress = new RecordedProgress();

        await Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(InHandRecoveryResult.None, new FixedClock(Now)), progress: progress);

        Assert.DoesNotContain(progress.Updates, u => u.IsPutBackWait);
    }

    [Fact]
    public async Task A_scan_whose_put_back_s_wait_for_its_turn_ran_out_says_so_to_the_host_and_goes_on()
    {
        var noTurn = InHandRecoveryResult.None with { NoTurn = true };
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var progress = new RecordedProgress();

        var result = await Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(noTurn, new FixedClock(Now)), progress: progress);

        Assert.Same(noTurn, Assert.Single(progress.Updates, u => u.PutBack is not null).PutBack);
        Assert.NotNull(result);
    }

    /// <summary>
    /// Scans with a put-back that is cancelled part way having done <paramref name="soFar"/>,
    /// under a token already cancelled, as the real put-back is cancelled only then, and
    /// answers the exception the scan ends in.
    /// </summary>
    private static async Task<Exception> ScanWithACancelledPutBack(
        InHandRecoveryResult soFar, IProgress<ScanProgressUpdate> progress, InHandRecoveryCancelledException thrown)
    {
        using var cancel = new CancellationTokenSource();
        cancel.Cancel();
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);

        return await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(InHandRecoveryResult.None, new FixedClock(Now)) { Throws = thrown },
            progress: progress, cancellationToken: cancel.Token));
    }

    [Fact]
    public async Task A_put_back_cancelled_part_way_reports_what_it_put_back_before_the_cancel_goes_on()
    {
        var soFar = new InHandRecoveryResult([$@"{Folder}\back.msi"]);
        var thrown = new InHandRecoveryCancelledException(soFar);
        var progress = new RecordedProgress();

        var ended = await ScanWithACancelledPutBack(soFar, progress, thrown);

        Assert.Same(thrown, ended);
        Assert.Same(soFar, Assert.Single(progress.Updates).PutBack);
    }

    [Fact]
    public async Task A_put_back_cancelled_part_way_that_only_left_files_reports_them()
    {
        var soFar = new InHandRecoveryResult([], LeftRefused: 1,
            LeftForALaterScan: [$@"{Folder}\InstallerClean-temp\0123456789abcdef0123456789abcdef\a.msi"]);
        var thrown = new InHandRecoveryCancelledException(soFar);
        var progress = new RecordedProgress();

        var ended = await ScanWithACancelledPutBack(soFar, progress, thrown);

        Assert.Same(thrown, ended);
        Assert.Same(soFar, Assert.Single(progress.Updates).PutBack);
    }

    [Fact]
    public async Task A_put_back_cancelled_before_it_put_anything_back_reports_nothing()
    {
        var thrown = new InHandRecoveryCancelledException(InHandRecoveryResult.None);
        var progress = new RecordedProgress();

        var ended = await ScanWithACancelledPutBack(InHandRecoveryResult.None, progress, thrown);

        Assert.Same(thrown, ended);
        Assert.Empty(progress.Updates);
    }

    [Fact]
    public async Task A_put_back_cancelled_once_it_had_listed_the_folder_is_reported_though_it_has_nothing_to_say()
    {
        // It may have found a file gone that an earlier scan named as left.
        var soFar = new InHandRecoveryResult([]) { Unreached = [] };
        var thrown = new InHandRecoveryCancelledException(soFar);
        var progress = new RecordedProgress();

        var ended = await ScanWithACancelledPutBack(soFar, progress, thrown);

        Assert.Same(thrown, ended);
        Assert.Same(soFar, Assert.Single(progress.Updates).PutBack);
    }

    [Fact]
    public async Task A_host_that_throws_as_it_is_told_of_a_cancelled_put_back_leaves_the_cancel_as_it_came()
    {
        using var crashLog = TestCrashLog.OwnFolder();
        var soFar = new InHandRecoveryResult([$@"{Folder}\back.msi"]);
        var thrown = new InHandRecoveryCancelledException(soFar);

        var ended = await ScanWithACancelledPutBack(soFar, new ThrowingProgress(), thrown);

        Assert.Same(thrown, ended);
    }

    private sealed class ThrowingProgress : IProgress<ScanProgressUpdate>
    {
        public void Report(ScanProgressUpdate value) => throw new IOException("The pipe is being closed.");
    }

    [Fact]
    public async Task The_scan_waits_after_a_put_back_and_only_then_reads_its_clock()
    {
        var clock = new FixedClock(Now);
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\back.msi", Old, Old, Old);
        var progress = new RecordedProgress();
        var pauses = new List<(TimeSpan Length, int ClockReads, int Reported)>();
        var before = InHandPause.ForTests;
        InHandPause.ForTests = (length, _) =>
        {
            pauses.Add((length, clock.Reads + clock.PreciseReadsBeforeTheFirstRead, progress.Updates.Count));
            return Task.CompletedTask;
        };
        try
        {
            await Scan(new[] { $@"{Folder}\back.msi" }, times, clock: clock,
                recovery: new ScriptedRecovery(new InHandRecoveryResult([$@"{Folder}\back.msi"]), clock),
                progress: progress);
        }
        finally
        {
            InHandPause.ForTests = before;
        }

        // One wait, of the whole pause, made before either reading of the clock and
        // after the host was told what went back, so a cancel of the wait loses nothing.
        var pause = Assert.Single(pauses);
        Assert.InRange(pause.Length, TimeSpan.FromMilliseconds(40), InHandPause.AfterAPutBack);
        Assert.Equal(0, pause.ClockReads);
        Assert.Equal(1, pause.Reported);
    }

    [Fact]
    public async Task A_cancel_of_that_wait_ends_the_scan_with_the_host_already_told()
    {
        var times = new ScriptedFileTimes();
        var progress = new RecordedProgress();
        var before = InHandPause.ForTests;
        InHandPause.ForTests = (_, _) => Task.FromCanceled(new CancellationToken(canceled: true));
        try
        {
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
                Scan(new[] { $@"{Folder}\back.msi" }, times,
                    recovery: new ScriptedRecovery(new InHandRecoveryResult([$@"{Folder}\back.msi"]), new FixedClock(Now)),
                    progress: progress));
        }
        finally
        {
            InHandPause.ForTests = before;
        }

        Assert.NotNull(Assert.Single(progress.Updates).PutBack);
    }

    [Fact]
    public async Task A_scan_that_put_nothing_back_waits_for_nothing()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var waited = 0;
        var before = InHandPause.ForTests;
        InHandPause.ForTests = (_, _) =>
        {
            waited++;
            return Task.CompletedTask;
        };
        try
        {
            await Scan(new[] { $@"{Folder}\old.msi" }, times,
                recovery: new ScriptedRecovery(
                    new InHandRecoveryResult([], LeftNameTaken: 1, LeftForALaterScan: [LeftPath]), new FixedClock(Now)));
        }
        finally
        {
            InHandPause.ForTests = before;
        }

        Assert.Equal(0, waited);
    }

    [Fact]
    public async Task A_scan_that_left_files_and_put_none_back_reports_them_first()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var progress = new RecordedProgress();
        var left = new InHandRecoveryResult([], LeftRefused: 1, LeftForALaterScan: [LeftPath]);

        var result = await Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(left, new FixedClock(Now)), progress: progress);

        Assert.Same(left, progress.Updates[0].PutBack);
        Assert.Single(progress.Updates, u => u.PutBack is not null);
        Assert.Same(left, result.PutBack);
    }

    [Fact]
    public async Task A_scan_whose_recovery_named_no_file_tells_its_host_it_ran_with_nothing_to_say_whatever_it_counted()
    {
        // The app's own empty probe file, refused, is counted and named nowhere.
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var progress = new RecordedProgress();

        var result = await Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(new InHandRecoveryResult([], LeftRefused: 1), new FixedClock(Now)),
            progress: progress);

        var reported = Assert.Single(progress.Updates, u => u.PutBack is not null).PutBack!;
        Assert.False(reported.SaysAnything);
        Assert.Empty(InstallerClean.Helpers.PutBackReport.CommandLines(reported));
        Assert.Equal(1, result.PutBack.LeftRefused);
    }

    [Fact]
    public async Task A_scan_whose_put_back_found_nothing_tells_its_host_so_before_anything_else()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);
        var progress = new RecordedProgress();

        await Scan(new[] { $@"{Folder}\old.msi" }, times,
            recovery: new ScriptedRecovery(InHandRecoveryResult.None, new FixedClock(Now)), progress: progress);

        Assert.Same(InHandRecoveryResult.None, progress.Updates[0].PutBack);
    }

    [Fact]
    public async Task A_scan_built_without_a_recovery_reports_nothing_put_back()
    {
        var times = new ScriptedFileTimes();
        times.Reads($@"{Folder}\old.msi", Old, Old, Old);

        var result = await Scan(new[] { $@"{Folder}\old.msi" }, times);

        Assert.Same(InHandRecoveryResult.None, result.PutBack);
    }

    [Fact]
    public async Task A_cancel_during_the_put_back_ends_the_scan_before_anything_is_read()
    {
        var clock = new FixedClock(Now);
        var recovery = new ScriptedRecovery(InHandRecoveryResult.None, clock) { Throws = new OperationCanceledException() };

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            Scan(new[] { $@"{Folder}\old.msi" }, new ScriptedFileTimes(), clock: clock, recovery: recovery));

        Assert.Equal(0, clock.Reads);
    }

    // ---- Helpers ----

    private static IInstallerQueryService QueryReturning(IReadOnlyList<RegisteredPackage> registered)
    {
        var query = Substitute.For<IInstallerQueryService>();
        query.GetRegisteredPackagesAsync(
                Arg.Any<IProgress<ScanProgressUpdate>?>(), Arg.Any<CancellationToken>())
            .Returns(new InstallerQueryResult(registered));
        return query;
    }

    private static MockFileSystem FolderHolding(params string[] paths)
    {
        var fs = new MockFileSystem();
        fs.AddDirectory(Folder);
        foreach (var path in paths) fs.AddFile(path, new MockFileData(new byte[100]));
        return fs;
    }

    private static Task<ScanResult> Scan(
        IEnumerable<string> walked,
        IFileTimesReader times,
        IReadOnlyList<RegisteredPackage>? registered = null,
        TimeProvider? clock = null,
        IPendingRebootService? activity = null,
        IInHandRecovery? recovery = null,
        IProgress<ScanProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var files = walked.ToArray();
        var fs = FolderHolding(files.Concat(
            (registered ?? Array.Empty<RegisteredPackage>()).Select(p => p.LocalPackagePath)).ToArray());

        return new FileSystemScanService(
            QueryReturning(registered ?? Array.Empty<RegisteredPackage>()), fs, null,
            files, null, null, null,
            times, clock ?? new FixedClock(Now), activity, recovery)
            .ScanAsync(progress, cancellationToken);
    }

    /// <summary>The scan's progress updates in the order it reported them, each taken as it is reported.</summary>
    private sealed class RecordedProgress : IProgress<ScanProgressUpdate>
    {
        public List<ScanProgressUpdate> Updates { get; } = new();

        public void Report(ScanProgressUpdate value) => Updates.Add(value);
    }
}

/// <summary>
/// A scripted putting-back of what a killed batch left, which records how many times the
/// scan's clock and its precise time had been read at each call.
/// </summary>
internal sealed class ScriptedRecovery(InHandRecoveryResult result, FixedClock clock) : IInHandRecovery
{
    public List<(int Clock, int Precise)> ClockAndPreciseReadsAtEachCall { get; } = new();

    /// <summary>The folder each call was asked about.</summary>
    public List<string> Folders { get; } = new();

    /// <summary>Where set, what each call throws.</summary>
    public Exception? Throws { get; init; }

    /// <summary>Where set, each call tells its caller that it is waiting and then that it has stopped.</summary>
    public bool Waits { get; init; }

    public Task<InHandRecoveryResult> RecoverAsync(
        string installerFolder, CancellationToken cancellationToken, Action<bool>? waiting = null)
    {
        if (Waits)
        {
            waiting?.Invoke(true);
            waiting?.Invoke(false);
        }

        ClockAndPreciseReadsAtEachCall.Add((clock.Reads, clock.PreciseReadsBeforeTheFirstRead));
        Folders.Add(installerFolder);
        return Throws is null ? Task.FromResult(result) : Task.FromException<InHandRecoveryResult>(Throws);
    }
}

/// <summary>
/// A scripted read of Windows Installer's in-progress signals, which counts how many times
/// the scan's clock had been read at each check where it is given that clock.
/// </summary>
internal sealed class ScriptedInstallerActivity(PendingRebootResult result, FixedClock? clock = null)
    : IPendingRebootService
{
    public List<int> ClockReadsAtEachCheck { get; } = new();

    public PendingRebootResult Check()
    {
        ClockReadsAtEachCheck.Add(clock?.Reads ?? -1);
        return result;
    }

    /// <summary>The same scripted answer, for a caller that asks whether Windows Installer is busy.</summary>
    public PendingRebootResult CheckBusy() => result;
}

/// <summary>
/// A scripted <see cref="IFileTimesReader"/>.
///
/// AN UNSCRIPTED PATH THROWS. A read with old times is the answer that lets a file
/// through, so a fake handing one back by default would let a test assert an offer
/// the fixture produced.
///
/// THE JOURNAL ANSWERS NULL UNTIL A TEST SCRIPTS IT, which judges every file on its times
/// alone. Once scripted, it answers the readings in order, and a read past the last throws.
///
/// A READ OF THE JOURNAL'S RECORDS THROWS UNTIL A TEST SCRIPTS IT, for the reason an unscripted
/// path does: a fake answering with no records would decide the verdict for the test. Scripted,
/// it answers every read with the records given for each file, or null for records that did
/// not read.
/// </summary>
internal sealed class ScriptedFileTimes(FixedClock? clock = null) : IFileTimesReader
{
    private Queue<ChangeJournalReading?>? _journals;
    private Dictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? _records;
    private bool _recordsScripted;
    private readonly Dictionary<string, ulong> _referenceByPath = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Each read of the journal's records: the folder, the reading and the references asked for.</summary>
    public List<(string Folder, ChangeJournalReading Reading, IReadOnlyList<ulong> References)> RecordsAsked { get; } = new();

    /// <summary>The file reference number <see cref="ReadsWithRecord"/> gave the file at <paramref name="path"/>.</summary>
    public ulong ReferenceOf(string path) => _referenceByPath[path];

    /// <summary>Every read of the journal's records answers that they did not read.</summary>
    public void RecordsDoNotRead()
    {
        _recordsScripted = true;
        _records = null;
    }

    /// <summary>
    /// Every read of the journal's records answers <paramref name="records"/> for the file at
    /// <paramref name="path"/>, each written since Windows last started, as well as whatever was
    /// scripted for other files.
    /// </summary>
    public void RecordsOf(string path, params (long Usn, uint Reason)[] records)
    {
        _recordsScripted = true;
        _records ??= new Dictionary<ulong, IReadOnlyList<ChangeJournalRecord>>();
        _records[ReferenceOf(path)] =
            records.Select(r => new ChangeJournalRecord(r.Usn, r.Reason, WrittenSinceStart: true)).ToList();
    }

    /// <summary>
    /// Every read of the journal's records from the <paramref name="call"/>th on, counting from 1,
    /// answers that they did not read; the reads before it answer as scripted.
    /// </summary>
    public void RecordsDoNotReadFrom(int call) => _recordsFailFrom = call;

    private int _recordsFailFrom = int.MaxValue;

    public IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? ReadRecords(
        string path, ChangeJournalReading reading, IReadOnlyCollection<ulong> fileReferences,
        CancellationToken cancellationToken)
    {
        RecordsAsked.Add((path, reading, fileReferences.ToList()));
        if (!_recordsScripted)
            throw new InvalidOperationException("the fake times reader's journal records were read, which no test scripted");
        if (_records is null || RecordsAsked.Count >= _recordsFailFrom) return null;
        return fileReferences.Where(_records.ContainsKey).ToDictionary(reference => reference, reference => _records[reference]);
    }

    private readonly Dictionary<string, long?> _closeRecordByPath = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Each close record asked for: the path and the place it was asked against.</summary>
    public List<(string Path, FileJournalPosition Expected)> CloseRecordsAsked { get; } = new();

    /// <summary>
    /// A close record asked for the file at <paramref name="path"/> answers <paramref name="usn"/>,
    /// null for a call that failed. A close record asked for a path no test scripted throws, for
    /// the reason an unscripted read of the records does.
    /// </summary>
    public void ClosesWith(string path, long? usn) => _closeRecordByPath[path] = usn;

    public long? WriteCloseRecord(string path, FileJournalPosition expected)
    {
        CloseRecordsAsked.Add((path, expected));
        if (!_closeRecordByPath.TryGetValue(path, out var usn))
            throw new InvalidOperationException("the fake times reader wrote a close record for " + path + ", which no test scripted");
        return usn;
    }

    /// <summary>
    /// How many times the clock's own time and its precise time had been read at each journal
    /// read.
    /// </summary>
    public List<(int Reads, int PreciseReads)> ClockReadsAtEachJournalRead { get; } = new();

    /// <summary>The paths the journal was read for, in order.</summary>
    public List<string> JournalAsked { get; } = new();

    /// <summary>The journal answers <paramref name="readings"/>, one per read, in order.</summary>
    public void JournalReads(params ChangeJournalReading?[] readings) =>
        _journals = new Queue<ChangeJournalReading?>(readings);

    /// <summary>
    /// The read answers the times given and the file's place in a journal, under a file
    /// reference number of its own (<see cref="ReferenceOf"/>).
    /// </summary>
    public void ReadsWithRecord(string path, DateTime creation, DateTime lastWrite, DateTime change, ulong journal, long usn)
    {
        if (!_referenceByPath.TryGetValue(path, out var reference))
            _referenceByPath[path] = reference = 0x0001_0000_0000_0000UL + (ulong)_referenceByPath.Count + 1;
        _byPath[path] = (FileTimesRead.Read, new FileTimes(creation, lastWrite, change, new FileJournalPosition(journal, usn, reference)));
    }

    public ChangeJournalReading? ReadJournal(string path)
    {
        JournalAsked.Add(path);
        if (clock is not null) ClockReadsAtEachJournalRead.Add((clock.Reads, clock.PreciseReads));
        if (_journals is null) return null;
        if (_journals.Count == 0)
            throw new InvalidOperationException("the fake times reader's journal was read more often than the test scripted");
        return _journals.Dequeue();
    }

    private readonly Dictionary<string, (FileTimesRead Outcome, FileTimes Times)> _byPath =
        new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Every path this reader was asked about, in order.</summary>
    public List<string> Asked { get; } = new();

    public void Reads(string path, DateTime creation, DateTime lastWrite, DateTime change) =>
        _byPath[path] = (FileTimesRead.Read, new FileTimes(creation, lastWrite, change));

    /// <summary>
    /// The read answers <paramref name="outcome"/>. The times it carries are old, so
    /// a caller that read them without checking the outcome would offer the file.
    /// </summary>
    public void Answers(string path, FileTimesRead outcome)
    {
        var old = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        _byPath[path] = (outcome, new FileTimes(old, old, old));
    }

    public FileTimesRead ReadOutcome(string path, out FileTimes times)
    {
        Asked.Add(path);
        if (!_byPath.TryGetValue(path, out var scripted))
            throw new InvalidOperationException(
                $"the fake times reader was asked about {path}, which no test scripted");
        times = scripted.Times;
        return scripted.Outcome;
    }
}

/// <summary>
/// A clock that always reads one instant and counts how often its own time was read. Its
/// precise time is the same instant, read without being counted, and its monotonic
/// timestamp stands still too, so the age check reads its wall clock as keeping pace
/// (<see cref="CachedFileAge.ClockWentBack(TimeProvider, WallClockReading)"/>) however
/// long a test runs.
/// </summary>
internal sealed class FixedClock(DateTimeOffset now) : TimeProvider, IPreciseWallClock
{
    public int Reads { get; private set; }

    /// <summary>How many times the precise time was read before the clock's own time first was.</summary>
    public int PreciseReadsBeforeTheFirstRead { get; private set; }

    /// <summary>How many times the precise time was read.</summary>
    public int PreciseReads { get; private set; }

    public override DateTimeOffset GetUtcNow()
    {
        Reads++;
        return now;
    }

    public DateTimeOffset GetPreciseUtcNow()
    {
        PreciseReads++;
        if (Reads == 0) PreciseReadsBeforeTheFirstRead++;
        return now;
    }

    public override long GetTimestamp() => 0;
}

/// <summary>
/// A clock whose own time and whose precise time each read <paramref name="start"/> the
/// first time and <paramref name="start"/> plus <paramref name="wallAdvance"/> every time
/// after, and whose monotonic timestamp reads nought until the precise time has been read
/// twice and <paramref name="elapsed"/> from then on: a scan's clock and its wall-clock
/// reading, and then the same clock as the age check finds it once the times are read.
/// </summary>
internal sealed class SteppingClock(DateTimeOffset start, TimeSpan wallAdvance, TimeSpan elapsed)
    : TimeProvider, IPreciseWallClock
{
    private int _preciseReads;

    public int Reads { get; private set; }

    public override long TimestampFrequency => TimeSpan.TicksPerSecond;

    public override long GetTimestamp() => _preciseReads < 2 ? 0 : elapsed.Ticks;

    public override DateTimeOffset GetUtcNow() => Reads++ == 0 ? start : start + wallAdvance;

    public DateTimeOffset GetPreciseUtcNow() => _preciseReads++ == 0 ? start : start + wallAdvance;
}
