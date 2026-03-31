using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Infrastructure;
using ExplorerTabProfilesApp.Models;
using ExplorerTabProfilesApp.Services;

namespace ExplorerTabProfilesApp.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly ProfileRepository _profileRepository;
    private readonly SettingsRepository _settingsRepository;
    private readonly IconCatalogService _iconCatalogService;
    private readonly ExplorerLauncher _explorerLauncher;
    private readonly ExplorerWindowInspector _windowInspector;
    private readonly ThemeService _themeService;
    private ExplorerProfile? _selectedProfile;
    private SavedExplorerWindow? _selectedSavedWindow;
    private FolderEntry? _selectedTab;
    private DetectedExplorerWindow? _selectedDetectedWindow;
    private IconAsset? _selectedIconAsset;
    private string _statusMessage = "Profiles are ready to edit.";
    private string _diagnosticsText = "Diagnostics will appear here after startup.";
    private bool _isDarkTheme;
    private bool _isCapturingGlobalShortcut;
    private bool _isCapturingExplorerShortcut;
    private bool _isCapturingGlobalAddShortcut;
    private bool _isCapturingExplorerAddShortcut;
    private bool _isLaunchingProfile;
    private string _selectedMainSection = "Profile";

    public MainViewModel(
        ProfileRepository profileRepository,
        SettingsRepository settingsRepository,
        IconCatalogService iconCatalogService,
        ExplorerLauncher explorerLauncher,
        ExplorerWindowInspector windowInspector,
        ThemeService themeService)
    {
        AppLogger.LogInfo("MainViewModel constructor entered.");

        _profileRepository = profileRepository;
        _settingsRepository = settingsRepository;
        _iconCatalogService = iconCatalogService;
        _explorerLauncher = explorerLauncher;
        _windowInspector = windowInspector;
        _themeService = themeService;

        AddProfileCommand = new RelayCommand(AddProfile);
        DuplicateProfileCommand = new RelayCommand(DuplicateProfile, () => SelectedProfile is not null);
        RemoveProfileCommand = new RelayCommand(RemoveProfile, () => SelectedProfile is not null);
        SaveProfilesCommand = new RelayCommand(SaveProfiles);
        LaunchProfileCommand = new RelayCommand(LaunchProfile, () => SelectedProfile is not null && !_isLaunchingProfile);

        AddSavedWindowCommand = new RelayCommand(AddSavedWindow, () => SelectedProfile is not null);
        RemoveSavedWindowCommand = new RelayCommand(RemoveSavedWindow, () => SelectedProfile is not null && SelectedSavedWindow is not null);
        AddTabCommand = new RelayCommand(AddTab, () => SelectedSavedWindow is not null);
        RemoveTabCommand = new RelayCommand(RemoveTab, () => SelectedSavedWindow is not null && SelectedTab is not null);

        RefreshDetectedWindowsCommand = new RelayCommand(RefreshDetectedWindows);
        ImportSelectedWindowCommand = new RelayCommand(ImportSelectedWindow, () => SelectedProfile is not null && SelectedDetectedWindow is not null);
        ImportAllDetectedWindowsCommand = new RelayCommand(ImportAllDetectedWindows, () => SelectedProfile is not null && DetectedWindows is { Count: > 0 });

        RefreshDiagnosticsCommand = new RelayCommand(RefreshDiagnostics);
        OpenLogFolderCommand = new RelayCommand(OpenLogFolder);
        ShowDataFileCommand = new RelayCommand(ShowDataFile);
        RefreshIconsCommand = new RelayCommand(RefreshIcons);
        BindGlobalShortcutCommand = new RelayCommand(BeginCaptureGlobalShortcut);
        BindExplorerShortcutCommand = new RelayCommand(BeginCaptureExplorerShortcut);
        ClearGlobalShortcutCommand = new RelayCommand(ClearGlobalShortcut);
        ClearExplorerShortcutCommand = new RelayCommand(ClearExplorerShortcut);
        BindGlobalAddShortcutCommand = new RelayCommand(BeginCaptureGlobalAddShortcut);
        BindExplorerAddShortcutCommand = new RelayCommand(BeginCaptureExplorerAddShortcut);
        ClearGlobalAddShortcutCommand = new RelayCommand(ClearGlobalAddShortcut);
        ClearExplorerAddShortcutCommand = new RelayCommand(ClearExplorerAddShortcut);
        ShowProfileSectionCommand = new RelayCommand(() => SelectedMainSection = "Profile");
        ShowCaptureSectionCommand = new RelayCommand(() => SelectedMainSection = "Capture");
        ShowDiagnosticsSectionCommand = new RelayCommand(() => SelectedMainSection = "Diagnostics");
        ShowSettingsSectionCommand = new RelayCommand(() => SelectedMainSection = "Settings");

        Profiles = new ObservableCollection<ExplorerProfile>(_profileRepository.LoadProfiles());
        DetectedWindows = new ObservableCollection<DetectedExplorerWindow>();
        AvailableIcons = new ObservableCollection<IconAsset>();
        Settings = _settingsRepository.Load();
        SelectedProfile = Profiles.FirstOrDefault();

        _themeService.ApplyTheme(false);
        IsDarkTheme = Settings.IsDarkTheme;
        RefreshDetectedWindows();
        RefreshIcons();
        StatusMessage = "Loaded profiles and scanned the currently open Explorer windows.";
        RefreshDiagnostics();
        AppLogger.LogInfo("MainViewModel constructor completed.");
    }

    public ObservableCollection<ExplorerProfile> Profiles { get; }

    public ObservableCollection<DetectedExplorerWindow> DetectedWindows { get; }

    public ObservableCollection<IconAsset> AvailableIcons { get; }

    public AppSettings Settings { get; }

    public bool IsDarkTheme
    {
        get => _isDarkTheme;
        set
        {
            if (SetProperty(ref _isDarkTheme, value))
            {
                Settings.IsDarkTheme = value;
                _themeService.ApplyTheme(value);
                SaveSettings();
            }
        }
    }

    public bool IsCapturingShortcut => _isCapturingGlobalShortcut || _isCapturingExplorerShortcut || _isCapturingGlobalAddShortcut || _isCapturingExplorerAddShortcut;

    public string SelectedMainSection
    {
        get => _selectedMainSection;
        set
        {
            if (SetProperty(ref _selectedMainSection, value))
            {
                OnPropertyChanged(nameof(IsProfileSectionSelected));
                OnPropertyChanged(nameof(IsCaptureSectionSelected));
                OnPropertyChanged(nameof(IsDiagnosticsSectionSelected));
                OnPropertyChanged(nameof(IsSettingsSectionSelected));
            }
        }
    }

    public bool IsProfileSectionSelected => SelectedMainSection == "Profile";

    public bool IsCaptureSectionSelected => SelectedMainSection == "Capture";

    public bool IsDiagnosticsSectionSelected => SelectedMainSection == "Diagnostics";

    public bool IsSettingsSectionSelected => SelectedMainSection == "Settings";

    public string ShortcutCaptureStatus => _isCapturingGlobalShortcut
        ? "Press a key combo now to bind the global launch shortcut."
        : _isCapturingExplorerShortcut
            ? "Press a key combo now to bind the Explorer-only launch shortcut."
            : _isCapturingGlobalAddShortcut
                ? "Press a key combo now to bind the global add shortcut."
                : _isCapturingExplorerAddShortcut
                    ? "Press a key combo now to bind the Explorer-only add shortcut."
            : "Use Bind to listen for the next shortcut combo, or Unbind to clear it.";

    public ExplorerProfile? SelectedProfile
    {
        get => _selectedProfile;
        set
        {
            if (SetProperty(ref _selectedProfile, value))
            {
                SelectedSavedWindow = value?.Windows.FirstOrDefault();
                SelectedIconAsset = AvailableIcons.FirstOrDefault(icon => icon.FileName == value?.IconFileName);
                AppLogger.LogInfo(value is null
                    ? "Selection changed to no profile."
                    : $"Selection changed to profile '{value.Name}'.");
                RaiseCommandStates();
                OnPropertyChanged(nameof(ProfileSummary));
                OnPropertyChanged(nameof(SelectedProfileIconPath));
            }
        }
    }

    public SavedExplorerWindow? SelectedSavedWindow
    {
        get => _selectedSavedWindow;
        set
        {
            if (SetProperty(ref _selectedSavedWindow, value))
            {
                SelectedTab = value?.Tabs.FirstOrDefault();
                RaiseCommandStates();
            }
        }
    }

    public FolderEntry? SelectedTab
    {
        get => _selectedTab;
        set
        {
            if (SetProperty(ref _selectedTab, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public DetectedExplorerWindow? SelectedDetectedWindow
    {
        get => _selectedDetectedWindow;
        set
        {
            if (SetProperty(ref _selectedDetectedWindow, value))
            {
                RaiseCommandStates();
            }
        }
    }

    public IconAsset? SelectedIconAsset
    {
        get => _selectedIconAsset;
        set
        {
            if (SetProperty(ref _selectedIconAsset, value) && SelectedProfile is not null)
            {
                SelectedProfile.IconFileName = value?.FileName ?? string.Empty;
                OnPropertyChanged(nameof(SelectedProfileIconPath));
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string DiagnosticsText
    {
        get => _diagnosticsText;
        set => SetProperty(ref _diagnosticsText, value);
    }

    public string ProfileSummary => SelectedProfile is null
        ? "Pick a profile to see which Explorer windows and tabs it will launch."
        : SelectedProfile.LaunchSummary;

    public string DetectionSummary => DetectedWindows.Count == 0
        ? "No Explorer windows detected right now."
        : $"Detected {DetectedWindows.Count} Explorer window(s) that can be imported into the selected profile.";

    public string SaveConceptText => "A profile saves Explorer windows, not just loose folders. Each saved Explorer window stores its label, the tabs that open inside it, and optionally its desktop position.";

    public string ShortcutVisionText => "Each saved Explorer window can hold multiple saved tabs. Choose a window first, then edit the tabs that should open inside it.";

    public string IconsFolderPath => _iconCatalogService.IconsFolder;

    public string SelectedProfileIconPath => ResolveIconPath(SelectedProfile?.IconFileName);

    public RelayCommand AddProfileCommand { get; }
    public RelayCommand DuplicateProfileCommand { get; }
    public RelayCommand RemoveProfileCommand { get; }
    public RelayCommand SaveProfilesCommand { get; }
    public RelayCommand LaunchProfileCommand { get; }
    public RelayCommand AddSavedWindowCommand { get; }
    public RelayCommand RemoveSavedWindowCommand { get; }
    public RelayCommand AddTabCommand { get; }
    public RelayCommand RemoveTabCommand { get; }
    public RelayCommand RefreshDetectedWindowsCommand { get; }
    public RelayCommand ImportSelectedWindowCommand { get; }
    public RelayCommand ImportAllDetectedWindowsCommand { get; }
    public RelayCommand RefreshDiagnosticsCommand { get; }
    public RelayCommand OpenLogFolderCommand { get; }
    public RelayCommand ShowDataFileCommand { get; }
    public RelayCommand RefreshIconsCommand { get; }
    public RelayCommand BindGlobalShortcutCommand { get; }
    public RelayCommand BindExplorerShortcutCommand { get; }
    public RelayCommand ClearGlobalShortcutCommand { get; }
    public RelayCommand ClearExplorerShortcutCommand { get; }
    public RelayCommand BindGlobalAddShortcutCommand { get; }
    public RelayCommand BindExplorerAddShortcutCommand { get; }
    public RelayCommand ClearGlobalAddShortcutCommand { get; }
    public RelayCommand ClearExplorerAddShortcutCommand { get; }
    public RelayCommand ShowProfileSectionCommand { get; }
    public RelayCommand ShowCaptureSectionCommand { get; }
    public RelayCommand ShowDiagnosticsSectionCommand { get; }
    public RelayCommand ShowSettingsSectionCommand { get; }

    private void AddProfile()
    {
        var profile = new ExplorerProfile
        {
            Name = $"Profile {Profiles.Count + 1}",
            Notes = "Describe what this setup is for so it is easier to trust later."
        };

        profile.Windows.Add(CreateBlankSavedWindow());
        Profiles.Add(profile);
        SelectedProfile = profile;
        StatusMessage = "Created a new profile.";
        AppLogger.LogInfo($"Created profile '{profile.Name}'.");
        RefreshDiagnostics();
    }

    private void DuplicateProfile()
    {
        if (SelectedProfile is null)
        {
            return;
        }

        var source = SelectedProfile;
        var copy = new ExplorerProfile
        {
            Name = $"{source.Name} copy",
            Notes = source.Notes
        };

        foreach (var window in source.Windows)
        {
            copy.Windows.Add(CloneWindow(window));
        }

        Profiles.Add(copy);
        SelectedProfile = copy;
        StatusMessage = $"Duplicated profile '{source.Name}'.";
        AppLogger.LogInfo($"Duplicated profile '{source.Name}'.");
        RefreshDiagnostics();
    }

    private void RemoveProfile()
    {
        if (SelectedProfile is null)
        {
            return;
        }

        var name = SelectedProfile.Name;
        Profiles.Remove(SelectedProfile);
        SelectedProfile = Profiles.FirstOrDefault();
        StatusMessage = $"Removed profile '{name}'.";
        AppLogger.LogInfo($"Removed profile '{name}'.");
        RefreshDiagnostics();
    }

    private void AddSavedWindow()
    {
        if (SelectedProfile is null)
        {
            return;
        }

        var savedWindow = CreateBlankSavedWindow();
        SelectedProfile.Windows.Add(savedWindow);
        SelectedSavedWindow = savedWindow;
        StatusMessage = $"Added a saved Explorer window to '{SelectedProfile.Name}'.";
        AppLogger.LogInfo($"Added a saved window to profile '{SelectedProfile.Name}'.");
        OnPropertyChanged(nameof(ProfileSummary));
        RefreshDiagnostics();
    }

    private void RemoveSavedWindow()
    {
        if (SelectedProfile is null || SelectedSavedWindow is null)
        {
            return;
        }

        var title = SelectedSavedWindow.Title;
        SelectedProfile.Windows.Remove(SelectedSavedWindow);
        SelectedSavedWindow = SelectedProfile.Windows.FirstOrDefault();
        StatusMessage = $"Removed saved window '{title}'.";
        AppLogger.LogInfo($"Removed saved window '{title}' from profile '{SelectedProfile.Name}'.");
        OnPropertyChanged(nameof(ProfileSummary));
        RefreshDiagnostics();
    }

    private void AddTab()
    {
        if (SelectedSavedWindow is null)
        {
            return;
        }

        var tab = new FolderEntry();
        SelectedSavedWindow.Tabs.Add(tab);
        SelectedTab = tab;
        StatusMessage = $"Added a saved tab path to '{SelectedSavedWindow.Title}'.";
        AppLogger.LogInfo($"Added a tab path row to saved window '{SelectedSavedWindow.Title}'.");
        OnPropertyChanged(nameof(ProfileSummary));
        RefreshDiagnostics();
    }

    private void RemoveTab()
    {
        if (SelectedSavedWindow is null || SelectedTab is null)
        {
            return;
        }

        SelectedSavedWindow.Tabs.Remove(SelectedTab);
        SelectedTab = SelectedSavedWindow.Tabs.FirstOrDefault();
        StatusMessage = $"Removed a saved tab path from '{SelectedSavedWindow.Title}'.";
        AppLogger.LogInfo($"Removed a tab path row from saved window '{SelectedSavedWindow.Title}'.");
        OnPropertyChanged(nameof(ProfileSummary));
        RefreshDiagnostics();
    }

    private void RefreshDetectedWindows()
    {
        var detected = _windowInspector.GetOpenExplorerWindows();
        DetectedWindows.Clear();

        foreach (var window in detected)
        {
            DetectedWindows.Add(window);
        }

        SelectedDetectedWindow = DetectedWindows.FirstOrDefault();
        StatusMessage = DetectionSummary;
        AppLogger.LogInfo("Refreshed detected Explorer windows.");
        RaiseCommandStates();
        OnPropertyChanged(nameof(DetectionSummary));
        RefreshDiagnostics();
    }

    public bool TryCaptureShortcut(System.Windows.Input.KeyEventArgs e)
    {
        if (!IsCapturingShortcut)
        {
            return false;
        }

        if (!HotkeyService.TryBuildShortcut(e, out var shortcut))
        {
            return true;
        }

        if (_isCapturingGlobalShortcut)
        {
            Settings.GlobalLaunchProfileShortcut = shortcut;
            _isCapturingGlobalShortcut = false;
            StatusMessage = $"Bound global launch shortcut to {shortcut}.";
        }
        else if (_isCapturingExplorerShortcut)
        {
            Settings.ExplorerFocusedLaunchProfileShortcut = shortcut;
            _isCapturingExplorerShortcut = false;
            StatusMessage = $"Bound Explorer-focused shortcut to {shortcut}.";
        }
        else if (_isCapturingGlobalAddShortcut)
        {
            Settings.GlobalAddProfileShortcut = shortcut;
            _isCapturingGlobalAddShortcut = false;
            StatusMessage = $"Bound global add shortcut to {shortcut}.";
        }
        else if (_isCapturingExplorerAddShortcut)
        {
            Settings.ExplorerFocusedAddProfileShortcut = shortcut;
            _isCapturingExplorerAddShortcut = false;
            StatusMessage = $"Bound Explorer-focused add shortcut to {shortcut}.";
        }

        SaveSettings();
        NotifyShortcutStateChanged();
        return true;
    }

    private void ImportSelectedWindow()
    {
        if (SelectedProfile is null || SelectedDetectedWindow is null)
        {
            return;
        }

        var imported = CreateSavedWindowFromDetection(SelectedDetectedWindow);
        SelectedProfile.Windows.Add(imported);
        SelectedSavedWindow = imported;
        StatusMessage = $"Imported Explorer window '{imported.Title}' into '{SelectedProfile.Name}'.";
        AppLogger.LogInfo($"Imported Explorer window '{imported.Title}' into profile '{SelectedProfile.Name}'.");
        OnPropertyChanged(nameof(ProfileSummary));
        RefreshDiagnostics();
    }

    private void ImportAllDetectedWindows()
    {
        if (SelectedProfile is null)
        {
            return;
        }

        foreach (var detectedWindow in DetectedWindows)
        {
            SelectedProfile.Windows.Add(CreateSavedWindowFromDetection(detectedWindow));
        }

        SelectedSavedWindow = SelectedProfile.Windows.LastOrDefault();
        StatusMessage = $"Imported {DetectedWindows.Count} currently open Explorer window(s) into '{SelectedProfile.Name}'.";
        AppLogger.LogInfo($"Imported all detected Explorer windows into profile '{SelectedProfile.Name}'.");
        OnPropertyChanged(nameof(ProfileSummary));
        RefreshDiagnostics();
    }

    private void SaveProfiles()
    {
        _profileRepository.SaveProfiles(Profiles);
        StatusMessage = $"Saved {Profiles.Count} profile(s) to {_profileRepository.FilePath}";
        AppLogger.LogInfo("Save command completed.");
        RefreshDiagnostics();
    }

    private void LaunchProfile()
    {
        if (SelectedProfile is null)
        {
            return;
        }

        _ = LaunchProfileAsync(SelectedProfile);
    }

    public void LaunchSpecificProfile(ExplorerProfile profile)
    {
        SelectedProfile = profile;
        _ = LaunchProfileAsync(profile);
    }

    private void RefreshDiagnostics()
    {
        DiagnosticsText = AppLogger.ReadLatestLog();
        OnPropertyChanged(nameof(ProfileSummary));
        OnPropertyChanged(nameof(DetectionSummary));
        OnPropertyChanged(nameof(ShortcutCaptureStatus));
        OnPropertyChanged(nameof(SelectedProfileIconPath));
    }

    public void RefreshIcons()
    {
        AvailableIcons.Clear();

        foreach (var icon in _iconCatalogService.GetIcons())
        {
            AvailableIcons.Add(icon);
        }

        SelectedIconAsset = AvailableIcons.FirstOrDefault(icon => icon.FileName == SelectedProfile?.IconFileName);
        StatusMessage = $"Loaded {AvailableIcons.Count} icon asset(s) from {IconsFolderPath}.";
        OnPropertyChanged(nameof(IconsFolderPath));
    }

    private void BeginCaptureGlobalShortcut()
    {
        _isCapturingGlobalShortcut = true;
        _isCapturingExplorerShortcut = false;
        _isCapturingGlobalAddShortcut = false;
        _isCapturingExplorerAddShortcut = false;
        NotifyShortcutStateChanged();
    }

    private void BeginCaptureExplorerShortcut()
    {
        _isCapturingGlobalShortcut = false;
        _isCapturingExplorerShortcut = true;
        _isCapturingGlobalAddShortcut = false;
        _isCapturingExplorerAddShortcut = false;
        NotifyShortcutStateChanged();
    }

    private void BeginCaptureGlobalAddShortcut()
    {
        _isCapturingGlobalShortcut = false;
        _isCapturingExplorerShortcut = false;
        _isCapturingGlobalAddShortcut = true;
        _isCapturingExplorerAddShortcut = false;
        NotifyShortcutStateChanged();
    }

    private void BeginCaptureExplorerAddShortcut()
    {
        _isCapturingGlobalShortcut = false;
        _isCapturingExplorerShortcut = false;
        _isCapturingGlobalAddShortcut = false;
        _isCapturingExplorerAddShortcut = true;
        NotifyShortcutStateChanged();
    }

    private void ClearGlobalShortcut()
    {
        Settings.GlobalLaunchProfileShortcut = string.Empty;
        SaveSettings();
        StatusMessage = "Cleared the global launch shortcut.";
        NotifyShortcutStateChanged();
    }

    private void ClearExplorerShortcut()
    {
        Settings.ExplorerFocusedLaunchProfileShortcut = string.Empty;
        SaveSettings();
        StatusMessage = "Cleared the Explorer-focused launch shortcut.";
        NotifyShortcutStateChanged();
    }

    private void ClearGlobalAddShortcut()
    {
        Settings.GlobalAddProfileShortcut = string.Empty;
        SaveSettings();
        StatusMessage = "Cleared the global add shortcut.";
        NotifyShortcutStateChanged();
    }

    private void ClearExplorerAddShortcut()
    {
        Settings.ExplorerFocusedAddProfileShortcut = string.Empty;
        SaveSettings();
        StatusMessage = "Cleared the Explorer-focused add shortcut.";
        NotifyShortcutStateChanged();
    }

    public void SaveSettings()
    {
        _settingsRepository.Save(Settings);
    }

    public void SetSelectedProfileIcon(string? fileName)
    {
        if (SelectedProfile is null)
        {
            return;
        }

        SelectedProfile.IconFileName = fileName ?? string.Empty;
        SelectedIconAsset = AvailableIcons.FirstOrDefault(icon => icon.FileName == SelectedProfile.IconFileName);
        OnPropertyChanged(nameof(SelectedProfileIconPath));
        _profileRepository.SaveProfiles(Profiles);
        StatusMessage = $"Saved icon for '{SelectedProfile.Name}'.";
        AppLogger.LogInfo($"Saved icon selection for profile '{SelectedProfile.Name}'.");
        RefreshDiagnostics();
    }

    public void ApplyAddedWindows(ExplorerProfile targetProfile, IEnumerable<SavedExplorerWindow> windowsToAdd, bool isNewProfile)
    {
        var addedWindows = windowsToAdd.ToList();
        if (addedWindows.Count == 0)
        {
            return;
        }

        if (isNewProfile)
        {
            Profiles.Add(targetProfile);
        }

        foreach (var window in addedWindows)
        {
            targetProfile.Windows.Add(window);
        }

        SelectedProfile = targetProfile;
        SelectedSavedWindow = targetProfile.Windows.LastOrDefault();
        _profileRepository.SaveProfiles(Profiles);
        StatusMessage = isNewProfile
            ? $"Created '{targetProfile.Name}' and added {addedWindows.Count} Explorer window(s)."
            : $"Added {addedWindows.Count} Explorer window(s) to '{targetProfile.Name}'.";
        AppLogger.LogInfo(StatusMessage);
        RefreshDiagnostics();
    }

    private void NotifyShortcutStateChanged()
    {
        OnPropertyChanged(nameof(IsCapturingShortcut));
        OnPropertyChanged(nameof(ShortcutCaptureStatus));
    }

    private string ResolveIconPath(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return string.Empty;
        }

        var fullPath = Path.Combine(IconsFolderPath, fileName);
        return File.Exists(fullPath) ? fullPath : string.Empty;
    }

    private static void OpenLogFolder()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = $"\"{AppLogger.LogFolderPath}\"",
            UseShellExecute = true
        });
    }

    private void ShowDataFile()
    {
        System.Windows.MessageBox.Show(
            "Profiles file:\n" + _profileRepository.FilePath + "\n\nLog file:\n" + AppLogger.LogFilePath,
            "App files",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void RaiseCommandStates()
    {
        DuplicateProfileCommand?.RaiseCanExecuteChanged();
        RemoveProfileCommand?.RaiseCanExecuteChanged();
        LaunchProfileCommand?.RaiseCanExecuteChanged();
        AddSavedWindowCommand?.RaiseCanExecuteChanged();
        RemoveSavedWindowCommand?.RaiseCanExecuteChanged();
        AddTabCommand?.RaiseCanExecuteChanged();
        RemoveTabCommand?.RaiseCanExecuteChanged();
        ImportSelectedWindowCommand?.RaiseCanExecuteChanged();
        ImportAllDetectedWindowsCommand?.RaiseCanExecuteChanged();
    }

    private async Task LaunchProfileAsync(ExplorerProfile profile)
    {
        if (_isLaunchingProfile)
        {
            return;
        }

        _isLaunchingProfile = true;
        RaiseCommandStates();
        StatusMessage = $"Launching '{profile.Name}'...";
        RefreshDiagnostics();

        try
        {
            var result = await RunLaunchOnStaThreadAsync(profile);
            StatusMessage = result.Message;
        }
        catch (Exception ex)
        {
            AppLogger.LogError($"Launch failed for profile '{profile.Name}'.", ex);
            StatusMessage = $"Launch failed for '{profile.Name}'. Check the log for details.";
        }
        finally
        {
            _isLaunchingProfile = false;
            RaiseCommandStates();
            RefreshDiagnostics();
        }
    }

    private static SavedExplorerWindow CreateBlankSavedWindow()
    {
        var savedWindow = new SavedExplorerWindow
        {
            Title = "New Explorer window",
            RememberPlacement = true,
            Left = 120,
            Top = 120,
            Width = 1100,
            Height = 780
        };
        savedWindow.Tabs.Add(new FolderEntry());
        return savedWindow;
    }

    private static SavedExplorerWindow CloneWindow(SavedExplorerWindow source)
    {
        var clone = new SavedExplorerWindow
        {
            Title = source.Title,
            RememberPlacement = source.RememberPlacement,
            Left = source.Left,
            Top = source.Top,
            Width = source.Width,
            Height = source.Height
        };

        foreach (var tab in source.Tabs)
        {
            clone.Tabs.Add(new FolderEntry { Path = tab.Path });
        }

        return clone;
    }

    private static SavedExplorerWindow CreateSavedWindowFromDetection(DetectedExplorerWindow detection)
    {
        var savedWindow = new SavedExplorerWindow
        {
            Title = detection.WindowHeader,
            RememberPlacement = true,
            Left = detection.Left,
            Top = detection.Top,
            Width = detection.Width,
            Height = detection.Height
        };

        foreach (var tab in detection.Tabs)
        {
            if (!string.IsNullOrWhiteSpace(tab.Path))
            {
                savedWindow.Tabs.Add(new FolderEntry { Path = tab.Path });
            }
        }

        if (savedWindow.Tabs.Count == 0 && !string.IsNullOrWhiteSpace(detection.CurrentPath))
        {
            savedWindow.Tabs.Add(new FolderEntry { Path = detection.CurrentPath });
        }

        return savedWindow;
    }

    private Task<LaunchResult> RunLaunchOnStaThreadAsync(ExplorerProfile profile)
    {
        var completion = new TaskCompletionSource<LaunchResult>();

        var thread = new Thread(() =>
        {
            try
            {
                completion.SetResult(_explorerLauncher.LaunchProfile(profile));
            }
            catch (Exception ex)
            {
                completion.SetException(ex);
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();

        return completion.Task;
    }
}
