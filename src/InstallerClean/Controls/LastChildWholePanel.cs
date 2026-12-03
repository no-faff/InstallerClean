using System.Windows;
using System.Windows.Controls;

namespace InstallerClean.Controls;

/// <summary>
/// Lays its children out one under another, as a vertical StackPanel does, except that
/// where the height it is given cannot hold them all, the last child keeps the height it
/// asks for and the children above it share what is left, in order, each taking what it
/// asks for until the height runs out. A child given less than it asks for is laid out at
/// that height, so a ScrollViewer there scrolls. Where the last child alone asks for more
/// than the whole height, it is given the whole height.
///
/// Where the height holds them all, each child is laid out at the height it asks for, top
/// to bottom with nothing between them, and the panel asks for their sum: the same layout
/// as a StackPanel.
/// </summary>
internal sealed class LastChildWholePanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        var children = InternalChildren;
        if (children.Count == 0)
            return new Size(0, 0);

        var last = children[children.Count - 1];
        last.Measure(availableSize);

        var width = last.DesiredSize.Width;
        var height = last.DesiredSize.Height;
        var left = Math.Max(0, availableSize.Height - last.DesiredSize.Height);
        for (var i = 0; i < children.Count - 1; i++)
        {
            var child = children[i];
            child.Measure(new Size(availableSize.Width, left));
            width = Math.Max(width, child.DesiredSize.Width);
            height += child.DesiredSize.Height;
            left = Math.Max(0, left - child.DesiredSize.Height);
        }

        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var heights = Heights(finalSize.Height, InternalChildren.Cast<UIElement>().Select(c => c.DesiredSize.Height).ToList());
        var top = 0.0;
        for (var i = 0; i < InternalChildren.Count; i++)
        {
            InternalChildren[i].Arrange(new Rect(0, top, finalSize.Width, heights[i]));
            top += heights[i];
        }

        return finalSize;
    }

    /// <summary>
    /// The height each child is laid out at, top to bottom, in a panel <paramref name="height"/>
    /// high whose children ask for <paramref name="wanted"/>: the last gets what it asks for, up
    /// to the whole height, and the others in order what they ask for of what is left.
    /// </summary>
    internal static IReadOnlyList<double> Heights(double height, IReadOnlyList<double> wanted)
    {
        var heights = new double[wanted.Count];
        if (wanted.Count == 0)
            return heights;

        var last = wanted.Count - 1;
        heights[last] = Math.Min(wanted[last], height);
        var left = Math.Max(0, height - heights[last]);
        for (var i = 0; i < last; i++)
        {
            heights[i] = Math.Min(wanted[i], left);
            left -= heights[i];
        }

        return heights;
    }
}
