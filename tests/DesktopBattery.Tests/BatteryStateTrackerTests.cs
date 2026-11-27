using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;

namespace DesktopBattery.Tests;

public class BatteryStateTrackerTests
{
    [Fact]
    public void Critical_when_low_and_not_charging() =>
        Assert.Equal(BatteryState.Critical, BatteryStateTracker.Classify(Readings.Valid(5, powerOnline: true, charging: false, discharging: false)));

    [Fact]
    public void Charging_wins_over_critical() =>
        Assert.Equal(BatteryState.Charging, BatteryStateTracker.Classify(Readings.Valid(3, powerOnline: true, charging: true, discharging: false)));

    [Fact]
    public void OnAc_when_power_online_and_not_charging() =>
        Assert.Equal(BatteryState.OnAc, BatteryStateTracker.Classify(Readings.Valid(100, powerOnline: true, charging: false, discharging: false)));

    [Fact]
    public void Discharging_when_on_battery() =>
        Assert.Equal(BatteryState.Discharging, BatteryStateTracker.Classify(Readings.Valid(60, powerOnline: false, charging: false, discharging: true)));

    [Fact]
    public void Detected_when_flags_unknown() =>
        Assert.Equal(BatteryState.Detected, BatteryStateTracker.Classify(Readings.Valid(60, powerOnline: null, charging: null, discharging: null)));

    [Fact]
    public void Single_failure_is_temporary_and_keeps_last_good_state()
    {
        var tracker = new BatteryStateTracker();
        tracker.Update(Readings.Valid());

        var snapshot = tracker.Update(Readings.Invalid(seconds: 5));

        Assert.Equal(BatteryState.TemporarilyUnavailable, snapshot.State);
        Assert.Equal(BatteryState.Discharging, snapshot.LastGoodState);
        Assert.False(snapshot.IsValid);
    }

    [Fact]
    public void Three_failures_confirm_telemetry_missing()
    {
        var tracker = new BatteryStateTracker();
        tracker.Update(Readings.Invalid(seconds: 0));
        tracker.Update(Readings.Invalid(seconds: 5));

        var snapshot = tracker.Update(Readings.Invalid(seconds: 10));

        Assert.Equal(BatteryState.Unavailable, snapshot.State);
        Assert.Equal(UnavailableReason.TelemetryMissing, snapshot.Reason);
    }

    [Fact]
    public void No_device_reports_device_not_reported()
    {
        var tracker = new BatteryStateTracker();
        var first = tracker.Update(Readings.Invalid(devicePresent: false, seconds: 0));
        tracker.Update(Readings.Invalid(devicePresent: false, seconds: 5));

        var snapshot = tracker.Update(Readings.Invalid(devicePresent: false, seconds: 10));

        Assert.Equal(BatteryState.TemporarilyUnavailable, first.State);
        Assert.Null(first.LastGoodState);
        Assert.Equal(BatteryState.Unavailable, snapshot.State);
        Assert.Equal(UnavailableReason.DeviceNotReported, snapshot.Reason);
    }

    [Fact]
    public void Valid_reading_resets_failure_count()
    {
        var tracker = new BatteryStateTracker();
        tracker.Update(Readings.Invalid(seconds: 0));
        tracker.Update(Readings.Invalid(seconds: 5));
        tracker.Update(Readings.Invalid(seconds: 10));
        Assert.Equal(BatteryState.Discharging, tracker.Update(Readings.Valid(seconds: 15)).State);

        var snapshot = tracker.Update(Readings.Invalid(seconds: 20));

        Assert.Equal(BatteryState.TemporarilyUnavailable, snapshot.State);
    }

    [Fact]
    public void Three_flips_within_two_minutes_mark_unstable()
    {
        var tracker = new BatteryStateTracker();
        tracker.Update(Readings.Valid(seconds: 0));
        tracker.Update(Readings.Invalid(seconds: 5));
        tracker.Update(Readings.Valid(seconds: 10));

        var snapshot = tracker.Update(Readings.Invalid(seconds: 15));

        Assert.True(snapshot.Unstable);
    }

    [Fact]
    public void Flips_older_than_window_do_not_count()
    {
        var tracker = new BatteryStateTracker();
        tracker.Update(Readings.Valid(seconds: 0));
        tracker.Update(Readings.Invalid(seconds: 200));
        tracker.Update(Readings.Valid(seconds: 400));

        var snapshot = tracker.Update(Readings.Invalid(seconds: 600));

        Assert.False(snapshot.Unstable);
    }

    [Fact]
    public void Large_percent_jump_marks_unstable()
    {
        var tracker = new BatteryStateTracker();
        tracker.Update(Readings.Valid(80, seconds: 0));

        var snapshot = tracker.Update(Readings.Valid(55, seconds: 5));

        Assert.True(snapshot.Unstable);
    }
}
