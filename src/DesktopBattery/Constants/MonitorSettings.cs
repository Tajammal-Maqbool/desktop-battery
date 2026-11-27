namespace DesktopBattery.Constants;

public static class MonitorSettings
{
    public static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan WmiQueryTimeout = TimeSpan.FromSeconds(3);
    public static readonly TimeSpan UnstableFlipWindow = TimeSpan.FromMinutes(2);
    public static readonly TimeSpan NotificationCooldown = TimeSpan.FromMinutes(5);
    public static readonly TimeSpan DischargeTestDuration = TimeSpan.FromMinutes(10);

    public const int FailuresToConfirmFault = 3;
    public const int HistoryCapacity = 720;
    public const int CriticalPercent = 5;
    public const int UnstableFlipCount = 3;
    public const int UnstableJumpPoints = 20;
    public const double DegradedHealthPercent = 60;
    public const double MaxReliableHealthPercent = 120;
    public const int TooltipMaxLength = 63;
    public const long WmiSentinel = 0xFFFFFFFF;
    public const long MaxPlausibleMeasurement = 1_000_000;
}
