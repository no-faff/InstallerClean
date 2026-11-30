using System.Security.AccessControl;
using System.Security.Principal;
using InstallerClean.Helpers;
using InstallerClean.Services;

namespace InstallerClean.Tests.Helpers.Integration;

/// <summary>
/// The machine-wide mutexes processes running as different accounts take in turn
/// (<see cref="SharedMutex"/>), and the single-instance lock's answer for one this process may
/// not open, against real named mutexes. Each test names a fresh <c>Local\</c> mutex, never
/// one the app uses. They run elevated, as the suite runs: a second open of a mutex
/// <see cref="SharedMutex"/> made, which allows only administrators and SYSTEM, is refused to a
/// process whose Administrators group is not enabled.
/// </summary>
public class SharedMutexTests
{
    private readonly string _name = $@"Local\InstallerClean_SharedMutexTest_{Guid.NewGuid():N}";

    // On an elevated administrator's run, a mutex made with the process's default permissions
    // reads the same: what this shows is the outcome, and a SYSTEM run is where the two differ.
    [Fact]
    public void A_mutex_it_makes_gives_every_administrator_and_SYSTEM_full_control()
    {
        using var mutex = SharedMutex.Open(_name);

        var rules = mutex.GetAccessControl().GetAccessRules(true, false, typeof(SecurityIdentifier))
            .Cast<MutexAccessRule>()
            .Where(rule => rule.AccessControlType == AccessControlType.Allow)
            .ToDictionary(rule => (SecurityIdentifier)rule.IdentityReference, rule => rule.MutexRights);

        Assert.Equal(MutexRights.FullControl, rules[new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null)]);
        Assert.Equal(MutexRights.FullControl, rules[new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null)]);
    }

    /// <summary>
    /// A mutex whose permissions give this process waiting and reading only, as SYSTEM's
    /// default permissions give an administrator.
    /// </summary>
    private Mutex MadeAsSystemsDefaultLeavesIt()
    {
        var security = new MutexSecurity();
        security.AddAccessRule(new MutexAccessRule(
            WindowsIdentity.GetCurrent().User!, MutexRights.Synchronize | MutexRights.ReadPermissions, AccessControlType.Allow));
        var made = new Mutex(false, _name, out var createdNew, security);
        Assert.True(createdNew);
        return made;
    }

    [Fact]
    public void A_mutex_that_lets_this_process_only_wait_refuses_the_open()
    {
        using var other = MadeAsSystemsDefaultLeavesIt();

        Assert.Throws<UnauthorizedAccessException>(() => SharedMutex.Open(_name).Dispose());
    }

    [Fact]
    public void The_single_instance_lock_reads_a_mutex_it_may_not_open_as_held_and_does_not_throw()
    {
        using var other = MadeAsSystemsDefaultLeavesIt();

        using var instanceLock = new InstanceLock(_name);

        Assert.False(instanceLock.TryTake());
        Assert.False(instanceLock.TryTake(TimeSpan.FromMilliseconds(600)));
        Assert.False(instanceLock.IsHeld);
        Assert.False(instanceLock.Release());
    }

    [Fact]
    public void A_zero_wait_take_opens_again_and_takes_a_mutex_once_the_one_it_may_not_open_is_gone()
    {
        var other = MadeAsSystemsDefaultLeavesIt();
        using var instanceLock = new InstanceLock(_name);
        Assert.False(instanceLock.TryTake());

        other.Dispose();

        Assert.True(instanceLock.TryTake());
        Assert.True(instanceLock.Release());
    }

    [Fact]
    public void The_single_instance_lock_takes_the_mutex_once_the_one_it_may_not_open_is_gone()
    {
        var other = MadeAsSystemsDefaultLeavesIt();
        using var instanceLock = new InstanceLock(_name);
        using var closer = new Timer(_ => other.Dispose(), null, TimeSpan.FromMilliseconds(300), Timeout.InfiniteTimeSpan);

        var took = instanceLock.TryTake(TimeSpan.FromSeconds(10));

        Assert.True(took);
        Assert.True(instanceLock.Release());
    }

    [Fact]
    public void A_mutex_already_there_and_held_by_another_thread_is_opened_and_found_held()
    {
        using var held = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        Exception? holderFailed = null;
        var holder = new Thread(() =>
        {
            try
            {
                using var first = SharedMutex.Open(_name);
                first.WaitOne();
                held.Set();
                release.Wait();
                first.ReleaseMutex();
            }
            catch (Exception ex)
            {
                holderFailed = ex;
                held.Set();
            }
        }) { IsBackground = true };
        holder.Start();

        bool tookWhileHeld;
        try
        {
            Assert.True(held.Wait(TimeSpan.FromSeconds(10)), "The holder never took the mutex.");
            Assert.Null(holderFailed);
            using var second = SharedMutex.Open(_name);
            tookWhileHeld = second.WaitOne(0);
            if (tookWhileHeld) second.ReleaseMutex();
        }
        finally
        {
            release.Set();
            holder.Join(TimeSpan.FromSeconds(10));
        }

        Assert.False(tookWhileHeld);
    }
}
