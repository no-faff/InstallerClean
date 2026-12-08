using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Tests.Themes;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// <see cref="RememberedPlacement.Apply"/> on a real hidden window on the primary monitor.
/// Windows only: it makes a window.
/// </summary>
public class RememberedPlacementApplyIntegrationTests
{
    private const int WM_WINDOWPOSCHANGED = 0x0047;
    private const uint SWP_NOMOVE = 0x0002;
    private const uint SWP_NOZORDER = 0x0004;
    private const uint SWP_NOACTIVATE = 0x0010;

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);

    [Fact]
    public void A_hidden_window_takes_the_place_asked_for()
    {
        WithHiddenWindow((window, hwnd, place) =>
        {
            Assert.True(RememberedPlacement.Apply(window, place));

            AssertAt(hwnd, place);
        });
    }

    /// <summary>
    /// A move onto a screen at another scale resizes the window from inside the call that
    /// moved it. The hook here does the same once, the first time the window takes the size
    /// asked for, so the test needs only one screen.
    /// </summary>
    [Fact]
    public void A_window_resized_while_it_is_being_placed_still_takes_the_place_asked_for()
    {
        WithHiddenWindow((window, hwnd, place) =>
        {
            var resized = ResizeOnceWhenAt(hwnd, place);

            Assert.True(RememberedPlacement.Apply(window, place));

            Assert.True(resized(), "The hook never saw the window at the size asked for.");
            AssertAt(hwnd, place);
        });
    }

    /// <summary>
    /// The control for the test above: after one SetWindowPlacement call the hook's size
    /// stands, so only a later call can have put the window back.
    /// </summary>
    [Fact]
    public void One_placement_call_leaves_the_size_the_window_was_resized_to()
    {
        WithHiddenWindow((_, hwnd, place) =>
        {
            var resized = ResizeOnceWhenAt(hwnd, place);
            var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
            var info = new User32.MONITORINFO { cbSize = Marshal.SizeOf(typeof(User32.MONITORINFO)) };
            Assert.True(User32.GetMonitorInfo(monitor, ref info));
            var placement = new User32.WINDOWPLACEMENT
            {
                length = Marshal.SizeOf(typeof(User32.WINDOWPLACEMENT)),
                showCmd = User32.SW_HIDE,
                rcNormalPosition = RememberedPlacement.Shifted(place,
                    -(info.rcWork.Left - info.rcMonitor.Left), -(info.rcWork.Top - info.rcMonitor.Top)),
            };

            Assert.True(User32.SetWindowPlacement(hwnd, ref placement));

            Assert.True(resized(), "The hook never saw the window at the size asked for.");
            Assert.True(User32.GetWindowRect(hwnd, out var now));
            Assert.Equal((600, 450), (now.Right - now.Left, now.Bottom - now.Top));
        });
    }

    /// <summary>
    /// Makes <paramref name="hwnd"/> half as large again the first time it takes the size of
    /// <paramref name="place"/>. Returns whether it has.
    /// </summary>
    private static Func<bool> ResizeOnceWhenAt(IntPtr hwnd, User32.RECT place)
    {
        var width = place.Right - place.Left;
        var height = place.Bottom - place.Top;
        var resized = false;
        HwndSource.FromHwnd(hwnd)!.AddHook(
            (IntPtr h, int message, IntPtr wParam, IntPtr lParam, ref bool handled) =>
            {
                if (message == WM_WINDOWPOSCHANGED && !resized
                    && User32.GetWindowRect(h, out var now)
                    && now.Right - now.Left == width && now.Bottom - now.Top == height)
                {
                    resized = true;
                    SetWindowPos(h, IntPtr.Zero, 0, 0, width * 3 / 2, height * 3 / 2,
                        SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE);
                }

                return IntPtr.Zero;
            });
        return () => resized;
    }

    /// <summary>A window with its handle, not shown, and a place well inside the primary monitor's work area.</summary>
    private static void WithHiddenWindow(Action<Window, IntPtr, User32.RECT> body)
    {
        LooseXaml.OnStaThread(() =>
        {
            var window = new Window { ShowInTaskbar = false, ShowActivated = false };
            try
            {
                var hwnd = new WindowInteropHelper(window).EnsureHandle();
                var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
                var info = new User32.MONITORINFO { cbSize = Marshal.SizeOf(typeof(User32.MONITORINFO)) };
                Assert.True(User32.GetMonitorInfo(monitor, ref info));
                var left = info.rcWork.Left + 40;
                var top = info.rcWork.Top + 30;

                body(window, hwnd, new User32.RECT { Left = left, Top = top, Right = left + 400, Bottom = top + 300 });
            }
            finally
            {
                window.Close();
            }
        });
    }

    private static void AssertAt(IntPtr hwnd, User32.RECT place)
    {
        Assert.True(User32.GetWindowRect(hwnd, out var now));
        Assert.Equal((place.Left, place.Top, place.Right, place.Bottom), (now.Left, now.Top, now.Right, now.Bottom));
    }
}
