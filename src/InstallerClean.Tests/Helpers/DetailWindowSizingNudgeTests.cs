using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// Where a window that sizes to its content goes when its size would carry its far edges out
/// of the work area, and where it goes when a later size lets it be back where the person had
/// it. The work area runs from 0 to 1000 across and 0 to 800 down.
/// </summary>
public class DetailWindowSizingNudgeTests
{
    // The work area: 0 to 1000 across, 0 to 800 down.
    private static (double Left, double Top) Place(
        DetailWindowSizing.NudgeMemory memory, double left, double top, double width, double height) =>
        memory.Place(left, top, width, height, 0, 0, 1000, 800);

    [Fact]
    public void A_window_that_fits_stays_where_it_is()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Equal((100.0, 50.0), Place(memory, 100, 50, 800, 600));
    }

    [Fact]
    public void A_far_edge_a_size_carries_out_is_pulled_back_no_further_than_the_work_areas_near_edge()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        Assert.Equal((100.0, 0.0), Place(memory, 100, 50, 800, 900));
    }

    [Fact]
    public void A_window_goes_back_where_it_was_once_a_size_fits_there()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var grown = Place(memory, 300, 100, 900, 750);
        Assert.Equal((100.0, 50.0), grown);

        var shrunk = Place(memory, grown.Left, grown.Top, 700, 600);
        Assert.Equal((300.0, 100.0), shrunk);
    }

    [Fact]
    public void A_window_stays_pulled_back_while_a_later_size_still_does_not_fit_where_it_was()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var first = Place(memory, 300, 100, 900, 750);
        var second = Place(memory, first.Left, first.Top, 800, 700);
        Assert.Equal((200.0, 100.0), second);

        var third = Place(memory, second.Left, second.Top, 600, 500);
        Assert.Equal((300.0, 100.0), third);
    }

    [Fact]
    public void A_window_the_person_moved_since_is_placed_from_where_it_stands_and_forgets_where_it_was()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var grown = Place(memory, 300, 100, 900, 750);
        Assert.Equal((100.0, 50.0), grown);

        // Dragged somewhere else, then the size goes back to one that fits there.
        var shrunk = Place(memory, 200, 100, 700, 500);
        Assert.Equal((200.0, 100.0), shrunk);

        // Nothing left to go back to.
        Assert.Equal((200.0, 100.0), Place(memory, 200, 100, 700, 500));
    }

    [Fact]
    public void A_size_that_only_passes_through_leaves_the_window_where_the_person_had_it()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        // The width reads larger than the work area for a moment, as the text size is applied,
        // and then returns to one that fits where the window was.
        var transient = Place(memory, 300, 100, 1553, 600);
        Assert.Equal((0.0, 100.0), transient);
        Assert.Equal((300.0, 100.0), Place(memory, transient.Left, transient.Top, 700, 600));
    }

    [Fact]
    public void A_work_area_that_changed_since_is_one_the_window_was_never_placed_in()
    {
        var memory = new DetailWindowSizing.NudgeMemory();

        var grown = Place(memory, 300, 100, 900, 750);
        Assert.Equal((100.0, 50.0), grown);

        // The taskbar moved and the work area is another: nothing is remembered of the first.
        Assert.Equal((100.0, 50.0), memory.Place(grown.Left, grown.Top, 700, 600, 0, 0, 1000, 760));
    }

    [Fact]
    public void The_pulled_back_start_of_a_span_never_passes_the_near_edge()
    {
        Assert.Equal(0.0, DetailWindowSizing.PulledBack(50, 1200, 0, 1000));
        Assert.Equal(50.0, DetailWindowSizing.PulledBack(50, 900, 0, 1000));
        Assert.Equal(100.0, DetailWindowSizing.PulledBack(500, 900, 100, 1000));
    }

    [Fact]
    public void A_span_centred_on_another_has_the_same_centre()
    {
        // The owner runs 100 to 700 (centre 400); 300 long, centred, starts at 250.
        Assert.Equal(250.0, DetailWindowSizing.CentredStart(100, 600, 300));
        // Longer than the owner, it starts before it.
        Assert.Equal(50.0, DetailWindowSizing.CentredStart(100, 600, 700));
    }
}
