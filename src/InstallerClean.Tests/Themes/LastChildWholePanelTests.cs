using System.Windows;
using System.Windows.Controls;
using InstallerClean.Controls;

namespace InstallerClean.Tests.Themes;

// The panel holding the main window's explanation and the scan's result: one under the
// other at their full heights where there is room, and where there is not, the result
// (its last child) keeps its height and the explanation gets what is left.
public class LastChildWholePanelTests
{
    [Fact]
    public void With_room_for_both_each_child_takes_what_it_asks_for()
    {
        Assert.Equal(new[] { 300.0, 200.0 }, LastChildWholePanel.Heights(900, new[] { 300.0, 200.0 }));
    }

    [Fact]
    public void Short_of_room_the_last_child_keeps_its_height_and_the_first_gets_the_rest()
    {
        Assert.Equal(new[] { 150.0, 200.0 }, LastChildWholePanel.Heights(350, new[] { 300.0, 200.0 }));
    }

    [Fact]
    public void A_last_child_taller_than_the_panel_gets_the_whole_height_and_the_first_none()
    {
        Assert.Equal(new[] { 0.0, 350.0 }, LastChildWholePanel.Heights(350, new[] { 300.0, 500.0 }));
    }

    [Fact]
    public void Children_above_the_last_share_what_is_left_in_order()
    {
        Assert.Equal(new[] { 100.0, 50.0, 200.0 },
            LastChildWholePanel.Heights(350, new[] { 100.0, 120.0, 200.0 }));
    }

    // The panel laid out by WPF with two ScrollViewers, as the main window has it: with
    // room, both stand at their full heights one under the other and the panel asks for
    // their sum, as a StackPanel would; short of room, the first one is given less and
    // scrolls, and the last one is whole.
    [Fact]
    public void Laid_out_by_WPF_the_first_region_scrolls_and_the_last_stays_whole()
    {
        LooseXaml.OnStaThread(() =>
        {
            ScrollViewer Region(double contentHeight) => new()
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new Border { Height = contentHeight },
            };

            var explanation = Region(300);
            var result = Region(200);
            var panel = new LastChildWholePanel { VerticalAlignment = VerticalAlignment.Top };
            panel.Children.Add(explanation);
            panel.Children.Add(result);

            panel.Measure(new Size(600, 900));
            panel.Arrange(new Rect(0, 0, 600, 900));
            Assert.Equal(500, panel.DesiredSize.Height);
            Assert.Equal(300, explanation.ActualHeight);
            Assert.Equal(200, result.ActualHeight);
            Assert.Equal(300, result.TranslatePoint(new Point(0, 0), panel).Y);

            panel.Measure(new Size(600, 350));
            panel.Arrange(new Rect(0, 0, 600, 350));
            panel.UpdateLayout();
            Assert.Equal(150, explanation.ActualHeight);
            Assert.Equal(200, result.ActualHeight);
            Assert.Equal(150, explanation.ScrollableHeight);
            Assert.Equal(0, result.ScrollableHeight);
        });
    }
}
