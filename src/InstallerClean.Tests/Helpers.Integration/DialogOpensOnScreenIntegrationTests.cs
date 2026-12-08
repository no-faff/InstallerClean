using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Shell;
using System.Windows.Threading;
using InstallerClean.Helpers;
using InstallerClean.Interop.Native;
using InstallerClean.Tests.Themes;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// A dialog centred on an owner that stands past the bottom right of the work area opens
/// wholly inside it, on the primary monitor: WPF's CenterOwner places it, and its size is
/// held to the work area, by <see cref="DetailWindowSizing.KeepCardInsideWorkArea"/> for a
/// dialog that sizes to its card, and by a MaxHeight for one that sizes its height as About
/// does. Each carries the window chrome the app's dialogs of its kind do. Content far
/// taller than the screen stands for large text on a small one. Windows only: it shows
/// windows.
/// </summary>
public class DialogOpensOnScreenIntegrationTests
{
    [Theory]
    [InlineData(150)]
    [InlineData(5000)]
    public void A_card_dialog_opens_inside_the_work_area(double contentHeight) =>
        OpensInside(contentHeight, dialog =>
        {
            var card = new Border { Child = Scrolling(contentHeight) };
            dialog.SizeToContent = SizeToContent.WidthAndHeight;
            dialog.WindowStyle = WindowStyle.None;
            dialog.AllowsTransparency = true;
            WindowChrome.SetWindowChrome(dialog, new WindowChrome
            {
                CaptionHeight = 0,
                GlassFrameThickness = new Thickness(0),
                ResizeBorderThickness = new Thickness(0),
            });
            dialog.Content = card;
            dialog.KeepCardInsideWorkArea(card, minimumWidth: 440, maximumWidth: 520);
        });

    [Theory]
    [InlineData(150)]
    [InlineData(5000)]
    public void A_dialog_sized_to_its_height_opens_inside_the_work_area(double contentHeight) =>
        OpensInside(contentHeight, dialog =>
        {
            dialog.SizeToContent = SizeToContent.Height;
            dialog.Width = 500;
            dialog.MinHeight = DetailWindowSizing.ClampHeightToWorkArea(null, 400, 0);
            dialog.MaxHeight = DetailWindowSizing.WorkAreaHeightLimit(null);
            WindowChrome.SetWindowChrome(dialog, new WindowChrome
            {
                CaptionHeight = 32,
                GlassFrameThickness = new Thickness(-1),
                ResizeBorderThickness = new Thickness(0),
            });
            dialog.Content = Scrolling(contentHeight);
        });

    private static ScrollViewer Scrolling(double contentHeight) => new()
    {
        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
        Content = new Border { Height = contentHeight },
    };

    private static void OpensInside(double contentHeight, Action<Window> build)
    {
        LooseXaml.OnStaThread(() =>
        {
            var work = SystemParameters.WorkArea;
            var owner = new Window
            {
                Width = 600,
                Height = 400,
                ShowInTaskbar = false,
                ShowActivated = false,
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = work.Right - 200,
                Top = work.Bottom - 150,
            };
            Window? dialog = null;
            try
            {
                owner.Show();
                dialog = new Window
                {
                    Owner = owner,
                    ResizeMode = ResizeMode.NoResize,
                    ShowInTaskbar = false,
                    ShowActivated = false,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                };
                build(dialog);
                dialog.Show();
                RunUntilIdle();

                var hwnd = new WindowInteropHelper(dialog).Handle;
                Assert.True(User32.GetWindowRect(hwnd, out var now));
                var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
                var info = new User32.MONITORINFO { cbSize = Unsafe.SizeOf<User32.MONITORINFO>() };
                Assert.True(User32.GetMonitorInfo(monitor, ref info));

                Assert.True(now.Left >= info.rcWork.Left && now.Top >= info.rcWork.Top
                        && now.Right <= info.rcWork.Right && now.Bottom <= info.rcWork.Bottom,
                    $"content {contentHeight}: dialog ({now.Left},{now.Top})-({now.Right},{now.Bottom}), work area ({info.rcWork.Left},{info.rcWork.Top})-({info.rcWork.Right},{info.rcWork.Bottom})");
            }
            finally
            {
                dialog?.Close();
                owner.Close();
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
