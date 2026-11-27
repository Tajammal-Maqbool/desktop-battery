using DesktopBattery.Utils;
using DesktopBattery.Tests.Fakes;

namespace DesktopBattery.Tests;

public class WmiValueTests
{
    [Theory]
    [InlineData(0u)]
    [InlineData(0xFFFFFFFFu)]
    [InlineData(2_000_000u)]
    public void Capacity_rejects_invalid_values(uint raw) => Assert.Null(WmiValue.Capacity(raw));

    [Fact]
    public void Capacity_accepts_real_value() => Assert.Equal(48_000, WmiValue.Capacity(48_000u));

    [Fact]
    public void Capacity_rejects_negative_null_and_text()
    {
        Assert.Null(WmiValue.Capacity(-5));
        Assert.Null(WmiValue.Capacity(null));
        Assert.Null(WmiValue.Capacity("12"));
    }

    [Fact]
    public void Voltage_rejects_sentinel() => Assert.Null(WmiValue.Voltage(0xFFFFFFFFu));

    [Fact]
    public void Voltage_accepts_real_value() => Assert.Equal(12_450, WmiValue.Voltage(12_450u));

    [Fact]
    public void Count_accepts_zero_and_rejects_sentinel()
    {
        Assert.Equal(0, WmiValue.Count(0u));
        Assert.False(WmiValue.Count(0xFFFFFFFFu).HasValue);
    }

    [Fact]
    public void Flag_reads_bool_only()
    {
        Assert.True(WmiValue.Flag(true));
        Assert.Null(WmiValue.Flag(1));
    }

    [Fact]
    public void Text_trims_and_rejects_blank()
    {
        Assert.Equal("45N1", WmiValue.Text(" 45N1 "));
        Assert.Null(WmiValue.Text("   "));
    }

    [Fact]
    public void From_handles_missing_row_and_key()
    {
        Assert.Null(WmiValue.From(null, "Voltage"));
        Assert.Null(WmiValue.From(WmiRows.Row(("Other", 1)), "Voltage"));
        Assert.Equal(5u, WmiValue.From(WmiRows.Row(("Voltage", 5u)), "voltage"));
    }
}
