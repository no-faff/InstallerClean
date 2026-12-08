using System.Xml.Linq;

namespace InstallerClean.Tests.Themes;

// About sizes its height to its content and is held to the work area, so what lies
// between its caption row and the say-thanks and Close rows scrolls where the content
// is taller than that. Those two rows stay outside the region, so Close is always there.
public class AboutWindowScrollTests
{
    private static readonly XNamespace Xaml = ThemeXaml.Xaml;
    private static readonly XNamespace Presentation = ThemeXaml.Presentation;

    [Fact]
    public void The_rows_above_say_thanks_scroll_and_Close_does_not()
    {
        var window = ThemeXaml.Load("ThemeXaml.AboutWindow.xaml").Root!;

        var region = Assert.Single(window.Descendants(Presentation + "ScrollViewer"));
        Assert.Equal("{StaticResource BodyScrollRegion}", (string?)region.Attribute("Style"));
        Assert.Equal("Auto", (string?)region.Attribute("VerticalScrollBarVisibility"));
        Assert.NotNull(region.Attribute("AutomationProperties.Name"));

        // The row that gives way is the one that takes what the others leave.
        var layout = region.Parent!;
        var rows = layout.Element(Presentation + "Grid.RowDefinitions")!.Elements().ToList();
        Assert.Equal("*", (string?)rows[(int)region.Attribute("Grid.Row")!].Attribute("Height"));

        var inside = region.Descendants().ToList();
        Assert.Contains(inside, e => (string?)e.Attribute(Xaml + "Name") == "VersionText");
        Assert.Contains(inside, e => (string?)e.Attribute(Xaml + "Name") == "AutoUpdateCheckBox");
        Assert.Equal(window.Descendants(Presentation + "Hyperlink").Count(),
            inside.Count(e => e.Name == Presentation + "Hyperlink"));
        Assert.DoesNotContain(inside, e => (string?)e.Attribute(Xaml + "Name") == "CloseButton");
    }
}
