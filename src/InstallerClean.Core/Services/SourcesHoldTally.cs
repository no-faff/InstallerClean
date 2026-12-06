namespace InstallerClean.Services;

/// <summary>Why Part 2 of the sources check did not release a file kept for sources that did not settle.</summary>
internal enum UnsettledPart
{
    /// <summary>Not a file kept for sources that did not settle.</summary>
    None,

    /// <summary>
    /// An installation's recorded package codes did not read, or the refusal was not one the check
    /// weighs, so the answer gave no package codes to compare the file's with.
    /// </summary>
    RecordUnread,

    /// <summary>The file's package code reads and is one of the codes the answer carries.</summary>
    CarriesRecordedPackageCode,

    /// <summary>The file's package code does not read, and it is not shown to have no Revision Number.</summary>
    PackageCodeUnread,
}

/// <summary>Where a registry reading differed from Windows Installer's answer.</summary>
internal enum SourcesDifferPlace
{
    None,
    SourceListKey,
    InstallPropertiesKey,
    InstallSource,
}

/// <summary>
/// Counts, for one pass of the declared-product check, the files kept for sources that did not
/// settle, for a missing cached package and for a package code no installation shows
/// (<see cref="SourcesHolds"/>). Each file is added once, after its verdict and cause are final.
/// </summary>
internal sealed class SourcesHoldTally
{
    private int _differAtSourceList;
    private int _differAtInstallProperties;
    private int _differAtInstallSource;
    private readonly HashSet<string> _unsettledPrograms = new(StringComparer.Ordinal);
    private readonly HashSet<string> _unsettledCodes = new(StringComparer.Ordinal);
    private readonly HashSet<(string, long)> _unsettledPairs = [];
    private int _recordUnread;
    private int _carriesRecordedCode;
    private int _codeUnread;
    private readonly HashSet<string> _missingCodes = new(StringComparer.Ordinal);
    private readonly HashSet<(string, long)> _missingPairs = [];
    private readonly HashSet<string> _undeclaredCodes = new(StringComparer.Ordinal);
    private readonly HashSet<(string, long)> _undeclaredPairs = [];
    private int _undeclaredRecordLess;

    /// <summary>
    /// Whether a file kept for <paramref name="cause"/> is one of the files kept for sources that did
    /// not settle: one of the eight refusals of an installation's own sources.
    /// </summary>
    internal static bool IsUnsettled(DeclaredProductInstalledCause cause) => cause is
        DeclaredProductInstalledCause.SourcesRegistryDiffers or DeclaredProductInstalledCause.SourcesFormUrl
        or DeclaredProductInstalledCause.SourcesFormMedia or DeclaredProductInstalledCause.SourcesFormVariable
        or DeclaredProductInstalledCause.SourcesFormPackageName or DeclaredProductInstalledCause.SourcesFormOther
        or DeclaredProductInstalledCause.SourcePackageNotRuledOut or DeclaredProductInstalledCause.SourcesGivenUp;

    /// <summary>
    /// Counts one file that was kept as <see cref="DeclaredProductOutcome.DeclaredProductInstalled"/>
    /// for <paramref name="cause"/>. <paramref name="declaredCode"/> is the product code its verdict
    /// was asked under, <paramref name="packageCode"/> its own package code where that read, and
    /// <paramref name="length"/> its length in bytes.
    /// </summary>
    internal void Kept(
        DeclaredProductInstalledCause cause, string declaredCode, SourcesDifferPlace place, UnsettledPart part,
        string? packageCode, long length, bool recordLess)
    {
        if (IsUnsettled(cause))
        {
            if (cause == DeclaredProductInstalledCause.SourcesRegistryDiffers)
            {
                switch (place)
                {
                    case SourcesDifferPlace.SourceListKey: _differAtSourceList++; break;
                    case SourcesDifferPlace.InstallPropertiesKey: _differAtInstallProperties++; break;
                    case SourcesDifferPlace.InstallSource: _differAtInstallSource++; break;
                }
            }

            _unsettledPrograms.Add(declaredCode);
            if (packageCode is not null)
            {
                _unsettledCodes.Add(packageCode);
                _unsettledPairs.Add((packageCode, length));
            }

            switch (part)
            {
                case UnsettledPart.RecordUnread: _recordUnread++; break;
                case UnsettledPart.CarriesRecordedPackageCode: _carriesRecordedCode++; break;
                case UnsettledPart.PackageCodeUnread: _codeUnread++; break;
            }
        }
        else if (cause == DeclaredProductInstalledCause.MissingSpareIsIt && packageCode is not null)
        {
            _missingCodes.Add(packageCode);
            _missingPairs.Add((packageCode, length));
        }
        else if (cause == DeclaredProductInstalledCause.UndeclaredPackageCodeIsIt)
        {
            if (packageCode is not null)
            {
                _undeclaredCodes.Add(packageCode);
                _undeclaredPairs.Add((packageCode, length));
            }

            if (recordLess) _undeclaredRecordLess++;
        }
    }

    /// <summary>The counts so far.</summary>
    internal SourcesHolds Holds() => new(
        _differAtSourceList, _differAtInstallProperties, _differAtInstallSource,
        _unsettledPrograms.Count, _unsettledCodes.Count, _unsettledPairs.Count,
        _recordUnread, _carriesRecordedCode, _codeUnread,
        _missingCodes.Count, _missingPairs.Count,
        _undeclaredCodes.Count, _undeclaredPairs.Count, _undeclaredRecordLess);
}
