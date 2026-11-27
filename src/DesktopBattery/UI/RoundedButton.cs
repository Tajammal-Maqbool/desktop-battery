using System.Drawing.Drawing2D;
using DesktopBattery.Constants;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class RoundedButton : Control
{
    private bool _hovered;
    private bool _pressed;

    public RoundedButton(string text, Color background)
    {
        SetStyle(
            ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor,
            true);
        SetStyle(ControlStyles.Selectable, false);
        Text = text;
        Background = background;
        BackColor = Color.Transparent;
        ForeColor = Theme.Foreground;
        Font = new Font(Theme.FontFamily, 9f);
        Cursor = Cursors.Hand;
        AutoSize = true;
    }

    public Color Background { get; set; }

    public int CornerRadius { get; set; } = Theme.ButtonCornerRadius;

    public override Size GetPreferredSize(Size proposedSize)
    {
        var text = TextRenderer.MeasureText(Text, Font);
        return new Size(text.Width + LogicalToDeviceUnits(24), text.Height + LogicalToDeviceUnits(10));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var fill = _pressed ? ColorMath.Lighten(Background, -0.08f) : _hovered ? ColorMath.Lighten(Background, 0.1f) : Background;
        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);

        using var path = RoundedPath.Create(bounds, LogicalToDeviceUnits(CornerRadius));
        using var brush = new SolidBrush(fill);
        using var border = new Pen(ColorMath.Lighten(fill, 0.12f));
        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(border, path);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            ClientRectangle,
            Enabled ? ForeColor : Theme.Muted,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        _pressed = e.Button == MouseButtons.Left;
        Invalidate();
        base.OnMouseDown(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }
}
