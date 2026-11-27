using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using DesktopBattery.Constants;
using DesktopBattery.Interfaces;
using DesktopBattery.Models;
using DesktopBattery.Services;
using DesktopBattery.Types;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class TrayApplicationContext : ApplicationContext
{
    private readonly ISettingsStore _settingsStore;
    private readonly IStartupRegistration _startup;
    private readonly BatteryStateTracker _tracker = new();
    private readonly NotificationPolicy _notifications = new(TimeProvider.System);
    private readonly ReadingHistory _history = new(MonitorSettings.HistoryCapacity);
    private readonly DischargeTest _dischargeTest = new();
    private readonly DashboardForm _dashboard;
    private readonly SynchronizationContext _ui;
    private readonly ToastNotifier _toasts;
    private readonly NotifyIcon _tray;
    private readonly TrayIconUpdater _trayIcon;
    private readonly BatteryPoller _poller;
    private AppSettings _settings;
    private BatteryStatusSnapshot? _current;
    private IReadOnlyList<Diagnosis> _diagnoses = Array.Empty<Diagnosis>();
    private double? _health;
    private bool _dialogOpen;
    private bool _disposed;

    public TrayApplicationContext(
        SingleInstanceService singleInstance,
        IBatteryReader reader,
        ISettingsStore settingsStore,
        IStartupRegistration startup,
        bool startHidden)
    {
        _settingsStore = settingsStore;
        _startup = startup;
        _settings = settingsStore.Load();

        _dashboard = new DashboardForm(JsonPositionStore.CreateDefault());
        _ = _dashboard.Handle;
        _ui = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        _toasts = new ToastNotifier(() => ShowDashboard(DashboardTab.Diagnostics));

        _tray = new NotifyIcon { Visible = true, ContextMenuStrip = BuildMenu() };
        _trayIcon = new TrayIconUpdater(_tray);
        _tray.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowDashboard(DashboardTab.Status);
            }
        };

        _poller = new BatteryPoller(reader, _ui, MonitorSettings.PollInterval);
        _poller.ReadingAvailable += OnReading;
        _dashboard.RefreshRequested += _poller.RefreshNow;
        _dashboard.VisibleChanged += OnDashboardVisibleChanged;
        _dashboard.Resize += OnDashboardVisibleChanged;
        _dashboard.StartTestRequested += StartDischargeTest;
        _dashboard.SaveReportRequested += SaveReport;
        _dashboard.ShowTest(DischargeTestText.Idle, canStart: true);
        singleInstance.ShowRequested += () => _ui.Post(_ => ShowDashboard(DashboardTab.Status), null);

        if (IsStartupEnabled())
        {
            TrySetStartup(true);
        }

        if (!startHidden)
        {
            ShowDashboard(DashboardTab.Status);
        }

        if (!_settings.FirstRunDone)
        {
            TrySetStartup(true);
            _settings = _settings with { FirstRunDone = true };
            SaveSettings();
        }

        _poller.Start();
        _poller.RefreshNow();
    }

    protected override void Dispose(bool disposing)
    {
        // Program's using block disposes the context a second time after Application.Run has already done so.
        if (disposing && !_disposed)
        {
            _disposed = true;
            _poller.Dispose();
            _toasts.Dispose();
            _tray.Dispose();
            _trayIcon.Dispose();
            _dashboard.Dispose();
        }

        base.Dispose(disposing);
    }

    private DarkContextMenu BuildMenu()
    {
        var menu = new DarkContextMenu();
        menu.AddItem("Open Battery Dashboard", () => ShowDashboard(DashboardTab.Status));
        menu.AddItem("Refresh Status", () => _poller.RefreshNow());
        menu.AddItem("Battery Diagnostics", () => ShowDashboard(DashboardTab.Diagnostics));
        menu.AddItem("Battery History", () => ShowDashboard(DashboardTab.History));
        var startupItem = menu.AddItem(StartupMenuText(false), () => TrySetStartup(!IsStartupEnabled()));
        menu.AddItem("Settings", OpenSettings);
        menu.AddItem("About", OpenAbout);
        menu.Items.Add(new ToolStripSeparator());
        menu.AddItem("Uninstall", Uninstall);
        menu.AddItem("Exit", Exit);
        menu.Opening += (_, _) => startupItem.Text = StartupMenuText(IsStartupEnabled());
        return menu;
    }

    private static string StartupMenuText(bool enabled) => enabled ? "Start with Windows: On" : "Start with Windows: Off";

    private void OnDashboardVisibleChanged(object? sender, EventArgs e)
    {
        if (_dashboard.Visible && _dashboard.WindowState != FormWindowState.Minimized)
        {
            _poller.StartLive();
        }
        else
        {
            _poller.StopLive();
        }
    }

    private void OnReading(BatteryReading reading)
    {
        _history.Add(reading);
        _current = _tracker.Update(reading);
        _health = BatteryHealth.Percent(reading.FullChargeCapacityMwh, reading.DesignCapacityMwh);
        _diagnoses = DiagnosticsAdvisor.Advise(_current, _health);

        _trayIcon.Apply(_current);
        _dashboard.ShowSnapshot(_current, _health, _diagnoses, _history.NewestFirst());
        UpdateDischargeTest(reading);

        foreach (var batteryEvent in _notifications.Evaluate(_current, _settings.NonCriticalNotifications))
        {
            var text = NotificationMessages.For(batteryEvent, _current);
            _toasts.Show(text.Title, text.Message, BatteryAppearance.EventColor(batteryEvent));
        }
    }

    private void UpdateDischargeTest(BatteryReading reading)
    {
        var update = _dischargeTest.Update(reading);
        switch (update.Status)
        {
            case DischargeTestStatus.Running:
                _dashboard.ShowTest(DischargeTestText.Progress(update.Elapsed), canStart: false);
                break;
            case DischargeTestStatus.Finished:
                _dashboard.ShowTest(DischargeTestText.Result(update.Result!), canStart: true);
                break;
            case DischargeTestStatus.CancelledOnAc:
                _dashboard.ShowTest(DischargeTestText.CancelledOnAc, canStart: true);
                break;
        }
    }

    private void StartDischargeTest()
    {
        var outcome = _history.Latest is { } latest ? _dischargeTest.Start(latest) : DischargeTestStart.NoTelemetry;
        _dashboard.ShowTest(DischargeTestText.StartMessage(outcome), canStart: !_dischargeTest.IsRunning);
    }

    private void SaveReport()
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Text report (*.txt)|*.txt|CSV history (*.csv)|*.csv",
            FileName = ReportWriter.DefaultFileName(DateTimeOffset.Now),
        };
        if (dialog.ShowDialog(_dashboard) != DialogResult.OK)
        {
            return;
        }

        try
        {
            using var writer = new StreamWriter(dialog.FileName, append: false, new UTF8Encoding(false));
            if (dialog.FilterIndex == 2)
            {
                ReportWriter.WriteCsv(writer, _history.NewestFirst());
            }
            else
            {
                ReportWriter.WriteText(writer, new ReportData(
                    AppVersion.Current,
                    RuntimeInformation.OSDescription,
                    DateTimeOffset.Now,
                    _current,
                    _diagnoses,
                    _health,
                    _history.NewestFirst()));
            }

            _toasts.Show("Report saved", dialog.FileName, Theme.Success);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException or SecurityException)
        {
            _toasts.Show("Report not saved", ex.Message, Theme.Error);
        }
    }

    private void ShowDashboard(DashboardTab tab) => _dashboard.ShowAndActivate(tab);

    private bool IsStartupEnabled()
    {
        try
        {
            return _startup.IsEnabled();
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            return false;
        }
    }

    private void TrySetStartup(bool enabled)
    {
        try
        {
            if (enabled)
            {
                _startup.Enable();
            }
            else
            {
                _startup.Disable();
            }
        }
        catch (Exception ex) when (ex is SecurityException or UnauthorizedAccessException or IOException)
        {
            _toasts.Show("Start with Windows", "Could not change the startup setting: " + ex.Message, Theme.Warning);
        }
    }

    private void SaveSettings()
    {
        try
        {
            _settingsStore.Save(_settings);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _toasts.Show("Settings not saved", ex.Message, Theme.Warning);
        }
    }

    private DialogResult ShowModal(Form dialog)
    {
        _dialogOpen = true;
        try
        {
            return dialog.ShowDialog();
        }
        finally
        {
            _dialogOpen = false;
        }
    }

    private void OpenSettings()
    {
        if (_dialogOpen)
        {
            return;
        }

        using var form = new SettingsForm(IsStartupEnabled(), _settings.NonCriticalNotifications);
        if (ShowModal(form) != DialogResult.OK)
        {
            return;
        }

        if (form.StartWithWindows != IsStartupEnabled())
        {
            TrySetStartup(form.StartWithWindows);
        }

        _settings = _settings with { NonCriticalNotifications = form.NonCriticalNotifications };
        SaveSettings();
    }

    private void OpenAbout()
    {
        if (_dialogOpen)
        {
            return;
        }

        using var form = new AboutForm();
        ShowModal(form);
    }

    private void Uninstall()
    {
        if (_dialogOpen)
        {
            return;
        }

        using var confirm = new ConfirmDialog(
            "Uninstall",
            "This removes the Start with Windows entry and all settings, then closes the app. After it closes, delete DesktopBattery.exe yourself.",
            "Uninstall",
            "Cancel");
        if (ShowModal(confirm) != DialogResult.Yes)
        {
            return;
        }

        var problems = Uninstaller.Run(_startup, AppPaths.DataFolder);
        if (problems.Count > 0)
        {
            using var report = new ConfirmDialog("Uninstall incomplete", string.Join(Environment.NewLine, problems), "OK", null);
            ShowModal(report);
        }

        Exit();
    }

    private void Exit()
    {
        _tray.Visible = false;
        ExitThread();
    }
}
