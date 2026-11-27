using System.Globalization;
using DesktopBattery.Models;

namespace DesktopBattery.Utils;

public static class ReadingFormat
{
    public const string Unavailable = "Unavailable";

    public static string Percent(int? value) => value is int percent ? $"{percent}%" : Unavailable;

    public static string Mwh(int? value) =>
        value is int mwh ? string.Format(CultureInfo.InvariantCulture, "{0:N0} mWh", mwh) : Unavailable;

    public static string Mv(int? value) =>
        value is int mv ? string.Format(CultureInfo.InvariantCulture, "{0:N0} mV", mv) : Unavailable;

    public static string Count(int? value) => value?.ToString(CultureInfo.InvariantCulture) ?? Unavailable;

    public static string Text(string? value) => value ?? Unavailable;

    public static string Flag(bool? value) => value switch
    {
        true => "Yes",
        false => "No",
        null => "Unknown",
    };

    public static string ChargeState(BatteryReading reading)
    {
        if (!reading.HasValidTelemetry)
        {
            return Unavailable;
        }

        if (reading.Charging == true)
        {
            return "Charging";
        }

        return reading.Discharging == true ? "Discharging" : "Not charging";
    }

    public static string Health(double? value) =>
        value is double health
            ? string.Format(CultureInfo.InvariantCulture, "{0:0.#}%", health)
            : "Battery health data unavailable.";
}
