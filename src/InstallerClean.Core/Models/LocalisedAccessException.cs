namespace InstallerClean.Models;

/// <summary>
/// An <see cref="UnauthorizedAccessException"/> whose Message has been
/// deliberately constructed from a resx string with only user-controlled
/// template arguments (the caller's own typed path), making it safe to
/// surface to the CLI's stdout under elevation. Sites that raise this
/// opt in to having their message echoed; BCL-raised
/// UnauthorizedAccessExceptions that come from deep in the framework
/// fall through to the generic catch path with a type-name + crash-log
/// breadcrumb.
///
/// The WPF host's pattern matching against <see cref="UnauthorizedAccessException"/>
/// still binds via inheritance, so a switch arm that distinguishes
/// access-denied from other write failures does not need to know about
/// this subclass.
/// </summary>
public sealed class LocalisedAccessException : UnauthorizedAccessException, IClosingSentenceMessage
{
    public LocalisedAccessException(string message) : base(message)
    {
        MessageWithoutClosingSentence = message;
    }

    public LocalisedAccessException(string message, Exception innerException)
        : base(message, innerException)
    {
        MessageWithoutClosingSentence = message;
    }

    /// <summary>
    /// Where Windows refused a folder behind a link made without administrator rights
    /// (<paramref name="refusedLink"/>), so that the window words it for itself where the
    /// command line prints <paramref name="message"/>.
    /// </summary>
    internal LocalisedAccessException(string message, Exception innerException, RefusedLinkNotice refusedLink)
        : base(message, innerException)
    {
        MessageWithoutClosingSentence = message;
        RefusedLink = refusedLink;
    }

    /// <summary>The refused link this exception reports, or null where it reports another refusal.</summary>
    internal RefusedLinkNotice? RefusedLink { get; }

    /// <summary>
    /// <paramref name="message"/> followed by <paramref name="closingSentence"/>, joined
    /// as the language the app is showing joins two sentences. crash.log leaves the
    /// closing sentence out (<see cref="IClosingSentenceMessage"/>).
    /// </summary>
    public LocalisedAccessException(string message, string closingSentence)
        : base(message + Helpers.DisplayHelpers.SentenceSpace + closingSentence)
    {
        MessageWithoutClosingSentence = message;
    }

    /// <inheritdoc/>
    public string MessageWithoutClosingSentence { get; }
}
