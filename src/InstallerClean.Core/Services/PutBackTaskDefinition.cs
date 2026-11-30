using System.Globalization;
using System.Security;
using InstallerClean.Helpers;
using InstallerClean.Resources;

namespace InstallerClean.Services;

/// <summary>
/// The definition of one put-back task, as the XML Task Scheduler registers. It runs the
/// command line's <see cref="CliContract.PutBackSwitch"/>, or the same put-back written out
/// for Windows PowerShell (<see cref="PowerShellScript"/>), as SYSTEM at every start-up and at
/// any account's sign-in, for a set time from when it is made, after which Windows deletes it.
/// </summary>
internal static class PutBackTaskDefinition
{
    /// <summary>How long a task stays, so a PC left off for weeks still gets its put-back.</summary>
    internal static readonly TimeSpan Lifetime = Durations.FromDays(30);

    /// <summary>The task's author, as Task Scheduler shows it.</summary>
    internal const string Author = "No Faff InstallerClean";

    /// <summary>
    /// The task's description, as Task Scheduler shows it. English whatever the language of the
    /// PC, as the Application log's entries are.
    /// </summary>
    internal const string Description =
        "Puts back an installer file that InstallerClean had set aside when a Move or Delete was cut short. It removes itself once there is nothing to put back.";

    /// <summary>
    /// The task XML for a task made at <paramref name="madeAt"/>, local time, that runs the
    /// command line at <paramref name="commandLine"/>, a full path, with
    /// <see cref="CliContract.PutBackSwitch"/>.
    /// </summary>
    internal static string Xml(string commandLine, DateTime madeAt) =>
        Task(commandLine, CliContract.PutBackSwitch, madeAt);

    /// <summary>
    /// The task XML for a task made at <paramref name="madeAt"/>, local time, that runs Windows
    /// PowerShell at <paramref name="powerShell"/>, a full path, with the put-back written out in
    /// the task itself (<see cref="PowerShellScript"/>): the task of a copy whose command line no
    /// task may name. <paramref name="eventSource"/> is the event source its entries are written
    /// under.
    /// </summary>
    internal static string PowerShellXml(string powerShell, string installerFolder, string taskFolder, string batch, DateTime madeAt,
        string eventSource = EventLogWriter.SourceName) =>
        Task(powerShell, PowerShellArguments(installerFolder, taskFolder, batch, eventSource), madeAt);

    /// <summary>
    /// PowerShell's arguments: no profile, nothing asked of anyone, and the script as the
    /// command. The script holds no double quote, so the quotes round it are the only ones.
    /// </summary>
    internal static string PowerShellArguments(string installerFolder, string taskFolder, string batch,
        string eventSource = EventLogWriter.SourceName) =>
        "-NoProfile -NonInteractive -Command \"" + PowerShellScript(installerFolder, taskFolder, batch, eventSource) + "\"";

