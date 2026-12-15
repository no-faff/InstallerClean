using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The rule that decides whether a cached file was last created, written and changed
/// before the scan's clock, which a file the folder walk found must have been before the
/// scan offers it.
///
/// EVERY FIXTURE STATES ITS TIMES AGAINST ONE CLOCK, so each test varies one time and
/// the reader can see which one moved the answer.
/// </summary>
public class CachedFileAgeTests
{
    private static readonly DateTimeOffset Clock =
        new(2030, 6, 15, 12, 0, 0, TimeSpan.Zero);

    private static readonly DateTime TwoDaysBefore = Clock.UtcDateTime.AddDays(-2);

    private static FileTimes AllAt(DateTime at) => new(at, at, at);

    private static bool IsBeforeTheClock(FileTimesRead outcome, FileTimes times, DateTimeOffset clock) =>
        CachedFileAge.Judge(outcome, times, clock) == CachedFileAgeVerdict.BeforeTheClock;

    private const ulong JournalAtTheClock = 0x01d8a67509cb6ac2;
    private static readonly ChangeJournalReading ReadingAtTheClock = new(JournalAtTheClock, NextUsn: 5_000);

    // ---- What lets a file through ----

    [Fact]
    public void A_file_whose_three_times_are_two_days_before_the_clock_is_before_it()
    {
        Assert.True(IsBeforeTheClock(FileTimesRead.Read, AllAt(TwoDaysBefore), Clock));
    }

    [Fact]
    public void A_file_whose_latest_time_is_a_tick_before_the_clock_is_before_it()
    {
        // Nothing about the file's age is asked beyond that: a tick before the clock is
        // as good as a year.
        Assert.True(IsBeforeTheClock(
            FileTimesRead.Read, AllAt(Clock.UtcDateTime - TimeSpan.FromTicks(1)), Clock));
        Assert.True(IsBeforeTheClock(
            FileTimesRead.Read, AllAt(Clock.UtcDateTime.AddMinutes(-1)), Clock));
    }

    // ---- What keeps a file back ----

    [Fact]
    public void A_file_whose_latest_time_is_the_clock_is_not()
    {
        Assert.False(IsBeforeTheClock(FileTimesRead.Read, AllAt(Clock.UtcDateTime), Clock));
    }

    [Fact]
    public void A_late_change_time_keeps_a_file_whose_creation_and_last_write_are_old()
    {
        // A copy given its source's creation and last-write times, whose change
        // time is its own.
        var times = new FileTimes(
            CreationUtc: TwoDaysBefore.AddYears(-5),
            LastWriteUtc: TwoDaysBefore.AddYears(-5),
            ChangeUtc: Clock.UtcDateTime.AddSeconds(5));

        Assert.False(IsBeforeTheClock(FileTimesRead.Read, times, Clock));
    }

    [Fact]
    public void A_late_creation_time_keeps_a_file_whose_last_write_and_change_are_old()
    {
        // A copy given its source's last-write and change times, whose creation time
        // is its own.
        var times = new FileTimes(
            CreationUtc: Clock.UtcDateTime.AddSeconds(5),
            LastWriteUtc: TwoDaysBefore.AddYears(-5),
            ChangeUtc: TwoDaysBefore.AddYears(-5));

        Assert.False(IsBeforeTheClock(FileTimesRead.Read, times, Clock));
    }

    [Fact]
    public void A_late_last_write_keeps_a_file_whose_creation_and_change_are_old()
    {
        var times = new FileTimes(
            CreationUtc: TwoDaysBefore,
            LastWriteUtc: Clock.UtcDateTime.AddSeconds(5),
            ChangeUtc: TwoDaysBefore);

        Assert.False(IsBeforeTheClock(FileTimesRead.Read, times, Clock));
    }

    [Fact]
    public void A_time_later_than_the_scan_clock_keeps_the_file()
    {
        Assert.False(IsBeforeTheClock(
            FileTimesRead.Read, AllAt(Clock.UtcDateTime.AddDays(3)), Clock));
    }

    [Fact]
    public void Every_answer_but_a_read_keeps_the_file_whatever_times_it_carries()
    {
        // Walked over the whole enum with times that would pass, so the rule has to
        // be refusing on the outcome and not on the times. A member added later
        // keeps the file by default, and this is where that is held.
        var permitting = Enum.GetValues<FileTimesRead>()
            .Where(o => IsBeforeTheClock(o, AllAt(TwoDaysBefore), Clock))
            .ToArray();

        Assert.Equal(new[] { FileTimesRead.Read }, permitting);
    }

    // ---- Which of the two keeping verdicts ----

