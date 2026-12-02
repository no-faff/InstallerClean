using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// The work area's size in device-independent units, from its size in device pixels: the
/// smaller of the answers at the monitor's own display scale and at the window's, and the
/// window's alone where GetDpiForMonitor did not answer.
/// </summary>
public class DetailWindowSizingWorkAreaTests
{
    [Fact]
    public void A_monitor_at_a_higher_scale_than_the_window_gives_the_work_area_at_the_monitors_scale()
    {
        // A 1920x1080 monitor at 150% with a 72-pixel taskbar, for a window at 100%.
        Assert.Equal((1280.0, 672.0),
            DetailWindowSizing.WorkAreaInDeviceIndependentUnits(1920, 1008, 0, 144, 144, 1.0, 1.0));
    }

    [Fact]
    public void A_monitor_at_a_lower_scale_than_the_window_gives_the_work_area_at_the_windows_scale()
    {
        // A 1440x900 monitor at 100% with a 60-pixel taskbar, for a window at 150%.
        Assert.Equal((960.0, 560.0),
            DetailWindowSizing.WorkAreaInDeviceIndependentUnits(1440, 840, 0, 96, 96, 1.5, 1.5));
    }

    [Fact]
    public void A_monitor_and_window_at_one_scale_give_the_work_area_at_that_scale()
    {
        Assert.Equal((1280.0, 672.0),
            DetailWindowSizing.WorkAreaInDeviceIndependentUnits(1600, 840, 0, 120, 120, 1.25, 1.25));
    }

    [Fact]
    public void An_error_from_GetDpiForMonitor_leaves_the_windows_own_scale()
    {
        const int E_INVALIDARG = unchecked((int)0x80070057);

        Assert.Equal((1280.0, 672.0),
            DetailWindowSizing.WorkAreaInDeviceIndependentUnits(1600, 840, E_INVALIDARG, 192, 192, 1.25, 1.25));
    }

    [Theory]
    [InlineData(0u, 192u)]
    [InlineData(192u, 0u)]
    public void A_dpi_of_zero_leaves_the_windows_own_scale(uint dpiX, uint dpiY)
    {
        Assert.Equal((1280.0, 672.0),
            DetailWindowSizing.WorkAreaInDeviceIndependentUnits(1600, 840, 0, dpiX, dpiY, 1.25, 1.25));
    }
}
