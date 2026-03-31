using System.ComponentModel;
using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class CaptureSourceWindow : ObservableObject
{
    private bool _isSelected;
    private bool _rememberPosition = true;

    public CaptureSourceWindow(DetectedExplorerWindow source)
    {
        Source = source;

        foreach (var tab in Source.Tabs)
        {
            tab.PropertyChanged += OnTabPropertyChanged;
        }
    }

    public DetectedExplorerWindow Source { get; }

    public string Title => Source.Title;

    public string CurrentPath => Source.CurrentPath;

    public int Handle => Source.Handle;

    public string PlacementSummary => Source.PlacementSummary;

    public string WindowHeader => Source.WindowHeader;

    public string LiveTabSummary => Source.LiveTabSummary;

    public IReadOnlyList<DetectedExplorerTab> Tabs => Source.Tabs;

    public int SelectedTabCount => Source.Tabs.Count(tab => tab.IsSelected);

    public string SelectedTabSummary => SelectedTabCount == 0
        ? "No tabs selected in this Explorer window."
        : SelectedTabCount == 1
            ? "1 tab will be imported from this Explorer window."
            : $"{SelectedTabCount} tabs will be imported from this Explorer window.";

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (SetProperty(ref _isSelected, value))
            {
                foreach (var tab in Source.Tabs)
                {
                    tab.IsSelected = value;
                }

                OnPropertyChanged(nameof(SelectedTabCount));
                OnPropertyChanged(nameof(SelectedTabSummary));
            }
        }
    }

    public bool RememberPosition
    {
        get => _rememberPosition;
        set => SetProperty(ref _rememberPosition, value);
    }

    public SavedExplorerWindow ToSavedWindow()
    {
        var savedWindow = new SavedExplorerWindow
        {
            Title = WindowHeader,
            RememberPlacement = RememberPosition,
            Left = Source.Left,
            Top = Source.Top,
            Width = Source.Width,
            Height = Source.Height
        };

        foreach (var tab in Source.Tabs.Where(tab => tab.IsSelected))
        {
            if (!string.IsNullOrWhiteSpace(tab.Path))
            {
                savedWindow.Tabs.Add(new FolderEntry { Path = tab.Path });
            }
        }

        if (savedWindow.Tabs.Count == 0 && !string.IsNullOrWhiteSpace(CurrentPath))
        {
            savedWindow.Tabs.Add(new FolderEntry { Path = CurrentPath });
        }
        return savedWindow;
    }

    private void OnTabPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not nameof(DetectedExplorerTab.IsSelected))
        {
            return;
        }

        var hasSelectedTabs = Source.Tabs.Any(tab => tab.IsSelected);
        if (_isSelected != hasSelectedTabs)
        {
            _isSelected = hasSelectedTabs;
            OnPropertyChanged(nameof(IsSelected));
        }

        OnPropertyChanged(nameof(SelectedTabCount));
        OnPropertyChanged(nameof(SelectedTabSummary));
    }
}
