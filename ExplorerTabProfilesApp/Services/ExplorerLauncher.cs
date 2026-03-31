using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Interop;
using ExplorerTabProfilesApp.Models;

namespace ExplorerTabProfilesApp.Services;

public sealed partial class ExplorerLauncher
{
    private readonly ExplorerWindowInspector _inspector;
    private static readonly Guid ShellBrowserGuid = typeof(IShellBrowser).GUID;

    public ExplorerLauncher(ExplorerWindowInspector inspector)
    {
        _inspector = inspector;
    }

    public LaunchResult LaunchProfile(ExplorerProfile profile)
    {
        AppLogger.LogInfo($"Launch requested for profile '{profile.Name}'.");

        if (profile.Windows.Count == 0)
        {
            return new LaunchResult(false, "This profile does not have any saved Explorer windows yet.");
        }

        var launchedWindows = 0;
        var launchedTabs = 0;
        var placementApplied = 0;

        foreach (var savedWindow in profile.Windows)
        {
            var validPaths = savedWindow.Tabs
                .Select(tab => tab.Path.Trim())
                .Where(path => !string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (validPaths.Count == 0)
            {
                AppLogger.LogInfo($"Skipped saved window '{savedWindow.Title}' because it had no valid launch path.");
                continue;
            }

            var primaryPath = validPaths[0];
            int? launchedHandle;
            try
            {
                launchedHandle = CreateFreshExplorerWindow(primaryPath);
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Failed while creating a fresh Explorer window for '{savedWindow.Title}'.", ex);
                continue;
            }

            if (launchedHandle is null)
            {
                AppLogger.LogInfo($"Could not create a fresh Explorer window for '{savedWindow.Title}' at '{primaryPath}'.");
                continue;
            }

            launchedWindows++;
            launchedTabs += validPaths.Count;

            if (savedWindow.RememberPlacement && _inspector.TryApplyPlacement(launchedHandle.Value, savedWindow))
            {
                placementApplied++;
            }

            foreach (var tabPath in validPaths.Skip(1))
            {
                try
                {
                    if (TryOpenTabInWindow(launchedHandle.Value, tabPath))
                    {
                        continue;
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError($"Failed while adding tab '{tabPath}' into '{savedWindow.Title}'.", ex);
                }

                AppLogger.LogInfo($"Failed to add tab '{tabPath}' into '{savedWindow.Title}'.");
            }
        }

        if (launchedWindows == 0)
        {
            return new LaunchResult(false, "Nothing launched because the saved windows did not contain valid folder paths.");
        }

        var message = $"Opened {launchedWindows} Explorer window(s) from profile '{profile.Name}'. Saved tab paths: {launchedTabs}. Restored positions: {placementApplied}.";
        AppLogger.LogInfo(message);
        return new LaunchResult(true, message);
    }
}

public sealed record LaunchResult(bool Success, string Message);

public sealed partial class ExplorerLauncher
{
    private const ushort VkControl = 0x11;
    private const ushort VkT = 0x54;
    private const ushort VkL = 0x4C;
    private const ushort VkReturn = 0x0D;
    private const int WmCommand = 0x0111;
    private const int NewTabCommand = 0xA21B;
    private const uint KeyEventFKeyUp = 0x0002;
    private const uint KeyEventFUnicode = 0x0004;
    private const int SwRestore = 9;
    private const int InputKeyboard = 1;

    private int? CreateFreshExplorerWindow(string primaryPath)
    {
        var existingHandles = GetOpenExplorerWindowHandles()
            .ToHashSet();

        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = $"\"{primaryPath}\"",
            UseShellExecute = true
        });

        return WaitForNewWindowHandle(existingHandles);
    }

    private int? WaitForNewWindowHandle(HashSet<int> existingHandles)
    {
        for (var attempt = 0; attempt < 40; attempt++)
        {
            Thread.Sleep(80);
            var match = GetOpenExplorerWindowHandles()
                .FirstOrDefault(handle => !existingHandles.Contains(handle));

            if (match != 0)
            {
                return match;
            }
        }

        return null;
    }

    private bool NavigateWindowToPath(int handle, string path)
    {
        if (!FocusWindow(handle))
        {
            return false;
        }

        Thread.Sleep(120);
        SendShortcut(VkControl, VkL);
        Thread.Sleep(90);
        SendText(path);
        Thread.Sleep(50);
        SendKey(VkReturn);
        Thread.Sleep(260);
        AppLogger.LogInfo($"Sent navigation for Explorer window handle {handle} to '{path}'.");
        return true;
    }

