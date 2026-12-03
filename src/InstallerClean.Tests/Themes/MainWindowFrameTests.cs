using System.Xml.Linq;

namespace InstallerClean.Tests.Themes;

// The main window as MainWindow.xaml writes it: a window a person can resize and
// maximise, whose size is never taken from its content, with a Maximise caption button
// whose glyph, spoken name and tooltip follow the window's state.
public class MainWindowFrameTests
{
    private static readonly XNamespace Xaml = ThemeXaml.Xaml;
    private static readonly XNamespace Controls = "clr-namespace:InstallerClean.Controls";

    private static readonly XDocument MainWindow = ThemeXaml.Load("ThemeXaml.MainWindow.xaml");

    [Fact]
    public void The_window_can_be_resized_and_is_never_sized_to_its_content()
    {
        var window = MainWindow.Root!;

        Assert.Equal("CanResize", (string?)window.Attribute("ResizeMode"));
        Assert.Null(window.Attribute("SizeToContent"));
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

    private static Dictionary<string, string> Setters(IEnumerable<XElement> setters)
        => setters.ToDictionary(s => (string)s.Attribute("Property")!, s => (string)s.Attribute("Value")!);
}