    /// <summary>
    /// The put-back as a Windows PowerShell script, for a copy whose command line no task may
    /// name. For each batch's folder in the app's own folder inside
    /// <paramref name="installerFolder"/>, it:
    /// <list type="bullet">
    /// <item>deletes the batch's empty files (<see cref="InHandFolders.IsProbeName"/> and no
    /// length), which were never in the Installer folder;</item>
    /// <item>moves each <c>.msi</c> and <c>.msp</c> file back into the Installer folder under its
    /// own name, where nothing has that name, and never in place of anything;</item>
    /// <item>removes the batch's folder where that leaves it empty, and the app's folder after
    /// the last.</item>
    /// </list>
    /// It changes nothing else: a file whose name is taken, one Windows refuses to move, a link,
    /// a batch's folder that is a link, and any other file stay where they are, for the next
    /// start-up and the next scan.
    ///
    /// It then reads the folder as it stands, as the command line's put-back does: every file
    /// still in a batch's folder but the app's own empty ones is left, whoever's put-back ran
    /// beside it, and a folder that will not list counts as a put-back stopped part way. Its exit
    /// code is <see cref="CliContract.PutBackExitCode"/>'s on that reading. It writes the
    /// Application log's put-back entries (3008 and 3009) in the app's words, and deletes its
    /// own task, <paramref name="batch"/>'s in <paramref name="taskFolder"/>, where that
    /// batch's folder is gone.
    ///
    /// THE ENTRIES GO WHERE <see cref="EventLogWriter"/> PUTS THEM. Where the script has an
    /// entry to write and the app's event source is not registered at all, it registers the
    /// source against the Application log, as the app's first entry does, and tries each
    /// entry again for the settle bound the app gives a source it has just registered
    /// (<see cref="EventLogWriter.RegistrationSettleBound"/>). Where the source is registered
    /// against another log, it writes nothing and registers nothing, and a run with nothing
    /// to write registers nothing. The task runs as SYSTEM, so a PC whose app has never written an entry still
    /// gets its put-back recorded.
    ///
    /// A FILE MOVES BY A RENAME THAT NEVER REPLACES: .NET's <c>File.Move</c>, and where the
    /// language PowerShell runs in has no .NET calls (Constrained Language Mode, under an
    /// application control policy), <c>Move-Item</c> without <c>-Force</c>, each failing where
    /// the name is taken. A folder of the name would take the file into itself under
    /// <c>Move-Item</c>, so a name anything has is left alone first. The rename is by path, and a
    /// running batch's file is still refused: the batch holds it sharing nothing, so Windows
    /// refuses the rename. In Constrained Language Mode the source's registration, the
    /// Application log entries and the task's own deletion are refused too; the next scan's
    /// put-back removes the task, or Windows does when its triggers end. Every step after the
    /// moves is its own try, so none can stop the put-back, and the first refused call of the
    /// log's step comes before any try again, so a refusal never waits.
    ///
    /// PowerShell looks for the commands the script uses only in its own modules folder, which
    /// the permissions rule judges with PowerShell itself
    /// (<see cref="PutBackTaskTarget.OfPowerShell"/>), never in a folder another program added
    /// to the module path.
    /// </summary>
    internal static string PowerShellScript(string installerFolder, string taskFolder, string batch,
        string eventSource = EventLogWriter.SourceName)
    {
        // A single quote ends a PowerShell string whichever of its forms it takes, so each is
        // doubled.
        static string Literal(string value)
        {
            var text = new System.Text.StringBuilder("'");
            foreach (var c in value)
            {
                if (c is '\'' or '\u2018' or '\u2019' or '\u201A' or '\u201B') text.Append(c);
                text.Append(c);
            }
            return text.Append('\'').ToString();
        }

        // The entries' text in English, with the names between its two halves.
        static (string Before, string After) Halves(Func<string> format)
        {
            var text = MachineCulture.English(() => string.Format(format(), NamesMark));
            var at = text.IndexOfOrdinal(NamesMark, StringComparison.Ordinal);
            return (text.Substring(0, at), text.Substring(at + NamesMark.Length));
        }
        var putBack = Halves(() => Strings.Cli_EventLogPutBackPutBack);
        var left = Halves(() => Strings.Cli_EventLogPutBackLeftInHand);
        var source = Literal(eventSource);

        // As EventLogWriter writes them: the entry type and Event ID of the scan's own notice,
        // each entry through W, the write the script defines below.
        string Entry(string list, (string Before, string After) text, CliEventClass kind) =>
            "if(" + list + ".Count){W (" + Literal(text.Before) + "+((" + list + "|Sort-Object -Unique) -join ', ')+"
            + Literal(text.After) + ") " + Literal(CliContract.EntryTypeFor(kind).ToString()) + " " + CliContract.EventIdFor(kind) + "}";

        // Tries after the first while the source is new, a pause apart: EventLogWriter's
        // settle bound over its interval.
        var settleTries = (int)(EventLogWriter.RegistrationSettleBound.Ticks / EventLogWriter.RegistrationSettleInterval.Ticks);

        var probe = "($f.Length -eq 0 -and $f.Name -match " + Literal(InHandFolders.ProbeNamePattern) + ")";
        const string link = "-match 'ReparsePoint'";

        return "$env:PSModulePath=$PSHOME+'\\Modules';"
            + "$i=" + Literal(PathText.TrimEndingDirectorySeparator(installerFolder)) + ";"
            + "$t=$i+" + Literal("\\" + InHandFolders.FolderName) + ";$p=@();$l=@();$x=0;"
            // The put-back.
            + "foreach($d in @(Get-ChildItem -LiteralPath $t -Directory -Force -ErrorAction SilentlyContinue)){"
            + "if($d.Attributes " + link + "){continue}"
            + "foreach($f in @(Get-ChildItem -LiteralPath $d.FullName -File -Force -ErrorAction SilentlyContinue)){"
            + "if($f.Attributes " + link + "){continue}"
            + "if" + probe + "{Remove-Item -LiteralPath $f.FullName -Force -ErrorAction SilentlyContinue}"
            + "elseif($f.Extension -eq '.msi' -or $f.Extension -eq '.msp'){"
            + "$n=$i+'\\'+$f.Name;"
            + "if(-not (Test-Path -LiteralPath $n)){"
            + "try{[IO.File]::Move($f.FullName,$n);$p+=$f.Name}"
            + "catch{try{Move-Item -LiteralPath $f.FullName -Destination $n -ErrorAction Stop;$p+=$f.Name}catch{}}}}}"
            + "if(-not @(Get-ChildItem -LiteralPath $d.FullName -Force -ErrorAction SilentlyContinue).Count){"
            + "Remove-Item -LiteralPath $d.FullName -ErrorAction SilentlyContinue}}"
            // The folder as it stands.
            + "if(Test-Path -LiteralPath $t){"
            + "try{foreach($d in @(Get-ChildItem -LiteralPath $t -Directory -Force -ErrorAction Stop)){"
            + "if($d.Attributes " + link + "){continue}"
            + "try{foreach($f in @(Get-ChildItem -LiteralPath $d.FullName -File -Force -ErrorAction Stop)){"
            + "if(-not " + probe + "){$l+=$f.Name}}}catch{$x=1}}}catch{$x=1}"
            + "if(-not @(Get-ChildItem -LiteralPath $t -Force -ErrorAction SilentlyContinue).Count){"
            + "Remove-Item -LiteralPath $t -ErrorAction SilentlyContinue}}"
            // The Application log, where there is an entry to write: the app's source
            // registered against it where no source of that name is registered, and the
            // entries written where the source is registered there. A registration another
            // process makes first, a second put-back task at the same start-up among them,
            // makes this one's refused; the reading after it decides whether to write either
            // way. W writes one entry, and tries it again for the settle bound where the
            // source was not registered when the run began and Windows refuses the write
            // with InvalidOperationException, as EventLogWriter does.
            + "try{if($p.Count -or $l.Count){$c=0;if(-not [Diagnostics.EventLog]::SourceExists(" + source + ")){$c=1;"
            + "try{[Diagnostics.EventLog]::CreateEventSource(" + source + ",'Application')}catch{}}"
            + "if([Diagnostics.EventLog]::LogNameFromSourceName(" + source + ",'.') -eq 'Application'){"
            + "function W($m,$y,$n){$e=$c*" + settleTries + ";while(1){"
            + "try{[Diagnostics.EventLog]::WriteEntry(" + source + ",$m,$y,$n);return}"
            + "catch{$r=$_.Exception.InnerException;"
            + "if($r -isnot [InvalidOperationException] -or $r -is [ObjectDisposedException] -or --$e -lt 0){return}"
            + "Start-Sleep -Milliseconds " + (int)EventLogWriter.RegistrationSettleInterval.TotalMilliseconds + "}}}"
            + Entry("$p", putBack, CliEventClass.ScanPutBackNotice)
            + Entry("$l", left, CliEventClass.ScanLeftInHandNotice)
            + "}}}catch{}"
            // The task's own deletion, once its batch's folder is gone.
            + "if(-not (Test-Path -LiteralPath ($t+" + Literal("\\" + batch) + "))){"
            + "try{$s=New-Object -ComObject Schedule.Service;$s.Connect();"
            + "$s.GetFolder(" + Literal("\\" + taskFolder) + ").DeleteTask(" + Literal(PutBackTaskNames.For(batch)) + ",0)}catch{}}"
            + "if($l.Count -or $x){if($p.Count){exit " + CliExitCode.Partial + "}exit " + CliExitCode.Error + "}exit 0";
    }

