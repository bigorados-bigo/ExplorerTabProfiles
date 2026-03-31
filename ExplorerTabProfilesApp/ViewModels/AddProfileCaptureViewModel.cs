using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.IO;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Infrastructure;
using ExplorerTabProfilesApp.Models;

namespace ExplorerTabProfilesApp.ViewModels;

public sealed class AddProfileCaptureViewModel : ObservableObject
{
    private ExplorerProfile? _selectedExistingProfile;
    private bool _createNewProfile;
    private string _newProfileName = "New profile";
    private string _newProfileNotes = "Imported from currently open Explorer windows.";
    private string _selectedIconFileName = string.Empty;

    public AddProfileCaptureViewModel(IEnumerable<ExplorerProfile> existingProfiles)
    {
        ExistingProfiles = new ObservableCollection<ExplorerProfile>(existingProfiles);
        SourceWindows = new ObservableCollection<CaptureSourceWindow>();
        SourceWindows.CollectionChanged += OnSourceWindowsChanged;
        SelectedExistingProfile = ExistingProfiles.FirstOrDefault();
        SyncIconFromSelectedProfile();
    }

    public ObservableCollection<ExplorerProfile> ExistingProfiles { get; }

    public ObservableCollection<CaptureSourceWindow> SourceWindows { get; }

    public ExplorerProfile? SelectedExistingProfile
    {
        get => _selectedExistingProfile;
        set
        {
            if (SetProperty(ref _selectedExistingProfile, value))
            {
                if (!CreateNewProfile)
                {
                    SyncIconFromSelectedProfile();
                }

                NotifyTargetChanged();
            }
        }
    }

    public bool CreateNewProfile
    {
        get => _createNewProfile;
        set
        {
            if (SetProperty(ref _createNewProfile, value))
            {
                if (!value)
                {
                    SyncIconFromSelectedProfile();
                }

                OnPropertyChanged(nameof(IsExistingProfileMode));
                OnPropertyChanged(nameof(IsNewProfileMode));
                OnPropertyChanged(nameof(ConfirmButtonText));
                NotifyTargetChanged();
            }
        }
    }

    public bool IsExistingProfileMode => !CreateNewProfile;

    public bool IsNewProfileMode => CreateNewProfile;

    public string NewProfileName
    {
        get => _newProfileName;
        set
        {
            if (SetProperty(ref _newProfileName, value))
            {
                NotifyTargetChanged();
            }
        }
    }

    public string NewProfileNotes
    {
        get => _newProfileNotes;
        set => SetProperty(ref _newProfileNotes, value);
    }

    public string SelectedIconFileName
    {
        get => _selectedIconFileName;
        set
        {
            if (SetProperty(ref _selectedIconFileName, value))
            {
                OnPropertyChanged(nameof(SelectedIconPath));
            }
        }
    }

    public string SelectedIconPath => string.IsNullOrWhiteSpace(SelectedIconFileName)
        ? string.Empty
        : Path.Combine(AppPaths.IconsFolder, SelectedIconFileName);

    public string SelectionSummary
    {
        get
        {
            var selectedWindowCount = SourceWindows.Count(window => window.SelectedTabCount > 0);
            var selectedTabCount = SourceWindows.Sum(window => window.SelectedTabCount);
            return selectedWindowCount == 0
                ? "No Explorer windows selected yet."
                : $"{selectedWindowCount} Explorer window(s) and {selectedTabCount} selected tab(s) will be added.";
        }
    }

    public string TargetSummary => CreateNewProfile
        ? "Create a new profile and fill it with the selected Explorer windows and their tab paths."
        : SelectedExistingProfile is null
            ? "Choose an existing profile to extend."
            : $"Add the selected Explorer windows and their tab paths into '{SelectedExistingProfile.Name}'.";

    public bool CanConfirm => SourceWindows.Any(window => window.SelectedTabCount > 0)
        && (CreateNewProfile
            ? !string.IsNullOrWhiteSpace(NewProfileName)
            : SelectedExistingProfile is not null);

    public string ConfirmButtonText => CreateNewProfile ? "Create and add" : "Add to profile";

    public void LoadWindows(IEnumerable<DetectedExplorerWindow> windows, int? preferredHandle = null, bool focusSingleSelection = false)
    {
        ClearSourceWindows();

        var items = windows.Select(window => new CaptureSourceWindow(window)).ToList();
        foreach (var item in items)
        {
            item.PropertyChanged += OnSourceWindowPropertyChanged;
            SourceWindows.Add(item);
        }

        if (preferredHandle.HasValue)
        {
            ClearWindowSelection();
            SelectFocusedWindow(preferredHandle.Value);
        }
        else if (focusSingleSelection && SourceWindows.Count > 0)
        {
            SourceWindows[0].IsSelected = true;
        }

        OnPropertyChanged(nameof(SelectionSummary));
        OnPropertyChanged(nameof(CanConfirm));
    }

    public void SelectAllWindows()
    {
        foreach (var item in SourceWindows)
        {
            item.IsSelected = true;
        }
    }

    public void ClearWindowSelection()
    {
        foreach (var item in SourceWindows)
        {
            item.IsSelected = false;
        }
    }

    public void SelectFocusedWindow(int handle)
    {
        foreach (var item in SourceWindows)
        {
            item.IsSelected = item.Handle == handle;
        }
    }

    public IEnumerable<SavedExplorerWindow> BuildSavedWindows()
    {
        return SourceWindows
            .Where(window => window.SelectedTabCount > 0)
            .Select(window => window.ToSavedWindow())
            .ToList();
    }

    public ExplorerProfile BuildTargetProfile()
    {
        if (CreateNewProfile)
        {
            return new ExplorerProfile
            {
                Name = string.IsNullOrWhiteSpace(NewProfileName) ? "New profile" : NewProfileName.Trim(),
                Notes = NewProfileNotes?.Trim() ?? string.Empty,
                IconFileName = SelectedIconFileName ?? string.Empty
            };
        }

        var target = SelectedExistingProfile ?? throw new InvalidOperationException("No target profile selected.");
        target.IconFileName = SelectedIconFileName ?? string.Empty;
        return target;
    }

    private void OnSourceWindowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (CaptureSourceWindow item in e.OldItems)
            {
                item.PropertyChanged -= OnSourceWindowPropertyChanged;
            }
        }

        OnPropertyChanged(nameof(SelectionSummary));
        OnPropertyChanged(nameof(CanConfirm));
    }

    private void OnSourceWindowPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(CaptureSourceWindow.IsSelected) or nameof(CaptureSourceWindow.SelectedTabCount))
        {
            OnPropertyChanged(nameof(SelectionSummary));
            OnPropertyChanged(nameof(CanConfirm));
        }
    }

    private void ClearSourceWindows()
    {
        foreach (var item in SourceWindows)
        {
            item.PropertyChanged -= OnSourceWindowPropertyChanged;
        }

        SourceWindows.Clear();
    }

    private void NotifyTargetChanged()
    {
        OnPropertyChanged(nameof(TargetSummary));
        OnPropertyChanged(nameof(CanConfirm));
    }

    private void SyncIconFromSelectedProfile()
    {
        SelectedIconFileName = SelectedExistingProfile?.IconFileName ?? string.Empty;
    }
}
