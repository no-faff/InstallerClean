using System.Diagnostics;
using System.IO.Abstractions;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services.Integration;

/// <summary>
/// The handle-based destination guard against a real folder, since its write test,
/// discard and folder removal all reach the disk through handles and a MockFileSystem
/// cannot stand in for that. These witness the ordinary outcomes; the guarantee the
/// handles carry, that a folder swapped in under the destination's name mid-operation
/// cannot steer an act to another file, is the same one the staging-folder clean-up
/// rests on and is argued at the code.
/// </summary>
public sealed class DestinationGuardTests : IDisposable
{
    private const int ErrorAccessDenied = 5;

    private readonly string _root = TestTemp.NewFolder("ic-dest-");
    private readonly IDestinationGuard _guard = new HandleDestinationGuard();

    public void Dispose()
    {
        TestTemp.Delete(_root);
    }

    /// <summary>Creates <paramref name="folder"/> as a Move whose existing ancestor is <paramref name="existingAncestor"/>, the test's own folder unless given.</summary>
    private FolderCreation TryCreate(string folder, string? existingAncestor = null)
    {
        using var made = new MadeFolders { ExistingAncestor = existingAncestor ?? _root };
        return _guard.TryCreateFolder(folder, made, out _);
    }

    /// <summary>Removes <paramref name="folder"/> for a Move holding <paramref name="existingAncestor"/>.</summary>
    private bool TryRemove(string folder, string existingAncestor)
    {
        using var made = new MadeFolders
        {
            ExistingAncestor = existingAncestor,
            Ancestor = DirectoryGuard.OpenDirectoryFollow(existingAncestor, out _),
        };
        return _guard.TryRemoveEmptyFolder(folder, made);
    }

    [Fact]
    public void A_writable_folder_passes_the_probe_and_nothing_is_left_behind()
    {
        Assert.True(_guard.TryProbeWritable(_root, out _, out var refusal));
        Assert.Equal(WriteProbeRefusal.None, refusal);
        Assert.Empty(Directory.EnumerateFileSystemEntries(_root));
    }

    [Fact]
    public void A_folder_that_is_not_there_fails_the_probe_with_a_cause()
    {
        Assert.False(_guard.TryProbeWritable(Path.Combine(_root, "missing"), out var code, out var refusal));
        Assert.NotEqual(0, code);
        Assert.Equal(WriteProbeRefusal.FolderOpen, refusal);
    }

    [Fact]
    public void A_path_that_names_a_file_fails_the_probe_at_the_folder_with_ERROR_DIRECTORY()
    {
        var file = Path.Combine(_root, "not-a-folder");
        File.WriteAllBytes(file, []);

        Assert.False(_guard.TryProbeWritable(file, out var code, out var refusal));
        Assert.Equal(Kernel32.ERROR_DIRECTORY, code);
        Assert.Equal(WriteProbeRefusal.FolderOpen, refusal);
    }

    [Fact]
    public void A_copy_is_discarded_through_the_handle_even_when_read_only()
    {
        var copy = Path.Combine(_root, "payload.msi");
        File.WriteAllText(copy, "content");
        File.SetAttributes(copy, FileAttributes.ReadOnly);

        Assert.True(_guard.DiscardAt(copy, out _));
        Assert.False(File.Exists(copy));
    }

    [Fact]
    public void Discarding_a_copy_that_was_never_made_answers_that_it_is_gone()
    {
        Assert.True(_guard.DiscardAt(Path.Combine(_root, "never-written.msi"), out _));
    }

    [Fact]
    public void A_destination_that_is_a_directory_link_passes_the_probe()
    {
        // A Move destination the user chose can be a volume mount point or a directory
        // junction, which the move's own path resolution and the file move both follow.
        // The probe follows the folder's own link to the directory it stands for, so
        // such a destination is accepted rather than refused. Best-effort: a link needs
        // a privilege not every host grants.
        var target = Directory.CreateDirectory(Path.Combine(_root, "real")).FullName;
        var linkedDestination = Path.Combine(_root, "mounted");
        try
        {
            Directory.CreateSymbolicLink(linkedDestination, target);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return;
        }

        Assert.True(_guard.TryProbeWritable(linkedDestination, out _, out var refusal));
        Assert.Equal(WriteProbeRefusal.None, refusal);
        Assert.Empty(Directory.EnumerateFileSystemEntries(target));
    }

