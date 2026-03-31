using System.Windows;
using System.Windows.Media;
using ExplorerTabProfilesApp.Diagnostics;

namespace ExplorerTabProfilesApp.Services;

public sealed class ThemeService
{
    public void ApplyTheme(bool isDark)
    {
        var resources = System.Windows.Application.Current.Resources;

        if (isDark)
        {
            Set(resources, "WindowBackgroundBrush", "#FF11161D");
            Set(resources, "PanelBackgroundBrush", "#FF1A212B");
            Set(resources, "PanelSubtleBrush", "#FF24303D");
            Set(resources, "BorderBrushTheme", "#FF334050");
            Set(resources, "PrimaryBrush", "#FF6A98D6");
            Set(resources, "PrimaryAccentBrush", "#FF8FB7EC");
            Set(resources, "TextPrimaryBrush", "#FFF4F7FB");
            Set(resources, "TextSecondaryBrush", "#FFB6C2D0");
            Set(resources, "InputBackgroundBrush", "#FF18212B");
            Set(resources, "InputForegroundBrush", "#FFF4F7FB");
            Set(resources, "InputBorderBrush", "#FF415166");
            Set(resources, "ScrollTrackBrush", "#FF1B2430");
            Set(resources, "ScrollThumbBrush", "#FF5E7FA8");
            Set(resources, "SelectionBrushTheme", "#FF4F78AD");
            Set(resources, "SelectionTextBrushTheme", "#FFFFFFFF");
            Set(resources, "SuccessBrush", "#FF66C28A");
            Set(resources, "WarningBrush", "#FFE4B45E");
            Set(resources, "DangerBrush", "#FFE38181");
        }
        else
        {
            Set(resources, "WindowBackgroundBrush", "#FFF3EEE4");
            Set(resources, "PanelBackgroundBrush", "#FFFFFFFF");
            Set(resources, "PanelSubtleBrush", "#FFF7F3EB");
            Set(resources, "BorderBrushTheme", "#FFE2D8C8");
            Set(resources, "PrimaryBrush", "#FF6F98CF");
            Set(resources, "PrimaryAccentBrush", "#FF8CB1E3");
            Set(resources, "TextPrimaryBrush", "#FF182433");
            Set(resources, "TextSecondaryBrush", "#FF617083");
            Set(resources, "InputBackgroundBrush", "#FFFFFFFF");
            Set(resources, "InputForegroundBrush", "#FF182433");
            Set(resources, "InputBorderBrush", "#FFD9CFBE");
            Set(resources, "ScrollTrackBrush", "#FFE9E0D2");
            Set(resources, "ScrollThumbBrush", "#FF9CB8DA");
            Set(resources, "SelectionBrushTheme", "#FF6F98CF");
            Set(resources, "SelectionTextBrushTheme", "#FFFFFFFF");
            Set(resources, "SuccessBrush", "#FF2E8B57");
            Set(resources, "WarningBrush", "#FFC17C00");
            Set(resources, "DangerBrush", "#FFB04A4A");
        }

        AppLogger.LogInfo(isDark ? "Dark theme enabled." : "Light theme enabled.");
    }

    private static void Set(ResourceDictionary resources, string key, string hex)
    {
        resources[key] = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex));
    }
}
