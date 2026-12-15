using System.Xml.Linq;

namespace InstallerClean.Tests.Themes;

// The card saying a newer version is available, as MainWindow.xaml writes it: the line
// saying what Update now does, and What's new at the end of the card's second line.
public class UpdateOfferCardTests
{
    private static readonly XNamespace Xaml = ThemeXaml.Xaml;
    private static readonly XNamespace Presentation = ThemeXaml.Presentation;

    private static readonly XElement Card = ThemeXaml.Load("ThemeXaml.MainWindow.xaml")
        .Descendants(Presentation + "Grid")
        .Single(e => (string?)e.Attribute(Xaml + "Name") == "UpdateOfferOverlay");

    private static XElement Named(string name)
        => Card.Descendants().Single(e => (string?)e.Attribute(Xaml + "Name") == name);

    [Fact]
    public void The_line_saying_what_Update_now_does_sits_under_it_and_shows_only_with_it()
    {
        var button = Named("UpdateOfferUpdateNowButton");
        var line = Named("UpdateOfferUpdateNowNote");

        Assert.Same(line, button.ElementsAfterSelf().First());
        Assert.Equal("{loc:Translate UpdateNotice.UpdateNowNote}", (string?)line.Attribute("Text"));
        Assert.Equal((string?)button.Attribute("Visibility"), (string?)line.Attribute("Visibility"));
        Assert.Contains("ShowsUpdateNow", (string?)line.Attribute("Visibility"));
    }

    [Fact]
    public void What_s_new_ends_the_second_line_whatever_that_line_says()
    {
        var link = Named("UpdateOfferWhatsNewLink");

        Assert.Same(Named("UpdateOfferDetail"), link.Parent);
        Assert.Same(link, link.Parent!.Elements().Last());
        Assert.Contains("Chrome.UpdateNoticeDetailBeforeLink",
            (string?)link.Parent.Elements().First().Attribute("Text"));
        Assert.Null(link.Parent.Attribute("Visibility"));
    }
}
