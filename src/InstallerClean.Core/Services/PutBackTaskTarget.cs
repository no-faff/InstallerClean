using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Services;

/// <summary>Why a batch makes no put-back task, or that nothing stands in the way of one.</summary>
internal enum PutBackTaskTargetRefusal
{
    /// <summary>The command line may be named in a task SYSTEM runs.</summary>
    None,

    /// <summary>
    /// Someone other than SYSTEM, the Administrators group or TrustedInstaller could change the
    /// command line's exe, its <c>.exe.config</c>, the folder holding them or a folder above it,
    /// or the permissions of one of them would not read.
    /// </summary>
    ExeWritable,

    /// <summary>The window's copy has no command line beside it.</summary>
    NoCommandLine,

    /// <summary>
    /// The command line is not on the volume that holds the Windows folder, or its path does not
    /// resolve to one on this PC: a drive somebody can take out and put another in its place, or
    /// a share.
    /// </summary>
    NotOnWindowsVolume,
}

/// <summary>
/// Which command line a put-back task may name. SYSTEM runs the task, so whoever can change the
/// exe it names, the config beside it, or any folder on the way to it, could have SYSTEM run
/// something of their own. A task is made only where nobody but SYSTEM, the Administrators
/// group and TrustedInstaller can, read from each one's own permissions when the task is made.
/// </summary>
internal static class PutBackTaskTarget
{
    /// <summary>The command line's file name, as the setup installs it beside the window.</summary>
    internal const string CommandLineFileName = "installerclean-cli.exe";

    /// <summary>
    /// The command line a copy whose own exe is at <paramref name="processPath"/> names in its
    /// task: itself, where it is the command line, and otherwise the command line in its folder.
    /// </summary>
    internal static string CommandLineFor(string processPath) =>
        string.Equals(PathText.GetFileName(processPath), CommandLineFileName, StringComparison.OrdinalIgnoreCase)
            ? processPath
            : PathText.Combine(PathText.GetDirectoryName(processPath) ?? string.Empty, CommandLineFileName);

    /// <summary>The command line a task names, as its final path resolves, or null with why none may be named.</summary>
    internal readonly record struct Target(string? CommandLine, PutBackTaskTargetRefusal Refusal);

    /// <summary>
    /// The command line the copy whose exe is at <paramref name="processPath"/> may name in a
    /// put-back task, resolved to its final path so that a link or a drive letter mapped for
    /// one account names in the task what SYSTEM finds there, and judged
    /// (<see cref="Judge"/>) against the volume of the Installer folder, which is in the Windows
    /// folder.
    /// </summary>
    internal static Target OfThisCopy(string? processPath)
    {
        if (string.IsNullOrEmpty(processPath)) return new Target(null, PutBackTaskTargetRefusal.NoCommandLine);

        var commandLine = CommandLineFor(processPath!);
        if (!FrameworkFile.Exists(commandLine)) return new Target(null, PutBackTaskTargetRefusal.NoCommandLine);
        if (!InstallerCacheHelpers.TryResolveFinalPath(commandLine, out var resolved)
            || !InstallerCacheHelpers.TryResolveFinalPath(InstallerCacheHelpers.InstallerFolder, out var installer))
            return new Target(null, PutBackTaskTargetRefusal.NotOnWindowsVolume);

        var refusal = Judge(resolved, installer, WindowsOwnFolders(), FileSecurityReader.Instance);
        return refusal == PutBackTaskTargetRefusal.None ? new Target(resolved, refusal) : new Target(null, refusal);
    }

    /// <summary>
    /// Windows PowerShell, which the task of a copy whose command line no task may name runs
    /// (<see cref="PutBackTaskDefinition.PowerShellXml"/>), as its final path resolves, judged
    /// as the command line is (<see cref="Judge"/>): the copy Windows installs in the System32 folder,
    /// where nobody but SYSTEM, the Administrators group and TrustedInstaller can change it or
    /// anything beside it.
    /// </summary>
    internal static Target OfPowerShell()
    {
        var powerShell = PathText.Combine(
            KnownFolders.GetPath(Environment.SpecialFolder.Windows), "System32", "WindowsPowerShell", "v1.0", "powershell.exe");
        if (!FrameworkFile.Exists(powerShell)) return new Target(null, PutBackTaskTargetRefusal.NoCommandLine);
        if (!InstallerCacheHelpers.TryResolveFinalPath(powerShell, out var resolved)
            || !InstallerCacheHelpers.TryResolveFinalPath(InstallerCacheHelpers.InstallerFolder, out var installer))
            return new Target(null, PutBackTaskTargetRefusal.NotOnWindowsVolume);

        var refusal = Judge(resolved, installer, WindowsOwnFolders(), FileSecurityReader.Instance);
        return refusal == PutBackTaskTargetRefusal.None ? new Target(resolved, refusal) : new Target(null, refusal);
    }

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
        /// A folder above one of Windows' own folders (the Windows folder, Program Files): as
        /// <see cref="Ancestor"/>, but anyone may add to it, as everyone may to the root of the
        /// system drive. Windows' own folders are never removed, so nothing can be made in their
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
    internal static bool OnlyAdministratorsCanChange(RawSecurityDescriptor? descriptor, Role role)
    {
        if (descriptor?.Owner is not { } owner || descriptor.DiscretionaryAcl is not { } entries) return false;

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
                return false;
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

            if ((known.AccessMask & disallowed) != 0) return false;
        }

