using Microsoft.Win32;
using InstallerClean.Helpers;
using InstallerClean.Interop;

namespace InstallerClean.Services;

/// <summary>
/// The lists of product keys Windows Installer walks when it enumerates the installed
/// programs of one installation context, read by name in the order Windows gives them.
/// The product walk reads one of these by name only where its own walk of that list
/// stopped at an entry that did not read, and it relies on the names only where the rows
/// the walk returned before the stop are, in order, the codes those names unpack to
/// (<see cref="InstallerQueryService"/>, <c>SettleAgainstList</c>).
/// </summary>
internal interface IProductLists
{
    /// <summary>
    /// The accounts holding a list of their own in <paramref name="context"/>, which is
    /// per user managed or per user unmanaged. Null where they could not be read.
    /// </summary>
    IReadOnlyList<string>? Accounts(MsiInstallContext context, CancellationToken ct);

    /// <summary>
    /// The names of the keys under <c>Installer\Managed</c> for per user managed, or under
    /// <c>Installer\UserData</c> for per user unmanaged, every name whether or not it is an
    /// account, in the order Windows gives them: empty where the key is not there, null where it
    /// would not read.
    /// </summary>
    IReadOnlyList<string>? Owners(MsiInstallContext context, CancellationToken ct);

    /// <summary>
    /// The key names in the list the walk of <paramref name="context"/> for
    /// <paramref name="sid"/> reads in a process running as <paramref name="runningAccount"/>,
    /// in the order Windows gives them: empty where the list is not there, null where it would
    /// not read. <paramref name="sid"/> is null for the per-machine list;
    /// <paramref name="runningAccount"/> is null where the process's account was not read.
    /// </summary>
    IReadOnlyList<string>? Names(MsiInstallContext context, string? sid, string? runningAccount, CancellationToken ct);

    /// <summary>
    /// The key names in the published list of <paramref name="context"/> for
    /// <paramref name="sid"/>, the list a program's own product key and source list are in:
    /// the per-machine list for <see cref="MsiInstallContext.Machine"/> (<paramref name="sid"/>
    /// null), the account's managed list, or the account's own list in its hive. Empty where
    /// the list is not there; null where it would not read, for an unmanaged account
    /// whose hive is not loaded, whose own list cannot be read at all, and for one whose
    /// loaded hive is not the one in its own profile folder (a temporary profile).
    /// </summary>
    IReadOnlyList<string>? PublishedNames(MsiInstallContext context, string? sid, CancellationToken ct);

    /// <summary>
    /// The patches the published key of <paramref name="productCode"/> in the list
    /// <see cref="PublishedNames"/> reads for <paramref name="context"/> and
    /// <paramref name="sid"/> names as applied, the value names of its <c>Patches</c> key
    /// (<see cref="InstallerQueryService.ReadAdvertisedPatches"/>). Empty where it has no
    /// <c>Patches</c> key; null where the product key is not there or would not read, and
    /// where <see cref="PublishedNames"/> would answer null for the list.
    /// </summary>
    IReadOnlyCollection<string>? AdvertisedPatches(MsiInstallContext context, string? sid, string productCode,
        CancellationToken ct);

    /// <summary>
    /// The names of the product keys under <c>Installer\UserData\&lt;account&gt;\Products</c>,
    /// the records of <paramref name="account"/>'s programs (the system account's holding the
    /// per-machine programs'): empty where the key is not there, null where it would not read.
    /// </summary>
    IReadOnlyList<string>? RecordNames(string account, CancellationToken ct);
}

/// <summary>
/// The lists as the registry holds them: the per-machine list under
/// <c>HKLM\SOFTWARE\Classes\Installer\Products</c>; a managed account's under
/// <c>Installer\Managed\&lt;account&gt;\Installer\Products</c>; an unmanaged account's, as
/// the walk reads it, in that account's own hive for a process running as that account, and
/// its records under <c>Installer\UserData\&lt;account&gt;\Products</c> for a process running
/// as any other account or while the hive is not loaded. An account's own list in its hive is
/// read as its published list only where that hive is the one in the account's own profile folder
/// and not a temporary profile's
/// (<see cref="HiveIsTheProfiles(bool?, bool, string?, string?, Func{string, string?})"/>).
/// </summary>
internal sealed class RegistryProductLists : IProductLists
{
    internal static readonly RegistryProductLists Instance = new();

