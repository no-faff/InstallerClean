using InstallerClean.Cli;
using InstallerClean.Helpers;
using InstallerClean.Resources;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The put-back run's output and exit code (<see cref="Program.RunPutBack"/>), against a
/// recovery that answers what each test says.
/// </summary>
public class CliPutBackTests
{
    private const string Installer = @"C:\Windows\Installer";

    private sealed class ScriptedRecovery(Func<InHandRecoveryResult> answer) : IInHandRecovery
    {
        public List<string> Asked { get; } = [];

        public Task<InHandRecoveryResult> RecoverAsync(string installerFolder, CancellationToken cancellationToken)
        {
            Asked.Add(installerFolder);
            return Task.FromResult(answer());
        }
    }

    private static (int Code, string Output) Run(IInHandRecovery recovery)
    {
        var original = Console.Out;
        using var buffer = new StringWriter();
        try
        {
            Console.SetOut(buffer);
            var code = Program.RunPutBack(recovery, Installer);
            return (code, buffer.ToString());
        }
        finally
        {
            Console.SetOut(original);
        }
    }

    private static string Lines(InHandRecoveryResult result) =>
        string.Concat(PutBackReport.PutBackRunLines(result).Select(l => l + Environment.NewLine));

    [Fact]
    public void A_run_that_put_files_back_prints_the_report_lines_and_nothing_else_and_exits_ok()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi", Installer + @"\b.msp"]);

        var (code, output) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(Lines(result), output);
        Assert.NotEqual(string.Empty, output);
        Assert.Equal(CliContract.PutBackExitCode(result), code);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void A_run_with_nothing_to_put_back_prints_nothing_and_exits_ok()
    {
        var (code, output) = Run(new ScriptedRecovery(() => InHandRecoveryResult.None));

        Assert.Equal(string.Empty, output);
        Assert.Equal(CliExitCode.Ok, code);
    }

    [Fact]
    public void A_run_that_left_a_file_prints_both_lines_and_exits_partial()
    {
        var result = new InHandRecoveryResult(
            [Installer + @"\a.msi"], LeftNameTaken: 1, LeftForALaterScan: [Installer + @"\b.msp"]);

        var (code, output) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(Lines(result), output);
        Assert.Equal(2, PutBackReport.PutBackRunLines(result).Count());
        Assert.Equal(CliExitCode.Partial, code);
    }

    [Fact]
    public void A_run_that_put_none_back_and_left_one_exits_error()
    {
        var result = new InHandRecoveryResult(
            Array.Empty<string>(), LeftRefused: 1, LeftForALaterScan: [Installer + @"\b.msp"]);

        var (code, output) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(Lines(result), output);
        Assert.Equal(CliExitCode.Error, code);
    }

    [Fact]
    public void The_recovery_is_asked_about_the_folder_the_run_is_given()
    {
        var recovery = new ScriptedRecovery(() => InHandRecoveryResult.None);

        Run(recovery);

        Assert.Equal([Installer], recovery.Asked);
    }

    [Fact]
    public void A_recovery_cancelled_prints_the_cancelled_line_only_and_exits_cancelled()
    {
        var (code, output) = Run(new ScriptedRecovery(() => throw new OperationCanceledException()));

        Assert.Equal(Strings.Cli_Cancelled + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Cancelled, code);
    }

    [Fact]
    public void A_recovery_cancelled_part_way_prints_what_it_put_back_then_the_cancelled_line()
    {
        var soFar = new InHandRecoveryResult([Installer + @"\a.msi"]);

        var (code, output) = Run(new ScriptedRecovery(() => throw new InHandRecoveryCancelledException(soFar)));

        Assert.Equal(Lines(soFar) + Strings.Cli_Cancelled + Environment.NewLine, output);
        Assert.Equal(CliExitCode.Cancelled, code);
    }

    [Fact]
    public void A_recovery_that_stopped_part_way_with_nothing_put_back_exits_error()
    {
        var result = new InHandRecoveryResult(Array.Empty<string>()) { StoppedPartWay = true };

        var (code, _) = Run(new ScriptedRecovery(() => result));

        Assert.Equal(CliExitCode.Error, code);
    }

    [Theory]
    [InlineData("/putback")]
    [InlineData("/PutBack")]
    public void An_extra_argument_after_the_put_back_switch_gets_the_put_back_hint(string command) =>
        Assert.Equal(Strings.Cli_PutBackTooManyArguments, Program.TooManyArgumentsHint(command));

    [Theory]
    [InlineData("/m", nameof(Strings.Cli_TooManyArguments))]
    [InlineData("/s", nameof(Strings.Cli_TooManyArgumentsNoPath))]
    [InlineData("/d", nameof(Strings.Cli_TooManyArgumentsNoPath))]
    public void An_extra_argument_after_the_other_commands_keeps_their_hint(string command, string expected) =>
        Assert.Equal(
            typeof(Strings).GetProperty(expected)!.GetValue(null),
            Program.TooManyArgumentsHint(command));

    [Fact]
    public void A_put_back_that_stopped_part_way_says_so()
    {
        var result = new InHandRecoveryResult([Installer + @"\a.msi"]) { StoppedPartWay = true };

        Assert.Equal(
            [string.Format(Strings.Cli_PutBackPutBack, "a.msi"), Strings.Cli_PutBackStoppedPartWay],
            PutBackReport.PutBackRunLines(result));
    }
}
