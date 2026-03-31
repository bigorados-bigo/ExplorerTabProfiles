using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using ExplorerTabProfilesApp.Diagnostics;

namespace ExplorerTabProfilesApp;

public partial class App : System.Windows.Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        AppLogger.LogInfo("Application startup requested.");
        RegisterExceptionHandlers();

        try
        {
            var mainWindow = new MainWindow();
            MainWindow = mainWindow;
            AppLogger.LogInfo("Main window created successfully.");
            mainWindow.Show();
            AppLogger.LogInfo("Main window shown successfully.");
        }
        catch (Exception ex)
        {
            AppLogger.LogError("Startup failed before the main window could appear.", ex);
            System.Windows.MessageBox.Show(
                "Explorer Tab Profiles failed to start.\n\nCheck the log file here:\n" + AppLogger.LogFilePath,
                "Startup failed",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    private void RegisterExceptionHandlers()
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
        AppLogger.LogInfo("Global exception handlers registered.");
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        AppLogger.LogError("Unhandled UI exception.", e.Exception);
        System.Windows.MessageBox.Show(
            "The app hit an unexpected error.\n\nCheck the log file here:\n" + AppLogger.LogFilePath,
            "Unexpected error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }

    private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            AppLogger.LogError("Unhandled non-UI exception.", ex);
        }
        else
        {
            AppLogger.LogInfo("Unhandled non-UI exception occurred, but it was not an Exception instance.");
        }
    }

    private void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        AppLogger.LogError("Unobserved task exception.", e.Exception);
        e.SetObserved();
    }
}
