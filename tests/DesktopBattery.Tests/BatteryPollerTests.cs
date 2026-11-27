using Microsoft.Win32;
using DesktopBattery.Models;
using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;

namespace DesktopBattery.Tests;

public class BatteryPollerTests
{
    [Fact]
    public async Task RefreshNow_delivers_reading()
    {
        using var poller = new BatteryPoller(new FakeBatteryReader(() => Readings.Valid()), new SynchronizationContext(), TimeSpan.FromHours(1));
        var received = new TaskCompletionSource<BatteryReading>();
        poller.ReadingAvailable += r => received.TrySetResult(r);

        poller.RefreshNow();
        var reading = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.True(reading.HasValidTelemetry);
    }

    [Fact]
    public async Task Reader_exception_becomes_failed_reading()
    {
        using var poller = new BatteryPoller(
            new FakeBatteryReader(() => throw new InvalidOperationException("boom")),
            new SynchronizationContext(),
            TimeSpan.FromHours(1));
        var received = new TaskCompletionSource<BatteryReading>();
        poller.ReadingAvailable += r => received.TrySetResult(r);

        poller.RefreshNow();
        var reading = await received.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.False(reading.HasValidTelemetry);
        Assert.Contains("boom", reading.Errors);
    }

    [Fact]
    public async Task Refresh_requested_while_busy_causes_exactly_one_extra_read()
    {
        using var gate = new ManualResetEventSlim(false);
        using var firstStarted = new ManualResetEventSlim(false);
        var calls = 0;
        var reader = new FakeBatteryReader(() =>
        {
            if (Interlocked.Increment(ref calls) == 1)
            {
                firstStarted.Set();
                gate.Wait();
            }

            return Readings.Valid();
        });
        using var poller = new BatteryPoller(reader, new SynchronizationContext(), TimeSpan.FromHours(1));

        try
        {
            poller.RefreshNow();
            Assert.True(firstStarted.Wait(TimeSpan.FromSeconds(5)));
            poller.RefreshNow();
            poller.RefreshNow();
            gate.Set();

            var deadline = DateTime.UtcNow.AddSeconds(5);
            while (Volatile.Read(ref calls) < 2 && DateTime.UtcNow < deadline)
            {
                await Task.Delay(10);
            }

        }
        finally
        {
            gate.Set();
        }

        await Task.Delay(300);
        Assert.Equal(2, Volatile.Read(ref calls));
    }

    [Fact]
    public async Task RefreshNow_after_Dispose_raises_no_event()
    {
        var raised = 0;
        var poller = new BatteryPoller(new FakeBatteryReader(() => Readings.Valid()), new SynchronizationContext(), TimeSpan.FromHours(1));
        poller.ReadingAvailable += _ => Interlocked.Increment(ref raised);
        poller.Dispose();

        poller.RefreshNow();
        await Task.Delay(300);

        Assert.Equal(0, Volatile.Read(ref raised));
    }

    [Fact]
    public async Task StopLive_stops_timer_driven_reads()
    {
        var calls = 0;
        var reader = new FakeBatteryReader(() =>
        {
            Interlocked.Increment(ref calls);
            return Readings.Valid();
        });
        using var poller = new BatteryPoller(reader, new SynchronizationContext(), TimeSpan.FromMilliseconds(50));

        poller.StartLive();
        await Task.Delay(300);
        poller.StopLive();
        await Task.Delay(100);
        var afterStop = Volatile.Read(ref calls);
        await Task.Delay(300);

        Assert.True(afterStop >= 2);
        Assert.Equal(afterStop, Volatile.Read(ref calls));
    }

    [Fact]
    public void StartLive_and_StopLive_are_safe_when_repeated_and_after_Dispose()
    {
        var poller = new BatteryPoller(new FakeBatteryReader(() => Readings.Valid()), new SynchronizationContext(), TimeSpan.FromHours(1));

        poller.StartLive();
        poller.StartLive();
        poller.StopLive();
        poller.StopLive();
        poller.Dispose();

        poller.StartLive();
        poller.StopLive();
    }

    [Theory]
    [InlineData(PowerModes.StatusChange, true)]
    [InlineData(PowerModes.Resume, true)]
    [InlineData(PowerModes.Suspend, false)]
    public async Task Power_events_read_even_when_not_live(PowerModes mode, bool expectRead)
    {
        var calls = 0;
        var reader = new FakeBatteryReader(() =>
        {
            Interlocked.Increment(ref calls);
            return Readings.Valid();
        });
        using var poller = new BatteryPoller(reader, new SynchronizationContext(), TimeSpan.FromHours(1));

        poller.Start();
        poller.HandlePowerMode(mode);
        await Task.Delay(300);

        Assert.Equal(expectRead ? 1 : 0, Volatile.Read(ref calls));
    }

    [Fact]
    public void Start_is_safe_when_repeated_and_after_Dispose()
    {
        var poller = new BatteryPoller(new FakeBatteryReader(() => Readings.Valid()), new SynchronizationContext(), TimeSpan.FromHours(1));

        poller.Start();
        poller.Start();
        poller.Dispose();
        poller.Start();
        poller.HandlePowerMode(PowerModes.StatusChange);
    }
}
