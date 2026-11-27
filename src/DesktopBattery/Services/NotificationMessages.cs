using DesktopBattery.Models;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.Services;

public static class NotificationMessages
{
    public static NotificationText For(BatteryEvent batteryEvent, BatteryStatusSnapshot snapshot) => batteryEvent switch
    {
        BatteryEvent.BatteryUnavailable => BatteryUnavailable(snapshot),
        BatteryEvent.BatteryAvailable => new NotificationText(
            "Battery back",
            $"Windows is reading the battery again.{ChargeSentence(snapshot)}"),
        BatteryEvent.CriticalLevel => Critical(snapshot),
        BatteryEvent.ChargerConnected => ChargerConnected(snapshot),
        BatteryEvent.ChargerDisconnected => new NotificationText(
            "Running on battery",
            $"Charger unplugged{AtPercent(snapshot)}. Battery is now powering your laptop."),
        BatteryEvent.CommunicationUnstable => new NotificationText(
            "Battery readings unstable",
            "Readings changed unexpectedly in the last few minutes. Open Diagnostics for details."),
        _ => throw new ArgumentOutOfRangeException(nameof(batteryEvent)),
    };

    private static NotificationText BatteryUnavailable(BatteryStatusSnapshot snapshot) =>
        snapshot.Reason == UnavailableReason.DeviceNotReported
            ? new NotificationText("Battery not found", "Windows is not reporting a battery. Open Diagnostics for next steps.")
            : new NotificationText("Battery not responding", "Windows sees the battery but cannot read its data. Open Diagnostics for next steps.");

    private static NotificationText Critical(BatteryStatusSnapshot snapshot)
    {
        var level = snapshot.Reading.Percent.HasValue ? $"Battery at {ReadingFormat.Percent(snapshot.Reading.Percent)}." : "Battery level is critical.";
        var advice = snapshot.Reading.PowerOnline == true
            ? "Charger is connected, keep it plugged in."
            : "Plug in the charger now and save your work.";
        return new NotificationText("Battery critically low", $"{level} {advice}");
    }

    private static NotificationText ChargerConnected(BatteryStatusSnapshot snapshot)
    {
        var percent = snapshot.Reading.Percent.HasValue ? ReadingFormat.Percent(snapshot.Reading.Percent) : null;
        if (snapshot.Reading.Charging == true)
        {
            var charging = percent is null ? "Charging." : $"Charging at {percent}.";
            return new NotificationText("Charger connected", $"{charging} You can unplug any time.");
        }

        var held = percent is null ? "Battery is not charging." : $"Battery at {percent} and not charging.";
        return new NotificationText("Charger connected", $"{held} This is normal when full or at a charge limit.");
    }

    private static string AtPercent(BatteryStatusSnapshot snapshot) =>
        snapshot.Reading.Percent.HasValue ? $" at {ReadingFormat.Percent(snapshot.Reading.Percent)}" : string.Empty;

    private static string ChargeSentence(BatteryStatusSnapshot snapshot) =>
        snapshot.Reading.Percent.HasValue ? $" Charge is {ReadingFormat.Percent(snapshot.Reading.Percent)}." : string.Empty;
}
