using DesktopBattery.Services;

namespace DesktopBattery.Tests;

public class WmiBatteryReaderTests
{
    [Fact]
    public void Read_never_throws_and_returns_timestamped_reading()
    {
        var before = DateTimeOffset.Now;

        var reading = new WmiBatteryReader().Read();

        Assert.True(reading.Timestamp >= before);
        Assert.True(reading.HasValidTelemetry || reading.Errors.Count > 0 || !reading.DevicePresent || reading.RemainingCapacityMwh is null);
    }
}
