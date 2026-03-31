using System.Linq;
using System.Windows;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Models;
using ExplorerTabProfilesApp.Services;
using ExplorerTabProfilesApp.ViewModels;

namespace ExplorerTabProfilesApp;

public partial class AddProfileCaptureWindow : Window
{
    private readonly AddProfileCaptureViewModel _viewModel;
    private readonly AppSettings _settings;
    private readonly Action _persistSettings;
    private readonly IconCatalogService _iconCatalogService;
    private readonly ExplorerWindowInspector _windowInspector;
    private readonly ForegroundWindowService _foregroundWindowService;
    private readonly int? _preferredHandle;

    public AddProfileCaptureWindow(
        IEnumerable<ExplorerProfile> existingProfiles,
        AppSettings settings,
        Action persistSettings,
        IconCatalogService iconCatalogService,
        ExplorerWindowInspector windowInspector,
        ForegroundWindowService foregroundWindowService,
        int? preferredHandle = null)
    {
        _viewModel = new AddProfileCaptureViewModel(existingProfiles);
        DataContext = _viewModel;
        InitializeComponent();
        _settings = settings;
        _persistSettings = persistSettings;
        _iconCatalogService = iconCatalogService;
        _windowInspector = windowInspector;
        _foregroundWindowService = foregroundWindowService;
        _preferredHandle = preferredHandle;

        WindowStateService.Apply(this, settings.AddCaptureWidth, settings.AddCaptureHeight, settings.AddCaptureLeft, settings.AddCaptureTop);
        ViewModel.LoadWindows(_windowInspector.GetOpenExplorerWindows(), preferredHandle);
        AppLogger.LogInfo("AddProfileCaptureWindow initialized successfully.");
    }

    public AddProfileCaptureViewModel ViewModel => _viewModel;

    public ExplorerProfile? ResultProfile { get; private set; }

    public List<SavedExplorerWindow> ResultWindows { get; private set; } = [];

    public bool CreatedNewProfile => ViewModel.CreateNewProfile;

    private void ExistingProfileRadio_Checked(object sender, RoutedEventArgs e)
    {
        if (DataContext is AddProfileCaptureViewModel viewModel)
        {
            viewModel.CreateNewProfile = false;
        }
    }

    private void NewProfileRadio_Checked(object sender, RoutedEventArgs e)
    {
        if (DataContext is AddProfileCaptureViewModel viewModel)
        {
            viewModel.CreateNewProfile = true;
        }
    }

    private void SelectIcon_Click(object sender, RoutedEventArgs e)
    {
        var picker = new IconPickerWindow(_iconCatalogService, ViewModel.SelectedIconFileName)
        {
            Owner = this
        };

        if (picker.ShowDialog() == true)
        {
            ViewModel.SelectedIconFileName = picker.SelectedFileName ?? string.Empty;
        }
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.LoadWindows(_windowInspector.GetOpenExplorerWindows(), _preferredHandle);
    }

    private void SelectFocused_Click(object sender, RoutedEventArgs e)
    {
        var handle = _foregroundWindowService.GetForegroundWindowHandle();
        if (handle != 0)
        {
            ViewModel.SelectFocusedWindow(handle);
        }
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.SelectAllWindows();
    }

    private void ClearSelection_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ClearWindowSelection();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (!ViewModel.CanConfirm)
        {
            return;
        }

        ResultProfile = ViewModel.BuildTargetProfile();
        ResultWindows = ViewModel.BuildSavedWindows().ToList();
        DialogResult = ResultProfile is not null && ResultWindows.Count > 0;
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        WindowStateService.Capture(this, out var width, out var height, out var left, out var top);
        _settings.AddCaptureWidth = width;
        _settings.AddCaptureHeight = height;
        _settings.AddCaptureLeft = left;
        _settings.AddCaptureTop = top;
        _persistSettings();
    }
}
