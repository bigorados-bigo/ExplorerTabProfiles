using System.IO;
using System.Text.Json;
using ExplorerTabProfilesApp.Diagnostics;
using ExplorerTabProfilesApp.Models;

namespace ExplorerTabProfilesApp.Services;

public sealed class ProfileRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public ProfileRepository()
    {
        Directory.CreateDirectory(AppPaths.DataFolder);
        _filePath = AppPaths.ProfilesFile;
        AppLogger.LogInfo($"Profile repository initialized at '{_filePath}'.");
    }

    public string FilePath => _filePath;

    public List<ExplorerProfile> LoadProfiles()
    {
        AppLogger.LogInfo("Loading profiles from disk.");

        if (!File.Exists(_filePath))
        {
            AppLogger.LogInfo("Profile file did not exist. Creating default in-memory profiles.");
            return CreateDefaultProfiles();
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<List<ProfileData>>(json, JsonOptions);

            if (data is null || data.Count == 0)
            {
                AppLogger.LogInfo("Profile file was empty or invalid. Falling back to default profiles.");
                return CreateDefaultProfiles();
            }

            var profiles = data.Select(ToModel).ToList();
            AppLogger.LogInfo($"Loaded {profiles.Count} profile(s) from disk.");
            return profiles;
        }
        catch (Exception ex)
        {
            AppLogger.LogError("Failed to read profiles from disk. Falling back to defaults.", ex);
            return CreateDefaultProfiles();
        }
    }

    public void SaveProfiles(IEnumerable<ExplorerProfile> profiles)
    {
        var profileList = profiles.ToList();
        var data = profileList.Select(ToData).ToList();
        var json = JsonSerializer.Serialize(data, JsonOptions);
        File.WriteAllText(_filePath, json);
        AppLogger.LogInfo($"Saved {profileList.Count} profile(s) to disk.");
    }

    private static List<ExplorerProfile> CreateDefaultProfiles()
    {
        AppLogger.LogInfo("Creating default profiles.");

        return
        [
            new ExplorerProfile
            {
                Name = "Creative work",
                Notes = "A starter workspace that shows how saved Explorer windows can describe both tab paths and optional desktop position.",
                IconFileName = string.Empty,
                Windows =
                {
                    new SavedExplorerWindow
                    {
                        Title = "Creative work left monitor",
                        RememberPlacement = true,
                        Left = 120,
                        Top = 80,
                        Width = 1080,
                        Height = 820,
                        Tabs =
                        {
                            new FolderEntry { Path = @"E:\Dev" },
                            new FolderEntry { Path = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) }
                        }
                    },
                    new SavedExplorerWindow
                    {
                        Title = "Reference shelf",
                        RememberPlacement = false,
                        Tabs =
                        {
                            new FolderEntry { Path = GetDownloadsPath() }
                        }
                    }
                }
            }
        ];
    }

    private static ExplorerProfile ToModel(ProfileData data)
    {
        var profile = new ExplorerProfile
        {
            Name = string.IsNullOrWhiteSpace(data.Name) ? "Unnamed profile" : data.Name,
            Notes = data.Notes ?? string.Empty,
            IconFileName = data.IconFileName ?? string.Empty
        };

        foreach (var window in data.Windows)
        {
            profile.Windows.Add(ToWindowModel(window));
        }

        return profile;
    }

    private static SavedExplorerWindow ToWindowModel(WindowData data)
    {
        var window = new SavedExplorerWindow
        {
            Title = string.IsNullOrWhiteSpace(data.Title) ? "Explorer window" : data.Title,
            RememberPlacement = data.RememberPlacement,
            Left = data.Left,
            Top = data.Top,
            Width = data.Width <= 0 ? 1100 : data.Width,
            Height = data.Height <= 0 ? 780 : data.Height
        };

        foreach (var tab in data.Tabs.Where(path => !string.IsNullOrWhiteSpace(path)))
        {
            window.Tabs.Add(new FolderEntry { Path = tab });
        }

        return window;
    }

    private static ProfileData ToData(ExplorerProfile profile)
    {
        return new ProfileData
        {
            Name = profile.Name,
            Notes = profile.Notes,
            IconFileName = profile.IconFileName,
            Windows = profile.Windows.Select(ToWindowData).ToList()
        };
    }

    private static WindowData ToWindowData(SavedExplorerWindow window)
    {
        return new WindowData
        {
            Title = window.Title,
            RememberPlacement = window.RememberPlacement,
            Left = window.Left,
            Top = window.Top,
            Width = window.Width,
            Height = window.Height,
            Tabs = window.Tabs
                .Select(tab => tab.Path.Trim())
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .ToList()
        };
    }

    private static string GetDownloadsPath()
    {
        var userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return Path.Combine(userProfile, "Downloads");
    }

    private sealed class ProfileData
    {
        public string Name { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public string? IconFileName { get; set; }

        public List<WindowData> Windows { get; set; } = [];
    }

    private sealed class WindowData
    {
        public string Title { get; set; } = string.Empty;

        public bool RememberPlacement { get; set; } = true;

        public double Left { get; set; }

        public double Top { get; set; }

        public double Width { get; set; }

        public double Height { get; set; }

        public List<string> Tabs { get; set; } = [];
    }
}
