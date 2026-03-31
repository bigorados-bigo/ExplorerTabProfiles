using System;
using System.IO;

namespace ExplorerTabProfilesApp.Diagnostics;

public static class AppPaths
{
    private static readonly string BaseDataFolder = Path.Combine(AppContext.BaseDirectory, "app-data");
    private static readonly string LocalAppIconFile = Path.Combine(AppContext.BaseDirectory, "ExplorerTabProfiles.ico");
    private static readonly string DevelopmentAppIconFile = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "ExplorerTabProfiles.ico"));

    static AppPaths()
    {
        Directory.CreateDirectory(BaseDataFolder);
        Directory.CreateDirectory(LogFolder);
        Directory.CreateDirectory(IconsFolder);
    }

    public static string DataFolder => BaseDataFolder;

    public static string LogFolder => Path.Combine(BaseDataFolder, "logs");

    public static string LogFile => Path.Combine(LogFolder, "latest.log");

    public static string ProfilesFile => Path.Combine(BaseDataFolder, "profiles.json");

    public static string SettingsFile => Path.Combine(BaseDataFolder, "settings.json");

    public static string IconsFolder => Path.Combine(BaseDataFolder, "icons");

    public static string AppIconFile =>
        File.Exists(LocalAppIconFile)
            ? LocalAppIconFile
            : DevelopmentAppIconFile;
}
