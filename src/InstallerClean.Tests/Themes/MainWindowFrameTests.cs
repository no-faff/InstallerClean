using System.Xml.Linq;

namespace InstallerClean.Tests.Themes;

// The main window as MainWindow.xaml writes it: a window of one size per page, which
// takes the height of its content for as long as it is open and cannot be resized or
// maximised.
public class MainWindowFrameTests
{
    private static readonly XNamespace Controls = "clr-namespace:InstallerClean.Controls";

    private static readonly XDocument MainWindow = ThemeXaml.Load("ThemeXaml.MainWindow.xaml");

    [Fact]
    public void The_window_takes_its_content_height_and_cannot_be_resized()
    {
        var window = MainWindow.Root!;

        Assert.Equal("NoResize", (string?)window.Attribute("ResizeMode"));
        Assert.Equal("Height", (string?)window.Attribute("SizeToContent"));
        Assert.Equal("CenterScreen", (string?)window.Attribute("WindowStartupLocation"));
    }

    [Fact]
    public void The_title_bar_holds_Minimise_and_Close_alone()
    {
        var buttons = MainWindow.Descendants(ThemeXaml.Presentation + "Button")
            .Where(e => ((string?)e.Attribute("Style"))?.Contains("Caption") == true)
            .Select(e => (string?)e.Attribute("Click"));

        Assert.Equal(["MinimizeClick", "CloseClick"], buttons);
    }

    [Fact]
    public void The_window_offers_no_edge_to_resize_by()
    {
        var chrome = MainWindow.Descendants().Single(e => e.Name.LocalName == "WindowChrome" && e.Attribute("CaptionHeight") is not null);

        Assert.Equal("0", (string?)chrome.Attribute("ResizeBorderThickness"));
    }

    [Fact]
    public void The_main_window_carries_no_line_for_files_missing_from_disk()
    {
        // Each file's own warning triangle and the Details window say which files
        // are missing; the main window's results hold no line for them.
        Assert.DoesNotContain(MainWindow.Descendants().SelectMany(e => e.Attributes()),
            a => a.Value.Contains("MissingFromDisk", StringComparison.Ordinal));
    }

    [Fact]
    public void The_result_stands_in_a_region_of_its_own_under_the_explanation_in_the_order_it_is_read()
    {
        var panel = MainWindow.Descendants(Controls + "ResultsFirstPanel").Single();
        var regions = panel.Elements(ThemeXaml.Presentation + "ScrollViewer").ToList();
        Assert.Equal(2, regions.Count);

        var named = regions[1].Descendants()
            .Select(e => (string?)e.Attribute(ThemeXaml.Xaml + "Name"))
            .Where(n => n is not null);
        Assert.Equal(
            ["PendingRebootBannerText", "ScanSignalText", "SourcesGivenUpText", "PutBackText"],
            named);
        Assert.Contains(regions[1].Descendants(ThemeXaml.Presentation + "Button"),
            b => (string?)b.Attribute("Command") == "{Binding Chrome.OpenRegisteredDetailsCommand}");
    }

    [Fact]
    public void Nothing_on_the_page_announces_a_newer_version_the_card_over_it_doing_that()
    {
        var page = MainWindow.Descendants(ThemeXaml.Presentation + "Grid")
            .Single(e => (string?)e.Attribute("IsEnabled") == "{Binding IsMainContentInteractive}"
                && (string?)e.Attribute("Margin") == "{StaticResource Margin.MainContent}");

        var bound = page.DescendantsAndSelf().Attributes()
            .Where(a => a.Value.Contains("HasNewerVersion") || a.Value.Contains("UpdateNotice"));

        Assert.Empty(bound);
    }

}
