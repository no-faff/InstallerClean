using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using InstallerClean.Interop.Native;
using InstallerClean.Models;

namespace InstallerClean.Helpers;

/// <summary>
/// The main window's size and place between launches: read with GetWindowPlacement as it
/// closes, and given back with SetWindowPlacement, called twice, before it is next shown.
///
/// WINDOWPLACEMENT holds a window's place in workspace coordinates, which Microsoft's
/// WINDOWPLACEMENT page says take the taskbar's place and size into account. WPF converts
/// them to screen coordinates by where the work area of the window's monitor starts inside
/// that monitor (Window.TransformWorkAreaScreenArea), and so does this. The place is stored
/// in screen coordinates, so it does not depend on where the taskbar is at the next launch.
///
/// Microsoft's SetWindowPlacement page says Windows moves a window that a placement would
/// leave completely off the screen to where it can be seen. A place partly off the screen,
/// or larger than the work area it now opens on, as a smaller monitor or one unplugged
/// since can leave it, is held inside the work area of the monitor it lands on here: made
/// no larger than the work area, then moved inside it. That is done before the window is
/// shown, so the window opens there.
/// </summary>
internal static class RememberedPlacement
{
    /// <summary>
    /// The largest width, height or distance from the screen's origin a stored place may
    /// have, in device pixels. Anything beyond it is not a place a window was ever in.
    /// </summary>
    private const int Largest = 100_000;

    /// <summary>
    /// <paramref name="window"/>'s place when neither minimised nor maximised, in screen
    /// coordinates, and whether it opens maximised (<see cref="OpensMaximised"/>). Null where
    /// Windows does not give the placement.
    /// </summary>
    public static WindowPlacement? Read(Window window)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        var placement = new User32.WINDOWPLACEMENT { length = Marshal.SizeOf(typeof(User32.WINDOWPLACEMENT)) };
        if (hwnd == IntPtr.Zero || !User32.GetWindowPlacement(hwnd, ref placement))
            return null;

