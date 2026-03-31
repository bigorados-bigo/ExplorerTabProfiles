using System;
using System.IO;
using System.Text;

namespace ExplorerTabProfilesApp.Diagnostics;

public static class AppLogger
{
    private static readonly object SyncRoot = new();

    static AppLogger()
    {
        Directory.CreateDirectory(AppPaths.LogFolder);
        File.AppendAllText(AppPaths.LogFile, $"\n===== Session {DateTime.Now:yyyy-MM-dd HH:mm:ss} =====\n", Encoding.UTF8);
    }

    public static string LogFilePath => AppPaths.LogFile;

    public static string LogFolderPath => AppPaths.LogFolder;

    public static void LogInfo(string message)
    {
        Write("INFO", message, null);
    }

    public static void LogError(string message, Exception? exception)
    {
        Write("ERROR", message, exception);
    }

    public static string ReadLatestLog()
    {
        try
        {
            return File.Exists(AppPaths.LogFile)
                ? File.ReadAllText(AppPaths.LogFile)
                : "No log file has been created yet.";
        }
        catch (Exception ex)
        {
            return "Could not read the log file.\n\n" + ex;
        }
    }

    private static void Write(string level, string message, Exception? exception)
    {
        var builder = new StringBuilder()
            .Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"))
            .Append(" [")
            .Append(level)
            .Append("] ")
            .AppendLine(message);

        if (exception is not null)
        {
            builder.AppendLine(exception.ToString());
        }

        lock (SyncRoot)
        {
            File.AppendAllText(AppPaths.LogFile, builder.ToString(), Encoding.UTF8);
        }
    }
}