    private bool TryOpenTabInWindow(int handle, string path)
    {
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            var existingTabs = GetExplorerTabHandles(handle)
                .ToHashSet();

            var createdTabHandle = RequestNewTab(handle, existingTabs);
            if (createdTabHandle == 0)
            {
                AppLogger.LogInfo($"Explorer window handle {handle} did not create a new tab on attempt {attempt}.");
                continue;
            }

            dynamic? shellWindow = null;
            try
            {
                shellWindow = WaitForShellWindowForTab(createdTabHandle, 3000);
                if (shellWindow is null)
                {
                    AppLogger.LogInfo($"Explorer tab handle {createdTabHandle} did not expose a matching shell tab object on attempt {attempt}.");
                    continue;
                }

                if (!NavigateShellWindowToPath(shellWindow, path))
                {
                    continue;
                }

                AppLogger.LogInfo($"Requested tab '{path}' in Explorer window handle {handle} on attempt {attempt}.");
                return true;
            }
            finally
            {
                if (shellWindow is not null && Marshal.IsComObject(shellWindow))
                {
                    Marshal.ReleaseComObject(shellWindow);
                }
            }
        }

        return false;
    }

    private static dynamic? WaitForShellWindowForTab(int tabHandle, int timeoutMs)
    {
        var attempts = Math.Max(1, timeoutMs / 100);
        for (var attempt = 0; attempt < attempts; attempt++)
        {
            Thread.Sleep(100);
            foreach (var shellWindow in EnumerateExplorerShellWindows())
            {
                if (TryGetShellTabHandle(shellWindow, out int currentTabHandle) && currentTabHandle == tabHandle)
                {
                    AppLogger.LogInfo($"Matched shell tab object to tab handle {tabHandle}.");
                    return shellWindow;
                }

                if (Marshal.IsComObject(shellWindow))
                {
                    Marshal.ReleaseComObject(shellWindow);
                }
            }
        }

        return false;
    }

    private static int RequestNewTab(int handle, HashSet<int> existingTabs)
    {
        if (existingTabs.Count == 0)
        {
            AppLogger.LogInfo($"Explorer window handle {handle} did not expose any ShellTabWindowClass handles.");
            return 0;
        }

        var activeTabHandle = existingTabs.First();
        _ = PostMessage(new IntPtr(activeTabHandle), WmCommand, new IntPtr(NewTabCommand), IntPtr.Zero);
        var createdTabHandle = WaitForNewTabHandle(handle, existingTabs);

        if (createdTabHandle != 0)
        {
            AppLogger.LogInfo($"Explorer window handle {handle} created tab handle {createdTabHandle}.");
        }

        return createdTabHandle;
    }

    private static IEnumerable<dynamic> EnumerateExplorerShellWindows()
    {
        var shellType = Type.GetTypeFromProgID("Shell.Application");
        if (shellType is null)
        {
            yield break;
        }

        dynamic? shell = null;
        dynamic? windows = null;

        try
        {
            shell = Activator.CreateInstance(shellType);
            if (shell is null)
            {
                yield break;
            }

            windows = shell.Windows();
            foreach (var shellWindow in windows)
            {
                dynamic current = shellWindow;
                string fullName;
                try
                {
                    fullName = (string?)current.FullName ?? string.Empty;
                }
                catch
                {
                    if (Marshal.IsComObject(current))
                    {
                        Marshal.ReleaseComObject(current);
                    }
                    continue;
                }

                if (!fullName.EndsWith("explorer.exe", StringComparison.OrdinalIgnoreCase))
                {
                    if (Marshal.IsComObject(current))
                    {
                        Marshal.ReleaseComObject(current);
                    }
                    continue;
                }

                int currentHandle;
                try
                {
                    currentHandle = (int)current.HWND;
                }
                catch
                {
                    if (Marshal.IsComObject(current))
                    {
                        Marshal.ReleaseComObject(current);
                    }
                    continue;
                }

                yield return current;
            }
        }
        finally
        {
            if (windows is not null && Marshal.IsComObject(windows))
            {
                Marshal.ReleaseComObject(windows);
            }

            if (shell is not null && Marshal.IsComObject(shell))
            {
                Marshal.ReleaseComObject(shell);
            }
        }
    }

    private static bool TryGetShellTabHandle(dynamic shellWindow, out int handle)
    {
        handle = 0;

        try
        {
            if (shellWindow is not ExplorerTabProfilesApp.Interop.IServiceProvider serviceProvider)
            {
                return false;
            }

            var serviceGuid = ShellBrowserGuid;
            var result = serviceProvider.QueryService(ref serviceGuid, ref serviceGuid, out var shellBrowser);
            if (result != 0 || shellBrowser is null)
            {
                return false;
            }

            try
            {
                var shellResult = shellBrowser.GetWindow(out var tabHandle);
                if (shellResult != 0 || tabHandle == 0)
                {
                    return false;
                }

                handle = (int)tabHandle;
                return true;
            }
            finally
            {
                Marshal.ReleaseComObject(shellBrowser);
            }
        }
        catch
        {
            return false;
        }
    }

    private static bool NavigateShellWindowToPath(dynamic shellWindow, string path)
    {
        try
        {
            shellWindow.Navigate2(path);
            Thread.Sleep(250);
            AppLogger.LogInfo($"Navigated Explorer shell tab object to '{path}'.");
            return true;
        }
        catch (Exception ex)
        {
            AppLogger.LogError($"Failed to navigate Explorer shell tab object to '{path}'.", ex);
            return false;
        }
    }

    private static bool FocusWindow(int handle)
    {
        var hwnd = new IntPtr(handle);
        var foreground = GetForegroundWindow();
        var currentThread = GetCurrentThreadId();
        var targetThread = GetWindowThreadProcessId(hwnd, out _);
        var foregroundThread = foreground == IntPtr.Zero ? 0u : GetWindowThreadProcessId(foreground, out _);

        try
        {
            if (foregroundThread != 0 && foregroundThread != currentThread)
            {
                AttachThreadInput(currentThread, foregroundThread, true);
            }

            if (targetThread != 0 && targetThread != currentThread)
            {
                AttachThreadInput(currentThread, targetThread, true);
            }

            ShowWindow(hwnd, SwRestore);
            BringWindowToTop(hwnd);
            SetForegroundWindow(hwnd);
        }
        finally
        {
            if (foregroundThread != 0 && foregroundThread != currentThread)
            {
                AttachThreadInput(currentThread, foregroundThread, false);
            }

            if (targetThread != 0 && targetThread != currentThread)
            {
                AttachThreadInput(currentThread, targetThread, false);
            }
        }

        for (var attempt = 0; attempt < 10; attempt++)
        {
            if (GetForegroundWindow() == hwnd)
            {
                return true;
            }

            Thread.Sleep(50);
        }

        return GetForegroundWindow() == hwnd;
    }

    private static List<int> GetOpenExplorerWindowHandles()
    {
        var handles = new List<int>();

        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd))
            {
                return true;
            }

            var className = new char[256];
            _ = GetClassName(hWnd, className, className.Length);
            var name = new string(className).TrimEnd('\0');

            if (string.Equals(name, "CabinetWClass", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "ExploreWClass", StringComparison.OrdinalIgnoreCase))
            {
                handles.Add(hWnd.ToInt32());
            }

            return true;
        }, IntPtr.Zero);

        return handles;
    }

    private static List<int> GetExplorerTabHandles(int windowHandle)
    {
        var handles = new List<int>();
        var parent = new IntPtr(windowHandle);
        var child = IntPtr.Zero;

        while (true)
        {
            child = FindWindowEx(parent, child, "ShellTabWindowClass", null);
            if (child == IntPtr.Zero)
            {
                break;
            }

            handles.Add(child.ToInt32());
        }

        return handles;
    }

    private static int WaitForNewTabHandle(int windowHandle, HashSet<int> existingTabs)
    {
        for (var attempt = 0; attempt < 30; attempt++)
        {
            Thread.Sleep(70);
            var newTabHandle = GetExplorerTabHandles(windowHandle)
                .FirstOrDefault(handle => !existingTabs.Contains(handle));

            if (newTabHandle != 0)
            {
                return newTabHandle;
            }
        }

        return 0;
    }

    private static void SendShortcut(ushort modifier, ushort key)
    {
        SendVirtualKey(modifier, false);
        SendVirtualKey(key, false);
        SendVirtualKey(key, true);
        SendVirtualKey(modifier, true);
    }

    private static void SendKey(ushort key)
    {
        SendVirtualKey(key, false);
        SendVirtualKey(key, true);
    }

    private static void SendText(string text)
    {
        foreach (var character in text)
        {
            SendUnicodeCharacter(character, false);
            SendUnicodeCharacter(character, true);
        }
    }

    private static void SendVirtualKey(ushort key, bool keyUp)
    {
        var input = new INPUT
        {
            type = InputKeyboard,
            U = new InputUnion
            {
                ki = new KEYBDINPUT
                {
                    wVk = key,
                    dwFlags = keyUp ? KeyEventFKeyUp : 0
                }
            }
        };

        SendInput(1, [input], Marshal.SizeOf<INPUT>());
    }

    private static void SendUnicodeCharacter(char character, bool keyUp)
    {
        var input = new INPUT
        {
            type = InputKeyboard,
            U = new InputUnion
            {
                ki = new KEYBDINPUT
                {
                    wScan = character,
                    dwFlags = KeyEventFUnicode | (keyUp ? KeyEventFKeyUp : 0)
                }
            }
        };

        SendInput(1, [input], Marshal.SizeOf<INPUT>());
    }

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    private static extern bool BringWindowToTop(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("kernel32.dll")]
    private static extern uint GetCurrentThreadId();

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string? windowTitle);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, char[] lpClassName, int nMaxCount);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public int type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public KEYBDINPUT ki;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }
}
