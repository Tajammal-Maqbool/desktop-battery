using System.Runtime.InteropServices;

namespace DesktopBattery.Native;

public static partial class Dwmapi
{
    public const int BorderColor = 34;
    public const int WindowCornerPreference = 33;
    public const int RoundCorners = 2;

    [LibraryImport("dwmapi.dll")]
    public static partial int DwmSetWindowAttribute(nint hwnd, int attribute, ref int value, int size);
}
