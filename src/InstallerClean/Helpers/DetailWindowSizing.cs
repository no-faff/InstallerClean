using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using InstallerClean.Interop.Native;

namespace InstallerClean.Helpers;

/// <summary>
/// Window sizing against the work area (the monitor minus the taskbar)
/// of the screen the app is on: startup heights for the detail windows,
/// MaxWidth / MaxHeight limits for the SizeToContent windows, and the
/// card widths of the dialogs that size to their card, so large OS text
/// scales grow them up to the screen and no further. A
/// fixed default cannot cover the range: a 1080p laptop at 150% scale
/// has roughly 672 device-independent units of work-area height, while
/// a 100% desktop has roughly 1030.
/// </summary>
internal static class DetailWindowSizing
{
    /// <summary>
    /// Gap kept between the window and the work-area edge so a clamped
    /// window never opens flush against the taskbar.
    /// </summary>
    private const double EdgeMargin = 24;

    /// <summary>
    /// <paramref name="preferred"/>, raised to <paramref name="minimum"/>
    /// and then held to the work-area height of the monitor hosting
    /// <paramref name="reference"/> (the primary monitor when the
    /// reference is null or has no handle yet). See <see cref="Within"/>.
    /// All values in device-independent units.
    /// </summary>
    public static double ClampHeightToWorkArea(Window? reference, double preferred, double minimum)
        => Within(preferred, minimum, WorkAreaHeightLimit(reference));

    /// <summary>
    /// Horizontal counterpart of
    /// <see cref="ClampHeightToWorkArea(Window?, double, double)"/>.
    /// </summary>
    public static double ClampWidthToWorkArea(Window? reference, double preferred, double minimum)
        => Within(preferred, minimum, WorkAreaWidthLimit(reference));

    /// <summary>
    /// <paramref name="preferred"/>, never below <paramref name="minimum"/>
    /// and never above <paramref name="limit"/>. Where the limit is under the
    /// minimum the limit wins, so a window sized through this is never larger
    /// than its work area, whatever minimum it asks for.
    /// </summary>
    public static double Within(double preferred, double minimum, double limit)
        => Math.Min(Math.Max(minimum, preferred), limit);

    /// <summary>
    /// Sizes a resizable window, before it is shown, to
    /// <paramref name="preferredWidth"/> by <paramref name="preferredHeight"/>
    /// held inside the work area of the monitor the main window is on. The window's MinWidth and MinHeight are
    /// lowered to that work area first where they exceed it, because WPF holds
    /// a window's Width and Height at its MinWidth and MinHeight; on a larger
    /// work area they keep the values the XAML gives them.
    /// </summary>
    public static void SizeWithinWorkArea(this Window window, double preferredWidth, double preferredHeight)
    {
        var reference = Application.Current?.MainWindow;
        window.MinWidth = Math.Min(window.MinWidth, WorkAreaWidthLimit(reference));
        window.MinHeight = Math.Min(window.MinHeight, WorkAreaHeightLimit(reference));
        window.Width = ClampWidthToWorkArea(reference, preferredWidth, window.MinWidth);
        window.Height = ClampHeightToWorkArea(reference, preferredHeight, window.MinHeight);
    }

    /// <summary>
    /// The tallest a window may sensibly open on the monitor hosting
    /// <paramref name="reference"/>: the work-area height less the edge
    /// margin. Suited to a MaxHeight on a SizeToContent window.
    /// </summary>
    public static double WorkAreaHeightLimit(Window? reference)
        => WorkArea(reference).Height - EdgeMargin;

    /// <summary>
    /// The widest a window may sensibly open on the monitor hosting
    /// <paramref name="reference"/>: the work-area width less the edge
    /// margin. Suited to a MaxWidth on a SizeToContent window.
    /// </summary>
    public static double WorkAreaWidthLimit(Window? reference)
        => WorkArea(reference).Width - EdgeMargin;

    /// <summary>
    /// The least and greatest width of a dialog's card: <paramref name="minimum"/>
    /// and <paramref name="maximum"/>, its widths at 100% text scale, multiplied by
    /// <paramref name="factor"/>, and neither wider than <paramref name="limit"/>.
    /// The minimum is held to the limit as well as the maximum, because WPF lets
    /// MinWidth win over both MaxWidth and the room an element is given.
    /// </summary>
    public static (double Minimum, double Maximum) CardWidths(
        double minimum, double maximum, double factor, double limit)
        => (Math.Min(minimum * factor, limit), Math.Min(maximum * factor, limit));

