using System.Runtime.InteropServices;

namespace InstallerClean.Interop.Native;

/// <summary>
/// P/Invoke surface for user32.dll. Consumed by the WPF host's
/// WindowChromeExtensions (focus-visual suppression gate, the system menu),
/// DetailWindowSizing (the work area, and windows' rectangles and the messages
/// that change them), MaximiseButtonFrame (the main window's maximise box and
/// the pointer's messages over it), MaximisedWindowContent, App's single-instance
/// hand-off (foreground rights) and the folder picker (its owner window), and
/// by <see cref="WindowStation"/> for the command line.
/// </summary>
internal static class User32
{
    private const string Library = "user32.dll";

    /// <summary>
    /// Grants another process the right to take the foreground. Win32 gives that
    /// right only to the process the user last interacted with, so a running
    /// instance asked (by a second launch) to bring its window forward does not
    /// have it and its Activate() would only flash the taskbar button. The
    /// second instance, which the user has just launched, does have it, and hands
    /// it over with this before it signals and exits.
    ///
    /// ASFW_ANY rather than the first instance's PID: the second instance knows
    /// the first only through a named event, and the grant is consumed by the
    /// next foreground change either way.
    /// </summary>
    [DllImport(Library, EntryPoint = "AllowSetForegroundWindow", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool AllowSetForegroundWindow(uint dwProcessId);

    /// <summary>ASFW_ANY: any process may take the foreground.</summary>
    public const uint ASFW_ANY = 0xFFFFFFFF;

    /// <summary>
    /// HWND of the foreground window across the desktop, or zero if no
    /// window has activation. Called from the app's
    /// <c>WindowChromeExtensions.SuppressFocusVisualOnDeactivation</c>
    /// to gate focus-visual suppression on whether activation went to a
    /// window in another process: the call reads only the foreground
    /// HWND, never window text or a keystroke buffer.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetForegroundWindow", ExactSpelling = true)]
    public static extern IntPtr GetForegroundWindow();

    /// <summary>
    /// HWND of the active window attached to the calling thread's message queue, or
    /// zero if none is. The window app's folder picker opens owned by it, so the
    /// picker is modal to whichever of the app's windows the user was in.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetActiveWindow", ExactSpelling = true)]
    public static extern IntPtr GetActiveWindow();

    [DllImport(Library, EntryPoint = "GetWindowThreadProcessId", ExactSpelling = true)]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    /// <summary>Whether <paramref name="hWnd"/> names a window that exists.</summary>
    [DllImport(Library, EntryPoint = "IsWindow", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsWindow(IntPtr hWnd);

    /// <summary>
    /// The window's system menu, the one Alt+Space opens. With <paramref name="bRevert"/>
    /// false the window's own copy, which is what Windows shows.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetSystemMenu", ExactSpelling = true)]
    public static extern IntPtr GetSystemMenu(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bRevert);

    /// <summary>
    /// Shows <paramref name="hmenu"/> at the screen point in physical pixels and waits for
    /// the user. With TPM_RETURNCMD it returns the chosen item's command, or 0 where
    /// nothing was chosen, and sends the window nothing itself.
    /// </summary>
    [DllImport(Library, EntryPoint = "TrackPopupMenuEx", ExactSpelling = true, SetLastError = true)]
    public static extern uint TrackPopupMenuEx(IntPtr hmenu, uint uFlags, int x, int y, IntPtr hwnd, IntPtr lptpm);

    /// <summary>TPM_RETURNCMD: the chosen command comes back as the return value.</summary>
    public const uint TPM_RETURNCMD = 0x0100;

    /// <summary>TPM_LEFTBUTTON: the left mouse button chooses an item.</summary>
    public const uint TPM_LEFTBUTTON = 0x0000;

    /// <summary>TPM_RIGHTBUTTON: either mouse button chooses an item.</summary>
    public const uint TPM_RIGHTBUTTON = 0x0002;

    /// <summary>Puts a message on the window's queue and returns without waiting for it.</summary>
    [DllImport(Library, EntryPoint = "PostMessageW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    /// <summary>WM_SYSCOMMAND: a command from the window's system menu.</summary>
    public const uint WM_SYSCOMMAND = 0x0112;

    /// <summary>WM_NCRBUTTONUP: the right mouse button released outside the client area.</summary>
    public const int WM_NCRBUTTONUP = 0x00A5;

    /// <summary>HTCAPTION: the hit-test answer for the title bar.</summary>
    public const int HTCAPTION = 2;

    /// <summary>
    /// WM_NCHITTEST: Windows asks what part of the window lies under the screen point in
    /// lParam, which the answer names (HTCAPTION, HTMAXBUTTON and so on).
    /// </summary>
    public const int WM_NCHITTEST = 0x0084;

    /// <summary>
    /// HTMAXBUTTON: the hit-test answer for the maximise box. Windows 11 shows its Snap
    /// layouts over the part of a window answered with it.
    /// </summary>
    public const int HTMAXBUTTON = 9;

    /// <summary>WM_MOUSEMOVE: the pointer moved over the client area.</summary>
    public const int WM_MOUSEMOVE = 0x0200;

    /// <summary>WM_NCMOUSEMOVE: the pointer moved outside the client area; wParam is the hit-test answer there.</summary>
    public const int WM_NCMOUSEMOVE = 0x00A0;

    /// <summary>WM_NCLBUTTONDOWN: the left button pressed outside the client area; wParam is the hit-test answer there.</summary>
    public const int WM_NCLBUTTONDOWN = 0x00A1;

    /// <summary>WM_NCLBUTTONUP: the left button released outside the client area; wParam is the hit-test answer there.</summary>
    public const int WM_NCLBUTTONUP = 0x00A2;

    /// <summary>WM_NCLBUTTONDBLCLK: the second press of a double click outside the client area.</summary>
    public const int WM_NCLBUTTONDBLCLK = 0x00A3;

    /// <summary>
    /// WM_NCMOUSELEAVE: the pointer left the part of the window outside the client area.
    /// Sent once for each <see cref="TrackMouseEvent(ref TRACKMOUSEEVENT)"/> request that asks for it.
    /// </summary>
    public const int WM_NCMOUSELEAVE = 0x02A2;

    /// <summary>Asks Windows to send the window a message when the pointer leaves it.</summary>
    [DllImport(Library, EntryPoint = "TrackMouseEvent", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT lpEventTrack);

    /// <summary>Overload taking the request by value, for a caller holding no variable.</summary>
    public static bool TrackMouseEvent(TRACKMOUSEEVENT request) => TrackMouseEvent(ref request);

    [StructLayout(LayoutKind.Sequential)]
    public struct TRACKMOUSEEVENT
    {
        public int cbSize;
        public uint dwFlags;
        public IntPtr hwndTrack;
        public uint dwHoverTime;

        private const uint TME_LEAVE = 0x00000002;
        private const uint TME_NONCLIENT = 0x00000010;

        /// <summary>A request for WM_NCMOUSELEAVE when the pointer leaves <paramref name="hwnd"/>'s frame.</summary>
        public static TRACKMOUSEEVENT LeaveNonClient(IntPtr hwnd) => new()
        {
            cbSize = Marshal.SizeOf(typeof(TRACKMOUSEEVENT)),
            dwFlags = TME_LEAVE | TME_NONCLIENT,
            hwndTrack = hwnd,
        };
    }

    /// <summary>The pointer's position on the screen, in device pixels.</summary>
    [DllImport(Library, EntryPoint = "GetCursorPos", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetCursorPos(out POINT lpPoint);

    [StructLayout(LayoutKind.Sequential)]
    public struct POINT
    {
        public int X;
        public int Y;
    }

    /// <summary>The monitor holding the screen point, or with the flag below the nearest one.</summary>
    [DllImport(Library, EntryPoint = "MonitorFromPoint", ExactSpelling = true)]
    public static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

    /// <summary>The monitor with the largest part of the rectangle, or with the flag below the nearest one.</summary>
    [DllImport(Library, EntryPoint = "MonitorFromRect", ExactSpelling = true)]
    public static extern IntPtr MonitorFromRect(ref RECT lprc, uint dwFlags);

    /// <summary>
    /// The window's show state and its place when neither minimised nor maximised. For a
    /// top-level window without WS_EX_TOOLWINDOW the place is in workspace coordinates,
    /// which Microsoft's WINDOWPLACEMENT page says take the taskbar's place and size into
    /// account.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetWindowPlacement", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

    /// <summary>
    /// Sets the window's show state and its place when neither minimised nor maximised, in
    /// the coordinates <see cref="GetWindowPlacement"/> gives. Windows moves a window this
    /// would leave completely off the screen to where it can be seen.
    /// </summary>
    [DllImport(Library, EntryPoint = "SetWindowPlacement", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool SetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

    /// <summary>
    /// The placement GetWindowPlacement and SetWindowPlacement pass. winuser.h declares a
    /// further rcDevice member for the Macintosh build only, so on Windows the structure
    /// ends at rcNormalPosition, and <c>length</c> is that size.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct WINDOWPLACEMENT
    {
        public int length;
        public uint flags;
        public int showCmd;
        public POINT ptMinPosition;
        public POINT ptMaxPosition;
        public RECT rcNormalPosition;
    }

    /// <summary>SW_HIDE: a show state leaving the window hidden.</summary>
    public const int SW_HIDE = 0;

    /// <summary>SW_SHOWMINIMIZED: the show state of a minimised window.</summary>
    public const int SW_SHOWMINIMIZED = 2;

    /// <summary>SW_SHOWMAXIMIZED: the show state of a maximised window.</summary>
    public const int SW_SHOWMAXIMIZED = 3;

    /// <summary>
    /// WPF_RESTORETOMAXIMIZED: a WINDOWPLACEMENT flag saying a minimised window comes back
    /// maximised, as one minimised from maximised does. Meaningful only with
    /// <see cref="SW_SHOWMINIMIZED"/>.
    /// </summary>
    public const uint WPF_RESTORETOMAXIMIZED = 0x0002;

    /// <summary>The default handling Windows gives a message the window has not handled.</summary>
    [DllImport(Library, EntryPoint = "DefWindowProcW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    public static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    /// <summary>
    /// Monitor with the largest intersection with the window.
    /// MONITOR_DEFAULTTONEAREST maps a window that intersects no
    /// monitor to the nearest one, so the return is never zero for a
    /// valid HWND.
    /// </summary>
    [DllImport(Library, EntryPoint = "MonitorFromWindow", ExactSpelling = true)]
    public static extern IntPtr MonitorFromWindow(IntPtr hWnd, uint dwFlags);

    public const uint MONITOR_DEFAULTTONEAREST = 2;

    /// <summary>
    /// Fills <paramref name="lpmi"/> for the monitor. <c>cbSize</c>
    /// must hold the struct size before the call, per the Win32
    /// versioned-struct contract; with it zero the call fails and
    /// reports nothing through last-error.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetMonitorInfoW", CharSet = CharSet.Unicode, ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [StructLayout(LayoutKind.Sequential)]
    public struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        /// <summary>
        /// Work area: the monitor minus the taskbar and any app bars,
        /// in device pixels.
        /// </summary>
        public RECT rcWork;
        public uint dwFlags;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    /// <summary>
    /// The window's rectangle on the screen, frame included, in device pixels.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetWindowRect", ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    /// <summary>
    /// Whether the window is minimised, as Windows has it at the moment of the call.
    /// </summary>
    [DllImport(Library, EntryPoint = "IsIconic", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool IsIconic(IntPtr hWnd);

    /// <summary>
    /// WM_SIZE: the window's size has changed. Sent after the change, so the window's
    /// rectangle is already the new one; wParam says what kind of change it was.
    /// </summary>
    public const int WM_SIZE = 0x0005;

    /// <summary>SIZE_RESTORED, WM_SIZE's wParam for a size that is neither minimised nor maximised.</summary>
    public const int SIZE_RESTORED = 0;

    /// <summary>
    /// WM_ENTERSIZEMOVE: the person has started moving or sizing the window, by its caption,
    /// its border or the system menu. WM_EXITSIZEMOVE comes when they let go.
    /// </summary>
    public const int WM_ENTERSIZEMOVE = 0x0231;

    /// <summary>WM_EXITSIZEMOVE: the move or size WM_ENTERSIZEMOVE began has ended.</summary>
    public const int WM_EXITSIZEMOVE = 0x0232;

    /// <summary>
    /// WM_SHOWWINDOW: the window is about to be shown (wParam not zero) or hidden. Sent
    /// before the change. lParam is zero where a ShowWindow call sent it, and names the
    /// cause where something else did, such as the owner being minimised or restored.
    /// </summary>
    public const int WM_SHOWWINDOW = 0x0018;

    /// <summary>The window station the process is attached to.</summary>
    [DllImport(Library, EntryPoint = "GetProcessWindowStation", ExactSpelling = true)]
    public static extern IntPtr GetProcessWindowStation();

    /// <summary>
    /// Reads one kind of information about a window station or desktop object. Called
    /// with <see cref="UOI_FLAGS"/>, <paramref name="pvInfo"/> is a
    /// <see cref="USEROBJECTFLAGS"/> and <paramref name="nLength"/> its size.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetUserObjectInformationW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static extern bool GetUserObjectInformation(
        IntPtr hObj, int nIndex, ref USEROBJECTFLAGS pvInfo, uint nLength, out uint lpnLengthNeeded);

    /// <summary>UOI_FLAGS: the object's <see cref="USEROBJECTFLAGS"/>.</summary>
    public const int UOI_FLAGS = 1;

    /// <summary>WSF_VISIBLE: the window station can show windows to a user.</summary>
    public const int WSF_VISIBLE = 0x0001;

    [StructLayout(LayoutKind.Sequential)]
    public struct USEROBJECTFLAGS
    {
        public int fInherit;
        public int fReserved;
        public int dwFlags;
    }
}
