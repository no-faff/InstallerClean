using System.Globalization;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Models;
using InstallerClean.Resources;

namespace InstallerClean.Tests.Helpers.Integration;

public class CrashLogTests
{
    [Fact]
    public void The_suite_writes_the_log_under_the_temp_folder()
    {
        // TestCrashLog sets this before any test runs, so no test writes into the log of
        // the PC running the suite.
        Assert.NotNull(CrashLog.FolderForTests);
        Assert.StartsWith(Path.GetTempPath(), CrashLog.LogPath, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void An_entry_is_written_to_the_folder_it_is_sent_to()
    {
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        var marker = Guid.NewGuid().ToString("N");
        var suite = CrashLog.FolderForTests;
        CrashLog.FolderForTests = folder;
        try
        {
            var (path, written) = CrashLog.TryWrite(new InvalidOperationException(marker));

            Assert.True(written);
            Assert.Equal(Path.Combine(folder, "crash.log"), path);
            Assert.Contains(marker, File.ReadAllText(path), StringComparison.Ordinal);
        }
        finally
        {
            CrashLog.FolderForTests = suite;
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void A_line_is_an_entry_of_its_own_under_a_stamp_with_no_exception_type()
    {
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        var line = "The put-back goes on without its turn " + Guid.NewGuid().ToString("N") + ".";
        var suite = CrashLog.FolderForTests;
        CrashLog.FolderForTests = folder;
        try
        {
            var (path, written) = CrashLog.TryWriteLine(line);

            Assert.True(written);
            Assert.Equal(Path.Combine(folder, "crash.log"), path);
            // The entry is read from the stamp before the line to the next stamp, so a write
            // another test left running that lands here as well is not read as part of it.
            var log = File.ReadAllText(path);
            var at = log.IndexOf(line, StringComparison.Ordinal);
            Assert.True(at >= 0, log);
            var stamp = log.LastIndexOf("---- ", at, StringComparison.Ordinal);
            Assert.True(stamp >= 0, log);
            var next = log.IndexOf("---- ", at, StringComparison.Ordinal);
            var entry = log[stamp..(next < 0 ? log.Length : next)];
            Assert.Equal(line + Environment.NewLine + Environment.NewLine,
                entry[(entry.IndexOf(Environment.NewLine, StringComparison.Ordinal) + Environment.NewLine.Length)..]);
        }
        finally
        {
            CrashLog.FolderForTests = suite;
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void An_entry_leaves_out_each_stops_closing_sentence_and_keeps_the_rest_as_dotnet_writes_it()
    {
        // The closing sentence says what the stop left as it was, which the scan after a
        // Move or Delete cannot say. The screens keep it: the Message is whole.
        var inner = Thrown(() => throw new LocalisedAccessException(
            Strings.Error_MsiAccessDenied, Strings.Error_NothingRemoved));
        var outer = Thrown(() => throw new LocalisedInvalidOperationException(
            Strings.Error_ScanInstallerFolderListFailed, Strings.Error_NothingOfferedNothingRemoved, inner));
        Assert.EndsWith(Strings.Error_NothingRemoved, inner.Message, StringComparison.Ordinal);
        Assert.EndsWith(Strings.Error_NothingOfferedNothingRemoved, outer.Message, StringComparison.Ordinal);

        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        var suite = CrashLog.FolderForTests;
        CrashLog.FolderForTests = folder;
        try
        {
            var (path, written) = CrashLog.TryWrite(outer);

            Assert.True(written);
            var log = File.ReadAllText(path);
            var entry = log[(log.IndexOf(Environment.NewLine, log.IndexOf("---- ", StringComparison.Ordinal),
                StringComparison.Ordinal) + Environment.NewLine.Length)..].TrimEnd();
            var expected = outer.ToString()
                .Replace(DisplayHelpers.SentenceSpace + Strings.Error_NothingOfferedNothingRemoved, "")
                .Replace(DisplayHelpers.SentenceSpace + Strings.Error_NothingRemoved, "");
            Assert.Equal(expected, entry);
            Assert.Contains(typeof(LocalisedAccessException).FullName!, entry, StringComparison.Ordinal);
            Assert.Contains(Strings.Error_MsiAccessDenied, entry, StringComparison.Ordinal);
            Assert.DoesNotContain(Strings.Error_NothingRemoved, entry, StringComparison.Ordinal);
            Assert.DoesNotContain(Strings.Error_NothingOfferedNothingRemoved, entry, StringComparison.Ordinal);
        }
        finally
        {
            CrashLog.FolderForTests = suite;
            TestCrashLog.TryDelete(folder);
        }

        static Exception Thrown(Action raise)
        {
            try { raise(); }
            catch (Exception ex) { return ex; }
            throw new InvalidOperationException("Nothing was thrown.");
        }
    }

    [Fact]
    public void An_entry_is_stamped_in_one_shape_whatever_the_culture()
    {
        // A culture whose time separator is '.' and whose calendar is not the Gregorian one,
        // as the user's culture can be: Danish under ICU, Thai with its Buddhist calendar.
        var culture = (CultureInfo)CultureInfo.GetCultureInfo("th-TH").Clone();
        culture.DateTimeFormat.Calendar = new ThaiBuddhistCalendar();
        culture.DateTimeFormat.TimeSeparator = ".";
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        var suite = CrashLog.FolderForTests;
        var before = CultureInfo.CurrentCulture;
        CrashLog.FolderForTests = folder;
        CultureInfo.CurrentCulture = culture;
        try
        {
            var (path, written) = CrashLog.TryWrite(new InvalidOperationException("stamp"));

            Assert.True(written);
            var stamp = File.ReadAllLines(path).Single(line => line.StartsWith("---- ", StringComparison.Ordinal));
            Assert.Matches(@"^---- 20\d\d-\d\d-\d\d \d\d:\d\d:\d\d [+-]\d\d:\d\d ----$", stamp);
        }
        finally
        {
            CultureInfo.CurrentCulture = before;
            CrashLog.FolderForTests = suite;
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void A_folder_whose_delete_is_refused_is_left_without_a_throw()
    {
        // A read-only file makes the delete throw UnauthorizedAccessException on Windows, as a
        // file an antivirus holds can. Elsewhere a file's own mode does not stop its delete and
        // its folder's does, so there the folder is made read-only instead.
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "crash.log");
        File.WriteAllText(file, "held");
#if NET
        if (!OperatingSystem.IsWindows())
            File.SetUnixFileMode(folder, UnixFileMode.UserRead | UnixFileMode.UserExecute);
        else
#endif
            File.SetAttributes(file, FileAttributes.ReadOnly);
        try
        {
            Assert.Null(Record.Exception(() => TestCrashLog.TryDelete(folder)));
            Assert.True(File.Exists(file), "The delete was not refused, so the folder went.");
        }
        finally
        {
#if NET
            if (!OperatingSystem.IsWindows())
            {
                if (Directory.Exists(folder))
                    File.SetUnixFileMode(folder,
                        UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
            }
            else
#endif
            if (File.Exists(file)) File.SetAttributes(file, FileAttributes.Normal);
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void Without_a_folder_set_the_log_is_in_the_app_s_own_folder()
    {
        // Read without writing, so the PC's own log is untouched. The folder is asked for
        // before the suite's log is set aside, so a failure written while it settles goes
        // to the suite's log.
        var folder = AppDataFolder.Location;
        var suite = CrashLog.FolderForTests;
        CrashLog.FolderForTests = null;
        try
        {
            Assert.Equal(Path.Combine(folder, "crash.log"), CrashLog.LogPath);
            Assert.EndsWith(Path.Combine("InstallerClean", "crash.log"), CrashLog.LogPath);
        }
        finally
        {
            CrashLog.FolderForTests = suite;
        }
    }

    [Fact]
    public void A_fresh_log_after_Prepare_is_headed_in_the_language_Prepare_ran_in()
    {
        var first = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        var second = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        var suite = CrashLog.FolderForTests;
        try
        {
            Localisation.SetPickedLanguage(CultureInfo.GetCultureInfo("fr"));
            var french = FirstLine(Strings.CrashLog_PrivacyHeader);
            CrashLog.FolderForTests = first;
            CrashLog.Prepare();
            Localisation.Reset();
            var english = FirstLine(Strings.CrashLog_PrivacyHeader);
            Assert.NotEqual(french, english);

            var (path, written) = CrashLog.TryWrite(new InvalidOperationException("after Prepare"));
            Assert.True(written);
            Assert.Equal(french, FirstLine(File.ReadAllText(path)));

            // With the kept header dropped, a write builds its own in the language of the moment.
            CrashLog.ForgetPreparedHeader();
            CrashLog.FolderForTests = second;
            (path, written) = CrashLog.TryWrite(new InvalidOperationException("no header kept"));
            Assert.True(written);
            Assert.Equal(english, FirstLine(File.ReadAllText(path)));
        }
        finally
        {
            Localisation.Reset();
            CrashLog.ForgetPreparedHeader();
            CrashLog.FolderForTests = suite;
            TestCrashLog.TryDelete(first);
            TestCrashLog.TryDelete(second);
        }
    }

    private static string FirstLine(string text) => text.Split('\n')[0].TrimEnd('\r');

    [Fact]
    public void A_log_that_is_a_hard_link_is_not_written_to()
    {
        if (!OperatingSystem.IsWindows()) return;
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var other = Path.Combine(folder, "other.txt");
        File.WriteAllText(other, "other");
        AppDataFolderMoveTests.MakeLink("/H", Path.Combine(folder, "crash.log"), other);
        var suite = CrashLog.FolderForTests;
        CrashLog.FolderForTests = folder;
        try
        {
            var entry = CrashLog.TryWrite(new InvalidOperationException("not for the other file"));

            Assert.False(entry.Written);
            Assert.Equal("other", File.ReadAllText(other));
        }
        finally
        {
            CrashLog.FolderForTests = suite;
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void A_log_held_for_a_write_cannot_have_its_name_removed()
    {
        // The link count is read through the handle the write goes through, so the name it
        // was opened by has to stay while that handle is held. A second writer is let in.
        if (!OperatingSystem.IsWindows()) return;
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var log = Path.Combine(folder, "crash.log");
        File.WriteAllText(log, "kept");
        try
        {
            using var parent = DirectoryGuard.OpenDirectoryFollow(folder, out _)!;
            using var held = StorageHelpers.OpenAtomicAppend(parent, "crash.log");
            using var second = StorageHelpers.OpenAtomicAppend(parent, "crash.log");

            Assert.NotNull(held);
            Assert.NotNull(second);
            Assert.Throws<IOException>(() => File.Delete(log));
        }
        finally
        {
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void A_log_another_handle_has_for_a_rename_is_opened_once_it_is_free()
    {
        if (!OperatingSystem.IsWindows()) return;
        var folder = Path.Combine(Path.GetTempPath(), "InstallerClean.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var log = Path.Combine(folder, "crash.log");
        File.WriteAllText(log, "kept");
        try
        {
            using var renaming = Kernel32.CreateFile(
                log, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero, Kernel32.OPEN_EXISTING, 0, IntPtr.Zero);
            Assert.False(renaming.IsInvalid);
            var retries = 0;

            using var parent = DirectoryGuard.OpenDirectoryFollow(folder, out _)!;
            using var handle = StorageHelpers.OpenAtomicAppend(parent, "crash.log", () =>
            {
                retries++;
                renaming.Dispose();
            });

            Assert.NotNull(handle);
            Assert.Equal(1, retries);
        }
        finally
        {
            TestCrashLog.TryDelete(folder);
        }
    }

    [Fact]
    public void TryWrite_never_throws_even_when_exception_serialisation_is_unusual()
    {
        var nested = new Exception("outer", new Exception("inner", new Exception("innermost")));

        var ex = Record.Exception(() => CrashLog.TryWrite(nested));

        Assert.Null(ex);
    }
}
