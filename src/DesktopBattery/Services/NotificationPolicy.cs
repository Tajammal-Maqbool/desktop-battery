using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Services;

public sealed class NotificationPolicy
{
    private readonly TimeProvider _clock;
    private readonly Dictionary<BatteryEvent, DateTimeOffset> _lastShown = new();
    private BatteryStatusSnapshot? _previous;
    private bool? _lastPowerOnline;

    public NotificationPolicy(TimeProvider clock)
    {
        _clock = clock;
    }

    public static bool IsCritical(BatteryEvent batteryEvent) =>
        batteryEvent is BatteryEvent.CriticalLevel or BatteryEvent.BatteryUnavailable;

    public IReadOnlyList<BatteryEvent> Evaluate(BatteryStatusSnapshot current, bool nonCriticalEnabled)
    {
        var detected = Detect(current).ToList();
        _previous = current;
        if (current.IsValid && current.Reading.PowerOnline is bool online)
        {
            _lastPowerOnline = online;
        }

        var now = _clock.GetUtcNow();
        var shown = new List<BatteryEvent>();
        foreach (var batteryEvent in detected)
        {
            if (!nonCriticalEnabled && !IsCritical(batteryEvent))
            {
                continue;
            }

            if (_lastShown.TryGetValue(batteryEvent, out var last) && now - last < MonitorSettings.NotificationCooldown)
            {
                continue;
            }

            _lastShown[batteryEvent] = now;
            shown.Add(batteryEvent);
        }

        return shown;
    }

    private IEnumerable<BatteryEvent> Detect(BatteryStatusSnapshot current)
    {
        var previousState = _previous?.State;

        if (current.State == BatteryState.Unavailable && previousState != BatteryState.Unavailable)
        {
            yield return BatteryEvent.BatteryUnavailable;
        }

        if (current.IsValid && previousState == BatteryState.Unavailable)
        {
            yield return BatteryEvent.BatteryAvailable;
        }

        if (current.State == BatteryState.Critical && previousState != BatteryState.Critical)
        {
            yield return BatteryEvent.CriticalLevel;
        }

        if (current.IsValid && current.Reading.PowerOnline is bool online && _lastPowerOnline is bool before && online != before)
        {
            yield return online ? BatteryEvent.ChargerConnected : BatteryEvent.ChargerDisconnected;
        }

        if (current.Unstable && _previous?.Unstable != true)
        {
            yield return BatteryEvent.CommunicationUnstable;
        }
    }
}
