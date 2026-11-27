using DesktopBattery.Models;

namespace DesktopBattery.Utils;

public static class BatteryReadingMapper
{
    public static BatteryReading Map(DateTimeOffset at, WmiQueryResults rows)
    {
        var remaining = WmiValue.Capacity(WmiValue.From(rows.Status, "RemainingCapacity"));
        var full = WmiValue.Capacity(WmiValue.From(rows.FullCharge, "FullChargedCapacity"));
        var estimated = WmiValue.Count(WmiValue.From(rows.Win32, "EstimatedChargeRemaining"));

        return new BatteryReading
        {
            Timestamp = at,
            DevicePresent = rows.Win32 is not null || rows.Static is not null,
            Name = WmiValue.Text(WmiValue.From(rows.Static, "DeviceName")) ?? WmiValue.Text(WmiValue.From(rows.Win32, "Name")),
            Manufacturer = WmiValue.Text(WmiValue.From(rows.Static, "ManufactureName")),
            SerialNumber = WmiValue.Text(WmiValue.From(rows.Static, "SerialNumber")),
            RemainingCapacityMwh = remaining,
            FullChargeCapacityMwh = full,
            DesignCapacityMwh = WmiValue.Capacity(WmiValue.From(rows.Static, "DesignedCapacity")),
            VoltageMv = WmiValue.Voltage(WmiValue.From(rows.Status, "Voltage")),
            Percent = BatteryPercent.Compute(remaining, full, estimated),
            PowerOnline = WmiValue.Flag(WmiValue.From(rows.Status, "PowerOnline")),
            Charging = WmiValue.Flag(WmiValue.From(rows.Status, "Charging")),
            Discharging = WmiValue.Flag(WmiValue.From(rows.Status, "Discharging")),
            Critical = WmiValue.Flag(WmiValue.From(rows.Status, "Critical")),
            CycleCount = WmiValue.Count(WmiValue.From(rows.Cycle, "CycleCount")),
            Win32StatusCode = WmiValue.Count(WmiValue.From(rows.Win32, "BatteryStatus")),
            Errors = rows.Errors,
        };
    }
}