    // Stands for the names while an entry's text is split round them; no resource holds it.
    private const string NamesMark = "\u0001";

    /// <summary>
    /// The task XML for a task made at <paramref name="madeAt"/>, local time, that runs
    /// <paramref name="command"/>, a full path, with <paramref name="arguments"/>.
    ///
    /// NO WORKING FOLDER IS GIVEN, so the command resolves nothing from one. The triggers
    /// begin a day before <paramref name="madeAt"/> and end <see cref="Lifetime"/> after it, and Windows deletes a task
    /// whose triggers have all ended (<c>DeleteExpiredTaskAfter</c> nought).
    /// </summary>
    private static string Task(string command, string arguments, DateTime madeAt)
    {
        // Started a day before it is made, so a clock that reads earlier at the next start-up,
        // an hour the clocks go back or a clock set right only after start-up, still finds the
        // triggers begun.
        var start = Stamp(madeAt - Durations.FromDays(1));
        var end = Stamp(madeAt + Lifetime);

        string Trigger(string kind) =>
            $"<{kind}><StartBoundary>{start}</StartBoundary><EndBoundary>{end}</EndBoundary><Enabled>true</Enabled></{kind}>";

        // Written as text: the exes bind to no XML library. Every value not fixed here is
        // escaped (Text).
        return "<Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\">"
            + "<RegistrationInfo>"
            + $"<Author>{Text(Author)}</Author>"
            + $"<Description>{Text(Description)}</Description>"
            + "</RegistrationInfo>"
            + "<Triggers>"
            + Trigger("BootTrigger")
            // A sign-in trigger naming no account fires at any account's sign-in.
            + Trigger("LogonTrigger")
            + "</Triggers>"
            + "<Principals><Principal id=\"Author\"><UserId>S-1-5-18</UserId><RunLevel>HighestAvailable</RunLevel></Principal></Principals>"
            + "<Settings>"
            + "<MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy>"
            + "<DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries>"
            + "<StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>"
            + "<StartWhenAvailable>true</StartWhenAvailable>"
            + "<RunOnlyIfNetworkAvailable>false</RunOnlyIfNetworkAvailable>"
            + "<IdleSettings><StopOnIdleEnd>false</StopOnIdleEnd><RestartOnIdle>false</RestartOnIdle></IdleSettings>"
            + "<Enabled>true</Enabled>"
            + "<Hidden>false</Hidden>"
            + "<RunOnlyIfIdle>false</RunOnlyIfIdle>"
            + "<ExecutionTimeLimit>PT10M</ExecutionTimeLimit>"
            + "<DeleteExpiredTaskAfter>PT0S</DeleteExpiredTaskAfter>"
            + "</Settings>"
            + "<Actions Context=\"Author\"><Exec>"
            + $"<Command>{Text("\"" + command + "\"")}</Command>"
            + $"<Arguments>{Text(arguments)}</Arguments>"
            + "</Exec></Actions>"
            + "</Task>";
    }

    /// <summary><paramref name="value"/> as XML element text: &amp;, &lt;, &gt; and both quotes escaped.</summary>
    private static string Text(string value) => SecurityElement.Escape(value);

    // Task Scheduler's boundaries in local time, with no zone, as its own editor writes them.
    private static string Stamp(DateTime at) => at.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
}
