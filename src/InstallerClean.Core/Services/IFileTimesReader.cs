using InstallerClean.Helpers;
namespace InstallerClean.Services;

/// <summary>
/// What <see cref="IFileTimesReader.ReadOutcome"/> established, with each way it can
/// fall short kept apart rather than collapsed into one <c>false</c>.
///
/// ONLY <see cref="Read"/> LETS A FILE THROUGH, and it means more than that the times
/// were read: the file is a plain file on a local, fixed NTFS volume. Every other
/// member keeps the file back. Nothing branches on which one it is; they are named
/// apart because they are different facts about a file, and a caller that ever
/// counts them should be able to.
/// </summary>
public enum FileTimesRead
{
    /// <summary>
    /// The times were read off a plain file on a local, fixed NTFS volume. The only
    /// member that fills the out value, and the only one a caller treats as an
    /// answer.
    /// </summary>
    Read,

    /// <summary>There was no string to open.</summary>
    NotAPath,

    /// <summary>
    /// Nothing is at the path: the file went between the walk and this read.
    /// </summary>
    NamesNothing,

    /// <summary>
    /// Something is at the path and no handle could be opened on it.
    /// </summary>
    OpenRefused,

    /// <summary>
    /// The handle landed on a reparse point or a directory rather than on a file.
    /// </summary>
    NotAPlainFile,

    /// <summary>
    /// The file system would not give the times, or gave a change time that is not
    /// a point in time.
    /// </summary>
    TimesUnavailable,

    /// <summary>
    /// The volume holding the file could not be named by a volume GUID path, or would
    /// not say which file system it carries.
    /// </summary>
    VolumeUnestablished,

    /// <summary>
    /// The volume answered, and it is not a local, fixed volume.
    /// </summary>
    NotAFixedVolume,

    /// <summary>
    /// The volume answered, and its file system is not NTFS.
    /// </summary>
    NotNtfs,

    /// <summary>
    /// The attempt threw. Distinct from every member above, each of which is the
    /// system answering rather than the call failing to complete.
    /// </summary>
    Faulted,
}

/// <summary>
/// The three times of a file that <see cref="CachedFileAge"/> reads, in UTC, and where the
/// file stands in its volume's change journal, read on the same handle.
///
/// LAST ACCESS IS NOT AMONG THEM. On a volume that updates it, any read of the file
/// moves it, this app's own scan included, so it says nothing about when the file
/// was made.
/// </summary>
/// <param name="Journal">
/// The journal the file's handle reports and the number of the last record written for the
/// file, or null where either did not read.
/// </param>
public readonly record struct FileTimes(
    DateTime CreationUtc,
    DateTime LastWriteUtc,
    DateTime ChangeUtc,
    FileJournalPosition? Journal = null);

/// <summary>
/// A volume's change journal as one reading found it: which journal it is, and the number the
/// next record written to it will carry.
///
/// NTFS numbers every record it writes for a change to a file in increasing order, whatever the
/// system clock does, so a record written after this reading carries a number at or above
/// <see cref="NextUsn"/>. The numbers belong to one journal: where the journal is deleted and
/// made again, the new one has another <see cref="JournalId"/> and numbers from near zero.
/// </summary>
public readonly record struct ChangeJournalReading(ulong JournalId, long NextUsn);

/// <summary>
/// Where a file stands in its volume's change journal: the journal its handle reports,
/// <see cref="Usn"/>, the number of the last record written for the file, or 0 where no record
/// has been written for it since that journal was made, and <see cref="FileReference"/>, the
/// file reference number the journal's records name it by.
///
/// A RECORD IS WRITTEN FOR THE CHANGES TO THE FILE: a create, a write, a rename into the folder
/// or within it, a hard link, an attribute, a stream, a change to its times. NTFS gathers a file's
/// changes from the first open of it to the last close of every handle on it, writing a record at
/// the first change of each kind in that time and another at the last close, so a file that stays
/// open keeps its number through further changes of a kind already recorded, whichever handle
/// makes them. Reading the file writes none.
///
/// THE FILE REFERENCE IS COMPARED WHOLE. Its high sixteen bits are a sequence number NTFS
/// changes when it gives the file's record to another file, so a file deleted and made again
/// under the same name carries another reference and none of the first file's records.
/// </summary>
public readonly record struct FileJournalPosition(ulong JournalId, long Usn, ulong FileReference);

/// <summary>
/// One record of a volume's change journal for one file: its number, the reasons NTFS gave it,
/// the USN_REASON flags, and whether its time stamp is after the moment Windows last started.
///
/// THE REASONS GATHER. Each record NTFS writes for a file while it is open carries every reason
/// recorded for it since its first open, the one just recorded included, and the record written
/// at the last close of every handle carries them all and USN_REASON_CLOSE. A rename is the
/// exception: the record naming the new name can drop USN_REASON_RENAME_OLD_NAME. The next open
/// starts from no reasons.
///
/// AN OPEN DOES NOT OUTLIVE WINDOWS. Where Windows stopped without closing a file, as it does when
/// the power goes, no close record is written for it, and the file's next open after Windows
/// starts again begins from no reasons all the same. So a record without USN_REASON_CLOSE is taken
/// as part of an open still going only where <see cref="WrittenSinceStart"/> is true.
/// </summary>
/// <param name="WrittenSinceStart">
/// Whether the record's time stamp is after the moment Windows last started, taken as the system
/// time less the time since it started (<see cref="Interop.Native.Kernel32.GetTickCount64"/>).
/// The system clock set forward since Windows started makes a record written just after the start
/// read as false, which counts every reason of the record after it as new.
/// </param>
public readonly record struct ChangeJournalRecord(long Usn, uint Reason, bool WrittenSinceStart);

