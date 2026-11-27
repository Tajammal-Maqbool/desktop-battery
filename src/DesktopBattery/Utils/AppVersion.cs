using System.Reflection;

namespace DesktopBattery.Utils;

public static class AppVersion
{
    public static string Current =>
        Assembly.GetEntryAssembly()?.GetName().Version?.ToString(3) ?? "unknown";
}
