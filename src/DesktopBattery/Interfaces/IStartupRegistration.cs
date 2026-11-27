namespace DesktopBattery.Interfaces;

public interface IStartupRegistration
{
    bool IsEnabled();
    void Enable();
    void Disable();
}