/// <summary>
/// What the age check had of the change journal, for the opt-in report.
/// </summary>
public enum AgeCheckJournal
{
    /// <summary>
    /// No journal was read before the clock: the volume has none active, or the read failed.
    /// Every file was judged on its times and the clock alone.
    /// </summary>
    NotRead,

    /// <summary>
    /// The journal was read before the clock, and where any file's last record came after that
    /// reading, the records read. A scan that read no file's times, every file being held for an
    /// in-progress signal, or that had no file to judge, reads as this too.
    /// </summary>
    Read,

    /// <summary>
    /// The journal was read before the clock, and the records of the files whose last record
    /// came after that reading did not read, or, where the clock went back, the records read
    /// after the close records were written for the files the times passed did not read
    /// (<see cref="CachedFileAge.ReleaseAfterClockStep"/>). Every such file was kept.
    /// </summary>
    RecordsNotRead,
}

/// <summary>
/// Reads a file's times, and establishes that they are kept by NTFS on a local,
/// fixed volume, for <see cref="CachedFileAge"/> to judge the file's age by.
///
/// THE FILE SYSTEM IS PART OF THE ANSWER AND NOT A SEPARATE QUESTION. NTFS keeps a
/// change time of its own, set when the file's contents or attributes change; FAT32
/// and exFAT keep none. A time read off any volume but a local NTFS one is not taken
/// as an answer, and the reader says so rather than handing it back.
/// </summary>
public interface IFileTimesReader
{
    /// <summary>
    /// The times of the file <paramref name="path"/> names, with the answer named
    /// rather than collapsed. <see cref="FileTimesRead.Read"/> is the only outcome
    /// that fills <paramref name="times"/>.
    ///
    /// Links are NOT followed. A candidate is a file the walk found directly in the
    /// folder and the containment guard has already refused a reparse point, so a
    /// link here is one that appeared since, and it is reported as
    /// <see cref="FileTimesRead.NotAPlainFile"/> rather than read through.
    /// </summary>
    FileTimesRead ReadOutcome(string path, out FileTimes times);

    /// <summary>
    /// The change journal of the volume holding the files in the folder <paramref name="path"/>
    /// names, read on a handle opened for its attributes that follows a junction or a mount point
    /// at the folder, or null where the journal is not active, the path does not open or the read
    /// fails.
    /// </summary>
    ChangeJournalReading? ReadJournal(string path);

    /// <summary>
    /// The change journal's records for each file in <paramref name="fileReferences"/>, read from
    /// the volume holding the files in the folder <paramref name="path"/> names, whose journal is
    /// the one <paramref name="reading"/> read. For each file: its last record numbered below
    /// <paramref name="reading"/>'s <see cref="ChangeJournalReading.NextUsn"/>, where the journal
    /// still holds one, then every record from that number on, in the order NTFS wrote them. A
    /// file the journal holds no record of from its first record on has no entry.
    ///
    /// NULL WHERE THE RECORDS DID NOT ALL READ: the volume did not open for reading, the journal
    /// is not the one read, the journal no longer holds the records from that number on, a call
    /// failed, or a record is not a whole version 2 record.
    ///
    /// <paramref name="cancellationToken"/> is asked before each read of the journal, and a cancel
    /// ends the read with <see cref="OperationCanceledException"/>.
    /// </summary>
    IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? ReadRecords(
        string path, ChangeJournalReading reading, IReadOnlyCollection<ulong> fileReferences,
        CancellationToken cancellationToken);

    /// <summary>
    /// Writes a close record into the change journal for the file <paramref name="path"/> names,
    /// opened as <see cref="ReadOutcome"/> opens it, and returns the record's number, or null where
    /// the file does not open, its handle reports another journal or another file reference than
    /// <paramref name="expected"/>, or the call fails or writes back a number not above the file's
    /// last record.
    ///
    /// THE RECORD CARRIES EVERY REASON NTFS HAS GATHERED FOR THE FILE since its first open, whichever
    /// handle made the change, and NTFS starts gathering again from none after it, as at a last
    /// close (<see cref="ChangeJournalRecord"/>). Windows first writes out any of the file's changes
    /// still held in memory, a write through a mapped view among them, which records them in the
    /// journal before the close record. The file's contents, times and attributes are not changed.
    /// </summary>
    long? WriteCloseRecord(string path, FileJournalPosition expected);
}

