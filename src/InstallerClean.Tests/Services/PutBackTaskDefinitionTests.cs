using System.Xml.Linq;
using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The XML <see cref="PutBackTaskDefinition.Xml"/> gives Task Scheduler, parsed back with
/// <see cref="XDocument"/> and read element by element.
/// </summary>
public sealed class PutBackTaskDefinitionTests
{
    private static readonly XNamespace Ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";
    private const string Exe = @"C:\Program Files\InstallerClean\installerclean-cli.exe";
    private static readonly DateTime MadeAt = new(2026, 11, 30, 21, 15, 7);

    private static XElement Task(string commandLine = Exe, DateTime? madeAt = null) =>
        XDocument.Parse(PutBackTaskDefinition.Xml(commandLine, madeAt ?? MadeAt)).Root!;

    private static XElement Settings(XElement task) => task.Element(Ns + "Settings")!;
    private static string Setting(string name) => Settings(Task()).Element(Ns + name)!.Value;

    [Fact]
    public void The_root_is_a_Task_in_the_task_scheduler_namespace_at_version_1_2()
    {
        var task = Task();
        Assert.Equal(Ns + "Task", task.Name);
        Assert.Equal("1.2", task.Attribute("version")!.Value);
    }

    [Fact]
    public void The_principal_is_SYSTEM_at_the_highest_run_level()
    {
        var principal = Task().Element(Ns + "Principals")!.Elements(Ns + "Principal").Single();
        Assert.Equal("S-1-5-18", principal.Element(Ns + "UserId")!.Value);
        Assert.Equal("HighestAvailable", principal.Element(Ns + "RunLevel")!.Value);
    }

    [Fact]
    public void There_is_one_start_up_trigger_and_one_sign_in_trigger_and_no_other()
    {
        var triggers = Task().Element(Ns + "Triggers")!.Elements().ToList();
        Assert.Equal(2, triggers.Count);
        Assert.Single(triggers, t => t.Name == Ns + "BootTrigger");
        Assert.Single(triggers, t => t.Name == Ns + "LogonTrigger");
    }

    [Fact]
    public void The_sign_in_trigger_names_no_account()
    {
        var logon = Task().Element(Ns + "Triggers")!.Element(Ns + "LogonTrigger")!;
        Assert.Null(logon.Element(Ns + "UserId"));
    }

    [Theory]
    [InlineData("2026-11-30T21:15:07", "2026-11-29T21:15:07", "2026-12-30T21:15:07")]
    [InlineData("2026-01-31T08:00:00", "2026-01-30T08:00:00", "2026-03-02T08:00:00")]
    [InlineData("2026-03-01T08:00:00", "2026-02-28T08:00:00", "2026-03-31T08:00:00")]
    [InlineData("2026-03-20T10:00:00", "2026-03-19T10:00:00", "2026-04-19T10:00:00")]
    [InlineData("2026-10-10T01:30:00", "2026-10-09T01:30:00", "2026-11-09T01:30:00")]
    [InlineData("2026-10-26T00:30:00", "2026-10-25T00:30:00", "2026-11-25T00:30:00")]
    public void Each_trigger_starts_a_day_before_the_task_is_made_and_ends_thirty_days_after_it_with_no_zone(string madeAtText, string start, string end)
    {
        var madeAt = DateTime.ParseExact(madeAtText, "yyyy-MM-dd'T'HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        foreach (var trigger in Task(madeAt: madeAt).Element(Ns + "Triggers")!.Elements())
        {
            Assert.Equal(start, trigger.Element(Ns + "StartBoundary")!.Value);
            Assert.Equal(end, trigger.Element(Ns + "EndBoundary")!.Value);
        }
    }

    [Fact]
    public void A_made_at_time_of_kind_Utc_or_with_ticks_is_written_to_the_second_and_without_a_zone()
    {
        var madeAt = new DateTime(2026, 11, 30, 21, 15, 7, DateTimeKind.Utc).AddTicks(1234567);
        var triggers = Task(madeAt: madeAt).Element(Ns + "Triggers")!.Elements().First();
        Assert.Equal("2026-11-29T21:15:07", triggers.Element(Ns + "StartBoundary")!.Value);
        Assert.Equal("2026-12-30T21:15:07", triggers.Element(Ns + "EndBoundary")!.Value);
    }

    [Fact]
    public void The_settings_let_one_run_start_late_on_battery_and_stop_after_ten_minutes()
    {
        Assert.Equal("IgnoreNew", Setting("MultipleInstancesPolicy"));
        Assert.Equal("false", Setting("DisallowStartIfOnBatteries"));
        Assert.Equal("false", Setting("StopIfGoingOnBatteries"));
        Assert.Equal("true", Setting("StartWhenAvailable"));
        Assert.Equal("false", Setting("Hidden"));
        Assert.Equal("PT10M", Setting("ExecutionTimeLimit"));
        Assert.Equal("PT0S", Setting("DeleteExpiredTaskAfter"));
    }

    [Fact]
    public void The_task_does_not_wait_for_a_network_and_has_no_network_settings()
    {
        var settings = Settings(Task());
        Assert.DoesNotContain(settings.Elements(Ns + "RunOnlyIfNetworkAvailable"), e => e.Value == "true");
        Assert.Null(settings.Element(Ns + "NetworkSettings"));
    }

    [Fact]
    public void The_one_action_runs_the_quoted_path_with_the_put_back_switch_and_no_working_folder()
    {
        var actions = Task().Element(Ns + "Actions")!;
        var exec = actions.Elements().Single();
        Assert.Equal(Ns + "Exec", exec.Name);
        Assert.Equal("\"" + Exe + "\"", exec.Element(Ns + "Command")!.Value);
        Assert.Equal(CliContract.PutBackSwitch, exec.Element(Ns + "Arguments")!.Value);
        Assert.Null(exec.Element(Ns + "WorkingDirectory"));
    }

    [Fact]
    public void The_registration_info_holds_the_author_and_description_constants()
    {
        var info = Task().Element(Ns + "RegistrationInfo")!;
        Assert.Equal(PutBackTaskDefinition.Author, info.Element(Ns + "Author")!.Value);
        Assert.Equal(PutBackTaskDefinition.Description, info.Element(Ns + "Description")!.Value);
    }

    [Fact]
    public void A_path_with_an_ampersand_and_a_less_than_sign_is_escaped_and_reads_back_intact()
    {
        const string path = @"C:\Tom & Jerry\a<b>\installerclean-cli.exe";
        var xml = PutBackTaskDefinition.Xml(path, MadeAt);
        Assert.Contains("&amp;", xml);
        Assert.Contains("&lt;", xml);
        var command = XDocument.Parse(xml).Root!.Element(Ns + "Actions")!.Element(Ns + "Exec")!.Element(Ns + "Command")!.Value;
        Assert.Equal("\"" + path + "\"", command);
    }
}
