using System.Xml.Linq;
using InstallerClean.Helpers;
using InstallerClean.Services;
using InstallerClean.Tests.Helpers;

namespace InstallerClean.Tests.Services;

/// <summary>
/// The XML <see cref="PutBackTaskDefinition"/> gives Task Scheduler, parsed back with
/// <see cref="XDocument"/> and read element by element. The settings, triggers, author and escaping
/// are those of the one builder every put-back task goes through, read here through a task that
/// names an executable (<see cref="ExeTaskDefinition.Xml"/>); the PowerShell task's own action is
/// read below.
/// </summary>
public sealed class PutBackTaskDefinitionTests
{
    private static readonly XNamespace Ns = "http://schemas.microsoft.com/windows/2004/02/mit/task";
    private const string Exe = @"C:\Program Files\InstallerClean\installerclean-cli.exe";
    private static readonly DateTime MadeAt = new(2026, 11, 30, 21, 15, 7);

    private static XElement Task(string commandLine = Exe, DateTime? madeAt = null) =>
        XDocument.Parse(ExeTaskDefinition.Xml(commandLine, madeAt ?? MadeAt)).Root!;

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
        var xml = ExeTaskDefinition.Xml(path, MadeAt);
        Assert.Contains("&amp;", xml);
        Assert.Contains("&lt;", xml);
        var command = XDocument.Parse(xml).Root!.Element(Ns + "Actions")!.Element(Ns + "Exec")!.Element(Ns + "Command")!.Value;
        Assert.Equal("\"" + path + "\"", command);
    }

    // The task whose action runs Windows PowerShell with the put-back written out in it.

    private const string PowerShell = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
    private const string InstallerFolder = @"C:\Windows\Installer";
    private const string TaskFolder = "InstallerClean";
    private const string Batch = "0123456789abcdef0123456789abcdef";

    private static XElement PowerShellTask(string installerFolder = InstallerFolder, DateTime? madeAt = null) =>
        System.Xml.Linq.XDocument.Parse(
            PutBackTaskDefinition.PowerShellXml(PowerShell, installerFolder, TaskFolder, Batch, madeAt ?? MadeAt)).Root!;

    private static XElement PowerShellExec(XElement task) => task.Element(Ns + "Actions")!.Elements().Single();

    [Fact]
    public void The_PowerShell_task_xml_parses_as_a_Task_in_the_task_scheduler_namespace()
    {
        var document = new System.Xml.XmlDocument();
        document.LoadXml(PutBackTaskDefinition.PowerShellXml(PowerShell, InstallerFolder, TaskFolder, Batch, MadeAt));

        Assert.Equal("Task", document.DocumentElement!.LocalName);
        Assert.Equal(Ns.NamespaceName, document.DocumentElement.NamespaceURI);
    }

    [Fact]
    public void The_PowerShell_tasks_one_action_runs_the_quoted_PowerShell_path_with_no_working_folder()
    {
        var exec = PowerShellExec(PowerShellTask());

        Assert.Equal(Ns + "Exec", exec.Name);
        Assert.Equal("\"" + PowerShell + "\"", exec.Element(Ns + "Command")!.Value);
        Assert.Null(exec.Element(Ns + "WorkingDirectory"));
    }

    [Fact]
    public void The_PowerShell_arguments_start_with_no_profile_non_interactive_and_the_command_in_quotes_and_end_with_a_quote()
    {
        var arguments = PowerShellExec(PowerShellTask()).Element(Ns + "Arguments")!.Value;

        Assert.StartsWith("-NoProfile -NonInteractive -Command \"", arguments, StringComparison.Ordinal);
        Assert.EndsWith("\"", arguments, StringComparison.Ordinal);
        Assert.Equal(PutBackTaskDefinition.PowerShellArguments(InstallerFolder, TaskFolder, Batch), arguments);
    }

    [Theory]
    [InlineData("-ExecutionPolicy")]
    [InlineData("-WindowStyle")]
    [InlineData("-EncodedCommand")]
    public void The_PowerShell_arguments_hold_no_switch_that_changes_policy_hides_a_window_or_encodes_the_command(string switchName)
    {
        var arguments = PutBackTaskDefinition.PowerShellArguments(InstallerFolder, TaskFolder, Batch);

        Assert.DoesNotContain(switchName, arguments, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(@"C:\Windows\Installer")]
    [InlineData(@"C:\Temp\O'Brien\Installer")]
    [InlineData(@"D:\Tom & Jerry\a<b>\Installer")]
    public void The_script_holds_no_double_quote_so_the_quotes_round_the_command_are_the_only_ones(string installerFolder)
    {
        var script = PutBackTaskDefinition.PowerShellScript(installerFolder, TaskFolder, Batch);
        var arguments = PutBackTaskDefinition.PowerShellArguments(installerFolder, TaskFolder, Batch);

        Assert.DoesNotContain("\"", script);
        Assert.Equal(2, arguments.Count(c => c == '"'));
    }

    [Fact]
    public void An_installer_folder_with_an_apostrophe_is_in_the_script_with_the_apostrophe_doubled()
    {
        var script = PutBackTaskDefinition.PowerShellScript(@"C:\Temp\O'Brien\Installer", TaskFolder, Batch);

        Assert.Contains(@"$i='C:\Temp\O''Brien\Installer';", script, StringComparison.Ordinal);
        Assert.DoesNotContain(@"O'Brien", script, StringComparison.Ordinal);
    }

    [Fact]
    public void An_installer_folder_with_a_trailing_backslash_is_in_the_script_without_it()
    {
        var script = PutBackTaskDefinition.PowerShellScript(@"C:\Windows\Installer\", TaskFolder, Batch);

        Assert.Contains(@"$i='C:\Windows\Installer';", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_names_the_apps_folder_in_the_installer_folder_the_task_folder_and_the_batchs_task()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("'\\" + InHandFolders.FolderName + "'", script, StringComparison.Ordinal);
        Assert.Contains("'\\" + TaskFolder + "'", script, StringComparison.Ordinal);
        Assert.Contains("'Put back " + Batch + "'", script, StringComparison.Ordinal);
        Assert.Contains("'\\" + Batch + "'", script, StringComparison.Ordinal);
        Assert.Contains("-not (G $t '" + Batch + "')", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_finds_each_folder_in_its_holders_listing_and_keeps_its_task_where_a_listing_fails()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("function G($f,$n){@(Get-ChildItem -LiteralPath $f -Directory -Force -ErrorAction Stop|Where-Object{$_.Name -eq $n}).Count}",
            script, StringComparison.Ordinal);
        Assert.Contains("$q=1;if(-not (Test-Path -LiteralPath $t)){try{$q=G $i '" + InHandFolders.FolderName + "'}catch{}}if($q){",
            script, StringComparison.Ordinal);
        Assert.Contains("$k=0;if(-not (Test-Path -LiteralPath ($t+'\\" + Batch + "'))){"
            + "try{$k=-not (G $t '" + Batch + "')}catch{try{$k=-not (G $i '" + InHandFolders.FolderName + "')}catch{}}}if($k){",
            script, StringComparison.Ordinal);
        Assert.DoesNotContain("-Filter", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_holds_the_fixed_parts_of_the_English_put_back_entries_and_event_ids_3008_and_3009()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("Put-back: put back into the Installer folder", script, StringComparison.Ordinal);
        Assert.Contains("Put-back: did not put back into the Installer folder", script, StringComparison.Ordinal);
        Assert.Contains(") '" + CliContract.EntryTypeFor(CliEventClass.ScanPutBackNotice) + "' 3008}", script, StringComparison.Ordinal);
        Assert.Contains(") '" + CliContract.EntryTypeFor(CliEventClass.ScanLeftInHandNotice) + "' 3009}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_moves_only_msi_and_msp_files_and_sets_the_put_back_exit_codes_and_exits_once_at_the_end()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("'.msi'", script, StringComparison.Ordinal);
        Assert.Contains("'.msp'", script, StringComparison.Ordinal);
        Assert.Contains("if($l.Count -or $x){$z=" + CliExitCode.Error + ";if($p.Count){$z=" + CliExitCode.Partial + "}}",
            script, StringComparison.Ordinal);
        Assert.EndsWith("exit $z", script, StringComparison.Ordinal);
        Assert.Equal(script.IndexOf("exit", StringComparison.Ordinal), script.LastIndexOf("exit", StringComparison.Ordinal));
    }

    [Fact]
    public void The_script_takes_the_apps_turn_in_full_language_unless_the_apps_folder_is_shown_absent()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("if($ExecutionContext.SessionState.LanguageMode -eq 'FullLanguage'){", script, StringComparison.Ordinal);
        Assert.Contains("$g=1;try{$null=[IO.File]::GetAttributes($t)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){$g=0}}"
            + "if($g){try{while(1){", script, StringComparison.Ordinal);
        Assert.Contains("catch{if(-not (E $_.Exception ([Threading.WaitHandleCannotBeOpenedException]))){throw}}", script, StringComparison.Ordinal);
        Assert.Contains("[Threading.Mutex]::OpenExisting('" + PutBackTurn.Name + "',[Security.AccessControl.MutexRights]'Synchronize, Modify')",
            script, StringComparison.Ordinal);
        Assert.Contains("[Threading.Mutex]::new($false,'" + PutBackTurn.Name + "',[ref]$n,$s)", script, StringComparison.Ordinal);
        Assert.Contains("$h=$u.WaitOne(" + (long)PutBackTurn.Wait.TotalMilliseconds + ")", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_answers_75_only_where_its_wait_for_the_turn_runs_out_and_otherwise_goes_on()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("$h=$u.WaitOne(" + (long)PutBackTurn.Wait.TotalMilliseconds + ");if(-not $h){$z=" + CliExitCode.Transient + "}}",
            script, StringComparison.Ordinal);
        Assert.Equal(1, Occurrences(script, "$z=" + CliExitCode.Transient));
        Assert.Contains("}catch{}}}if(-not $z){try{", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_asks_whether_a_batchs_folder_is_held_only_in_full_language_and_only_where_a_file_is_left()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        // A sharing violation from a delete of the folder, which does not remove one that
        // holds anything, is a folder held so that it cannot be deleted.
        Assert.Contains("if($fl -and $cf.Count){$hd=$false;try{[IO.Directory]::Delete($d.FullName)}", script, StringComparison.Ordinal);
        Assert.Equal(1, Occurrences(script, "[IO.Directory]::Delete("));
        Assert.Contains("$fl=$ExecutionContext.SessionState.LanguageMode -eq 'FullLanguage';", script, StringComparison.Ordinal);
        Assert.Contains("$hd=$re.HResult -eq -2147024864", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_leaves_a_held_folders_file_out_only_where_its_move_found_it_in_use_or_not_found_or_never_listed_it()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        // Both the move's catch and, for a name that is taken, the open's.
        Assert.Equal(2, Occurrences(script, "if($re.HResult -eq -2147024864 -or (E $re ([IO.FileNotFoundException])) "
            + "-or (E $re ([IO.DirectoryNotFoundException]))){$so+=$f.FullName}"));
        Assert.Contains("if($hd){$cf=@($cf|Where-Object{-not(($so -contains $_.FullName) -or "
            + "(($lf -contains $d.FullName) -and ($ls -notcontains $_.FullName)) -or "
            + "($to -and ($tf -notcontains $d.FullName)))})}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_leaves_a_file_out_as_gone_only_where_Windows_answers_not_found()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("try{$null=[IO.File]::GetAttributes($f.FullName)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){continue}}",
            script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_counts_a_temporary_folder_that_is_not_there_as_listed_and_empty()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("-ErrorVariable le);$to=-not($le|Where-Object{$_.CategoryInfo.Category -ne 'ObjectNotFound'});",
            script, StringComparison.Ordinal);
        // A batch's folder whose listing met any error is not counted as listed.
        Assert.Contains("if(-not $le.Count){$lf+=$d.FullName}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_does_not_count_a_batchs_folder_removed_before_its_reading_as_a_stop()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("catch{$g=1;if($fl){try{$null=[IO.File]::GetAttributes($d.FullName)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){$g=0}}}"
            + "if($g){$x=1}}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_puts_a_file_whose_name_is_taken_with_those_in_use_only_where_its_open_is_a_sharing_violation_or_not_found()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("else{if($fl){try{[IO.File]::Open($f.FullName,'Open','Read','ReadWrite,Delete').Dispose()}"
            + "catch{$re=$_.Exception;if($re.InnerException){$re=$re.InnerException};"
            + "if($re.HResult -eq -2147024864 -or (E $re ([IO.FileNotFoundException])) -or (E $re ([IO.DirectoryNotFoundException]))){$so+=$f.FullName}}}}",
            script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_does_not_count_the_apps_folder_removed_before_its_reading_as_a_stop()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("catch{$g=1;if($fl){try{$null=[IO.File]::GetAttributes($t)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){$g=0}}}"
            + "if($g){$x=1}}", script, StringComparison.Ordinal);
    }

    private static int Occurrences(string text, string part)
    {
        var count = 0;
        for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    [Fact]
    public void The_script_makes_the_turn_with_every_administrator_and_SYSTEM_given_full_control()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("foreach($a in 'BuiltinAdministratorsSid','LocalSystemSid'){", script, StringComparison.Ordinal);
        Assert.Contains("[Security.AccessControl.MutexRights]'FullControl','Allow'", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_counts_a_turn_whose_holder_ended_without_letting_it_go_as_had()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("function E($e,$y){$e -is $y -or $e.InnerException -is $y}", script, StringComparison.Ordinal);
        Assert.Contains("catch{if(E $_.Exception ([Threading.AbandonedMutexException])){$h=1}}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_puts_back_reads_and_writes_only_with_the_turn_and_lets_it_go_before_its_tasks_deletion()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        var wait = script.IndexOf("WaitOne(", StringComparison.Ordinal);
        var body = script.IndexOf("if(-not $z){try{", StringComparison.Ordinal);
        const string definition = "function G($f,$n){@(Get-ChildItem -LiteralPath $f -Directory -Force -ErrorAction Stop|Where-Object{$_.Name -eq $n}).Count}";
        var g = script.IndexOf(definition, StringComparison.Ordinal);
        Assert.True(g > 0 && g < body, $"G defined at {g}, body at {body}.");
        var beforeBody = script.Substring(0, g) + script.Substring(g + definition.Length, body - g - definition.Length);
        Assert.DoesNotContain("Get-ChildItem", beforeBody, StringComparison.Ordinal);
        Assert.DoesNotContain("G $", beforeBody, StringComparison.Ordinal);
        Assert.DoesNotContain("Test-Path", beforeBody, StringComparison.Ordinal);
        var firstListing = script.IndexOf("Get-ChildItem", body, StringComparison.Ordinal);
        var lastLogCall = script.LastIndexOf("[Diagnostics.EventLog]", StringComparison.Ordinal);
        var release = script.IndexOf("}finally{if($h){try{$u.ReleaseMutex()}catch{}}}}", StringComparison.Ordinal);
        var deletion = script.IndexOf("DeleteTask(", StringComparison.Ordinal);

        Assert.True(wait > 0 && body > wait && firstListing > body && lastLogCall > firstListing
                && release > lastLogCall && deletion > release,
            $"Wait at {wait}, body at {body}, first listing at {firstListing}, last log call at {lastLogCall}, release at {release}, deletion at {deletion}.");
    }

    [Fact]
    public void The_script_takes_the_turn_and_waits_as_it_is_given()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch,
            turnName: @"Global\ICTestTurn", turnWait: TimeSpan.FromSeconds(2));

        Assert.Contains(@"OpenExisting('Global\ICTestTurn',", script, StringComparison.Ordinal);
        Assert.Contains(@"[Threading.Mutex]::new($false,'Global\ICTestTurn',", script, StringComparison.Ordinal);
        Assert.Contains("$h=$u.WaitOne(2000)", script, StringComparison.Ordinal);
        Assert.DoesNotContain(PutBackTurn.Name, script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_PowerShell_tasks_triggers_and_settings_are_those_of_the_command_line_task()
    {
        var powerShell = PowerShellTask();
        var commandLine = Task();

        Assert.Equal(commandLine.Element(Ns + "Triggers")!.ToString(), powerShell.Element(Ns + "Triggers")!.ToString());
        Assert.Equal(commandLine.Element(Ns + "Settings")!.ToString(), powerShell.Element(Ns + "Settings")!.ToString());
        Assert.Equal(commandLine.Element(Ns + "Principals")!.ToString(), powerShell.Element(Ns + "Principals")!.ToString());
        Assert.Equal(commandLine.Element(Ns + "RegistrationInfo")!.ToString(), powerShell.Element(Ns + "RegistrationInfo")!.ToString());
    }

    [Fact]
    public void The_PowerShell_arguments_with_an_ampersand_and_a_less_than_sign_in_the_folder_are_escaped_and_read_back_intact()
    {
        const string folder = @"D:\Tom & Jerry\a<b>\Installer";
        var xml = PutBackTaskDefinition.PowerShellXml(PowerShell, folder, TaskFolder, Batch, MadeAt);

        var arguments = XDocument.Parse(xml).Root!.Element(Ns + "Actions")!.Element(Ns + "Exec")!.Element(Ns + "Arguments")!.Value;

        Assert.Equal(PutBackTaskDefinition.PowerShellArguments(folder, TaskFolder, Batch), arguments);
    }

    [Fact]
    public void The_script_starts_by_fixing_the_module_path_to_PowerShells_own_modules_folder()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.StartsWith(@"$env:PSModulePath=$PSHOME+'\Modules';", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_writes_only_where_the_source_reads_as_registered_against_the_Application_log_after_any_registration()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        var registration = script.IndexOf("CreateEventSource", StringComparison.Ordinal);
        var reading = script.IndexOf("if([Diagnostics.EventLog]::LogNameFromSourceName('InstallerClean','.') -eq 'Application'){", StringComparison.Ordinal);
        var firstWrite = script.IndexOf("WriteEntry", StringComparison.Ordinal);

        Assert.True(registration > 0 && reading > registration && firstWrite > reading,
            $"Registration at {registration}, reading at {reading}, first write at {firstWrite}.");
    }

    [Fact]
    public void The_script_registers_the_apps_source_against_the_Application_log_only_where_no_source_of_that_name_is_registered()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        Assert.Contains("if(-not [Diagnostics.EventLog]::SourceExists('InstallerClean')){$c=1;"
            + "try{[Diagnostics.EventLog]::CreateEventSource('InstallerClean','Application')}catch{}}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_script_tries_an_entry_again_for_the_apps_settle_bound_only_under_a_source_new_to_the_run_and_only_on_InvalidOperationException()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);
        var tries = (int)(EventLogWriter.RegistrationSettleBound.Ticks / EventLogWriter.RegistrationSettleInterval.Ticks);

        Assert.Equal(20, tries);
        Assert.Contains("$e=$c*20;", script, StringComparison.Ordinal);
        Assert.Contains("Start-Sleep -Milliseconds 250", script, StringComparison.Ordinal);
        Assert.Contains("try{if($p.Count -or $l.Count){$c=0;", script, StringComparison.Ordinal);
        Assert.Contains("if($r -isnot [InvalidOperationException] -or $r -is [ObjectDisposedException] -or --$e -lt 0){return}", script, StringComparison.Ordinal);
    }

    [Fact]
    public void The_scripts_log_step_comes_after_the_moves_and_the_folders_reading()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch);

        var lastMove = script.LastIndexOf("Move-Item", StringComparison.Ordinal);
        var lastRead = script.LastIndexOf("$x=1", StringComparison.Ordinal);
        var firstLogCall = script.IndexOf("[Diagnostics.EventLog]", StringComparison.Ordinal);

        Assert.True(lastMove > 0 && lastRead > lastMove && firstLogCall > lastRead,
            $"Move at {lastMove}, reading at {lastRead}, first log call at {firstLogCall}.");
    }

    [Fact]
    public void The_script_writes_under_the_source_it_is_given_and_never_the_apps()
    {
        var script = PutBackTaskDefinition.PowerShellScript(InstallerFolder, TaskFolder, Batch, "ICTestSource");

        Assert.Contains("SourceExists('ICTestSource')", script, StringComparison.Ordinal);
        Assert.Contains("CreateEventSource('ICTestSource','Application')", script, StringComparison.Ordinal);
        Assert.Contains("WriteEntry('ICTestSource',", script, StringComparison.Ordinal);
        Assert.DoesNotContain("'InstallerClean'", script, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData('\u2018')]
    [InlineData('\u2019')]
    [InlineData('\u201A')]
    [InlineData('\u201B')]
    public void An_installer_folder_holding_a_typographic_single_quote_has_that_character_doubled(char quote)
    {
        var folder = @"C:\Temp\O" + quote + "Brien\\Installer";

        var script = PutBackTaskDefinition.PowerShellScript(folder, TaskFolder, Batch);

        Assert.Contains(@"$i='C:\Temp\O" + quote + quote + "Brien\\Installer';", script, StringComparison.Ordinal);
        Assert.DoesNotContain("\"", script);
    }
}
