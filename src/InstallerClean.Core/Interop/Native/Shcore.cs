using System.Runtime.InteropServices;

namespace InstallerClean.Interop.Native;

/// <summary>
/// P/Invoke surface for shcore.dll. Used by DetailWindowSizing for the display scale of
/// the monitor a window's work area belongs to.
/// </summary>
internal static class Shcore
{
    private const string Library = "shcore.dll";

    /// <summary>
    /// The dots per inch of <paramref name="hmonitor"/>, across and down, of the kind
    /// <paramref name="dpiType"/> names. Answers S_OK (0) where it filled both, and an
    /// error HRESULT otherwise. The answer does not depend on any window, so it holds for a
    /// window that has not yet been told it is on that monitor. It depends on the calling
    /// thread's DPI awareness: a per-monitor aware caller, as the window's process is, gets
    /// the monitor's own scale, a system aware one the system's, and an unaware one 96.
    /// </summary>
    [DllImport(Library, EntryPoint = "GetDpiForMonitor", ExactSpelling = true)]
    public static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);

    /// <summary>
    /// MDT_EFFECTIVE_DPI: for a per-monitor aware caller, the scale the person chose for the
    /// monitor in Settings, the one a per-monitor aware window on it is drawn at.
    /// </summary>
    public const int MDT_EFFECTIVE_DPI = 0;
}
