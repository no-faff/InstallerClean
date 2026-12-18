using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>Why a batch makes no put-back task, or that nothing stands in the way of one.</summary>
internal enum PutBackTaskTargetRefusal
{
    /// <summary>The exe may be named in a task SYSTEM runs.</summary>
    None,

    /// <summary>
    /// Someone other than SYSTEM, the Administrators group or TrustedInstaller could change the
    /// exe, its <c>.exe.config</c>, the folder holding them or a folder above it,
    /// or the permissions of one of them would not read.
    /// </summary>
    ExeWritable,

    /// <summary>The exe is not there.</summary>
    NoCommandLine,

    /// <summary>
    /// The exe is not on the volume that holds the Windows folder, or its path does not
    /// resolve to one on this PC: a drive somebody can take out and put another in its place, or
    /// a share.
    /// </summary>
    NotOnWindowsVolume,
}

/// <summary>
/// Which exe a put-back task may name. SYSTEM runs the task, so whoever can change the
/// exe it names, the config beside it, or any folder on the way to it, could have SYSTEM run
/// something of their own. A task is made only where nobody but SYSTEM, the Administrators
/// group and TrustedInstaller can, read from each one's own permissions when the task is made.
/// </summary>
internal static class PutBackTaskTarget
{
    /// <summary>
    /// The command line's file name, as the setup installs it beside the window. The uninstall
    /// renames the file where it can and runs the renamed copy, and check-setup-held-copies
    /// holds the setup to this name.
    /// </summary>
    internal const string CommandLineFileName = "installerclean-cli.exe";

    /// <summary>
    /// The exe a task names, as its final path resolves, or null with why none may be
    /// named: the refusal, in <see cref="Because"/> the file or folder it fell on and what
    /// about it, in English, for the crash log, and in <see cref="Why"/> the same in classes
    /// that carry no path, name or SID, for the report.
    /// </summary>
    internal readonly record struct Target(
        string? CommandLine, PutBackTaskTargetRefusal Refusal, string? Because = null, PutBackTaskRefusal Why = default);

    /// <summary>
    /// What <see cref="Judge(string, string, IReadOnlyCollection{string}, ISecurityReader)"/> found:
    /// the refusal, in <see cref="Because"/> the file or folder it fell on and what about it, in
    /// English, and empty where there is none, and in <see cref="Why"/> the report's classes of it,
    /// all <c>None</c> where there is none or where the refusal is not about permissions.
    /// </summary>
    internal readonly record struct Verdict(PutBackTaskTargetRefusal Refusal, string Because, PutBackTaskRefusal Why)
    {
        internal static Verdict Passed => new(PutBackTaskTargetRefusal.None, string.Empty, default);

        internal static Verdict Elsewhere(PutBackTaskTargetRefusal refusal, string because) => new(refusal, because, default);
    }

    /// <summary>
    /// What lets someone else change an object: <see cref="Why"/> as a class, <see cref="Who"/> the
    /// account it is about where it names one, and <see cref="Format"/> the English for the crash log, in
    /// which <c>{who}</c> stands for that account.
    /// </summary>
    internal readonly record struct Fault(PutBackTaskRefusedWhy Why, SecurityIdentifier? Who, string Format)
    {
        /// <summary>The English for the crash log, the account named as well as its SID where Windows names it.</summary>
        internal string Text(ISecurityReader read) =>
            Who is { } who ? Format.Replace("{who}", Named(who, read)) : Format;

        /// <summary>Whose permission it was, as a class.</summary>
        internal PutBackTaskRefusedFor For => Who is { } who ? ForOf(who) : PutBackTaskRefusedFor.None;
    }

    private static string Named(SecurityIdentifier sid, ISecurityReader read) =>
        read.AccountName(sid) is { Length: > 0 } name ? $"{name} ({sid.Value})" : sid.Value;

