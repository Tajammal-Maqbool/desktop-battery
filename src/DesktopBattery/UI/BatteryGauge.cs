using DesktopBattery.Constants;
using DesktopBattery.Types;

namespace DesktopBattery.UI;

public sealed class BatteryGauge : Control
{
    private Bitmap? _image;

    public BatteryGauge()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Theme.Background;
        var size = LogicalToDeviceUnits(WindowLayout.GaugeSize);
        Size = new Size(size, size);
    }

    public void SetState(BatteryState state, int? percent, bool pending)
    {
        _image?.Dispose();
        _image = TrayIconRenderer.RenderBitmap(state, percent, pending, Width);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_image is not null)
        {
            e.Graphics.DrawImage(_image, 0, 0);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _image?.Dispose();
        }

        base.Dispose(disposing);
    }
}
