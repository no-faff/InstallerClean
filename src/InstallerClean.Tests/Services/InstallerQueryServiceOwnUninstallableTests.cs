using InstallerClean.Interop;
using InstallerClean.Models;
using InstallerClean.Services;
using Microsoft.Win32;

using AccountCode = InstallerClean.Services.InstallerQueryService.AccountCode;
using PropertyRead = InstallerClean.Services.InstallerQueryService.PropertyRead;

namespace InstallerClean.Tests.Services;

/// <summary>
/// A superseded patch whose Uninstallable Windows Installer answers with an empty value,
/// which it does where the patch's own record holds no <c>Uninstallable</c> value. Windows
/// Installer will not uninstall such a patch, so its record is read
/// (<see cref="InstallerQueryService.OwnRecordHoldsNoUninstallable"/>), and the superseded
/// patch is listed only where that record opens, shows the patch superseded, and holds no
/// such value.
///
/// THE MACHINE, IN PLAIN WORDS. One program installed for the whole PC holds one superseded
/// patch, nothing else on the PC can reach it, and the registry fallback reads the program's
/// patch set as holding no patch that can be uninstalled, with the superseded patch's value
/// read as absent, as it reads the record the patch's own reading opens. Only that record
/// changes between the tests.
/// </summary>
public class InstallerQueryServiceOwnUninstallableTests
{
    private const string Program = "{AAAAAAAA-1111-2222-3333-44444444444A}";
    private const string OtherProgram = "{BBBBBBBB-1111-2222-3333-44444444444B}";
    private const string Superseded = "{CCCCCCCC-1111-2222-3333-44444444444C}";

    private const string SupersededFile = @"C:\Windows\Installer\own-uninstallable-superseded.msp";

    /// <summary>A user's account, under which a per-user installation's records sit.</summary>
    private const string UserAccount = "S-1-5-21-1111111111-2222222222-3333333333-1001";

    /// <summary>The key of <see cref="Superseded"/>'s record under <paramref name="program"/>, for <paramref name="account"/>.</summary>
    private static string RecordOf(string program, string account = "S-1-5-18") =>
        $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\{account}\Products\"
        + $@"{InstallerQueryService.PackRegistryCode(program)}\Patches\{InstallerQueryService.PackRegistryCode(Superseded)}";

    /// <summary>
    /// The values Windows Installer writes in a patch's record under a program, for a
    /// superseded patch whose record holds no <c>Uninstallable</c> value, with
    /// <paramref name="extra"/> added after them.
    /// </summary>
    private static Value[] SupersededRecord(params Value[] extra) =>
    [
        new("State", RegistryValueKind.DWord, 2),
        new("PatchType", RegistryValueKind.DWord, 0),
        new("LUAEnabled", RegistryValueKind.DWord, 0),
        new("DisplayName", RegistryValueKind.String, "Superseded patch"),
        new("MoreInfoURL", RegistryValueKind.String, ""),
        .. extra,
    ];

    // ---- The walk's own reading of the patch ----

    [Fact]
    public async Task A_superseded_patch_whose_own_record_holds_no_Uninstallable_value_is_listed()
    {
        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(Program), SupersededRecord());

        var row = await ScanOne(registry);

