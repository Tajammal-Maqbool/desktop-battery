using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class StatusPanel : FlowLayoutPanel
{
    private readonly BatteryGauge _gauge = new();
    private readonly Label _percent = ThemedControls.CreateLabel(Theme.Foreground, 28f, FontStyle.Bold);
    private readonly Label _connection = ThemedControls.CreateLabel(Theme.Foreground, 11f);
    private readonly Label _charge = ThemedControls.CreateLabel(Theme.Muted);
    private readonly Label _power = ThemedControls.CreateLabel(Theme.Muted);
    private readonly Label _model = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _manufacturer = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _serial = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _remaining = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _full = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _design = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _voltage = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _cycles = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly Label _health = ThemedControls.CreateLabel(Theme.Foreground);

    public StatusPanel(int contentWidth)
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        BackColor = Theme.Background;
        var pad = LogicalToDeviceUnits(WindowLayout.BodyPadding);
        Padding = new Padding(pad, LogicalToDeviceUnits(12), pad, LogicalToDeviceUnits(16));

        foreach (var control in new Control[] { _gauge, _percent, _connection, _charge, _power })
        {
            control.Anchor = AnchorStyles.None;
            control.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(4));
            Controls.Add(control);
        }

        _power.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(16));
        _health.MaximumSize = new Size(contentWidth / 2, 0);

        var card = new DetailsCard(contentWidth);
        card.AddRow("Model", _model);
        card.AddRow("Manufacturer", _manufacturer);
        card.AddRow("Serial number", _serial);
        card.AddRow("Remaining", _remaining);
        card.AddRow("Full charge", _full);
        card.AddRow("Design capacity", _design);
        card.AddRow("Voltage", _voltage);
        card.AddRow("Cycle count", _cycles);
        card.AddRow("Battery health", _health);
        Controls.Add(card);
    }

    public void ShowSnapshot(BatteryStatusSnapshot snapshot, double? healthPercent)
    {
        var reading = snapshot.Reading;
        var (shownState, pending) = BatteryAppearance.IconStateFor(snapshot);

        _gauge.SetState(shownState, snapshot.IsValid ? reading.Percent : null, pending);
        _percent.Text = ReadingFormat.Percent(reading.Percent);
        _connection.Text = StatusText.ConnectionLine(snapshot);
        _connection.ForeColor = BatteryAppearance.ColorFor(snapshot.IsValid ? snapshot.State : shownState);
        _charge.Text = "State: " + ReadingFormat.ChargeState(reading);
        _power.Text = StatusText.PowerLine(reading);

        _model.Text = ReadingFormat.Text(reading.Name);
        _manufacturer.Text = ReadingFormat.Text(reading.Manufacturer);
        _serial.Text = ReadingFormat.Text(reading.SerialNumber);
        _remaining.Text = ReadingFormat.Mwh(reading.RemainingCapacityMwh);
        _full.Text = ReadingFormat.Mwh(reading.FullChargeCapacityMwh);
        _design.Text = ReadingFormat.Mwh(reading.DesignCapacityMwh);
        _voltage.Text = ReadingFormat.Mv(reading.VoltageMv);
        _cycles.Text = ReadingFormat.Count(reading.CycleCount);
        _health.Text = ReadingFormat.Health(healthPercent);
    }
}
