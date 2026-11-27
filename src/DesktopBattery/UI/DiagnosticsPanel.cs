using DesktopBattery.Constants;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class DiagnosticsPanel : FlowLayoutPanel
{
    private readonly int _contentWidth;
    private readonly FlowLayoutPanel _findings;
    private readonly Label _testStatus = ThemedControls.CreateLabel(Theme.Foreground);
    private readonly RoundedButton _startTest = ThemedControls.CreateButton("Start 10-minute test", Theme.ButtonBackground);
    private readonly RoundedButton _saveReport = ThemedControls.CreateButton("Save report", Theme.PrimaryBackground);
    private IReadOnlyList<Diagnosis> _shown = Array.Empty<Diagnosis>();

    public DiagnosticsPanel(int contentWidth)
    {
        _contentWidth = contentWidth;
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        BackColor = Theme.Background;
        var pad = LogicalToDeviceUnits(WindowLayout.BodyPadding);
        Padding = new Padding(pad, LogicalToDeviceUnits(12), pad, LogicalToDeviceUnits(16));

        _findings = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            BackColor = Theme.Background,
            Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(12)),
        };
        Controls.Add(_findings);

        Controls.Add(CreateLabel("10-minute discharge test", Theme.Foreground, 11f, FontStyle.Bold));
        _testStatus.MaximumSize = new Size(contentWidth, 0);
        _testStatus.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(12));
        _testStatus.Text = DischargeTestText.Idle;
        Controls.Add(_testStatus);

        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, BackColor = Theme.Background, Margin = new Padding(0) };
        buttons.Controls.Add(_startTest);
        buttons.Controls.Add(_saveReport);
        Controls.Add(buttons);

        _startTest.Click += (_, _) => StartTestRequested?.Invoke();
        _saveReport.Click += (_, _) => SaveReportRequested?.Invoke();
    }

    public event Action? StartTestRequested;

    public event Action? SaveReportRequested;

    public void ShowDiagnoses(IReadOnlyList<Diagnosis> diagnoses)
    {
        if (diagnoses.SequenceEqual(_shown))
        {
            return;
        }

        _shown = diagnoses;
        _findings.SuspendLayout();
        foreach (var control in _findings.Controls.Cast<Control>().ToList())
        {
            var font = control.Font;
            control.Dispose();
            font.Dispose();
        }

        foreach (var diagnosis in diagnoses)
        {
            _findings.Controls.Add(CreateLabel(diagnosis.Title, Theme.Foreground, 11f, FontStyle.Bold));
            _findings.Controls.Add(CreateLabel(diagnosis.Message, Theme.Foreground, 10f, FontStyle.Regular));
            var next = CreateLabel("Next step: " + diagnosis.NextStep, Theme.Muted, 10f, FontStyle.Regular);
            next.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(14));
            _findings.Controls.Add(next);
        }

        _findings.ResumeLayout();
    }

    public void ShowTest(string text, bool canStart)
    {
        _testStatus.Text = text;
        _startTest.Enabled = canStart;
    }

    private Label CreateLabel(string text, Color color, float size, FontStyle style)
    {
        var label = ThemedControls.CreateLabel(color, size, style);
        label.Text = text;
        label.MaximumSize = new Size(_contentWidth, 0);
        label.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(4));
        return label;
    }
}
