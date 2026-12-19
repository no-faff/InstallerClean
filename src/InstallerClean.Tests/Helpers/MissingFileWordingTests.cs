using InstallerClean.Cli;
using InstallerClean.Resources;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// What the English says about a file Windows has a record for that is not in the
/// Installer folder, on each surface that says it: the Details note for an installer
/// and for an update, the command line and the Application log.
/// </summary>
public class MissingFileWordingTests
{
    [Fact]
    public void The_installer_note_says_when_Windows_needs_the_file_and_keeps_its_recovery_advice()
    {
        var note = MachineContract.English(() => Strings.Body_RegisteredMissingFromDisk);
        var paragraphs = note.Split(["\n\n", "\r\n\r\n"], StringSplitOptions.None);

        Assert.Equal(2, paragraphs.Length);
        Assert.Equal(
            "Windows needs this installer file only when it updates, repairs or uninstalls the program. " +
            "Because it's missing, Windows then looks for the program's original installer instead and, " +
            "if that has gone too, the step fails.",
            paragraphs[0]);
        Assert.StartsWith("To put it back, you need the installer for the version you already have", paragraphs[1]);
        Assert.EndsWith("but Microsoft doesn't guarantee it.", paragraphs[1]);
    }

    [Fact]
    public void The_update_note_says_what_the_files_absence_does_and_gives_no_installer_advice()
    {
        var note = MachineContract.English(() => Strings.Body_RegisteredMissingFromDisk_Update);

        Assert.Equal(
            "Windows needs this update file only when it repairs the program or removes a later update. " +
            "Because it's missing, either of those can quietly undo this update, and the program loses its fixes.",
            note);
    }

    [Fact]
    public void The_command_line_says_when_Windows_needs_the_file_and_limits_the_advice_to_an_installer()
    {
        var one = MachineContract.English(() => Strings.Cli_MissingFromDisk_Singular);
        var many = MachineContract.English(() => Strings.Cli_MissingFromDisk_Plural);

        Assert.Contains("Windows needs it only when it updates, repairs or uninstalls that program. " +
            "Because it's missing, that can fail, or quietly undo an update. " +
            "To put a missing .msi file back, you need the installer for the version you already have, " +
            "from the program's maker.", one);
        Assert.Contains("Windows needs these files only when it updates, repairs or uninstalls those programs. " +
            "Because they're missing, that can fail, or quietly undo an update. " +
            "To put a missing .msi file back, you need the installer for the version you already have of that program, " +
            "from the program's maker.", many);
        Assert.All(new[] { one, many }, line =>
        {
            Assert.DoesNotContain("causes no trouble", line);
            Assert.DoesNotContain("cause no trouble", line);
            Assert.Contains("{1}", line);
            Assert.EndsWith("but Microsoft doesn't guarantee it.", line);
        });
    }

    [Fact]
    public void The_log_entries_say_when_Windows_needs_the_file()
    {
        var one = MachineContract.English(() => Strings.Cli_EventLogMissingFromDisk_Singular);
        var many = MachineContract.English(() => Strings.Cli_EventLogMissingFromDisk_Plural);

        Assert.EndsWith("names a file that is not in the Installer cache. " +
            "Windows needs it only when it updates, repairs or uninstalls the affected program. " +
            "Because it's missing, that can fail, or quietly undo an update.", one);
        Assert.EndsWith("name a file that is not in the Installer cache. " +
            "Windows needs these files only when it updates, repairs or uninstalls the affected programs. " +
            "Because they're missing, that can fail, or quietly undo an update.", many);
    }
}
