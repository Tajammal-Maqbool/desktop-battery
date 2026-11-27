using DesktopBattery.Models;

namespace DesktopBattery.Interfaces;

public interface ISettingsStore
{
    AppSettings Load();
    void Save(AppSettings settings);
}