    private const string InstallerKey = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer";
    private const string MachineList = @"SOFTWARE\Classes\Installer\Products";
    private const string UserList = @"Software\Microsoft\Installer\Products";

    public IReadOnlyList<string>? Accounts(MsiInstallContext context, CancellationToken ct)
    {
        var parent = context switch
        {
            MsiInstallContext.UserManaged => InstallerKey + @"\Managed",
            MsiInstallContext.UserUnmanaged => InstallerKey + @"\UserData",
            _ => null,
        };
        if (parent is null) return null;

        var names = Read(RegistryHive.LocalMachine, parent, ct);
        if (names is null) return null;
        if (context != MsiInstallContext.UserUnmanaged) return AccountsOf(names, []);

        var loaded = LoadedHives(RecordsWatchFactory.LoadedHiveNames, RegistryNames.Pause(ct));
        return loaded is null ? null : AccountsOf(names, loaded);
    }

    public IReadOnlyList<string>? Owners(MsiInstallContext context, CancellationToken ct) => context switch
    {
        MsiInstallContext.UserManaged => Read(RegistryHive.LocalMachine, InstallerKey + @"\Managed", ct),
        MsiInstallContext.UserUnmanaged => Read(RegistryHive.LocalMachine, InstallerKey + @"\UserData", ct),
        _ => null,
    };

    /// <summary>
    /// The accounts of <paramref name="listed"/>, the subkeys of the <c>Managed</c> or
    /// <c>UserData</c> key, and of <paramref name="loadedHives"/>, the subkeys of
    /// <c>HKEY_USERS</c>, each once, in that order.
    ///
    /// THE RUNNING ACCOUNT'S OWN LIST IS IN ITS HIVE, and an account whose hive is loaded can
    /// have no records under <c>UserData</c>, so every hive loaded under an account's name is
    /// walked as well, whether or not the account has records there. Another account's walk
    /// reads its records under <c>UserData</c> (<see cref="WalksUserData"/>). A hive whose name is not an account, the default user's and each
    /// account's classes hive among them, holds no such list.
    ///
    /// THE SYSTEM ACCOUNT IS NEVER ONE: its records under <c>UserData</c> are the per-machine
    /// installations', which are walked in their own context, and Windows Installer refuses a
    /// per-user walk for it with ERROR_INVALID_PARAMETER. Its hive is loaded on every
    /// machine, so it is left out of both sources.
    /// </summary>
    internal static IReadOnlyList<string> AccountsOf(IEnumerable<string> listed, IEnumerable<string> loadedHives)
    {
        var accounts = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { InstallerQueryService.LocalSystemAccount };
        foreach (var name in listed.Concat(loadedHives))
            if (InstallerQueryService.IsAccount(name) && seen.Add(name))
                accounts.Add(name);

        return accounts;
    }

