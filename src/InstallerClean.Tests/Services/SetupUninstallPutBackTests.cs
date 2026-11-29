using System.Text;
using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

// The setup's uninstall runs the command line's put-back before it removes any file. Inno
// Setup cannot read the C#, so this holds the names the script spells to the command line's
// own: a switch renamed on one side would have every uninstall put nothing back.
public class SetupUninstallPutBackTests
{
    private static string[] UninstallRunEntries()
    {
        using var stream = typeof(SetupUninstallPutBackTests).Assembly.GetManifestResourceStream("Repository.InstallerClean.iss")
            ?? throw new InvalidOperationException("The test assembly holds no Repository.InstallerClean.iss.");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        var lines = reader.ReadToEnd().Split('\n').Select(line => line.TrimEnd('\r')).ToList();

        var start = lines.FindIndex(line => line.Trim() == "[UninstallRun]");
        Assert.True(start >= 0, "The setup script has no [UninstallRun] section.");
        return lines.Skip(start + 1)
            .TakeWhile(line => !line.TrimStart().StartsWith("[", StringComparison.Ordinal))
            .Where(line => line.Trim().Length > 0 && !line.TrimStart().StartsWith(";", StringComparison.Ordinal))
            .ToArray();
    }

    [Fact]
    public void The_uninstall_runs_the_command_line_in_the_install_folder_with_the_put_back_switch()
    {
        var entry = Assert.Single(UninstallRunEntries());

        Assert.Contains($@"Filename: ""{{app}}\{PutBackTaskTarget.CommandLineFileName}""", entry, StringComparison.Ordinal);
        Assert.Contains($@"Parameters: ""{CliContract.PutBackSwitch}""", entry, StringComparison.Ordinal);
    }

    [Fact]
    public void The_uninstalls_put_back_waits_for_the_command_line_and_shows_no_window()
    {
        var entry = Assert.Single(UninstallRunEntries());

        Assert.Contains("runhidden", entry, StringComparison.Ordinal);
        Assert.Contains("waituntilterminated", entry, StringComparison.Ordinal);
        Assert.DoesNotContain("nowait", entry, StringComparison.Ordinal);
        Assert.Contains("RunOnceId:", entry, StringComparison.Ordinal);
    }
}
