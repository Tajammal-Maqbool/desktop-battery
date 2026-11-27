using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Services;

public sealed class BatteryStateTracker
{
    private readonly Queue<DateTimeOffset> _validityFlips = new();
    private int _consecutiveFailures;
    private bool? _lastValid;
    private int? _lastPercent;
    private BatteryState? _lastGoodState;

    public BatteryStatusSnapshot Update(BatteryReading reading)
    {
        var valid = reading.HasValidTelemetry;
        RecordFlip(valid, reading.Timestamp);

        var jumped = valid
            && _lastPercent is int previous
            && reading.Percent is int current
            && Math.Abs(current - previous) >= MonitorSettings.UnstableJumpPoints;
        var unstable = jumped || _validityFlips.Count >= MonitorSettings.UnstableFlipCount;

        if (valid)
        {
            _consecutiveFailures = 0;
            _lastPercent = reading.Percent;
            var state = Classify(reading);
            _lastGoodState = state;
            return new BatteryStatusSnapshot(state, state, UnavailableReason.None, unstable, reading);
        }

        _consecutiveFailures++;
        var reason = reading.DevicePresent ? UnavailableReason.TelemetryMissing : UnavailableReason.DeviceNotReported;
        var faultState = _consecutiveFailures >= MonitorSettings.FailuresToConfirmFault
            ? BatteryState.Unavailable
            : BatteryState.TemporarilyUnavailable;
        return new BatteryStatusSnapshot(faultState, _lastGoodState, reason, unstable, reading);
    }

    public static BatteryState Classify(BatteryReading reading)
    {
        if (reading.Percent <= MonitorSettings.CriticalPercent && reading.Charging != true)
        {
            return BatteryState.Critical;
        }

        if (reading.Charging == true)
        {
            return BatteryState.Charging;
        }

        if (reading.PowerOnline == true)
        {
            return BatteryState.OnAc;
        }

        if (reading.Discharging == true || reading.PowerOnline == false)
        {
            return BatteryState.Discharging;
        }

        return BatteryState.Detected;
    }

    private void RecordFlip(bool valid, DateTimeOffset at)
    {
        if (_lastValid is bool last && last != valid)
        {
            _validityFlips.Enqueue(at);
        }

        _lastValid = valid;
        while (_validityFlips.Count > 0 && at - _validityFlips.Peek() > MonitorSettings.UnstableFlipWindow)
        {
            _validityFlips.Dequeue();
        }
    }
}