    /// <summary>The class of the account <paramref name="sid"/>, which keeps no SID or name.</summary>
    internal static PutBackTaskRefusedFor ForOf(SecurityIdentifier sid)
    {
        var value = sid.Value;
        return value switch
        {
            "S-1-5-32-545" => PutBackTaskRefusedFor.Users,
            "S-1-5-11" => PutBackTaskRefusedFor.AuthenticatedUsers,
            "S-1-1-0" => PutBackTaskRefusedFor.Everyone,
            "S-1-5-4" => PutBackTaskRefusedFor.Interactive,
            "S-1-3-0" => PutBackTaskRefusedFor.CreatorOwner,
            _ when value.StartsWith("S-1-5-21-", StringComparison.Ordinal) => PutBackTaskRefusedFor.Account,
            _ when value.StartsWith("S-1-5-80-", StringComparison.Ordinal) => PutBackTaskRefusedFor.Service,
            _ when value.StartsWith("S-1-15-2-", StringComparison.Ordinal) => PutBackTaskRefusedFor.AppPackage,
            _ => PutBackTaskRefusedFor.Other,
        };
    }

    /// <summary>
    /// Windows PowerShell, which every put-back task runs
    /// (<see cref="PutBackTaskDefinition.PowerShellXml"/>), as its final path resolves, judged
    /// (<see cref="Judge(string, string, IReadOnlyCollection{string}, ISecurityReader)"/>): the copy Windows installs in the System32 folder,
    /// where nobody but SYSTEM, the Administrators group and TrustedInstaller can change it or
    /// anything beside it.
    /// </summary>
    internal static Target OfPowerShell()
    {
        return Of(PathText.Combine(
            KnownFolders.GetPath(Environment.SpecialFolder.Windows), "System32", "WindowsPowerShell", "v1.0", "powershell.exe"));
    }

    /// <summary>The exe at <paramref name="exe"/> as a task may name it, resolved and judged (<see cref="Judge(string, string, IReadOnlyCollection{string}, ISecurityReader)"/>).</summary>
    private static Target Of(string exe) =>
        Of(exe, KnownFolders.GetPath(Environment.SpecialFolder.Windows),
            InstallerCacheHelpers.TryResolveFinalPath, WindowsOwnFolders(), FileSecurityReader.Instance);

    /// <summary>
    /// The exe at <paramref name="exe"/> as a task may name it, judged against the volume that
    /// holds the Windows folder, <paramref name="windowsFolder"/>, and not the Installer
    /// folder's: the Installer folder can be a link to another drive on a PC whose Windows
    /// folder and Windows PowerShell are on C:.
    /// </summary>
    internal static Target Of(
        string exe, string windowsFolder, ResolveFinalPath resolve,
        IReadOnlyCollection<string> windowsOwnFolders, ISecurityReader read)
    {
        if (!read.FileExists(exe)) return new Target(null, PutBackTaskTargetRefusal.NoCommandLine, $"'{exe}' is not there");
        if (!resolve(exe, out var resolved))
            return new Target(null, PutBackTaskTargetRefusal.NotOnWindowsVolume, $"'{exe}' does not resolve to a path on this PC");
        if (!resolve(windowsFolder, out var windows))
            return new Target(null, PutBackTaskTargetRefusal.NotOnWindowsVolume,
                $"the Windows folder '{windowsFolder}' does not resolve to a path on this PC");

        var verdict = Judge(resolved, windows, windowsOwnFolders, read);
        return verdict.Refusal == PutBackTaskTargetRefusal.None
            ? new Target(resolved, verdict.Refusal)
            : new Target(null, verdict.Refusal, verdict.Because, verdict.Why);
    }

    /// <summary>A path's final path, as <see cref="InstallerCacheHelpers.TryResolveFinalPath"/> answers it.</summary>
    internal delegate bool ResolveFinalPath(string path, out string resolved);

    /// <summary>The Windows folder and the Program Files folders, as their final paths resolve, each that does.</summary>
    private static IReadOnlyCollection<string> WindowsOwnFolders() =>
        new[] { Environment.SpecialFolder.Windows, Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 }
            .Select(KnownFolders.GetPath)
            .Where(path => !string.IsNullOrEmpty(path))
            .Select(path => InstallerCacheHelpers.TryResolveFinalPath(path, out var resolved) ? resolved : null)
            .OfType<string>()
            .ToList();

    /// <summary>What a security descriptor is the descriptor of, which decides the rights that count.</summary>
    internal enum Role
    {
        /// <summary>The exe or its config: nobody else may do anything to it but read and run it.</summary>
        File,

