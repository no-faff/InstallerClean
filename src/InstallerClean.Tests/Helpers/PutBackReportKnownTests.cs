using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// What is known to be left in the app's temporary folder once a put-back has reported
/// (<see cref="PutBackReport.Known"/>): a put-back that looked at everything replaces what was
/// known, one that did not look leaves it, and one that looked at part keeps only what it
/// did not reach.
/// </summary>
public class PutBackReportKnownTests
{
    private const string InHand = @"C:\Windows\Installer\InstallerClean-temp";
    private const string A = InHand + @"\0123456789abcdef0123456789abcdef\a.msi";
    private const string B = InHand + @"\0123456789abcdef0123456789abcdef\b.msp";
    private const string C = InHand + @"\fedcba9876543210fedcba9876543210\c.msi";

    private static InHandRecoveryResult Left(params string[] files) => new([], LeftForALaterScan: files);

    [Fact]
    public void No_report_leaves_what_was_known()
    {
        var earlier = Left(A) with { StoppedPartWay = true };

        Assert.Same(earlier, PutBackReport.Known(earlier, null));
    }

    [Fact]
    public void A_put_back_that_did_not_have_its_turn_leaves_what_was_known()
    {
        var earlier = Left(A) with { StoppedPartWay = true };

        Assert.Same(earlier, PutBackReport.Known(earlier, InHandRecoveryResult.None with { NoTurn = true }));
    }

    [Fact]
    public void A_put_back_that_looked_at_everything_replaces_what_was_known()
    {
        var known = PutBackReport.Known(Left(A, B) with { StoppedPartWay = true }, Left(C));

        Assert.Equal([C], known.LeftForALaterScan);
        Assert.False(known.StoppedPartWay);
    }

    [Fact]
    public void A_part_look_keeps_the_files_it_did_not_reach_and_drops_those_it_did()
    {
        // B was reached and is not named as left: it was put back, or found gone.
        var known = PutBackReport.Known(Left(A, B), Left(C) with { Unreached = [A] });

        Assert.Equal([A, C], known.LeftForALaterScan);
    }

    [Fact]
    public void Files_known_before_keep_their_order_however_the_report_names_them()
    {
        // The window compares the lines it is about to draw with those on screen, so the
        // same files in another order would read as a change.
        var known = PutBackReport.Known(Left(A, B), Left(B) with { Unreached = [A] });

        Assert.Equal([A, B], known.LeftForALaterScan);
    }

    [Fact]
    public void A_folder_a_part_look_did_not_see_into_keeps_the_files_in_it_and_no_others()
    {
        var folder = InHand + @"\0123456789abcdef0123456789abcdef";

        var known = PutBackReport.Known(Left(A, C), Left() with { Unreached = [folder], StoppedPartWay = true });

        Assert.Equal([A], known.LeftForALaterScan);
        Assert.True(known.StoppedPartWay);
    }

    [Fact]
    public void A_folder_whose_name_only_begins_another_covers_nothing_in_it()
    {
        var known = PutBackReport.Known(Left(A), Left() with { Unreached = [InHand + @"\0123456789abcdef"] });

        Assert.Empty(known.LeftForALaterScan);
    }

    [Fact]
    public void A_file_both_left_again_and_not_reached_is_known_once()
    {
        var known = PutBackReport.Known(Left(A), Left(A) with { Unreached = [InHand] });

        Assert.Equal([A], known.LeftForALaterScan);
    }

    [Fact]
    public void A_cancelled_part_look_keeps_an_earlier_could_not_finish_while_something_is_unreached()
    {
        var earlier = Left() with { StoppedPartWay = true };

        Assert.True(PutBackReport.Known(earlier, Left() with { Unreached = [A] }).StoppedPartWay);
        Assert.False(PutBackReport.Known(earlier, Left() with { Unreached = [] }).StoppedPartWay);
    }
}
