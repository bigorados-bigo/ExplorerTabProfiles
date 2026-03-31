using System.Collections.ObjectModel;
using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class DetectedExplorerWindow : ObservableObject
{
    private bool _isSelected;

    public string Title { get; set; } = "Explorer window";

    public int WindowNumber { get; set; }

    public string CurrentPath { get; set; } = string.Empty;

    public double Left { get; set; }

    public double Top { get; set; }

    public double Width { get; set; }

    public double Height { get; set; }

    public int Handle { get; set; }

    public ObservableCollection<DetectedExplorerTab> Tabs { get; } = [];

    public string WindowHeader => $"Explorer Window #{WindowNumber}";

    public int TabCount => Tabs.Count;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public string LiveTabSummary
    {
        get
        {
            if (Tabs.Count == 0)
            {
                return "No tabs were detected in this Explorer window.";
            }

            var names = Tabs
                .Select(tab => string.IsNullOrWhiteSpace(tab.Title) ? tab.Path : tab.Title)
                .Take(3)
                .ToList();

            var suffix = Tabs.Count > 3 ? $" +{Tabs.Count - 3} more" : string.Empty;
            return Tabs.Count == 1
                ? $"Contains 1 detected tab: {names[0]}"
                : $"Contains {Tabs.Count} detected tabs: {string.Join(", ", names)}{suffix}";
        }
    }

    public string PlacementSummary => $"{Left:0}, {Top:0} • {Width:0} x {Height:0}";
}
