global using WmiRow = System.Collections.Generic.IReadOnlyDictionary<string, object?>;

namespace DesktopBattery.Models;

public sealed record WmiQueryResults(
    WmiRow? Status,
    WmiRow? FullCharge,
    WmiRow? Static,
    WmiRow? Cycle,
    WmiRow? Win32,
    IReadOnlyList<string> Errors);
