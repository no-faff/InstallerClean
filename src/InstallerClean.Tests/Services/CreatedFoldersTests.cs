using System.IO.Abstractions;
using System.IO.Abstractions.TestingHelpers;
using InstallerClean.Services;
using NSubstitute;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The folders a Move makes on the way to its destination: which ones creating the
/// destination would make, and the removal of them again, which takes a folder only
/// while it is empty and stops at the first that is there and will not go.
/// </summary>
public class CreatedFoldersTests
{
    private readonly MockFileSystem _fs = new();

    // A full path with no short name in it: Windows resolves it as text and nothing on the
    // disk is looked at, so the folders exist only in the mock.
    private readonly string _root = @"C:\ic-created";
    private readonly IDestinationGuard _guard;

    public CreatedFoldersTests()
    {
        _fs.AddDirectory(_root);
        _guard = new ByPathDestinationGuard(_fs);
    }

    private string Folder(params string[] parts) => Path.Combine([_root, .. parts]);

    [Fact]
    public void The_destination_and_each_missing_folder_above_it_are_listed_destination_first()
    {
        var missing = CreatedFolders.MissingOnPath(_fs, Folder("a", "b", "c"));

        Assert.Equal([Folder("a", "b", "c"), Folder("a", "b"), Folder("a")], missing);
    }

    [Fact]
    public void A_missing_destination_in_a_folder_that_is_there_is_the_only_one_listed()
    {
        Assert.Equal([Folder("a")], CreatedFolders.MissingOnPath(_fs, Folder("a")));
    }

    [Fact]
    public void A_destination_that_is_there_lists_nothing()
    {
        _fs.AddDirectory(Folder("a", "b"));

        Assert.Empty(CreatedFolders.MissingOnPath(_fs, Folder("a", "b")));
    }

    [Fact]
    public void A_folder_above_the_destination_that_is_there_is_not_listed()
    {
        _fs.AddDirectory(Folder("a"));

        Assert.Equal([Folder("a", "b")], CreatedFolders.MissingOnPath(_fs, Folder("a", "b")));
    }

    [Fact]
    public void A_trailing_separator_on_the_destination_lists_each_folder_once()
    {
        var withSeparator = Folder("a", "b") + Path.DirectorySeparatorChar;

        Assert.Equal([Folder("a", "b"), Folder("a")], CreatedFolders.MissingOnPath(_fs, withSeparator));
    }

    [Fact]
    public void A_destination_spelled_with_a_parent_reference_lists_the_folders_the_create_makes()
    {
        var spelled = Path.Combine(Folder("a", "y"), "..", "z");

        Assert.Equal([Folder("a", "z"), Folder("a")], CreatedFolders.MissingOnPath(_fs, spelled));
    }

    [Fact]
    public void A_destination_that_cannot_be_spelled_as_a_full_path_lists_nothing()
    {
        Assert.Empty(CreatedFolders.MissingOnPath(_fs, Folder("a") + "\0"));
    }

    [Fact]
    public void A_drive_root_is_never_listed()
    {
        var nothingThere = Substitute.For<IFileSystem>();
        var directory = Substitute.For<IDirectory>();
        nothingThere.Directory.Returns(directory);
        var destination = Folder("a");

        var missing = CreatedFolders.MissingOnPath(nothingThere, destination);

        Assert.Equal(destination, missing[0]);
        Assert.All(missing, folder => Assert.False(string.IsNullOrEmpty(Path.GetDirectoryName(folder))));
    }

    private static FolderCreation Creating(IDestinationGuard guard, string folder) =>
        guard.TryCreateFolder(folder, Arg.Any<MadeFolders>(), out Arg.Any<Exception?>());

    private static FolderCreation CreatingAny(IDestinationGuard guard) =>
        guard.TryCreateFolder(Arg.Any<string>(), Arg.Any<MadeFolders>(), out Arg.Any<Exception?>());

    private static bool RemovingAny(IDestinationGuard guard) =>
        guard.TryRemoveEmptyFolder(Arg.Any<string>(), Arg.Any<MadeFolders>());

