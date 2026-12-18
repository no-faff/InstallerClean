using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Services;

namespace InstallerClean.Tests.Services;

/// <summary>
/// Which command lines <see cref="PutBackTaskTarget"/> lets a SYSTEM task name. Every descriptor
/// is built from SDDL in the shape Windows gives the folder or file the test names, and
/// <see cref="PutBackTaskTarget.Judge(string, string, IReadOnlyCollection{string}, ISecurityReader)"/> reads them through a reader that holds only what each
/// test sets up. What the real file system answers is not the subject.
/// </summary>
public sealed class PutBackTaskTargetTests
{
    private const string TI = "S-1-5-80-956008885-3418522649-1831038044-1853292631-2271478464";
    private const string AllApplicationPackages = "S-1-15-2-1";
    private const string OwnerRights = "S-1-3-4";
    private const string SomeUser = "S-1-5-21-1-2-3-1001";

    // Owner Administrators; SYSTEM and Administrators full; Users read and run.
    private const string Good = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200a9;;;BU)";

    private const string Exe = @"C:\Program Files\InstallerClean\installerclean-cli.exe";
    private const string ExeFolder = @"C:\Program Files\InstallerClean";
    private const string ProgramFiles = @"C:\Program Files";
    private const string Root = @"C:\";
    private const string Windows = @"C:\Windows";

    private static readonly string[] OwnFolders = [@"C:\Windows", @"C:\Program Files", @"C:\Program Files (x86)"];

    private static RawSecurityDescriptor Of(string sddl) => new(sddl);

    private static bool Only(string sddl, PutBackTaskTarget.Role role) =>
        PutBackTaskTarget.OnlyAdministratorsCanChange(Of(sddl), role);

    private static bool ForFile(string sddl) => Only(sddl, PutBackTaskTarget.Role.File);
    private static bool ForExeFolder(string sddl) => Only(sddl, PutBackTaskTarget.Role.ExeFolder);
    private static bool ForAncestor(string sddl) => Only(sddl, PutBackTaskTarget.Role.Ancestor);
    private static bool ForAboveOwn(string sddl) => Only(sddl, PutBackTaskTarget.Role.AboveWindowsOwnFolder);

    private static PutBackTaskTargetRefusal Judge(string exe, ISecurityReader reader) =>
        PutBackTaskTarget.Judge(exe, Windows, OwnFolders, reader, NoPowerShellLoads.Instance).Refusal;

    private sealed class FakeReader : ISecurityReader
    {
        public readonly HashSet<string> Files = new(StringComparer.OrdinalIgnoreCase);
        public readonly Dictionary<string, string> Sddl = new(StringComparer.OrdinalIgnoreCase);
        public readonly List<string> Asked = [];

        /// <summary>Where a path's volume is not what it would be by default; null is a volume that would not read.</summary>
        public readonly Dictionary<string, string?> Volumes = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>What each folder lists. A folder not here lists nothing.</summary>
        public readonly Dictionary<string, List<(string Path, bool IsFolder)>> Listed = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The folders that will not list.</summary>
        public readonly HashSet<string> Unlistable = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The account names Windows gives, by SID. A SID not here has no name.</summary>
        public readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase);

        public string? AccountName(SecurityIdentifier sid) => Names.TryGetValue(sid.Value, out var name) ? name : null;

        /// <summary>The final path of a path that resolves elsewhere. A path not here resolves to itself.</summary>
        public readonly Dictionary<string, string?> Resolved = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The paths that are not there. A path is there where it has a descriptor, is listed or is not here.</summary>
        public readonly HashSet<string> Gone = new(StringComparer.OrdinalIgnoreCase);

        public string? FinalPath(string path) => Resolved.TryGetValue(path, out var resolved) ? resolved : path;

        public bool IsGone(string path) => Gone.Contains(path);

        public bool FileExists(string path) => Files.Contains(path);

        public RawSecurityDescriptor? Of(string path)
        {
            Asked.Add(path);
            return Sddl.TryGetValue(path, out var sddl) ? new RawSecurityDescriptor(sddl) : null;
        }

        public string? VolumeOf(string path)
        {
            if (Volumes.TryGetValue(path, out var volume)) return volume;
            return path.StartsWith(@"C:\", StringComparison.OrdinalIgnoreCase) ? "C:" : null;
        }

        public IReadOnlyList<(string Path, bool IsFolder)>? Entries(string folder)
        {
            if (Unlistable.Contains(folder)) return null;
            return Listed.TryGetValue(folder, out var entries) ? entries : [];
        }

        /// <summary>Puts a file or folder inside <paramref name="folder"/>, with its descriptor.</summary>
        public void Put(string folder, string path, bool isFolder, string sddl)
        {
            if (!Listed.TryGetValue(folder, out var entries)) Listed[folder] = entries = [];
            entries.Add((path, isFolder));
            Sddl[path] = sddl;
        }
    }

    // The folder above a path, in the drive-letter form the tests use.
    private static string? Parent(string path)
    {
        var trimmed = path.TrimEnd('\\');
        var at = trimmed.LastIndexOf('\\');
        if (at < 0) return null;
        return at == 2 && trimmed[1] == ':' ? trimmed.Substring(0, 3) : trimmed.Substring(0, at);
    }

    // The exe present with its folder and every folder above it good, and the exe the one thing its folder holds.
    private static FakeReader Layout(string exe)
    {
        var reader = new FakeReader();
        reader.Files.Add(exe);
        var folder = Parent(exe)!;
        reader.Put(folder, exe, false, Good);
        for (var path = folder; path is not null; path = Parent(path)) reader.Sddl[path] = Good;
        return reader;
    }

    // The exe present, and a good descriptor for it, its folder, Program Files and C:\.
    private static FakeReader GoodInstall() => Layout(Exe);

    // ---- OnlyAdministratorsCanChange ----

    private static string ProgramFilesFolder =>
        $"O:{TI}D:PAI(A;;FA;;;{TI})(A;CIIO;FA;;;{TI})(A;;0x1301bf;;;SY)(A;OICIIO;GA;;;SY)"
        + $"(A;;0x1301bf;;;BA)(A;OICIIO;GA;;;BA)(A;;0x1200a9;;;BU)(A;OICIIO;GXGR;;;BU)"
        + $"(A;;0x1200a9;;;{AllApplicationPackages})(A;OICIIO;GXGR;;;{AllApplicationPackages})(A;OICIIO;GA;;;CO)";

    [Fact]
    public void Program_Files_own_folder_shape_is_only_administrators_as_an_ancestor()
    {
        Assert.True(ForAncestor(ProgramFilesFolder));
    }

    [Fact]
    public void Program_Files_own_folder_shape_is_only_administrators_as_the_exe_folder()
    {
        Assert.True(ForExeFolder(ProgramFilesFolder));
    }

    [Fact]
    public void An_installed_file_under_Program_Files_with_inherited_entries_is_only_administrators_as_a_file()
    {
        const string file = "O:BAD:AI(A;ID;FA;;;SY)(A;ID;FA;;;BA)(A;ID;0x1200a9;;;BU)(A;ID;0x1200a9;;;S-1-15-2-1)";
        Assert.True(ForFile(file));
    }

    private const string MadeUnderRoot = "O:BAD:AI(A;ID;0x1301bf;;;AU)(A;ID;FA;;;SY)(A;ID;FA;;;BA)";

    [Fact]
    public void A_folder_inheriting_Authenticated_Users_Modify_is_not_only_administrators_as_the_exe_folder()
    {
        Assert.False(ForExeFolder(MadeUnderRoot));
    }

    [Fact]
    public void A_file_inheriting_Authenticated_Users_Modify_is_not_only_administrators_as_a_file()
    {
        Assert.False(ForFile(MadeUnderRoot));
    }

    [Fact]
    public void A_folder_inheriting_Authenticated_Users_Modify_is_not_only_administrators_as_an_ancestor_because_Modify_includes_Delete()
    {
        Assert.False(ForAncestor(MadeUnderRoot));
    }

    private const string RootShape =
        "O:SYD:PAI(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x4;;;AU)(A;OICIIO;0x1301bf;;;AU)(A;OICI;0x1200a9;;;BU)";

    [Fact]
    public void The_root_of_C_with_append_only_for_Authenticated_Users_on_itself_is_not_only_administrators_as_an_ancestor_because_a_subfolder_may_be_added()
    {
        Assert.False(ForAncestor(RootShape));
    }

    [Fact]
    public void The_root_of_C_with_append_only_for_Authenticated_Users_on_itself_is_only_administrators_above_one_of_Windows_own_folders()
    {
        Assert.True(ForAboveOwn(RootShape));
    }

    [Fact]
    public void The_root_of_C_with_append_only_for_Authenticated_Users_on_itself_is_not_only_administrators_as_the_exe_folder()
    {
        Assert.False(ForExeFolder(RootShape));
    }

    [Fact]
    public void A_root_owned_by_TrustedInstaller_with_the_same_entries_gives_the_same_answers()
    {
        var sddl = RootShape.Replace("O:SY", "O:" + TI);
        Assert.False(ForAncestor(sddl));
        Assert.True(ForAboveOwn(sddl));
        Assert.False(ForExeFolder(sddl));
    }

    private const string AdminsOnly = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)";

    [Fact]
    public void Add_Subdirectory_for_Authenticated_Users_alone_is_not_only_administrators_as_an_ancestor_and_is_above_Windows_own_folders()
    {
        const string sddl = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x4;;;AU)";
        Assert.False(ForAncestor(sddl));
        Assert.True(ForAboveOwn(sddl));
    }

    [Fact]
    public void Add_File_for_a_user_alone_is_not_only_administrators_as_an_ancestor_and_is_above_Windows_own_folders()
    {
        var sddl = $"{AdminsOnly}(A;;0x2;;;{SomeUser})";
        Assert.False(ForAncestor(sddl));
        Assert.True(ForAboveOwn(sddl));
    }

    [Fact]
    public void Delete_Child_for_a_user_is_not_only_administrators_as_an_ancestor_or_above_Windows_own_folders()
    {
        var sddl = $"{AdminsOnly}(A;;0x40;;;{SomeUser})";
        Assert.False(ForAncestor(sddl));
        Assert.False(ForAboveOwn(sddl));
    }

    [Fact]
    public void A_user_owner_with_only_administrator_entries_is_not_only_administrators_for_any_role()
    {
        var sddl = $"O:{SomeUser}D:(A;;FA;;;SY)(A;;FA;;;BA)";
        Assert.False(ForFile(sddl));
        Assert.False(ForExeFolder(sddl));
        Assert.False(ForAncestor(sddl));
    }

    [Fact]
    public void A_user_owner_whose_Owner_Rights_entry_grants_read_and_execute_only_is_only_administrators_for_every_role()
    {
        var sddl = $"O:{SomeUser}D:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200a9;;;{OwnerRights})";
        Assert.True(ForFile(sddl));
        Assert.True(ForExeFolder(sddl));
        Assert.True(ForAncestor(sddl));
    }

    [Fact]
    public void A_user_owner_whose_Owner_Rights_entry_grants_Write_DAC_is_not_only_administrators_for_any_role()
    {
        var sddl = $"O:{SomeUser}D:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x40000;;;{OwnerRights})";
        Assert.False(ForFile(sddl));
        Assert.False(ForExeFolder(sddl));
        Assert.False(ForAncestor(sddl));
    }

    [Fact]
    public void A_deny_for_Everyone_does_not_protect_an_Authenticated_Users_Modify_allow()
    {
        const string sddl = "O:BAD:(D;;FA;;;WD)(A;;0x1301bf;;;AU)(A;;FA;;;SY)(A;;FA;;;BA)";
        Assert.False(ForFile(sddl));
        Assert.False(ForExeFolder(sddl));
        Assert.False(ForAncestor(sddl));
    }

    [Fact]
    public void A_deny_for_a_user_added_to_an_otherwise_good_descriptor_still_passes()
    {
        var sddl = $"O:BAD:(D;;FA;;;{SomeUser})(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200a9;;;BU)";
        Assert.True(ForFile(sddl));
        Assert.True(ForExeFolder(sddl));
        Assert.True(ForAncestor(sddl));
    }

    // SDDL's NO_ACCESS_CONTROL is not parsed everywhere, so the descriptor is built from its parts.
    private static RawSecurityDescriptor WithNullList() =>
        new(ControlFlags.None, new SecurityIdentifier("BA"), null, null, null);

    [Fact]
    public void A_missing_list_of_entries_is_not_only_administrators_for_any_role()
    {
        Assert.Null(WithNullList().DiscretionaryAcl);
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(WithNullList(), PutBackTaskTarget.Role.File));
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(WithNullList(), PutBackTaskTarget.Role.ExeFolder));
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(WithNullList(), PutBackTaskTarget.Role.Ancestor));
    }

    [Fact]
    public void A_null_descriptor_is_not_only_administrators_for_any_role()
    {
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(null, PutBackTaskTarget.Role.File));
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(null, PutBackTaskTarget.Role.ExeFolder));
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(null, PutBackTaskTarget.Role.Ancestor));
    }

    [Fact]
    public void An_object_entry_on_an_otherwise_good_descriptor_is_not_only_administrators()
    {
        const string sddl = Good + "(OA;;CR;00299570-246d-11d0-a768-00aa006e0529;;BU)";
        Assert.False(ForFile(sddl));
        Assert.False(ForExeFolder(sddl));
        Assert.False(ForAncestor(sddl));
    }

    [Fact]
    public void A_callback_entry_on_an_otherwise_good_descriptor_is_not_only_administrators()
    {
        // SDDL's callback entries are not parsed everywhere, so the entry is added to the list directly.
        RawSecurityDescriptor WithCallback()
        {
            var descriptor = Of(Good);
            descriptor.DiscretionaryAcl!.InsertAce(0, new CommonAce(
                AceFlags.None, AceQualifier.AccessAllowed, 0x1, new SecurityIdentifier("BU"), true, new byte[4]));
            Assert.Equal(AceType.AccessAllowedCallback, descriptor.DiscretionaryAcl[0].AceType);
            return descriptor;
        }

        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(WithCallback(), PutBackTaskTarget.Role.File));
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(WithCallback(), PutBackTaskTarget.Role.ExeFolder));
        Assert.False(PutBackTaskTarget.OnlyAdministratorsCanChange(WithCallback(), PutBackTaskTarget.Role.Ancestor));
    }

    [Fact]
    public void An_ancestor_granting_a_user_only_Delete_Child_is_not_only_administrators_as_an_ancestor()
    {
        Assert.False(ForAncestor($"O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x40;;;{SomeUser})"));
    }

    [Fact]
    public void An_ancestor_granting_a_user_only_Write_Attributes_is_only_administrators_as_an_ancestor()
    {
        Assert.True(ForAncestor($"O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x100;;;{SomeUser})"));
    }

    [Fact]
    public void An_exe_folder_granting_a_user_only_Write_Attributes_is_not_only_administrators_as_the_exe_folder()
    {
        Assert.False(ForExeFolder($"O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x100;;;{SomeUser})"));
    }

    [Fact]
    public void Generic_write_for_Users_on_a_file_is_not_only_administrators()
    {
        Assert.False(ForFile("O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;GW;;;BU)"));
    }

    [Fact]
    public void Generic_read_and_execute_for_Users_on_a_file_is_only_administrators()
    {
        Assert.True(ForFile("O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;GRGX;;;BU)"));
    }

    [Fact]
    public void An_inherit_only_entry_for_Users_granting_Full_Control_is_not_read()
    {
        Assert.True(ForExeFolder("O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;OICIIO;FA;;;BU)"));
    }

    // ---- Judge ----

    private const string BadFile = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;BU)";

    [Fact]
    public void Judge_answers_None_for_an_exe_under_Program_Files_whose_every_descriptor_is_good()
    {
        var reader = GoodInstall();
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_NoCommandLine_where_the_exe_is_not_there()
    {
        var reader = GoodInstall();
        reader.Files.Clear();
        Assert.Equal(PutBackTaskTargetRefusal.NoCommandLine, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_NotOnWindowsVolume_for_an_exe_on_D()
    {
        const string exe = @"D:\Tools\installerclean-cli.exe";
        var reader = GoodInstall();
        reader.Files.Add(exe);
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, Judge(exe, reader));
    }

    [Fact]
    public void Judge_answers_NotOnWindowsVolume_for_an_exe_on_a_share()
    {
        const string exe = @"\\server\share\installerclean-cli.exe";
        var reader = GoodInstall();
        reader.Files.Add(exe);
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, Judge(exe, reader));
    }

    [Fact]
    public void Judge_answers_NotOnWindowsVolume_where_a_volume_mounted_in_a_folder_holds_the_exe_though_its_path_starts_with_C()
    {
        var reader = GoodInstall();
        reader.Volumes[Exe] = @"C:\Program Files\InstallerClean";
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_NotOnWindowsVolume_where_the_exes_volume_is_C_Tools_and_the_Windows_folders_is_C()
    {
        const string exe = @"C:\Tools\IC\installerclean-cli.exe";
        var reader = Layout(exe);
        reader.Volumes[exe] = @"C:\Tools";
        reader.Volumes[Windows] = "C:";
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, Judge(exe, reader));
    }

    [Fact]
    public void Judge_answers_NotOnWindowsVolume_where_the_exes_volume_does_not_read()
    {
        var reader = GoodInstall();
        reader.Volumes[Exe] = null;
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_NotOnWindowsVolume_where_the_Windows_folders_volume_does_not_read()
    {
        var reader = GoodInstall();
        reader.Volumes[Windows] = null;
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_a_config_beside_the_exe_is_writable_by_Users()
    {
        var reader = GoodInstall();
        reader.Files.Add(Exe + ".config");
        reader.Put(ExeFolder, Exe + ".config", false, BadFile);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
        Assert.Contains(Exe + ".config", reader.Asked);
    }

    [Fact]
    public void Judge_answers_None_where_a_config_beside_the_exe_is_administrators_only()
    {
        var reader = GoodInstall();
        reader.Files.Add(Exe + ".config");
        reader.Put(ExeFolder, Exe + ".config", false, Good);
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(Exe, reader));
        Assert.Contains(Exe + ".config", reader.Asked);
    }

    [Fact]
    public void Judge_does_not_ask_for_a_config_that_is_not_there()
    {
        var reader = GoodInstall();
        Judge(Exe, reader);
        Assert.DoesNotContain(reader.Asked, asked => asked.EndsWith(".config", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_a_folder_two_levels_up_is_writable_by_Authenticated_Users()
    {
        var reader = GoodInstall();
        reader.Sddl[ProgramFiles] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;AU)";
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_the_exe_folder_is_writable_by_Users()
    {
        var reader = GoodInstall();
        reader.Sddl[ExeFolder] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;BU)";
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void Judge_answers_ExeWritable_where_the_descriptor_of_one_path_does_not_read(int which)
    {
        var path = new[] { Exe, ExeFolder, ProgramFiles, Root }[which];
        var reader = GoodInstall();
        reader.Sddl.Remove(path);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_asks_for_the_exe_folder_the_exe_and_every_folder_up_to_and_including_C_root()
    {
        var reader = GoodInstall();
        Judge(Exe, reader);
        Assert.Equal([ExeFolder, Exe, ProgramFiles, Root], reader.Asked);
    }

    [Fact]
    public void Judge_asks_for_every_folder_of_a_deeper_path()
    {
        const string deep = @"C:\Tools\a\b\installerclean-cli.exe";
        var reader = Layout(deep);
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(deep, reader));
        Assert.Equal([@"C:\Tools\a\b", deep, @"C:\Tools\a", @"C:\Tools", Root], reader.Asked);
    }

    // The setup puts the command line under Program Files, which is one of the Windows system folders.
    [Fact]
    public void Judge_answers_None_for_the_setups_path_where_the_root_of_C_lets_Authenticated_Users_add_a_subfolder()
    {
        var reader = GoodInstall();
        reader.Sddl[Root] = RootShape;
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(@"C:\Program Files\InstallerClean\installerclean-cli.exe", reader));
    }

    [Fact]
    public void Judge_answers_None_for_a_Program_Files_x86_path_where_the_root_of_C_lets_Authenticated_Users_add_a_subfolder()
    {
        const string exe = @"C:\Program Files (x86)\InstallerClean\installerclean-cli.exe";
        var reader = Layout(exe);
        reader.Sddl[Root] = RootShape;
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_for_a_copy_in_C_Tools_where_the_root_of_C_lets_Authenticated_Users_add_a_subfolder()
    {
        // C:\Tools is not one of the Windows system folders: it could go and be made again by a user.
        const string exe = @"C:\Tools\IC\installerclean-cli.exe";
        var reader = Layout(exe);
        reader.Sddl[Root] = RootShape;
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_for_the_update_staging_shape_where_C_ProgramData_lets_Users_add_a_subfolder()
    {
        var exe = @"C:\ProgramData\InstallerClean-update-" + Guid.NewGuid().ToString("N") + @"\installerclean-cli.exe";
        var reader = Layout(exe);
        reader.Sddl[@"C:\ProgramData"] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x4;;;BU)";
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(exe, reader));
    }

    // ---- Judge: everything inside the exe's folder ----

    [Fact]
    public void Judge_answers_ExeWritable_where_a_DLL_beside_the_exe_is_writable_by_Users()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\helper.dll", false, BadFile);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_a_subfolder_of_the_exe_folder_is_writable_by_Users()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\de", true, BadFile);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_a_file_inside_an_administrators_only_subfolder_is_writable_by_Users()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        reader.Put(ExeFolder + @"\de", ExeFolder + @"\de\InstallerClean.resources.dll", false, BadFile);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_a_subfolder_of_the_exe_folder_will_not_list()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        reader.Unlistable.Add(ExeFolder + @"\de");
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    [Fact]
    public void Judge_answers_ExeWritable_where_the_exe_folder_itself_will_not_list()
    {
        var reader = GoodInstall();
        reader.Unlistable.Add(ExeFolder);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, reader));
    }

    // A chain of administrators-only folders, each inside the last, the first inside the exe's folder.
    private static FakeReader Nested(int count)
    {
        var reader = GoodInstall();
        var folder = ExeFolder;
        for (var i = 1; i <= count; i++)
        {
            var next = folder + @"\n" + i;
            reader.Put(folder, next, true, Good);
            folder = next;
        }
        return reader;
    }

    [Fact]
    public void Judge_answers_ExeWritable_for_a_chain_of_ten_nested_administrators_only_folders()
    {
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, Judge(Exe, Nested(10)));
    }

    [Fact]
    public void Judge_answers_None_for_a_chain_of_eight_nested_administrators_only_folders()
    {
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(Exe, Nested(8)));
    }

    [Fact]
    public void Judge_answers_None_for_a_folder_of_the_exe_its_config_two_text_files_and_one_administrators_only_subfolder()
    {
        var reader = GoodInstall();
        reader.Files.Add(Exe + ".config");
        reader.Put(ExeFolder, Exe + ".config", false, Good);
        reader.Put(ExeFolder, ExeFolder + @"\LICENSE.txt", false, Good);
        reader.Put(ExeFolder, ExeFolder + @"\README.txt", false, Good);
        reader.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        Assert.Equal(PutBackTaskTargetRefusal.None, Judge(Exe, reader));
    }

    // ---- Of: the volume it judges against ----

    private const string PowerShellExe = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";

    // Each path resolves to itself, and the paths asked are kept.
    private static PutBackTaskTarget.Target OfPowerShellAt(
        string exe, string windowsFolder, FakeReader reader, List<string> asked, Func<string, string?>? resolveTo = null) =>
        PutBackTaskTarget.Of(
            exe, windowsFolder,
            (string path, out string resolved) =>
            {
                asked.Add(path);
                resolved = resolveTo?.Invoke(path) ?? path;
                return resolved.Length > 0;
            },
            OwnFolders, reader, NoPowerShellLoads.Instance);

    [Fact]
    public void Of_answers_None_for_an_exe_on_the_Windows_folders_volume()
    {
        var reader = Layout(PowerShellExe);
        var asked = new List<string>();

        var target = OfPowerShellAt(PowerShellExe, Windows, reader, asked);

        Assert.Equal(PutBackTaskTargetRefusal.None, target.Refusal);
        Assert.Equal(PowerShellExe, target.CommandLine);
        Assert.Equal([PowerShellExe, Windows], asked);
    }

    [Fact]
    public void Of_names_the_exe_where_it_does_not_resolve()
    {
        var reader = Layout(PowerShellExe);

        var target = OfPowerShellAt(
            PowerShellExe, Windows, reader, [],
            path => string.Equals(path, PowerShellExe, StringComparison.OrdinalIgnoreCase) ? "" : null);

        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, target.Refusal);
        Assert.Contains(PowerShellExe, target.Because);
        Assert.Contains("does not resolve", target.Because);
    }

    [Fact]
    public void Of_still_refuses_an_exe_that_resolves_to_another_volume_than_the_Windows_folder()
    {
        var reader = Layout(PowerShellExe);
        reader.Files.Add(@"D:\Tools\powershell.exe");
        var asked = new List<string>();

        var target = OfPowerShellAt(
            PowerShellExe, Windows, reader, asked,
            path => string.Equals(path, PowerShellExe, StringComparison.OrdinalIgnoreCase) ? @"D:\Tools\powershell.exe" : null);

        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, target.Refusal);
        Assert.Null(target.CommandLine);
    }

    [Fact]
    public void Of_names_the_Windows_folder_where_it_does_not_resolve()
    {
        var reader = Layout(PowerShellExe);

        var target = OfPowerShellAt(
            PowerShellExe, Windows, reader, [],
            path => string.Equals(path, Windows, StringComparison.OrdinalIgnoreCase) ? "" : null);

        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, target.Refusal);
        Assert.Contains("Windows folder", target.Because);
        Assert.Contains(Windows, target.Because);
    }

    [Fact]
    public void Of_answers_NoCommandLine_where_the_exe_is_not_there()
    {
        var target = OfPowerShellAt(PowerShellExe, Windows, new FakeReader(), []);

        Assert.Equal(PutBackTaskTargetRefusal.NoCommandLine, target.Refusal);
    }

    // ---- Judge: the file or folder a refusal names ----

    private static (PutBackTaskTargetRefusal Refusal, string Because) JudgeBecause(string exe, ISecurityReader reader)
    {
        var verdict = PutBackTaskTarget.Judge(exe, Windows, OwnFolders, reader, NoPowerShellLoads.Instance);
        return (verdict.Refusal, verdict.Because);
    }

    private const string UsersSid = "S-1-5-32-545";
    private const string AuthenticatedUsersSid = "S-1-5-11";

    // Judge's answer with a path in quotes, as the answer names it.
    private static string Named(string path) => "'" + path + "'";

    [Fact]
    public void Judge_names_no_file_or_folder_where_the_answer_is_None()
    {
        var (refusal, because) = JudgeBecause(Exe, GoodInstall());
        Assert.Equal(PutBackTaskTargetRefusal.None, refusal);
        Assert.Equal(string.Empty, because);
    }

    [Fact]
    public void Judge_names_no_file_or_folder_where_the_answer_is_None_for_a_folder_holding_good_files_and_a_subfolder()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\LICENSE.txt", false, Good);
        reader.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.None, refusal);
        Assert.Equal(string.Empty, because);
    }

    [Fact]
    public void Judge_names_the_exe_as_not_there_where_it_is_not_there()
    {
        var reader = GoodInstall();
        reader.Files.Clear();
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.NoCommandLine, refusal);
        Assert.Contains(Named(Exe), because, StringComparison.Ordinal);
        Assert.Contains("is not there", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_the_drive_letter_differs_where_the_exe_is_on_D()
    {
        const string exe = @"D:\Tools\installerclean-cli.exe";
        var reader = GoodInstall();
        reader.Files.Add(exe);
        var (refusal, because) = JudgeBecause(exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, refusal);
        Assert.Contains(Named(exe), because, StringComparison.Ordinal);
        Assert.Contains(Named(Windows), because, StringComparison.Ordinal);
        Assert.Contains("drive letter", because, StringComparison.Ordinal);
        Assert.DoesNotContain("would not read", because, StringComparison.Ordinal);
        Assert.DoesNotContain("is on the volume", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_the_exes_volume_would_not_read_where_it_does_not_read()
    {
        var reader = GoodInstall();
        reader.Volumes[Exe] = null;
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, refusal);
        Assert.Contains("the volume of " + Named(Exe) + " would not read", because, StringComparison.Ordinal);
        Assert.DoesNotContain(Named(Windows), because, StringComparison.Ordinal);
        Assert.DoesNotContain("drive letter", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_the_Windows_folders_volume_would_not_read_where_it_does_not_read()
    {
        var reader = GoodInstall();
        reader.Volumes[Windows] = null;
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, refusal);
        Assert.Contains("the volume of " + Named(Windows) + " would not read", because, StringComparison.Ordinal);
        Assert.DoesNotContain("the volume of " + Named(Exe), because, StringComparison.Ordinal);
        Assert.DoesNotContain("drive letter", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_both_volumes_where_the_exe_is_on_another_volume_of_the_same_drive_letter()
    {
        var reader = GoodInstall();
        reader.Volumes[Exe] = @"C:\Program Files\InstallerClean";
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, refusal);
        Assert.Contains("is on the volume " + Named(@"C:\Program Files\InstallerClean") + ", not on " + Named("C:"), because, StringComparison.Ordinal);
        Assert.DoesNotContain("would not read", because, StringComparison.Ordinal);
        Assert.DoesNotContain("drive letter", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_exe_folder_and_the_grantee_where_Users_can_change_it()
    {
        var reader = GoodInstall();
        reader.Sddl[ExeFolder] = BadFile;
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("its folder " + Named(ExeFolder) + " lets " + UsersSid + " change it", because, StringComparison.Ordinal);
        Assert.DoesNotContain("would not", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_exe_folder_and_says_its_permissions_would_not_read_where_they_do_not_read()
    {
        var reader = GoodInstall();
        reader.Sddl.Remove(ExeFolder);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("its folder " + Named(ExeFolder) + " has permissions that would not read", because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_owner_where_the_exe_folders_owner_is_not_trusted()
    {
        var reader = GoodInstall();
        reader.Sddl[ExeFolder] = $"O:{SomeUser}D:(A;;FA;;;SY)(A;;FA;;;BA)";
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("its folder " + Named(ExeFolder) + " is owned by " + SomeUser + ", who can change its permissions", because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_a_file_beside_the_exe_and_the_grantee_where_Users_can_change_it()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\helper.dll", false, BadFile);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains(Named(ExeFolder + @"\helper.dll") + " in its folder lets " + UsersSid + " change it", because, StringComparison.Ordinal);
        Assert.DoesNotContain("its folder " + Named(ExeFolder), because, StringComparison.Ordinal);
        Assert.DoesNotContain("would not list", because, StringComparison.Ordinal);
        Assert.DoesNotContain("nested too deep", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_config_beside_the_exe_where_Users_can_change_it()
    {
        var reader = GoodInstall();
        reader.Files.Add(Exe + ".config");
        reader.Put(ExeFolder, Exe + ".config", false, BadFile);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains(Named(Exe + ".config") + " in its folder lets " + UsersSid, because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_a_file_whose_owner_is_not_trusted()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\helper.dll", false, $"O:{SomeUser}D:(A;;FA;;;SY)(A;;FA;;;BA)");
        var (_, because) = JudgeBecause(Exe, reader);
        Assert.Contains(Named(ExeFolder + @"\helper.dll") + " in its folder is owned by " + SomeUser, because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_a_file_inside_an_administrators_only_subfolder_and_not_the_subfolder_where_Users_can_change_the_file()
    {
        var reader = GoodInstall();
        const string file = ExeFolder + @"\de\InstallerClean.resources.dll";
        reader.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        reader.Put(ExeFolder + @"\de", file, false, BadFile);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains(Named(file) + " in its folder lets " + UsersSid + " change it", because, StringComparison.Ordinal);
        Assert.DoesNotContain(Named(ExeFolder + @"\de"), because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_a_subfolder_of_the_exe_folder_and_the_grantee_where_Users_can_change_it()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\de", true, BadFile);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains(Named(ExeFolder + @"\de") + " in its folder lets " + UsersSid + " change it", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_a_subfolder_would_not_list_and_names_no_grantee_or_depth()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        reader.Unlistable.Add(ExeFolder + @"\de");
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains(Named(ExeFolder + @"\de") + " in its folder would not list", because, StringComparison.Ordinal);
        Assert.DoesNotContain("nested too deep", because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_the_exe_folder_would_not_list_where_it_will_not_list()
    {
        var reader = GoodInstall();
        reader.Unlistable.Add(ExeFolder);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("its folder " + Named(ExeFolder) + " would not list", because, StringComparison.Ordinal);
        Assert.DoesNotContain(" in its folder", because, StringComparison.Ordinal);
        Assert.DoesNotContain("nested too deep", because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_the_first_folder_nested_too_deep_is_nested_too_deep_to_read_in_a_chain_of_ten()
    {
        var folder = ExeFolder;
        for (var i = 1; i <= 9; i++) folder += @"\n" + i;
        var (refusal, because) = JudgeBecause(Exe, Nested(10));
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains(Named(folder) + " in its folder is nested too deep to read", because, StringComparison.Ordinal);
        Assert.DoesNotContain("would not list", because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_first_of_two_files_Users_can_change_in_the_order_the_folder_lists_them()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, ExeFolder + @"\a.dll", false, BadFile);
        reader.Put(ExeFolder, ExeFolder + @"\b.dll", false, BadFile);
        var (_, because) = JudgeBecause(Exe, reader);
        Assert.Contains(Named(ExeFolder + @"\a.dll"), because, StringComparison.Ordinal);
        Assert.DoesNotContain(Named(ExeFolder + @"\b.dll"), because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_an_ordinary_folder_above_the_exe_and_the_grantee_who_could_change_what_is_in_it_or_add_to_it()
    {
        var reader = GoodInstall();
        reader.Sddl[ProgramFiles] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;AU)";
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("the folder " + Named(ProgramFiles) + " above it lets " + AuthenticatedUsersSid + " change what is in it or add to it", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_an_ordinary_folder_above_the_exe_where_a_user_could_only_add_a_subfolder_to_it()
    {
        const string exe = @"C:\Tools\IC\installerclean-cli.exe";
        var reader = Layout(exe);
        reader.Sddl[Root] = RootShape;
        var (refusal, because) = JudgeBecause(exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("the folder " + Named(Root) + " above it lets " + AuthenticatedUsersSid + " change what is in it or add to it", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_folder_above_a_Windows_own_folder_and_the_grantee_who_could_delete_a_child_and_does_not_say_add()
    {
        var reader = GoodInstall();
        reader.Sddl[Root] = $"{AdminsOnly}(A;;0x40;;;{SomeUser})";
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("the folder " + Named(Root) + " above it lets " + SomeUser + " change what is in it", because, StringComparison.Ordinal);
        Assert.DoesNotContain("add to it", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_says_the_permissions_of_a_folder_above_the_exe_would_not_read_where_they_do_not_read()
    {
        var reader = GoodInstall();
        reader.Sddl.Remove(ProgramFiles);
        var (refusal, because) = JudgeBecause(Exe, reader);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, refusal);
        Assert.Contains("the folder " + Named(ProgramFiles) + " above it has permissions that would not read", because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    [Fact]
    public void Judge_names_the_owner_where_a_folder_above_the_exe_is_owned_by_someone_not_trusted()
    {
        var reader = GoodInstall();
        reader.Sddl[ProgramFiles] = $"O:{SomeUser}D:(A;;FA;;;SY)(A;;FA;;;BA)";
        var (_, because) = JudgeBecause(Exe, reader);
        Assert.Contains("the folder " + Named(ProgramFiles) + " above it is owned by " + SomeUser, because, StringComparison.Ordinal);
        Assert.DoesNotContain("lets ", because, StringComparison.Ordinal);
    }

    // ---- SameLocalVolume ----

    [Fact]
    public void SameLocalVolume_is_true_for_the_same_drive_in_either_case()
    {
        Assert.True(PutBackTaskTarget.SameLocalVolume(@"c:\", @"C:\"));
        Assert.True(PutBackTaskTarget.SameLocalVolume(@"c:\Tools\x.exe", @"C:\Windows"));
    }

    [Fact]
    public void SameLocalVolume_is_false_for_another_drive()
    {
        Assert.False(PutBackTaskTarget.SameLocalVolume(@"D:\", @"C:\"));
    }

    [Fact]
    public void SameLocalVolume_is_false_for_a_share()
    {
        Assert.False(PutBackTaskTarget.SameLocalVolume(@"\\server\share\x.exe", @"C:\Windows"));
        Assert.False(PutBackTaskTarget.SameLocalVolume(@"C:\x.exe", @"\\server\share"));
    }

    [Fact]
    public void SameLocalVolume_is_false_for_a_relative_path()
    {
        Assert.False(PutBackTaskTarget.SameLocalVolume(@"Tools\x.exe", @"C:\Windows"));
        Assert.False(PutBackTaskTarget.SameLocalVolume(@"C:x.exe", @"C:\Windows"));
    }

    // ---- Judge: the classes a refusal reports ----

    private static PutBackTaskRefusal WhyOf(string exe, ISecurityReader reader) =>
        PutBackTaskTarget.Judge(exe, Windows, OwnFolders, reader, NoPowerShellLoads.Instance).Why;

    private const string UsersCanChange = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;BU)";
    private const string OwnedBySomeUser = "O:" + SomeUser + "D:(A;;FA;;;SY)(A;;FA;;;BA)";

    [Fact]
    public void A_passing_judgement_and_a_refusal_that_is_not_about_permissions_report_no_class()
    {
        Assert.Equal(default, WhyOf(Exe, GoodInstall()));
        Assert.Equal(default, WhyOf(Exe, new FakeReader()));
    }

    [Fact]
    public void A_grant_on_the_exe_is_reported_at_the_exe_for_users()
    {
        var reader = GoodInstall();
        reader.Sddl[Exe] = UsersCanChange;

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.Exe, PutBackTaskRefusedWhy.Grant, PutBackTaskRefusedFor.Users),
            WhyOf(Exe, reader));
    }

    [Fact]
    public void A_grant_on_the_config_is_reported_at_the_config()
    {
        var reader = GoodInstall();
        reader.Put(ExeFolder, Exe + ".config", false, UsersCanChange);

        Assert.Equal(PutBackTaskRefusedAt.ExeConfig, WhyOf(Exe, reader).At);
    }

    [Fact]
    public void A_grant_on_the_exe_folder_is_reported_at_the_exe_folder()
    {
        var reader = GoodInstall();
        reader.Sddl[ExeFolder] = UsersCanChange;

        Assert.Equal(PutBackTaskRefusedAt.ExeFolder, WhyOf(Exe, reader).At);
    }

    [Fact]
    public void A_file_and_a_folder_below_the_exe_folder_are_reported_as_inside_a_file_and_inside_a_folder()
    {
        var withFile = GoodInstall();
        withFile.Put(ExeFolder, ExeFolder + @"\helper.dll", false, UsersCanChange);
        var withFolder = GoodInstall();
        withFolder.Put(ExeFolder, ExeFolder + @"\de", true, UsersCanChange);

        Assert.Equal(PutBackTaskRefusedAt.InsideFile, WhyOf(Exe, withFile).At);
        Assert.Equal(PutBackTaskRefusedAt.InsideFolder, WhyOf(Exe, withFolder).At);
    }

    [Fact]
    public void A_folder_above_the_exe_folder_that_is_not_one_of_the_four_named_is_reported_as_unknown()
    {
        var reader = GoodInstall();
        reader.Sddl[ProgramFiles] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;BU)";

        Assert.Equal(PutBackTaskRefusedAt.Unknown, WhyOf(Exe, reader).At);
    }

    [Theory]
    [InlineData(@"C:\Windows\System32\WindowsPowerShell", PutBackTaskRefusedAt.AboveWindowsPowerShell)]
    [InlineData(@"C:\Windows\System32", PutBackTaskRefusedAt.AboveSystem32)]
    [InlineData(@"C:\Windows", PutBackTaskRefusedAt.AboveWindows)]
    [InlineData(@"C:\", PutBackTaskRefusedAt.AboveRoot)]
    public void A_refusal_on_each_folder_above_windows_powershell_is_named_by_it(string folder, PutBackTaskRefusedAt at)
    {
        const string PowerShell = @"C:\Windows\System32\WindowsPowerShell\v1.0\powershell.exe";
        var reader = Layout(PowerShell);
        // C:\ is only judged for what it lets others delete or rename, so the entry that fails there is a delete-child right.
        reader.Sddl[folder] = folder == @"C:\"
            ? "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301ff;;;BU)"
            : UsersCanChange;
        var windowsOwn = new[] { @"C:\Windows" };

        var verdict = PutBackTaskTarget.Judge(PowerShell, Windows, windowsOwn, reader, NoPowerShellLoads.Instance);

        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Equal(at, verdict.Why.At);
    }

    [Fact]
    public void An_owner_outside_the_three_is_reported_as_an_owner_for_an_account()
    {
        var reader = GoodInstall();
        reader.Sddl[Exe] = OwnedBySomeUser;

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.Exe, PutBackTaskRefusedWhy.Owner, PutBackTaskRefusedFor.Account),
            WhyOf(Exe, reader));
    }

    [Theory]
    [InlineData("S-1-5-32-545", PutBackTaskRefusedFor.Users)]
    [InlineData("S-1-5-11", PutBackTaskRefusedFor.AuthenticatedUsers)]
    [InlineData("S-1-1-0", PutBackTaskRefusedFor.Everyone)]
    [InlineData("S-1-5-4", PutBackTaskRefusedFor.Interactive)]
    [InlineData("S-1-3-0", PutBackTaskRefusedFor.CreatorOwner)]
    [InlineData("S-1-5-21-1-2-3-1001", PutBackTaskRefusedFor.Account)]
    [InlineData("S-1-5-21-1-2-3-513", PutBackTaskRefusedFor.Account)]
    [InlineData("S-1-5-80-1-2-3-4-5", PutBackTaskRefusedFor.Service)]
    [InlineData("S-1-15-2-1", PutBackTaskRefusedFor.AppPackage)]
    [InlineData("S-1-5-32-568", PutBackTaskRefusedFor.Other)]
    [InlineData("S-1-5-2", PutBackTaskRefusedFor.Other)]
    public void Each_kind_of_account_given_a_right_is_reported_as_its_class(string sid, PutBackTaskRefusedFor whose)
    {
        var reader = GoodInstall();
        reader.Sddl[Exe] = $"O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;FA;;;{sid})";

        var why = WhyOf(Exe, reader);

        Assert.Equal((PutBackTaskRefusedWhy.Grant, whose), (why.Why, why.For));
    }

    [Fact]
    public void An_entry_of_a_kind_not_read_is_reported_with_no_one_named()
    {
        var reader = GoodInstall();
        reader.Sddl[Exe] = "O:BAD:(A;;FA;;;SY)(OA;;FA;00000000-0000-0000-0000-000000000001;;BU)";

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.Exe, PutBackTaskRefusedWhy.EntryKind, PutBackTaskRefusedFor.None),
            WhyOf(Exe, reader));
    }

    [Fact]
    public void A_missing_list_of_permissions_is_reported_as_no_list_with_no_one_named()
    {
        var reader = GoodInstall();
        reader.Sddl[Exe] = "O:BA";

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.Exe, PutBackTaskRefusedWhy.NoList, PutBackTaskRefusedFor.None),
            WhyOf(Exe, reader));
    }

    [Fact]
    public void Permissions_that_would_not_read_are_reported_as_unreadable_with_no_one_named()
    {
        var reader = GoodInstall();
        reader.Sddl.Remove(Exe);

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.Exe, PutBackTaskRefusedWhy.Unreadable, PutBackTaskRefusedFor.None),
            WhyOf(Exe, reader));
    }

    [Fact]
    public void A_folder_that_would_not_list_is_reported_as_would_not_list_at_the_folder_it_is()
    {
        var atTheExeFolder = GoodInstall();
        atTheExeFolder.Unlistable.Add(ExeFolder);
        var below = GoodInstall();
        below.Put(ExeFolder, ExeFolder + @"\de", true, Good);
        below.Unlistable.Add(ExeFolder + @"\de");

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.ExeFolder, PutBackTaskRefusedWhy.WouldNotList, PutBackTaskRefusedFor.None),
            WhyOf(Exe, atTheExeFolder));
        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.InsideFolder, PutBackTaskRefusedWhy.WouldNotList, PutBackTaskRefusedFor.None),
            WhyOf(Exe, below));
    }

    [Fact]
    public void A_tree_nested_too_deep_is_reported_as_too_deep_at_the_folder_it_stopped_at()
    {
        var reader = GoodInstall();
        var folder = ExeFolder;
        for (var level = 1; level <= 10; level++)
        {
            var next = folder + @"\d" + level;
            reader.Put(folder, next, true, Good);
            folder = next;
        }

        var why = WhyOf(Exe, reader);

        Assert.Equal((PutBackTaskRefusedAt.InsideFolder, PutBackTaskRefusedWhy.TooDeep, PutBackTaskRefusedFor.None),
            (why.At, why.Why, why.For));
    }

    // ---- Judge: the account named in the crash-log text ----

    [Fact]
    public void A_grant_names_the_account_beside_its_SID_where_Windows_names_it()
    {
        var reader = GoodInstall();
        reader.Sddl[ExeFolder] = UsersCanChange;
        reader.Names[UsersSid] = @"BUILTIN\Users";

        var (_, because) = JudgeBecause(Exe, reader);

        Assert.Contains(@"lets BUILTIN\Users (S-1-5-32-545) change it", because, StringComparison.Ordinal);
    }

    [Fact]
    public void An_owner_names_the_account_beside_its_SID_where_Windows_names_it()
    {
        var reader = GoodInstall();
        reader.Sddl[ExeFolder] = OwnedBySomeUser;
        reader.Names[SomeUser] = @"PC\someone";

        var (_, because) = JudgeBecause(Exe, reader);

        Assert.Contains(@"is owned by PC\someone (S-1-5-21-1-2-3-1001), who can change its permissions", because, StringComparison.Ordinal);
    }

    [Fact]
    public void A_grant_and_an_owner_give_the_SID_alone_where_Windows_names_no_account()
    {
        var granted = GoodInstall();
        granted.Sddl[ExeFolder] = UsersCanChange;
        var owned = GoodInstall();
        owned.Sddl[ExeFolder] = OwnedBySomeUser;

        Assert.Contains("lets S-1-5-32-545 change it", JudgeBecause(Exe, granted).Because, StringComparison.Ordinal);
        Assert.Contains("is owned by S-1-5-21-1-2-3-1001, who", JudgeBecause(Exe, owned).Because, StringComparison.Ordinal);
    }

    [Fact]
    public void No_report_class_carries_a_name_or_a_SID()
    {
        var reader = GoodInstall();
        reader.Sddl[Exe] = OwnedBySomeUser;
        reader.Names[SomeUser] = @"PC\someone";

        var text = WhyOf(Exe, reader).ToString();

        Assert.DoesNotContain("someone", text, StringComparison.Ordinal);
        Assert.DoesNotContain("S-1-", text, StringComparison.Ordinal);
    }

    // ---- Judge: everything else the task's PowerShell loads ----

    private const string PowerShellFolder = @"C:\Windows\System32\WindowsPowerShell\v1.0";
    private const string System32 = @"C:\Windows\System32";
    private const string Runtime = @"C:\Windows\Microsoft.NET\Framework64\v4.0.30319";
    private const string DotNetGac = @"C:\Windows\Microsoft.NET\assembly\GAC_MSIL";
    private const string DotNetGac64 = @"C:\Windows\Microsoft.NET\assembly\GAC_64";
    private const string NativeImages = @"C:\Windows\assembly\NativeImages_v4.0.30319_64";
    private const string OldGac = @"C:\Windows\assembly\GAC_MSIL";
    private const string OldGac64 = @"C:\Windows\assembly\GAC_64";
    private const string ProgramData = @"C:\ProgramData";
    private const string AmsiFolder = @"C:\ProgramData\Microsoft\Windows Defender\Platform\4.18.1-0";
    private const string AmsiProvider = AmsiFolder + @"\MpOav.dll";
    private const string AmsiFolderBadlyHeld = @"C:\ProgramData\Vendor\Scanner";

    private static readonly string[] OwnFoldersWithProgramData =
        [@"C:\Windows", @"C:\Program Files", @"C:\Program Files (x86)", @"C:\ProgramData\Microsoft"];

    private sealed class FakeLoads : IPowerShellLoads
    {
        public readonly List<LoadedTree> Roots = [];
        public readonly HashSet<string> Cultures = new(StringComparer.OrdinalIgnoreCase) { "en-US", "de-DE" };
        public List<string>? Providers = [];

        public IReadOnlyList<LoadedTree> Trees(string windowsFolder) => Roots;
        public bool IsCultureName(string folderName) => Cultures.Contains(folderName);
        public IReadOnlyList<string>? AmsiProviderFiles() => Providers;
    }

    private static FakeLoads StockLoads() => new()
    {
        Roots =
        {
            new(Runtime, PutBackTaskRefusedAt.DotNetRuntime, [Runtime + @"\Temporary ASP.NET Files"]),
            new(DotNetGac, PutBackTaskRefusedAt.Gac, []),
            new(DotNetGac64, PutBackTaskRefusedAt.Gac, []),
            new(NativeImages, PutBackTaskRefusedAt.NativeImages, []),
            new(OldGac, PutBackTaskRefusedAt.Gac, []),
            new(OldGac64, PutBackTaskRefusedAt.Gac, []),
        },
        Providers = [AmsiProvider],
    };

    // Windows PowerShell's own tree and everything the loads name, every descriptor good, every folder above good.
    private static FakeReader StockPc(FakeLoads loads)
    {
        var reader = Layout(PowerShellExe);
        reader.Sddl[PowerShellFolder] = Good;
        foreach (var tree in loads.Roots)
        {
            for (var path = tree.Root; path is not null; path = Parent(path)) reader.Sddl[path] = Good;
            reader.Put(tree.Root, tree.Root + @"\one.dll", false, Good);
            reader.Put(tree.Root, tree.Root + @"\sub", true, Good);
            reader.Put(tree.Root + @"\sub", tree.Root + @"\sub\two.dll", false, Good);
        }
        reader.Put(System32, System32 + @"\kernel32.dll", false, Good);
        reader.Put(System32, System32 + @"\en-US", true, Good);
        reader.Put(System32 + @"\en-US", System32 + @"\en-US\kernel32.dll.mui", false, Good);
        reader.Put(System32, System32 + @"\wbem", true, Good);
        foreach (var provider in loads.Providers ?? [])
        {
            for (var path = Parent(provider); path is not null; path = Parent(path)) reader.Sddl[path] = Good;
            reader.Put(Parent(provider)!, provider, false, Good);
        }
        // Every user may add to ProgramData and to the root, as they do on a stock PC.
        reader.Sddl[ProgramData] = "O:SYD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200ae;;;BU)";
        reader.Sddl[@"C:\"] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200ae;;;BU)";
        return reader;
    }

    private static PutBackTaskTarget.Verdict JudgeWith(FakeReader reader, FakeLoads loads) =>
        PutBackTaskTarget.Judge(PowerShellExe, Windows, OwnFoldersWithProgramData, reader, loads);

    [Fact]
    public void A_stock_PC_passes_with_every_tree_and_the_scanning_library_judged()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);

        var verdict = JudgeWith(reader, loads);

        Assert.Equal((PutBackTaskTargetRefusal.None, string.Empty), (verdict.Refusal, verdict.Because));
        Assert.Contains(Runtime + @"\one.dll", reader.Asked);
        Assert.Contains(DotNetGac64 + @"\sub\two.dll", reader.Asked);
        Assert.Contains(NativeImages + @"\one.dll", reader.Asked);
        Assert.Contains(OldGac + @"\sub", reader.Asked);
        Assert.Contains(System32 + @"\kernel32.dll", reader.Asked);
        Assert.Contains(System32 + @"\en-US\kernel32.dll.mui", reader.Asked);
        Assert.Contains(AmsiProvider, reader.Asked);
    }

    [Theory]
    [InlineData(Runtime, PutBackTaskRefusedAt.DotNetRuntime)]
    [InlineData(DotNetGac, PutBackTaskRefusedAt.Gac)]
    [InlineData(DotNetGac64, PutBackTaskRefusedAt.Gac)]
    [InlineData(NativeImages, PutBackTaskRefusedAt.NativeImages)]
    [InlineData(OldGac, PutBackTaskRefusedAt.Gac)]
    [InlineData(OldGac64, PutBackTaskRefusedAt.Gac)]
    public void A_file_Users_can_change_in_each_tree_is_refused_and_named_by_the_tree(string root, PutBackTaskRefusedAt at)
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Sddl[root + @"\sub\two.dll"] = UsersCanChange;

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Equal(new PutBackTaskRefusal(at, PutBackTaskRefusedWhy.Grant, PutBackTaskRefusedFor.Users), verdict.Why);
        Assert.Contains(root + @"\sub\two.dll", verdict.Because, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(Runtime)]
    [InlineData(DotNetGac)]
    [InlineData(NativeImages)]
    [InlineData(OldGac64)]
    public void A_folder_somebody_took_ownership_of_in_each_tree_is_refused_for_the_owner(string root)
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Sddl[root + @"\sub"] = OwnedBySomeUser;

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(PutBackTaskRefusedWhy.Owner, verdict.Why.Why);
        Assert.Equal(PutBackTaskRefusedFor.Account, verdict.Why.For);
    }

    [Theory]
    [InlineData(Runtime)]
    [InlineData(NativeImages)]
    public void The_root_of_a_tree_taken_over_is_refused(string root)
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Sddl[root] = OwnedBySomeUser;

        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, JudgeWith(reader, loads).Refusal);
    }

    [Fact]
    public void A_folder_above_a_tree_that_Users_can_add_to_is_refused_and_named_by_the_tree()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Sddl[@"C:\Windows\Microsoft.NET"] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1301bf;;;BU)";

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Contains(@"C:\Windows\Microsoft.NET", verdict.Because, StringComparison.Ordinal);
        Assert.Equal(PutBackTaskRefusedAt.DotNetRuntime, verdict.Why.At);
    }

    [Fact]
    public void The_pages_ASP_NET_compiles_are_passed_over_by_their_full_path_and_nothing_else_beside_them()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        var pages = Runtime + @"\Temporary ASP.NET Files";
        reader.Put(Runtime, pages, true, UsersCanChange);
        reader.Put(pages, pages + @"\root", true, UsersCanChange);
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(reader, loads).Refusal);

        // The same name in the GAC is not the runtime's folder, and a folder of another name beside it is judged.
        var beside = StockPc(loads);
        beside.Put(Runtime, Runtime + @"\Temporary ASP.NET Files 2", true, UsersCanChange);
        var inTheGac = StockPc(loads);
        inTheGac.Put(DotNetGac, DotNetGac + @"\Temporary ASP.NET Files", true, UsersCanChange);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, JudgeWith(beside, loads).Refusal);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, JudgeWith(inTheGac, loads).Refusal);
    }

    [Fact]
    public void A_file_whose_permissions_will_not_read_and_is_gone_when_looked_at_again_is_passed_over()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Put(NativeImages, NativeImages + @"\Temp", true, Good);
        reader.Sddl.Remove(NativeImages + @"\Temp");
        reader.Gone.Add(NativeImages + @"\Temp");

        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(reader, loads).Refusal);
    }

    [Fact]
    public void A_file_whose_permissions_will_not_read_and_is_still_there_is_refused_as_unreadable_at_its_tree()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Put(NativeImages, NativeImages + @"\Temp", true, Good);
        reader.Sddl.Remove(NativeImages + @"\Temp");

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.NativeImages, PutBackTaskRefusedWhy.Unreadable, PutBackTaskRefusedFor.None),
            verdict.Why);
    }

    [Fact]
    public void A_folder_that_will_not_list_is_refused_where_it_is_there_and_passed_over_where_it_has_gone()
    {
        var loads = StockLoads();
        var there = StockPc(loads);
        there.Unlistable.Add(DotNetGac + @"\sub");
        var gone = StockPc(loads);
        gone.Unlistable.Add(DotNetGac + @"\sub");
        gone.Gone.Add(DotNetGac + @"\sub");

        Assert.Equal(PutBackTaskRefusedWhy.WouldNotList, JudgeWith(there, loads).Why.Why);
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(gone, loads).Refusal);
    }

    [Fact]
    public void A_tree_that_is_not_on_the_PC_holds_nothing_to_load_and_its_folders_above_are_still_judged()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Resolved[OldGac64] = null;
        reader.Gone.Add(OldGac64);
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(reader, loads).Refusal);

        reader.Sddl[@"C:\Windows\assembly"] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200a6;;;BU)";
        var verdict = JudgeWith(reader, loads);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Contains(@"C:\Windows\assembly", verdict.Because, StringComparison.Ordinal);
    }

    [Fact]
    public void A_tree_that_will_not_resolve_and_is_not_gone_is_refused()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Resolved[Runtime] = null;

        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, JudgeWith(reader, loads).Refusal);
    }

    [Fact]
    public void A_tree_that_resolves_to_another_volume_is_refused()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Resolved[DotNetGac] = @"D:\elsewhere";
        reader.Volumes[@"D:\elsewhere"] = "D:";

        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, JudgeWith(reader, loads).Refusal);
    }

    [Fact]
    public void A_tree_that_is_a_link_is_refused_whatever_it_leads_to_since_the_links_own_permissions_are_not_read()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        const string target = @"C:\Windows\Elsewhere\gac";
        reader.Resolved[DotNetGac] = target;
        for (var path = target; path is not null; path = Parent(path)) reader.Sddl[path] = Good;

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Equal(PutBackTaskRefusedAt.Gac, verdict.Why.At);
        Assert.Contains(DotNetGac, verdict.Because, StringComparison.Ordinal);
    }

    // ---- Judge: System32 ----

    [Fact]
    public void A_file_in_System32_that_Users_can_change_is_refused_whatever_its_extension()
    {
        foreach (var name in new[] { "kernel32.dll", "odd.txt", "noextension" })
        {
            var loads = StockLoads();
            var reader = StockPc(loads);
            reader.Put(System32, System32 + @"\" + name, false, UsersCanChange);

            var verdict = JudgeWith(reader, loads);

            Assert.Equal(PutBackTaskRefusedAt.System32File, verdict.Why.At);
            Assert.Contains(name, verdict.Because, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void A_file_in_a_culture_folder_of_System32_is_judged_and_a_folder_that_names_no_culture_is_not()
    {
        var loads = StockLoads();
        var inCulture = StockPc(loads);
        inCulture.Put(System32 + @"\en-US", System32 + @"\en-US\other.mui", false, UsersCanChange);
        var notCulture = StockPc(loads);
        notCulture.Put(System32 + @"\wbem", System32 + @"\wbem\x.dll", false, UsersCanChange);
        notCulture.Put(System32, System32 + @"\ras", true, UsersCanChange);

        Assert.Equal(PutBackTaskRefusedAt.System32File, JudgeWith(inCulture, loads).Why.At);
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(notCulture, loads).Refusal);
    }

    [Fact]
    public void A_culture_folder_taken_over_is_refused_and_one_named_in_another_case_is_still_a_culture()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Sddl[System32 + @"\en-US"] = OwnedBySomeUser;
        Assert.Equal(PutBackTaskRefusedWhy.Owner, JudgeWith(reader, loads).Why.Why);

        var cased = StockPc(loads);
        cased.Put(System32, System32 + @"\DE-de", true, Good);
        cased.Put(System32 + @"\DE-de", System32 + @"\DE-de\a.mui", false, UsersCanChange);
        Assert.Equal(PutBackTaskRefusedAt.System32File, JudgeWith(cased, loads).Why.At);
    }

    [Fact]
    public void System32_that_will_not_list_is_refused_and_a_System32_file_that_has_gone_is_passed_over()
    {
        var loads = StockLoads();
        var wontList = StockPc(loads);
        wontList.Unlistable.Add(System32);
        Assert.Equal(PutBackTaskRefusedWhy.WouldNotList, JudgeWith(wontList, loads).Why.Why);

        var gone = StockPc(loads);
        gone.Put(System32, System32 + @"\vanished.dll", false, Good);
        gone.Sddl.Remove(System32 + @"\vanished.dll");
        gone.Gone.Add(System32 + @"\vanished.dll");
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(gone, loads).Refusal);
    }

    // ---- Judge: the scanning libraries ----

    [Fact]
    public void A_scanning_library_Users_can_change_is_refused_at_the_library()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Sddl[AmsiProvider] = UsersCanChange;

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.AmsiProvider, PutBackTaskRefusedWhy.Grant, PutBackTaskRefusedFor.Users),
            verdict.Why);
    }

    [Fact]
    public void A_file_beside_a_scanning_library_is_judged_with_it()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        reader.Put(AmsiFolder, AmsiFolder + @"\MPCLIENT.DLL", false, UsersCanChange);

        Assert.Equal(PutBackTaskRefusedAt.AmsiProvider, JudgeWith(reader, loads).Why.At);
    }

    [Fact]
    public void ProgramData_that_lets_Users_add_passes_where_a_folder_below_it_is_one_of_Windows_own_and_is_refused_where_none_is()
    {
        var loads = StockLoads();
        var reader = StockPc(loads);
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(reader, loads).Refusal);

        // Without Windows' own folder among the folders that are never removed, ProgramData is judged as an ancestor.
        var verdict = PutBackTaskTarget.Judge(PowerShellExe, Windows, OwnFolders, reader, loads);
        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Contains(ProgramData, verdict.Because, StringComparison.Ordinal);
    }

    [Fact]
    public void A_folder_in_ProgramData_below_Windows_own_folder_that_Users_can_add_to_is_refused_for_the_library()
    {
        var loads = StockLoads();
        loads.Providers = [AmsiFolderBadlyHeld + @"\scan.dll"];
        var reader = StockPc(loads);
        reader.Sddl[@"C:\ProgramData\Vendor"] = "O:BAD:(A;;FA;;;SY)(A;;FA;;;BA)(A;;0x1200a6;;;BU)";

        var verdict = JudgeWith(reader, loads);

        Assert.Equal(PutBackTaskTargetRefusal.ExeWritable, verdict.Refusal);
        Assert.Equal(PutBackTaskRefusedAt.AmsiProvider, verdict.Why.At);
    }

    [Fact]
    public void Where_the_registrations_will_not_read_the_task_is_refused_and_where_none_is_registered_it_is_not()
    {
        var loads = StockLoads();
        loads.Providers = null;
        var reader = StockPc(loads);
        var verdict = JudgeWith(reader, loads);
        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.AmsiProvider, PutBackTaskRefusedWhy.Unreadable, PutBackTaskRefusedFor.None),
            verdict.Why);

        var none = StockLoads();
        none.Providers = [];
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(StockPc(none), none).Refusal);
    }

    [Theory]
    [InlineData("scan.dll")]
    [InlineData(@"C:\ProgramData\%UnknownVariable%\scan.dll")]
    [InlineData(@"%UnknownVariable%\scan.dll")]
    [InlineData(@"\\server\share\scan.dll")]
    public void A_registered_library_that_is_not_a_path_on_a_drive_is_refused(string registered)
    {
        var loads = StockLoads();
        loads.Providers = [registered];

        var verdict = JudgeWith(StockPc(StockLoads()), loads);

        Assert.Equal(
            new PutBackTaskRefusal(PutBackTaskRefusedAt.AmsiProvider, PutBackTaskRefusedWhy.Unreadable, PutBackTaskRefusedFor.None),
            verdict.Why);
    }

    [Fact]
    public void A_registered_library_that_has_gone_holds_nothing_to_load_and_one_on_another_drive_is_refused()
    {
        var loads = StockLoads();
        var gone = StockPc(loads);
        gone.Sddl.Remove(AmsiProvider);
        gone.Listed[AmsiFolder].Clear();
        gone.Gone.Add(AmsiProvider);
        Assert.Equal(PutBackTaskTargetRefusal.None, JudgeWith(gone, loads).Refusal);

        var other = StockLoads();
        other.Providers = [@"D:\Scanner\scan.dll"];
        var reader = StockPc(other);
        reader.Volumes[@"D:\Scanner"] = "D:";
        Assert.Equal(PutBackTaskTargetRefusal.NotOnWindowsVolume, JudgeWith(reader, other).Refusal);
    }

    [Theory]
    [InlineData(@"%ProgramData%\Microsoft\x.dll", @"C:\ProgramData\Microsoft\x.dll")]
    [InlineData(@"%programdata%\x.dll", @"C:\ProgramData\x.dll")]
    [InlineData(@"%ALLUSERSPROFILE%\x.dll", @"C:\ProgramData\x.dll")]
    [InlineData(@"%SystemRoot%\System32\x.dll", @"C:\Windows\System32\x.dll")]
    [InlineData(@"%windir%\x.dll", @"C:\Windows\x.dll")]
    [InlineData(@"%ProgramFiles%\x.dll", @"C:\Program Files\x.dll")]
    [InlineData(@"%ProgramFiles(x86)%\x.dll", @"C:\Program Files (x86)\x.dll")]
    [InlineData(@"%Nothing%\x.dll", @"%Nothing%\x.dll")]
    [InlineData(@"D:\plain\x.dll", @"D:\plain\x.dll")]
    public void The_variables_a_registration_names_are_read_from_where_Windows_keeps_them_and_an_unknown_one_stays(
        string registered, string expected)
    {
        static string Folder(Environment.SpecialFolder folder) => folder switch
        {
            Environment.SpecialFolder.CommonApplicationData => @"C:\ProgramData",
            Environment.SpecialFolder.Windows => @"C:\Windows",
            Environment.SpecialFolder.ProgramFiles => @"C:\Program Files",
            Environment.SpecialFolder.ProgramFilesX86 => @"C:\Program Files (x86)",
            _ => throw new ArgumentOutOfRangeException(nameof(folder)),
        };

        Assert.Equal(expected, PowerShellLoads.Expanded(registered, Folder));
    }

    [Fact]
    public void The_trees_of_this_PC_are_the_runtime_both_GACs_and_the_native_images_of_its_bitness()
    {
        var on64 = new PowerShellLoads(is64Bit: true).Trees(Windows);
        var on32 = new PowerShellLoads(is64Bit: false).Trees(Windows);

        Assert.Equal(
            [Runtime, DotNetGac, DotNetGac64, NativeImages, OldGac, OldGac64],
            on64.Select(tree => tree.Root));
        Assert.Equal(
            [@"C:\Windows\Microsoft.NET\Framework\v4.0.30319", DotNetGac, @"C:\Windows\Microsoft.NET\assembly\GAC_32",
                @"C:\Windows\assembly\NativeImages_v4.0.30319_32", OldGac, @"C:\Windows\assembly\GAC_32"],
            on32.Select(tree => tree.Root));
        Assert.Equal([Runtime + @"\Temporary ASP.NET Files"], on64[0].PassedOver);
        Assert.All(on64.Skip(1), tree => Assert.Empty(tree.PassedOver));
    }

    [Fact]
    public void A_name_is_a_culture_where_dotNet_lists_it()
    {
        var loads = new PowerShellLoads(is64Bit: true);

        Assert.True(loads.IsCultureName("en-US"));
        Assert.True(loads.IsCultureName("de-de"));
        Assert.False(loads.IsCultureName("wbem"));
        Assert.False(loads.IsCultureName("drivers"));
    }
}
