using System.Globalization;
using DesktopBattery.Constants;
using DesktopBattery.Interfaces;
using DesktopBattery.Models;
using DesktopBattery.Native;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class DashboardForm : Form
{
    private readonly IPositionStore _positions;
    private readonly WindowTitleBar _titleBar = new(AppIdentity.DisplayName);
    private readonly TabStrip _tabs = new();
    private readonly StatusPanel _status;
    private readonly DiagnosticsPanel _diagnostics;
    private readonly HistoryPanel _history = new();
    private readonly RoundedButton _refresh = ThemedControls.CreateButton("Refresh", Theme.PrimaryBackground);
    private readonly WindowFooter _footer;
    private DashboardTab _activeTab = DashboardTab.Status;
    private IReadOnlyList<BatteryReading> _historyRows = Array.Empty<BatteryReading>();

    public DashboardForm(IPositionStore positions)
    {
        _positions = positions;

        Text = AppIdentity.DisplayName;
        Icon = AppIcon.Window;
        Font = new Font(Theme.FontFamily, 10f);
        BackColor = Theme.Background;
        ForeColor = Theme.Foreground;
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(LogicalToDeviceUnits(WindowLayout.Width), LogicalToDeviceUnits(WindowLayout.Height));

        var contentWidth = LogicalToDeviceUnits(WindowLayout.Width - WindowLayout.BodyPadding * 2);
        _status = new StatusPanel(contentWidth) { Dock = DockStyle.Fill };
        _diagnostics = new DiagnosticsPanel(contentWidth) { Dock = DockStyle.Fill };
        _history.Dock = DockStyle.Fill;

        var content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Background };
        content.Controls.Add(_status);
        content.Controls.Add(_diagnostics);
        content.Controls.Add(_history);

        _titleBar.Dock = DockStyle.Top;
        _titleBar.Height = LogicalToDeviceUnits(WindowLayout.TitleBarHeight);
        _tabs.Dock = DockStyle.Top;
        _tabs.Height = LogicalToDeviceUnits(WindowLayout.TabStripHeight);
        _refresh.Font = new Font(Theme.FontFamily, 9f);
        _footer = new WindowFooter(WindowLayout.WaitingHint, _refresh)
        {
            Dock = DockStyle.Bottom,
            Height = LogicalToDeviceUnits(WindowLayout.FooterHeight),
        };

        Controls.Add(content);
        Controls.Add(_tabs);
        Controls.Add(_titleBar);
        Controls.Add(_footer);

        _titleBar.CloseClicked += Hide;
        _tabs.TabSelected += ShowTab;
        _refresh.Click += (_, _) => RefreshRequested?.Invoke();
        _diagnostics.StartTestRequested += () => StartTestRequested?.Invoke();
        _diagnostics.SaveReportRequested += () => SaveReportRequested?.Invoke();

        ShowTab(DashboardTab.Status);
    }

    public event Action? RefreshRequested;

    public event Action? StartTestRequested;

    public event Action? SaveReportRequested;

    protected override CreateParams CreateParams
    {
        get
        {
            // A borderless window ignores taskbar clicks unless it declares a minimize box.
            var cp = base.CreateParams;
            cp.Style |= WindowMessages.WsMinimizeBox | WindowMessages.WsSysMenu;
            return cp;
        }
    }

    public void ShowSnapshot(
        BatteryStatusSnapshot snapshot,
        double? healthPercent,
        IReadOnlyList<Diagnosis> diagnoses,
        IReadOnlyList<BatteryReading> history)
    {
        _historyRows = history;
        _status.ShowSnapshot(snapshot, healthPercent);
        _diagnostics.ShowDiagnoses(diagnoses);
        if (Visible && _activeTab == DashboardTab.History)
        {
            _history.ShowHistory(history);
        }

        _footer.SetHint("Updated " + snapshot.Reading.Timestamp.ToString("HH:mm:ss", CultureInfo.InvariantCulture));
    }

    public void ShowTest(string text, bool canStart) => _diagnostics.ShowTest(text, canStart);

    public void ShowAndActivate(DashboardTab tab)
    {
        ShowTab(tab);
        Show();
        if (WindowState == FormWindowState.Minimized)
        {
            WindowState = FormWindowState.Normal;
        }

        Activate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        var corners = Dwmapi.RoundCorners;
        var border = ColorTranslator.ToWin32(Theme.WindowBorder);
        Dwmapi.DwmSetWindowAttribute(Handle, Dwmapi.WindowCornerPreference, ref corners, sizeof(int));
        Dwmapi.DwmSetWindowAttribute(Handle, Dwmapi.BorderColor, ref border, sizeof(int));
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (_positions.Load() is { } saved)
        {
            var location = new Point(saved.X, saved.Y);
            var workingAreas = Screen.AllScreens.Select(s => s.WorkingArea);
            if (ScreenPlacement.IsReachable(location, Size, workingAreas, Theme.MinimumVisiblePixels))
            {
                Location = location;
            }
        }
    }

    protected override void OnResizeEnd(EventArgs e)
    {
        base.OnResizeEnd(e);
        if (WindowState == FormWindowState.Normal)
        {
            try
            {
                _positions.Save(new WindowPosition(Location.X, Location.Y));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Losing the saved window position is harmless; the window opens centered next time.
            }
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        base.OnFormClosing(e);
    }

    private void ShowTab(DashboardTab tab)
    {
        _activeTab = tab;
        _tabs.Highlight(tab);
        _status.Visible = tab == DashboardTab.Status;
        _diagnostics.Visible = tab == DashboardTab.Diagnostics;
        _history.Visible = tab == DashboardTab.History;
        if (tab == DashboardTab.History)
        {
            _history.ShowHistory(_historyRows);
        }
    }
}
