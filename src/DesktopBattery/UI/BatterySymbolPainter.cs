using System.Drawing.Drawing2D;
using DesktopBattery.Types;

namespace DesktopBattery.UI;

public static class BatterySymbolPainter
{
    public static void Draw(Graphics graphics, BatterySymbol symbol, float unit, Color color, Color halo)
    {
        using var path = BuildPath(symbol, unit);
        if (path is null)
        {
            return;
        }

        using var haloPen = new Pen(halo, 2f * unit) { LineJoin = LineJoin.Round };
        using var fill = new SolidBrush(color);
        graphics.DrawPath(haloPen, path);
        graphics.FillPath(fill, path);
    }

    private static GraphicsPath? BuildPath(BatterySymbol symbol, float u)
    {
        var path = new GraphicsPath();
        switch (symbol)
        {
            case BatterySymbol.Bolt:
                path.AddPolygon(Points(u, (7.8f, 4.5f), (4.5f, 8.3f), (6.8f, 8.3f), (6.2f, 11.5f), (9.5f, 7.6f), (7.2f, 7.6f)));
                break;
            case BatterySymbol.Plug:
                path.AddRectangle(new RectangleF(5.3f * u, 4.8f * u, 1f * u, 2f * u));
                path.AddRectangle(new RectangleF(7.7f * u, 4.8f * u, 1f * u, 2f * u));
                path.AddRectangle(new RectangleF(4.5f * u, 6.8f * u, 5f * u, 2.6f * u));
                path.AddRectangle(new RectangleF(6.5f * u, 9.4f * u, 1f * u, 2.2f * u));
                break;
            case BatterySymbol.DownArrow:
                path.AddPolygon(Points(u, (6f, 4.5f), (8f, 4.5f), (8f, 8f), (9.5f, 8f), (7f, 11.5f), (4.5f, 8f), (6f, 8f)));
                break;
            case BatterySymbol.Exclamation:
                path.AddRectangle(new RectangleF(6.3f * u, 4.6f * u, 1.4f * u, 4.6f * u));
                path.AddEllipse(new RectangleF(6.25f * u, 10f * u, 1.5f * u, 1.5f * u));
                break;
            case BatterySymbol.Question:
                using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var family = new FontFamily("Segoe UI"))
                {
                    path.AddString("?", family, (int)FontStyle.Bold, 9f * u, new RectangleF(0.5f * u, 3.5f * u, 13f * u, 9f * u), format);
                }

                break;
            default:
                path.Dispose();
                return null;
        }

        return path;
    }

    private static PointF[] Points(float unit, params (float X, float Y)[] points) =>
        points.Select(p => new PointF(p.X * unit, p.Y * unit)).ToArray();
}
