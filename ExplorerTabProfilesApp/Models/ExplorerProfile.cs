using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.IO;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class ExplorerProfile : ObservableObject
{
    private string _name = "New profile";
    private string _notes = "";
    private string _iconFileName = "";

    public ExplorerProfile()
    {
        Windows.CollectionChanged += OnWindowsChanged;
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public string IconFileName
    {
        get => _iconFileName;
        set
        {
            if (SetProperty(ref _iconFileName, value))
            {
                OnPropertyChanged(nameof(ResolvedIconPath));
            }
        }
    }

    public string ResolvedIconPath => string.IsNullOrWhiteSpace(IconFileName)
        ? string.Empty
        : Path.Combine(AppPaths.IconsFolder, IconFileName);

    public ObservableCollection<SavedExplorerWindow> Windows { get; } = [];

    public int WindowCount => Windows.Count;

    public int TabCount => Windows.Sum(window => window.TabCount);

    public string LaunchSummary => WindowCount == 0
        ? "Nothing saved yet"
        : $"Launches {WindowCount} Explorer window(s) with {TabCount} total saved tab(s)";

    public string QuickLaunchDetail
    {
        get
        {
            if (WindowCount == 0)
            {
                return "No saved windows yet";
            }

            var names = Windows
                .Select(window => window.Title)
                .Where(title => !string.IsNullOrWhiteSpace(title))
                .Take(2)
                .ToList();

            var suffix = WindowCount > 2 ? $" +{WindowCount - 2} more" : string.Empty;
            return $"{WindowCount} Explorer window(s) • {TabCount} saved tab(s) • {string.Join(", ", names)}{suffix}";
        }
    }

    private void OnWindowsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems is not null)
        {
            foreach (SavedExplorerWindow window in e.NewItems)
            {
                window.PropertyChanged += OnChildWindowChanged;
            }
        }

        if (e.OldItems is not null)
        {
            foreach (SavedExplorerWindow window in e.OldItems)
            {
                window.PropertyChanged -= OnChildWindowChanged;
            }
        }

        OnPropertyChanged(nameof(WindowCount));
        OnPropertyChanged(nameof(TabCount));
        OnPropertyChanged(nameof(LaunchSummary));
        OnPropertyChanged(nameof(QuickLaunchDetail));
    }

    private void OnChildWindowChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        OnPropertyChanged(nameof(TabCount));
        OnPropertyChanged(nameof(LaunchSummary));
        OnPropertyChanged(nameof(QuickLaunchDetail));
    }
}
