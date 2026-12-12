# Helpers for the workflow steps that start an exe and watch what it does. A step
# dot-sources this file.
#
# [ProcessWindows]::Visible($processId) lists the visible top-level windows of a process,
# owned or not, as pairs of the window's handle and its title. [ProcessWindows]::AnyVisible
# says whether there is one, without reading titles. [ProcessWindows]::Close($handle) asks a
# window to close, as its close button does.
#
# Get-LibrarySearchEntries returns the lines of the app's crash log that are about its
# library search.

if (-not ('ProcessWindows' -as [type])) {
  Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
public static class ProcessWindows
{
    private delegate bool EnumProc(IntPtr hwnd, IntPtr lParam);
    [DllImport("user32.dll")] private static extern bool EnumWindows(EnumProc proc, IntPtr lParam);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd, StringBuilder text, int length);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowTextLength(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool PostMessage(IntPtr hwnd, uint message, IntPtr wParam, IntPtr lParam);
    // The visible top-level windows of the process, owned or not, each with its title.
    public static List<KeyValuePair<IntPtr, string>> Visible(int processId)
    {
        var found = new List<KeyValuePair<IntPtr, string>>();
        EnumWindows((hwnd, _) =>
        {
            GetWindowThreadProcessId(hwnd, out var pid);
            if (pid == (uint)processId && IsWindowVisible(hwnd))
            {
                var text = new StringBuilder(GetWindowTextLength(hwnd) + 1);
                GetWindowText(hwnd, text, text.Capacity);
                found.Add(new KeyValuePair<IntPtr, string>(hwnd, text.ToString()));
            }
            return true;
        }, IntPtr.Zero);
        return found;
    }
    // Whether the process has any visible top-level window, owned or not.
    public static bool AnyVisible(int processId)
    {
        var found = false;
        EnumWindows((hwnd, _) =>
        {
            GetWindowThreadProcessId(hwnd, out var pid);
            if (pid == (uint)processId && IsWindowVisible(hwnd)) { found = true; return false; }
            return true;
        }, IntPtr.Zero);
        return found;
    }
    // Asks the window to close, as its close button does.
    public static void Close(IntPtr hwnd) => PostMessage(hwnd, 0x0010, IntPtr.Zero, IntPtr.Zero);
}
'@
}

function Get-LibrarySearchEntries {
  $log = Join-Path $env:LOCALAPPDATA 'InstallerClean\crash.log'
  if (-not (Test-Path $log)) { return @() }
  @(Get-Content $log | Where-Object { $_ -match 'library search|SetDefaultDllDirectories|SystemLibraries' })
}
