namespace DesktopBattery.UI;

public sealed class ToastNotifier : IDisposable
{
    private readonly Action _onClicked;
    private ToastForm? _current;

    public ToastNotifier(Action onClicked)
    {
        _onClicked = onClicked;
    }

    public void Show(string title, string message, Color accent)
    {
        _current?.Close();
        var toast = new ToastForm(title, message, accent);
        toast.Clicked += _onClicked;
        toast.FormClosed += (_, _) =>
        {
            if (_current == toast)
            {
                _current = null;
            }

            toast.Dispose();
        };
        _current = toast;
        toast.ShowNearTray();
    }

    public void Dispose() => _current?.Close();
}
