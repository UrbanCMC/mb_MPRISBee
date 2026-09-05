using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace MusicBeePlugin.IO;

public static class WinePath
{
    private static Logger logger;

    public static void Init(Logger logger)
    {
        WinePath.logger = logger;
    }

    public static string GetUnixFileUrl(string windowsPath)
    {
        try
        {
            var unixPath = CallWinePath(windowsPath, true);

            return $"file://{unixPath}";
        }
        catch (Exception ex)
        {
            logger.Error("Failed to convert windows path to unix.", ex);
            return "";
        }
    }

    public static string GetWindowsPath(string unixPath)
    {
        if (unixPath.StartsWith("file://"))
        {
            unixPath = unixPath.Substring(7);
        }

        try
        {
            return CallWinePath(unixPath, false);
        }
        catch (Exception ex)
        {
            logger.Error("Failed to convert unix path to windows.", ex);
            return "";
        }
    }

    private static string CallWinePath(string input, bool toUnixPath)
    {
        // Ensure paths are properly quoted
        if (!input.StartsWith("\"") && !input.EndsWith("\""))
        {
            input = $"\"{input}\"";
        }

        string[] args = [toUnixPath ? "-u" : "-w", input];
        var startInfo = new ProcessStartInfo("winepath", string.Join(" ", args))
        {
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };

        try
        {
            using var process = Process.Start(startInfo);
            process!.WaitForExit();

            using var reader = new StreamReader(process.StandardOutput.BaseStream, Encoding.UTF8);
            return reader.ReadToEnd().TrimEnd('\r', '\n');
        }
        catch (Exception ex)
        {
            logger.Error("Failed to run winepath.", ex);
            return input;
        }
    }
}