        return ownerTrusted || ownerRightsGiven;
    }

    /// <summary>Whether <paramref name="sid"/> is SYSTEM, the Administrators group or TrustedInstaller.</summary>
    internal static bool IsTrusted(SecurityIdentifier sid) =>
        sid == LocalSystem || sid == Administrators || sid == TrustedInstaller;

    /// <summary>
    /// Why the command line at <paramref name="commandLine"/> may not be named in a task, read
    /// through <paramref name="read"/>, or <see cref="PutBackTaskTargetRefusal.None"/>.
    /// <paramref name="commandLine"/> and <paramref name="windowsFolder"/> are each as their
    /// final path resolves, every link and drive mapping followed, in drive-letter form;
    /// <paramref name="windowsFolder"/> may be any folder on the Windows folder's volume.
    /// <paramref name="windowsOwnFolders"/> are the Windows folder and the Program Files
    /// folders, full paths.
    ///
    /// EVERYTHING IN THE EXE'S FOLDER IS READ, every file and every folder in it at any depth:
    /// .NET Framework looks in folders there for assemblies and their resources, so whoever
    /// could change one could have SYSTEM load it.
    /// </summary>
    internal static PutBackTaskTargetRefusal Judge(
        string commandLine, string windowsFolder, IReadOnlyCollection<string> windowsOwnFolders, ISecurityReader read)
    {
        if (!read.FileExists(commandLine)) return PutBackTaskTargetRefusal.NoCommandLine;
        if (!SameLocalVolume(commandLine, windowsFolder)
            || read.VolumeOf(commandLine) is not { } volume
            || read.VolumeOf(windowsFolder) is not { } windowsVolume
            || !string.Equals(volume, windowsVolume, StringComparison.OrdinalIgnoreCase))
            return PutBackTaskTargetRefusal.NotOnWindowsVolume;

        var folder = PathText.GetDirectoryName(commandLine);
        if (folder is null || !OnlyAdministratorsCanChange(read.Of(folder), Role.ExeFolder)
            || !NothingInsideCanChange(folder, read))
            return PutBackTaskTargetRefusal.ExeWritable;

        var below = folder;
        for (var above = PathText.GetDirectoryName(below); above is not null; below = above, above = PathText.GetDirectoryName(above))
        {
            var role = windowsOwnFolders.Any(own => SamePath(own, below)) ? Role.AboveWindowsOwnFolder : Role.Ancestor;
            if (!OnlyAdministratorsCanChange(read.Of(above), role)) return PutBackTaskTargetRefusal.ExeWritable;
        }

        return PutBackTaskTargetRefusal.None;
    }

    /// <summary>
    /// Whether every file and folder inside <paramref name="folder"/>, at any depth, the exe and
    /// its config among them, passes as a <see cref="Role.File"/> or a <see cref="Role.ExeFolder"/>.
    /// A folder whose contents will not list answers false, and so does one nested deeper
    /// than <see cref="MostFoldersDeep"/>.
    /// </summary>
    private static bool NothingInsideCanChange(string folder, ISecurityReader read, int depth = 0)
    {
        // A folder nested deeper than any copy's own is not read on: a link inside the folder
        // can lead in a circle.
        if (depth > MostFoldersDeep || read.Entries(folder) is not { } entries) return false;
        foreach (var (path, isFolder) in entries)
        {
            if (!OnlyAdministratorsCanChange(read.Of(path), isFolder ? Role.ExeFolder : Role.File)) return false;
            if (isFolder && !NothingInsideCanChange(path, read, depth + 1)) return false;
        }
        return true;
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

/// <summary>Reads what <see cref="PutBackTaskTarget.Judge"/> asks of the file system.</summary>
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
