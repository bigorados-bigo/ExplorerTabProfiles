using System.Collections.ObjectModel;
using System.Collections.Specialized;
using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class SavedExplorerWindow : ObservableObject
{
    private string _title = "Explorer window";
    private bool _rememberPlacement = true;
    private double _left;
    private double _top;
    private double _width = 1100;
    private double _height = 780;

    public SavedExplorerWindow()
    {
        Tabs.CollectionChanged += OnTabsChanged;
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public ObservableCollection<FolderEntry> Tabs { get; } = [];

    public bool RememberPlacement
    {
        get => _rememberPlacement;
        set
        {
            if (SetProperty(ref _rememberPlacement, value))
            {
                OnPropertyChanged(nameof(PlacementSummary));
            }
        }
    }

    public double Left
    {
        get => _left;
        set
        {
            if (SetProperty(ref _left, value))
            {
                OnPropertyChanged(nameof(PlacementSummary));
            }
        }
    }

    public double Top
    {
        get => _top;
        set
        {
            if (SetProperty(ref _top, value))
            {
                OnPropertyChanged(nameof(PlacementSummary));
            }
        }
    }

    public double Width
    {
        get => _width;
        set
        {
            if (SetProperty(ref _width, value))
            {
                OnPropertyChanged(nameof(PlacementSummary));
            }
        }
    }

    public double Height
    {
        get => _height;
        set
        {
            if (SetProperty(ref _height, value))
            {
                OnPropertyChanged(nameof(PlacementSummary));
            }
        }
    }

    public int TabCount => Tabs.Count;

    public string TabSummary => TabCount == 1
        ? "This Explorer window opens 1 saved tab."
        : $"This Explorer window opens {TabCount} saved tabs.";

    public string TabPreviewSummary
    {
        get
        {
            if (Tabs.Count == 0)
            {
                return "Tabs: none saved yet.";
            }

            var names = Tabs
                .Select(tab => string.IsNullOrWhiteSpace(tab.Path) ? "(empty)" : tab.Path)
                .Take(3)
                .ToList();

            var suffix = Tabs.Count > 3 ? $" +{Tabs.Count - 3} more" : string.Empty;
            return $"Tabs: {string.Join(" | ", names)}{suffix}";
        }
    }

    public string PlacementSummary => RememberPlacement
        ? $"Position {Left:0}, {Top:0} • {Width:0} x {Height:0}"
        : "Position not remembered";

    private void OnTabsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        OnPropertyChanged(nameof(TabCount));
        OnPropertyChanged(nameof(TabSummary));
        OnPropertyChanged(nameof(TabPreviewSummary));
    }
}
