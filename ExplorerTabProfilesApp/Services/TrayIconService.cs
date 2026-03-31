using System.Drawing;
using System.IO;
using System.Windows;
using ExplorerTabProfilesApp.Diagnostics;
using Forms = System.Windows.Forms;

namespace ExplorerTabProfilesApp.Services;

public sealed class TrayIconService : IDisposable
{
    private readonly Forms.NotifyIcon _notifyIcon;
    private bool _disposed;

    public TrayIconService(Action showRequested, Action exitRequested, string? iconPath)
    {
        var menu = new Forms.ContextMenuStrip();
        menu.Items.Add("Show Explorer Tab Profiles", null, (_, _) => showRequested());
        menu.Items.Add("Exit", null, (_, _) => exitRequested());

        _notifyIcon = new Forms.NotifyIcon
        {
            Text = "Explorer Tab Profiles",
            Icon = ResolveIcon(iconPath),
            Visible = true,
            ContextMenuStrip = menu
        };

        _notifyIcon.DoubleClick += (_, _) => showRequested();
        AppLogger.LogInfo("Tray icon service initialized.");
    }

    public void ShowBalloon(string title, string message)
    {
        _notifyIcon.BalloonTipTitle = title;
        _notifyIcon.BalloonTipText = message;
        _notifyIcon.ShowBalloonTip(2000);
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
        _disposed = true;
        AppLogger.LogInfo("Tray icon service disposed.");
    }

    private static Icon ResolveIcon(string? iconPath)
    {
        if (!string.IsNullOrWhiteSpace(iconPath) && File.Exists(iconPath))
        {
            return new Icon(iconPath);
        }

        return SystemIcons.Application;
    }
}
