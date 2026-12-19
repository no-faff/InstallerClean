using InstallerClean.Interop.Native;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers;

/// <summary>
/// A hand that holds no filesystem at all: what earlier batches left is what a test lists,
/// and each file answers its hold and its put-back as the test says. Every act is recorded
/// in <see cref="Steps"/>, in order, so a test reads what the recovery did and when.
/// </summary>
internal sealed class ScriptedLeftInHand : IInHandFolder
{
    private readonly List<LeftBatch> _batches = [];
    private readonly Dictionary<string, HoldOutcome> _holds = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> _putBackRefusals = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, CopyInPlace> _namesTaken = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _deleteRefusals = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Exception> _holdThrows = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, Queue<HoldOutcome>> _holdsInTurn = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _heldFolders = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _gone = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _secondNames = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>False where there is no temporary folder, and <see cref="OpenLeft"/> answers null.</summary>
    public bool HasInHandFolder { get; set; } = true;

    /// <summary>True where the temporary folder is there and would not open, and <see cref="OpenLeft"/> answers null.</summary>
    public bool Unopened { get; set; }

    /// <summary>False where a batch's folder is there and would not list (<see cref="ILeftInHand.EveryBatchListed"/>).</summary>
    public bool EveryBatchListed { get; set; } = true;

    /// <summary>The names of the batch folders that would not list (<see cref="ILeftInHand.UnlistedBatches"/>).</summary>
    public List<string> Unlisted { get; } = [];

    /// <summary>
    /// Every act, in order: "open", "hold name", "put-back name", "compare name",
    /// "delete name", "let-go name", "held? batch", "gone? name", "second? name" and "close".
    /// </summary>
    public List<string> Steps { get; } = [];

    /// <summary>Called as each comparison begins, before it reads anything.</summary>
    public Action? OnCompare { get; set; }

    /// <summary>The installer folder each <see cref="OpenLeft"/> was asked about.</summary>
    public List<string> Opened { get; } = [];

    /// <summary>A batch's folder holding <paramref name="files"/>, each a name and a length.</summary>
    public ScriptedLeftInHand Batch(string name, params (string Name, long Length)[] files)
    {
        _batches.Add(new LeftBatch(name, files.Select(f => new LeftFile(name, f.Name, f.Length)).ToList()));
        return this;
    }

    /// <summary>The hold of the file named <paramref name="file"/> answers <paramref name="outcome"/>.</summary>
    public ScriptedLeftInHand HoldAnswers(string file, HoldOutcome outcome)
    {
        _holds[file] = outcome;
        return this;
    }

    /// <summary>
    /// The holds of the file named <paramref name="file"/> answer <paramref name="outcomes"/>,
    /// one each in turn, and then as <see cref="HoldAnswers"/> says or held.
    /// </summary>
    public ScriptedLeftInHand HoldAnswersInTurn(string file, params HoldOutcome[] outcomes)
    {
        _holdsInTurn[file] = new Queue<HoldOutcome>(outcomes);
        return this;
    }

    /// <summary>The folder of the batch named <paramref name="batch"/> is held, as a running batch holds its own.</summary>
    public ScriptedLeftInHand BatchRunning(string batch)
    {
        _heldFolders.Add(batch);
        return this;
    }

    /// <summary>The file named <paramref name="file"/> is listed, and gone when asked about afterwards.</summary>
    public ScriptedLeftInHand GoneAfterTheListing(string file)
    {
        _gone.Add(file);
        return this;
    }

    /// <summary>
    /// The file named <paramref name="file"/> is a second name of the file under its name in
    /// the Installer folder (<see cref="ILeftInHand.IsASecondName"/>).
    /// </summary>
    public ScriptedLeftInHand SecondNameOfAFileInPlace(string file)
    {
        _secondNames.Add(file);
        return this;
    }

    /// <summary>The put-back of the file named <paramref name="file"/> is refused with <paramref name="windowsError"/>.</summary>
    public ScriptedLeftInHand PutBackRefused(string file, int windowsError)
    {
        _putBackRefusals[file] = windowsError;
        return this;
    }

    /// <summary>
    /// The name of the file named <paramref name="file"/> is taken in the Installer folder:
    /// its put-back is refused with <see cref="Kernel32.ERROR_ALREADY_EXISTS"/>, and the
    /// comparison with the file of that name finds <paramref name="found"/>.
    /// <see cref="CopyInPlace.Removed"/> scripts the same file there; the copy's delete then
    /// answers as <see cref="DeleteRefused"/> says.
    /// </summary>
    public ScriptedLeftInHand NameTakenBy(string file, CopyInPlace found)
    {
        _putBackRefusals[file] = Kernel32.ERROR_ALREADY_EXISTS;
        _namesTaken[file] = found;
        return this;
    }

