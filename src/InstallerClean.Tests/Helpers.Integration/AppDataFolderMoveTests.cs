using System.Diagnostics;
using System.Text;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using Microsoft.Win32.SafeHandles;
using Step = InstallerClean.Helpers.AppDataFolder.SettleStep;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// <see cref="AppDataFolder.Settle"/> where something changes on disk between its checks and
/// its acts, and where an act on one file is refused. The app runs elevated and the folders
/// are writable by the account's unelevated processes, so no act may follow a junction put
/// there after the check. The tests run on Windows.
/// </summary>
public class AppDataFolderMoveTests : IDisposable
{
    private const string Header = "# crash.log header, first line\n# second line\n\n";

    private readonly string _root = TestTemp.NewFolder("ic-appdata-move-");
    private readonly string _parent;
    private readonly string _earlier;
    private readonly string _current;
    private readonly string _decoy;
    private readonly string _aside;

    public AppDataFolderMoveTests()
    {
        _parent = Path.Combine(_root, "NoFaff");
        _earlier = Path.Combine(_parent, "InstallerClean");
        _current = Path.Combine(_root, "InstallerClean");
        _decoy = Path.Combine(_root, "decoy");
        _aside = Path.Combine(_root, "aside");
    }

    public void Dispose()
    {
        // A junction is removed as a junction, so a decoy's contents are never followed into.
        // The new folder is here too: a rename of a junction carries the junction with it.
        foreach (var link in new[] { _earlier, _current, _parent })
        {
            try
            {
                if (StorageHelpers.CheckReparsePoint(link, out _) == StorageHelpers.ReparseCheck.Yes)
                    Directory.Delete(link);
            }
            catch (Exception) { }
        }
        TestTemp.Delete(_root);
    }

