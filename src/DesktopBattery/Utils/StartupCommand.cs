using DesktopBattery.Constants;

namespace DesktopBattery.Utils;

public static class StartupCommand
{
    public static string Build(string exePath) => $"\"{exePath}\" {LaunchArguments.Startup}";
}
