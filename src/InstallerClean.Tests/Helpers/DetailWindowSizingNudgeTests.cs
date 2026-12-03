using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// Where a window that sizes to its content goes when its size would carry its far edges out
/// of the work area, and where it goes when a later size lets it be back where the person had
/// it, and where a window opens centred in the work area. Positions and sizes are whole device
/// pixels, as Windows reports a window's rectangle. The work area runs from 0 to 1000 across
/// and 0 to 800 down.
/// </summary>
public class DetailWindowSizingNudgeTests
{
    // The work area: 0 to 1000 across, 0 to 800 down.
    private static (int Left, int Top) Place(
        DetailWindowSizing.NudgeMemory memory, int left, int top, int width, int height) =>
        memory.Place(left, top, width, height, 0, 0, 1000, 800);

    [Fact]
    public void A_window_that_fits_stays_where_it_is()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Equal((100, 50), Place(memory, 100, 50, 800, 600));
    }

    [Fact]
    public void A_far_edge_a_size_carries_out_is_pulled_back_no_further_than_the_work_areas_near_edge()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Equal((100, 0), Place(memory, 100, 50, 800, 900));
    }

    [Fact]
    public void A_window_goes_back_where_it_was_once_a_size_fits_there()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var grown = Place(memory, 300, 100, 900, 750);
        Assert.Equal((100, 50), grown);

        var shrunk = Place(memory, grown.Left, grown.Top, 700, 600);
        Assert.Equal((300, 100), shrunk);
    }

    [Fact]
    public void A_window_stays_pulled_back_while_a_later_size_still_does_not_fit_where_it_was()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var first = Place(memory, 300, 100, 900, 750);
        var second = Place(memory, first.Left, first.Top, 800, 700);
        Assert.Equal((200, 100), second);

        var third = Place(memory, second.Left, second.Top, 600, 500);
        Assert.Equal((300, 100), third);
    }

    [Fact]
    public void A_window_the_person_moved_since_is_placed_from_where_it_stands_and_forgets_where_it_was()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var grown = Place(memory, 300, 100, 900, 750);
        Assert.Equal((100, 50), grown);

        // Dragged somewhere else, then the size goes back to one that fits there.
        var shrunk = Place(memory, 200, 100, 700, 500);
        Assert.Equal((200, 100), shrunk);

        // Nothing left to go back to.
        Assert.Equal((200, 100), Place(memory, 200, 100, 700, 500));
    }

    [Fact]
    public void A_size_that_only_passes_through_leaves_the_window_where_the_person_had_it()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        // The width reads larger than the work area for a moment, as the text size is applied,
        // and then returns to one that fits where the window was.
        var transient = Place(memory, 300, 100, 1553, 600);
        Assert.Equal((0, 100), transient);
        Assert.Equal((300, 100), Place(memory, transient.Left, transient.Top, 700, 600));
    }

    [Fact]
    public void A_work_area_that_changed_since_is_one_the_window_was_never_placed_in()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var grown = Place(memory, 300, 100, 900, 750);
        Assert.Equal((100, 50), grown);

        // The taskbar moved and the work area is another: nothing is remembered of the first.
        Assert.Equal((100, 50), memory.Place(grown.Left, grown.Top, 700, 600, 0, 0, 1000, 760));
    }

    [Fact]
    public void A_far_edge_pulled_back_lands_on_the_work_areas_edge()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        // A window grown to 553 pixels tall at top 232, in a work area 752 pixels high.
        var grown = memory.Place(226, 232, 828, 553, 0, 0, 1280, 752);

        Assert.Equal((226, 199), grown);
        Assert.Equal(752, grown.Top + 553);
    }

    [Fact]
    public void A_window_is_centred_on_the_height_it_is_shown_at()
    {
        // Heights in a work area 740 pixels high and one 1020 high, and a width in one 1280 wide.
        Assert.Equal(15, DetailWindowSizing.CentredInWorkArea(0, 740, 710));
        Assert.Equal(52, DetailWindowSizing.CentredInWorkArea(0, 740, 636));
        Assert.Equal(153, DetailWindowSizing.CentredInWorkArea(0, 1020, 714));
        Assert.Equal(123, DetailWindowSizing.CentredInWorkArea(0, 1280, 1035));
    }

    [Fact]
    public void A_centred_window_with_an_odd_pixel_of_room_left_stands_half_a_pixel_nearer_the_end()
    {
        Assert.Equal(100, DetailWindowSizing.CentredInWorkArea(0, 752, 553));
        Assert.Equal(1121, DetailWindowSizing.CentredInWorkArea(1080, 1833, 672));
    }

    [Fact]
    public void A_centred_window_is_centred_in_a_work_area_that_does_not_start_at_the_screens_edge()
    {
        // The taskbar along the top: the work area runs from 48 to 800.
        Assert.Equal(69, DetailWindowSizing.CentredInWorkArea(48, 800, 710));
    }

    [Fact]
    public void A_window_longer_than_the_work_area_starts_on_its_near_edge()
    {
        Assert.Equal(0, DetailWindowSizing.CentredInWorkArea(0, 740, 800));
        Assert.Equal(48, DetailWindowSizing.CentredInWorkArea(48, 800, 900));
    }

    [Fact]
    public void The_pulled_back_start_of_a_span_never_passes_the_near_edge()
    {
        Assert.Equal(0, DetailWindowSizing.PulledBack(50, 1200, 0, 1000));
        Assert.Equal(50, DetailWindowSizing.PulledBack(50, 900, 0, 1000));
        Assert.Equal(100, DetailWindowSizing.PulledBack(500, 900, 100, 1000));
    }

    [Fact]
    public void A_span_centred_on_another_has_the_same_centre()
    {
        // The owner runs 100 to 700 (centre 400); 300 long, centred, starts at 250.
        Assert.Equal(250.0, DetailWindowSizing.CentredStart(100, 600, 300));
        // Longer than the owner, it starts before it.
        Assert.Equal(50.0, DetailWindowSizing.CentredStart(100, 600, 700));
    }

    // The work area as Windows gives it, 0 to 1000 across and 0 to 800 down, and a window 600
    // by 300 that a grow has carried 100 pixels past its bottom edge.
    private static readonly User32.RECT Work = new() { Left = 0, Top = 0, Right = 1000, Bottom = 800 };
    private static readonly User32.RECT PastTheBottom = new() { Left = 200, Top = 600, Right = 800, Bottom = 900 };

    private static (int Left, int Top)? WhenItRuns(
        DetailWindowSizing.NudgeMemory memory, bool hasHandle = true, bool normal = true,
        bool minimised = false, bool moving = false, User32.RECT? now = null, User32.RECT? work = null) =>
        DetailWindowSizing.MoveWhenItRuns(memory, hasHandle, normal, minimised, moving, now ?? PastTheBottom, work ?? Work);

    [Fact]
    public void A_waiting_move_puts_a_window_past_the_work_area_back_inside_it_when_it_runs()
    {
        Assert.Equal((200, 500), WhenItRuns(new DetailWindowSizing.NudgeMemory()));
    }

    [Fact]
    public void A_waiting_move_leaves_a_window_inside_the_work_area_that_it_never_moved_where_it_is()
    {
        var inside = new User32.RECT { Left = 200, Top = 100, Right = 800, Bottom = 400 };

        Assert.Null(WhenItRuns(new DetailWindowSizing.NudgeMemory(), now: inside));
    }

    [Theory]
    [InlineData(false, true, false, false)]
    [InlineData(true, false, false, false)]
    [InlineData(true, true, true, false)]
    [InlineData(true, true, false, true)]
    public void A_waiting_move_leaves_a_window_with_no_handle_not_normal_minimised_or_being_moved_where_it_is(
        bool hasHandle, bool normal, bool minimised, bool moving)
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Null(WhenItRuns(memory, hasHandle, normal, minimised, moving));

        // Nothing was remembered: a window standing where a remembered move would have put it,
        // its size now fitting where it stood before, stays where it is.
        Assert.Null(WhenItRuns(memory, now: new User32.RECT { Left = 200, Top = 500, Right = 800, Bottom = 700 }));
    }

    [Fact]
    public void A_waiting_move_leaves_the_window_where_it_is_when_Windows_gives_no_rectangle_or_work_area()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Null(DetailWindowSizing.MoveWhenItRuns(memory, true, true, false, false, null, Work));
        Assert.Null(DetailWindowSizing.MoveWhenItRuns(memory, true, true, false, false, PastTheBottom, null));
    }

    [Fact]
    public void A_waiting_move_puts_the_window_back_where_it_was_once_its_size_fits_there()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Equal((200, 500), WhenItRuns(memory));
        var shrunk = new User32.RECT { Left = 200, Top = 500, Right = 800, Bottom = 700 };
        Assert.Equal((200, 600), WhenItRuns(memory, now: shrunk));
    }
}
