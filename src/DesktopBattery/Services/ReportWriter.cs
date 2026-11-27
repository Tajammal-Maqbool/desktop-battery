using System.Globalization;
using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.Services;

public static class ReportWriter
{
    private const string TimeFormat = "yyyy-MM-dd HH:mm:ss";

    public static string DefaultFileName(DateTimeOffset at) =>
        AppIdentity.ReportFilePrefix + at.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);

    public static void WriteText(TextWriter writer, ReportData data)
    {
        var reading = data.Current?.Reading;

        writer.WriteLine($"{AppIdentity.DisplayName} report");
        writer.WriteLine($"Generated: {data.GeneratedAt.ToString(TimeFormat + " zzz", CultureInfo.InvariantCulture)}");
        writer.WriteLine($"Application version: {data.AppVersion}");
        writer.WriteLine($"Windows version: {data.WindowsVersion}");
        writer.WriteLine();
        writer.WriteLine($"Battery model: {ReadingFormat.Text(reading?.Name)}");
        writer.WriteLine($"Manufacturer: {ReadingFormat.Text(reading?.Manufacturer)}");
        writer.WriteLine($"Serial number: {ReadingFormat.Text(reading?.SerialNumber)}");
        writer.WriteLine($"Battery status: {(data.Current is null ? ReadingFormat.Unavailable : StatusText.ConnectionLine(data.Current))}");
        writer.WriteLine($"State: {(data.Current is null ? ReadingFormat.Unavailable : BatteryStateText.Label(data.Current.State))}");
        writer.WriteLine($"AC power: {(reading is null ? ReadingFormat.Unavailable : StatusText.PowerLine(reading))}");
        writer.WriteLine($"Charge: {ReadingFormat.Percent(reading?.Percent)}");
        writer.WriteLine($"Remaining capacity: {ReadingFormat.Mwh(reading?.RemainingCapacityMwh)}");
        writer.WriteLine($"Full-charge capacity: {ReadingFormat.Mwh(reading?.FullChargeCapacityMwh)}");
        writer.WriteLine($"Design capacity: {ReadingFormat.Mwh(reading?.DesignCapacityMwh)}");
        writer.WriteLine($"Voltage: {ReadingFormat.Mv(reading?.VoltageMv)}");
        writer.WriteLine($"Cycle count: {ReadingFormat.Count(reading?.CycleCount)}");
        writer.WriteLine($"Battery health: {ReadingFormat.Health(data.HealthPercent)}");
        writer.WriteLine();
        writer.WriteLine("Diagnosis:");
        foreach (var diagnosis in data.Diagnoses)
        {
            writer.WriteLine($"- {diagnosis.Title}: {diagnosis.Message} Next step: {diagnosis.NextStep}");
        }

        writer.WriteLine();
        writer.WriteLine("WMI errors:");
        var errors = CollectErrors(data);
        if (errors.Count == 0)
        {
            writer.WriteLine("- None");
        }

        foreach (var error in errors)
        {
            writer.WriteLine($"- {error}");
        }

        writer.WriteLine();
        writer.WriteLine("Recent history (newest first):");
        foreach (var item in data.History)
        {
            writer.WriteLine(string.Join(" | ",
                item.Timestamp.ToString(TimeFormat, CultureInfo.InvariantCulture),
                ReadingFormat.Percent(item.Percent),
                ReadingFormat.Mwh(item.RemainingCapacityMwh),
                ReadingFormat.Mv(item.VoltageMv),
                "AC " + ReadingFormat.Flag(item.PowerOnline),
                ReadingFormat.ChargeState(item)));
        }
    }

    public static void WriteCsv(TextWriter writer, IReadOnlyList<BatteryReading> history)
    {
        writer.WriteLine("Timestamp,Percent,RemainingMwh,FullChargeMwh,DesignMwh,VoltageMv,PowerOnline,Charging,Discharging,ValidTelemetry,Errors");
        foreach (var item in history)
        {
            writer.WriteLine(string.Join(",",
                item.Timestamp.ToString("o", CultureInfo.InvariantCulture),
                CsvField.Number(item.Percent),
                CsvField.Number(item.RemainingCapacityMwh),
                CsvField.Number(item.FullChargeCapacityMwh),
                CsvField.Number(item.DesignCapacityMwh),
                CsvField.Number(item.VoltageMv),
                CsvField.Flag(item.PowerOnline),
                CsvField.Flag(item.Charging),
                CsvField.Flag(item.Discharging),
                CsvField.Flag(item.HasValidTelemetry),
                CsvField.Escape(string.Join("; ", item.Errors))));
        }
    }

    private static List<string> CollectErrors(ReportData data)
    {
        var all = data.History.SelectMany(r => r.Errors);
        if (data.Current is not null)
        {
            all = data.Current.Reading.Errors.Concat(all);
        }

        return all.Distinct().ToList();
    }
}
