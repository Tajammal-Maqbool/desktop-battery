using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Services;

public sealed class DischargeTest
{
    private BatteryReading? _start;

    public bool IsRunning => _start is not null;

    public DischargeTestStart Start(BatteryReading reading)
    {
        if (IsRunning)
        {
            return DischargeTestStart.AlreadyRunning;
        }

        if (!reading.HasValidTelemetry)
        {
            return DischargeTestStart.NoTelemetry;
        }

        if (reading.PowerOnline == true)
        {
            return DischargeTestStart.OnAcPower;
        }

        _start = reading;
        return DischargeTestStart.Started;
    }

    public DischargeTestUpdate Update(BatteryReading reading)
    {
        if (_start is null)
        {
            return new DischargeTestUpdate(DischargeTestStatus.Idle, TimeSpan.Zero, null);
        }

        var elapsed = reading.Timestamp - _start.Timestamp;
        if (!reading.HasValidTelemetry)
        {
            return new DischargeTestUpdate(DischargeTestStatus.Running, elapsed, null);
        }

        if (reading.PowerOnline == true)
        {
            _start = null;
            return new DischargeTestUpdate(DischargeTestStatus.CancelledOnAc, elapsed, null);
        }

        if (elapsed < MonitorSettings.DischargeTestDuration)
        {
            return new DischargeTestUpdate(DischargeTestStatus.Running, elapsed, null);
        }

        var drop = _start.RemainingCapacityMwh!.Value - reading.RemainingCapacityMwh!.Value;
        double? watts = drop > 0 ? drop / 1000.0 / elapsed.TotalHours : null;
        _start = null;
        return new DischargeTestUpdate(
            DischargeTestStatus.Finished,
            elapsed,
            new DischargeTestResult(drop, elapsed.TotalMinutes, watts));
    }
}
