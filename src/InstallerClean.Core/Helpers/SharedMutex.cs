using System.Security.AccessControl;
using System.Security.Principal;

namespace InstallerClean.Helpers;

/// <summary>
/// Opens a machine-wide mutex that processes running as different accounts take in turn: the
/// window and the command line as an administrator, a scheduled task or an RMM run as SYSTEM,
/// the uninstaller as either.
/// </summary>
internal static class SharedMutex
{
    /// <summary>
    /// The mutex <paramref name="name"/> names, opened asking only for what waiting on it and
    /// letting it go need, or made where it is not there with every administrator and SYSTEM
    /// allowed full control. The permissions it is made with are what let both accounts take
    /// it: a mutex made with a process's default permissions as SYSTEM lets an administrator
    /// wait on it but not let it go, and so refuses that open. Throws where Windows refuses the
    /// open, a mutex made that way included.
    /// </summary>
    /// <remarks>
    /// installer/InstallerClean.iss makes the single-instance mutex with the same permissions
    /// (APP_MUTEX_PERMISSIONS), and the two change together.
    /// </remarks>
    internal static Mutex Open(string name)
    {
        while (true)
        {
            try
            {
                return Mutex.OpenExisting(name, MutexRights.Synchronize | MutexRights.Modify);
            }
            catch (WaitHandleCannotBeOpenedException)
            {
            }

            var security = new MutexSecurity();
            foreach (var account in new[] { WellKnownSidType.BuiltinAdministratorsSid, WellKnownSidType.LocalSystemSid })
                security.AddAccessRule(new MutexAccessRule(
                    new SecurityIdentifier(account, null), MutexRights.FullControl, AccessControlType.Allow));
            var made = new Mutex(false, name, out var createdNew, security);
            if (createdNew) return made;
            // Made by another process between the open and the make, and so opened here with
            // whatever the make asked for: opened again as the first.
            made.Dispose();
        }
    }
}
