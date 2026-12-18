using System.Globalization;
using InstallerClean.Helpers;
using Microsoft.Win32;

namespace InstallerClean.Services;

/// <summary>
/// A folder Windows PowerShell loads from besides its own: <see cref="Root"/>, judged whole
/// except <see cref="PassedOver"/>, and named in the report as <see cref="At"/>.
/// </summary>
internal readonly record struct LoadedTree(string Root, PutBackTaskRefusedAt At, IReadOnlyCollection<string> PassedOver);

/// <summary>
/// What a task that runs Windows PowerShell as SYSTEM loads besides the exe, its config and its
/// folder (<see cref="PutBackTaskTarget.Judge(string, string, IReadOnlyCollection{string}, ISecurityReader, IPowerShellLoads)"/>
/// judges all of it): Windows PowerShell runs on the .NET Framework, which loads its runtime, its
/// assemblies and their native images from the folders below, and on native libraries that Windows
/// loads from System32 by name; and it loads every antimalware scanning library registered with
/// Windows.
/// </summary>
internal interface IPowerShellLoads
{
    /// <summary>
    /// The folders judged whole, for the Windows folder <paramref name="windowsFolder"/> as its
    /// final path resolves. A folder that is not there is a folder nothing loads from.
    /// </summary>
    IReadOnlyList<LoadedTree> Trees(string windowsFolder);

    /// <summary>
    /// Whether <paramref name="folderName"/> names a culture. The .NET Framework looks for a library's
    /// resources, and Windows for its <c>.mui</c> files, in a folder named for a culture
    /// beside the library, so such a folder in System32 is judged whole. Any other folder in
    /// System32 is not looked in by name.
    /// </summary>
    bool IsCultureName(string folderName);

    /// <summary>
    /// The files of the scanning libraries Windows registers for Windows PowerShell to load, with each
    /// path expanded as far as it can be, or null where the registrations would not read. A path that
    /// is still not a path on a drive once expanded cannot be judged.
    /// </summary>
    IReadOnlyList<string>? AmsiProviderFiles();
}

/// <summary><see cref="IPowerShellLoads"/> on this PC.</summary>
internal sealed class PowerShellLoads : IPowerShellLoads
{
    /// <summary>The runtime folder's subfolder ASP.NET writes the pages it compiles to.</summary>
    internal const string TemporaryAspNetFiles = "Temporary ASP.NET Files";

    /// <summary>This PC's. Task Scheduler gives PowerShell in System32 the bitness of Windows.</summary>
    internal static readonly PowerShellLoads OnThisPc = new(Environment.Is64BitOperatingSystem);

    private const string AmsiProvidersKey = @"SOFTWARE\Microsoft\AMSI\Providers";
    private const string ClassesKey = @"SOFTWARE\Classes\CLSID";

    private static readonly Lazy<HashSet<string>> Cultures = new(() =>
        new HashSet<string>(
            CultureInfo.GetCultures(CultureTypes.AllCultures).Select(culture => culture.Name).Where(name => name.Length > 0),
            StringComparer.OrdinalIgnoreCase));

    private readonly bool _is64Bit;

    internal PowerShellLoads(bool is64Bit)
    {
        _is64Bit = is64Bit;
    }

    public IReadOnlyList<LoadedTree> Trees(string windowsFolder)
    {
        var dotNet = PathText.Combine(windowsFolder, "Microsoft.NET");
        var runtime = PathText.Combine(dotNet, _is64Bit ? "Framework64" : "Framework", "v4.0.30319");
        var bits = _is64Bit ? "64" : "32";
        return
        [
            // Everything in the runtime's folder but the pages ASP.NET compiles: nothing the .NET
            // Framework loads for Windows PowerShell is looked for in that folder. The runtime
            // folder is not the application's folder, so the loader never probes below it for an
            // assembly. It loads its own files from the folder by exact name, its machine
            // configuration from Config, and the resources of mscorlib from folders named for a
            // culture, and none of those is a folder named with spaces. ASP.NET loads the pages
            // only in an ASP.NET application's own process.
            new LoadedTree(runtime, PutBackTaskRefusedAt.DotNetRuntime,
                [PathText.Combine(runtime, TemporaryAspNetFiles)]),
            new LoadedTree(PathText.Combine(dotNet, "assembly", "GAC_MSIL"), PutBackTaskRefusedAt.Gac, []),
            new LoadedTree(PathText.Combine(dotNet, "assembly", "GAC_" + bits), PutBackTaskRefusedAt.Gac, []),
            new LoadedTree(PathText.Combine(windowsFolder, "assembly", "NativeImages_v4.0.30319_" + bits),
                PutBackTaskRefusedAt.NativeImages, []),
            new LoadedTree(PathText.Combine(windowsFolder, "assembly", "GAC_MSIL"), PutBackTaskRefusedAt.Gac, []),
            new LoadedTree(PathText.Combine(windowsFolder, "assembly", "GAC_" + bits), PutBackTaskRefusedAt.Gac, []),
        ];
    }

    public bool IsCultureName(string folderName) => Cultures.Value.Contains(folderName);

    public IReadOnlyList<string>? AmsiProviderFiles()
    {
        try
        {
            using var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var providers = machine.OpenSubKeyEarned(AmsiProvidersKey);
            if (providers is null) return [];

            var files = new List<string>();
            foreach (var clsid in RegistryNames.SubKeysOf(providers, CancellationToken.None))
            {
                using var server = machine.OpenSubKeyEarned(ClassesKey + @"\" + clsid + @"\InprocServer32");

                // A provider registered with no library to load loads nothing.
                if (server is null || RegistryData.ValueOf(server, null, doNotExpand: true) is not string registered)
                    continue;
                files.Add(Expanded(registered.Trim().Trim('"')));
            }
            return files;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not StackOverflowException)
        {
            return null;
        }
    }

    /// <summary>
    /// <paramref name="registered"/> with the variables Windows sets for every account read from
    /// where Windows keeps them (<paramref name="folderOf"/>, which answers for a known folder as Windows does),
    /// and not from this process's own environment, which an account can change for itself. A variable
    /// not among them stays in the text.
    /// </summary>
    internal static string Expanded(string registered, Func<Environment.SpecialFolder, string>? folderOf = null)
    {
        folderOf ??= KnownFolders.GetPath;
        return registered
            .Replace("%ProgramData%", folderOf(Environment.SpecialFolder.CommonApplicationData), StringComparison.OrdinalIgnoreCase)
            .Replace("%ALLUSERSPROFILE%", folderOf(Environment.SpecialFolder.CommonApplicationData), StringComparison.OrdinalIgnoreCase)
            .Replace("%SystemRoot%", folderOf(Environment.SpecialFolder.Windows), StringComparison.OrdinalIgnoreCase)
            .Replace("%windir%", folderOf(Environment.SpecialFolder.Windows), StringComparison.OrdinalIgnoreCase)
            .Replace("%ProgramFiles%", folderOf(Environment.SpecialFolder.ProgramFiles), StringComparison.OrdinalIgnoreCase)
            .Replace("%ProgramFiles(x86)%", folderOf(Environment.SpecialFolder.ProgramFilesX86), StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>An <see cref="IPowerShellLoads"/> that names nothing beyond the exe's own folder.</summary>
internal sealed class NoPowerShellLoads : IPowerShellLoads
{
    internal static readonly NoPowerShellLoads Instance = new();

    private NoPowerShellLoads() { }

    public IReadOnlyList<LoadedTree> Trees(string windowsFolder) => [];

    public bool IsCultureName(string folderName) => false;

    public IReadOnlyList<string>? AmsiProviderFiles() => [];
}