        /// <summary>The folder holding them: nobody else may add to it or change it, or a library planted there would load.</summary>
        ExeFolder,

        /// <summary>
        /// A folder above it: nobody else may delete or rename what is in it, add a file or a
        /// folder to it, or change its permissions or owner. A task outlives the moment it is
        /// made, and a folder on its path that goes in that time, removed by whoever may remove
        /// it, could be made again under the same name by anyone allowed to add to the folder
        /// above.
        /// </summary>
        Ancestor,

        /// <summary>
        /// A folder above one of the Windows system folders (the Windows folder, Program Files): as
        /// <see cref="Ancestor"/>, but anyone may add to it, as everyone may to the root of the
        /// system drive. The Windows system folders are never removed, so nothing can be made in their
        /// place.
        /// </summary>
        AboveWindowsOwnFolder,
    }

    private static readonly SecurityIdentifier LocalSystem = new(WellKnownSidType.LocalSystemSid, null);
    private static readonly SecurityIdentifier Administrators = new(WellKnownSidType.BuiltinAdministratorsSid, null);
    private static readonly SecurityIdentifier TrustedInstaller =
        new("S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464");
    private static readonly SecurityIdentifier OwnerRights = new("S-1-3-4");

    // The rights that only read or run an object: reading its data, extended attributes,
    // attributes and permissions, running it or passing through it, and waiting on it.
    private const int FileReadData = 0x1, FileReadEa = 0x8, FileExecute = 0x20, FileReadAttributes = 0x80;
    private const int ReadControl = 0x20000, Synchronize = 0x100000;
    private const int GenericExecute = 0x20000000, GenericRead = unchecked((int)0x80000000);
    private const int ReadOnly = FileReadData | FileReadEa | FileExecute | FileReadAttributes
        | ReadControl | Synchronize | GenericExecute | GenericRead;

    // The rights on a folder above that let someone change where the path leads, and those
    // that let someone make a file or folder in it where one on the path has gone.
    private const int FileAddFile = 0x2, FileAddSubdirectory = 0x4;
    private const int FileDeleteChild = 0x40, Delete = 0x10000, WriteDac = 0x40000, WriteOwner = 0x80000;
    private const int MaximumAllowed = 0x2000000, GenericAll = 0x10000000, GenericWrite = 0x40000000;
    private const int RedirectsThePath = FileDeleteChild | Delete | WriteDac | WriteOwner
        | MaximumAllowed | GenericAll | GenericWrite;
    private const int AddsToTheFolder = FileAddFile | FileAddSubdirectory;

    // An entry that applies only to what is made inside the object, not to the object itself.
    private const AceFlags InheritOnly = AceFlags.InheritOnly;

    /// <summary>
    /// Whether nobody but SYSTEM, the Administrators group and TrustedInstaller can change the
    /// object <paramref name="descriptor"/> belongs to, in the way <paramref name="role"/> names.
    /// Null, a descriptor that would not read, answers false.
    ///
    /// THE OWNER COUNTS: an owner can always change the object's permissions, so an owner outside
    /// the three answers false unless an OWNER RIGHTS entry stands in for what an owner may do.
    /// AN ENTRY THAT DENIES IS NEVER READ: a deny can only take away, so judging on what is
    /// allowed alone can never let an object through that should not pass. An entry of any other
    /// kind than a plain allow or deny answers false, and so does a missing list of entries,
    /// which grants everyone everything.
    /// </summary>
    internal static bool OnlyAdministratorsCanChange(RawSecurityDescriptor? descriptor, Role role) =>
        FaultOf(descriptor, role) is null;

