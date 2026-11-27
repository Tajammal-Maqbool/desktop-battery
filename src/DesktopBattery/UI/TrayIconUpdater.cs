using DesktopBattery.Models;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class TrayIconUpdater : IDisposable
{
    private readonly NotifyIcon _tray;
    private Icon? _icon;
    private (BatteryState State, int? Percent, bool Pending)? _drawn;

    public TrayIconUpdater(NotifyIcon tray)
    {
        _tray = tray;
        Draw(BatteryState.Unavailable, null, pending: true);
        _tray.Text = "Checking battery...";
    }

    public void Apply(BatteryStatusSnapshot snapshot)
    {
        var (state, pending) = BatteryAppearance.IconStateFor(snapshot);
        Draw(state, snapshot.IsValid ? snapshot.Reading.Percent : null, pending);
        _tray.Text = TooltipText.For(snapshot);
    }

    public void Dispose() => _icon?.Dispose();

    private void Draw(BatteryState state, int? percent, bool pending)
    {
        var key = (state, percent, pending);
        if (_drawn == key)
        {
            return;
        }

        var next = TrayIconRenderer.RenderIcon(state, percent, pending, SystemInformation.SmallIconSize.Width);
        _tray.Icon = next;
        _icon?.Dispose();
        _icon = next;
        _drawn = key;
    }
}