        Assert.True(row.IsRemovable);
        Assert.False(row.RemovableWithheld);
        Assert.False(row.VerdictUnreadable);
        Assert.Equal(2, row.PatchState);
        Assert.NotEmpty(registry.Reads);
        Assert.All(registry.Reads, read => Assert.Equal(RecordOf(Program), read));
    }

    [Theory]
    [InlineData("dword")]
    [InlineData("empty")]
    [InlineData("text zero")]
    [InlineData("binary")]
    public async Task A_superseded_patch_whose_own_record_holds_an_Uninstallable_value_is_not_listed(string shape)
    {
        // Windows Installer answered an empty value while the record holds one: the two do
        // not agree, and nothing is granted on either.
        var value = shape switch
        {
            "dword" => new Value("uninstallable", RegistryValueKind.DWord, 0),
            "empty" => new Value("uninstallable", RegistryValueKind.String, ""),
            "text zero" => new Value("uninstallable", RegistryValueKind.String, "0"),
            _ => new Value("uninstallable", RegistryValueKind.Binary, new byte[] { 0 }),
        };
        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(Program), SupersededRecord(value));

        var row = await ScanOne(registry);

        Assert.False(row.IsRemovable);
        Assert.True(row.VerdictUnreadable);
    }

    [Theory]
    [InlineData(RegistryKeyPresence.Absent)]
    [InlineData(RegistryKeyPresence.Unreadable)]
    public async Task A_superseded_patch_whose_own_record_is_not_there_or_will_not_read_is_not_listed(
        RegistryKeyPresence presence)
    {
        var registry = new PatchRecordRegistry();
        registry.Answers(RecordOf(Program), presence);

        var row = await ScanOne(registry);

        Assert.False(row.IsRemovable);
        Assert.True(row.VerdictUnreadable);
    }

    [Theory]
    [InlineData("no values")]
    [InlineData("no State")]
    [InlineData("State applied")]
    [InlineData("State obsoleted")]
    [InlineData("State as text")]
    public async Task A_superseded_patch_whose_own_record_does_not_show_it_superseded_is_not_listed(string shape)
    {
        // A record being rewritten, or one that is not the record Windows Installer answered
        // State 2 from, answers nothing.
        Value[] values = shape switch
        {
            "no values" => [],
            "no State" => SupersededRecord().Where(value => value.Name != "State").ToArray(),
            "State applied" => [new("State", RegistryValueKind.DWord, 1), .. SupersededRecord().Skip(1)],
            "State obsoleted" => [new("State", RegistryValueKind.DWord, 4), .. SupersededRecord().Skip(1)],
            _ => [new("State", RegistryValueKind.String, "2"), .. SupersededRecord().Skip(1)],
        };
        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(Program), values);

        var row = await ScanOne(registry);

        Assert.False(row.IsRemovable);
        Assert.True(row.VerdictUnreadable);
    }

    [Fact]
    public async Task A_superseded_patch_with_an_empty_Uninstallable_is_not_listed_where_no_record_is_read()
    {
        var row = await ScanOne(registry: null);

        Assert.False(row.IsRemovable);
        Assert.True(row.VerdictUnreadable);
    }

    [Fact]
    public async Task A_superseded_patch_whose_own_record_holds_no_value_is_held_where_its_program_holds_a_patch_that_can_be_uninstalled()
    {
        // The registry's reading of the program's patch set reads another patch as one that
        // can be uninstalled, or reads this patch's value as one: either holds the patch.
        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(Program), SupersededRecord());

        var row = await ScanOne(registry, ProductPatchSet.RemovablePatchPresent);

        Assert.False(row.IsRemovable);
        Assert.False(row.VerdictUnreadable);
        Assert.Equal(ProductPatchSet.RemovablePatchPresent, row.ProductPatchSetVerdict);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("1")]
    public async Task A_patch_whose_Uninstallable_answers_a_value_reads_no_record(string uninstallable)
    {
        var registry = new PatchRecordRegistry();

        var row = await ScanOne(registry, uninstallable: uninstallable);

        Assert.Equal(uninstallable == "0", row.IsRemovable);
        Assert.Empty(registry.Reads);
    }

    [Fact]
    public async Task An_applied_patch_whose_Uninstallable_answers_empty_reads_no_record_and_is_kept()
    {
        var registry = new PatchRecordRegistry();

        var row = await ScanOne(registry, state: "1");

        Assert.False(row.IsRemovable);
        Assert.Equal(1, row.PatchState);
        Assert.Empty(registry.Reads);
    }

    // ---- The confirmation pass's reading of another program holding the patch ----

    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public async Task Another_program_holding_the_patch_superseded_answers_for_it_by_its_own_record(
        bool recordHoldsAValue, bool listed)
    {
        // The patch file declares OtherProgram, which the walk did not list, and which holds
        // the patch superseded with an empty Uninstallable. Its record answers for it.
        var msi = new FakeMsiApi();
        msi.AddProduct(Program);
        msi.AddPatch(Program, Superseded, localPackage: SupersededFile, state: "2", uninstallable: "0");
        msi.SetPatchProperty(Superseded, OtherProgram, "State", "2");
        msi.SetPatchProperty(Superseded, OtherProgram, "Uninstallable", "");

        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(OtherProgram), recordHoldsAValue
            ? SupersededRecord(new Value("Uninstallable", RegistryValueKind.DWord, 0))
            : SupersededRecord());

        var result = await new InstallerQueryService(msi,
                (_, _) => new InstallerQueryService.FallbackRead(0, 0, ProductPatchSets: PatchSets(
                    ProductPatchSet.AllNonRemovable, Program, OtherProgram),
                    PatchesReadAsNotRemovable: ReadAsNotRemovable(Program, OtherProgram)),
                identityReader: new DeclaringOtherProgram(),
                registry: registry)
            .GetRegisteredPackagesAsync();

        var row = Assert.Single(result.Packages, r => r.PatchState == 2);
        Assert.Equal(listed, row.IsRemovable);
        Assert.Equal(!listed, row.RemovableWithheld);
        Assert.Contains(RecordOf(OtherProgram), registry.Reads);
    }

    // ---- The rule itself ----

    [Fact]
    public void A_per_user_pairing_is_read_from_its_users_own_record()
    {
        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(Program, UserAccount), SupersededRecord());

        Assert.True(Holds(registry, UserAccount, MsiInstallContext.UserUnmanaged, MsiInstallContext.UserUnmanaged));
        Assert.True(Holds(registry, UserAccount, MsiInstallContext.UserManaged, MsiInstallContext.UserManaged));
    }

    [Theory]
    [InlineData("S-1-5-18", MsiInstallContext.UserUnmanaged, MsiInstallContext.UserUnmanaged)]
    [InlineData(UserAccount, MsiInstallContext.Machine, MsiInstallContext.Machine)]
    [InlineData(UserAccount, MsiInstallContext.UserUnmanaged, MsiInstallContext.UserManaged)]
    [InlineData(null, MsiInstallContext.UserUnmanaged, MsiInstallContext.UserUnmanaged)]
    public void A_pairing_whose_record_Windows_Installer_does_not_answer_from_is_not_read(
        string? sid, MsiInstallContext installationContext, MsiInstallContext patchContext)
    {
        var registry = new PatchRecordRegistry();

        Assert.False(Holds(registry, sid, installationContext, patchContext));
        Assert.Empty(registry.Reads);
    }

    [Theory]
    [InlineData("2", false, false, true)]
    [InlineData("2", true, false, false)]
    [InlineData("2", false, true, false)]
    [InlineData("4", false, false, false)]
    [InlineData("1", false, false, false)]
    [InlineData("", false, false, false)]
    public void Only_a_superseded_State_beside_a_present_empty_Uninstallable_reads_the_record(
        string state, bool uninstallableNotRegistered, bool stateReadFails, bool expected)
    {
        var registry = new PatchRecordRegistry();
        registry.Holds(RecordOf(Program), SupersededRecord());

        var answer = InstallerQueryService.OwnRecordHoldsNoUninstallable(registry,
            new PropertyRead(state, Unreadable: stateReadFails),
            new PropertyRead("", Unreadable: false, NotRegistered: uninstallableNotRegistered),
            Program, MsiInstallContext.Machine, Superseded, null, MsiInstallContext.Machine,
            CancellationToken.None);

        Assert.Equal(expected, answer);
    }

    [Fact]
    public void An_Uninstallable_read_that_failed_reads_no_record()
    {
        var registry = new PatchRecordRegistry();

        Assert.False(InstallerQueryService.OwnRecordHoldsNoUninstallable(registry,
            new PropertyRead("2", Unreadable: false), new PropertyRead("", Unreadable: true),
            Program, MsiInstallContext.Machine, Superseded, null, MsiInstallContext.Machine,
            CancellationToken.None));
        Assert.Empty(registry.Reads);
    }

    private static bool Holds(PatchRecordRegistry registry, string? sid,
        MsiInstallContext installationContext, MsiInstallContext patchContext) =>
        InstallerQueryService.OwnRecordHoldsNoUninstallable(registry,
            new PropertyRead("2", Unreadable: false), new PropertyRead("", Unreadable: false),
            Program, installationContext, Superseded, sid, patchContext, CancellationToken.None);

    /// <summary>
    /// A scan of a PC on which <see cref="Program"/> holds <see cref="Superseded"/> in
    /// <paramref name="state"/> with <paramref name="uninstallable"/>, the registry reading
    /// the program's patch set as <paramref name="patchSet"/>, and the row for the patch's file.
    /// </summary>
    private static async Task<RegisteredPackage> ScanOne(PatchRecordRegistry? registry,
        ProductPatchSet patchSet = ProductPatchSet.AllNonRemovable, string state = "2", string uninstallable = "")
    {
        var msi = new FakeMsiApi();
        msi.AddProduct(Program);
        msi.AddPatch(Program, Superseded, localPackage: SupersededFile, state: state, uninstallable: uninstallable);

        var result = await new InstallerQueryService(msi,
                (_, _) => new InstallerQueryService.FallbackRead(0, 0, ProductPatchSets: PatchSets(patchSet, Program),
                    PatchesReadAsNotRemovable: ReadAsNotRemovable(Program)),
                registry: registry)
            .GetRegisteredPackagesAsync();

        return Assert.Single(result.Packages, row => row.LocalPackagePath.EndsWith(".msp", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// The fallback's reading of each of <paramref name="programs"/>' own listing under the local
    /// system's account, in which <see cref="Superseded"/>'s value reads as a zero or is absent.
    /// </summary>
    private static Dictionary<AccountCode, IReadOnlyCollection<string>> ReadAsNotRemovable(params string[] programs)
    {
        var listings = new Dictionary<AccountCode, IReadOnlyCollection<string>>();
        foreach (var program in programs) listings[new AccountCode("S-1-5-18", program)] = [Superseded];
        return listings;
    }

    private static Dictionary<string, ProductPatchSet> PatchSets(ProductPatchSet set, params string[] programs)
    {
        var sets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase);
        foreach (var program in programs) sets[program] = set;
        return sets;
    }

    /// <summary>A reader under which the superseded patch's file declares <see cref="OtherProgram"/>.</summary>
    private sealed class DeclaringOtherProgram : IPackageIdentityReader
    {
        public PackageIdentity? Read(string filePath, bool isPatch, out string detail, out PackageReadRefusal refusal)
        {
            detail = string.Empty;
            refusal = PackageReadRefusal.WouldNotRead;
            return new PackageIdentity(string.Empty, isPatch,
                filePath.EndsWith("own-uninstallable-superseded.msp", StringComparison.OrdinalIgnoreCase)
                    ? [OtherProgram]
                    : Array.Empty<string>());
        }

        public string? PackageCodeOf(string filePath) => null;

        public bool HoldsNoRevisionNumber(string filePath) => false;
    }

    /// <summary>One value of a scripted key: its name, its registry type and what it holds.</summary>
    private readonly record struct Value(string Name, RegistryValueKind Kind, object Data);

    /// <summary>
    /// A registry holding the keys a test scripts. A key it was not given reads as not there.
    /// Every read other than a key's values or one of its numbers throws, so a test fails if
    /// the scan reads anything else through it.
    /// </summary>
    private sealed class PatchRecordRegistry : IRegistryReader
    {
        private readonly Dictionary<string, Value[]> _keys = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, RegistryKeyPresence> _otherwise = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Every key path read, in order, once per read.</summary>
        public List<string> Reads { get; } = new();

        public void Holds(string keyPath, params Value[] values) => _keys[keyPath] = values;

        public void Answers(string keyPath, RegistryKeyPresence presence) => _otherwise[keyPath] = presence;

        public RegistryKeyValues LocalMachineValues(string keyPath, CancellationToken cancellationToken)
        {
            Reads.Add(keyPath);
            if (_keys.TryGetValue(keyPath, out var values))
                return new RegistryKeyValues(RegistryKeyPresence.Present,
                    values.Select(value => new RegistryValue(value.Name, value.Kind, value.Data as string)).ToArray());

            return new RegistryKeyValues(_otherwise.TryGetValue(keyPath, out var presence)
                ? presence
                : RegistryKeyPresence.Absent);
        }

        public RegistryDwordRead LocalMachineDwordValue(string keyPath, string valueName)
        {
            Reads.Add(keyPath);
            if (_otherwise.TryGetValue(keyPath, out var presence) && presence == RegistryKeyPresence.Unreadable)
                return new RegistryDwordRead(RegistryDwordState.Unreadable);
            if (!_keys.TryGetValue(keyPath, out var values)) return new RegistryDwordRead(RegistryDwordState.Absent);

            foreach (var value in values)
            {
                if (!string.Equals(value.Name, valueName, StringComparison.OrdinalIgnoreCase)) continue;
                return value.Kind == RegistryValueKind.DWord
                    ? new RegistryDwordRead(RegistryDwordState.Read, (int)value.Data)
                    : new RegistryDwordRead(RegistryDwordState.WrongType);
            }

            return new RegistryDwordRead(RegistryDwordState.Absent);
        }

        public RegistryKeyPresence LocalMachineKeyPresence(string relativePath) =>
            throw new InvalidOperationException(relativePath);

        public RegistryMultiStringRead LocalMachineMultiStringValue(string keyPath, string valueName) =>
            throw new InvalidOperationException(keyPath);

        public RegistryKeyValues UserValues(string sid, string keyPath, CancellationToken cancellationToken) =>
            throw new InvalidOperationException(keyPath);

        public RegistrySubKeys LocalMachineSubKeys(string keyPath, CancellationToken cancellationToken) =>
            throw new InvalidOperationException(keyPath);

        public RegistryKeyPresence UserHivePresence(string sid) =>
            throw new InvalidOperationException(sid);
    }
}