/// <summary>
/// Whether a cached file the folder walk found was last created, written and changed
/// before the scan's clock, which it must have been before the scan offers it.
///
/// WHAT IT IS FOR. Windows Installer puts a new copy of a package into the folder
/// before any of its records names that copy, and while no record names it the copy
/// looks exactly like a spare. The scan reads Windows Installer's in-progress signals
/// just after its clock and keeps every file the walk found where any is set. Where
/// none is, a session that was running at the clock has ended, and its records were
/// written as part of it, so a copy it made and kept is named by the time the scan
/// reads the records. This check takes care of the files no such reading can speak
/// for: one created, written or changed at or after the clock, by a session that
/// started after the signals were read, is kept.
///
/// THE TIME IS THE LATEST OF THREE, because a copy can take some of its times from
/// its source. Given its source's creation and last-write times, a copy has a change
/// time from when they were set; given its source's last-write and change times, it
/// has a creation time from when it was made. No one of the three is the copy's own in
/// both cases, and the latest of them is.
///
/// THE CLOCK IS READ IN THE STEPS FILE TIMES ARE STAMPED IN (<see cref="FileStampClock"/>).
/// Read from the precise system time instead, it could stand up to a tick past a time
/// stamped after it, and a copy written in that moment would read as before it.
///
/// THE VOLUME'S CHANGE JOURNAL KEEPS WHAT THE TIMES CANNOT SHOW. The scan and the check made
/// just before a Move or Delete read the journal of the folder's volume before their clock
/// (<see cref="ChangeJournalReading"/>). NTFS numbers its records in order whatever the system
/// clock does, so a file whose last record is numbered at or above the journal's next number as
/// read then was changed after the reading, whatever its times say: written while the clock
/// stood back, or copied over an older file, which takes times from before the clock. Such a
/// file has its records read (<see cref="JudgeEach"/>), and is kept where its records after the
/// reading show a change to its contents or its name (<see cref="ChangeAfter"/>), those written
/// after its times were read included. A record written before its times were read that brings
/// in nothing but a change to its attributes, times, security, extended attributes or named
/// streams, or the record of its last handle closing, leaves the file to its times: its contents
/// and name are those it had before the reading. A record below that number lets nothing
/// through on its own: the times decide, and the clock after them
/// (<see cref="ClockWentBack(TimeProvider, WallClockReading)"/>), because a file kept open from
/// before the reading can be changed again without a new record.
/// Where the clock went back, a file the times passed is let through only on the journal alone
/// (<see cref="ReleaseAfterClockStep"/>).
///
/// EVERYTHING BUT A POSITIVE ANSWER KEEPS THE FILE, written as the one case that
/// lets it through: a time that could not be read, a volume that is not local NTFS,
/// a time that is not before the clock, a change to the contents or name after the journal
/// reading, and records after the reading that did not read.
/// </summary>
public static class CachedFileAge
{
    /// <summary>
    /// How far after the clock a file's latest time can be and still be taken as a time
    /// at all. Within it the file is <see cref="CachedFileAgeVerdict.NotBeforeTheClock"/>,
    /// and a copy written a moment before the clock was set back reads as a little way
    /// ahead of it. Beyond it the time is not one the scan can place, and the file is
    /// <see cref="CachedFileAgeVerdict.Unestablished"/>. Both keep the file; this decides
    /// only which count it is in.
    /// </summary>
    public static readonly TimeSpan AheadLimit = Durations.FromDays(1);

    /// <summary>
    /// How far the wall clock may run slow against the monotonic one, as a share of the
    /// time that passed, before <see cref="ClockWentBack(TimeProvider, WallClockReading)"/>
    /// answers true: one part in a thousand, up to <see cref="FallBehindLimit"/>, which it
    /// reaches in a pass of a hundred seconds. In a shorter pass it absorbs the rate at which a
    /// system clock left to itself drifts from the monotonic one, awake or across a sleep, and
    /// the widths of two readings no wider than <see cref="NarrowReading"/>. Windows Time
    /// slewing a clock that is ahead runs it slow, on some settings by more than this, and the
    /// check then answers true and the files are held: the wall clock lost that time. A larger
    /// share lets a larger step back through in such a pass; a smaller one holds files where
    /// the wall clock has only drifted.
    /// </summary>
    public const double SlowRateAllowance = 0.001;

    /// <summary>
    /// The most the wall clock may stand behind the monotonic one at the second reading,
    /// measured from the first, however long the pass ran, before
    /// <see cref="ClockWentBack(TimeProvider, WallClockReading)"/> answers true: a tenth of a
    /// second. <see cref="SlowRateAllowance"/> grows with the pass and this stops it there, so
    /// in a long pass a clock stepped back by more than a tenth of a second, and still that far
    /// back at the second reading, answers true as it does in a short one. Windows Time steps
    /// the clock only where it is out by more than its MaxAllowedPhaseOffset, by default one
    /// second outside a domain and five minutes within one, and slews it otherwise; the
    /// reference NTP daemon steps it, by default, where it is out by more than 0.128 seconds.
    /// A pass long enough to fall behind by this much through drift alone holds its files, as
    /// a clock slewed slow does. A larger limit lets a larger step back through in a long
    /// pass; a smaller one holds files in long passes where the clock only drifted.
    /// </summary>
    public static readonly TimeSpan FallBehindLimit = Durations.FromMilliseconds(100);

    /// <summary>
    /// How long a wall-clock reading may take, from the monotonic timestamp before it to the
    /// one after it, and be kept at the first try: 20 microseconds. A reading that takes
    /// longer is taken again (<see cref="ReadWallClock"/>). Two readings this wide come within
    /// <see cref="SlowRateAllowance"/> of any pass longer than forty milliseconds, which is
    /// twice this limit divided by the allowance.
    /// </summary>
    public static readonly TimeSpan NarrowReading = TimeSpan.FromTicks(200);

    /// <summary>
    /// How many times <see cref="ReadWallClock"/> takes a reading before it keeps the
    /// narrowest of them: sixteen.
    /// </summary>
    public const int WallClockTries = 16;

