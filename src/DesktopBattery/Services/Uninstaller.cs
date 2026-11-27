using System.Security;
using DesktopBattery.Interfaces;

namespace DesktopBattery.Services;

public static class Uninstaller
{
    public static IReadOnlyList<string> Run(IStartupRegistration startup, string dataFolder)
    {
        var problems = new List<string>();

        try
        {
            startup.Disable();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException or IOException)
        {
            problems.Add($"Startup entry: {ex.Message}");
        }

        try
        {
            if (Directory.Exists(dataFolder))
            {
                Directory.Delete(dataFolder, recursive: true);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            problems.Add($"Settings folder: {ex.Message}");
        }

        return problems;
    }
}