    [Fact]
    public void An_empty_created_folder_is_removed_and_a_folder_with_a_file_is_left()
    {
        var empty = Directory.CreateDirectory(Path.Combine(_root, "empty")).FullName;
        Assert.True(TryRemove(empty, _root));
        Assert.False(Directory.Exists(empty));

        var full = Directory.CreateDirectory(Path.Combine(_root, "full")).FullName;
        File.WriteAllText(Path.Combine(full, "keep.txt"), "x");
        Assert.False(TryRemove(full, _root));
        Assert.True(Directory.Exists(full));
    }

    [Fact]
    public void A_folder_that_is_not_there_is_made()
    {
        var folder = Path.Combine(_root, "new");

        Assert.Equal(FolderCreation.Made, TryCreate(folder));

        Assert.True(Directory.Exists(folder));
    }

    [Fact]
    public void A_folder_that_is_there_is_already_there_and_keeps_what_it_holds()
    {
        var folder = Directory.CreateDirectory(Path.Combine(_root, "there")).FullName;
        File.WriteAllText(Path.Combine(folder, "keep.txt"), "x");

        Assert.Equal(FolderCreation.AlreadyThere, TryCreate(folder));

        Assert.True(File.Exists(Path.Combine(folder, "keep.txt")));
    }

    [Fact]
    public void A_file_at_the_name_is_already_there_and_is_left()
    {
        var file = Path.Combine(_root, "file");
        File.WriteAllText(file, "x");

        Assert.Equal(FolderCreation.AlreadyThere, TryCreate(file));

        Assert.True(File.Exists(file));
    }

    [Fact]
    public void A_folder_whose_parent_is_not_there_fails_and_makes_nothing()
    {
        var parent = Path.Combine(_root, "missing");

        Assert.Equal(FolderCreation.Failed, TryCreate(Path.Combine(parent, "child"), parent));

        Assert.False(Directory.Exists(parent));
    }

