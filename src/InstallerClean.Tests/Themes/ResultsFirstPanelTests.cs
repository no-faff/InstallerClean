using System.Windows;
using System.Windows.Controls;
using InstallerClean.Controls;

namespace InstallerClean.Tests.Themes;

// The panel holding the main window's explanation and the scan's result: one under the
// other at their full heights where there is room and, where there is not, the result
// (the second) gets its height first and the explanation (the first) what is left, never
// less than its lead line or half the room, whichever is less.
public class ResultsFirstPanelTests
{
    // The panel laid out by WPF with two ScrollViewers, as the main window has it.
    [Fact]
    public void Laid_out_by_WPF_the_explanation_gives_way_first_and_the_result_scrolls_only_past_the_room()
    {
        LooseXaml.OnStaThread(() =>
        {
            ScrollViewer Region(double contentHeight) => new()
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = new Border { Height = contentHeight },
            };

            var lead = new Border { Height = 64 };
            var intro = new StackPanel();
            intro.Children.Add(lead);
            intro.Children.Add(new Border { Height = 236 });
            var explanation = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Content = intro,
            };
            var result = Region(200);
            var panel = new ResultsFirstPanel { FloorElement = lead, VerticalAlignment = VerticalAlignment.Top };
            panel.Children.Add(explanation);
            panel.Children.Add(result);

            void LayOut(double height)
            {
                panel.Measure(new Size(600, height));
                panel.Arrange(new Rect(0, 0, 600, height));
                panel.UpdateLayout();
            }

            LayOut(900);
            Assert.Equal(500, panel.DesiredSize.Height);
            Assert.Equal(300, explanation.ActualHeight);
            Assert.Equal(200, result.ActualHeight);
            Assert.Equal(300, result.TranslatePoint(new Point(0, 0), panel).Y);

            LayOut(350);
            Assert.Equal(150, explanation.ActualHeight);
            Assert.Equal(150, explanation.ScrollableHeight);
            Assert.Equal(200, result.ActualHeight);
            Assert.Equal(0, result.ScrollableHeight);

            LayOut(220);
            Assert.Equal(64, explanation.ActualHeight);
            Assert.Equal(156, result.ActualHeight);
            Assert.Equal(44, result.ScrollableHeight);

            // A lead that grows takes the panel's measure again, though the explanation
            // asked for no more.
            lead.Height = 90;
            panel.UpdateLayout();
            Assert.Equal(90, explanation.ActualHeight);
            Assert.Equal(130, result.ActualHeight);
        });
    }
}
