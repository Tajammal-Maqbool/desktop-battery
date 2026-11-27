using DesktopBattery.Models;
using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.Tests;

public class ReportWriterTests
{
    private static ReportData Sample()
    {
        var current = Snapshots.For(BatteryState.Discharging);
        return new ReportData(
            "1.0.0",
            "Microsoft Windows 10.0.22631",
            Readings.Start,
            current,
            DiagnosticsAdvisor.Advise(current, 83.3),
            83.3,
            new[] { Readings.Valid(seconds: 5), Readings.Invalid(seconds: 0) });
    }

    [Fact]
    public void Text_report_has_required_sections()
    {
        using var writer = new StringWriter();

        ReportWriter.WriteText(writer, Sample());
        var text = writer.ToString();

        Assert.Contains("Desktop Battery report", text);
        Assert.Contains("Application version: 1.0.0", text);
        Assert.Contains("Windows version: Microsoft Windows 10.0.22631", text);
        Assert.Contains("Battery model: 5B10W13930", text);
        Assert.Contains("Battery status: Battery detected by Windows.", text);
        Assert.Contains("AC power: AC adapter disconnected.", text);
        Assert.Contains("Full-charge capacity: 50,000 mWh", text);
        Assert.Contains("Voltage: 12,000 mV", text);
        Assert.Contains("Cycle count: 150", text);
        Assert.Contains("Battery health: 83.3%", text);
        Assert.Contains("- AC adapter disconnected: Your laptop is running on battery power.", text);
        Assert.Contains("- BatteryStatus: Not supported", text);
        Assert.Contains("Recent history (newest first):", text);
    }

    [Fact]
    public void Text_report_without_reading_says_unavailable()
    {
        using var writer = new StringWriter();

        ReportWriter.WriteText(writer, Sample() with { Current = null, History = Array.Empty<BatteryReading>() });

        Assert.Contains("Battery model: Unavailable", writer.ToString());
        Assert.Contains("- None", writer.ToString());
    }

    [Fact]
    public void Csv_has_header_and_one_row_per_reading()
    {
        using var writer = new StringWriter();

        ReportWriter.WriteCsv(writer, Sample().History);
        var lines = writer.ToString().TrimEnd().Split(Environment.NewLine);

        Assert.Equal("Timestamp,Percent,RemainingMwh,FullChargeMwh,DesignMwh,VoltageMv,PowerOnline,Charging,Discharging,ValidTelemetry,Errors", lines[0]);
        Assert.Equal(3, lines.Length);
        Assert.EndsWith(",80,40000,50000,60000,12000,false,false,true,true,", lines[1]);
        Assert.EndsWith(",,,,,,,,,false,BatteryStatus: Not supported", lines[2]);
    }

    [Fact]
    public void Csv_field_escapes_commas_and_quotes()
    {
        Assert.Equal("plain", CsvField.Escape("plain"));
        Assert.Equal("\"a, b\"", CsvField.Escape("a, b"));
        Assert.Equal("\"say \"\"hi\"\"\"", CsvField.Escape("say \"hi\""));
    }

    [Fact]
    public void Default_file_name_uses_timestamp() =>
        Assert.Equal("Desktop-Battery-Report-20261127-120000", ReportWriter.DefaultFileName(Readings.Start));
}
