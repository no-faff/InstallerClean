using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace InstallerClean.Helpers;

/// <summary>
/// Moves the stripes across a busy progress bar. Set <c>IsRunning</c> on the
/// <see cref="Border"/> whose background is the stripe tile (a
/// <see cref="DrawingBrush"/> tiled across the border), and the tile is carried one
/// tile width to the right every <see cref="CycleSeconds"/>, over and over, until the property is cleared. A
/// tile moved by exactly its own period looks the same as it did at the start,
/// so the stripes appear to travel left to right without end.
///
/// The run goes only while the border can be seen: loaded and visible, which an
/// ancestor collapsed, such as the scanning card once a scan ends, makes it not.
/// Clearing the property, the border leaving the window or the border stopping
/// being visible removes the animation, so nothing keeps the render loop running
/// while the bar cannot be seen. Collapsing an ancestor raises no Unloaded, which
/// is why visibility is followed as well. A border that is seen again with the
/// property still set starts again.
/// </summary>
public static class IndeterminatePole
{
    /// <summary>How long the stripes take to move one tile width.</summary>
    public const double CycleSeconds = 0.8;

    public static readonly DependencyProperty IsRunningProperty =
        DependencyProperty.RegisterAttached(
            "IsRunning", typeof(bool), typeof(IndeterminatePole),
            new PropertyMetadata(false, OnIsRunningChanged));

    public static bool GetIsRunning(DependencyObject element) =>
        (bool)element.GetValue(IsRunningProperty);

    public static void SetIsRunning(DependencyObject element, bool value) =>
        element.SetValue(IsRunningProperty, value);

    private static void OnIsRunningChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not Border stripes) return;

        if ((bool)e.NewValue)
        {
            stripes.Loaded += OnLoaded;
            stripes.Unloaded += OnUnloaded;
            stripes.IsVisibleChanged += OnIsVisibleChanged;
            // A border in a template that is applied before the window shows is not
            // loaded yet, and its Loaded starts the run; one under a collapsed card
            // starts when the card shows.
            if (CanBeSeen(stripes)) Run(stripes);
        }
        else
        {
            stripes.Loaded -= OnLoaded;
            stripes.Unloaded -= OnUnloaded;
            stripes.IsVisibleChanged -= OnIsVisibleChanged;
            Stop(stripes);
        }
    }

    private static bool CanBeSeen(Border stripes) => stripes.IsLoaded && stripes.IsVisible;

    private static void OnLoaded(object sender, RoutedEventArgs e)
    {
        var stripes = (Border)sender;
        if (CanBeSeen(stripes)) Run(stripes);
    }

    private static void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        var stripes = (Border)sender;
        if (CanBeSeen(stripes)) Run(stripes);
        else Stop(stripes);
    }

    private static void OnUnloaded(object sender, RoutedEventArgs e) => Stop((Border)sender);

    private static void Run(Border stripes)
    {
        if (stripes.Background is not DrawingBrush brush) return;

        // A brush in a template is frozen, and so is the transform on it; the run
        // needs ones it can change, which it makes once and keeps.
        if (brush.IsFrozen || brush.Transform is not TranslateTransform { IsFrozen: false })
        {
            brush = brush.CloneCurrentValue();
            brush.Transform = new TranslateTransform();
            stripes.Background = brush;
        }

        // BeginAnimation replaces whatever animation X already has, so a run
        // started again takes over from the one before it.
        ((TranslateTransform)brush.Transform).BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(
            0, brush.Viewport.Width, new Duration(Durations.FromSeconds(CycleSeconds)))
        {
            RepeatBehavior = RepeatBehavior.Forever,
        });
    }

    private static void Stop(Border stripes)
    {
        if (stripes.Background is DrawingBrush { Transform: TranslateTransform { IsFrozen: false } transform })
            transform.BeginAnimation(TranslateTransform.XProperty, null);
    }
}
