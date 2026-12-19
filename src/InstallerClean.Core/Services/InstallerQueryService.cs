using InstallerClean.Helpers;
using InstallerClean.Interop;
using InstallerClean.Interop.Native;
using InstallerClean.Models;
using InstallerClean.Resources;

namespace InstallerClean.Services;

/// <summary>
/// Queries the Windows Installer API to build the complete set of registered
/// .msi and .msp files across all installation contexts, with the UserData
/// registry keys read behind it as a second source.
///
/// It asks the filesystem one question and no more: whether a path only the
/// registry claimed names a file that is not shown to be gone, which is what separates an
/// enumeration that came back short from a registry key an uninstall left
/// behind (see <see cref="LocateProductsTheEnumerationMissed"/>). It
/// does not walk the cache folder and does not decide what is orphaned; that is
/// <see cref="IFileSystemScanService"/>'s, off the paths this returns.
/// </summary>
public sealed class InstallerQueryService : IInstallerQueryService
{
    /// <summary>
    /// SID meaning "all users". Passed to MsiEnumProductsEx or MsiEnumPatchesEx, it
    /// asks for enumeration across all users, which needs admin elevation. What that
    /// leaves out is read from the registry (<see cref="UnlistedEntries"/>).
    /// </summary>
    private const string AllUsersSid = "S-1-1-0";

    /// <summary>
    /// SIDs are typically ~45 chars (e.g. S-1-5-21-xxx-xxx-xxx-xxxx).
    /// Pre-allocating 256 avoids re-enumerating just to get the SID.
    /// </summary>
    private const int SidBufferLength = 256;

    private readonly IMsiApi _msi;
    private readonly FallbackReader _readFallback;
    private readonly Action<Exception>? _crashLogSink;

    /// <summary>
    /// Reads a cached patch's own declared target products, which is the one
    /// source that does not depend on any enumeration having been complete. See
    /// <see cref="TargetsDeclaredByPatchFile"/>.
    /// </summary>
    private readonly IPackageIdentityReader _identityReader;

    private readonly IProductLists? _productLists;
    private readonly Func<string?> _runningAccount;

    /// <summary>
    /// Reads a superseded patch's own record where Windows Installer answers its
    /// Uninstallable with an empty value (<see cref="OwnRecordHoldsNoUninstallable"/>). Null
    /// reads nothing, and such a patch is then not removable.
    /// </summary>
    private readonly IRegistryReader? _registry;

    /// <summary>
    /// The wait before a Windows Installer list is walked again
    /// (<see cref="WalkRestarts"/>). Null waits on the scan's own token, so a cancel ends
    /// the wait; a test hands in one that records the wait.
    /// </summary>
    internal Action<TimeSpan>? WalkPause { get; init; }

    /// <summary>
    /// Reads the registry fallback into <paramref name="claimed"/> and reports
    /// what it saw on the way.
    ///
    /// A seam rather than a direct call because the fallback is one half of the
    /// degraded-sources gate below, and the other half is already drivable
    /// through <see cref="IMsiApi"/>. Without it the gate's condition could not
    /// be reached by a test at all: the real reader opens HKLM directly, so a
    /// test can neither make it fail nor keep it from succeeding, and a rule
    /// about what happens when BOTH sources are short cannot be pinned by
    /// varying only one of them. Production wiring is unchanged; both public
    /// constructors bind the real reader.
    /// </summary>
    internal delegate FallbackRead FallbackReader(Dictionary<string, RegisteredPackage> claimed, CancellationToken ct);

    /// <summary>
    /// What one pass of the registry fallback found.
    /// </summary>
    /// <param name="Failures">
    /// Key reads that failed. Less <see cref="PatchListFailures"/>, half of the
    /// degraded-sources gate: a fallback that read almost nothing cannot be the
    /// recovery a short API enumeration is allowed to lean on.
    /// </param>
    /// <param name="ProductKeys">
    /// Product subkeys walked under <c>UserData</c>, whether or not the entry
    /// inside carried a package path. It is the app's only independent count of
    /// how many products this machine has, and the census reports it. An
    /// enumeration that ended early is found by name, not by this count
    /// (<see cref="LocateProductsTheEnumerationMissed"/>).
    /// </param>
    /// <param name="UnclaimedProductFileCodes">
    /// One member per product entry with a cached-package path, under either name in
    /// <see cref="CachedPackageValueNames"/>, that the API's own loop never claimed
    /// AND whose file is not shown to be gone (a file that could not be read counts as
    /// there), however many of its values named one. Each
    /// member is the product code unpacked out of the entry's key name, or null where
    /// the name is not a packed GUID. <see cref="GetRegisteredPackagesCore"/> reads the
    /// code to decide whether the entry is a program the scan has already settled.
    /// </param>
    /// <param name="UnclaimedPatchFileCodes">
    /// The same for patch entries, each member the patch code unpacked out of the
    /// entry's key name, or null where it will not unpack. A patch entry names no
    /// product; the code is what lets the scan ask whether a program it can question
    /// records holding the patch.
    /// </param>
    /// <param name="NonStringLocalPackageValues">
    /// Cached-package values, under either name in
    /// <see cref="CachedPackageValueNames"/>, that were PRESENT and were not a
    /// string, so nothing could be read out of them, one per value. A SUBSET of
    /// <see cref="Failures"/> rather than a term beside it, and the overlap is
    /// deliberate: the degraded-sources gate weighs reads that failed, this one
    /// failed, and narrowing that gate is not an instrumentation change's
    /// business. What it is for is the one thing the merged counter cannot say,
    /// namely whether anything on real machines writes that value under a type
    /// other than <c>REG_SZ</c>. Every other contributor to
    /// <see cref="Failures"/> is a thrown exception, so the two are separable by
    /// subtraction and neither has to state a cause for the other's members.
    ///
    /// Nothing writing these keys is obliged to use <c>REG_SZ</c>.
    /// </param>
    /// <param name="RegistryProductCodes">
    /// The product codes behind <paramref name="ProductKeys"/>, unpacked out of
    /// the subkey names (see <see cref="UnpackRegistryProductCode"/>). The count
    /// answers how many products the machine has; this answers WHICH, and the
    /// difference is what lets an enumeration that came back short be named rather
    /// than estimated. Short of <paramref name="ProductKeys"/> by any key name
    /// that was not a packed GUID, which is a key naming no product to ask about.
    /// Null where the caller supplied no reader.
    /// </param>
    /// <param name="UnparseableProductKeyNames">
    /// Product subkeys counted in <paramref name="ProductKeys"/> whose name was
    /// not a packed GUID, so no code could be taken from them. The difference
    /// between the two, and the one state where naming products sees LESS than
    /// counting them did: the registry says the machine has this product and
    /// nothing can turn its name into a question. It withholds the walk-derived offer
    /// where its account's published lists do not account for it, and every superseded
    /// patch, as a code Windows would not answer about does, but where those lists account
    /// for it in the shapes <see cref="EnumerationCensus.UnparseableKeysAccountedFor"/>
    /// counts (<see cref="EnumerationCensus.UnparseableProductKeyNames"/>).
    /// </param>
    /// <param name="ProductPatchSets">
    /// One verdict per product code, from the registry's own per-product patch
    /// list, or null where the caller supplied no reader. See
    /// <see cref="ProductPatchSet"/> for what the three values mean and
    /// <see cref="ReadProductPatchSet"/> for how each is reached.
    ///
    /// IT DECIDES WHETHER A CACHED PATCH IS OFFERED. This dictionary is
    /// passed to <see cref="ConfirmRemovableAgainstEveryProduct"/>, reaches
    /// <c>JudgeAndWithholdAgainstEveryProductPatchSet</c>, and is read per product by
    /// <see cref="ProductVerdict"/>, which is what stamps the verdict the offer and the
    /// missing-file split both consult. The two counts beside it travel in the opt-in
    /// report through <c>EnumerationCensus</c> and <c>ResultLogEntry</c>.
    ///
    /// DO NOT READ IT AS MACHINERY WAITING TO BE WIRED UP. The registry half of this
    /// verdict is read off each product's own <c>Patches</c> key, separately from
    /// Windows Installer's enumeration of the product's patches, so a fault in that
    /// enumeration does not reach it, which is the whole reason it is read at all.
    /// Discounting it leaves the verdict resting on that enumeration alone.
    /// </param>
    /// <param name="ProductPatchKeys">
    /// Products whose <c>Patches</c> key opened. Against
    /// <paramref name="ProductKeys"/> it answers how usual it is for a product to
    /// carry one at all, a product with no patches having no reason to.
    /// </param>
    /// <param name="ProductPatchRegistrations">
    /// Patch subkeys REGISTERED under those keys, one per (product, patch)
    /// registration rather than per patch, and taken off the key listing rather than
    /// off what the read went on to examine. With
    /// <paramref name="ProductPatchKeys"/> it gives how many patches a machine's
    /// products carry.
    ///
    /// THE COUNT IS OF REGISTRATIONS LISTED, NOT OF REGISTRATIONS EXAMINED. The
    /// per-product read returns at the first patch declaring itself removable, so the
    /// two differ on a product with a removable patch and more than one registration.
    /// A REPORT FROM AN EARLIER SCHEMA CARRIES THE OTHER QUANTITY UNDER THIS NAME: the
    /// two are not comparable and must not be summed, and the envelope's app version
    /// and schema version each separate them.
    /// </param>
    /// <param name="ProductsWithRemovablePatch">
    /// Products where at least one registered patch positively declared itself
    /// removable. THIS IS THE COUNT THAT SAYS ON HOW MANY PRODUCTS THE PER-PRODUCT
    /// CONDITION IS ARMED.
    /// </param>
    /// <param name="ProductsWithPatchSetUnestablished">
    /// Products whose patch set could not be established at all. The other half of
    /// the same question, and the one that separates "the condition found a reason"
    /// from "the condition could not look".
    /// </param>
    /// <param name="Reach">
    /// What this read established about which cached files a product's own patches
    /// could reach for, which is what lets a product recovered by name be judged
    /// against the files it can actually touch instead of against all of them. See
    /// <see cref="EstablishedPatchReach"/>; its default establishes nothing and is
    /// read as "judge this product against every path".
    /// </param>
    /// <param name="PackageRecords">
    /// Every cached-package path the read found recorded, one member per value that
    /// named one, whether or not the API's own loop had already claimed it. What
    /// <see cref="WithholdOnRegistryPackageRecords"/> reads to let a registry record
    /// take a removable verdict away, which a fallback claim merged into the set cannot
    /// do. Null where the caller supplied no reader, which takes nothing away.
    /// </param>
    /// <param name="PatchListings">
    /// The patch codes each product key's own <c>Patches</c> key lists, by the account
    /// subtree the product key sits under and its code. Only a <c>Patches</c> key that is
    /// there and whose listing was established is in it: a product key with no
    /// <c>Patches</c> key is not, nor is a listing that threw or that holds a name that
    /// is no code, nor a product key whose own name is no code. Null where the caller
    /// supplied no reader, which establishes no listing anywhere.
    /// </param>
    /// <param name="ProductEntries">
    /// One member per product key under <c>UserData</c> whose name is a code, by the
    /// account subtree it sits under. Null where the caller supplied no reader.
    /// </param>
    /// <param name="PatchListFailures">
    /// The members of <see cref="Failures"/> that are a program's own <c>Patches</c> key
    /// failing to read, one per key. That key lists the codes of the patches the program
    /// holds, and under each its <c>Uninstallable</c> value, and records no cached file:
    /// every cached path is read from a program's <c>InstallProperties</c> or from the
    /// account's <c>Patches</c> key for the patch. So such a failure leaves the program's
    /// patch set unestablished and withholds every superseded patch, and is not one of
    /// the failures that withhold the files no record names
    /// (<see cref="EnumerationCensus.RegistryRecordsUnread"/>).
    /// </param>
    /// <param name="PatchesReadAsNotRemovable">
    /// The patch codes under each product key's own <c>Patches</c> key whose
    /// <c>Uninstallable</c> the read took as a <c>REG_DWORD</c> zero or found absent
    /// (<see cref="ReadProductPatchSet"/>), keyed as <see cref="PatchListings"/> is. A listed patch whose key had gone by the time it was
    /// opened is in the listing and not here, as are a patch whose key would not open and
    /// every patch after the first that can be uninstalled. Null where the caller supplied
    /// no reader.
    /// </param>
    /// <param name="AdvertisedPatches">
    /// The patch codes a product's advertised key lists as values of its <c>Patches</c> key
    /// (<see cref="ReadAdvertisedPatches"/>), read from each key
    /// <see cref="AdvertisedPatchesSourceFor"/> names for the product key's account
    /// (<see cref="ReadEveryAdvertisedPatchList"/>) and keyed by that source beside the
    /// account and product <see cref="PatchListings"/> is keyed by. An entry is null where the list
    /// was not read, and a product has no entry where the reads stopped before it; both
    /// hold (<see cref="AdvertisedPatchesListed"/>). A product key under an account no key
    /// is named for has no entry. Null where the caller supplied no reader.
    /// </param>
    /// <param name="RunningAccount">
    /// The account this process runs as, or null where it was not read. Windows Installer
    /// lists that account's per-user unmanaged programs' patches from the account's own
    /// hive as well as from <c>UserData</c>, and another account's from <c>UserData</c>
    /// alone, so which of the two a program is decides what its listing must be read
    /// beside (<see cref="AdvertisedPatchesSourceFor"/>). A process running as the local
    /// system is another account to every user's installation.
    /// </param>
    /// <param name="PatchKeys">
    /// The patch codes of the keys under each account's own <c>Patches</c> key, by the
    /// account subtree, for every account whose <c>Patches</c> key was listed to its end:
    /// an account with no <c>Patches</c> key has an entry holding none. An account whose
    /// listing failed has no entry, and a key whose name is not a packed code is in no
    /// entry. Windows Installer finds a patch's cached file through its key here, so an
    /// entry that does not hold a patch's code says the patch has no registration under
    /// that account (<see cref="RegistrationHasGone"/>). The read of one account gives
    /// null where that account's listing failed, and the read of every account then
    /// holds no entry for it. Null too where the caller supplied no reader.
    /// </param>
    /// <param name="UnparseableProductKeysByAccount">
    /// <paramref name="UnparseableProductKeyNames"/> by the account subtree each key is under,
    /// holding only accounts with at least one. Null where the caller supplied no reader,
    /// and the scan then takes every such key as under an account whose published list it
    /// cannot read (<see cref="ReadPublishedCodes"/>).
    /// </param>
    internal readonly record struct FallbackRead(
        int Failures,
        int ProductKeys,
        IReadOnlyList<string?>? UnclaimedProductFileCodes = null,
        IReadOnlyList<string?>? UnclaimedPatchFileCodes = null,
        int NonStringLocalPackageValues = 0,
        IReadOnlyCollection<string>? RegistryProductCodes = null,
        int UnparseableProductKeyNames = 0,
        IReadOnlyDictionary<string, ProductPatchSet>? ProductPatchSets = null,
        int ProductPatchKeys = 0,
        int ProductPatchRegistrations = 0,
        int ProductsWithRemovablePatch = 0,
        int ProductsWithPatchSetUnestablished = 0,
        PathCensus? Paths = null,
        EstablishedPatchReach Reach = default,
        IReadOnlyList<RegistryPackageRecord>? PackageRecords = null,
        IReadOnlyDictionary<AccountCode, IReadOnlyCollection<string>>? PatchListings = null,
        IReadOnlyList<RegistryProductEntry>? ProductEntries = null,
        int PatchListFailures = 0,
        IReadOnlyDictionary<AccountCode, IReadOnlyCollection<string>>? PatchesReadAsNotRemovable = null,
        IReadOnlyDictionary<AdvertisedListKey, IReadOnlyCollection<string>?>? AdvertisedPatches = null,
        string? RunningAccount = null,
        IReadOnlyDictionary<string, IReadOnlyCollection<string>>? PatchKeys = null,
        IReadOnlyDictionary<string, int>? UnparseableProductKeysByAccount = null)
    {
        /// <summary>
        /// Product entries naming a cached file the API's own loop never claimed and
        /// whose file is not shown to be gone: the count of <see cref="UnclaimedProductFileCodes"/>, so
        /// the tally the report sends and the entries the scan decides on are one list.
        /// </summary>
        internal int UnclaimedProductFiles => UnclaimedProductFileCodes?.Count ?? 0;

        /// <summary>The same for patch entries, off <see cref="UnclaimedPatchFileCodes"/>.</summary>
        internal int UnclaimedPatchFiles => UnclaimedPatchFileCodes?.Count ?? 0;
    }

    /// <summary>
    /// One cached-package path a registration under <c>UserData</c> records, as the
    /// registry fallback read it.
    /// </summary>
    /// <param name="Path">The recorded value, normalised as every claim is.</param>
    /// <param name="IsPatch">
    /// True where the value is a patch's own package record, under
    /// <c>Patches\&lt;packed patch&gt;</c>; false where it is a product's, under
    /// <c>Products\&lt;packed product&gt;\InstallProperties</c>.
    /// </param>
    /// <param name="Code">
    /// The patch or product code unpacked out of the key name the value sits under, or
    /// null where that name is not a packed GUID.
    /// </param>
    /// <param name="Account">
    /// The name of the account subtree under <c>UserData</c> the value was read from, as
    /// the registry spells it. Null on a record built by anything but the fallback.
    /// </param>
    internal readonly record struct RegistryPackageRecord(
        string Path, bool IsPatch, string? Code, string? Account = null);

    /// <summary>
    /// One product key under <c>UserData</c>, as the registry fallback read it.
    /// </summary>
    /// <param name="Account">
    /// The name of the account subtree the key sits under, as the registry spells it.
    /// </param>
    /// <param name="Code">The product code unpacked out of the key's name.</param>
    /// <param name="PatchCodes">
    /// The patch codes the key's own <c>Patches</c> key lists, empty where it has no such
    /// key, and null where that listing was not established.
    /// </param>
    /// <param name="HasInstallProperties">
    /// Whether the key has an <c>InstallProperties</c> key. It stays true where that read
    /// fails, which is counted as a failed read and withholds on its own.
    /// </param>
    internal readonly record struct RegistryProductEntry(
        string Account, string Code, IReadOnlyCollection<string>? PatchCodes, bool HasInstallProperties = true);

    /// <summary>
    /// A product or patch code under one account subtree of <c>UserData</c>. Both halves
    /// compare without case, the registry and the Windows Installer API each handing back
    /// their own spelling.
    /// </summary>
    internal readonly record struct AccountCode(string Account, string Code)
    {
        public bool Equals(AccountCode other) =>
            string.Equals(Account, other.Account, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() => HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(Account),
            StringComparer.OrdinalIgnoreCase.GetHashCode(Code));
    }

    /// <summary>
    /// A product's advertised patch list under one <c>UserData</c> account, read from one
    /// <see cref="AdvertisedPatchesSource"/>. The account and the code compare without case.
    /// One account's product can have an advertised key in more than one source, so the
    /// source is part of the key.
    /// </summary>
    internal readonly record struct AdvertisedListKey(AdvertisedPatchesSource Source, AccountCode Product)
    {
        public AdvertisedListKey(AdvertisedPatchesSource source, string account, string code)
            : this(source, new AccountCode(account, code)) { }
    }

    /// <summary>
    /// An installation that answered, asked by a patch's code, that it holds the patch and
    /// has not shown it removable, with the state it holds the patch in (0 where that
    /// state did not parse as a number).
    /// </summary>
    private readonly record struct HeldByAsking(
        int State, string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context);

    /// <summary>
    /// One patch on one installation: the patch, the product, and the account and context
    /// the installation is in. The codes and the account compare without case; the
    /// context compares exactly.
    /// </summary>
    private readonly record struct Pairing(
        string PatchCode, string ProductCode, string? Sid, MsiInstallContext Context)
    {
        public bool Equals(Pairing other) =>
            Context == other.Context
            && string.Equals(PatchCode, other.PatchCode, StringComparison.OrdinalIgnoreCase)
            && string.Equals(ProductCode, other.ProductCode, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Sid, other.Sid, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() => HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(PatchCode),
            StringComparer.OrdinalIgnoreCase.GetHashCode(ProductCode),
            Sid is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(Sid),
            Context);
    }

    /// <summary>
    /// One cached file put to one installation: the file's path, the product, and the
    /// account and context the installation is in. The path, the code and the account
    /// compare without case; the context compares exactly.
    /// </summary>
    private readonly record struct FileAndInstallation(
        string Path, string ProductCode, string? Sid, MsiInstallContext Context)
    {
        public bool Equals(FileAndInstallation other) =>
            Context == other.Context
            && string.Equals(Path, other.Path, StringComparison.OrdinalIgnoreCase)
            && string.Equals(ProductCode, other.ProductCode, StringComparison.OrdinalIgnoreCase)
            && string.Equals(Sid, other.Sid, StringComparison.OrdinalIgnoreCase);

        public override int GetHashCode() => HashCode.Combine(
            StringComparer.OrdinalIgnoreCase.GetHashCode(Path),
            StringComparer.OrdinalIgnoreCase.GetHashCode(ProductCode),
            Sid is null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(Sid),
            Context);
    }

    /// <summary>
    /// The two registry listings that together say which cached files one product's
    /// patches could reach for: the patch codes a product holds, and the cached path
    /// each of those patch codes records for itself.
    ///
    /// WHAT IT IS FOR. A product the machine-wide enumeration never returned is
    /// recovered by name and has to be judged against the cached patch files it could
    /// roll back onto. Judging it against every one of them is always correct and
    /// keeps back files it demonstrably cannot touch. These two listings are what
    /// make the narrower answer available, and <see cref="MustJudge"/> is the only
    /// place they are read.
    ///
    /// NOT KNOWING IS THE DEFAULT AND IT IS STRUCTURAL. Both members are null on a
    /// default value, and null at any step of <see cref="MustJudge"/> means the
    /// product is judged against the path. So a caller that never fills this in gets
    /// the wide answer rather than a silently narrow one, which is the same discipline
    /// that puts <c>Unestablished</c> at the zero of <see cref="ProductPatchSet"/>.
    ///
    /// AN EMPTY LISTING AND AN ABSENT ONE ARE NOT THE SAME THING AND MUST NEVER BE
    /// MADE ONE. An empty collection says the registry was read and this product holds
    /// no patch, or this patch records no cached file. A null says nobody could
    /// establish either. The first can exclude a path; the second never can.
    /// </summary>
    /// <param name="PatchCodesByProduct">
    /// Per product code, the patch codes its own <c>Patches</c> key lists, or null
    /// where that listing was not established. See <see cref="ReadProductPatchSet"/>,
    /// which takes it on the same call that reduces it to a verdict.
    /// </param>
    /// <param name="CachedPathsByPatchCode">
    /// Per patch code, the cached paths its own registrations record in
    /// <c>LocalPackage</c> or <c>ManagedLocalPackage</c>, or null where any
    /// registration of it yielded none. A patch registered under two SID subtrees, or
    /// recording both values, can record two, so it is a set rather than a path, and a
    /// registration with either value unreadable, or there and empty, leaves the whole
    /// entry null.
    /// </param>
    internal readonly record struct EstablishedPatchReach(
        IReadOnlyDictionary<string, IReadOnlyCollection<string>?>? PatchCodesByProduct = null,
        IReadOnlyDictionary<string, IReadOnlyCollection<string>?>? CachedPathsByPatchCode = null)
    {
        /// <summary>
        /// Whether a product recovered by name has to be judged against a given cached
        /// patch file.
        ///
        /// THE WIDE ANSWER IS THE FIRST STATEMENT RATHER THAN THE LAST. No listing at
        /// all, no entry for this product, or an entry that is null all mean the same
        /// thing: nothing establishes which patches this product holds, so it may hold
        /// any of them, so it is judged against every path exactly as if none of this
        /// existed. Only a listing that positively finished can exclude a path, and it
        /// excludes one only by naming neither the path's own patch codes nor the path.
        ///
        /// WHAT THE LISTING IS: the names <see cref="RegistryNames.SubKeysOf"/> reads off
        /// the product's own <c>Patches</c> key, separately from Windows Installer's
        /// enumeration of its patches. A key that fails to read throws, and
        /// <see cref="ReadProductPatchSet"/>'s caller turns the throw into the null set
        /// above.
        ///
        /// AND THE PATH IS ASKED ABOUT TWICE. The codes naming a path come from the
        /// claims, and a claim carries the path one registration recorded for one
        /// patch code. A corrupt <c>LocalPackage</c> can aim a patch row
        /// at a file that is not that patch's, so a product could hold the patch whose
        /// file this really is while the claims name the path under another code, and
        /// the codes alone would then exclude a product that can reach the file. The
        /// second question covers that: every patch code this product holds is asked
        /// where its own cached file is, and a code that records this path, or records
        /// nothing, judges. So the narrowing rests on the product's OWN registrations
        /// rather than on another product's claim being right about which file it
        /// named.
        ///
        /// WHAT IT READS is a product's own registry records of which patches it holds
        /// and where their cached files are, which are the same records the per-product
        /// verdict reads one step later.
        /// </summary>
        internal bool MustJudge(
            string productCode, string path, HashSet<string> patchCodesNamingThePath)
        {
            if (PatchCodesByProduct is null
                || !PatchCodesByProduct.TryGetValue(productCode, out var held)
                || held is null)
                return true;

            foreach (var code in held)
            {
                // The claims say this code is registered against this path, so a
                // rollback of anything on this product can reach for it.
                if (patchCodesNamingThePath.Contains(code)) return true;

                // And where this code's own registration says its cached file is.
                // Absent, unreadable or naming this path: judge. Only a positively
                // read set of paths, none of which is this one, lets the path go.
                if (CachedPathsByPatchCode is null
                    || !CachedPathsByPatchCode.TryGetValue(code, out var cached)
                    || cached is null)
                    return true;

                foreach (var cachedPath in cached)
                    if (string.Equals(cachedPath, path, StringComparison.OrdinalIgnoreCase))
                        return true;
            }

            return false;
        }
    }

    /// <summary>
    /// Which step of <see cref="NormaliseLocalPackagePath"/> a recorded path was
    /// being put through when it was refused. The embedded-null test counts its own
    /// refusal. Every step after it sets the marker as it starts, inside one try block
    /// whose catch counts the refusal against the step the marker names. Whichever step
    /// refuses, the method hands back the value exactly as recorded.
    /// </summary>
    internal enum NormalisationStage
    {
        /// <summary>
        /// The value carries a character no path can carry, tested before anything
        /// is attempted on it. Its own member rather than part of the expansion
        /// below, because for such a value the expansion is never reached: what it
        /// names is the value's own shape, where the other three name a call that
        /// refused it.
        /// </summary>
        EmbeddedNull,

        /// <summary>Expanding an environment variable.</summary>
        Expansion,

        /// <summary>
        /// Taking the long-path or NT object prefix off, and preparing and putting
        /// the value to the final-path resolver. Both are prefix work on a string;
        /// the resolver itself reports its own failures separately and does not
        /// throw, so what this covers is the preparation around it.
        /// </summary>
        PrefixStrip,

        /// <summary>The closing <see cref="FullPaths.GetFullPath(string)"/> alone.</summary>
        FullPath,
    }

    /// <summary>
    /// How the recorded paths one scan read turned out: how often the final-path
    /// resolver was asked and what it answered, and how often a value could not be
    /// turned into a path at all.
    ///
    /// THE DENOMINATOR TRAVELS WITH THE FIVE OUTCOMES AND WITHOUT IT THEY CANNOT BE
    /// READ. The resolver is asked about every recorded path the steps before it
    /// could turn into a path, so a scan that asked about none reports five zeros
    /// because nothing was asked, which is indistinguishable from five zeros because
    /// nothing failed, and a receiver would take the second reading.
    /// <see cref="ResolverAttempts"/> is what separates them.
    ///
    /// BOTH GROUPS DECIDE THE OFFER. The resolver's five outcomes withhold exactly as
    /// the four normalisation refusals do, on one rule in one place rather than a
    /// second quiet copy of one:
    /// FileSystemScanService withholds the whole walk-derived offer where
    /// <c>EnumerationCensus.AnyRecordedPathUnestablished</c> answers true, this
    /// service's scan-wide withholding takes every superseded row off the offer on the
    /// same answer, and that property is where every population is added to the
    /// question.
    ///
    /// THE ATTEMPTS COUNT IS MEASUREMENT AND NOT A RULE. Nothing withholds on it. It
    /// is what makes the five readable, since a scan that asked about no path reports
    /// five zeros that are indistinguishable on the wire from five clean answers.
    /// </summary>
    internal sealed class PathCensus
    {
        /// <summary>
        /// Recorded paths put to the final-path resolver, which is every value that
        /// got past the embedded-null test, the expansion and the prefix strip.
        /// </summary>
        internal int ResolverAttempts;

        /// <summary>
        /// Of those, the ones carrying a spelling only the filesystem can settle: an
        /// 8dot3 alias, or a prefix the strip left on for want of a drive root.
        ///
        /// IT DECIDES NOTHING. Every other counter here records what happened to a
        /// value; this one records what the value LOOKED LIKE. It exists because the
        /// resolver is put every path, so <see cref="ResolverAttempts"/> cannot also say
        /// how many of them carried such a spelling: one counter answering both
        /// questions answers neither. How often these spellings occur on real machines
        /// is what this one is for.
        /// </summary>
        internal int FlaggedSpellings;

        /// <summary>Of those, the ones it refused outright as not a path.</summary>
        internal int ResolverNotAPath;

        /// <summary>Of those, the ones with no existing ancestor anywhere.</summary>
        internal int ResolverNoExistingAncestor;

        /// <summary>Of those, the ones it could not open a handle on.</summary>
        internal int ResolverOpenRefused;

        /// <summary>Of those, the ones whose final name came back empty.</summary>
        internal int ResolverFinalNameUnavailable;

        /// <summary>Of those, the ones where the attempt threw.</summary>
        internal int ResolverFaulted;

        /// <summary>
        /// Values refused for carrying a character no path can carry, before the
        /// expansion below was attempted on them.
        /// </summary>
        internal int NormalisationRefusedAtEmbeddedNull;

        /// <summary>Values refused while expanding an environment variable.</summary>
        internal int NormalisationRefusedAtExpansion;

        /// <summary>Values refused while taking a prefix off or preparing the resolver ask.</summary>
        internal int NormalisationRefusedAtPrefixStrip;

        /// <summary>Values <see cref="FullPaths.GetFullPath(string)"/> refused.</summary>
        internal int NormalisationRefusedAtFullPath;

        /// <summary>
        /// Every value this scan could not turn into a path, whatever refused it.
        /// Derived rather than tallied, so the parts and the total cannot disagree.
        /// This is the population a claim is kept raw for, and the one the
        /// withholding acts on: a mixed set with four causes, so nothing may state
        /// a single cause for it.
        /// </summary>
        internal int NormalisationRefusedTotal =>
            NormalisationRefusedAtEmbeddedNull
            + NormalisationRefusedAtExpansion
            + NormalisationRefusedAtPrefixStrip
            + NormalisationRefusedAtFullPath;

#if DEBUG
        /// <summary>
        /// The thread that built this census, kept in debug builds only so that the
        /// increments below can be held to it.
        /// </summary>
        private readonly int _owningThread = Environment.CurrentManagedThreadId;
#endif

        /// <summary>
        /// Every increment on a census happens on the thread that built it. The counters
        /// are plain int fields with no interlocking, and the normalisation refusals among
        /// them decide what the scan withholds, so each count has to be exact. The
        /// enumeration builds and fills its censuses inside the one synchronous core that
        /// <c>Task.Run</c> starts. Work split across threads needs a census for each part,
        /// folded with <see cref="Add"/> on one thread afterwards.
        ///
        /// In a Debug build, which is where the suite runs, this throws when a count is
        /// changed on any other thread, by an increment or by <see cref="Add"/>, so a
        /// change that breaks the rule fails a test. A Release build compiles the call
        /// out.
        /// </summary>
        [System.Diagnostics.Conditional("DEBUG")]
        private void AssertOwningThread()
        {
#if DEBUG
            if (Environment.CurrentManagedThreadId == _owningThread) return;
            throw new InvalidOperationException(
                "A PathCensus was incremented on a thread other than the one that built it. "
                + "The counts are plain int fields with no interlocking, so a parallel "
                + "enumeration loses increments silently, and a lost normalisation refusal "
                + "is a withholding that does not fire. Give each unit of parallel work its "
                + "own census and fold them with Add, which is what the API loop and the "
                + "registry fallback already do.");
#endif
        }

        /// <summary>
        /// One value put to the final-path resolver, counted whether it answers or
        /// not. A method rather than a bare increment at the call site so that the
        /// thread guard covers every counter and not merely the ones a switch reaches.
        /// </summary>
        internal void RecordResolverAttempt()
        {
            AssertOwningThread();
            ResolverAttempts++;
        }

        /// <summary>
        /// One value seen to carry a spelling only the filesystem can settle. A
        /// method rather than a bare increment for the same reason as the attempt
        /// above: the thread guard has to cover every counter.
        /// </summary>
        internal void RecordFlaggedSpelling()
        {
            AssertOwningThread();
            FlaggedSpellings++;
        }

        internal void RecordResolution(PathResolution outcome)
        {
            AssertOwningThread();
            switch (outcome)
            {
                case PathResolution.NotAPath: ResolverNotAPath++; break;
                case PathResolution.NoExistingAncestor: ResolverNoExistingAncestor++; break;
                case PathResolution.OpenRefused: ResolverOpenRefused++; break;
                case PathResolution.FinalNameUnavailable: ResolverFinalNameUnavailable++; break;
                case PathResolution.Faulted: ResolverFaulted++; break;
                    // Resolved is not counted: it is the attempts less the five, and a
                    // stored copy could disagree with them.
            }
        }

        internal void RecordNormalisationRefusal(NormalisationStage stage)
        {
            AssertOwningThread();
            switch (stage)
            {
                case NormalisationStage.EmbeddedNull: NormalisationRefusedAtEmbeddedNull++; break;
                case NormalisationStage.Expansion: NormalisationRefusedAtExpansion++; break;
                case NormalisationStage.PrefixStrip: NormalisationRefusedAtPrefixStrip++; break;
                case NormalisationStage.FullPath: NormalisationRefusedAtFullPath++; break;
            }
        }

        /// <summary>
        /// Folds another scan-half's tallies in. The API loop and the registry
        /// fallback each normalise their own paths and neither can see the other's,
        /// so the census the report carries is the sum.
        /// </summary>
        internal void Add(PathCensus? other)
        {
            AssertOwningThread();
            if (other is null) return;
            ResolverAttempts += other.ResolverAttempts;
            FlaggedSpellings += other.FlaggedSpellings;
            ResolverNotAPath += other.ResolverNotAPath;
            ResolverNoExistingAncestor += other.ResolverNoExistingAncestor;
            ResolverOpenRefused += other.ResolverOpenRefused;
            ResolverFinalNameUnavailable += other.ResolverFinalNameUnavailable;
            ResolverFaulted += other.ResolverFaulted;
            NormalisationRefusedAtEmbeddedNull += other.NormalisationRefusedAtEmbeddedNull;
            NormalisationRefusedAtExpansion += other.NormalisationRefusedAtExpansion;
            NormalisationRefusedAtPrefixStrip += other.NormalisationRefusedAtPrefixStrip;
            NormalisationRefusedAtFullPath += other.NormalisationRefusedAtFullPath;
        }
    }


    /// <summary>
    /// Production constructor: talks to the real msi.dll through
    /// <see cref="MsiApi"/>. Used by the integration tests that run against
    /// the elevated host, and by any caller that resolves the type directly.
    /// </summary>
    public InstallerQueryService() : this(new MsiApi()) { }

    /// <summary>
    /// Seam constructor: DI injects the real <see cref="MsiApi"/>; unit tests
    /// inject a fake so every error path that decides a file's fate can be
    /// driven without an elevated Windows host. Mirrors
    /// <see cref="PendingRebootService"/> taking <c>IRegistryReader</c> /
    /// <c>IMutexProbe</c>.
    /// </summary>
    public InstallerQueryService(IMsiApi msi)
        : this(msi, ReadRegistryFallback, productLists: RegistryProductLists.Instance,
            registry: new RegistryReader()) { }

    /// <summary>
    /// A constructor for a graph that does not say which account the process runs as. The
    /// registry fallback then names no running account, and no per-user unmanaged
    /// installation's listing stands in for its patch list (<see cref="ListingCoversTheWalk"/>).
    /// </summary>
    public InstallerQueryService(IMsiApi msi, IPackageIdentityReader identityReader)
        : this(msi, ReadRegistryFallback, null, identityReader, RegistryProductLists.Instance,
            registry: new RegistryReader()) { }

    /// <summary>
    /// Production constructor for the composed graph: DI supplies the four seams. The
    /// account is read when a scan settles a stopped per-user walk and when it reads the
    /// registry fallback, and a read that throws leaves the scan naming no running account.
    /// </summary>
    public InstallerQueryService(IMsiApi msi, IPackageIdentityReader identityReader,
        IRunningAccount runningAccount, IRegistryReader registry)
        : this(msi, (claimed, ct) => ReadRegistryFallback(claimed, SidOrNull(runningAccount), ct),
            null, identityReader, RegistryProductLists.Instance, () => SidOrNull(runningAccount), registry) { }

    /// <summary>
    /// The account <paramref name="runningAccount"/> names, or null where reading it throws.
    /// </summary>
    private static string? SidOrNull(IRunningAccount runningAccount)
    {
        try
        {
            return runningAccount.Sid;
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            return null;
        }
    }

    /// <summary>
    /// Full seam constructor, for the tests that drive both sources. See
    /// <see cref="FallbackReader"/>.
    /// </summary>
    /// <param name="crashLogSink">
    /// Where the run's budgeted breadcrumbs go; null is crash.log. A seam for
    /// the same reason <see cref="FallbackReader"/> is one: what the budget does
    /// on a machine whose registration refuses every product's patch list is
    /// reachable only by driving it, and driving it against the real sink would
    /// append two dozen entries to the crash log of whatever machine ran the
    /// suite. The registry fallback owns its own budget, being a static this
    /// never reaches.
    /// </param>
    /// <param name="identityReader">
    /// Null in the tests whose subject is the enumeration and the merge, where it
    /// binds a reader that yields nothing. That reads a patch file as having
    /// declared no targets, which is the same as the file being absent and is what
    /// those tests already assume; the tests whose subject IS route B inject one.
    /// </param>
    /// <param name="productLists">
    /// The lists Windows Installer walks, read by name where the product walk stops at an
    /// entry that did not read (<see cref="WalkEachList"/>), and the published lists read
    /// where a key under <c>UserData</c> has a name that is not a code
    /// (<see cref="ReadPublishedCodes"/>). Null reads none: such a walk refuses the scan, no
    /// list is walked again on its own, every such key withholds the walk-derived offer, and a
    /// scan that claims no package stops (<see cref="NoRecordsAnywhere"/>).
    /// </param>
    /// <param name="runningAccount">
    /// The account this process runs as, for the product walk to read each stopped per-user
    /// list as Windows Installer walks it for this process (<see cref="IProductLists.Names"/>).
    /// Null, or a read that answers null, is a process whose account is not known.
    /// </param>
    /// <param name="registry">
    /// Where a superseded patch's own record is read when Windows Installer answers its
    /// Uninstallable with an empty value (<see cref="OwnRecordHoldsNoUninstallable"/>). Null
    /// reads nothing, and such a patch is then not removable.
    /// </param>
    internal InstallerQueryService(IMsiApi msi, FallbackReader readFallback,
        Action<Exception>? crashLogSink = null, IPackageIdentityReader? identityReader = null,
        IProductLists? productLists = null, Func<string?>? runningAccount = null,
        IRegistryReader? registry = null)
    {
        _registry = registry;
        _runningAccount = runningAccount ?? (() => null);
        _msi = msi;
        _readFallback = readFallback;
        _crashLogSink = crashLogSink;
        _identityReader = identityReader ?? NoPackageIdentity.Instance;
        _productLists = productLists;
    }

    /// <summary>
    /// A reader that opens nothing and yields nothing, for the constructors that
    /// take no reader. It reports the file as unread rather than as unreadable,
    /// so a test that never meant to exercise route B is not silently made to
    /// withhold by it.
    /// </summary>
    private sealed class NoPackageIdentity : IPackageIdentityReader
    {
        internal static readonly NoPackageIdentity Instance = new();

        public Models.PackageIdentity? Read(
            string filePath, bool isPatch, out string detail, out PackageReadRefusal refusal)
        {
            detail = string.Empty;
            refusal = PackageReadRefusal.WouldNotRead;
            return new Models.PackageIdentity(string.Empty, isPatch, Array.Empty<string>());
        }

        public string? PackageCodeOf(string filePath) => null;

        public bool HoldsNoRevisionNumber(string filePath) => false;
    }

    /// <inheritdoc />
    public Task<InstallerQueryResult> GetRegisteredPackagesAsync(
        IProgress<ScanProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        return Task.Run(() => GetRegisteredPackagesCore(progress, cancellationToken), cancellationToken);
    }

    private InstallerQueryResult GetRegisteredPackagesCore(
        IProgress<ScanProgressUpdate>? progress,
        CancellationToken ct)
    {
        // One entry per LocalPackage path. Every insertion goes through
        // MergeClaim, which carries the whole policy for what a second claim on
        // an already-claimed path does.
        var claimed = new Dictionary<string, RegisteredPackage>(StringComparer.OrdinalIgnoreCase);

        // One entry per CLAIM, deliberately not per path, and it is the merge
        // above that makes the difference load-bearing rather than a stylistic
        // one: MergeClaim keeps a single row per path, so the product code that
        // survives it is whichever product was reached first. Asking that one
        // product about the patch later asks about one of several and cannot see
        // what the others say, which is the exact hazard the act-time re-verify's
        // own remarks describe. Collected here because this loop is the only
        // place all of them exist at once.
        var patchClaims = new List<PatchClaim>();

        // The restarts this scan shares among every list it walks.
        var restarts = WalkRestarts.For(ct, WalkPause);

        var enumerated = EnumerateProducts(restarts, ct);
        var products = enumerated.Products;
        var unreadableRows = enumerated.UnreadableRows;

        // Installed products this scan could not read in full are counted once the
        // registry has been read, below (unreadableProducts): one for each installation
        // the loop puts in shortInstallations whose short reads lost a record.

        // The same installations, each with which of its reads came back short, so the
        // registry's own records can be asked afterwards whether they hold what each lost
        // (RegistryHoldsWhatWasLost).
        var shortInstallations = new List<ShortInstallation>();

        // Patches whose State or Uninstallable read failed, or came back empty where
        // the pairing's verdict turns on it and the patch's own record does not answer
        // for it (OwnRecordHoldsNoUninstallable). Decides nothing; see
        // the increment site for what it measures and why it is worth measuring.
        var unreadablePatchStates = 0;

        // Products installed as a second instance of themselves, and the products
        // that would not answer the question. NEITHER MAY BE READ WITHOUT THE OTHER: a
        // machine reading no second instance while some reads failed has not been shown
        // to hold none. Neither count decides anything. What acts on each reading is the
        // mark the installation carries into the declared-product check
        // (ListedInstallation.SecondCopyNotRuledOut), and a read that failed marks it as
        // a positive reading does. See InstanceProductCount for what a positive reading
        // rests on.
        //
        // FED FROM TWO PLACES AND NOT ONE. The loop below asks every product the
        // enumeration returned; the pass after it asks every product the enumeration
        // lost that the registry named and Windows confirmed installed. A product the
        // registry names that nothing shows was asked is counted as unanswered or as
        // an unparseable key name that its account's published lists do not account for,
        // and EnumerationCensus.RegistryProductUnaskable withholds the walk-derived offer on
        // those two counts. A product in neither the
        // enumeration nor the registry's product keys is one nothing on this machine can
        // name, which is the limit of the whole scan and not of this rule.
        var instanceProducts = 0;
        var instanceTypeUnreadable = 0;
        var recoveredPatchSetUnestablished = 0;

        // Every installation this enumeration established, for
        // InstallerQueryResult.Installations: each row the product walk listed, in walk
        // order, then each installation the recovery by name found, each marked by its
        // own InstanceType reading.
        var listed = new List<ListedInstallation>(products.Count);

        // THE API's OWN READING OF EACH PRODUCT'S PATCH SET, which is one of the
        // three sources the superseded-patch condition unions. It is built here
        // rather than asked for later because the loop below already reads every
        // patch's Uninstallable for every product it reaches, so the answers are
        // free at this point and a keyed re-read afterwards would ask the same
        // question twice.
        //
        // ONE ENTRY PER PRODUCT, NOT PER PATCH, because the condition is about the
        // product: a rollback on any product holding a superseded patch reaches for
        // that patch's one cached file, so what matters is whether ANY patch on that
        // product can be uninstalled. See ProductPatchSet for the three answers and
        // why two of them withhold for different reasons.
        var apiPatchSets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase);

        // Every pairing whose Uninstallable answer the loops below put into its program's
        // patch set, or into the pairings answered after the registry read. What a program's
        // patch set says about a patch the machine-wide list names with no program is read
        // from here (ConfirmRemovableAgainstEveryProduct).
        var judgedPairings = new HashSet<Pairing>();

        // The pairings whose Uninstallable read in the loop below failed or answered an
        // empty value (RegistryMayStandIn). Each is folded into apiPatchSets once the registry
        // fallback has read the values that can answer for it.
        var unansweredPatchSets = new List<UnansweredPairing>();

        // How the recorded paths THIS loop read turned out. The registry fallback
        // keeps its own and the two are added at the census, neither half being able
        // to see the other's.
        var pathCensus = new PathCensus();

        // Budgeted, because the abandonment breadcrumb is one full entry per
        // product and its trigger is a property of the registration rather than
        // of one product: where the patch enumeration refuses an account as input, it
        // refuses every index for every product recorded under that account. Each entry
        // carries a real message and stack trace, so a machine in that state
        // spends crash.log on near-identical copies of one already-recorded
        // condition, which is the very history a report of it would need.
        var abandonedLog = new PerItemFailureLog("Patch enumeration",
            "The product identity in the ones not logged is recorded nowhere else. Nothing the "
            + "user sees, and nothing the opt-in report carries, says which product's patch list "
            + "was abandoned.",
            _crashLogSink);

        // A SECOND BUDGET, BECAUSE THE CLOSING ENTRY'S LAST SENTENCE IS PER CAUSE AND
        // THESE TWO HAVE DIFFERENT ANSWERS. The one above says the product identity is
        // written down nowhere else; this one is about a file rather than a product and
        // the answer for it is different again. Sharing a budget would put one of the
        // two sentences over entries it is false of.
        //
        // WHAT IT RECORDS IS A DISTINCTION WINDOWS DRAWS AND THE APP OTHERWISE DROPS.
        // Asked to open a patch file's summary stream, Windows answers one code for a
        // path it could not open at all and another for a file it opened and found not
        // to be a package. The second can only mean the file is THERE and will not be
        // read, which is the app unable to establish something it could have
        // established; the first is also what an absent file gives, which is ordinary.
        // Both take the verdict away and keep the file, so nothing acts on the
        // difference. This is where it is written down.
        //
        // THE CAUSE KEY IS THE READER'S OWN DETAIL, WHICH IS WHAT MAKES THE BUDGET
        // WORK FOR THIS. The detail carries the code, so the two answers are two
        // causes: a machine with thousands of absent patch files still logs the first
        // file that was present and unreadable, however late it arrives, instead of
        // losing it behind a storm of the ordinary one.
        var unreadPatchFileLog = new PerItemFailureLog("Patch file read",
            "How many patch files would not read, and which of the two ways, is recorded "
            + "nowhere else. None of those files is listed as safe to delete. Nothing the user sees says that a "
            + "file would not read, and nor does the opt-in report.",
            _crashLogSink);

        // The closing entry is owed on every exit: the two gates below both
        // throw, and the both-sources-degraded one in particular fires on
        // exactly the broken registration that makes this storm.
        try
        {
        // Which product of how many this loop is on. The enumeration above
        // materialises its list before a single product is asked about anything,
        // so the total is settled here and a host can fill a bar in proportion
        // rather than approximate one. It counts products the enumeration
        // returned, which is the loop's own length and not a claim about how many
        // are installed: the products it could not read are recovered by name
        // further down and are counted where that happens.
        var productIndex = 0;

        foreach (var (productCode, userSid, context) in products)
        {
            ct.ThrowIfCancellationRequested();
            productIndex++;

            // Every way this one product's records can come back short reaches
            // the same count, and reaches it once. The count is of programs, not
            // failures, so one program with a failed package read AND two failed
            // patch rows is one program. Counting failures instead would inflate
            // the Application-log entry and the opt-in report's figure without
            // telling anyone more.
            var recordsShort = false;
            var packageLost = false;
            List<LostPatchRecord>? lostPatchRecords = null;

            var productName = GetProductProperty(productCode, userSid, context, MsiInstallProperty.ProductName, restarts).Value;
            var localPackage = GetProductProperty(productCode, userSid, context, MsiInstallProperty.LocalPackage, restarts);

            // Ticker, not milestone: one of these fires per product, up to
            // hundreds in a few seconds, so the consumer must not feed it to a
            // screen-reader live region.
            //
            // Reported for every product the loop reaches, including the ones
            // whose records come back short below, because the position says how
            // far through the list this loop is and every product in the list
            // takes the same turn. Reporting only the products that claim a file
            // would leave the position short of the total by however many did
            // not, and a host filling a bar from it would stop before the end.
            progress?.Report(new ScanProgressUpdate(
                productName.Length > 0 ? productName : productCode,
                IsMilestone: false, Position: productIndex, Total: products.Count));

            // One more keyed property read on a product this loop has already
            // reached, rather than a second enumeration: the walk behind this loop
            // already passes the everyone SID across all three contexts, which is
            // the shape the question needs, so asking here costs one call per
            // product and nothing per machine.
            //
            // IT DOES NOT FEED recordsShort AND MUST NOT START. What the other reads in
            // this loop record there is a CLAIM that never reached the merge, and this
            // property carries no claim on any file, so counting it there would treat a
            // fact about the machine as a lost claim. What it DOES feed is a separate rule, and
            // where the two counts are read together is EnumerationCensus.
            //
            // THE ROW IS LISTED HERE, WITH ITS OWN READING. What the declared-product
            // check does with an installation that is not shown to be ordinary turns on
            // this one answer, so the row carries the answer it was given rather than
            // having it looked up again later by code, account and context.
            var instanceReading = ReadInstanceType(_msi, productCode, userSid, context, restarts);
            switch (instanceReading)
            {
                case InstanceReading.SecondInstance: instanceProducts++; break;
                case InstanceReading.Unreadable: instanceTypeUnreadable++; break;
            }

            listed.Add(new ListedInstallation(productCode, userSid, (int)context,
                SecondCopyNotRuledOut: instanceReading != InstanceReading.Ordinary));

            // LocalPackage is the one property whose failed read DELETES this
            // product's claim rather than degrading it. An unreadable State or
            // Uninstallable still merges a row, kept and marked unread;
            // an unreadable LocalPackage skips the insertion entirely, and the
            // product's "I still have this file" never reaches the merge at all.
            // So it is counted in unreadableProducts, and the registry's own
            // package record for this installation's account is asked for after
            // the loop, the removable class being withheld where there is none
            // (RegistryHoldsWhatWasLost). Without the count the scan would report
            // itself complete while short of a claim.
            if (localPackage.Unreadable)
            {
                recordsShort = true;
                packageLost = true;
            }
            else if (localPackage.Value.Length > 0)
            {
                MergeClaim(claimed,
                    new RegisteredPackage(NormaliseLocalPackagePath(localPackage.Value, pathCensus), productName, productCode),
                    ClaimSource.InstallerApi);
            }

            var (patches, patchesIncomplete) = EnumeratePatches(productCode, userSid, context, restarts, ct, abandonedLog);
            if (patchesIncomplete) recordsShort = true;

            foreach (var (patchCode, patchUserSid, patchContext) in patches)
            {
                ct.ThrowIfCancellationRequested();

                // This product's own patch list names the pairing, so an answer that the
                // installation holds no record of the patch is read again.
                var pathReads = 0;
                var everyPathReadSaidNoRecord = true;
                var patchPath = GetPatchProperty(_msi, patchCode, productCode, patchUserSid, patchContext,
                    MsiInstallProperty.LocalPackage, restarts, PropertyRead.StandsWhereListedAsHeld,
                    eachRead: read =>
                    {
                        pathReads++;
                        everyPathReadSaidNoRecord &= read.PatchNotHeld;
                    });

                // The patch-side half of the same loss: this product holds the
                // patch, the row naming it came back, and the path it claims
                // could not be read. A patch is cached once and shared across
                // the products holding it, so the claim just lost may be the
                // Applied one that keeps another product's superseded-looking
                // copy alive.
                //
                // AN ANSWER THAT THE INSTALLATION HOLDS NO RECORD OF THE PATCH IS KEPT
                // AS THAT, the pairing's own list having just named it: where the
                // registry holds no key for the patch either, the patch's registration
                // has gone and it names no cached file (RegistrationHasGone). It is that
                // answer only where every read gave it and more than one was made. The
                // read is made again within the pass's pauses, and the answer taken is
                // the first whatever a later read said, so each read is watched here; and
                // where the pauses were spent and it was read once, it is read once more,
                // at once. Two reads a moment apart are one look at a record that may be
                // being rewritten, and the registry's own listing, read later in the
                // scan, is the second.
                //
                // SUCH A PATCH IS STILL ONE OF THE PROGRAM'S PATCHES, so its Uninstallable
                // goes into the program's patch set as any other patch's does, below: the
                // program's own record of the patch is what answers it, and a patch that
                // could be uninstalled holds the program's superseded patches whatever
                // has become of its own cached file.
                if (patchPath.Unreadable)
                {
                    recordsShort = true;
                    var saidNoRecordEveryTime = everyPathReadSaidNoRecord
                        && (pathReads > 1
                            || GetPatchPropertyOnce(_msi, patchCode, productCode, patchUserSid, patchContext,
                                MsiInstallProperty.LocalPackage).PatchNotHeld);
                    var lostRecord = new LostPatchRecord(patchCode, patchUserSid, patchContext, saidNoRecordEveryTime);
                    (lostPatchRecords ??= []).Add(lostRecord);

                    if (saidNoRecordEveryTime)
                    {
                        judgedPairings.Add(new Pairing(patchCode, productCode, patchUserSid, patchContext));
                        var uninstallable = GetPatchProperty(_msi, patchCode, productCode, patchUserSid,
                            patchContext, MsiInstallProperty.Uninstallable, restarts,
                            PropertyRead.StandsWhereListedAsHeld);
                        var verdict = PatchSetAnswer(uninstallable);

                        // WHERE THE PATCH'S RECORD AND ITS REGISTRATION ARE BOTH GONE, for a program
                        // installed for the whole PC, Windows Installer still answers the patch's
                        // State as applied, from the advertised key it lists the program's applied
                        // patches from, and refuses to uninstall it, as it does where only the
                        // record is gone (RecordGoneWhileAdvertised). So the State of a per-machine
                        // pairing is read here as in the arm below, and an empty Uninstallable
                        // beside an applied State is taken to that answer only once the registry
                        // shows the registration gone (RegistrationHasGone, after the fallback).
                        // A per-user pairing is not taken to it.
                        if (verdict is null && RegistryMayStandIn(uninstallable))
                        {
                            var applied = IsPerMachine(patchUserSid, patchContext)
                                && AnsweredEmpty(uninstallable)
                                && AnsweredApplied(GetPatchProperty(_msi, patchCode, productCode, patchUserSid,
                                    patchContext, MsiInstallProperty.State, restarts,
                                    PropertyRead.StandsWhereListedAsHeld));
                            unansweredPatchSets.Add(new UnansweredPairing(
                                productCode, context, patchCode, patchUserSid, patchContext,
                                Applied: applied, Lost: applied ? lostRecord : null));
                        }
                        else
                            FoldVerdict(apiPatchSets, productCode, verdict ?? ProductPatchSet.Unestablished);
                    }
                }
                // AND A PATCH WHOSE PATH READS BENIGNLY EMPTY TAKES NEITHER ARM,
                // WHICH IS WHY THE PER-PRODUCT CONDITION UNIONS THREE SOURCES
                // RATHER THAN TRUSTING THIS LOOP. Present and
                // zero-length is not a read failure, so recordsShort stays false and
                // nothing records the gap; and the whole block below is skipped, so
                // the pairing contributes no claim, no State read and no verdict to
                // its own product's entry in apiPatchSets. The API's view of that
                // product's patch set is then short of a patch, silently, and a
                // product holding one patch that could be uninstalled and one whose
                // path read empty looks from here like a product holding nothing
                // removable. The registry patch-set read and the all-products patch
                // enumeration are what see it, which is why the condition asks all
                // three and takes the worst answer rather than the first.
                else if (patchPath.Value.Length > 0)
                {
                    judgedPairings.Add(new Pairing(patchCode, productCode, patchUserSid, patchContext));
                    var stateRead = GetPatchProperty(_msi, patchCode, productCode, patchUserSid, patchContext,
                        MsiInstallProperty.State, restarts, PropertyRead.StandsWhereListedAsHeld);
                    var uninstallableRead = GetPatchProperty(_msi, patchCode, productCode, patchUserSid, patchContext,
                        MsiInstallProperty.Uninstallable, restarts, PropertyRead.StandsWhereListedAsHeld);
                    var stateStr = stateRead.Value;

                    // A SUPERSEDED PATCH WHOSE UNINSTALLABLE ANSWERS EMPTY IS ANSWERED BY ITS OWN
                    // RECORD, read here before any verdict is given
                    // (OwnRecordHoldsNoUninstallable): a record holding no Uninstallable value
                    // is a patch Windows Installer will not uninstall.
                    var ownRecordHoldsNone = OwnRecordHoldsNoUninstallable(_registry, stateRead,
                        uninstallableRead, productCode, context, patchCode, patchUserSid, patchContext, ct);

                    // A read that failed leaves nothing established about the
                    // registration, which no surface may describe as a claim, and nor
                    // does an empty answer where the verdict turns on it
                    // (LeavesVerdictUnestablished) and the patch's own record does not
                    // answer for it. The count travels beside the flag
                    // because how often a machine cannot answer either question is a
                    // fact only the reports can establish. Neither can pass the
                    // removable verdict below, both halves of that rule needing a
                    // positive answer.
                    var verdictUnreadable = stateRead.Unreadable || uninstallableRead.Unreadable
                        || (LeavesVerdictUnestablished(stateRead.Value, uninstallableRead.Value)
                            && !ownRecordHoldsNone);
                    if (verdictUnreadable) unreadablePatchStates++;

                    // An unparseable State leaves patchState at 0 (not-a-patch),
                    // which is the safe direction on purpose rather than luck: only
                    // a positively read Superseded (2) or Obsoleted (4) labels a row
                    // as one of those.
                    int.TryParse(stateStr, out var patchState);

                    // THIS PATCH'S CONTRIBUTION TO ITS PRODUCT'S PATCH SET, which is
                    // the API's reading of one of the sources the superseded
                    // condition unions. Free here: the loop has just read this
                    // pairing's Uninstallable for its own purposes. It turns on
                    // Uninstallable alone, as the registry's reading does
                    // (ReadProductPatchSet): whether a patch can roll back onto the
                    // superseded file does not depend on its State. A State that did
                    // not read keeps this row through verdictUnreadable above.
                    //
                    // AN UNINSTALLABLE READ THAT FAILED OR ANSWERED AN EMPTY VALUE IS
                    // DECIDED AFTER THE REGISTRY FALLBACK HAS READ, because what decides
                    // it is what the registry read of that pairing's record
                    // (RegistryShowsNotRemovable). An answer that the record is not there
                    // marks the product Unestablished here (RegistryMayStandIn).
                    var apiVerdict = PatchSetAnswer(uninstallableRead);
                    if (apiVerdict is null && RegistryMayStandIn(uninstallableRead))
                        unansweredPatchSets.Add(new UnansweredPairing(
                            productCode, context, patchCode, patchUserSid, patchContext,
                            Applied: AnsweredEmpty(uninstallableRead) && AnsweredApplied(stateRead)));
                    else
                        FoldVerdict(apiPatchSets, productCode, apiVerdict ?? ProductPatchSet.Unestablished);

                    var claimedPath = NormaliseLocalPackagePath(patchPath.Value, pathCensus);

                    // THE REMOVABLE VERDICT IS GRANTED HERE AND TAKEN AWAY LATER, and
                    // the order is the architecture rather than a convenience. This
                    // half needs only what has just been read; the other half needs
                    // the registry's per-product patch sets, which are read after this
                    // loop finishes. So the verdict is granted provisionally and
                    // JudgeAndWithholdAgainstEveryProductPatchSet removes it, which works because
                    // every path a verdict can travel is downgrade-only: MergeClaim
                    // never upgrades, and Downgrade is one-way. A row that leaves this
                    // loop removable can still be withheld by four separate later
                    // passes and can never be made removable again by any of them.
                    MergeClaim(claimed,
                        new RegisteredPackage(claimedPath, productName, productCode, patchState,
                            IsRemovable: IsRemovablePatch(stateStr, uninstallableRead.Value) || ownRecordHoldsNone,
                            VerdictUnreadable: verdictUnreadable),
                        ClaimSource.InstallerApi);
                    // Recorded whatever the verdict was: the passes that follow ask
                    // about each claim by its product and its patch, and a claim that
                    // is applied is one that shows its path is needed, so filtering to
                    // the removable ones here would throw away the answers worth having.
                    patchClaims.Add(new PatchClaim(
                        claimedPath, patchCode, productCode, patchUserSid, (int)patchContext));
                }
            }

            if (recordsShort)
            {
                shortInstallations.Add(new ShortInstallation(productCode, userSid, context,
                    packageLost, patchesIncomplete, patches.ConvertAll(p => p.PatchCode),
                    lostPatchRecords ?? []));
            }
        }

        progress?.Report(new ScanProgressUpdate(Strings.Status_CheckingRegistry));

        // READ BEFORE THE CONFIRMATION PASS RATHER THAN AFTER IT, because that
        // pass needs the products this enumeration missed and the registry is
        // where their names are. Nothing about the fallback's own answer moves
        // with the order: it claims paths through TryAdd and never displaces a
        // row, its unclaimed-file counts describe what the API LOOP claimed and
        // that loop has finished above, and the confirmation pass puts no new path
        // into the set, only downgrades rows already in it.
        var fallback = _readFallback(claimed, ct);

        // Installed products this scan could not read in full. A skipped patch
        // row, or a LocalPackage value that could not be read, is one product
        // whose claims are short by at least one. Both leave the same hole, a
        // claim that never reached the merge, so both count the product once.
        // It starts from the product rows the walk passed without reading, which
        // is zero on every walk that returns: such a row ends the walk, and the list
        // it sits in is then settled by name or the scan refuses (EnumerateProducts).
        // Seeding from the walk's own count keeps a row it ever passed inside this
        // figure.
        //
        // A PROGRAM WHOSE ONLY SHORT READ IS OF A PATCH WHOSE REGISTRATION HAS GONE IS
        // NOT ONE (LostNoRecord): no record names a cached file for that patch, so no
        // claim was lost, and the registry's listing of the account's patch keys is
        // what shows it, which is why the count waits for the registry's read.
        var unreadableProducts = unreadableRows
            + shortInstallations.Count(installation => !LostNoRecord(installation, fallback));

        // A SCAN THAT CLAIMS NOTHING GOES ON ONLY WHERE WINDOWS INSTALLER HOLDS NO RECORD AT
        // ALL (NoRecordsAnywhere), and every file in the folder is then one no record names, as
        // a program's cached file is once its records have gone. Anywhere else a record may be
        // there and unread, and the scan stops.
        if (claimed.Count == 0 && !NoRecordsAnywhere(enumerated, fallback, ct))
            throw new LocalisedInvalidOperationException(Strings.Error_InstallerDbEmpty, Strings.Error_NothingRemoved);

        // A pairing whose Uninstallable read gave no answer in the product loop adds nothing
        // where the registry shows a patch Windows Installer will not uninstall
        // (RegistryShowsNotRemovable), and marks the product Unestablished everywhere else.
        // No property is read here.
        foreach (var pairing in unansweredPatchSets)
        {
            var applied = pairing.Applied
                && (pairing.Lost is not { } lost || RegistrationHasGone(lost, fallback));
            if (RegistryShowsNotRemovable(fallback, pairing.ProductCode, pairing.Context,
                    pairing.PatchCode, pairing.PatchSid, pairing.PatchContext, applied))
                continue;

            FoldVerdict(apiPatchSets, pairing.ProductCode, ProductPatchSet.Unestablished);
        }

        // The codes a list whose walk stopped names are asked about again with the registry's
        // own, so one Windows would not answer about when the list was settled withholds here.
        // Where a key under UserData has a name that is not a code, the codes of the published
        // lists its account's programs are listed in are asked too (ReadPublishedCodes).
        var publishedLists = _productLists is { } readLists ? new PublishedListsRead(readLists, ct) : null;
        var published = ReadPublishedCodes(fallback, publishedLists, ct);
        var missed = LocateProductsTheEnumerationMissed(
            products, fallback.RegistryProductCodes, enumerated.NamedByStoppedLists,
            published.Codes, restarts, ct);
        var (unreachableKeys, keysAccountedFor, accountsAccountedFor) = UnreachableKeys(published, fallback, products,
            missed.Recovered, missed.UnsettledEnumerated);

        // THE SAME QUESTION, PUT TO THE PRODUCTS THE ENUMERATION LOST. A product it
        // lost is recovered by name above, through ResolveProductInstances, which asks
        // whether the code is installed, walking that one code's installations and not the
        // machine's list of products, so it establishes an account and a context and reads
        // no property at all. This loop puts the InstanceType
        // question to each recovered product in that account and context.
        //
        // ASKED RATHER THAN ASSUMED UNANSWERABLE. A recovered product marked unasked
        // would have every installation package compared with the packages it opens, and
        // kept wherever those cannot all be seen, on exactly the machines the recovery
        // pass exists to rescue. Recovery closes a gap by asking, and this is one more
        // question to the products it recovered.
        //
        // IT ASKS ONE KEYED PROPERTY OF EACH RECOVERED PRODUCT, on a set that is empty
        // on a machine whose enumeration came back whole, and it fails in the safe
        // direction by construction: a read that will not answer marks the installation
        // as a positive reading does.
        //
        // THE RECOVERED PRODUCTS' READS SHARE A RESTART BUDGET OF THEIR OWN: this
        // question and the Uninstallable reads FoldRecoveredPatchSet makes. Spent on the
        // scan's budget, they would leave the walks and the other reads
        // ConfirmRemovableAgainstEveryProduct makes on it after them made without a pause
        // (the walks that resolve a declared target and the reads for each pairing keep
        // budgets of their own there).
        // Sharing one keeps an installation whose registration will not read from being
        // read again for each of its patches.
        //
        // The account and context are the ones the recovery established, because a
        // per-user product answers in its own account and nowhere else.
        var recoveredReads = WalkRestarts.For(ct, WalkPause);

        // THE SAME PATCH SETS, BUT FOR THE RECOVERED INSTALLATIONS' LISTINGS: every verdict
        // apiPatchSets holds, and every one the loop below folds into it except the one
        // FoldRecoveredPatchSet folds where all that fails is that an installation's listing cannot
        // be shown to be the whole list (ListingCoversTheWalk).
        // It decides nothing. The judging pass reads it only to mark a row it held that these
        // listings alone held (RegisteredPackage.WithheldOnlyByRecoveredListing), which the
        // report counts. It is copied here because no verdict is folded into apiPatchSets
        // after this loop: a fold added after this line has to be made into both, or a row it
        // holds is counted as held by the listings alone.
        var apiPatchSetsButForRecoveredListings =
            new Dictionary<string, ProductPatchSet>(apiPatchSets, StringComparer.OrdinalIgnoreCase);
        foreach (var (recoveredCode, recoveredSid, recoveredContext) in missed.Recovered)
        {
            ct.ThrowIfCancellationRequested();
            var instanceReading = ReadInstanceType(_msi, recoveredCode, recoveredSid, recoveredContext, recoveredReads);
            switch (instanceReading)
            {
                case InstanceReading.SecondInstance: instanceProducts++; break;
                case InstanceReading.Unreadable: instanceTypeUnreadable++; break;
            }

            listed.Add(new ListedInstallation(recoveredCode, recoveredSid, (int)recoveredContext,
                SecondCopyNotRuledOut: instanceReading != InstanceReading.Ordinary));

            if (FoldRecoveredPatchSet(recoveredCode, recoveredSid, recoveredContext, apiPatchSets,
                    apiPatchSetsButForRecoveredListings, fallback, recoveredReads, ct, abandonedLog, judgedPairings))
                recoveredPatchSetUnestablished++;
        }

        WithholdOnRegistryPackageRecords(claimed, patchClaims, fallback.PackageRecords);

        // A patch list that stops at a key with no code under an account whose keys are all
        // accounted for is read one installation at a time (WalkEachPatchList).
        var patchListsReadByInstallation = accountsAccountedFor.ToDictionary(account => account,
            account => fallback.UnparseableProductKeysByAccount![account], StringComparer.OrdinalIgnoreCase);
        var patchListsOneAtATime = _productLists is { } productLists && patchListsReadByInstallation.Count > 0
            ? new PatchListsOneAtATime(productLists,
                products.Select(row => (row.ProductCode, row.UserSid, row.Context))
                    .Concat(missed.Recovered.Select(row => (row.ProductCode, row.Sid, row.Context))).ToList(),
                patchListsReadByInstallation)
            : null;
        var stoppedPatchLists = 0;
        ConfirmRemovableAgainstEveryProduct(claimed, patchClaims, products, missed.Recovered,
            fallback.Reach, fallback.ProductPatchSets, apiPatchSets, ct, unreadPatchFileLog, restarts,
            (patch, product, sid, context) => judgedPairings.Contains(new Pairing(patch, product, sid, context)),
            patchListsOneAtATime, stopped => stoppedPatchLists = stopped, apiPatchSetsButForRecoveredListings);

        // After the confirmation pass, so a row an installation it asked holds stays that
        // installation's claim, and a key's listing takes the verdict only from rows still removable.
        //
        // A KEY PUBLISHED NOWHERE IS LEFT OUT (StandingOf): no program is published under it, so
        // what its listing names and what its cached package declares keep nothing for it. Its
        // own cached-file values stay claimed by path, as every value under UserData is, so this
        // lists no file the key names.
        var allUnlisted = UnlistedEntries(fallback.ProductEntries, products.Concat(missed.Recovered));
        var standings = StandingsOf(allUnlisted, publishedLists, missed.Answered);
        var unlistedEntries = allUnlisted
            .Where((_, i) => standings[i] != UnlistedKeyStanding.PublishedNowhere).ToList();
        MarkRecordsPublishedNowhere(claimed, fallback.PackageRecords, allUnlisted, standings,
            EnumerationCensus.AnyRegistryRecordUnreadAt(fallback.Failures));
        WithholdOnUnlistedEntries(
            claimed, patchClaims, fallback.PackageRecords, unlistedEntries,
            EnumerationCensus.AnyRegistryRecordUnreadAt(fallback.Failures));

        // Both sources degraded at once: the scan is refused outright rather than
        // reported short.
        //
        // THIS GATE PROTECTS THE WALK HALF. What unreadableProducts answers here is
        // whether a product's claim on a cached file exists anywhere at all, and a
        // file no source claims goes to the folder walk's candidates.
        //
        // A claim the API loop lost is answered by the fallback alone, because the
        // path it names is still reachable: the fallback reads the same UserData
        // keys and contributes them as rows, so the file stays claimed even though
        // the API's read of it failed.
        //
        // With the fallback ALSO failing reads, that is not established: a product
        // whose claim the API lost and whose UserData key was one of the unreadable
        // ones is claimed by neither source, so the scan stops here. The two
        // failures are not independent, either: the same corrupt registration that
        // fails an API read can equally make that product's UserData subtree
        // unreadable, so the backup is likeliest to be missing exactly the claim
        // the primary lost.
        // Neither counter can bound what the other lost, so no rule narrower than
        // the keys that can record a cached file is sound.
        //
        // A FAILED READ OF A PROGRAM'S OWN Patches KEY, A KEY THAT RECORDS NO CACHED
        // FILE, DOES NOT COUNT HERE (fallback.PatchListFailures). It holds no claim
        // either source could have lost: a patch's file is claimed from the
        // account's Patches key for that patch, and a failed read of that key counts
        // here.
        //
        // On a machine whose records read cleanly both counters are zero and this
        // does not fire.
        //
        // Keyed on what the API said about itself: this gate REFUSES, and a
        // refusal must rest on a product the enumeration itself reported it could
        // not read.
        if (unreadableProducts > 0
            && EnumerationCensus.CachedFileRecordsUnreadAt(fallback.Failures, fallback.PatchListFailures))
            throw new LocalisedInvalidOperationException(Strings.Error_ScanRecordsUnreadable, Strings.Error_NothingRemoved);

        // An enumeration that ends EARLY says nothing about itself: a
        // NoMoreItems at index 3 of 200 sets reachedEnd and leaves unreadableRows
        // at 0. The downgrade-only merge keeps a patch that is Superseded under one
        // product and Applied under another off the offer only for a product the
        // loop reached, so the products a short enumeration did not reach are found
        // by name wherever the registry names them with a code, and a key whose name
        // yields no code is counted and withholds.
        //
        // THE QUESTION IS SETTLED BY IDENTITY, ABOVE, AND NOT BY ARITHMETIC HERE.
        // LocateProductsTheEnumerationMissed puts every product code the registry
        // holds to Windows as a question about that one product, and compares the
        // installations the answer lists with the ones the enumeration listed. So a
        // truncation is not estimated from how far two totals disagree; the
        // installations behind the disagreement are named, and each is either
        // recovered into the questions the confirmation pass asks, or listed under no
        // account, or left open because Windows would not say, which is counted in
        // missed.Unresolved for a code the enumeration never returned and recorded in
        // missed.UnsettledEnumerated for one it did. Only the last of these withholds,
        // on the terms below.
        //
        // WHY A LEFTOVER KEY PROVES NOTHING. A UserData product key outlives a
        // failed or partial uninstall, so the registry legitimately holds more keys
        // than the machine has products, and against a TOTAL that residue cannot be
        // told from a truncation: both read as the registry running ahead. Asked by
        // name, the same key lists no installation, which settles that it is no
        // truncation, and nothing is recovered from it. A key the walks leave out need
        // not be residue (UnlistedEntries), so what its own listing names is held back
        // (WithholdOnUnlistedEntries).
        //
        // AND WHERE THE REGISTRY READ ITSELF FAILS. ProductKeys is counted from the
        // subkeys the fallback actually walked, so a fallback that failed reports
        // FEWER keys, and the names asked about are the codes that side handed over.
        // The failed read is counted in fallback.Failures. EnumerationCensus.AnyRegistryRecordUnreadAt
        // decides on every failure for every removable row, at the call to
        // WithholdOnUnlistedEntries above. The walk-derived offer is decided in the census, on
        // every failure but a program's own Patches key, which records no cached file
        // (fallback.PatchListFailures). The gate above refuses the scan on those same failures
        // beside an unreadable product, a rule of its own.
        //
        // AND THE GATE ABOVE WEIGHS TWO TERMS, REFUSING WHEN BOTH ARE NON-ZERO,
        // which is worth spelling out beside this because they count different
        // things. fallback.Failures less fallback.PatchListFailures is the registry
        // side's own tally of failed reads of keys that can record a cached file.
        // unreadableProducts is what the API said about ITSELF:
        // products it returned whose records came back short inside the loop. An
        // enumeration ending on NoMoreItems has said nothing about itself and
        // raises neither term, which is why the products behind a disagreement are
        // named above rather than counted here.
        //
        // A CACHED FILE THE REGISTRY NAMES AND THE API LOOP NEVER CLAIMED DECIDES NOTHING
        // ON ITS OWN, because every product entry behind one is accounted for by name.
        // The fallback reads the same UserData keys the API read and runs after the whole
        // API loop, so a path it is the first to claim is one no installation the loop
        // reached ever named. The recovery above then asks about every code the registry
        // names: the code is one the enumeration returned and asked again, one the
        // recovery found installed and that is asked like any other, one no walk lists an
        // installation of, whose key keeps what its own listing names
        // (WithholdOnUnlistedEntries), or one Windows would not answer about, and a key
        // whose name is no code is counted where it is read. Those last two withhold below
        // on their own.
        //
        // THE ONE ENTRY THAT STILL WITHHOLDS is under a code the enumeration returned whose
        // own keyed answer did not settle, because an installation of it that nothing lists
        // may be what the entry records, and no question in this scan is put to that
        // installation.
        //
        // A PATCH ENTRY NAMES NO PRODUCT, so it is attributed through the registry's own
        // listing of which patches each product holds. Where the listing of a product this
        // scan asks by name names the patch, that product is put the question about every
        // superseded patch in the confirmation pass, and the entry adds nothing. Anywhere
        // else no product this scan asks is recorded as holding the patch, and every
        // superseded patch is withheld. A listing that could not be read names nothing. So
        // does the listing of a code whose own keyed answer did not settle: the listing is
        // merged across accounts, so what it names may be the unasked installation's. A
        // code no installation is listed under is not added: its program is asked nothing.
        var namedPatches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        void AddListing(string productCode)
        {
            if (fallback.Reach.PatchCodesByProduct is { } byProduct
                && byProduct.TryGetValue(productCode, out var held) && held is not null)
                foreach (var patch in held) namedPatches.Add(patch);
        }
        foreach (var (code, _, _) in products)
            if (!missed.UnsettledEnumerated.Contains(code)) AddListing(code);
        foreach (var (code, _, _) in missed.Recovered) AddListing(code);

        var unattributedPatchFiles = 0;
        foreach (var patchCode in fallback.UnclaimedPatchFileCodes ?? [])
            if (patchCode is null || !namedPatches.Contains(patchCode)) unattributedPatchFiles++;

        // THE PRODUCTS THIS SCAN COULD NOT SETTLE, and three kinds that cannot overlap:
        // codes the enumeration returned, codes it did not, and keys with no code at all.
        //
        // The first is taken per code, so a product meeting two of its terms counts once.
        // It holds each code with an installation whose records came back short where the
        // registry does not hold, under that installation's own account, what the failed
        // read would have returned (RegistryHoldsWhatWasLost); each code whose own keyed
        // answer did not settle and whose entry names an unclaimed file; and any product
        // row the walk passed without reading, which no walk that returns has.
        //
        // AN INSTALLATION THAT LOST NO RECORD IS NOT IN IT: a patch its own list names
        // whose registration has gone names no cached file (RegistrationHasGone).
        //
        // AN INSTALLATION WHOSE LOST RECORDS THE REGISTRY DOES HOLD IS NOT IN IT. The
        // fallback read those records and claimed each path, and any of them can take a
        // superseded patch's verdict away (WithholdOnRegistryPackageRecords). What
        // such an installation holds or could uninstall is asked by name, one superseded
        // patch at a time, in the judging pass and the per-pairing pass.
        var unsettledEnumerated = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unsettledOnTheListing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var unsettledOtherwise = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var installation in shortInstallations)
            if (!RegistryHoldsWhatWasLost(installation, fallback))
            {
                unsettledEnumerated.Add(installation.ProductCode);
                (FailsOnlyOnTheListing(installation, fallback) ? unsettledOnTheListing : unsettledOtherwise)
                    .Add(installation.ProductCode);
            }

        foreach (var code in fallback.UnclaimedProductFileCodes ?? [])
            if (code is not null && missed.UnsettledEnumerated.Contains(code))
            {
                unsettledEnumerated.Add(code);
                unsettledOtherwise.Add(code);
            }
        var unsettledEnumeratedProducts = unsettledEnumerated.Count + unreadableRows;

        // The other two: a code Windows would not answer about, and a key whose name
        // yielded no code to ask with. The first withholds the superseded class here and the
        // walk-derived offer, through EnumerationCensus.RegistryProductUnaskable. The second
        // withholds the walk-derived offer where its account's published lists do not account
        // for it (UnreachableKeys), and the superseded class but where they account for it in
        // one of the two shapes below.
        //
        // A KEY THAT ITS ACCOUNT'S LISTS ACCOUNT FOR WITHHOLDS NO SUPERSEDED PATCH WHERE EVERY
        // NAME IN THEM IS THE CODE OF A PER-MACHINE PROGRAM, UNDER THE SYSTEM ACCOUNT, OR OF A
        // PROGRAM THE ACCOUNT INSTALLED PER USER, MANAGED OR NOT, UNDER ANY OTHER ACCOUNT.
        // Every program those lists publish was walked or found by code in its own account and
        // context, so each has been asked about its patches. Where the key holds a published
        // program's records, that program is still listed by Windows Installer in its own
        // account and context: a per-machine program, any user account's managed program (from
        // its key under Installer\Managed), or the running account's own unmanaged program. An
        // unmanaged program of an account the process does not run as is found only through its
        // key under UserData by its code, so where that key is the one with no code the program
        // never settles and the key is not accounted for. A patch an asked program holds applied
        // keeps its cached file through its own claim (MergeClaim) where the walk returned it,
        // and through the pass that asks every installation about each superseded patch
        // (ConfirmRemovableAgainstEveryProduct) where it was found by code. Lists that read whole
        // and name nothing publish no program the key's records could be. Every other such key
        // withholds the class: one whose lists did not all read or hold a name that is not a
        // code, or name a program SYSTEM installed per user or a program that did not settle
        // (UnreachableKeys).
        keysAccountedFor = Math.Min(keysAccountedFor, fallback.UnparseableProductKeyNames);
        var unresolvedProducts = missed.Unresolved + fallback.UnparseableProductKeyNames - keysAccountedFor;

        var withheldProducts = unsettledEnumeratedProducts + unresolvedProducts;

        progress?.Report(new ScanProgressUpdate(Strings.Status_RegisteredPackagesFound));

        var packages = claimed.Values.ToList();

        // The run's whole path census: this loop's, plus the fallback's own. Taken
        // before the withholding below, which asks it whether any recorded path went
        // unsettled; nothing that withholding changes is counted in it.
        var paths = new PathCensus();
        paths.Add(pathCensus);
        paths.Add(fallback.Paths);

        var census = new EnumerationCensus(
            unreadableProducts,
            unreadableRows,
            fallback.ProductKeys,
            fallback.UnclaimedProductFiles,
            fallback.UnclaimedPatchFiles,
            fallback.NonStringLocalPackageValues,
            unreadablePatchStates,
            products.Count,
            patchClaims.Count,
            packages.Count(p => HasLongLeafStem(p.LocalPackagePath)),
            // Installations of codes the enumeration never returned, which is what this
            // count has always meant. The recovery's other installations, of codes it
            // did return, are counted apart at the end.
            missed.Recovered.Count - missed.RecoveredOfEnumerated,
            // The two halves of unresolvedProducts, apart. The arithmetic
            // above adds them because it needs what could not be settled, and
            // that superordinate is true of both; no narrower sentence is, so
            // nothing that names a cause may carry the sum.
            missed.Unresolved,
            fallback.UnparseableProductKeyNames,
            // Counted off the merged rows rather than at the read site, which
            // is what makes it a different number from the pairing count
            // above: several products' failed reads on one shared patch are
            // one row here and several there.
            packages.Count(p => p.VerdictUnreadable),
            instanceProducts,
            instanceTypeUnreadable,
            fallback.ProductPatchKeys,
            fallback.ProductPatchRegistrations,
            fallback.ProductsWithRemovablePatch,
            fallback.ProductsWithPatchSetUnestablished,
            // BOTH HALVES OF THE SCAN, ADDED. The API loop and the registry
            // fallback each normalise the paths they read and neither can see
            // the other's, so a census taken from either alone would report a
            // fraction of the machine as the whole of it. Added here rather
            // than shared as one object through both, so the fallback stays a
            // function of its own inputs.
            paths.ResolverAttempts,
            paths.ResolverNotAPath,
            paths.ResolverNoExistingAncestor,
            paths.ResolverOpenRefused,
            paths.ResolverFinalNameUnavailable,
            paths.ResolverFaulted,
            paths.NormalisationRefusedAtExpansion,
            paths.NormalisationRefusedAtPrefixStrip,
            paths.NormalisationRefusedAtFullPath,
            paths.NormalisationRefusedAtEmbeddedNull,
            paths.FlaggedSpellings,
            fallback.Failures,
            unsettledEnumeratedProducts,
            missed.RecoveredOfEnumerated,
            unattributedPatchFiles,
            recoveredPatchSetUnestablished,
            fallback.PatchListFailures,
            shortInstallations.Sum(installation =>
                installation.LostPatchRecords.Count(lost => RegistrationHasGone(lost, fallback))),
            enumerated.StoppedLists,
            enumerated.UnnamedListEntries,
            enumerated.FoundByCode,
            unreachableKeys,
            missed.PublishedCodesAsked,
            keysAccountedFor,
            stoppedPatchLists,
            allUnlisted.Where((entry, i) => standings[i] == UnlistedKeyStanding.PublishedNowhere
                && entry.HasInstallProperties).Count(),
            allUnlisted.Where((entry, i) => standings[i] == UnlistedKeyStanding.PublishedNowhere
                && !entry.HasInstallProperties).Count(),
            standings.Count(standing => standing == UnlistedKeyStanding.Published),
            standings.Count(standing => standing == UnlistedKeyStanding.ListsUnread),
            standings.Count(standing => standing == UnlistedKeyStanding.Unsettled));

        // LIVE, AND ON NO ACCOUNT TO BE DELETED AS DEAD MACHINERY. A superseded row
        // on a machine whose patch sets read clean arrives here still carrying
        // IsRemovable, and this loop is what takes it off the offer when the scan
        // could not settle a product, met a cached patch file it could not attribute to
        // a product it asks, or met a recorded path it could not settle.
        //
        // One product whose lost claim is on record nowhere is enough to fire it:
        // that product is counted in withheldProducts, and the loop takes every
        // superseded row off the offer. So is one recorded path the scan could not
        // settle.
        //
        // NOT TO BE CONFUSED WITH THE REFUSAL GATE ABOVE, which weighs a wider count
        // of the same products and is very much alive; see its own note for why.
        //
        // What it does: a scan with a claim it cannot place withholds the whole
        // removable class. "Removable" asserts that NO installed product still needs
        // the file, and a claim that could be on any cached file cannot support that
        // assertion for any patch on the machine, a patch being cached once and shared
        // across the products that hold it.
        //
        // A PRODUCT WHOSE RECORDS CAME BACK SHORT FIRES IT ONLY WHERE THE REGISTRY DOES
        // NOT HOLD WHAT ITS FAILED READS WOULD HAVE RETURNED, under that installation's
        // own account (RegistryHoldsWhatWasLost). A failed patch row names its product
        // and not its patch (the API documents its output buffers for ERROR_SUCCESS and
        // ERROR_MORE_DATA only, and the loop clears the buffer per iteration), and a
        // failed LocalPackage read names its product but not the path it would have
        // claimed. So neither says which file the lost claim was on and, where the
        // registry does not hold the record either, nothing does. Where it does, the
        // fallback has claimed that record's path, WithholdOnRegistryPackageRecords reads
        // it against every superseded patch, and the product itself is asked by each
        // superseded patch's code: the per-pairing pass asks whether it holds the patch
        // still needed, and the judging pass puts it into the patch's product set
        // wherever it answers that it holds the patch at all.
        //
        // A RECORDED PATH THE SCAN COULD NOT SETTLE WITHHOLDS THE CLASS AS WELL, for
        // the reason it withholds the walk-derived offer: nothing says which file the
        // claim it came from names. Claims meet on a row by their normalised path, so
        // a claim kept in a spelling nothing resolves need not land on the row for the
        // file it means and, where it does not, the claim never reaches that row. That
        // claim can be a second registration of a superseded patch, holding it applied
        // under another product, or any other registration aimed at the patch's file.
        // The per-pairing pass asks every installation it knows of about the patch
        // itself, so a second registration of that patch, held by an installation the
        // scan listed, is answered there wherever its claim landed. A registration of
        // anything else aimed at the file, another patch's or a product's own package,
        // reaches the file only by landing on its row: the per-pairing pass asks about
        // this patch and the per-product condition about patch sets. The claim names a
        // file the scan cannot place, so it can be any of them, and scan-wide is again
        // the finest granularity there is.
        //
        // IT IS ASKED THROUGH EnumerationCensus.AnyRecordedPathUnestablished, the
        // property the walk-derived withholding asks, so a population added to the
        // census reaches both halves of the offer. A row it withholds carries
        // WithheldOnRecordedPathUnestablished, whether or not the unaccounted-products
        // condition held too, and the opt-in report counts those rows.
        //
        // This loop moves only the removable class, the superseded patches, and only
        // on a scan that could not settle a product, found a cached patch file no
        // product it asks is recorded as holding, or could not settle a recorded path.
        // The walk half is decided elsewhere, on conditions of its own, the last of
        // these among them.
        //
        // AND IT TOUCHES NOTHING ELSE, WHICH IS A DECISION RATHER THAN THE ABSENCE OF
        // ONE. A second arm here, clearing the unread-file marker on a row something
        // else has already withheld so that the missing-files split treats such a row
        // as unaccounted for, is not wanted and must not be added under any name.
        //
        // WHAT THE MARKER MEANS IS WHY. It records that the ONLY reason the row lost
        // its verdict was that the pass reading the patch file could not read it, and
        // the split reads it for one population: rows whose file has GONE. For those
        // the failed read is the read of the very file whose absence is the subject.
        // Nobody can perform it, on any machine, ever, and it fails identically
        // whatever removed the file. Clearing it would make that tautology a reason to
        // warn, and a run that came up short somewhere ELSE would print an alarm about
        // a file this scan had positively established nothing could reach for.
        //
        // AND THE PRODUCT AND CACHED-FILE CONDITIONS THIS LOOP FIRES ON DO NOT NAME THAT
        // ROW'S RISK. They are a product the enumeration DID return whose lost records the
        // registry does not hold, a product it returned whose installations the keyed ask
        // did not settle and whose registry entry names a cached file the enumeration never
        // claimed and that is not shown to be gone, a product the registry names that this scan could
        // not settle, and a cached patch file no product the scan asks is recorded as
        // holding. None of them is "a holder of this patch went unseen", which is the
        // condition that would bear on this file. They are signs of a degraded machine, not
        // a per-file verdict.
        //
        // A RECORDED PATH THE SCAN COULD NOT SETTLE CAN BE THAT HOLDER, and the split
        // still needs nothing from this loop, because the holder's registration reaches
        // the split through the row it lands on. Where the superseded file has gone, the
        // registration kept in the unsettled spelling names that same absent file, or
        // names nothing, so its row reads missing as well, and the split reports a
        // missing row that is not a superseded or obsoleted patch whatever its verdict.
        // The warning names that holder's program through that row.
        //
        // THE WITHHOLDING ITSELF IS WHAT ANSWERS FOR SUCH A MACHINE: a run that could
        // not settle a product, attribute a cached patch file or settle a recorded path
        // offers no superseded patch at all. A file already gone is not kept by printing a
        // sentence about it.
        //
        // A WITHHELD ROW WITH NO UNREAD-FILE MARKER IS REPORTED BY THE SPLIT WHERE ITS
        // FILE HAS GONE. Every row this loop withholds is one. So is every removable path
        // on a run whose machine-wide patch enumeration did not answer, which downgrades
        // them with no unread-file marker set (see ConfirmRemovableAgainstEveryProduct).
        // That condition bears on the patch itself: a holder of it may have gone unseen. A
        // superseded file that read cleanly when the pass above opened it, and had gone by
        // the time the scan looked for it on the disk, is one way such a row reaches the
        // split from this loop.
        var pathUnestablished = census.AnyRecordedPathUnestablished;

        // EVERY CAUSE OF THE HOLD IS AN INSTALLATION'S LISTING OF ITS PATCHES: each program the scan
        // could not settle failed only where the registry's listing of its patches could not be shown
        // to be the whole list (ListingCoversTheWalk), and nothing else held the scan (an unread row,
        // a product or key that did not resolve, a cached patch file with no program, a recorded
        // path). A row held then is one that settling those listings would have left to the checks
        // that follow.
        var heldOnlyOnListings = unsettledEnumerated.Count > 0
            && unsettledEnumerated.All(code => unsettledOnTheListing.Contains(code) && !unsettledOtherwise.Contains(code))
            && unreadableRows == 0 && unresolvedProducts == 0 && unattributedPatchFiles == 0 && !pathUnestablished;
        if (withheldProducts > 0 || unattributedPatchFiles > 0 || pathUnestablished)
            for (var i = 0; i < packages.Count; i++)
            {
                // A row the recovered installations' listings alone held in the judging pass
                // is one this hold would have held as well.
                if (packages[i].WithheldOnlyByRecoveredListing)
                    packages[i] = packages[i] with { WithheldOnlyByRecoveredListing = false };
                if (packages[i].IsRemovable)
                    packages[i] = packages[i] with
                    {
                        IsRemovable = false,
                        RemovableWithheld = true,
                        WithheldOnRecordedPathUnestablished = pathUnestablished,
                        WithheldScanWide = true,
                        WithheldOnlyByPatchListing = heldOnlyOnListings,
                    };
            }

        return new InstallerQueryResult(packages.AsReadOnly(), withheldProducts, patchClaims.AsReadOnly(),
            census, listed, UnlistedProductKeysOf(unlistedEntries, fallback.PackageRecords),
            patchListsReadByInstallation);
        }
        finally
        {
            abandonedLog.WriteClosingEntry();
            unreadPatchFileLog.WriteClosingEntry();
        }
    }

    private static Pairing PairingOf(PatchClaim claim) =>
        new(claim.PatchCode, claim.ProductCode, claim.UserSid, (MsiInstallContext)claim.Context);

    /// <summary>
    /// One installation the product walk listed whose records came back short, and which
    /// of its reads did.
    /// </summary>
    /// <param name="PackageLost">Its own <c>LocalPackage</c> read failed.</param>
    /// <param name="PatchListShort">Its patch enumeration did not run to a clean end.</param>
    /// <param name="PatchCodesListed">
    /// The code of every patch its patch enumeration did return, whether or not the list
    /// ran to its end.
    /// </param>
    /// <param name="LostPatchRecords">
    /// Each patch whose <c>LocalPackage</c> read failed, with the account and context the
    /// patch enumeration listed it in.
    /// </param>
    internal sealed record ShortInstallation(
        string ProductCode,
        string? Sid,
        MsiInstallContext Context,
        bool PackageLost,
        bool PatchListShort,
        IReadOnlyList<string> PatchCodesListed,
        IReadOnlyList<LostPatchRecord> LostPatchRecords);

    /// <summary>
    /// One patch a program's own patch list named whose <c>LocalPackage</c> read failed,
    /// with the account and context the list named it in.
    /// </summary>
    /// <param name="AnsweredNoRecord">
    /// The read's answer was that the installation holds no record of the patch
    /// (ERROR_UNKNOWN_PATCH) every time it was made, and it was made more than once.
    /// </param>
    internal readonly record struct LostPatchRecord(
        string PatchCode, string? Sid, MsiInstallContext Context, bool AnsweredNoRecord);

    /// <summary>
    /// Whether the registration of a patch a program lists has gone: Windows Installer
    /// answered that it holds no record of the patch when asked for its cached file, and
    /// the registry's listing of the patch keys under the account the patch is listed
    /// in, read to its end, holds no key for it.
    ///
    /// WINDOWS INSTALLER FINDS A PATCH'S CACHED FILE THROUGH THAT KEY, so with the key
    /// gone no record names a cached file for the patch, and the failed read lost none.
    /// Windows can leave a program in this state itself, where it removes another
    /// program that shared the patch's registration: the program's own record of the
    /// patch stays, and the registration and the file go.
    ///
    /// BOTH ANSWERS ARE NEEDED, AND THE REGISTRY'S HAS TO BE A LISTING THAT WAS MADE. Any
    /// other failed read of the path may be hiding a record, and so may an account whose
    /// patch keys were not listed to the end, or were not listed at all: each answers no.
    /// A key that is there and names no path answers no too, the registration being
    /// there.
    /// </summary>
    private static bool RegistrationHasGone(LostPatchRecord lost, FallbackRead fallback)
    {
        if (!lost.AnsweredNoRecord) return false;

        var account = UserDataAccount(lost.Sid, lost.Context);
        return account is not null
            && fallback.PatchKeys is not null
            && fallback.PatchKeys.TryGetValue(account, out var keys)
            && !keys.Contains(lost.PatchCode, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Whether everything short about <paramref name="installation"/>'s records is a
    /// patch whose registration has gone (<see cref="RegistrationHasGone"/>), so that no
    /// read of its records lost a claim on a cached file.
    /// </summary>
    private static bool LostNoRecord(ShortInstallation installation, FallbackRead fallback) =>
        !installation.PackageLost
        && !installation.PatchListShort
        && installation.LostPatchRecords.All(lost => RegistrationHasGone(lost, fallback));

    /// <summary>
    /// Whether the registry holds, under the installation's own account subtree, what
    /// each of its failed reads would have returned: a package record for the product
    /// where its <c>LocalPackage</c> read failed; where its patch enumeration came back
    /// short, a <c>Patches</c> key whose listing was established, names every patch the
    /// enumeration did return, names at least one, and is all Windows Installer's own
    /// patch list reads (<see cref="ListingCoversTheWalk"/>); and a package record for each patch
    /// whose <c>LocalPackage</c> read failed, but for a patch whose registration has gone,
    /// which has none to hold (<see cref="RegistrationHasGone"/>).
    ///
    /// WHERE IT DOES, WHAT THE INSTALLATION LOST IS ON RECORD. Windows Installer finds a
    /// cached package through the path recorded for it, and the fallback reads and claims
    /// every such record under every account, so a lost claim whose record is there has
    /// reached the claimed set, and <see cref="WithholdOnRegistryPackageRecords"/> reads
    /// it against every superseded patch. A patch the listing names with no record of its
    /// own has no cached path for Windows either. And the registry's listing is what the
    /// per-product condition reads this product's patch set from where the enumeration's
    /// own reading is short.
    ///
    /// A LISTING STANDS IN FOR A SHORT ENUMERATION ONLY WHERE IT IS ALL WINDOWS INSTALLER'S
    /// OWN PATCH LIST READS (<see cref="ListingCoversTheWalk"/>): for a per-machine
    /// installation, a per-user managed one, and a per-user unmanaged one of the account
    /// this process runs as, where its advertised key lists no patch the listing leaves
    /// out; and for a per-user unmanaged installation of any other account.
    ///
    /// A LISTING THAT LEAVES OUT A PATCH THE ENUMERATION RETURNED IS NOT THE WHOLE
    /// REGISTRATION, and nor is a product key with no <c>Patches</c> key, which says the
    /// installation holds no patch where Windows has just returned one. Nor is an empty
    /// listing: an enumeration comes back short only after rows it could not read, each a
    /// patch the installation holds, so a listing naming none says less than Windows did.
    /// Each answers no.
    ///
    /// WHERE IT DOES NOT, THE LOST CLAIM COULD NAME ANY FILE, and nothing in this scan
    /// says which. A record or a listing under ANOTHER account does not answer for this
    /// one: it may be another installation's. An account <see cref="UserDataAccount"/>
    /// cannot name, and a result with no registry reader, answer no.
    ///
    /// A value that is there and is not a string is a failed fallback read, and with a
    /// short installation that refuses the scan before this is asked, so a record absent
    /// here is absent from the registry.
    /// </summary>
    internal static bool RegistryHoldsWhatWasLost(ShortInstallation installation, FallbackRead fallback)
    {
        var account = UserDataAccount(installation.Sid, installation.Context);
        if (account is null) return false;

        if (installation.PackageLost
            && !HoldsPackageRecord(fallback.PackageRecords, account, isPatch: false, installation.ProductCode))
            return false;

        if (installation.PatchListShort)
        {
            var listed = OwnListing(fallback.PatchListings, account, installation.ProductCode);
            if (!NamesEvery(listed, installation.PatchCodesListed) || listed!.Count == 0
                || !ListingCoversTheWalk(fallback, account, installation.Context, installation.ProductCode, listed))
                return false;
        }

        foreach (var lost in installation.LostPatchRecords)
        {
            // A patch whose registration has gone lost no record for the registry to hold.
            if (RegistrationHasGone(lost, fallback)) continue;

            var patchAccount = UserDataAccount(lost.Sid, lost.Context);
            if (patchAccount is null
                || !HoldsPackageRecord(fallback.PackageRecords, patchAccount, isPatch: true, lost.PatchCode))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Whether <paramref name="installation"/> fails <see cref="RegistryHoldsWhatWasLost"/> on its
    /// patch listing and on nothing else: its patch list came back short, its own package record and
    /// every lost patch record are held by the registry, and the listing of its patches names every
    /// patch the walk returned and is not empty, but does not cover the walk
    /// (<see cref="ListingCoversTheWalk"/>).
    /// </summary>
    internal static bool FailsOnlyOnTheListing(ShortInstallation installation, FallbackRead fallback)
    {
        var account = UserDataAccount(installation.Sid, installation.Context);
        if (account is null || !installation.PatchListShort) return false;

        if (installation.PackageLost
            && !HoldsPackageRecord(fallback.PackageRecords, account, isPatch: false, installation.ProductCode))
            return false;

        var listed = OwnListing(fallback.PatchListings, account, installation.ProductCode);
        if (!NamesEvery(listed, installation.PatchCodesListed) || listed!.Count == 0
            || ListingCoversTheWalk(fallback, account, installation.Context, installation.ProductCode, listed))
            return false;

        foreach (var lost in installation.LostPatchRecords)
        {
            if (RegistrationHasGone(lost, fallback)) continue;

            var patchAccount = UserDataAccount(lost.Sid, lost.Context);
            if (patchAccount is null
                || !HoldsPackageRecord(fallback.PackageRecords, patchAccount, isPatch: true, lost.PatchCode))
                return false;
        }

        return true;
    }

    /// <summary>
    /// Whether <paramref name="records"/> holds a package record for
    /// <paramref name="code"/> under <paramref name="account"/>, of the kind
    /// <paramref name="isPatch"/> names. Every record the fallback keeps names a path, so
    /// one that is there and empty is not among them.
    /// </summary>
    private static bool HoldsPackageRecord(
        IReadOnlyList<RegistryPackageRecord>? records, string account, bool isPatch, string code)
    {
        if (records is null) return false;

        foreach (var record in records)
            if (record.IsPatch == isPatch
                && string.Equals(record.Code, code, StringComparison.OrdinalIgnoreCase)
                && string.Equals(record.Account, account, StringComparison.OrdinalIgnoreCase))
                return true;

        return false;
    }

    /// <summary>
    /// Takes the removable verdict off a row that a registry package record names under
    /// anything other than the patch the row is. A product's own package record naming
    /// the path does it, and so does a patch's package record whose code is none of the
    /// codes the enumeration's claims name for the path, or whose key name yields no
    /// code. The row is downgraded as a claim, with withheld false, which is what
    /// <see cref="MergeClaim"/> does with the same record read through the API.
    ///
    /// IT IS WHAT LETS A REGISTRY RECORD KEEP A FILE. A fallback claim merged into
    /// <paramref name="claimed"/> only adds a path and never displaces the row already
    /// on it (see <see cref="MergeClaim"/>), so without this a record the API failed to
    /// read, or never reached, would leave the row as the API loop left it. Windows
    /// Installer finds a product's cached package and a patch's cached package through
    /// the path recorded for each, and the fallback reads every such record under every
    /// account, so a record naming the file is a claim on it whichever source read it.
    ///
    /// A patch's own records naming its own file, under one account or several, change
    /// nothing, and on a machine whose registrations are sound neither shape occurs.
    /// Every patch claim on the path counts, not only the removable ones, so a second
    /// registration of the same patch whose claim read cleanly still names it.
    ///
    /// AND SUCH A RECORD MARKS A SUPERSEDED OR OBSOLETED ROW FOR THE MISSING-FILES WARNING,
    /// removable or not (<see cref="Hold"/>). The record brings no patch state, so the row
    /// still reads superseded, and without the mark a file a product's package record names
    /// would read as a harmless absence once it had gone.
    /// </summary>
    private static void WithholdOnRegistryPackageRecords(
        Dictionary<string, RegisteredPackage> claimed,
        List<PatchClaim> patchClaims,
        IReadOnlyList<RegistryPackageRecord>? records)
    {
        if (records is null || records.Count == 0) return;

        Dictionary<string, HashSet<string>>? codesByPath = null;
        foreach (var record in records)
        {
            if (!claimed.TryGetValue(record.Path, out var row)
                || !(row.IsRemovable || row.IsSupersededOrObsoleted)) continue;

            if (record.IsPatch && record.Code is not null)
            {
                if (codesByPath is null)
                {
                    codesByPath = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
                    foreach (var claim in patchClaims)
                    {
                        if (!codesByPath.TryGetValue(claim.LocalPackagePath, out var codes))
                            codesByPath[claim.LocalPackagePath] = codes =
                                new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        codes.Add(claim.PatchCode);
                    }
                }

                if (codesByPath.TryGetValue(record.Path, out var named) && named.Contains(record.Code))
                    continue;
            }

            Downgrade(claimed, record.Path, withheld: false);
            claimed[record.Path] = Hold(claimed[record.Path], claimState: 0);
        }
    }

    /// <summary>
    /// The product keys under <c>UserData</c> that no installation in
    /// <paramref name="installations"/> accounts for: each key whose account subtree and code
    /// no listed installation maps to (<see cref="UserDataAccount"/>).
    ///
    /// THE WALKS DO NOT LIST EVERY PROGRAM THE REGISTRY HOLDS. A program installed per user by
    /// SYSTEM has its key under <c>S-1-5-18</c>, with a cached package and a <c>Patches</c>
    /// listing, and neither the product walk nor the keyed walk lists it, whichever elevated
    /// account asks, SYSTEM included, and a keyed read in the account <c>S-1-5-18</c> answers
    /// ERROR_INVALID_PARAMETER. Microsoft documents a second such gap: "The enumeration skips
    /// products that are advertised only (such as products not installed) in the
    /// per-user-unmanaged context when enumerating across all users or a user other than the
    /// current user." A key an uninstall left behind is in this list too, and nothing in the
    /// walks tells the two apart.
    ///
    /// BY ACCOUNT AND CODE, NOT BY CODE. The walks can list a code under one account while a
    /// key under another holds a program of its own, and a comparison of codes would read
    /// that key as accounted for.
    /// </summary>
    internal static IReadOnlyList<RegistryProductEntry> UnlistedEntries(
        IReadOnlyList<RegistryProductEntry>? entries,
        IEnumerable<(string ProductCode, string? Sid, MsiInstallContext Context)> installations)
    {
        if (entries is null || entries.Count == 0) return [];

        var listed = new HashSet<AccountCode>();
        foreach (var (code, sid, context) in installations)
            if (UserDataAccount(sid, context) is { } account)
                listed.Add(new AccountCode(account, code));

        var unlisted = new List<RegistryProductEntry>();
        foreach (var entry in entries)
            if (!listed.Contains(new AccountCode(entry.Account, entry.Code)))
                unlisted.Add(entry);

        return unlisted;
    }

    /// <summary>
    /// <paramref name="unlisted"/> as the declared-product screen is handed it: each key with
    /// the cached-package paths <paramref name="records"/> holds for its own account and code.
    /// Two accounts can hold one code, so a record of another account's key is not its.
    /// </summary>
    internal static IReadOnlyList<UnlistedProductKey> UnlistedProductKeysOf(
        IReadOnlyList<RegistryProductEntry> unlisted,
        IReadOnlyList<RegistryPackageRecord>? records)
    {
        if (unlisted.Count == 0) return [];

        var paths = new Dictionary<AccountCode, List<string>>();
        foreach (var record in records ?? [])
        {
            if (record.IsPatch || record.Code is null || record.Account is null) continue;

            var key = new AccountCode(record.Account, record.Code);
            if (!paths.TryGetValue(key, out var held)) paths[key] = held = [];
            held.Add(record.Path);
        }

        return unlisted
            .Select(entry => new UnlistedProductKey(
                entry.Account, entry.Code, entry.PatchCodes,
                paths.TryGetValue(new AccountCode(entry.Account, entry.Code), out var held) ? held : [],
                entry.HasInstallProperties))
            .ToList();
    }

    /// <summary>
    /// Takes the removable verdict off every row of a patch an unlisted entry's own listing
    /// names, whichever path a claim or a package record gives for the patch, and marks every
    /// superseded or obsoleted row among them for the missing-files warning
    /// (<see cref="Hold"/>).
    ///
    /// THE REGISTRY KEEPS THE FILE AND NOTHING HERE RELEASES ONE. No walk lists such a program,
    /// so no pass in this scan asks it about the patch, and a row it holds is withheld, the
    /// state "this scan could not prove it". The <c>State</c> its listing records is not read:
    /// a registry value can hold a file back and cannot show that a file may go. This pass does
    /// not separate a program from a key an uninstall left behind, so a leftover key keeps what
    /// its listing names.
    ///
    /// The patch's rows are found through a claim and through a package record alike, so a row
    /// either one names for the patch is held, and the listing holds with no record of the
    /// patch's own. Reading both is what holds a row only one of them names.
    ///
    /// A LISTING NOT ESTABLISHED MAY NAME ANY PATCH, and with
    /// <paramref name="registryReadFailed"/> a key that would not read may be an unlisted
    /// program's, whose record nothing else holds. So either withholds every removable row,
    /// scan wide, and marks every superseded or obsoleted row.
    ///
    /// A ROW WHOSE VERDICT A LISTING TOOK IS MARKED
    /// (<see cref="RegisteredPackage.WithheldOnUnlistedKey"/>), and the report counts those rows.
    /// A failed read alone names no key and marks none.
    /// </summary>
    private static void WithholdOnUnlistedEntries(
        Dictionary<string, RegisteredPackage> claimed,
        List<PatchClaim> patchClaims,
        IReadOnlyList<RegistryPackageRecord>? records,
        IReadOnlyList<RegistryProductEntry> unlisted,
        bool registryReadFailed)
    {
        var listingNotEstablished = false;
        var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in unlisted)
        {
            if (entry.PatchCodes is null) listingNotEstablished = true;
            else named.UnionWith(entry.PatchCodes);
        }

        var namedPaths = new HashSet<string>(claimed.Comparer);
        foreach (var claim in patchClaims)
            if (named.Contains(claim.PatchCode)) namedPaths.Add(claim.LocalPackagePath);

        foreach (var record in records ?? [])
            if (record.IsPatch && record.Code is not null && named.Contains(record.Code))
                namedPaths.Add(record.Path);

        if (listingNotEstablished || registryReadFailed)
        {
            // The keys are copied first: the loop sets claimed[path], and on .NET Framework a
            // dictionary written to while it is enumerated throws at the next step.
            foreach (var path in claimed.Keys.ToList())
            {
                var removable = claimed[path].IsRemovable;
                Downgrade(claimed, path, withheld: true, scanWide: true);
                claimed[path] = Hold(claimed[path], claimState: 0);
                if (removable && (listingNotEstablished || namedPaths.Contains(path)))
                    claimed[path] = claimed[path] with { WithheldOnUnlistedKey = true };
            }

            return;
        }

        foreach (var path in namedPaths)
        {
            if (!claimed.TryGetValue(path, out var row)) continue;
            Downgrade(claimed, path, withheld: true);
            claimed[path] = Hold(claimed[path], claimState: 0);
            if (row.IsRemovable) claimed[path] = claimed[path] with { WithheldOnUnlistedKey = true };
        }
    }

    /// <summary>
    /// Which installations of the products the registry names the product enumeration
    /// did not list, asked as a question about named products rather than inferred from
    /// two headcounts.
    ///
    /// THE REGISTRY NAMES THE MACHINE'S PRODUCTS AND SO DOES THE ENUMERATION, so a
    /// code the first holds and the second never returned is not evidence that
    /// something was missed; it is the thing that was missed, identified. Each one
    /// is then put to Windows on its own (<see cref="ResolveProductInstances"/>,
    /// which walks that one code's installations and not the machine's list of products),
    /// and the answer decides which
    /// of three quite different states this is:
    ///
    /// INSTALLED. The enumeration was short and this product is why. It is
    /// recovered into the confirmation pass's ask list, where it answers for the
    /// patches it holds exactly as an enumerated product would. Nothing is withheld
    /// for it, because nothing needed to be: the gap was closed rather than
    /// estimated.
    ///
    /// NOT LISTED. The answer lists no installation. That is a UserData key outliving its
    /// product, the ordinary residue of a failed or partial uninstall, or a program the
    /// walks leave out (<see cref="UnlistedEntries"/>), and nothing here tells the two
    /// apart. Nothing is recovered, and what the key's own listing names is held back
    /// (<see cref="WithholdOnUnlistedEntries"/>). This is where comparing names is worth
    /// the most: a count cannot tell this state from the one above.
    ///
    /// UNASKABLE. The registry names a product and Windows would not say whether it
    /// is installed. Nothing about the enumeration's completeness can be
    /// established, so the caller withholds; see <paramref name="registryCodes"/>
    /// for the one other way this method reports the same not-knowing.
    ///
    /// A CODE THE ENUMERATION DID RETURN IS ASKED TOO, because the registry keeps a
    /// product's entry under each account it is installed in, and the enumeration
    /// can list one installation of a code and not another. Every installation the
    /// answer lists that the enumeration did not is recovered on the same terms as
    /// above. An answer that will not come, or that leaves out an installation the
    /// enumeration listed, is recorded against the code in
    /// <see cref="MissedProducts.UnsettledEnumerated"/> and not counted as unasked:
    /// the enumeration did list the product, so the caller keeps the product's own
    /// installation in every question it asks, and withholds on what is still
    /// unaccounted for under that code.
    /// </summary>
    /// <param name="namedByStoppedLists">
    /// Codes a list whose walk stopped at an entry that did not read names
    /// (<see cref="ProductWalk.NamedByStoppedLists"/>), asked on the same terms as
    /// <paramref name="registryCodes"/>. They share one restart budget, kept apart from the
    /// scan's, whether or not <paramref name="registryCodes"/> holds them too. Null asks none.
    /// </param>
    /// <param name="publishedCodes">
    /// Codes the published lists name (<see cref="ReadPublishedCodes"/>), asked on the same
    /// terms as <paramref name="registryCodes"/>. Those in neither of the other two share one
    /// restart budget, kept apart from the scan's and from the stopped lists'. Null asks none.
    /// </param>
    /// <param name="registryCodes">
    /// Null where no fallback ran, which is not the same as an empty set and must
    /// not read as one: an empty set says the registry holds no product this
    /// enumeration missed, and null says nobody looked. Null asks nothing of its own,
    /// leaving the caller's other signals to speak, because a comparison that did not
    /// happen may not withhold on its own silence; <paramref name="namedByStoppedLists"/> and
    /// <paramref name="publishedCodes"/> are still asked.
    /// </param>
    private MissedProducts LocateProductsTheEnumerationMissed(
        List<(string ProductCode, string? UserSid, MsiInstallContext Context)> products,
        IReadOnlyCollection<string>? registryCodes,
        IReadOnlyCollection<string>? namedByStoppedLists,
        IReadOnlyCollection<string>? publishedCodes,
        WalkRestarts restarts,
        CancellationToken ct)
    {
        var recovered = new List<(string, string?, MsiInstallContext)>();
        var unsettled = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var answered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // A code a stopped list names is asked with a restart budget of its own, whether or not
        // the registry's own hold it too, and so is a code only a published list names, so
        // these asks never spend the one the scan's later keyed reads share. A stopped list can
        // name every program of its context, and each of them has records under UserData.
        var asks = new List<(string Code, WalkRestarts Budget)>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (namedByStoppedLists is { Count: > 0 })
        {
            var stoppedAsks = WalkRestarts.For(ct, WalkPause);
            foreach (var code in namedByStoppedLists)
                if (seen.Add(code)) asks.Add((code, stoppedAsks));
        }
        foreach (var code in registryCodes ?? [])
            if (seen.Add(code)) asks.Add((code, restarts));
        WalkRestarts? publishedAsks = null;
        if (publishedCodes is { Count: > 0 })
        {
            publishedAsks = WalkRestarts.For(ct, WalkPause);
            foreach (var code in publishedCodes)
                if (seen.Add(code)) asks.Add((code, publishedAsks));
        }
        if (asks.Count == 0) return new(recovered, 0, 0, unsettled, 0, answered);

        var enumerated = InstallationsByCode(products);

        // Unbounded: one keyed read per code the registry or a published list names, a
        // set already bounded by the machine's own registry keys, which the fallback and
        // the published-list read have just listed. A cap would fall on the machines with
        // the most to recover.
        var unresolved = 0;
        var recoveredOfEnumerated = 0;
        foreach (var (code, budget) in asks)
        {
            ct.ThrowIfCancellationRequested();

            var resolved = ResolveProductInstances(_msi, code, budget);
            if (!enumerated.TryGetValue(code, out var listed))
            {
                if (resolved.Unaskable) { unresolved++; continue; }
                answered.Add(code);
                foreach (var (sid, context) in resolved.Instances)
                    recovered.Add((code, sid, context));
                continue;
            }

            if (resolved.Unaskable || !HoldsEveryListedInstallation(enumerated, code, resolved.Instances))
            {
                unsettled.Add(code);
                continue;
            }

            answered.Add(code);
            foreach (var (sid, context) in resolved.Instances)
            {
                if (listed.Exists(l => l.Context == context
                        && string.Equals(l.Sid, sid, StringComparison.OrdinalIgnoreCase)))
                    continue;
                recovered.Add((code, sid, context));
                recoveredOfEnumerated++;
            }
        }

        return new(recovered, recoveredOfEnumerated, unresolved, unsettled,
            asks.Count(ask => ReferenceEquals(ask.Budget, publishedAsks)), answered);
    }

    /// <summary>
    /// What <see cref="LocateProductsTheEnumerationMissed"/> established.
    /// </summary>
    /// <param name="Recovered">
    /// Every installation the keyed ask found that the enumeration did not list, each
    /// with the account and context to ask it in, whether or not the enumeration
    /// returned its code elsewhere. The confirmation pass asks each one exactly as it
    /// asks an enumerated installation.
    /// </param>
    /// <param name="RecoveredOfEnumerated">
    /// How many of <paramref name="Recovered"/> are installations of a code the
    /// enumeration did return, under an account or context it did not list them in.
    /// </param>
    /// <param name="Unresolved">
    /// Codes the enumeration never returned that Windows would not say were installed
    /// or not. A count and not a list: there is nothing to be done with the identity of
    /// a product Windows will not answer about, and the count is what the withholding
    /// needs.
    /// </param>
    /// <param name="PublishedCodesAsked">
    /// Codes asked because a published list named them and neither the registry's own nor a
    /// stopped list did (<see cref="ReadPublishedCodes"/>).
    /// </param>
    /// <param name="UnsettledEnumerated">
    /// Codes the enumeration returned whose own keyed answer would not come, or left out
    /// an installation the enumeration listed, so which installations of them exist is
    /// not established.
    /// </param>
    /// <param name="Answered">
    /// Every code asked whose keyed answer settled which installations of it exist: asked,
    /// not refused, and for a code the enumeration returned, holding every installation it
    /// listed. A code asked about nowhere is not in it.
    /// </param>
    private readonly record struct MissedProducts(
        List<(string ProductCode, string? Sid, MsiInstallContext Context)> Recovered,
        int RecoveredOfEnumerated,
        int Unresolved,
        HashSet<string> UnsettledEnumerated,
        int PublishedCodesAsked,
        HashSet<string> Answered);

    /// <summary>
    /// Re-establishes every removable verdict by ASKING each enumerated product
    /// about the patch, instead of inferring it from each product's patch list
    /// having come back whole.
    ///
    /// A PATCH LIST THAT ENDS EARLY IS ONE THING IT CLOSES. A cached patch is
    /// claimed once and shared by every product holding it, and the merge is
    /// downgrade-only, so a patch that is Superseded under one product and
    /// Applied under another stays non-removable ONLY IF the Applied row reaches
    /// the merge. That row reaches it through the second product's patch
    /// enumeration, and an enumeration that returns ERROR_NO_MORE_ITEMS early is
    /// indistinguishable from one that finished: <see cref="EnumeratePatches"/>
    /// treats it as a clean end at any index, so nothing is marked incomplete,
    /// no product is counted unreadable, and nothing the truncation leaves behind
    /// fires the scan-wide withholding.
    ///
    /// NOTHING ELSE CATCHES IT, which is why this exists rather than a counter.
    /// The registry fallback recovers lost PATHS and never lost VERDICTS, and its
    /// unclaimed-patch signal counts only paths it was FIRST to claim, which this
    /// path is not: the first product already claimed it, removable. The product
    /// headcount is untouched because the second product WAS enumerated and only
    /// its patch list was short. And the check made before a Move or Delete cannot
    /// see it either: it re-runs this same enumeration.
    ///
    /// THE QUESTION IS KEYED, WHICH IS THE WHOLE POINT. <c>MsiGetPatchInfoEx</c>
    /// takes a patch and a product and walks no list, so a product that holds the
    /// patch answers whether or not its enumeration would have named it. Asking
    /// every enumerated product means the answer does not depend on any
    /// enumeration having been complete, and asking each of them, the ones whose
    /// patch rows the product loop has already read included, means it does not
    /// depend on which path any record names either.
    ///
    /// WHAT IT COSTS, stated because it is the one thing here that scales with
    /// the machine rather than with the fault: enumerated products multiplied by
    /// removable candidates. Most pairings are settled by a single property read
    /// returning ERROR_UNKNOWN_PATCH. A machine with nothing removable pays for
    /// the machine-wide enumeration and the per-product condition and nothing
    /// else, both of which it needs: the condition's second consumer is the
    /// missing-file split, and a machine with nothing to offer is exactly the
    /// machine where that is the only consumer there is.
    ///
    /// The two outcomes use the two meanings the row already has, so this adds no
    /// vocabulary. A product that holds the patch and still needs it makes the row
    /// plainly non-removable, exactly as the merge's own downgrade does. A read
    /// that could not answer makes it non-removable AND withheld, which is the
    /// existing "this scan could not prove it" state, counted and surfaced as such.
    ///
    /// IT IS THE CONDITION THE SUPERSEDED OFFER RESTS ON. A superseded patch is
    /// offered only where this pass has asked every product it knows of and none of
    /// them still holds it, and no program the patch file names that does not hold the
    /// patch keeps the file (<see cref="LackingProgramKeep"/>). Emptiness here is a
    /// machine with nothing removable, never a mechanism that is not needed.
    ///
    /// AND AN EMPTY WORK LIST DOES NOT RETURN AT THE TOP, which is a separate
    /// statement and the one most likely to be undone by somebody restoring an
    /// obvious saving. The per-product condition this method hosts is read by the
    /// offer AND by the missing-file split, and on a machine with nothing to offer
    /// the split is its only reader. A return before it leaves every patch row at
    /// the type's default, which the split reports, and a missing obsoleted
    /// registration is then named or not according to whether an unrelated program
    /// happens to hold an offer-eligible patch that day.
    /// </summary>
    /// <param name="recovered">
    /// Installations the enumeration never listed that the registry comparison then
    /// found installed (<see cref="LocateProductsTheEnumerationMissed"/>), of products
    /// it never returned and of products it returned under another account. They are
    /// asked exactly as enumerated installations are, which is the point: an
    /// installation recovered by name can answer for the patches it holds.
    /// </param>
    /// <param name="reach">
    /// What the registry established about which cached files each product's own
    /// patches record. Read for the recovered products alone, and only to narrow the
    /// paths each is judged against; its default narrows nothing. See
    /// <see cref="EstablishedPatchReach"/>.
    /// </param>
    /// <remarks>
    /// INTERNAL RATHER THAN PRIVATE SO ITS TESTS CAN REACH IT, which is the same
    /// reason <see cref="IsRemovablePatch"/> and <see cref="MergeClaim"/> are. The
    /// patch truncation tests call it directly with a claimed set and its patch
    /// claims, so their assertions turn on this pass rather than on the enumeration
    /// that builds its inputs in production.
    ///
    /// Nothing re-grants a removable verdict this pass takes away, and nothing may:
    /// every path a verdict travels after the API loop is downgrade-only.
    /// </remarks>
    internal void ConfirmRemovableAgainstEveryProduct(
        Dictionary<string, RegisteredPackage> claimed,
        List<PatchClaim> patchClaims,
        List<(string ProductCode, string? UserSid, MsiInstallContext Context)> products,
        List<(string ProductCode, string? Sid, MsiInstallContext Context)> recovered,
        EstablishedPatchReach reach,
        IReadOnlyDictionary<string, ProductPatchSet>? registryPatchSets,
        IReadOnlyDictionary<string, ProductPatchSet> apiPatchSets,
        CancellationToken ct,
        PerItemFailureLog? unreadPatchFileLog = null,
        WalkRestarts? restarts = null,
        Func<string, string, string?, MsiInstallContext, bool>? judgedByTheProductLoop = null,
        PatchListsOneAtATime? patchListsOneAtATime = null,
        Action<int>? stoppedPatchLists = null,
        IReadOnlyDictionary<string, ProductPatchSet>? apiPatchSetsButForRecoveredListings = null)
    {
        // Null from a test that calls this pass directly; the scan hands in its own.
        restarts ??= WalkRestarts.For(ct, WalkPause);

        // THE STATE AND UNINSTALLABLE READS MADE ABOUT EACH PAIRING PAUSE ON A BUDGET OF THEIR
        // OWN, so a read that fails once is read again whatever pauses the rest of the scan
        // has spent. The patch holder walk and the product-name reads below take the scan's
        // budget. Spent there, a read that failed once would stand as the answer and the
        // file would be held.
        var pairingReads = WalkRestarts.For(ct, WalkPause);

        // One answer per product code for the whole pass, so a code several patch files
        // declare is walked once.
        var instancesByCode = new Dictionary<string, (IReadOnlyList<(string? Sid, MsiInstallContext Context)> Instances, bool Unaskable)>(
            StringComparer.OrdinalIgnoreCase);

        // EVERY patch code naming a still-removable path, not one per path. The
        // merged row carries no patch code, so the codes come from the claims,
        // and a path can legitimately be named by more than one of them: the
        // claims are collected per claim precisely because several products claim
        // one file, and a corrupt LocalPackage can aim a patch row at a file that
        // is not that patch's at all. Keeping one code per path would confirm one
        // of them and clear the file on its answer.
        var toConfirm = new HashSet<(string Path, string PatchCode)>();
        foreach (var claim in patchClaims)
            if (claimed.TryGetValue(claim.LocalPackagePath, out var row) && row.IsRemovable)
                toConfirm.Add((claim.LocalPackagePath, claim.PatchCode));

        // THE RETURN FOR AN EMPTY WORK LIST IS BELOW THE PER-PRODUCT PASS, NOT HERE.
        // Everything from here to that pass is what the pass needs; everything after
        // it is the per-pairing work, which an empty list really does make pointless.
        //
        // The pass has two consumers and only one of them is the offer. The other is
        // the missing-files split, which reads the verdict for rows whose file has
        // gone, and those two sets are disjoint: a missing file is never offered. So a
        // machine with nothing to offer is precisely a machine where the split is the
        // only reader, and a return here would leave every row at the type's default
        // of Unestablished, which the split reports. Whether a user is warned about a
        // missing file would then turn on whether some UNRELATED program on the
        // machine held an offer-eligible superseded patch that day. The class that
        // moves is an obsoleted patch whose Uninstallable reads a positive zero.
        //
        // ON SUCH A MACHINE THE PASS COSTS LITTLE. The expensive half of this method
        // is the per-pairing property reads and the patch-file reads, and neither
        // happens on such a machine: the pairing loop is below the return, and the
        // pass reads a patch file only for a row that is still removable, of which
        // there are none. The two patch-set maps are built before this method is
        // called at all.
        // What is left is the machine-wide enumeration below, which reads no file and
        // which every machine that offers anything already pays for on every scan.

        // ROUTE A. Every (patch, product) pairing the API will name when asked
        // about no product in particular, which is the only way to hear about a
        // product the product enumeration never returned. Null where it did not run to a clean
        // end and walking the lists one at a time does not account for every list
        // (WalkEachPatchList), or where a patch it listed with no program is not answered
        // for by every installation (below), and that withholds rather than reading as nothing
        // to report: the API returns no rows both where it refuses and where it
        // finds nothing, and the null is what tells the two apart.
        var holders = EnumeratePatchHoldersAcrossAllProducts(_msi, restarts, ct, patchListsOneAtATime,
            out var stoppedLists);
        stoppedPatchLists?.Invoke(stoppedLists);

        // ONE STATE READ PER PAIRING, SHARED BY BOTH PASSES BELOW. The judging pass asks
        // every listed installation about the codes naming each still-removable path, and
        // the per-pairing pass asks the same installations about the same codes, so the
        // answer is kept rather than read twice. Per call, like the cache below it.
        var stateReads = new Dictionary<Pairing, PropertyRead>();
        PropertyRead StateOf(string patchCode, string productCode, string? sid, MsiInstallContext context)
        {
            var key = new Pairing(patchCode, productCode, sid, context);
            if (stateReads.TryGetValue(key, out var read)) return read;

            // An installation the machine-wide patch enumeration lists as holding the patch
            // answering that it holds no record of it contradicts that list, so for a listed
            // holder that answer is read again (PropertyRead.StandsWhereListedAsHeld).
            List<(string ProductCode, string? Sid, MsiInstallContext Context)>? named = null;
            holders?.Named.TryGetValue(patchCode, out named);
            return stateReads[key] = GetPatchProperty(_msi, patchCode, productCode, sid, context,
                MsiInstallProperty.State, pairingReads,
                IsListedHolder(named, productCode, sid, context)
                    ? PropertyRead.StandsWhereListedAsHeld
                    : PropertyRead.StandsInTheScan);
        }

        // A PATCH THE MACHINE-WIDE LIST NAMES WITH NO PROGRAM IS HELD BY SOME PROGRAM NOBODY
        // NAMED, and that program's patch set may lack it, which would let the set call a
        // superseded patch it also holds not removable. So the map stands only where every
        // installation listed, by a walk or as a holder of another patch, either holds no
        // record of that patch or had the pairing judged into its patch set when its own
        // patches were read. Anything else gives up the map, as a list
        // that did not run to its end does.
        if (holders is { Unnamed.Count: > 0 })
        {
            var settled = true;
            foreach (var code in holders.Unnamed)
            {
                foreach (var (productCode, sid, context) in products.Concat(recovered)
                             .Concat(holders.Named.Values.SelectMany(named => named)).Distinct())
                {
                    ct.ThrowIfCancellationRequested();
                    if (judgedByTheProductLoop?.Invoke(code, productCode, sid, context) == true) continue;
                    if (StateOf(code, productCode, sid, context).PatchNotHeld) continue;
                    settled = false;
                    break;
                }

                if (!settled) break;
            }

            if (!settled) holders = null;
        }

        // THE PROGRAMS EACH FILE'S TEMPLATE NAMES THAT DO NOT HOLD ITS PATCH, noted as the
        // per-pairing pass asks them, one entry each time one is asked.
        var programsLacking = new Dictionary<string, List<(string ProductCode, string? Sid, MsiInstallContext Context)>>(
            StringComparer.OrdinalIgnoreCase);

        // ONE WAY OF ASKING, SHARED BY THE PER-PAIRING PASS AND BY THE PASS OVER ROWS NO
        // OTHER PASS ASKS ABOUT. Every installation the enumeration returned, every one the
        // recovery by name found, every holder route A names for the code, and any
        // installation passed in, is asked whether it holds the patch. The answer is
        // whether any of them did not answer, and the installations that hold the patch and
        // have not shown it removable. The asking stops at the first that did not answer.
        //
        // AN INSTALLATION THAT DID NOT ANSWER SETTLES IT, WHATEVER ANY OTHER INSTALLATION
        // SAYS: the per-pairing pass withholds the path, and the pass over rows no other
        // asks about marks the row. A claim does not settle it: the reads go on past one,
        // and a claim counts only where every installation asked has answered. Which
        // installation is asked first then decides nothing.
        //
        // Do not let a claim end the reads. The missing-files split reads a row kept on a
        // claim as one whose verdict this pass established, which holds only where every
        // installation holding the patch answered.
        //
        // AND IT NOTES, FOR THE PASS AT THE END, each program the file's own Template names
        // (namedByTheFile) that does not hold the patch, and the account of each
        // installation that does (KeepForProgramsLackingThePatch).
        (bool Unanswered, List<HeldByAsking>? Holds) AskEveryInstallation(
            string path,
            string patchCode,
            IReadOnlyList<(string ProductCode, string? Sid, MsiInstallContext Context)> alsoAsk,
            HashSet<string>? namedByTheFile = null)
        {
            var toAsk = new List<(string ProductCode, string? Sid, MsiInstallContext Context)>(products);
            toAsk.AddRange(recovered);
            // A patch the machine-wide list returned with no program has a holder nobody can
            // name, so no asking settles it (PatchHolderMap.Unnamed).
            if (holders!.Unnamed.Contains(patchCode)) return (true, null);
            holders.Named.TryGetValue(patchCode, out var named);
            if (named is not null) toAsk.AddRange(named);
            toAsk.AddRange(alsoAsk);

            List<HeldByAsking>? holds = null;
            foreach (var (productCode, userSid, context) in toAsk)
            {
                ct.ThrowIfCancellationRequested();

                // State first and alone where it settles the pairing. A product
                // that does not hold this patch answers ERROR_UNKNOWN_PATCH to
                // the sizing call, so the overwhelming majority of pairings cost
                // one property read and the second is never made.
                var state = StateOf(patchCode, productCode, userSid, context);

                // ONLY AN INSTALLATION ANSWERING THAT IT HOLDS NO RECORD OF THE PATCH IS
                // SKIPPED, AND NOT ONE THE MACHINE-WIDE PATCH ENUMERATION HAS LISTED AS
                // HOLDING IT. From any other installation that answer is a positive one
                // that it does not hold the patch, so as a holder it says nothing about
                // the verdict either way. From a listed holder it contradicts the listing, which
                // named the same product, account and context this read is put in, so
                // it is read again (StateOf), and an answer that still says so counts with
                // every other read that did not answer.
                //
                // AN ANSWER THAT THE PRODUCT IS NOT INSTALLED IS NEVER SKIPPED. Every
                // installation on this list was listed earlier in this scan, by the
                // product enumeration, the recovery by name, the machine-wide patch
                // enumeration or the resolve of a declared target, so that answer
                // contradicts what the scan established, and it counts with them too.
                //
                // A PROGRAM THE FILE'S TEMPLATE NAMES IS SKIPPED AS A HOLDER AND NOTED FOR
                // ANOTHER QUESTION. It does not hold the patch, so it brings no claim and
                // no unread answer. The patch can still be applied to it later, by an
                // installation that can open this file, so the pass at the end asks
                // whether the patch would apply (KeepForProgramsLackingThePatch). The test
                // is on the program's code and not on which list brought it here: the
                // walk's installations come first on the list, and one of them can be a
                // program the Template names.
                if (state.PatchNotHeld && !IsListedHolder(named, productCode, userSid, context))
                {
                    if (namedByTheFile is not null && namedByTheFile.Contains(productCode))
                    {
                        if (!programsLacking.TryGetValue(path, out var lackingIt))
                            programsLacking[path] = lackingIt = [];
                        lackingIt.Add((productCode, userSid, context));
                    }

                    continue;
                }

                if (state.Unreadable) return (true, holds);

                // This installation holds the patch, so the patch is registered under its
                // account, whether or not a claim of its own reached the merge.
                AccountsRegistering(path).Add(UserDataAccount(userSid, context));

                // NOTHING HERE IS SKIPPED. The State read has just answered, and not
                // that this installation holds no record of the patch, so it holds
                // one, and an answer now that it does not, or that its product is not
                // installed, contradicts the one before it. Both are unreadable as
                // well.
                var uninstallable = GetPatchProperty(_msi, patchCode, productCode, userSid, context,
                    MsiInstallProperty.Uninstallable, pairingReads, PropertyRead.StandsWhereListedAsHeld);

                // An empty answer the verdict turns on did not answer either, and counts
                // with the reads that failed rather than as a claim
                // (LeavesVerdictUnestablished), unless the patch's own record holds no
                // Uninstallable value (OwnRecordHoldsNoUninstallable), which is a patch
                // Windows Installer will not uninstall. An installation where the patch is
                // applied or obsoleted claims it below, whatever its Uninstallable says.
                var ownRecordHoldsNone = OwnRecordHoldsNoUninstallable(_registry, state, uninstallable,
                    productCode, context, patchCode, userSid, context, ct);
                if (uninstallable.Unreadable
                    || (LeavesVerdictUnestablished(state.Value, uninstallable.Value) && !ownRecordHoldsNone))
                    return (true, holds);

                // This product holds the patch and has not shown it removable, which is
                // the claim the truncated enumeration would have contributed. Same
                // verdict, reached by asking.
                if (!IsRemovablePatch(state.Value, uninstallable.Value) && !ownRecordHoldsNone)
                {
                    int.TryParse(state.Value, out var heldState);
                    (holds ??= []).Add(new HeldByAsking(heldState, patchCode, productCode, userSid, context));
                }
            }

            return (false, holds);
        }

        // The same question under every code naming one path, for a path whose own file
        // cannot say which installations to ask about. Every code is asked before anything
        // is decided, so which code the work list reaches first decides nothing. Codes are
        // taken in one fixed order.
        (bool Unanswered, List<HeldByAsking>? Holds) AskAboutEveryCode(string path, IEnumerable<string> codes)
        {
            List<HeldByAsking>? holds = null;
            foreach (var code in codes.OrderBy(c => c, StringComparer.OrdinalIgnoreCase))
            {
                var (unanswered, found) = AskEveryInstallation(path, code, []);
                if (found is not null) (holds ??= []).AddRange(found);
                if (unanswered) return (true, holds);
            }

            return (false, holds);
        }

        // What the installations that hold the patch say to the missing-files warning
        // (Hold), the product's name read for one whose reading is stronger than the row's.
        //
        // ONLY AN INSTALLATION WHOSE OWN CLAIM NEVER REACHED THE MERGE. One whose claim did is
        // on a row already, this one or the row its recorded path lands on, and that row
        // carries its reading: carried here as well, one file would be counted twice.
        var enumeratedClaims = new HashSet<Pairing>(patchClaims.Select(PairingOf));
        RegisteredPackage HoldEach(RegisteredPackage row, List<HeldByAsking> holds)
        {
            foreach (var held in holds)
            {
                if (enumeratedClaims.Contains(new Pairing(held.PatchCode, held.ProductCode, held.Sid, held.Context)))
                    continue;

                var name = ReadingRank(held.State) > ReadingRank(row.PatchState)
                    ? GetProductProperty(held.ProductCode, held.Sid, held.Context, MsiInstallProperty.ProductName, restarts).Value
                    : null;
                row = Hold(row, held.State, held.ProductCode, name);
            }

            return row;
        }

        // ROUTE B, READ ONCE PER PATH AND SHARED BY BOTH PASSES BELOW. The file names
        // the products it may be applied to, so it answers about a product no
        // enumeration returned, one route A cannot see among them.
        //
        // MEMOISED BECAUSE THE READS ARE THE EXPENSIVE PART AND THE ANSWER CANNOT
        // CHANGE WITHIN ONE SCAN. A path named by two patch codes would otherwise be
        // read once per pairing, and both passes want the same answer.
        // The cache is per call and dies with it, so nothing is carried between
        // scans and no staleness is possible.
        //
        // THE RESOLVE HAPPENS HERE AND NOT AT EITHER CONSUMER, because a declared
        // target is a product code and nothing more, and the two things a caller
        // needs to know about it are decided by the same call: whether it is
        // installed at all, and, if it is, which account and context to ask in. A
        // code the file names that no walk lists an installation of contributes nothing
        // here and is not a failure, what the registry holds for it being read apart
        // (WithholdOnUnlistedEntries); a code that could not be asked about withholds.
        //
        // AND EVERY ANSWER IS HELD AGAINST THE INSTALLATIONS THIS RUN LISTED. A declared
        // target answered "not installed", or answered with a list short of an
        // installation the product walk or the recovery by name established, withholds
        // as a code that could not be asked about does
        // (HoldsEveryListedInstallation).
        var listed = InstallationsByCode(products.Concat(recovered));

        // THE WALKS THAT RESOLVE A DECLARED TARGET PAUSE ON A BUDGET OF THEIR OWN, so a walk
        // that stops is walked again after its pause whatever pauses the rest of the scan
        // has used. The targets share that budget's limit, and past it a walk is walked
        // again at once. A target whose walk never ends makes the file unaskable.
        var declaredWalks = WalkRestarts.For(ct, WalkPause);
        var declaredByPath = new Dictionary<string, DeclaredTargets>(StringComparer.OrdinalIgnoreCase);
        DeclaredTargets DeclaredTargetsFor(string patchPath)
        {
            if (declaredByPath.TryGetValue(patchPath, out var already)) return already;

            var declared = TargetsDeclaredByPatchFile(patchPath, out var unreadable, unreadPatchFileLog);
            var installed = new List<(string ProductCode, string? Sid, MsiInstallContext Context)>();
            var unaskable = false;
            foreach (var target in declared)
            {
                // EVERY TARGET IS RESOLVED EVEN ONCE ONE HAS FAILED. Stopping at the
                // first failure gives the same outcome for the path, that path being
                // withheld on the flag below, and reading the rest is what makes one
                // cached answer serve both consumers rather than depending on which
                // of them asked first.
                if (!instancesByCode.TryGetValue(target, out var resolved))
                    instancesByCode[target] = resolved = ResolveProductInstances(_msi, target, declaredWalks);
                if (resolved.Unaskable || !HoldsEveryListedInstallation(listed, target, resolved.Instances))
                {
                    unaskable = true;
                    continue;
                }

                foreach (var (sid, context) in resolved.Instances)
                    installed.Add((target, sid, context));
            }

            return declaredByPath[patchPath] = new DeclaredTargets(installed, unreadable, unaskable);
        }

        // THE ACCOUNTS WHOSE RECORDS REGISTER EACH CACHED FILE. A claim's account and
        // context are the ones its patch is registered in, and the registration that
        // records the cached file is under that account's UserData key
        // (UserDataAccount). An installation found holding the patch by asking adds its
        // own account as it answers (AskEveryInstallation). Null in a set is a
        // registration whose key cannot be named.
        var registeredUnder = new Dictionary<string, HashSet<string?>>(StringComparer.OrdinalIgnoreCase);
        HashSet<string?> AccountsRegistering(string path)
        {
            if (!registeredUnder.TryGetValue(path, out var accounts))
                registeredUnder[path] = accounts = new HashSet<string?>(StringComparer.OrdinalIgnoreCase);
            return accounts;
        }

        foreach (var claim in patchClaims)
            AccountsRegistering(claim.LocalPackagePath)
                .Add(UserDataAccount(claim.UserSid, (MsiInstallContext)claim.Context));

        // WHETHER A PROGRAM THAT DOES NOT HOLD A PATCH KEEPS THE PATCH'S CACHED FILE, for a
        // program the file's own Template names. A superseded patch can still be applied
        // to such a program. Where the program's records and a registration of the file
        // are under one UserData key, the installation that applies it opens the cached
        // file that registration names, and with the file gone it can fail, or finish
        // with custom actions that never ran.
        //
        // ONE ANSWER LETS THE FILE GO: Windows Installer, asked with the file itself in
        // the program's own account and context, answers that the patch cannot be applied
        // to that program (order -1 with ERROR_PATCH_TARGET_NOT_FOUND), which is the error
        // an installation handed such a patch ends with before it runs any action. Every
        // other answer keeps the file, each under its own name (LackingProgramKeep).
        //
        // TWO PROGRAMS KEEP NOTHING AND ARE NOT ASKED. One installed per user by the
        // local system: only the local system patches it, an installation the local
        // system runs carries on where the registered file is missing, and Microsoft's
        // page for the call says it does not take that SID. And one whose records are
        // under a different key from every registration of the file, where the patch is
        // not registered and applying it does not open this file.
        //
        // IT DECIDES LAST AND ONCE FOR EACH FILE, after every code naming the file has
        // been put to every installation: a file an installation did not answer for, or
        // one a program holds as needed, is kept on that and carries no mark from here,
        // and every account found registering the file is known before a program is
        // placed beside them. So neither the order of the codes nor the order of the
        // installations decides which reason a file is kept under.
        //
        // AN ANSWER WINDOWS GAVE KEEPS THE FILE ON A FINDING, as a claim does, and an
        // answer that was not had keeps it as every read that established nothing does.
        void KeepForProgramsLackingThePatch()
        {
            // The calls keep a budget of pauses of their own, and the State reads made
            // before them keep another, so a program that never answers one takes no
            // pause from the other or from the scan's other reads. Once every attempt at a
            // program's call or State read has been made and none has answered, each later
            // file makes that one once.
            var sequenceRestarts = WalkRestarts.For(ct, WalkPause);
            var stateRestarts = WalkRestarts.For(ct, WalkPause);
            var answers = new Dictionary<FileAndInstallation, LackingProgramKeep>();

            foreach (var (path, programs) in programsLacking)
            {
                ct.ThrowIfCancellationRequested();
                if (!claimed.TryGetValue(path, out var row) || !row.IsRemovable) continue;

                var lacking = LackingProgramKeep.None;
                foreach (var (productCode, sid, context) in programs)
                {
                    // No later answer is stronger than that the patch would apply.
                    if (lacking == LackingProgramKeep.WouldApply) break;

                    var key = new FileAndInstallation(path, productCode, sid, context);
                    if (!answers.TryGetValue(key, out var answer))
                        answers[key] = answer = Ask(path, productCode, sid, context);
                    lacking = LackingProgramKeeps.Stronger(lacking, answer);
                }

                if (lacking == LackingProgramKeep.None) continue;

                Downgrade(claimed, path, withheld: lacking == LackingProgramKeep.AnswerNotHad);
                claimed[path] = claimed[path] with { KeptForLackingProgram = lacking };
            }

            LackingProgramKeep Ask(string path, string productCode, string? sid, MsiInstallContext context)
            {
                if (context is MsiInstallContext.UserManaged or MsiInstallContext.UserUnmanaged
                    && string.Equals(sid, LocalSystemAccount, StringComparison.OrdinalIgnoreCase))
                    return LackingProgramKeep.None;

                // A program or a registration whose key cannot be named is one this
                // cannot place beside the other, so the file is kept.
                var account = UserDataAccount(sid, context);
                var registrations = AccountsRegistering(path);
                if (account is null || registrations.Count == 0 || registrations.Contains(null))
                    return LackingProgramKeep.AnswerNotHad;

                if (!registrations.Contains(account)) return LackingProgramKeep.None;

                // Installed, and not advertised alone: the product enumeration lists
                // both, and the question below is about a program that is installed.
                var productState = GetProductProperty(productCode, sid, context, MsiInstallProperty.State, stateRestarts);
                if (productState.Unreadable || productState.Value != MsiInstallProperty.ProductStateInstalled)
                    return LackingProgramKeep.AnswerNotHad;

                // A call that fails is made again as a property read is, and an answer
                // read after a failure is taken only where the next agrees with it.
                var sequence = sequenceRestarts.KeyedRead(
                    () => $"patch sequence|{InstallationKey(productCode, sid, context)}",
                    () =>
                    {
                        var error = _msi.DeterminePatchSequence(
                            productCode, sid, context, path, out var order, out var status);
                        return (Error: error, Order: order, Status: status);
                    },
                    stands: read => read.Error == MsiError.Success,
                    standsAgain: read => read.Error == MsiError.Success,
                    agrees: (a, b) => a == b);

                // THREE ANSWERS ARE READ AS ANSWERS, each a call that succeeded and wrote
                // a status of its own for the patch: it cannot be applied to the program,
                // it would be applied, and it would not be applied with nothing wrong,
                // which is how a patch the program already holds something over reads.
                // Any other status, and one the call did not write, is no answer.
                if (sequence.Error != MsiError.Success) return LackingProgramKeep.AnswerNotHad;
                if (sequence.Order == Msi.NotInSequence)
                    return sequence.Status switch
                    {
                        MsiError.PatchTargetNotFound => LackingProgramKeep.None,
                        MsiError.Success => LackingProgramKeep.SupersededThere,
                        _ => LackingProgramKeep.AnswerNotHad,
                    };

                return sequence.Status == MsiError.Success
                    ? LackingProgramKeep.WouldApply
                    : LackingProgramKeep.AnswerNotHad;
            }
        }

        // THE PER-PRODUCT CONDITION, RUN BEFORE THE PER-PAIRING WORK BELOW because
        // it can settle a path outright and the pairing reads are the expensive
        // half. It asks a different question from everything else in this method:
        // the rest confirms that no product claims this patch as still needed, and
        // this asks whether anything on a product sharing the patch could be
        // uninstalled and reach for its file.
        JudgeAndWithholdAgainstEveryProductPatchSet(
            claimed, patchClaims, holders, products, recovered, reach, registryPatchSets, apiPatchSets,
            DeclaredTargetsFor, (patchCode, productCode, sid, context) =>
                !StateOf(patchCode, productCode, sid, context).PatchNotHeld,
            ct, apiPatchSetsButForRecoveredListings);

        // THE ROWS THE PER-PAIRING PASS NEVER ASKS ABOUT, ASKED FOR THE MISSING-FILES
        // WARNING'S SAKE. A superseded patch that is not removable, or an obsoleted one, is
        // on no work list, so an installation holding it applied whose own claim never
        // reached the merge is heard nowhere else, and the warning would read the file's
        // absence as harmless. So every row the warning would exempt
        // (MissingFilesReport.AbsenceShownHarmless) is put to the same installations under
        // every code naming it. An installation that holds the patch carries its reading
        // onto the row where that reading is the stronger (Hold), and one that did not
        // answer marks the row, so the warning reports it. The judging pass above has
        // already put every installation answering for such a row into its product set.
        //
        // IT ASKS WITHOUT KNOWING WHETHER THE FILE IS THERE. Existence is stamped later,
        // against the filesystem the scan walks, and a second reading of it here could
        // disagree with that stamp: one that read "present" for a file the stamp calls
        // gone would leave that row unasked, and nothing would say so. Every row the
        // warning could exempt is asked instead, which is a superset of the ones whose
        // file has gone. What it costs is those rows, times their codes, times the
        // installations asked, one State read each, shared with the passes around it.
        //
        // Only where route A answered: where it did not, every patch row's verdict is
        // Unestablished and none of them is exempt.
        if (holders is not null)
        {
            var codesByRow = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var claim in patchClaims)
            {
                if (!claimed.TryGetValue(claim.LocalPackagePath, out var row)
                    || row.IsRemovable || !MissingFilesReport.AbsenceShownHarmless(row)) continue;
                if (!codesByRow.TryGetValue(claim.LocalPackagePath, out var codes))
                    codesByRow[claim.LocalPackagePath] = codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                codes.Add(claim.PatchCode);
            }

            foreach (var (path, codes) in codesByRow)
            {
                ct.ThrowIfCancellationRequested();

                // A row of a patch whose holders are not all named is left as a missing map
                // leaves every row: with no other hold to rule out.
                if (!holders.NamesEveryHolderOf(codes)) continue;

                List<HeldByAsking>? holds = null;
                var unanswered = false;
                foreach (var code in codes.OrderBy(c => c, StringComparer.OrdinalIgnoreCase))
                {
                    var (noAnswer, found) = AskEveryInstallation(path, code, []);
                    if (found is not null) (holds ??= []).AddRange(found);
                    if (noAnswer)
                    {
                        unanswered = true;
                        break;
                    }
                }

                if (unanswered) claimed[path] = claimed[path] with { OtherHoldNotRuledOut = true };
                else if (holds is not null) claimed[path] = HoldEach(claimed[path], holds);
            }
        }

        // An empty work list settles it. Everything below is per-pairing and there are
        // no pairings to ask about.
        if (toConfirm.Count == 0) return;

        // The codes naming each path on the work list, for a path whose own file cannot
        // say which installations to ask about and so is asked about under all of them.
        var codesByPath = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var (path, code) in toConfirm)
        {
            if (!codesByPath.TryGetValue(path, out var codes)) codesByPath[path] = codes = [];
            codes.Add(code);
        }

        foreach (var (path, patchCode) in toConfirm)
        {
            ct.ThrowIfCancellationRequested();

            // A path another code has already settled needs no second pass: the
            // verdict is gone and cannot come back, downgrades being one-way.
            if (!claimed.TryGetValue(path, out var current) || !current.IsRemovable) continue;

            if (holders is null || !holders.NamesEveryHolderOf(codesByPath[path]))
            {
                Downgrade(claimed, path, withheld: true, scanWide: holders is null);
                continue;
            }

            // The products to put the question to: the ones the enumeration returned,
            // the ones the registry named and the enumeration did not, plus any route A
            // named for this patch, plus any the patch file itself says it targets
            // (AskEveryInstallation). They overlap heavily on a healthy machine and are
            // unioned rather than chosen between, because each sees something the others
            // cannot and every one of them can only add a product to ask.
            //
            // EVERY INSTALLATION ON THE LIST IS ASKED, THE ONES WHOSE PATCH ROWS THE
            // PRODUCT LOOP HAS ALREADY READ INCLUDED. The loop's reading of a pairing
            // reaches this row through the merge only where that pairing's recorded path
            // normalises to this row's path, and a recorded path normalising to any other
            // lands on a row of its own. Asking every installation here means the answer
            // does not depend on which path any record names. Skipping the pairings the
            // loop has read would take each one's answer as already on this row, which
            // holds only where its recorded path normalises to this one.
            //
            // A product the patch file names that Windows will not answer about, or
            // answers about without an installation this run listed, is a question left
            // open rather than an answer of no, and withholds the path with no cause
            // recorded. So where the file has gone by the time the scan stamps whether it
            // is there, the missing-files warning counts it.
            var fromFile = DeclaredTargetsFor(path);
            if (fromFile.Unaskable)
            {
                Downgrade(claimed, path, withheld: true);
                continue;
            }

            // A PATCH FILE THAT WILL NOT READ IS ASKED ABOUT ALL THE SAME, under every code
            // naming it, before anything is decided. A file that has gone never reads, and
            // an installation holding the patch whose own claim never reached the merge
            // answers by the patch's code whatever its enumeration did, which is what says
            // the file is still needed. Every code is asked because the work list reaches
            // the path under one of them first, and which one that is must decide nothing.
            //
            // ONLY A FILE THAT READS HAS THE PROGRAMS THAT LACK ITS PATCH NOTED. The
            // Template is what names them, and the question is put to Windows with the
            // file itself, so a file that will not read brings neither.
            var (unanswered, holds) = fromFile.Unreadable
                ? AskAboutEveryCode(path, codesByPath[path])
                : AskEveryInstallation(
                    path, patchCode, fromFile.Installed,
                    new HashSet<string>(
                        fromFile.Installed.Select(i => i.ProductCode), StringComparer.OrdinalIgnoreCase));

            if (unanswered)
            {
                Downgrade(claimed, path, withheld: true);
            }
            else if (holds is not null)
            {
                Downgrade(claimed, path, withheld: false);
                claimed[path] = HoldEach(claimed[path], holds);
            }
            else if (fromFile.Unreadable)
            {
                // EVERY INSTALLATION ANSWERED AND NONE HOLDS THE PATCH, so the unread file
                // is the one reason left, and it is recorded as that. Recording it changes
                // nothing here: the verdict still goes and the file is still kept. The
                // flag is read much later, by the missing-files split, and only ever for a
                // row whose file turned out not to be there.
                //
                // IT HAS TO BE RECORDED RATHER THAN WORKED OUT LATER, because an unread
                // declaration carries two meanings and this is the only place that knows
                // which was met. A file that is THERE and will not give up an identity is
                // the app unable to establish something it could have established. A file
                // that is NOT THERE cannot be read by anybody, so the same withholding is a
                // tautology and says nothing about the machine. Which it met is not decided
                // here: FileSystemScanService stamps FileExists once, against the same
                // filesystem it walks, and the two facts meet there. A second reading of
                // existence here could disagree with that stamp.
                //
                // SO A SUPERSEDED FILE THAT HAS GONE, WITHHELD FOR THIS ALONE, IS JUDGED ON
                // ITS VERDICT. Where its products' patch sets are clean,
                // MissingFilesReport.Affected reads the failed read as the tautology it
                // is: the file would not read because it has gone.
                Downgrade(claimed, path, withheld: true, unreadableFile: true);
            }
        }

        KeepForProgramsLackingThePatch();
    }

    /// <summary>
    /// Whether <paramref name="listed"/>, the installations the machine-wide patch
    /// enumeration named as holding one patch, holds the installation of
    /// <paramref name="productCode"/> in <paramref name="userSid"/> and
    /// <paramref name="context"/>. Codes and accounts are compared without case, the
    /// enumerations each handing back their own spelling; the context is compared
    /// exactly. Null, the enumeration naming no installation for the patch, holds none.
    /// </summary>
    private static bool IsListedHolder(
        List<(string ProductCode, string? Sid, MsiInstallContext Context)>? listed,
        string productCode,
        string? userSid,
        MsiInstallContext context)
    {
        if (listed is null) return false;

        foreach (var holder in listed)
            if (holder.Context == context
                && string.Equals(holder.ProductCode, productCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(holder.Sid, userSid, StringComparison.OrdinalIgnoreCase))
                return true;

        return false;
    }

    /// <summary>
    /// How many more walks <see cref="EnumeratePatchHoldersAcrossAllProducts(IMsiApi, WalkRestarts, CancellationToken, PatchListsOneAtATime?)"/> makes to
    /// confirm the patches a walk listed with no program.
    /// </summary>
    private const int UnnamedRowWalks = 3;

    /// <summary>
    /// ROUTE A. Every patch the machine holds, mapped to the products holding it,
    /// by asking the API about no product in particular.
    ///
    /// <c>MsiEnumPatchesEx</c> documents a null <c>szProductCode</c> as "the
    /// patches for all products under the specified context are enumerated", and
    /// hands back the target product's own code, context and SID on every row. So
    /// it is the one call that can name a product the PRODUCT enumeration never
    /// returned, which is the whole reason it is here: a product missing from
    /// that list cannot be asked about a patch, and the pass that confirms a
    /// removable verdict would otherwise be blind to exactly the registration
    /// that would overturn it.
    ///
    /// THE DOCUMENTED BLIND SPOT IS ON THE SID PARAMETER, SO IT IS NOT THIS ROUTE'S
    /// ALONE. Microsoft prints the limitation on
    /// <c>szUserSid</c>: "When enumerating for a user other than current user, any
    /// patches that were applied in a per-user-unmanaged context using a version less
    /// than Windows Installer version 3.0, are not enumerated". The per-product
    /// <see cref="EnumeratePatches"/> passes that product's own SID and context into
    /// the same export, so it carries the same limitation. DO NOT TAKE THE PER-PRODUCT
    /// LOOP AS THE COMPLETE HALF: <c>MergeClaim</c>'s downgrade-only rule is argued
    /// from that loop producing every product's claims.
    ///
    /// WHAT COVERS BOTH IS THE KEYED READ, AND THAT IS WHY THIS IS NOT THE ONLY ROUTE.
    /// The patch file's own declared targets are read alongside, and the keyed
    /// <c>MsiGetPatchInfoEx</c> reads both routes feed carry no such limitation: the
    /// administrator group may query patch data for any product instance and any user
    /// on the computer. A keyed read is put to an installation a walk listed, and a key
    /// the walks leave out is read apart (<see cref="WithholdOnUnlistedEntries"/>).
    ///
    /// NULL MEANS THE ANSWER IS NOT AVAILABLE AND EVERY REMOVABLE VERDICT IS
    /// WITHHELD, which is deliberate and is the more expensive direction. A short
    /// or refused enumeration read as "no other product holds it" is the fault
    /// this pass exists to close, so nothing here distinguishes a refusal from an
    /// empty machine.
    ///
    /// A WALK THAT STOPS AT A ROW IT CANNOT READ IS MADE AGAIN FROM THE FIRST INDEX
    /// (<see cref="WalkRestarts"/>), and the first that reaches the end of the list is
    /// the answer. Where none does, the lists are walked one at a time
    /// (<see cref="WalkEachPatchList"/>), and null is the answer where that does not account
    /// for every list.
    ///
    /// STATIC AND SHARED RATHER THAN COPIED, for the reason
    /// <see cref="ResolveProductInstances"/> is: <see cref="DeclaredProductCheck"/>
    /// finds the registrations of a patch a cached copy declares through the same
    /// walk, and what is worth sharing is which returns end the list and which leave
    /// it short. A second copy of that is a second place for a return to be read as
    /// the end of the list, and a list taken as ended short of its end is missing the
    /// registrations past that point.
    ///
    /// A ROW THAT NAMES A PATCH AND NO PROGRAM LEAVES THAT PATCH'S HOLDERS UNKNOWN, AND
    /// ONLY THAT PATCH'S. Windows Installer returns such a row for an applied patch the
    /// program's advertised key still names after the patch's registration has gone, beside
    /// or in place of the patch's row on the program. The row names its patch, so the holder
    /// it leaves unnamed is a holder of that patch: the walk goes on, the code is kept in
    /// <see cref="PatchHolderMap.Unnamed"/>. A superseded file carrying that code is withheld
    /// as one whose own holders are unknown, its verdict Unestablished, and no other file's;
    /// the comparison with every program keeps the map only where each installation answers
    /// for that patch (<see cref="ConfirmRemovableAgainstEveryProduct"/>). A row that names no
    /// patch is still a row the walk could not use.
    /// </summary>
    internal static PatchHolderMap? EnumeratePatchHoldersAcrossAllProducts(IMsiApi msi, WalkRestarts restarts,
        CancellationToken ct, PatchListsOneAtATime? oneAtATime = null) =>
        EnumeratePatchHoldersAcrossAllProducts(msi, restarts, ct, oneAtATime, out _);

    /// <summary>
    /// <see cref="EnumeratePatchHoldersAcrossAllProducts(IMsiApi, WalkRestarts, CancellationToken, PatchListsOneAtATime?)"/>,
    /// with <paramref name="stoppedLists"/> the patch lists the walk that gave the answer
    /// found stopped at a row that did not read (<see cref="EnumerationCensus.StoppedPatchLists"/>).
    /// </summary>
    internal static PatchHolderMap? EnumeratePatchHoldersAcrossAllProducts(IMsiApi msi, WalkRestarts restarts,
        CancellationToken ct, PatchListsOneAtATime? oneAtATime, out int stoppedLists)
    {
        (PatchHolderMap? Holders, int Stopped) Walk()
        {
            var atOnce = restarts.Walk(
                () => WalkPatchHolders(msi, null, AllUsersSid, MsiInstallContext.All, ct),
                walked => !walked.StoppedAtARow);
            return atOnce.Holders is not null || !atOnce.RowUnread
                ? (atOnce.Holders, 0)
                : WalkEachPatchList(msi, restarts, oneAtATime, atOnce.Rows, ct);
        }

        // A row with no program can be a program being changed as the list is read, so the
        // list is walked again from the start. A walk with no such row is the answer; one
        // naming the same patches with no program as the walk before it confirms them; a
        // walk that does not end, or walks that keep disagreeing, give up the map. The count
        // is the answering walk's.
        var previous = Walk();
        for (var walk = 0; previous.Holders is { Unnamed.Count: > 0 } && walk < UnnamedRowWalks; walk++)
        {
            var next = Walk();
            if (next.Holders is null || next.Holders.Unnamed.Count == 0
                || next.Holders.Unnamed.SetEquals(previous.Holders.Unnamed))
            {
                stoppedLists = next.Stopped;
                return next.Holders;
            }
            previous = next;
        }

        stoppedLists = previous.Stopped;
        return previous.Holders is { Unnamed.Count: > 0 } ? null : previous.Holders;
    }

    /// <summary>
    /// What a patch walk needs to walk the patch lists one at a time where the walk of every
    /// list at once stops at a row that did not read
    /// (<see cref="EnumeratePatchHoldersAcrossAllProducts(IMsiApi, WalkRestarts, CancellationToken, PatchListsOneAtATime?)"/>):
    /// the lists' accounts, every installation the scan established, and the accounts whose
    /// keys under <c>UserData</c> with a name that is not a code are all accounted for
    /// (<see cref="UnreachableKeys"/>), each with how many such keys it holds, at least one.
    /// </summary>
    internal sealed record PatchListsOneAtATime(
        IProductLists Lists,
        IReadOnlyList<(string ProductCode, string? Sid, MsiInstallContext Context)> Installations,
        IReadOnlyDictionary<string, int> KeysWithNoCode);

    /// <summary>
    /// The patch lists walked one at a time, after the walk of every list at once stopped at a
    /// row that did not read: the per-machine list, then each account's unmanaged list in the
    /// order of the account keys under <c>UserData</c>, then each unmanaged account that has no
    /// key there and each managed account (<see cref="IProductLists.Accounts"/>). A list that
    /// reaches its end gives its rows. The map, with how many lists stopped at a row that did not
    /// read, at least 1; the map is null where any list is not accounted for below.
    ///
    /// EVERY LIST THE WALK OF EVERY LIST AT ONCE CAN READ IS WALKED HERE, OR THE MAP IS GIVEN UP.
    /// Windows Installer keeps an account's per-user lists under an account key of
    /// <c>Installer\UserData</c>, under one of <c>Installer\Managed</c>, and in the account's
    /// hive loaded under <c>HKEY_USERS</c>. Every key under <c>UserData</c> and <c>Managed</c> must
    /// be an account walked here (<see cref="IProductLists.Owners"/>); the one exception is the
    /// local system's key under <c>UserData</c>, which holds the per-machine installations'
    /// records, walked in the per-machine list. The rows of the walk of every list at once are
    /// compared with the per-machine list's rows, then each account's unmanaged list's in the
    /// order of the account keys under <c>UserData</c>, which is the order Windows Installer
    /// returns them in where that order is also the accounts' numeric order and their order
    /// under <c>HKEY_USERS</c>; where Windows Installer's order differs, the rows differ and the
    /// map is given up. Where it stops in a list it returns that list's rows before the row that
    /// stopped it, as the walk of that list alone does. No other list is placed in that order, so
    /// every other list walked here must reach its end with no row, and an empty list adds no row
    /// wherever it comes.
    ///
    /// A LIST THAT STOPS AT A KEY WITH NO CODE IS READ ONE INSTALLATION AT A TIME. Windows
    /// Installer's walk of an account's patches stops at a key under that account's
    /// <c>UserData</c> whose name is not a program code. Where every such key of the account is
    /// accounted for (<see cref="PatchListsOneAtATime.KeysWithNoCode"/>), every program the
    /// key's records could be is one of the account's published programs, each walked or found
    /// by code in this list's account and context. The account's keys under <c>UserData</c> are
    /// read again as the list is: every key named by a code must be an installation the scan
    /// established under the account, and the keys with no code as many as the scan counted.
    /// Each program the list could hold is then one the scan established, wherever in the list
    /// the walk stopped, so the list gives the rows it returned before the stop, and the rows of
    /// the patch walk of each installation the scan established under the account, each in its
    /// own account and context. A
    /// list that stops under any other account, or whose account's keys do not read or differ,
    /// gives up the map.
    ///
    /// A PATCH AN INSTALLATION'S ADVERTISED KEY NAMES AND ITS OWN WALK DOES NOT RETURN IS A
    /// PATCH WITH NO PROGRAM (<see cref="PatchHolderMap.Unnamed"/>). The walk of every list
    /// returns such a row for an applied patch whose registration has gone; the walk of one
    /// installation does not. A key that will not read gives up the map.
    ///
    /// THE ROWS THE WALK OF EVERY LIST AT ONCE RETURNED BEFORE IT STOPPED MUST BE THE ROWS OF
    /// THE LISTS WALKED HERE, IN THAT ORDER, UP TO THE END OF THE FIRST LIST THAT STOPPED
    /// (<see cref="SameRowsInOrder"/>). That ties its stop to the first list walked here that
    /// stops, and the map is given up where they differ or where no list walked here stops.
    /// A list that stops before returning any row gives no row to tie it by; what then ties the
    /// stop to that list is that every list under <c>UserData</c>, under <c>Managed</c> and in a
    /// loaded hive is walked here, and that every one of them whose place in the order is not
    /// known is empty.
    /// </summary>
    private static (PatchHolderMap? Holders, int Stopped) WalkEachPatchList(IMsiApi msi, WalkRestarts restarts,
        PatchListsOneAtATime? oneAtATime, IReadOnlyList<PatchRow> readAtOnce, CancellationToken ct)
    {
        if (oneAtATime is null
            || oneAtATime.Lists.Accounts(MsiInstallContext.UserManaged, ct) is not { } managed
            || oneAtATime.Lists.Accounts(MsiInstallContext.UserUnmanaged, ct) is not { } unmanaged
            || oneAtATime.Lists.Owners(MsiInstallContext.UserManaged, ct) is not { } managedKeys
            || oneAtATime.Lists.Owners(MsiInstallContext.UserUnmanaged, ct) is not { } recordKeys)
            return (null, 1);

        var comparer = StringComparer.OrdinalIgnoreCase;
        var underUserData = new List<string>();
        var placed = new HashSet<string>(comparer);
        foreach (var name in recordKeys)
        {
            if (comparer.Equals(name, LocalSystemAccount)) continue;
            if (!unmanaged.Contains(name, comparer)) return (null, 1);
            if (placed.Add(name)) underUserData.Add(name);
        }
        foreach (var name in managedKeys)
            if (!managed.Contains(name, comparer)) return (null, 1);

        // Each list, and whether its place in the walk of every list at once is known.
        var lists = new List<(string? Sid, MsiInstallContext Context, bool Placed)>
        {
            (null, MsiInstallContext.Machine, true),
        };
        foreach (var account in underUserData) lists.Add((account, MsiInstallContext.UserUnmanaged, true));
        foreach (var account in unmanaged)
            if (!placed.Contains(account)) lists.Add((account, MsiInstallContext.UserUnmanaged, false));
        foreach (var account in managed) lists.Add((account, MsiInstallContext.UserManaged, false));

        var named = new Dictionary<string, List<(string ProductCode, string? Sid, MsiInstallContext Context)>>(
            StringComparer.OrdinalIgnoreCase);
        var unnamed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var joined = new List<PatchRow>();
        var joining = true;
        var stopped = 0;
        foreach (var (sid, context, inPlace) in lists)
        {
            ct.ThrowIfCancellationRequested();
            var walk = restarts.Walk(() => WalkPatchHolders(msi, null, sid, context, ct),
                walked => !walked.StoppedAtARow);
            if (!inPlace && (walk.Holders is null || walk.Rows.Count > 0)) return (null, Math.Max(1, stopped));
            if (joining) joined.AddRange(walk.Rows);
            AddRows(named, unnamed, walk.Holders ?? walk.Read);
            if (walk.Holders is not null) continue;
            if (!walk.RowUnread) return (null, Math.Max(1, stopped));

            joining = false;
            stopped++;
            var account = sid ?? LocalSystemAccount;
            if (!oneAtATime.KeysWithNoCode.TryGetValue(account, out var keysWithNoCode) || keysWithNoCode == 0
                || oneAtATime.Lists.RecordNames(account, ct) is not { } records)
                return (null, stopped);

            var established = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (code, installationSid, installationContext) in oneAtATime.Installations)
                if (string.Equals(UserDataAccount(installationSid, installationContext), account,
                        StringComparison.OrdinalIgnoreCase))
                    established.Add(code);
            var noCode = 0;
            foreach (var name in records)
                if (UnpackRegistryProductCode(name) is not { } recorded) noCode++;
                else if (!established.Contains(recorded)) return (null, stopped);
            if (noCode != keysWithNoCode) return (null, stopped);

            // Every installation of the account, in its own account and context, whichever of
            // the account's lists stopped: a key under UserData does not say which list names it.
            var asked = new HashSet<string>(StringComparer.Ordinal);
            foreach (var (code, installationSid, installationContext) in oneAtATime.Installations)
            {
                ct.ThrowIfCancellationRequested();
                if (!string.Equals(UserDataAccount(installationSid, installationContext), account,
                        StringComparison.OrdinalIgnoreCase)) continue;
                var ownSid = installationContext == MsiInstallContext.Machine ? null : installationSid;
                if (!asked.Add(RowKey((code, ownSid, installationContext)))) continue;

                var own = restarts.KeyedWalk(() => WalkPatchHolders(msi, code, ownSid, installationContext, ct),
                    walked => !walked.StoppedAtARow);
                if (own.Holders is null) return (null, stopped);
                AddRows(named, unnamed, own.Holders);

                if (oneAtATime.Lists.AdvertisedPatches(installationContext, ownSid, code, ct) is not { } advertised)
                    return (null, stopped);
                foreach (var patch in advertised)
                    if (!own.Holders.Named.ContainsKey(patch)) unnamed.Add(patch);
            }
        }

        if (stopped == 0) return (null, 1);

        var map = new PatchHolderMap(named, unnamed);
        return (SameRowsInOrder(readAtOnce, joined) ? map : null, stopped);
    }

    /// <summary>
    /// Adds every row of <paramref name="rows"/> to <paramref name="named"/> and
    /// <paramref name="unnamed"/>, each holder of a patch once.
    /// </summary>
    private static void AddRows(
        Dictionary<string, List<(string ProductCode, string? Sid, MsiInstallContext Context)>> named,
        HashSet<string> unnamed, PatchHolderMap rows)
    {
        unnamed.UnionWith(rows.Unnamed);
        foreach (var (patch, holders) in rows.Named)
        {
            if (!named.TryGetValue(patch, out var list)) named[patch] = list = [];
            foreach (var holder in holders)
                if (!IsListedHolder(list, holder.ProductCode, holder.Sid, holder.Context))
                    list.Add(holder);
        }
    }

    /// <summary>
    /// Whether <paramref name="atOnce"/> and <paramref name="joined"/> are the same rows in the
    /// same order: each row naming no program the same patch at the same place, and each run of
    /// rows naming one program (code, account and context) the same run at the same place with
    /// the same patches.
    ///
    /// ONE PROGRAM'S PATCHES ARE COMPARED IN ANY ORDER. Windows Installer can return the patches
    /// of one program in a different order to different accounts' processes, and a run of one
    /// program's rows holds the same holders whatever its order.
    /// </summary>
    private static bool SameRowsInOrder(IReadOnlyList<PatchRow> atOnce, IReadOnlyList<PatchRow> joined)
    {
        if (atOnce.Count != joined.Count) return false;

        var start = 0;
        while (start < atOnce.Count)
        {
            var row = atOnce[start];
            if (row.Program.Length == 0)
            {
                if (joined[start].Program.Length != 0
                    || !string.Equals(joined[start].Patch, row.Patch, StringComparison.OrdinalIgnoreCase))
                    return false;
                start++;
                continue;
            }

            var end = start + 1;
            while (end < atOnce.Count && SameProgram(atOnce[end], row)) end++;
            for (var i = start; i < end; i++)
                if (!SameProgram(joined[i], row)) return false;

            var mine = atOnce.Skip(start).Take(end - start).Select(r => r.Patch)
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);
            var theirs = joined.Skip(start).Take(end - start).Select(r => r.Patch)
                .OrderBy(p => p, StringComparer.OrdinalIgnoreCase);
            if (!mine.SequenceEqual(theirs, StringComparer.OrdinalIgnoreCase)) return false;
            start = end;
        }

        return true;
    }

    private static bool SameProgram(PatchRow a, PatchRow b) =>
        a.Program.Length > 0
        && string.Equals(a.Program, b.Program, StringComparison.OrdinalIgnoreCase)
        && string.Equals(a.Sid, b.Sid, StringComparison.OrdinalIgnoreCase)
        && a.Context == b.Context;

    /// <summary>
    /// The machine-wide patch list read into a map (<see cref="EnumeratePatchHoldersAcrossAllProducts(IMsiApi, WalkRestarts, CancellationToken, PatchListsOneAtATime?)"/>).
    /// </summary>
    /// <param name="Named">Every program the list names for each patch code.</param>
    /// <param name="Unnamed">
    /// The codes of patches the list returned a row for with no program: no reader may take
    /// <paramref name="Named"/> as all the holders of one of these.
    /// </param>
    internal sealed record PatchHolderMap(
        Dictionary<string, List<(string ProductCode, string? Sid, MsiInstallContext Context)>> Named,
        HashSet<string> Unnamed)
    {
        /// <summary>
        /// Whether the holders of every code in <paramref name="codes"/> are all named.
        /// </summary>
        internal bool NamesEveryHolderOf(IEnumerable<string> codes) => !codes.Any(Unnamed.Contains);
    }

    /// <summary>
    /// One walk of a patch list from index 0: of <paramref name="productCode"/>'s patches in
    /// <paramref name="userSid"/> and <paramref name="context"/> or, with no product code, of
    /// every program's in them. <c>Holders</c> is the map, or null where the walk did not run
    /// to the end of the list, and <c>Read</c> the rows read before it ended either way.
    /// <c>StoppedAtARow</c> is true where a row ended it, refused access included, and false
    /// where it reached the end or spent the index budget. <c>RowUnread</c> is true where a row
    /// that did not read ended it: any return but success, the end of the list and refused
    /// access, and a success that named no patch.
    ///
    /// EVERY ROW OF ONE INSTALLATION'S WALK IS THAT INSTALLATION'S, in the account and context
    /// it was asked in, whatever program the row names.
    /// </summary>
    private static PatchWalk WalkPatchHolders(IMsiApi msi, string? productCode, string? userSid,
        MsiInstallContext context, CancellationToken ct)
    {
        var holders = new Dictionary<string, List<(string, string?, MsiInstallContext)>>(
            StringComparer.OrdinalIgnoreCase);
        var unnamed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var read = new PatchHolderMap(holders, unnamed);
        var rows = new List<PatchRow>();
        var patchCode = new char[Msi.GuidBufferLength];
        var targetProductCode = new char[Msi.GuidBufferLength];

        for (uint index = 0; index < MaxPatchIndex; index++)
        {
            ct.ThrowIfCancellationRequested();

            Array.Clear(patchCode);
            Array.Clear(targetProductCode);

            // Buffer and length are both per row, because the retry below hands
            // back a buffer sized to the row that needed it. Sizing every row
            // from the constant keeps the length this call declares true of the
            // buffer it passes.
            var sidBuffer = new char[SidBufferLength];
            uint sidLength = SidBufferLength;

            var error = msi.EnumPatches(
                productCode: productCode,
                userSid: userSid,
                context: context,
                filter: MsiPatchFilter.All,
                index: index,
                patchCode: patchCode,
                targetProductCode: targetProductCode,
                targetProductContext: out var targetContext,
                targetUserSid: sidBuffer,
                targetUserSidLength: ref sidLength);

            if (error == MsiError.MoreData)
            {
                // The SID did not fit. Documented as the count excluding the
                // terminator, so the retry is that plus one.
                sidLength++;
                sidBuffer = new char[sidLength];
                error = msi.EnumPatches(
                    productCode: productCode,
                    userSid: userSid,
                    context: context,
                    filter: MsiPatchFilter.All,
                    index: index,
                    patchCode: patchCode,
                    targetProductCode: targetProductCode,
                    targetProductContext: out targetContext,
                    targetUserSid: sidBuffer,
                    targetUserSidLength: ref sidLength);
            }

            if (error == MsiError.NoMoreItems) return new PatchWalk(read, read, rows, false, false);

            // Every documented failure return lands here: access denied, corrupt
            // configuration, an invalid parameter, an unknown product. None of
            // them is an answer, and a set short by an unknown amount is a veto
            // that does not fire.
            if (error != MsiError.Success)
                return new PatchWalk(null, read, rows, true, error != MsiError.AccessDenied);

            var code = BufferToString(patchCode);
            var target = BufferToString(targetProductCode);
            if (code.Length == 0)
            {
                // A success that named no patch. It cannot be used and it cannot
                // be shown to be harmless, so it is treated as the row that was
                // missed rather than skipped.
                return new PatchWalk(null, read, rows, true, true);
            }

            if (productCode is not null)
            {
                if (!holders.TryGetValue(code, out var own))
                    holders[code] = own = new List<(string, string?, MsiInstallContext)>();
                var ownSid = context == MsiInstallContext.Machine ? null : userSid;
                own.Add((productCode, ownSid, context));
                rows.Add(new PatchRow(code, productCode, ownSid, context));
                continue;
            }

            // A patch with no program: its holders are unknown, and no other patch's.
            if (target.Length == 0)
            {
                unnamed.Add(code);
                rows.Add(new PatchRow(code, "", null, targetContext));
                continue;
            }

            var safeSidLength = (int)Math.Min(sidLength, (uint)sidBuffer.Length);
            var sid = (targetContext != MsiInstallContext.Machine && safeSidLength > 0)
                ? new string(sidBuffer, 0, safeSidLength)
                : null;

            if (!holders.TryGetValue(code, out var list))
                holders[code] = list = new List<(string, string?, MsiInstallContext)>();
            list.Add((target, sid, targetContext));
            rows.Add(new PatchRow(code, target, sid, targetContext));
        }

        // Ran out of budget rather than reaching the end, so the map is short for
        // the same reason a refusal makes it short.
        return new PatchWalk(null, read, rows, false, false);
    }

    /// <summary>
    /// One walk of a patch list (<see cref="WalkPatchHolders"/>), with <c>Rows</c> the rows it
    /// read, in the order it read them.
    /// </summary>
    private readonly record struct PatchWalk(PatchHolderMap? Holders, PatchHolderMap Read,
        IReadOnlyList<PatchRow> Rows, bool StoppedAtARow, bool RowUnread);

    /// <summary>
    /// One row of a patch walk: the patch, the program it names (empty for a row naming none),
    /// and that program's account and context.
    /// </summary>
    private readonly record struct PatchRow(string Patch, string Program, string? Sid, MsiInstallContext Context);

    /// <summary>
    /// One patch file's route B reading, resolved against the machine, in the form
    /// both consumers of it need.
    ///
    /// THE TWO FLAGS ARE NOT THE SAME FINDING AND NEITHER IS AN EMPTY LIST. A patch
    /// none of whose declared targets the walks list yields an empty
    /// <paramref name="Installed"/> with both flags clear, and that is a positive answer
    /// about every installation Windows lists: none of them is a target of it. A key the
    /// walks leave out is read apart (<see cref="WithholdOnUnlistedEntries"/>).
    /// <paramref name="Unreadable"/> is the file declining to say
    /// what it targets, and <paramref name="Unaskable"/> is Windows declining to say
    /// where a declared target lives, or saying it in an answer that leaves out an
    /// installation this run listed. Both leave the question open and both withhold.
    /// </summary>
    private readonly record struct DeclaredTargets(
        IReadOnlyList<(string ProductCode, string? Sid, MsiInstallContext Context)> Installed,
        bool Unreadable,
        bool Unaskable);

    /// <summary>
    /// ROUTE B. The product codes a cached patch says in its own Template that it
    /// may be applied to.
    ///
    /// It is read from the FILE, so it does not depend on what any enumeration
    /// returned.
    ///
    /// IT NAMES THE PRODUCTS THE PATCH MAY TARGET, NOT THE PRODUCTS THAT HOLD IT.
    /// The per-product condition judges a cached patch file against four sets of
    /// products together: those whose own patch claims name the file, those route A
    /// names as holding one of its patch codes, those the registry comparison
    /// recovered by name, less any whose recorded patches were read and name only
    /// other files, and, for a row still removable, the installed products this route
    /// reads from the file's Template.
    ///
    /// A HOLDER THE TEMPLATE DOES NOT NAME HAS A DOCUMENTED PRODUCER.
    /// <c>MsiApplyPatchW</c> with <c>INSTALLTYPE_SINGLE_INSTANCE</c>: "the installer
    /// applies the patch to the product specified by szInstallPackage. In this case,
    /// other eligible products listed in the patch package are ignored and the
    /// szInstallPackage parameter contains the null-terminated string representing
    /// the product code of the instance to patch." A second INSTANCE of a product
    /// carries a ProductCode of its own, which the patch author had no reason to
    /// list. So the holders of a patch are NOT guaranteed to be a subset of what its
    /// Template names.
    ///
    /// Microsoft documents the Template as required and as "a semicolon-delimited
    /// list of the product codes that can accept the patch", so it is a real list
    /// rather than a hint. A Template naming MORE products than hold the patch adds
    /// each extra product to the judged set, and adding one can only withhold.
    /// </summary>
    /// <param name="unreadable">
    /// True where the file did not yield an identity, WHICH INCLUDES A FILE THAT IS
    /// NOT THERE. The read below is
    /// the only test, and a path naming no file fails it like any other. A patch whose
    /// own declaration cannot be read has not been shown to be unneeded by anybody, so
    /// the caller withholds rather than proceeding on the other two routes alone, and
    /// it does that for an absent file too.
    ///
    /// THE ABSENT CASE IS SEPARATED BY THE CALLER AND NOT HERE, because separating it
    /// here would need a filesystem this class does not have, and asking the real one
    /// would answer about a different machine from the one the scan is walking.
    /// </param>
    private IReadOnlyList<string> TargetsDeclaredByPatchFile(
        string path, out bool unreadable, PerItemFailureLog? failureLog = null)
    {
        unreadable = false;

        // EVERY PATH HANDED TO THIS IS READ, WHATEVER THE FILE IS CALLED. It is asked
        // only about rows still carrying the removable verdict, which only a superseded
        // patch's registration is granted, so the registration makes the file a patch's
        // and its name decides nothing. A file that does not read as a patch withholds
        // like any other file that does not read.
        //
        // A FILE THAT IS NOT THERE IS LEFT TO THE READ BELOW AND FAILS IT. Nothing is
        // tested for here: the caller records which failure this was, and the scan, which
        // holds the filesystem, decides what it means. Where the patch is superseded or
        // obsoleted, its file has gone and every program sharing it has a clean patch
        // list, the missing-files split reads this failed read as the absence itself and
        // gives no warning for it. A test for the file here would ask the real disk rather
        // than the filesystem the scan walks.
        var identity = _identityReader.Read(path, isPatch: true, out var detail);
        if (identity is null)
        {
            unreadable = true;

            // THE READER'S DETAIL IS KEPT HERE, AS IT IS AT THE PRODUCT SCREEN.
            // It names which of the reader's failures occurred, and for the first of
            // them it carries the code Windows returned, which separates a path that
            // would not open from a file that opened and is not a package. Nothing acts
            // on the difference and nothing should: both withhold and both keep the
            // file. What it changes is whether anybody can tell, from a report, which
            // kind of machine they are looking at.
            //
            // THE PATH IS NOT NAMED, deliberately and for the reason the reader's own
            // contract gives: the app runs elevated, and this is read long after a
            // report about some other file. The class is the diagnostic here; which file
            // it was is not.
            //
            // NULL WHERE THERE IS NO RUN TO BUDGET AGAINST. The budget belongs to the
            // scan that owns the crash log for the run, so it is handed in rather than
            // made here; a test calling this pass directly has no run and writes nothing.
            failureLog?.Record(
                new InvalidOperationException(
                    "A registered patch file did not yield the products it declares, so the file is left "
                    + "alone. Reader detail: "
                    + (detail.Length == 0 ? "none given" : detail) + "."),
                cause: detail);

            return Array.Empty<string>();
        }

        return identity.Value.TargetProductCodes;
    }

    /// <summary>
    /// Every installation of one product code, asked about that code alone.
    ///
    /// Route B yields a product code and nothing else, and a keyed patch read
    /// needs the account and context the instance lives in. The filtered product
    /// enumeration answers exactly that for a single code, a row per index until
    /// it reports no more, so it is a question about one product rather than a
    /// walk of the machine's list.
    ///
    /// ONE CODE CAN NAME MORE THAN ONE INSTALLATION, WHICH IS WHY EVERY ROW IS
    /// READ. The same product code is installed per machine and per user at once,
    /// or under two user accounts, and each of those is its own row with its own
    /// account and context. A keyed patch read is put in one account and one
    /// context and answers about that instance alone, so each instance is a
    /// separate place a cached patch can still be needed and all of them are
    /// returned.
    /// </summary>
    /// <returns>
    /// <c>Instances</c>, one per installation, each carrying the account and
    /// context to ask it in; empty with no <c>Unaskable</c>, meaning Windows lists no
    /// installation of the code, which is a clean answer about what can be asked and no
    /// answer about what the registry holds (<see cref="UnlistedEntries"/>); or
    /// <c>Unaskable</c>, which withholds. Which returns end the list is
    /// <see cref="IsProductNotInstalled"/>'s, and there is more than one of them.
    /// </returns>
    /// <remarks>
    /// A ROW THIS WALK CANNOT READ MAKES THE WHOLE CODE UNASKABLE RATHER THAN
    /// SHORTENING THE LIST. A list short by an unknown amount is a set of
    /// instances nothing asked about, and no caller can tell it from a machine
    /// holding only the rows it was handed; the answer that withholds is the one
    /// true of both. The index budget ends the same way and for the same reason:
    /// the enumeration ran out of it rather than reporting an end, so what is past
    /// it is unread.
    ///
    /// A WALK THAT STOPS AT A ROW IT CANNOT READ IS MADE AGAIN FROM THE FIRST INDEX
    /// (<see cref="WalkRestarts.KeyedWalk"/>), and the first walk that reads every row to
    /// the end is the answer. The code is unaskable only where none of them does.
    /// </remarks>
    /// <remarks>
    /// THE ANSWER IS AN ADMINISTRATOR'S. The question is put with the Everyone SID across
    /// all contexts, which Microsoft documents as needing administrator privileges, and
    /// both hosts refuse to scan in a process without them
    /// (<see cref="Helpers.AdministratorRights"/>). ERROR_ACCESS_DENIED, the return
    /// Microsoft documents for a caller without the rights, is not on
    /// <see cref="IsProductNotInstalled"/>'s list, so it makes the code unaskable.
    ///
    /// AN ANSWER LISTING NOTHING IS NOT AN ANSWER THAT NO ACCOUNT HOLDS THE PROGRAM. An
    /// administrator's walk leaves some programs out (<see cref="UnlistedEntries"/>), and a
    /// caller reading such an answer as nothing being there has to read what the registry
    /// holds for that code beside it, as <see cref="WithholdOnUnlistedEntries"/> does. A
    /// new caller runs behind the administrator check too.
    /// </remarks>
    /// <remarks>
    /// STATIC AND SHARED RATHER THAN COPIED, because
    /// <see cref="DeclaredProductCheck"/> has to put the identical question about
    /// a product code a cached package declared. What is worth sharing is not the
    /// buffer dance: it is <see cref="IsProductNotInstalled"/>, the allowlist that
    /// decides which returns may be read as absence. A second copy of that is a
    /// second place for a return to be added to, or not added to, and the
    /// direction it fails in is a file offered on a question that was never
    /// answered.
    /// </remarks>
    internal static (IReadOnlyList<(string? Sid, MsiInstallContext Context)> Instances, bool Unaskable)
        ResolveProductInstances(IMsiApi msi, string productCode, WalkRestarts restarts)
    {
        var walk = restarts.KeyedWalk(() => WalkProductInstances(msi, productCode), walked => !walked.StoppedAtARow);
        return (walk.Instances, walk.Unaskable);
    }

    /// <summary>
    /// One walk of a product code's installations from index 0, for
    /// <see cref="ResolveProductInstances"/>. <c>StoppedAtARow</c> is true where a row
    /// that did not read ended it, and false where it reached the end of the rows or
    /// spent the index budget.
    /// </summary>
    private static (IReadOnlyList<(string? Sid, MsiInstallContext Context)> Instances, bool Unaskable,
        bool StoppedAtARow) WalkProductInstances(IMsiApi msi, string productCode)
    {
        var installedCode = new char[Msi.GuidBufferLength];
        var instances = new List<(string? Sid, MsiInstallContext Context)>();

        // The same budget the machine-wide enumeration spends, because it is the same
        // API's index and the number is already argued there. Nothing else is capped
        // here: what ends the walk on a real machine is the API saying so.
        for (uint index = 0; index < MaxProductIndex; index++)
        {
            var sidBuffer = new char[SidBufferLength];

            // pcchSid is reset per row. The API overwrites it with the length it
            // wrote, so a row carried forward from the last one would size the next
            // call to whatever the last SID happened to be.
            uint sidLength = SidBufferLength;

            var error = msi.EnumProducts(
                productCode: productCode,
                userSid: AllUsersSid,
                context: MsiInstallContext.All,
                index: index,
                installedProductCode: installedCode,
                installedContext: out var context,
                sid: sidBuffer,
                sidLength: ref sidLength);

            if (error == MsiError.MoreData)
            {
                sidLength++;
                sidBuffer = new char[sidLength];
                error = msi.EnumProducts(
                    productCode: productCode,
                    userSid: AllUsersSid,
                    context: MsiInstallContext.All,
                    index: index,
                    installedProductCode: installedCode,
                    installedContext: out context,
                    sid: sidBuffer,
                    sidLength: ref sidLength);
            }

            // AT ANY INDEX THIS IS THE END OF THE ROWS, and at the first it is also
            // the machine saying it does not hold the code at all. The two are one
            // return because they are one fact: there is no row here. What separates
            // them is whether anything was collected before it.
            if (IsProductNotInstalled(error)) return (instances, false, false);
            if (error != MsiError.Success) return (Array.Empty<(string?, MsiInstallContext)>(), true, true);

            var safeSidLength = (int)Math.Min(sidLength, (uint)sidBuffer.Length);
            var sid = (context != MsiInstallContext.Machine && safeSidLength > 0)
                ? new string(sidBuffer, 0, safeSidLength)
                : null;
            instances.Add((sid, context));
        }

        return (Array.Empty<(string?, MsiInstallContext)>(), true, false);
    }

    /// <summary>
    /// The installations in <paramref name="installations"/>, grouped by product code
    /// for <see cref="HoldsEveryListedInstallation"/>. Codes are compared without case,
    /// the enumeration and a package's own declaration each handing back their own
    /// spelling of one code.
    /// </summary>
    internal static Dictionary<string, List<(string? Sid, MsiInstallContext Context)>> InstallationsByCode(
        IEnumerable<(string ProductCode, string? Sid, MsiInstallContext Context)> installations)
    {
        var byCode = new Dictionary<string, List<(string? Sid, MsiInstallContext Context)>>(
            StringComparer.OrdinalIgnoreCase);
        foreach (var (code, sid, context) in installations)
        {
            if (!byCode.TryGetValue(code, out var of))
                byCode[code] = of = [];
            of.Add((sid, context));
        }

        return byCode;
    }

    /// <summary>
    /// Whether <paramref name="instances"/>, the answer
    /// <see cref="ResolveProductInstances"/> gave for <paramref name="productCode"/>,
    /// holds every installation of that code in <paramref name="listed"/>, the
    /// installations an enumeration earlier in the same run listed. Accounts are
    /// compared without case and the context exactly.
    ///
    /// FALSE IS A CONTRADICTION AND EVERY CALLER READS IT AS UNASKABLE. The product walk
    /// asks for the installations of every product and the keyed question for those of
    /// one, with the same account and the same contexts, so an answer leaving out an
    /// installation the walk listed contradicts the walk; and an installation the
    /// recovery by name established came from this same question earlier in the run, so
    /// an answer leaving it out contradicts that earlier answer. Either way it is "not
    /// installed" for a product the run established, or a list stopping short of one of
    /// its installations. An installation the answer holds and
    /// <paramref name="listed"/> does not is no contradiction, and is read like any
    /// other.
    /// </summary>
    internal static bool HoldsEveryListedInstallation(
        IReadOnlyDictionary<string, List<(string? Sid, MsiInstallContext Context)>> listed,
        string productCode,
        IReadOnlyList<(string? Sid, MsiInstallContext Context)> instances)
    {
        if (!listed.TryGetValue(productCode, out var ofCode)) return true;

        foreach (var (sid, context) in ofCode)
        {
            var held = false;
            foreach (var instance in instances)
                if (instance.Context == context
                    && string.Equals(instance.Sid, sid, StringComparison.OrdinalIgnoreCase))
                {
                    held = true;
                    break;
                }

            if (!held) return false;
        }

        return true;
    }

    /// <summary>
    /// Takes one path's removable verdict away. <paramref name="withheld"/>
    /// separates the two reasons, because they are not the same thing to have
    /// found out and the flag is what the rest of the app reads to tell them
    /// apart: false is a product's live claim on the file, true is a read that
    /// established nothing.
    /// </summary>
    /// <param name="unreadableFile">
    /// Records that the read which established nothing was the patch file's own
    /// declaration. A cause and not a second verdict: every caller passing it also
    /// passes <paramref name="withheld"/> true, and the file is kept either way. It
    /// travels because that one cause is a real inability for a file that is present
    /// and a tautology for one that is not, and only a reader holding the filesystem
    /// can say which. See <see cref="RegisteredPackage.WithheldOnUnreadableFile"/>.
    /// </param>
    /// <param name="scanWide">
    /// Records that what established nothing was a condition on the whole machine rather than
    /// a read about this file's own patch. It records where the cause lies, not whether the
    /// cause bears on this file. Like
    /// <paramref name="unreadableFile"/>, every caller passing it also passes
    /// <paramref name="withheld"/> true. See <see cref="RegisteredPackage.WithheldScanWide"/>.
    /// </param>
    private static void Downgrade(
        Dictionary<string, RegisteredPackage> claimed, string path, bool withheld,
        bool unreadableFile = false, bool scanWide = false)
    {
        if (!claimed.TryGetValue(path, out var row) || !row.IsRemovable) return;
        claimed[path] = row with
        {
            IsRemovable = false,
            RemovableWithheld = withheld,
            WithheldOnUnreadableFile = unreadableFile,
            WithheldScanWide = scanWide,
        };
    }

    /// <summary>
    /// Puts a recorded cached-package value into the one spelling the folder walk
    /// produces, before it becomes a claim.
    ///
    /// Orphanhood is decided by string equality between these values and the
    /// paths the walk enumerates, while existence is decided by the filesystem,
    /// so any spelling Windows can hand back and the walk never produces splits
    /// one file into two answers: registered-and-present on this side, and
    /// unclaimed-therefore-orphaned on the other. Doubled separators, forward
    /// slashes, a relative segment, a trailing space or dot, and the <c>\\?\</c>
    /// and <c>\??\</c> prefixes over a drive letter are all such spellings, and
    /// all of them survive into the registry because nothing writing there is
    /// obliged to canonicalise. GetFullPath settles every one; the prefix comes
    /// off first because GetFullPath deliberately leaves a <c>\\?\</c> path
    /// alone, that being the point of the prefix, and reads the <c>\??\</c>
    /// form's leading separator as rooted on whatever drive the process is
    /// running from. Which prefixes come off, and why one is left on, is
    /// <see cref="InstallerCacheHelpers.StripLongPathPrefix"/>'s.
    ///
    /// AN ENVIRONMENT-VARIABLE FORM IS ANOTHER SUCH SPELLING AND IS EXPANDED HERE.
    /// A value spelled <c>%SystemRoot%\Installer\1e038.msi</c> is a claim on a real
    /// cached file, and <see cref="CarriesFlaggedSpelling"/> answers false for a
    /// <c>%</c>, so the expansion is what keeps such a value from reaching GetFullPath,
    /// which completes it from the process's working directory into a well-formed path
    /// naming nothing.
    ///
    /// AND IT MAKES THE ANSWER THE SAME WHATEVER THE VALUE'S REGISTRY TYPE. .NET
    /// expands a <c>REG_EXPAND_SZ</c> as part of reading it
    /// (<see cref="TryReadLocalPackage"/>). A <c>REG_SZ</c> value holding the same
    /// text, and anything the API side returns, is expanded here, so two registrations
    /// naming one location, one stored expandable and one stored plain, get one
    /// answer.
    ///
    /// WHAT THE EXPANSION DOES TO THE OFFER, ONE LINE PER HALF, because the two
    /// halves reach the list by opposite routes and no one sentence is true of both.
    /// A walked file is offered when no registration names it, so a value the
    /// expansion resolves takes its file OFF the list: the registration matches, and
    /// the file is claimed and kept. A value that expands to somewhere else either
    /// names nothing, which is what an unexpanded one does, or names some other file,
    /// which is then claimed and kept in its place. A registered superseded patch is
    /// on the list BECAUSE of its registration, and there the expansion can ADD:
    /// unexpanded, <c>%SystemRoot%\Installer\1e038.msi</c> names nothing, so the row
    /// reads as missing from disk and the branch that offers it is gated on the file
    /// being there; expanded, the row names the file that is really there and can
    /// reach the offer.
    ///
    /// AND WHAT MAKES THAT SAFE IS NOT THIS METHOD. Such a row is put to the same
    /// per-product condition, the same confirmation pass and the same act-time
    /// re-verify as every other row on the machine. The expansion settles which file
    /// a registration names and settles nothing about whether that file may go, so a
    /// row it repairs arrives at the offer's conditions unprivileged and is judged
    /// there, whichever classes the offer holds.
    ///
    /// AND ONE VALUE IS REFUSED BEFORE THE EXPANSION RUNS AT ALL. A recorded value
    /// carrying an embedded null is never put through it: on Windows that call cuts
    /// the value at the null and returns silently, so a claim that should have been
    /// unspellable becomes a well-formed path naming whatever is left, and nothing
    /// downstream is told. Such a value comes back raw and counted, like every other
    /// this method cannot spell, and the body says why the test has to come first.
    ///
    /// This is also the string a removable candidate is later moved or deleted
    /// by (FileSystemScanService builds the candidate straight off it), which is
    /// the right direction: the normalised form names the same file and names it
    /// the way the rest of the app spells it.
    ///
    /// TWO SPELLINGS ARE SETTLED ONLY BY THE FILESYSTEM, BECAUSE NEITHER IS
    /// DECIDABLE FROM THE STRING. Windows Installer names the files it caches itself,
    /// as short hex (<c>9f05cba.msi</c>, <c>1e4a2f.msp</c>), so the FILENAME cannot
    /// have a short form that differs; the path also carries the folder, and
    /// <c>Installer</c> is nine characters, so on a volume still creating 8dot3
    /// aliases the folder has a short form of its own and
    /// <c>C:\Windows\INSTAL~1\1a2b3c.msi</c> names an ordinary file a product
    /// still needs. On Windows, GetFullPath expands such a name through
    /// GetLongPathName wherever it exists on disk, which is the filesystem being
    /// asked, and leaves it as written where it does not. A volume-GUID path is the
    /// other, keeping its prefix for the reason
    /// <see cref="InstallerCacheHelpers.StripLongPathPrefix"/> gives, and GetFullPath
    /// returns a prefixed path unchanged. Neither matches the walk as written.
    ///
    /// Both are settled by asking the filesystem what the path really is, which
    /// is what <see cref="InstallerCacheHelpers.TryResolveFinalPath"/> already
    /// does at every containment gate. EVERY RECORDED PATH IS ASKED, and not only
    /// one announcing either spelling in its own characters.
    ///
    /// THE INVARIANT ASKING EVERY PATH BUYS IS WORTH MORE THAN THE SPELLINGS IT
    /// SETTLES. Every claim leaving this method is EITHER a location the kernel
    /// proved OR one whose failure to resolve has been counted.
    /// There is no third case, so a reader asking whether a claim's location was
    /// proved has an answer rather than a case analysis.
    ///
    /// WHAT THE COUNTED HALF THEN BUYS IS THE WHOLE OFFER. A counted failure arms
    /// <c>EnumerationCensus.AnyRecordedPathUnestablished</c>, which keeps back every
    /// candidate the walk found and no registration claims, and every superseded row
    /// still on the offer when <see cref="GetRegisteredPackagesCore"/> reaches its
    /// scan-wide withholding. Neither is narrowed to the claim that failed, because
    /// nothing says which file it names. The census leaves the string this method
    /// returned as it is, proved or counted, and the surfaces that read a
    /// registration's own recorded path go on reading it: the correlation gate, the
    /// missing-from-disk counts and the registered-files window.
    ///
    /// EACH OF THOSE TAKES AN UNPROVEN SPELLING IN THE DIRECTION THAT KEEPS MORE
    /// BACK. A claim whose spelling names no walked file lowers the correlation
    /// count, which moves the scan towards refusing outright; one whose file is not
    /// found where the claim says raises the missing count, which is a warning
    /// rather than an offer.
    ///
    /// THE ASK COSTS A HANDLE PER REGISTRATION, on the smaller side of a cost the
    /// scan already pays. <c>CandidateGuard.CheckSafeToRemove</c> calls
    /// <see cref="InstallerCacheHelpers.TryResolveFinalPath"/> once per walked
    /// CANDIDATE, which is the same call over the far larger population, and is why
    /// the resolver rents its buffer rather than allocating one.
    ///
    /// AND IT REPAIRS A CLAIM, WHICH IS WHAT SEPARATES IT FROM THE IDENTITY MATCH
    /// AND IS WHY BOTH EXIST. <c>FileSystemScanService</c> also reconciles a
    /// differently-spelled registration by opening both sides and comparing file
    /// identity, and that is the more general of the two for the candidate list: it
    /// reconciles any spelling at all, hard links and junctions included. But it
    /// SUBTRACTS from the candidate list and never repairs the claim, so it feeds
    /// nothing else. The correlation gate that refuses a scan outright counts
    /// registrations whose recorded path LEXICALLY names a file in the walked folder
    /// (<c>FileSystemScanService.NamesFileDirectlyIn</c>), and an unsettled spelling
    /// silently withholds its row from that count while the identity pass is
    /// structurally unable to put it back. The missing-from-disk counts and the
    /// registered-files window read the claim the same way. Resolving here is what
    /// makes all of them true, together with the scan stopping before its walk
    /// wherever the kernel spells the walked folder another way
    /// (<c>FileSystemScanService.SpellsTheSameFolder</c>).
    ///
    /// THE PREFIX IS NORMALISED BEFORE THE ASK, and that is not tidying. The NT
    /// object form (<c>\??\</c>) and the Win32 escape (<c>\\?\</c>) name the same
    /// object, which is why StripLongPathPrefix takes either off a drive-rooted
    /// path; over a volume GUID neither comes off, and the NT form then has its
    /// leading separator read as rooted on whatever drive the process is running
    /// from. Handing the resolver the Win32 spelling is what stops the resolution
    /// answering about a path assembled out of the running process's location.
    ///
    /// A PATH THE RESOLVER DOES NOT SETTLE is kept as GetFullPath spells it, or exactly
    /// as recorded where GetFullPath refuses it as well, and neither need be how the walk
    /// spells the file it names, so the refusal is counted and
    /// <c>EnumerationCensus.AnyRecordedPathUnestablished</c> withholds the whole
    /// walk-derived offer and every superseded row on it: nothing says WHICH file the
    /// unresolved claim meant, so no narrower set can be held back. A final path is
    /// resolved by <see cref="InstallerCacheHelpers.ResolveFinalPathOutcome(string, out string)"/>,
    /// which names the outcome it reached. The catch counts an exception from the
    /// expansion, the prefix strip or GetFullPath against the step it was thrown in. A
    /// variable that is not set in this process's environment is left in the value as
    /// written, '%' signs and all.
    /// </summary>
    private static string NormaliseLocalPackagePath(string value, PathCensus census)
    {
        // THE NULL IS TESTED BEFORE ANYTHING IS ATTEMPTED ON THE VALUE, AND IT IS THE
        // ONE ORDERING THAT WORKS. On Windows ExpandEnvironmentVariables TRUNCATES a
        // value holding an embedded null and does not throw:
        // C:\Windows\Installer\bad\0name.msi comes back as C:\Windows\Installer\bad,
        // cut at the null. Nothing throws, so the catch below never runs, so no
        // refusal is counted, so the withholding never fires. Putting this test after
        // the expansion would run it against a string the null had gone from.
        //
        // AND THE TRUNCATED VALUE IS THE DANGEROUS HALF, not the missing count. What
        // comes out is a WELL-FORMED PATH, which on a real machine can match a real
        // file: the claim would then be filed against a file that needed no claim
        // while the file the registration meant stays unclaimed. A raw value carrying
        // a null can match nothing, so this test costs the offer nothing it was
        // entitled to.
        //
        // ON THE RAW VALUE, NEVER ON "THE EXPANSION SHORTENED IT". A variable
        // legitimately expands to something shorter than its own name, so a length
        // test would refuse ordinary paths. A path cannot carry a null, so its
        // presence is refusal by definition: exact, and free.
        //
        // IT ALSO TAKES A PLATFORM DIFFERENCE OUT OF THE MECHANISM. Off Windows the
        // same call returns the value untouched and GetFullPath then throws, so
        // without this test the one input would be refused at a different step on
        // each platform. A string test behaves the same everywhere, so both platforms
        // refuse the value here.
        if (value.Contains('\0'))
        {
            census.RecordNormalisationRefusal(NormalisationStage.EmbeddedNull);
            return value;
        }

        // A MARKER IN SCOPE RATHER THAN A TRY BLOCK PER STAGE. Each step sets it as it
        // starts, and the one catch below counts the refusal against the step it names
        // and hands back the value exactly as recorded, whichever step threw. The marker
        // costs an assignment and changes nothing about what a refusal returns.
        //
        // THE FOUR ARE COUNTED APART BECAUSE THEY ARE NOT ONE FINDING. A value
        // carrying a character no path can carry, one the expansion refused, one the
        // prefix work refused and one GetFullPath refused are four different things
        // about a machine, and a single counter named for any one of them would be
        // false of the other three. What they share, and the only thing any sentence
        // may say over all four, is that the recorded path could not be turned into a
        // path.
        var stage = NormalisationStage.Expansion;
        try
        {
            // BEFORE THE PREFIX STRIP, and the order is load-bearing rather than
            // incidental. StripLongPathPrefix takes a prefix off a DRIVE-ROOTED
            // path, and \??\%SystemRoot%\... is not drive-rooted as text, so
            // stripping first leaves the prefix on and hands GetFullPath a string it
            // reads as rooted on whatever drive the process is running from.
            // Expanding first makes it drive-rooted, so the strip takes the prefix
            // off. On a value holding no % the expansion returns the value unchanged.
            var expanded = InstallerCacheHelpers.ExpandRecordedPath(value);

            stage = NormalisationStage.PrefixStrip;
            var stripped = InstallerCacheHelpers.StripLongPathPrefix(expanded);

            // The test runs on the stripped value rather than the fully
            // normalised one because GetFullPath destroys the evidence it needs:
            // a prefix it cannot root is folded into an ordinary-looking path,
            // and a trigger that has been normalised away cannot be tested for.
            //
            // COUNTED BEFORE THE ASK AND NOT GATING IT. The two spellings announce
            // themselves in the string, and this scan decides nothing: the resolver
            // below is put every recorded path whatever the scan says, so a reader
            // taking this line for a gate has it wrong. What it answers is how many
            // of a machine's recorded values carry such a spelling, which the
            // attempts count cannot report while everything is asked.
            if (CarriesFlaggedSpelling(stripped)) census.RecordFlaggedSpelling();

            // COUNTED WHETHER IT ANSWERS OR NOT, which is the whole use of the
            // number: the five failures below are meaningless without how many times
            // anything was asked. It separates a scan that read no registrations from
            // one whose every registration resolved.
            census.RecordResolverAttempt();

            // THE RESOLVER ANSWERS EVERY FAILURE AS ONE OF ITS OWN OUTCOMES AND DOES NOT
            // THROW, as its summary sets out, so what it finds on disk is counted with
            // its outcomes and never reaches the catch below. The prefix-strip step is
            // still the one marked here, so a throw from the resolver would be counted as
            // a refusal of that step.
            var outcome = InstallerCacheHelpers.ResolveFinalPathOutcome(
                ToWin32Prefix(stripped), out var resolved);
            census.RecordResolution(outcome);

            // Only a resolved outcome's path is taken. On any other, the out value is
            // not a path the filesystem proved, and using it would dress a guess as an
            // answer.
            if (outcome == PathResolution.Resolved) return resolved;

            // ONLY A CLAIM THE RESOLVER REFUSED REACHES THIS, and the refusal has
            // been counted one line above, so the offer is already being withheld by
            // the time this value is used for anything. What it produces is the best
            // spelling available for a claim nothing is going to act on.
            stage = NormalisationStage.FullPath;
            return FullPaths.GetFullPath(stripped);
        }
        catch
        {
            // A value GetFullPath refuses (one of nothing but spaces, a length past the
            // API's limit) is kept exactly as Windows returned it. It cannot be improved,
            // and dropping the claim would turn an unreadable spelling into an
            // orphaned file. An embedded null is not one of them and is refused
            // above instead, because on Windows it never reaches this call: the
            // expansion truncates it away without throwing.
            //
            // AND THE FACT IS CARRIED OUT RATHER THAN ENDING HERE, WHICH IS WHAT
            // KEEPS THE FILE. What leaves this method is a claim that cannot match
            // anything the folder walk produces or meet the row of the file it means,
            // so on its own it would leave that file unclaimed and on the offer, or
            // leave a superseded row naming it on the offer. The refusal recorded on
            // the next line is what stops that: it reaches
            // <c>EnumerationCensus.AnyRecordedPathUnestablished</c>, which withholds
            // the whole walk-derived offer and every superseded row, so nothing is
            // offered while a claim nobody could read stands.
            census.RecordNormalisationRefusal(stage);
            return value;
        }
    }

    /// <summary>
    /// Whether a prefix-stripped path carries a spelling only the filesystem can
    /// settle. A tilde followed by a digit is the 8.3 alias form. A surviving
    /// prefix, either form, is what
    /// <see cref="InstallerCacheHelpers.StripLongPathPrefix"/> leaves on a path with
    /// no drive root, which in this position means a volume-GUID or device path.
    ///
    /// IT DECIDES NOTHING, AND ITS ONE PRODUCTION CALLER FEEDS A COUNTER. Every
    /// recorded path is resolved whatever this answers, so a reader taking it for a
    /// gate on the final-path resolution has it wrong. What it does is COUNT, into
    /// <see cref="PathCensus.FlaggedSpellings"/>, and that is separate from
    /// <see cref="PathCensus.ResolverAttempts"/> because the attempts count is the
    /// number of paths asked about, which with every path asked is not the number
    /// carrying such a spelling. One counter serving both loses the second,
    /// and a report that stops being able to answer a question reads exactly like a
    /// machine that has nothing to report.
    ///
    /// It over-selects deliberately: a long name may legitimately hold a
    /// tilde-and-digit, and as a count a false positive inflates a figure nothing
    /// acts on. A false negative costs nothing at all, the resolution not depending
    /// on it.
    /// </summary>
    internal static bool CarriesFlaggedSpelling(string path)
    {
        if (path.StartsWith(@"\\?\", StringComparison.Ordinal)
            || path.StartsWith(@"\??\", StringComparison.Ordinal)) return true;

        for (var i = 0; i < path.Length - 1; i++)
        {
            if (path[i] == '~' && char.IsAsciiDigit(path[i + 1])) return true;
        }

        return false;
    }

    /// <summary>
    /// Where a claim on a cached file's path came from. The two sources carry
    /// different authority and <see cref="MergeClaim"/> is the only place that
    /// difference is expressed.
    /// </summary>
    internal enum ClaimSource
    {
        /// <summary>
        /// A product row or a patch row from the Windows Installer API. The API
        /// is authoritative about what a file IS: whose package it is, and, for
        /// a patch, its state under each product that holds it.
        /// </summary>
        InstallerApi,

        /// <summary>
        /// A LocalPackage value read straight out of the UserData registry keys.
        /// Presence-only: it establishes that some registration names the path
        /// and nothing else, having no state to read a verdict from.
        /// </summary>
        RegistryFallback,
    }

    /// <summary>
    /// The single insertion policy for <paramref name="claimed"/>: every claim on
    /// a path runs through here, so what a second claim does is one function
    /// rather than a rule per call site.
    ///
    /// An API claim moves a path towards non-removable and never away from it.
    /// A patch is cached once per code but its State is per product, so one .msp
    /// can be Superseded (removable) under one product and Applied (still
    /// needed) under another, and a corrupt LocalPackage can aim a patch row at
    /// a product's own cached .msi. The order the enumeration reaches the claims in
    /// decides neither: once anything claims a path non-removable it stays
    /// non-removable, and an existing removable row is downgraded by a later
    /// non-removable claim; the verdict is never upgraded the other way.
    ///
    /// THE CAUSE IS KEPT OUT OF ENUMERATION ORDER AS WELL AS THE VERDICT. Two
    /// non-removable claims on a path are not necessarily the same finding: one
    /// product's Applied claim names the file, and another product's failed State read
    /// names nothing at all. So the row reads unjudged only where no claim that keeps
    /// the file read cleanly, whichever claim's account it carries
    /// (<see cref="Merge"/>), and neither what the app DOES with the file nor what it
    /// SAYS about it turns on which claim the enumeration reached first.
    ///
    /// A fallback claim can only ADD a path, never displace the row on one. That
    /// scoping is load-bearing, not a layering preference. The fallback reads the
    /// same UserData keys the API read and runs after the whole API loop, so every
    /// removable patch already has a fallback row waiting for its own path, and
    /// every fallback row is non-removable by construction (RegisteredPackage
    /// defaults IsRemovable to false, and a fallback row has no State to set it
    /// from). Letting a fallback claim downgrade would therefore walk in behind
    /// the API and strip the removable verdict off every superseded patch it had
    /// just correctly identified: superseded-patch detection would return nothing,
    /// on every machine, for as long as the change stood.
    /// </summary>
    /// <returns>
    /// True where this call put a path into <paramref name="claimed"/> that was
    /// not there before. For a fallback claim that is what puts a product's code in
    /// <see cref="FallbackRead.UnclaimedProductFileCodes"/>, the scoping above being
    /// what makes it mean anything: the fallback runs after
    /// the whole API loop over the same UserData keys, so a path it is the first
    /// to claim is one the API never claimed rather than one it saw first.
    /// </returns>
    internal static bool MergeClaim(
        Dictionary<string, RegisteredPackage> claimed,
        RegisteredPackage candidate,
        ClaimSource source)
    {
        if (source == ClaimSource.RegistryFallback)
            return claimed.TryAdd(candidate.LocalPackagePath, candidate);

        if (!claimed.TryGetValue(candidate.LocalPackagePath, out var existing))
        {
            claimed[candidate.LocalPackagePath] = candidate;
            return true;
        }

        claimed[candidate.LocalPackagePath] = Merge(existing, candidate);
        return false;
    }

    /// <summary>
    /// The row two API claims on one path leave, and the same row whichever of them the
    /// enumeration reached first, so the same row for any number of claims in any order.
    /// A registration is one product's account of the file, so the row is one claim's
    /// account, its product name included, with four facts taken across both.
    ///
    /// THE ACCOUNT IS THE CLAIM THAT COMES FIRST IN ONE FIXED ORDER (<see cref="Account"/>):
    /// a claim that is not removable, then one whose state reads as applied
    /// (<see cref="ReadingRank"/>), then the product code and the product name. So a
    /// non-removable claim takes the verdict off a removable row with its whole account,
    /// and the row names a product whose state reads as applied wherever one does.
    ///
    /// THE ROW READS UNJUDGED ONLY WHERE NO CLAIM ON IT ESTABLISHED ANYTHING: where some
    /// claim's reads failed and no claim that is not removable read cleanly. A claim that
    /// read cleanly and keeps the file is a live claim on it, whichever claim's account the
    /// row carries, and a removable claim establishes nothing about the file's being kept.
    ///
    /// THE STATE IS THE STRONGEST READING EITHER CLAIM GAVE (<see cref="ReadingRank"/>),
    /// whichever claim's account the row carries. One cached patch can be superseded under
    /// one product and still applied under another, and it is the stronger reading that
    /// says the file is still needed. A claim carrying no state, a product's own package
    /// record or a patch registration whose State would not read, never replaces a reading:
    /// zero is what a State that did not read, or did not parse, arrives as, and it means
    /// not-a-patch to everything downstream that asks.
    ///
    /// THE ROW IS REMOVABLE ONLY WHERE BOTH CLAIMS ARE, so no order of claims can put a file
    /// on the offer that either claim alone keeps. Removability is granted where a claim is
    /// built and never afterwards.
    ///
    /// AND A SUPERSEDED OR OBSOLETED ROW THAT ANY CLAIM CARRYING NO STATE HAS NAMED is marked
    /// <see cref="RegisteredPackage.OtherHoldNotRuledOut"/>: the claim with no state brought
    /// nothing to put on the row, and it still names the file.
    /// </summary>
    private static RegisteredPackage Merge(RegisteredPackage existing, RegisteredPackage candidate)
    {
        static bool Establishes(RegisteredPackage claim) => !claim.IsRemovable && !claim.VerdictUnreadable;

        var account = Account(candidate, existing) > 0 ? candidate : existing;
        var state = ReadingOrder(candidate.PatchState, existing.PatchState) > 0
            ? candidate.PatchState
            : existing.PatchState;

        var row = account with
        {
            PatchState = state,
            IsRemovable = existing.IsRemovable && candidate.IsRemovable,
            VerdictUnreadable = !(Establishes(existing) || Establishes(candidate))
                && (existing.VerdictUnreadable || candidate.VerdictUnreadable),
        };

        return row with
        {
            OtherHoldNotRuledOut = row.IsSupersededOrObsoleted
                && (existing.OtherHoldNotRuledOut || candidate.OtherHoldNotRuledOut
                    || existing.PatchState == 0 || candidate.PatchState == 0),
        };
    }

    /// <summary>
    /// Whether <paramref name="a"/>'s account of a file comes before <paramref name="b"/>'s:
    /// positive where it does, negative where it does not, and zero only for two accounts
    /// that are the same in every field it reads.
    ///
    /// EVERY KEY IS ONE <see cref="Merge"/> LEAVES ON THE ROW AS IT FOUND IT ON THE ACCOUNT,
    /// which is what makes the row the same in any order: the row is removable only where no
    /// claim is not, it reads applied only where some claim does and that claim then comes
    /// first, and its code and name are its account's own. Do not add as a key the reading
    /// rank below applied, or whether the reads established anything. Merge takes the row's
    /// state and its unreadable flag across all the claims rather than from its account, so
    /// a key on either would compare one claim's field with another's, and the order of the
    /// claims would decide the account again.
    /// </summary>
    private static int Account(RegisteredPackage a, RegisteredPackage b)
    {
        var order = (!a.IsRemovable).CompareTo(!b.IsRemovable);
        if (order != 0) return order;

        order = (ReadingRank(a.PatchState) == AppliedRank).CompareTo(ReadingRank(b.PatchState) == AppliedRank);
        if (order != 0) return order;

        // A lower code or name comes first, and this is only to settle a tie the same way
        // every time.
        order = -StringComparer.OrdinalIgnoreCase.Compare(a.ProductCode, b.ProductCode);
        if (order != 0) return order;

        order = -StringComparer.Ordinal.Compare(a.ProductCode, b.ProductCode);
        if (order != 0) return order;

        order = -StringComparer.OrdinalIgnoreCase.Compare(a.ProductName, b.ProductName);
        if (order != 0) return order;

        return -StringComparer.Ordinal.Compare(a.ProductName, b.ProductName);
    }

    /// <summary>
    /// Which of two patch states is the stronger reading: the higher
    /// <see cref="ReadingRank"/>, and between two states of one rank, the higher number, so
    /// the choice is the same whichever is met first.
    /// </summary>
    private static int ReadingOrder(int a, int b)
    {
        var order = ReadingRank(a).CompareTo(ReadingRank(b));
        return order != 0 ? order : a.CompareTo(b);
    }

    /// <summary>
    /// How strongly a patch state says a product may still need the cached file, for
    /// choosing between two readings of one file: none (0), superseded (2), obsoleted (4),
    /// and any other state, which is read as strongly as applied. That last is the direction
    /// that keeps the missing-files warning: a state that is neither superseded nor
    /// obsoleted takes a row out of the one exemption the warning grants.
    /// </summary>
    private static int ReadingRank(int patchState) => patchState switch
    {
        0 => 0,
        2 => 1,
        4 => 2,
        _ => AppliedRank,
    };

    private const int AppliedRank = 3;

    /// <summary>
    /// What one more claim on a superseded or obsoleted row's file says to the missing-files
    /// warning, where the claim is not a row of its own: a registry package record, the
    /// listing of a product key no installation accounts for, a failed read of the registry
    /// records that may have held such a listing, or an installation that answered, asked by
    /// the patch's code, that it holds the patch. A
    /// stronger reading than the row's (<see cref="ReadingRank"/>) replaces the row's state,
    /// and the row takes the claimant's product code and name where the name read. No state
    /// at all marks the row <see cref="RegisteredPackage.OtherHoldNotRuledOut"/>. Anything
    /// else, and any claim on a row that is not a superseded or obsoleted patch, changes
    /// nothing.
    ///
    /// IT NEVER TOUCHES THE REMOVABLE VERDICT. Every caller has already decided that, and
    /// every row this changes is one the caller has made non-removable or found so. What
    /// it changes is read by the missing-files warning, by the counts of superseded and
    /// obsoleted registrations and as the name the row is listed under, and by nothing that
    /// offers a file.
    /// </summary>
    private static RegisteredPackage Hold(
        RegisteredPackage row, int claimState, string? claimantCode = null, string? claimantName = null)
    {
        if (!row.IsSupersededOrObsoleted) return row;
        if (claimState == 0) return row with { OtherHoldNotRuledOut = true };
        if (ReadingRank(claimState) <= ReadingRank(row.PatchState)) return row;

        return claimantName is not { Length: > 0 } || claimantCode is null
            ? row with { PatchState = claimState }
            : row with { PatchState = claimState, ProductCode = claimantCode, ProductName = claimantName };
    }

    /// <summary>
    /// The real registry fallback: every SID subtree under UserData, read into
    /// <paramref name="claimed"/>, returning how many key reads failed.
    ///
    /// Registry64 is pinned explicitly. Registry.LocalMachine resolves to the
    /// process-bitness view, which redirects to WOW6432Node under an x86 process
    /// and silently misses installer-cache entries written by 64-bit installers.
    /// Pinning to Registry64 keeps the fallback path correct regardless of host
    /// bitness.
    ///
    /// The per-SID and per-key try/catch is deliberate and must not be collapsed
    /// into one outer try: this fallback is the second of the app's two independent
    /// "still needed" sources, and a single try spanning every SID would let one
    /// corrupt subkey or unreadable DACL abandon the entire remaining fallback,
    /// turning every registration only it would have contributed into an orphan
    /// candidate. Scoping the catch to each key read costs one entry per bad key,
    /// never the net.
    ///
    /// EVERY PATH THE REGISTRY RECORDS IS CLAIMED, ON EVERY SCAN, WHATEVER THE API
    /// ENUMERATION RETURNED. While a Windows Installer session is installing a product,
    /// the product's LocalPackage value can be in UserData before the API lists the
    /// product with it, so an enumeration that ran to a clean end can be short of a
    /// cached copy the registry already names. The claim here is what keeps that copy off
    /// the folder walk's candidates. Read only where the API reported itself short, this
    /// fallback would leave such a copy unclaimed, and nothing after it would name it.
    /// </summary>
    private static FallbackRead ReadRegistryFallback(
        Dictionary<string, RegisteredPackage> claimed,
        CancellationToken ct) =>
        ReadRegistryFallback(claimed, runningAccount: null, ct);

    /// <summary>
    /// The registry fallback, read by a process running as <paramref name="runningAccount"/>,
    /// or as an account that was not read where that is null
    /// (<see cref="FallbackRead.RunningAccount"/>).
    /// </summary>
    private static FallbackRead ReadRegistryFallback(
        Dictionary<string, RegisteredPackage> claimed,
        string? runningAccount,
        CancellationToken ct) =>
        ReadRegistryFallback(claimed, runningAccount,
            () => Microsoft.Win32.RegistryKey.OpenBaseKey(
                Microsoft.Win32.RegistryHive.LocalMachine, Microsoft.Win32.RegistryView.Registry64),
            () => Microsoft.Win32.RegistryKey.OpenBaseKey(
                Microsoft.Win32.RegistryHive.Users, Microsoft.Win32.RegistryView.Registry64),
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData", ct);

    /// <summary>
    /// The registry fallback, reading from the roots <paramref name="openMachine"/> and
    /// <paramref name="openUsers"/> open, in place of the machine's and the users' 64-bit
    /// views, and from the key at <paramref name="userDataPath"/> under the first in place of
    /// <c>UserData</c>. Every key under that one is read, whatever its name.
    /// </summary>
    internal static FallbackRead ReadRegistryFallback(
        Dictionary<string, RegisteredPackage> claimed,
        string? runningAccount,
        Func<Microsoft.Win32.RegistryKey> openMachine,
        Func<Microsoft.Win32.RegistryKey> openUsers,
        string userDataPath,
        CancellationToken ct)
    {
        var failures = 0;
        var patchListFailures = 0;
        var productKeys = 0;
        var unclaimedProductFileCodes = new List<string?>();
        var unclaimedPatchFileCodes = new List<string?>();
        var packageRecords = new List<RegistryPackageRecord>();
        var patchListings = new Dictionary<AccountCode, IReadOnlyCollection<string>>();
        var patchesReadAsNotRemovable = new Dictionary<AccountCode, IReadOnlyCollection<string>>();
        var advertisedPatches = new Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?>();
        var productEntries = new List<RegistryProductEntry>();
        var patchKeys = new Dictionary<string, IReadOnlyCollection<string>>(StringComparer.OrdinalIgnoreCase);
        var nonStringValues = 0;
        var unparseableKeyNames = 0;
        var unparseableByAccount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var productCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var productPatchKeys = 0;
        var productPatchRegistrations = 0;
        var patchSets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase);
        var patchCodesByProduct = new Dictionary<string, IReadOnlyCollection<string>?>(
            StringComparer.OrdinalIgnoreCase);
        var cachedPathsByPatchCode = new Dictionary<string, IReadOnlyCollection<string>?>(
            StringComparer.OrdinalIgnoreCase);
        var pathCensus = new PathCensus();

        // Budgeted, because every catch below sits inside a loop bounded by the
        // machine's registered products and patches, and what fails one key read
        // usually fails the subtree: a DACL or a hive problem across UserData is
        // per-key, not per-machine-once. These are real caught exceptions with a
        // stack trace each, so a patch-heavy machine's storm evicts crash.log
        // faster per entry than the scan's synthesised refusals did.
        var failureLog = new PerItemFailureLog("Registry fallback",
            "These add up to the count the scan weighs against its other source: with the "
            + "product enumeration also short of a record, the scan is refused rather than "
            + "reported, unless every one is a program's own patch list (product-patches), "
            + "which records no cached file. Which keys they were is recorded nowhere else.");

        try
        {
            using var hklm = openMachine();
            using var udKey = hklm.OpenSubKeyEarned(userDataPath);
            if (udKey is not null)
            {
                foreach (var sidName in RegistryNames.SubKeysOf(udKey, ct))
                {
                    ct.ThrowIfCancellationRequested();
                    var sidRead = ReadFallbackSid(udKey, sidName, claimed, productCodes, ct, failureLog);
                    failures += sidRead.Failures;
                    patchListFailures += sidRead.PatchListFailures;
                    productKeys += sidRead.ProductKeys;
                    if (sidRead.UnclaimedProductFileCodes is not null)
                        unclaimedProductFileCodes.AddRange(sidRead.UnclaimedProductFileCodes);
                    if (sidRead.UnclaimedPatchFileCodes is not null)
                        unclaimedPatchFileCodes.AddRange(sidRead.UnclaimedPatchFileCodes);
                    if (sidRead.PackageRecords is not null)
                        packageRecords.AddRange(sidRead.PackageRecords);
                    // Keyed by account, so no two subtrees share a key and nothing
                    // is merged.
                    if (sidRead.PatchListings is not null)
                        foreach (var (key, listed) in sidRead.PatchListings)
                            patchListings[key] = listed;
                    if (sidRead.PatchesReadAsNotRemovable is not null)
                        foreach (var (key, notRemovable) in sidRead.PatchesReadAsNotRemovable)
                            patchesReadAsNotRemovable[key] = notRemovable;
                    if (sidRead.ProductEntries is not null)
                        productEntries.AddRange(sidRead.ProductEntries);
                    if (sidRead.PatchKeys is not null)
                        foreach (var (account, keys) in sidRead.PatchKeys)
                            patchKeys[account] = keys;
                    nonStringValues += sidRead.NonStringLocalPackageValues;
                    unparseableKeyNames += sidRead.UnparseableProductKeyNames;
                    if (sidRead.UnparseableProductKeyNames > 0)
                        unparseableByAccount[sidName] = sidRead.UnparseableProductKeyNames;
                    productPatchKeys += sidRead.ProductPatchKeys;
                    productPatchRegistrations += sidRead.ProductPatchRegistrations;
                    pathCensus.Add(sidRead.Paths);
                    // Worsening merge across SID subtrees: one product code can be
                    // registered under several, and whichever subtree the walk
                    // reached first must not settle a disagreement between them.
                    if (sidRead.ProductPatchSets is not null)
                        foreach (var (code, set) in sidRead.ProductPatchSets)
                            patchSets[code] = patchSets.TryGetValue(code, out var seen)
                                ? Worse(seen, set)
                                : set;

                    // The two listings merge on the same rule and for the same reason:
                    // one subtree's complete listing does not make another subtree's
                    // failed one complete, so a reading that established nothing
                    // anywhere leaves the whole entry establishing nothing.
                    if (sidRead.Reach.PatchCodesByProduct is not null)
                        foreach (var (code, held) in sidRead.Reach.PatchCodesByProduct)
                            patchCodesByProduct[code] =
                                patchCodesByProduct.TryGetValue(code, out var seenHeld)
                                    ? MergeEstablishedNames(seenHeld, held)
                                    : held;

                    if (sidRead.Reach.CachedPathsByPatchCode is not null)
                        foreach (var (code, paths) in sidRead.Reach.CachedPathsByPatchCode)
                            cachedPathsByPatchCode[code] =
                                cachedPathsByPatchCode.TryGetValue(code, out var seenPaths)
                                    ? MergeEstablishedNames(seenPaths, paths)
                                    : paths;
                }

                using var users = openUsers();
                ReadEveryAdvertisedPatchList(hklm, users, runningAccount, productEntries, advertisedPatches,
                    failureLog, ct);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Last resort: a failure opening UserData itself or enumerating
            // its SID names (the per-SID reads have their own catches).
            // The crash log preserves a diagnostic trail for reports of
            // missing registered products. Cancellation is excluded:
            // ThrowIfCancellationRequested fires inside this try, so a plain
            // catch would log the user's own Cancel as a fault and swallow the
            // stop the caller is waiting on.
            failures++;
            failureLog.Record(ex, cause: "userdata");
        }
        finally
        {
            // Owed on a cancelled run too, which leaves through the filters above.
            failureLog.WriteClosingEntry();
        }

        return new FallbackRead(failures, productKeys, unclaimedProductFileCodes, unclaimedPatchFileCodes,
            nonStringValues, productCodes, unparseableKeyNames, patchSets,
            productPatchKeys, productPatchRegistrations,
            // Counted off the merged map rather than tallied per SID, for the reason
            // the verdict-unreadable count is: a product registered under two
            // subtrees is one product here and two increments there.
            patchSets.Values.Count(v => v == ProductPatchSet.RemovablePatchPresent),
            patchSets.Values.Count(v => v == ProductPatchSet.Unestablished),
            pathCensus,
            new EstablishedPatchReach(patchCodesByProduct, cachedPathsByPatchCode),
            packageRecords,
            patchListings,
            productEntries,
            patchListFailures,
            patchesReadAsNotRemovable,
            advertisedPatches,
            runningAccount,
            patchKeys,
            unparseableByAccount);
    }

    /// <summary>
    /// Whether a recorded cached file counts as there for the fallback's unclaimed-file
    /// lists: a file was found, or the read was refused or unanswered, which does not show
    /// the file gone. Nothing at the name, a name no file can have and a folder do not
    /// count (<see cref="RecordedCacheFile.Classify"/>).
    /// </summary>
    private static bool IsShownThere(Func<string, (int Error, uint Attributes)> read, string path)
    {
        var (error, attributes) = read(path);
        return RecordedCacheFile.Classify(error, attributes)
            is RecordedFileState.There or RecordedFileState.NotShownGone;
    }

    /// <summary>
    /// Reads one SID subtree's Products and Patches keys into the fallback set.
    /// Each key read is independently guarded so one corrupt entry costs only
    /// itself; see the try/catch rationale at the call site. Cancellation is
    /// re-thrown, never swallowed.
    ///
    /// Returns how many reads failed. Every catch here logs and continues, which
    /// is right (one bad key must not cost the net) but leaves the caller unable
    /// to tell a clean fallback from one that read almost nothing, and the
    /// caller's other source may be short at the same time. The count is what
    /// makes that state visible; see the gate in GetRegisteredPackagesCore.
    ///
    /// The five catches carry a cause apiece. Three of them read a per-entry key
    /// inside a loop (product-patches, product-entry and patch-entry) and two read
    /// the loop's own parent key (products-key and patches-key), and a subtree
    /// problem hits all five with the same exception type and HRESULT, which is
    /// what the budget keys on. Without the causes the first kind past the
    /// budget would swallow the other four, and "the Products key would not
    /// open" and "one patch's key would not read" are the two ends of a
    /// diagnosis. product-patches reads a program's own Patches key, and is the
    /// one failure counted apart as well, in FallbackRead.PatchListFailures.
    ///
    /// Also reports how many entries named a cached file the API's own loop
    /// never claimed and that is not shown to be gone. That half is
    /// answered here, against the real filesystem, because this is the only
    /// place that knows WHICH paths those are: the merge holds one row per path
    /// and nothing downstream can tell which source first put it there. It costs
    /// an attribute read per unclaimed path and nothing per claimed one, so on a
    /// machine whose enumeration reached every product it runs nowhere.
    /// </summary>
    internal static FallbackRead ReadFallbackSid(
        Microsoft.Win32.RegistryKey udKey,
        string sidName,
        Dictionary<string, RegisteredPackage> claimed,
        HashSet<string> productCodes,
        CancellationToken ct,
        PerItemFailureLog failureLog,
        Func<string, (int Error, uint Attributes)>? readRecordedFile = null)
    {
        readRecordedFile ??= RecordedCacheFile.ReadAttributes;

        // This subtree's own tally of how its recorded paths turned out, folded into
        // the run's by the caller.
        var pathCensus = new PathCensus();
        var failures = 0;
        var patchListFailures = 0;
        var productKeys = 0;
        var unclaimedProductFileCodes = new List<string?>();
        var unclaimedPatchFileCodes = new List<string?>();
        var packageRecords = new List<RegistryPackageRecord>();
        var patchListings = new Dictionary<AccountCode, IReadOnlyCollection<string>>();
        var patchesReadAsNotRemovable = new Dictionary<AccountCode, IReadOnlyCollection<string>>();
        var productEntries = new List<RegistryProductEntry>();
        var nonStringValues = 0;
        var unparseableKeyNames = 0;
        var productPatchKeys = 0;
        var productPatchRegistrations = 0;
        var patchSets = new Dictionary<string, ProductPatchSet>(StringComparer.OrdinalIgnoreCase);
        // The two halves of EstablishedPatchReach for this subtree, filled by the two
        // loops below. Both hold null for anything the read could not establish, and
        // a code absent from either is read the same way by the consumer.
        var patchCodesByProduct = new Dictionary<string, IReadOnlyCollection<string>?>(
            StringComparer.OrdinalIgnoreCase);
        var cachedPathsByPatchCode = new Dictionary<string, IReadOnlyCollection<string>?>(
            StringComparer.OrdinalIgnoreCase);

        try
        {
            using var productsKey = udKey.OpenSubKeyEarned($@"{sidName}\Products");
            if (productsKey is not null)
            {
                foreach (var prodGuid in RegistryNames.SubKeysOf(productsKey, ct))
                {
                    ct.ThrowIfCancellationRequested();
                    // Counted from the key list, before anything inside it is
                    // read: a product whose InstallProperties cannot be opened
                    // is still a product this machine has, and the count exists
                    // to be weighed against how many the API enumerated.
                    productKeys++;

                    // Named from the key list for the same reason, and it is the
                    // stronger half: the count can only say the two sources
                    // disagree, where the name says which product the API never
                    // mentioned and can therefore be put to Windows as a question.
                    // Taken before InstallProperties is opened, so a product whose
                    // entry will not read is still a product that can be asked
                    // about.
                    var unpacked = UnpackRegistryProductCode(prodGuid);
                    if (unpacked is not null) productCodes.Add(unpacked);
                    // A key name that is not a packed GUID is the one place the
                    // comparison is blind where a headcount was not: the registry
                    // says this machine has a product and nothing here can turn
                    // the name into a question. Counted, by account, for the
                    // withholdings EnumerationCensus.UnparseableProductKeyNames
                    // describes. Skipping it silently
                    // would let a registry this code cannot read look exactly
                    // like a registry that agreed with the enumeration.
                    else unparseableKeyNames++;

                    // The per-product patch set, read here because this loop is
                    // already standing on the key it lives one level below, so it
                    // costs one key open per product, two where the key is absent,
                    // and no second walk of UserData. Its own try/catch and its own cause: a product whose
                    // patch list will not read is a different diagnosis from one
                    // whose InstallProperties will not, and the budget keys on the
                    // cause string.
                    //
                    // Keyed on the UNPACKED code because that is what every caller
                    // holds; a key name that would not unpack has no code to ask
                    // about and is already counted above as withholding for that
                    // reason.
                    IReadOnlyCollection<string>? entryCodes = null;
                    var hasInstallProperties = true;
                    if (unpacked is not null)
                    {
                        try
                        {
                            var set = ReadProductPatchSet(productsKey, prodGuid,
                                ref productPatchKeys, ref productPatchRegistrations,
                                out var heldCodes, out var patchesKeyPresent, out var notRemovable, ct);
                            entryCodes = heldCodes;
                            patchSets[unpacked] = patchSets.TryGetValue(unpacked, out var existing)
                                ? Worse(existing, set)
                                : set;
                            patchCodesByProduct[unpacked] =
                                patchCodesByProduct.TryGetValue(unpacked, out var seenCodes)
                                    ? MergeEstablishedNames(seenCodes, heldCodes)
                                    : heldCodes;
                            if (patchesKeyPresent && heldCodes is not null)
                                patchListings[new AccountCode(sidName, unpacked)] = heldCodes;
                            if (patchesKeyPresent)
                                patchesReadAsNotRemovable[new AccountCode(sidName, unpacked)] = notRemovable;
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            // ONLY THE PROGRAM'S OWN Patches KEY IS READ IN THE TRY ABOVE, and
                            // a failure there is counted apart as one that can hide no cached
                            // file (FallbackRead.PatchListFailures). A read of anything that
                            // records a path goes in a try of its own, or the files no record
                            // names are offered beside it.
                            failures++;
                            patchListFailures++;
                            // The verdict is written rather than left absent, so a
                            // product whose read threw is on record as unestablished
                            // instead of as a product nobody asked about. An absent
                            // entry and an unestablished one must not be the same
                            // thing to a caller.
                            patchSets[unpacked] = ProductPatchSet.Unestablished;
                            // AND THE CODE LIST GOES WITH IT. A read that threw
                            // established nothing about which patches this product
                            // holds, so as far as anything downstream may assume it
                            // holds any of them.
                            patchCodesByProduct[unpacked] = null;
                            failureLog.Record(ex, cause: "product-patches");
                        }
                    }

                    try
                    {
                        using var ipKey = productsKey.OpenSubKeyEarned($@"{prodGuid}\InstallProperties");
                        hasInstallProperties = ipKey is not null;

                        // Both names are read, and each one present is claimed: see
                        // CachedPackageValueNames for which installation writes which.
                        // The product counts once towards the unclaimed files however
                        // many of its values named one, because that figure is
                        // weighed against a count of products.
                        var unclaimedFileHere = false;
                        foreach (var valueName in CachedPackageValueNames)
                        {
                            if (!TryReadLocalPackage(ipKey, valueName, out var localPkg, ct))
                            {
                                failures++;
                                // The only way this returns false is a value that was
                                // there and was not a string, so the two counters move
                                // together here and nowhere else: everything else
                                // reaching failures is a thrown exception.
                                nonStringValues++;
                                failureLog.Record(UnreadableLocalPackage(valueName),
                                    cause: $"product-{valueName.ToLowerInvariant()}");
                            }
                            else if (localPkg is { Length: > 0 })
                            {
                                var path = NormaliseLocalPackagePath(localPkg, pathCensus);
                                packageRecords.Add(new RegistryPackageRecord(path, IsPatch: false, unpacked, sidName));
                                // Short-circuited on purpose: the disk is asked about
                                // only the paths the API left unclaimed, which is none
                                // of them where the API listed every product the
                                // registry records.
                                if (MergeClaim(claimed, new RegisteredPackage(path, "", ""),
                                        ClaimSource.RegistryFallback)
                                    && IsShownThere(readRecordedFile, path))
                                    unclaimedFileHere = true;
                            }
                        }

                        if (unclaimedFileHere) unclaimedProductFileCodes.Add(unpacked);
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        failures++;
                        failureLog.Record(ex, cause: "product-entry");
                    }

                    if (unpacked is not null)
                        productEntries.Add(
                            new RegistryProductEntry(sidName, unpacked, entryCodes, hasInstallProperties));
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            failures++;
            failureLog.Record(ex, cause: "products-key");
        }

        // THE PATCH KEYS THIS ACCOUNT HOLDS, kept only where the listing below ran to its
        // end, a Patches key that is not there being a listing of none. A throw anywhere
        // in the listing leaves the account with no entry (FallbackRead.PatchKeys).
        var patchKeysListed = new List<string>();
        IReadOnlyDictionary<string, IReadOnlyCollection<string>>? patchKeys = null;

        try
        {
            using var patchesKey = udKey.OpenSubKeyEarned($@"{sidName}\Patches");
            if (patchesKey is not null)
            {
                foreach (var patchGuid in RegistryNames.SubKeysOf(patchesKey, ct))
                {
                    ct.ThrowIfCancellationRequested();

                    // WHICH PATCH THIS IS, TAKEN BEFORE ANYTHING INSIDE THE KEY IS
                    // READ, so a registration whose value will not read is still a
                    // registration this code can name and record its not-knowing
                    // against. A name that will not unpack names no patch to record
                    // anything about, and the consumer's own default answers it: a
                    // code it holds no entry for is a code whose cached file is
                    // unestablished.
                    var patchCode = UnpackRegistryProductCode(patchGuid);
                    if (patchCode is not null) patchKeysListed.Add(patchCode);

                    // THE PATHS THIS PATCH RECORDS FOR ITSELF, one per value name that
                    // holds one, which is what lets a recovered product be judged
                    // against the files its own patches name rather than against every
                    // cached file. Normalised first, because the consumer compares them
                    // against a claimed path and those are normalised too.
                    //
                    // NOT ESTABLISHED UNLESS EVERY VALUE THAT IS THERE NAMES A PATH. A
                    // value that would not read may be recording any path, this one
                    // included, and a value that is there and empty records none, which
                    // EstablishedPatchReach.MustJudge answers by judging against every
                    // path. Either leaves the paths saying nothing, whatever the other
                    // name holds, as a key yielding no path does across account
                    // subtrees in the merge. The flag starts false and only the end of
                    // a read that threw nothing sets it, so every other way through,
                    // the throw included, leaves the paths saying nothing.
                    var recordedPaths = new List<string>(CachedPackageValueNames.Length);
                    var pathsEstablished = false;

                    try
                    {
                        using var patchKey = patchesKey.OpenSubKeyEarned(patchGuid);
                        var anyValueNamesNoPath = false;
                        var unclaimedFileHere = false;
                        foreach (var valueName in CachedPackageValueNames)
                        {
                            if (!TryReadLocalPackage(patchKey, valueName, out var localPkg, ct))
                            {
                                failures++;
                                nonStringValues++;
                                anyValueNamesNoPath = true;
                                failureLog.Record(UnreadableLocalPackage(valueName),
                                    cause: $"patch-{valueName.ToLowerInvariant()}");
                            }
                            else if (localPkg is null)
                            {
                                // Not there at all: the key records nothing under this
                                // name, which leaves the other name's answer standing.
                            }
                            else if (localPkg.Length == 0)
                            {
                                anyValueNamesNoPath = true;
                            }
                            else
                            {
                                var path = NormaliseLocalPackagePath(localPkg, pathCensus);
                                recordedPaths.Add(path);
                                packageRecords.Add(new RegistryPackageRecord(path, IsPatch: true, patchCode, sidName));
                                if (MergeClaim(claimed, new RegisteredPackage(path, "", ""),
                                        ClaimSource.RegistryFallback)
                                    && IsShownThere(readRecordedFile, path))
                                    unclaimedFileHere = true;
                            }
                        }

                        if (unclaimedFileHere) unclaimedPatchFileCodes.Add(patchCode);
                        pathsEstablished = !anyValueNamesNoPath && recordedPaths.Count > 0;
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        failures++;
                        failureLog.Record(ex, cause: "patch-entry");
                    }

                    // RECORDED ON EVERY WAY OUT OF THAT READ AND NOT ONLY ON THE ONE
                    // THAT WORKED, so a registration that threw is on record as
                    // unestablished rather than as a patch nobody asked about. The two
                    // are the same answer to the consumer, and writing it is what keeps
                    // them the same answer if that ever stops being true.
                    if (patchCode is not null)
                    {
                        IReadOnlyCollection<string>? read =
                            pathsEstablished ? recordedPaths : null;
                        cachedPathsByPatchCode[patchCode] =
                            cachedPathsByPatchCode.TryGetValue(patchCode, out var seenPaths)
                                ? MergeEstablishedNames(seenPaths, read)
                                : read;
                    }
                }
            }

            patchKeys = new Dictionary<string, IReadOnlyCollection<string>>(StringComparer.OrdinalIgnoreCase)
            {
                [sidName] = patchKeysListed,
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            failures++;
            failureLog.Record(ex, cause: "patches-key");
        }

        return new FallbackRead(failures, productKeys, unclaimedProductFileCodes, unclaimedPatchFileCodes,
            nonStringValues, null, unparseableKeyNames, patchSets,
            productPatchKeys, productPatchRegistrations,
            Paths: pathCensus,
            Reach: new EstablishedPatchReach(patchCodesByProduct, cachedPathsByPatchCode),
            PackageRecords: packageRecords,
            PatchListings: patchListings,
            ProductEntries: productEntries,
            PatchListFailures: patchListFailures,
            PatchesReadAsNotRemovable: patchesReadAsNotRemovable,
            PatchKeys: patchKeys);
    }

    /// <summary>
    /// Puts the patches Windows Installer lists for a recovered installation into
    /// <paramref name="apiPatchSets"/>, as the product loop does for an enumerated one, so
    /// a recovered product is judged on msi.dll's answers as well as the registry's
    /// listing (<see cref="ProductVerdict"/> takes the worse of the two). A patch whose
    /// Uninstallable answers a value other than "0" marks the product as holding a patch that
    /// could be uninstalled, which holds its superseded patches.
    ///
    /// FOR A PATCH WHOSE UNINSTALLABLE READ FAILS OR ANSWERS AN EMPTY VALUE, THE REGISTRY'S
    /// READING DECIDES (<see cref="RegistryMayStandIn"/>), as in the product loop. The patch
    /// adds nothing where the value the registry read under the installation's own product
    /// key is a zero or absent (<see cref="RegistryAnswersFor"/>), and, for an empty answer
    /// whose State reads applied, where the patch's record is gone while the advertised key
    /// still names it (<see cref="RecordGoneWhileAdvertised"/>). Both take only a pairing in
    /// the installation's own context whose Uninstallable Windows Installer answers from
    /// the registry value under the pairing's account, the local system's for a per-machine
    /// pairing (<see cref="RegistryValueIsTheSource"/>).
    /// For the second, a per-machine pairing is answered whatever its cached file reads,
    /// because Windows Installer answers the same whether the patch's registration is there
    /// or gone. A per-user pairing is answered where Windows Installer answers a path for
    /// the patch's cached file, which shows the registration is there; where that read fails,
    /// answers that the installation holds no record of the patch or answers empty, the patch
    /// marks the product Unestablished. Everywhere else the patch marks the product
    /// Unestablished, as an answer that the record is not there does.
    ///
    /// A WALK THAT IS NOT WHOLE LEAVES THE REGISTRY'S VERDICT STANDING ONLY FOR AN
    /// INSTALLATION WHOSE OWN LISTING NAMES EVERY ROW WINDOWS RETURNED AND IS ALL WINDOWS
    /// INSTALLER'S OWN PATCH LIST READS (<see cref="ListingCoversTheWalk"/>). A walk Windows
    /// refused,
    /// one that never ended and one abandoned after a run of unreadable rows each keep the
    /// rows they returned, and those rows are read as a whole walk's are. A row that did not
    /// read is a patch Windows holds and did not name, so a walk that met one needs an
    /// established listing that names at least one patch however few rows the walk named:
    /// an empty listing says the program holds no patch where Windows has just met one. A
    /// walk refused before it returned or met any row is answered, where
    /// <see cref="ListingCoversTheWalk"/> holds, by the installation's own product key
    /// (<see cref="ReadOwnProductKey"/>) in place of the listing: the
    /// registry's verdict for that key stands, a product key with no <c>Patches</c> key
    /// reading as one that holds no patch. Anything else marks the product Unestablished.
    ///
    /// ITS WALK HAS A RESTART BUDGET OF ITS OWN, AND ITS READS TAKE THE ONE THE RECOVERED
    /// PRODUCTS' READS SHARE (<paramref name="reads"/>). The scan's keyed walks and reads
    /// share one pause budget (<see cref="WalkRestarts.KeyedPauseLimit"/>). A walk or read
    /// here that spent it would leave the walks after it restarting without a pause and the
    /// reads after it read once, and a refusal or a read that does not answer can hold a
    /// file. The walk's budget is not the reads', so a walk that spends its own still leaves
    /// each patch's Uninstallable read made again where it fails. A patch the walk returned
    /// is one Windows Installer lists the installation as holding, so an answer that the
    /// installation holds no record of it is read again too
    /// (<see cref="PropertyRead.StandsWhereListedAsHeld"/>).
    ///
    /// EVERY VERDICT IS ALSO FOLDED INTO <paramref name="butForListings"/> BUT ONE: the
    /// Unestablished folded where <see cref="ListingCoversTheWalk"/> answered no and the rest
    /// of the test for a walk that is not whole answered yes, so that the listing alone left
    /// the set unestablished. That dictionary decides nothing.
    ///
    /// True where it marked the product Unestablished, which
    /// <see cref="EnumerationCensus.RecoveredPatchSetUnestablishedCount"/> counts.
    /// </summary>
    private bool FoldRecoveredPatchSet(
        string productCode,
        string? userSid,
        MsiInstallContext context,
        Dictionary<string, ProductPatchSet> apiPatchSets,
        Dictionary<string, ProductPatchSet> butForListings,
        FallbackRead fallback,
        WalkRestarts reads,
        CancellationToken ct,
        PerItemFailureLog failureLog,
        HashSet<Pairing> judgedPairings)
    {
        var unestablished = false;
        void Fold(ProductPatchSet verdict, bool listingAlone = false)
        {
            unestablished |= verdict == ProductPatchSet.Unestablished;
            FoldVerdict(apiPatchSets, productCode, verdict);
            if (!listingAlone) FoldVerdict(butForListings, productCode, verdict);
        }

        var walk = WalkPatchList(productCode, userSid, context, WalkRestarts.For(ct, WalkPause), ct, failureLog);
        // Each row once: a list that never ended can return the same row up to the index cap.
        var rows = walk.Patches.Distinct().ToList();
        var account = UserDataAccount(userSid, context);
        var listed = OwnListing(fallback.PatchListings, account, productCode);

        if (walk.Refusal is not null || walk.Incomplete)
        {
            var listingCovers = ListingCoversTheWalk(fallback, account, context, productCode, listed);
            var answeredButForListing = rows.Count == 0 && !walk.Incomplete
                ? ReadOwnProductKey(fallback.ProductEntries, account, productCode)
                : NamesEvery(listed, rows.Select(p => p.PatchCode))
                    && (!walk.Incomplete || listed!.Count > 0);
            var answered = listingCovers && answeredButForListing;
            if (!answered) Fold(ProductPatchSet.Unestablished, listingAlone: answeredButForListing);

            // A refusal leaves no breadcrumb of its own where the scan carries on past it.
            if (walk.Refusal is not null)
                failureLog.Record(new InvalidOperationException(
                    $"Patch list refused for recovered product {productCode} (context {context}, " +
                    $"SID {userSid ?? "none"}) after {rows.Count} distinct rows; " +
                    (answered ? "the registry's reading stands." : "its patch set is unestablished."),
                    walk.Refusal), "recovered-refusal");
        }

        foreach (var (patchCode, patchSid, patchContext) in rows)
        {
            ct.ThrowIfCancellationRequested();
            judgedPairings.Add(new Pairing(patchCode, productCode, patchSid, patchContext));
            var uninstallable = GetPatchProperty(
                _msi, patchCode, productCode, patchSid, patchContext, MsiInstallProperty.Uninstallable,
                reads, PropertyRead.StandsWhereListedAsHeld);
            if (PatchSetAnswer(uninstallable) is { } answer)
                Fold(answer);
            // The record's value answers first; State is read only where it does not, and
            // only for an empty answer, and the cached file only for a per-user pairing
            // whose record is gone, the reads sharing one pause budget.
            else if (!RegistryMayStandIn(uninstallable)
                     || !(RegistryAnswersFor(fallback.PatchesReadAsNotRemovable, productCode, context,
                              patchCode, patchSid, patchContext)
                          || (AnsweredEmpty(uninstallable)
                              && AnsweredApplied(GetPatchProperty(_msi, patchCode, productCode, patchSid,
                                  patchContext, MsiInstallProperty.State, reads,
                                  PropertyRead.StandsWhereListedAsHeld))
                              && RecordGoneWhileAdvertised(fallback, productCode, context,
                                  patchCode, patchSid, patchContext)
                              && (IsPerMachine(patchSid, patchContext)
                                  || AnsweredAPath(GetPatchProperty(_msi, patchCode, productCode, patchSid,
                                      patchContext, MsiInstallProperty.LocalPackage, reads,
                                      PropertyRead.StandsWhereListedAsHeld))))))
                Fold(ProductPatchSet.Unestablished);
        }

        return unestablished;
    }

    /// <summary>
    /// Whether <paramref name="listed"/> is an established listing naming every one of
    /// <paramref name="patchCodes"/>.
    /// </summary>
    internal static bool NamesEvery(IReadOnlyCollection<string>? listed, IEnumerable<string> patchCodes) =>
        listed is not null
        && patchCodes.All(code => listed.Contains(code, StringComparer.OrdinalIgnoreCase));

    /// <summary>
    /// Whether every patch the advertised key of <paramref name="productCode"/> under
    /// <paramref name="account"/> in <paramref name="source"/> lists
    /// (<see cref="FallbackRead.AdvertisedPatches"/>) is
    /// named in <paramref name="listed"/>, the installation's listing under that account,
    /// which is null where that listing was not established or the product key has no
    /// <c>Patches</c> key. False where the advertised list was not read.
    ///
    /// WINDOWS INSTALLER LISTS SUCH A PRODUCT'S PATCHES FROM BOTH KEYS: the values of the
    /// advertised product key's <c>Patches</c> key, its applied patches, and the subkeys of
    /// <c>UserData\{account}\Products\{product}\Patches</c>. So a listing read from the
    /// second stands in for the patches Windows did not return only where the first names
    /// none it leaves out. A product whose two keys disagree holds a patch the listing
    /// cannot answer for, and its superseded patches are held back.
    /// </summary>
    internal static bool AdvertisedPatchesListed(
        IReadOnlyDictionary<AdvertisedListKey, IReadOnlyCollection<string>?>? advertisedPatches,
        AdvertisedPatchesSource source,
        string account,
        string productCode,
        IReadOnlyCollection<string>? listed) =>
        advertisedPatches is not null
        && advertisedPatches.TryGetValue(new AdvertisedListKey(source, account, productCode), out var advertised)
        && advertised is not null
        && advertised.All(code => listed?.Contains(code, StringComparer.OrdinalIgnoreCase) == true);

    /// <summary>
    /// Where Windows Installer's own patch list for an installation reads the patches it
    /// holds applied, beside the subkeys of the installation's
    /// <c>UserData\{account}\Products\{product}\Patches</c> key
    /// (<see cref="AdvertisedPatchesSourceFor"/>).
    /// </summary>
    internal enum AdvertisedPatchesSource
    {
        /// <summary>
        /// No other key: the <c>UserData</c> listing is all the patch list reads.
        /// </summary>
        None,

        /// <summary>
        /// The machine's <c>SOFTWARE\Classes\Installer\Products\{product}\Patches</c>.
        /// </summary>
        Machine,

        /// <summary>
        /// The running account's own
        /// <c>Software\Microsoft\Installer\Products\{product}\Patches</c>, in its hive.
        /// </summary>
        RunningAccountHive,

        /// <summary>
        /// The machine's
        /// <c>SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\{account}\Installer\Products\{product}\Patches</c>.
        /// </summary>
        Managed,

        /// <summary>
        /// Which keys the patch list reads is not established, and the listing answers for
        /// nothing.
        /// </summary>
        Unestablished,
    }

    /// <summary>
    /// Where Windows Installer's patch list for an installation under
    /// <paramref name="account"/>, its <see cref="UserDataAccount"/>, in
    /// <paramref name="context"/>, reads the patches it holds applied, for a process running
    /// as <paramref name="runningAccount"/> (null where that was not read).
    ///
    /// WHICH KEYS WINDOWS INSTALLER READS TURNS ON THE CONTEXT AND ON WHOSE THE PROGRAM IS.
    /// For a per-machine installation it reads the values of the machine's advertised
    /// <c>Patches</c> key, the patches applied, beside the <c>UserData</c> key's subkeys.
    /// For a per-user unmanaged installation of the account the calling process runs as, it
    /// reads that account's own advertised <c>Patches</c> key, in the account's hive, in the
    /// same way. For a per-user unmanaged installation of any other account it reads the
    /// <c>UserData</c> key alone. A process running as the local system is another account
    /// to every user's installation. For a per-user managed installation it reads the
    /// values of the account's advertised <c>Patches</c> key under the machine's
    /// <c>Installer\Managed</c> key beside the <c>UserData</c> key's subkeys, for whichever
    /// account asks.
    ///
    /// A per-user installation under the local system's account is
    /// <see cref="AdvertisedPatchesSource.Unestablished"/>, and so is any per-user unmanaged
    /// installation where the running account was not read, the running account's own
    /// installation where that account is not spelled as one (<see cref="IsAccount"/>), a
    /// per-machine installation under any account but the local system's, and any
    /// installation with no account.
    ///
    /// THIS IS THE ONE PLACE THE RULE IS WRITTEN. <see cref="ReadEveryAdvertisedPatchList"/>
    /// reads the keys it names, and <see cref="ListingCoversTheWalk"/> compares a listing
    /// with what was read from the key it names, so the scan cannot read one key and judge
    /// against another. Do not name a key here that Windows Installer does not read, nor
    /// leave out one it does: the scan would then take a listing that is not all the list
    /// reads as the whole list.
    /// </summary>
    internal static AdvertisedPatchesSource AdvertisedPatchesSourceFor(
        string? account, MsiInstallContext context, string? runningAccount)
    {
        if (account is null) return AdvertisedPatchesSource.Unestablished;

        var localSystem = string.Equals(account, LocalSystemAccount, StringComparison.OrdinalIgnoreCase);
        if (context == MsiInstallContext.Machine)
            return localSystem ? AdvertisedPatchesSource.Machine : AdvertisedPatchesSource.Unestablished;

        if (context == MsiInstallContext.UserManaged)
            return IsAccount(account) && !localSystem
                ? AdvertisedPatchesSource.Managed
                : AdvertisedPatchesSource.Unestablished;

        if (context != MsiInstallContext.UserUnmanaged || runningAccount is null || localSystem)
            return AdvertisedPatchesSource.Unestablished;

        if (!string.Equals(account, runningAccount, StringComparison.OrdinalIgnoreCase))
            return AdvertisedPatchesSource.None;

        return IsAccount(runningAccount)
            ? AdvertisedPatchesSource.RunningAccountHive
            : AdvertisedPatchesSource.Unestablished;
    }

    /// <summary>
    /// Whether <paramref name="listed"/>, the registry's listing of an installation's
    /// patches under <paramref name="account"/>, its <see cref="UserDataAccount"/>, names
    /// every patch Windows Installer's own patch list for that installation reads from any
    /// other key (<see cref="AdvertisedPatchesSourceFor"/>). Where it does, the listing is
    /// all that list could have returned. False where the other key's list was not read.
    /// </summary>
    internal static bool ListingCoversTheWalk(
        FallbackRead fallback,
        string? account,
        MsiInstallContext context,
        string productCode,
        IReadOnlyCollection<string>? listed) =>
        AdvertisedPatchesSourceFor(account, context, fallback.RunningAccount) switch
        {
            AdvertisedPatchesSource.None => true,
            AdvertisedPatchesSource.Unestablished => false,
            var source => AdvertisedPatchesListed(fallback.AdvertisedPatches, source, account!, productCode, listed),
        };

    /// <summary>
    /// The contexts a product key under a <c>UserData</c> account subtree can be an
    /// installation in. The subtree does not say which, so the reader reads the advertised
    /// key each of them names (<see cref="ReadEveryAdvertisedPatchList"/>).
    /// </summary>
    private static readonly MsiInstallContext[] ContextsOfAProductKey =
    [
        MsiInstallContext.Machine, MsiInstallContext.UserUnmanaged, MsiInstallContext.UserManaged,
    ];

    /// <summary>
    /// Reads the advertised patch lists the scan compares a listing with
    /// (<see cref="ListingCoversTheWalk"/>) into <paramref name="advertisedPatches"/>: for
    /// each product key in <paramref name="productEntries"/>, from every key
    /// <see cref="AdvertisedPatchesSourceFor"/> names for an installation under that key's
    /// account, for a process running as <paramref name="runningAccount"/>.
    /// Each source's products key is <see cref="AdvertisedProductsKey"/>. A product key
    /// under an account no source is named for gets no entry.
    ///
    /// Each key is read by itself: a key that will not open, or reads that stop on any
    /// other failure, leave the products not yet read with no entry, which every reader
    /// takes as a list that was not read. A failure is written to
    /// <paramref name="failureLog"/> under its own cause and not counted among the
    /// fallback's failures: these keys record no cached file.
    /// </summary>
    internal static void ReadEveryAdvertisedPatchList(
        Microsoft.Win32.RegistryKey machine,
        Microsoft.Win32.RegistryKey users,
        string? runningAccount,
        IReadOnlyList<RegistryProductEntry> productEntries,
        Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?> advertisedPatches,
        PerItemFailureLog? failureLog,
        CancellationToken ct)
    {
        var keys = productEntries
            .SelectMany(entry => ContextsOfAProductKey
                .Select(context => AdvertisedPatchesSourceFor(entry.Account, context, runningAccount))
                .Select(source => (Source: source,
                    Account: source == AdvertisedPatchesSource.RunningAccountHive ? runningAccount! : entry.Account,
                    Entry: entry))
                .Where(read => AdvertisedProductsKey(read.Source, read.Account) is not null))
            .GroupBy(read => (read.Source, Account: read.Account.ToUpperInvariant()));

        foreach (var key in keys)
        {
            var (hive, path) = AdvertisedProductsKey(key.Key.Source, key.First().Account)!.Value;
            try
            {
                using var products = (hive == AdvertisedHive.Machine ? machine : users).OpenSubKeyEarned(path);
                ReadAdvertisedPatchLists(products, key.Key.Source, key.Select(read => read.Entry).Distinct().ToList(),
                    advertisedPatches, failureLog, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                failureLog?.Record(ex, cause: "advertised-patches");
            }
        }
    }

    /// <summary>
    /// Which hive an advertised products key is in (<see cref="AdvertisedProductsKey"/>).
    /// </summary>
    internal enum AdvertisedHive { Machine, Users }

    /// <summary>
    /// The products key <paramref name="source"/> names for <paramref name="account"/>: the
    /// machine's <c>SOFTWARE\Classes\Installer\Products</c>, the account's own
    /// <c>Software\Microsoft\Installer\Products</c> under the hive of every loaded account,
    /// or the machine's <c>Installer\Managed\{account}\Installer\Products</c>. Null for a
    /// source that names no key, and for an account that is not spelled as one
    /// (<see cref="IsAccount"/>) where the key's path holds it.
    /// </summary>
    internal static (AdvertisedHive Hive, string Path)? AdvertisedProductsKey(
        AdvertisedPatchesSource source, string account) => source switch
    {
        AdvertisedPatchesSource.Machine => (AdvertisedHive.Machine, @"SOFTWARE\Classes\Installer\Products"),
        AdvertisedPatchesSource.RunningAccountHive when IsAccount(account) =>
            (AdvertisedHive.Users, $@"{account}\Software\Microsoft\Installer\Products"),
        AdvertisedPatchesSource.Managed when IsAccount(account) =>
            (AdvertisedHive.Machine,
                $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\Managed\{account}\Installer\Products"),
        _ => null,
    };

    /// <summary>
    /// Reads <see cref="ReadAdvertisedPatches"/> under <paramref name="advertisedProducts"/>
    /// for each product key in <paramref name="productEntries"/> into
    /// <paramref name="advertisedPatches"/>, keyed by <paramref name="source"/>. Reads
    /// nothing where <paramref name="advertisedProducts"/> is null, a key that is not there.
    /// </summary>
    internal static void ReadAdvertisedPatchLists(
        Microsoft.Win32.RegistryKey? advertisedProducts,
        AdvertisedPatchesSource source,
        IReadOnlyList<RegistryProductEntry> productEntries,
        Dictionary<AdvertisedListKey, IReadOnlyCollection<string>?> advertisedPatches,
        PerItemFailureLog? failureLog,
        CancellationToken ct)
    {
        if (advertisedProducts is null) return;

        foreach (var entry in productEntries)
        {
            ct.ThrowIfCancellationRequested();
            advertisedPatches[new AdvertisedListKey(source, entry.Account, entry.Code)] =
                ReadAdvertisedPatches(advertisedProducts, entry.Code, ct, failureLog);
        }
    }

    /// <summary>
    /// The patch codes the advertised key of <paramref name="productCode"/> lists as value
    /// names of its <c>Patches</c> key, under <paramref name="advertisedProducts"/>, the
    /// machine's <c>Classes\Installer\Products</c> key, an account's own
    /// <c>Software\Microsoft\Installer\Products</c> key, the machine's
    /// <c>Installer\Managed\{account}\Installer\Products</c> key or a key standing in for
    /// one. Empty where the
    /// product key has no <c>Patches</c> key. Null where the product key is not there, which
    /// leaves the list unread for a product whose records the registry holds; where either
    /// key will not open
    /// or the values will not list; where the code will not pack; and where a value name is
    /// neither a packed code nor the key's own <c>Patches</c> list or default value. A failure
    /// to read is written to <paramref name="failureLog"/> where one is given.
    /// </summary>
    internal static IReadOnlyCollection<string>? ReadAdvertisedPatches(
        Microsoft.Win32.RegistryKey advertisedProducts, string productCode, CancellationToken ct,
        PerItemFailureLog? failureLog = null)
    {
        if (PackRegistryCode(productCode) is not { } packed) return null;

        try
        {
            using var product = advertisedProducts.OpenSubKeyEarned(packed);
            if (product is null) return null;

            using var patches = product.OpenSubKeyEarned("Patches");
            if (patches is null) return Array.Empty<string>();

            var codes = new List<string>();
            foreach (var name in RegistryNames.ValuesOf(patches, ct))
            {
                if (name.Length == 0 || name.Equals("Patches", StringComparison.OrdinalIgnoreCase)) continue;
                if (UnpackRegistryProductCode(name) is not { } code) return null;
                codes.Add(code);
            }

            return codes;
        }
        catch (Exception ex) when (ex is IOException or System.Security.SecurityException
                                       or UnauthorizedAccessException)
        {
            failureLog?.Record(ex, cause: "advertised-patches");
            return null;
        }
    }

    /// <summary>
    /// What one patch's Uninstallable answer says about its product's patch set: a
    /// positive "0" that this patch cannot be uninstalled, any other value that it can,
    /// and null for a read that failed or an empty value, which says neither.
    ///
    /// AN EMPTY VALUE IS NO ANSWER, NOT A CLEAN ONE. Comparing against "0" alone would
    /// read an absent property as a patch that can be uninstalled, and comparing against
    /// anything but "0" alone would read it as one that cannot.
    /// </summary>
    internal static ProductPatchSet? PatchSetAnswer(PropertyRead uninstallable) =>
        uninstallable.Unreadable || uninstallable.Value.Length == 0 ? null
        : uninstallable.Value == "0" ? ProductPatchSet.AllNonRemovable
        : ProductPatchSet.RemovablePatchPresent;

    /// <summary>
    /// Whether a patch's State read answered "1", applied.
    /// </summary>
    internal static bool AnsweredApplied(PropertyRead state) => !state.Unreadable && state.Value == "1";

    /// <summary>
    /// Whether a patch's <c>LocalPackage</c> read answered a path, which is Windows
    /// Installer's answer that the patch's registration is there.
    /// </summary>
    internal static bool AnsweredAPath(PropertyRead localPackage) =>
        !localPackage.Unreadable && localPackage.Value.Length > 0;

    /// <summary>
    /// Whether a pairing is per machine: in the per-machine context, with no account.
    /// </summary>
    internal static bool IsPerMachine(string? sid, MsiInstallContext context) =>
        context == MsiInstallContext.Machine && sid is null;

    /// <summary>
    /// Whether a property read answered, with an empty value. A read that failed carries an
    /// empty value too, and answers false.
    /// </summary>
    internal static bool AnsweredEmpty(PropertyRead read) => !read.Unreadable && read.Value.Length == 0;

    /// <summary>
    /// Whether the registry may answer for <paramref name="uninstallable"/>, an Uninstallable
    /// read that gave no answer (<see cref="PatchSetAnswer"/>): where the read failed, and
    /// where it gave an empty value. Windows Installer answers an empty value where the
    /// patch's record holds no <c>Uninstallable</c> value, and where the record is gone
    /// while the advertised key still names the patch, and it refuses to uninstall the patch
    /// in both, so the registry's reading of the record says which it is
    /// (<see cref="RegistryShowsNotRemovable"/>). An answer that the record or its product is
    /// not there (<see cref="PropertyRead.NotRegistered"/>) is not answered for.
    /// </summary>
    internal static bool RegistryMayStandIn(PropertyRead uninstallable) =>
        !uninstallable.NotRegistered && (uninstallable.Unreadable || uninstallable.Value.Length == 0);

    /// <summary>
    /// Whether the registry's reading of <paramref name="productCode"/>'s patch set
    /// answers for <paramref name="patchCode"/>, a patch whose Uninstallable read gave no
    /// answer (<see cref="RegistryMayStandIn"/>). True only where the installation and the
    /// pairing are in one context, the pairing is one whose Uninstallable Windows Installer
    /// answers from the registry value under the pairing's account, the local system's for a
    /// per-machine pairing (<see cref="RegistryValueIsTheSource"/>), and the registry's read of the
    /// installation's own product key took that patch's <c>Uninstallable</c> as a zero or
    /// found it absent (<see cref="FallbackRead.PatchesReadAsNotRemovable"/>).
    ///
    /// FOR A PER-MACHINE PAIRING AND FOR A PER-USER ONE, MANAGED OR NOT, WINDOWS INSTALLER
    /// ANSWERS UNINSTALLABLE FROM THE REGISTRY VALUE <see cref="ReadProductPatchSet"/> READS:
    /// <c>UserData\{account}\Products\{product}\Patches\{patch}\Uninstallable</c>, read
    /// in the calling process, the account being the local system's for a per-machine
    /// pairing and the user's own for a per-user one. A zero or an absent value read there
    /// is a patch Windows Installer will not uninstall. A patch the listing names whose value was not read
    /// is not answered for: a key gone by the time it was opened, and every patch after the
    /// first that can be uninstalled, where the registry's verdict for the product holds its
    /// superseded patches already.
    ///
    /// Do not widen this to a pairing whose Uninstallable Windows Installer answers from
    /// anywhere else: a value that is not the source of the answer cannot stand in for it.
    /// Do not test it against the listing either: the listing names patches whose value was
    /// never read.
    /// </summary>
    internal static bool RegistryAnswersFor(
        IReadOnlyDictionary<AccountCode, IReadOnlyCollection<string>>? patchesReadAsNotRemovable,
        string productCode,
        MsiInstallContext installationContext,
        string patchCode,
        string? patchSid,
        MsiInstallContext patchContext) =>
        installationContext == patchContext
        && RegistryValueIsTheSource(patchSid, patchContext)
        && OwnListing(patchesReadAsNotRemovable, UserDataAccount(patchSid, patchContext), productCode)
            ?.Contains(patchCode, StringComparer.OrdinalIgnoreCase) == true;

    /// <summary>
    /// Whether the registry shows that Windows Installer will not uninstall
    /// <paramref name="patchCode"/> on <paramref name="productCode"/>, a patch whose
    /// Uninstallable read gave no answer (<see cref="RegistryMayStandIn"/>): its record's
    /// value reads as a zero or is absent (<see cref="RegistryAnswersFor"/>), or, for a patch
    /// Windows Installer answers is applied (<paramref name="applied"/>), its record is gone
    /// while the advertised key Windows Installer lists the program's applied patches from
    /// still names it (<see cref="RecordGoneWhileAdvertised"/>).
    ///
    /// A managed per-user program is treated as an unmanaged one where the patch's
    /// <c>Uninstallable</c> is zero or absent, and where its record is gone and its
    /// registration is not: Windows Installer refuses to uninstall the patch, and a repair of
    /// the program succeeds with the cached file of a patch it supersedes absent.
    ///
    /// THIS FUNCTION DOES NOT CHECK THE PATCH'S REGISTRATION: <paramref name="applied"/> says
    /// only that Windows Installer answered the pairing's Uninstallable empty and its State
    /// applied, and the caller makes the rest true. The product loop passes it for a pairing
    /// whose cached file read a path, which shows the registration is there, and for a
    /// per-machine pairing whose registration the registry shows gone
    /// (<see cref="RegistrationHasGone"/>); for a per-user pairing whose cached file did not
    /// read it passes false. <see cref="FoldRecoveredPatchSet"/> does not call this function:
    /// it asks <see cref="RegistryAnswersFor"/> and <see cref="RecordGoneWhileAdvertised"/>
    /// itself, and for a per-user pairing reads the cached file once
    /// <see cref="RecordGoneWhileAdvertised"/> answers yes. A caller passing
    /// <paramref name="applied"/> for a per-user pairing shows its registration is there first.
    /// </summary>
    internal static bool RegistryShowsNotRemovable(
        FallbackRead fallback,
        string productCode,
        MsiInstallContext installationContext,
        string patchCode,
        string? patchSid,
        MsiInstallContext patchContext,
        bool applied) =>
        RegistryAnswersFor(fallback.PatchesReadAsNotRemovable, productCode, installationContext,
            patchCode, patchSid, patchContext)
        || (applied && RecordGoneWhileAdvertised(fallback, productCode, installationContext,
            patchCode, patchSid, patchContext));

    /// <summary>
    /// Whether the registry read the installation's own listing of its patches under the
    /// pairing's account, the listing leaves <paramref name="patchCode"/> out, and the
    /// advertised key <see cref="AdvertisedPatchesSourceFor"/> names for the installation
    /// was read and lists it. True only where the installation and the pairing are in one
    /// context and the pairing is one whose Uninstallable Windows Installer answers from the
    /// registry value under the pairing's account, the local system's for a per-machine
    /// pairing (<see cref="RegistryValueIsTheSource"/>).
    ///
    /// WINDOWS INSTALLER REFUSES TO UNINSTALL AN APPLIED PATCH WHOSE RECORD IS GONE: it says
    /// the patch was not applied with Windows Installer 3.0, and a repair of the program
    /// treats the program's superseded patches as it does where the applied patch's
    /// <c>Uninstallable</c> is zero. Its answer to State still reads applied, from the
    /// advertised key. For a program installed for the whole PC the same holds where the
    /// patch's registration, which records its cached file, is gone too: Windows Installer
    /// then answers that it holds no record of that file and still answers State as applied. A listing that was not read, an advertised list that was not read, or
    /// a source that is not established answers false.
    /// </summary>
    internal static bool RecordGoneWhileAdvertised(
        FallbackRead fallback,
        string productCode,
        MsiInstallContext installationContext,
        string patchCode,
        string? patchSid,
        MsiInstallContext patchContext)
    {
        if (installationContext != patchContext || !RegistryValueIsTheSource(patchSid, patchContext))
            return false;

        var account = UserDataAccount(patchSid, patchContext);
        if (account is null
            || OwnListing(fallback.PatchListings, account, productCode) is not { } listed
            || listed.Contains(patchCode, StringComparer.OrdinalIgnoreCase))
            return false;

        var source = AdvertisedPatchesSourceFor(account, patchContext, fallback.RunningAccount);
        return source is AdvertisedPatchesSource.Machine or AdvertisedPatchesSource.RunningAccountHive
                   or AdvertisedPatchesSource.Managed
               && fallback.AdvertisedPatches is not null
               && fallback.AdvertisedPatches.TryGetValue(
                   new AdvertisedListKey(source, account, productCode), out var advertised)
               && advertised is not null
               && advertised.Contains(patchCode, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Whether a pairing of a patch in <paramref name="patchContext"/> under
    /// <paramref name="patchSid"/> is one whose Uninstallable Windows Installer answers from
    /// the <c>Uninstallable</c> value under the pairing's account in the registry: a
    /// per-machine pairing, with no account, or a per-user pairing, managed or not, under a
    /// user's account, which the local system's is not. What Windows Installer does with a
    /// managed per-user program's patches on removal and repair is at
    /// <see cref="RegistryShowsNotRemovable"/>. <see cref="RegistryAnswersFor"/>,
    /// <see cref="RecordGoneWhileAdvertised"/> and <see cref="OwnRecordHoldsNoUninstallable"/>
    /// ask this.
    /// </summary>
    internal static bool RegistryValueIsTheSource(string? patchSid, MsiInstallContext patchContext) =>
        IsPerMachine(patchSid, patchContext)
        || ((patchContext is MsiInstallContext.UserUnmanaged or MsiInstallContext.UserManaged)
            && IsAccount(patchSid)
            && !string.Equals(patchSid, LocalSystemAccount, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// The <c>Uninstallable</c> value of an opened patch key, where it is a <c>REG_DWORD</c>
    /// that reads, and null for anything else. <see cref="ReadProductPatchSet"/> reads it
    /// here.
    /// </summary>
    private static int? UninstallableOf(Microsoft.Win32.RegistryKey patchKey) =>
        RegistryData.ValueOf(patchKey, "Uninstallable") is int uninstallable ? uninstallable : null;

    /// <summary>
    /// One pairing of an enumerated product and a patch whose Uninstallable read gave no
    /// answer in the product loop, kept until the registry fallback has read the record
    /// that can answer for it (<see cref="RegistryShowsNotRemovable"/>).
    /// <paramref name="Applied"/> is whether Windows Installer answered the pairing's State
    /// as applied. <paramref name="Lost"/> is the patch's lost cached-file record where
    /// Windows Installer answered no record of it, and the answer stands only where the
    /// registry shows that registration gone (<see cref="RegistrationHasGone"/>).
    /// </summary>
    private readonly record struct UnansweredPairing(
        string ProductCode,
        MsiInstallContext Context,
        string PatchCode,
        string? PatchSid,
        MsiInstallContext PatchContext,
        bool Applied,
        LostPatchRecord? Lost = null);

    /// <summary>
    /// The patch codes the product key under <paramref name="account"/>, a
    /// <see cref="UserDataAccount"/> answer, lists under its own <c>Patches</c> key, or null
    /// where that listing was not established or the account is null. A listing under
    /// another account does not answer for this one.
    /// </summary>
    internal static IReadOnlyCollection<string>? OwnListing(
        IReadOnlyDictionary<AccountCode, IReadOnlyCollection<string>>? patchListings,
        string? account,
        string productCode) =>
        account is not null
        && patchListings is not null
        && patchListings.TryGetValue(new AccountCode(account, productCode), out var listed)
            ? listed
            : null;

    /// <summary>
    /// Whether the registry read a product key for <paramref name="productCode"/> under
    /// <paramref name="account"/>, a <see cref="UserDataAccount"/> answer. False where the
    /// account is null.
    /// </summary>
    internal static bool ReadOwnProductKey(
        IReadOnlyList<RegistryProductEntry>? productEntries,
        string? account,
        string productCode)
    {
        if (account is null || productEntries is null) return false;

        var own = new AccountCode(account, productCode);
        return productEntries.Any(entry => new AccountCode(entry.Account, entry.Code).Equals(own));
    }

    /// <summary>
    /// One product's patch-set verdict, unioned across the sources that can see its
    /// patches. Every source can only ADD a patch to the set, so unioning costs reads
    /// and can only ever withhold more.
    ///
    /// THE REGISTRY AND THE API ARE TWO SEPARATE READINGS, SO THE SET DOES NOT REST ON
    /// ONE. The registry side is the product's own <c>Patches</c> key, listed by
    /// <see cref="RegistryNames.SubKeysOf"/> separately from Windows Installer's
    /// enumeration, so a fault in that enumeration does not reach it. The API side is
    /// the same pairings the product loop already read, so it costs nothing and it
    /// catches a patch the registry's own key does not list. A product the enumeration
    /// missed and the recovery found has its API side from a walk of each recovered
    /// installation's own patches (<see cref="FoldRecoveredPatchSet"/>).
    ///
    /// ONE KIND OF PAIRING RESTS ON THE REGISTRY ALONE: one whose Uninstallable read failed
    /// or answered empty (<see cref="RegistryMayStandIn"/>), where the registry shows that
    /// Windows Installer will not uninstall the patch
    /// (<see cref="RegistryShowsNotRemovable"/>). Such a pairing adds nothing to the API
    /// side. Every other pairing whose read gave no answer marks its product Unestablished
    /// there.
    ///
    /// AN ABSENT REGISTRY ENTRY IS AN INABILITY AND AN ABSENT API ENTRY IS NOT, which
    /// looks inconsistent and is the point. The registry walk visits every product key
    /// on the machine and writes a verdict for each, so a product missing from it is a
    /// product the walk could not account for. The API map is built only from patches
    /// the loop actually read, so a product missing from it is usually a product with
    /// no patches, which is not a failure to establish anything. A product with no
    /// registry entry therefore withholds, and in production that is either a machine
    /// whose <c>UserData</c> would not open at all, which the degraded-sources gate
    /// also sees, or a test that supplied no patch sets.
    /// </summary>
    internal static ProductPatchSet ProductVerdict(
        string productCode,
        IReadOnlyDictionary<string, ProductPatchSet>? registryPatchSets,
        IReadOnlyDictionary<string, ProductPatchSet> apiPatchSets)
    {
        var fromRegistry = registryPatchSets is not null
            && registryPatchSets.TryGetValue(productCode, out var r)
                ? r
                : ProductPatchSet.Unestablished;

        return apiPatchSets.TryGetValue(productCode, out var a)
            ? Worse(fromRegistry, a)
            : fromRegistry;
    }

    /// <summary>
    /// Withholds every still-removable path that any product could roll back onto.
    ///
    /// THE PATCH WHOSE REMOVABILITY COUNTS IS THE SUPERSEDING ONE. A rule reading the
    /// SUPERSEDED patch's own removability asks the wrong patch. Uninstalling patch C
    /// with the superseded patches' cached files present rolls a product back one
    /// step correctly; with those files missing it goes all the way to the unpatched
    /// base, discards both patches and reports success, and the log carries Windows
    /// looking for the absent files by name. So removing a superseded patch's cached
    /// file can silently cost somebody a security update, in exactly the operation
    /// Microsoft always named as the reason the file is cached.
    ///
    /// SO THE CONDITION IS ABOUT THE PRODUCT AND ABOUT EVERY PRODUCT. A superseded
    /// patch is cached once and registered once per product it applies to, and its one
    /// file is shared by all of them, so a rollback on ANY of those products reaches
    /// for it. A condition holding only for the product a loop happened to be standing
    /// in would offer a file that a second product's removable patch can still need,
    /// and a cached patch file can carry several registrations across more than one
    /// product.
    ///
    /// THE PRODUCTS ARE UNIONED TOO, not just the patches. The claims name the
    /// products the enumeration reached; route A names products it never returned;
    /// the patch file's own declared targets name products no enumeration on the
    /// machine has to have mentioned at all; and the fourth source is the products the
    /// enumeration lost and the registry comparison then recovered by name. A product
    /// any of the four names is a product the condition has to hold for.
    ///
    /// THE THIRD SOURCE NAMES A PRODUCT ROUTE A CANNOT SEE AND THAT CARRIES NO CLAIM
    /// FOR THIS PATH. Do not drop it: without it such a product is not in the set, its
    /// removable patch is not seen, and this condition can answer AllNonRemovable for
    /// a file that product can still reach for. The per-pairing pass below asks a
    /// product whether it holds the patch and can uninstall it, which is a different
    /// question and does not stand in for this one.
    ///
    /// THE FOURTH SOURCE IS A PRODUCT THE MACHINE-WIDE ENUMERATION NEVER RETURNED AND
    /// THE REGISTRY COMPARISON RECOVERED BY NAME, and it is handed to this condition as
    /// well as to the per-pairing pass. On a machine holding the same program twice
    /// with a patch applied to the second copy by name, that copy is the product that
    /// could roll back onto the file, and the per-pairing pass asking it whether it
    /// holds the patch answers the other question.
    ///
    /// AND THAT SOURCE IS THE ONE THAT IS NARROWED, which none of the other three is.
    /// The other three name a product BECAUSE of this path: a claim on it, a route A
    /// pairing for one of its codes, or the patch file naming the product as a target.
    /// The recovered products are named by the machine and not by the path, so unioning
    /// them everywhere keeps back every superseded patch on such a machine rather than
    /// the files at risk on it. <see cref="EstablishedPatchReach"/> is where a recovered
    /// product's own registry records are asked which files it could reach for, and
    /// where anything unestablished puts it back into every path.
    ///
    /// IT IS NOT A STATEMENT ABOUT THE FUTURE, and no copy may say it is: the
    /// condition is read here and re-read at act time, and a patch that is
    /// non-removable today can be replaced tomorrow by one that is not.
    /// </summary>
    private static void JudgeAndWithholdAgainstEveryProductPatchSet(
        Dictionary<string, RegisteredPackage> claimed,
        List<PatchClaim> patchClaims,
        PatchHolderMap? holders,
        IReadOnlyList<(string ProductCode, string? Sid, MsiInstallContext Context)> enumerated,
        IReadOnlyList<(string ProductCode, string? Sid, MsiInstallContext Context)> recovered,
        EstablishedPatchReach reach,
        IReadOnlyDictionary<string, ProductPatchSet>? registryPatchSets,
        IReadOnlyDictionary<string, ProductPatchSet> apiPatchSets,
        Func<string, DeclaredTargets> declaredTargets,
        Func<string, string, string?, MsiInstallContext, bool> answersHoldingPatch,
        CancellationToken ct,
        IReadOnlyDictionary<string, ProductPatchSet>? apiPatchSetsButForRecoveredListings = null)
    {
        // The patch codes naming each PATCH path, which is what decides which products
        // the path has to be clean against. Several codes can name one path, and one
        // code can be registered to several products, so both are collected rather than
        // reduced.
        //
        // IT IS EVERY PATCH ROW AND NOT ONLY THE REMOVABLE ONES, which is wider than
        // this pass began as, and the extra rows are the reason. The verdict has two
        // consumers: the offer, which reads it for removable rows, and the missing-file
        // split, which reads it for rows whose file has gone. Those two sets are
        // disjoint, a missing file never being offered, so judging removable rows alone
        // would leave the second consumer with nothing to read.
        //
        // AND IT IS NOT NARROWED TO "REMOVABLE PLUS MISSING", which is the obvious
        // saving: existence is stamped once, later, by FileSystemScanService against the
        // filesystem it walks, and a second reading of it here could disagree with that
        // stamp, leaving a row whose file has gone unjudged. So the set judged here is
        // the one both consumers can draw from, which is the patch rows.
        //
        // A state of 2 or 4 is the test rather than "has a patch claim", because that IS
        // the narrowing: an applied patch and a product's own package can be neither
        // offered from the registered set nor called a benign absence, so nothing ever
        // reads their verdict.
        var codesByPath = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var claim in patchClaims)
        {
            if (!claimed.TryGetValue(claim.LocalPackagePath, out var row)) continue;
            if (row.PatchState is not (2 or 4)) continue;
            if (!codesByPath.TryGetValue(claim.LocalPackagePath, out var codes))
                codesByPath[claim.LocalPackagePath] = codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            codes.Add(claim.PatchCode);
        }

        if (codesByPath.Count == 0) return;

        // The products each path's codes are registered to, from the claims and from
        // route A.
        //
        // A NULL ROUTE A IS ANSWERED HERE AND NOT ONLY BY THE CALLER. The caller's
        // downgrade takes a removable verdict away and skips a row that has none, so it
        // never reaches a row that was never removable. An obsoleted registration is
        // exactly that, and those rows read their verdict from this pass and from
        // nowhere else; see where the verdict is seeded below.
        var productsByPath = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var claim in patchClaims)
        {
            if (!codesByPath.ContainsKey(claim.LocalPackagePath)) continue;
            if (!productsByPath.TryGetValue(claim.LocalPackagePath, out var set))
                productsByPath[claim.LocalPackagePath] = set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            set.Add(claim.ProductCode);
        }

        if (holders is not null)
            foreach (var (path, codes) in codesByPath)
                foreach (var code in codes)
                    if (holders.Named.TryGetValue(code, out var named))
                        foreach (var (productCode, _, _) in named)
                            productsByPath[path].Add(productCode);

        // THE FOURTH SOURCE: THE PRODUCTS THE ENUMERATION LOST AND THE REGISTRY
        // COMPARISON RECOVERED BY NAME. The per-pairing pass below is handed these as
        // well, and the two ask different questions.
        // That one asks a product whether it holds THIS patch and can uninstall it,
        // and is answered truthfully that it cannot. This one asks whether the product
        // holds ANYTHING ELSE that could be uninstalled and roll back onto this file,
        // and a product nobody puts into the set is never asked it at all.
        //
        // JUDGED AGAINST THE FILES ITS OWN RECORDS SAY IT COULD REACH FOR, AND AGAINST
        // EVERY FILE WHEREVER THAT CANNOT BE ESTABLISHED. A product that positively
        // holds neither this patch nor any patch whose cached file this is cannot roll
        // back onto it, and keeping the file from it would keep it back for a reason
        // that is not true of it. MustJudge is where the two cases are told apart and
        // its default is the whole set; nothing here may infer completeness from the
        // shape of what came back.
        foreach (var (path, codes) in codesByPath)
            foreach (var (productCode, _, _) in recovered)
                if (reach.MustJudge(productCode, path, codes))
                    productsByPath[path].Add(productCode);

        foreach (var (path, products) in productsByPath)
        {
            ct.ThrowIfCancellationRequested();

            if (!claimed.TryGetValue(path, out var row)) continue;

            // ROUTE B, UNIONED IN HERE TOO. The sources above are the claims, route A
            // and the products the recovery by name found, and each of them can only
            // name a product something on the machine already lists: an enumeration,
            // or the registry's product keys. The patch file is read from disk and does
            // not care what any of them lists, so it is the one source that can name
            // the product whose removable patch would overturn this verdict and that
            // nothing else on the machine mentions. The per-pairing pass below unions
            // it for the same reason.
            //
            // ONLY WHERE A ROW IS STILL REMOVABLE, which is where widening the set can
            // change what the app does. The verdict is also read by the missing-file
            // split, and a file that has gone yields no declaration to read, so
            // widening there would cost a read per obsoleted row and could not alter
            // an answer.
            //
            // ADDING A PRODUCT CAN ONLY EVER WITHHOLD MORE. Worse() takes the worst of
            // the set, so a product joining it can move the verdict away from
            // AllNonRemovable and can never move it back.
            if (row.IsRemovable)
                foreach (var (productCode, _, _) in declaredTargets(path).Installed)
                    products.Add(productCode);

            // AND EVERY INSTALLATION THIS SCAN LISTED, ASKED BY NAME, WHEREVER IT ANSWERS
            // ANYTHING BUT THAT IT HOLDS NO RECORD OF ONE OF THE PATH'S PATCHES. The claims
            // name a product only where its enumeration reached the patch, and an
            // enumeration can end early without saying so. A product that still holds the
            // patch answers by its code whatever its enumeration did, so this is what
            // puts it into the set when its own claim on the file never reached the merge.
            // An answer that did not come, or that the product is not installed, puts it
            // in too: only a positive "no record" leaves it out.
            //
            // WHERE A ROW IS STILL REMOVABLE, AND WHERE THE MISSING-FILES WARNING WOULD
            // EXEMPT IT (MissingFilesReport.AbsenceHarmlessIfJudgedClean). Those are the rows
            // the per-pairing pass, or the pass after this one over rows nothing else asks
            // about, puts to the same installations, so every answer read here is one read
            // anyway, and the reads are shared. For the second kind, an installation found
            // this way holding the patch in any state can hold something else that could be
            // uninstalled and roll back onto the file, so it joins the set the verdict is
            // taken across.
            //
            // A PRODUCT WHOSE CACHED FILE FOR ANOTHER PATCH IS THIS ONE is not found by
            // asking about this path's patches. Its registry record for that patch names
            // this file, and WithholdOnRegistryPackageRecords has already taken the verdict
            // away on it; where the registry holds no such record for a product whose
            // records came back short, the scan-wide withholding holds every row.
            if (row.IsRemovable
                || (holders is not null && holders.NamesEveryHolderOf(codesByPath[path])
                    && MissingFilesReport.AbsenceHarmlessIfJudgedClean(row)))
                foreach (var installations in new[] { enumerated, recovered })
                    foreach (var (productCode, sid, context) in installations)
                    {
                        if (products.Contains(productCode)) continue;
                        foreach (var patchCode in codesByPath[path])
                            if (answersHoldingPatch(patchCode, productCode, sid, context))
                            {
                                products.Add(productCode);
                                break;
                            }
                    }

            // THE VERDICT ACROSS EVERY PRODUCT, WORSENED, and never from one of them.
            // The row carries whichever product code survived the claim merge, which is
            // whichever was reached first, so reading the verdict off the row's own code
            // would answer about one product of several and let enumeration order decide
            // what the app says about a file.
            //
            // AND IT STARTS UNESTABLISHED WHERE ROUTE A DID NOT ANSWER, because the set it
            // is about to be worsened across is then short by an unknown amount. Route A
            // is the only source that can name a product no enumeration returned, so
            // losing it does not narrow the product set by a knowable margin: it removes
            // the app's only way of finding out. Reading a clean verdict off what remains
            // is the scan trusting, for the purpose of a claim, exactly the completeness
            // it has just been told it does not have.
            //
            // THE OFFER DOES NOT MOVE BY ONE ROW, and that is why this is safe to do here
            // rather than only at the consumer. The caller already downgrades every
            // removable path when route A returns null, so a removable row is kept either
            // way and, where no product's removable patch claims it, it arrives at the
            // split carrying the same flags whichever pass got there first. What it DOES
            // change is the row that was never removable, chiefly an obsoleted
            // registration, which the caller's downgrade cannot touch because Downgrade
            // takes a verdict away and there is none to take. Such a row would otherwise
            // carry a positively clean verdict off a product set route A had refused to
            // complete, and the missing-files split would read that as the app having
            // established the absence was harmless.
            //
            // IT IS THE SAME MISTAKE THE SPLIT'S OWN NOTE WARNS ABOUT, arriving where that
            // note was not looking: trusting for the purpose of staying quiet what the
            // scan refused to trust for the purpose of acting.
            var startingVerdict = holders is null || !holders.NamesEveryHolderOf(codesByPath[path])
                ? ProductPatchSet.Unestablished
                : ProductPatchSet.AllNonRemovable;
            var verdict = startingVerdict;
            foreach (var productCode in products)
                verdict = Worse(verdict, ProductVerdict(productCode, registryPatchSets, apiPatchSets));

            claimed[path] = row with { ProductPatchSetVerdict = verdict };

            if (verdict == ProductPatchSet.AllNonRemovable) continue;

            // The downgrade applies to a removable row only, and the guard is not
            // redundant: this pass now judges rows that never carried a verdict, and
            // Downgrade's own contract is that it takes one away. The two causes reach
            // the two words it already has, and they are not the same finding: one is
            // the app having established that something on this product can be
            // uninstalled, the other is the app unable to establish that nothing can.
            // Both keep the file.
            //
            // A ROW WITHHELD WHILE ROUTE A DID NOT ANSWER IS WITHHELD SCAN-WIDE, since
            // every removable row on such a run starts from Unestablished. One a
            // product's removable patch downgrades is a claim and is not.
            if (!row.IsRemovable) continue;
            var withheld = verdict == ProductPatchSet.Unestablished;
            Downgrade(claimed, path, withheld, scanWide: withheld && holders is null);

            // THE SAME VERDICT TAKEN AGAIN OVER THE SAME PRODUCTS, BUT FOR THE RECOVERED
            // INSTALLATIONS' LISTINGS (FoldRecoveredPatchSet). Where it is clean, those listings
            // alone held this row here, and the row says so for the report. It sets that mark
            // and nothing else: the row's verdict and its hold are the ones written above.
            if (withheld && apiPatchSetsButForRecoveredListings is not null)
            {
                var butForListings = startingVerdict;
                foreach (var productCode in products)
                    butForListings = Worse(butForListings,
                        ProductVerdict(productCode, registryPatchSets, apiPatchSetsButForRecoveredListings));
                if (butForListings == ProductPatchSet.AllNonRemovable)
                    claimed[path] = claimed[path] with { WithheldOnlyByRecoveredListing = true };
            }
        }
    }

    /// <summary>
    /// Reads one product's registered patch set out of
    /// <c>Products\&lt;packed product&gt;\Patches</c> and reduces it to a single
    /// verdict.
    ///
    /// IT READS THE KEY ITSELF, separately from Windows Installer's enumeration of the
    /// product's patches, which is the reason this source is worth having at all: a
    /// fault in that enumeration does not reach it. The names come from
    /// <see cref="RegistryNames.SubKeysOf"/>.
    ///
    /// NEVER <c>AllPatches</c>, AND THIS IS THE DECISION MOST LIKELY TO BE UNDONE BY
    /// SOMEBODY TIDYING UP. The same key carries an <c>AllPatches</c>
    /// <c>REG_MULTI_SZ</c> that looks like a ready-made list of exactly this. It is
    /// the EFFECTIVE list and not the registration list: for a product holding
    /// superseded patches it can list the applied patch alone and omit the superseded
    /// ones its subkeys name. So anything built on it can silently exclude the exact
    /// class this condition exists for.
    ///
    /// A CHECK ON A MACHINE WITH NO SUPERSEDED PATCH CANNOT REFUTE THIS. The
    /// disagreement is ABOUT superseded patches, so on such a machine the two can agree
    /// on every product and that agreement disproves nothing. The guard is a test
    /// rather than a machine: see
    /// <c>ProductPatchSetTests.AllPatches_is_not_read_even_when_it_contradicts_the_subkeys</c>,
    /// which plants the disagreement rather than waiting for one.
    ///
    /// <c>Uninstallable</c> IS ACCEPTED ONLY AS AN <c>int</c>, and the strictness is
    /// the safe direction rather than tidiness. A value stored as text, or as a
    /// 64-bit number, is a shape nothing here anticipated, and reading it more
    /// permissively would turn an unanticipated store into a product read as clean,
    /// which is the one direction that puts a file on the list. <c>State</c> is not
    /// read: the condition asks about every registered patch whatever state it
    /// carries, so filtering by state could only ever narrow the set and offer more.
    /// </summary>
    /// <param name="patchCodes">
    /// The patch codes this product holds, unpacked out of the same subkey names the
    /// verdict is reduced from, or NULL where that listing was not established.
    ///
    /// TAKEN FROM THE NAME LISTING AND NOT FROM THE LOOP, which is what makes it
    /// complete on a product the loop returns early on. The loop stops at the first
    /// removable patch it finds, so a list built inside it would come back short
    /// exactly on the products that matter most.
    ///
    /// NULL ON EVERY PATH THAT DOES NOT POSITIVELY FINISH, and an empty collection is
    /// not the same answer: empty says this product holds no registered patch, null
    /// says nobody established what it holds. The caller reads the second as "this
    /// product may hold any patch on the machine".
    /// </param>
    /// <param name="readAsNotRemovable">
    /// The codes of the patches whose <c>Uninstallable</c> this read took as a zero or found
    /// absent, both of which Windows Installer reads as a patch it will not uninstall, empty
    /// where there is no <c>Patches</c> key. A patch whose key had gone by the time it was
    /// opened, or that comes after the first patch that can be uninstalled, is not in it.
    /// </param>
    /// <param name="patchesKeyPresent">
    /// Whether the product key has a <c>Patches</c> key. The verdict and
    /// <paramref name="patchCodes"/> read an absent one as a product holding no registered
    /// patch. The caller keeps a product's own listing, for an installation whose patch
    /// enumeration came back short, only where this is true: Windows returned patch rows
    /// for that installation, and an absent key says it holds none.
    /// </param>
    internal static ProductPatchSet ReadProductPatchSet(
        Microsoft.Win32.RegistryKey productsKey,
        string packedProductCode,
        ref int patchKeys,
        ref int patchRegistrations,
        out IReadOnlyCollection<string>? patchCodes,
        out bool patchesKeyPresent,
        out IReadOnlyCollection<string> readAsNotRemovable,
        CancellationToken cancellationToken)
    {
        // NOT ESTABLISHED UNTIL IT IS, and this line rather than a failure path is
        // where that is decided: a path added below that forgets to set it leaves the
        // caller not knowing, which withholds, rather than holding an empty listing,
        // which offers.
        patchCodes = null;
        patchesKeyPresent = false;
        readAsNotRemovable = Array.Empty<string>();

        using var patchesKey = productsKey.OpenSubKeyEarned($@"{packedProductCode}\Patches");

        // AN ABSENT KEY IS AN ANSWER AND NOT AN INABILITY, and the difference decides
        // whether a file is offered. A product with no Patches key holds no registered
        // patch, so it holds no removable one, so nothing on it can be uninstalled and
        // reach for the file this verdict is being asked about. That is the same
        // sentence AllNonRemovable already carries, arrived at without reading a
        // registration because there are none to read.
        //
        // THE FUNCTION ALREADY SAYS SO ONE BRANCH AWAY. A Patches key that opens and
        // holds no subkeys runs the loop zero times, leaves unestablished false and
        // returns AllNonRemovable at the closing line. An empty patch list and an
        // absent one say the identical thing about the machine, so the verdict and the
        // code list are the same for both, and only patchesKeyPresent tells them apart.
        //
        // THE TWO WAYS OF GETTING NOTHING ARE TOLD APART, AND AT THE CALLER RATHER
        // THAN HERE. A key that exists and will not open throws, and the caller's own
        // catch writes Unestablished for that product with its own failure cause. A
        // key that is not there returns null and arrives on this line. So this branch
        // carries the absent case alone and does not have to hedge for the other.
        if (patchesKey is null)
        {
            // AND IT IS AN ANSWER ABOUT THE CODE LIST TOO. This product holds no
            // registered patch, so the complete list of the patches it holds is the
            // empty one, which is a positive statement and not the absence of one.
            patchCodes = Array.Empty<string>();
            return ProductPatchSet.AllNonRemovable;
        }

        patchesKeyPresent = true;

        // COUNTED WHERE THE KEY OPENED AND NOWHERE ELSE, unchanged by the line above.
        // The count answers how usual it is for a product to carry a Patches key at
        // all, read against ProductKeys, and a product that has no such key has not
        // got one whatever verdict is returned for it. Moving the increment up would
        // make the two counts agree on every machine and stop the pair saying
        // anything. This reading feeds the opt-in report, where a counter that
        // quietly changes meaning is worse than one that is missing.
        patchKeys++;

        // THE NAME LISTING IS WHAT EVERY ANSWER HERE COMES OFF, and the loop below is
        // the part that may stop early. Both the code list and the registration count
        // are taken from these names rather than out of that loop, so they hold every
        // name the listing returned whether or not the loop returns early. A key that
        // fails to list throws, and the caller's catch turns the throw into the null
        // set above.
        var patchNames = RegistryNames.SubKeysOf(patchesKey, cancellationToken);

        // COUNTED OFF THE LISTING RATHER THAN INSIDE THE LOOP, so every registration
        // under the key reaches the figure. The loop returns on the first patch
        // declaring itself removable, so counting inside it would let a product
        // holding fifty-eight registrations contribute one, and would do so on
        // exactly the products that make ProductsWithRemovablePatch non-zero. The two
        // are collected in one walk and published side by side, so that figure would
        // go quiet on the machines it exists to measure, which reads as good news
        // rather than as a fault.
        patchRegistrations += patchNames.Length;

        // A NAME THAT WILL NOT UNPACK LEAVES THE LISTING UNESTABLISHED, because the
        // registry is saying this product holds a patch and nothing here can turn that
        // name into a code to compare. It is the same treatment, in the same
        // direction, that a product key name already gets one level up: what cannot be
        // named cannot be excluded.
        //
        // THE UNPACKING IS THE SAME TRANSFORM WHETHER THE GUID NAMES A PRODUCT OR A
        // PATCH. These keys are named in the packed form the installer writes for any
        // code it puts in a key name, and the reader is named for the caller that
        // needed it first rather than for the only thing it can read.
        var codes = new List<string>(patchNames.Length);
        var everyNameUnpacked = true;
        foreach (var patchName in patchNames)
        {
            var unpackedPatchCode = UnpackRegistryProductCode(patchName);
            if (unpackedPatchCode is null) { everyNameUnpacked = false; break; }
            codes.Add(unpackedPatchCode);
        }

        if (everyNameUnpacked) patchCodes = codes;

        var unestablished = false;
        var notRemovable = new List<string>(patchNames.Length);
        readAsNotRemovable = notRemovable;
        foreach (var patchName in patchNames)
        {
            // A key that will not open leaves the product unestablished and the code list
            // built from the listing standing. A key no longer there is a patch no longer
            // registered, which holds nothing, and is left out of readAsNotRemovable: its
            // Uninstallable was never read.
            Microsoft.Win32.RegistryKey? patchKey;
            try
            {
                patchKey = patchesKey.OpenSubKeyEarned(patchName);
            }
            catch (Exception ex) when (ex is IOException or System.Security.SecurityException)
            {
                unestablished = true;
                continue;
            }

            using var opened = patchKey;
            if (patchKey is null) continue;

            // A ZERO AND AN ABSENT VALUE ARE THE TWO CLEAN ANSWERS. Windows Installer
            // refuses to uninstall a patch whose record holds no Uninstallable value, as it
            // refuses one whose value is zero, and in the same words: the patch is marked as
            // not uninstallable. A value of another type, or one that is there and will not
            // read, fails the product as an inability, and anything non-zero fails it as a
            // finding.
            int uninstallable;
            if (UninstallableOf(patchKey) is { } read) uninstallable = read;
            else if (RegistryData.ValueIsAbsent(patchKey, "Uninstallable")) uninstallable = 0;
            else
            {
                unestablished = true;
                continue;
            }

            if (uninstallable != 0) return ProductPatchSet.RemovablePatchPresent;
            if (UnpackRegistryProductCode(patchName) is { } notRemovableCode) notRemovable.Add(notRemovableCode);
        }

        return unestablished ? ProductPatchSet.Unestablished : ProductPatchSet.AllNonRemovable;
    }

    /// <summary>
    /// Merges two readings of one product code, which happens when the same product
    /// is registered under more than one SID subtree.
    ///
    /// WORSENING ONLY, on the same reasoning as <see cref="MergeClaim"/>: a reading
    /// that finds a removable patch can never be cancelled by one that did not look
    /// there, and two SIDs disagreeing must not be settled by whichever the walk
    /// reached first. A positive finding outranks an inability, and an inability
    /// outranks a clean bill.
    /// </summary>
    internal static ProductPatchSet Worse(ProductPatchSet a, ProductPatchSet b)
    {
        if (a == ProductPatchSet.RemovablePatchPresent || b == ProductPatchSet.RemovablePatchPresent)
            return ProductPatchSet.RemovablePatchPresent;

        // THE VALUE THAT PERMITS IS THE ONE NAMED, and the inability is what everything
        // else reduces to. Written that way round, the merge answers a value added to
        // the enum by withholding, and letting one through has to be a deliberate edit
        // here as well as there.
        return a == ProductPatchSet.AllNonRemovable && b == ProductPatchSet.AllNonRemovable
            ? ProductPatchSet.AllNonRemovable
            : ProductPatchSet.Unestablished;
    }

    /// <summary>
    /// Merges <paramref name="verdict"/> into <paramref name="productCode"/>'s entry in
    /// <paramref name="patchSets"/> through <see cref="Worse"/>, so an entry only ever
    /// worsens.
    /// </summary>
    internal static void FoldVerdict(
        Dictionary<string, ProductPatchSet> patchSets, string productCode, ProductPatchSet verdict) =>
        patchSets[productCode] = patchSets.TryGetValue(productCode, out var seen)
            ? Worse(seen, verdict)
            : verdict;

    /// <summary>
    /// Merges two readings of one registry listing, which happens for the same reason
    /// <see cref="Worse"/> exists: one code can be registered under more than one SID
    /// subtree. It serves both listings in
    /// <see cref="EstablishedPatchReach"/>, the patch codes a product holds and the
    /// cached paths a patch records.
    ///
    /// NOT ESTABLISHED WINS, on the same rule the verdicts use: a subtree whose listing
    /// could not be taken is not made complete by another subtree's listing that could.
    /// Only where BOTH readings finished is the union of them a complete statement, and
    /// only a complete statement may exclude anything.
    /// </summary>
    internal static IReadOnlyCollection<string>? MergeEstablishedNames(
        IReadOnlyCollection<string>? a, IReadOnlyCollection<string>? b)
    {
        if (a is null || b is null) return null;
        var union = new HashSet<string>(a, StringComparer.OrdinalIgnoreCase);
        foreach (var name in b) union.Add(name);
        return union;
    }

    /// <summary>
    /// The two values a registration under <c>UserData</c> records its cached package
    /// in: <c>LocalPackage</c>, and <c>ManagedLocalPackage</c>, which is where a
    /// per-user managed installation records it, for a product in its
    /// <c>InstallProperties</c> key and for a patch in the patch's own key. The
    /// fallback reads both and claims whatever either names, so a cached package is
    /// claimed whichever context it was installed in.
    ///
    /// A NAME LEFT OFF THIS LIST IS A CACHED PACKAGE THE FALLBACK NEVER CLAIMS, and
    /// nothing counts the omission, because the value is never asked for. A context
    /// found to record its cached package under a third name is added here.
    /// </summary>
    internal static readonly string[] CachedPackageValueNames = ["LocalPackage", "ManagedLocalPackage"];

    /// <summary>
    /// Reads one of the values in <see cref="CachedPackageValueNames"/>, separating the
    /// two ways it can yield nothing, because only one of them is a failure and the
    /// caller's count is weighed by the degraded-sources gate.
    ///
    /// A registration with no such value is an ordinary state: an advertised or
    /// partially removed product carries no cached path and there is nothing to
    /// read. A value that is PRESENT and is not a string is a read that failed.
    /// Discarding the second silently through a cast contributes no claim and no
    /// failure, so a subtree of them reads as a fallback that ran cleanly and
    /// found nothing to say, which is the one state the gate exists to tell apart
    /// from a healthy machine.
    ///
    /// Nothing writing these keys is obliged to use REG_SZ.
    ///
    /// AND ONE TYPE NEVER REACHES THE CAST, which is why the presence test below is
    /// not belt and braces over it. <see cref="RegistryData.ValueOf"/> answers null for
    /// a value of type REG_LINK, as .NET 10's <c>RegistryKey.GetValue</c> does, so a value that is PRESENT in that type
    /// arrives here as null and, read naively, is indistinguishable from a
    /// registration that simply has no cached path. The claim is dropped, no
    /// failure is counted, and the fallback reports itself as having run cleanly
    /// and found nothing to say, which is the one state the degraded-sources gate
    /// exists to tell apart from a healthy machine. Asking the key which value
    /// names it holds is what separates the two, because the name list is typed
    /// nowhere and carries every value whatever its type.
    ///
    /// A REG_NONE value comes back as its bytes, so it reaches the branch below that
    /// takes anything present and not a string as a read that failed.
    ///
    /// AND IT EXPANDS A <c>REG_EXPAND_SZ</c> VALUE. The read expands that type, so a registration spelled <c>%SystemRoot%\Installer\...</c> and STORED
    /// expandable comes back as a usable path here. The same text stored as a plain
    /// <c>REG_SZ</c> is expanded by <c>NormaliseLocalPackagePath</c>, on the main path,
    /// so both storage types reach the claim as the path they name.
    /// </summary>
    internal static bool TryReadLocalPackage(
        Microsoft.Win32.RegistryKey? key, string valueName, out string? path,
        CancellationToken cancellationToken)
    {
        path = null;

        // Absent by structure: not a failed read.
        if (key is null) return true;

        // doNotExpand is passed as false rather than left to the default so a reader
        // can see that a REG_EXPAND_SZ is expanded here, which pairs with
        // NormaliseLocalPackagePath.
        var raw = RegistryData.ValueOf(key, valueName, doNotExpand: false);
        if (raw is string value)
        {
            path = value;
            return true;
        }

        // Present and not a string: a read that failed, and the ordinary shape of
        // one (REG_DWORD, REG_BINARY, REG_MULTI_SZ).
        if (raw is not null) return false;

        // Null, which is two different things. Absent by value is an ordinary
        // state; present-but-unreadable is a failure the cast above could never
        // have seen. The name comparison is case-insensitive because registry
        // value names are, so a key holding "localpackage" must not read as a key
        // holding nothing.
        foreach (var name in RegistryNames.ValuesOf(key, cancellationToken))
        {
            if (string.Equals(name, valueName, StringComparison.OrdinalIgnoreCase))
                return false;
        }

        return true;
    }

    /// <summary>
    /// The exception carrying an unreadable cached-package value into the per-item
    /// failure log. It names the value and no path and no product: the log is read
    /// after a report of missing registered files, and the app runs elevated, so a
    /// registry value from another account's subtree is not something to write
    /// down for a diagnosis that does not need it. The cause string at the call
    /// site says which of the two loops raised it.
    /// </summary>
    private static InvalidDataException UnreadableLocalPackage(string valueName) =>
        new($"A registered {valueName} value was present and was not a string.");

    /// <summary>
    /// Whether a claimed path's leaf name has more than eight characters before
    /// its extension, so the name itself cannot be an 8dot3 short name.
    ///
    /// The leaf is the text after the last separator of either kind, or the whole path
    /// where it has none. Do not replace the search with <see cref="PathText.GetFileName"/>:
    /// that reads <c>C:longname.msi</c>'s leaf after the drive, so the count changes for
    /// such a path.
    ///
    /// Eight is the short name's own limit, so this counts the names that cannot
    /// be one and says nothing about whether the volume has generated one
    /// alongside; the two questions are asked separately and answered in the same
    /// report.
    /// </summary>
    internal static bool HasLongLeafStem(string path)
    {
        if (string.IsNullOrEmpty(path)) return false;

        var lastSeparator = path.LastIndexOfAny(LeafSeparators);
        var leaf = lastSeparator < 0 ? path : path[(lastSeparator + 1)..];

        // Windows takes the LAST dot as the extension separator, so a leaf with
        // several is measured to the last one, and a leaf with none is all stem.
        var lastDot = leaf.LastIndexOf('.');
        var stemLength = lastDot < 0 ? leaf.Length : lastDot;
        return stemLength > 8;
    }

    private static readonly char[] LeafSeparators = ['\\', '/'];

    /// <summary>
    /// A <c>UserData</c> product subkey name turned back into the braced GUID the
    /// Windows Installer API answers in.
    ///
    /// The registry names those keys in the packed form the installer writes: 32
    /// hex characters, no braces and no hyphens, with each of the first three GUID
    /// fields written backwards and the last eight bytes written as swapped pairs.
    /// Unpacking it is what lets a registry product and an enumerated product be
    /// recognised as THE SAME PRODUCT instead of merely counted against each
    /// other, which is the whole difference between naming what an enumeration
    /// missed and estimating how much it missed.
    ///
    /// Null for anything that is not 32 hex characters, and that is not a
    /// tidiness check: every caller turns a code into a question about a real
    /// machine, and each reads a key name that yields none as something not
    /// established rather than as a code.
    /// </summary>
    internal static string? UnpackRegistryProductCode(string packed)
    {
        if (packed.Length != 32) return null;
        foreach (var c in packed)
            if (!char.IsAsciiHexDigit(c)) return null;

        var guid = new char[38];
        guid[0] = '{';
        guid[9] = guid[14] = guid[19] = guid[24] = '-';
        guid[37] = '}';

        CopyReversed(packed, 0, 8, guid, 1);
        CopyReversed(packed, 8, 4, guid, 10);
        CopyReversed(packed, 12, 4, guid, 15);
        CopySwappedPairs(packed, 16, 4, guid, 20);
        CopySwappedPairs(packed, 20, 12, guid, 25);

        return new string(guid);
    }

    /// <summary>
    /// The name of the account subtree under <c>UserData</c> that holds the records of an
    /// installation in <paramref name="sid"/> and <paramref name="context"/>:
    /// <c>S-1-5-18</c> per machine, and the account itself per user, managed or not.
    ///
    /// BOTH PER-USER CONTEXTS KEEP THEIR RECORDS UNDER THE USER'S OWN SUBTREE, which is in
    /// HKLM and stays readable while the user is signed out. The product's
    /// <c>InstallProperties</c> and its <c>Patches</c> listing sit at the same paths in
    /// both, and the name of the cached-package value differs
    /// (<see cref="CachedPackageValueNames"/>). A per-user unmanaged installation's
    /// advertised product key and source list are in the user's own hive instead, and
    /// nothing reading this subtree reads either.
    ///
    /// NULL FOR ANY OTHER SHAPE, per machine with an account and per user without one,
    /// and every caller reads a null as an account whose records are not established. An
    /// account is taken only as 'S-' followed by digits and hyphens
    /// (<see cref="IsAccount"/>), so no account names a key outside its own.
    /// </summary>
    internal static string? UserDataAccount(string? sid, MsiInstallContext context) =>
        context == MsiInstallContext.Machine && sid is null ? LocalSystemAccount
        : (context is MsiInstallContext.UserManaged or MsiInstallContext.UserUnmanaged) && IsAccount(sid) ? sid
        : null;

    /// <summary>
    /// The local system's account, whose <c>UserData</c> subtree holds every per-machine
    /// installation's records.
    /// </summary>
    internal const string LocalSystemAccount = "S-1-5-18";

    /// <summary>Whether <paramref name="sid"/> is 'S-' followed by digits and hyphens.</summary>
    internal static bool IsAccount(string? sid)
    {
        if (sid is null || sid.Length < 3 || !sid.StartsWith("S-", StringComparison.Ordinal)) return false;
        for (var i = 2; i < sid.Length; i++)
            if (!char.IsAsciiDigit(sid[i]) && sid[i] != '-') return false;

        return true;
    }

    /// <summary>
    /// A braced product or patch code written in the packed form Windows Installer names
    /// its registry keys with, the inverse of <see cref="UnpackRegistryProductCode"/>, in
    /// upper case as the installer writes it.
    ///
    /// Null for anything that is not a braced GUID, so a key path built from it names no
    /// key rather than one belonging to something else.
    /// </summary>
    internal static string? PackRegistryCode(string code)
    {
        if (code.Length != 38 || code[0] != '{' || code[37] != '}') return null;
        for (var i = 1; i < 37; i++)
        {
            if (i is 9 or 14 or 19 or 24)
            {
                if (code[i] != '-') return null;
            }
            else if (!char.IsAsciiHexDigit(code[i]))
            {
                return null;
            }
        }

        var text = code.ToUpperInvariant();
        var packed = new char[32];
        CopyReversed(text, 1, 8, packed, 0);
        CopyReversed(text, 10, 4, packed, 8);
        CopyReversed(text, 15, 4, packed, 12);
        CopySwappedPairs(text, 20, 4, packed, 16);
        CopySwappedPairs(text, 25, 12, packed, 20);

        return new string(packed);
    }

    /// <summary>One field of the packed form, which is written least-significant first.</summary>
    private static void CopyReversed(string source, int start, int length, char[] target, int at)
    {
        for (var i = 0; i < length; i++) target[at + i] = source[start + length - 1 - i];
    }

    /// <summary>
    /// The packed form's trailing bytes, where the order of the BYTES is kept and
    /// the two hex characters within each are swapped. Reversing the whole run
    /// instead produces a GUID that looks entirely plausible and names a different
    /// product.
    /// </summary>
    private static void CopySwappedPairs(string source, int start, int length, char[] target, int at)
    {
        for (var i = 0; i < length; i += 2)
        {
            target[at + i] = source[start + i + 1];
            target[at + i + 1] = source[start + i];
        }
    }

    /// <summary>
    /// Puts a surviving prefix into the spelling Win32 accepts. Both forms reach
    /// this from a registered value and both name the same object, but only the
    /// <c>\\?\</c> one survives <see cref="FullPaths.GetFullPath(string)"/> intact:
    /// the other's leading separator is read as rooted on the running process's
    /// drive, so the resolver would answer about a path that depends on where the
    /// process was started from. A path with no prefix left is returned as it
    /// arrived, the strip having already dealt with the rooted forms.
    /// </summary>
    private static string ToWin32Prefix(string path) =>
        path.StartsWith(@"\??\", StringComparison.Ordinal)
            ? string.Concat(@"\\?\", path.AsSpan(4))
            : path;

    private const int MaxProductIndex = 10_000;

    /// <summary>
    /// Enumerates the products Windows Installer lists across all contexts, or refuses the scan.
    /// The walk reads rows until Windows reports the end of the list, and a row it
    /// cannot read stops it. A walk such a row stops is made again from the first
    /// index (<see cref="WalkRestarts"/>), and the first that reaches the end is the
    /// list.
    ///
    /// WHERE NONE DOES, EACH LIST IS WALKED ON ITS OWN (<see cref="WalkEachList"/>). An entry
    /// that does not read stops the walk of the list it sits in, and the other lists read to
    /// their end. The list that stopped is read by name, and every program named in it after
    /// the entry is put to Windows by code, each installation Windows lists joining the rows.
    /// Where that cannot be done in full, or no list can be read by name (a service built
    /// with no list reader), the scan refuses as the first walk ended: with
    /// <c>Error.MsiNonSuccess</c> for a row that did not read.
    ///
    /// <c>UnreadableRows</c> counts the rows the walk passed without reading, so it is
    /// zero on every walk that returns. It seeds <c>unreadableProducts</c> and the
    /// census carries it as <see cref="EnumerationCensus.SkippedProductRows"/>.
    /// </summary>
    private ProductWalk EnumerateProducts(WalkRestarts restarts, CancellationToken ct)
    {
        var walk = restarts.Walk(() => WalkProducts(AllUsersSid, MsiInstallContext.All, ct),
            walked => !walked.StoppedAtARow);
        if (walk.Refusal is null) return new ProductWalk(walk.Products, walk.UnreadableRows, null, 0, 0, 0);
        if (!walk.RowUnread || _productLists is not { } lists) throw walk.Refusal();

        // A list walked on its own that Windows refused for another reason refuses with
        // that reason; anything else that leaves a list unsettled refuses as the first
        // walk ended.
        return WalkEachList(walk.Products, lists, restarts, ct, out var otherRefusal)
            ?? throw (otherRefusal ?? walk.Refusal)();
    }

    /// <summary>
    /// Whether Windows Installer holds no record of any program, and its walk of every patch
    /// lists none, asked two ways: the
    /// registry, where every list of programs Windows walks reads and is empty, and the
    /// registry fallback read every key it reached and found no program key under
    /// <c>UserData</c>; and Windows Installer itself, whose walk of every program listed none
    /// and stopped at no list, and whose walk of every patch answers ERROR_NO_MORE_ITEMS at its
    /// first row. Either source disagreeing answers false, and so does a scan with no reader of
    /// the lists.
    ///
    /// THE WALK'S EMPTY ANSWER CANNOT STAND ALONE. Windows Installer answers
    /// ERROR_NO_MORE_ITEMS at the first row of its walk of every program with a program
    /// installed where <c>HKLM\SOFTWARE\Classes\Installer\Products</c> will not read or is
    /// not there, so the lists are read for themselves, and a list that is there and will not
    /// read answers false.
    ///
    /// COMPONENTS ARE NOT ASKED. Windows Installer lists a component on a PC with no program
    /// installed, whose only client is the null product code, so a walk of the components
    /// says nothing about programs.
    /// </summary>
    private bool NoRecordsAnywhere(ProductWalk enumerated, FallbackRead fallback, CancellationToken ct)
    {
        if (enumerated.Products.Count != 0 || enumerated.NamedByStoppedLists is { Count: > 0 }
            || enumerated.StoppedLists != 0)
            return false;

        if (fallback.Failures != 0 || fallback.PatchListFailures != 0 || fallback.ProductKeys != 0)
            return false;

        if (_productLists is not { } lists
            || lists.Names(MsiInstallContext.Machine, null, fallback.RunningAccount, ct) is not { Count: 0 })
            return false;

        foreach (var context in new[] { MsiInstallContext.UserManaged, MsiInstallContext.UserUnmanaged })
        {
            if (lists.Accounts(context, ct) is not { } accounts) return false;
            foreach (var account in accounts)
                if (lists.Names(context, account, fallback.RunningAccount, ct) is not { Count: 0 })
                    return false;
        }

        var sidBuffer = new char[SidBufferLength];
        uint sidLength = SidBufferLength;
        return _msi.EnumPatches(
                productCode: null,
                userSid: AllUsersSid,
                context: MsiInstallContext.All,
                filter: MsiPatchFilter.All,
                index: 0,
                patchCode: new char[Msi.GuidBufferLength],
                targetProductCode: new char[Msi.GuidBufferLength],
                targetProductContext: out _,
                targetUserSid: sidBuffer,
                targetUserSidLength: ref sidLength)
            == MsiError.NoMoreItems;
    }

    /// <summary>
    /// What <see cref="EnumerateProducts"/> established.
    /// </summary>
    /// <param name="Products">
    /// Every installation the walks listed, and every installation Windows listed when asked
    /// by code about a program named after the entry in a list whose walk stopped. The
    /// product loop asks each of them every question, whichever way it was found.
    /// </param>
    /// <param name="NamedByStoppedLists">
    /// Every program code named in a list whose walk stopped at an entry that did not read,
    /// null where no walk stopped. Each is asked about by code again beside the registry's own
    /// (<see cref="LocateProductsTheEnumerationMissed"/>), which is what withholds on one Windows
    /// will not answer about.
    /// </param>
    /// <param name="StoppedLists">The lists whose walk stopped at an entry that did not read.</param>
    /// <param name="UnnamedListEntries">
    /// Entries in those lists whose name is not a program code. No Windows Installer call
    /// can name such an entry, as every one takes a product or patch code and none packs to
    /// that name, so the count decides nothing: the cached files any program has are recorded
    /// under <c>UserData</c>, which the registry fallback claims by path whatever the key above
    /// them is called. What decides whether a key under <c>UserData</c> whose name is no code
    /// is accounted for is the names in its account's published lists, which
    /// <see cref="ReadPublishedCodes"/> counts on its own.
    /// </param>
    /// <param name="FoundByCode">
    /// The installations in <paramref name="Products"/> that no walk returned and Windows
    /// listed when asked by code about a program named after the entry in a stopped list.
    /// </param>
    private sealed record ProductWalk(
        List<(string ProductCode, string? UserSid, MsiInstallContext Context)> Products,
        int UnreadableRows,
        IReadOnlyCollection<string>? NamedByStoppedLists,
        int StoppedLists,
        int UnnamedListEntries,
        int FoundByCode);

    /// <summary>
    /// The products, walked one list at a time, after the walk of every list at once stopped
    /// at an entry that did not read; null where that does not settle every list, and the
    /// scan then refuses.
    ///
    /// The per-machine list is walked alone. Each per-user context is walked across every
    /// account and, where that walk stops, once per account. A walk that reaches the end of
    /// its list gives its rows. A walk that stops at an entry that did not read is settled
    /// against the list it walked (<see cref="SettleAgainstList"/>). Any other stop refuses.
    ///
    /// EVERY ROW THE WALK OF EVERY LIST AT ONCE RETURNED MUST BE AMONG THE ROWS FOUND HERE,
    /// and every row a per-user context's walk across its accounts returned among that
    /// context's per-account rows. A row found once and not again means a list was walked
    /// that is not accounted for here, and the scan refuses. So does a walk across accounts
    /// that stopped where no account's own walk stops: the entry it stopped at is in a list
    /// no account read here holds.
    ///
    /// A LIST NOT WALKED HERE IS ANSWERED FOR BY THE REGISTRY'S OWN RECORDS, NOT BY THESE CHECKS.
    /// A walk across accounts can stop at the first entry of a list no account read here holds
    /// while an account walked here also stops, and both checks above then pass with that
    /// list's programs missing. Each such program's records are under an account key of
    /// <c>Installer\UserData</c>, which the registry fallback reads whole, every key whatever its
    /// name: it claims each program's cached package by its path, and it records each program
    /// key, which is compared by account and code with every installation the walks and the
    /// recovery listed (<see cref="UnlistedEntries"/>). Each code it holds is asked about by code
    /// (<see cref="LocateProductsTheEnumerationMissed"/>), and a key no installation accounts for
    /// takes the removable verdict off every patch its listing names
    /// (<see cref="WithholdOnUnlistedEntries"/>). Do not narrow that read to the accounts walked
    /// here: it is what keeps a program this walk misses.
    ///
    /// EVERY PROGRAM NAMED AFTER THE ENTRY IN A LIST THAT STOPPED IS THEN ASKED ABOUT BY CODE
    /// (<see cref="ResolveProductInstances"/>), and each installation Windows lists for it that
    /// no walk returned is added to the rows. Asked by code, Windows answers about a program
    /// whatever its list holds ahead of it, so those are the rows the walk would have
    /// returned, and the product loop reads them as it reads every other. A code Windows will
    /// not answer about adds nothing here and is asked again by the recovery, which withholds
    /// on it (<see cref="ProductWalk.NamedByStoppedLists"/>).
    ///
    /// <paramref name="otherRefusal"/> is the refusal of a walk that ended for a reason other
    /// than a row that did not read, refused access among them, where that is what ended
    /// it; the caller refuses with it.
    /// </summary>
    private ProductWalk? WalkEachList(
        List<(string ProductCode, string? UserSid, MsiInstallContext Context)> walkedAtOnce,
        IProductLists lists, WalkRestarts restarts, CancellationToken ct, out Func<Exception>? otherRefusal)
    {
        otherRefusal = null;
        Func<Exception>? endedBy = null;
        var running = _runningAccount();
        var found = new List<(string ProductCode, string? UserSid, MsiInstallContext Context)>();
        var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var namedAfterTheEntry = new List<string>();
        var stopped = 0;
        var unnamed = 0;

        bool WalkOne(string? sid, MsiInstallContext context,
            List<(string ProductCode, string? UserSid, MsiInstallContext Context)> into)
        {
            var walk = restarts.Walk(() => WalkProducts(sid, context, ct), walked => !walked.StoppedAtARow);
            if (walk.Refusal is null)
            {
                into.AddRange(walk.Products);
                return true;
            }
            if (!walk.RowUnread)
            {
                endedBy = walk.Refusal;
                return false;
            }

            // A managed code taken out of an unmanaged list is walked in the managed context,
            // whose own walk returns it or is settled against the managed list.
            var names = lists.Names(context, sid, running, ct);
            if (context == MsiInstallContext.UserUnmanaged)
                names = LessManagedCodes(names, lists.PublishedNames(MsiInstallContext.UserManaged, sid, ct));
            if (!SettleAgainstList(walk.Products, names, out var codes)) return false;

            into.AddRange(walk.Products);
            for (var i = 0; i < codes.Count; i++)
            {
                if (codes[i] is not { } code) continue;
                named.Add(code);
                if (i > walk.Products.Count && !namedAfterTheEntry.Contains(code, StringComparer.OrdinalIgnoreCase))
                    namedAfterTheEntry.Add(code);
            }
            unnamed += codes.Count(code => code is null);
            stopped++;
            return true;
        }

        if (!WalkOne(null, MsiInstallContext.Machine, found))
        {
            otherRefusal = endedBy;
            return null;
        }

        foreach (var context in new[] { MsiInstallContext.UserManaged, MsiInstallContext.UserUnmanaged })
        {
            ct.ThrowIfCancellationRequested();
            var acrossAccounts = restarts.Walk(() => WalkProducts(AllUsersSid, context, ct),
                walked => !walked.StoppedAtARow);
            if (acrossAccounts.Refusal is null)
            {
                found.AddRange(acrossAccounts.Products);
                continue;
            }
            if (!acrossAccounts.RowUnread)
            {
                otherRefusal = acrossAccounts.Refusal;
                return null;
            }

            var accounts = lists.Accounts(context, ct);
            if (accounts is null) return null;

            var stoppedBefore = stopped;
            var perAccount = new List<(string ProductCode, string? UserSid, MsiInstallContext Context)>();
            foreach (var account in accounts)
            {
                if (WalkOne(account, context, perAccount)) continue;
                otherRefusal = endedBy;
                return null;
            }

            if (stopped == stoppedBefore || !EveryRowAmong(acrossAccounts.Products, perAccount)) return null;
            found.AddRange(perAccount);
        }

        if (!EveryRowAmong(walkedAtOnce, found)) return null;

        // THESE ASKS HAVE A RESTART BUDGET OF THEIR OWN. The recovery asks each of these codes
        // again, and the scan's keyed reads after it share the scan's budget; spent here, it
        // would leave those reads made once.
        var rows = new HashSet<string>(found.Select(RowKey), StringComparer.Ordinal);
        var asks = WalkRestarts.For(ct, WalkPause);
        var foundByCode = 0;
        foreach (var code in namedAfterTheEntry)
        {
            ct.ThrowIfCancellationRequested();
            var resolved = ResolveProductInstances(_msi, code, asks);
            if (resolved.Unaskable) continue;
            foreach (var (sid, context) in resolved.Instances)
            {
                if (!rows.Add(RowKey((code, sid, context)))) continue;
                found.Add((code, sid, context));
                foundByCode++;
            }
        }

        return new ProductWalk(found, 0, named, stopped, unnamed, foundByCode);
    }

    /// <summary>
    /// Whether a walk that stopped at an entry that did not read is accounted for by the
    /// list it walked: the rows it returned are, in order, the codes of the names in
    /// <paramref name="names"/> up to the first name that is not a program code, and that
    /// name is where it stopped. <paramref name="codes"/> is every name unpacked, null for a
    /// name that is not a program code.
    ///
    /// THIS IS WHAT SHOWS THE LIST READ BY NAME IS THE LIST THE WALK READ. Do not drop it or
    /// loosen it to a count: the rows a list gives come in the order of its key names, so a
    /// list that is not the one walked, or a walk that stopped anywhere but at a name that
    /// is no code, does not match it, and the scan refuses.
    /// </summary>
    internal static bool SettleAgainstList(
        IReadOnlyList<(string ProductCode, string? UserSid, MsiInstallContext Context)> rows,
        IReadOnlyList<string>? names, out List<string?> codes)
    {
        codes = new List<string?>();
        if (names is null) return false;

        foreach (var name in names) codes.Add(UnpackRegistryProductCode(name));

        var firstUnnamed = codes.IndexOf(null);
        if (firstUnnamed < 0 || rows.Count != firstUnnamed) return false;
        for (var i = 0; i < firstUnnamed; i++)
            if (!string.Equals(rows[i].ProductCode, codes[i], StringComparison.OrdinalIgnoreCase))
                return false;

        return true;
    }

    /// <summary>
    /// <paramref name="names"/>, an account's unmanaged list read by name, less every name
    /// <paramref name="managed"/>, that account's managed list, names as a code: the list the
    /// account's unmanaged walk reads. Windows Installer keeps one registration of a program
    /// per user, and a managed program is published in the user's own hive and kept under
    /// UserData as well, where the unmanaged walk passes over it. A managed list that would
    /// not read takes nothing out, and the list then settles only a walk it matches whole.
    /// </summary>
    private static IReadOnlyList<string>? LessManagedCodes(IReadOnlyList<string>? names, IReadOnlyList<string>? managed)
    {
        if (names is null || managed is null || managed.Count == 0) return names;
        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in managed)
            if (UnpackRegistryProductCode(name) is { } code)
                codes.Add(code);
        return names.Where(name => UnpackRegistryProductCode(name) is not { } code || !codes.Contains(code)).ToList();
    }

    /// <summary>Whether every row in <paramref name="rows"/> is also in <paramref name="among"/>.</summary>
    private static bool EveryRowAmong(
        IEnumerable<(string ProductCode, string? UserSid, MsiInstallContext Context)> rows,
        IEnumerable<(string ProductCode, string? UserSid, MsiInstallContext Context)> among)
    {
        var have = new HashSet<string>(among.Select(RowKey), StringComparer.Ordinal);
        return rows.All(row => have.Contains(RowKey(row)));
    }

    /// <summary>One installation's code, account and context, as one key whatever their case.</summary>
    private static string RowKey((string ProductCode, string? UserSid, MsiInstallContext Context) row) =>
        row.ProductCode.ToUpperInvariant() + "|" + (row.UserSid ?? "").ToUpperInvariant() + "|" + (uint)row.Context;

    /// <summary>
    /// The program codes of the published lists that the programs of each account holding a
    /// key under <c>UserData</c> whose name is not a code are listed in, by account, for the
    /// recovery to ask about by code (<see cref="LocateProductsTheEnumerationMissed"/>); and how
    /// many such keys are under an account whose published lists could not all be read.
    ///
    /// A PROGRAM'S OWN PRODUCT KEY AND SOURCE LIST ARE IN ITS PUBLISHED LIST, not under
    /// <c>UserData</c>. A key under <c>UserData</c> whose name is no code can hold a program's
    /// records under a name that is not its code, and the walk can leave that program out, so
    /// the code of every program its account's published lists name is put to Windows.
    /// <see cref="UnreachableKeys"/> then holds the account's keys back wherever a name in
    /// those lists is not a code, or one of their codes was neither walked nor recovered, or
    /// its own keyed answer did not settle. The names that are not a code are counted here, by
    /// account.
    ///
    /// The system account's programs are listed in the per-machine list, in a managed list of
    /// its own where there is one, and in its own hive's list, which holds what SYSTEM
    /// installed per user. Any other account's programs are
    /// listed in its managed list and in the list in its own hive, which cannot be read while
    /// the hive is not loaded. A key under an account any of whose lists would not read is
    /// counted in <c>Unreachable</c>, as is a key the count holds and no account does.
    ///
    /// NOTHING IS READ ON A MACHINE WITH NO SUCH KEY, so its scan asks nothing more.
    /// </summary>
    private static PublishedCodes ReadPublishedCodes(FallbackRead fallback, PublishedListsRead? lists,
        CancellationToken ct)
    {
        if (fallback.UnparseableProductKeyNames == 0) return new(null, null, 0, null);
        if (fallback.UnparseableProductKeysByAccount is not { } byAccount || lists is null)
            return new(null, null, fallback.UnparseableProductKeyNames, null);

        var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var byAccountRows = new Dictionary<string, List<(string ProductCode, string? UserSid, MsiInstallContext Context)>>(
            StringComparer.OrdinalIgnoreCase);
        var unnamedByAccount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        // A key the total holds that no account does is one nothing here asked about.
        var unreachable = Math.Max(0, fallback.UnparseableProductKeyNames - byAccount.Values.Sum());
        foreach (var (account, keys) in byAccount)
        {
            ct.ThrowIfCancellationRequested();
            var read = lists.Of(account);
            if (read.Any(list => list.Names is null))
            {
                unreachable += keys;
                continue;
            }

            // A CODE THE ACCOUNT'S MANAGED LIST NAMES IS ONE MANAGED INSTALLATION, WHEREVER ELSE IT
            // IS PUBLISHED. Windows Installer keeps one registration of a program per user: a
            // managed installation takes over an unmanaged one, and an unmanaged one over a
            // managed one is refused (1945). The user's own hive keeps a published key for a
            // managed program as well, so its list names the program a second time. Read as
            // an unmanaged installation, that name stands for one no walk returns, and the key
            // would never be accounted for.
            var managed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var (names, _, context) in read)
                if (context == MsiInstallContext.UserManaged)
                    foreach (var name in names!)
                        if (UnpackRegistryProductCode(name) is { } code)
                            managed.Add(code);

            var rows = new List<(string ProductCode, string? UserSid, MsiInstallContext Context)>();
            var unnamed = 0;
            foreach (var (names, sid, context) in read)
                foreach (var name in names!)
                    if (UnpackRegistryProductCode(name) is { } code)
                    {
                        codes.Add(code);
                        if (context == MsiInstallContext.UserUnmanaged && managed.Contains(code)) continue;
                        rows.Add((code, sid, context));
                    }
                    else
                        unnamed++;
            byAccountRows[account] = rows;
            unnamedByAccount[account] = unnamed;
        }

        return new(codes, byAccountRows, unreachable, unnamedByAccount);
    }

    /// <summary>
    /// What <see cref="ReadPublishedCodes"/> read: every code to ask; for each account, the
    /// installation each code in its published lists stands for, by the account and context
    /// of the list that names it, a code its managed list names standing for the managed
    /// installation alone; the keys already counted as under an account whose
    /// lists could not all be read; and for each account, how many names in its published
    /// lists are not a program code. The collections are null where nothing was read.
    /// </summary>
    private sealed record PublishedCodes(
        IReadOnlyCollection<string>? Codes,
        IReadOnlyDictionary<string, List<(string ProductCode, string? UserSid, MsiInstallContext Context)>>? ByAccount,
        int Unreachable,
        IReadOnlyDictionary<string, int>? UnnamedByAccount);

    /// <summary>
    /// One published list of an account's programs: its key names, null where it would not
    /// read, with the account and context an installation it lists answers in.
    /// </summary>
    internal readonly record struct PublishedList(IReadOnlyList<string>? Names, string? Sid, MsiInstallContext Context);

    /// <summary>
    /// What one account's published lists say, as <see cref="StandingOf"/> weighs it: the
    /// program codes the lists that read name, and whether every list read and every name in
    /// them is a program code.
    /// </summary>
    internal sealed record AccountPublished(IReadOnlyCollection<string> Codes, bool Whole);

    /// <summary>
    /// The published lists of each account, read once in a scan, so every question put to an
    /// account's lists gets the same answer (<see cref="ReadPublishedCodes"/>,
    /// <see cref="StandingsOf"/>).
    ///
    /// THE SYSTEM ACCOUNT'S PROGRAMS ARE PUBLISHED IN THREE PLACES: the per-machine list, a
    /// managed list of its own where there is one, and the list in its own hive, which holds
    /// what SYSTEM installed per user for itself. Any other account's are published in its
    /// managed list and in the list in its own hive, which cannot be read while the hive is not
    /// loaded or is a temporary profile's (<see cref="IProductLists.PublishedNames"/>).
    /// </summary>
    internal sealed class PublishedListsRead(IProductLists lists, CancellationToken ct)
    {
        private readonly Dictionary<string, PublishedList[]> _lists = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, AccountPublished> _published = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>The account's published lists, read the first time it is asked about.</summary>
        internal PublishedList[] Of(string account)
        {
            if (_lists.TryGetValue(account, out var read)) return read;

            ct.ThrowIfCancellationRequested();
            read = string.Equals(account, LocalSystemAccount, StringComparison.OrdinalIgnoreCase)
                ?
                [
                    new(lists.PublishedNames(MsiInstallContext.Machine, null, ct), null, MsiInstallContext.Machine),
                    new(lists.PublishedNames(MsiInstallContext.UserManaged, account, ct), account,
                        MsiInstallContext.UserManaged),
                    new(lists.PublishedNames(MsiInstallContext.UserUnmanaged, account, ct), account,
                        MsiInstallContext.UserUnmanaged),
                ]
                :
                [
                    new(lists.PublishedNames(MsiInstallContext.UserManaged, account, ct), account,
                        MsiInstallContext.UserManaged),
                    new(lists.PublishedNames(MsiInstallContext.UserUnmanaged, account, ct), account,
                        MsiInstallContext.UserUnmanaged),
                ];
            _lists[account] = read;
            return read;
        }

        /// <summary>What the account's published lists say, null for a name that is not an account.</summary>
        internal AccountPublished? PublishedOf(string account)
        {
            if (!IsAccount(account)) return null;
            if (_published.TryGetValue(account, out var published)) return published;

            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var whole = true;
            foreach (var list in Of(account))
            {
                if (list.Names is null) { whole = false; continue; }
                foreach (var name in list.Names)
                    if (UnpackRegistryProductCode(name) is { } code) codes.Add(code);
                    else whole = false;
            }

            return _published[account] = new AccountPublished(codes, whole);
        }
    }

    /// <summary>What the published lists say of a product key no installation accounts for.</summary>
    internal enum UnlistedKeyStanding
    {
        /// <summary>A published list of its account names its code: a program no walk listed.</summary>
        Published,

        /// <summary>
        /// None of its account's lists that read names its code, and not every one read or
        /// holds only program codes, or the account's lists could not be read at all.
        /// </summary>
        ListsUnread,

        /// <summary>
        /// Its account's lists read whole and none names its code, and Windows Installer,
        /// asked about the code by code, did not settle which installations of it exist.
        /// </summary>
        Unsettled,

        /// <summary>
        /// Its account's lists read whole, none names its code, and its code's own keyed
        /// answer settled: no program is published under the key, and Windows Installer
        /// does not use it.
        /// </summary>
        PublishedNowhere,
    }

    /// <summary>
    /// What the published lists say of the key under <c>UserData</c> holding
    /// <paramref name="code"/> under an account, given what that account's lists
    /// say (<paramref name="published"/>, null where they were not read or the name is no
    /// account) and the codes whose keyed answer settled (<paramref name="answered"/>).
    ///
    /// WINDOWS INSTALLER FINDS A PROGRAM ONLY THROUGH ITS PUBLISHED KEY, which holds its package
    /// code and its source list, in one of the account's published lists. The key under
    /// <c>UserData</c> holds the program's <c>InstallProperties</c> and is reached from the
    /// published key by the same code. Where no published list names the code, every repair,
    /// removal, install and upgrade by code is refused or passes the key by, and the cached
    /// package it records is not opened. A reinstall from the program's own package is a first
    /// install and removes that cached package itself.
    ///
    /// READ WHOLE, OR NOTHING IS SETTLED. A list that did not read may name the code, and a name
    /// that is not a code is a published program no call can name, which may be this key's. The
    /// system account's own list in its hive is the only thing that tells a program SYSTEM
    /// installed per user for itself from a key published nowhere: to an administrator Windows
    /// Installer answers that both are absent, and a keyed read in the account
    /// <c>S-1-5-18</c> is refused. So that list must read like the others.
    ///
    /// A CODE WHOSE OWN ANSWER DID NOT SETTLE SETTLES NOTHING here either: which installations
    /// of it exist is not established.
    ///
    /// WHILE A PROGRAM IS BEING INSTALLED, Windows Installer writes its key under <c>UserData</c>
    /// before its published key, both inside the install script, so for that moment a live
    /// program reads as published nowhere. A scan made then can offer what the key would hold.
    /// Nothing is moved or deleted on it: before a Move or Delete, the batch waits while Windows Installer
    /// is busy and puts every file to this check again under a watch on the records
    /// (<see cref="BatchCheck"/>), by which time the key is published or the watch has seen it change.
    /// </summary>
    internal static UnlistedKeyStanding StandingOf(
        string code, AccountPublished? published, IReadOnlyCollection<string> answered)
    {
        // Compared as codes, case ignored, whatever comparer the collections were made with.
        if (published is null) return UnlistedKeyStanding.ListsUnread;
        if (published.Codes.Contains(code, StringComparer.OrdinalIgnoreCase)) return UnlistedKeyStanding.Published;
        if (!published.Whole) return UnlistedKeyStanding.ListsUnread;
        return answered.Contains(code, StringComparer.OrdinalIgnoreCase)
            ? UnlistedKeyStanding.PublishedNowhere
            : UnlistedKeyStanding.Unsettled;
    }

    /// <summary>
    /// Marks each row in <paramref name="claimed"/> that only the registry fallback named, and that
    /// only keys published nowhere name (<see cref="RegisteredPackage.RecordPublishedNowhere"/>),
    /// by the verdict <see cref="StandingOf"/> gave each key in <paramref name="standings"/>, in
    /// the order of <paramref name="unlisted"/>.
    ///
    /// A FILE IS MARKED ONLY WHERE EVERY RECORD NAMING IT IS ONE SUCH KEY'S PACKAGE. A record of a
    /// patch, of a key whose name is not a code, with no account, or of a key a published list names
    /// or whose standing was not settled leaves the path unmarked, since Windows Installer may open
    /// the file for that record. A row that an installation Windows Installer lists claimed carries
    /// that product's code and is left unmarked, the fallback having added no row of its own on
    /// that path.
    ///
    /// NOTHING IS MARKED WHERE A READ OF THE REGISTRY'S RECORDS FAILED
    /// (<paramref name="anyRecordUnread"/>): a record that did not read may name the same path and
    /// belong to a program Windows Installer does open, so a missing file is dropped from the count
    /// only where every record that could name it was read.
    ///
    /// The row stays in <paramref name="claimed"/>: it is still claimed by its path and its file is
    /// kept as before. Only what the missing-files warning counts changes.
    /// </summary>
    internal static void MarkRecordsPublishedNowhere(
        Dictionary<string, RegisteredPackage> claimed,
        IReadOnlyList<RegistryPackageRecord>? records,
        IReadOnlyList<RegistryProductEntry> unlisted,
        IReadOnlyList<UnlistedKeyStanding> standings,
        bool anyRecordUnread)
    {
        if (records is null || anyRecordUnread) return;

        var nowhere = new HashSet<AccountCode>();
        for (var i = 0; i < unlisted.Count; i++)
            if (standings[i] == UnlistedKeyStanding.PublishedNowhere)
                nowhere.Add(new AccountCode(unlisted[i].Account, unlisted[i].Code));
        if (nowhere.Count == 0) return;

        var named = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var namedElsewhere = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var record in records)
        {
            if (!record.IsPatch && record.Account is { } account && record.Code is { } code
                && nowhere.Contains(new AccountCode(account, code)))
                named.Add(record.Path);
            else
                namedElsewhere.Add(record.Path);
        }

        foreach (var path in named)
            if (!namedElsewhere.Contains(path)
                && claimed.TryGetValue(path, out var row) && row.ProductCode.Length == 0)
                claimed[path] = row with { RecordPublishedNowhere = true };
    }

    /// <summary>
    /// <see cref="StandingOf"/> for each of <paramref name="unlisted"/>, in order. With no
    /// published lists to read (<paramref name="lists"/> null) every key's lists are unread.
    /// </summary>
    private static UnlistedKeyStanding[] StandingsOf(
        IReadOnlyList<RegistryProductEntry> unlisted, PublishedListsRead? lists, IReadOnlyCollection<string> answered) =>
        unlisted.Select(entry => StandingOf(entry.Code, lists?.PublishedOf(entry.Account), answered)).ToArray();

    /// <summary>
    /// The keys under <c>UserData</c> whose name is not a code that no published list could
    /// account for (<see cref="EnumerationCensus.UnparseableProductKeysUnreachable"/>): those
    /// <see cref="ReadPublishedCodes"/> counted, and every such key of an account whose
    /// published lists hold a name that is not a code, or one of whose published codes has no
    /// installation, in the account and context of the list naming it (a code the managed list
    /// names, in the managed context alone), that the walk returned or the recovery found. A code whose own keyed answer did not
    /// settle (<paramref name="unsettled"/>) settles nothing, as which of its installations
    /// exist is not established.
    ///
    /// IN THE LIST'S OWN ACCOUNT AND CONTEXT, NOT BY CODE. A code installed per machine and
    /// listed in an account's own list as well is two programs to Windows Installer, and the
    /// per-machine one being asked says nothing of the other.
    ///
    /// A PUBLISHED CODE WINDOWS ANSWERS WITH NO INSTALLATION IS A PROGRAM NOBODY ASKED. Windows
    /// Installer's walks leave some programs out even when asked by code: those SYSTEM
    /// installed per user, and per-user programs that are advertised only, which a program
    /// whose records sit under a name that is not its code can be. Such a program could be
    /// the one the key holds, so the key is not accounted for.
    ///
    /// A NAME IN THE ACCOUNT'S PUBLISHED LISTS THAT IS NOT A CODE LEAVES THE KEY UNACCOUNTED FOR.
    /// It is a program no Windows Installer call can name, so nothing asked it, and it could
    /// be the program whose records the key holds. A list holding only such names accounts
    /// for nothing.
    ///
    /// <c>AccountedFor</c> is how many of the other keys their account's lists account for
    /// in one of two shapes: under the system account, every code they name a per-machine
    /// program's; under any other account, every code they name a program that account
    /// installed per user, managed or not. These are the keys that withhold no superseded
    /// patch. <c>AccountsAccountedFor</c> is the accounts whose keys are all among them, empty
    /// where a key belongs to no account read here; a stopped patch list of one of these is
    /// read one installation at a time (<see cref="WalkEachPatchList"/>).
    ///
    /// LISTS THAT READ WHOLE AND NAME NOTHING ACCOUNT FOR THE KEY IN BOTH SHAPES. They are
    /// the account's own published lists (a user account's own list is read only from the
    /// hive in its own profile folder, <see cref="IProductLists.PublishedNames"/>), so the
    /// account has no published program. A program whose records are under the key is then
    /// published nowhere: no Windows Installer call names it, and nothing can ask Windows
    /// Installer to repair, patch or remove it. Every cached-file value under the key is
    /// claimed by path whatever its name.
    ///
    /// EVERY PROGRAM THE LISTS NAME WAS ASKED ABOUT ITS PATCHES, THE KEY'S OWN PROGRAM WHERE IT
    /// HAS ONE. A user account's program settles only where Windows Installer answered for it
    /// by its code in that account and context, through the walk or by code. A managed
    /// program's patches, and each one's State, it answers from its key under
    /// <c>Installer\Managed</c>, the same whichever account asks, and to a process running as
    /// the account it lists an unmanaged program from its published key and answers for its
    /// patches there, so either can be the key's program and is asked whatever its key under
    /// <c>UserData</c> is named. To any other process, the local system included, it finds
    /// another account's unmanaged program only through that program's key under
    /// <c>UserData</c> by its code (<see cref="ListingCoversTheWalk"/>), and answers that it
    /// knows no such program where that key has a name that is not its code, so such a program
    /// settles only where it is not the key's, and where it is the key's it keeps the key
    /// unaccounted for. With every list read whole and every program in them settled, every
    /// published program the key could belong to has been asked. The account's own list in its
    /// hive must still read, so a key of an account whose hive is not loaded stays unaccounted
    /// for (<see cref="ReadPublishedCodes"/>). Which account the process runs as decides only
    /// which of these is so, not whether the key is accounted for, so a process that could not
    /// read its own account is treated the same.
    /// </summary>
    private static (int Unreachable, int AccountedFor, HashSet<string> AccountsAccountedFor) UnreachableKeys(
        PublishedCodes published,
        FallbackRead fallback,
        List<(string ProductCode, string? UserSid, MsiInstallContext Context)> products,
        List<(string ProductCode, string? Sid, MsiInstallContext Context)> recovered,
        HashSet<string> unsettled)
    {
        var accountsAccountedFor = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (published.ByAccount is null) return (published.Unreachable, 0, accountsAccountedFor);

        var settled = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in products.Concat(recovered))
            if (!unsettled.Contains(row.ProductCode))
                settled.Add(RowKey(row));

        var unreachable = published.Unreachable;
        var accountedFor = 0;
        foreach (var (account, rows) in published.ByAccount)
        {
            var keys = fallback.UnparseableProductKeysByAccount![account];
            if (published.UnnamedByAccount![account] > 0 || !rows.All(row => settled.Contains(RowKey(row))))
                unreachable += keys;
            else if (string.Equals(account, LocalSystemAccount, StringComparison.OrdinalIgnoreCase)
                         ? rows.All(row => row.Context == MsiInstallContext.Machine)
                         : rows.All(row => (row.Context is MsiInstallContext.UserUnmanaged or MsiInstallContext.UserManaged)
                               && string.Equals(row.UserSid, account, StringComparison.OrdinalIgnoreCase)))
            {
                accountedFor += keys;
                accountsAccountedFor.Add(account);
            }
        }

        // A key the total holds and no account does belongs to no account read here, so no
        // account's keys are all accounted for.
        if (fallback.UnparseableProductKeyNames > fallback.UnparseableProductKeysByAccount!.Values.Sum())
            accountsAccountedFor.Clear();
        return (unreachable, accountedFor, accountsAccountedFor);
    }

    /// <summary>
    /// One walk of the product list for <paramref name="userSid"/> in
    /// <paramref name="context"/> from index 0, for <see cref="EnumerateProducts"/> and
    /// <see cref="WalkEachList"/>. <c>Refusal</c> is null where the walk ran to the end of
    /// the list, and otherwise makes the exception the scan refuses with where no walk does.
    /// It is made only where it is thrown, so a walk whose list is then settled by name
    /// formats no message.
    /// <c>StoppedAtARow</c> is true where a row ended the walk, refused access included, and
    /// false where it reached the end or spent the index budget. <c>RowUnread</c> is true
    /// where a row that did not read ended it.
    /// </summary>
    private (List<(string ProductCode, string? UserSid, MsiInstallContext Context)> Products, int UnreadableRows,
        Func<Exception>? Refusal, bool StoppedAtARow, bool RowUnread) WalkProducts(
        string? userSid, MsiInstallContext context, CancellationToken ct)
    {
        var results = new List<(string, string?, MsiInstallContext)>();
        var productCode = new char[Msi.GuidBufferLength];
        int unreadableRows = 0;
        uint lastError = MsiError.Success;
        bool reachedEnd = false;

        // THE INDEX ADVANCES ONLY PAST A ROW THAT READ, which is what
        // MsiEnumProductsEx documents: "The index should be incremented, only if
        // the previous call has returned ERROR_SUCCESS." A row that does not read
        // ends the walk, and the check after the loop makes it the walk's refusal.
        //
        // Do not turn that stop into a skip. The API documents its output buffers
        // for ERROR_SUCCESS and ERROR_MORE_DATA only, so a row that did not read
        // names no product, and a walk that stepped past it would hand the rest of
        // the scan a list short of a product the walk cannot name. The rows after
        // it would also be asked for at an index the documentation says not to use.
        for (uint index = 0; index < MaxProductIndex; index++)
        {
            ct.ThrowIfCancellationRequested();

            // Zero the GUID buffer between iterations so a previous
            // call's longer GUID can't leak via BufferToString's null-
            // scan if the next call wrote a shorter string. The MSI
            // API zero-terminates so this is belt-and-braces, but the
            // belt is cheap.
            Array.Clear(productCode);

            // Buffer and length are both per row, because the retry
            // below hands back a buffer sized to the row that needed
            // it. Sizing every row from the constant keeps the length
            // this call declares true of the buffer it passes.
            var sidBuffer = new char[SidBufferLength];

            // pcchSid is the buffer size in characters including the
            // null terminator on the Win32 input. On Success the API
            // updates it to the count EXCLUDING the terminator. Pass
            // the full SidBufferLength so any plausible SID fits on
            // the first call.
            uint sidLen = SidBufferLength;

            var error = _msi.EnumProducts(
                productCode: null,
                userSid: userSid,
                context: context,
                index: index,
                installedProductCode: productCode,
                installedContext: out var installedContext,
                sid: sidBuffer,
                sidLength: ref sidLen);

            if (error == MsiError.MoreData)
            {
                // MoreData asks for a larger SID buffer. Real-world SIDs are
                // ~45 chars and the first call passes 256, so no ordinary SID
                // needs it. On MoreData pcchSid carries the SID length
                // EXCLUDING the terminator ("not including the terminating NULL
                // character", MsiEnumProductsExW on pcchSid), and the documented
                // retry size is that count plus one for the null the buffer must
                // also hold.
                //
                // Windows can also answer MoreData for a product key whose name
                // is too long to be a packed product code. No SID buffer helps
                // there: the retry answers MoreData again, and the row stops the
                // walk as a row that did not read.
                sidLen++;
                sidBuffer = new char[sidLen];

                error = _msi.EnumProducts(
                    productCode: null,
                    userSid: userSid,
                    context: context,
                    index: index,
                    installedProductCode: productCode,
                    installedContext: out installedContext,
                    sid: sidBuffer,
                    sidLength: ref sidLen);
            }

            // Every classification below sits AFTER the retry so it judges
            // whichever call produced this row's answer. With the access check
            // above the retry, an AccessDenied returned BY the retry would reach
            // the arm for a row that did not read, and the scan would refuse
            // saying an entry came back unreadable when Windows had refused
            // access.
            if (error == MsiError.NoMoreItems)
            {
                reachedEnd = true;
                break;
            }

            if (error == MsiError.AccessDenied)
                return (results, unreadableRows, () => new LocalisedAccessException(Strings.Error_MsiAccessDenied, Strings.Error_NothingRemoved), true, false);

            lastError = error;

            if (error == MsiError.Success)
            {
                var code = BufferToString(productCode);
                if (code.Length == 0)
                {
                    // A Success return that wrote no product code is a row that
                    // did not read: there is no code to read the product's
                    // cached package with, so its file would be missing from the
                    // registered set. It stops the walk like any other such row,
                    // and the refusal carries the code the call returned, which
                    // is Success.
                    unreadableRows++;
                    break;
                }

                // Clamp sidLen against the buffer length defensively
                // in case the API ever returns a value larger than the
                // buffer accepted (which would be a Win32 bug, but
                // bounding it here means an unbounded read can never
                // reach the managed string constructor).
                var safeSidLen = (int)Math.Min(sidLen, (uint)sidBuffer.Length);
                var sid = (installedContext != MsiInstallContext.Machine && safeSidLen > 0)
                    ? new string(sidBuffer, 0, safeSidLen)
                    : null;
                results.Add((code, sid, installedContext));
            }
            else
            {
                // Any other return is a row that did not read,
                // ERROR_BAD_CONFIGURATION among them, which MsiEnumProductsEx
                // documents as a per-row return.
                unreadableRows++;
                break;
            }
        }

        // The refusal for a row that did not read. It sits after the loop rather
        // than in each arm, so an arm that counted a row and carried on is refused
        // here as well, and the walk cannot return with a row unread. It comes
        // before the check below because a walk stopped by an unread row has not
        // reached the end either, and would otherwise be refused under the message
        // for a list that never ended.
        if (unreadableRows > 0)
            return (results, unreadableRows, () => new LocalisedInvalidOperationException(
                string.Format(Strings.Error_MsiNonSuccess, lastError,
                    results.Count, Helpers.DisplayHelpers.PluraliseProduct(results.Count)), Strings.Error_NothingRemoved), true, true);

        // Hitting the index cap is not a clean end: the enumeration ran out of
        // budget rather than reporting NoMoreItems, so everything past the cap
        // would be unseen and classified orphaned. Cannot happen on a real
        // machine (nobody has 10,000 products), but if it ever did it falls to
        // the catastrophic side, so fail loudly rather than truncate silently.
        //
        // This carries its own message and must not share the one above. Every
        // row before the cap read, so there is no unreadable entry to report, and
        // the error code is the last row's, which is Success whenever the list
        // simply never terminated.
        if (!reachedEnd)
            return (results, unreadableRows, () => new LocalisedInvalidOperationException(
                string.Format(Strings.Error_MsiEnumerationNeverEnded, MaxProductIndex, lastError,
                    results.Count, Helpers.DisplayHelpers.PluraliseProduct(results.Count)), Strings.Error_NothingRemoved), false, false);

        return (results, unreadableRows, null, false, false);
    }

    /// <summary>
    /// Converts a fixed-size MSI char[] buffer to a managed string by
    /// trimming at the first null terminator. Used for fixed-size GUID
    /// out-buffers where the API doesn't return a length count.
    /// </summary>
    private static string BufferToString(char[] buffer)
    {
        var len = Array.IndexOf(buffer, '\0');
        return len < 0 ? new string(buffer) : new string(buffer, 0, len);
    }

    private const int MaxPatchIndex = 10_000;
    private const int MaxConsecutiveNonSuccess = 20;

    /// <summary>
    /// Enumerates one product's patches. <c>Incomplete</c> reports that at least
    /// one row was skipped, which costs this product's claim on whatever patch
    /// the row named. The scan counts the product once in
    /// <c>unreadableProducts</c>, and withholds the removable class unless the
    /// registry holds a patch listing for that installation's own account naming
    /// every patch this returned (<see cref="RegistryHoldsWhatWasLost"/>).
    ///
    /// A sustained run of unreadable rows for ONE product ends that product's
    /// enumeration and returns <c>Incomplete</c>, rather than aborting the whole
    /// scan. The failure is one product's, and the machinery the product loop
    /// runs contains it: the product counts once in the unreadable tally, the
    /// registry fallback still claims that product's cached files so none are
    /// offered, and each superseded patch is either asked about by name or withheld
    /// with the rest of the removable class. So where every index of a per-user
    /// installation refuses identically, the scan
    /// declines to assert a patch list Windows will not hand over, rather than
    /// losing the whole scan over it. The AccessDenied and never-ended-cap refusals
    /// below are a machine-level breakdown, and the product loop lets them refuse
    /// the scan. <see cref="FoldRecoveredPatchSet"/> walks through
    /// <see cref="WalkPatchList"/>, so a refusal reaches it with the rows returned before
    /// it.
    ///
    /// A WALK THAT MEETS A ROW IT CANNOT READ IS MADE AGAIN FROM THE FIRST INDEX
    /// (<see cref="WalkRestarts.KeyedWalk"/>), whether it skipped the row, was abandoned
    /// or was refused access, and the first walk that reads every row to the end is the
    /// product's patch list. Where none does, the first walk stands: its rows and
    /// <c>Incomplete</c>, its breadcrumb, or its refusal.
    /// </summary>
    /// <param name="failureLog">
    /// The run's budget for the abandonment breadcrumb, which is one entry per
    /// product and so unbounded on a machine where the condition is general.
    /// Owned by the caller because the run, not one product, is what it bounds.
    /// </param>
    private (List<(string PatchCode, string? UserSid, MsiInstallContext Context)> Patches, bool Incomplete)
        EnumeratePatches(
        string productCode,
        string? userSid,
        MsiInstallContext context,
        WalkRestarts restarts,
        CancellationToken ct,
        PerItemFailureLog failureLog)
    {
        var walk = WalkPatchList(productCode, userSid, context, restarts, ct, failureLog);
        if (walk.Refusal is not null) throw walk.Refusal;

        return (walk.Patches, walk.Incomplete);
    }

    /// <summary>
    /// <see cref="EnumeratePatches"/>' walk, handing back a refusal with the rows returned
    /// before it rather than throwing it, for <see cref="FoldRecoveredPatchSet"/>.
    /// </summary>
    private (List<(string PatchCode, string? UserSid, MsiInstallContext Context)> Patches, bool Incomplete,
        Exception? Refusal)
        WalkPatchList(
        string productCode,
        string? userSid,
        MsiInstallContext context,
        WalkRestarts restarts,
        CancellationToken ct,
        PerItemFailureLog failureLog)
    {
        var walk = restarts.KeyedWalk(
            () => WalkPatches(productCode, userSid, context, ct),
            walked => !walked.MetAnUnreadRow);

        if (walk.Abandoned is { } abandoned)
            LogPatchEnumerationAbandoned(productCode, context, userSid, abandoned.Error, abandoned.Index,
                failureLog, abandoned.Cause);

        return (walk.Patches, walk.Incomplete, walk.Refusal);
    }

    /// <summary>
    /// One walk of a product's patch list from index 0, for <see cref="WalkPatchList"/>.
    /// <c>Abandoned</c> carries what the breadcrumb records where a run of unreadable rows
    /// ended the walk, and <c>Refusal</c> the exception for a walk Windows refused, which
    /// <see cref="EnumeratePatches"/> throws.
    /// <c>MetAnUnreadRow</c> is true where a row did not read, and false where every row
    /// read to the end or the walk spent the index budget.
    /// </summary>
    private (List<(string PatchCode, string? UserSid, MsiInstallContext Context)> Patches, bool Incomplete,
        (uint Error, uint Index, string Cause)? Abandoned, Exception? Refusal, bool MetAnUnreadRow)
        WalkPatches(
        string productCode,
        string? userSid,
        MsiInstallContext context,
        CancellationToken ct)
    {
        var results = new List<(string, string?, MsiInstallContext)>();
        var patchCode = new char[Msi.GuidBufferLength];
        var targetProductCode = new char[Msi.GuidBufferLength];
        int consecutiveNonSuccess = 0;
        bool incomplete = false;
        uint lastError = MsiError.Success;
        bool reachedEnd = false;

        for (uint index = 0; index < MaxPatchIndex; index++)
        {
            ct.ThrowIfCancellationRequested();

            // Match EnumerateProducts: zero the GUID buffers between
            // iterations so a previous call's longer GUID can't leak via
            // BufferToString's null-scan if the next call wrote a shorter
            // string. The MSI API zero-terminates so this is belt-and-
            // braces; the belt is cheap.
            Array.Clear(patchCode);
            Array.Clear(targetProductCode);

            uint sidLen = 0;

            var error = _msi.EnumPatches(
                productCode: productCode,
                userSid: userSid,
                context: context,
                filter: MsiPatchFilter.All,
                index: index,
                patchCode: patchCode,
                targetProductCode: targetProductCode,
                targetProductContext: out var patchContext,
                targetUserSid: null,
                targetUserSidLength: ref sidLen);

            if (error == MsiError.NoMoreItems)
            {
                reachedEnd = true;
                break;
            }

            if (error == MsiError.AccessDenied)
                // Match the product loop: an API refusal must land on the scan,
                // not on the verdict. Breaking here would yield zero patches for
                // this product without recording the loss, so neither the
                // scan-wide removable withholding nor the both-sources-degraded
                // gate would see it and the scan would report itself complete
                // while short of a claim. That is what separates it from the run
                // of unreadable rows that degrades instead (below): the run
                // returns Incomplete, where a break would return with the flag
                // still false. The scan command's catch routes this to a dialog
                // and to crash.log.
                return (results, incomplete, null, new LocalisedAccessException(Strings.Error_MsiAccessDenied, Strings.Error_NothingRemoved), true);

            lastError = error;

            if (error == MsiError.Success || error == MsiError.MoreData)
            {
                var code = BufferToString(patchCode);
                if (code.Length == 0)
                {
                    // An empty patch GUID accepted as success would fail the
                    // follow-up GetPatchInfo reads and drop the patch from the
                    // registered set (the unsafe direction). Count it against
                    // the tolerance rather than adding an empty row.
                    consecutiveNonSuccess++;
                    incomplete = true;
                    // A run of empty GUIDs is the same "this product's rows are
                    // unreadable" state as the non-success arm below, and degrades
                    // the same way: end this product's enumeration, mark it
                    // incomplete, leave the scan running (see this method's summary
                    // and the non-success arm for why one product's loss is not the
                    // scan's).
                    if (consecutiveNonSuccess >= MaxConsecutiveNonSuccess)
                        return (results, incomplete, (error, index, "empty-guid-run"), null, true);
                    continue;
                }

                consecutiveNonSuccess = 0;
                results.Add((code, userSid, patchContext));
            }
            else
            {
                consecutiveNonSuccess++;
                incomplete = true;
                // ERROR_UNKNOWN_PRODUCT REACHES HERE AND MUST KEEP REACHING HERE.
                // This call names a product, so unlike the machine-wide one the
                // code can carry its documented meaning ("The product that
                // szProduct specifies is not installed on the computer in the
                // specified contexts"), and read that way it would say this
                // product holds no patches and cost nothing. It is not read that
                // way on purpose. The product came out of the product
                // enumeration moments earlier, so the two answers contradict each
                // other, and the reading that fits both is that the identity or
                // the context this call was given did not round-trip, which is a
                // registration this scan cannot see the patch list of rather than
                // a product with no patches. Taking the absence at face value
                // would drop that product's Applied claims and let a patch it
                // still holds be offered. The contradiction is information, not
                // an answer, so it degrades like any other unreadable row.
                //
                // One product whose patch rows keep coming back unreadable is a
                // per-product loss, not a scan failure: stop enumerating THIS
                // product's patches and return Incomplete so the caller records
                // one unreadable product and carries on. Nothing is offered on the
                // strength of the rows it did not read. The registry fallback claims
                // this product's cached .msp/.msi files independently of the API, so
                // none looks orphaned. Each superseded patch is put to this product
                // by the patch's own code, so one it still holds is kept whatever this
                // list missed, and unless the registry holds a patch listing for this
                // installation's own account naming every patch this list returned,
                // the removable class is withheld scan-wide. Declining to name a patch
                // list Windows refuses to return beats guessing at one. A whole-machine
                // breakdown refuses the scan instead: see the AccessDenied arm above and the
                // never-ended cap below.
                if (consecutiveNonSuccess >= MaxConsecutiveNonSuccess)
                    return (results, incomplete, (error, index, "unreadable-row-run"), null, true);
            }
        }

        // See EnumerateProducts: hitting the cap is an unterminated
        // enumeration, not a clean end. Fail loudly rather than truncate, and
        // keep its own message for the reason given there.
        if (!reachedEnd)
            return (results, incomplete, null, new LocalisedInvalidOperationException(
                string.Format(Strings.Error_MsiPatchEnumerationNeverEnded, MaxPatchIndex, lastError,
                    results.Count, Helpers.DisplayHelpers.PluralisePatch(results.Count)), Strings.Error_NothingRemoved), false);

        return (results, incomplete, null, null, incomplete);
    }

    /// <summary>
    /// Records that one installation's patch enumeration was abandoned after a full run
    /// of unreadable rows, in the product loop or while listing a recovered installation's
    /// patches (<see cref="FoldRecoveredPatchSet"/>).
    /// Dev-facing crash-log breadcrumb only, deliberately not localised and never
    /// surfaced. Nothing the user sees and nothing the opt-in report carries says which
    /// product's patch list was abandoned, and diagnosing a superseded file held back
    /// needs exactly that identity. This entry is the one record of which product it
    /// was; without it, pinning a report to a product takes somebody running the Windows
    /// Installer API by hand on that machine. Carries the product code, its install
    /// context and SID (the round-trip that fails when the SID is one the enumerator
    /// emits but rejects), the last error code, and the index reached.
    /// </summary>
    /// <param name="cause">
    /// Which arm abandoned: a run of rows the API returned as success with an
    /// empty GUID, or a run of non-success returns. Two causes and not one per
    /// product, on purpose. The budget keys on it, so per-product causes would
    /// buy an entry each and leave no budget at all, where these two keep the
    /// distinction that matters: a machine failing one way throughout does not
    /// hide a single product failing the other way at product 400. The entries
    /// themselves carry the product identity, and the first twenty of those are
    /// logged in full whatever their cause.
    /// </param>
    private static void LogPatchEnumerationAbandoned(
        string productCode, MsiInstallContext context, string? userSid, uint lastError, uint index,
        PerItemFailureLog failureLog, string cause) =>
        failureLog.Record(new InvalidOperationException(
            $"Patch enumeration abandoned for product {productCode} (context {context}, SID {userSid ?? "none"}) " +
            $"after {MaxConsecutiveNonSuccess} consecutive unreadable rows; last error code {lastError}, reached index {index}."),
            cause);

    /// <summary>
    /// One property read's outcome. The returned value alone cannot carry it:
    /// an empty string means both "this record has no such property" and "the
    /// read failed", and for LocalPackage those are opposite facts. A benign
    /// absence is a product that never had a cached package to lose. A failed
    /// read is a product that has one, still needs it, and whose claim on it has
    /// just gone missing from the scan. Both reach the call site as "", so the
    /// call site cannot skip the row on the second the way it safely skips it on
    /// the first unless the outcome travels with the value.
    ///
    /// <paramref name="NotRegistered"/> NARROWS <paramref name="Unreadable"/>
    /// rather than replacing it, and the pairing is deliberate: the read produced
    /// no value, so every caller that only asks "did I get an answer" keeps the
    /// behaviour it has, and a caller that has to tell an absent record from a failed
    /// read can ask the narrower question. It is set only for a code documented as meaning the
    /// record itself is not there, which is a positive answer about the machine
    /// and not a failure to read one.
    ///
    /// <paramref name="PatchNotHeld"/> NARROWS IT AGAIN, AND ONLY THE PATCH READ SETS
    /// IT. <see cref="GetPatchProperty"/> sets it for the one return an installation
    /// gives when it holds no record of the patch asked about; see
    /// <see cref="IsPatchNotHeld"/>. <paramref name="NotRegistered"/> carries that
    /// return and ERROR_UNKNOWN_PRODUCT alike, and the second is an answer about the
    /// installation rather than the patch, so a caller that has already established the
    /// installation is there asks this instead.
    ///
    /// <paramref name="Error"/> IS THE RETURN THE PRODUCT READ STOPPED AT, and
    /// <see cref="MsiError.Success"/> where it gave a value. A caller that has to act on one return
    /// and no other, ERROR_BAD_CONFIGURATION among them, reads it here: two different failures are
    /// both <paramref name="Unreadable"/> with an empty value. Only the product read sets it.
    /// </summary>
    internal readonly record struct PropertyRead(
        string Value, bool Unreadable, bool NotRegistered = false, bool PatchNotHeld = false,
        uint Error = MsiError.Success)
    {
        /// <summary>
        /// The answers that stand in the scan without a second read: a value, a property
        /// present and empty, a property not set, and the answer that the installation
        /// asked holds no record of the patch (<see cref="IsPatchNotHeld"/>). Each is
        /// Windows Installer's answer about the record. Every other answer is read again,
        /// ERROR_UNKNOWN_PRODUCT among them: the scan asks only about installations it has
        /// listed, every reader of the scan's reads takes that answer as a read that did not
        /// answer, and a read made a moment later can answer for the record.
        ///
        /// Most installations a scan asks about a patch hold no record of it, so were that
        /// answer read again, nearly every pairing would be read three times.
        /// </summary>
        internal static bool StandsInTheScan(PropertyRead read) => !read.Unreadable || read.PatchNotHeld;

        /// <summary>
        /// The answers that stand for a read about a patch that a list Windows Installer gave
        /// this scan names the installation as holding: a value, a property present and
        /// empty, and a property not set. The answer that the installation holds no record of
        /// the patch contradicts that list, which is why every reader of such a read takes it
        /// as a read that did not answer, and it is read again.
        /// </summary>
        internal static bool StandsWhereListedAsHeld(PropertyRead read) => !read.Unreadable;

        /// <summary>
        /// The answers that stand for a read made after one that did not: a value, and
        /// nothing else. A record that a transaction is rewriting can read as absent for a
        /// moment, so an answer that the property is not set, is empty, or that the
        /// installation holds no record of the patch, read just after an error, stands for
        /// nothing, and the first read's answer is the one taken.
        /// </summary>
        internal static bool StandsAfterAnError(PropertyRead read) => !read.Unreadable && read.Value.Length > 0;

        /// <summary>Whether two reads of one property gave the same value, compared exactly.</summary>
        internal static bool Agree(PropertyRead one, PropertyRead other) =>
            string.Equals(one.Value, other.Value, StringComparison.Ordinal);
    }

    /// <summary>
    /// HALF the rule that decides whether a patch's cached file is offered, from its
    /// State and Uninstallable values exactly as <c>MsiGetPatchInfoEx</c> returned
    /// them. The other half is
    /// <see cref="JudgeAndWithholdAgainstEveryProductPatchSet"/> and a row this returns true for
    /// is still withheld unless every product sharing the patch passes that.
    /// **Nothing may read this alone as permission to remove a file.**
    ///
    /// SUPERSEDED ONLY, WHICH IS STATE 2 AND NOT <c>2 or 4</c>. An obsoleted patch is not
    /// offered. It is counted at scan time, off the machine rather than off the offer.
    /// Widening this test to 4 would offer every obsoleted patch that passes the same
    /// tests, under the superseded label.
    ///
    /// WHAT EACH HALF IS WORTH, because the two are not the same kind of fact. The
    /// State half carries real information: Windows has computed that a later patch
    /// took over this one's fixes. It does not say the cached file is spare, and
    /// Microsoft's own words for the state are "applied to this product instance but
    /// is superseded". The Uninstallable half reports whether Windows can UNDO this
    /// patch, which its own reference page gives eight causes for, the commonest being
    /// that the patch author never set the AllowRemoval row. So a positively read "0"
    /// says this patch cannot be rolled back, and nothing about whether anything still
    /// reads the file.
    ///
    /// AND ON ITS OWN THE CONJUNCT ASKS THE WRONG PATCH. Against real patches it
    /// behaves as a vendor filter pointing the wrong way: every patch in Office 2010
    /// SP2 declares itself removable, so the conjunct alone refuses all of them, and
    /// Adobe patches can declare themselves not removable, so it alone passes them.
    /// The declaration tracks the vendor rather than the risk. The risk turns on
    /// whether the patch that SUPERSEDED this one can be uninstalled, which this never
    /// reads, and that is what the other half reads.
    ///
    /// Both directions fail safe. An unparseable State leaves the parsed value at 0
    /// (not a patch), and only a positively read "0" for Uninstallable clears the
    /// second test, so an empty or unreadable answer refuses here. A superseded patch
    /// whose Uninstallable answers empty is answered by its own record instead
    /// (<see cref="OwnRecordHoldsNoUninstallable"/>).
    /// </summary>
    internal static bool IsRemovablePatch(string stateValue, string uninstallableValue)
    {
        int.TryParse(stateValue, out var patchState);
        return patchState == 2 && uninstallableValue == "0";
    }

    /// <summary>
    /// Whether a State and an Uninstallable value that both read, for one pairing of a
    /// patch and a product, still leave that pairing's own verdict unestablished. An
    /// empty value is present and empty or not recorded at all, and it answers nothing:
    /// an empty State does not say whether the patch is applied or superseded, and an
    /// empty Uninstallable beside a superseded State does not say whether the patch can
    /// be rolled back, which is what the removable verdict turns on. Either is counted as
    /// a read that did not answer, never as a claim on the file.
    ///
    /// AN EMPTY UNINSTALLABLE BESIDE ANY OTHER STATE DECIDES NOTHING, and the pairing
    /// stays a claim. An applied or obsoleted patch holds its cached file whether or not
    /// it can be uninstalled, so its State alone keeps the file.
    ///
    /// WHAT TURNS ON THIS IS WHICH COUNT A KEPT FILE IS IN, NEVER WHETHER IT IS KEPT.
    /// Neither shape can pass <see cref="IsRemovablePatch"/>. Where a superseded pairing's
    /// own record holds no Uninstallable value, that record answers for it
    /// (<see cref="OwnRecordHoldsNoUninstallable"/>), every caller asks it beside this, and
    /// the pairing is then neither counted here nor kept. A product's patch set reads an empty Uninstallable,
    /// whatever the State beside it, by what the registry shows of the patch's record
    /// (<see cref="RegistryShowsNotRemovable"/>), and does not come through here.
    /// </summary>
    internal static bool LeavesVerdictUnestablished(string stateValue, string uninstallableValue) =>
        stateValue.Length == 0
        || (int.TryParse(stateValue, out var patchState) && patchState == 2 && uninstallableValue.Length == 0);

    /// <summary>
    /// Whether a pairing of a patch and a product that Windows Installer answers as
    /// superseded, with an empty Uninstallable, is one Windows Installer will not uninstall
    /// because the pairing's own record holds no <c>Uninstallable</c> value.
    ///
    /// WINDOWS INSTALLER REFUSES TO UNINSTALL A PATCH WHOSE RECORD HOLDS NO UNINSTALLABLE
    /// VALUE, in the words it uses for a zero, and answers an empty value for it. The record
    /// is <c>UserData\{account}\Products\{product}\Patches\{patch}</c> in HKLM, the account
    /// being the local system's for a per-machine pairing and the user's own for a per-user
    /// one (<see cref="RegistryValueIsTheSource"/>), and it is the record Windows Installer
    /// answers the pairing's State and Uninstallable from.
    ///
    /// TRUE ONLY WHERE BOTH SOURCES ANSWER, AND ABOUT ONE RECORD: Windows Installer's State
    /// reads 2 and its Uninstallable read gave a present, empty answer, the installation and
    /// the pairing are in one context, the record's <c>State</c> is a <c>REG_DWORD</c> of 2,
    /// and the record's key then lists its values with that <c>State</c> among them and none
    /// named <c>Uninstallable</c>. A record that does not show the patch superseded is not the
    /// one Windows Installer answered from, or is being rewritten, and answers nothing. An
    /// Uninstallable value of any type or content, a key that is not there or will not read,
    /// and a null <paramref name="registry"/> answer false, and the pairing is then not
    /// removable.
    ///
    /// Read before the verdict is given, so no verdict is granted and later taken away. The
    /// registry fallback reads the same record later in the scan, and a listing that reads it
    /// otherwise marks the product as holding a patch that can be uninstalled, which holds
    /// the superseded patch.
    /// </summary>
    internal static bool OwnRecordHoldsNoUninstallable(
        IRegistryReader? registry,
        PropertyRead state,
        PropertyRead uninstallable,
        string productCode,
        MsiInstallContext installationContext,
        string patchCode,
        string? patchSid,
        MsiInstallContext patchContext,
        CancellationToken ct)
    {
        if (registry is null
            || state.Unreadable || !int.TryParse(state.Value, out var patchState) || patchState != 2
            || !AnsweredEmpty(uninstallable) || uninstallable.NotRegistered
            || installationContext != patchContext
            || !RegistryValueIsTheSource(patchSid, patchContext)
            || UserDataAccount(patchSid, patchContext) is not { } account
            || PackRegistryCode(productCode) is not { } packedProduct
            || PackRegistryCode(patchCode) is not { } packedPatch)
            return false;

        var recordPath =
            $@"SOFTWARE\Microsoft\Windows\CurrentVersion\Installer\UserData\{account}\Products\{packedProduct}\Patches\{packedPatch}";

        if (registry.LocalMachineDwordValue(recordPath, "State") is not { State: RegistryDwordState.Read, Value: 2 })
            return false;

        var record = registry.LocalMachineValues(recordPath, ct);

        return record.Presence == RegistryKeyPresence.Present
            && record.Values is { } values
            && values.Any(value => value.Kind == Microsoft.Win32.RegistryValueKind.DWord
                && string.Equals(value.Name, "State", StringComparison.OrdinalIgnoreCase))
            && !values.Any(value => string.Equals(value.Name, "Uninstallable", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// The benign returns of a property read, through <c>MsiGetProductInfoEx</c>,
    /// <c>MsiGetPatchInfoEx</c> or <c>MsiSourceListGetInfo</c>, as an ALLOWLIST.
    /// ERROR_SUCCESS is a value (or, at zero length, a property present and
    /// empty); ERROR_UNKNOWN_PROPERTY is the answer for a property the record
    /// does not carry, which is what a product or a registered-not-applied patch
    /// with no cached package gives. The two cases are distinguishable: an
    /// absent property answers 1608 rather than a zero-length success, and a
    /// product that cannot be read answers a real error, 87 among them. Both
    /// shapes of absence, 1608 and a zero-length success, are on this list, so
    /// either lands on the benign side.
    ///
    /// The direction matters more than the membership. One machine can show
    /// which codes ARE benign; no machine can enumerate every failure code that
    /// exists, so an unlisted code falls to the unreadable side and withholds.
    /// Do not invert this into a list of known-bad codes: the failure nobody has
    /// seen yet would then read as an absence and silently delete a product's
    /// claim on a file it still needs.
    /// </summary>
    private static bool IsBenignPropertyRead(uint error) =>
        error is MsiError.Success or MsiError.MoreData or MsiError.UnknownProperty;

    /// <summary>
    /// The returns that positively establish there is no such record, as a second
    /// ALLOWLIST and for the same reason the first one is one: only a code
    /// documented to mean the record is absent may be read as absence, and
    /// everything unlisted stays on the unreadable side and withholds. Inverting
    /// this would let an unseen failure pass as "the registration has gone",
    /// which is the direction that costs a file.
    ///
    /// The membership is exactly what <c>MsiGetPatchInfoEx</c> documents for a
    /// pairing it cannot find, and nothing wider. ERROR_PRODUCT_UNINSTALLED
    /// (1614) reads as though it belongs and is deliberately absent: it is not
    /// among that function's documented returns, and a code added here on how its
    /// name sounds is a guess with a file on the end of it.
    ///
    /// <see cref="RegistryMayStandIn"/> asks this so that no registry value
    /// answers for such a read, and <see cref="GetPatchProperty"/> so that such an answer
    /// spends the installation's read again, its other reads then answered by their first
    /// read alone (<see cref="WalkRestarts"/>). The other consumers of <see cref="PropertyRead"/> read
    /// <c>Unreadable</c>, which is set for both codes, <c>PatchNotHeld</c>, which
    /// carries the second alone (<see cref="IsPatchNotHeld"/>), or the value and
    /// nothing else, so none of them takes an answer that the product is not
    /// installed as the record being absent.
    /// </summary>
    private static bool IsRecordAbsent(uint error) =>
        error is MsiError.UnknownProduct or MsiError.UnknownPatch;

    /// <summary>
    /// The one return of <c>MsiGetPatchInfoEx</c> that says the installation the read
    /// named holds no record of the patch: ERROR_UNKNOWN_PATCH. A further ALLOWLIST, for
    /// the reason the ones above are, and narrower than <see cref="IsRecordAbsent"/> by
    /// exactly one code.
    ///
    /// ERROR_UNKNOWN_PRODUCT IS NOT ON IT. Microsoft's return table for the function
    /// glosses that code as the product not being installed on the computer, which is an
    /// answer about the installation rather than about the patch, and an installation
    /// that is there and does not hold the patch answers ERROR_UNKNOWN_PATCH. So a caller
    /// that listed the installation moments earlier and is then told it is not there has
    /// an answer contradicting what the run established, and it stays on the unreadable
    /// side, which withholds.
    /// </summary>
    private static bool IsPatchNotHeld(uint error) => error is MsiError.UnknownPatch;

    /// <summary>
    /// The returns of a KEYED <c>MsiEnumProductsEx</c> that positively establish
    /// Windows Installer lists no further installation of the product asked about. A
    /// third ALLOWLIST for the reason
    /// the two above are ones: only a code documented to mean absence may be read
    /// as absence, and an unlisted one stays unaskable and withholds.
    ///
    /// ERROR_UNKNOWN_PRODUCT belongs on it because that function's return table
    /// glosses it "The product is not installed on the computer in the specified
    /// context", which is an answer rather than a failure to
    /// read one. Reading it as a failure to read is the expensive direction here
    /// and not the safe one: the products a cached patch declares as targets are
    /// mostly products the machine does not have, so it would withhold on the
    /// ordinary case rather than on a fault.
    ///
    /// THE SAME CODE IS CLASSIFIED AT SIX OTHER POINTS IN THIS FILE, THREE OF
    /// THEM THE OTHER WAY, AND NOT ONE OF THOSE DISAGREEMENTS IS AN INCONSISTENCY
    /// TO TIDY AWAY. What separates the sites is whether something earlier in the
    /// same run has already established that the product exists, and not whether
    /// the call names it: four of the six name a product or a patch, and none of
    /// them lets the scan act on the code as an absence.
    ///
    /// Nothing has established it here, which is what the paragraph above is
    /// about: the question this call puts is whether Windows Installer lists the code
    /// at all, so a no is Windows Installer answering. It answers for what it lists, and
    /// what it leaves out is read from the registry (<see cref="UnlistedEntries"/>).
    ///
    /// <see cref="EnumerateProducts"/> and
    /// <see cref="EnumeratePatchHoldersAcrossAllProducts(IMsiApi, WalkRestarts, CancellationToken, PatchListsOneAtATime?)"/> both pass a null
    /// product code to their walks of a list, so there is no product for the code to be
    /// reporting absent and it cannot carry this meaning. The first reads it as a row that did
    /// not read and refuses the scan on it; the second reads it as a set short by an unknown
    /// amount, and so does its walk of one installation's patches, which gives up the map.
    ///
    /// <see cref="EnumeratePatches"/> NAMES A PRODUCT AND IS STILL RIGHT TO TREAT
    /// IT AS A FAILURE. That product came out of the product enumeration moments
    /// earlier, so an absence contradicts what the run has already established,
    /// and the reading that fits both is a registration whose patch list this
    /// scan cannot see. What reading it as an absence would cost is written at
    /// that line.
    ///
    /// ONE RETURN IS CLASSIFIED MORE THAN ONCE IN ONE EXPRESSION, ON PURPOSE, AT
    /// <see cref="ReadProductProperty"/>, <see cref="GetPatchProperty"/> AND
    /// <see cref="ReadSourceListProperty"/>, which are the other three points.
    /// <see cref="IsBenignPropertyRead"/> does not carry the code, so the read
    /// is Unreadable, and every consumer that decides anything on the read
    /// withholds on it, the product enumeration's ProductName read being the one
    /// that only names a row and takes the value alone;
    /// <see cref="IsRecordAbsent"/> does carry it, so the same return is
    /// NotRegistered as well, which the readers named on <see cref="IsRecordAbsent"/>
    /// ask, and which is a different question: whether the registration is there at
    /// all. At
    /// <see cref="GetPatchProperty"/> a third predicate,
    /// <see cref="IsPatchNotHeld"/>, leaves the code off PatchNotHeld, which is the
    /// question a caller that has just listed the installation puts: whether that
    /// installation holds no record of the patch. The predicates read as a
    /// contradiction until that is known. Putting the code on the benign list to
    /// settle them would turn a record that has gone into a readable empty value,
    /// which is the direction that costs a file.
    ///
    /// The meaning is the question's, not the number's.
    /// </summary>
    private static bool IsProductNotInstalled(uint error) =>
        error is MsiError.NoMoreItems or MsiError.UnknownProduct;

    /// <summary>
    /// What one product answered when asked whether it is installed as a second
    /// instance of itself. Three states, because the question has three answers and
    /// collapsing the third into either of the others is the fault this whole rule
    /// exists to avoid: a product that would not answer has NOT been shown to be
    /// ordinary.
    /// </summary>
    internal enum InstanceReading
    {
        /// <summary>An ordinary single-instance installation, positively established.</summary>
        Ordinary,

        /// <summary>Installed under an instance transform as a second instance of itself.</summary>
        SecondInstance,

        /// <summary>The question was put and not answered. Neither of the above.</summary>
        Unreadable,
    }

    /// <summary>
    /// Puts the second-instance question to one product.
    ///
    /// ONE COPY OF THE CLASSIFICATION, FOR THE REASON <see cref="IsProductNotInstalled"/>
    /// IS SHARED RATHER THAN COPIED. Three call sites ask it, the product enumeration's own
    /// loop, the products that loop lost and the registry named, and
    /// <see cref="DeclaredProductCheck"/>, and what is worth sharing is not the property
    /// read: it is which readings count as an answer. A second copy of that is a second
    /// place for a spelling to be handled, or not handled, and the direction it fails in is
    /// a machine wrongly reported ordinary.
    ///
    /// A POSITIVE READING IS THE ONLY THING THAT REPORTS <see cref="InstanceReading.SecondInstance"/>.
    /// An absent property is documented as meaning an ordinary installation, and
    /// <see cref="IsBenignPropertyRead"/> already puts ERROR_UNKNOWN_PROPERTY on the benign
    /// side, so a record that never carried the property arrives here as a readable empty
    /// value and is Ordinary rather than Unreadable. That is what keeps the rule off every
    /// machine in the world: a value that will not parse is not a positive either.
    ///
    /// The value is compared as a NUMBER rather than against the string "1", because
    /// nothing documents the spelling the API returns and a machine answering "01" or "1 "
    /// would read as ordinary on a string test.
    /// </summary>
    internal static InstanceReading ReadInstanceType(
        IMsiApi msi, string productCode, string? userSid, MsiInstallContext context, WalkRestarts restarts)
    {
        var read = ReadProductProperty(msi, productCode, userSid, context, MsiInstallProperty.InstanceType, restarts);
        if (read.Unreadable) return InstanceReading.Unreadable;
        return int.TryParse(read.Value.TrimEnd('\0').Trim(), out var instanceType) && instanceType != 0
            ? InstanceReading.SecondInstance
            : InstanceReading.Ordinary;
    }

    /// <summary>
    /// Retrieves a product property through this service's own API.
    /// See <see cref="ReadProductProperty"/>.
    /// </summary>
    private PropertyRead GetProductProperty(
        string productCode,
        string? userSid,
        MsiInstallContext context,
        string propertyName,
        WalkRestarts restarts) =>
        ReadProductProperty(_msi, productCode, userSid, context, propertyName, restarts);

    /// <summary>
    /// Retrieves a product property using the double-call buffer pattern,
    /// reporting whether an empty result is an absence or a failed read (see
    /// <see cref="PropertyRead"/>).
    ///
    /// STATIC AND SHARED RATHER THAN COPIED, for the reason
    /// <see cref="ResolveProductInstances"/> is: <see cref="DeclaredProductCheck"/>
    /// reads the same property of the same records, and which returns count as an
    /// absence rather than a failed read is decided here once.
    ///
    /// A read whose answer does not stand is made again, the sizing call and the value
    /// call both, with <paramref name="restarts"/>' pauses (<see cref="ReadAgainWhereItFails"/>),
    /// and where no read made again stands the first is the answer
    /// (<see cref="WalkRestarts.ReadsOnce"/> makes none). The reads of one installation share a key,
    /// except its name's, which has its own: the name labels a row, so a name that will not
    /// read never stops the installation's other properties being read again.
    /// </summary>
    internal static PropertyRead ReadProductProperty(
        IMsiApi msi,
        string productCode,
        string? userSid,
        MsiInstallContext context,
        string propertyName,
        WalkRestarts restarts) =>
        ReadAgainWhereItFails(
            restarts,
            () => ReadProductPropertyOnce(msi, productCode, userSid, context, propertyName),
            stands: null,
            () => propertyName == MsiInstallProperty.ProductName
                ? InstallationKey(productCode, userSid, context) + "|" + propertyName
                : InstallationKey(productCode, userSid, context));

    private static PropertyRead ReadProductPropertyOnce(
        IMsiApi msi,
        string productCode,
        string? userSid,
        MsiInstallContext context,
        string propertyName)
    {
        uint bufferLen = 0;

        var error = msi.GetProductInfo(
            productCode: productCode,
            userSid: userSid,
            context: context,
            property: propertyName,
            value: null,
            valueLength: ref bufferLen);

        if (error != MsiError.Success && error != MsiError.MoreData)
            return new PropertyRead(string.Empty, Unreadable: !IsBenignPropertyRead(error),
                NotRegistered: IsRecordAbsent(error), Error: error);

        if (bufferLen == 0)
            return new PropertyRead(string.Empty, Unreadable: false);

        bufferLen++; // space for null terminator
        var buffer = new char[bufferLen];

        error = msi.GetProductInfo(
            productCode: productCode,
            userSid: userSid,
            context: context,
            property: propertyName,
            value: buffer,
            valueLength: ref bufferLen);

        // Only ERROR_SUCCESS is benign on the second call, which is narrower
        // than the allowlist above and deliberately so: the first call has
        // already reported a value of this length, so the record demonstrably
        // carries the property and anything other than success here is a value
        // that exists and could not be read. The allowlist's
        // ERROR_UNKNOWN_PROPERTY arm describes a record that never carried it.
        //
        // Defensive clamp: a successful Msi*GetInfoEx returns bufferLen as the
        // count excluding the terminator and never larger than the input.
        // Math.Min bounds an unbounded read even if the API ever violates that
        // contract.
        return error == MsiError.Success
            ? new PropertyRead(new string(buffer, 0, (int)Math.Min(bufferLen, (uint)buffer.Length)), Unreadable: false)
            : new PropertyRead(string.Empty, Unreadable: true, Error: error);
    }

    /// <summary>
    /// Retrieves a patch property using the double-call buffer pattern,
    /// reporting whether an empty result is an absence or a failed read (see
    /// <see cref="PropertyRead"/>), and reading it again where its answer does not
    /// stand, as <see cref="ReadProductProperty"/> does. Each pairing of a patch and an
    /// installation has its own key, so one patch whose record never reads leaves the
    /// installation's other patches read again where they fail. None is read again once the
    /// installation's key is spent, by its own reads or by a pairing whose first answer was
    /// that the product is not installed, which is an answer about the installation.
    /// <paramref name="eachRead"/> is handed every answer as it is read, the first and each
    /// one read again, for a caller that needs to know what the reads it did not take said.
    /// </summary>
    internal static PropertyRead GetPatchProperty(
        IMsiApi msi,
        string patchCode,
        string productCode,
        string? userSid,
        MsiInstallContext context,
        string propertyName,
        WalkRestarts restarts,
        Func<PropertyRead, bool>? stands = null,
        Action<PropertyRead>? eachRead = null) =>
        ReadAgainWhereItFails(
            restarts,
            () =>
            {
                var read = GetPatchPropertyOnce(msi, patchCode, productCode, userSid, context, propertyName);
                eachRead?.Invoke(read);
                return read;
            },
            stands,
            () => PairingKey(patchCode, productCode, userSid, context),
            within: () => InstallationKey(productCode, userSid, context),
            spendsWithin: read => read.NotRegistered && !read.PatchNotHeld);

    private static PropertyRead GetPatchPropertyOnce(
        IMsiApi msi,
        string patchCode,
        string productCode,
        string? userSid,
        MsiInstallContext context,
        string propertyName)
    {
        uint bufferLen = 0;

        var error = msi.GetPatchInfo(
            patchCode: patchCode,
            productCode: productCode,
            userSid: userSid,
            context: context,
            property: propertyName,
            value: null,
            valueLength: ref bufferLen);

        if (error != MsiError.Success && error != MsiError.MoreData)
            return new PropertyRead(string.Empty, Unreadable: !IsBenignPropertyRead(error),
                NotRegistered: IsRecordAbsent(error), PatchNotHeld: IsPatchNotHeld(error));

        if (bufferLen == 0)
            return new PropertyRead(string.Empty, Unreadable: false);

        bufferLen++; // space for null terminator
        var buffer = new char[bufferLen];

        error = msi.GetPatchInfo(
            patchCode: patchCode,
            productCode: productCode,
            userSid: userSid,
            context: context,
            property: propertyName,
            value: buffer,
            valueLength: ref bufferLen);

        // See ReadProductProperty: the second call's narrower rule, and the
        // reason for the clamp.
        return error == MsiError.Success
            ? new PropertyRead(new string(buffer, 0, (int)Math.Min(bufferLen, (uint)buffer.Length)), Unreadable: false)
            : new PropertyRead(string.Empty, Unreadable: true);
    }

    /// <summary>
    /// Retrieves a property of the source list Windows Installer holds for a product or
    /// a patch in one account and context, using the double-call buffer pattern and
    /// reporting whether an empty result is an absence or a failed read (see
    /// <see cref="PropertyRead"/>). <paramref name="codeKind"/> is
    /// <see cref="MsiSourceListOptions.Product"/> or
    /// <see cref="MsiSourceListOptions.Patch"/>, saying which of the two
    /// <paramref name="code"/> is.
    ///
    /// STATIC AND SHARED RATHER THAN COPIED, for the reason
    /// <see cref="ReadProductProperty"/> is: <see cref="DeclaredProductCheck"/> reads the
    /// source used last, its type and the media package path of a product's source list
    /// through it, and which returns count as an absence rather than a failed read is
    /// decided here once. It reads again where its answer does not stand, as
    /// <see cref="ReadProductProperty"/> does.
    /// </summary>
    internal static PropertyRead ReadSourceListProperty(
        IMsiApi msi,
        string code,
        string? userSid,
        MsiInstallContext context,
        uint codeKind,
        string propertyName,
        WalkRestarts restarts) =>
        ReadAgainWhereItFails(
            restarts,
            () => ReadSourceListPropertyOnce(msi, code, userSid, context, codeKind, propertyName),
            stands: null,
            () => SourceListKey(code, userSid, context, codeKind));

    /// <summary>
    /// One property read, made again where its answer does not stand
    /// (<see cref="WalkRestarts.KeyedRead"/>).
    /// <paramref name="stands"/> says which first answers stand,
    /// <see cref="PropertyRead.StandsInTheScan"/> where none is given; after one that did
    /// not, only a value stands (<see cref="PropertyRead.StandsAfterAnError"/>).
    /// </summary>
    private static PropertyRead ReadAgainWhereItFails(
        WalkRestarts restarts,
        Func<PropertyRead> once,
        Func<PropertyRead, bool>? stands,
        Func<string> key,
        Func<string>? within = null,
        Func<PropertyRead, bool>? spendsWithin = null) =>
        restarts.KeyedRead(key, once, stands ?? PropertyRead.StandsInTheScan,
            PropertyRead.StandsAfterAnError, PropertyRead.Agree, within, spendsWithin);

    /// <summary>
    /// The key one installation's reads share in <see cref="WalkRestarts.KeyedRead"/>:
    /// its product code, account and context, compared without regard to case.
    /// </summary>
    internal static string InstallationKey(string productCode, string? userSid, MsiInstallContext context) =>
        $"installation|{productCode}|{userSid}|{(int)context}";

    /// <summary>
    /// The key the reads of one patch of one installation share in
    /// <see cref="WalkRestarts.KeyedRead"/>: the patch code, then the installation's.
    /// </summary>
    internal static string PairingKey(string patchCode, string productCode, string? userSid, MsiInstallContext context) =>
        $"pairing|{patchCode}|{productCode}|{userSid}|{(int)context}";

    /// <summary>
    /// The key the reads of one source list share in <see cref="WalkRestarts.KeyedRead"/>:
    /// whether it is a product's or a patch's, its code, account and context.
    /// </summary>
    internal static string SourceListKey(string code, string? userSid, MsiInstallContext context, uint codeKind) =>
        $"source list|{codeKind}|{code}|{userSid}|{(int)context}";

    private static PropertyRead ReadSourceListPropertyOnce(
        IMsiApi msi,
        string code,
        string? userSid,
        MsiInstallContext context,
        uint codeKind,
        string propertyName)
    {
        uint bufferLen = 0;

        var error = msi.GetSourceListInfo(
            productCodeOrPatchCode: code,
            userSid: userSid,
            context: context,
            options: codeKind,
            property: propertyName,
            value: null,
            valueLength: ref bufferLen);

        if (error != MsiError.Success && error != MsiError.MoreData)
            return new PropertyRead(string.Empty, Unreadable: !IsBenignPropertyRead(error),
                NotRegistered: IsRecordAbsent(error));

        if (bufferLen == 0)
            return new PropertyRead(string.Empty, Unreadable: false);

        bufferLen++; // space for null terminator
        var buffer = new char[bufferLen];

        error = msi.GetSourceListInfo(
            productCodeOrPatchCode: code,
            userSid: userSid,
            context: context,
            options: codeKind,
            property: propertyName,
            value: buffer,
            valueLength: ref bufferLen);

        // See ReadProductProperty: the second call's narrower rule, and the
        // reason for the clamp.
        return error == MsiError.Success
            ? new PropertyRead(new string(buffer, 0, (int)Math.Min(bufferLen, (uint)buffer.Length)), Unreadable: false)
            : new PropertyRead(string.Empty, Unreadable: true);
    }
}
