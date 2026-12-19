using NSubstitute;
using InstallerClean.Models;
using InstallerClean.Resources;
using InstallerClean.Services;
using InstallerClean.ViewModels;

namespace InstallerClean.Tests.ViewModels;

public class RegisteredFilesViewModelTests
{
    private static RegisteredPackage Pkg(string path, string name, string code) =>
        new(path, name, code);

    // A file this scan declined to offer. The reason string is what the orphan
    // list's own Reason column would carry, and it is passed here only because the
    // record takes one: NOTHING in this window reads it, which is the point. If a
    // future change makes a withheld row carry its cause onto this screen, these
    // fixtures will not catch it and a reviewer reading the assertions will not
    // either, so the guard is the comment on the view model, not this line.
    private const string Kept = @"C:\Windows\Installer\1285c2.msi";

    private static OrphanedFile Withheld(string path, long size = 2_700_000) =>
        new(path, size, IsPatch: false, IsRemovablePatch: false, IsObsoleted: false, Reason: "orphaned");

    private static IMsiFileInfoService NullInfoService()
    {
        var mock = Substitute.For<IMsiFileInfoService>();
        mock.GetSummaryInfo(Arg.Any<string>()).Returns((MsiSummaryInfo?)null);
        return mock;
    }

    [Fact]
    public void Groups_products_by_ProductCode()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\bbb.msi", "Product B", "{BBB}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.Equal(2, vm.Products.Count);
        Assert.All(vm.Products, p => Assert.Equal(0, p.PatchCount));
    }

    [Fact]
    public void Counts_patches_per_product()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\patch1.msp", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\patch2.msp", "Product A", "{AAA}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        var product = Assert.Single(vm.Products);
        Assert.Equal(2, product.PatchCount);
        Assert.Equal(2, product.Patches.Count);
    }

    [Fact]
    public void Handles_product_with_only_patches_and_no_msi()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\patch1.msp", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\patch2.msp", "Product A", "{AAA}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.Single(vm.Products);
    }

    [Fact]
    public void Empty_product_name_becomes_unknown()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "", "{AAA}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.Equal(InstallerClean.Resources.Strings.Field_UnknownProductName, vm.Products[0].ProductName);
    }

    [Fact]
    public void Summary_shows_total_count_and_size()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\bbb.msi", "Product B", "{BBB}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 1_048_576, NullInfoService());

        // "Left alone" and nothing about the files themselves: the window shows two
        // populations and only one of them is registered, so a count called
        // "registered files" would be false of the other half the moment it has one.
        Assert.Equal("2 files left alone (1.0 MB)", vm.Summary);
    }

    [Fact]
    public void Summary_counts_files_and_not_rows()
    {
        // THE FIXTURE IS THE TEST HERE. Three packages collapse to ONE row and two
        // withheld files add two more, so rows are 3 and files are 5. A summary
        // built from Products.Count would say 3 and pass every other test in this
        // file, because every other fixture has one package per row.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\patch1.msp", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\patch2.msp", "Product A", "{AAA}"),
        };
        var withheld = new List<OrphanedFile>
        {
            Withheld(Kept, 1_048_576),
            Withheld(@"C:\Windows\Installer\1285c7.msi", 1_048_576),
        };

        var vm = new RegisteredFilesViewModel(packages, 1_048_576, NullInfoService(), withheld);

        Assert.Equal(3, vm.Products.Count);
        Assert.Equal("5 files left alone (3.0 MB)", vm.Summary);
    }

    [Fact]
    public void Summary_leaves_a_registration_whose_file_is_gone_out_of_the_count()
    {
        // A file that is not in the folder was not left alone, and the size beside the
        // count has never included one: it is summed under the same existence test the
        // scan settles the split on. So the two describe one population, and the clause
        // says how many of the rows below are in the other state.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\bbb.msi", "Product B", "{BBB}"),
            new(@"C:\Windows\Installer\ccc.msi", "Product C", "{CCC}", FileExists: false),
            new(@"C:\Windows\Installer\ddd.msi", "Product D", "{DDD}", FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 2_097_152, NullInfoService());

        Assert.Equal("2 files left alone (2.0 MB), 2 missing", vm.Summary);

        // AND ALL FOUR ARE ROWS, which is the half the count must not take with it.
        // The recovery note lives on a missing row and the flag is what puts it there,
        // so a list trimmed to match the count would remove the one screen the main
        // window's banner sends the reader to.
        Assert.Equal(4, vm.Products.Count);
        Assert.Equal(2, vm.Products.Count(p => p.IsMissing));
    }

    [Fact]
    public void One_registration_whose_file_is_gone_is_reported_in_the_singular()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            new(@"C:\Windows\Installer\ccc.msi", "Product C", "{CCC}", FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 1_048_576, NullInfoService());

        Assert.Equal("1 file left alone (1.0 MB), 1 missing", vm.Summary);
    }

    [Fact]
    public void The_clause_is_absent_when_every_registered_file_is_there()
    {
        // The footer a reader sees on an ordinary machine, and the reason the clause
        // is a separate string rather than a slot: a nil count would otherwise print
        // "0 missing" on every scan that found nothing wrong.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 1_048_576, NullInfoService());

        Assert.Equal("1 file left alone (1.0 MB)", vm.Summary);
        Assert.DoesNotContain("missing", vm.Summary, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void A_withheld_file_counts_as_left_alone_and_never_as_missing()
    {
        // The fixture that separates "not offered" from "not there". A withheld row
        // carries no registration and no missing flag, so it belongs in the count and
        // nowhere near the clause; the registration beside it is the other way about.
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\ccc.msi", "Product C", "{CCC}", FileExists: false),
        };
        var withheld = new List<OrphanedFile> { Withheld(Kept, 1_048_576) };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService(), withheld);

        Assert.Equal("1 file left alone (1.0 MB), 1 missing", vm.Summary);
    }

    [Fact]
    public void Withheld_files_are_rows_in_the_one_list()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
        };
        var withheld = new List<OrphanedFile> { Withheld(Kept) };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService(), withheld);

        Assert.Equal(2, vm.Products.Count);
        var row = Assert.Single(vm.Products, p => p.FullPath == Kept);

        // The path is what makes the detail pane work on this row: the pane reads
        // the FILE's own summary stream, not the registration, so a withheld row
        // needs nothing but its path to populate. Throwing the path away at
        // construction, as the second list did, is what stopped it.
        Assert.Equal(0, row.PatchCount);
        Assert.Empty(row.Patches);

        // Not missing: the flag drives a recovery note about a file WINDOWS HAS A
        // RECORD FOR, and these rows are exactly the ones it does not.
        Assert.False(row.IsMissing);
    }

    [Fact]
    public void A_withheld_row_says_there_is_no_program_and_a_registration_says_unknown()
    {
        // The two halves of this are one test on purpose. Windows holds no record of
        // the withheld file, so there is no program to name; "(unknown)" stays
        // reserved for a REGISTERED product whose display name did not come back.
        // Assert only the first half and a change reusing "(unknown)" here still
        // passes; assert only the second and nothing pins which row got it.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "", "{AAA}"),
        };
        var withheld = new List<OrphanedFile> { Withheld(Kept) };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService(), withheld);

        var registered = Assert.Single(vm.Products, p => p.FullPath == @"C:\Windows\Installer\aaa.msi");
        var kept = Assert.Single(vm.Products, p => p.FullPath == Kept);

        Assert.Equal(InstallerClean.Resources.Strings.Field_UnknownProductName, registered.ProductName);
        Assert.Equal(InstallerClean.Resources.Strings.Field_UnknownProductName, registered.ProductNameDisplay);

        Assert.Equal(InstallerClean.Resources.Strings.Field_NoNamedProduct, kept.ProductNameDisplay);
        Assert.NotEqual(InstallerClean.Resources.Strings.Field_UnknownProductName, kept.ProductNameDisplay);

        // AND THE ROW STILL RANKS AS HAVING NO NAMED PRODUCT, which is what keeps it
        // at the foot of the list. The window sorts on that flag ahead of the product
        // name, and the flag reads the STORED name, so this pair is the one that
        // would catch words written into the record instead of composed for the cell:
        // the display would look right and the row would rise up among the named ones.
        Assert.Equal(string.Empty, kept.ProductName);
        Assert.True(kept.HasNoNamedProduct);
    }

    [Fact]
    public void A_withheld_rows_spoken_name_opens_with_what_its_product_cell_shows()
    {
        var withheld = new List<OrphanedFile> { Withheld(Kept, 1_048_576) };

        var vm = new RegisteredFilesViewModel(
            new List<RegisteredPackage>(), 0, NullInfoService(), withheld);

        var row = Assert.Single(vm.Products);

        // Composed from the four cells the row paints, in the order the reader meets
        // them. A screen reader has only this line, so the product cell's words have
        // to be in it: a listener who is told the file name first has been given less
        // than the screen shows.
        //
        // The expectation opens with the row's OWN file-name cell rather than a
        // literal "1285c2.msi", and that is not the assertion going soft. What is
        // under test is the composition: four parts, comma-separated, opening with
        // the product cell. Spelling the base name out here would also pin
        // PathText.GetFileName's answer, which is a different subject, tested in
        // PathTextTests.
        //
        // THE OBVIOUS OBJECTION IS THAT PART OF THE SUBJECT APPEARS ON BOTH SIDES, SO
        // THIS COULD NOT FAIL. IT WAS CHECKED RATHER THAN ARGUED. Composing the line
        // from the STORED product name, which is empty on this row, fails THIS test:
        // the opening words go and the composition no longer matches.
        Assert.Equal(
            $"{InstallerClean.Resources.Strings.Field_NoNamedProduct}, {row.FileName}, 1.0 MB, 0 patches",
            row.AccessibleName);
        Assert.DoesNotContain(", ,", row.AccessibleName);
        Assert.False(row.AccessibleName.StartsWith(","));
    }

    [Fact]
    public void Opens_on_a_missing_registration_and_never_on_a_withheld_row()
    {
        // A withheld row is never IsMissing, so it cannot take the opening selection
        // off the missing registration the reader opens this window to find. That is a property of the flag rather than of the order, and this
        // fixture would pass with no withheld row at all, so it checks the row is
        // really in the list before checking what the selection did.
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\ccc.msi", "Product C", "{CCC}", FileExists: false),
        };
        var withheld = new List<OrphanedFile> { Withheld(Kept) };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService(), withheld);

        var kept = Assert.Single(vm.Products, p => p.FullPath == Kept);
        Assert.False(kept.IsMissing);

        Assert.Equal("Product C", vm.SelectedProduct?.ProductName);
        Assert.True(vm.ShowMissing);
    }

    [Fact]
    public void A_selected_withheld_row_shows_neither_the_missing_note_nor_a_patch_list()
    {
        var withheld = new List<OrphanedFile> { Withheld(Kept) };

        // The constructor selects the first row when none is missing, and here the
        // only row is a withheld one, so this is the state the window opens in on a
        // machine whose whole list is withheld files.
        var vm = new RegisteredFilesViewModel(
            new List<RegisteredPackage>(), 0, NullInfoService(), withheld);

        Assert.Same(vm.Products[0], vm.SelectedProduct);
        Assert.True(vm.HasSelection);
        Assert.False(vm.ShowMissing);
        Assert.False(vm.HasPatches);
        Assert.Empty(vm.SelectedPatches);
    }

    [Fact]
    public void Opens_on_the_first_product_missing_from_disk()
    {
        // The main window's missing-from-disk banner tells the user to open
        // Details for what to do, and the recovery note lives on the missing
        // row's details pane. Sorted by product name, the missing one is third.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\bbb.msi", "Product B", "{BBB}"),
            new(@"C:\Windows\Installer\ccc.msi", "Product C", "{CCC}", FileExists: false),
            new(@"C:\Windows\Installer\ddd.msi", "Product D", "{DDD}", FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.Equal("Product C", vm.SelectedProduct?.ProductName);
        Assert.True(vm.SelectedProduct?.IsMissing);
        Assert.True(vm.ShowMissing);
    }

    [Fact]
    public void Opens_on_the_first_product_when_none_is_missing()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\bbb.msi", "Product B", "{BBB}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.Equal("Product A", vm.SelectedProduct?.ProductName);
        Assert.False(vm.ShowMissing);
    }
    [Fact]
    public void A_missing_patch_is_marked_on_its_own_row_and_the_product_row_is_not()
    {
        // WHAT THIS WINDOW SHOWED BEFORE, AND IT WAS NOT A BLANK. A product row takes
        // its missing state from the product's own cached package, so a product whose
        // package is present and one of whose patches has gone was not marked, and the
        // patch appeared in the list below carrying a formatted size built from a byte
        // count of zero. So the window painted a plausible "0 B" for a file that is not
        // there, and said the same to a screen reader.
        //
        // It matters because the missing-files notice on the main window ends "Open
        // Details for what to do", and this is where it sends people.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\present.msi", "Test Product", "{AAA}"),
            new(@"C:\Windows\Installer\gone.msp", "Test Product", "{AAA}",
                PatchState: 2, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());
        var product = Assert.Single(vm.Products);

        // THE PRODUCT ROW STAYS UNMARKED, WHICH IS THE HALF THAT IS EASY TO GET WRONG.
        // Rolling the patch's absence up to here would print "missing" where this row's
        // own size goes, and this row's own file is on the disk. That would be false of
        // it, so the flag lives on the patch row instead.
        Assert.False(product.IsMissing);
        // The triangle is the row's mark for the patch instead.
        Assert.True(product.HasMissingFile);

        var patch = Assert.Single(product.Patches);
        Assert.True(patch.IsMissing);
        Assert.Equal("gone.msp, missing", patch.AccessibleName);
        Assert.DoesNotContain("0 B", patch.AccessibleName);
    }

    [Fact]
    public void A_program_with_a_missing_patch_is_opened_on_and_marked_and_shows_no_note()
    {
        // The main window names the program and sends the reader here, so the window
        // opens on it and the triangle marks it, as for a missing .msi. Its own file is
        // on the disk, so its size stands, and the note, which is about a file that is
        // gone from the row itself, stays off.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\present.msi", "Product B", "{BBB}"),
            new(@"C:\Windows\Installer\gone.msp", "Product B", "{BBB}",
                PatchState: 1, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        var row = vm.SelectedProduct;
        Assert.NotNull(row);
        Assert.Equal("Product B", row.ProductName);
        Assert.True(row.HasMissingFile);
        Assert.False(row.IsMissing);
        Assert.False(vm.ShowMissing);
        Assert.False(vm.Products.Single(p => p.ProductName == "Product A").HasMissingFile);
    }

    [Fact]
    public void A_patches_only_row_with_one_patch_gone_keeps_its_size_and_reads_a_patch_that_is_there()
    {
        // The row's size is its patches' total, so it is missing only where all of them
        // are. Its details come from a patch on the disk, the first listed being gone.
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\gone.msp", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
            Pkg(@"C:\Windows\Installer\there.msp", "Product A", "{AAA}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        var row = Assert.Single(vm.Products);
        Assert.Same(row, vm.SelectedProduct);
        Assert.True(row.IsPatchesOnly);
        Assert.True(row.HasMissingFile);
        Assert.False(row.IsMissing);
        Assert.Equal(@"C:\Windows\Installer\there.msp", row.FullPath);
        Assert.False(vm.ShowMissing);
    }

    [Fact]
    public void A_missing_installer_takes_the_installers_note()
    {
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\gone.msi", "Product A", "{AAA}", FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.True(vm.ShowMissing);
        Assert.Equal(Strings.Body_RegisteredMissingFromDisk, vm.SelectedMissingNote);
        Assert.NotEqual(Strings.Body_RegisteredMissingFromDisk_Update, vm.SelectedMissingNote);
    }

    [Fact]
    public void A_missing_update_takes_the_updates_note()
    {
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\gone.MSP", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.True(vm.ShowMissing);
        Assert.Equal(Strings.Body_RegisteredMissingFromDisk_Update, vm.SelectedMissingNote);
        Assert.NotEqual(Strings.Body_RegisteredMissingFromDisk, vm.SelectedMissingNote);
    }

    [Fact]
    public void A_present_installer_with_a_missing_update_shows_its_details_and_the_updates_note()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\present.msi", "Product A", "{AAA}"),
            new(@"C:\Windows\Installer\gone.msp", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.False(vm.ShowMissing);
        Assert.True(vm.ShowUpdateNote);
        Assert.True(vm.ShowUpdateSeeAlso);
        Assert.Equal(Strings.Body_RegisteredMissingFromDisk_Update, vm.UpdateMissingNote);
    }

    [Fact]
    public void A_missing_installer_with_a_missing_update_shows_both_notes_with_one_link()
    {
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\gone.msi", "Product A", "{AAA}", FileExists: false),
            new(@"C:\Windows\Installer\gone.msp", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.True(vm.ShowMissing);
        Assert.Equal(Strings.Body_RegisteredMissingFromDisk, vm.SelectedMissingNote);
        Assert.True(vm.ShowUpdateNote);
        Assert.False(vm.ShowUpdateSeeAlso);
        Assert.Equal(Strings.Body_RegisteredMissingFromDisk_Update, vm.UpdateMissingNote);
    }

    [Fact]
    public void A_product_with_no_missing_update_shows_no_updates_note()
    {
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\present.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\there.msp", "Product A", "{AAA}"),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.False(vm.ShowUpdateNote);
    }

    [Fact]
    public void A_patches_only_row_with_every_patch_gone_shows_the_updates_note_once()
    {
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\gone.msp", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.True(vm.ShowMissing);
        Assert.False(vm.ShowUpdateNote);
    }

    [Fact]
    public void A_patches_only_row_with_every_patch_gone_is_missing_and_shows_the_updates_note()
    {
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\gone1.msp", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
            new(@"C:\Windows\Installer\gone2.msp", "Product A", "{AAA}",
                PatchState: 1, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        var row = Assert.Single(vm.Products);
        Assert.True(row.IsMissing);
        Assert.True(row.HasMissingFile);
        Assert.True(vm.ShowMissing);
        Assert.Equal(Strings.Body_RegisteredMissingFromDisk_Update, vm.SelectedMissingNote);
    }

    [Fact]
    public void A_patch_that_is_on_the_disk_keeps_its_size()
    {
        // THE MUST-MISS CONTROL, and the two fixtures differ in one thing only. Without
        // it a change that marked every patch row would pass the test above, and every
        // patch in the window would read "missing" whatever the folder holds.
        var packages = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\present.msi", "Test Product", "{AAA}"),
            new(@"C:\Windows\Installer\there.msp", "Test Product", "{AAA}",
                PatchState: 2, FileSizeBytes: 1_048_576),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());
        var patch = Assert.Single(Assert.Single(vm.Products).Patches);

        Assert.False(patch.IsMissing);
        Assert.Equal("there.msp, 1.0 MB", patch.AccessibleName);
    }

    /// <summary>
    /// A patch Windows still reports superseded, whose cached file has gone, and
    /// whose absence this scan positively established nothing can be hurt by: every
    /// product sharing it holds no patch that could be uninstalled and roll back
    /// onto the file, and the only verdict taken away was taken away because the
    /// file itself could not be read, which is what an absent file always answers.
    ///
    /// THE VERDICT IS THE PART THAT MATTERS AND IT IS WHY THIS HELPER EXISTS. Every
    /// other missing fixture in this file leaves ProductPatchSetVerdict at its
    /// default, which is deliberately unestablished, so all of them sit on the
    /// reported side of the split. One that carries the clean verdict is the only
    /// fixture here that reaches the other side.
    /// </summary>
    private static RegisteredPackage EstablishedHarmless(
        string path, string product, string code = "{CCC}") =>
        new(path, product, code,
            PatchState: 2,
            RemovableWithheld: true,
            ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable,
            FileExists: false,
            WithheldOnUnreadableFile: true);

    [Fact]
    public void A_registration_whose_absence_the_scan_established_is_not_a_row()
    {
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\present.msi", "Product C", "{CCC}",
                FileSizeBytes: 1_048_576),
            EstablishedHarmless(@"C:\Windows\Installer\a1d2f.msp", "Product C"),
        };

        var vm = new RegisteredFilesViewModel(packages, 1_048_576, NullInfoService());

        // The paths rather than a count, so a failure names the file that survived.
        Assert.Equal(
            new[] { @"C:\Windows\Installer\present.msi" },
            vm.Products.Select(p => p.FullPath));

        var product = Assert.Single(vm.Products);
        Assert.False(product.IsMissing);
        Assert.Equal(0, product.PatchCount);
        Assert.Empty(product.Patches);

        // No footer clause, and the product row's own spoken line closes on a patch
        // count of nought rather than naming a patch that is not on the screen.
        Assert.Equal("1 file left alone (1.0 MB)", vm.Summary);
        Assert.Equal($"Product C, {product.FileName}, 1.0 MB, 0 patches", product.AccessibleName);
    }

    [Fact]
    public void Only_the_half_the_scan_established_leaves_the_list()
    {
        // THE TEST THAT SEPARATES A FILTER FROM A SILENCE, and the two fixtures
        // differ in what the scan established rather than in the state or the
        // absence. Both are superseded patches whose files have gone. A change that
        // dropped the class rather than the established half would empty this list
        // and every other assertion in this file would still pass.
        var packages = new List<RegisteredPackage>
        {
            EstablishedHarmless(@"C:\Windows\Installer\established.msp", "Product A"),
            new(@"C:\Windows\Installer\unestablished.msp", "Product B", "{BBB}",
                PatchState: 2, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        Assert.Equal(
            new[] { @"C:\Windows\Installer\unestablished.msp" },
            vm.Products.Select(p => p.FullPath));
        Assert.Equal("0 files left alone (0 B), 1 missing", vm.Summary);
    }

    [Fact]
    public void A_product_row_the_scan_could_not_clear_keeps_the_word_in_its_spoken_name()
    {
        // THE SURFACE A LOOK AT THE WINDOW CANNOT CHECK. The warning triangle carries
        // no automation name, so what a screen reader is given is this line and
        // nothing else. It has to go on carrying the word for a row the scan could not
        // clear, and this is one: a product sharing the patch holds something that
        // could be uninstalled and roll back onto its file.
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\needed.msi", "Product D", "{DDD}",
                PatchState: 2,
                ProductPatchSetVerdict: ProductPatchSet.RemovablePatchPresent,
                FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        var row = Assert.Single(vm.Products);
        Assert.True(row.IsMissing);
        Assert.True(vm.ShowMissing);
        Assert.Equal("0 files left alone (0 B), 1 missing", vm.Summary);

        // Composed from the row's own file-name cell rather than a literal, for the
        // reason the withheld row's spoken-name test gives: spelling the base name out
        // here would pin the platform's path separator as well, which is a different
        // subject. What is under test is that the word stands where the size goes.
        Assert.Equal(
            $"Product D, {row.FileName}, missing, 0 patches", row.AccessibleName);
    }

    [Fact]
    public void A_patch_row_keeps_or_loses_its_spoken_word_on_the_same_split()
    {
        // THE PATCH LIST IS ITS OWN SPOKEN SURFACE and it is the one the app's own
        // removed file lands on, the product's package being present while the patch
        // has gone. Both patches below are superseded and both files are absent; they
        // differ only in what the scan established, so a change that dropped the class
        // rather than the established half would empty this list and a change that
        // dropped nothing would leave two rows in it.
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\present.msi", "Product F", "{FFF}",
                FileSizeBytes: 1_048_576),
            EstablishedHarmless(@"C:\Windows\Installer\cleared.msp", "Product F", "{FFF}"),
            new(@"C:\Windows\Installer\unclear.msp", "Product F", "{FFF}",
                PatchState: 2, FileExists: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 1_048_576, NullInfoService());

        var product = Assert.Single(vm.Products);
        Assert.False(product.IsMissing);

        // The paths rather than a count, so a failure names which patch survived.
        Assert.Equal(
            new[] { @"C:\Windows\Installer\unclear.msp" },
            product.Patches.Select(p => p.FullPath));

        var patch = Assert.Single(product.Patches);
        Assert.True(patch.IsMissing);
        Assert.Equal($"{patch.FileName}, missing", patch.AccessibleName);
        Assert.Equal(1, product.PatchCount);
    }

    [Fact]
    public void A_withholding_other_than_the_unread_file_keeps_the_row()
    {
        // The third condition read on its own. This row has the state and the clean
        // per-product verdict, and its removable verdict was taken away for
        // something other than its own file being unreadable, so the scan has not
        // established that its absence is harmless and the row stands.
        var packages = new List<RegisteredPackage>
        {
            new(@"C:\Windows\Installer\withheld.msp", "Product E", "{EEE}",
                PatchState: 2,
                RemovableWithheld: true,
                ProductPatchSetVerdict: ProductPatchSet.AllNonRemovable,
                FileExists: false,
                WithheldOnUnreadableFile: false),
        };

        var vm = new RegisteredFilesViewModel(packages, 0, NullInfoService());

        var row = Assert.Single(vm.Products);
        Assert.True(row.IsMissing);
        Assert.Equal("0 files left alone (0 B), 1 missing", vm.Summary);
    }

    [Fact]
    public void The_left_alone_figure_does_not_move_when_such_a_registration_is_dropped()
    {
        // The arithmetic taken two ways rather than asserted. The count subtracts the
        // missing rows from the list it walks, so dropping one takes a unit off each
        // term and the figure the reader sees is the same either way. The pair is
        // identical but for the one extra registration.
        var without = new List<RegisteredPackage>
        {
            Pkg(@"C:\Windows\Installer\aaa.msi", "Product A", "{AAA}"),
            Pkg(@"C:\Windows\Installer\bbb.msi", "Product B", "{BBB}"),
        };
        var with = new List<RegisteredPackage>(without)
        {
            EstablishedHarmless(@"C:\Windows\Installer\a1d2f.msp", "Product C"),
        };
        var withheld = new List<OrphanedFile> { Withheld(Kept, 1_048_576) };

        var before = new RegisteredFilesViewModel(without, 2_097_152, NullInfoService(), withheld);
        var after = new RegisteredFilesViewModel(with, 2_097_152, NullInfoService(), withheld);

        Assert.Equal("3 files left alone (3.0 MB)", before.Summary);
        Assert.Equal(before.Summary, after.Summary);
    }
}