    /// <summary>
    /// The precise wall clock read between two monotonic timestamps, the reading the scan
    /// and the check made just before a Move or Delete take before their own clock and
    /// again once they have read the last file's times
    /// (<see cref="ClockWentBack(TimeProvider, WallClockReading)"/>).
    ///
    /// THE PRECISE TIME AND NOT THE ONE FILES ARE JUDGED AGAINST. <see cref="FileStampClock"/>
    /// answers with the time as it stood at the last tick of the system clock, which stands
    /// behind the time that passed by however long ago that tick was, at each reading. The
    /// precise time moves between ticks with the monotonic clock, so the two keep pace
    /// wherever the system clock is not stepped or slewed. A clock that is not a
    /// <see cref="IPreciseWallClock"/> answers with its own time; both hosts give the scan
    /// and the check before a Move or Delete <see cref="FileStampClock"/>.
    ///
    /// UP TO <see cref="WallClockTries"/> READINGS, keeping the first no wider than
    /// <see cref="NarrowReading"/>, or else the narrowest. Every gap between the wall clock
    /// and the timestamps either side of it widens the time
    /// <see cref="ClockWentBack(TimeProvider, WallClockReading, WallClockReading)"/> measures
    /// against, which moves it only towards answering true.
    /// </summary>
    public static WallClockReading ReadWallClock(TimeProvider clock)
    {
        WallClockReading narrowest = default;
        for (var tries = 1; tries <= WallClockTries; tries++)
        {
            var before = clock.GetTimestamp();
            var wall = clock is IPreciseWallClock precise ? precise.GetPreciseUtcNow() : clock.GetUtcNow();
            var after = clock.GetTimestamp();
            var reading = new WallClockReading(before, wall, after, tries);

            narrowest = tries == 1 || reading.Width(clock) < narrowest.Width(clock)
                ? reading
                : narrowest with { Tries = tries };
            if (narrowest.Width(clock) <= NarrowReading) break;
        }

        return narrowest;
    }

    /// <summary>
    /// Whether the wall clock has fallen behind the monotonic one since
    /// <paramref name="atStart"/>, read again now (<see cref="ReadWallClock"/>).
    ///
    /// WHAT IT IS FOR. While the system clock runs forward, a file written after the scan's
    /// clock is read carries a time at or after it. Where the clock is set back after it is
    /// read, a file written in the moments that follow is stamped before it, and
    /// <see cref="Judge(FileTimesRead, FileTimes, DateTimeOffset)"/> reads it as before the
    /// clock. So the scan and the check made just before a Move or Delete take
    /// <paramref name="atStart"/> before their clock, ask this once they have read the last
    /// file's times, and where it answers true hold every file that passed but those the change
    /// journal alone shows unchanged since it was read (<see cref="ReleaseAfterClockStep"/>).
    /// </summary>
    public static bool ClockWentBack(TimeProvider clock, WallClockReading atStart) =>
        ClockWentBack(clock, atStart, ReadWallClock(clock));

    /// <summary>
    /// Whether the wall clock advanced less between <paramref name="atStart"/> and
    /// <paramref name="atEnd"/> than the most time that can have passed between the two
    /// readings, by more than <see cref="SlowRateAllowance"/> of that time or
    /// <see cref="FallBehindLimit"/>, whichever is less.
    ///
    /// THE MOST TIME, TAKEN OUTSIDE BOTH READINGS: from the timestamp before the first to
    /// the timestamp after the second. A step back larger than the allowance therefore
    /// answers true however long either reading took.
    ///
    /// A WALL CLOCK THAT RAN AHEAD ANSWERS FALSE: a time stamped after a step forward is
    /// later still.
    /// </summary>
    public static bool ClockWentBack(TimeProvider clock, WallClockReading atStart, WallClockReading atEnd)
    {
        var elapsed = clock.GetElapsedTime(atStart.TimestampBefore, atEnd.TimestampAfter);
        var wallAdvance = atEnd.Wall - atStart.Wall;
        var allowed = Durations.Times(elapsed, SlowRateAllowance);
        if (allowed > FallBehindLimit) allowed = FallBehindLimit;
        return elapsed - wallAdvance > allowed;
    }

    /// <summary>
    /// The latest of the three times, which is the one the check reads.
    /// </summary>
    public static DateTime Latest(FileTimes times)
    {
        var latest = times.CreationUtc;
        if (times.LastWriteUtc > latest) latest = times.LastWriteUtc;
        if (times.ChangeUtc > latest) latest = times.ChangeUtc;
        return latest;
    }

    /// <summary>
    /// The USN_REASON flags of a change to a file's contents or to its name: a write over its
    /// data, a write past its end, a cut to its length, its creation, its deletion, either half
    /// of a rename, a hard link made or removed, and a change to its reparse point.
    ///
    /// NOT AMONG THEM: a change to its attributes, its times, its security, its extended
    /// attributes, its object ID, its indexing, compression, encryption or integrity, and a
    /// change to a named stream or to the list of its streams. None of these changes the
    /// file's main stream, which is what Windows Installer reads, or the name it reads it by.
    /// Adding one here keeps every file a scanner or the shell touches that way during a
    /// pass; taking a flag out of the set lets through a file whose contents or name changed
    /// after the reading.
    /// </summary>
    public const uint ContentsOrNameReasons =
        0x00000001 // USN_REASON_DATA_OVERWRITE
        | 0x00000002 // USN_REASON_DATA_EXTEND
        | 0x00000004 // USN_REASON_DATA_TRUNCATION
        | 0x00000100 // USN_REASON_FILE_CREATE
        | 0x00000200 // USN_REASON_FILE_DELETE
        | 0x00001000 // USN_REASON_RENAME_OLD_NAME
        | 0x00002000 // USN_REASON_RENAME_NEW_NAME
        | 0x00010000 // USN_REASON_HARD_LINK_CHANGE
        | 0x00100000; // USN_REASON_REPARSE_POINT_CHANGE

    /// <summary>
    /// Whether the file's records are needed to judge it: its times are before
    /// <paramref name="scanClock"/>, its handle reports the journal
    /// <paramref name="journalAtClock"/> read before the clock, and its last record is
    /// numbered at or above that reading's <see cref="ChangeJournalReading.NextUsn"/>. Every
    /// other file is judged on its times, and then on the clock, as every file is where no
    /// journal was read.
    /// </summary>
    public static bool NeedsItsRecords(
        FileTimesRead outcome,
        FileTimes times,
        DateTimeOffset scanClock,
        ChangeJournalReading? journalAtClock) =>
        Judge(outcome, times, scanClock) == CachedFileAgeVerdict.BeforeTheClock
        && journalAtClock is { } journal
        && times.Journal is { } place
        && place.JournalId == journal.JournalId
        && place.Usn >= journal.NextUsn;

