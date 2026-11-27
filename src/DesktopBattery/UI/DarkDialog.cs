using DesktopBattery.Constants;
using DesktopBattery.Native;

namespace DesktopBattery.UI;

public class DarkDialog : Form
{
    private readonly WindowTitleBar _titleBar;
    private readonly FlowLayoutPanel _body;
    private readonly FlowLayoutPanel _buttons;

    protected DarkDialog(string title)
    {
        Text = title;
        Icon = AppIcon.Window;
        Font = new Font(Theme.FontFamily, 10f);
        BackColor = Theme.Background;
        ForeColor = Theme.Foreground;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = false;
        TopMost = true;

        var pad = LogicalToDeviceUnits(DialogLayout.Padding);
        _titleBar = new WindowTitleBar(title)
        {
            Dock = DockStyle.Top,
            Height = LogicalToDeviceUnits(WindowLayout.TitleBarHeight),
        };
        _titleBar.CloseClicked += () => DialogResult = DialogResult.Cancel;
        _body = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(pad, pad, pad, 0),
            BackColor = Theme.Background,
        };
        _buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Height = LogicalToDeviceUnits(DialogLayout.ButtonRowHeight),
            Padding = new Padding(pad, LogicalToDeviceUnits(12), pad, 0),
            BackColor = Theme.Background,
        };

        Controls.Add(_body);
        Controls.Add(_titleBar);
        Controls.Add(_buttons);
    }

    protected int ContentWidth => LogicalToDeviceUnits(DialogLayout.Width - DialogLayout.Padding * 2);

    protected void AddText(string text, Color color, float size = 10f, FontStyle style = FontStyle.Regular)
    {
        var label = ThemedControls.CreateLabel(color, size, style);
        label.Text = text;
        label.MaximumSize = new Size(ContentWidth, 0);
        label.Margin = new Padding(0, 0, 0, LogicalToDeviceUnits(10));
        _body.Controls.Add(label);
    }

    protected void AddControl(Control control) => _body.Controls.Add(control);

    protected void AddButton(string text, DialogResult result, bool primary)
    {
        var button = ThemedControls.CreateButton(text, primary ? Theme.PrimaryBackground : Theme.ButtonBackground);
        button.Margin = new Padding(LogicalToDeviceUnits(8), 0, 0, 0);
        button.Click += (_, _) => DialogResult = result;
        _buttons.Controls.Add(button);
    }

    protected void FitHeight()
    {
        var width = LogicalToDeviceUnits(DialogLayout.Width);
        var bodyHeight = _body.GetPreferredSize(new Size(width, 0)).Height;
        ClientSize = new Size(width, _titleBar.Height + bodyHeight + _buttons.Height);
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
