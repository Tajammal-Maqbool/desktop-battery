using System.Drawing.Drawing2D;
using DesktopBattery.Constants;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class DarkMenuRenderer : ToolStripRenderer
{
    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
    {
        e.Graphics.Clear(Theme.MenuBackground);
    }

    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
    {
    }

    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        if (!e.Item.Selected || !e.Item.Enabled)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new RectangleF(4, 1, e.Item.Width - 8, e.Item.Height - 2);
        using var path = RoundedPath.Create(bounds, Theme.ButtonCornerRadius);
        using var brush = new SolidBrush(Theme.MenuHover);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        e.TextColor = e.Item.Enabled ? Theme.Foreground : Theme.Muted;
        base.OnRenderItemText(e);
    }

    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
    {
        var y = e.Item.Height / 2;
        using var pen = new Pen(Theme.Separator);
        e.Graphics.DrawLine(pen, 12, y, e.Item.Width - 12, y);
    }
}
