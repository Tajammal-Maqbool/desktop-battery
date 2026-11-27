namespace DesktopBattery.Constants;

public static class BatteryPalette
{
    public static readonly Color Detected = Color.FromArgb(240, 240, 240);
    public static readonly Color Unavailable = Color.FromArgb(250, 204, 21);
    public static readonly Color Charging = Color.FromArgb(34, 197, 94);
    public static readonly Color OnAc = Color.FromArgb(59, 130, 246);
    public static readonly Color Discharging = Color.FromArgb(249, 115, 22);
    public static readonly Color Critical = Color.FromArgb(239, 68, 68);
    public static readonly Color Halo = Color.FromArgb(230, 20, 20, 20);
    public const int FillAlpha = 110;
}
