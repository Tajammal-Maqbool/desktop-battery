using DesktopBattery.Models;

namespace DesktopBattery.Tests.Fakes;

public static class Readings
{
    public static readonly DateTimeOffset Start = new(2026, 11, 27, 12, 0, 0, TimeSpan.Zero);

    public static BatteryReading Valid(
        int percent = 80,
        bool? powerOnline = false,
        bool? charging = false,
        bool? discharging = true,
        int seconds = 0,
        int remaining = 40_000) => new()
        {
            Timestamp = Start.AddSeconds(seconds),
            DevicePresent = true,
            Name = "5B10W13930",
            Manufacturer = "SMP",
            SerialNumber = "1234",
            Percent = percent,
            RemainingCapacityMwh = remaining,
            FullChargeCapacityMwh = 50_000,
            DesignCapacityMwh = 60_000,
            VoltageMv = 12_000,
            CycleCount = 150,
            PowerOnline = powerOnline,
            Charging = charging,
            Discharging = discharging,
        };

    public static BatteryReading Invalid(bool devicePresent = true, int seconds = 0) => new()
    {
        Timestamp = Start.AddSeconds(seconds),
        DevicePresent = devicePresent,
        Errors = new[] { "BatteryStatus: Not supported" },
    };
}
