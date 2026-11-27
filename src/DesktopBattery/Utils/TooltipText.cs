using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Utils;

public static class TooltipText
{
    public static string For(BatteryStatusSnapshot snapshot)
    {
        var percent = ReadingFormat.Percent(snapshot.Reading.Percent);
        var text = snapshot.State switch
        {
            BatteryState.Charging => $"Battery charging | {percent}",
            BatteryState.OnAc => $"Battery detected | {percent} | AC connected",
            BatteryState.Discharging => $"Battery discharging | {percent}",
            BatteryState.Critical => $"Battery critical | {percent}",
            BatteryState.Detected => $"Battery detected | {percent}",
            BatteryState.TemporarilyUnavailable => "Battery status temporarily unavailable",
            _ when snapshot.Reason == UnavailableReason.DeviceNotReported => "Battery device not reported",
            _ => "Battery unavailable | Check battery communication",
        };

        if (snapshot.Unstable && snapshot.IsValid)
        {
            text += " | Unstable";
        }

        return text.Length <= MonitorSettings.TooltipMaxLength ? text : text[..MonitorSettings.TooltipMaxLength];
    }
}
