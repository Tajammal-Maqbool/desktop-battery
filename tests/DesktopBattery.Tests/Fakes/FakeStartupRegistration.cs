using DesktopBattery.Interfaces;

namespace DesktopBattery.Tests.Fakes;

public sealed class FakeStartupRegistration : IStartupRegistration
{
    public bool Enabled { get; set; }

    public Exception? DisableFailure { get; set; }

    public bool IsEnabled() => Enabled;

    public void Enable() => Enabled = true;

    public void Disable()
    {
        if (DisableFailure is not null)
        {
            throw DisableFailure;
        }

        Enabled = false;
    }
}
