using DesktopBattery.Models;
using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.Tests;

public class DischargeTestTests
{
    [Fact]
    public void Start_requires_valid_telemetry() =>
        Assert.Equal(DischargeTestStart.NoTelemetry, new DischargeTest().Start(Readings.Invalid()));

    [Fact]
    public void Start_refuses_on_ac_power() =>
        Assert.Equal(DischargeTestStart.OnAcPower, new DischargeTest().Start(Readings.Valid(powerOnline: true)));

    [Fact]
    public void Second_start_reports_already_running()
    {
        var test = new DischargeTest();
        test.Start(Readings.Valid());

        Assert.Equal(DischargeTestStart.AlreadyRunning, test.Start(Readings.Valid()));
    }

    [Fact]
    public void Running_before_ten_minutes()
    {
        var test = new DischargeTest();
        test.Start(Readings.Valid(remaining: 40_000));

        var update = test.Update(Readings.Valid(seconds: 300, remaining: 39_000));

        Assert.Equal(DischargeTestStatus.Running, update.Status);
        Assert.Equal(TimeSpan.FromMinutes(5), update.Elapsed);
        Assert.True(test.IsRunning);
    }

    [Fact]
    public void Finishes_after_ten_minutes_with_drop_and_watts()
    {
        var test = new DischargeTest();
        test.Start(Readings.Valid(remaining: 40_000));

        var update = test.Update(Readings.Valid(seconds: 600, remaining: 38_000));

        Assert.Equal(DischargeTestStatus.Finished, update.Status);
        Assert.Equal(2_000, update.Result!.DropMwh);
        Assert.Equal(10.0, update.Result.Minutes);
        Assert.Equal(12.0, update.Result.AverageWatts!.Value, precision: 3);
        Assert.False(test.IsRunning);
    }

    [Fact]
    public void Charger_connected_cancels_test()
    {
        var test = new DischargeTest();
        test.Start(Readings.Valid());

        var update = test.Update(Readings.Valid(seconds: 60, powerOnline: true));

        Assert.Equal(DischargeTestStatus.CancelledOnAc, update.Status);
        Assert.Null(update.Result);
        Assert.False(test.IsRunning);
    }

    [Fact]
    public void Invalid_reading_keeps_test_running()
    {
        var test = new DischargeTest();
        test.Start(Readings.Valid());

        Assert.Equal(DischargeTestStatus.Running, test.Update(Readings.Invalid(seconds: 700)).Status);
        Assert.True(test.IsRunning);
    }

    [Fact]
    public void Result_text_matches_drop_direction()
    {
        Assert.Equal("Capacity decreased by 2,000 mWh over 10.0 minutes (about 12.0 W average).",
            DischargeTestText.Result(new DischargeTestResult(2_000, 10, 12)));
        Assert.Equal("Reported capacity increased by 150 mWh. Small telemetry changes can occur.",
            DischargeTestText.Result(new DischargeTestResult(-150, 10, null)));
        Assert.Equal("No reported capacity change. Run the test again under normal load.",
            DischargeTestText.Result(new DischargeTestResult(0, 10, null)));
    }

    [Fact]
    public void Progress_text_shows_minutes_and_seconds() =>
        Assert.Equal("Test running: 05:07 elapsed", DischargeTestText.Progress(new TimeSpan(0, 5, 7)));
}
