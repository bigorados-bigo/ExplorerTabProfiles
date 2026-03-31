namespace ExplorerTabProfilesApp.Models;

public sealed class IconAsset
{
    public string FileName { get; init; } = string.Empty;

    public string FullPath { get; init; } = string.Empty;

    public string DisplayName => System.IO.Path.GetFileNameWithoutExtension(FileName);

    public string ExtensionLabel => System.IO.Path.GetExtension(FileName).TrimStart('.').ToUpperInvariant();
}
