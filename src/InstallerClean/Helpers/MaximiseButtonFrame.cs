using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using InstallerClean.Controls;
using InstallerClean.Interop.Native;

namespace InstallerClean.Helpers;

/// <summary>
/// Makes a window's own Maximise caption button the one Windows treats as its maximise
/// box, so Windows 11 shows its Snap layouts when the pointer rests on it. Windows asks
/// the window what lies under the pointer with WM_NCHITTEST and shows the layouts over the
/// part answered HTMAXBUTTON; a window with custom chrome answers HTCLIENT or HTCAPTION
/// there unless told otherwise.
///
/// Over the part answered HTMAXBUTTON the pointer's messages are the frame's (WM_NC*),
/// not the client area's, so WPF raises no mouse events for the button and Windows'
/// default handling of a press there would act on the maximise box itself. This handles
/// those messages for the button: the pointer moving over it and leaving it set its hover
/// look, a press sets its pressed look, and a release over it clicks it. The window is
/// maximised or restored by the button's own Click, as a click inside the client area
/// would do. Nothing here sizes or moves the window.
/// </summary>
internal static class MaximiseButtonFrame
{
    /// <summary>
    /// Answers HTMAXBUTTON over <paramref name="button"/> for <paramref name="window"/>, and
    /// carries the frame's pointer messages over it to the button.
    ///
    /// The window's <see cref="System.Windows.Shell.WindowChrome"/> answers WM_NCHITTEST
    /// itself and marks it handled, so this hook must run ahead of the chrome's. An
    /// HwndSource runs the hook added last first, and the chrome adds its hook as the window
    /// gets its handle, so this one is added on a later dispatcher pass than that, as
    /// <see cref="WindowChromeExtensions.EnableAltSpaceSystemMenu"/> adds its own.
    /// </summary>
    public static void ServeMaximiseButton(this Window window, CaptionMaximiseButton button)
    {
        var tracking = false;

        void Leave()
        {
            tracking = false;
            button.IsPointerOver = false;
            button.IsHeld = false;
        }

        IntPtr OnMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            switch (msg)
            {
                case User32.WM_NCHITTEST:
                    if (IsOverButton(button, lParam))
                    {
                        handled = true;
                        return new IntPtr(User32.HTMAXBUTTON);
                    }
                    break;

                case User32.WM_NCMOUSEMOVE:
                    if (wParam.ToInt64() == User32.HTMAXBUTTON)
                    {
                        button.IsPointerOver = true;
                        // Windows sends WM_NCMOUSELEAVE only to a window that asked for it,
                        // and once per request.
                        if (!tracking)
                            tracking = User32.TrackMouseEvent(User32.TRACKMOUSEEVENT.LeaveNonClient(hwnd));
                        handled = true;
                    }
                    else
                    {
                        button.IsPointerOver = false;
                        button.IsHeld = false;
                    }
                    break;

                case User32.WM_NCMOUSELEAVE:
                    Leave();
                    break;

                case User32.WM_MOUSEMOVE:
                    if (button.IsPointerOver || button.IsHeld)
                    {
                        button.IsPointerOver = false;
                        button.IsHeld = false;
                    }
                    break;

                case User32.WM_NCLBUTTONDOWN:
                case User32.WM_NCLBUTTONDBLCLK:
                    if (wParam.ToInt64() == User32.HTMAXBUTTON)
                    {
                        button.IsHeld = true;
                        handled = true;
                    }
                    break;

                case User32.WM_NCLBUTTONUP:
                    if (wParam.ToInt64() == User32.HTMAXBUTTON)
                    {
                        var held = button.IsHeld;
                        button.IsHeld = false;
                        handled = true;
                        if (held && button.IsEnabled)
                            button.ClickFromFrame();
                    }
                    else
                    {
                        button.IsHeld = false;
                    }
                    break;
            }
            return IntPtr.Zero;
        }

        HwndSourceHook hook = OnMessage;
        void AddAfterTheChrome() => window.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(() =>
            (PresentationSource.FromVisual(window) as HwndSource)?.AddHook(hook)));
        if (PresentationSource.FromVisual(window) is not null)
            AddAfterTheChrome();
        else
            window.SourceInitialized += (_, _) => AddAfterTheChrome();
    }

    /// <summary>
    /// Whether the screen point a WM_NCHITTEST carries in <paramref name="lParam"/> lies on
    /// <paramref name="button"/> as it is drawn. False for a button not shown.
    /// </summary>
    private static bool IsOverButton(FrameworkElement button, IntPtr lParam)
    {
        if (!button.IsVisible || button.ActualWidth <= 0 || button.ActualHeight <= 0
            || PresentationSource.FromVisual(button) is null)
            return false;

        // PointToScreen gives device pixels, the units the message carries.
        var topLeft = button.PointToScreen(new Point(0, 0));
        var bottomRight = button.PointToScreen(new Point(button.ActualWidth, button.ActualHeight));
        var (x, y) = ScreenPoint(lParam);
        return Within(x, y, topLeft.X, topLeft.Y, bottomRight.X, bottomRight.Y);
    }

    /// <summary>
    /// The x and y of a screen point packed into a message's lParam, each a signed 16-bit
    /// value: a point on a monitor left of or above the primary one is negative.
    /// </summary>
    internal static (int X, int Y) ScreenPoint(IntPtr lParam)
    {
        var packed = unchecked((int)lParam.ToInt64());
        return ((short)(packed & 0xFFFF), (short)((packed >> 16) & 0xFFFF));
    }

    /// <summary>
    /// Whether the point <paramref name="x"/>, <paramref name="y"/> lies in the rectangle
    /// from <paramref name="left"/>, <paramref name="top"/> (inside) to
    /// <paramref name="right"/>, <paramref name="bottom"/> (outside).
    /// </summary>
    internal static bool Within(int x, int y, double left, double top, double right, double bottom)
        => x >= left && x < right && y >= top && y < bottom;
}
