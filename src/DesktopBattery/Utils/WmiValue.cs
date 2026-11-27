using DesktopBattery.Constants;

namespace DesktopBattery.Utils;

public static class WmiValue
{
    public static object? From(WmiRow? row, string key) =>
        row is not null && row.TryGetValue(key, out var value) ? value : null;

    public static int? Capacity(object? raw) => Positive(raw);

    public static int? Voltage(object? raw) => Positive(raw);

    public static int? Count(object? raw) =>
        ToLong(raw) is long value && value >= 0 && value != MonitorSettings.WmiSentinel && value <= int.MaxValue
            ? (int)value
            : null;

    public static bool? Flag(object? raw) => raw is bool value ? value : null;

    public static string? Text(object? raw) =>
        raw is string text && !string.IsNullOrWhiteSpace(text) ? text.Trim() : null;

    private static int? Positive(object? raw) =>
        ToLong(raw) is long value && value > 0 && value != MonitorSettings.WmiSentinel && value <= MonitorSettings.MaxPlausibleMeasurement
            ? (int)value
            : null;

    private static long? ToLong(object? raw) => raw switch
    {
        uint value => value,
        int value => value,
        ushort value => value,
        short value => value,
        byte value => value,
        long value => value,
        ulong value when value <= long.MaxValue => (long)value,
        _ => null,
    };
}