    /// <summary>What a Move that made <paramref name="folders"/> in the root holds, destination first.</summary>
    private MadeFolders Having(params string[] folders)
    {
        var made = new MadeFolders { ExistingAncestor = _root };
        made.Folders.AddRange(folders);
        return made;
    }

    private IDestinationGuard GuardAnswering(params (string Folder, FolderCreation Answer)[] answers)
    {
        var guard = Substitute.For<IDestinationGuard>();
        foreach (var (folder, answer) in answers)
            Creating(guard, folder).Returns(answer);
        return guard;
    }

    [Fact]
    public void Every_folder_the_guard_made_is_listed_destination_first_and_the_destination_is_not_created_again()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.Made), (Folder("a", "b"), FolderCreation.Made),
            (Folder("a", "b", "c"), FolderCreation.Made));
        var made = new MadeFolders();

        CreatedFolders.Create(_fs, guard, Folder("a", "b", "c"), made);

        Assert.Equal([Folder("a", "b", "c"), Folder("a", "b"), Folder("a")], made.Folders);
        Assert.False(_fs.Directory.Exists(Folder("a", "b", "c")));
    }

    [Fact]
    public void The_folders_are_created_top_most_first()
    {
        var guard = Substitute.For<IDestinationGuard>();
        CreatingAny(guard).Returns(FolderCreation.Made);

        CreatedFolders.Create(_fs, guard, Folder("a", "b", "c"), new MadeFolders());

        Received.InOrder(() =>
        {
            Creating(guard, Folder("a"));
            Creating(guard, Folder("a", "b"));
            Creating(guard, Folder("a", "b", "c"));
        });
    }

    [Fact]
    public void A_folder_the_guard_found_already_there_is_not_listed_though_it_looked_absent()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.Made), (Folder("a", "b"), FolderCreation.AlreadyThere),
            (Folder("a", "b", "c"), FolderCreation.Made));
        var made = new MadeFolders();

        CreatedFolders.Create(_fs, guard, Folder("a", "b", "c"), made);

        Assert.Equal([Folder("a", "b", "c")], made.Folders);
    }

    [Fact]
    public void A_folder_found_already_there_at_the_top_leaves_the_folders_below_it_listed()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.AlreadyThere), (Folder("a", "b"), FolderCreation.Made),
            (Folder("a", "b", "c"), FolderCreation.Made));
        var made = new MadeFolders();

        CreatedFolders.Create(_fs, guard, Folder("a", "b", "c"), made);

        Assert.Equal([Folder("a", "b", "c"), Folder("a", "b")], made.Folders);
    }

    [Fact]
    public void A_destination_found_already_there_lists_nothing()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.Made), (Folder("a", "b"), FolderCreation.AlreadyThere));
        var made = new MadeFolders();

        CreatedFolders.Create(_fs, guard, Folder("a", "b"), made);

        Assert.Empty(made.Folders);
    }

    [Fact]
    public void A_destination_that_is_there_before_the_create_asks_nothing_of_the_guard()
    {
        _fs.AddDirectory(Folder("a", "b"));
        var guard = Substitute.For<IDestinationGuard>();
        var made = new MadeFolders();

        CreatedFolders.Create(_fs, guard, Folder("a", "b"), made);

        Assert.Empty(made.Folders);
        CreatingAny(guard.DidNotReceive());
    }

    [Fact]
    public void A_failed_create_ends_the_creating_and_lists_only_the_folders_made_above_it()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.Made), (Folder("a", "b"), FolderCreation.Failed));
        var made = new MadeFolders();

        Assert.Throws<IOException>(() => CreatedFolders.Create(_fs, guard, Folder("a", "b", "c"), made));

        Assert.Equal([Folder("a")], made.Folders);
        Creating(guard.DidNotReceive(), Folder("a", "b", "c"));
    }

    [Fact]
    public void A_failed_create_of_the_top_most_folder_lists_nothing()
    {
        var guard = GuardAnswering((Folder("a"), FolderCreation.Failed));
        var made = new MadeFolders();

        Assert.Throws<IOException>(() => CreatedFolders.Create(_fs, guard, Folder("a", "b"), made));

        Assert.Empty(made.Folders);
    }

    [Fact]
    public void A_failed_create_throws_the_guards_failure_and_creates_nothing_through_the_filesystem()
    {
        var refusal = new UnauthorizedAccessException("refused");
        var guard = Substitute.For<IDestinationGuard>();
        Creating(guard, Folder("a")).Returns(FolderCreation.Made);
        Creating(guard, Folder("a", "b")).Returns(call =>
        {
            call[2] = refusal;
            return FolderCreation.Failed;
        });
        var made = new MadeFolders();

        var thrown = Assert.Throws<UnauthorizedAccessException>(
            () => CreatedFolders.Create(_fs, guard, Folder("a", "b"), made));

        Assert.Same(refusal, thrown);
        Assert.False(_fs.Directory.Exists(Folder("a")));
        Assert.Equal([Folder("a")], made.Folders);
    }

    [Fact]
    public void A_failed_create_the_guard_gives_no_cause_for_throws_an_IOException()
    {
        var guard = GuardAnswering((Folder("a"), FolderCreation.Failed));

        Assert.Throws<IOException>(() => CreatedFolders.Create(_fs, guard, Folder("a", "b"), new MadeFolders()));

        Assert.False(_fs.Directory.Exists(Folder("a")));
    }

    [Fact]
    public void A_destination_that_is_there_creates_nothing_through_the_filesystem()
    {
        var directory = Substitute.For<IDirectory>();
        directory.Exists(Arg.Any<string>()).Returns(true);
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.Directory.Returns(directory);
        fileSystem.Path.Returns(_fs.Path);

        var answer = CreatedFolders.Create(
            fileSystem, Substitute.For<IDestinationGuard>(), Folder("a"), new MadeFolders());

        Assert.Equal(FolderCreation.Made, answer);
        directory.DidNotReceive().CreateDirectory(Arg.Any<string>());
    }

    [Fact]
    public void A_drive_root_that_is_not_there_throws_what_the_filesystem_says_of_it()
    {
        var root = @"E:\";
        var directory = Substitute.For<IDirectory>();
        directory.When(d => d.CreateDirectory(root)).Do(_ => throw new DirectoryNotFoundException("no drive"));
        var fileSystem = Substitute.For<IFileSystem>();
        fileSystem.Directory.Returns(directory);
        fileSystem.Path.Returns(_fs.Path);

        Assert.Throws<DirectoryNotFoundException>(() => CreatedFolders.Create(
            fileSystem, Substitute.For<IDestinationGuard>(), root, new MadeFolders()));
    }

    [Theory]
    [InlineData(FolderCreation.InsideSystemFolder)]
    [InlineData(FolderCreation.InsideInstallerFolder)]
    public void A_create_refused_as_inside_a_forbidden_folder_answers_it_and_takes_away_what_was_made_above(
        FolderCreation refused)
    {
        var guard = GuardAnswering((Folder("a"), FolderCreation.Made), (Folder("a", "b"), refused));
        RemovingAny(guard).Returns(true);
        var made = new MadeFolders();

        var answer = CreatedFolders.Create(_fs, guard, Folder("a", "b", "c"), made);

        Assert.Equal(refused, answer);
        guard.Received(1).TryRemoveEmptyFolder(Folder("a"), made);
        Creating(guard.DidNotReceive(), Folder("a", "b", "c"));
        Assert.False(_fs.Directory.Exists(Folder("a", "b")));
    }

    [Fact]
    public void The_existing_ancestor_is_the_folder_that_was_there_before_the_create()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.AlreadyThere), (Folder("a", "b"), FolderCreation.Made));
        var made = new MadeFolders();

        CreatedFolders.Create(_fs, guard, Folder("a", "b"), made);

        Assert.Equal(_root, made.ExistingAncestor);
    }

    [Fact]
    public void A_guard_that_throws_leaves_the_folders_made_before_it_listed()
    {
        var guard = Substitute.For<IDestinationGuard>();
        Creating(guard, Folder("a")).Returns(FolderCreation.Made);
        Creating(guard, Folder("a", "b")).Returns(_ => throw new InvalidOperationException("refused"));
        var made = new MadeFolders();

        Assert.Throws<InvalidOperationException>(() => CreatedFolders.Create(_fs, guard, Folder("a", "b"), made));

        Assert.Equal([Folder("a")], made.Folders);
    }

    [Fact]
    public void Folders_already_in_the_list_are_left_where_they_are()
    {
        var guard = GuardAnswering(
            (Folder("a"), FolderCreation.AlreadyThere), (Folder("a", "b"), FolderCreation.Made));
        var made = new MadeFolders();
        made.Folders.Add("earlier");

        CreatedFolders.Create(_fs, guard, Folder("a", "b"), made);

        Assert.Equal(["earlier", Folder("a", "b")], made.Folders);
    }

    [Fact]
    public void Folders_that_are_empty_are_removed_in_the_order_given()
    {
        _fs.AddDirectory(Folder("a", "b", "c"));

        CreatedFolders.RemoveWhileEmpty(_fs, _guard, Having(Folder("a", "b", "c"), Folder("a", "b"), Folder("a")));

        Assert.False(_fs.Directory.Exists(Folder("a")));
        Assert.True(_fs.Directory.Exists(_root));
    }

    [Fact]
    public void A_folder_holding_a_file_is_left_and_keeps_every_folder_above_it()
    {
        _fs.AddDirectory(Folder("a", "b", "c"));
        _fs.AddFile(Path.Combine(Folder("a", "b"), "kept.txt"), new MockFileData("x"));

        CreatedFolders.RemoveWhileEmpty(_fs, _guard, Having(Folder("a", "b", "c"), Folder("a", "b"), Folder("a")));

        Assert.False(_fs.Directory.Exists(Folder("a", "b", "c")));
        Assert.True(_fs.File.Exists(Path.Combine(Folder("a", "b"), "kept.txt")));
        Assert.True(_fs.Directory.Exists(Folder("a")));
    }

    [Fact]
    public void A_folder_that_is_no_longer_there_is_passed_over()
    {
        _fs.AddDirectory(Folder("a", "b"));

        CreatedFolders.RemoveWhileEmpty(_fs, _guard, Having(Folder("a", "b", "c"), Folder("a", "b"), Folder("a")));

        Assert.False(_fs.Directory.Exists(Folder("a")));
    }

    [Fact]
    public void A_removal_that_throws_ends_without_throwing()
    {
        var guard = Substitute.For<IDestinationGuard>();
        RemovingAny(guard).Returns(_ => throw new InvalidOperationException("refused"));

        var thrown = Record.Exception(() => CreatedFolders.RemoveWhileEmpty(_fs, guard, Having(Folder("a"))));

        Assert.Null(thrown);
    }

    [Fact]
    public void A_removal_that_throws_ends_the_removal_at_that_folder()
    {
        var guard = Substitute.For<IDestinationGuard>();
        RemovingAny(guard).Returns(_ => throw new InvalidOperationException("refused"));

        var made = Having(Folder("a", "z"), Folder("a"));
        CreatedFolders.RemoveWhileEmpty(_fs, guard, made);

        RemovingAny(guard.Received(1));
        guard.Received(1).TryRemoveEmptyFolder(Folder("a", "z"), made);
    }

    [Fact]
    public void Each_folder_is_removed_through_the_guard_with_what_the_Move_made()
    {
        var guard = Substitute.For<IDestinationGuard>();
        RemovingAny(guard).Returns(true);
        var made = Having(Folder("a", "b", "c"), Folder("a", "b"), Folder("a"));

        CreatedFolders.RemoveWhileEmpty(_fs, guard, made);

        guard.Received(1).TryRemoveEmptyFolder(Folder("a", "b", "c"), made);
        guard.Received(1).TryRemoveEmptyFolder(Folder("a", "b"), made);
        guard.Received(1).TryRemoveEmptyFolder(Folder("a"), made);
        RemovingAny(guard.Received(3));
    }

    [Fact]
    public void No_folders_to_remove_asks_nothing_of_the_guard()
    {
        var guard = Substitute.For<IDestinationGuard>();

        CreatedFolders.RemoveWhileEmpty(_fs, guard, new MadeFolders());

        RemovingAny(guard.DidNotReceive());
    }
}