    [Fact]
    public void A_latest_time_the_ahead_limit_after_the_clock_is_not_before_it()
    {
        // A copy written just before the clock was set back reads as ahead of it. A day
        // ahead is still a time the scan can place.
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, CachedFileAge.Judge(
            FileTimesRead.Read, AllAt(Clock.UtcDateTime + CachedFileAge.AheadLimit), Clock));
    }

    [Fact]
    public void A_latest_time_more_than_the_ahead_limit_after_the_clock_is_not_established()
    {
        Assert.Equal(CachedFileAgeVerdict.Unestablished, CachedFileAge.Judge(
            FileTimesRead.Read,
            AllAt(Clock.UtcDateTime + CachedFileAge.AheadLimit + TimeSpan.FromTicks(1)),
            Clock));
    }

    [Fact]
    public void A_latest_time_at_the_clock_is_not_before_it_and_a_tick_earlier_is()
    {
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, CachedFileAge.Judge(
            FileTimesRead.Read, AllAt(Clock.UtcDateTime), Clock));
        Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, CachedFileAge.Judge(
            FileTimesRead.Read, AllAt(Clock.UtcDateTime - TimeSpan.FromTicks(1)), Clock));
    }

    [Fact]
    public void Every_answer_but_a_read_is_times_not_established()
    {
        // Times that would read as not before the clock, so the verdict has to come from
        // the outcome.
        var notEstablished = Enum.GetValues<FileTimesRead>()
            .Where(o => CachedFileAge.Judge(o, AllAt(Clock.UtcDateTime.AddSeconds(5)), Clock)
                == CachedFileAgeVerdict.Unestablished)
            .ToArray();

        Assert.Equal(Enum.GetValues<FileTimesRead>().Where(o => o != FileTimesRead.Read), notEstablished);
    }

    // ---- Which time is read ----

    [Fact]
    public void The_latest_of_the_three_is_the_one_read()
    {
        var early = TwoDaysBefore.AddDays(-10);
        var mid = TwoDaysBefore.AddDays(-5);
        var late = TwoDaysBefore;

        Assert.Equal(late, CachedFileAge.Latest(new FileTimes(late, early, mid)));
        Assert.Equal(late, CachedFileAge.Latest(new FileTimes(early, late, mid)));
        Assert.Equal(late, CachedFileAge.Latest(new FileTimes(mid, early, late)));
    }

    [Fact]
    public void The_ahead_limit_is_one_day()
    {
        Assert.Equal(TimeSpan.FromDays(1), CachedFileAge.AheadLimit);
    }

    // ---- Whether the wall clock went back while the times were read ----

    [Fact]
    public void A_wall_clock_that_kept_pace_did_not_go_back()
    {
        var clock = new SteppingClock(Clock, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));

        Assert.False(ClockWentBack(clock));
    }

    [Fact]
    public void A_wall_clock_that_ran_ahead_did_not_go_back()
    {
        var clock = new SteppingClock(Clock, TimeSpan.FromHours(1), TimeSpan.FromSeconds(2));

        Assert.False(ClockWentBack(clock));
    }

    [Fact]
    public void A_wall_clock_set_back_before_any_time_passed_went_back()
    {
        var clock = new SteppingClock(Clock, TimeSpan.FromSeconds(-1), TimeSpan.Zero);

        Assert.True(ClockWentBack(clock));
    }

    [Theory]
    // One second: a thousandth of it is one millisecond.
    [InlineData(1, 10_000, false)]
    [InlineData(1, 10_001, true)]
    // Ten seconds: a thousandth of it is ten milliseconds.
    [InlineData(10, 100_000, false)]
    [InlineData(10, 100_001, true)]
    // A hundred seconds: a thousandth of it is the tenth of a second the limit allows.
    [InlineData(100, 1_000_000, false)]
    [InlineData(100, 1_000_001, true)]
    // Five minutes, as a scan waiting on a slow share runs: a thousandth of it is three
    // tenths of a second, and the limit holds it to one.
    [InlineData(300, 1_000_000, false)]
    [InlineData(300, 1_000_001, true)]
    [InlineData(300, 3_000_000, true)]
    // An hour, as a scan across a sleep runs.
    [InlineData(3_600, 1_000_000, false)]
    [InlineData(3_600, 1_000_001, true)]
    public void The_wall_clock_may_fall_behind_by_a_thousandth_of_the_time_that_passed_up_to_a_tenth_of_a_second(
        int seconds, long behindTicks, bool wentBack)
    {
        var elapsed = TimeSpan.FromSeconds(seconds);
        var clock = new SteppingClock(Clock, elapsed - TimeSpan.FromTicks(behindTicks), elapsed);

        Assert.Equal(wentBack, ClockWentBack(clock));
    }

    // Forty milliseconds: a thousandth of it is four hundred ticks, a fraction of a
    // millisecond, which the allowance keeps.
    [Theory]
    [InlineData(400, false)]
    [InlineData(401, true)]
    public void In_a_short_pass_the_allowance_is_kept_to_the_tick(long behindTicks, bool wentBack)
    {
        var elapsed = TimeSpan.FromMilliseconds(40);
        var clock = new SteppingClock(Clock, elapsed - TimeSpan.FromTicks(behindTicks), elapsed);

        Assert.Equal(wentBack, ClockWentBack(clock));
    }

    [Fact]
    public void The_allowance_is_a_thousandth_of_the_time_that_passed()
    {
        Assert.Equal(0.001, CachedFileAge.SlowRateAllowance);
    }

    [Fact]
    public void The_most_the_wall_clock_may_fall_behind_is_a_tenth_of_a_second()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(100), CachedFileAge.FallBehindLimit);
    }

    [Fact]
    public void A_step_back_is_measured_against_the_most_time_the_two_readings_allow()
    {
        // The first reading took fifty milliseconds, so the wall clock was read somewhere in
        // them. Ten milliseconds behind over the whole second is beyond a thousandth of it,
        // though the wall clock is ahead of the least time that can have passed between the
        // two, and of the time halfway through the first reading.
        var clock = new SteppingClock(Clock, TimeSpan.Zero, TimeSpan.Zero);
        var atStart = new WallClockReading(0, Clock, TimeSpan.FromMilliseconds(50).Ticks, 1);
        var atEnd = new WallClockReading(
            TimeSpan.FromSeconds(1).Ticks, Clock + TimeSpan.FromMilliseconds(990), TimeSpan.FromSeconds(1).Ticks, 1);

        Assert.True(CachedFileAge.ClockWentBack(clock, atStart, atEnd));
    }

    // ---- Reading the wall clock ----

    [Fact]
    public void A_wall_clock_reading_takes_the_precise_time_between_two_timestamps()
    {
        var clock = new ScriptedTimestamps(Clock, Clock.AddSeconds(-30), 5, 6);

        var reading = CachedFileAge.ReadWallClock(clock);

        Assert.Equal(new WallClockReading(5, Clock.AddSeconds(-30), 6, 1), reading);
    }

    [Fact]
    public void A_clock_with_no_precise_time_gives_its_own()
    {
        var clock = new FixedTimestampsOnly(Clock);

        Assert.Equal(Clock, CachedFileAge.ReadWallClock(clock).Wall);
    }

    [Fact]
    public void A_reading_that_took_too_long_is_taken_again()
    {
        // The first reading was interrupted for a millisecond; the second took none.
        var wide = TimeSpan.FromMilliseconds(1).Ticks;
        var clock = new ScriptedTimestamps(Clock, Clock, 0, wide, wide + 10, wide + 10);

        var reading = CachedFileAge.ReadWallClock(clock);

        Assert.Equal(2, reading.Tries);
        Assert.Equal(wide + 10, reading.TimestampBefore);
        Assert.Equal(TimeSpan.Zero, reading.Width(clock));
    }

    [Fact]
    public void A_reading_no_try_could_make_narrow_keeps_the_narrowest_of_every_try()
    {
        // Every reading took at least a millisecond; the fifth took the least.
        var timestamps = new List<long>();
        long at = 0;
        for (var i = 1; i <= CachedFileAge.WallClockTries; i++)
        {
            var width = TimeSpan.FromMilliseconds(i == 5 ? 1 : 2).Ticks;
            timestamps.Add(at);
            timestamps.Add(at + width);
            at += width + 1;
        }
        var clock = new ScriptedTimestamps(Clock, Clock, timestamps.ToArray());

        var reading = CachedFileAge.ReadWallClock(clock);

        Assert.Equal(CachedFileAge.WallClockTries, reading.Tries);
        Assert.Equal(TimeSpan.FromMilliseconds(1), reading.Width(clock));
        Assert.Equal(timestamps[8], reading.TimestampBefore);
    }

    [Fact]
    public void A_reading_is_kept_at_once_where_it_took_no_longer_than_twenty_microseconds()
    {
        Assert.Equal(200, CachedFileAge.NarrowReading.Ticks);
        Assert.Equal(16, CachedFileAge.WallClockTries);
    }

    /// <summary>
    /// <see cref="CachedFileAge.ClockWentBack(TimeProvider, WallClockReading)"/> asked as the
    /// scan asks it: the wall clock read first, then the question.
    /// </summary>
    private static bool ClockWentBack(TimeProvider clock) =>
        CachedFileAge.ClockWentBack(clock, CachedFileAge.ReadWallClock(clock));

    /// <summary>
    /// A clock whose own time is <paramref name="own"/>, whose precise time is
    /// <paramref name="precise"/>, and whose timestamps are <paramref name="timestamps"/> in
    /// turn, in ticks, the last repeating.
    /// </summary>
    private sealed class ScriptedTimestamps(DateTimeOffset own, DateTimeOffset precise, params long[] timestamps)
        : TimeProvider, IPreciseWallClock
    {
        private int _next;

        public override long TimestampFrequency => TimeSpan.TicksPerSecond;

        public override long GetTimestamp() => timestamps[Math.Min(_next++, timestamps.Length - 1)];

        public override DateTimeOffset GetUtcNow() => own;

        public DateTimeOffset GetPreciseUtcNow() => precise;
    }

    /// <summary>A clock with no precise time of its own and a timestamp that stands still.</summary>
    private sealed class FixedTimestampsOnly(DateTimeOffset now) : TimeProvider
    {
        public override long GetTimestamp() => 0;

        public override DateTimeOffset GetUtcNow() => now;
    }

    // ---- The change journal beside the times ----

    private const ulong TheFile = 0x0004_0000_0001_872e;

    private static FileTimes AllAtWithRecord(DateTime at, ulong journal, long usn) =>
        new(at, at, at, new FileJournalPosition(journal, usn, TheFile));

    private static IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>> RecordsOf(
        ulong file, params (long Usn, uint Reason)[] records) =>
        new Dictionary<ulong, IReadOnlyList<ChangeJournalRecord>>
        {
            [file] = records.Select(r => new ChangeJournalRecord(r.Usn, r.Reason, WrittenSinceStart: true)).ToList(),
        };

    private static readonly IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>> NoRecords =
        new Dictionary<ulong, IReadOnlyList<ChangeJournalRecord>>();

    private static CachedFileAgeVerdict JudgeWith(
        FileTimes times, IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? records,
        ChangeJournalReading? reading = null, FileTimesRead outcome = FileTimesRead.Read) =>
        CachedFileAge.Judge(outcome, times, Clock, reading ?? ReadingAtTheClock, records);

    /// <summary>Every record written since Windows last started.</summary>
    private static bool Changes(long usn, params (long Usn, uint Reason)[] records) =>
        CachedFileAge.ChangesContentsOrNameAfter(
            records.Select(r => new ChangeJournalRecord(r.Usn, r.Reason, WrittenSinceStart: true)).ToList(),
            ReadingAtTheClock.NextUsn, usn);

    private const uint Close = 0x80000000;
    private const uint DataOverwrite = 0x1;
    private const uint DataExtend = 0x2;
    private const uint FileCreate = 0x100;
    private const uint RenameOldName = 0x1000;
    private const uint RenameNewName = 0x2000;
    private const uint HardLinkChange = 0x10000;
    private const uint BasicInfoChange = 0x8000;

    [Theory]
    [InlineData(5_000)]
    [InlineData(5_001)]
    [InlineData(long.MaxValue)]
    public void A_file_with_a_record_at_or_after_the_journal_s_next_number_whose_records_did_not_read_is_not_before_the_clock(long usn)
    {
        // Its times are two days before the clock, as they are for a file written while the
        // clock was set back, or copied over an older file.
        var times = AllAtWithRecord(TwoDaysBefore, JournalAtTheClock, usn);
        Assert.True(CachedFileAge.NeedsItsRecords(FileTimesRead.Read, times, Clock, ReadingAtTheClock));
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, JudgeWith(times, records: null));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4_999)]
    public void A_file_with_a_record_below_the_journal_s_next_number_has_its_times_verdict(long usn)
    {
        var old = AllAtWithRecord(TwoDaysBefore, JournalAtTheClock, usn);
        Assert.False(CachedFileAge.NeedsItsRecords(FileTimesRead.Read, old, Clock, ReadingAtTheClock));
        Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, JudgeWith(old, records: null));
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
            JudgeWith(AllAtWithRecord(Clock.UtcDateTime.AddSeconds(1), JournalAtTheClock, usn), records: null));
    }

    [Fact]
    public void A_file_whose_times_were_not_established_stays_so_whatever_its_record()
    {
        Assert.Equal(CachedFileAgeVerdict.Unestablished,
            JudgeWith(AllAtWithRecord(TwoDaysBefore, JournalAtTheClock, 9_000), NoRecords, outcome: FileTimesRead.NotNtfs));
        Assert.Equal(CachedFileAgeVerdict.Unestablished,
            JudgeWith(AllAtWithRecord(Clock.UtcDateTime.AddDays(3), JournalAtTheClock, 9_000), NoRecords));
    }

    [Fact]
    public void Where_the_journal_cannot_place_the_file_the_times_answer_alone()
    {
        // A record far after the reading, read off the file, which the journal cannot place:
        // no reading before the clock, no place read off the file, a place in another journal.
        Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, CachedFileAge.Judge(
            FileTimesRead.Read, AllAtWithRecord(TwoDaysBefore, JournalAtTheClock, 9_000), Clock,
            journalAtClock: null, records: null));
        Assert.Equal(CachedFileAgeVerdict.BeforeTheClock, JudgeWith(AllAt(TwoDaysBefore), records: null));
        Assert.Equal(CachedFileAgeVerdict.BeforeTheClock,
            JudgeWith(AllAtWithRecord(TwoDaysBefore, JournalAtTheClock + 1, 9_000), records: null));
    }

    [Fact]
    public void A_file_whose_only_record_after_the_reading_is_the_close_of_a_rename_before_it_has_its_times_verdict()
    {
        // A file renamed into the folder while another handle, opened for its attributes alone,
        // stays open across the reading: the close record is written when that handle closes.
        var times = AllAtWithRecord(TwoDaysBefore, JournalAtTheClock, 5_100);
        Assert.Equal(CachedFileAgeVerdict.BeforeTheClock,
            JudgeWith(times, RecordsOf(TheFile, (4_900, RenameNewName), (5_100, RenameNewName | Close))));
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, JudgeWith(times, records: null));
    }

    [Fact]
    public void A_file_whose_records_answer_for_another_file_reference_is_not_before_the_clock()
    {
        // The same record number filed under the reference of a file deleted and made again
        // under the name: its sequence number, the high sixteen bits, differs.
        var times = AllAtWithRecord(TwoDaysBefore, JournalAtTheClock, 5_100);
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock,
            JudgeWith(times, RecordsOf(TheFile + 0x0001_0000_0000_0000, (4_900, RenameNewName), (5_100, RenameNewName | Close))));
        Assert.Equal(CachedFileAgeVerdict.NotBeforeTheClock, JudgeWith(times, NoRecords));
    }

    [Fact]
    public void A_file_created_after_the_reading_changes()
    {
        Assert.True(Changes(5_070, (5_050, FileCreate), (5_060, FileCreate | DataExtend), (5_070, FileCreate | DataExtend | Close)));
    }

    [Fact]
    public void A_write_in_an_open_begun_after_the_reading_changes()
    {
        Assert.True(Changes(5_100, (4_000, BasicInfoChange | Close), (5_050, DataOverwrite), (5_100, DataOverwrite | Close)));
    }

    [Fact]
    public void A_hard_link_made_after_the_reading_changes_though_its_only_record_is_a_close()
    {
        Assert.True(Changes(5_200, (3_000, FileCreate | DataExtend | Close), (5_200, HardLinkChange | Close)));
    }

    [Theory]
    [InlineData(0x00008000u)] // BASIC_INFO_CHANGE
    [InlineData(0x00000800u)] // SECURITY_CHANGE
    [InlineData(0x00000400u)] // EA_CHANGE
    [InlineData(0x00004000u)] // INDEXABLE_CHANGE
    [InlineData(0x00080000u)] // OBJECT_ID_CHANGE
    [InlineData(0x00020000u)] // COMPRESSION_CHANGE
    [InlineData(0x00040000u)] // ENCRYPTION_CHANGE
    [InlineData(0x00800000u)] // INTEGRITY_CHANGE
    [InlineData(0x00200000u)] // STREAM_CHANGE
    [InlineData(0x00000010u)] // NAMED_DATA_OVERWRITE
    [InlineData(0x00000020u)] // NAMED_DATA_EXTEND
    [InlineData(0x00000040u)] // NAMED_DATA_TRUNCATION
    public void A_change_to_anything_but_the_contents_or_name_after_the_reading_does_not_change(uint reason)
    {
        Assert.False(Changes(5_200, (4_000, FileCreate | DataExtend | Close), (5_100, reason), (5_200, reason | Close)));
        Assert.Equal(0u, reason & CachedFileAge.ContentsOrNameReasons);
    }

    [Theory]
    [InlineData(0x00000001u)] // DATA_OVERWRITE
    [InlineData(0x00000002u)] // DATA_EXTEND
    [InlineData(0x00000004u)] // DATA_TRUNCATION
    [InlineData(0x00000100u)] // FILE_CREATE
    [InlineData(0x00000200u)] // FILE_DELETE
    [InlineData(0x00001000u)] // RENAME_OLD_NAME
    [InlineData(0x00002000u)] // RENAME_NEW_NAME
    [InlineData(0x00010000u)] // HARD_LINK_CHANGE
    [InlineData(0x00100000u)] // REPARSE_POINT_CHANGE
    public void A_change_to_the_contents_or_name_after_the_reading_changes(uint reason)
    {
        Assert.True(Changes(5_200, (4_000, BasicInfoChange | Close), (5_100, reason), (5_200, reason | Close)));
    }

    [Fact]
    public void A_record_with_none_before_it_in_view_brings_in_every_reason_it_carries()
    {
        // The journal holds no earlier record of the file, so nothing shows its reasons are old.
        Assert.True(Changes(5_100, (5_100, DataOverwrite | Close)));
        Assert.False(Changes(5_100, (5_100, BasicInfoChange | Close)));
    }

    [Fact]
    public void A_record_after_an_open_that_closed_before_the_reading_brings_in_every_reason_it_carries()
    {
        Assert.True(Changes(5_100, (4_900, DataExtend | Close), (5_100, DataExtend | Close)));
        Assert.False(Changes(5_100, (4_900, DataExtend), (5_100, DataExtend | Close)));
    }

    [Fact]
    public void A_record_after_one_written_before_Windows_last_started_brings_in_every_reason_it_carries()
    {
        // The file was open for writing when Windows stopped without closing it, so its last record
        // before the reading has no close; after Windows started again, the same kind of write was
        // recorded after the reading. Without the record's place before the start, the write would
        // cancel out against the open that ended with Windows.
        var records = new List<ChangeJournalRecord>
        {
            new(4_900, DataOverwrite, WrittenSinceStart: false),
            new(5_100, DataOverwrite | Close, WrittenSinceStart: true),
        };
        Assert.True(CachedFileAge.ChangesContentsOrNameAfter(records, ReadingAtTheClock.NextUsn, 5_100));

        // The control: the same records in one open since the start bring in nothing new.
        records[0] = records[0] with { WrittenSinceStart = true };
        Assert.False(CachedFileAge.ChangesContentsOrNameAfter(records, ReadingAtTheClock.NextUsn, 5_100));
    }

    [Fact]
    public void A_reason_dropped_in_an_open_and_recorded_again_after_the_reading_changes()
    {
        // The record naming the new name drops RENAME_OLD_NAME; a second rename after the
        // reading brings it back, and only the record just before is subtracted.
        Assert.True(Changes(5_100, (4_800, RenameOldName), (4_900, RenameNewName), (5_100, RenameOldName | RenameNewName)));
    }

    private static JournalChangeAfterTheReading ChangeAfter(long usn, params (long Usn, uint Reason)[] records) =>
        CachedFileAge.ChangeAfter(
            records.Select(r => new ChangeJournalRecord(r.Usn, r.Reason, WrittenSinceStart: true)).ToList(),
            ReadingAtTheClock.NextUsn, usn);

    [Fact]
    public void A_change_resting_on_the_file_s_first_record_alone_with_none_before_it_is_told_apart()
    {
        // The journal holds no earlier record of the file, and the first after the reading
        // records no creation: the open it closes may have begun long before the reading.
        Assert.Equal(JournalChangeAfterTheReading.WithNoEarlierRecord,
            ChangeAfter(5_100, (5_100, DataOverwrite | Close)));
        Assert.Equal(JournalChangeAfterTheReading.WithNoEarlierRecord,
            ChangeAfter(5_200, (5_100, DataOverwrite), (5_200, DataOverwrite | Close)));
    }

    [Fact]
    public void A_change_resting_on_a_creation_or_on_a_later_record_is_a_change_to_the_contents_or_name()
    {
        Assert.Equal(JournalChangeAfterTheReading.ContentsOrName,
            ChangeAfter(5_200, (5_100, FileCreate), (5_200, FileCreate | DataExtend | Close)));
        // An empty file created after the reading: its creation is the only change it carries.
        Assert.Equal(JournalChangeAfterTheReading.ContentsOrName, ChangeAfter(5_100, (5_100, FileCreate | Close)));
        Assert.Equal(JournalChangeAfterTheReading.ContentsOrName,
            ChangeAfter(5_300, (5_100, DataOverwrite | Close), (5_300, DataExtend | Close)));
        Assert.Equal(JournalChangeAfterTheReading.ContentsOrName,
            ChangeAfter(5_200, (4_900, BasicInfoChange | Close), (5_200, DataOverwrite | Close)));
        Assert.Equal(JournalChangeAfterTheReading.ContentsOrName,
            ChangeAfter(5_200, (5_100, DataOverwrite | Close)));
    }

    [Fact]
    public void Only_the_first_record_is_told_apart_with_records_past_the_file_s_last_number()
    {
        // The open the first record belongs to, still open when the times were read, closes after:
        // a carried-over write there is a change of its own, a carried-over rename or a time is not.
        Assert.Equal(JournalChangeAfterTheReading.ContentsOrName,
            ChangeAfter(5_100, (5_100, DataOverwrite), (5_300, DataOverwrite | Close)));
        Assert.Equal(JournalChangeAfterTheReading.WithNoEarlierRecord,
            ChangeAfter(5_100, (5_100, RenameNewName), (5_300, RenameNewName | Close)));
        Assert.Equal(JournalChangeAfterTheReading.WithNoEarlierRecord,
            ChangeAfter(5_100, (5_100, DataOverwrite | Close), (5_300, BasicInfoChange | Close)));
    }

    [Fact]
    public void Records_bringing_in_no_change_to_the_contents_or_name_answer_none()
    {
        Assert.Equal(JournalChangeAfterTheReading.None,
            ChangeAfter(5_100, (4_900, RenameNewName), (5_100, RenameNewName | Close)));
        Assert.Equal(JournalChangeAfterTheReading.None, ChangeAfter(5_100, (5_100, BasicInfoChange | Close)));
    }

    [Fact]
    public void Content_reasons_recorded_before_the_reading_do_not_change()
    {
        Assert.False(Changes(5_100, (4_000, FileCreate | DataExtend), (5_100, FileCreate | DataExtend | Close)));
    }

    [Fact]
    public void A_change_brought_in_after_the_file_s_last_number_changes()
    {
        // Written after the file's times were read and read with the rest: an open after the close,
        // a write later in the open the last number belongs to, and a rename by a later open.
        Assert.True(Changes(5_100, (4_900, RenameNewName), (5_100, RenameNewName | Close), (5_300, DataOverwrite | Close)));
        Assert.True(Changes(5_100, (5_100, BasicInfoChange), (5_300, BasicInfoChange | DataExtend)));
        Assert.True(Changes(5_100, (5_100, BasicInfoChange | Close), (5_300, RenameOldName), (5_400, RenameNewName | Close)));
    }

    [Fact]
    public void A_write_carried_over_past_the_file_s_last_number_changes()
    {
        // The open wrote before the reading and is still open when the times are read; a write of
        // the same kind after that writes no record, and its close carries it.
        Assert.True(Changes(5_100,
            (4_900, DataOverwrite), (5_100, DataOverwrite | BasicInfoChange), (5_300, DataOverwrite | BasicInfoChange | Close)));
        Assert.True(Changes(5_100, (4_900, HardLinkChange), (5_100, HardLinkChange | BasicInfoChange), (5_300, HardLinkChange | BasicInfoChange | Close)));

        // The control: the same records with the times read after the close, which they then cover.
        Assert.False(Changes(5_300,
            (4_900, DataOverwrite), (5_100, DataOverwrite | BasicInfoChange), (5_300, DataOverwrite | BasicInfoChange | Close)));
    }

    [Fact]
    public void A_rename_or_creation_carried_over_past_the_file_s_last_number_does_not_change()
    {
        // A file renamed into place, or made, by an open whose last handle closes after the times
        // were read: neither reason repeats without a record of its own.
        Assert.False(Changes(5_100,
            (4_900, RenameNewName), (5_100, RenameNewName | BasicInfoChange), (5_300, RenameNewName | BasicInfoChange | Close)));
        Assert.False(Changes(5_100,
            (4_900, FileCreate), (5_100, FileCreate | BasicInfoChange), (5_300, FileCreate | BasicInfoChange | Close)));
        Assert.False(Changes(5_100, (4_900, RenameNewName), (5_100, RenameNewName | Close), (5_300, BasicInfoChange | Close)));

        // Carried by a record of another open, or one with none of its open before it, the same
        // reasons are brought in.
        Assert.True(Changes(5_100, (4_900, RenameNewName), (5_100, BasicInfoChange | Close), (5_300, RenameNewName | Close)));
        var records = new List<ChangeJournalRecord>
        {
            new(4_900, RenameNewName, WrittenSinceStart: true),
            new(5_100, RenameNewName | BasicInfoChange, WrittenSinceStart: false),
            new(5_300, RenameNewName | BasicInfoChange | Close, WrittenSinceStart: true),
        };
        Assert.True(CachedFileAge.ChangesContentsOrNameAfter(records, ReadingAtTheClock.NextUsn, 5_100));
    }

    [Fact]
    public void Records_past_the_file_s_last_number_out_of_order_change()
    {
        Assert.True(Changes(5_100,
            (4_900, RenameNewName), (5_100, RenameNewName | Close), (5_300, BasicInfoChange | Close), (5_200, BasicInfoChange | Close)));
    }

    [Fact]
    public void Records_holding_no_record_at_the_file_s_last_number_change()
    {
        Assert.True(Changes(5_200, (4_900, RenameNewName), (5_100, RenameNewName | Close)));
        Assert.True(Changes(5_200));
    }

    [Fact]
    public void Records_out_of_order_change()
    {
        Assert.True(Changes(5_100, (5_100, RenameNewName | Close), (4_900, RenameNewName)));
        Assert.True(Changes(5_100, (4_900, RenameNewName), (4_900, RenameNewName), (5_100, RenameNewName | Close)));
    }

    // ---- After the clock went back: the journal alone ----

    /// <summary>Every record written since Windows last started; the reading's next number is 5,000.</summary>
    private static bool Unchanged(long closeUsn, params (long Usn, uint Reason)[] records) =>
        CachedFileAge.UnchangedSinceTheReading(
            records.Select(r => new ChangeJournalRecord(r.Usn, r.Reason, WrittenSinceStart: true)).ToList(),
            ReadingAtTheClock.NextUsn, closeUsn);

    [Fact]
    public void A_close_record_alone_after_the_reading_shows_the_file_unchanged()
    {
        Assert.True(Unchanged(5_100, (4_900, BasicInfoChange | Close), (5_100, Close)));
        Assert.True(Unchanged(5_100, (5_100, Close)));
    }

    [Fact]
    public void Records_after_the_reading_carrying_only_attribute_and_time_changes_show_the_file_unchanged()
    {
        Assert.True(Unchanged(5_200, (4_900, Close), (5_100, BasicInfoChange), (5_200, BasicInfoChange | Close)));
    }

    [Fact]
    public void A_change_gathered_before_the_reading_and_carried_after_it_holds_the_file()
    {
        // A writer held the file open across the reading: the write it made before is carried by
        // the close record written after, though it brings nothing new.
        Assert.False(Unchanged(5_100, (4_900, DataExtend), (5_100, DataExtend | Close)));
        Assert.False(Unchanged(5_200, (4_900, DataOverwrite), (5_200, DataOverwrite | BasicInfoChange | Close)));
    }

    [Fact]
    public void A_file_put_back_with_a_handle_open_across_the_reading_is_held()
    {
        // The rename recorded before the reading is carried by the close after it. The steady-clock
        // check lets this one through on its times; after the clock went back the journal alone
        // cannot tell the rename from one made after the reading.
        Assert.False(Unchanged(5_100, (4_900, RenameNewName), (5_100, RenameNewName | Close)));
    }

    [Fact]
    public void Every_contents_or_name_reason_after_the_reading_holds_the_file()
    {
        foreach (var reason in new uint[] { 0x1, 0x2, 0x4, 0x100, 0x200, 0x1000, 0x2000, 0x10000, 0x100000 })
            Assert.False(Unchanged(5_100, (5_100, reason | Close)), $"reason 0x{reason:x}");
    }

    [Fact]
    public void A_contents_reason_before_the_reading_alone_does_not_hold_the_file()
    {
        Assert.True(Unchanged(5_100, (4_900, DataExtend | Close), (5_100, Close)));
    }

    [Fact]
    public void A_contents_change_recorded_after_the_close_record_and_read_with_it_holds_the_file()
    {
        // Written while the close records for other files were being written: the read has it.
        Assert.False(Unchanged(5_100, (5_100, Close), (5_200, DataExtend)));
        Assert.True(Unchanged(5_100, (5_100, Close), (5_200, BasicInfoChange)));
    }

    [Fact]
    public void A_last_record_not_in_the_list_holds_the_file()
    {
        Assert.False(Unchanged(5_200, (5_100, Close)));
        Assert.False(Unchanged(5_100));
    }

    [Fact]
    public void A_record_at_the_close_record_s_number_without_the_close_holds_the_file()
    {
        Assert.False(Unchanged(5_100, (5_100, BasicInfoChange)));
        Assert.True(Unchanged(5_100, (5_100, BasicInfoChange | Close)));
    }

    [Fact]
    public void A_last_record_below_the_reading_holds_the_file()
    {
        Assert.False(Unchanged(4_900, (4_900, Close)));
    }

    [Fact]
    public void Records_out_of_order_hold_the_file()
    {
        Assert.False(Unchanged(5_100, (5_100, Close), (4_900, Close)));
        Assert.False(Unchanged(5_100, (5_100, Close), (5_100, Close)));
    }

    [Fact]
    public void A_record_written_before_Windows_last_started_changes_nothing_after_the_clock_went_back()
    {
        // The check reads no time, so where a record falls against Windows' start does not move it.
        var records = new List<ChangeJournalRecord>
        {
            new(4_900, DataOverwrite, WrittenSinceStart: false),
            new(5_100, Close, WrittenSinceStart: false),
        };
        Assert.True(CachedFileAge.UnchangedSinceTheReading(records, ReadingAtTheClock.NextUsn, 5_100));
        records[1] = records[1] with { Reason = DataOverwrite | Close };
        Assert.False(CachedFileAge.UnchangedSinceTheReading(records, ReadingAtTheClock.NextUsn, 5_100));
    }

    private const string Old = @"C:\Windows\Installer\old.msi";
    private const string Busy = @"C:\Windows\Installer\busy.msi";
    private const string Late = @"C:\Windows\Installer\late.msi";
    private const string Folder = @"C:\Windows\Installer";

    /// <summary>
    /// A reader for <see cref="CachedFileAge.ReleaseAfterClockStep"/> alone: each file's close record and
    /// the journal's records are scripted, and nothing else is answered.
    /// </summary>
    private sealed class StepReader : IFileTimesReader
    {
        public Dictionary<string, long?> CloseRecords { get; } = new();
        public Dictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? Records { get; set; } = new();
        public List<string> ClosedAsked { get; } = new();
        public List<IReadOnlyList<ulong>> RecordsAsked { get; } = new();

        public FileTimesRead ReadOutcome(string path, out FileTimes times) => throw new NotSupportedException();
        public ChangeJournalReading? ReadJournal(string path) => throw new NotSupportedException();

        public IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? ReadRecords(
            string path, ChangeJournalReading reading, IReadOnlyCollection<ulong> fileReferences,
            CancellationToken cancellationToken)
        {
            RecordsAsked.Add(fileReferences.ToList());
            return Records;
        }

        public long? WriteCloseRecord(string path, FileJournalPosition expected)
        {
            ClosedAsked.Add(path);
            return CloseRecords[path];
        }

        public void Script(ulong file, params (long Usn, uint Reason)[] records) =>
            Records![file] = records.Select(r => new ChangeJournalRecord(r.Usn, r.Reason, WrittenSinceStart: true)).ToList();
    }

    private static FileTimes WithPlace(ulong file, long usn, ulong journal = JournalAtTheClock) =>
        new(TwoDaysBefore, TwoDaysBefore, TwoDaysBefore, new FileJournalPosition(journal, usn, file));

    private static AgeCheckJudgements Judged(params (CachedFileAgeVerdict Verdict, FileTimes Times)[] files) =>
        new(files.Select(f => f.Verdict).ToList(),
            files.Select(_ => false).ToList(),
            files.Select(_ => false).ToList(),
            AgeCheckJournal.Read,
            files.Select(f => f.Times).ToList());

    private static ClockStepRelease Step(StepReader reader, string[] paths, AgeCheckJudgements judged,
        ChangeJournalReading? reading = null) =>
        CachedFileAge.ReleaseAfterClockStep(reader, Folder, paths, judged, reading ?? ReadingAtTheClock, CancellationToken.None);

    [Fact]
    public void After_the_clock_went_back_an_idle_file_is_released_on_its_close_record_and_a_busy_one_is_held()
    {
        var reader = new StepReader();
        reader.CloseRecords[Old] = 5_100;
        reader.CloseRecords[Busy] = 5_110;
        reader.Script(1, (4_000, Close), (5_100, Close));
        reader.Script(2, (4_500, DataExtend), (5_110, DataExtend | Close));

        var step = Step(reader, new[] { Old, Busy }, Judged(
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 4_000)),
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(2, 4_500))));

        Assert.Equal(new[] { true, false }, step.Released);
        Assert.True(step.RecordsRead);
        Assert.Equal(new[] { Old, Busy }, reader.ClosedAsked);
        Assert.Equal(new[] { 1UL, 2UL }, Assert.Single(reader.RecordsAsked));
    }

    [Fact]
    public void After_the_clock_went_back_a_file_with_a_record_after_the_reading_is_given_a_close_record_too()
    {
        // Each is judged as the file at its path now, up to the close record written for it.
        var reader = new StepReader();
        reader.CloseRecords[Old] = 5_150;
        reader.CloseRecords[Late] = 5_160;
        reader.Script(1, (4_000, Close), (5_100, BasicInfoChange | Close), (5_150, Close));
        reader.Script(2, (4_000, Close), (5_100, BasicInfoChange | Close), (5_120, DataOverwrite), (5_160, DataOverwrite | Close));

        var step = Step(reader, new[] { Old, Late }, Judged(
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 5_100)),
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(2, 5_100))));

        Assert.Equal(new[] { true, false }, step.Released);
        Assert.Equal(new[] { Old, Late }, reader.ClosedAsked);
    }

    [Fact]
    public void After_the_clock_went_back_a_file_its_times_kept_is_never_released_and_given_no_close_record()
    {
        var reader = new StepReader();

        var step = Step(reader, new[] { Late }, Judged((CachedFileAgeVerdict.NotBeforeTheClock, WithPlace(1, 4_000))));

        Assert.Equal(new[] { false }, step.Released);
        Assert.Empty(reader.ClosedAsked);
        Assert.Empty(reader.RecordsAsked);
    }

    [Fact]
    public void After_the_clock_went_back_a_file_with_no_place_or_a_place_in_another_journal_is_held()
    {
        var reader = new StepReader();
        reader.Script(1, (5_100, Close));

        var step = Step(reader, new[] { Old, Busy }, Judged(
            (CachedFileAgeVerdict.BeforeTheClock, AllAt(TwoDaysBefore)),
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 4_000, journal: JournalAtTheClock + 1))));

        Assert.Equal(new[] { false, false }, step.Released);
        Assert.Empty(reader.ClosedAsked);
    }

    [Fact]
    public void After_the_clock_went_back_a_file_whose_close_record_was_not_written_is_held()
    {
        var reader = new StepReader();
        reader.CloseRecords[Old] = null;
        reader.CloseRecords[Busy] = 5_100;
        reader.Script(2, (5_100, Close));

        var step = Step(reader, new[] { Old, Busy }, Judged(
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 4_000)),
            (CachedFileAgeVerdict.BeforeTheClock, WithPlace(2, 4_000))));

        Assert.Equal(new[] { false, true }, step.Released);
        Assert.Equal(new[] { 2UL }, Assert.Single(reader.RecordsAsked));
    }

    [Fact]
    public void After_the_clock_went_back_records_that_do_not_read_hold_every_file()
    {
        var reader = new StepReader { Records = null };
        reader.CloseRecords[Old] = 5_100;

        var step = Step(reader, new[] { Old }, Judged((CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 4_000))));

        Assert.Equal(new[] { false }, step.Released);
        Assert.False(step.RecordsRead);
    }

    [Fact]
    public void After_the_clock_went_back_with_no_journal_read_every_file_is_held_and_nothing_written()
    {
        var reader = new StepReader();

        var step = CachedFileAge.ReleaseAfterClockStep(
            reader, Folder, new[] { Old }, Judged((CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 4_000))), null, CancellationToken.None);

        Assert.Equal(new[] { false }, step.Released);
        Assert.Empty(reader.ClosedAsked);
        Assert.Empty(reader.RecordsAsked);
    }

    [Fact]
    public void After_the_clock_went_back_a_close_record_missing_from_the_records_holds_the_file()
    {
        // The close record was written under another reference: the file at the path is not the one
        // whose times were read.
        var reader = new StepReader();
        reader.CloseRecords[Old] = 5_100;
        reader.Script(1, (4_000, Close));

        var step = Step(reader, new[] { Old }, Judged((CachedFileAgeVerdict.BeforeTheClock, WithPlace(1, 4_000))));

        Assert.Equal(new[] { false }, step.Released);
    }

    // ---- The records the reader reads ----

    private static byte[] RecordV2(
        ushort majorVersion, long usn, uint length = 64, ulong file = TheFile, uint reason = 0, long timeStamp = 0)
    {
        var record = new byte[1024];
        BitConverter.GetBytes(length).CopyTo(record, 0);
        BitConverter.GetBytes(majorVersion).CopyTo(record, 4);
        BitConverter.GetBytes(file).CopyTo(record, 8);
        BitConverter.GetBytes(usn).CopyTo(record, 24);
        BitConverter.GetBytes(timeStamp).CopyTo(record, 32);
        BitConverter.GetBytes(reason).CopyTo(record, 40);
        return record;
    }

    [Fact]
    public void A_version_2_record_yields_its_length_file_reference_number_time_stamp_and_reasons()
    {
        var stamp = Clock.UtcDateTime.ToFileTimeUtc();
        Assert.Equal(
            new FileTimesReader.UsnRecordV2(64, TheFile, 13_108_768, stamp, RenameNewName | Close),
            FileTimesReader.RecordAt(RecordV2(2, 13_108_768, reason: RenameNewName | Close, timeStamp: stamp), 0, 80));
        Assert.Equal(0L, FileTimesReader.RecordAt(RecordV2(2, 0), 0, 64)?.Usn);
    }

    [Fact]
    public void A_record_is_read_at_its_offset()
    {
        var buffer = new byte[200];
        Array.Copy(RecordV2(2, 77, length: 48), 0, buffer, 8, 48);
        Assert.Equal(77L, FileTimesReader.RecordAt(buffer, 8, 56)?.Usn);
        Assert.Null(FileTimesReader.RecordAt(buffer, 8, 55));
    }

    [Theory]
    [InlineData((ushort)3, 13_108_768L, 64u, 80)]
    [InlineData((ushort)2, -1L, 64u, 80)]
    [InlineData((ushort)2, 13_108_768L, 64u, 43)]
    [InlineData((ushort)2, 13_108_768L, 64u, 63)]
    [InlineData((ushort)2, 13_108_768L, 40u, 80)]
    [InlineData((ushort)2, 13_108_768L, 64u, 1025)]
    public void A_record_of_another_version_negative_cut_short_or_of_a_length_that_does_not_fit_yields_nothing(
        ushort majorVersion, long usn, uint length, int end)
    {
        Assert.Null(FileTimesReader.RecordAt(RecordV2(majorVersion, usn, length), 0, end));
    }

    // ---- The volume root the reader builds on ----

    [Theory]
    [InlineData(@"\\?\Volume{0a1b2c3d-0000-1111-2222-333344445555}\Windows\Installer\1a2b3.msi",
        @"\\?\Volume{0a1b2c3d-0000-1111-2222-333344445555}\")]
    [InlineData(@"\\?\volume{0a1b2c3d-0000-1111-2222-333344445555}\a.msp",
        @"\\?\volume{0a1b2c3d-0000-1111-2222-333344445555}\")]
    public void A_volume_guid_path_yields_its_root(string finalPath, string root)
    {
        Assert.Equal(root, FileTimesReader.VolumeRoot(finalPath));
    }

    [Theory]
    [InlineData(@"C:\Windows\Installer\1a2b3.msi")]
    [InlineData(@"\\?\C:\Windows\Installer\1a2b3.msi")]
    [InlineData(@"\\?\UNC\server\share\Installer\1a2b3.msi")]
    [InlineData(@"\\?\UNC\server\share{0a1b2c3d}\Installer\1a2b3.msi")]
    [InlineData(@"C:\Folder{0a1b2c3d}\1a2b3.msi")]
    [InlineData(@"\\?\Volume{0a1b2c3d-0000-1111-2222-333344445555")]
    [InlineData("")]
    public void Anything_but_a_volume_guid_path_yields_no_root(string finalPath)
    {
        // Null is what keeps the file: the reader answers VolumeUnestablished for it.
        Assert.Null(FileTimesReader.VolumeRoot(finalPath));
    }
}
