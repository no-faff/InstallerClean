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
/// back inside. Windows only: it shows windows.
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

    /// <summary>Runs the thread's dispatcher until everything queued above idle has run.</summary>
    private static void RunUntilIdle()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }
}
