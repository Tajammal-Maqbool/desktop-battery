using System.Globalization;
using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Services;

public static class DiagnosticsAdvisor
{
    public static IReadOnlyList<Diagnosis> Advise(BatteryStatusSnapshot snapshot, double? healthPercent)
    {
        var findings = new List<Diagnosis> { ForState(snapshot) };

        if (snapshot.Unstable)
        {
            findings.Add(new Diagnosis(
                "Battery communication unstable",
                "Battery readings changed unexpectedly in the last 2 minutes.",
                "Save a report and watch the history. Restart the laptop if this continues."));
        }

        if (healthPercent is double health && health < MonitorSettings.DegradedHealthPercent)
        {
            findings.Add(new Diagnosis(
                "Possible battery degradation",
                string.Format(CultureInfo.InvariantCulture,
                    "Your reported full-charge capacity is significantly lower than its design capacity (health {0:0.#}%).", health),
                "Check again over several days. One reading is not enough to decide about the battery."));
        }

        return findings;
    }

    private static Diagnosis ForState(BatteryStatusSnapshot snapshot) => snapshot.State switch
    {
        BatteryState.Detected => new Diagnosis(
            "Normal",
            "Windows detects your battery and receives valid battery information.",
            "No action is needed."),
        BatteryState.Charging => new Diagnosis(
            "Battery charging",
            "Your battery is detected and AC power is connected. Charging is active.",
            "Monitor whether the percentage rises."),
        BatteryState.OnAc => new Diagnosis(
            "Charging stopped",
            "Your battery is detected and AC power is connected, but charging is inactive. This can be normal when the battery reaches its charging threshold.",
            "If the percentage stays low, check the charge threshold settings in Lenovo Vantage."),
        BatteryState.Discharging => new Diagnosis(
            "AC adapter disconnected",
            "Your laptop is running on battery power.",
            "To measure battery drain, run the 10-minute test below."),
        BatteryState.Critical => new Diagnosis(
            "Critical battery level",
            "Battery charge is at or below 5%.",
            "Connect the AC adapter now and save your work."),
        BatteryState.TemporarilyUnavailable => new Diagnosis(
            "Battery status temporarily unavailable",
            "The last battery reading failed. The app checks again every 5 seconds.",
            "Wait 15 seconds. A warning shows only if the problem continues."),
        _ when snapshot.Reason == UnavailableReason.DeviceNotReported => new Diagnosis(
            "Battery device not reported",
            "Windows does not currently report a battery device.",
            "Refresh once. If this continues, restart the laptop and check the battery in the BIOS or Lenovo diagnostics. This app cannot confirm the physical connection."),
        _ => new Diagnosis(
            "Battery communication issue",
            "Windows cannot currently retrieve valid battery information. This may be a temporary ACPI, firmware, or battery communication issue.",
            "Save a report, restart the laptop, and compare with Lenovo Vantage or the BIOS battery information."),
    };
}
