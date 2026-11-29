using System.Globalization;
using System.Xml.Linq;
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

    private static readonly XNamespace Task = "http://schemas.microsoft.com/windows/2004/02/mit/task";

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

        XElement Trigger(string kind) => new(Task + kind,
            new XElement(Task + "StartBoundary", start),
            new XElement(Task + "EndBoundary", end),
            new XElement(Task + "Enabled", "true"));

        var task = new XElement(Task + "Task",
            new XAttribute("version", "1.2"),
            new XElement(Task + "RegistrationInfo",
                new XElement(Task + "Author", Author),
                new XElement(Task + "Description", Description)),
            new XElement(Task + "Triggers",
                Trigger("BootTrigger"),
                // A sign-in trigger naming no account fires at any account's sign-in.
                Trigger("LogonTrigger")),
            new XElement(Task + "Principals",
                new XElement(Task + "Principal",
                    new XAttribute("id", "Author"),
                    new XElement(Task + "UserId", "S-1-5-18"),
                    new XElement(Task + "RunLevel", "HighestAvailable"))),
            new XElement(Task + "Settings",
                new XElement(Task + "MultipleInstancesPolicy", "IgnoreNew"),
                new XElement(Task + "DisallowStartIfOnBatteries", "false"),
                new XElement(Task + "StopIfGoingOnBatteries", "false"),
                new XElement(Task + "StartWhenAvailable", "true"),
                new XElement(Task + "RunOnlyIfNetworkAvailable", "false"),
                new XElement(Task + "IdleSettings",
                    new XElement(Task + "StopOnIdleEnd", "false"),
                    new XElement(Task + "RestartOnIdle", "false")),
                new XElement(Task + "Enabled", "true"),
                new XElement(Task + "Hidden", "false"),
                new XElement(Task + "RunOnlyIfIdle", "false"),
                new XElement(Task + "ExecutionTimeLimit", "PT10M"),
                new XElement(Task + "DeleteExpiredTaskAfter", "PT0S")),
            new XElement(Task + "Actions",
                new XAttribute("Context", "Author"),
                new XElement(Task + "Exec",
                    new XElement(Task + "Command", "\"" + commandLine + "\""),
                    new XElement(Task + "Arguments", CliContract.PutBackSwitch))));

        return task.ToString(SaveOptions.DisableFormatting);
    }

    // Task Scheduler's boundaries in local time, with no zone, as its own editor writes them.
    private static string Stamp(DateTime at) => at.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture);
}
