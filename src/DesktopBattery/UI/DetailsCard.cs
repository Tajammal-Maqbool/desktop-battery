using System.Drawing.Drawing2D;
using DesktopBattery.Constants;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class DetailsCard : TableLayoutPanel
{
    public DetailsCard(int width)
    {
        ColumnCount = 2;
        ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        MinimumSize = new Size(width, 0);
        MaximumSize = new Size(width, 0);
        Padding = new Padding(14, 10, 14, 10);
        BackColor = Theme.Background;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
    }

    public void AddRow(string caption, Label value)
    {
        Controls.Add(new Label
        {
            AutoSize = true,
            Text = caption,
            ForeColor = Theme.Muted,
            BackColor = Theme.Surface,
            Font = new Font(Theme.FontFamily, 10f),
            Margin = new Padding(0, 4, 16, 4),
        });
        value.BackColor = Theme.Surface;
        value.Margin = new Padding(0, 4, 0, 4);
        Controls.Add(value);
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Theme.Background);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        using var path = RoundedPath.Create(bounds, LogicalToDeviceUnits(Theme.PanelCornerRadius));
        using var fill = new SolidBrush(Theme.Surface);
        using var border = new Pen(Theme.SurfaceBorder);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);
    }
}
