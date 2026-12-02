using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// When a dialog kept centred on its owner across text-size changes is centred again: where
/// its size or its owner's rectangle differs from what they were where it was last placed
/// (<see cref="DetailWindowSizing.PlacementMemory"/>), whatever changed them first.
/// </summary>
public class DetailWindowSizingPlacementTests
{
    private static readonly (double Left, double Top, double Width, double Height) Owner = (123, -3, 1035, 710);

    [Fact]
    public void A_dialog_never_placed_differs_from_everything()
    {
        var placed = new DetailWindowSizing.PlacementMemory();

        Assert.True(placed.Differs(500, 400, Owner));
        Assert.True(placed.Differs(500, 400, null));
    }

    [Fact]
    public void A_change_that_leaves_the_size_and_the_owner_as_they_were_leaves_the_dialog_where_it_is()
    {
        var placed = new DetailWindowSizing.PlacementMemory();
        placed.Placed(500, 400, Owner);

        Assert.False(placed.Differs(500, 400, Owner));
    }

    [Fact]
    public void A_dialog_grown_before_the_change_was_seen_differs_from_where_it_was_placed()
    {
        // The dialog's own handler, ahead of the one that keeps it centred, has already
        // grown it by the time the text-size change reaches the other.
        var placed = new DetailWindowSizing.PlacementMemory();
        placed.Placed(500, 400, Owner);

        Assert.True(placed.Differs(751.2, 568, Owner));
    }

    [Fact]
    public void An_owner_moved_or_grown_since_the_placement_is_one_the_dialog_is_centred_on_again()
    {
        var placed = new DetailWindowSizing.PlacementMemory();
        placed.Placed(500, 400, Owner);

        Assert.True(placed.Differs(500, 400, (30, -3, 1250, 710)));
        Assert.True(placed.Differs(500, 400, (123, -3, 1035, 760)));
    }

    [Fact]
    public void An_owner_that_comes_or_goes_differs()
    {
        var withOwner = new DetailWindowSizing.PlacementMemory();
        withOwner.Placed(500, 400, Owner);
        var without = new DetailWindowSizing.PlacementMemory();
        without.Placed(500, 400, null);

        Assert.True(withOwner.Differs(500, 400, null));
        Assert.True(without.Differs(500, 400, Owner));
        Assert.False(without.Differs(500, 400, null));
    }

    [Fact]
    public void Less_than_a_device_pixel_is_no_difference()
    {
        var placed = new DetailWindowSizing.PlacementMemory();
        placed.Placed(500, 400, Owner);

        Assert.False(placed.Differs(500.6, 399.5, (123.4, -2.6, 1035.9, 709.2)));
        Assert.True(placed.Differs(501, 400, Owner));
    }

    [Fact]
    public void The_last_placement_is_the_one_compared()
    {
        var placed = new DetailWindowSizing.PlacementMemory();
        placed.Placed(500, 400, Owner);
        placed.Placed(751, 568, (30, -3, 1250, 710));

        Assert.False(placed.Differs(751, 568, (30, -3, 1250, 710)));
        Assert.True(placed.Differs(500, 400, Owner));
    }
}
