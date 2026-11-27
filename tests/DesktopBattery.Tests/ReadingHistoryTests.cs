using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;

namespace DesktopBattery.Tests;

public class ReadingHistoryTests
{
    [Fact]
    public void Returns_newest_first()
    {
        var history = new ReadingHistory(5);
        history.Add(Readings.Valid(seconds: 0));
        history.Add(Readings.Valid(seconds: 5));

        var items = history.NewestFirst();

        Assert.Equal(new[] { 5.0, 0.0 }, items.Select(r => (r.Timestamp - Readings.Start).TotalSeconds));
        Assert.Equal(Readings.Start.AddSeconds(5), history.Latest!.Timestamp);
    }

    [Fact]
    public void Drops_oldest_beyond_capacity()
    {
        var history = new ReadingHistory(3);
        for (var i = 0; i < 5; i++)
        {
            history.Add(Readings.Valid(seconds: i));
        }

        Assert.Equal(3, history.Count);
        Assert.Equal(new[] { 4.0, 3.0, 2.0 }, history.NewestFirst().Select(r => (r.Timestamp - Readings.Start).TotalSeconds));
    }

    [Fact]
    public void Empty_history_has_no_latest() => Assert.Null(new ReadingHistory(3).Latest);
}
