using InstallerClean.Interop.Native;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// What a read of a cached file a registry record names shows. Only an answer that says
/// nothing is at the name, or that no file can have the name, shows it gone.
/// </summary>
public class RecordedCacheFileTests
{
    [Fact]
    public void A_file_is_there()
    {
        Assert.Equal(RecordedFileState.There, RecordedCacheFile.Classify(0, 0x20));
        Assert.Equal(RecordedFileState.There, RecordedCacheFile.Classify(0, 0));
    }

    [Fact]
    public void A_folder_is_not_a_file()
    {
        Assert.Equal(RecordedFileState.NotAFile,
            RecordedCacheFile.Classify(0, Kernel32.FILE_ATTRIBUTE_DIRECTORY));
    }

    // 2 and 3: nothing is at the name. 87, 123, 161 and 206: no file can have the name.
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(87)]
    [InlineData(123)]
    [InlineData(161)]
    [InlineData(206)]
    public void Nothing_at_the_name_and_a_name_no_file_can_have_are_gone(int error) =>
        Assert.Equal(RecordedFileState.Gone, RecordedCacheFile.Classify(error, 0));

    // 5, 32, 448 and 1920 are refusals. 21, 6, 53, 65, 67 and 1231 are a drive or a share that
    // did not answer. These are NOT SHOWN GONE on purpose, although
    // FrameworkFileSystem.IsPathUnreachableError groups the second kind with the absences: that
    // method decides whether a second read is worth making, and a file on a drive that did not
    // answer has not been shown to be gone.
    [Theory]
    [InlineData(5)]
    [InlineData(32)]
    [InlineData(448)]
    [InlineData(1920)]
    [InlineData(21)]
    [InlineData(6)]
    [InlineData(53)]
    [InlineData(65)]
    [InlineData(67)]
    [InlineData(1231)]
    public void Every_other_answer_does_not_show_the_file_gone(int error) =>
        Assert.Equal(RecordedFileState.NotShownGone, RecordedCacheFile.Classify(error, 0));

    [Fact]
    public void A_null_or_empty_path_names_no_file()
    {
        Assert.Equal(RecordedFileState.Gone, Classify(null));
        Assert.Equal(RecordedFileState.Gone, Classify(""));
    }

    // Reads real files through kernel32, so it runs on Windows only.
    [Fact]
    public void A_file_on_the_disk_is_there_and_a_folder_is_not_a_file()
    {
        var folder = Path.Combine(Path.GetTempPath(), "ictest-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            var file = Path.Combine(folder, "a.msi");
            File.WriteAllBytes(file, []);
            Assert.Equal(RecordedFileState.There, Classify(file));
            Assert.Equal(RecordedFileState.NotAFile, Classify(folder));
            Assert.Equal(RecordedFileState.Gone, Classify(Path.Combine(folder, "missing.msi")));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Fact]
    public void A_path_of_spaces_alone_names_no_file() =>
        Assert.Equal(RecordedFileState.Gone, Classify("   "));

    private static RecordedFileState Classify(string? path)
    {
        var (error, attributes) = RecordedCacheFile.ReadAttributes(path);
        return RecordedCacheFile.Classify(error, attributes);
    }
}