    /// <summary>
    /// What lets someone other than SYSTEM, the Administrators group and TrustedInstaller change
    /// the object <paramref name="descriptor"/> belongs to, in the way <paramref name="role"/>
    /// names, as a class and in English for the crash log, or null where nothing does
    /// (<see cref="OnlyAdministratorsCanChange"/>).
    /// </summary>
    private static Fault? FaultOf(RawSecurityDescriptor? descriptor, Role role)
    {
        if (descriptor is null) return new Fault(PutBackTaskRefusedWhy.Unreadable, null, "has permissions that would not read");
        if (descriptor.Owner is not { } owner) return new Fault(PutBackTaskRefusedWhy.Unreadable, null, "names no owner");
        if (descriptor.DiscretionaryAcl is not { } entries)
            return new Fault(PutBackTaskRefusedWhy.NoList, null, "has no list of permissions, which lets everyone change it");

        var ownerTrusted = IsTrusted(owner);
        var ownerRightsGiven = false;
        var disallowed = role switch
        {
            Role.AboveWindowsOwnFolder => RedirectsThePath,
            Role.Ancestor => RedirectsThePath | AddsToTheFolder,
            _ => ~ReadOnly,
        };

        foreach (var entry in entries)
        {
            if ((entry.AceFlags & InheritOnly) != 0) continue;

            if (entry is not KnownAce known || entry.AceType is not (AceType.AccessAllowed or AceType.AccessDenied))
                return new Fault(PutBackTaskRefusedWhy.EntryKind, null, "has a permission entry of a kind not read here");
            if (entry.AceType == AceType.AccessDenied) continue;

            var who = known.SecurityIdentifier;
            if (who == OwnerRights)
            {
                ownerRightsGiven = true;
                if (ownerTrusted) continue;
            }
            else if (IsTrusted(who))
            {
                continue;
            }

            if ((known.AccessMask & disallowed) != 0)
                return new Fault(PutBackTaskRefusedWhy.Grant, who, role switch
                {
                    Role.Ancestor => "lets {who} change what is in it or add to it",
                    Role.AboveWindowsOwnFolder => "lets {who} change what is in it",
                    _ => "lets {who} change it",
                });
        }

        return ownerTrusted || ownerRightsGiven
            ? null
            : new Fault(PutBackTaskRefusedWhy.Owner, owner, "is owned by {who}, who can change its permissions");
    }

    /// <summary>Whether <paramref name="sid"/> is SYSTEM, the Administrators group or TrustedInstaller.</summary>
    internal static bool IsTrusted(SecurityIdentifier sid) =>
        sid == LocalSystem || sid == Administrators || sid == TrustedInstaller;

    /// <summary>
    /// Why the exe at <paramref name="commandLine"/> may not be named in a task, read
    /// through <paramref name="read"/>, or <see cref="PutBackTaskTargetRefusal.None"/>, with the
    /// file or folder a refusal fell on and what about it.
    /// <paramref name="commandLine"/> and <paramref name="windowsFolder"/> are each as their
    /// final path resolves, every link and drive mapping followed, in drive-letter form;
    /// <paramref name="windowsFolder"/> is the Windows folder, whose volume the exe must be on.
    /// <paramref name="windowsOwnFolders"/> are the Windows folder and the Program Files
    /// folders, full paths.
    ///
    /// EVERYTHING IN THE EXE'S FOLDER IS READ, every file and every folder in it at any depth:
    /// .NET Framework looks in folders there for assemblies and their resources, so whoever
    /// could change one could have SYSTEM load it.
    /// </summary>
    internal static Verdict Judge(
        string commandLine, string windowsFolder, IReadOnlyCollection<string> windowsOwnFolders, ISecurityReader read)
    {
        if (!read.FileExists(commandLine))
            return Verdict.Elsewhere(PutBackTaskTargetRefusal.NoCommandLine, $"'{commandLine}' is not there");
        if (!SameLocalVolume(commandLine, windowsFolder))
            return Verdict.Elsewhere(PutBackTaskTargetRefusal.NotOnWindowsVolume,
                $"'{commandLine}' is not on the drive letter '{windowsFolder}' is on");
        if (read.VolumeOf(commandLine) is not { } volume)
            return Verdict.Elsewhere(PutBackTaskTargetRefusal.NotOnWindowsVolume, $"the volume of '{commandLine}' would not read");
        if (read.VolumeOf(windowsFolder) is not { } windowsVolume)
            return Verdict.Elsewhere(PutBackTaskTargetRefusal.NotOnWindowsVolume, $"the volume of '{windowsFolder}' would not read");
        if (!string.Equals(volume, windowsVolume, StringComparison.OrdinalIgnoreCase))
            return Verdict.Elsewhere(PutBackTaskTargetRefusal.NotOnWindowsVolume,
                $"'{commandLine}' is on the volume '{volume}', not on '{windowsVolume}', which holds '{windowsFolder}'");

        var folder = PathText.GetDirectoryName(commandLine);
        if (folder is null)
            return Refused(PutBackTaskRefusedAt.ExeFolder,
                new Fault(PutBackTaskRefusedWhy.Unreadable, null, "has no folder"), $"'{commandLine}' has no folder");
        if (FaultOf(read.Of(folder), Role.ExeFolder) is { } folderFault)
            return Refused(PutBackTaskRefusedAt.ExeFolder, folderFault, $"its folder '{folder}' {folderFault.Text(read)}");
        if (FirstInsideThatCanChange(folder, read) is { } inside)
        {
            var at = SamePath(inside.Path, folder) ? PutBackTaskRefusedAt.ExeFolder
                : SamePath(inside.Path, commandLine) ? PutBackTaskRefusedAt.Exe
                : SamePath(inside.Path, commandLine + ".config") ? PutBackTaskRefusedAt.ExeConfig
                : inside.IsFolder ? PutBackTaskRefusedAt.InsideFolder
                : PutBackTaskRefusedAt.InsideFile;
            var because = SamePath(inside.Path, folder)
                ? $"its folder '{folder}' {inside.Fault.Text(read)}"
                : $"'{inside.Path}' in its folder {inside.Fault.Text(read)}";
            return Refused(at, inside.Fault, because);
        }

        var below = folder;
        for (var above = PathText.GetDirectoryName(below); above is not null; below = above, above = PathText.GetDirectoryName(above))
        {
            var role = windowsOwnFolders.Any(own => SamePath(own, below)) ? Role.AboveWindowsOwnFolder : Role.Ancestor;
            if (FaultOf(read.Of(above), role) is { } aboveFault)
                return Refused(AboveAt(above, windowsFolder), aboveFault, $"the folder '{above}' above it {aboveFault.Text(read)}");
        }

        return Verdict.Passed;
    }

