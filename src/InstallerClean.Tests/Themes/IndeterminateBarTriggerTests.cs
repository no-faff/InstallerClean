using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml.Linq;
using InstallerClean.Helpers;

namespace InstallerClean.Tests.Themes;

// A progress bar with no count to show moves its stripes only while Windows
// animations are on. The stripes show when the bar's IsIndeterminate is true and
// AccessibilitySettings.Current.ReduceMotion is false, which a MultiDataTrigger
// in the ProgressBar template decides. The bar's own property is read through
// RelativeSource Self: through TemplatedParent the condition names the bar's own
// templated parent, which a bar placed in a window does not have, so it never
// holds, the stripes never show and nothing else fails (the bar is merely an
// empty track), which is why the template is applied here with WPF itself.
//
// The ProgressBar is parsed under the theme's own resources, with Components.xaml's
// implicit ProgressBar style, and its template applied. The stripes' parent holds
// no window, so what is read is what the trigger sets: IndeterminateBar's
// visibility and IndeterminatePole.IsRunning on IndeterminateStripes.
public class IndeterminateBarTriggerTests
{
    private static readonly XNamespace Xaml = ThemeXaml.Xaml;
    private static readonly XNamespace Presentation = ThemeXaml.Presentation;

    private static readonly Uri FontBase = new(AppContext.BaseDirectory.TrimEnd('\\', '/') + "/");

    // The theme's font family names the application's pack URI, which a test
    // process has loaded nothing by; the scheme is registered by PackUriHelper's
    // first use, as the overlay card tests do.
    static IndeterminateBarTriggerTests()
        => _ = System.IO.Packaging.PackUriHelper.Create(new Uri("application://"));

    [Theory]
    [InlineData(true, false, true)]   // animations on, no count: the stripes show and run
    [InlineData(true, true, false)]   // animations off, no count: the empty track
    [InlineData(false, false, false)] // a count: the fill is PART_Indicator's
    [InlineData(false, true, false)]
    public void The_stripes_run_only_for_a_bar_with_no_count_while_animations_are_on(
        bool isIndeterminate, bool reduceMotion, bool stripesRun)
    {
        LooseXaml.OnStaThread(() => WithReduceMotion(reduceMotion, () =>
        {
            var bar = Applied(isIndeterminate);
            AssertStripes(bar, stripesRun);
        }));
    }

    [Fact]
    public void Switching_animations_off_and_on_while_the_bar_is_up_stops_and_starts_the_stripes()
    {
        LooseXaml.OnStaThread(() => WithReduceMotion(false, () =>
        {
            var bar = Applied(isIndeterminate: true);
            AssertStripes(bar, true);

            SetReduceMotion(true);
            AssertStripes(bar, false);

            SetReduceMotion(false);
            AssertStripes(bar, true);

            bar.IsIndeterminate = false;
            AssertStripes(bar, false);
        }));
    }

    private static void AssertStripes(ProgressBar bar, bool running)
    {
        var shown = (Border)bar.Template.FindName("IndeterminateBar", bar);
        var stripes = (Border)bar.Template.FindName("IndeterminateStripes", bar);

        Assert.Equal(running, IndeterminatePole.GetIsRunning(stripes));
        Assert.Equal(running ? Visibility.Visible : Visibility.Collapsed, shown.Visibility);
    }

    private static ProgressBar Applied(bool isIndeterminate)
    {
        var host = (Grid)XamlReader.Parse(ComposedXaml(isIndeterminate));
        var bar = (ProgressBar)host.Children[0];
        bar.ApplyTemplate();
        return bar;
    }

    /// <summary>
    /// Runs <paramref name="body"/> with ReduceMotion set to <paramref name="value"/>
    /// and puts it back after. The setting is read from Windows and its setter is
    /// private, so a test reaches it through the setter by reflection, which is the
    /// property's own path to its change notification.
    /// </summary>
    private static void WithReduceMotion(bool value, Action body)
    {
        var original = AccessibilitySettings.Current.ReduceMotion;
        SetReduceMotion(value);
        try { body(); }
        finally { SetReduceMotion(original); }
    }

    private static void SetReduceMotion(bool value)
        => typeof(AccessibilitySettings)
            .GetProperty(nameof(AccessibilitySettings.ReduceMotion))!
            .GetSetMethod(nonPublic: true)!
            .Invoke(AccessibilitySettings.Current, new object[] { value });

    private static string ComposedXaml(bool isIndeterminate)
    {
        var resources = new XElement(Presentation + "Grid.Resources");

        // The three theme files go in whole and in order, as the overlay card
        // tests do; a property element at a file's top level other than the
        // merges fails the test rather than being dropped.
        foreach (var theme in new[] { "Primitives", "Tokens", "Components" })
        {
            foreach (var element in ThemeXaml.Load($"ThemeXaml.{theme}.xaml").Root!.Elements())
            {
                if (element.Name == Presentation + "ResourceDictionary.MergedDictionaries")
                    continue;
                Assert.False(element.Name.LocalName.Contains('.'),
                    $"{theme}.xaml sets {element.Name.LocalName} on its dictionary, which this test does not model.");
                resources.Add(element);
            }
        }

        var family = resources.Elements().Single(e => (string?)e.Attribute(Xaml + "Key") == "Type.FontFamily");
        family.Value = family.Value.Replace("pack://application:,,,/", FontBase.AbsoluteUri, StringComparison.Ordinal);

        var root = new XElement(Presentation + "Grid",
            new XAttribute("xmlns", Presentation.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "x", Xaml.NamespaceName),
            new XAttribute(XNamespace.Xmlns + "sys", "clr-namespace:System;assembly=mscorlib"),
            new XAttribute(XNamespace.Xmlns + "loc", "clr-namespace:InstallerClean.Resources"),
            new XAttribute(XNamespace.Xmlns + "a11y", "clr-namespace:InstallerClean.Helpers"),
            new XAttribute(XNamespace.Xmlns + "chrome", "clr-namespace:InstallerClean.Controls"),
            resources,
            new XElement(Presentation + "ProgressBar",
                new XAttribute("IsIndeterminate", isIndeterminate ? "True" : "False"),
                new XAttribute("Width", "200"), new XAttribute("Height", "8")));

        return LooseXaml.Prepared(root.ToString(SaveOptions.DisableFormatting), 1.0);
    }
}
