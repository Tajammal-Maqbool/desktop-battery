using DesktopBattery.Types;

namespace DesktopBattery.Models;

public sealed record BatteryStatusSnapshot(
    BatteryState State,
    BatteryState? LastGoodState,
    UnavailableReason Reason,
    bool Unstable,
    BatteryReading Reading)
{
    public bool IsValid => State is not (BatteryState.TemporarilyUnavailable or BatteryState.Unavailable);
}
