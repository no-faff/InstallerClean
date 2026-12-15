using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>
/// Production <see cref="IFileTimesReader"/>: opens the file for its attributes
/// alone and asks the one handle for the file's times, the volume it is on and that
/// volume's file system.
///
/// IT USES THE REAL FILESYSTEM AND TAKES NO <c>IFileSystem</c>, for the reason
/// <see cref="FileIdentityReader"/> gives: a file system's name and the times it
/// keeps are facts about a volume, and there is no abstraction over them to inject.
/// Every failure in here keeps the file back.
///
/// EVERY QUESTION IS PUT TO THE HANDLE, NEVER TO THE PATH. A path can reach a file
/// through junctions, mount points, substituted drives and symbolic links, and its
/// spelling says nothing reliable about which volume the file is on. The handle is
/// opened after all of that has been followed, so the volume it answers for is the
/// file's own.
/// </summary>
internal sealed class FileTimesReader : IFileTimesReader
{
    // Room for a volume GUID path and far more of the file's path than a file
    // directly in the cache folder has, so the retry below is for the unexpected.
    private const int FinalPathBufferLength = 512;

    // MAX_PATH + 1, the size Win32 documents for the file-system name buffer.
    private const int FileSystemNameBufferLength = 261;

    private const string VolumeGuidPrefix = @"\\?\Volume{";

    /// <inheritdoc />
    public FileTimesRead ReadOutcome(string path, out FileTimes times)
    {
        times = default;
        if (string.IsNullOrEmpty(path)) return FileTimesRead.NotAPath;

        try
        {
            // FILE_READ_ATTRIBUTES and every share flag. The right asked for is
            // outside the data-sharing check, so this open does not fail on a file
            // Windows Installer holds, and while it is open another process can still
            // open the file and delete it. What it does hold off is a rename that
            // would replace the file: Windows refuses that while this handle is open.
            // The handle is closed when this method returns.
            //
            // FILE_FLAG_OPEN_REPARSE_POINT so a link is opened as itself rather than
            // followed, and reported below. FILE_FLAG_BACKUP_SEMANTICS so a path that
            // turns out to name a directory opens and is reported below, rather than
            // failing as a refusal.
            using var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path),
                Kernel32.FILE_READ_ATTRIBUTES,
                Kernel32.FILE_SHARE_ALL,
                IntPtr.Zero,
                Kernel32.OPEN_EXISTING,
                Kernel32.FILE_FLAG_OPEN_REPARSE_POINT | Kernel32.FILE_FLAG_BACKUP_SEMANTICS,
                IntPtr.Zero);

            if (handle.IsInvalid)
            {
                // Read at once and only on this branch; StorageHelpers.OpenForMetadata says why.
                var error = Marshal.GetLastWin32Error();
                return error is Kernel32.ERROR_FILE_NOT_FOUND or Kernel32.ERROR_PATH_NOT_FOUND
                    ? FileTimesRead.NamesNothing
                    : FileTimesRead.OpenRefused;
            }

