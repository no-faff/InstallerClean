using System;
using System.Globalization;
using System.Reflection;
using InstallerClean.Resources;
using InstallerClean.Services;

namespace InstallerClean.Helpers;

internal static class DisplayHelpers
{
    internal static string GetVersionString()
    {
        var version = Assembly.GetExecutingAssembly().GetName().Version;
        return version is not null
            ? string.Format(Strings.Version_Display, $"{version.Major}.{version.Minor}.{version.Build}")
            : string.Empty;
    }

    /// <summary>
    /// A size as a person reads it, in binary units from bytes up to terabytes, each
    /// unit 1,024 of the one below. The figure carries the group and decimal
    /// separators of the reader's region, as <see cref="FormatCount"/> does, so a
    /// figure in the band between 1,000 and 1,024 of a unit reads "1,023.9 MB" in
    /// English and "1.023,9 MB" in German. The resx value for each unit places the
    /// unit and nothing else; the figure arrives already formatted.
    ///
    /// THE UNIT IS CHOSEN ON THE FIGURE AS IT PRINTS. A size a few bytes short of the
    /// next unit rounds up to 1,024 of the one below it, so each step compares the
    /// rounded figure rather than the raw one, and such a size reads "1.00 GB" where
    /// comparing the raw one would print "1,024.0 MB". The rounding is
    /// <see cref="Printed"/>'s, which sends a figure exactly halfway between two
    /// printed values to the even one. <see cref="FormatSizeForMachine"/> rounds
    /// through it too, so for any size the digits match those it prints, apart from
    /// three things: the group separator, the terabyte unit and the step just
    /// described.
    ///
    /// THE MACHINE-READ LINES DO NOT COME THROUGH HERE. The Application-channel
    /// entries take <see cref="FormatSizeForMachine"/>, for the reason given there.
    /// </summary>
    internal static string FormatSize(long bytes)
    {
        if (bytes < 1_024)
            return string.Format(Strings.Display_Size_B, bytes.ToString("N0", Localisation.FormatCulture));

        var kilobytes = Printed(bytes, 1_024, 1);
        if (kilobytes < 1_024)
            return Sized(Strings.Display_Size_KB, kilobytes, "N1");

        var megabytes = Printed(bytes, 1_048_576, 1);
        if (megabytes < 1_024)
            return Sized(Strings.Display_Size_MB, megabytes, "N1");

        var gigabytes = Printed(bytes, 1_073_741_824, 2);
        if (gigabytes < 1_024)
            return Sized(Strings.Display_Size_GB, gigabytes, "N2");

        return Sized(Strings.Display_Size_TB, Printed(bytes, 1_099_511_627_776, 2), "N2");
    }

    /// <summary>
    /// The size in <paramref name="unit"/>s, rounded to the places it prints to, a
    /// figure exactly halfway going to the even digit. Both size forms round through
    /// here, so the window and the Application-channel entries print the same digits,
    /// and <see cref="FormatSize"/> chooses its unit on the figure it prints.
    ///
    /// Decimal holds the quotient to 28 significant digits. A whole number of bytes
    /// over a power of two lands either exactly on a halfway point, which decimal
    /// holds exactly, or many orders of magnitude further from one than that, so the
    /// rounding gives what it would give the exact quotient. Double formatting is not
    /// used: .NET Framework rounds a halfway figure away from zero when it formats a
    /// double, where this rounds it to the even digit.
    /// </summary>
    private static decimal Printed(long bytes, long unit, int places) =>
        Math.Round((decimal)bytes / unit, places, MidpointRounding.ToEven);

    private static string Sized(string template, decimal figure, string format) =>
        string.Format(template, figure.ToString(format, Localisation.FormatCulture));

