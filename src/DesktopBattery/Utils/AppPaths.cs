using DesktopBattery.Constants;

namespace DesktopBattery.Utils;

public static class AppPaths
{
    public static string DataFolder => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        AppIdentity.DataFolderName);
}