            // Every question is asked before any answer is judged, so that what the
            // answers mean is decided in one place that takes no handle. Each call
            // reads and none of them changes anything.
            var basicRead = Kernel32.GetFileBasicInfoByHandle(
                handle,
                Kernel32.FileBasicInfo,
                out var basic,
                (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.FILE_BASIC_INFO>());
            var volume = VolumeOf(handle);

            var outcome = Classify(
                new HandleAnswers(
                    basicRead ? basic : null,
                    volume,
                    volume is null ? DriveType.Unknown : StorageHelpers.GetDriveKind(volume),
                    FileSystemOf(handle)),
                out times);

            // The file's place in the journal is read on the same handle, after the times,
            // and only for a file whose times are an answer. The journal is asked on this
            // handle too, so the number is compared only with the journal it belongs to.
            if (outcome == FileTimesRead.Read)
                times = times with { Journal = JournalPositionOf(handle) };
            return outcome;
        }
        catch
        {
            return FileTimesRead.Faulted;
        }
    }

    /// <inheritdoc />
    public ChangeJournalReading? ReadJournal(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;

        try
        {
            // The journal asked on the folder's own handle: a handle to the volume answers
            // only where it was opened for reading. The open follows a junction or a mount
            // point at the folder, unlike ReadOutcome's, so the journal read is that of the
            // volume holding the folder's files, the one each file's handle reports.
            using var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path),
                Kernel32.FILE_READ_ATTRIBUTES,
                Kernel32.FILE_SHARE_ALL,
                IntPtr.Zero,
                Kernel32.OPEN_EXISTING,
                Kernel32.FILE_FLAG_BACKUP_SEMANTICS,
                IntPtr.Zero);
            return handle.IsInvalid ? null : JournalOf(handle);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// The change journal of the volume holding the file behind <paramref name="handle"/>, or
    /// null where the call fails, the journal not being active among the reasons, or answers
    /// too few bytes to hold the journal's next number.
    /// </summary>
    private static ChangeJournalReading? JournalOf(Microsoft.Win32.SafeHandles.SafeFileHandle handle)
    {
        if (!Kernel32.QueryUsnJournal(
                handle, Kernel32.FSCTL_QUERY_USN_JOURNAL, IntPtr.Zero, 0, out var data,
                (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.USN_JOURNAL_DATA_V2>(),
                out var returned, IntPtr.Zero)
            || returned < Kernel32.UsnJournalDataThroughNextUsn)
            return null;

        return new ChangeJournalReading(data.UsnJournalID, data.NextUsn);
    }

    /// <summary>
    /// The journal the file behind <paramref name="handle"/> belongs to and the number of the
    /// last record written for it, or null where either read fails or the record is not a
    /// version 2 record.
    /// </summary>
    private static FileJournalPosition? JournalPositionOf(Microsoft.Win32.SafeHandles.SafeFileHandle handle)
    {
        if (JournalOf(handle) is not { } journal) return null;

        // Asked for a version 2 record, and asked again with no input where that is refused:
        // Windows before Windows 8 takes no input and writes a version 2 record.
        var record = new byte[Kernel32.UsnRecordV2BufferLength];
        var version = new Kernel32.READ_FILE_USN_DATA { MinMajorVersion = 2, MaxMajorVersion = 2 };
        if (!Kernel32.ReadFileUsnData(
                handle, Kernel32.FSCTL_READ_FILE_USN_DATA, in version,
                (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.READ_FILE_USN_DATA>(),
                record, (uint)record.Length, out var returned, IntPtr.Zero)
            && !Kernel32.ReadFileUsnDataWithNoInput(
                handle, Kernel32.FSCTL_READ_FILE_USN_DATA, IntPtr.Zero, 0,
                record, (uint)record.Length, out returned, IntPtr.Zero))
            return null;

        return returned <= record.Length && RecordAt(record, 0, (int)returned) is { } read
            ? new FileJournalPosition(journal.JournalId, read.Usn, read.FileReference)
            : null;
    }

    /// <inheritdoc />
    public IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? ReadRecords(
        string path, ChangeJournalReading reading, IReadOnlyCollection<ulong> fileReferences,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(path)) return null;

        try
        {
            // The volume named by the folder's own handle, opened as ReadJournal opens the
            // folder, so the records are those of the journal each file's handle reports.
            string? volume;
            using (var folder = Kernel32.CreateFile(
                       FullPaths.ForWindowsCall(path),
                       Kernel32.FILE_READ_ATTRIBUTES,
                       Kernel32.FILE_SHARE_ALL,
                       IntPtr.Zero,
                       Kernel32.OPEN_EXISTING,
                       Kernel32.FILE_FLAG_BACKUP_SEMANTICS,
                       IntPtr.Zero))
            {
                if (folder.IsInvalid) return null;
                volume = VolumeOf(folder);
            }

            if (volume is null) return null;

            // The volume itself, \\?\Volume{guid} with no trailing backslash, opened for
            // reading: FSCTL_READ_USN_JOURNAL answers on no other handle. Every share flag,
            // so the open shuts nobody out of the volume.
            using var device = Kernel32.CreateFile(
                volume.TrimEnd('\\'),
                Kernel32.GENERIC_READ,
                Kernel32.FILE_SHARE_ALL,
                IntPtr.Zero,
                Kernel32.OPEN_EXISTING,
                0,
                IntPtr.Zero);
            if (device.IsInvalid) return null;

            return RecordsOf(device, reading, fileReferences, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc />
    public long? WriteCloseRecord(string path, FileJournalPosition expected)
    {
        if (string.IsNullOrEmpty(path)) return null;

        try
        {
            // Opened as ReadOutcome opens the file, for the reasons given there: the open does not
            // fail on a file Windows Installer holds, and a link is opened as itself.
            using var handle = Kernel32.CreateFile(
                FullPaths.ForWindowsCall(path),
                Kernel32.FILE_READ_ATTRIBUTES,
                Kernel32.FILE_SHARE_ALL,
                IntPtr.Zero,
                Kernel32.OPEN_EXISTING,
                Kernel32.FILE_FLAG_OPEN_REPARSE_POINT | Kernel32.FILE_FLAG_BACKUP_SEMANTICS,
                IntPtr.Zero);
            if (handle.IsInvalid) return null;

            // The file at the path now must be the one whose times were read: another file put
            // there under the name since carries another reference, and a record written for it
            // says nothing about the first.
            if (JournalPositionOf(handle) is not { } place
                || place.JournalId != expected.JournalId
                || place.FileReference != expected.FileReference)
                return null;

            if (!Kernel32.WriteUsnCloseRecord(
                    handle, Kernel32.FSCTL_WRITE_USN_CLOSE_RECORD, IntPtr.Zero, 0, out var usn,
                    sizeof(long), out var returned, IntPtr.Zero)
                || returned < sizeof(long)
                || usn <= place.Usn)
                return null;

            return usn;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// How many bytes each FSCTL_READ_USN_JOURNAL call is given for the records it returns.
    /// </summary>
    private const int JournalReadBufferLength = 64 * 1024;

    /// <summary>
    /// The records <see cref="ReadRecords"/> answers with, read on <paramref name="device"/>, a
    /// handle to the volume opened for reading, from the journal's first record to the next
    /// number it reports as the read starts.
    ///
    /// NULL UNLESS EVERY RECORD READS. The journal must be the one <paramref name="reading"/>
    /// read, and must still hold every record from that reading's next number on, or a record
    /// written after the reading could be gone unread. Each call must return a whole number of
    /// whole version 2 records in increasing order and move the read on. A record past the
    /// next number reported as the read starts is ignored: it was written after every file's
    /// times were read. A scan's files are judged again by the check made just before a Move or
    /// Delete, which reads the journal again.
    ///
    /// THE MOMENT WINDOWS LAST STARTED is the system time less the time since it started, read
    /// once, and each record is marked as written after it or not
    /// (<see cref="ChangeJournalRecord.WrittenSinceStart"/>).
    /// </summary>
    private static IReadOnlyDictionary<ulong, IReadOnlyList<ChangeJournalRecord>>? RecordsOf(
        Microsoft.Win32.SafeHandles.SafeFileHandle device,
        ChangeJournalReading reading,
        IReadOnlyCollection<ulong> fileReferences,
        CancellationToken cancellationToken)
    {
        if (!Kernel32.QueryUsnJournal(
                device, Kernel32.FSCTL_QUERY_USN_JOURNAL, IntPtr.Zero, 0, out var journal,
                (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.USN_JOURNAL_DATA_V2>(),
                out var queried, IntPtr.Zero)
            || queried < Kernel32.UsnJournalDataThroughNextUsn
            || journal.UsnJournalID != reading.JournalId
            || journal.FirstUsn > reading.NextUsn)
            return null;

        var wanted = new HashSet<ulong>(fileReferences);
        var before = new Dictionary<ulong, ChangeJournalRecord>();
        var since = new Dictionary<ulong, List<ChangeJournalRecord>>();
        var end = journal.NextUsn;
        var buffer = new byte[JournalReadBufferLength];
        var input = new Kernel32.READ_USN_JOURNAL_DATA_V0
        {
            StartUsn = journal.FirstUsn,
            ReasonMask = 0xFFFFFFFF,
            UsnJournalID = reading.JournalId,
        };
        var lastUsn = -1L;
        Kernel32.GetSystemTimeAsFileTime(out var now);
        var started = now - (long)Kernel32.GetTickCount64() * TimeSpan.TicksPerMillisecond;

        while (input.StartUsn < end)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!Kernel32.ReadUsnJournal(
                    device, Kernel32.FSCTL_READ_USN_JOURNAL, in input,
                    (uint)System.Runtime.CompilerServices.Unsafe.SizeOf<Kernel32.READ_USN_JOURNAL_DATA_V0>(),
                    buffer, (uint)buffer.Length, out var returned, IntPtr.Zero)
                || returned < sizeof(long)
                || returned > buffer.Length)
                return null;

            var next = BitConverter.ToInt64(buffer, 0);
            if (next <= input.StartUsn) return null;

            for (var at = sizeof(long); at < returned;)
            {
                if (RecordAt(buffer, at, (int)returned) is not { } record || record.Usn <= lastUsn) return null;
                lastUsn = record.Usn;
                at += record.Length;

                if (record.Usn >= end || !wanted.Contains(record.FileReference)) continue;
                var entry = new ChangeJournalRecord(record.Usn, record.Reason, record.TimeStamp > started);
                if (record.Usn < reading.NextUsn)
                    before[record.FileReference] = entry;
                else if (since.TryGetValue(record.FileReference, out var list))
                    list.Add(entry);
                else
                    since[record.FileReference] = new List<ChangeJournalRecord> { entry };
            }

            input.StartUsn = next;
        }

        var records = new Dictionary<ulong, IReadOnlyList<ChangeJournalRecord>>();
        foreach (var reference in wanted)
        {
            var list = new List<ChangeJournalRecord>();
            if (before.TryGetValue(reference, out var last)) list.Add(last);
            if (since.TryGetValue(reference, out var after)) list.AddRange(after);
            if (list.Count > 0) records[reference] = list;
        }

        return records;
    }

    /// <summary>
    /// The fields the age check reads from a USN_RECORD_V2: its length in bytes, the file
    /// reference number of the file it is about, its number, its time stamp (a FILETIME in UTC)
    /// and its reasons.
    /// </summary>
    internal readonly record struct UsnRecordV2(int Length, ulong FileReference, long Usn, long TimeStamp, uint Reason);

    /// <summary>
    /// The USN_RECORD_V2 at <paramref name="offset"/> in <paramref name="buffer"/>, whose bytes
    /// up to <paramref name="end"/> were written, or null where it is not a whole version 2
    /// record: too few bytes to reach its reasons, a length that does not reach them or runs
    /// past <paramref name="end"/>, another version, or a negative number.
    /// </summary>
    internal static UsnRecordV2? RecordAt(byte[] buffer, int offset, int end)
    {
        if (offset < 0 || end > buffer.Length || end - offset < Kernel32.UsnRecordV2ThroughReason) return null;

        var length = BitConverter.ToUInt32(buffer, offset + Kernel32.UsnRecordV2LengthOffset);
        if (length < Kernel32.UsnRecordV2ThroughReason || length > end - offset) return null;
        if (BitConverter.ToUInt16(buffer, offset + Kernel32.UsnRecordV2MajorVersionOffset) != 2) return null;

        var usn = BitConverter.ToInt64(buffer, offset + Kernel32.UsnRecordV2UsnOffset);
        if (usn < 0) return null;

        return new UsnRecordV2(
            (int)length,
            BitConverter.ToUInt64(buffer, offset + Kernel32.UsnRecordV2FileReferenceOffset),
            usn,
            BitConverter.ToInt64(buffer, offset + Kernel32.UsnRecordV2TimeStampOffset),
            BitConverter.ToUInt32(buffer, offset + Kernel32.UsnRecordV2ReasonOffset));
    }

    /// <summary>
    /// What Windows answered about the file behind one open handle, before anything is
    /// concluded from it.
    /// </summary>
    /// <param name="Basic">The file's times and attributes, or null where the call failed.</param>
    /// <param name="VolumeRoot">
    /// The <c>\\?\Volume{guid}\</c> root of the volume holding the file, or null where
    /// the handle yields none.
    /// </param>
    /// <param name="DriveKind">That volume's drive type. Not read where there is no root.</param>
    /// <param name="FileSystemName">
    /// The name of that volume's file system, or null where the call failed.
    /// </param>
    internal readonly record struct HandleAnswers(
        Kernel32.FILE_BASIC_INFO? Basic,
        string? VolumeRoot,
        DriveType DriveKind,
        string? FileSystemName);

    /// <summary>
    /// What the answers establish, and the file's times where they establish all of it.
    ///
    /// <see cref="FileTimesRead.Read"/> ONLY FOR A PLAIN FILE WHOSE THREE TIMES ARE
    /// READABLE AND WHOSE CHANGE TIME IS NOT ZERO, ON A VOLUME NAMED BY A GUID PATH, OF A
    /// FIXED DRIVE, WHOSE FILE SYSTEM IS EXACTLY NTFS. Any answer missing or different
    /// keeps the file back, and the checks run in that order, so the first one short
    /// names the outcome.
    /// </summary>
    internal static FileTimesRead Classify(HandleAnswers answers, out FileTimes times)
    {
        times = default;

        if (answers.Basic is not { } basic) return FileTimesRead.TimesUnavailable;

        if ((basic.FileAttributes & (Kernel32.FILE_ATTRIBUTE_REPARSE_POINT | FileAttributeDirectory)) != 0)
            return FileTimesRead.NotAPlainFile;

        // A change time of zero is NTFS not answering rather than a file last
        // changed in 1601, and a negative value is not a time at all. Either
        // would read as a very old file, so both are refused here.
        if (!TryFromFileTime(basic.ChangeTime, out var change)
            || basic.ChangeTime == 0
            || !TryFromFileTime(basic.CreationTime, out var creation)
            || !TryFromFileTime(basic.LastWriteTime, out var lastWrite))
            return FileTimesRead.TimesUnavailable;

        if (answers.VolumeRoot is null) return FileTimesRead.VolumeUnestablished;

        if (answers.DriveKind != DriveType.Fixed) return FileTimesRead.NotAFixedVolume;

        if (answers.FileSystemName is null) return FileTimesRead.VolumeUnestablished;

        // Exactly NTFS. Any other name, ReFS included, keeps the file back.
        if (!string.Equals(answers.FileSystemName, "NTFS", StringComparison.Ordinal))
            return FileTimesRead.NotNtfs;

        times = new FileTimes(creation, lastWrite, change);
        return FileTimesRead.Read;
    }

    /// <summary>
    /// The name of the file system on the volume holding the file behind
    /// <paramref name="handle"/>, or null where the call fails.
    /// </summary>
    private static string? FileSystemOf(Microsoft.Win32.SafeHandles.SafeFileHandle handle)
    {
        var fileSystem = new char[FileSystemNameBufferLength];
        if (!Kernel32.GetVolumeInformationByHandle(
                handle, IntPtr.Zero, 0, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero,
                fileSystem, (uint)fileSystem.Length))
            return null;

        var end = Array.IndexOf(fileSystem, '\0');
        return new string(fileSystem, 0, end < 0 ? fileSystem.Length : end);
    }

    // FILE_ATTRIBUTE_DIRECTORY. Declared here rather than in Kernel32 because this
    // is its only reader.
    private const uint FileAttributeDirectory = 0x10;

    /// <summary>
    /// The GUID path of the volume holding the file behind <paramref name="handle"/>,
    /// <c>\\?\Volume{guid}\</c>, or null where the handle yields none.
    ///
    /// NULL FOR ANYTHING BUT A GUID PATH, and that is what makes it safe to build on.
    /// A local volume has one. A call that fails, and an answer of any other shape,
    /// both come back null, and the file is kept.
    /// </summary>
    internal static string? VolumeOf(Microsoft.Win32.SafeHandles.SafeFileHandle handle)
    {
        var buffer = new char[FinalPathBufferLength];
        var length = Kernel32.GetFinalPathNameByHandle(
            handle, buffer, (uint)buffer.Length, Kernel32.VOLUME_NAME_GUID);
        if (length == 0) return null;
        if (length >= buffer.Length)
        {
            // Too small: the required size, terminator included, was returned.
            buffer = new char[length];
            length = Kernel32.GetFinalPathNameByHandle(
                handle, buffer, (uint)buffer.Length, Kernel32.VOLUME_NAME_GUID);
            if (length == 0 || length >= buffer.Length) return null;
        }

        return VolumeRoot(new string(buffer, 0, (int)length));
    }

    /// <summary>
    /// The <c>\\?\Volume{guid}\</c> root at the start of <paramref name="finalPath"/>,
    /// or null where it does not start with one.
    /// </summary>
    internal static string? VolumeRoot(string finalPath)
    {
        if (!finalPath.StartsWith(VolumeGuidPrefix, StringComparison.OrdinalIgnoreCase))
            return null;

        var close = finalPath.IndexOfOrdinal("}\\", VolumeGuidPrefix.Length, StringComparison.Ordinal);
        return close < 0 ? null : finalPath.Substring(0, close + 2);
    }

    private static bool TryFromFileTime(long fileTime, out DateTime value)
    {
        value = default;
        if (fileTime < 0 || fileTime > DateTime.MaxValue.ToFileTimeUtc()) return false;
        value = DateTime.FromFileTimeUtc(fileTime);
        return true;
    }
}
