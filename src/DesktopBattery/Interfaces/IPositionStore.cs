using DesktopBattery.Models;

namespace DesktopBattery.Interfaces;

public interface IPositionStore
{
    WindowPosition? Load();
    void Save(WindowPosition position);
}
