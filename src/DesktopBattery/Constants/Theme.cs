namespace DesktopBattery.Constants;

public static class Theme
{
    public const string FontFamily = "Segoe UI";
    public const string SymbolFontFamily = "Segoe Fluent Icons";
    public const string SymbolFontFallback = "Segoe MDL2 Assets";
    public const int ButtonCornerRadius = 4;
    public const int PanelCornerRadius = 8;
    public const int MinimumVisiblePixels = 40;

    public static readonly Color Background = Color.FromArgb(32, 32, 32);
    public static readonly Color Surface = Color.FromArgb(43, 43, 43);
    public static readonly Color SurfaceBorder = Color.FromArgb(58, 58, 58);
    public static readonly Color Separator = Color.FromArgb(52, 52, 52);
    public static readonly Color WindowBorder = Color.FromArgb(70, 70, 70);
    public static readonly Color Foreground = Color.White;
    public static readonly Color Muted = Color.FromArgb(160, 160, 160);
    public static readonly Color TabHover = Color.FromArgb(210, 210, 210);
    public static readonly Color ButtonBackground = Color.FromArgb(58, 58, 58);
    public static readonly Color PrimaryBackground = Color.FromArgb(37, 99, 235);
    public static readonly Color CloseHover = Color.FromArgb(196, 43, 28);

    public static readonly Color MenuBackground = Color.FromArgb(44, 44, 44);
    public static readonly Color MenuHover = Color.FromArgb(61, 61, 61);

    public static readonly Color Success = Color.FromArgb(74, 222, 128);
    public static readonly Color Warning = Color.FromArgb(251, 191, 36);
    public static readonly Color Error = Color.FromArgb(248, 113, 113);
}
