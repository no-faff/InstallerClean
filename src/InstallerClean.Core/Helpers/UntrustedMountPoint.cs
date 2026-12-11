using System.ComponentModel;

namespace InstallerClean.Helpers;

/// <summary>
/// The refusal Windows gives for a path that goes through a junction or symbolic link made
/// without administrator rights, in a process that has RedirectionGuard turned on
/// (<c>ERROR_UNTRUSTED_MOUNT_POINT</c>, 448; its NT status is <c>0xC00004BC</c>).
/// </summary>
internal static class UntrustedMountPoint
{
    /// <summary>The Win32 error: <c>ERROR_UNTRUSTED_MOUNT_POINT</c>.</summary>
    internal const int Win32Error = 448;

    /// <summary>The HRESULT an <see cref="IOException"/> carries for <see cref="Win32Error"/>.</summary>
    internal const int IOExceptionHResult = unchecked((int)0x800701C0);

    // Bounds the walk down a chain of inner exceptions, aggregates included, so one that
    // points back at an earlier one cannot loop.
    private const int MaxDepth = 16;

    /// <summary>
    /// Whether <paramref name="error"/> is the refusal Windows gives for a link of this kind. Answers
    /// true only for the one code, so every other failure keeps the handling it has.
    /// </summary>
    internal static bool IsError(int error) => error == Win32Error;

    /// <summary>
    /// Whether <paramref name="ex"/>, or any exception inside it, is the refusal: a
    /// <see cref="Win32Exception"/> whose native error is 448, or an
    /// <see cref="IOException"/> whose HRESULT is the one made from it.
    /// </summary>
    internal static bool IsRefusal(Exception? ex) => IsRefusal(ex, MaxDepth);

    private static bool IsRefusal(Exception? ex, int depthLeft)
    {
        for (; ex is not null && depthLeft > 0; depthLeft--)
        {
            if (ex is Win32Exception win32 && win32.NativeErrorCode == Win32Error) return true;
            if (ex is IOException && ex.HResult == IOExceptionHResult) return true;
            if (ex is AggregateException aggregate)
            {
                foreach (var inner in aggregate.InnerExceptions)
                    if (IsRefusal(inner, depthLeft - 1)) return true;
            }
            ex = ex.InnerException;
        }
        return false;
    }
}
