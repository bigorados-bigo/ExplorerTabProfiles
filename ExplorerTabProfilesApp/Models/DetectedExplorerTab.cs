using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class DetectedExplorerTab : ObservableObject
{
    private bool _isSelected = true;

    public string Title { get; set; } = "Tab";

    public string Path { get; set; } = string.Empty;

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    public string DisplayLabel => string.IsNullOrWhiteSpace(Title) || string.Equals(Title, Path, StringComparison.OrdinalIgnoreCase)
        ? Path
        : $"{Title} - {Path}";
}
