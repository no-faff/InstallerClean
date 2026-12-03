using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Tests.Themes;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// <see cref="DetailWindowSizing.NudgeIntoWorkAreaWhenResized"/> on a real window that sizes
/// to its content, shown on the primary monitor near the work area's right edge: a wider
/// Width carries its right edge past the work area, and the window keeps the new width and is
/// moved back inside, whether the Width is set while it is shown or while it is minimised and
/// the window is then brought back the way the taskbar brings it back. Windows only: it shows
/// a window.
/// </summary>
public class DetailWindowSizingNudgeIntegrationTests
{
    private const int SC_MINIMIZE = 0xF020;
    private const int SC_RESTORE = 0xF120;

    [Fact]
    public void A_shown_window_widened_past_the_work_area_keeps_its_new_width_and_is_moved_back_inside()
    {
        LooseXaml.OnStaThread(() =>
        {
            var window = NearTheRightEdge();
            try
            {
                window.Show();
                RunUntilIdle();

                window.Width = 500;
                RunUntilIdle();

                AssertWideAndInside(window);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void A_window_widened_while_minimised_and_brought_back_from_the_taskbar_is_moved_back_inside()
    {
        LooseXaml.OnStaThread(() =>
        {
            var window = NearTheRightEdge();
            try
            {
                window.Show();
                RunUntilIdle();
                var hwnd = new WindowInteropHelper(window).Handle;

                // The system command the taskbar button and the title bar's Minimise send.
                Assert.True(User32.PostMessage(hwnd, User32.WM_SYSCOMMAND, (IntPtr)SC_MINIMIZE, IntPtr.Zero));
                RunUntilIdle();
                Assert.Equal(WindowState.Minimized, window.WindowState);

                window.Width = 500;
                RunUntilIdle();

                // The system command the taskbar button sends to bring a minimised window back.
                Assert.True(User32.PostMessage(hwnd, User32.WM_SYSCOMMAND, (IntPtr)SC_RESTORE, IntPtr.Zero));
                RunUntilIdle();
                Assert.Equal(WindowState.Normal, window.WindowState);

                AssertWideAndInside(window);
            }
            finally
            {
                window.Close();
            }
        });
    }

    /// <summary>
    /// A window 300 wide that sizes its height to its content, its right edge 20 units inside
    /// the primary work area's, with the nudge hooked up.
    /// </summary>
    private static Window NearTheRightEdge()
    {
        var work = SystemParameters.WorkArea;
        var window = new Window
        {
            SizeToContent = SizeToContent.Height,
            Width = 300,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = work.Right - 320,
            Top = work.Top + 20,
            Content = new Border { Height = 150 },
        };
        window.NudgeIntoWorkAreaWhenResized();
        return window;
    }

    /// <summary>The window is 500 wide and its rectangle is inside its monitor's work area.</summary>
    private static void AssertWideAndInside(Window window)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        Assert.True(User32.GetWindowRect(hwnd, out var now));
        var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
        var info = new User32.MONITORINFO { cbSize = System.Runtime.CompilerServices.Unsafe.SizeOf<User32.MONITORINFO>() };
        Assert.True(User32.GetMonitorInfo(monitor, ref info));

        Assert.Equal(500.0, window.ActualWidth);
        Assert.True(now.Right <= info.rcWork.Right && now.Left >= info.rcWork.Left,
            $"window ({now.Left},{now.Top})-({now.Right},{now.Bottom}), work area ({info.rcWork.Left},{info.rcWork.Top})-({info.rcWork.Right},{info.rcWork.Bottom})");
    }

    /// <summary>Runs the thread's dispatcher until everything queued above idle has run.</summary>
    private static void RunUntilIdle()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }
}
