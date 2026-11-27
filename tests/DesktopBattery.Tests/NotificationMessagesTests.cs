using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;

namespace DesktopBattery.Tests;

public sealed class NotificationMessagesTests
{
    [Fact]
    public void Charger_connected_message_shows_percent()
    {
        var snapshot = Snapshots.For(BatteryState.Charging, reading: Readings.Valid(percent: 74, powerOnline: true, charging: true, discharging: false));

        Assert.Contains("74%", NotificationMessages.For(BatteryEvent.ChargerConnected, snapshot).Message);
    }

    [Fact]
    public void Charging_and_not_charging_texts_differ()
    {
        var charging = Snapshots.For(BatteryState.Charging, reading: Readings.Valid(percent: 100, powerOnline: true, charging: true, discharging: false));
        var held = Snapshots.For(BatteryState.OnAc, reading: Readings.Valid(percent: 100, powerOnline: true, charging: false, discharging: false));

        var chargingText = NotificationMessages.For(BatteryEvent.ChargerConnected, charging);
        var heldText = NotificationMessages.For(BatteryEvent.ChargerConnected, held);

        Assert.NotEqual(chargingText.Message, heldText.Message);
        Assert.Contains("not charging", heldText.Message);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Critical_message_shows_percent_and_matches_power_source(bool powerOnline)
    {
        var snapshot = Snapshots.For(BatteryState.Discharging, reading: Readings.Valid(percent: 4, powerOnline: powerOnline));

        var text = NotificationMessages.For(BatteryEvent.CriticalLevel, snapshot);

        Assert.Contains("4%", text.Message);
        Assert.Equal(powerOnline, text.Message.Contains("keep it plugged in"));
    }

    [Fact]
    public void Disconnected_and_available_messages_show_percent()
    {
        var snapshot = Snapshots.For(BatteryState.Discharging, reading: Readings.Valid(percent: 61));

        Assert.Contains("61%", NotificationMessages.For(BatteryEvent.ChargerDisconnected, snapshot).Message);
        Assert.Contains("61%", NotificationMessages.For(BatteryEvent.BatteryAvailable, snapshot).Message);
    }

    [Fact]
    public void Unavailable_message_depends_on_reason()
    {
        var missing = Snapshots.For(BatteryState.Unavailable, UnavailableReason.DeviceNotReported);
        var silent = Snapshots.For(BatteryState.Unavailable, UnavailableReason.TelemetryMissing);

        Assert.Equal("Battery not found", NotificationMessages.For(BatteryEvent.BatteryUnavailable, missing).Title);
        Assert.Equal("Battery not responding", NotificationMessages.For(BatteryEvent.BatteryUnavailable, silent).Title);
    }

    [Fact]
    public void No_message_suggests_replacement_or_physical_disconnection_and_all_fit_a_toast()
    {
        var snapshots = new[]
        {
            Snapshots.For(BatteryState.Discharging, reading: Readings.Valid(percent: 4, powerOnline: false)),
            Snapshots.For(BatteryState.Charging, reading: Readings.Valid(powerOnline: true, charging: true)),
            Snapshots.For(BatteryState.Unavailable, UnavailableReason.DeviceNotReported),
            Snapshots.For(BatteryState.Unavailable, UnavailableReason.TelemetryMissing),
        };

        foreach (var batteryEvent in Enum.GetValues<BatteryEvent>())
        {
            foreach (var snapshot in snapshots)
            {
                var text = NotificationMessages.For(batteryEvent, snapshot);
                var all = $"{text.Title} {text.Message}";
                Assert.DoesNotContain("replace", all, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain("physically", all, StringComparison.OrdinalIgnoreCase);
                Assert.True(text.Message.Length <= 120, text.Message);
            }
        }
    }
}
