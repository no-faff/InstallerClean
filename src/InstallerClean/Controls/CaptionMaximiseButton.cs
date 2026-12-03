using System.Windows;
using System.Windows.Controls;

namespace InstallerClean.Controls;

/// <summary>
/// The main window's Maximise and Restore Down caption button. Windows offers its Snap
/// layouts over this button only while the window answers WM_NCHITTEST there with
/// HTMAXBUTTON (<see cref="Helpers.MaximiseButtonFrame"/>), and the pointer over it is then
/// outside the window's client area as far as WPF can tell: WPF raises no mouse events
/// for it, so IsMouseOver and IsPressed stay false. The frame's own messages set
/// <see cref="IsPointerOver"/> and <see cref="IsHeld"/> instead, and the style draws
/// the hover and pressed looks from them. A click arriving that way goes through
/// <see cref="ClickFromFrame"/>, the same OnClick a click inside the client area takes.
/// UI Automation invokes the button as it does any other. The keyboard does not reach it,
/// as it reaches no caption button (the CaptionMaximiseButton style); Win+Up, the title
/// bar's double-click and Alt+Space's Maximize maximise the window from the keyboard.
/// </summary>
internal sealed class CaptionMaximiseButton : Button
{
    public static readonly DependencyProperty IsPointerOverProperty = DependencyProperty.Register(
        nameof(IsPointerOver), typeof(bool), typeof(CaptionMaximiseButton), new PropertyMetadata(false));

    public static readonly DependencyProperty IsHeldProperty = DependencyProperty.Register(
        nameof(IsHeld), typeof(bool), typeof(CaptionMaximiseButton), new PropertyMetadata(false));

    /// <summary>Whether the pointer is over the button, as the window's frame reports it.</summary>
    public bool IsPointerOver
    {
        get => (bool)GetValue(IsPointerOverProperty);
        set => SetValue(IsPointerOverProperty, value);
    }

    /// <summary>Whether the left button went down over this button and has not yet been let go.</summary>
    public bool IsHeld
    {
        get => (bool)GetValue(IsHeldProperty);
        set => SetValue(IsHeldProperty, value);
    }

    /// <summary>Acts on a click the window's frame reports over the button.</summary>
    public void ClickFromFrame() => OnClick();
}
