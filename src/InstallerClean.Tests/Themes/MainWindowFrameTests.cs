using System.Xml.Linq;

namespace InstallerClean.Tests.Themes;

// The main window as MainWindow.xaml writes it: a window a person can resize and
// maximise, which opens fitted to its content's height, with a Maximise caption button
// whose glyph, spoken name and tooltip follow the window's state.
public class MainWindowFrameTests
{
    private static readonly XNamespace Xaml = ThemeXaml.Xaml;
    private static readonly XNamespace Controls = "clr-namespace:InstallerClean.Controls";

    private static readonly XDocument MainWindow = ThemeXaml.Load("ThemeXaml.MainWindow.xaml");

    [Fact]
    public void The_window_can_be_resized_and_is_written_to_take_its_content_height_as_it_opens()
    {
        var window = MainWindow.Root!;

        // WPF sizes the window to its content as it is shown; the code-behind then makes
        // the height the person's (MainWindow.EndFirstOpenFit).
        Assert.Equal("CanResize", (string?)window.Attribute("ResizeMode"));
        Assert.Equal("Height", (string?)window.Attribute("SizeToContent"));
    }

    [Fact]
    public void The_maximise_button_says_Maximise_and_says_Restore_Down_while_the_window_is_maximised()
    {
        var button = MainWindow.Descendants(Controls + "CaptionMaximiseButton")
            .Single(e => (string?)e.Attribute(Xaml + "Name") == "MaximiseButton");
        var style = button.Descendants(ThemeXaml.Presentation + "Style").Single();

        var normal = Setters(style.Elements(ThemeXaml.Presentation + "Setter"));
        var trigger = style.Descendants(ThemeXaml.Presentation + "DataTrigger").Single();
        var maximised = Setters(trigger.Elements(ThemeXaml.Presentation + "Setter"));

        Assert.Equal("Maximized", (string?)trigger.Attribute("Value"));
        Assert.Contains("WindowState", (string?)trigger.Attribute("Binding"));

        Assert.Equal("", normal["Content"]);
        Assert.Equal("{loc:Translate Automation.Maximise}", normal["AutomationProperties.Name"]);
        Assert.Equal("{loc:Translate Tooltip.Maximise}", normal["ToolTip"]);

        Assert.Equal("", maximised["Content"]);
        Assert.Equal("{loc:Translate Automation.Restore}", maximised["AutomationProperties.Name"]);
        Assert.Equal("{loc:Translate Tooltip.Restore}", maximised["ToolTip"]);
    }

    [Fact]
    public void The_page_holds_one_notice_the_one_saying_a_newer_version_is_available()
    {
        // A panel above the results takes its height from them, and the window's first
        // opening fits itself to whatever the page holds.
        var notices = MainWindow.Descendants(ThemeXaml.Presentation + "Border")
            .Where(e => (string?)e.Attribute("Style") == "{StaticResource UpdateNoticePanel}")
            .Select(e => (string?)e.Attribute("Visibility"));

        Assert.Equal(
            ["{Binding Chrome.HasNewerVersion, Converter={StaticResource BoolToVis}}"], notices);
    }

    private static Dictionary<string, string> Setters(IEnumerable<XElement> setters)
        => setters.ToDictionary(s => (string)s.Attribute("Property")!, s => (string)s.Attribute("Value")!);
}
