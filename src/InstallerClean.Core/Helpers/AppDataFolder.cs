using System.Text;
using InstallerClean.Interop.Native;
using InstallerClean.Resources;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Helpers;

/// <summary>
/// The app's own folder for the Windows account it runs as,
/// <c>%LOCALAPPDATA%\InstallerClean</c>, which holds settings.json, last-run.json and
/// crash.log. Version 3.8.0 also keeps newest-version-run.txt here, which
/// <see cref="RemoveNewestVersionRecord()"/> deletes. The first time a process asks for
/// <see cref="Location"/>, <c>%LOCALAPPDATA%\NoFaff\InstallerClean</c>, where earlier
/// versions keep their files, is moved here, so every caller is answered with the folder
/// its files are actually in.
/// </summary>
/// <remarks>
/// The move happens inside the first ask rather than in either host's startup, so it
/// has happened before the first read or write whichever runs first: the window, the
/// command line, a read-only /s run that does not take the single-instance mutex, or a
/// crash handler. A static initialiser reading <see cref="CrashLog.LogPath"/> is one
/// such ask.
///
/// Where the move cannot be made, the answer is the earlier folder, so nothing the app
/// wrote is left behind in a folder it no longer reads, and the next process to start
/// tries again.
/// </remarks>
internal static class AppDataFolder
{
    internal const string FolderName = "InstallerClean";
    internal const string EarlierParentName = "NoFaff";
    internal const string NewestVersionRunFileName = "newest-version-run.txt";

    // Twice CrashLog.MaxBytes, the size at which a write first moves the log aside to its
    // archive. An earlier log past this is not added to the kept one.
    private const long MaxMergedLogBytes = 2 * CrashLog.MaxBytes;

    private static readonly string[] NoFaffNames = [EarlierParentName];

    private static readonly Lazy<Settled> First = new(
        () => Settle(KnownFolders.GetPath(Environment.SpecialFolder.LocalApplicationData)));

    private static int _failureRecorded;

    private static int _linkNoticed;

    /// <summary>
    /// The folder the app's own files are in. The first call in a process settles it
    /// and moves the earlier folder across; every later call returns the same answer.
    /// </summary>
    internal static string Location
    {
        get
        {
            var settled = First.Value;

            // Written here rather than inside Settle, because CrashLog asks for this
            // folder and Lazy throws on an ask made while its value is being made. The
            // flag is set before the write, so the write's own ask returns at once.
            if (settled.Failure is { } failure && Interlocked.Exchange(ref _failureRecorded, 1) == 0)
                CrashLog.TryWrite(failure);

            return settled.Folder;
        }
    }

    /// <summary>
    /// A handle on the folder holding <paramref name="file"/>, one of the app's own files,
    /// for the writes made to it, with the folder made where it is not there. Null where the
    /// folder, or a NoFaff folder holding it, is a junction or a symbolic link, and the
    /// first such answer in a process writes the Application log a warning naming the
    /// linked folder. Throws where the folder cannot be opened or made for another reason.
    /// </summary>
    /// <remarks>
    /// The app runs elevated and the folder is writable by the account's unelevated
    /// processes, so a link in its place would point a write somewhere else. What is
    /// written through the answer is written by name inside it (<see cref="DirectoryGuard"/>).
    /// The files are read by their paths, through a link where there is one.
    /// </remarks>
    internal static SafeFileHandle? OpenFolderToWrite(string file)
    {
        var folder = PathText.GetDirectoryName(FullPaths.GetFullPath(file))
            ?? throw new IOException($"The path '{file}' names no folder.");
        var opened = OpenOwnFolder(folder, create: true, out var linked);

        // The flag is set before the write: a write the Application log refuses is
        // recorded in crash.log, which comes back here.
        if (opened is null && Interlocked.Exchange(ref _linkNoticed, 1) == 0)
        {
            EventLogWriter.Write(
                CliEventClass.AppFolderLinkedNotice,
                () => MachineCulture.English(() => string.Format(Strings.Cli_EventLogAppFolderLinked, linked)));
        }
        return opened;
    }

    /// <summary>
    /// Forgets that this process has written the linked folder's entry, so a test sees the
    /// entry its own writes make. Nothing in the app calls it.
    /// </summary>
    internal static void ForgetLinkNotice() => Interlocked.Exchange(ref _linkNoticed, 0);

