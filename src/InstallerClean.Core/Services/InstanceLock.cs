using System.Diagnostics;
using InstallerClean.Helpers;

namespace InstallerClean.Services;

/// <summary>
/// The single-instance mutex the window, a command-line Delete or Move and a command-line
/// update all take, so no two of them run at once. The setup names it too, as AppMutex,
/// and stops while the name can be opened, which it can while any process has it open,
/// held or not. The uninstaller holds it from just before its put-back until every file is
/// removed, so none of them starts while the app is removed.
/// </summary>
/// <remarks>
/// A mutex is owned by the thread that took it and only that thread can release it, so
/// each caller takes and releases it on one thread. A mutex Windows refuses this process to
/// open or make reads as held (see the constructor); any other failure to open it, or a
/// failed wait, throws, and the throw reaches the caller.
/// </remarks>
internal sealed class InstanceLock : IDisposable
{
    /// <summary>
    /// The mutex's name. Older and newer copies and the installed setup all exclude each
    /// other through this one name, so changing it lets an older copy and a newer one run
    /// at once. installer/InstallerClean.iss spells it in AppMutexName.
    /// </summary>
    public const string Name = @"Global\InstallerClean_SingleInstance";

    private readonly string _name;

    // Null while Windows refuses this process the open.
    private Mutex? _mutex;

    /// <summary>Opens the mutex <see cref="Name"/> names, without taking it.</summary>
    public InstanceLock() : this(Name) { }

    /// <summary>
    /// Opens the mutex <paramref name="name"/> names, without taking it, made where it is not
    /// there so that an administrator and SYSTEM can each take it (<see cref="SharedMutex"/>).
    /// A mutex whose permissions refuse this process the open, as a copy that makes it with
    /// its own default permissions running as SYSTEM leaves it for an administrator, is one
    /// another process has open, and reads as held until it can be opened. A refused make reads
    /// the same way; every caller runs as an administrator or SYSTEM, which may make it.
    /// </summary>
    internal InstanceLock(string name)
    {
        _name = name;
        _mutex = TryOpen(name);
    }

    private static Mutex? TryOpen(string name)
    {
        try
        {
            return SharedMutex.Open(name);
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <summary>Whether this lock holds the mutex.</summary>
    public bool IsHeld { get; private set; }

    // How many locks in this process hold the mutex that Name names.
    private static int _heldByThisProcess;

    /// <summary>
    /// Whether any <see cref="InstanceLock"/> in this process holds the mutex
    /// <see cref="Name"/> names. A caller that acts only while
    /// InstallerClean's lock is held asks this rather than taking the mutex, which a thread
    /// other than the one holding it could not.
    /// </summary>
    internal static bool HeldByThisProcess => Volatile.Read(ref _heldByThisProcess) > 0;

    /// <summary>
    /// Takes the mutex without waiting where nothing else holds it, and answers whether this
    /// lock holds it. A mutex whose last owner ended without releasing it is taken.
    /// </summary>
    public bool TryTake() => TryTake(TimeSpan.Zero);

    /// <summary>
    /// <see cref="TryTake()"/>, waiting up to <paramref name="wait"/> for whatever holds the
    /// mutex to let go of it. Windows hands the mutex to the waiting thread as the holder lets
    /// go. The wait dispatches nothing meanwhile, whatever the calling thread
    /// (<see cref="HandleWait"/>). Throws where Windows refuses the wait or answers it with
    /// anything but taken, abandoned or timed out.
    /// </summary>
    public bool TryTake(TimeSpan wait)
    {
        if (IsHeld) return true;
        var forever = wait == Timeout.InfiniteTimeSpan;
        if (wait < TimeSpan.Zero && !forever)
            throw new ArgumentOutOfRangeException(nameof(wait), wait, "A wait is never negative, other than Timeout.InfiniteTimeSpan.");

        // A mutex this process may not open is opened again at once, then every quarter second
        // for as long as the wait lasts: it goes once every process holding it has closed it,
        // and the next open makes it.
        var waited = Stopwatch.StartNew();
        _mutex ??= TryOpen(_name);
        while (_mutex is null)
        {
            var left = forever ? RefusedOpenInterval : wait - waited.Elapsed;
            if (left <= TimeSpan.Zero) return false;
            Thread.Sleep(left < RefusedOpenInterval ? left : RefusedOpenInterval);
            _mutex = TryOpen(_name);
        }

        // Abandoned: its last owner ended without releasing it, and Windows hands it to this
        // thread.
        var rest = forever ? wait : wait - waited.Elapsed;
        IsHeld = HandleWait.One(_mutex.SafeWaitHandle, forever || rest > TimeSpan.Zero ? rest : TimeSpan.Zero)
            is not HandleWaitResult.TimedOut;
        if (IsHeld && _name == Name) Interlocked.Increment(ref _heldByThisProcess);
        return IsHeld;
    }

    private static readonly TimeSpan RefusedOpenInterval = Durations.FromMilliseconds(250);

    /// <summary>Releases the mutex where this lock holds it, and answers whether it did.</summary>
    public bool Release()
    {
        if (!IsHeld) return false;
        _mutex!.ReleaseMutex();
        IsHeld = false;
        if (_name == Name) Interlocked.Decrement(ref _heldByThisProcess);
        return true;
    }

    /// <summary>
    /// Closes the handle. Closing it does not release a mutex this lock holds: that stays
    /// owned by the thread that took it until the thread ends, so release it first.
    /// </summary>
    public void Dispose() => _mutex?.Dispose();
}