    /// <summary>
    /// What the file's times and its place in the change journal establish against
    /// <paramref name="scanClock"/> and <paramref name="journalAtClock"/>, the journal read
    /// before the clock, with <paramref name="records"/> the records
    /// <see cref="IFileTimesReader.ReadRecords"/> read for the files that need them, or null
    /// where they did not read.
    ///
    /// THE TIMES ARE JUDGED FIRST, as <see cref="Judge(FileTimesRead, FileTimes, DateTimeOffset)"/>
    /// judges them, and a file they do not show before the clock has that verdict.
    ///
    /// THEN, FOR A FILE THAT NEEDS ITS RECORDS (<see cref="NeedsItsRecords"/>): where the records
    /// did not read, or its records after the reading show a change to its contents or name
    /// (<see cref="ChangesContentsOrNameAfter"/>), those written after its times were read
    /// included, it is <see cref="CachedFileAgeVerdict.NotBeforeTheClock"/>. A file whose records
    /// after the reading show nothing of the kind keeps its times' verdict.
    /// </summary>
    public static CachedFileAgeVerdict Judge(
        FileTimesRead outcome,
        FileTimes times,
        DateTimeOffset scanClock,
        ChangeJournalReading? journalAtClock,
        IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? records)
    {
        var byTimes = Judge(outcome, times, scanClock);
        if (!NeedsItsRecords(outcome, times, scanClock, journalAtClock)) return byTimes;

        var place = times.Journal!.Value;
        if (records is null) return CachedFileAgeVerdict.NotBeforeTheClock;
        var own = RecordsOfTheFile(records, place.FileReference);
        return ChangesContentsOrNameAfter(own, journalAtClock!.Value.NextUsn, place.Usn)
            ? CachedFileAgeVerdict.NotBeforeTheClock
            : byTimes;
    }

    /// <summary>
    /// Whether <paramref name="records"/>, one file's records in the order NTFS wrote them
    /// (<see cref="IFileTimesReader.ReadRecords"/>), show a change to its contents or name
    /// after the journal reading whose next number was <paramref name="nextUsnAtReading"/>, where
    /// <paramref name="usn"/> numbers the file's last record when its times were read:
    /// <see cref="ChangeAfter"/> answering anything but
    /// <see cref="JournalChangeAfterTheReading.None"/>.
    /// </summary>
    public static bool ChangesContentsOrNameAfter(
        IReadOnlyList<ChangeJournalRecord> records,
        long nextUsnAtReading,
        long usn) =>
        ChangeAfter(records, nextUsnAtReading, usn) != JournalChangeAfterTheReading.None;

    /// <summary>
    /// What <paramref name="records"/>, one file's records in the order NTFS wrote them
    /// (<see cref="IFileTimesReader.ReadRecords"/>), show of a change to its contents or name
    /// after the journal reading whose next number was <paramref name="nextUsnAtReading"/>, where
    /// <paramref name="usn"/> numbers the file's last record when its times were read.
    ///
    /// EACH RECORD FROM THE READING TO <paramref name="usn"/> IS ASKED WHAT IT BRINGS IN: its
    /// reasons less those of the record before it, where that one is of the same open
    /// (<see cref="ChangeJournalRecord"/>), which it is where it carries no USN_REASON_CLOSE and
    /// was written since Windows last started. A record with none before it in the list brings
    /// in every reason it carries: the record before it, if any was written, is no longer in the
    /// journal. Only the record just before is subtracted, never the reasons of the whole open,
    /// so a reason NTFS dropped and then recorded again counts as brought in. Up to
    /// <paramref name="usn"/>, a reason an open repeats, which writes no record of its own, is
    /// left to the file's times, read after it.
    ///
    /// EACH RECORD AFTER <paramref name="usn"/>, WRITTEN AFTER THE FILE'S TIMES WERE READ AND READ
    /// WITH THE REST, IS ASKED WHAT IT CARRIES, less only a USN_REASON_RENAME_NEW_NAME or
    /// USN_REASON_FILE_CREATE the record before it of the same open carries too. The times were
    /// read before a repeat there: an open that wrote before they were read and writes the same
    /// kind again after writes no record for it, and its next record carries the write over. So
    /// a carried-over write, extension, cut, link change or reparse point change holds the file,
    /// as does any reason a record brings in. A creation does not repeat, and a second rename in
    /// one open brings USN_REASON_RENAME_OLD_NAME back as a reason of its own, so neither of those
    /// carried over holds it: a file renamed into place with its handle closed after its times
    /// were read is judged as one closed before. The verdict on a file is made where its times
    /// were read, and the check made just before a Move or Delete judges every file again from a
    /// journal reading of its own.
    ///
    /// <see cref="JournalChangeAfterTheReading.WithNoEarlierRecord"/> where the only record
    /// bringing in one of <see cref="ContentsOrNameReasons"/> is the first in the list, with none
    /// before it, and records no creation of the file;
    /// <see cref="JournalChangeAfterTheReading.ContentsOrName"/> where any other record brings
    /// one in, or the list holds no record numbered <paramref name="usn"/>, or is not in
    /// increasing order: the records read are not the ones the file's handle reported.
    /// </summary>
    public static JournalChangeAfterTheReading ChangeAfter(
        IReadOnlyList<ChangeJournalRecord> records,
        long nextUsnAtReading,
        long usn)
    {
        var sawLast = false;
        var byTheFirst = false;
        for (var i = 0; i < records.Count; i++)
        {
            var record = records[i];
            if (i > 0 && records[i - 1].Usn >= record.Usn) return JournalChangeAfterTheReading.ContentsOrName;
            if (record.Usn < nextUsnAtReading) continue;
            if (record.Usn == usn) sawLast = true;

            var sameOpen = i > 0
                && (records[i - 1].Reason & Interop.Native.Kernel32.USN_REASON_CLOSE) == 0
                && records[i - 1].WrittenSinceStart;
            var subtracted = !sameOpen ? 0u
                : record.Usn > usn ? records[i - 1].Reason & NotRepeatedReasons
                : records[i - 1].Reason;
            var broughtIn = record.Reason & ~subtracted;
            if ((broughtIn & ContentsOrNameReasons) == 0) continue;

            if (i == 0 && (record.Reason & FileCreateReason) == 0)
                byTheFirst = true;
            else
                return JournalChangeAfterTheReading.ContentsOrName;
        }

        if (!sawLast) return JournalChangeAfterTheReading.ContentsOrName;
        return byTheFirst ? JournalChangeAfterTheReading.WithNoEarlierRecord : JournalChangeAfterTheReading.None;
    }

