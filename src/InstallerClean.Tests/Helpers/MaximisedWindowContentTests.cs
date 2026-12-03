using InstallerClean.Helpers;
using InstallerClean.Interop.Native;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The margin a maximised window's content takes: how far the window's rectangle reaches
/// past the work area on each side, in device-independent units, and nothing on a side
/// that stays inside.
/// </summary>
public class MaximisedWindowContentTests
{
    private static User32.RECT Rect(int left, int top, int right, int bottom)
        => new() { Left = left, Top = top, Right = right, Bottom = bottom };

    [Fact]
    public void A_window_reaching_past_every_edge_gives_each_side_its_overhang()
    {
        var margin = MaximisedWindowContent.Overhang(
            Rect(-8, -8, 1928, 1048), Rect(0, 0, 1920, 1040), 1.0, 1.0);

        Assert.Equal(8, margin.Left);
        Assert.Equal(8, margin.Top);
        Assert.Equal(8, margin.Right);
        Assert.Equal(8, margin.Bottom);
    }

    [Fact]
    public void The_overhang_is_given_at_the_windows_display_scale()
    {
        var margin = MaximisedWindowContent.Overhang(
            Rect(-12, -12, 1932, 1032), Rect(0, 0, 1920, 1020), 1.5, 1.5);

        Assert.Equal(8, margin.Left);
        Assert.Equal(8, margin.Top);
        Assert.Equal(8, margin.Right);
        Assert.Equal(8, margin.Bottom);
    }

    [Fact]
    public void A_work_area_beside_a_taskbar_on_the_left_is_measured_from_its_own_edge()
    {
        var margin = MaximisedWindowContent.Overhang(
            Rect(40, -8, 1928, 1088), Rect(48, 0, 1920, 1080), 1.0, 1.0);

        Assert.Equal(8, margin.Left);
        Assert.Equal(8, margin.Right);
    }

    [Fact]
    public void A_window_inside_the_work_area_gives_no_margin()
    {
        var margin = MaximisedWindowContent.Overhang(
            Rect(100, 100, 900, 700), Rect(0, 0, 1920, 1040), 1.0, 1.0);

        Assert.Equal(0, margin.Left);
        Assert.Equal(0, margin.Top);
        Assert.Equal(0, margin.Right);
        Assert.Equal(0, margin.Bottom);
    }
}