    /// <summary>
    /// Holds a dialog that sizes to its card inside the work area of the monitor
    /// the main window is on: the card's MinWidth and MaxWidth come from
    /// <see cref="CardWidths"/> with <see cref="WorkAreaWidthLimit"/> as the limit,
    /// and the window's MaxHeight is <see cref="WorkAreaHeightLimit"/>. Both are
    /// taken again when the text size changes while the window is shown, and the
    /// window stays centred, on its owner where it has one, as its card grows or
    /// shrinks, through <see cref="KeepCentreAcrossTextScaleChanges"/>.
    /// <paramref name="minimumWidth"/> and <paramref name="maximumWidth"/> are the
    /// card's widths at 100% text scale, and the card carries no width of its own
    /// in XAML, so these are the only ones it has.
    /// </summary>
    public static void KeepCardInsideWorkArea(
        this Window window, FrameworkElement card, double minimumWidth, double maximumWidth)
    {
        void Apply()
        {
            var reference = Application.Current?.MainWindow;
            (card.MinWidth, card.MaxWidth) = CardWidths(minimumWidth, maximumWidth,
                AccessibilitySettings.Current.TextScaleFactor, WorkAreaWidthLimit(reference));
            window.MaxHeight = WorkAreaHeightLimit(reference);
        }

        Apply();
        window.OnTextScaleChangeWhileShown(Apply);
        window.KeepCentreAcrossTextScaleChanges();
    }

