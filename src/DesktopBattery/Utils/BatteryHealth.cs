using DesktopBattery.Constants;

namespace DesktopBattery.Utils;

public static class BatteryHealth
{
    public static double? Percent(int? fullChargeMwh, int? designMwh)
    {
        if (fullChargeMwh is not int full || designMwh is not int design)
        {
            return null;
        }

        var health = Math.Round(full * 100.0 / design, 1);
        return health <= MonitorSettings.MaxReliableHealthPercent ? health : null;
    }
}
