using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Models;
using System.IO;

namespace ExplorerTabProfilesApp.Services;

public sealed class IconCatalogService
{
    private static readonly HashSet<string> SupportedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".png", ".ico", ".gif", ".svg", ".jpg", ".jpeg", ".bmp"
    };

    public string IconsFolder => AppPaths.IconsFolder;

    public List<IconAsset> GetIcons()
    {
        Directory.CreateDirectory(IconsFolder);

        var icons = Directory.EnumerateFiles(IconsFolder)
            .Where(path => SupportedExtensions.Contains(Path.GetExtension(path)))
            .Select(path => new IconAsset
            {
                FileName = Path.GetFileName(path),
                FullPath = path
            })
            .OrderBy(icon => icon.FileName)
            .ToList();

        AppLogger.LogInfo($"Discovered {icons.Count} icon asset(s) in '{IconsFolder}'.");
        return icons;
    }
}