        var (dx, dy) = WorkspaceOffset(User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST));
        var screen = Shifted(placement.rcNormalPosition, dx, dy);
        return new WindowPlacement
        {
            Left = screen.Left,
            Top = screen.Top,
            Right = screen.Right,
            Bottom = screen.Bottom,
            Maximised = OpensMaximised(placement.showCmd, placement.flags),
        };
    }

    /// <summary>
    /// Whether a window whose placement has the show state <paramref name="showCmd"/> and the
    /// flags <paramref name="flags"/> opens maximised next time: where it is maximised, and
    /// where it is minimised and would come back maximised, as Windows restores it. A window
    /// minimised from its ordinary size opens at that size.
    /// </summary>
    internal static bool OpensMaximised(int showCmd, uint flags)
        => showCmd == User32.SW_SHOWMAXIMIZED
            || (showCmd == User32.SW_SHOWMINIMIZED && (flags & User32.WPF_RESTORETOMAXIMIZED) != 0);

    /// <summary>
    /// Gives <paramref name="window"/>, which has its handle and is not yet shown,
    /// <paramref name="place"/> held inside the work area of the monitor it lands on
    /// (<see cref="InsideWorkArea"/>), leaving it hidden. False where Windows gives no
    /// account of that monitor or refuses the placement, and the window is then left as it was,
    /// or, where only the second of the two calls is refused, where the first put it.
    ///
    /// The window's MinWidth and MinHeight are lowered first where the place is smaller:
    /// they were taken against the monitor under the pointer, and Windows holds a window at
    /// its least size as SetWindowPlacement sizes it, so a least size larger than a smaller
    /// monitor's work area would carry the window past it. The place is converted at the
    /// larger of the window's scale and that monitor's, so the least size is no larger than
    /// the place at whichever of the two the window is drawn.
    /// </summary>
    public static bool Apply(Window window, User32.RECT place)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        var monitor = User32.MonitorFromRect(ref place, User32.MONITOR_DEFAULTTONEAREST);
        var info = new User32.MONITORINFO { cbSize = Marshal.SizeOf(typeof(User32.MONITORINFO)) };
        if (hwnd == IntPtr.Zero || monitor == IntPtr.Zero || !User32.GetMonitorInfo(monitor, ref info))
            return false;

        var inside = InsideWorkArea(place, info.rcWork);
        var windowScale = VisualTreeHelper.GetDpi(window);
        var scaleX = windowScale.DpiScaleX;
        var scaleY = windowScale.DpiScaleY;
        if (Shcore.GetDpiForMonitor(monitor, Shcore.MDT_EFFECTIVE_DPI, out var dpiX, out var dpiY) == 0
            && dpiX > 0 && dpiY > 0)
        {
            scaleX = Math.Max(scaleX, dpiX / 96.0);
            scaleY = Math.Max(scaleY, dpiY / 96.0);
        }
        window.MinWidth = Math.Min(window.MinWidth, (inside.Right - inside.Left) / scaleX);
        window.MinHeight = Math.Min(window.MinHeight, (inside.Bottom - inside.Top) / scaleY);

        var placement = new User32.WINDOWPLACEMENT
        {
            length = Marshal.SizeOf(typeof(User32.WINDOWPLACEMENT)),
            showCmd = User32.SW_HIDE,
            rcNormalPosition = Shifted(inside,
                -(info.rcWork.Left - info.rcMonitor.Left), -(info.rcWork.Top - info.rcMonitor.Top)),
        };

        // TWO CALLS, so that the window takes the size asked for on a screen of any scale.
        // Its handle is made on the screen under the pointer. Where the place is on a screen
        // at another scale, the first call changes the window's DPI, and the window answers
        // that change by scaling its size by the ratio of the two scales. The second call
        // places a window already at the new DPI, so nothing scales it. Both calls are
        // needed: the first is what changes the DPI, and the second is what sets the size.
        if (!User32.SetWindowPlacement(hwnd, ref placement))
            return false;
        return User32.SetWindowPlacement(hwnd, ref placement);
    }

    /// <summary>
    /// The place <paramref name="stored"/> holds, or null where there is none or it could not
    /// be a window's: an edge not past the one opposite it, or a width, a height or a
    /// distance from the screen's origin beyond <see cref="Largest"/>.
    /// </summary>
    internal static User32.RECT? Accepted(WindowPlacement? stored)
    {
        if (stored is null)
            return null;

        var width = (long)stored.Right - stored.Left;
        var height = (long)stored.Bottom - stored.Top;
        if (width <= 0 || height <= 0 || width > Largest || height > Largest
            || stored.Left < -Largest || stored.Left > Largest
            || stored.Top < -Largest || stored.Top > Largest)
            return null;

        return new User32.RECT { Left = stored.Left, Top = stored.Top, Right = stored.Right, Bottom = stored.Bottom };
    }

    /// <summary>
    /// <paramref name="place"/> made no wider or taller than <paramref name="work"/>, keeping
    /// its top-left corner, then moved so every edge is inside it, the left and top edges
    /// winning, so the title bar is on the screen. A place already inside is unchanged.
    /// </summary>
    internal static User32.RECT InsideWorkArea(User32.RECT place, User32.RECT work)
    {
        var width = Math.Min(place.Right - place.Left, work.Right - work.Left);
        var height = Math.Min(place.Bottom - place.Top, work.Bottom - work.Top);
        var left = Math.Max(work.Left, Math.Min(place.Left, work.Right - width));
        var top = Math.Max(work.Top, Math.Min(place.Top, work.Bottom - height));
        return new User32.RECT { Left = left, Top = top, Right = left + width, Bottom = top + height };
    }

    /// <summary><paramref name="rectangle"/> moved by <paramref name="dx"/> across and <paramref name="dy"/> down.</summary>
    internal static User32.RECT Shifted(User32.RECT rectangle, int dx, int dy)
        => new()
        {
            Left = rectangle.Left + dx,
            Top = rectangle.Top + dy,
            Right = rectangle.Right + dx,
            Bottom = rectangle.Bottom + dy,
        };

    /// <summary>
    /// How far workspace coordinates on <paramref name="monitor"/> are from screen
    /// coordinates: where its work area starts inside it. Zero where Windows gives no
    /// account of the monitor.
    /// </summary>
    private static (int X, int Y) WorkspaceOffset(IntPtr monitor)
    {
        var info = new User32.MONITORINFO { cbSize = Marshal.SizeOf(typeof(User32.MONITORINFO)) };
        if (monitor == IntPtr.Zero || !User32.GetMonitorInfo(monitor, ref info))
            return (0, 0);
        return (info.rcWork.Left - info.rcMonitor.Left, info.rcWork.Top - info.rcMonitor.Top);
    }
}