    public IReadOnlyList<string>? Names(MsiInstallContext context, string? sid, string? runningAccount,
        CancellationToken ct)
    {
        if (context != MsiInstallContext.UserUnmanaged) return PublishedNames(context, sid, ct);

        // An account is taken only as 'S-' followed by digits and hyphens, so no account
        // names a key outside its own.
        if (!InstallerQueryService.IsAccount(sid)) return null;

        if (WalksUserData(sid!, runningAccount))
            return Read(RegistryHive.LocalMachine, InstallerKey + @"\UserData\" + sid + @"\Products", ct);

        // The running account's own list, or any account's where the process's account is not
        // known: the account's hive while it is loaded, and its records under UserData while it
        // is not. A loaded hive's list is read through the hive's own key, so a hive that
        // unloads after it is opened reads as a list that would not read rather than as an
        // empty one.
        try
        {
            using var users = RegistryKey.OpenBaseKey(RegistryHive.Users, RegistryView.Registry64);
            using var hive = users.OpenSubKeyEarned(sid!);
            if (hive is null)
                return Read(RegistryHive.LocalMachine, InstallerKey + @"\UserData\" + sid + @"\Products", ct);
            using var key = hive.OpenSubKeyEarned(UserList);
            return key is null ? Array.Empty<string>() : RegistryNames.SubKeysOf(key, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }

    /// <summary>
    /// Whether the per-user unmanaged walk of <paramref name="sid"/>'s programs, in a process
    /// running as <paramref name="runningAccount"/>, reads the account's records under
    /// <c>UserData</c> rather than its own hive: true for any account other than the running
    /// one, false for the running account and where the running account is not known.
    ///
    /// WINDOWS INSTALLER WALKS ANOTHER ACCOUNT'S PROGRAMS FROM THAT ACCOUNT'S RECORDS UNDER
    /// <c>UserData</c>, LOADED HIVE OR NOT, and the running account's own from its hive. A
    /// process running as the local system is another account to every user. Read from the
    /// hive for another account, the list holds no entry where the walk stops at one under
    /// <c>UserData</c>, and the walk cannot be settled.
    /// </summary>
    internal static bool WalksUserData(string sid, string? runningAccount) =>
        runningAccount is not null && !string.Equals(sid, runningAccount, StringComparison.OrdinalIgnoreCase);

    public IReadOnlyList<string>? PublishedNames(MsiInstallContext context, string? sid, CancellationToken ct)
    {
        if (context == MsiInstallContext.Machine)
            return sid is null ? Read(RegistryHive.LocalMachine, MachineList, ct) : null;

        if (!InstallerQueryService.IsAccount(sid)) return null;

        if (context == MsiInstallContext.UserManaged)
            return Read(RegistryHive.LocalMachine, InstallerKey + @"\Managed\" + sid + @"\Installer\Products", ct);

        if (context != MsiInstallContext.UserUnmanaged) return null;

        // Read through the hive's own key, so a hive that unloads after the check reads as
        // a list that would not read rather than as an empty one. The profile is checked before
        // and after the read, so a temporary profile marked while the list is read is caught.
        try
        {
            using var users = RegistryKey.OpenBaseKey(RegistryHive.Users, RegistryView.Registry64);
            using var hive = users.OpenSubKeyEarned(sid!);
            if (hive is null || !HiveIsTheProfiles(sid!)) return null;
            using var key = hive.OpenSubKeyEarned(UserList);
            var names = key is null ? Array.Empty<string>() : RegistryNames.SubKeysOf(key, ct);
            return HiveIsTheProfiles(sid!) ? names : null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }

    public IReadOnlyCollection<string>? AdvertisedPatches(MsiInstallContext context, string? sid,
        string productCode, CancellationToken ct)
    {
        try
        {
            if (context == MsiInstallContext.Machine)
                return sid is null ? ReadAdvertised(RegistryHive.LocalMachine, MachineList, productCode, ct) : null;

            if (!InstallerQueryService.IsAccount(sid)) return null;

            if (context == MsiInstallContext.UserManaged)
                return ReadAdvertised(RegistryHive.LocalMachine,
                    InstallerKey + @"\Managed\" + sid + @"\Installer\Products", productCode, ct);

            if (context != MsiInstallContext.UserUnmanaged) return null;

            using var users = RegistryKey.OpenBaseKey(RegistryHive.Users, RegistryView.Registry64);
            using var hive = users.OpenSubKeyEarned(sid!);
            if (hive is null || !HiveIsTheProfiles(sid!)) return null;
            using var key = hive.OpenSubKeyEarned(UserList);
            var advertised = key is null ? null : InstallerQueryService.ReadAdvertisedPatches(key, productCode, ct);
            return HiveIsTheProfiles(sid!) ? advertised : null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }

    public IReadOnlyList<string>? RecordNames(string account, CancellationToken ct) =>
        InstallerQueryService.IsAccount(account)
            ? Read(RegistryHive.LocalMachine, InstallerKey + @"\UserData\" + account + @"\Products", ct)
            : null;

    private static IReadOnlyCollection<string>? ReadAdvertised(RegistryHive root, string path, string productCode,
        CancellationToken ct)
    {
        using var hive = RegistryKey.OpenBaseKey(root, RegistryView.Registry64);
        using var key = hive.OpenSubKeyEarned(path);
        return key is null ? null : InstallerQueryService.ReadAdvertisedPatches(key, productCode, ct);
    }

    private const string ProfileList = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\ProfileList";
    private const string HiveList = @"SYSTEM\CurrentControlSet\Control\hivelist";

    /// <summary>
    /// Whether the hive loaded under <paramref name="sid"/> is the one in the account's own
    /// profile folder (<see cref="HiveIsTheProfiles(bool?, bool, string?, string?, Func{string, string?})"/>),
    /// read from the account's <c>ProfileList</c> entries and the file <c>hivelist</c> names
    /// for <c>\REGISTRY\USER\&lt;sid&gt;</c>, and where the account has no <c>.bak</c> entry,
    /// the <c>State</c> value of its live <c>ProfileList\&lt;sid&gt;</c> entry
    /// (<see cref="IsTemporaryProfile"/>). False where any of them will not read or is not
    /// there.
    /// </summary>
    private static bool HiveIsTheProfiles(string sid)
    {
        try
        {
            using var machine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64);
            using var backup = machine.OpenSubKeyEarned(ProfileList + @"\" + sid + ".bak");
            if (backup is null)
            {
                using var live = machine.OpenSubKeyEarned(ProfileList + @"\" + sid);
                var temporary = live is null ? null : IsTemporaryProfile(RegistryData.ValueOf(live, "State"));
                return HiveIsTheProfiles(temporary, backupThere: false, null, null, _ => null);
            }

            using var hives = machine.OpenSubKeyEarned(HiveList);
            return HiveIsTheProfiles(
                temporary: null,
                backupThere: true,
                RegistryData.ValueOf(backup, "ProfileImagePath") as string,
                hives is null ? null : RegistryData.ValueOf(hives, @"\REGISTRY\USER\" + sid) as string,
                new VolumeMountProbe().DosDeviceTarget);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return false;
        }
    }

    /// <summary>
    /// Whether a hive loaded from <paramref name="hiveFile"/>, the file <c>hivelist</c> names
    /// for an account in its device form (<c>\Device\HarddiskVolume3\Users\name\NTUSER.DAT</c>),
    /// is the account's own. Where the account has no <c>ProfileList\&lt;sid&gt;.bak</c> entry
    /// (<paramref name="backupThere"/>), true only where <paramref name="temporary"/>, whether
    /// the live entry's <c>State</c> marks a temporary profile, is false: a <c>State</c> with
    /// the bit set, or one that will not read, answers false. Where it has one, true only where
    /// the file is in the folder that entry's <paramref name="backupProfile"/> names, its drive
    /// turned into its device by <paramref name="deviceOf"/>, whatever <c>State</c> holds.
    ///
    /// THE FOLDER DECIDES WHERE THERE IS A <c>.bak</c> ENTRY. A hive loaded from the folder the
    /// <c>.bak</c> entry names is the account's own profile's, which is the question asked here,
    /// so a <c>State</c> bit cannot outweigh it; one loaded from anywhere else is not, whatever
    /// the bit says. With no <c>.bak</c> entry there is no folder to compare, and the bit is the
    /// only sign of a temporary profile.
    ///
    /// A PROFILE THAT WILL NOT LOAD LEAVES ITS ENTRY UNDER <c>&lt;sid&gt;.bak</c>. Windows then
    /// signs the account in to a temporary profile, loads that profile's hive under the same
    /// account, and points <c>ProfileList\&lt;sid&gt;</c> at the temporary folder, so the entry
    /// and the hive agree with each other and only the <c>.bak</c> entry names the account's
    /// own folder. The temporary hive publishes none of the account's programs.
    ///
    /// Anything that does not read or does not resolve answers false, and the account's own
    /// list then reads as a list that would not read.
    /// </summary>
    internal static bool HiveIsTheProfiles(bool? temporary, bool backupThere, string? backupProfile,
        string? hiveFile, Func<string, string?> deviceOf)
    {
        if (!backupThere) return temporary == false;
        if (backupProfile is null || hiveFile is null) return false;

        var profile = backupProfile.TrimEnd('\0').TrimEnd('\\');
        var file = hiveFile.TrimEnd('\0');
        var cut = file.LastIndexOf('\\');
        if (cut <= 0) return false;
        var hiveFolder = file.Substring(0, cut);

        if (profile.Length < 3 || profile[1] != ':' || profile[2] != '\\' || !char.IsLetter(profile[0])) return false;
        if (deviceOf(profile.Substring(0, 2)) is not { Length: > 0 } device) return false;

        return string.Equals(device.TrimEnd('\\') + profile.Substring(2), hiveFolder, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The bit of a <c>ProfileList\&lt;sid&gt;</c> entry's <c>State</c> value that Windows sets on
    /// the entry of a temporary profile, the profile for which <c>GetProfileType</c> answers
    /// <c>PT_TEMPORARY</c>.
    /// </summary>
    internal const int TemporaryProfileState = 0x800;

    /// <summary>
    /// Whether <paramref name="state"/>, a <c>ProfileList\&lt;sid&gt;</c> entry's <c>State</c>
    /// value as <see cref="RegistryData.ValueOf"/> reads it, has <see cref="TemporaryProfileState"/>
    /// set; null where it is not a number, a value that is not there or would not read among
    /// them. An account signed in to a hive under its name has a live entry with a
    /// <c>State</c>, so a missing one leaves the profile not established.
    /// </summary>
    internal static bool? IsTemporaryProfile(object? state) => state switch
    {
        int value => (value & TemporaryProfileState) != 0,
        long value => (value & TemporaryProfileState) != 0,
        _ => null,
    };

    // How many listings of HKEY_USERS are made before one whose readings keep disagreeing
    // is taken as a list that would not read, and the pause before each after the second.
    internal const int HiveReadings = 4;
    internal static readonly TimeSpan[] HivePauseBefore = [Durations.FromMilliseconds(50), Durations.FromMilliseconds(250)];

    /// <summary>
    /// The names of the hives loaded under <c>HKEY_USERS</c>, as <paramref name="list"/>
    /// gives them, taken where two listings in a row agree, as
    /// <see cref="RegistryNames.SubKeysOf"/> takes a key's names; null where no two of
    /// <see cref="HiveReadings"/> did, or a listing would not read. A hive loads and unloads
    /// as an account signs in and out, and a listing made across that can leave one out.
    /// <paramref name="pause"/> waits before each listing after the second.
    /// </summary>
    internal static string[]? LoadedHives(Func<string[]?> list, Action<TimeSpan> pause)
    {
        var last = list();
        if (last is null) return null;
        for (var reading = 1; reading < HiveReadings; reading++)
        {
            if (reading > 1) pause(HivePauseBefore[Math.Min(reading - 2, HivePauseBefore.Length - 1)]);
            var next = list();
            if (next is null) return null;
            if (next.SequenceEqual(last, StringComparer.Ordinal)) return next;
            last = next;
        }

        return null;
    }

    private static IReadOnlyList<string>? Read(RegistryHive root, string path, CancellationToken ct)
    {
        try
        {
            using var hive = RegistryKey.OpenBaseKey(root, RegistryView.Registry64);
            using var key = hive.OpenSubKeyEarned(path);
            return key is null ? Array.Empty<string>() : RegistryNames.SubKeysOf(key, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }
    }
}
