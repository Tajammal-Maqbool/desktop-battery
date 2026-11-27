using DesktopBattery.Interfaces;
using DesktopBattery.Models;
using Microsoft.Win32;

namespace DesktopBattery.Services;

public sealed class BatteryPoller : IDisposable
{
    private readonly IBatteryReader _reader;
    private readonly SynchronizationContext _ui;
    private readonly TimeSpan _interval;
    private readonly System.Threading.Timer _timer;
    private int _busy;
    private int _pending;
    private volatile bool _subscribed;
    private volatile bool _disposed;

    public BatteryPoller(IBatteryReader reader, SynchronizationContext ui, TimeSpan interval)
    {
        _reader = reader;
        _ui = ui;
        _interval = interval;
        _timer = new System.Threading.Timer(_ => RefreshNow());
    }

    public event Action<BatteryReading>? ReadingAvailable;

    public void Start()
    {
        if (_disposed || _subscribed)
        {
            return;
        }

        _subscribed = true;
        SystemEvents.PowerModeChanged += OnPowerModeChanged;
    }

    public void StartLive()
    {
        if (_disposed)
        {
            return;
        }

        Start();
        _timer.Change(TimeSpan.Zero, _interval);
    }

    public void StopLive()
    {
        if (_disposed)
        {
            return;
        }

        Start();
        _timer.Change(Timeout.Infinite, Timeout.Infinite);
    }

    public void HandlePowerMode(PowerModes mode)
    {
        if (mode is PowerModes.Resume or PowerModes.StatusChange)
        {
            RefreshNow();
        }
    }

    public void RefreshNow()
    {
        if (_disposed)
        {
            return;
        }

        if (Interlocked.Exchange(ref _busy, 1) == 1)
        {
            Interlocked.Exchange(ref _pending, 1);
            if (Interlocked.CompareExchange(ref _busy, 0, 0) == 0 && Interlocked.Exchange(ref _pending, 0) == 1)
            {
                RefreshNow();
            }

            return;
        }

        Task.Run(() =>
        {
            BatteryReading reading;
            try
            {
                reading = _reader.Read();
            }
            catch (Exception ex)
            {
                // The poll loop must survive any reader failure; the error is shown in diagnostics.
                reading = BatteryReading.Failed(DateTimeOffset.Now, ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref _busy, 0);
            }

            _ui.Post(_ =>
            {
                if (!_disposed)
                {
                    ReadingAvailable?.Invoke(reading);
                }
            }, null);

            if (Interlocked.Exchange(ref _pending, 0) == 1)
            {
                RefreshNow();
            }
        });
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_subscribed)
        {
            SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        }

        _timer.Dispose();
    }

    private void OnPowerModeChanged(object? sender, PowerModeChangedEventArgs e)
    {
        HandlePowerMode(e.Mode);
    }
}
