using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The arithmetic behind the answer HTMAXBUTTON: the screen point a WM_NCHITTEST carries,
/// and whether it lies on the button's rectangle.
/// </summary>
public class MaximiseButtonFrameTests
{
    private static IntPtr Packed(int x, int y) => new((y << 16) | (x & 0xFFFF));

    [Fact]
    public void A_point_on_the_primary_monitor_is_read_as_it_is_packed()
    {
        Assert.Equal((1800, 12), MaximiseButtonFrame.ScreenPoint(Packed(1800, 12)));
    }

    [Fact]
    public void A_point_on_a_monitor_left_of_and_above_the_primary_one_is_negative()
    {
        Assert.Equal((-1500, -40), MaximiseButtonFrame.ScreenPoint(Packed(-1500, -40)));
    }

    [Theory]
    [InlineData(1000, 10, true)]   // the top-left corner is on the button
    [InlineData(1045, 41, true)]   // the last pixel inside
    [InlineData(1046, 20, false)]  // the right edge belongs to the next button
    [InlineData(1020, 42, false)]  // the bottom edge is below the caption row
    [InlineData(999, 20, false)]
    public void A_point_is_on_the_button_from_its_top_left_up_to_but_not_including_its_far_edges(
        int x, int y, bool expected)
    {
        Assert.Equal(expected, MaximiseButtonFrame.Within(x, y, 1000, 10, 1046, 42));
    }
}