    /// <summary>
    /// Keeps a dialog that sizes to its content centred when a change of the text size
    /// grows or shrinks it. WPF keeps a window's top-left fixed when its size changes,
    /// which leaves such a window off-centre.
    ///
    /// A dialog with a shown owner is centred on the owner's rectangle as it stands, on
    /// each size change that follows a text-size change and once more when the dispatcher
    /// is idle, after every layout and size change the text size started has run, through
    /// <see cref="CentredStart"/>. The owner may itself have moved to stay inside the work
    /// area (<see cref="NudgeIntoWorkAreaWhenResized"/>), and the dialog follows it.
    ///
    /// THE IDLE CALL COMPARES THE DIALOG'S SIZE AND THE OWNER'S RECTANGLE WITH WHAT THEY WERE
    /// WHERE THE DIALOG WAS LAST PLACED (<see cref="PlacementMemory"/>), not with what they
    /// were as the text size changed. The handlers of a text-size change run in the order
    /// they were subscribed, and one subscribed before this one, as About's own and the
    /// owner's are, can change the dialog's size or move the owner before this one has run.
    /// Compared with the last placement, a change made by any of them is seen whichever ran
    /// first.
    ///
    /// A dialog with no owner that can be centred on keeps its own centre: each size
    /// change that follows a text-size change moves the window by half the change,
    /// through <see cref="Recentred"/>. A size change of another kind, such as Windows
    /// rescaling the window as it is dragged onto a monitor with another display scale,
    /// leaves the window where it is. Once the window is placed,
    /// <see cref="PlaceInsideWorkArea"/> brings back any edge its placement left outside
    /// the work area.
    ///
    /// The sizes a window takes before it is loaded are left alone, so the placement
    /// its <see cref="Window.WindowStartupLocation"/> asks for stands. Only a window
    /// the user cannot resize is moved: on one the user drags to a new size, moving it
    /// would pull the edge the user is not dragging.
    /// </summary>
    public static void KeepCentreAcrossTextScaleChanges(this Window window)
    {
        if (window.ResizeMode is ResizeMode.CanResize or ResizeMode.CanResizeWithGrip)
            return;

        // True from a text-size change until the dispatcher is idle: the layout it starts
        // and every size change that layout leads to run before the idle call that clears it.
        var textScaleChanged = false;
        // The dialog's size and its owner's rectangle where it was last placed. A text-size
        // change that leaves both as they stood then leaves the dialog where it is, so one the
        // person has dragged elsewhere stays there. A size or owner that changed since in any
        // other way is centred on at the next text-size change: a change made before this
        // handler has run reads the same.
        var placed = new PlacementMemory();
        // The unrounded position this last gave the window. Windows reports a window's
        // position back in whole device pixels, so moving on from the reported position
        // would let the centre drift by up to half a pixel at each change.
        (double Left, double Top)? lastSet = null;

        void Record() => placed.Placed(window.ActualWidth, window.ActualHeight, OwnerRectangle(window));

        bool Centre()
        {
            if (!CentreOnOwner(window)) return false;
            Record();
            lastSet = null;
            return true;
        }

        window.OnTextScaleChangeWhileShown(() =>
        {
            textScaleChanged = true;
            window.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
            {
                textScaleChanged = false;
                if (window.IsLoaded && placed.Differs(window.ActualWidth, window.ActualHeight, OwnerRectangle(window)))
                    Centre();
            }));
        });
        window.Loaded += (_, _) =>
        {
            PlaceInsideWorkArea(window);
            lastSet = null;
            Record();
        };
        window.SizeChanged += (_, e) =>
        {
            if (!textScaleChanged || !window.IsLoaded
                || e.PreviousSize.Width <= 0 || e.PreviousSize.Height <= 0
                || double.IsNaN(window.Left) || double.IsNaN(window.Top)
                || !TryWorkArea(window, out var work))
                return;

            if (Centre()) return;

            var (left, top) = lastSet is { } set
                && Math.Abs(set.Left - window.Left) < 1 && Math.Abs(set.Top - window.Top) < 1
                ? set
                : (window.Left, window.Top);
            left = Recentred(left, e.PreviousSize.Width, e.NewSize.Width, work.Left, work.Right);
            top = Recentred(top, e.PreviousSize.Height, e.NewSize.Height, work.Top, work.Bottom);
            window.Left = left;
            window.Top = top;
            lastSet = (left, top);
        };
    }

    /// <summary>
    /// A dialog's size and its owner's rectangle where it was last placed, against which a
    /// later size and rectangle are compared (<see cref="KeepCentreAcrossTextScaleChanges"/>).
    /// Before anything is recorded every size and rectangle differs.
    /// </summary>
    internal sealed class PlacementMemory
    {
        private (double Width, double Height, (double Left, double Top, double Width, double Height)? Owner)? _placed;

        /// <summary>Records <paramref name="width"/>, <paramref name="height"/> and <paramref name="owner"/> as the placement.</summary>
        public void Placed(double width, double height, (double Left, double Top, double Width, double Height)? owner)
            => _placed = (width, height, owner);

        /// <summary>
        /// Whether the dialog's size or its owner's rectangle differs from the placement's by
        /// a device pixel or more, or the owner has come or gone.
        /// </summary>
        public bool Differs(double width, double height, (double Left, double Top, double Width, double Height)? owner)
        {
            if (_placed is not { } placed) return true;
            if (!Near(placed.Width, width) || !Near(placed.Height, height)) return true;
            return (placed.Owner, owner) switch
            {
                (null, null) => false,
                ({ } was, { } now) => !Near(was.Left, now.Left) || !Near(was.Top, now.Top)
                    || !Near(was.Width, now.Width) || !Near(was.Height, now.Height),
                _ => true,
            };
        }

        // A device pixel at 100% display scale.
        private static bool Near(double a, double b) => Math.Abs(a - b) < 1;
    }

    /// <summary>
    /// The start of a span <paramref name="length"/> long whose centre is the centre of the
    /// span <paramref name="ownerLength"/> long that starts at <paramref name="ownerStart"/>.
    /// </summary>
    public static double CentredStart(double ownerStart, double ownerLength, double length)
        => ownerStart + (ownerLength - length) / 2;

    /// <summary>
    /// Centres <paramref name="window"/> in the work area of the monitor it is on as Windows
    /// first shows it, on the rectangle it is shown at, in device pixels. A window wider or
    /// taller than the work area keeps its left or top edge on the work area's, so its title
    /// bar stays reachable. Only the first show moves it, and only where a ShowWindow call
    /// made that show and the window is neither minimised nor maximised: a later show, such as
    /// a restore from minimised, leaves the window where it is, so a window the person moves
    /// stays where they put it.
    ///
    /// THE CENTRING IS DONE ON WM_SHOWWINDOW, which ShowWindow sends before the window becomes
    /// visible, because no earlier point has the size the window is shown at. WPF lays the
    /// window out, places it as its <see cref="Window.WindowStartupLocation"/> asks and raises
    /// Loaded, all before it calls ShowWindow, and under SizeToContent with a
    /// <see cref="System.Windows.Shell.WindowChrome"/> the size it has at each of those still
    /// includes the standard caption frame: the chrome takes the frame away at
    /// SourceInitialized, after WPF has placed the window, and the window then shrinks to its
    /// content.
    /// </summary>
    public static void CentreInWorkAreaWhenFirstShown(this Window window)
    {
        HwndSourceHook? hook = null;

        IntPtr OnMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg != User32.WM_SHOWWINDOW || wParam == IntPtr.Zero)
                return IntPtr.Zero;

            HwndSource.FromHwnd(hwnd)?.RemoveHook(hook!);
            if (lParam == IntPtr.Zero && window.WindowState == WindowState.Normal
                && User32.GetWindowRect(hwnd, out var shown) && TryWorkAreaInPixels(hwnd, out var work))
            {
                MoveTo(window,
                    CentredInWorkArea(work.Left, work.Right, shown.Right - shown.Left),
                    CentredInWorkArea(work.Top, work.Bottom, shown.Bottom - shown.Top));
            }
            return IntPtr.Zero;
        }

        hook = OnMessage;
        OnHandle(window, hwnd => HwndSource.FromHwnd(hwnd)?.AddHook(hook));
    }

    /// <summary>
    /// The start, in whole device pixels, of a span <paramref name="length"/> long centred in
    /// the work area's span from <paramref name="workStart"/> to <paramref name="workEnd"/>,
    /// half a pixel nearer the end where the room left is odd, as WPF's own centring on the
    /// screen rounds. A span longer than the work area starts at <paramref name="workStart"/>.
    /// </summary>
    public static int CentredInWorkArea(int workStart, int workEnd, int length)
        => Math.Max(workStart, workStart + (workEnd - workStart - length + 1) / 2);

    /// <summary>
    /// Runs <paramref name="withHandle"/> with <paramref name="window"/>'s handle: at once
    /// where the window has one, otherwise when it gets one, which is before it is first shown.
    /// </summary>
    private static void OnHandle(Window window, Action<IntPtr> withHandle)
    {
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd != IntPtr.Zero)
        {
            withHandle(hwnd);
            return;
        }

        window.SourceInitialized += (_, _) => withHandle(new WindowInteropHelper(window).Handle);
    }

    /// <summary>
    /// Moves <paramref name="window"/> so its top-left corner is at the device pixel
    /// <paramref name="left"/>, <paramref name="top"/>. Window.Left and Window.Top take
    /// device-independent units and WPF rounds them back to the nearest device pixel, which is
    /// the one given here.
    /// </summary>
    private static void MoveTo(Window window, int left, int top)
    {
        var dpi = VisualTreeHelper.GetDpi(window);
        window.Left = left / dpi.DpiScaleX;
        window.Top = top / dpi.DpiScaleY;
    }

    /// <summary>
    /// Centres <paramref name="window"/> on its owner as the owner stands, and brings back
    /// any edge that leaves outside the work area (<see cref="PlaceInsideWorkArea"/>).
    /// Answers false, and leaves the window where it is, where there is no owner to centre
    /// on: none, one that is not shown, minimised or maximised, or one with no position yet.
    /// </summary>
    private static bool CentreOnOwner(Window window)
    {
        if (OwnerRectangle(window) is not var (ownerLeft, ownerTop, ownerWidth, ownerHeight)
            || window.ActualWidth <= 0 || window.ActualHeight <= 0)
            return false;

        window.Left = CentredStart(ownerLeft, ownerWidth, window.ActualWidth);
        window.Top = CentredStart(ownerTop, ownerHeight, window.ActualHeight);
        PlaceInsideWorkArea(window);
        return true;
    }

    /// <summary>
    /// The left, top, width and height of <paramref name="window"/>'s owner, which a window
    /// can be centred on, or null where there is none: no owner, one that is not shown,
    /// minimised or maximised, one with no position or size yet, or one on a display with
    /// another scale than the window's, whose units are not the window's.
    /// </summary>
    private static (double Left, double Top, double Width, double Height)? OwnerRectangle(Window window)
    {
        var owner = window.Owner;
        if (owner is null || !owner.IsVisible || owner.WindowState != WindowState.Normal
            || double.IsNaN(owner.Left) || double.IsNaN(owner.Top)
            || owner.ActualWidth <= 0 || owner.ActualHeight <= 0)
            return null;

        var ownerDpi = VisualTreeHelper.GetDpi(owner);
        var dpi = VisualTreeHelper.GetDpi(window);
        if (ownerDpi.DpiScaleX != dpi.DpiScaleX || ownerDpi.DpiScaleY != dpi.DpiScaleY)
            return null;

        return (owner.Left, owner.Top, owner.ActualWidth, owner.ActualHeight);
    }

    /// <summary>
    /// The start of a span that was <paramref name="previousLength"/> long at
    /// <paramref name="start"/> and is now <paramref name="newLength"/> long, moved by
    /// half the change so its centre stays put. Where that carries its far end past
    /// <paramref name="workEnd"/>, or its near end before <paramref name="workStart"/>,
    /// and that end was inside before, the end is brought back to the work area, the
    /// near end winning where both cross. An end within <see cref="EdgeTolerance"/>
    /// past the work-area edge counts as inside, so a window placed flush against the
    /// edge, which rounding to device pixels can leave a fraction over it, is held
    /// there. All values in device-independent units.
    /// </summary>
    public static double Recentred(
        double start, double previousLength, double newLength, double workStart, double workEnd)
    {
        var moved = start + (previousLength - newLength) / 2;
        if (moved + newLength > workEnd && start + previousLength <= workEnd + EdgeTolerance)
            moved = workEnd - newLength;
        if (moved < workStart && start >= workStart - EdgeTolerance)
            moved = workStart;
        return moved;
    }

    /// <summary>
    /// How far past a work-area edge a window's edge may sit and still count as
    /// inside it: half a device pixel at 100% display scale.
    /// </summary>
    private const double EdgeTolerance = 0.5;

    /// <summary>
    /// Moves <paramref name="window"/> so that every edge is inside its monitor's
    /// work area, the left and top edges winning where the window is larger than
    /// the work area, so its title bar stays reachable. A window with no handle yet,
    /// or an unresolvable monitor, is left where it is.
    /// </summary>
    public static void PlaceInsideWorkArea(Window window)
    {
        if (double.IsNaN(window.Left) || double.IsNaN(window.Top) || !TryWorkArea(window, out var work))
            return;

        window.Left = Math.Max(work.Left, Math.Min(window.Left, work.Right - window.ActualWidth));
        window.Top = Math.Max(work.Top, Math.Min(window.Top, work.Bottom - window.ActualHeight));
    }

    /// <summary>
    /// Runs <paramref name="apply"/> each time the text size changes, from when
    /// <paramref name="window"/> gets its handle until it closes, and once when it
    /// gets its handle if the text size has changed since this was called. On a window
    /// that already has its handle the subscription is taken at once. The subscription to
    /// <see cref="AccessibilitySettings.Current"/>, which lives as long as the app, is
    /// taken no earlier than the handle, so a window built and never shown is not
    /// kept alive by it.
    /// </summary>
    public static void OnTextScaleChangeWhileShown(this Window window, Action apply)
    {
        void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (AccessibilitySettings.IsTextScaleChange(e))
                apply();
        }

        window.Closed += (_, _) => AccessibilitySettings.Current.PropertyChanged -= OnSettingsChanged;
        if (new WindowInteropHelper(window).Handle != IntPtr.Zero)
        {
            AccessibilitySettings.Current.PropertyChanged += OnSettingsChanged;
            return;
        }

        var factorWhenBuilt = AccessibilitySettings.Current.TextScaleFactor;
        window.SourceInitialized += (_, _) =>
        {
            AccessibilitySettings.Current.PropertyChanged += OnSettingsChanged;
            if (AccessibilitySettings.Current.TextScaleFactor != factorWhenBuilt)
                apply();
        };
    }

    /// <summary>
    /// Runs <paramref name="apply"/> after each change of <paramref name="window"/>'s display
    /// scale, once WPF has finished with it, and never once the window has closed. After
    /// raising DpiChanged, WPF moves the window to the rectangle Windows suggests for the new
    /// scale and refits its layout at Loaded priority, and a size set inside the event would
    /// be taken before either, so <paramref name="apply"/> runs at Background priority.
    /// </summary>
    public static void OnDisplayScaleChange(this Window window, Action apply)
    {
        window.DpiChanged += (_, _) => window.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
        {
            if (new WindowInteropHelper(window).Handle != IntPtr.Zero)
                apply();
        }));
    }

    /// <summary>
    /// Sends each change of <paramref name="window"/>'s size, once it has been shown, through
    /// <see cref="NudgeMemory"/>. A shown window that sizes to its content grows down and right
    /// from a fixed top-left, which can carry its bottom or right edge out of the work area; it
    /// is moved back inside, and moved to where the person had it once a later size lets it be
    /// there. A window minimised or maximised is left alone, and so is the memory, and so is a
    /// window the person brings back from minimised: as it comes back, WPF has not yet set its
    /// WindowState back to Normal when this hook sees the size. A window the app itself brings
    /// back has its WindowState set to Normal first, and is placed once it is back.
    ///
    /// A window the person is moving is left alone too, from WM_ENTERSIZEMOVE to
    /// WM_EXITSIZEMOVE. Dragged onto a monitor with another display scale, the window is given
    /// a new size in device pixels while it still straddles the two monitors; pulled inside the
    /// new monitor's work area then, it would jump away from the pointer mid-drag.
    ///
    /// THE WINDOW IS PLACED BY ITS RECTANGLE IN DEVICE PIXELS, read once Windows has given it
    /// its new size. WPF raises SizeChanged before it gives a window that sizes to its content
    /// its new size, and then gives it its layout height rounded up to a whole device pixel,
    /// while it rounds Window.Top to the nearest one: a window placed from its layout height in
    /// device-independent units could stand a pixel past the work area's edge. Placed from its
    /// rectangle, its edge lands on the work area's.
    ///
    /// WM_SIZE decides whether a size is one to act on, and the move comes after WPF has
    /// finished with that size, in an operation queued at Normal priority, which runs before
    /// the window is next drawn. HwndSource's own WM_SIZE handling, which lays the window out
    /// at its new size and fits it to its content, runs after this hook, and while a window
    /// that sizes to its content is moved, HwndSource's WM_WINDOWPOSCHANGING handling gives it
    /// the size of its last layout wherever that differs from the size it has. A move made
    /// inside WM_SIZE would put back a size WPF has not yet laid out, such as a wider Width
    /// just set. Only one move waits at a time: a size that comes while one is waiting queues
    /// nothing, as the waiting move reads the window's rectangle and the work area when it
    /// runs, and a window it finds where <see cref="NudgeMemory"/> would place it is not moved
    /// (<see cref="MoveWhenItRuns"/>). A window minimised in the meantime, or one the person
    /// has started to move, is left where it is.
    ///
    /// The sizes a window takes before it is shown are its opening, which its
    /// <see cref="Window.WindowStartupLocation"/> or <see cref="CentreInWorkAreaWhenFirstShown"/>
    /// places, so none of them moves it or is remembered.
    /// </summary>
    public static void NudgeIntoWorkAreaWhenResized(this Window window)
    {
        var memory = new NudgeMemory();
        var shown = false;
        var moving = false;
        var waiting = false;

        void MoveIfStillOutside()
        {
            waiting = false;
            var hwnd = new WindowInteropHelper(window).Handle;
            var to = MoveWhenItRuns(
                memory,
                hasHandle: hwnd != IntPtr.Zero,
                normal: window.WindowState == WindowState.Normal,
                minimised: hwnd != IntPtr.Zero && User32.IsIconic(hwnd),
                moving: moving,
                now: hwnd != IntPtr.Zero && User32.GetWindowRect(hwnd, out var rectangle) ? rectangle : null,
                work: TryWorkAreaInPixels(hwnd, out var work) ? work : null);
            if (to is var (left, top))
                MoveTo(window, left, top);
        }

        IntPtr OnMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == User32.WM_SHOWWINDOW && wParam != IntPtr.Zero)
            {
                shown = true;
            }
            else if (msg is User32.WM_ENTERSIZEMOVE or User32.WM_EXITSIZEMOVE)
            {
                moving = msg == User32.WM_ENTERSIZEMOVE;
            }
            else if (msg == User32.WM_SIZE && shown && !moving && !waiting
                && wParam.ToInt64() == User32.SIZE_RESTORED && window.WindowState == WindowState.Normal)
            {
                waiting = true;
                window.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(MoveIfStillOutside));
            }
            return IntPtr.Zero;
        }

        HwndSourceHook hook = OnMessage;
        OnHandle(window, hwnd => HwndSource.FromHwnd(hwnd)?.AddHook(hook));
    }

    /// <summary>
    /// Where a move queued by <see cref="NudgeIntoWorkAreaWhenResized"/> puts the window when
    /// it runs, or null to leave it where it is: for a window with no handle, one not Normal or
    /// minimised (where a position would go to its restore bounds), one the person is moving,
    /// one whose rectangle or work area Windows does not give, and one already where
    /// <paramref name="memory"/> places it. <paramref name="now"/> is the window's rectangle
    /// and <paramref name="work"/> the work area, in device pixels, both read as it runs. The
    /// memory is consulted only for a window it may move.
    /// </summary>
    internal static (int Left, int Top)? MoveWhenItRuns(
        NudgeMemory memory, bool hasHandle, bool normal, bool minimised, bool moving,
        User32.RECT? now, User32.RECT? work)
    {
        if (!hasHandle || !normal || minimised || moving || now is not { } window || work is not { } area)
            return null;

        var placed = memory.Place(
            window.Left, window.Top, window.Right - window.Left, window.Bottom - window.Top,
            area.Left, area.Top, area.Right, area.Bottom);
        return placed == (window.Left, window.Top) ? null : placed;
    }

    /// <summary>
    /// Where a window that is moved to keep its far edges inside the work area was before it
    /// was moved. While the window stands where this last put it, the person has not moved
    /// it, and each size it takes is placed from where they had it: a size that fits there
    /// puts it back, and the memory ends. A window the person has moved is placed from where
    /// it is. Every position and size is in whole device pixels.
    /// </summary>
    internal sealed class NudgeMemory
    {
        private (int Left, int Top)? _home;
        private (int Left, int Top)? _placed;
        private (int, int, int, int) _work;

        /// <summary>
        /// Where a window <paramref name="width"/> by <paramref name="height"/>, standing at
        /// <paramref name="left"/>, <paramref name="top"/>, goes to be inside the work area, which
        /// runs from <paramref name="workLeft"/> to <paramref name="workRight"/> across and from
        /// <paramref name="workTop"/> to <paramref name="workBottom"/> down.
        /// </summary>
        public (int Left, int Top) Place(
            int left, int top, int width, int height,
            int workLeft, int workTop, int workRight, int workBottom)
        {
            // A window's place on another work area, or one that has changed, is not
            // where it was.
            if (_work != (workLeft, workTop, workRight, workBottom))
            {
                _home = null;
                _placed = null;
                _work = (workLeft, workTop, workRight, workBottom);
            }

            (int Left, int Top) wanted = _home is { } home && _placed == (left, top) ? home : (left, top);
            var inside = (Left: PulledBack(wanted.Left, width, workLeft, workRight),
                          Top: PulledBack(wanted.Top, height, workTop, workBottom));
            if (inside == wanted)
            {
                _home = null;
                _placed = null;
            }
            else
            {
                _home = wanted;
                _placed = inside;
            }

            return inside;
        }
    }

    /// <summary>
    /// The start of a span <paramref name="length"/> long at <paramref name="start"/>, moved
    /// back where its far end is past <paramref name="workEnd"/>, no further than
    /// <paramref name="workStart"/>.
    /// </summary>
    public static int PulledBack(int start, int length, int workStart, int workEnd)
        => start + length > workEnd ? Math.Max(workStart, workEnd - length) : start;

    /// <summary>
    /// The widest a card may be in a room <paramref name="roomWidth"/> wide when it
    /// keeps <paramref name="margins"/> clear across its two sides, and never below
    /// zero.
    /// </summary>
    public static double RoomLimit(double roomWidth, double margins)
        => Math.Max(0, roomWidth - margins);

    /// <summary>
    /// Holds a card that sits over the window's content inside the room
    /// <paramref name="room"/> gives it, less the card's own left and right margins:
    /// the card's MinWidth and MaxWidth come from <see cref="CardWidths"/> with that
    /// width as the limit. Both are taken at once, and again when the room's width
    /// changes or the text size changes while the window is shown, and never while
    /// the room has not been laid out. <paramref name="minimumWidth"/> and
    /// <paramref name="maximumWidth"/> are the card's widths at 100% text scale,
    /// and the card carries no width of its own in XAML.
    /// </summary>
    public static void KeepCardInsideRoom(
        this Window window, FrameworkElement card, FrameworkElement room,
        double minimumWidth, double maximumWidth)
    {
        void Apply()
        {
            if (room.ActualWidth <= 0)
                return;
            (card.MinWidth, card.MaxWidth) = CardWidths(minimumWidth, maximumWidth,
                AccessibilitySettings.Current.TextScaleFactor,
                RoomLimit(room.ActualWidth, card.Margin.Left + card.Margin.Right));
        }

        Apply();
        OnRoomWidthChange(window, room, Apply);
        window.OnTextScaleChangeWhileShown(Apply);
    }

    /// <summary>
    /// <paramref name="minimum"/>, held to the width a room
    /// <paramref name="roomWidth"/> wide leaves when <paramref name="margins"/>
    /// are kept clear across its two sides.
    /// </summary>
    public static double HeldMinimum(double minimum, double roomWidth, double margins)
        => Math.Min(minimum, RoomLimit(roomWidth, margins));

    /// <summary>
    /// Holds the MinWidth the XAML gives <paramref name="element"/> inside the room
    /// <paramref name="room"/> gives it, less the element's own left and right
    /// margins, through <see cref="HeldMinimum"/>. Taken at once, and again whenever
    /// the room's width changes until the window closes, and never while the room has
    /// not been laid out. Suits a MinWidth that does not scale with the text size; one that
    /// does goes through <see cref="KeepCardInsideRoom"/>.
    /// </summary>
    public static void KeepMinWidthInsideRoom(this Window window, FrameworkElement element, FrameworkElement room)
    {
        var minimum = element.MinWidth;

        void Apply()
        {
            if (room.ActualWidth > 0)
                element.MinWidth = HeldMinimum(minimum, room.ActualWidth, element.Margin.Left + element.Margin.Right);
        }

        Apply();
        OnRoomWidthChange(window, room, Apply);
    }

    /// <summary>
    /// Runs <paramref name="apply"/> each time <paramref name="room"/>'s width
    /// changes, until <paramref name="window"/> closes.
    /// </summary>
    private static void OnRoomWidthChange(Window window, FrameworkElement room, Action apply)
    {
        void OnRoomSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.WidthChanged)
                apply();
        }

        room.SizeChanged += OnRoomSizeChanged;
        window.Closed += (_, _) => room.SizeChanged -= OnRoomSizeChanged;
    }

    /// <summary>
    /// The work area of the monitor <paramref name="window"/> is on, in the units
    /// Window.Left and Window.Top are expressed in. False while the window has no
    /// handle, or when Windows names no monitor for it.
    /// </summary>
    private static bool TryWorkArea(Window window, out Rect work)
    {
        work = Rect.Empty;
        if (!TryWorkAreaInPixels(new WindowInteropHelper(window).Handle, out var pixels))
            return false;

        // The window's DPI scale converts device pixels to the units Window.Left/Top are
        // expressed in.
        var dpi = VisualTreeHelper.GetDpi(window);
        work = new Rect(
            new Point(pixels.Left / dpi.DpiScaleX, pixels.Top / dpi.DpiScaleY),
            new Point(pixels.Right / dpi.DpiScaleX, pixels.Bottom / dpi.DpiScaleY));
        return true;
    }

    /// <summary>
    /// The work area of the monitor the window <paramref name="hwnd"/> is on, in device pixels.
    /// False for no handle, or when Windows names no monitor for it.
    /// </summary>
    internal static bool TryWorkAreaInPixels(IntPtr hwnd, out User32.RECT work)
    {
        work = default;
        if (hwnd == IntPtr.Zero)
            return false;

        var monitor = User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST);
        var info = new User32.MONITORINFO { cbSize = Unsafe.SizeOf<User32.MONITORINFO>() };
        if (monitor == IntPtr.Zero || !User32.GetMonitorInfo(monitor, ref info))
            return false;

        work = info.rcWork;
        return true;
    }

    /// <summary>
    /// The size of the work area of the monitor <paramref name="reference"/> is on, in
    /// device-independent units, through <see cref="WorkAreaInDeviceIndependentUnits"/>. The
    /// primary monitor's, as SystemParameters.WorkArea gives it, where the reference is null
    /// or has no handle yet, or where Windows names no monitor for it or gives no account of
    /// that monitor.
    ///
    /// THE MONITOR'S OWN SCALE AND THE ONE WPF HOLDS FOR THE WINDOW EACH CONVERT IT, AND THE
    /// SMALLER ANSWER IS TAKEN. WPF takes a window's scale from its handle as it makes it, on
    /// the monitor Windows first puts it on, and changes it when Windows sends WM_DPICHANGED,
    /// so a window sized against one monitor can be drawn at another monitor's scale. Width
    /// and MaxHeight keep their device-independent values when the window's scale changes, so
    /// limits no larger than the work area at either scale hold the window inside the monitor
    /// at whichever of the two it is drawn.
    /// </summary>
    private static (double Width, double Height) WorkArea(Window? reference)
    {
        if (reference is not null
            && new WindowInteropHelper(reference).Handle is var hwnd
            && hwnd != IntPtr.Zero
            && TryWorkAreaOfMonitor(User32.MonitorFromWindow(hwnd, User32.MONITOR_DEFAULTTONEAREST), reference, out var work))
            return work;

        // Primary monitor's work area, already in device-independent units.
        return (SystemParameters.WorkArea.Width, SystemParameters.WorkArea.Height);
    }

    /// <summary>
    /// The widest and tallest a window may sensibly open on the monitor under the pointer:
    /// that monitor's work area less the edge margin, in device-independent units, through
    /// <see cref="WorkAreaInDeviceIndependentUnits"/> with <paramref name="window"/>'s scale.
    /// A window placed by <see cref="WindowStartupLocation.CenterScreen"/> with no owner is
    /// centred on that monitor, which WPF does before the window's SourceInitialized, so a
    /// size it is to be centred at is set before it has a handle, against this. The primary
    /// monitor's work area where Windows gives no pointer position or no account of the
    /// monitor.
    /// </summary>
    public static (double Width, double Height) WorkAreaLimitUnderPointer(Window window)
    {
        var work = User32.GetCursorPos(out var pointer)
            && TryWorkAreaOfMonitor(User32.MonitorFromPoint(pointer, User32.MONITOR_DEFAULTTONEAREST), window, out var underPointer)
            ? underPointer
            : (SystemParameters.WorkArea.Width, SystemParameters.WorkArea.Height);
        return (work.Width - EdgeMargin, work.Height - EdgeMargin);
    }

    /// <summary>
    /// The work area of <paramref name="monitor"/> in device-independent units, through
    /// <see cref="WorkAreaInDeviceIndependentUnits"/> with the scale WPF holds for
    /// <paramref name="scaleOf"/>. False where the monitor is zero or Windows gives no
    /// account of it.
    /// </summary>
    private static bool TryWorkAreaOfMonitor(IntPtr monitor, Visual scaleOf, out (double Width, double Height) work)
    {
        work = default;
        var info = new User32.MONITORINFO { cbSize = Unsafe.SizeOf<User32.MONITORINFO>() };
        if (monitor == IntPtr.Zero || !User32.GetMonitorInfo(monitor, ref info))
            return false;

        var answer = Shcore.GetDpiForMonitor(monitor, Shcore.MDT_EFFECTIVE_DPI, out var dpiX, out var dpiY);
        var windowScale = VisualTreeHelper.GetDpi(scaleOf);
        work = WorkAreaInDeviceIndependentUnits(
            info.rcWork.Right - info.rcWork.Left, info.rcWork.Bottom - info.rcWork.Top,
            answer, dpiX, dpiY, windowScale.DpiScaleX, windowScale.DpiScaleY);
        return true;
    }

    /// <summary>
    /// A work area <paramref name="widthInPixels"/> by <paramref name="heightInPixels"/>
    /// device pixels in device-independent units: divided by the window's own scale,
    /// <paramref name="windowScaleX"/> and <paramref name="windowScaleY"/>, and, where
    /// GetDpiForMonitor answered S_OK (<paramref name="monitorAnswer"/> 0) with both above
    /// zero, by the monitor's, its dots per inch <paramref name="monitorDpiX"/> and
    /// <paramref name="monitorDpiY"/> over 96, the smaller of the two answers taken across
    /// and down.
    /// </summary>
    internal static (double Width, double Height) WorkAreaInDeviceIndependentUnits(
        int widthInPixels, int heightInPixels,
        int monitorAnswer, uint monitorDpiX, uint monitorDpiY,
        double windowScaleX, double windowScaleY)
    {
        var atTheWindowsScale = (Width: widthInPixels / windowScaleX, Height: heightInPixels / windowScaleY);
        if (monitorAnswer != 0 || monitorDpiX == 0 || monitorDpiY == 0)
            return atTheWindowsScale;

        return (Math.Min(atTheWindowsScale.Width, widthInPixels / (monitorDpiX / 96.0)),
                Math.Min(atTheWindowsScale.Height, heightInPixels / (monitorDpiY / 96.0)));
    }
}