    /// <summary>USN_REASON_FILE_CREATE.</summary>
    private const uint FileCreateReason = 0x00000100;

    /// <summary>
    /// USN_REASON_FILE_CREATE and USN_REASON_RENAME_NEW_NAME: the two reasons of
    /// <see cref="ContentsOrNameReasons"/> that an open never repeats without a record of its own,
    /// so carried over to a record after the file's times were read they are not a change made
    /// since (<see cref="ChangeAfter"/>). Adding another lets through a file whose open repeated
    /// that change after its times were read.
    /// </summary>
    private const uint NotRepeatedReasons = FileCreateReason | 0x00002000;

    /// <summary>
    /// The records of the file <paramref name="fileReference"/> names in <paramref name="records"/>,
    /// or none where it has no entry.
    /// </summary>
    private static IReadOnlyList<ChangeJournalRecord> RecordsOfTheFile(
        IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>> records, ulong fileReference) =>
        records.TryGetValue(fileReference, out var found) ? found : Array.Empty<ChangeJournalRecord>();

    /// <summary>
    /// The age check's verdict on each file <paramref name="paths"/> names, in that order,
    /// against <paramref name="scanClock"/> and the journal <paramref name="journalAtClock"/>
    /// read before it, the scan and the check made just before a Move or Delete both judging
    /// their files through this.
    ///
    /// IN THREE STEPS. Each file's times and place in the journal are read
    /// (<see cref="IFileTimesReader.ReadOutcome"/>), in order. Then, where any file needs its
    /// records (<see cref="NeedsItsRecords"/>), the journal's records are read once for all of
    /// them, from the volume holding <paramref name="folder"/>
    /// (<see cref="IFileTimesReader.ReadRecords"/>). Then each file is judged
    /// (<see cref="Judge(FileTimesRead, FileTimes, DateTimeOffset, ChangeJournalReading?, IReadOnlyDictionary{ulong, IReadOnlyList{ChangeJournalRecord}}?)"/>).
    /// The caller asks the clock after this (<see cref="ClockWentBack(TimeProvider, WallClockReading)"/>).
    /// </summary>
    public static AgeCheckJudgements JudgeEach(
        IFileTimesReader reader,
        string folder,
        IReadOnlyList<string> paths,
        DateTimeOffset scanClock,
        ChangeJournalReading? journalAtClock,
        CancellationToken cancellationToken)
    {
        var reads = new (FileTimesRead Outcome, FileTimes Times)[paths.Count];
        var needed = new List<ulong>();
        for (var i = 0; i < paths.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var outcome = reader.ReadOutcome(paths[i], out var times);
            reads[i] = (outcome, times);
            if (NeedsItsRecords(outcome, times, scanClock, journalAtClock))
                needed.Add(times.Journal!.Value.FileReference);
        }

        IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? records = null;
        var journal = journalAtClock is null ? AgeCheckJournal.NotRead : AgeCheckJournal.Read;
        if (needed.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            records = reader.ReadRecords(folder, journalAtClock!.Value, needed, cancellationToken);
            if (records is null) journal = AgeCheckJournal.RecordsNotRead;
        }

        var verdicts = new CachedFileAgeVerdict[paths.Count];
        var byTheJournal = new bool[paths.Count];
        var withNoEarlierRecord = new bool[paths.Count];
        for (var i = 0; i < paths.Count; i++)
        {
            var (outcome, times) = reads[i];
            verdicts[i] = Judge(outcome, times, scanClock, journalAtClock, records);
            byTheJournal[i] = verdicts[i] != CachedFileAgeVerdict.BeforeTheClock
                && NeedsItsRecords(outcome, times, scanClock, journalAtClock);
            withNoEarlierRecord[i] = byTheJournal[i]
                && records is not null
                && ChangeAfter(
                    RecordsOfTheFile(records, times.Journal!.Value.FileReference),
                    journalAtClock!.Value.NextUsn,
                    times.Journal!.Value.Usn) == JournalChangeAfterTheReading.WithNoEarlierRecord;
        }

        return new AgeCheckJudgements(
            verdicts, byTheJournal, withNoEarlierRecord, journal, reads.Select(read => read.Times).ToList());
    }