    private static void Write(string folder, string name, string text)
    {
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, name), text);
    }

    private static string Read(string folder, string name) =>
        File.ReadAllText(Path.Combine(folder, name));

    private static string[] Names(string folder) =>
        Directory.EnumerateFileSystemEntries(folder).Select(e => Path.GetFileName(e)).OrderBy(n => n, StringComparer.Ordinal).ToArray();

    /// <summary>Renames <paramref name="folder"/> aside and puts a junction to <paramref name="target"/> in its place.</summary>
    private void SwapForJunction(string folder, string target)
    {
        Directory.Move(folder, _aside);
        MakeLink("/J", folder, target);
    }

    /// <summary>Makes a junction (/J) or a hard link (/H) at <paramref name="link"/> through cmd's mklink.</summary>
    internal static void MakeLink(string kind, string link, string target)
    {
        var start = new ProcessStartInfo("cmd.exe")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
        start.Arguments = CommandLineArguments.Join(new[] { "/d", "/c", "mklink", kind, link, target });
        using var cmd = Process.Start(start)
            ?? throw new InvalidOperationException("cmd.exe did not start.");
        var output = cmd.StandardOutput.ReadToEnd() + cmd.StandardError.ReadToEnd();
        cmd.WaitForExit();
        if (cmd.ExitCode != 0)
            throw new InvalidOperationException($"mklink {kind} exited with {cmd.ExitCode}: {output}");
    }

    /// <summary>
    /// Settles, calling <paramref name="change"/> once, at the first <paramref name="step"/>,
    /// with the path that step is on.
    /// </summary>
    private AppDataFolder.Settled SettleChangingAt(Step step, Action<string> change, string? on = null)
    {
        var changed = false;
        Exception? thrown = null;
        var settled = AppDataFolder.Settle(_root, (reached, path) =>
        {
            if (changed || reached != step) return;
            if (on is not null && !string.Equals(on, path, StringComparison.OrdinalIgnoreCase)) return;
            try
            {
                change(path);
                changed = true;
            }
            catch (Exception ex)
            {
                thrown = ex;
                throw;
            }
        });
        Assert.True(changed, $"The change at {step} was not made: {thrown?.ToString() ?? "the step was not reached"}");
        return settled;
    }

    [Fact]
    public void A_NoFaff_folder_swapped_for_a_junction_before_the_rename_moves_nothing()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "settings.json", "earlier");
        Write(Path.Combine(_decoy, "InstallerClean"), "settings.json", "decoy");

        var settled = SettleChangingAt(Step.Rename, _ => SwapForJunction(_parent, _decoy));

        Assert.False(Directory.Exists(_current));
        Assert.Equal("decoy", Read(Path.Combine(_decoy, "InstallerClean"), "settings.json"));
        Assert.Equal(_earlier, settled.Folder);
        Assert.NotNull(settled.Failure);
    }

    [Fact]
    public void An_earlier_folder_swapped_for_a_junction_before_the_rename_is_not_moved()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "settings.json", "earlier");
        Write(_decoy, "settings.json", "decoy");

        var settled = SettleChangingAt(Step.Rename, _ => SwapForJunction(_earlier, _decoy));

        Assert.False(Directory.Exists(_current));
        Assert.Equal("decoy", Read(_decoy, "settings.json"));
        Assert.Equal(_earlier, settled.Folder);
        Assert.NotNull(settled.Failure);
    }

    [Fact]
    public void An_earlier_folder_swapped_for_a_junction_before_the_merge_is_left_alone()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "settings.json", "earlier");
        Write(_current, "settings.json", "kept");
        Write(_decoy, "settings.json", "decoy");
        Write(_decoy, "only.txt", "decoy only");

        var settled = SettleChangingAt(Step.Merge, _ => SwapForJunction(_earlier, _decoy));

        Assert.Equal(["only.txt", "settings.json"], Names(_decoy));
        Assert.Equal("decoy", Read(_decoy, "settings.json"));
        Assert.Equal(["settings.json"], Names(_current));
        Assert.Equal(_earlier, settled.Folder);
        Assert.NotNull(settled.Failure);
    }

    [Fact]
    public void A_new_folder_swapped_for_a_junction_before_the_merge_takes_nothing()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "settings.json", "earlier");
        Write(_earlier, "only.txt", "earlier only");
        Write(_current, "settings.json", "kept");
        Write(_decoy, "settings.json", "decoy");

        var settled = SettleChangingAt(Step.Merge, _ => SwapForJunction(_current, _decoy));

        Assert.Equal(["settings.json"], Names(_decoy));
        Assert.Equal("earlier", Read(_earlier, "settings.json"));
        Assert.Equal("earlier only", Read(_earlier, "only.txt"));
        Assert.Equal(_earlier, settled.Folder);
        Assert.NotNull(settled.Failure);
    }

    [Fact]
    public void An_earlier_folder_swapped_while_it_is_being_merged_leaves_the_junctions_target_alone()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "only.txt", "earlier only");
        Write(_earlier, "settings.json", "earlier");
        Write(_current, "settings.json", "kept");
        Write(_decoy, "only.txt", "decoy only");
        Write(_decoy, "settings.json", "decoy");

        SettleChangingAt(Step.Entry, _ => SwapForJunction(_earlier, _decoy));

        Assert.Equal("decoy only", Read(_decoy, "only.txt"));
        Assert.Equal("decoy", Read(_decoy, "settings.json"));
        Assert.Equal("earlier only", Read(_current, "only.txt"));
        Assert.Equal("kept", Read(_current, "settings.json"));
        Assert.Empty(Names(_aside));
    }

    [Fact]
    public void A_new_folder_swapped_while_files_are_moved_into_it_takes_them_and_not_the_junctions_target()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "only.txt", "earlier only");
        Write(_current, "settings.json", "kept");
        Directory.CreateDirectory(_decoy);

        SettleChangingAt(Step.Entry, _ => SwapForJunction(_current, _decoy));

        Assert.Empty(Names(_decoy));
        Assert.Equal("earlier only", Read(_aside, "only.txt"));
    }

    [Fact]
    public void An_earlier_folder_swapped_before_its_log_is_read_gives_the_kept_log_nothing_from_the_target()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", Header + "kept\n");
        var claimedName = string.Empty;

        SettleChangingAt(Step.Append, claimed =>
        {
            claimedName = Path.GetFileName(claimed);
            Write(_decoy, claimedName, "decoy\n");
            SwapForJunction(_earlier, _decoy);
        });

        Assert.Equal("decoy\n", Read(_decoy, claimedName));
        Assert.Equal(Header + "kept\nearlier\n", Read(_current, "crash.log"));
    }

    [Fact]
    public void A_new_folder_swapped_before_the_earlier_log_is_added_gets_nothing_written_through_the_junction()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", Header + "kept\n");
        Directory.CreateDirectory(_decoy);

        SettleChangingAt(Step.Append, _ => SwapForJunction(_current, _decoy));

        Assert.Empty(Names(_decoy));
        Assert.Equal(Header + "kept\nearlier\n", Read(_aside, "crash.log"));
    }

    [Fact]
    public void A_NoFaff_folder_swapped_before_the_earlier_folder_is_removed_removes_nothing_in_the_target()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "only.txt", "earlier only");
        Directory.CreateDirectory(_current);
        var targetFolder = Path.Combine(_decoy, "InstallerClean");
        Directory.CreateDirectory(targetFolder);

        SettleChangingAt(Step.Remove, _ => SwapForJunction(_parent, _decoy), on: _earlier);

        Assert.True(Directory.Exists(targetFolder));
    }

    [Fact]
    public void A_file_another_process_has_already_moved_across_stays_where_it_was_put()
    {
        Write(_earlier, "only.txt", "earlier only");
        Directory.CreateDirectory(_current);

        var settled = SettleChangingAt(Step.Entry,
            entry => File.Move(entry, Path.Combine(_current, Path.GetFileName(entry))));

        Assert.Null(settled.Failure);
        Assert.Equal("earlier only", Read(_current, "only.txt"));
    }

    [Fact]
    public void A_crash_log_another_process_has_claimed_is_not_added_again()
    {
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", Header + "kept\n");

        var settled = SettleChangingAt(Step.Entry, entry => File.Move(entry, entry + ".other.merging"));

        Assert.Null(settled.Failure);
        Assert.Equal(Header + "kept\n", Read(_current, "crash.log"));
        Assert.Equal(["crash.log.other.merging"], Names(_earlier));
    }

    [Fact]
    public void An_empty_kept_log_takes_the_earlier_one_whole()
    {
        var bom = Encoding.UTF8.GetPreamble();
        Directory.CreateDirectory(_earlier);
        File.WriteAllBytes(Path.Combine(_earlier, "crash.log"),
            [.. bom, .. Encoding.UTF8.GetBytes(Header + "earlier\n")]);
        Write(_current, "crash.log", string.Empty);

        var settled = AppDataFolder.Settle(_root);

        Assert.Null(settled.Failure);
        Assert.Equal(
            [.. bom, .. Encoding.UTF8.GetBytes(Header + "earlier\n")],
            File.ReadAllBytes(Path.Combine(_current, "crash.log")));
        Assert.False(Directory.Exists(_earlier));
    }

    [Fact]
    public void An_earlier_log_past_the_cap_is_not_added_and_stays_under_a_name_of_its_own()
    {
        Write(_earlier, "crash.log", new string('x', (int)(2 * CrashLog.MaxBytes) + 1));
        Write(_current, "crash.log", "kept");

        var settled = AppDataFolder.Settle(_root);

        Assert.Equal(_current, settled.Folder);
        Assert.IsType<InvalidDataException>(settled.Failure);
        Assert.Equal("kept", Read(_current, "crash.log"));
        var left = Assert.Single(Names(_earlier));
        Assert.StartsWith("crash.log.", left);
        Assert.EndsWith(".merging", left);
    }

    [Fact]
    public void A_folder_in_the_new_folder_with_the_name_of_an_earlier_file_leaves_that_file()
    {
        Write(_earlier, "only.txt", "earlier only");
        Directory.CreateDirectory(Path.Combine(_current, "only.txt"));

        var settled = AppDataFolder.Settle(_root);

        Assert.Equal(_current, settled.Folder);
        Assert.NotNull(settled.Failure);
        Assert.Equal("earlier only", Read(_earlier, "only.txt"));
    }

    [Fact]
    public void A_read_only_kept_log_leaves_the_earlier_entries_where_they_are()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", "kept");
        var kept = Path.Combine(_current, "crash.log");
        File.SetAttributes(kept, FileAttributes.ReadOnly);
        try
        {
            var settled = AppDataFolder.Settle(_root);

            Assert.NotNull(settled.Failure);
            Assert.Equal("kept", Read(_current, "crash.log"));
            Assert.Equal(Header + "earlier\n", Read(_earlier, Assert.Single(Names(_earlier))));
        }
        finally
        {
            File.SetAttributes(kept, FileAttributes.Normal);
        }
    }

    [Fact]
    public void A_read_only_earlier_copy_of_a_kept_file_stays()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "settings.json", "earlier");
        Write(_current, "settings.json", "kept");
        var copy = Path.Combine(_earlier, "settings.json");
        File.SetAttributes(copy, FileAttributes.ReadOnly);
        try
        {
            var settled = AppDataFolder.Settle(_root);

            Assert.Equal(_current, settled.Folder);
            Assert.IsType<UnauthorizedAccessException>(settled.Failure);
            Assert.Equal("earlier", Read(_earlier, "settings.json"));
            Assert.Equal("kept", Read(_current, "settings.json"));
        }
        finally
        {
            File.SetAttributes(copy, FileAttributes.Normal);
        }
    }

    [Fact]
    public void A_crash_log_another_handle_holds_to_rename_it_is_not_claimed()
    {
        // A second process claiming the same log holds it open for delete.
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", Header + "kept\n");

        AppDataFolder.Settled settled;
        using (var held = HoldForDelete(Path.Combine(_earlier, "crash.log")))
            settled = AppDataFolder.Settle(_root);

        Assert.IsType<IOException>(settled.Failure);
        Assert.Equal(Header + "kept\n", Read(_current, "crash.log"));
        Assert.Equal(["crash.log"], Names(_earlier));
    }

    [Fact]
    public void A_kept_log_that_is_a_hard_link_is_not_written_to()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_decoy, "other.txt", "other");
        Write(_earlier, "crash.log", Header + "earlier\n");
        Directory.CreateDirectory(_current);
        MakeLink("/H", Path.Combine(_current, "crash.log"), Path.Combine(_decoy, "other.txt"));

        var settled = AppDataFolder.Settle(_root);

        Assert.IsType<IOException>(settled.Failure);
        Assert.Equal("other", Read(_decoy, "other.txt"));
        Assert.Equal(Header + "earlier\n", Read(_earlier, Assert.Single(Names(_earlier))));
    }

    [Fact]
    public void An_earlier_log_that_is_a_hard_link_is_not_read_into_the_kept_one()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_decoy, "other.txt", "other");
        Write(_current, "crash.log", "kept");
        Directory.CreateDirectory(_earlier);
        MakeLink("/H", Path.Combine(_earlier, "crash.log"), Path.Combine(_decoy, "other.txt"));

        var settled = AppDataFolder.Settle(_root);

        Assert.IsType<IOException>(settled.Failure);
        Assert.Equal("kept", Read(_current, "crash.log"));
        Assert.Equal("other", Read(_decoy, "other.txt"));
    }

    [Fact]
    public void A_kept_log_another_handle_has_for_a_rename_is_added_to_once_it_is_free()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", Header + "kept\n");

        using var held = HoldForDelete(Path.Combine(_current, "crash.log"));
        var settled = SettleChangingAt(Step.Retry, _ => held.Dispose());

        Assert.Null(settled.Failure);
        Assert.Equal(Header + "kept\nearlier\n", Read(_current, "crash.log"));
    }

    [Fact]
    public void A_claimed_log_another_handle_has_for_a_rename_is_read_once_it_is_free()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", Header + "earlier\n");
        Write(_current, "crash.log", Header + "kept\n");
        SafeFileHandle? held = null;
        var retried = false;

        var settled = AppDataFolder.Settle(_root, (step, path) =>
        {
            if (step == Step.Append) held = HoldForDelete(path);
            if (step != Step.Retry) return;
            retried = true;
            held?.Dispose();
        });

        held?.Dispose();
        Assert.True(retried);
        Assert.Null(settled.Failure);
        Assert.Equal(Header + "kept\nearlier\n", Read(_current, "crash.log"));
    }

    [Fact]
    public void An_earlier_log_that_is_being_written_is_moved_once_it_is_free()
    {
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "crash.log", "earlier");
        Directory.CreateDirectory(_current);

        using var folder = DirectoryGuard.OpenDirectoryFollow(_earlier, out _)!;
        using var writing = StorageHelpers.OpenAtomicAppend(folder, "crash.log");
        var settled = SettleChangingAt(Step.Retry, _ => writing!.Dispose());

        Assert.Null(settled.Failure);
        Assert.Equal("earlier", Read(_current, "crash.log"));
    }

    /// <summary>A handle on <paramref name="path"/> with delete access, sharing everything.</summary>
    private static SafeFileHandle HoldForDelete(string path)
    {
        var held = Kernel32.CreateFile(
            path, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero, Kernel32.OPEN_EXISTING, 0, IntPtr.Zero);
        Assert.False(held.IsInvalid);
        return held;
    }

    [Fact]
    public void A_file_another_handle_holds_to_rename_it_is_still_moved()
    {
        // A second process moving the same file holds it open for delete, sharing delete.
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "only.txt", "earlier only");
        Directory.CreateDirectory(_current);

        AppDataFolder.Settled settled;
        using (var held = HoldForDelete(Path.Combine(_earlier, "only.txt")))
            settled = AppDataFolder.Settle(_root);

        Assert.Null(settled.Failure);
        Assert.Equal("earlier only", Read(_current, "only.txt"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_file_held_open_stays_while_the_rest_are_moved(bool alsoInTheNewFolder)
    {
        // Windows refuses to move or delete a file that is open without sharing delete.
        if (!OperatingSystem.IsWindows()) return;
        Write(_earlier, "held.txt", "earlier");
        Write(_earlier, "only.txt", "earlier only");
        Directory.CreateDirectory(_current);
        if (alsoInTheNewFolder) Write(_current, "held.txt", "kept");

        AppDataFolder.Settled settled;
        using (new FileStream(Path.Combine(_earlier, "held.txt"), FileMode.Open, FileAccess.Read, FileShare.Read))
            settled = AppDataFolder.Settle(_root);

        Assert.Equal(_current, settled.Folder);
        Assert.IsType<IOException>(settled.Failure);
        Assert.Equal("earlier", Read(_earlier, "held.txt"));
        Assert.Equal("earlier only", Read(_current, "only.txt"));
        if (alsoInTheNewFolder) Assert.Equal("kept", Read(_current, "held.txt"));
    }
}
