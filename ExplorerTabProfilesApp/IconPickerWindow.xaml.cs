using Microsoft.Win32;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using ExplorerTabProfilesApp.Models;
using ExplorerTabProfilesApp.Services;

namespace ExplorerTabProfilesApp;

public partial class IconPickerWindow : Window
{
    private readonly IconCatalogService _iconCatalogService;

    public IconPickerWindow(IconCatalogService iconCatalogService, string? selectedFileName)
    {
        InitializeComponent();
        _iconCatalogService = iconCatalogService;
        Icons = new ObservableCollection<IconAsset>();
        IconsList.ItemsSource = Icons;
        ReloadIcons(selectedFileName);
    }

    public ObservableCollection<IconAsset> Icons { get; }

    public string? SelectedFileName { get; private set; }

    private void ReloadIcons(string? selectedFileName = null)
    {
        Icons.Clear();
        foreach (var icon in _iconCatalogService.GetIcons())
        {
            Icons.Add(icon);
        }

        if (!string.IsNullOrWhiteSpace(selectedFileName))
        {
            IconsList.SelectedItem = Icons.FirstOrDefault(icon => icon.FileName == selectedFileName);
        }
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "Choose an icon image",
            Filter = "Image files|*.png;*.ico;*.gif;*.svg;*.jpg;*.jpeg;*.bmp"
        };

        if (dialog.ShowDialog(this) == true)
        {
            ImportFiles([dialog.FileName]);
        }
    }

    private void Use_Click(object sender, RoutedEventArgs e)
    {
        SelectedFileName = (IconsList.SelectedItem as IconAsset)?.FileName;
        DialogResult = true;
    }

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        SelectedFileName = string.Empty;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void Window_DragOver(object sender, System.Windows.DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None;
        e.Handled = true;
    }

    private void Window_Drop(object sender, System.Windows.DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(System.Windows.DataFormats.FileDrop))
        {
            return;
        }

        var paths = (string[])e.Data.GetData(System.Windows.DataFormats.FileDrop);
        ImportFiles(paths);
    }

    private void ImportFiles(IEnumerable<string> paths)
    {
        string? lastImported = null;

        foreach (var path in paths.Where(File.Exists))
        {
            var destinationName = GetUniqueFileName(Path.GetFileName(path));
            var destinationPath = Path.Combine(_iconCatalogService.IconsFolder, destinationName);
            File.Copy(path, destinationPath, overwrite: false);
            lastImported = destinationName;
        }

        ReloadIcons(lastImported);
    }

    private string GetUniqueFileName(string fileName)
    {
        var baseName = Path.GetFileNameWithoutExtension(fileName);
        var extension = Path.GetExtension(fileName);
        var candidate = fileName;
        var counter = 1;

        while (File.Exists(Path.Combine(_iconCatalogService.IconsFolder, candidate)))
        {
            candidate = $"{baseName}-{counter}{extension}";
            counter++;
        }

        return candidate;
    }
}
