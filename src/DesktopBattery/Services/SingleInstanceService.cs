using DesktopBattery.Constants;

namespace DesktopBattery.Services;

public sealed class SingleInstanceService : IDisposable
{
    private Mutex? _mutex;
    private EventWaitHandle? _showEvent;
    private RegisteredWaitHandle? _showRegistration;
    private bool _ownsMutex;

    public event Action? ShowRequested;

    public bool TryAcquire()
    {
        try
        {
            _mutex = new Mutex(false, AppIdentity.SingleInstanceMutexName);
            _ownsMutex = _mutex.WaitOne(TimeSpan.Zero);
        }
        catch (AbandonedMutexException)
        {
            _ownsMutex = true;
        }
        catch (UnauthorizedAccessException)
        {
            // An elevated instance owns the mutex and a non-elevated process may not open it.
            _ownsMutex = false;
        }

        if (!_ownsMutex)
        {
            return false;
        }

        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, AppIdentity.ShowWindowEventName);
        _showRegistration = ThreadPool.RegisterWaitForSingleObject(
            _showEvent,
            (_, _) => ShowRequested?.Invoke(),
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);
        return true;
    }

    public static void SignalExistingInstance()
    {
        try
        {
            if (EventWaitHandle.TryOpenExisting(AppIdentity.ShowWindowEventName, out var showEvent))
            {
                using (showEvent)
                {
                    showEvent.Set();
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    public void Dispose()
    {
        _showRegistration?.Unregister(null);
        _showEvent?.Dispose();
        if (_ownsMutex)
        {
            _mutex?.ReleaseMutex();
        }

        _mutex?.Dispose();
    }
}
