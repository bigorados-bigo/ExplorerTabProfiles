using System.Windows;

namespace ExplorerTabProfilesApp.Services;

public static class WindowStateService
{
    public static void Apply(Window window, double width, double height, double left, double top)
    {
        if (width > 0)
        {
            window.Width = width;
        }

        if (height > 0)
        {
            window.Height = height;
        }

        if (left > -99999)
        {
            window.Left = left;
        }

        if (top > -99999)
        {
            window.Top = top;
        }
    }

    public static void Capture(Window window, out double width, out double height, out double left, out double top)
    {
        var bounds = window.WindowState == WindowState.Normal ? new Rect(window.Left, window.Top, window.Width, window.Height) : window.RestoreBounds;
        width = bounds.Width;
        height = bounds.Height;
        left = bounds.Left;
        top = bounds.Top;
    }
}