    /// <summary>
    /// Which of the files <see cref="JudgeEach"/> found before the clock the change journal alone shows
    /// unchanged in their contents and name since <paramref name="journalAtClock"/> was read, for the
    /// scan and the check made just before a Move or Delete to ask once
    /// <see cref="ClockWentBack(TimeProvider, WallClockReading)"/> has answered true, when the times no
    /// longer show it. <paramref name="paths"/> and <paramref name="judged"/> are those
    /// <see cref="JudgeEach"/> was given and returned.
    ///
    /// IN THREE STEPS, AND NO STEP READS A CLOCK OR A FILE'S TIME. Each file before the clock whose
    /// times carried its place in the journal read has a close record written for it now, by the file
    /// at its path being the one whose times were read (<see cref="IFileTimesReader.WriteCloseRecord"/>).
    /// The record carries every reason NTFS has gathered for the file since its first open, a change
    /// made by a writer that has held it open since before the reading included, so a change made since
    /// the reading is either of a kind its open had not gathered, which wrote a record of its own, or
    /// carried by that close record. Then the journal's records are read once for all of them
    /// (<see cref="IFileTimesReader.ReadRecords"/>). Then each is released where none of its records from
    /// the reading on, those after its close record included, carries a change to its contents or name
    /// (<see cref="UnchangedSinceTheReading"/>).
    ///
    /// THE CLOSE RECORDS ARE WRITES TO THE VOLUME'S CHANGE JOURNAL, one for each file the times passed.
    /// Before writing one, Windows writes out any of the file's changes still held in memory, which
    /// records them in the journal too. No file's contents, times or attributes change.
    ///
    /// EVERY OTHER FILE STAYS HELD: one whose times carried no place in the journal read, or a place in
    /// another journal; one whose close record was not written; and every file where the records did
    /// not read, which <see cref="ClockStepRelease.RecordsRead"/> answers false for.
    /// </summary>
    public static ClockStepRelease ReleaseAfterClockStep(
        IFileTimesReader reader,
        string folder,
        IReadOnlyList<string> paths,
        AgeCheckJudgements judged,
        ChangeJournalReading? journalAtClock,
        CancellationToken cancellationToken)
    {
        var released = new bool[paths.Count];
        if (journalAtClock is not { } journal) return new ClockStepRelease(released, RecordsRead: true);

        var closedAt = new (ulong FileReference, long Usn)?[paths.Count];
        var references = new List<ulong>();
        for (var i = 0; i < paths.Count; i++)
        {
            if (judged.Verdicts[i] != CachedFileAgeVerdict.BeforeTheClock
                || judged.Times[i].Journal is not { } place
                || place.JournalId != journal.JournalId)
                continue;

            cancellationToken.ThrowIfCancellationRequested();
            if (reader.WriteCloseRecord(paths[i], place) is not { } usn) continue;
            closedAt[i] = (place.FileReference, usn);
            references.Add(place.FileReference);
        }

        if (references.Count == 0) return new ClockStepRelease(released, RecordsRead: true);

        cancellationToken.ThrowIfCancellationRequested();
        var records = reader.ReadRecords(folder, journal, references, cancellationToken);
        if (records is null) return new ClockStepRelease(released, RecordsRead: false);

        for (var i = 0; i < paths.Count; i++)
        {
            if (closedAt[i] is not { } close) continue;
            released[i] = UnchangedSinceTheReading(
                RecordsOfTheFile(records, close.FileReference), journal.NextUsn, close.Usn);
        }

        return new ClockStepRelease(released, RecordsRead: true);
    }

    /// <summary>
    /// Whether <paramref name="records"/>, one file's records in the order NTFS wrote them
    /// (<see cref="IFileTimesReader.ReadRecords"/>), show its contents and name unchanged since the
    /// journal reading whose next number was <paramref name="nextUsnAtReading"/>: the records are in
    /// increasing order, one is the close record written for it, numbered <paramref name="closeUsn"/>
    /// at or after the reading and carrying USN_REASON_CLOSE, and no record from the reading on
    /// carries any flag of <see cref="ContentsOrNameReasons"/>, those written after the close record
    /// and read with it included.
    ///
    /// CARRIES, NOT BRINGS IN. Every reason a record carries counts, those it shares with the record
    /// before it included, so a change gathered by an open that began before the reading holds the
    /// file. Nothing here reads <see cref="ChangeJournalRecord.WrittenSinceStart"/>, which is worked out
    /// from the system clock.
    /// </summary>
    public static bool UnchangedSinceTheReading(
        IReadOnlyList<ChangeJournalRecord> records,
        long nextUsnAtReading,
        long closeUsn)
    {
        var sawClose = false;
        for (var i = 0; i < records.Count; i++)
        {
            var record = records[i];
            if (i > 0 && records[i - 1].Usn >= record.Usn) return false;
            if (record.Usn < nextUsnAtReading) continue;
            if ((record.Reason & ContentsOrNameReasons) != 0) return false;
            if (record.Usn == closeUsn) sawClose = (record.Reason & Interop.Native.Kernel32.USN_REASON_CLOSE) != 0;
        }

        return sawClose;
    }

    /// <summary>
    /// What the file's times establish against <paramref name="scanClock"/>.
    ///
    /// <see cref="CachedFileAgeVerdict.BeforeTheClock"/> where the reader answered
    /// <see cref="FileTimesRead.Read"/> and the latest of the three times is before the
    /// clock.
    /// <see cref="CachedFileAgeVerdict.NotBeforeTheClock"/> where it is at the clock, or
    /// after it by no more than <see cref="AheadLimit"/>.
    /// <see cref="CachedFileAgeVerdict.Unestablished"/> for every other answer from the
    /// reader, and for a latest time more than <see cref="AheadLimit"/> after the clock.
    /// </summary>
    public static CachedFileAgeVerdict Judge(FileTimesRead outcome, FileTimes times, DateTimeOffset scanClock)
    {
        if (outcome != FileTimesRead.Read) return CachedFileAgeVerdict.Unestablished;

        var beforeTheClock = scanClock.UtcDateTime - Latest(times);
        if (beforeTheClock > TimeSpan.Zero) return CachedFileAgeVerdict.BeforeTheClock;
        return -beforeTheClock > AheadLimit
            ? CachedFileAgeVerdict.Unestablished
            : CachedFileAgeVerdict.NotBeforeTheClock;
    }
}