    /// <summary>The hold of the file named <paramref name="file"/> throws <paramref name="exception"/>.</summary>
    public ScriptedLeftInHand HoldThrows(string file, Exception exception)
    {
        _holdThrows[file] = exception;
        return this;
    }

    /// <summary>The delete of the file named <paramref name="file"/> is refused.</summary>
    public ScriptedLeftInHand DeleteRefused(string file)
    {
        _deleteRefusals.Add(file);
        return this;
    }

    public IInHandBatch? OpenBatch(string installerFolder, out int failureCode) =>
        throw new InvalidOperationException("A recovery opens no batch of its own.");

    public ILeftInHand? OpenLeft(string installerFolder, out bool unopened)
    {
        Opened.Add(installerFolder);
        unopened = Unopened;
        if (Unopened || !HasInHandFolder) return null;
        Steps.Add("open");
        return new Left(this, installerFolder);
    }

    private sealed class Left(ScriptedLeftInHand owner, string installerFolder) : ILeftInHand
    {
        public IReadOnlyList<LeftBatch> Batches => owner._batches;

        public bool EveryBatchListed => owner.EveryBatchListed && owner.Unlisted.Count == 0;

        public IReadOnlyList<string> UnlistedBatches => owner.Unlisted;

        public FileHold Hold(LeftFile file)
        {
            owner.Steps.Add("hold " + file.Name);
            if (owner._holdThrows.TryGetValue(file.Name, out var thrown)) throw thrown;
            var outcome = owner._holdsInTurn.TryGetValue(file.Name, out var inTurn) && inTurn.Count > 0
                ? inTurn.Dequeue()
                : owner._holds.TryGetValue(file.Name, out var scripted) ? scripted : HoldOutcome.Held;
            return outcome == HoldOutcome.Held
                ? new FileHold(HoldOutcome.Held, new Held(owner, installerFolder + @"\" + file.Name, file.Name))
                : new FileHold(outcome, WindowsError: outcome switch
                {
                    HoldOutcome.Refused => Kernel32.ERROR_ACCESS_DENIED,
                    HoldOutcome.InUse => Kernel32.ERROR_SHARING_VIOLATION,
                    _ => 0,
                });
        }

        public bool BatchFolderHeld(string batch)
        {
            owner.Steps.Add("held? " + batch);
            return owner._heldFolders.Contains(batch);
        }

        public bool IsGone(LeftFile file)
        {
            owner.Steps.Add("gone? " + file.Name);
            return owner._gone.Contains(file.Name);
        }

        public bool IsASecondName(LeftFile file)
        {
            owner.Steps.Add("second? " + file.Name);
            return owner._secondNames.Contains(file.Name);
        }

        public void Dispose() => owner.Steps.Add("close");
    }

    private sealed class Held(ScriptedLeftInHand owner, string recordedPath, string name) : IHeldFile
    {
        public string RecordedPath { get; } = recordedPath;

        public bool IsOut { get; private set; } = true;

        public bool TryReadStamp(out FileStamp stamp)
        {
            stamp = default;
            return false;
        }

        public bool TakeOut(out int failureCode) =>
            throw new InvalidOperationException("A file an earlier batch left is already out of its place.");

        public bool PutBack(out int failureCode)
        {
            owner.Steps.Add("put-back " + name);
            if (owner._putBackRefusals.TryGetValue(name, out failureCode)) return false;
            failureCode = 0;
            IsOut = false;
            return true;
        }

        public bool Delete(out int failureCode)
        {
            owner.Steps.Add("delete " + name);
            failureCode = owner._deleteRefusals.Contains(name) ? Kernel32.ERROR_ACCESS_DENIED : 0;
            return failureCode == 0;
        }

        public CopyInPlace RemoveIfItsPlaceHoldsTheSameFile(CancellationToken cancellationToken, out int failureCode)
        {
            owner.Steps.Add("compare " + name);
            if (!IsOut) throw new InvalidOperationException("A file back in its place is not compared with itself.");
            owner.OnCompare?.Invoke();
            cancellationToken.ThrowIfCancellationRequested();
            failureCode = 0;
            var found = owner._namesTaken.TryGetValue(name, out var scripted) ? scripted : CopyInPlace.Different;
            if (found == CopyInPlace.Unread)
            {
                failureCode = Kernel32.ERROR_ACCESS_DENIED;
                return CopyInPlace.Unread;
            }
            if (found != CopyInPlace.Removed) return found;
            return Delete(out failureCode) ? CopyInPlace.Removed : CopyInPlace.DeleteRefused;
        }

        public bool MoveInto(DestinationFolder destination, string name, out int failureCode) =>
            throw new InvalidOperationException("A recovery sends no file on.");

        public void Dispose() => owner.Steps.Add("let-go " + name);
    }
}
