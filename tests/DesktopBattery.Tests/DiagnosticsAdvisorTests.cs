using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;

namespace DesktopBattery.Tests;

public class DiagnosticsAdvisorTests
{
    [Fact]
    public void Detected_is_normal()
    {
        var result = DiagnosticsAdvisor.Advise(Snapshots.For(BatteryState.Detected), 90);

        var only = Assert.Single(result);
        Assert.Equal("Normal", only.Title);
        Assert.Equal("Windows detects your battery and receives valid battery information.", only.Message);
    }

    [Fact]
    public void OnAc_explains_charge_threshold()
    {
        var result = DiagnosticsAdvisor.Advise(Snapshots.For(BatteryState.OnAc), 90);

        Assert.Equal("Charging stopped", result[0].Title);
        Assert.Contains("charging threshold", result[0].Message);
    }

    [Fact]
    public void Telemetry_missing_is_communication_issue()
    {
        var result = DiagnosticsAdvisor.Advise(Snapshots.For(BatteryState.Unavailable, UnavailableReason.TelemetryMissing), null);

        Assert.Equal("Battery communication issue", result[0].Title);
    }

    [Fact]
    public void Device_not_reported_has_own_title()
    {
        var result = DiagnosticsAdvisor.Advise(Snapshots.For(BatteryState.Unavailable, UnavailableReason.DeviceNotReported), null);

        Assert.Equal("Battery device not reported", result[0].Title);
    }

    [Fact]
    public void Unstable_adds_a_finding()
    {
        var result = DiagnosticsAdvisor.Advise(Snapshots.For(BatteryState.Discharging, unstable: true), 90);

        Assert.Contains(result, d => d.Title == "Battery communication unstable");
    }

    [Theory]
    [InlineData(55.0, true)]
    [InlineData(80.0, false)]
    [InlineData(null, false)]
    public void Degradation_only_below_threshold(double? health, bool expected)
    {
        var result = DiagnosticsAdvisor.Advise(Snapshots.For(BatteryState.Discharging), health);

        Assert.Equal(expected, result.Any(d => d.Title == "Possible battery degradation"));
    }

    [Fact]
    public void No_text_claims_physical_disconnection_or_replacement()
    {
        var all = new List<string>();
        foreach (var state in Enum.GetValues<BatteryState>())
        {
            foreach (var reason in Enum.GetValues<UnavailableReason>())
            {
                foreach (var d in DiagnosticsAdvisor.Advise(Snapshots.For(state, reason, unstable: true), 40))
                {
                    all.Add(d.Title + " " + d.Message + " " + d.NextStep);
                }
            }
        }

        Assert.DoesNotContain(all, t => t.Contains("physically disconnected", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(all, t => t.Contains("battery is disconnected", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(all, t => t.Contains("replace the battery", StringComparison.OrdinalIgnoreCase));
    }
}
