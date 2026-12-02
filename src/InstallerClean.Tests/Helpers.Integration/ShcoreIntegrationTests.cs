using System.Runtime.InteropServices;
using InstallerClean.Interop.Native;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// <see cref="Shcore.GetDpiForMonitor"/> reaches the function in Windows and reads its answer
/// back, and asks for the effective scale. Windows only: the function is part of Windows.
/// </summary>
public class ShcoreIntegrationTests
{
    private const uint MONITOR_DEFAULTTOPRIMARY = 1;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

    [Fact]
    public void The_kind_asked_for_is_the_effective_scale()
    {
        // MONITOR_DPI_TYPE in shellscalingapi.h: MDT_EFFECTIVE_DPI 0, MDT_ANGULAR_DPI 1,
        // MDT_RAW_DPI 2.
        Assert.Equal(0, Shcore.MDT_EFFECTIVE_DPI);
    }

    [Fact]
    public void The_primary_monitors_effective_dpi_is_answered()
    {
        var primary = MonitorFromPoint(default, MONITOR_DEFAULTTOPRIMARY);
        Assert.NotEqual(IntPtr.Zero, primary);

        var answer = Shcore.GetDpiForMonitor(primary, Shcore.MDT_EFFECTIVE_DPI, out var dpiX, out var dpiY);

        Assert.Equal(0, answer);
        Assert.True(dpiX >= 96 && dpiY >= 96, $"{dpiX} x {dpiY}");
    }

    [Fact]
    public void No_monitor_is_answered_with_an_error()
    {
        Assert.NotEqual(0, Shcore.GetDpiForMonitor(IntPtr.Zero, Shcore.MDT_EFFECTIVE_DPI, out _, out _));
    }
}
