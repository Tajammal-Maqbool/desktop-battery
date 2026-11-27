using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public sealed class WindowFooter : Panel
{
    private readonly Label _hint;
    private readonly Control _action;

    public WindowFooter(string hint, Control action)
    {
        BackColor = Theme.Background;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);

        _hint = new Label
        {
            AutoSize = true,
            Text = hint,
            ForeColor = Theme.Muted,
            Font = new Font(Theme.FontFamily, 9.5f),
        };
        _action = action;
        Controls.Add(_hint);
        Controls.Add(_action);
        DragSupport.MakeDragHandle(this);
        DragSupport.MakeDragHandle(_hint);
    }

    public void SetHint(string text)
    {
        _hint.Text = text;
        PerformLayout();
    }

    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        var inset = LogicalToDeviceUnits(24);
        var middle = Height / 2 + LogicalToDeviceUnits(2);
        _hint.Location = new Point(inset, middle - _hint.Height / 2);
        _action.Location = new Point(Width - inset - _action.Width, middle - _action.Height / 2);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var inset = LogicalToDeviceUnits(16);
        using var pen = new Pen(Theme.Separator);
        e.Graphics.DrawLine(pen, inset, 0, Width - inset, 0);
    }
}
