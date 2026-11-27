using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public sealed class WindowTitleBar : Panel
{
    private readonly ToolTip _tips = new();

    public WindowTitleBar(string text)
    {
        BackColor = Theme.Background;
        Padding = new Padding(0, 0, 0, 1);
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);

        var icon = new PictureBox
        {
            Dock = DockStyle.Left,
            Width = LogicalToDeviceUnits(44),
            Image = new Icon(AppIcon.Window, LogicalToDeviceUnits(20), LogicalToDeviceUnits(20)).ToBitmap(),
            SizeMode = PictureBoxSizeMode.CenterImage,
        };
        var title = new Label
        {
            Dock = DockStyle.Fill,
            Text = text,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Theme.Foreground,
            Font = new Font(Theme.FontFamily, 11f),
        };
        var close = new CaptionButton(WindowLayout.CloseGlyph, Theme.CloseHover)
        {
            Dock = DockStyle.Right,
            Width = LogicalToDeviceUnits(WindowLayout.CaptionButtonWidth),
        };

        _tips.SetToolTip(close, WindowLayout.CloseTip);
        close.Click += (_, _) => CloseClicked?.Invoke();

        Controls.Add(title);
        Controls.Add(icon);
        Controls.Add(close);
        DragSupport.MakeDragHandle(this);
        DragSupport.MakeDragHandle(title);
        DragSupport.MakeDragHandle(icon);
    }

    public event Action? CloseClicked;

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(Theme.Separator);
        e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _tips.Dispose();
        }

        base.Dispose(disposing);
    }
}
