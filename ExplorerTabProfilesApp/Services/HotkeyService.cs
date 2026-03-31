using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using ExplorerTabProfilesApp.Diagnostics;

namespace ExplorerTabProfilesApp.Services;

public sealed class HotkeyService : IDisposable
{
    public enum HotkeyAction
    {
        LaunchGlobal,
        LaunchExplorerFocused,
        AddGlobal,
        AddExplorerFocused
    }

    private const int WmHotKey = 0x0312;
    private const int GlobalLaunchId = 9001;
    private const int ExplorerLaunchId = 9002;
    private const int GlobalAddId = 9003;
    private const int ExplorerAddId = 9004;

    private HwndSource? _source;
    private Window? _window;
    private Action<HotkeyAction>? _onHotkeyRequested;

    public void Attach(Window window, Action<HotkeyAction> onHotkeyRequested)
    {
        _window = window;
        _onHotkeyRequested = onHotkeyRequested;
        _source = (HwndSource?)PresentationSource.FromVisual(window);
        _source?.AddHook(WndProc);
    }

    public void RegisterHotkeys(
        string globalLaunchShortcut,
        string explorerFocusedLaunchShortcut,
        string globalAddShortcut,
        string explorerFocusedAddShortcut)
    {
        if (_source is null)
        {
            return;
        }

        UnregisterAll();
        Register(GlobalLaunchId, globalLaunchShortcut);
        Register(ExplorerLaunchId, explorerFocusedLaunchShortcut);
        Register(GlobalAddId, globalAddShortcut);
        Register(ExplorerAddId, explorerFocusedAddShortcut);
    }

    public void UnregisterAll()
    {
        if (_source is null)
        {
            return;
        }

        UnregisterHotKey(_source.Handle, GlobalLaunchId);
        UnregisterHotKey(_source.Handle, ExplorerLaunchId);
        UnregisterHotKey(_source.Handle, GlobalAddId);
        UnregisterHotKey(_source.Handle, ExplorerAddId);
    }

    public void Dispose()
    {
        UnregisterAll();
        _source?.RemoveHook(WndProc);
    }

    private void Register(int id, string shortcutText)
    {
        if (_source is null || string.IsNullOrWhiteSpace(shortcutText))
        {
            return;
        }

        if (!TryParseShortcut(shortcutText, out var modifiers, out var key))
        {
            AppLogger.LogInfo($"Skipped registering invalid shortcut '{shortcutText}'.");
            return;
        }

        if (!RegisterHotKey(_source.Handle, id, modifiers, key))
        {
            AppLogger.LogInfo($"RegisterHotKey failed for '{shortcutText}'.");
            return;
        }

        AppLogger.LogInfo($"Registered shortcut '{shortcutText}'.");
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotKey)
        {
            var id = wParam.ToInt32();
            if (id == GlobalLaunchId)
            {
                _onHotkeyRequested?.Invoke(HotkeyAction.LaunchGlobal);
                handled = true;
            }
            else if (id == ExplorerLaunchId)
            {
                _onHotkeyRequested?.Invoke(HotkeyAction.LaunchExplorerFocused);
                handled = true;
            }
            else if (id == GlobalAddId)
            {
                _onHotkeyRequested?.Invoke(HotkeyAction.AddGlobal);
                handled = true;
            }
            else if (id == ExplorerAddId)
            {
                _onHotkeyRequested?.Invoke(HotkeyAction.AddExplorerFocused);
                handled = true;
            }
        }

        return IntPtr.Zero;
    }

    public static bool TryBuildShortcut(System.Windows.Input.KeyEventArgs e, out string shortcutText)
    {
        shortcutText = string.Empty;

        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LWin or Key.RWin or Key.LeftShift or Key.RightShift)
        {
            return false;
        }

        var parts = new List<string>();
        var modifiers = Keyboard.Modifiers;
        if (modifiers.HasFlag(ModifierKeys.Control)) parts.Add("Ctrl");
        if (modifiers.HasFlag(ModifierKeys.Alt)) parts.Add("Alt");
        if (modifiers.HasFlag(ModifierKeys.Shift)) parts.Add("Shift");
        if (modifiers.HasFlag(ModifierKeys.Windows)) parts.Add("Win");

        if (parts.Count == 0)
        {
            return false;
        }

        parts.Add(key.ToString());
        shortcutText = string.Join("+", parts);
        return true;
    }

    private static bool TryParseShortcut(string shortcutText, out uint modifiers, out uint key)
    {
        modifiers = 0;
        key = 0;

        var parts = shortcutText.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length < 2)
        {
            return false;
        }

        foreach (var part in parts[..^1])
        {
            switch (part.ToLowerInvariant())
            {
                case "ctrl":
                    modifiers |= 0x0002;
                    break;
                case "alt":
                    modifiers |= 0x0001;
                    break;
                case "shift":
                    modifiers |= 0x0004;
                    break;
                case "win":
                    modifiers |= 0x0008;
                    break;
            }
        }

        if (!Enum.TryParse<Key>(parts[^1], true, out var parsedKey))
        {
            return false;
        }

        key = (uint)KeyInterop.VirtualKeyFromKey(parsedKey);
        return key != 0;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