    /// <summary>
    /// A size as the Application-channel entries carry it: no group separator, and
    /// gigabytes as the largest unit, so a cache of two terabytes reads
    /// "2048.00 GB". Tooling matches those entries on their exact text, which is why
    /// the counts on the same lines are bare digits (see <see cref="FormatCount"/>).
    /// A group separator in a size splits the figure for anything taking it by its
    /// digits, which stops at the separator and reads the part in front of it. A
    /// terabyte unit is one no match written against these entries expects, so
    /// gigabytes stay the largest unit here.
    ///
    /// The figure is rounded by <see cref="Printed"/>, as on the window, so the two
    /// forms print the same digits for a size in the same unit, a figure exactly
    /// halfway between two printed values included.
    ///
    /// The culture is the caller's. On those lines it is the en-GB scope
    /// MachineContract puts round the whole entry, which is what makes the decimal
    /// separator a full stop on every machine.
    /// </summary>
    internal static string FormatSizeForMachine(long bytes) => bytes switch
    {
        >= 1_073_741_824 => Sized(Strings.Display_Size_GB, Printed(bytes, 1_073_741_824, 2), "F2"),
        >= 1_048_576 => Sized(Strings.Display_Size_MB, Printed(bytes, 1_048_576, 1), "F1"),
        >= 1_024 => Sized(Strings.Display_Size_KB, Printed(bytes, 1_024, 1), "F1"),
        _ => string.Format(Strings.Display_Size_B, bytes.ToString(Localisation.FormatCulture)),
    };

    /// <summary>
    /// A count as the reader's region writes it, so that four figures carry the
    /// group separator that region uses: a comma in English, a full stop in German,
    /// a space in French. It reads <see cref="Localisation.FormatCulture"/>, which
    /// is where <see cref="FormatSize"/> takes its separators from, so a count and a
    /// size in one sentence are punctuated alike.
    ///
    /// THE MACHINE-READ LINES DO NOT COME THROUGH HERE. Tooling matches the
    /// Application-channel entries and the "\d+ errors:" stdout header on their
    /// exact text, so those call sites pass the number itself and it renders as
    /// bare digits.
    ///
    /// A COUNT INSIDE AN EXCEPTION MESSAGE STAYS BARE TOO, ON A DIFFERENT FOOTING.
    /// That sentence is composed where it is thrown, under whatever culture the app
    /// is running in, and it reaches the audit line already in that language, so
    /// nothing reading it is matching English. What keeps its numbers bare is the
    /// digits themselves: anything picking a figure out of that line by its digits
    /// stops at a group separator and takes the part in front of it, so a grouped
    /// count reads back as a smaller one and says nothing about having done so.
    /// Bare, the whole figure is there to be read or none of it is.
    /// </summary>
    internal static string FormatCount(int count) =>
        count.ToString("N0", Localisation.FormatCulture);

    /// <summary>
    /// The line saying the app is waiting for <paramref name="root"/> to answer, a root as
    /// the check on the installers in source folders takes it: a drive letter and its colon
    /// is named as a drive, and a share, or a path of any other form, as it is spelled
    /// (<see cref="SourceRootName"/>).
    /// </summary>
    internal static string WaitingFor(string root) =>
        DeclaredProductCheck.IsDriveLetter(root)
            ? string.Format(Strings.Status_WaitingForDrive, SourceRootName(root))
            : string.Format(Strings.Status_WaitingForPath, SourceRootName(root));

    /// <summary>
    /// The name a screen reader speaks for the button that stops the wait on
    /// <paramref name="root"/>: the button's own words with the drive or share after them,
    /// a drive being told from a share or other path by the same test as
    /// <see cref="WaitingFor"/>, so the line and the button name it the same way.
    /// </summary>
    internal static string StopWaitingFor(string root) =>
        DeclaredProductCheck.IsDriveLetter(root)
            ? string.Format(Strings.Automation_StopWaitingForDrive, SourceRootName(root))
            : string.Format(Strings.Automation_StopWaitingForPath, SourceRootName(root));

    /// <summary>
    /// <paramref name="root"/> as every line naming a drive or share writes it: a drive
    /// letter in capitals with its colon, whatever case the records spell it in, and a
    /// share or a path of any other form exactly as it is spelled. A drive is told from the
    /// rest by the check's own test (<see cref="DeclaredProductCheck.IsDriveLetter"/>).
    ///
    /// THE CAPITAL IS THE INVARIANT ONE. Upper-casing in the language the app shows would
    /// turn "i:" into "İ:" under Turkish, which names no drive.
    /// </summary>
    internal static string SourceRootName(string root) =>
        DeclaredProductCheck.IsDriveLetter(root) ? char.ToUpperInvariant(root[0]) + ":" : root;

