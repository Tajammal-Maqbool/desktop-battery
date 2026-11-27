using DesktopBattery.Types;

namespace DesktopBattery.Models;

public sealed record DischargeTestUpdate(DischargeTestStatus Status, TimeSpan Elapsed, DischargeTestResult? Result);
