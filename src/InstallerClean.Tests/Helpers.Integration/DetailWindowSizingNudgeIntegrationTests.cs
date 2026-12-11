using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Threading;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Tests.Themes;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// <see cref="DetailWindowSizing.NudgeIntoWorkAreaWhenResized"/> on real windows that size
/// to their content, shown on the primary monitor: a wider Width, or taller content, set
/// while one is shown carries it past the work area, and it takes the new size and is moved
/// back inside. The same where the size Windows restores a minimised window to has grown.
/// Windows only: it shows windows.
/// </summary>
public class DetailWindowSizingNudgeIntegrationTests
{
    [Fact]
    public void A_shown_window_widened_past_the_work_area_keeps_its_new_width_and_is_moved_back_inside()
    {
        LooseXaml.OnStaThread(() =>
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
            try
            {
                window.Show();
                RunUntilIdle();

                window.Width = 500;
                RunUntilIdle();

                var hwnd = new WindowInteropHelper(window).Handle;
                Assert.True(User32.GetWindowRect(hwnd, out var now));
                var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
                var info = new User32.MONITORINFO { cbSize = System.Runtime.CompilerServices.Unsafe.SizeOf<User32.MONITORINFO>() };
                Assert.True(User32.GetMonitorInfo(monitor, ref info));

                Assert.Equal(500.0, window.ActualWidth);
                Assert.True(now.Right <= info.rcWork.Right && now.Left >= info.rcWork.Left,
                    $"window ({now.Left},{now.Top})-({now.Right},{now.Bottom}), work area ({info.rcWork.Left},{info.rcWork.Top})-({info.rcWork.Right},{info.rcWork.Bottom})");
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
                var (before, _) = RectangleAndWorkArea(window);
                SystemCommand(hwnd, SC_MINIMIZE);
                Assert.Equal(WindowState.Minimized, window.WindowState);

                WidenRestoreSize(hwnd, Widening);

                SystemCommand(hwnd, SC_RESTORE);
                Assert.Equal(WindowState.Normal, window.WindowState);

                var (now, work) = RectangleAndWorkArea(window);
                AssertCameBackWider(before, now);
                Assert.True(now.Right <= work.Right && now.Left >= work.Left, Describe(now, work));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void A_window_widened_while_minimised_and_brought_back_by_the_app_is_moved_back_inside()
    {
        LooseXaml.OnStaThread(() =>
        {
            var window = NearTheRightEdge();
            try
            {
                window.Show();
                RunUntilIdle();
                var hwnd = new WindowInteropHelper(window).Handle;
                var (before, _) = RectangleAndWorkArea(window);
                SystemCommand(hwnd, SC_MINIMIZE);
                Assert.Equal(WindowState.Minimized, window.WindowState);

                WidenRestoreSize(hwnd, Widening);

                window.WindowState = WindowState.Normal;
                RunUntilIdle();

                var (now, work) = RectangleAndWorkArea(window);
                AssertCameBackWider(before, now);
                Assert.True(now.Right <= work.Right && now.Left >= work.Left, Describe(now, work));
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void A_window_brought_back_at_the_size_it_went_with_is_not_moved()
    {
        LooseXaml.OnStaThread(() =>
        {
            var window = NearTheRightEdge();
            try
            {
                window.Show();
                RunUntilIdle();
                var hwnd = new WindowInteropHelper(window).Handle;

                // Put past the work area's edge by hand, where it stands as long as it keeps
                // its size.
                window.Left = SystemParameters.WorkArea.Right - 100;
                RunUntilIdle();
                var (before, work) = RectangleAndWorkArea(window);
                Assert.True(before.Right > work.Right, Describe(before, work));

                SystemCommand(hwnd, SC_MINIMIZE);
                Assert.Equal(WindowState.Minimized, window.WindowState);
                SystemCommand(hwnd, SC_RESTORE);
                Assert.Equal(WindowState.Normal, window.WindowState);

                var (after, _) = RectangleAndWorkArea(window);
                Assert.Equal(before.Left, after.Left);
                Assert.Equal(before.Top, after.Top);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Fact]
    public void A_shown_window_whose_content_grows_follows_it_and_ends_inside_the_work_area()
    {
        LooseXaml.OnStaThread(() =>
        {
            // Set up as the main window is: its height follows its content, up to a greatest
            // height on its root grid, and it cannot be resized.
            var work = SystemParameters.WorkArea;
            var page = new Border { Height = 150 };
            var root = new Grid { MaxHeight = work.Height - 24 };
            root.Children.Add(page);
            var window = new Window
            {
                SizeToContent = SizeToContent.Height,
                Width = 300,
                WindowStyle = WindowStyle.None,
                ResizeMode = ResizeMode.NoResize,
                ShowInTaskbar = false,
                ShowActivated = false,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                Content = root,
            };
            window.CentreInWorkAreaWhenFirstShown();
            window.NudgeIntoWorkAreaWhenResized();
            try
            {
                window.Show();
                RunUntilIdle();
                window.Top = work.Bottom - 160;
                RunUntilIdle();

                page.Height = 400;
                RunUntilIdle();

                var hwnd = new WindowInteropHelper(window).Handle;
                Assert.True(User32.GetWindowRect(hwnd, out var now));
                var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
                var info = new User32.MONITORINFO { cbSize = System.Runtime.CompilerServices.Unsafe.SizeOf<User32.MONITORINFO>() };
                Assert.True(User32.GetMonitorInfo(monitor, ref info));

                Assert.Equal(400.0, window.ActualHeight);
                Assert.True(now.Bottom <= info.rcWork.Bottom && now.Top >= info.rcWork.Top,
                    $"window ({now.Left},{now.Top})-({now.Right},{now.Bottom}), work area ({info.rcWork.Left},{info.rcWork.Top})-({info.rcWork.Right},{info.rcWork.Bottom})");
            }
            finally
            {
                window.Close();
            }
        });
    }

    // Further than the 20 units the window stands inside the work area's right edge.
    private const int Widening = 200;

    private const uint SW_SHOWMINNOACTIVE = 7;

    [StructLayout(LayoutKind.Sequential)]
    private struct WINDOWPLACEMENT
    {
        public uint length;
        public uint flags;
        public uint showCmd;
        public User32.POINT ptMinPosition;
        public User32.POINT ptMaxPosition;
        public User32.RECT rcNormalPosition;
    }

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

    [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

    /// <summary>
    /// Makes the rectangle Windows restores a minimised window to <paramref name="pixels"/>
    /// wider, and leaves the window minimised.
    /// </summary>
    private static void WidenRestoreSize(IntPtr hwnd, int pixels)
    {
        var placement = new WINDOWPLACEMENT { length = (uint)Marshal.SizeOf<WINDOWPLACEMENT>() };
        Assert.True(GetWindowPlacement(hwnd, ref placement));
        placement.showCmd = SW_SHOWMINNOACTIVE;
        placement.rcNormalPosition.Right += pixels;
        Assert.True(SetWindowPlacement(hwnd, ref placement));
        RunUntilIdle();
    }

    /// <summary>
    /// That the window did come back <see cref="Widening"/> pixels wider than it went. Without
    /// it a window restored at the width it had would sit inside the work area with nothing
    /// having moved it.
    /// </summary>
    private static void AssertCameBackWider(User32.RECT before, User32.RECT after) =>
        Assert.Equal(before.Right - before.Left + Widening, after.Right - after.Left);

    // The system commands the taskbar button and the title bar's Minimise send.
    private const int SC_MINIMIZE = 0xF020;
    private const int SC_RESTORE = 0xF120;

    private static void SystemCommand(IntPtr hwnd, int command)
    {
        Assert.True(User32.PostMessage(hwnd, User32.WM_SYSCOMMAND, (IntPtr)command, IntPtr.Zero));
        RunUntilIdle();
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

    private static (User32.RECT Window, User32.RECT Work) RectangleAndWorkArea(Window window)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        Assert.True(User32.GetWindowRect(hwnd, out var now));
        var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
        var info = new User32.MONITORINFO { cbSize = System.Runtime.CompilerServices.Unsafe.SizeOf<User32.MONITORINFO>() };
        Assert.True(User32.GetMonitorInfo(monitor, ref info));
        return (now, info.rcWork);
    }

    private static string Describe(User32.RECT window, User32.RECT work) =>
        $"window ({window.Left},{window.Top})-({window.Right},{window.Bottom}), work area ({work.Left},{work.Top})-({work.Right},{work.Bottom})";

    /// <summary>Runs the thread's dispatcher until everything queued above idle has run.</summary>
    private static void RunUntilIdle()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }
}
