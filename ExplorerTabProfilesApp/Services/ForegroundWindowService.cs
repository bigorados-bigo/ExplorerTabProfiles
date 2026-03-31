using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ExplorerTabProfilesApp.Services;

public sealed class ForegroundWindowService
{
    public int GetForegroundWindowHandle()
    {
        var hwnd = GetForegroundWindow();
        return hwnd == IntPtr.Zero ? 0 : hwnd.ToInt32();
    }

    public bool IsExplorerFocused()
    {
        var hwnd = GetForegroundWindow();
        if (hwnd == IntPtr.Zero)
        {
            return false;
        }

        _ = GetWindowThreadProcessId(hwnd, out var processId);

        try
        {
            var process = Process.GetProcessById((int)processId);
            return string.Equals(process.ProcessName, "explorer", StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
}
