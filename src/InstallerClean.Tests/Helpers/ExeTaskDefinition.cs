using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The XML of a start-up task that runs an executable with the command line's put-back switch,
/// in the shape <see cref="PutBackTaskDefinition"/> gives every put-back task. Tests register it
/// where they need a task that names an executable and not Windows PowerShell.
/// </summary>
internal static class ExeTaskDefinition
{
    /// <summary>The task XML for a task made at <paramref name="madeAt"/> that runs <paramref name="commandLine"/>, a full path, with <see cref="CliContract.PutBackSwitch"/>.</summary>
    internal static string Xml(string commandLine, DateTime madeAt) =>
        PutBackTaskDefinition.Task(commandLine, CliContract.PutBackSwitch, madeAt);
}
