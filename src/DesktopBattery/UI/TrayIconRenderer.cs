using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using DesktopBattery.Constants;
using DesktopBattery.Native;
using DesktopBattery.Types;

namespace DesktopBattery.UI;

public static class TrayIconRenderer
{
    public static Bitmap RenderBitmap(BatteryState state, int? percent, bool pending, int size)
    {
        var bitmap = new Bitmap(size, size, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.Clear(Color.Transparent);

        var u = size / 16f;
        var color = BatteryAppearance.ColorFor(state);
        var body = new RectangleF(0.5f * u, 3.5f * u, 13f * u, 9f * u);
        var nub = new RectangleF(13.5f * u, 6f * u, 2f * u, 4f * u);

        using (var halo = new Pen(BatteryPalette.Halo, 3f * u) { LineJoin = LineJoin.Round })
        using (var haloBrush = new SolidBrush(BatteryPalette.Halo))
        {
            graphics.DrawRectangle(halo, body.X, body.Y, body.Width, body.Height);
            graphics.FillRectangle(haloBrush, RectangleF.Inflate(nub, 1f * u, 1f * u));
        }

        if (percent is int level && level > 0)
        {
            var inner = RectangleF.Inflate(body, -1.5f * u, -1.5f * u);
            using var fill = new SolidBrush(Color.FromArgb(BatteryPalette.FillAlpha, color));
            graphics.FillRectangle(fill, inner.X, inner.Y, inner.Width * Math.Clamp(level, 0, 100) / 100f, inner.Height);
        }

        using (var outline = new Pen(color, 1.4f * u))
        using (var nubBrush = new SolidBrush(color))
        {
            graphics.DrawRectangle(outline, body.X, body.Y, body.Width, body.Height);
            graphics.FillRectangle(nubBrush, nub);
        }

        var symbol = pending ? BatterySymbol.Question : BatteryAppearance.SymbolFor(state);
        BatterySymbolPainter.Draw(graphics, symbol, u, color, BatteryPalette.Halo);
        return bitmap;
    }

    public static Icon RenderIcon(BatteryState state, int? percent, bool pending, int size)
    {
        using var bitmap = RenderBitmap(state, percent, pending, size);
        var handle = bitmap.GetHicon();
        try
        {
            using var temporary = Icon.FromHandle(handle);
            return (Icon)temporary.Clone();
        }
        finally
        {
            IconHandles.DestroyIcon(handle);
        }
    }
}
