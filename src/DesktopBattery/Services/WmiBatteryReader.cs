using System.Management;
using DesktopBattery.Constants;
using DesktopBattery.Interfaces;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.Services;

public sealed class WmiBatteryReader : IBatteryReader
{
    private const string WmiNamespace = @"root\wmi";
    private const string CimNamespace = @"root\cimv2";

    public BatteryReading Read()
    {
        var errors = new List<string>();
        var results = new WmiQueryResults(
            QueryFirst(WmiNamespace, "BatteryStatus", errors),
            QueryFirst(WmiNamespace, "BatteryFullChargedCapacity", errors),
            QueryFirst(WmiNamespace, "BatteryStaticData", errors),
            QueryFirst(WmiNamespace, "BatteryCycleCount", errors),
            QueryFirst(CimNamespace, "Win32_Battery", errors),
            errors);
        return BatteryReadingMapper.Map(DateTimeOffset.Now, results);
    }

    private static WmiRow? QueryFirst(string wmiNamespace, string className, List<string> errors)
    {
        try
        {
            var options = new System.Management.EnumerationOptions
            {
                Timeout = MonitorSettings.WmiQueryTimeout,
                ReturnImmediately = true,
                Rewindable = false,
            };
            using var searcher = new ManagementObjectSearcher(
                new ManagementScope(wmiNamespace, new ConnectionOptions { Timeout = MonitorSettings.WmiQueryTimeout }),
                new ObjectQuery($"SELECT * FROM {className}"),
                options);
            using var collection = searcher.Get();
            foreach (var item in collection)
            {
                using (item)
                {
                    var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                    foreach (var property in item.Properties)
                    {
                        row[property.Name] = property.Value;
                    }

                    return row;
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            // Read() must never throw and each class must fail alone, so any exception lands in errors.
            errors.Add($"{className}: {ex.Message}");
            return null;
        }
    }
}