    [Theory]
    [InlineData(248)]
    [InlineData(259)]
    public void A_folder_of_248_characters_or_more_is_made(int length)
    {
        // Each is one folder below the root, so its parent is there.
        var folder = _root + @"\" + new string('g', length - _root.Length - 1);
        try
        {
            Assert.Equal(FolderCreation.Made, TryCreate(folder));

            Assert.True(Directory.Exists(@"\\?\" + folder));
        }
        finally
        {
            try { Directory.Delete(@"\\?\" + folder); } catch { }
        }
    }

    [Fact]
    public void A_folder_is_made_under_its_name_with_a_no_break_space_after_it()
    {
        var plain = Path.Combine(_root, "n");

        Assert.Equal(FolderCreation.Made, TryCreate(plain + "\u00A0"));

        Assert.True(Directory.Exists(@"\\?\" + plain + "\u00A0"));
        Assert.False(Directory.Exists(@"\\?\" + plain));
    }

    [Fact]
    public void A_chain_of_created_folders_is_removed_from_the_leaf_up()
    {
        var leaf = Directory.CreateDirectory(Path.Combine(_root, "a", "b", "c")).FullName;
        var middle = Path.Combine(_root, "a", "b");
        var top = Path.Combine(_root, "a");

        Assert.True(TryRemove(leaf, _root));
        Assert.True(TryRemove(middle, _root));
        Assert.True(TryRemove(top, _root));

        Assert.False(Directory.Exists(top));
        Assert.True(Directory.Exists(_root));
    }

    [Fact]
    public void A_folder_that_is_not_below_the_existing_ancestor_is_left()
    {
        var elsewhere = Directory.CreateDirectory(Path.Combine(_root, "elsewhere")).FullName;
        var other = Directory.CreateDirectory(Path.Combine(_root, "other")).FullName;

        Assert.False(TryRemove(elsewhere, other));
        Assert.False(TryRemove(elsewhere, elsewhere));
        Assert.True(Directory.Exists(elsewhere));
    }

    [Fact]
    public void A_created_parent_swapped_for_a_junction_is_not_followed_to_its_target()
    {
        // The Move made "made\leaf" and another account then replaced "made" with a
        // junction to a folder that holds an empty folder of the same name as the leaf.
        // The walk meets the junction at "made" and removes nothing.
        var outside = Directory.CreateDirectory(Path.Combine(_root, "outside")).FullName;
        var protectedFolder = Directory.CreateDirectory(Path.Combine(outside, "leaf")).FullName;
        var made = Path.Combine(_root, "made");
        MakeJunction(made, outside);

        Assert.False(TryRemove(Path.Combine(made, "leaf"), _root));

        Assert.True(Directory.Exists(protectedFolder));
    }

    [Fact]
    public void A_created_folder_higher_up_swapped_for_a_junction_is_not_followed_to_its_target()
    {
        // The Move made "top\middle\leaf" and "top" was then replaced by a junction to a
        // folder holding a plain "middle\leaf". Every folder below the junction is a real
        // folder in its target, so only the walk through "top" itself can refuse.
        var outside = Directory.CreateDirectory(Path.Combine(_root, "outside")).FullName;
        var protectedFolder = Directory.CreateDirectory(Path.Combine(outside, "middle", "leaf")).FullName;
        var top = Path.Combine(_root, "top");
        MakeJunction(top, outside);

        Assert.False(TryRemove(Path.Combine(top, "middle", "leaf"), _root));

        Assert.True(Directory.Exists(protectedFolder));
    }

    [Fact]
    public void An_existing_ancestor_that_is_a_junction_is_followed_and_the_created_folders_below_it_are_removed()
    {
        // The folder the user chose can be a junction or mount point on purpose, and the
        // folders the Move made inside it are removed in the directory it stands for.
        var target = Directory.CreateDirectory(Path.Combine(_root, "target")).FullName;
        var chosen = Path.Combine(_root, "chosen");
        MakeJunction(chosen, target);
        var leaf = Directory.CreateDirectory(Path.Combine(chosen, "new", "leaf")).FullName;

        Assert.True(TryRemove(leaf, chosen));
        Assert.True(TryRemove(Path.Combine(chosen, "new"), chosen));

        Assert.False(Directory.Exists(Path.Combine(target, "new")));
        Assert.True(Directory.Exists(target));
    }

    [Fact]
    public void Nothing_is_made_where_the_existing_ancestor_leads_into_a_system_folder()
    {
        var windowsTemp = Path.Combine(KnownFolders.GetPath(Environment.SpecialFolder.Windows), "Temp");
        var name = "ic-" + Guid.NewGuid().ToString("N");
        var link = Path.Combine(_root, "link");
        MakeJunction(link, windowsTemp);
        try
        {
            using var made = new MadeFolders();

            var answer = CreatedFolders.Create(
                new FileSystem(), _guard, Path.Combine(link, name, "Moved"), made);

            Assert.Equal(FolderCreation.InsideSystemFolder, answer);
            Assert.False(Directory.Exists(Path.Combine(windowsTemp, name)));
        }
        finally
        {
            try { Directory.Delete(Path.Combine(windowsTemp, name), recursive: true); } catch (IOException) { }
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_folder_is_not_made_in_a_forbidden_folder_reached_by_name_below_the_existing_ancestor(bool installer)
    {
        // The existing ancestor is not itself forbidden: the folder the new one would be
        // made in is, some names below it.
        var windows = KnownFolders.GetPath(Environment.SpecialFolder.Windows);
        var parent = Path.Combine(windows, installer ? "Installer" : "Temp");
        var folder = Path.Combine(parent, "ic-" + Guid.NewGuid().ToString("N"));
        try
        {
            Assert.Equal(
                installer ? FolderCreation.InsideInstallerFolder : FolderCreation.InsideSystemFolder,
                TryCreate(folder, Path.GetPathRoot(windows)!));

            Assert.False(Directory.Exists(folder));
        }
        finally
        {
            try { Directory.Delete(folder); } catch (IOException) { }
        }
    }

    [Fact]
    public void A_later_folder_is_made_in_the_existing_ancestor_that_was_opened_and_not_in_one_put_in_its_place()
    {
        var ancestor = Directory.CreateDirectory(Path.Combine(_root, "A")).FullName;
        var first = Path.Combine(ancestor, "one");
        var aside = Path.Combine(_root, "A-aside");
        using var made = new MadeFolders { ExistingAncestor = ancestor };
        Assert.Equal(FolderCreation.Made, _guard.TryCreateFolder(first, made, out _));

        Directory.Move(ancestor, aside);
        Directory.CreateDirectory(first);

        Assert.Equal(FolderCreation.Made, _guard.TryCreateFolder(Path.Combine(first, "two"), made, out _));
        Assert.False(Directory.Exists(Path.Combine(first, "two")));
        Assert.True(Directory.Exists(Path.Combine(aside, "one", "two")));
    }

    [Fact]
    public void A_removal_acts_in_the_existing_ancestor_that_was_opened_and_not_in_one_put_in_its_place()
    {
        var ancestor = Directory.CreateDirectory(Path.Combine(_root, "A")).FullName;
        var folder = Path.Combine(ancestor, "one");
        var aside = Path.Combine(_root, "A-aside");
        using var made = new MadeFolders { ExistingAncestor = ancestor };
        Assert.Equal(FolderCreation.Made, _guard.TryCreateFolder(folder, made, out _));

        Directory.Move(ancestor, aside);
        Directory.CreateDirectory(folder);

        Assert.True(_guard.TryRemoveEmptyFolder(folder, made));
        Assert.True(Directory.Exists(folder));
        Assert.False(Directory.Exists(Path.Combine(aside, "one")));
    }

    [Fact]
    public void A_folder_is_not_made_through_a_link_put_where_the_folder_above_it_was()
    {
        var outside = Directory.CreateDirectory(Path.Combine(_root, "outside")).FullName;
        var link = Path.Combine(_root, "one");
        MakeJunction(link, outside);

        Assert.Equal(FolderCreation.Failed, TryCreate(Path.Combine(link, "two")));

        Assert.Empty(Directory.EnumerateFileSystemEntries(outside));
    }

    [Fact]
    public void A_folder_is_made_where_the_existing_ancestor_is_a_junction()
    {
        var target = Directory.CreateDirectory(Path.Combine(_root, "target")).FullName;
        var chosen = Path.Combine(_root, "chosen");
        MakeJunction(chosen, target);

        Assert.Equal(FolderCreation.Made, TryCreate(Path.Combine(chosen, "new"), chosen));

        Assert.True(Directory.Exists(Path.Combine(target, "new")));
    }

    [Fact]
    public void A_folder_is_made_in_a_folder_the_account_may_add_to_and_not_list()
    {
        var parent = Directory.CreateDirectory(Path.Combine(_root, "add-only"));
        var user = WindowsIdentity.GetCurrent().User!;
        var noListing = new FileSystemAccessRule(user, FileSystemRights.ListDirectory, AccessControlType.Deny);
        var security = parent.GetAccessControl();
        security.AddAccessRule(noListing);
        parent.SetAccessControl(security);
        try
        {
            Assert.ThrowsAny<UnauthorizedAccessException>(() => parent.GetFileSystemInfos());

            Assert.Equal(FolderCreation.Made, TryCreate(Path.Combine(parent.FullName, "new"), parent.FullName));
        }
        finally
        {
            security.RemoveAccessRule(noListing);
            parent.SetAccessControl(security);
        }
        Assert.True(Directory.Exists(Path.Combine(parent.FullName, "new")));
    }

    [Fact]
    public void A_folder_the_guard_makes_takes_its_parents_permissions_as_any_new_folder_does()
    {
        var plain = Directory.CreateDirectory(Path.Combine(_root, "plain"));
        var guarded = Path.Combine(_root, "guarded");

        Assert.Equal(FolderCreation.Made, TryCreate(guarded));

        Assert.Equal(
            plain.GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access),
            new DirectoryInfo(guarded).GetAccessControl().GetSecurityDescriptorSddlForm(AccessControlSections.Access));
    }

    [Fact]
    public void A_released_ancestor_leaves_the_folder_above_it_free_to_rename_and_is_found_again_to_remove_from()
    {
        var above = Directory.CreateDirectory(Path.Combine(_root, "above")).FullName;
        var ancestor = Directory.CreateDirectory(Path.Combine(above, "A")).FullName;
        var folder = Path.Combine(ancestor, "one");
        var moved = Path.Combine(_root, "above-moved");
        using var made = new MadeFolders { ExistingAncestor = ancestor };
        Assert.Equal(FolderCreation.Made, _guard.TryCreateFolder(folder, made, out _));

        made.Release();
        Directory.Move(above, moved);
        Directory.Move(moved, above);

        Assert.True(_guard.TryRemoveEmptyFolder(folder, made));
        Assert.False(Directory.Exists(folder));
    }

    [Fact]
    public void Nothing_is_removed_where_the_released_ancestors_path_leads_to_another_folder()
    {
        var ancestor = Directory.CreateDirectory(Path.Combine(_root, "A")).FullName;
        var folder = Path.Combine(ancestor, "one");
        var aside = Path.Combine(_root, "A-aside");
        using var made = new MadeFolders { ExistingAncestor = ancestor };
        Assert.Equal(FolderCreation.Made, _guard.TryCreateFolder(folder, made, out _));

        made.Release();
        Directory.Move(ancestor, aside);
        Directory.CreateDirectory(folder);

        Assert.False(_guard.TryRemoveEmptyFolder(folder, made));
        Assert.True(Directory.Exists(folder));
        Assert.True(Directory.Exists(Path.Combine(aside, "one")));
    }

    [Fact]
    public void Nothing_is_removed_where_a_junction_on_the_released_ancestors_path_has_been_retargeted()
    {
        var first = Directory.CreateDirectory(Path.Combine(_root, "first")).FullName;
        var second = Directory.CreateDirectory(Path.Combine(_root, "second")).FullName;
        var chosen = Path.Combine(_root, "chosen");
        MakeJunction(chosen, first);
        var folder = Path.Combine(chosen, "one");
        using var made = new MadeFolders { ExistingAncestor = chosen };
        Assert.Equal(FolderCreation.Made, _guard.TryCreateFolder(folder, made, out _));

        made.Release();
        Directory.Delete(chosen);
        MakeJunction(chosen, second);
        var inSecond = Directory.CreateDirectory(Path.Combine(second, "one")).FullName;

        Assert.False(_guard.TryRemoveEmptyFolder(folder, made));
        Assert.True(Directory.Exists(inSecond));
        Assert.True(Directory.Exists(Path.Combine(first, "one")));
    }

    // A directory junction needs no privilege, which a symbolic link does, so these tests
    // always make one and fail where it cannot be made.
    private static void MakeJunction(string link, string target)
    {
        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/c mklink /J \"{link}\" \"{target}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        })!;
        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        process.WaitForExit();
        Assert.True(process.ExitCode == 0, $"mklink /J failed: {output}");
    }

    [Fact]
    public void A_copy_whose_delete_is_refused_is_left_and_the_cause_the_delete_gave_is_recorded()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "loaded")).FullName;
        var copy = Path.Combine(destination, "payload.dll");

        // A library loaded from the file makes Windows refuse its delete. The discard's open
        // asking for DELETE is granted, so the refusal comes from the delete itself.
        using var image = new LoadedImage(copy);

        var refusal = Record.Exception(() => File.Delete(copy));
        Assert.True(refusal is UnauthorizedAccessException or IOException,
            $"the file with a library loaded from it was not refused a delete (got {refusal?.GetType().Name ?? "no exception"})");
        Assert.True(File.Exists(copy));

        AssertTheDiscardsOpenIsGranted(destination, "payload.dll");

        Assert.False(_guard.DiscardAt(copy, out var code));
        Assert.Equal(ErrorAccessDenied, code);
        Assert.Equal(refusal!.HResult & 0xFFFF, code);
        Assert.True(File.Exists(copy));
    }

    [Fact]
    public void A_read_only_copy_whose_delete_is_refused_keeps_the_attributes_it_had()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "loaded-read-only")).FullName;
        var copy = Path.Combine(destination, "payload.dll");
        using var image = new LoadedImage(copy);
        File.SetAttributes(copy, File.GetAttributes(copy) | FileAttributes.ReadOnly | FileAttributes.Hidden);
        var before = File.GetAttributes(copy);
        AssertTheDiscardsOpenIsGranted(destination, "payload.dll");

        Assert.False(_guard.DiscardAt(copy, out _));

        Assert.Equal(before, File.GetAttributes(copy));
        Assert.True(File.Exists(copy));
    }

    [Fact]
    public void A_read_only_copy_another_program_holds_open_is_released_from_its_name_at_once()
    {
        // The POSIX form lets the name go while a handle that shares delete is still open,
        // so a new file can take the name straight away; the older form would leave the
        // name until that handle closed.
        var destination = Directory.CreateDirectory(Path.Combine(_root, "held-open")).FullName;
        var copy = Path.Combine(destination, "payload.msi");
        File.WriteAllBytes(copy, new byte[16]);
        File.SetAttributes(copy, File.GetAttributes(copy) | FileAttributes.ReadOnly);
        using var holder = new FileStream(copy, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

        Assert.True(_guard.DiscardAt(copy, out _));

        File.WriteAllText(copy, "a new file at the same name");
        Assert.Equal("a new file at the same name", File.ReadAllText(copy));
    }

    [Fact]
    public void A_read_only_copy_is_deleted_by_the_older_form_with_its_attribute_cleared()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "older-form")).FullName;
        var copy = Path.Combine(destination, "payload.msi");
        File.WriteAllBytes(copy, new byte[16]);
        File.SetAttributes(copy, File.GetAttributes(copy) | FileAttributes.ReadOnly);

        using (var folder = DirectoryGuard.OpenDirectoryFollow(destination, out _))
        using (var child = OpenTheCopyAsTheDiscardDoes(folder!, "payload.msi", out var attributes))
        {
            Assert.True(DirectoryGuard.DeleteClearingReadOnly(child, attributes));
        }

        Assert.False(File.Exists(copy));
    }

    [Fact]
    public void A_read_only_copy_the_older_form_cannot_delete_has_its_attribute_put_back_and_the_deletes_cause_kept()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "older-form-refused")).FullName;
        var copy = Path.Combine(destination, "payload.dll");
        using var image = new LoadedImage(copy);
        File.SetAttributes(copy, File.GetAttributes(copy) | FileAttributes.ReadOnly | FileAttributes.Hidden);
        var before = File.GetAttributes(copy);
        // A read-only file is refused its delete whatever else holds it, so the refusal that
        // counts here is the one a file with a library loaded from it gives once it is not
        // read-only; the cause kept is that one.
        File.SetAttributes(copy, before & ~FileAttributes.ReadOnly);
        var refusal = Record.Exception(() => File.Delete(copy));
        Assert.True(refusal is UnauthorizedAccessException or IOException,
            $"the file with a library loaded from it was not refused a delete (got {refusal?.GetType().Name ?? "no exception"})");
        File.SetAttributes(copy, before);

        bool deleted;
        int cause;
        using (var folder = DirectoryGuard.OpenDirectoryFollow(destination, out _))
        using (var child = OpenTheCopyAsTheDiscardDoes(folder!, "payload.dll", out var attributes))
        {
            deleted = DirectoryGuard.DeleteClearingReadOnly(child, attributes);
            cause = Marshal.GetLastWin32Error();
        }

        Assert.False(deleted);
        Assert.Equal(ErrorAccessDenied, cause);
        Assert.Equal(refusal!.HResult & 0xFFFF, cause);
        Assert.Equal(before, File.GetAttributes(copy));
        Assert.True(File.Exists(copy));
    }

    // What an earlier Move left in the destination.

    private static void Write(string path, int length) => File.WriteAllBytes(path, new byte[length]);

    [Fact]
    public void Clearing_the_leftovers_removes_each_copy_and_each_empty_probe_file_and_nothing_else()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "leftovers")).FullName;
        var copyWithBytes = Path.Combine(destination, HandleDestinationGuard.TemporaryCopyName());
        var emptyCopy = Path.Combine(destination, HandleDestinationGuard.TemporaryCopyName());
        var emptyProbe = Path.Combine(destination, InHandFolders.NewProbeName());
        var probeWithBytes = Path.Combine(destination, InHandFolders.NewProbeName());
        var other = Path.Combine(destination, "InstallerClean-other.tmp");
        var cached = Path.Combine(destination, "a.msi");
        var subfolder = Directory.CreateDirectory(Path.Combine(destination, "sub")).FullName;
        var inSubfolder = Path.Combine(subfolder, HandleDestinationGuard.TemporaryCopyName());
        Write(copyWithBytes, 4096);
        Write(emptyCopy, 0);
        Write(emptyProbe, 0);
        Write(probeWithBytes, 3);
        Write(other, 0);
        Write(cached, 10);
        Write(inSubfolder, 10);
        using var folder = _guard.Open(destination, out _)!;

        _guard.ClearLeftovers(folder);

        Assert.False(File.Exists(copyWithBytes));
        Assert.False(File.Exists(emptyCopy));
        Assert.False(File.Exists(emptyProbe));
        Assert.True(File.Exists(probeWithBytes));
        Assert.True(File.Exists(other));
        Assert.True(File.Exists(cached));
        Assert.True(File.Exists(inSubfolder));
    }

    [Fact]
    public void A_copy_the_same_guard_is_still_writing_is_left_and_stays_open_through_the_clearing()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "still-writing")).FullName;
        using var folder = _guard.Open(destination, out _)!;
        using var copy = _guard.CreateCopy(folder, out _)!;
        copy.Content.Write(new byte[100], 0, 100);
        var name = Assert.Single(Directory.GetFiles(destination));
        Assert.True(HandleDestinationGuard.IsTemporaryCopyName(Path.GetFileName(name)));

        _guard.ClearLeftovers(folder);

        Assert.True(File.Exists(name));
        copy.Content.Write(new byte[100], 0, 100);
        copy.Content.Flush();
        Assert.Equal(200, copy.Content.Length);
    }

    [Fact]
    public void A_copy_held_open_for_reading_only_is_left()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "held-for-reading")).FullName;
        var held = Path.Combine(destination, HandleDestinationGuard.TemporaryCopyName());
        var released = Path.Combine(destination, HandleDestinationGuard.TemporaryCopyName());
        Write(held, 64);
        Write(released, 64);
        using var folder = _guard.Open(destination, out _)!;
        using (new FileStream(held, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            _guard.ClearLeftovers(folder);

            Assert.True(File.Exists(held));
        }
        Assert.False(File.Exists(released));
    }

    [Fact]
    public void An_empty_file_is_discarded_by_the_empty_only_form()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "empty-child")).FullName;
        var file = Path.Combine(destination, "empty.tmp");
        Write(file, 0);

        using var folder = DirectoryGuard.OpenDirectoryFollow(destination, out _);
        Assert.True(DirectoryGuard.TryDiscardEmptyChild(folder!, "empty.tmp", out _));

        Assert.False(File.Exists(file));
    }

    [Fact]
    public void A_file_that_holds_something_is_left_by_the_empty_only_form_with_ERROR_FILE_EXISTS()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "full-child")).FullName;
        var file = Path.Combine(destination, "full.tmp");
        Write(file, 1);

        using var folder = DirectoryGuard.OpenDirectoryFollow(destination, out _);
        Assert.False(DirectoryGuard.TryDiscardEmptyChild(folder!, "full.tmp", out var code));

        Assert.Equal(Kernel32.ERROR_FILE_EXISTS, code);
        Assert.True(File.Exists(file));
    }

    [Fact]
    public void A_file_that_is_not_there_is_answered_gone_by_the_empty_only_form()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "no-child")).FullName;

        using var folder = DirectoryGuard.OpenDirectoryFollow(destination, out _);
        Assert.True(DirectoryGuard.TryDiscardEmptyChild(folder!, "missing.tmp", out _));
    }

    /// <summary>
    /// A copy of a system library at the path given, loaded into this process until it is
    /// disposed. Windows refuses to delete a file that a library is loaded from.
    /// </summary>
    private sealed class LoadedImage : IDisposable
    {
        private readonly nint _module;

        public LoadedImage(string path)
        {
            File.Copy(Path.Combine(Environment.SystemDirectory, "version.dll"), path);
            _module = NativeLibrary.Load(path);
        }

        public void Dispose() => NativeLibrary.Free(_module);
    }

    private static Microsoft.Win32.SafeHandles.SafeFileHandle OpenTheCopyAsTheDiscardDoes(
        Microsoft.Win32.SafeHandles.SafeFileHandle folder, string leaf, out uint attributes)
    {
        var child = DirectoryGuard.OpenChildNoFollow(
            folder, leaf, DirectoryGuard.DiscardAccess, Ntdll.FILE_OPEN, DirectoryGuard.DiscardOptions);
        Assert.NotNull(child);
        Assert.True(Kernel32.GetFileInformationByHandle(child, out var info));
        attributes = info.dwFileAttributes;
        return child;
    }

    /// <summary>
    /// The discard's own open of the copy, with its access and options, is granted: so the
    /// refusal the discard records comes from the delete and not from the open.
    /// </summary>
    private static void AssertTheDiscardsOpenIsGranted(string destination, string leaf)
    {
        using var folder = DirectoryGuard.OpenDirectoryFollow(destination, out var folderCode);
        Assert.True(folder is not null, $"the folder did not open (Win32 error {folderCode})");
        using var opened = DirectoryGuard.OpenChildNoFollow(
            folder, leaf, DirectoryGuard.DiscardAccess, Ntdll.FILE_OPEN,
            DirectoryGuard.DiscardOptions, out var status);
        Assert.True(opened is not null,
            $"the discard's open was refused (Win32 error {Ntdll.RtlNtStatusToDosError(status)})");
    }

    [Fact]
    public void A_folder_at_the_copy_s_name_is_left_and_recorded_as_a_folder()
    {
        var destination = Directory.CreateDirectory(Path.Combine(_root, "named-folder")).FullName;
        var copyName = Directory.CreateDirectory(Path.Combine(destination, "payload.msi")).FullName;

        Assert.False(_guard.DiscardAt(copyName, out var code));

        Assert.Equal(Kernel32.ERROR_DIRECTORY_NOT_SUPPORTED, code);
        Assert.True(Directory.Exists(copyName));
    }

    [Fact]
    public void A_copy_name_swapped_for_a_link_is_not_followed_to_its_target()
    {
        // The real destination holds a child named like the copy, but that child is a
        // link to a file elsewhere. The discard opens the child relative to a handle on
        // the destination folder without following the child's link, finds a reparse
        // point and leaves it, so the file the link points at is untouched, and records
        // the reparse point as the cause. Best-effort: a link needs a privilege not every
        // host grants.
        var outside = Directory.CreateDirectory(Path.Combine(_root, "outside")).FullName;
        var decoy = Path.Combine(outside, "decoy.txt");
        File.WriteAllText(decoy, "untouched");

        var destination = Directory.CreateDirectory(Path.Combine(_root, "destination")).FullName;
        var copyName = Path.Combine(destination, "payload.msi");
        try
        {
            File.CreateSymbolicLink(copyName, decoy);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return;
        }

        Assert.False(_guard.DiscardAt(copyName, out var code));

        Assert.Equal(Kernel32.ERROR_REPARSE_POINT_ENCOUNTERED, code);
        Assert.True(File.Exists(decoy));
    }
}
