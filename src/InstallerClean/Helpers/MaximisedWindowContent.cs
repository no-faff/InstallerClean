using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using InstallerClean.Interop.Native;

namespace InstallerClean.Helpers;

/// <summary>
/// Holds a window's content inside the work area while the window is maximised.
/// </summary>
internal static class MaximisedWindowContent
{
    /// <summary>
    /// Gives <paramref name="content"/> a margin, while <paramref name="window"/> is maximised,
    /// of however far the window's rectangle reaches past its monitor's work area on each side,
    /// and no margin otherwise. Windows sizes a maximised window to the work area with its
    /// frame outside it; a window whose <see cref="System.Windows.Shell.WindowChrome"/> makes
    /// the frame part of the client area would otherwise draw its caption buttons and its
    /// bottom row partly off the screen. Taken again whenever the window's state, size or
    /// display scale changes, as each can move the edges. Only the content's margin changes:
    /// the window keeps the size and place Windows gives it.
    /// </summary>
    public static void KeepContentInWorkAreaWhenMaximised(this Window window, FrameworkElement content)
    {
        void Apply()
        {
            var hwnd = new WindowInteropHelper(window).Handle;
            if (window.WindowState == WindowState.Maximized
                && hwnd != IntPtr.Zero
                && User32.GetWindowRect(hwnd, out var rectangle)
                && DetailWindowSizing.TryWorkAreaInPixels(hwnd, out var work))
            {
                var scale = VisualTreeHelper.GetDpi(window);
                content.Margin = Overhang(rectangle, work, scale.DpiScaleX, scale.DpiScaleY);
            }
            else
            {
                content.Margin = new Thickness(0);
            }
        }

        window.StateChanged += (_, _) => Apply();
        window.SizeChanged += (_, _) => Apply();
        window.DpiChanged += (_, _) => Apply();
    }

    /// <summary>
    /// How far <paramref name="window"/> reaches past <paramref name="work"/> on each side, both
    /// in device pixels, in device-independent units at the scale
    /// <paramref name="scaleX"/> by <paramref name="scaleY"/>. A side inside the work area
    /// gives zero.
    /// </summary>
    internal static Thickness Overhang(User32.RECT window, User32.RECT work, double scaleX, double scaleY)
        => new(
            Math.Max(0, work.Left - window.Left) / scaleX,
            Math.Max(0, work.Top - window.Top) / scaleY,
            Math.Max(0, window.Right - work.Right) / scaleX,
            Math.Max(0, window.Bottom - work.Bottom) / scaleY);
}
