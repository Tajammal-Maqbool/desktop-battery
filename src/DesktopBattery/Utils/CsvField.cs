using System.Globalization;

namespace DesktopBattery.Utils;

public static class CsvField
{
    public static string Escape(string value) =>
        value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;

    public static string Number(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

    public static string Flag(bool? value) => value switch
    {
        true => "true",
        false => "false",
        null => string.Empty,
    };
}
