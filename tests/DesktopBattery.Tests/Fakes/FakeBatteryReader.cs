using DesktopBattery.Interfaces;
using DesktopBattery.Models;

namespace DesktopBattery.Tests.Fakes;

public sealed class FakeBatteryReader : IBatteryReader
{
    private readonly Func<BatteryReading> _read;

    public FakeBatteryReader(Func<BatteryReading> read)
    {
        _read = read;
    }

    public BatteryReading Read() => _read();
}
