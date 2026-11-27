using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.UI;

public static class BatteryAppearance
{
    public static Color ColorFor(BatteryState state) => state switch
    {
        BatteryState.Detected => BatteryPalette.Detected,
        BatteryState.Charging => BatteryPalette.Charging,
        BatteryState.OnAc => BatteryPalette.OnAc,
        BatteryState.Discharging => BatteryPalette.Discharging,
        BatteryState.Critical => BatteryPalette.Critical,
        _ => BatteryPalette.Unavailable,
    };

    public static BatterySymbol SymbolFor(BatteryState state) => state switch
    {
        BatteryState.Detected => BatterySymbol.None,
        BatteryState.Charging => BatterySymbol.Bolt,
        BatteryState.OnAc => BatterySymbol.Plug,
        BatteryState.Discharging => BatterySymbol.DownArrow,
        BatteryState.Critical => BatterySymbol.Exclamation,
        _ => BatterySymbol.Question,
    };

    public static (BatteryState State, bool Pending) IconStateFor(BatteryStatusSnapshot snapshot) =>
        snapshot.State == BatteryState.TemporarilyUnavailable
            ? (snapshot.LastGoodState ?? BatteryState.Unavailable, true)
            : (snapshot.State, false);

    public static Color EventColor(BatteryEvent batteryEvent) => batteryEvent switch
    {
        BatteryEvent.CriticalLevel => BatteryPalette.Critical,
        BatteryEvent.ChargerConnected => BatteryPalette.Charging,
        BatteryEvent.ChargerDisconnected => BatteryPalette.Discharging,
        BatteryEvent.BatteryAvailable => BatteryPalette.Detected,
        _ => BatteryPalette.Unavailable,
    };
}
