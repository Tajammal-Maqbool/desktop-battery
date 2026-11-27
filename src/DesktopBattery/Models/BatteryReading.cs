namespace DesktopBattery.Models;

public sealed record BatteryReading
{
    public required DateTimeOffset Timestamp { get; init; }
    public bool DevicePresent { get; init; }
    public string? Name { get; init; }
    public string? Manufacturer { get; init; }
    public string? SerialNumber { get; init; }
    public int? RemainingCapacityMwh { get; init; }
    public int? FullChargeCapacityMwh { get; init; }
    public int? DesignCapacityMwh { get; init; }
    public int? VoltageMv { get; init; }
    public int? Percent { get; init; }
    public bool? PowerOnline { get; init; }
    public bool? Charging { get; init; }
    public bool? Discharging { get; init; }
    public bool? Critical { get; init; }
    public int? CycleCount { get; init; }
    public int? Win32StatusCode { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public bool HasValidTelemetry => DevicePresent && Percent.HasValue && RemainingCapacityMwh.HasValue;

    public static BatteryReading Failed(DateTimeOffset at, string error) => new()
    {
        Timestamp = at,
        Errors = new[] { error },
    };
}
