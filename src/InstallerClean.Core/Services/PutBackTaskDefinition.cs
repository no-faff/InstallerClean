using System.Globalization;
using System.Security;
using InstallerClean.Helpers;

namespace InstallerClean.Services;

/// <summary>
/// The definition of one put-back task, as the XML Task Scheduler registers. It runs the
/// command line's <see cref="CliContract.PutBackSwitch"/> as SYSTEM at every start-up and at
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
    /// command line at <paramref name="commandLine"/>, a full path.
    ///
    /// NO WORKING FOLDER IS GIVEN, so the command line resolves nothing from one. The triggers
    /// begin a day before <paramref name="madeAt"/> and end <see cref="Lifetime"/> after it, and Windows deletes a task
    /// whose triggers have all ended (<c>DeleteExpiredTaskAfter</c> nought).
    /// </summary>
    internal static string Xml(string commandLine, DateTime madeAt)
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
            + $"<Command>{Text("\"" + commandLine + "\"")}</Command>"
            + $"<Arguments>{Text(CliContract.PutBackSwitch)}</Arguments>"
            + "</Exec></Actions>"
            + "</Task>";
    }

    /// <summary><paramref name="value"/> as XML element text: &amp;, &lt;, &gt; and both quotes escaped.</summary>
    private static string Text(string value) => SecurityElement.Escape(value);

    // Task Scheduler's boundaries in local time, with no zone, as its own editor writes them.
    private static string Stamp(DateTime at) => at.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
}