    /// <summary>
    /// The folder at <paramref name="folder"/>, opened without following a link in it or in
    /// a NoFaff folder holding it: the folder above those is opened by its path, following a
    /// link, and each of them by name through the handle on the one above. With
    /// <paramref name="create"/>, a folder not there is made. Null where one of them is a
    /// link, with its path in <paramref name="linked"/>. Throws where the folder cannot be
    /// opened or made.
    /// </summary>
    private static SafeFileHandle? OpenOwnFolder(string folder, bool create, out string? linked)
    {
        linked = null;
        var above = PathText.GetDirectoryName(folder);
        if (above is not { Length: > 0 })
            return OpenLocalAppData(folder);

        var underNoFaff = PathText.GetFileName(above).Equals(EarlierParentName, StringComparison.OrdinalIgnoreCase);
        var root = underNoFaff ? PathText.GetDirectoryName(above) ?? above : above;
        if (create) FrameworkDirectory.CreateDirectory(root);

        using var top = OpenLocalAppData(root);
        using var noFaff = underNoFaff ? OpenUnlinked(top, above, create) : null;
        if (underNoFaff && noFaff is null)
        {
            linked = above;
            return null;
        }
        var own = OpenUnlinked(noFaff ?? top, folder, create);
        if (own is null) linked = folder;
        return own;
    }

    /// <summary>
    /// The folder at <paramref name="path"/>, opened by its name inside
    /// <paramref name="above"/> without following a link, and made there with
    /// <paramref name="create"/>. Null where it is a link. Throws where it cannot be opened
    /// or made.
    /// </summary>
    private static SafeFileHandle? OpenUnlinked(SafeFileHandle above, string path, bool create)
    {
        var folder = DirectoryGuard.OpenOrMakeChildFolderNoFollow(
            above, PathText.GetFileName(path), create, out var isLink, out var failureCode);
        if (folder is not null || isLink) return folder;
        throw Win32Marshal.GetExceptionForWin32Error(failureCode, path);
    }

    /// <summary>
    /// Deletes 3.8.0's newest-version-run.txt from <see cref="Location"/> where it is
    /// there. Never throws. A file that cannot be deleted stays for the next start.
    /// </summary>
    internal static void RemoveNewestVersionRecord() => RemoveNewestVersionRecord(Location);

    /// <summary>
    /// <see cref="RemoveNewestVersionRecord()"/> with <paramref name="folder"/> as the
    /// app's folder.
    /// </summary>
    /// <remarks>
    /// Nothing is deleted through a junction or a symbolic link. This process runs
    /// elevated and the folder is writable by the account's unelevated processes, so
    /// the folder, a NoFaff folder holding it and the file are each opened through the
    /// handle on the folder above without following a link, and the file is deleted
    /// through its own handle. A relative folder, which is what <see cref="Settle"/>
    /// answers with where there is no profile folder, is left alone.
    /// </remarks>
    internal static void RemoveNewestVersionRecord(string folder)
    {
        try
        {
            if (!PathText.IsPathRooted(folder)) return;
            using var own = OpenOwnFolder(folder, create: false, out _);
            if (own is null) return;

            DirectoryGuard.TryRemoveChildFile(own, NewestVersionRunFileName);
        }
        catch (Exception)
        {
            // Left for the next start.
        }
    }

    /// <summary>
    /// Which folder the app's files are in, and what went wrong on the way if anything
    /// did. <paramref name="Failure"/> is for the crash log and changes nothing about
    /// the answer.
    /// </summary>
    internal readonly record struct Settled(string Folder, Exception? Failure);

    /// <summary>
    /// The acts <see cref="Settle"/> makes on files and folders. A test is told which one
    /// is about to be made, to change what is on disk after the checks ahead of it.
    /// </summary>
    internal enum SettleStep
    {
        /// <summary>The earlier folder is about to be renamed whole.</summary>
        Rename,

        /// <summary>The two folders are about to be merged.</summary>
        Merge,

        /// <summary>One file of the earlier folder is about to be moved or deleted.</summary>
        Entry,

        /// <summary>The claimed crash.log is about to be read and added to the kept one.</summary>
        Append,

        /// <summary>A folder is about to be removed where it is empty.</summary>
        Remove,

        /// <summary>A log's open, refused for another handle on the file, is about to be tried again.</summary>
        Retry,
    }

