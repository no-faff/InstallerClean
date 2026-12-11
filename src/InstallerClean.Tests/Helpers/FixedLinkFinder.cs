using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

/// <summary>An <see cref="ILinkFinder"/> that answers what it was given, and counts its asks.</summary>
internal sealed class FixedLinkFinder : ILinkFinder
{
    private readonly FoundLink? _answer;

    internal FixedLinkFinder(string? realFolder) =>
        _answer = new FoundLink(@"C:\rg\j", realFolder is null ? null : @"D:\target", realFolder);

    private FixedLinkFinder() { }

    /// <summary>A finder that finds nothing.</summary>
    internal static FixedLinkFinder FindingNothing() => new();

    /// <summary>How many times it was asked.</summary>
    internal int Asked { get; private set; }

    public FoundLink? Find(string destination)
    {
        Asked++;
        return _answer;
    }
}
