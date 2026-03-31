using System.Runtime.InteropServices;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Models;

namespace ExplorerTabProfilesApp.Services;

public sealed class ExplorerWindowInspector
{
    public List<DetectedExplorerWindow> GetOpenExplorerWindows()
    {
        var windows = new List<DetectedExplorerWindow>();
        var groupedTabs = new Dictionary<int, List<(string Title, string Path, RECT Rect)>>();

        try
        {
            var shellType = Type.GetTypeFromProgID("Shell.Application");
            if (shellType is null)
            {
                AppLogger.LogInfo("Shell.Application COM type was not available.");
                return windows;
            }

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic shellWindows = shell.Windows();

            foreach (var shellWindow in shellWindows)
            {
                try
                {
                    var fullName = ((string?)shellWindow.FullName) ?? string.Empty;
                    if (!fullName.EndsWith("explorer.exe", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var path = GetFolderPath(shellWindow);
                    if (string.IsNullOrWhiteSpace(path))
                    {
                        continue;
                    }

                    var hwnd = (int)shellWindow.HWND;
                    var title = ((string?)shellWindow.LocationName) ?? "Explorer window";
                    var rect = GetWindowRectangle(new IntPtr(hwnd));

                    if (!groupedTabs.TryGetValue(hwnd, out var tabs))
                    {
                        tabs = [];
                        groupedTabs.Add(hwnd, tabs);
                    }

                    tabs.Add((title, path, rect));
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Failed to read one Explorer window during inspection.", ex);
                }
            }
        }
        catch (Exception ex)
        {
            AppLogger.LogError("Failed to inspect open Explorer windows.", ex);
        }

        var orderedGroups = groupedTabs
            .OrderBy(group => group.Value.FirstOrDefault().Rect.Left)
            .ThenBy(group => group.Value.FirstOrDefault().Rect.Top)
            .ToList();

        var windowNumber = 1;
        foreach (var group in orderedGroups)
        {
            var first = group.Value.First();
            var detectedWindow = new DetectedExplorerWindow
            {
                WindowNumber = windowNumber++,
                Title = group.Value.FirstOrDefault().Title ?? "Explorer window",
                CurrentPath = first.Path,
                Left = first.Rect.Left,
                Top = first.Rect.Top,
                Width = Math.Max(0, first.Rect.Right - first.Rect.Left),
                Height = Math.Max(0, first.Rect.Bottom - first.Rect.Top),
                Handle = group.Key
            };

            foreach (var tab in group.Value
                .DistinctBy(item => item.Path, StringComparer.OrdinalIgnoreCase)
                .OrderBy(item => item.Title))
            {
                detectedWindow.Tabs.Add(new DetectedExplorerTab
                {
                    Title = tab.Title,
                    Path = tab.Path
                });
            }

            windows.Add(detectedWindow);
        }

        AppLogger.LogInfo($"Detected {windows.Count} open Explorer window(s).");
        return windows.OrderBy(window => window.WindowNumber).ToList();
    }

    public bool TryApplyPlacement(string path, SavedExplorerWindow savedWindow)
    {
        if (!savedWindow.RememberPlacement)
        {
            return false;
        }

        for (var attempt = 0; attempt < 10; attempt++)
        {
            Thread.Sleep(250);
            var match = GetOpenExplorerWindows()
                .FirstOrDefault(window => string.Equals(window.CurrentPath, path, StringComparison.OrdinalIgnoreCase));

            if (match is null)
            {
                continue;
            }

            return TryApplyPlacement(match.Handle, savedWindow, $"Explorer window for '{path}'");
        }

        AppLogger.LogInfo($"Could not find a launched Explorer window for '{path}' in time to apply placement.");
        return false;
    }

    public bool TryApplyPlacement(int handle, SavedExplorerWindow savedWindow)
    {
        return TryApplyPlacement(handle, savedWindow, $"handle {handle}");
    }

    private static string GetFolderPath(dynamic shellWindow)
    {
        try
        {
            return ((string?)shellWindow.Document?.Folder?.Self?.Path) ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    private static RECT GetWindowRectangle(IntPtr hwnd)
    {
        return GetWindowRect(hwnd, out var rect) ? rect : default;
    }

    private static bool TryApplyPlacement(int handle, SavedExplorerWindow savedWindow, string targetDescription)
    {
        if (!savedWindow.RememberPlacement)
        {
            return false;
        }

        var success = SetWindowPos(
            new IntPtr(handle),
            IntPtr.Zero,
            (int)savedWindow.Left,
            (int)savedWindow.Top,
            Math.Max(300, (int)savedWindow.Width),
            Math.Max(250, (int)savedWindow.Height),
            0);

        AppLogger.LogInfo(success
            ? $"Applied saved placement to {targetDescription}."
            : $"Failed to apply saved placement to {targetDescription}.");

        return success;
    }

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }
}
