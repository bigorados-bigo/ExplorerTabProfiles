using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ExplorerTabProfilesApp.Models;
using ExplorerTabProfilesApp.Services;

namespace ExplorerTabProfilesApp;

public partial class ProfileQuickLaunchWindow : Window
{
    private readonly AppSettings _settings;
    private readonly Action _persistSettings;

    public ProfileQuickLaunchWindow(IEnumerable<ExplorerProfile> profiles, AppSettings settings, Action persistSettings)
    {
        InitializeComponent();
        _settings = settings;
        _persistSettings = persistSettings;
        DataContext = profiles.ToList();
        ProfilesList.SelectedIndex = 0;
        WindowStateService.Apply(this, settings.QuickLaunchWidth, settings.QuickLaunchHeight, settings.QuickLaunchLeft, settings.QuickLaunchTop);
    }

    public ExplorerProfile? SelectedProfile => ProfilesList.SelectedItem as ExplorerProfile;

    private void Launch_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = SelectedProfile is not null;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);
        WindowStateService.Capture(this, out var width, out var height, out var left, out var top);
        _settings.QuickLaunchWidth = width;
        _settings.QuickLaunchHeight = height;
        _settings.QuickLaunchLeft = left;
        _settings.QuickLaunchTop = top;
        _persistSettings();
    }
}
