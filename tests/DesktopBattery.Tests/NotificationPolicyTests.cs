using DesktopBattery.Models;
using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;

namespace DesktopBattery.Tests;

public class NotificationPolicyTests
{
    private readonly ManualTimeProvider _clock = new();

    private static BatteryStatusSnapshot OnBattery() =>
        Snapshots.For(BatteryState.Discharging, reading: Readings.Valid(powerOnline: false));

    private static BatteryStatusSnapshot OnCharger() =>
        Snapshots.For(BatteryState.OnAc, reading: Readings.Valid(powerOnline: true, charging: false, discharging: false));

    [Fact]
    public void First_valid_snapshot_shows_nothing()
    {
        var policy = new NotificationPolicy(_clock);

        Assert.Empty(policy.Evaluate(OnBattery(), nonCriticalEnabled: true));
    }

    [Fact]
    public void Temporary_failure_shows_nothing()
    {
        var policy = new NotificationPolicy(_clock);
        policy.Evaluate(OnBattery(), true);

        Assert.Empty(policy.Evaluate(Snapshots.For(BatteryState.TemporarilyUnavailable, UnavailableReason.TelemetryMissing), true));
    }

    [Fact]
    public void Unavailable_notifies_once_then_available_again()
    {
        var policy = new NotificationPolicy(_clock);
        var unavailable = Snapshots.For(BatteryState.Unavailable, UnavailableReason.TelemetryMissing);
        policy.Evaluate(OnBattery(), true);

        Assert.Equal(new[] { BatteryEvent.BatteryUnavailable }, policy.Evaluate(unavailable, true));
        Assert.Empty(policy.Evaluate(unavailable, true));
        Assert.Equal(new[] { BatteryEvent.BatteryAvailable }, policy.Evaluate(OnBattery(), true));
    }

    [Fact]
    public void Critical_shows_even_when_noncritical_disabled()
    {
        var policy = new NotificationPolicy(_clock);
        policy.Evaluate(OnBattery(), false);

        var events = policy.Evaluate(Snapshots.For(BatteryState.Critical, reading: Readings.Valid(4)), false);

        Assert.Equal(new[] { BatteryEvent.CriticalLevel }, events);
    }

    [Fact]
    public void Charger_events_survive_a_temporary_gap()
    {
        var policy = new NotificationPolicy(_clock);
        policy.Evaluate(OnBattery(), true);
        policy.Evaluate(Snapshots.For(BatteryState.TemporarilyUnavailable, UnavailableReason.TelemetryMissing), true);

        Assert.Equal(new[] { BatteryEvent.ChargerConnected }, policy.Evaluate(OnCharger(), true));
        Assert.Equal(new[] { BatteryEvent.ChargerDisconnected }, policy.Evaluate(OnBattery(), true));
    }

    [Fact]
    public void Cooldown_blocks_repeat_for_five_minutes()
    {
        var policy = new NotificationPolicy(_clock);
        policy.Evaluate(OnBattery(), true);
        Assert.Single(policy.Evaluate(OnCharger(), true));
        policy.Evaluate(OnBattery(), true);

        _clock.Advance(TimeSpan.FromMinutes(1));
        Assert.Empty(policy.Evaluate(OnCharger(), true));

        policy.Evaluate(OnBattery(), true);
        _clock.Advance(TimeSpan.FromMinutes(5));
        Assert.Equal(new[] { BatteryEvent.ChargerConnected }, policy.Evaluate(OnCharger(), true));
    }

    [Fact]
    public void Noncritical_disabled_suppresses_charger_events()
    {
        var policy = new NotificationPolicy(_clock);
        policy.Evaluate(OnBattery(), false);

        Assert.Empty(policy.Evaluate(OnCharger(), false));
    }

    [Fact]
    public void Unstable_notifies_on_change_only()
    {
        var policy = new NotificationPolicy(_clock);
        policy.Evaluate(OnBattery(), true);
        var unstable = Snapshots.For(BatteryState.Discharging, unstable: true, reading: Readings.Valid(powerOnline: false));

        Assert.Equal(new[] { BatteryEvent.CommunicationUnstable }, policy.Evaluate(unstable, true));
        Assert.Empty(policy.Evaluate(unstable, true));
    }

    [Fact]
    public void Every_event_has_message()
    {
        foreach (var e in Enum.GetValues<BatteryEvent>())
        {
            var text = NotificationMessages.For(e, OnBattery());
            Assert.False(string.IsNullOrWhiteSpace(text.Title));
            Assert.False(string.IsNullOrWhiteSpace(text.Message));
        }
    }
}