    /// <summary>
    /// What a screen reader speaks for a waiting <paramref name="line"/> while the button that
    /// stops the wait is on screen: the line as drawn, then the key that presses the button
    /// and what pressing it leaves alone. The key is read from the button's label in the
    /// language the app is showing (<see cref="AccessKeyOf"/>), so the sentence names the key
    /// that label carries. A label carrying no key leaves the line as it is.
    /// </summary>
    internal static string WaitingLineWithStopKey(string line) =>
        AccessKeyOf(Strings.Action_StopWaiting) is { } key
            ? string.Format(Strings.Automation_WaitingLineWithStopKey, line, key, Strings.Status_StopWaitingLeavesAlone)
            : line;

    /// <summary>
    /// What the language the app is showing puts after a sentence's closing mark and
    /// before the next sentence: the whitespace <c>Display.SentenceSeparator</c> ends with.
    /// A space in a language that spaces its sentences, and nothing in Japanese and
    /// Chinese, whose full-width marks carry their own spacing. It follows a part of a
    /// spoken line that carries its own stop, colon or question mark, where the separator
    /// would put a second stop after the first.
    /// </summary>
    internal static string SentenceSpace
    {
        get
        {
            var separator = Strings.Display_SentenceSeparator;
            return separator[separator.TrimEnd().Length..];
        }
    }

    /// <summary>
    /// The marks a line can end in that close it as a sentence for a screen reader, in the
    /// half-width and full-width forms the app's languages draw.
    /// </summary>
    private const string ClosingMarks = ".!?:…。！？：";

    /// <summary>
    /// <paramref name="lines"/> as one line for a screen reader to speak as sentences of
    /// their own, each trimmed and the blank ones left out. A line ending in its own
    /// closing mark is followed by <see cref="SentenceSpace"/>, and any other by
    /// <c>Display.SentenceSeparator</c>, which puts in the stop the line does not carry.
    /// The last line keeps the ending it has.
    /// </summary>
    internal static string SpokenSentences(params string[] lines)
    {
        var spoken = lines.Select(line => line.Trim()).Where(line => line.Length > 0).ToList();
        var joined = new System.Text.StringBuilder();
        for (var i = 0; i < spoken.Count; i++)
        {
            joined.Append(spoken[i]);
            if (i == spoken.Count - 1) break;
            joined.Append(ClosingMarks.Contains(spoken[i][^1])
                ? SentenceSpace
                : Strings.Display_SentenceSeparator);
        }

        return joined.ToString();
    }

    /// <summary>
    /// The access key <paramref name="label"/> gives its control, as WPF reads it: the
    /// character after the first underscore that is not doubled, a doubled underscore
    /// being a literal one. Upper case in the language the app is showing, as a key is
    /// named. Null where the label marks none.
    /// </summary>
    internal static char? AccessKeyOf(string label)
    {
        for (var i = 0; i < label.Length - 1; i++)
        {
            if (label[i] != '_') continue;
            if (label[i + 1] == '_')
            {
                i++;
                continue;
            }

            return char.ToUpper(label[i + 1], Localisation.UiCulture);
        }

        return null;
    }

    /// <summary>
    /// A scan's time for the status line: in whole milliseconds where that figure is under
    /// a thousand, otherwise in seconds to one decimal place, each rounded as
    /// <see cref="WholeUnits"/> rounds. The unit is chosen on the rounded figure, so 999.6
    /// ms reads 1.0s.
    /// </summary>
    internal static string FormatElapsed(TimeSpan elapsed)
    {
        var milliseconds = WholeUnits(elapsed.Ticks, TimeSpan.TicksPerMillisecond);
        return milliseconds < 1000
            ? string.Format(Localisation.FormatCulture, Strings.Display_Elapsed_Ms, milliseconds)
            : string.Format(Localisation.FormatCulture, Strings.Display_Elapsed_S, SecondsToATenth(elapsed));
    }

