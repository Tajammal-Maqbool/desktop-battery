using DesktopBattery.Constants;
using DesktopBattery.Types;

namespace DesktopBattery.UI;

public sealed class TabStrip : FlowLayoutPanel
{
    private readonly Dictionary<DashboardTab, UnderlineTab> _tabs = new();

    public TabStrip()
    {
        WrapContents = false;
        BackColor = Theme.Background;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);
        Padding = new Padding(LogicalToDeviceUnits(WindowLayout.BodyPadding - TabLayout.HorizontalPadding), 0, 0, 0);
        AddTab(DashboardTab.Status, "Status");
        AddTab(DashboardTab.Diagnostics, "Diagnostics");
        AddTab(DashboardTab.History, "History");
        DragSupport.MakeDragHandle(this);
    }

    public event Action<DashboardTab>? TabSelected;

    public void Highlight(DashboardTab active)
    {
        foreach (var (tab, underline) in _tabs)
            underline.Active = tab == active;
        Invalidate();
    }

    protected override void OnLayout(LayoutEventArgs levent)
    {
        foreach (var tab in _tabs.Values)
            tab.Height = Height;
        base.OnLayout(levent);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var inset = LogicalToDeviceUnits(WindowLayout.BodyPadding);
        var lineHeight = LogicalToDeviceUnits(TabLayout.BarHeight);
        using var brush = new SolidBrush(Theme.Separator);
        e.Graphics.FillRectangle(brush, inset, Height - lineHeight, Width - 2 * inset, lineHeight);
    }

    private void AddTab(DashboardTab tab, string text)
    {
        var underline = new UnderlineTab(text);
        underline.Click += (_, _) => TabSelected?.Invoke(tab);
        _tabs[tab] = underline;
        Controls.Add(underline);
    }
}
