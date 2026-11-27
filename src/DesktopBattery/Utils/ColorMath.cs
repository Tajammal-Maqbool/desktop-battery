namespace DesktopBattery.Utils;

public static class ColorMath
{
    public static Color Lighten(Color color, float amount)
    {
        int Shift(int channel) => amount >= 0
            ? (int)Math.Round(channel + (255 - channel) * amount)
            : (int)Math.Round(channel * (1 + amount));

        return Color.FromArgb(color.A, Shift(color.R), Shift(color.G), Shift(color.B));
    }
}
