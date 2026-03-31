using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class AppSettings : ObservableObject
{
    private string _globalLaunchProfileShortcut = "Ctrl+Alt+P";
    private string _explorerFocusedLaunchProfileShortcut = "Ctrl+Alt+E";
    private string _globalAddProfileShortcut = "Ctrl+Alt+A";
    private string _explorerFocusedAddProfileShortcut = "Ctrl+Alt+Shift+A";
    private bool _isDarkTheme;
    private const double UnsetCoordinate = -100000;
    private double _mainWindowWidth = 1120;
    private double _mainWindowHeight = 760;
    private double _mainWindowLeft = UnsetCoordinate;
    private double _mainWindowTop = UnsetCoordinate;
    private double _quickLaunchWidth = 520;
    private double _quickLaunchHeight = 540;
    private double _quickLaunchLeft = UnsetCoordinate;
    private double _quickLaunchTop = UnsetCoordinate;
    private double _addCaptureWidth = 880;
    private double _addCaptureHeight = 680;
    private double _addCaptureLeft = UnsetCoordinate;
    private double _addCaptureTop = UnsetCoordinate;

    public string GlobalLaunchProfileShortcut
    {
        get => _globalLaunchProfileShortcut;
        set => SetProperty(ref _globalLaunchProfileShortcut, value);
    }

    public string ExplorerFocusedLaunchProfileShortcut
    {
        get => _explorerFocusedLaunchProfileShortcut;
        set => SetProperty(ref _explorerFocusedLaunchProfileShortcut, value);
    }

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set => SetProperty(ref _isDarkTheme, value);
    }

    public string GlobalAddProfileShortcut
    {
        get => _globalAddProfileShortcut;
        set => SetProperty(ref _globalAddProfileShortcut, value);
    }

    public string ExplorerFocusedAddProfileShortcut
    {
        get => _explorerFocusedAddProfileShortcut;
        set => SetProperty(ref _explorerFocusedAddProfileShortcut, value);
    }

    public double MainWindowWidth
    {
        get => _mainWindowWidth;
        set => SetProperty(ref _mainWindowWidth, value);
    }

    public double MainWindowHeight
    {
        get => _mainWindowHeight;
        set => SetProperty(ref _mainWindowHeight, value);
    }

    public double MainWindowLeft
    {
        get => _mainWindowLeft;
        set => SetProperty(ref _mainWindowLeft, value);
    }

    public double MainWindowTop
    {
        get => _mainWindowTop;
        set => SetProperty(ref _mainWindowTop, value);
    }

    public double QuickLaunchWidth
    {
        get => _quickLaunchWidth;
        set => SetProperty(ref _quickLaunchWidth, value);
    }

    public double QuickLaunchHeight
    {
        get => _quickLaunchHeight;
        set => SetProperty(ref _quickLaunchHeight, value);
    }

    public double QuickLaunchLeft
    {
        get => _quickLaunchLeft;
        set => SetProperty(ref _quickLaunchLeft, value);
    }

    public double QuickLaunchTop
    {
        get => _quickLaunchTop;
        set => SetProperty(ref _quickLaunchTop, value);
    }

    public double AddCaptureWidth
    {
        get => _addCaptureWidth;
        set => SetProperty(ref _addCaptureWidth, value);
    }

    public double AddCaptureHeight
    {
        get => _addCaptureHeight;
        set => SetProperty(ref _addCaptureHeight, value);
    }

    public double AddCaptureLeft
    {
        get => _addCaptureLeft;
        set => SetProperty(ref _addCaptureLeft, value);
    }

    public double AddCaptureTop
    {
        get => _addCaptureTop;
        set => SetProperty(ref _addCaptureTop, value);
    }
}
