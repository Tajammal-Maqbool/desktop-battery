using DesktopBattery.Utils;

namespace DesktopBattery.Tests;

public class BatteryHealthTests
{
    [Fact]
    public void Computes_full_over_design() => Assert.Equal(83.3, BatteryHealth.Percent(50_000, 60_000));

    [Fact]
    public void Missing_value_gives_null()
    {
        Assert.Null(BatteryHealth.Percent(null, 60_000));
        Assert.Null(BatteryHealth.Percent(50_000, null));
    }

    [Fact]
    public void Implausible_health_gives_null() => Assert.Null(BatteryHealth.Percent(80_000, 60_000));
}
