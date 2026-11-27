using System.Globalization;
using DesktopBattery.Models;
using DesktopBattery.Types;

namespace DesktopBattery.Utils;

public static class DischargeTestText
{
    public const string Idle = "Unplug the charger, then start the test to measure battery drain over 10 minutes.";
    public const string CancelledOnAc = "Test stopped because the charger was connected.";

    public static string StartMessage(DischargeTestStart outcome) => outcome switch
    {
        DischargeTestStart.Started => "Test running. Keep the charger unplugged and use the laptop normally.",
        DischargeTestStart.NoTelemetry => "Windows does not currently provide valid battery telemetry. Refresh and check the status first.",
        DischargeTestStart.OnAcPower => "Unplug the charger first. The test measures battery discharge.",
        _ => "A test is already running.",
    };

    public static string Progress(TimeSpan elapsed) =>
        $"Test running: {elapsed.ToString(@"mm\:ss", CultureInfo.InvariantCulture)} elapsed";

    public static string Result(DischargeTestResult result)
    {
        if (result.DropMwh > 0)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "Capacity decreased by {0:N0} mWh over {1:N1} minutes (about {2:N1} W average).",
                result.DropMwh, result.Minutes, result.AverageWatts ?? 0);
        }

        if (result.DropMwh < 0)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "Reported capacity increased by {0:N0} mWh. Small telemetry changes can occur.",
                Math.Abs(result.DropMwh));
        }

        return "No reported capacity change. Run the test again under normal load.";
    }
}
