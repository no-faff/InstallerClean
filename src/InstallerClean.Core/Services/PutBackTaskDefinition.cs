using System.Globalization;
using System.Security;
using InstallerClean.Helpers;
using InstallerClean.Resources;

namespace InstallerClean.Services;

/// <summary>
/// The definition of one put-back task, as the XML Task Scheduler registers. It runs the
/// put-back written out for Windows PowerShell (<see cref="PowerShellScript"/>) as SYSTEM at every start-up and at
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
        "Puts back installer files that a Move or Delete by InstallerClean set aside and did not put back. It removes itself once there is nothing left to put back.";

    /// <summary>
    /// The task XML for a task made at <paramref name="madeAt"/>, local time, that runs Windows
    /// PowerShell at <paramref name="powerShell"/>, a full path, with the put-back written out in
    /// the task itself (<see cref="PowerShellScript"/>), which is every put-back task.
    /// <paramref name="eventSource"/> is the event source its entries are written
    /// under, and <paramref name="turnName"/> and <paramref name="turnWait"/> the put-back's turn
    /// and how long the task waits for it (<see cref="PutBackTurn"/>'s where null).
    /// </summary>
    internal static string PowerShellXml(string powerShell, string installerFolder, string taskFolder, string batch, DateTime madeAt,
        string eventSource = EventLogWriter.SourceName, string turnName = PutBackTurn.Name, TimeSpan? turnWait = null) =>
        Task(powerShell, PowerShellArguments(installerFolder, taskFolder, batch, eventSource, turnName, turnWait), madeAt);

    /// <summary>
    /// PowerShell's arguments: no profile, nothing asked of anyone, and the script as the
    /// command. The script holds no double quote, so the quotes round it are the only ones.
    /// </summary>
    internal static string PowerShellArguments(string installerFolder, string taskFolder, string batch,
        string eventSource = EventLogWriter.SourceName, string turnName = PutBackTurn.Name, TimeSpan? turnWait = null) =>
        "-NoProfile -NonInteractive -Command \"" + PowerShellScript(installerFolder, taskFolder, batch, eventSource, turnName, turnWait) + "\"";

    /// <summary>
    /// The put-back as a Windows PowerShell script, which every put-back task runs. For each
    /// batch's folder in the app's own folder inside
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
    /// It then reads the folder as it stands, passing over a batch's folder that is a link. A
    /// file in any other batch's folder is left unless it is one of the app's own empty files;
    /// or it is in a folder something holds so that it cannot be deleted, which is taken to be
    /// a batch running in it, and the put-back found the file in use, found it not found, or
    /// never listed it though the listing that would have shown it met no error; or Windows
    /// answers it is not found by then. A folder that will not list counts as a put-back
    /// stopped part way, and the app's folder or a batch's removed before it is read is no
    /// stop. Telling a held folder and a file not found needs .NET calls, so in Constrained
    /// Language Mode every file listed but the app's own empty ones is left and a listing
    /// that fails is a stop.
    /// A run that had the turn, or went on without it, exits with
    /// <see cref="CliContract.PutBackExitCode"/>'s code on that reading. It writes the
    /// Application log's put-back entries (3008 and 3009) in the app's words, and deletes its
    /// own task, <paramref name="batch"/>'s in
    /// <paramref name="taskFolder"/>, where that batch's folder is shown to be gone: a folder
    /// that will not be read, or a listing that fails, keeps the task.
    ///
    /// IT TAKES THE PUT-BACK'S TURN FIRST (<see cref="PutBackTurn"/>), unless the app's folder
    /// is shown to be absent, so that, holding it, it runs beside no other put-back and calls
    /// no file another has in hand left. It makes the turn's mutex as the app does where none
    /// is there, waits as long, and lets it go before it deletes its own task. A run whose wait
    /// runs out with the turn still held puts nothing back, reads nothing, writes no entry,
    /// deletes its own task where its batch's folder is shown to be gone, and exits with
    /// <see cref="CliExitCode.Transient"/>: the put-back holding the turn has the files. A run
    /// whose turn will not open, be made or be waited on goes on without it.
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
    /// refuses the rename. In Constrained Language Mode the put-back's turn is not taken, a
    /// running batch's file is not told apart and is left with the rest, and
    /// the source's registration, the Application log entries and the task's own deletion are
    /// refused: the next scan's put-back removes the task, or Windows does when its triggers
    /// end. Every step after the
    /// moves is its own try, so none can stop the put-back, and the first refused call of the
    /// log's step comes before any try again, so a refusal never waits.
    ///
    /// PowerShell looks for the commands the script uses only in its own modules folder, which
    /// the permissions rule judges with PowerShell itself
    /// (<see cref="PutBackTaskTarget.OfPowerShell"/>), never in a folder another program added
    /// to the module path.
    /// </summary>
    internal static string PowerShellScript(string installerFolder, string taskFolder, string batch,
        string eventSource = EventLogWriter.SourceName, string turnName = PutBackTurn.Name, TimeSpan? turnWait = null)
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

        var turn = Literal(turnName);
        const string mutexRights = "[Security.AccessControl.MutexRights]";

        var probe = "($f.Length -eq 0 -and $f.Name -match " + Literal(InHandFolders.ProbeNamePattern) + ")";
        const string link = "-match 'ReparsePoint'";

        return "$env:PSModulePath=$PSHOME+'\\Modules';"
            + "$i=" + Literal(PathText.TrimEndingDirectorySeparator(installerFolder)) + ";"
            + "$t=$i+" + Literal("\\" + InHandFolders.FolderName) + ";$p=@();$l=@();$x=0;$z=0;$h=0;$u=$null;"
            // How many folders of the name the folder holds, throwing where it will not list: a
            // folder is looked for in the listing of the one that holds it, so one that will
            // not be read is still found there. The names are compared here, so that any
            // refusal surfaces as the listing's own error.
            + "function G($f,$n){@(Get-ChildItem -LiteralPath $f -Directory -Force -ErrorAction Stop|Where-Object{$_.Name -eq $n}).Count}"
            // The put-back's turn, unless the app's folder is shown to be absent (as
            // PutBackTasks.FolderIsGone reads a folder): opened asking only to wait on it and
            // let it go, or made where it is not there with every administrator and SYSTEM
            // allowed both, as the app makes it (SharedMutex), and waited for as long as
            // PutBackTurn waits. A mutex whose last owner ended without letting it go is taken: Windows
            // hands it over and .NET throws AbandonedMutexException. E matches an exception
            // .NET threw whether PowerShell carries it as it is or as the inner exception.
            // Where the wait runs out with the turn still held, the script puts nothing back,
            // reads nothing and writes no entry, and exits with CliExitCode.Transient: the
            // put-back holding the turn has the files. Where the turn will not open, be made or
            // be waited on, nothing shows another put-back is running, and the put-back goes
            // on without it, as it does in Constrained Language Mode, which refuses the calls
            // the turn needs.
            + "$fl=$ExecutionContext.SessionState.LanguageMode -eq 'FullLanguage';"
            + "if($ExecutionContext.SessionState.LanguageMode -eq 'FullLanguage'){"
            + "function E($e,$y){$e -is $y -or $e.InnerException -is $y}"
            + "$g=1;try{$null=[IO.File]::GetAttributes($t)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){$g=0}}"
            + "if($g){"
            + "try{while(1){"
            + "try{$u=[Threading.Mutex]::OpenExisting(" + turn + "," + mutexRights + "'Synchronize, Modify');break}"
            + "catch{if(-not (E $_.Exception ([Threading.WaitHandleCannotBeOpenedException]))){throw}}"
            + "$s=New-Object Security.AccessControl.MutexSecurity;"
            + "foreach($a in 'BuiltinAdministratorsSid','LocalSystemSid'){"
            + "$s.AddAccessRule((New-Object Security.AccessControl.MutexAccessRule("
            + "(New-Object Security.Principal.SecurityIdentifier([Security.Principal.WellKnownSidType]$a,$null)),"
            + mutexRights + "'FullControl','Allow')))}"
            // Made by another process between the open and the make, and so opened here with
            // whatever the make asked for: opened again as the first.
            + "$n=$false;$u=[Threading.Mutex]::new($false," + turn + ",[ref]$n,$s);if($n){break}$u.Dispose();$u=$null}"
            + "try{$h=$u.WaitOne(" + (long)(turnWait ?? PutBackTurn.Wait).TotalMilliseconds + ");if(-not $h){$z=" + CliExitCode.Transient + "}}"
            + "catch{if(E $_.Exception ([Threading.AbandonedMutexException])){$h=1}}"
            + "}catch{}}}"
            // Everything up to the exit code runs holding the turn, which is let go before the
            // task's own deletion.
            + "if(-not $z){try{"
            // The put-back. It keeps what it saw for the reading after it: in $tf the folders
            // the app's folder listed ($to where that listing met no error, the folder not being
            // there counting as none), in $lf the
            // batches' folders that listed with none, in $ls their files, and in $so the files
            // found in use or not found: those whose move Windows refused with a sharing
            // violation or answered not found, and, where a file's name is taken so that it is
            // not moved, those whose open for reading, sharing everything, was answered so.
            + "$so=@();$lf=@();$ls=@();$tf=@();"
            + "$cf=@(Get-ChildItem -LiteralPath $t -Directory -Force -ErrorAction SilentlyContinue -ErrorVariable le);$to=-not($le|Where-Object{$_.CategoryInfo.Category -ne 'ObjectNotFound'});"
            + "foreach($d in $cf){$tf+=$d.FullName;"
            + "if($d.Attributes " + link + "){continue}"
            + "$cf=@(Get-ChildItem -LiteralPath $d.FullName -File -Force -ErrorAction SilentlyContinue -ErrorVariable le);"
            + "if(-not $le.Count){$lf+=$d.FullName}"
            + "foreach($f in $cf){$ls+=$f.FullName;"
            + "if($f.Attributes " + link + "){continue}"
            + "if" + probe + "{Remove-Item -LiteralPath $f.FullName -Force -ErrorAction SilentlyContinue}"
            + "elseif($f.Extension -eq '.msi' -or $f.Extension -eq '.msp'){"
            + "$n=$i+'\\'+$f.Name;"
            + "if(-not (Test-Path -LiteralPath $n)){"
            + "try{[IO.File]::Move($f.FullName,$n);$p+=$f.Name}"
            + "catch{$re=$_.Exception;"
            + "try{Move-Item -LiteralPath $f.FullName -Destination $n -ErrorAction Stop;$p+=$f.Name}"
            + "catch{if($fl){if($re.InnerException){$re=$re.InnerException};if($re.HResult -eq -2147024864 -or (E $re ([IO.FileNotFoundException])) -or (E $re ([IO.DirectoryNotFoundException]))){$so+=$f.FullName}}}}}"
            + "else{if($fl){try{[IO.File]::Open($f.FullName,'Open','Read','ReadWrite,Delete').Dispose()}"
            + "catch{$re=$_.Exception;if($re.InnerException){$re=$re.InnerException};if($re.HResult -eq -2147024864 -or (E $re ([IO.FileNotFoundException])) -or (E $re ([IO.DirectoryNotFoundException]))){$so+=$f.FullName}}}}}}"
            + "if(-not @(Get-ChildItem -LiteralPath $d.FullName -Force -ErrorAction SilentlyContinue).Count){"
            + "Remove-Item -LiteralPath $d.FullName -ErrorAction SilentlyContinue}}"
            // The folder as it stands, wherever the app's folder is not shown to be absent: a
            // folder that is there and will not list counts as a put-back stopped part way. A
            // look at the folder itself that finds nothing is confirmed in the Installer
            // folder's listing.
            //
            // In Full Language mode a file of a running batch is not left. Where a batch's
            // folder holds a file, the folder is asked whether something holds it so that it
            // cannot be deleted, as a running batch does: a delete of the folder, which removes
            // no folder holding anything, answers a sharing violation then. In a held folder a
            // file is not left where the put-back found it in use or not found, or where the
            // put-back never listed it, its listings having met no error. A file Windows answers
            // is not found at the reading is not left either, and the app's folder or a batch's
            // that it answers is not found, removed since the put-back, does not count as one
            // that would not list.
            + "$q=1;if(-not (Test-Path -LiteralPath $t)){try{$q=G $i " + Literal(InHandFolders.FolderName) + "}catch{}}"
            + "if($q){"
            + "try{foreach($d in @(Get-ChildItem -LiteralPath $t -Directory -Force -ErrorAction Stop)){"
            + "if($d.Attributes " + link + "){continue}"
            + "$cf=@();try{foreach($f in @(Get-ChildItem -LiteralPath $d.FullName -File -Force -ErrorAction Stop)){"
            + "if(-not " + probe + "){$cf+=$f}}}"
            + "catch{$g=1;if($fl){try{$null=[IO.File]::GetAttributes($d.FullName)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){$g=0}}}"
            + "if($g){$x=1}}"
            + "if($fl -and $cf.Count){$hd=$false;try{[IO.Directory]::Delete($d.FullName)}"
            + "catch{$re=$_.Exception;if($re.InnerException){$re=$re.InnerException};$hd=$re.HResult -eq -2147024864}"
            + "if($hd){$cf=@($cf|Where-Object{-not(($so -contains $_.FullName) -or "
            + "(($lf -contains $d.FullName) -and ($ls -notcontains $_.FullName)) -or "
            + "($to -and ($tf -notcontains $d.FullName)))})}}"
            + "foreach($f in $cf){if($fl){try{$null=[IO.File]::GetAttributes($f.FullName)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){continue}}}"
            + "$l+=$f.Name}}}"
            + "catch{$g=1;if($fl){try{$null=[IO.File]::GetAttributes($t)}"
            + "catch{if((E $_.Exception ([IO.FileNotFoundException])) -or (E $_.Exception ([IO.DirectoryNotFoundException]))){$g=0}}}"
            + "if($g){$x=1}}"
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
            + "if($l.Count -or $x){$z=" + CliExitCode.Error + ";if($p.Count){$z=" + CliExitCode.Partial + "}}"
            + "}finally{if($h){try{$u.ReleaseMutex()}catch{}}}}"
            // The task's own deletion, with or without the turn, once its batch's folder is
            // shown to be gone: a look at it that finds nothing is confirmed where the app's
            // folder lists and holds nothing of the batch's name, or, where the app's folder
            // will not list, where the Installer folder lists and holds no app's folder. A
            // listing that fails keeps the task.
            + "$k=0;if(-not (Test-Path -LiteralPath ($t+" + Literal("\\" + batch) + "))){"
            + "try{$k=-not (G $t " + Literal(batch) + ")}catch{try{$k=-not (G $i " + Literal(InHandFolders.FolderName) + ")}catch{}}}"
            + "if($k){"
            + "try{$s=New-Object -ComObject Schedule.Service;$s.Connect();"
            + "$s.GetFolder(" + Literal("\\" + taskFolder) + ").DeleteTask(" + Literal(PutBackTaskNames.For(batch)) + ",0)}catch{}}"
            + "exit $z";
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
    ///
    /// Internal for the tests. Every put-back task the app registers is made by
    /// <see cref="PowerShellXml"/>: a task that names an executable would run a file the
    /// permissions rule (<see cref="PutBackTaskTarget.OfPowerShell"/>) has not judged.
    /// </summary>
    internal static string Task(string command, string arguments, DateTime madeAt)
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
