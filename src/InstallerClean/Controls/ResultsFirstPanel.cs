using System.Windows;
using System.Windows.Controls;
using InstallerClean.Helpers;

namespace InstallerClean.Controls;

/// <summary>
/// Lays out two children one under the other, as a vertical StackPanel does, and, where the
/// height it is given cannot hold both, gives the second its height first: the main window's
/// explanation over the scan's result. The first keeps at least the height of
/// <see cref="FloorElement"/>, the explanation's lead line, or half the panel's height where
/// that is less (<see cref="Helpers.DetailWindowSizing.ResultsFirstHeights"/>). A child
/// given less than it asks for is laid out at that height, so a ScrollViewer there scrolls.
///
/// Where the height holds both, each is laid out at the height it asks for, top to bottom,
/// and the panel asks for their sum: the same layout as a StackPanel.
/// </summary>
internal sealed class ResultsFirstPanel : Panel
{
    /// <summary>
    /// The element inside the first child whose height the first child keeps. Its height is
    /// read as the first child is measured, so it is the height it has at the panel's width.
    /// </summary>
    public static readonly DependencyProperty FloorElementProperty = DependencyProperty.Register(
        nameof(FloorElement), typeof(FrameworkElement), typeof(ResultsFirstPanel),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsMeasure, OnFloorElementChanged));

    // A floor element that changes height, as the lead line does when its wording changes,
    // leaves a first child already held at the floor asking for the same height, so the
    // panel is told to measure again.
    private static void OnFloorElementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var panel = (ResultsFirstPanel)d;
        if (e.OldValue is FrameworkElement old) old.SizeChanged -= panel.OnFloorElementSizeChanged;
        if (e.NewValue is FrameworkElement added) added.SizeChanged += panel.OnFloorElementSizeChanged;
    }

    private void OnFloorElementSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (e.HeightChanged) InvalidateMeasure();
    }

    public FrameworkElement? FloorElement
    {
        get => (FrameworkElement?)GetValue(FloorElementProperty);
        set => SetValue(FloorElementProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        if (InternalChildren.Count != 2)
            throw new InvalidOperationException("ResultsFirstPanel holds two children.");

        var first = InternalChildren[0];
        var second = InternalChildren[1];
        var unbounded = new Size(availableSize.Width, double.PositiveInfinity);
        first.Measure(unbounded);
        second.Measure(unbounded);

        var firstWanted = first.DesiredSize.Height;
        var floor = FloorElement?.DesiredSize.Height ?? 0;
        var (firstHeight, secondHeight) = DetailWindowSizing.ResultsFirstHeights(
            availableSize.Height, firstWanted, second.DesiredSize.Height, floor);

        // A child held to less than it asked for is measured again at what it gets, which
        // is what makes a ScrollViewer scroll. The first child's scroll bar takes width from
        // it, so the floor element can wrap onto another line there: the heights are then
        // taken again from the height it has beside the bar.
        if (firstHeight < firstWanted)
        {
            first.Measure(new Size(availableSize.Width, firstHeight));
            if (FloorElement?.DesiredSize.Height is { } besideTheBar && besideTheBar > floor)
            {
                (firstHeight, secondHeight) = DetailWindowSizing.ResultsFirstHeights(
                    availableSize.Height, firstWanted, second.DesiredSize.Height, besideTheBar);
                first.Measure(new Size(availableSize.Width, firstHeight));
            }
        }
        if (secondHeight < second.DesiredSize.Height)
            second.Measure(new Size(availableSize.Width, secondHeight));

        return new Size(
            Math.Max(first.DesiredSize.Width, second.DesiredSize.Width),
            firstHeight + secondHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var first = InternalChildren[0];
        var second = InternalChildren[1];
        first.Arrange(new Rect(0, 0, finalSize.Width, first.DesiredSize.Height));
        second.Arrange(new Rect(0, first.DesiredSize.Height, finalSize.Width, second.DesiredSize.Height));
        return finalSize;
    }
}
