using DesktopBattery.Constants;
using DesktopBattery.Native;

namespace DesktopBattery.UI;

public sealed class DarkContextMenu : ContextMenuStrip
{
    public DarkContextMenu()
    {
        Renderer = new DarkMenuRenderer();
        BackColor = Theme.MenuBackground;
        ForeColor = Theme.Foreground;
        Font = new Font(Theme.FontFamily, 10f);
        ShowImageMargin = false;
        Padding = new Padding(0, 4, 0, 4);
    }

    public ToolStripMenuItem AddItem(string text, Action onClick)
    {
        var item = new ToolStripMenuItem(text) { Padding = new Padding(8, 5, 24, 5) };
        item.Click += (_, _) => onClick();
        Items.Add(item);
        return item;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        var corners = Dwmapi.RoundCorners;
        var border = ColorTranslator.ToWin32(Theme.WindowBorder);
        Dwmapi.DwmSetWindowAttribute(Handle, Dwmapi.WindowCornerPreference, ref corners, sizeof(int));
        Dwmapi.DwmSetWindowAttribute(Handle, Dwmapi.BorderColor, ref border, sizeof(int));
    }
}
