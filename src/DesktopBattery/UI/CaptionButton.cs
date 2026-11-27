using System.Drawing.Text;
using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public sealed class CaptionButton : Control
{
    private static readonly Lazy<string> SymbolFont = new(() =>
    {
        using var installed = new InstalledFontCollection();
        return installed.Families.Any(f => f.Name == Theme.SymbolFontFamily) ? Theme.SymbolFontFamily : Theme.SymbolFontFallback;
    });

    private readonly Color _hoverColor;
    private bool _hovered;

    public CaptionButton(string glyph, Color hoverColor)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.Selectable, false);
        _hoverColor = hoverColor;
        Text = glyph;
        BackColor = Theme.Background;
        ForeColor = Theme.Foreground;
        Font = new Font(SymbolFont.Value, 8f);
        Cursor = Cursors.Hand;
        Margin = new Padding(0);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(_hovered ? _hoverColor : BackColor);
        TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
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
        Invalidate();
        base.OnMouseLeave(e);
    }
}
