using System.Globalization;
using System.Linq;
using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// A link's words kept on one line. Pure string work, so assertable without a UI
/// thread. That WPF's line breaker honours the no-break space and the word joiner
/// inside a Hyperlink's Run is not assertable here; it is settled on the running app.
///
/// The two characters are referenced as <c>(char)0xA0</c> and <c>(char)0x2060</c>,
/// never as literals, which tooling flattens to a plain space or drops.
/// </summary>
public class WholeLinkTextTests
{
    private const char Nbsp = (char)0xA0;
    private const char Wj = (char)0x2060;

    // The text of UpdateNotice.WhatsNew in each language the app ships, read from the
    // resx files, and three more single-word links.
    [Theory]
    [InlineData("What's new")]
    [InlineData("Neuigkeiten")]
    [InlineData("Novedades")]
    [InlineData("Nouveautés")]
    [InlineData("Yang baru")]
    [InlineData("Novità")]
    [InlineData("更新内容")]
    [InlineData("변경 사항")]
    [InlineData("Wat is er nieuw")]
    [InlineData("Co nowego")]
    [InlineData("Novidades")]
    [InlineData("Что нового")]
    [InlineData("Yenilikler")]
    [InlineData("Що нового")]
    [InlineData("Có gì mới")]
    [InlineData("更新內容")]
    [InlineData("Download .NET Framework 4.8")]
    [InlineData("Download")]
    public void Every_place_a_line_could_break_inside_the_link_is_closed(string link)
    {
        var kept = WholeLinkText.Keep(link);

        for (int i = 0; i + 1 < kept.Length; i++)
            Assert.True(CannotBreakBetween(kept[i], kept[i + 1]),
                $"a line can break inside \"{Show(kept)}\" between index {i} and {i + 1}");
    }

    [Theory]
    [InlineData("What's new")]
    [InlineData("更新内容")]
    [InlineData("변경 사항")]
    [InlineData("Neuigkeiten")]
    [InlineData("Có gì mới")]
    public void Taking_out_the_invisible_characters_gives_back_the_words(string link)
    {
        var kept = WholeLinkText.Keep(link);

        Assert.DoesNotContain(' ', kept);
        Assert.Equal(link, kept.Replace(Wj.ToString(), "").Replace(Nbsp, ' '));
    }

    [Fact]
    public void A_space_becomes_a_no_break_space_and_an_apostrophe_is_bound_either_side()
    {
        Assert.Equal("What" + Wj + "'" + Wj + "s" + Nbsp + "new", WholeLinkText.Keep("What's new"));
    }

    [Fact]
    public void Chinese_gets_a_joiner_between_every_character()
    {
        Assert.Equal("更" + Wj + "新" + Wj + "内" + Wj + "容", WholeLinkText.Keep("更新内容"));
    }

    [Fact]
    public void A_plain_word_is_left_bare()
    {
        Assert.Equal("Neuigkeiten", WholeLinkText.Keep("Neuigkeiten"));
        Assert.Equal("Что" + Nbsp + "нового", WholeLinkText.Keep("Что нового"));
    }

    [Fact]
    public void A_combining_mark_and_a_surrogate_pair_are_not_split()
    {
        // e + U+0301, and U+20BB7 (a CJK ideograph outside the Basic Multilingual Plane).
        var kept = WholeLinkText.Keep("e\u0301x" + char.ConvertFromUtf32(0x20BB7) + "x");

        Assert.Equal("e\u0301x" + Wj + char.ConvertFromUtf32(0x20BB7) + Wj + "x", kept);
    }

    [Theory]
    [InlineData("What's new")]
    [InlineData("更新内容")]
    [InlineData("변경 사항")]
    public void A_string_it_has_already_been_through_comes_back_unchanged(string link)
    {
        var once = WholeLinkText.Keep(link);

        Assert.Equal(once, WholeLinkText.Keep(once));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Nothing_comes_back_as_empty(string? link)
    {
        Assert.Equal(string.Empty, WholeLinkText.Keep(link));
    }

    // Judged here on its own terms and not by calling the code under test: two
    // characters can be broken between unless one is a joiner or a no-break space, a
    // mark joins the character before it, or both are letters or digits of a script that
    // is cut into words at spaces (not Thai, Lao, Myanmar, Khmer or the CJK blocks).
    private static bool CannotBreakBetween(char before, char after)
    {
        if (before == Wj || after == Wj || before == Nbsp || after == Nbsp)
            return true;
        if (char.IsLowSurrogate(after))
            return true;
        var category = char.GetUnicodeCategory(after);
        if (category is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark)
            return true;
        return CutAtSpaces(before) && CutAtSpaces(after);
    }

    private static bool CutAtSpaces(char c) =>
        char.IsLetterOrDigit(c) && !char.IsSurrogate(c)
        && !(c is >= '\u0E00' and <= '\u0EFF' or >= '\u1000' and <= '\u11FF'
            or >= '\u1780' and <= '\u17FF' or >= '\u2E80' and <= '\uA4CF'
            or >= '\uAC00' and <= '\uD7AF' or >= '\uF900' and <= '\uFAFF'
            or >= '\uFE30' and <= '\uFE4F' or >= '\uFF00' and <= '\uFFEF');

    private static string Show(string text) =>
        string.Concat(text.Select(c => c == Wj ? "<WJ>" : c == Nbsp ? "<NBSP>" : c.ToString()));
}
