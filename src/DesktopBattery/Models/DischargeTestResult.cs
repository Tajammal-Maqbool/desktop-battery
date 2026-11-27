namespace DesktopBattery.Models;

public sealed record DischargeTestResult(int DropMwh, double Minutes, double? AverageWatts);
