namespace DesktopBattery.Models;

public sealed record ReportData(
    string AppVersion,
    string WindowsVersion,
    DateTimeOffset GeneratedAt,
    BatteryStatusSnapshot? Current,
    IReadOnlyList<Diagnosis> Diagnoses,
    double? HealthPercent,
    IReadOnlyList<BatteryReading> History);
