using System.Runtime.InteropServices;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;
using Microsoft.Win32.SafeHandles;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// A file's second name and the mark that makes its first name unusable, on a real NTFS
/// folder: what a Move or Delete rests on when it makes a file unusable where it stands
/// for the last look. Each test pins one fact about Windows, so a Windows that behaved
/// otherwise fails here.
/// </summary>
public sealed class DirectoryGuardMarkTests : IDisposable
{
    private static readonly byte[] Content = [1, 2, 3, 4, 5];

    private readonly string _installer = TestTemp.NewFolder("ic-mark-");
    private readonly string _spare;
    private readonly string _destination;

    public DirectoryGuardMarkTests()
    {
        _spare = Path.Combine(_installer, "spare");
        _destination = Path.Combine(_installer, "destination");
        Directory.CreateDirectory(_spare);
        Directory.CreateDirectory(_destination);
    }

    public void Dispose() => TestTemp.Delete(_installer);

    private string Cached(string name, FileAttributes attributes = FileAttributes.Normal)
    {
        var path = Path.Combine(_installer, name);
        File.WriteAllBytes(path, Content);
        File.SetAttributes(path, attributes);
        return path;
    }

    /// <summary>
    /// Opens <paramref name="path"/> as a batch holds a file: the hold's access, with the right
    /// to write attributes for a read-only file, sharing deletion and nothing else, not
    /// following a link.
    /// </summary>
    private static SafeFileHandle Hold(string path, bool readOnly = false)
    {
        var access = HandleInHandFolder.HoldAccess | (readOnly ? Kernel32.FILE_WRITE_ATTRIBUTES : 0);
        var handle = Kernel32.CreateFile(
            path, access, Kernel32.FILE_SHARE_DELETE, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        var error = Marshal.GetLastWin32Error();
        Assert.False(handle.IsInvalid, $"the hold of {path} was refused: {error}");
        return handle;
    }

    private static SafeFileHandle Folder(string path)
    {
        var folder = DirectoryGuard.OpenDirectoryFollow(path, out var error);
        Assert.True(folder is not null, $"the folder {path} would not open: {error}");
        return folder!;
    }

    private static Kernel32.BY_HANDLE_FILE_INFORMATION Info(SafeFileHandle handle)
    {
        Assert.True(Kernel32.GetFileInformationByHandle(handle, out var info));
        return info;
    }

    private static FileStamp Stamp(SafeFileHandle handle)
    {
        Assert.True(FileStampReader.TryStamp(handle, Info(handle), out var stamp));
        return stamp;
    }

    /// <summary>The file's stamp, creation time and attributes, read by path through an open that shares everything.</summary>
    private static (FileStamp Stamp, long Created, uint Attributes, uint Links) StateOf(string path)
    {
        using var handle = Kernel32.CreateFile(
            path, Kernel32.FILE_READ_ATTRIBUTES, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        Assert.False(handle.IsInvalid, $"{path} would not open to be read: {Marshal.GetLastWin32Error()}");
        var info = Info(handle);
        var created = ((long)info.ftCreationTime.dwHighDateTime << 32) | info.ftCreationTime.dwLowDateTime;
        return (Stamp(handle), created, info.dwFileAttributes, info.nNumberOfLinks);
    }

    private static int AttributesError(string path) =>
        Kernel32.GetFileAttributesEx(path, Kernel32.GetFileExInfoStandard, out _) ? 0 : Marshal.GetLastWin32Error();

    private static int OpenError(string path, FileAccess access, FileShare share)
    {
        try
        {
            using var _ = new FileStream(path, FileMode.Open, access, share);
            return 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return ex.HResult & 0xFFFF;
        }
    }

    /// <summary>
    /// Makes the second name as the app makes it: through the file's handle, with the name a
    /// leaf relative to a handle on the folder it goes in, never a path.
    /// </summary>
    private static void Link(SafeFileHandle file, string folder, string leaf)
    {
        using var directory = Folder(folder);
        Assert.True(DirectoryGuard.LinkByHandle(file, directory, leaf, out var error), $"the second name was refused: {error}");
    }

    private static DeleteMark Mark(SafeFileHandle handle)
    {
        Assert.True(
            DirectoryGuard.MarkForDelete(handle, Info(handle).dwFileAttributes, out var mark),
            $"the mark was refused: {Marshal.GetLastWin32Error()}");
        Assert.NotEqual(DeleteMark.None, mark);
        return mark;
    }

    // ---- The second name ----

    [Fact]
    public void A_second_name_made_through_the_handle_is_the_same_file_in_the_folder_the_handle_names()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");

        using (var held = Hold(path))
        {
            Link(held, _spare, "a.msi");
            Assert.Equal(2u, Info(held).nNumberOfLinks);
        }

        Assert.Equal(StateOf(path).Stamp.Identity, StateOf(spare).Stamp.Identity);
        Assert.Equal(Content, File.ReadAllBytes(spare));
        Assert.Equal(Content, File.ReadAllBytes(path));
    }

    [Fact]
    public void A_second_name_replaces_nothing()
    {
        var path = Cached("a.msi");
        var taken = Path.Combine(_spare, "a.msi");
        File.WriteAllBytes(taken, [9]);

        using var held = Hold(path);
        using var directory = Folder(_spare);

        Assert.False(DirectoryGuard.LinkByHandle(held, directory, "a.msi", out var error));
        Assert.Equal(Kernel32.ERROR_ALREADY_EXISTS, error);
        Assert.Equal([9], File.ReadAllBytes(taken));
        Assert.Equal(1u, Info(held).nNumberOfLinks);
    }

    /// <summary>
    /// Why the comparison with the check's reading is made before the second name: making it
    /// moves the change time, which that reading carries. It also sets the archive attribute,
    /// which the reading does not carry, and changes nothing else.
    /// </summary>
    [Fact]
    public void Making_a_second_name_moves_the_change_time_and_sets_the_archive_attribute_and_nothing_else()
    {
        var path = Cached("a.msi");
        var before = StateOf(path);
        Thread.Sleep(50);

        using (var held = Hold(path)) Link(held, _spare, "a.msi");

        var after = StateOf(path);
        Assert.True(after.Stamp.ChangeTime > before.Stamp.ChangeTime, "the change time did not move");
        Assert.Equal(before.Stamp with { ChangeTime = 0 }, after.Stamp with { ChangeTime = 0 });
        Assert.Equal(before.Created, after.Created);
        Assert.Equal((uint)FileAttributes.Normal, before.Attributes);
        Assert.Equal((uint)FileAttributes.Archive, after.Attributes);
    }

    // ---- The hold that shares deletion ----

    [Fact]
    public void A_hold_sharing_deletion_alone_refuses_every_open_to_read_or_write_and_lets_in_one_to_delete()
    {
        var path = Cached("a.msi");

        using var held = Hold(path);

        Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION, OpenError(path, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
        Assert.Equal(Kernel32.ERROR_SHARING_VIOLATION, OpenError(path, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete));
        using var deleting = Kernel32.CreateFile(
            path, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        Assert.False(deleting.IsInvalid);
    }

    /// <summary>
    /// The second handle a batch opens on the second name is let in beside the first only
    /// because both share deletion, and it is let in whether the first name is marked yet or not.
    /// </summary>
    [Fact]
    public void The_second_name_opens_beside_the_hold_before_and_after_the_mark()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");

        using var first = Hold(path);
        Link(first, _spare, "a.msi");
        using var before = Hold(spare);
        var mark = Mark(first);
        using var after = Hold(spare);

        Assert.True(DirectoryGuard.ClearDeleteMark(first, mark));
    }

    // ---- The mark ----

    [Fact]
    public void A_marked_name_refuses_a_read_of_its_attributes_and_an_open_while_its_second_name_answers()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");

        using var held = Hold(path);
        Link(held, _spare, "a.msi");
        var mark = Mark(held);

        Assert.Equal(Kernel32.ERROR_ACCESS_DENIED, AttributesError(path));
        Assert.Equal(Kernel32.ERROR_ACCESS_DENIED, OpenError(path, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete));
        Assert.Contains(path, Directory.GetFiles(_installer), StringComparer.OrdinalIgnoreCase);
        Assert.Equal(0, AttributesError(spare));

        Assert.True(DirectoryGuard.ClearDeleteMark(held, mark));
        Assert.Equal(0, AttributesError(path));
    }

    /// <summary>
    /// What a Delete reads before it finishes: whether the name is still marked, through the
    /// handle it holds on that name.
    /// </summary>
    [Fact]
    public void A_name_reads_as_marked_for_delete_after_the_mark_and_not_after_it_is_cleared()
    {
        var path = Cached("a.msi");

        using var held = Hold(path);

        Assert.Equal(false, DirectoryGuard.IsMarkedForDelete(held));
        var mark = Mark(held);
        Assert.Equal(true, DirectoryGuard.IsMarkedForDelete(held));
        Assert.True(DirectoryGuard.ClearDeleteMark(held, mark));
        Assert.Equal(false, DirectoryGuard.IsMarkedForDelete(held));
    }

    /// <summary>
    /// The hold shares deletion, so a program that opened the name with the right to delete it
    /// can take the mark off through its own handle, and the hold's handle then reads it as off.
    /// </summary>
    [Fact]
    public void A_mark_taken_off_through_another_handle_opened_with_the_right_to_delete_reads_as_off_through_the_hold()
    {
        var path = Cached("a.msi");

        using var held = Hold(path);
        using var other = Kernel32.CreateFile(
            path, Ntdll.DELETE, Kernel32.FILE_SHARE_ALL, IntPtr.Zero,
            Kernel32.OPEN_EXISTING, Kernel32.FILE_FLAG_OPEN_REPARSE_POINT, IntPtr.Zero);
        Assert.False(other.IsInvalid, $"the open to delete was refused: {Marshal.GetLastWin32Error()}");
        var mark = Mark(held);
        Assert.Equal(true, DirectoryGuard.IsMarkedForDelete(held));

        Assert.True(DirectoryGuard.ClearDeleteMark(other, mark), $"the clear was refused: {Marshal.GetLastWin32Error()}");

        Assert.Equal(false, DirectoryGuard.IsMarkedForDelete(held));
        Assert.Equal(0, AttributesError(path));
    }

    /// <summary>
    /// A cleared mark changes nothing on disk, so a file a not-clean look leaves in its place is
    /// the file the check read: the same identity, bytes, times and attributes, read-only
    /// included, which the POSIX form ignores rather than clears.
    /// </summary>
    [Theory]
    [InlineData(FileAttributes.Normal)]
    [InlineData(FileAttributes.ReadOnly | FileAttributes.Archive)]
    public void Clearing_the_mark_leaves_the_file_as_it_was(FileAttributes attributes)
    {
        var path = Cached("a.msi", attributes);
        var before = StateOf(path);
        Thread.Sleep(50);

        using (var held = Hold(path, readOnly: attributes.HasFlag(FileAttributes.ReadOnly)))
        {
            var mark = Mark(held);
            Assert.True(DirectoryGuard.ClearDeleteMark(held, mark), $"the clear was refused: {Marshal.GetLastWin32Error()}");
        }

        Assert.Equal(before, StateOf(path));
        File.SetAttributes(path, FileAttributes.Normal);
        Assert.Equal(Content, File.ReadAllBytes(path));
    }

    /// <summary>
    /// The older form, for a Windows that does not take the POSIX form, set and cleared the way
    /// <see cref="DirectoryGuard.MarkForDelete"/> sets it there: a read-only file has its
    /// attribute cleared for the mark, and it is put back once the mark is off.
    /// </summary>
    [Fact]
    public void The_older_form_on_a_read_only_file_is_cleared_and_the_attribute_put_back()
    {
        var path = Cached("a.msi", FileAttributes.ReadOnly | FileAttributes.Archive);
        var before = StateOf(path);

        using (var held = Hold(path, readOnly: true))
        {
            Assert.True(DirectoryGuard.DeleteClearingReadOnly(held, Info(held).dwFileAttributes));
            Assert.Equal(Kernel32.ERROR_ACCESS_DENIED, AttributesError(path));

            Assert.True(DirectoryGuard.ClearDeleteMark(held, DeleteMark.Older));
            Assert.True(DirectoryGuard.PutReadOnlyBack(held));
        }

        var after = StateOf(path);
        Assert.Equal(before.Attributes, after.Attributes);
        Assert.Equal(before.Stamp with { ChangeTime = 0 }, after.Stamp with { ChangeTime = 0 });
        File.SetAttributes(path, FileAttributes.Normal);
        Assert.Equal(Content, File.ReadAllBytes(path));
    }

    /// <summary>
    /// What a process killed with the mark on leaves: Windows closes its handle, the marked
    /// name goes, and the file is whole under its second name.
    /// </summary>
    [Fact]
    public void Closing_a_marked_name_leaves_the_file_whole_under_its_second_name()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");

        using (var held = Hold(path))
        {
            Link(held, _spare, "a.msi");
            Mark(held);
        }

        Assert.False(File.Exists(path));
        Assert.Equal(Content, File.ReadAllBytes(spare));
        Assert.Equal(1u, StateOf(spare).Links);
    }