/// <summary>
/// What <see cref="CachedFileAge.JudgeEach"/> established about a list of files, each array in
/// the list's order.
/// </summary>
/// <param name="Verdicts">The verdict on each file.</param>
/// <param name="ByTheJournal">
/// For each file, whether its times are before the clock and the journal kept it: its records after
/// the journal reading showed a change to its contents or name
/// (<see cref="CachedFileAge.ChangeAfter"/>), or its records did not read.
/// Each such file's verdict is <see cref="CachedFileAgeVerdict.NotBeforeTheClock"/>.
/// </param>
/// <param name="WithNoEarlierRecord">
/// For each file kept by the journal, whether the only record bringing in a change to its contents
/// or name is its first in the journal, with no earlier record of the file left there, and records
/// no creation of it (<see cref="JournalChangeAfterTheReading.WithNoEarlierRecord"/>).
/// </param>
/// <param name="Journal">What the age check had of the change journal.</param>
/// <param name="Times">
/// What the reader answered for each file's times and place in the journal, read where its outcome was
/// <see cref="FileTimesRead.Read"/>, for <see cref="CachedFileAge.ReleaseAfterClockStep"/>.
/// </param>
public sealed record AgeCheckJudgements(
    IReadOnlyList<CachedFileAgeVerdict> Verdicts,
    IReadOnlyList<bool> ByTheJournal,
    IReadOnlyList<bool> WithNoEarlierRecord,
    AgeCheckJournal Journal,
    IReadOnlyList<FileTimes> Times);

/// <summary>
/// What <see cref="CachedFileAge.ReleaseAfterClockStep"/> established, in the order of the files it was
/// given.
/// </summary>
/// <param name="Released">
/// For each file, whether the change journal alone shows its contents and name unchanged since the
/// journal was read. Only a file the times found before the clock can be released.
/// </param>
/// <param name="RecordsRead">
/// False where the journal's records were asked for and did not read, every file then staying held.
/// </param>
public sealed record ClockStepRelease(IReadOnlyList<bool> Released, bool RecordsRead);

/// <summary>
/// What a file's records show of a change to its contents or name after the journal reading
/// (<see cref="CachedFileAge.ChangeAfter"/>).
/// </summary>
public enum JournalChangeAfterTheReading
{
    /// <summary>No record after the reading shows a change to the contents or name.</summary>
    None,

    /// <summary>
    /// A record after the reading shows a change to the contents or name, or the records are not
    /// those the file's handle reported.
    /// </summary>
    ContentsOrName,

    /// <summary>
    /// The only record bringing one in is the file's first in the journal, with no earlier record
    /// of the file left there, and it records no creation of the file. Such a record carries every
    /// reason of its open, so a file opened before the reading and closed after it, whose earlier
    /// records the journal no longer holds, is kept here.
    /// </summary>
    WithNoEarlierRecord,
}

/// <summary>
/// A wall-clock reading taken by <see cref="CachedFileAge.ReadWallClock"/>: the monotonic
/// timestamp just before it, the wall clock, the monotonic timestamp just after it, and how
/// many readings were taken to get it.
/// </summary>
public readonly record struct WallClockReading(long TimestampBefore, DateTimeOffset Wall, long TimestampAfter, int Tries)
{
    /// <summary>How long the reading took, on <paramref name="clock"/>'s monotonic clock.</summary>
    public TimeSpan Width(TimeProvider clock) => clock.GetElapsedTime(TimestampBefore, TimestampAfter);
}

/// <summary>
/// A clock that gives the precise system time apart from the time it answers with, for
/// <see cref="CachedFileAge.ReadWallClock"/>.
/// </summary>
internal interface IPreciseWallClock
{
    /// <summary>The system time, moving between ticks of the system clock.</summary>
    DateTimeOffset GetPreciseUtcNow();
}

/// <summary>
/// What <see cref="CachedFileAge.Judge(FileTimesRead, FileTimes, DateTimeOffset, ChangeJournalReading?, IReadOnlyDictionary{ulong, IReadOnlyList{ChangeJournalRecord}}?)"/>
/// established about one file's times and its place in the change journal. Only
/// <see cref="BeforeTheClock"/> lets the file through.
///
/// THE TWO THAT KEEP IT ARE COUNTED APART. The opt-in report carries the two counts
/// separately, and the command line's held-back Application log entry counts a file
/// whose times were not established and leaves out a file not before the clock, which
/// has a line of its own. The count that keeps the window's all-clear off
/// (<see cref="Models.ScanResult.UnsettledHeldBackCount"/>) takes in both.
/// </summary>
public enum CachedFileAgeVerdict
{
    /// <summary>
    /// The times were not established. The zero, so a verdict nobody set keeps the file
    /// and is spoken of.
    /// </summary>
    Unestablished,

    /// <summary>The latest of the file's times is before the scan's clock.</summary>
    BeforeTheClock,

    /// <summary>
    /// The latest of the file's times is at the scan's clock, or after it by no more than
    /// <see cref="CachedFileAge.AheadLimit"/>, or the change journal holds a record for the
    /// file written after the journal was read just before the clock that shows a change to its
    /// contents or name (<see cref="CachedFileAge.ChangeAfter"/>), or whose records did not read.
    /// </summary>
    NotBeforeTheClock,
}