    private static Verdict Refused(PutBackTaskRefusedAt at, Fault fault, string because) =>
        new(PutBackTaskTargetRefusal.ExeWritable, because, new PutBackTaskRefusal(at, fault.Why, fault.For));

    /// <summary>
    /// The class of the folder <paramref name="above"/>, one on the way from what is loaded up to the
    /// root: the four that are the same on every PC are named, and any other is
    /// <see cref="PutBackTaskRefusedAt.Unknown"/>.
    /// </summary>
    private static PutBackTaskRefusedAt AboveAt(string above, string windowsFolder)
    {
        var system32 = PathText.Combine(windowsFolder, "System32");
        if (SamePath(above, windowsFolder)) return PutBackTaskRefusedAt.AboveWindows;
        if (SamePath(above, system32)) return PutBackTaskRefusedAt.AboveSystem32;
        if (SamePath(above, PathText.Combine(system32, "WindowsPowerShell"))) return PutBackTaskRefusedAt.AboveWindowsPowerShell;
        if (PathText.GetDirectoryName(above) is null) return PutBackTaskRefusedAt.AboveRoot;
        return PutBackTaskRefusedAt.Unknown;
    }

    /// <summary>
    /// The first file or folder inside <paramref name="folder"/>, at any depth, the exe and its
    /// config among them, that does not pass as a <see cref="Role.File"/> or a
    /// <see cref="Role.ExeFolder"/>, with what about it (<see cref="FaultOf"/>), or null where
    /// every one does. A folder whose contents will not list is answered as itself, and so is
    /// one nested deeper than <see cref="MostFoldersDeep"/>.
    /// </summary>
    private static (string Path, bool IsFolder, Fault Fault)? FirstInsideThatCanChange(string folder, ISecurityReader read, int depth = 0)
    {
        // A folder nested deeper than any copy's own is not read on: a link inside the folder
        // can lead in a circle.
        if (depth > MostFoldersDeep) return (folder, true, new Fault(PutBackTaskRefusedWhy.TooDeep, null, "is nested too deep to read"));
        if (read.Entries(folder) is not { } entries) return (folder, true, new Fault(PutBackTaskRefusedWhy.WouldNotList, null, "would not list"));
        foreach (var (path, isFolder) in entries)
        {
            if (FaultOf(read.Of(path), isFolder ? Role.ExeFolder : Role.File) is { } fault) return (path, isFolder, fault);
            if (isFolder && FirstInsideThatCanChange(path, read, depth + 1) is { } inside) return inside;
        }
        return null;
    }

