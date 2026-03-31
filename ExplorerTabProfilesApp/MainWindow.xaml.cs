using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Models;
using ExplorerTabProfilesApp.Services;
using ExplorerTabProfilesApp.ViewModels;

namespace ExplorerTabProfilesApp;

public partial class MainWindow : Window
{
    private readonly HotkeyService _hotkeyService = new();
    private readonly ForegroundWindowService _foregroundWindowService = new();
    private readonly ExplorerWindowInspector _windowInspector;
    private readonly IconCatalogService _iconCatalogService;
    private readonly TrayIconService _trayIconService;
    private bool _allowExit;
    private bool _trayTipShown;

    public MainWindow()
    {
        AppLogger.LogInfo("MainWindow constructor entered.");
        InitializeComponent();

        _windowInspector = new ExplorerWindowInspector();
        var themeService = new ThemeService();
        _iconCatalogService = new IconCatalogService();
        DataContext = new MainViewModel(
            new ProfileRepository(),
            new SettingsRepository(),
            _iconCatalogService,
            new ExplorerLauncher(_windowInspector),
            _windowInspector,
            themeService);

        if (System.IO.File.Exists(AppPaths.AppIconFile))
        {
            Icon = BitmapFrame.Create(new Uri(AppPaths.AppIconFile, UriKind.Absolute));
        }

        _trayIconService = new TrayIconService(RestoreFromTray, ExitFromTray, AppPaths.AppIconFile);

        AppLogger.LogInfo("MainWindow constructor completed.");
    }

    private MainViewModel ViewModel => (MainViewModel)DataContext;

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        WindowStateService.Apply(
            this,
            ViewModel.Settings.MainWindowWidth,
            ViewModel.Settings.MainWindowHeight,
            ViewModel.Settings.MainWindowLeft,
            ViewModel.Settings.MainWindowTop);

        _hotkeyService.Attach(this, HandleHotkeyRequested);
        _hotkeyService.RegisterHotkeys(
            ViewModel.Settings.GlobalLaunchProfileShortcut,
            ViewModel.Settings.ExplorerFocusedLaunchProfileShortcut,
            ViewModel.Settings.GlobalAddProfileShortcut,
            ViewModel.Settings.ExplorerFocusedAddProfileShortcut);
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (!_allowExit)
        {
            e.Cancel = true;
            SaveWindowBounds();
            HideToTray("Explorer Tab Profiles is still running in the tray.");
            return;
        }

        SaveWindowBounds();
        _hotkeyService.Dispose();
        _trayIconService.Dispose();
    }

    private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (ViewModel.TryCaptureShortcut(e))
        {
            _hotkeyService.RegisterHotkeys(
                ViewModel.Settings.GlobalLaunchProfileShortcut,
                ViewModel.Settings.ExplorerFocusedLaunchProfileShortcut,
                ViewModel.Settings.GlobalAddProfileShortcut,
                ViewModel.Settings.ExplorerFocusedAddProfileShortcut);
            e.Handled = true;
        }
    }

    private void HandleHotkeyRequested(HotkeyService.HotkeyAction action)
    {
        Dispatcher.Invoke(() =>
        {
            switch (action)
            {
                case HotkeyService.HotkeyAction.LaunchGlobal:
                    OpenQuickLaunchWindow();
                    break;
                case HotkeyService.HotkeyAction.LaunchExplorerFocused:
                    if (_foregroundWindowService.IsExplorerFocused())
                    {
                        OpenQuickLaunchWindow();
                    }
                    break;
                case HotkeyService.HotkeyAction.AddGlobal:
                    OpenAddCaptureWindow();
                    break;
                case HotkeyService.HotkeyAction.AddExplorerFocused:
                    if (_foregroundWindowService.IsExplorerFocused())
                    {
                        OpenAddCaptureWindow(_foregroundWindowService.GetForegroundWindowHandle());
                    }
                    break;
            }
        });
    }

    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);

        if (WindowState == WindowState.Minimized)
        {
            HideToTray("Explorer Tab Profiles was minimized to the tray.");
        }
    }

    private void HideToTray(string message)
    {
        SaveWindowBounds();
        Hide();
        ShowInTaskbar = false;

        if (!_trayTipShown)
        {
            _trayIconService.ShowBalloon("Explorer Tab Profiles", message);
            _trayTipShown = true;
        }

        AppLogger.LogInfo("Main window hidden to tray.");
    }

    private void RestoreFromTray()
    {
        Show();
        ShowInTaskbar = true;
        WindowState = WindowState.Normal;
        Activate();
        Focus();
        AppLogger.LogInfo("Main window restored from tray.");
    }

    private void ExitFromTray()
    {
        _allowExit = true;
        Close();
    }

    private void SelectProfileIcon_Click(object sender, RoutedEventArgs e)
    {
        var picker = new IconPickerWindow(_iconCatalogService, ViewModel.SelectedProfile?.IconFileName)
        {
            Owner = this
        };

        if (picker.ShowDialog() == true)
        {
            ViewModel.RefreshIcons();
            ViewModel.SetSelectedProfileIcon(picker.SelectedFileName);
        }
    }

    private void OpenAddCapture_Click(object sender, RoutedEventArgs e)
    {
        OpenAddCaptureWindow();
    }

    private void SaveWindowBounds()
    {
        if (DataContext is not MainViewModel)
        {
            return;
        }

        WindowStateService.Capture(this, out var width, out var height, out var left, out var top);
        ViewModel.Settings.MainWindowWidth = width;
        ViewModel.Settings.MainWindowHeight = height;
        ViewModel.Settings.MainWindowLeft = left;
        ViewModel.Settings.MainWindowTop = top;
        ViewModel.SaveSettings();
    }

    private void OpenQuickLaunchWindow()
    {
        RestoreFromTray();
        var picker = new ProfileQuickLaunchWindow(ViewModel.Profiles, ViewModel.Settings, ViewModel.SaveSettings)
        {
            Owner = this
        };

        if (picker.ShowDialog() == true && picker.SelectedProfile is ExplorerProfile profile)
        {
            ViewModel.LaunchSpecificProfile(profile);
        }
    }

    private void OpenAddCaptureWindow(int? preferredHandle = null)
    {
        RestoreFromTray();
        var dialog = new AddProfileCaptureWindow(
            ViewModel.Profiles,
            ViewModel.Settings,
            ViewModel.SaveSettings,
            _iconCatalogService,
            _windowInspector,
            _foregroundWindowService,
            preferredHandle)
        {
            Owner = this
        };

        if (dialog.ShowDialog() == true && dialog.ResultProfile is ExplorerProfile profile)
        {
            ViewModel.RefreshIcons();
            ViewModel.ApplyAddedWindows(profile, dialog.ResultWindows, dialog.CreatedNewProfile);
        }
    }
}
