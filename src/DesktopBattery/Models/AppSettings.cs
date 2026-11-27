namespace DesktopBattery.Models;

public sealed record AppSettings
{
    public bool NonCriticalNotifications { get; init; } = true;
    public bool FirstRunDone { get; init; }
}
