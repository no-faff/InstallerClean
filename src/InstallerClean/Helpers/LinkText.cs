using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Documents;

namespace InstallerClean.Helpers;

/// <summary>
/// Keeps a <see cref="Hyperlink"/>'s words on one line (<see cref="WholeLinkText"/>), by
/// setting <c>a11y:LinkText.KeepWhole="True"</c> on it in XAML or calling
/// <see cref="Apply"/> on one built in code. Every link inside a TextBlock that wraps
/// takes it, including a link alone in its own TextBlock, which can still wrap inside
/// its own words when the box is narrower than they are.
///
/// A link drawn whole cannot wrap, so it is for links whose longest translation fits the
/// narrowest box they sit in; one longer than that wraps like any other text. The links
/// that take it are listed with their boxes in <c>WholeLinkFitTests</c>, which fails for one
/// that does not fit.
///
/// It rewrites the link's own Runs and nothing else: the text beside the link is the
/// sentence's and is left to wrap as it will. The strings stay as the translators wrote
/// them, as with the path treatments in <see cref="InstallerPathText"/>.
/// </summary>
public static class LinkText
{
    public static readonly DependencyProperty KeepWholeProperty =
        DependencyProperty.RegisterAttached(
            "KeepWhole", typeof(bool), typeof(LinkText),
            new PropertyMetadata(false, OnKeepWholeChanged));

    public static bool GetKeepWhole(DependencyObject element) => (bool)element.GetValue(KeepWholeProperty);

    public static void SetKeepWhole(DependencyObject element, bool value) => element.SetValue(KeepWholeProperty, value);

    // A link parsed from XAML has its attributes set before its Runs exist, so the
    // work waits for the end of its initialisation, when they are all there.
    private static void OnKeepWholeChanged(DependencyObject element, DependencyPropertyChangedEventArgs e)
    {
        if (element is not Hyperlink link || e.NewValue is not true)
            return;

        if (link.IsInitialized)
        {
            Apply(link);
            return;
        }

        void OnInitialized(object? sender, EventArgs args)
        {
            link.Initialized -= OnInitialized;
            Apply(link);
        }

        link.Initialized += OnInitialized;
    }

    /// <summary>
    /// Sets the link's spoken name to its words as the strings carry them, unless the
    /// link already has a name of its own, and then draws those words whole. The name
    /// is set first: left alone, a link is named from the text it draws, and a screen
    /// reader or voice command would be handed the invisible characters with it.
    /// </summary>
    public static void Apply(Hyperlink link)
    {
        var plain = new StringBuilder();
        foreach (var run in link.Inlines.OfType<Run>())
            plain.Append(run.Text);

        if (link.ReadLocalValue(AutomationProperties.NameProperty) == DependencyProperty.UnsetValue)
            AutomationProperties.SetName(link, plain.ToString());

        foreach (var run in link.Inlines.OfType<Run>())
            run.Text = WholeLinkText.Keep(run.Text);
    }
}
