using System.ComponentModel;
using System.IO.Abstractions.TestingHelpers;
using NSubstitute;
using InstallerClean.Helpers;
using InstallerClean.Models;
using InstallerClean.Resources;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// A Move to a folder Windows refuses with error 448 (behind a link made without administrator
/// rights) stops with a message naming the real folder. A runner cannot produce the refusal,
/// since a link it makes with administrator rights is trusted, so the guard answers it here.
/// </summary>
public class MoveFilesServiceRefusedLinkTests
{
    private const string SourceDir = @"C:\Windows\Installer";
    private const string DestDir = @"D:\backup\installer";

    private static (MoveFilesService Service, string Source) ServiceWhoseProbeFails(
        int failureCode, WriteProbeRefusal refusal, ILinkFinder finder)
    {
        var fs = new MockFileSystem();
        var source = $@"{SourceDir}\a.msi";
        fs.AddFile(source, new MockFileData("payload"));
        fs.AddDirectory(DestDir);
        var guard = Substitute.For<IDestinationGuard>();
        guard.TryProbeWritable(Arg.Any<string>(), out Arg.Any<int>(), out Arg.Any<WriteProbeRefusal>())
            .Returns(call =>
            {
                call[1] = failureCode;
                call[2] = refusal;
                return false;
            });
        var service = new MoveFilesService(fs, null, null, null, guard, installerFolderOverride: null)
        {
            LinkFinder = finder,
        };
        return (service, source);
    }

    [Theory]
    [InlineData(WriteProbeRefusal.CreateFailed)]
    [InlineData(WriteProbeRefusal.CreateRefusedAccess)]
    [InlineData(WriteProbeRefusal.ReadBackRefusedAccess)]
    [InlineData(WriteProbeRefusal.FolderOpen)]
    public async Task A_probe_refused_with_448_names_the_real_folder_in_the_command_lines_words(WriteProbeRefusal refusal)
    {
        var (service, source) = ServiceWhoseProbeFails(448, refusal, new FixedLinkFinder(@"E:\real\installer"));

        var ex = await Assert.ThrowsAsync<LocalisedAccessException>(() =>
            service.MoveFilesAsync(StandingChecks.Of(new[] { source }), DestDir));

        Assert.Equal(string.Format(Strings.Cli_DestinationLinkRefused, DestDir, @"E:\real\installer"), ex.Message);
        Assert.Equal(
            string.Format(Strings.Error_DestinationLinkRefused, DestDir, @"E:\real\installer"),
            ex.RefusedLink!.ForWindow());
        Assert.Equal(448, Assert.IsType<Win32Exception>(ex.InnerException).NativeErrorCode);
    }

    [Fact]
    public async Task A_probe_refused_with_448_with_no_real_folder_to_name_says_so()
    {
        var (service, source) = ServiceWhoseProbeFails(448, WriteProbeRefusal.CreateFailed, FixedLinkFinder.FindingNothing());

        var ex = await Assert.ThrowsAsync<LocalisedAccessException>(() =>
            service.MoveFilesAsync(StandingChecks.Of(new[] { source }), DestDir));

        Assert.Equal(string.Format(Strings.Cli_DestinationLinkRefusedNoFolder, DestDir), ex.Message);
        Assert.Equal(
            string.Format(Strings.Error_DestinationLinkRefusedNoFolder, DestDir), ex.RefusedLink!.ForWindow());
    }

    [Fact]
    public async Task A_probe_refused_any_other_way_never_asks_for_a_link()
    {
        var finder = new FixedLinkFinder(@"E:\real");
        var (service, source) = ServiceWhoseProbeFails(5, WriteProbeRefusal.CreateRefusedAccess, finder);

        var ex = await Assert.ThrowsAsync<LocalisedAccessException>(() =>
            service.MoveFilesAsync(StandingChecks.Of(new[] { source }), DestDir));

        Assert.Equal(string.Format(Strings.Error_CannotWriteFolder, DestDir), ex.Message);
        Assert.Null(ex.RefusedLink);
        Assert.Equal(0, finder.Asked);
    }
}
