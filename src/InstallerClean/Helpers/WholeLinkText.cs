using System.Globalization;
using System.Text;

namespace InstallerClean.Helpers;

/// <summary>
/// The words of a link, drawn so that they never break across two lines. A link is a
/// short phrase set inside, or at the end of, a wrapping sentence, and one that splits
/// reads as two things. When the line is too full the whole link moves to the next line.
///
/// Two things can break a line inside a link, and each is closed here:
///
/// A space takes a break after it, so it becomes U+00A0 NO-BREAK SPACE.
///
/// Wherever two characters are not both ordinary letters or digits, U+2060 WORD JOINER
/// goes between them. Chinese, Japanese and Korean take a break between almost any two
/// characters, Thai, Lao, Khmer and Myanmar take them where the text is cut into words,
/// and punctuation (the apostrophe of "What's", a hyphen, a slash) takes them at its
/// edges. Letters and digits of every other script, with their combining marks, are left
/// bare, so a word in Arabic or Devanagari keeps the letter shapes its font draws and the
/// joiner is not asked to sit inside one.
///
/// WPF's line breaker honours both (the joiner's class is WJ, the no-break space's is
/// GL; see <see cref="InstallerPathText"/>). The text is only drawn this way. The link's
/// spoken name stays the plain words, which <see cref="LinkText.Apply"/> sets before the
/// characters go in. A link wider than the space it has is not cut: it runs past the edge
/// of the box, which is what holding it whole means.
/// </summary>
internal static class WholeLinkText
{
    // Spelled as escapes rather than typed, so they are visible in the editor and in a
    // diff and cannot be flattened to a plain space by tooling.
    private const char NoBreakSpace = '\u00A0';
    private const char WordJoiner = '\u2060';

    /// <summary>
    /// Returns <paramref name="text"/> with its spaces made no-break and a word joiner
    /// between every two characters a line could otherwise break between. A string this
    /// has already been through comes back unchanged, and an empty one comes back empty.
    /// </summary>
    public static string Keep(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        var kept = new StringBuilder(text.Length * 2);
        for (int i = 0; i < text.Length; i++)
        {
            var current = text[i] == ' ' ? NoBreakSpace : text[i];
            kept.Append(current);
            if (i + 1 < text.Length && NeedsJoiner(current, text[i + 1]))
                kept.Append(WordJoiner);
        }

        return kept.ToString();
    }

    private static bool NeedsJoiner(char before, char after)
    {
        // A pair that already has one, or has a no-break space on a side, cannot break.
        if (before is WordJoiner or NoBreakSpace || after is WordJoiner or NoBreakSpace or ' ')
            return false;

        // The two halves of one character outside the Basic Multilingual Plane, and a
        // combining mark with the letter it sits on, are not two places to break.
        if (char.IsLowSurrogate(after) || IsMark(after))
            return false;

        return !(IsOrdinary(before) && IsOrdinary(after));
    }

    private static bool IsMark(char c)
    {
        var category = char.GetUnicodeCategory(c);
        return category is UnicodeCategory.NonSpacingMark
            or UnicodeCategory.SpacingCombiningMark
            or UnicodeCategory.EnclosingMark;
    }

    // A letter or digit of a script whose words are cut at spaces, so that a line has
    // nowhere to break inside one.
    private static bool IsOrdinary(char c) =>
        (char.IsLetterOrDigit(c) || IsMark(c)) && !BreaksInsideWords(c);

    private static bool BreaksInsideWords(char c) =>
        char.IsSurrogate(c)
        || c is >= '\u0E00' and <= '\u0EFF'         // Thai, Lao
        || c is >= '\u1000' and <= '\u109F'         // Myanmar
        || c is >= '\u1100' and <= '\u11FF'         // Hangul jamo
        || c is >= '\u1780' and <= '\u17FF'         // Khmer
        || c is >= '\u2E80' and <= '\uA4CF'         // CJK radicals to Yi, kana and CJK ideographs among them
        || c is >= '\uAC00' and <= '\uD7AF'         // Hangul syllables
        || c is >= '\uF900' and <= '\uFAFF'         // CJK compatibility ideographs
        || c is >= '\uFE30' and <= '\uFE4F'         // CJK compatibility forms
        || c is >= '\uFF00' and <= '\uFFEF';        // half- and full-width forms
}
