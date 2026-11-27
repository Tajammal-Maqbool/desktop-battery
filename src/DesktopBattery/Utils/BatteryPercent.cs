namespace DesktopBattery.Utils;

public static class BatteryPercent
{
    public static int? Compute(int? remainingMwh, int? fullChargeMwh, int? estimatedPercent)
    {
        if (remainingMwh is int remaining && fullChargeMwh is int full)
        {
            return Math.Clamp((int)Math.Round(remaining * 100.0 / full), 0, 100);
        }

        return estimatedPercent is >= 0 and <= 100 ? estimatedPercent : null;
    }
}