    private const int MostFoldersDeep = 8;

    private static bool SamePath(string a, string b) =>
        string.Equals(
            PathText.TrimEndingDirectorySeparator(a), PathText.TrimEndingDirectorySeparator(b),
            StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Whether <paramref name="path"/> is on a drive letter and it is the one
    /// <paramref name="windowsFolder"/> is on. A share's path has no drive letter and answers false.
    /// </summary>
    internal static bool SameLocalVolume(string path, string windowsFolder) =>
        DriveOf(path) is { } drive && DriveOf(windowsFolder) is { } windows
            && string.Equals(drive, windows, StringComparison.OrdinalIgnoreCase);

    private static string? DriveOf(string path) =>
        path.Length >= 3 && char.IsLetter(path[0]) && path[1] == ':' && path[2] == '\\' ? path.Substring(0, 2) : null;
}

/// <summary>Reads what <see cref="PutBackTaskTarget.Judge(string, string, IReadOnlyCollection{string}, ISecurityReader)"/> asks of the file system.</summary>
internal interface ISecurityReader
{
    /// <summary>Whether a file is at <paramref name="path"/>.</summary>
    bool FileExists(string path);

    /// <summary>The owner and permissions of the file or folder at <paramref name="path"/>, or null where they would not read.</summary>
    RawSecurityDescriptor? Of(string path);

    /// <summary>
    /// The root of the volume <paramref name="path"/> is on, a folder a volume is mounted in
    /// being the root of that volume, or null where it would not read.
    /// </summary>
    string? VolumeOf(string path);

    /// <summary>Each file and folder directly in the folder at <paramref name="folder"/>, by full path, or null where it would not list.</summary>
    IReadOnlyList<(string Path, bool IsFolder)>? Entries(string folder);

    /// <summary>The name of the account <paramref name="sid"/> stands for, as Windows gives it, or null where Windows names none.</summary>
    string? AccountName(SecurityIdentifier sid);
}

/// <summary><see cref="ISecurityReader"/> on this PC's file system.</summary>
internal sealed class FileSecurityReader : ISecurityReader
{
    internal static readonly FileSecurityReader Instance = new();

    private FileSecurityReader() { }

    public bool FileExists(string path) => FrameworkFile.Exists(path);

    public string? VolumeOf(string path)
    {
        var buffer = new char[Math.Max(path.Length + 2, 261)];
        return Kernel32.GetVolumePathName(path, buffer, (uint)buffer.Length)
            ? PathText.TrimEndingDirectorySeparator(new string(buffer, 0, Array.IndexOf(buffer, '\0') is var end and >= 0 ? end : buffer.Length))
            : null;
    }

    public IReadOnlyList<(string Path, bool IsFolder)>? Entries(string folder)
    {
        try
        {
            return FrameworkDirectory.EnumerateFiles(folder, "*").Select(path => (path, false))
                .Concat(FrameworkDirectory.EnumerateDirectories(folder, "*").Select(path => (path, true)))
                .ToList();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            return null;
        }
    }

    private static readonly TimeSpan NameLookupWait = Durations.FromSeconds(3);

    public string? AccountName(SecurityIdentifier sid)
    {
        try
        {
            // Naming a domain account can wait on a domain controller that cannot be reached, and
            // the name is only for the crash log, so the wait is bounded.
            var lookup = Task.Run(() => sid.Translate(typeof(NTAccount)).Value);
            return lookup.Wait(NameLookupWait) ? lookup.Result : null;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            return null;
        }
    }

    public RawSecurityDescriptor? Of(string path)
    {
        try
        {
            const AccessControlSections Read = AccessControlSections.Owner | AccessControlSections.Access;
            ObjectSecurity security = FrameworkDirectory.Exists(path)
                ? new DirectorySecurity(path, Read)
                : new FileSecurity(path, Read);
            return new RawSecurityDescriptor(security.GetSecurityDescriptorBinaryForm(), 0);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            return null;
        }
    }
}
