using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Tests.Fakes;

public static class Snapshots
{
    public static BatteryStatusSnapshot For(
        BatteryState state,
        UnavailableReason reason = UnavailableReason.None,
        bool unstable = false,
        BatteryReading? reading = null)
    {
        var valid = state is not (BatteryState.TemporarilyUnavailable or BatteryState.Unavailable);
        return new BatteryStatusSnapshot(
            state,
            valid ? state : null,
            reason,
            unstable,
            reading ?? (valid ? Readings.Valid() : Readings.Invalid(reason != UnavailableReason.DeviceNotReported)));
    }
}
