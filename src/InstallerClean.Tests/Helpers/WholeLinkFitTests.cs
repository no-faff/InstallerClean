using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// A link drawn whole cannot wrap, so one wider than the line it sits on runs off the
/// edge of its box and is clipped. Every link the app draws whole must fit, in its
/// longest translation, with room to spare, in the narrowest box it can be given at 100%
/// text size; a link that does not fit is left to wrap.
///
/// Width is estimated from the characters: 0.55 of the font size for each Latin
/// character and 1.0 for each Chinese, Japanese or Korean one, and the estimate must be
/// no more than 1 / 1.2 of the box. The links kept whole in MainWindow.xaml are read from
/// the file, so a link added there with the attribute and no entry in the table below
/// fails.
///
/// The boxes: the update-offer card is at most 480 wide, less 28 each side of padding and
/// its border, and the main window's least width is measured as it opens from its bottom
/// row, taken here as 480, so the card is 376 inside. The update notice panel, the
/// report panel and the message dialog (360 across, less 32 each side of padding and its
/// border) are no narrower than that, and the left-alone details pane (a 700-wide window
/// least) is wider.
/// </summary>
public class WholeLinkFitTests
{
    private const double Margin = 1.2;
    private const double NarrowestBox = 376;

    // key, font size at its largest place, box, and whether only the [bracketed phrase] is the link.
    private static readonly (string Key, double Size, double Box, bool Phrase)[] KeptWhole =
    {
        ("UpdateNotice.Download", 15, NarrowestBox, false),
        ("UpdateNotice.WhatsNew", 13, NarrowestBox, false),
        ("Completion.ReportPanel.SeeReport", 13, NarrowestBox, false),
        ("Completion.ReportPanel.Intro", 13, NarrowestBox, true),
        ("Body.RegisteredMissingFromDisk.SeeAlso", 13, 390, true),
        ("UpdateCheck.Failed.ServerError", 13, 294, true),
        ("UpdateCheck.Failed.ResponseParseError", 13, 294, true),
    };

    // Links left to wrap, with the reason: the longest translation does not fit.
    private static readonly string[] LeftToWrap = { "UpdateNotice.DownloadNetFramework48" };

    [Theory]
    [MemberData(nameof(KeptWholeKeys))]
    public void A_link_kept_whole_fits_its_box_in_every_language(string key, double size, double box, bool phrase)
    {
        foreach (var (language, text) in Texts(key, phrase))
            Assert.True(Width(text, size) * Margin <= box,
                $"{key} in {language} is about {Width(text, size):0} wide for a box of {box}: \"{text}\"");
    }

    public static IEnumerable<object[]> KeptWholeKeys() =>
        KeptWhole.Select(k => new object[] { k.Key, k.Size, k.Box, k.Phrase });

    [Fact]
    public void A_link_too_long_for_its_box_is_not_kept_whole_in_the_window()
    {
        var kept = KeepWholeKeysInMainWindow();

        Assert.NotEmpty(kept);
        foreach (var key in kept)
            Assert.Contains(key, KeptWhole.Select(k => k.Key));
        foreach (var key in LeftToWrap)
        {
            Assert.DoesNotContain(key, kept);
            Assert.Contains(Texts(key, false), t => Width(t.Text, 15) * Margin > NarrowestBox);
        }
    }

    // The Run text key of each Hyperlink in MainWindow.xaml that has LinkText.KeepWhole.
    private static List<string> KeepWholeKeysInMainWindow([CallerFilePath] string here = "")
    {
        var xaml = File.ReadAllText(Path.Combine(SourceRoot(here), "InstallerClean", "MainWindow.xaml"));
        return Regex.Matches(xaml, @"<Hyperlink\b[^>]*LinkText\.KeepWhole=""True""[^>]*>\s*<Run Text=""\{loc:Translate ([A-Za-z0-9._]+)\}""")
            .Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToList();
    }

    private static string SourceRoot(string here) =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(here)!, "..", ".."));

    private static List<(string Language, string Text)> Texts(string key, bool phrase, [CallerFilePath] string here = "")
    {
        var found = new List<(string, string)>();
        var folder = Path.Combine(SourceRoot(here), "InstallerClean.Core", "Resources");
        foreach (var file in Directory.GetFiles(folder, "Strings*.resx"))
        {
            var value = XDocument.Load(file).Root!.Elements("data")
                .Where(d => (string?)d.Attribute("name") == key)
                .Select(d => (string?)d.Element("value")).FirstOrDefault();
            if (value is null)
                continue;
            if (phrase)
            {
                var m = Regex.Match(value, @"\[(.*?)\]");
                if (!m.Success)
                    continue;
                value = m.Groups[1].Value;
            }

            found.Add((Path.GetFileNameWithoutExtension(file), value));
        }

        Assert.NotEmpty(found);
        return found;
    }

    private static double Width(string text, double size) =>
        text.Sum(c => size * (IsWide(c) ? 1.0 : 0.55));

    private static bool IsWide(char c) =>
        c is >= '\u2E80' and <= '\uA4CF' or >= '\uAC00' and <= '\uD7AF'
            or >= '\uF900' and <= '\uFAFF' or >= '\uFF00' and <= '\uFFEF';
}
