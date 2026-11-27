namespace DesktopBattery.Tests.Fakes;

public sealed class ManualTimeProvider : TimeProvider
{
    private DateTimeOffset _now = Readings.Start;

    public override DateTimeOffset GetUtcNow() => _now;

    public void Advance(TimeSpan by) => _now += by;
}
