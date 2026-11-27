using System.Reflection;
using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public static class AppIcon
{
    private static readonly Lazy<Icon> CachedWindow = new(LoadAllSizes);

    public static Icon Window => CachedWindow.Value;

    private static Icon LoadAllSizes()
    {
        using var stream = OpenResource();
        return new Icon(stream);
    }

    private static Stream OpenResource() =>
        Assembly.GetExecutingAssembly().GetManifestResourceStream(AppIdentity.IconResourceName)!;
}
