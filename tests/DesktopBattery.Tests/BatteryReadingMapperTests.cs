using DesktopBattery.Models;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Utils;

namespace DesktopBattery.Tests;

public class BatteryReadingMapperTests
{
    private static readonly DateTimeOffset At = Readings.Start;

    [Fact]
    public void Full_reading_maps_all_fields()
    {
        var results = new WmiQueryResults(
            WmiRows.Row(("RemainingCapacity", 40_000u), ("Voltage", 12_300u), ("PowerOnline", true),
                ("Charging", true), ("Discharging", false), ("Critical", false)),
            WmiRows.Row(("FullChargedCapacity", 50_000u)),
            WmiRows.Row(("DesignedCapacity", 60_000u), ("DeviceName", "5B10W13930"),
                ("ManufactureName", "SMP"), ("SerialNumber", "1234")),
            WmiRows.Row(("CycleCount", 150u)),
            WmiRows.Row(("Name", "Win32 name"), ("EstimatedChargeRemaining", (ushort)79), ("BatteryStatus", (ushort)6)),
            Array.Empty<string>());

        var reading = BatteryReadingMapper.Map(At, results);

        Assert.True(reading.DevicePresent);
        Assert.True(reading.HasValidTelemetry);
        Assert.Equal("5B10W13930", reading.Name);
        Assert.Equal("SMP", reading.Manufacturer);
        Assert.Equal("1234", reading.SerialNumber);
        Assert.Equal(40_000, reading.RemainingCapacityMwh);
        Assert.Equal(50_000, reading.FullChargeCapacityMwh);
        Assert.Equal(60_000, reading.DesignCapacityMwh);
        Assert.Equal(12_300, reading.VoltageMv);
        Assert.Equal(80, reading.Percent);
        Assert.Equal(150, reading.CycleCount);
        Assert.Equal(6, reading.Win32StatusCode);
        Assert.True(reading.PowerOnline);
        Assert.True(reading.Charging);
        Assert.False(reading.Discharging);
    }

    [Fact]
    public void Sentinel_capacities_fall_back_to_win32_percent()
    {
        var results = new WmiQueryResults(
            WmiRows.Row(("RemainingCapacity", 0xFFFFFFFFu), ("PowerOnline", true)),
            WmiRows.Row(("FullChargedCapacity", 0xFFFFFFFFu)),
            null,
            null,
            WmiRows.Row(("Name", "Internal battery"), ("EstimatedChargeRemaining", (ushort)64)),
            Array.Empty<string>());

        var reading = BatteryReadingMapper.Map(At, results);

        Assert.True(reading.DevicePresent);
        Assert.Equal(64, reading.Percent);
        Assert.Null(reading.RemainingCapacityMwh);
        Assert.False(reading.HasValidTelemetry);
        Assert.Equal("Internal battery", reading.Name);
    }

    [Fact]
    public void Remaining_above_full_clamps_to_100()
    {
        var results = new WmiQueryResults(
            WmiRows.Row(("RemainingCapacity", 51_000u)),
            WmiRows.Row(("FullChargedCapacity", 50_000u)),
            WmiRows.Row(("DesignedCapacity", 60_000u)),
            null, null, Array.Empty<string>());

        Assert.Equal(100, BatteryReadingMapper.Map(At, results).Percent);
    }

    [Fact]
    public void No_rows_means_no_device_and_errors_are_kept()
    {
        var results = new WmiQueryResults(null, null, null, null, null, new[] { "BatteryStatus: Not supported" });

        var reading = BatteryReadingMapper.Map(At, results);

        Assert.False(reading.DevicePresent);
        Assert.False(reading.HasValidTelemetry);
        Assert.Equal(new[] { "BatteryStatus: Not supported" }, reading.Errors);
    }

    [Fact]
    public void Failed_reading_has_error_and_no_telemetry()
    {
        var reading = BatteryReading.Failed(At, "boom");

        Assert.False(reading.HasValidTelemetry);
        Assert.Equal(new[] { "boom" }, reading.Errors);
    }
}
