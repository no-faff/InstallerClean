using InstallerClean.Interop.Native;
using System.Runtime.InteropServices;

namespace InstallerClean.Services;

/// <summary>
/// Asks Windows not to put the PC to sleep by itself while a Move or Delete runs.
/// <see cref="Begin"/> makes the request and the returned object withdraws it when it is
/// disposed of, which is safe to do more than once. A request Windows will not make is not an
/// error: the batch goes on and the PC sleeps when Windows decides it should.
/// </summary>
public interface IKeepAwake
{
    IDisposable Begin();
}

/// <summary>
/// The request Windows has for this: a power request object with the system-required type,
/// which is held by the object and not by a thread, so it survives the awaits of a batch
/// that run on other pool threads. The display is not asked to stay on. The person can still
/// close the lid, press the power button or choose Sleep, and a laptop on battery sleeps
/// after a few minutes whatever is asked: Windows ends the request then.
///
/// The reason is English and is shown only by <c>powercfg /requests</c>.
/// </summary>
internal sealed class WindowsKeepAwake : IKeepAwake
{
    internal const string Reason = "InstallerClean is moving or deleting installer files";

    public IDisposable Begin()
    {
        try
        {
            return (IDisposable?)PowerRequest.TryMake(Reason) ?? NoRequest.Instance;
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException
                                        or MarshalDirectiveException or ExternalException)
        {
            return NoRequest.Instance;
        }
    }

    private sealed class NoRequest : IDisposable
    {
        internal static readonly NoRequest Instance = new();
        public void Dispose() { }
    }

    private sealed class PowerRequest : IDisposable
    {
        private Kernel32.SafePowerRequestHandle? _handle;
        private IntPtr _reason;

        internal static PowerRequest? TryMake(string reason)
        {
            var made = new PowerRequest { _reason = Marshal.StringToHGlobalUni(reason) };
            var context = new Kernel32.ReasonContext
            {
                Version = Kernel32.PowerRequestContextVersion,
                Flags = Kernel32.PowerRequestContextSimpleString,
                SimpleReasonString = made._reason,
            };
            var handle = Kernel32.PowerCreateRequest(ref context);
            if (handle.IsInvalid || !Kernel32.PowerSetRequest(handle, Kernel32.PowerRequestSystemRequired))
            {
                handle.Dispose();
                Marshal.FreeHGlobal(made._reason);
                return null;
            }

            made._handle = handle;
            return made;
        }

        public void Dispose()
        {
            var handle = Interlocked.Exchange(ref _handle, null);
            if (handle is null) return;
            Kernel32.PowerClearRequest(handle, Kernel32.PowerRequestSystemRequired);
            handle.Dispose();
            Marshal.FreeHGlobal(_reason);
        }
    }
}

/// <summary>Makes no request, for a host that is not Windows and a test that does not ask.</summary>
internal sealed class NoKeepAwake : IKeepAwake
{
    internal static readonly NoKeepAwake Instance = new();

    public IDisposable Begin() => new Nothing();

    private sealed class Nothing : IDisposable
    {
        public void Dispose() { }
    }
}
