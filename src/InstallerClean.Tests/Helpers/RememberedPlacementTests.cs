using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Models;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The main window's remembered place: what is refused as no window's place, and how a
/// place is held inside the work area of the monitor it lands on before it is given back.
/// All in device pixels.
/// </summary>
public class RememberedPlacementTests
{
    private static User32.RECT Rect(int left, int top, int right, int bottom)
        => new() { Left = left, Top = top, Right = right, Bottom = bottom };

    private static (int, int, int, int) Edges(User32.RECT r) => (r.Left, r.Top, r.Right, r.Bottom);

    [Fact]
    public void Nothing_stored_gives_nothing()
    {
        Assert.Null(RememberedPlacement.Accepted(null));
    }

    [Fact]
    public void A_place_on_a_monitor_left_of_the_primary_one_is_accepted()
    {
        var accepted = RememberedPlacement.Accepted(
            new WindowPlacement { Left = -1500, Top = 40, Right = -300, Bottom = 800 });

        Assert.Equal((-1500, 40, -300, 800), Edges(accepted!.Value));
    }

    [Theory]
    [InlineData(100, 100, 100, 600)]          // no width
    [InlineData(100, 100, 900, 100)]          // no height
    [InlineData(900, 100, 100, 600)]          // the right edge left of the left one
    [InlineData(0, 0, 200_000, 600)]          // wider than any screen
    [InlineData(-150_000, 0, -149_000, 600)]  // further from the origin than any screen
    [InlineData(int.MinValue, 0, int.MaxValue, 600)]
    [InlineData(int.MinValue, 0, int.MinValue + 800, 600)]  // further left than any screen, at a width that passes
    [InlineData(0, int.MinValue, 800, int.MinValue + 600)]  // further up than any screen
    public void A_place_no_window_could_have_is_refused(int left, int top, int right, int bottom)
    {
        Assert.Null(RememberedPlacement.Accepted(
            new WindowPlacement { Left = left, Top = top, Right = right, Bottom = bottom }));
    }

    [Theory]
    [InlineData(User32.SW_SHOWMAXIMIZED, 0u, true)]                                  // maximised
    [InlineData(User32.SW_SHOWMINIMIZED, User32.WPF_RESTORETOMAXIMIZED, true)]      // minimised from maximised
    [InlineData(User32.SW_SHOWMINIMIZED, 0u, false)]                                 // minimised from its ordinary size
    [InlineData(1, 0u, false)]                                                       // SW_SHOWNORMAL
    [InlineData(1, User32.WPF_RESTORETOMAXIMIZED, false)]                            // the flag means nothing unless minimised
    public void A_window_opens_maximised_where_it_was_maximised_or_minimised_from_maximised(
        int showCmd, uint flags, bool maximised)
    {
        Assert.Equal(maximised, RememberedPlacement.OpensMaximised(showCmd, flags));
    }

    [Fact]
    public void A_place_inside_the_work_area_is_unchanged()
    {
        Assert.Equal((200, 100, 1235, 810),
            Edges(RememberedPlacement.InsideWorkArea(Rect(200, 100, 1235, 810), Rect(0, 0, 1920, 1040))));
    }

    [Fact]
    public void A_place_partly_past_the_right_and_bottom_edges_is_moved_inside_at_its_size()
    {
        Assert.Equal((885, 330, 1920, 1040),
            Edges(RememberedPlacement.InsideWorkArea(Rect(1500, 700, 2535, 1410), Rect(0, 0, 1920, 1040))));
    }

    [Fact]
    public void A_place_larger_than_a_smaller_work_area_is_made_its_size_with_its_top_left_on_it()
    {
        // Closed 1553 x 1020 on a 1920 x 1080 monitor, opened on a 1280 x 800 one.
        Assert.Equal((0, 0, 1280, 752),
            Edges(RememberedPlacement.InsideWorkArea(Rect(183, 0, 1736, 1020), Rect(0, 0, 1280, 752))));
    }

    [Fact]
    public void A_place_above_and_left_of_the_work_area_is_moved_onto_it()
    {
        // A work area beside a taskbar on the left and one at the top.
        Assert.Equal((48, 40, 848, 640),
            Edges(RememberedPlacement.InsideWorkArea(Rect(-200, -100, 600, 500), Rect(48, 40, 1920, 1080))));
    }

    [Fact]
    public void Shifting_moves_every_edge_by_the_same_amount()
    {
        Assert.Equal((-48, 60, 952, 660),
            Edges(RememberedPlacement.Shifted(Rect(0, 100, 1000, 700), -48, -40)));
    }
}
