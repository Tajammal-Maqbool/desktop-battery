using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Utils;

public static class StatusText
{
    public static string ConnectionLine(BatteryStatusSnapshot snapshot) => snapshot.State switch
    {
        BatteryState.TemporarilyUnavailable => "Battery status temporarily unavailable.",
        BatteryState.Unavailable when snapshot.Reason == UnavailableReason.DeviceNotReported => "Battery device not reported.",
        BatteryState.Unavailable => "Battery communication unavailable.",
        _ => "Battery detected by Windows.",
    };

    public static string PowerLine(BatteryReading reading) => reading.PowerOnline switch
    {
        true => "AC adapter detected.",
        false => "AC adapter disconnected.",
        null => "AC adapter status unknown.",
    };
}