    /// <summary>
    /// Moves <c>NoFaff\InstallerClean</c> under <paramref name="localAppData"/> to
    /// <c>InstallerClean</c> under it and answers with the folder the files are in.
    /// Never throws.
    /// </summary>
    /// <remarks>
    /// <para>The usual case is one rename of the whole folder. With no link in the way,
    /// both folders are on the volume holding <paramref name="localAppData"/>, so the
    /// rename either moves every file or moves none, and the emptied NoFaff folder is
    /// then removed unless something else is in it.</para>
    ///
    /// <para>Where both folders exist, as they do after an older version has been run
    /// again and made its folder anew, each file only in the earlier folder is renamed
    /// across. Where a name is in both, the copy in <c>InstallerClean</c> is kept and
    /// the earlier one deleted, except crash.log, whose entries are added to the end of
    /// the kept log. The kept settings.json and last-run.json are a pair: the settings
    /// record whether that report has been sent.</para>
    ///
    /// <para>Settle moves, deletes and writes nothing through a junction or a symbolic
    /// link. This process runs elevated and the folders are writable by the account's
    /// unelevated processes, so a link in either folder's place would point the moves and deletes
    /// somewhere else. Where NoFaff or either folder is a link, or its attributes cannot
    /// be read, nothing is touched and the answer is the earlier folder wherever there
    /// is one. A link or a subfolder inside the earlier folder stays where it is, and so
    /// does the earlier folder around it.</para>
    ///
    /// <para>Nothing is added where either log is a hard link, and an earlier log that is
    /// one is not read. Both are held sharing no delete while that is asked and acted on,
    /// so neither can lose a name in between.</para>
    ///
    /// <para>A link can be put in a folder's place after it has been checked, so the checks
    /// only choose the answer. Every act is made through handles: the local application data
    /// folder is opened by its path, following a link, and each folder and file below it
    /// through the handle on the folder above, without following one
    /// (<see cref="DirectoryGuard"/>).</para>
    ///
    /// <para>Two processes can run this at once, and each step is a rename that only
    /// one of them can make. The loser of the whole-folder rename finds the earlier
    /// folder gone and answers with the new one, and a crash.log is renamed to a name
    /// of its own before its entries are added, so the entries are added once.</para>
    /// </remarks>
    /// <param name="localAppData">The account's local application data folder.</param>
    /// <param name="beforeStepForTests">Called before each act with the path it is on. Null in the app.</param>
    internal static Settled Settle(
        string localAppData, Action<SettleStep, string>? beforeStepForTests = null)
    {
        var current = PathText.Combine(localAppData, FolderName);

        // No profile folder to answer from, which KnownFolders reports as an empty
        // string. The relative path is returned as the callers would build it, and
        // nothing is moved relative to the working folder.
        if (string.IsNullOrEmpty(localAppData))
            return new Settled(current, null);

        var parent = PathText.Combine(localAppData, EarlierParentName);
        var earlier = PathText.Combine(parent, FolderName);
        var failures = new List<Exception>();

        try
        {
            if (!IsPlainFolder(parent, failures))
                return Answer(FrameworkDirectory.Exists(earlier) ? earlier : current, failures);

            if (!FrameworkDirectory.Exists(earlier))
            {
                RemoveIfEmpty(localAppData, NoFaffNames, beforeStepForTests);
                return Answer(current, failures);
            }

            if (!IsPlainFolder(earlier, failures) || !IsPlainFolder(current, failures))
                return Answer(earlier, failures);

            if (!FrameworkDirectory.Exists(current))
            {
                try
                {
                    beforeStepForTests?.Invoke(SettleStep.Rename, earlier);
                    RenameEarlierFolder(localAppData, parent, earlier, current);
                    RemoveIfEmpty(localAppData, NoFaffNames, beforeStepForTests);
                    return Answer(current, failures);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
                {
                    // Another process may have renamed it first, or made the new folder
                    // in between. Where neither happened the rename was refused, by a
                    // file held open inside the folder for one, and every file is still
                    // where it was.
                    if (!FrameworkDirectory.Exists(earlier))
                        return Answer(current, failures);
                    if (!FrameworkDirectory.Exists(current))
                    {
                        failures.Add(ex);
                        return Answer(earlier, failures);
                    }
                    if (!IsPlainFolder(current, failures))
                        return Answer(earlier, failures);
                }
            }

            beforeStepForTests?.Invoke(SettleStep.Merge, earlier);
            try
            {
                Merge(localAppData, parent, earlier, current, failures, beforeStepForTests);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // A folder that has become a link since the checks above is answered for as
                // one they find: nothing more is touched.
                if (IsPlainFolder(parent, failures) && IsPlainFolder(earlier, failures)
                    && IsPlainFolder(current, failures))
                    throw;
                failures.Add(ex);
                return Answer(earlier, failures);
            }

            RemoveIfEmpty(localAppData, [EarlierParentName, FolderName], beforeStepForTests);
            RemoveIfEmpty(localAppData, NoFaffNames, beforeStepForTests);
            return Answer(current, failures);
        }
        catch (Exception ex)
        {
            // Whatever this was, the answer is the folder the files are in now.
            failures.Add(ex);
            string folder;
            try { folder = FrameworkDirectory.Exists(current) || !FrameworkDirectory.Exists(earlier) ? current : earlier; }
            catch { folder = earlier; }
            return Answer(folder, failures);
        }
    }

    private static Settled Answer(string folder, List<Exception> failures) => new(
        folder,
        failures.Count switch
        {
            0 => null,
            1 => failures[0],
            _ => new AggregateException(
                "Moving the app's folder to " + folder + " met more than one failure.", failures),
        });

    /// <summary>
    /// True where <paramref name="path"/> is a real folder or names nothing. A link, or
    /// attributes that could not be read, is false, and the read's exception goes into
    /// <paramref name="failures"/>.
    /// </summary>
    private static bool IsPlainFolder(string path, List<Exception> failures)
    {
        var check = StorageHelpers.CheckReparsePoint(path, out var error);
        if (error is not null) failures.Add(error);
        return check == StorageHelpers.ReparseCheck.No;
    }

    private static SafeFileHandle OpenLocalAppData(string localAppData) =>
        DirectoryGuard.OpenDirectoryFollow(localAppData, out var failureCode)
        ?? throw Win32Marshal.GetExceptionForWin32Error(failureCode, localAppData);

    /// <summary>
    /// The folder at <paramref name="path"/>, opened by its name inside
    /// <paramref name="above"/>, the folder holding it, with <paramref name="access"/> and
    /// without following a link. Throws where it is not there as a plain folder or cannot be
    /// opened.
    /// </summary>
    private static SafeFileHandle OpenFolder(
        SafeFileHandle above, string path, uint access = Ntdll.FILE_GENERIC_READ)
    {
        var folder = DirectoryGuard.OpenChildFolderNoFollow(
            above, PathText.GetFileName(path), access, out var status);
        if (folder is not null) return folder;
        if (status < 0)
        {
            // A folder that is not there is a DirectoryNotFoundException.
            var code = (int)Ntdll.RtlNtStatusToDosError(status);
            throw Win32Marshal.GetExceptionForWin32Error(
                code == Kernel32.ERROR_FILE_NOT_FOUND ? Kernel32.ERROR_PATH_NOT_FOUND : code, path);
        }
        throw new IOException($"The folder '{path}' is a link, or its attributes could not be read.");
    }

    private static void RenameEarlierFolder(string localAppData, string parent, string earlier, string current)
    {
        using var root = OpenLocalAppData(localAppData);
        using var noFaff = OpenFolder(root, parent);
        using var folder = OpenFolder(noFaff, earlier, Ntdll.DELETE | Kernel32.FILE_READ_ATTRIBUTES);
        if (DirectoryGuard.RenameByHandle(folder, root, FolderName, out var failureCode))
            return;

        // The exceptions .NET 10's Directory.Move gives: access denied is an IOException
        // naming the folder, and a name already taken names the destination.
        if (failureCode == Kernel32.ERROR_ACCESS_DENIED)
            throw new IOException(
                $"Access to the path '{earlier}' is denied.", Win32Marshal.MakeHRFromErrorCode(failureCode));
        throw Win32Marshal.GetExceptionForWin32Error(
            failureCode, failureCode == Kernel32.ERROR_ALREADY_EXISTS ? current : earlier);
    }

    /// <summary>
    /// Renames the file <paramref name="name"/> in <paramref name="from"/> to
    /// <paramref name="newName"/> in <paramref name="into"/>, replacing nothing, through a
    /// handle sharing <paramref name="share"/>. An open refused with a sharing violation is
    /// tried again for a moment (<see cref="StorageHelpers.OpenWhenFree"/>), as a handle on a
    /// log shares no delete while it is held.
    /// </summary>
    private static bool TryMoveFile(
        SafeFileHandle from, string name, SafeFileHandle into, string newName, uint share,
        Action? beforeRetryForTests, out int failureCode)
    {
        var refusal = 0;
        using var file = StorageHelpers.OpenWhenFree(
            (out int error) =>
            {
                var opened = DirectoryGuard.OpenChildFileNoFollow(
                    from, name, Ntdll.DELETE, share, Ntdll.FILE_OPEN, out error);
                refusal = error;
                return opened;
            },
            beforeRetryForTests);
        failureCode = refusal;
        return file is not null && DirectoryGuard.RenameByHandle(file, into, newName, out failureCode);
    }

    /// <summary>
    /// Deletes the file <paramref name="name"/> in <paramref name="folder"/>, where it is
    /// there. Throws where Windows refuses, naming <paramref name="path"/>.
    /// </summary>
    private static void DeleteFile(SafeFileHandle folder, string name, string path)
    {
        using var file = DirectoryGuard.OpenChildFileNoFollow(
            folder, name, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, Ntdll.FILE_OPEN, out var failureCode);
        if (file is not null && DirectoryGuard.TryDeleteFile(file, out failureCode)) return;
        if (failureCode is Kernel32.ERROR_FILE_NOT_FOUND or Kernel32.ERROR_PATH_NOT_FOUND) return;
        throw Win32Marshal.GetExceptionForWin32Error(failureCode, path);
    }

    private static void Merge(
        string localAppData, string parent, string earlier, string current, List<Exception> failures,
        Action<SettleStep, string>? beforeStepForTests)
    {
        using var root = OpenLocalAppData(localAppData);
        using var noFaff = OpenFolder(root, parent);
        using var from = OpenFolder(noFaff, earlier);
        using var into = OpenFolder(root, current);

        // The whole folder is listed before the first file in it is renamed, so a name
        // given to a file on the way is not met again.
        var entries = DirectoryGuard.ListChildren(from, out var listFailure)
            ?? throw Win32Marshal.GetExceptionForWin32Error(listFailure, earlier);

        foreach (var entry in entries)
        {
            if ((entry.Attributes & Kernel32.FILE_ATTRIBUTE_REPARSE_POINT) != 0 || entry.IsFolder)
                continue;

            var name = entry.Name;
            var path = PathText.Combine(earlier, name);
            beforeStepForTests?.Invoke(SettleStep.Entry, path);

            // The open shares delete, as File.Move's does, so a second process moving the
            // same file at the same time is not refused it and finds the file in the new
            // folder by the time it answers.
            if (TryMoveFile(
                    from, name, into, name, Kernel32.FILE_SHARE_ALL,
                    () => beforeStepForTests?.Invoke(SettleStep.Retry, path), out var failureCode))
                continue;

            // A file of this name already in the new folder is the clash handled
            // below; anything else leaves this one where it is for the next start.
            if (!DirectoryGuard.HasChildFile(into, name))
            {
                if (DirectoryGuard.HasChildFile(from, name))
                {
                    failures.Add(Win32Marshal.GetExceptionForWin32Error(
                        failureCode,
                        failureCode == Kernel32.ERROR_ALREADY_EXISTS
                            ? PathText.Combine(current, name)
                            : path));
                }
                continue;
            }

            try
            {
                if (name.Equals(CrashLog.FileName, StringComparison.OrdinalIgnoreCase))
                    AppendEarlierLog(
                        from, into, name, path, PathText.Combine(current, name), failures, beforeStepForTests);
                else
                    DeleteFile(from, name, path);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                failures.Add(ex);
            }
        }
    }

    /// <summary>
    /// Adds the entries of the earlier folder's crash.log to the end of the kept one,
    /// without the earlier file's byte-order mark and the privacy header at its head,
    /// which the kept log already carries. The earlier log is first renamed to a name
    /// of its own, which only one process can do. Where adding them fails, that renamed
    /// file stays in the earlier folder and the next start moves it across as a file
    /// of its own.
    /// </summary>
    private static void AppendEarlierLog(
        SafeFileHandle from, SafeFileHandle into, string name, string earlierLog, string keptLog,
        List<Exception> failures, Action<SettleStep, string>? beforeStepForTests)
    {
        var suffix = "." + Path.GetRandomFileName() + ".merging";
        var claimed = name + suffix;

        // The claim's handle shares no delete, so while one process holds it no other can
        // open the log to claim it too.
        if (!TryMoveFile(
                from, name, from, claimed, Kernel32.FILE_SHARE_READ | Kernel32.FILE_SHARE_WRITE,
                () => beforeStepForTests?.Invoke(SettleStep.Retry, earlierLog), out var failureCode))
        {
            // Another process claimed it, or it went; either way it is not this one's.
            if (DirectoryGuard.HasChildFile(from, name))
                failures.Add(Win32Marshal.GetExceptionForWin32Error(failureCode, earlierLog));
            return;
        }

        beforeStepForTests?.Invoke(SettleStep.Append, earlierLog + suffix);
        string text;
        using (var read = StorageHelpers.OpenWhenFree(
                   (out int error) => DirectoryGuard.OpenChildFileNoFollow(
                       from, claimed, Ntdll.FILE_GENERIC_READ,
                       Kernel32.FILE_SHARE_READ | Kernel32.FILE_SHARE_WRITE, Ntdll.FILE_OPEN, out error),
                   () => beforeStepForTests?.Invoke(SettleStep.Retry, earlierLog + suffix)))
        {
            if (read is null)
            {
                failures.Add(new IOException("The earlier crash log could not be opened to add to the kept one."));
                return;
            }
            if (StorageHelpers.HasOtherNames(read))
            {
                failures.Add(new IOException(
                    "The earlier crash log is a hard link and was not added to the kept one."));
                return;
            }
            using var fs = new FileStream(read, FileAccess.Read);
            if (fs.Length > MaxMergedLogBytes)
            {
                failures.Add(new InvalidDataException(
                    $"The earlier crash log exceeds {MaxMergedLogBytes} bytes and was not added to the kept one."));
                return;
            }
            using var reader = new StreamReader(fs, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
            text = reader.ReadToEnd();
        }

        // Append access without write access, so each write lands at the end of the file
        // as one step.
        using (var write = StorageHelpers.OpenAtomicAppend(
                   into, name, () => beforeStepForTests?.Invoke(SettleStep.Retry, keptLog)))
        {
            if (write is null)
            {
                failures.Add(new IOException("The kept crash log could not be opened to add the earlier one's entries."));
                return;
            }
            if (StorageHelpers.HasOtherNames(write))
            {
                failures.Add(new IOException(
                    "The kept crash log is a hard link, so the earlier one's entries were not added to it."));
                return;
            }
            using var fs = StorageHelpers.UnbufferedWriter(write);

            // An empty kept log takes the earlier one whole, header and mark included,
            // as its own first write would have.
            byte[] payload = fs.Length == 0
                ? [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text)]
                : Encoding.UTF8.GetBytes(WithoutHeader(text));
            fs.Write(payload, 0, payload.Length);
        }

        DeleteFile(from, claimed, earlierLog + suffix);
    }

    /// <summary>
    /// <paramref name="text"/> without the run of lines starting with '#' at its head
    /// and the blank lines after them, which is the privacy header CrashLog writes at
    /// the top of a fresh log.
    /// </summary>
    internal static string WithoutHeader(string text)
    {
        var start = 0;
        while (start < text.Length)
        {
            var end = text.IndexOf('\n', start);
            var lineEnd = end < 0 ? text.Length : end + 1;
            var line = text.AsSpan(start, lineEnd - start).TrimEnd("\r\n");
            if (!line.StartsWith("#") && !line.IsEmpty)
                break;
            start = lineEnd;
        }
        return text[start..];
    }

    /// <summary>
    /// Removes the folder <paramref name="names"/> lead to below
    /// <paramref name="localAppData"/>, where it is a real folder with nothing in it,
    /// reached without following a link. The delete is not recursive, so a folder anything
    /// has been put in since stays, until a later start finds it empty.
    /// </summary>
    private static void RemoveIfEmpty(
        string localAppData, string[] names, Action<SettleStep, string>? beforeStepForTests)
    {
        beforeStepForTests?.Invoke(
            SettleStep.Remove, names.Aggregate(localAppData, PathText.Combine));
        using var root = DirectoryGuard.OpenDirectoryFollow(localAppData, out _);
        if (root is not null)
            DirectoryGuard.TryRemoveEmptyDescendantFolder(root, names);
    }
}
