using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public sealed class UnderlineTab : Control
{
    private static readonly Lazy<bool> HasSemibold = new(() =>
    {
        using var installed = new InstalledFontCollection();
        return installed.Families.Any(f => f.Name == TabLayout.SemiboldFontFamily);
    });

    private bool _active;
    private bool _hovered;

    public UnderlineTab(string text)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        SetStyle(ControlStyles.Selectable, false);
        Text = text;
        BackColor = Color.Transparent;
        Font = HasSemibold.Value
            ? new Font(TabLayout.SemiboldFontFamily, TabLayout.FontSize)
            : new Font(Theme.FontFamily, TabLayout.FontSize, FontStyle.Bold);
        Cursor = Cursors.Hand;
        Margin = new Padding(0, 0, LogicalToDeviceUnits(TabLayout.TabGap), 0);
        AutoSize = true;
    }

    public bool Active
    {
        get => _active;
        set
        {
            if (_active == value) return;
            _active = value;
            Invalidate();
        }
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var textSize = TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        return new Size(textSize.Width + 2 * LogicalToDeviceUnits(TabLayout.HorizontalPadding), proposedSize.Height > 0 ? proposedSize.Height : Height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var graphics = e.Graphics;
        var color = _active ? Theme.Foreground : _hovered ? Theme.TabHover : Theme.Muted;
        var barHeight = LogicalToDeviceUnits(TabLayout.BarHeight);
        var textArea = new Rectangle(0, 0, Width, Height - barHeight);
        TextRenderer.DrawText(graphics, Text, Font, textArea, color,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        if (!_active) return;
        var textWidth = TextRenderer.MeasureText(graphics, Text, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
        var barWidth = Math.Min(Width, textWidth + LogicalToDeviceUnits(TabLayout.BarExtraWidth));
        var bar = new Rectangle((Width - barWidth) / 2, Height - barHeight, barWidth, barHeight);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        var d = barHeight;
        path.AddArc(bar.Left, bar.Top, d, d, 90, 180);
        path.AddArc(bar.Right - d, bar.Top, d, d, 270, 180);
        path.CloseFigure();
        using var brush = new SolidBrush(Theme.PrimaryBackground);
        graphics.FillPath(brush, path);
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
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) Font.Dispose();
        base.Dispose(disposing);
    }
}
