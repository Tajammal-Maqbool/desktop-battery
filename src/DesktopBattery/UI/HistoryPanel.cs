using System.Globalization;
using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class HistoryPanel : Panel
{
    private readonly DarkGrid _grid = new() { Dock = DockStyle.Fill };

    public HistoryPanel()
    {
        BackColor = Theme.Background;
        var pad = LogicalToDeviceUnits(WindowLayout.BodyPadding);
        Padding = new Padding(pad, LogicalToDeviceUnits(12), pad, LogicalToDeviceUnits(16));
        _grid.Font = new Font(Theme.FontFamily, HistoryLayout.CellFontSize);
        _grid.DefaultCellStyle.Padding = new Padding(HistoryLayout.CellPaddingX, 0, HistoryLayout.CellPaddingX, 0);
        AddColumn("time", "Time", HistoryLayout.WidestTime);
        AddColumn("percent", "Charge", HistoryLayout.WidestCharge);
        AddColumn("remaining", "Remaining", HistoryLayout.WidestRemaining);
        AddColumn("voltage", "Voltage", HistoryLayout.WidestVoltage);
        AddColumn("ac", "AC", HistoryLayout.WidestFlag);
        AddColumn("state", "State", HistoryLayout.WidestState);
        Controls.Add(_grid);
    }

    private void AddColumn(string name, string header, string widestValue)
    {
        var textWidth = Math.Max(
            TextRenderer.MeasureText(widestValue, _grid.Font).Width,
            TextRenderer.MeasureText(header, _grid.Font).Width);
        var width = textWidth + 2 * LogicalToDeviceUnits(HistoryLayout.CellPaddingX);
        var index = _grid.Columns.Add(name, header);
        _grid.Columns[index].MinimumWidth = width;
        _grid.Columns[index].FillWeight = width;
    }

    public void ShowHistory(IReadOnlyList<BatteryReading> newestFirst)
    {
        _grid.SuspendLayout();
        _grid.Rows.Clear();
        foreach (var reading in newestFirst)
        {
            _grid.Rows.Add(
                reading.Timestamp.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
                ReadingFormat.Percent(reading.Percent),
                ReadingFormat.Mwh(reading.RemainingCapacityMwh),
                ReadingFormat.Mv(reading.VoltageMv),
                ReadingFormat.Flag(reading.PowerOnline),
                ReadingFormat.ChargeState(reading));
        }

        _grid.ResumeLayout();
    }
}
