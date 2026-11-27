using DesktopBattery.Constants;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.Tests;

public class TextFormattingTests
{
    [Fact]
    public void Reading_format_handles_missing_values()
    {
        Assert.Equal("Unavailable", ReadingFormat.Mwh(null));
        Assert.Equal("48,000 mWh", ReadingFormat.Mwh(48_000));
        Assert.Equal("12,300 mV", ReadingFormat.Mv(12_300));
        Assert.Equal("Unknown", ReadingFormat.Flag(null));
        Assert.Equal("Battery health data unavailable.", ReadingFormat.Health(null));
        Assert.Equal("83.3%", ReadingFormat.Health(83.3));
    }

    [Fact]
    public void Charge_state_names()
    {
        Assert.Equal("Charging", ReadingFormat.ChargeState(Readings.Valid(charging: true, discharging: false)));
        Assert.Equal("Discharging", ReadingFormat.ChargeState(Readings.Valid()));
        Assert.Equal("Not charging", ReadingFormat.ChargeState(Readings.Valid(powerOnline: true, charging: false, discharging: false)));
        Assert.Equal("Unavailable", ReadingFormat.ChargeState(Readings.Invalid()));
    }

    [Fact]
    public void Connection_line_never_claims_physical_state()
    {
        Assert.Equal("Battery detected by Windows.", StatusText.ConnectionLine(Snapshots.For(BatteryState.Discharging)));
        Assert.Equal("Battery communication unavailable.", StatusText.ConnectionLine(Snapshots.For(BatteryState.Unavailable, UnavailableReason.TelemetryMissing)));
        Assert.Equal("Battery device not reported.", StatusText.ConnectionLine(Snapshots.For(BatteryState.Unavailable, UnavailableReason.DeviceNotReported)));
    }

    [Fact]
    public void Power_line_names_adapter_state()
    {
        Assert.Equal("AC adapter detected.", StatusText.PowerLine(Readings.Valid(powerOnline: true)));
        Assert.Equal("AC adapter disconnected.", StatusText.PowerLine(Readings.Valid(powerOnline: false)));
    }

    [Theory]
    [InlineData(BatteryState.OnAc, "Battery detected | 80% | AC connected")]
    [InlineData(BatteryState.Charging, "Battery charging | 80%")]
    [InlineData(BatteryState.Discharging, "Battery discharging | 80%")]
    [InlineData(BatteryState.Critical, "Battery critical | 80%")]
    public void Tooltip_for_valid_states(BatteryState state, string expected) =>
        Assert.Equal(expected, TooltipText.For(Snapshots.For(state)));

    [Fact]
    public void Tooltip_for_unavailable() =>
        Assert.Equal("Battery unavailable | Check battery communication",
            TooltipText.For(Snapshots.For(BatteryState.Unavailable, UnavailableReason.TelemetryMissing)));

    [Fact]
    public void Tooltip_never_exceeds_limit()
    {
        foreach (var state in Enum.GetValues<BatteryState>())
        {
            foreach (var reason in Enum.GetValues<UnavailableReason>())
            {
                Assert.True(TooltipText.For(Snapshots.For(state, reason, unstable: true)).Length <= MonitorSettings.TooltipMaxLength);
            }
        }
    }
}