    /// <summary>
    /// Natural-language elapsed time for body copy. Renders sub-second
    /// scans as "less than a second" and second-plus scans as
    /// "{N.N} seconds" so an all-clean overlay reads as a sentence
    /// rather than a CLI status pill. <see cref="FormatElapsed"/> stays
    /// the right call for the short-form metadata pills.
    /// </summary>
    internal static string FormatElapsedLong(TimeSpan elapsed) =>
        elapsed.Ticks < TimeSpan.TicksPerSecond
            ? Strings.Display_ElapsedLong_LessThanASecond
            : string.Format(Localisation.FormatCulture, Strings.Display_ElapsedLong_Seconds, SecondsToATenth(elapsed));

    /// <summary>
    /// <paramref name="elapsed"/> in seconds to the nearest tenth, as a decimal, which the
    /// resx value's F1 prints digit for digit.
    /// </summary>
    private static decimal SecondsToATenth(TimeSpan elapsed) =>
        WholeUnits(elapsed.Ticks, TimeSpan.TicksPerSecond / 10) / 10m;

    /// <summary>
    /// <paramref name="ticks"/> as a whole number of units <paramref name="unit"/> ticks
    /// long, to the nearest, a tie going to the even one. Worked out on the tick count
    /// itself, the answer is the same on both runtimes. F0 and F1 on a double from
    /// TotalMilliseconds or TotalSeconds round it differently on each: .NET Framework
    /// rounds the double's fifteen-digit form with a tie away from zero, giving 13ms for
    /// 12.5 ms where .NET 10 gives 12ms.
    /// </summary>
    internal static long WholeUnits(long ticks, long unit)
    {
        var whole = ticks / unit;
        var twiceTheRest = Math.Abs(ticks % unit) * 2;
        if (twiceTheRest > unit || (twiceTheRest == unit && whole % 2 != 0))
            whole += ticks < 0 ? -1 : 1;
        return whole;
    }

    internal enum PluralCategory { One, Few, Many, Other }

