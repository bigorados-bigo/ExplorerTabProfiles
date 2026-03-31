using System.IO;
using System.Windows.Media;
using ExplorerTabProfilesApp.Infrastructure;

namespace ExplorerTabProfilesApp.Models;

public sealed class FolderEntry : ObservableObject
{
    private string _path = string.Empty;

    public string Path
    {
        get => _path;
        set
        {
            if (SetProperty(ref _path, value))
            {
                OnPropertyChanged(nameof(Exists));
                OnPropertyChanged(nameof(ExistsLabel));
                OnPropertyChanged(nameof(ExistsBrush));
            }
        }
    }

    public bool Exists => Directory.Exists(Path);

    public string ExistsLabel => string.IsNullOrWhiteSpace(Path)
        ? "Empty"
        : Exists ? "Ready" : "Missing";

    public System.Windows.Media.Brush ExistsBrush => string.IsNullOrWhiteSpace(Path)
        ? System.Windows.Media.Brushes.DarkGoldenrod
        : Exists ? System.Windows.Media.Brushes.SeaGreen : System.Windows.Media.Brushes.IndianRed;
}