    // ---- The three endings, with a handle on each name ----

    /// <summary>
    /// A Delete after a clean look: the second name is marked and closed while the first is
    /// still marked, and the first name's close then deletes the file.
    /// </summary>
    [Fact]
    public void Marking_both_names_and_closing_the_second_first_deletes_the_file()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");

        using (var first = Hold(path))
        {
            Link(first, _spare, "a.msi");
            using (var second = Hold(spare))
            {
                Mark(first);
                Mark(second);
            }

            Assert.False(File.Exists(spare));
            Assert.Contains(path, Directory.GetFiles(_installer), StringComparer.OrdinalIgnoreCase);
        }

        Assert.False(File.Exists(path));
        Assert.False(File.Exists(spare));
    }

    /// <summary>
    /// A look that is not clean: the first name's mark is taken off before the second name is
    /// marked and closed, so at no moment is the file marked under every name it has.
    /// </summary>
    [Fact]
    public void Clearing_the_first_and_closing_the_marked_second_leaves_the_file_in_its_place()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");
        var identity = StateOf(path).Stamp.Identity;

        using (var first = Hold(path))
        {
            Link(first, _spare, "a.msi");
            using (var second = Hold(spare))
            {
                var mark = Mark(first);
                Assert.True(DirectoryGuard.ClearDeleteMark(first, mark));
                Mark(second);
            }

            Assert.False(File.Exists(spare));
        }

        Assert.False(File.Exists(spare));
        Assert.Equal(Content, File.ReadAllBytes(path));
        var after = StateOf(path);
        Assert.Equal(identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Links);
    }

    /// <summary>
    /// A Move to a folder on the same volume: the second name is renamed into the destination
    /// while the first is marked, and the first name's close leaves the file there alone.
    /// </summary>
    [Fact]
    public void Renaming_the_second_name_away_and_closing_the_marked_first_leaves_the_file_at_the_destination()
    {
        var path = Cached("a.msi");
        var spare = Path.Combine(_spare, "a.msi");
        var moved = Path.Combine(_destination, "a.msi");
        var identity = StateOf(path).Stamp.Identity;

        using (var first = Hold(path))
        {
            Link(first, _spare, "a.msi");
            using var second = Hold(spare);
            Mark(first);
            using (var destination = Folder(_destination))
                Assert.True(DirectoryGuard.RenameByHandle(second, destination, "a.msi", out var error), $"the rename was refused: {error}");
            first.Dispose();

            Assert.False(File.Exists(path));
            Assert.False(File.Exists(spare));
        }

        Assert.Equal(Content, File.ReadAllBytes(moved));
        var after = StateOf(moved);
        Assert.Equal(identity, after.Stamp.Identity);
        Assert.Equal(1u, after.Links);
    }
}