    /// <summary>
    /// Unicode CLDR plural category for <paramref name="culture"/>, so a language
    /// with more than English's one/other split (Russian's 2-4 "few", etc) selects
    /// the right fragment. Integer counts only. Takes the culture explicitly so it
    /// is testable without process-global state.
    ///
    /// THIS ANSWERS ONE OF THE TWO QUESTIONS A COUNT ASKS, and the arms below are
    /// written for that one: which form a noun takes after a numeral. Russian's 21 is
    /// One because "21 файл" is what a Russian writes, and Turkish is Other at every
    /// count because a Turkish noun does not inflect after one. Both are right, and
    /// neither says anything about whether a sentence should read "this file" or
    /// "these files". <see cref="CountQuestion"/> is where that second question lives.
    /// </summary>
    internal static PluralCategory CategoryFor(CultureInfo culture, int count)
    {
        int n = count < 0 ? -count : count;
        switch (culture.TwoLetterISOLanguageName)
        {
            case "ru":
            case "uk": // East Slavic: one / few / many
                int mod10 = n % 10, mod100 = n % 100;
                if (mod10 == 1 && mod100 != 11) return PluralCategory.One;
                if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) return PluralCategory.Few;
                return PluralCategory.Many;
            case "pl": // Polish one / few / many. "one" is strictly n==1, NOT the
                       // East Slavic rule (where 21, 31, ... are also "one"); few =
                       // n%10 in 2..4 and n%100 not in 12..14; many = the rest
                       // (including 0 and the 11..14 band).
            {
                int m10 = n % 10, m100 = n % 100;
                if (n == 1) return PluralCategory.One;
                if (m10 >= 2 && m10 <= 4 && (m100 < 12 || m100 > 14)) return PluralCategory.Few;
                return PluralCategory.Many;
            }
            case "fr":
            case "pt": // 0 and 1 are singular
                return n is 0 or 1 ? PluralCategory.One : PluralCategory.Other;
            case "tr": // Turkish: a noun stays singular after a numeral ("5 dosya",
                       // never "dosyalar"), so the count sentence does not inflect.
                return PluralCategory.Other;
            case "ja":
            case "ko":
            case "zh":
            case "id":
            case "vi": // no count inflection
                return PluralCategory.Other;
            default: // en, de, es, it, ...: singular only at exactly 1
                return n == 1 ? PluralCategory.One : PluralCategory.Other;
        }
    }

    /// <summary>
    /// Which of the two questions a counted string's ONE form answers. They are
    /// different questions, and one function answering both is what put the plural
    /// sentence on the delete confirmation at a single file in six languages, and the
    /// singular one at twenty-one files in two more.
    ///
    /// <see cref="Grammatical"/> is "what form does this noun take after this
    /// numeral". That is CLDR, it varies by language, and
    /// <see cref="CategoryFor(CultureInfo, int)"/> answers it. <see cref="Cardinality"/>
    /// is "is this exactly one", which decides between "this file" and "these files"
    /// and is n == 1 in every language there is.
    ///
    /// THE LINE BETWEEN THEM IS WHETHER THE ONE-FORM CARRIES THE NUMBER. A one-form
    /// with a {0} in it shows the reader a numeral and must agree with it, so it is
    /// grammatical. A one-form asserting oneness in words, with no placeholder to put
    /// a number in, is cardinality: nothing in it can agree with anything, and its
    /// only claim is that there is one. A {0} that lists the files' paths carries no
    /// number either, so a one-form with one is cardinality too.
    /// </summary>
    internal enum CountQuestion { Grammatical, Cardinality }

    /// <summary>
    /// The question <paramref name="keyPrefix"/>'s one-form answers, so no call site
    /// has to choose. The call site could not choose well anyway: whether a sentence
    /// shows a numeral or asserts oneness in words is a property of the sentence, and
    /// the sentence is what the prefix names.
    ///
    /// THERE IS NO DEFAULT ARM AND THAT IS THE POINT OF THE SHAPE. A prefix nobody has
    /// classified throws here rather than being absorbed into either class, because a
    /// list that quietly answers for something it has never been told about is the
    /// failure this repository keeps finding in its own instruments. The list of
    /// counted prefixes in CountedStringTests was itself four short for a whole
    /// release, and said nothing; a check that is silently narrower than its subject
    /// reads exactly like one that covers it.
    ///
    /// CountedStringTests calls this for every counted prefix the app passes, and
    /// renders the cardinality ones in every language, so an unclassified or
    /// misfiled prefix fails a push rather than a user's screen. The throw is the
    /// backstop under those tests, not the detector.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A counted prefix with no class, which is a defect in this switch and not a
    /// machine state: a new counted string is classified here in the same edit that
    /// adds it to the resx.
    /// </exception>
    internal static CountQuestion QuestionFor(string keyPrefix) => keyPrefix switch
    {
        // The noun slots. No numeral of their own because they ARE the noun a numeral
        // elsewhere governs, so they are grammatical by definition, and they are the
        // one class the text cannot be read to work out: they look like cardinality
        // and behave like agreement. PluraliseFile(21) must stay "файл".
        "Plural.Error" or "Plural.File" or "Plural.Package" or "Plural.Patch"
            or "Plural.Product" => CountQuestion.Grammatical,

        // A numeral governing a noun. The one-form spells {0} out, so it has to agree
        // with the number the reader can see, whatever that language's rule is.
        "Cli.DeletedFiles" or "Cli.DeletingFiles" or "Cli.EventLogMissingFromDisk"
            or "Cli.EventLogScanWithheld" or "Cli.EventLogScanWithheldPatchFiles"
            or "Cli.EventLogSupersededHeldBack"
            or "Cli.EventLogSourcesGivenUp" or "Cli.EventLogSourcesGivenUpScanNotice"
            or "Cli.EventLogSourcesGivenUpCheckNotice"
            or "Cli.FoundOrphans"
            or "Cli.MissingFromDisk" or "Cli.MovedFiles" or "Cli.MovingFiles"
            or "Completion.FailedCount" or "Completion.FailedCountDelete"
            or "Completion.HeldBack"
            or "Completion.MoveCancelledSummary" or "Completion.MoveSummary"
            or "Completion.PermanentDeleteCancelledSummary"
            or "Completion.PermanentDeleteSummary"
            or "Summary.MissingFromDisk" or "Summary.MissingFromDisk.OtherPrograms"
            or "Summary.MissingFromDisk.Unnamed" or "Summary.OrphanedToCleanUp"
            or "Summary.RegisteredStillUsed" or "Summary.RegisteredWindow"
            or "Summary.RegisteredWindow.Missing"
            => CountQuestion.Grammatical,

        // Oneness asserted in words. "This file will be deleted permanently" names no
        // number and agrees with nothing; it is simply false of twenty-one files and
        // false of none. Several of these carry a numeral in their PLURAL and none in
        // their singular, which is why the classification reads the one-form alone.
        "Confirm.DeletePermanently" or "Confirm.MoveDestination"
            or "Error.AccessDenied" or "Error.FileInUse" or "Error.IOFailure"
            or "Error.UnknownError" or "Error.FileKeptChanging" or "Error.SpareCopyStayed"
            or "Error.SourceIsReparsePoint" or "Error.CandidateOutsideCache"
            or "Completion.RecentChange"
            // "One file" or "this file" against "these files", or "where it belongs"
            // against "where they belong", where {0} lists the files' names or paths and
            // is never a number. The LeftInHand plurals open on a count ({2} files), a
            // numeral in the plural alone, which CardinalCategoryFor's paucal band serves.
            or "Cli.PutBackLeftInHand" or "Cli.ScanLeftInHand" or "Summary.LeftInHand"
            or "Cli.PutBackPutBack" or "Cli.ScanPutBack"
            or "Cli.SpareCopy" or "Completion.SpareCopy"
            // "The file listed above" against "the 3 files listed above": the one-form
            // names no number.
            or "Cli.CoverLostFailedDelete" or "Cli.CoverLostFailedMove"
            => CountQuestion.Cardinality,

        _ => throw new ArgumentOutOfRangeException(nameof(keyPrefix), keyPrefix,
            "A counted string with no class. Add it to QuestionFor and to "
            + "CountedStringTests.CountedPrefixes in the same edit as the resx key. "
            + "It is Cardinality if its one-form asserts oneness in words with no number "
            + "in it, Grammatical otherwise."),
    };

    /// <summary>
    /// The resx form to take for a string whose one-form asserts oneness in words:
    /// One at exactly one, in every language, and at no other count anywhere.
    ///
    /// FEW AND MANY ARE LEFT WHERE CLDR PUT THEM, WHICH IS THE PART THAT IS NOT
    /// OBVIOUS AND MUST NOT BE TIDIED AWAY. Several of these strings carry a numeral in
    /// their PLURAL and none in their singular, so their plural side is still a numeral
    /// governing a noun and still wants its paucal band.
    ///
    /// A CARDINALITY KEY WHOSE COUNTED NOUN SITS INSIDE THE SENTENCE SHIPS A .Few IN
    /// POLISH, RUSSIAN AND UKRAINIAN, SO THE BAND IS LOAD-BEARING RATHER THAN
    /// THEORETICAL: the numeral governs that noun directly. Where a key's noun arrives
    /// through a slot Plural.File fills, the noun agrees there instead and an override on
    /// the outer key would be character-identical to its own .Plural, so such a key
    /// carries none. Collapsing everything that is not One into Other would put the
    /// five-and-up form on a count of three wherever the first case applies, and the band
    /// is pinned on the selector besides, by
    /// CountedStringTests.The_cardinality_selector_keeps_its_paucal_band.
    ///
    /// A CLDR One that is not exactly one becomes Other rather than Many. Nothing
    /// special applies to it, so it wants the plain plural, and a Many override written
    /// for the five-and-up band has no business turning up at 21.
    /// </summary>
    internal static PluralCategory CardinalCategoryFor(CultureInfo culture, int count)
    {
        int n = count < 0 ? -count : count;
        if (n == 1) return PluralCategory.One;

        var grammatical = CategoryFor(culture, count);
        return grammatical == PluralCategory.One ? PluralCategory.Other : grammatical;
    }

    /// <summary>
    /// The resx form to take for <paramref name="count"/>, answering whichever of the
    /// two questions <paramref name="question"/> names. The whole of the difference
    /// between them lives here and in <see cref="CardinalCategoryFor"/>; every caller
    /// reaches it through <see cref="Pluralise(int, string, string, string)"/>, which
    /// looks the question up from the key rather than being told.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A question with no answer here, which is a defect in this switch: the enum and
    /// this method are edited together or not at all.
    /// </exception>
    internal static PluralCategory CategoryFor(CultureInfo culture, int count, CountQuestion question) =>
        question switch
        {
            CountQuestion.Grammatical => CategoryFor(culture, count),
            CountQuestion.Cardinality => CardinalCategoryFor(culture, count),
            _ => throw new ArgumentOutOfRangeException(nameof(question), question,
                "A count question with no selector. Add it here in the same edit as "
                + "the CountQuestion member."),
        };

    // An override key exists only in a satellite, so it has no typed accessor and
    // is read by name. Strings.Find is the door for exactly that: it resolves at
    // the app's UI culture and spends the installer-folder token, so an override
    // on a key naming the cache folder cannot reach a screen raw in that one
    // language. Named for what the read is, the lookup missing being the normal
    // answer here rather than a fault.
    private static string? Override(string key) => Strings.Find(key);

    /// <summary>
    /// The language the counted sentence is actually being read in, which is the only
    /// thing a plural rule may be taken from.
    ///
    /// IT IS NOT <see cref="Localisation.UiCulture"/>, AND THE DIFFERENCE IS NOT
    /// COSMETIC. That is the culture the machine is running under, or the one the user
    /// picked; the TEXT comes from whichever satellite the ResourceManager's fallback
    /// chain actually reached, and on a culture with no satellite that is the English
    /// neutral. <see cref="CategoryFor(CultureInfo, int)"/> switches on a two-letter
    /// code, so taking the rule from the requested culture would apply one language's
    /// arm to a sentence written in another.
    ///
    /// TWO FAMILIES SIT ON THAT LINE. Bare zh, which names no script, reaches neither
    /// Chinese satellite and displays English while its code stays "zh", whose arm
    /// answers Other at every count, so that arm would spell an English sentence
    /// "1 files". European Portuguese (pt-PT, and bare pt: the
    /// satellite is pt-BR, which is not on their fallback chain) displays English while
    /// its arm makes 0 singular as well as 1, which would spell "0 file". Five of the
    /// counted prefixes are noun slots, so the noun they pick is quoted by other
    /// sentences and carries any disagreement into them.
    ///
    /// <see cref="SupportedLanguages.Active"/> walks the same parent chain the
    /// ResourceManager walks, which is why it is the right answer and not merely a
    /// closer one, and it is the reason this is not simply the culture's own parent:
    /// zh-CN resolves through zh-Hans and zh-TW through zh-Hant, and both render Chinese.
    /// </summary>
    private static CultureInfo DisplayedLanguage =>
        CultureInfo.GetCultureInfo(SupportedLanguages.Active(Localisation.UiCulture));

    /// <summary>
    /// Picks the count fragment for <paramref name="count"/> in the language the app
    /// is displaying. <paramref name="singular"/>/<paramref name="plural"/> are the resx
    /// one/other forms; a language may override a CLDR category with a satellite-only
    /// <c>{keyPrefix}.One</c> / <c>.Few</c> / <c>.Many</c> key, read here by name
    /// (absent ones fall back to <paramref name="singular"/> for One, else
    /// <paramref name="plural"/>). The <c>.One</c> override lets a flat string (passed
    /// as singular==plural) gain a correct n==1 form in an inflecting language without
    /// splitting the neutral key. <paramref name="keyPrefix"/> is the resx key without
    /// the form suffix and MUST match it exactly, or the lookup silently misses.
    ///
    /// THE KEY ALSO DECIDES WHICH QUESTION THE ONE FORM ANSWERS, through
    /// <see cref="QuestionFor"/>, and that is deliberately not a decision the call site
    /// makes. A call site knows how many files there are; it does not know whether the
    /// sentence it is about to render spells the number out or asserts oneness in
    /// words, and that is the only thing the answer turns on. Read
    /// <see cref="CountQuestion"/> before adding a counted string: an unclassified
    /// prefix throws here rather than guessing.
    ///
    /// THE RULE IS TAKEN FROM THE LANGUAGE THE SENTENCE IS COMING FROM, which is
    /// <see cref="DisplayedLanguage"/> and not the culture the user is running under.
    /// The two part company on any culture the app has no satellite for whose own
    /// two-letter code <see cref="CategoryFor(CultureInfo, int)"/> nonetheless has an
    /// arm for, and the resx and the rule then answer about different languages.
    /// </summary>
    internal static string Pluralise(int count, string singular, string plural, string keyPrefix) =>
        CategoryFor(DisplayedLanguage, count, QuestionFor(keyPrefix)) switch
        {
            PluralCategory.One => Override($"{keyPrefix}.One") ?? singular,
            PluralCategory.Few => Override($"{keyPrefix}.Few") ?? plural,
            PluralCategory.Many => Override($"{keyPrefix}.Many") ?? plural,
            _ => plural,
        };

    /// <summary>
    /// Overload for the flat-string case: ONE resx string carries the whole
    /// sentence (with its own <c>{N}</c>) for every count, inflecting only
    /// through the satellite-only <c>{keyPrefix}.One</c> / <c>.Few</c> /
    /// <c>.Many</c> overrides. The three-string form above, called with the same
    /// string twice, reads like a copy-paste slip and invites being "fixed" into
    /// a single argument, which silently drops the inflection an inflecting
    /// language needs. This overload states that intent and takes only one
    /// string, so it cannot be misused that way, and is the form every call
    /// site whose singular and plural are the same resx key takes.
    /// </summary>
    internal static string Pluralise(int count, string flat, string keyPrefix) =>
        Pluralise(count, flat, flat, keyPrefix);

    /// <summary>
    /// <paramref name="items"/> as a list a sentence can carry: each item but the last after
    /// <see cref="Strings.Display_ListSeparator"/>, and the last after
    /// <see cref="Strings.Display_ListLastSeparator"/>, so "a, b and c" in English. One item
    /// is itself, and none is empty.
    /// </summary>
    internal static string JoinAsList(IReadOnlyList<string> items) => items.Count switch
    {
        0 => string.Empty,
        1 => items[0],
        _ => string.Join(Strings.Display_ListSeparator, items.Take(items.Count - 1))
            + Strings.Display_ListLastSeparator + items[items.Count - 1],
    };

    /// <summary>"file"/"files" pair, sourced from Strings.resx.</summary>
    internal static string PluraliseFile(int count) =>
        Pluralise(count, Strings.Plural_File_Singular, Strings.Plural_File_Plural, "Plural.File");

    /// <summary>"error"/"errors" pair, sourced from Strings.resx.</summary>
    internal static string PluraliseError(int count) =>
        Pluralise(count, Strings.Plural_Error_Singular, Strings.Plural_Error_Plural, "Plural.Error");

    /// <summary>"package"/"packages" pair, sourced from Strings.resx.</summary>
    internal static string PluralisePackage(int count) =>
        Pluralise(count, Strings.Plural_Package_Singular, Strings.Plural_Package_Plural, "Plural.Package");

    /// <summary>"product"/"products" pair, sourced from Strings.resx.</summary>
    internal static string PluraliseProduct(int count) =>
        Pluralise(count, Strings.Plural_Product_Singular, Strings.Plural_Product_Plural, "Plural.Product");

    internal static string PluralisePatch(int count) =>
        Pluralise(count, Strings.Plural_Patch_Singular, Strings.Plural_Patch_Plural, "Plural.Patch");
}
