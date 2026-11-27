using DesktopBattery.Types;

namespace DesktopBattery.Utils;

public static class BatteryStateText
{
    public static string Label(BatteryState state) => state switch
    {
        BatteryState.Detected => "Detected",
        BatteryState.Charging => "Charging",
        BatteryState.OnAc => "On AC power",
        BatteryState.Discharging => "Discharging",
        BatteryState.Critical => "Critical",
        BatteryState.TemporarilyUnavailable => "Checking",
        _ => "Unavailable",
    };
}
