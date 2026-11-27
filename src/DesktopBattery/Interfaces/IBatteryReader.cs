using DesktopBattery.Models;

namespace DesktopBattery.Interfaces;

public interface IBatteryReader
{
    BatteryReading Read();
}
