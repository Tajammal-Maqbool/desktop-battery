using DesktopBattery.Constants;
using DesktopBattery.Native;

namespace DesktopBattery.UI;

public sealed class ToastForm : Form
{
    private readonly System.Windows.Forms.Timer _lifetime = new() { Interval = ToastLayout.DisplayMilliseconds };
    private readonly Image _iconImage;
    private readonly Font _titleFont = new(Theme.FontFamily, 10f, FontStyle.Bold);
    private readonly Font _messageFont = new(Theme.FontFamily, 9.5f);

    public ToastForm(string title, string message, Color accent)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        BackColor = Theme.Background;
        Cursor = Cursors.Hand;

        var pad = LogicalToDeviceUnits(ToastLayout.Padding);
        var textLeft = pad + LogicalToDeviceUnits(28);
        var textWidth = LogicalToDeviceUnits(ToastLayout.Width) - textLeft - pad;

        using (var sized = new Icon(AppIcon.Window, LogicalToDeviceUnits(20), LogicalToDeviceUnits(20)))
        {
            _iconImage = sized.ToBitmap();
        }

        var icon = new PictureBox
        {
            Image = _iconImage,
            SizeMode = PictureBoxSizeMode.CenterImage,
            Size = new Size(LogicalToDeviceUnits(20), LogicalToDeviceUnits(20)),
            Location = new Point(pad, pad),
        };
        var titleLabel = new Label
        {
            AutoSize = true,
            Text = title,
            ForeColor = accent,
            Font = _titleFont,
            Location = new Point(textLeft, pad),
        };
        var messageLabel = new Label
        {
            AutoSize = true,
            MaximumSize = new Size(textWidth, 0),
            Text = message,
            ForeColor = Theme.Muted,
            Font = _messageFont,
            Location = new Point(textLeft, pad + titleLabel.PreferredHeight + LogicalToDeviceUnits(4)),
        };

        Controls.Add(icon);
        Controls.Add(titleLabel);
        Controls.Add(messageLabel);
        foreach (Control control in Controls)
        {
            control.Click += (_, _) => OnToastClicked();
        }

        Click += (_, _) => OnToastClicked();
        ClientSize = new Size(LogicalToDeviceUnits(ToastLayout.Width), messageLabel.Top + messageLabel.PreferredHeight + pad);
        _lifetime.Tick += (_, _) => Close();
    }

    public event Action? Clicked;

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= WindowMessages.WsExTopmost | WindowMessages.WsExToolWindow | WindowMessages.WsExNoActivate;
            return cp;
        }
    }

    public void ShowNearTray()
    {
        var area = Screen.PrimaryScreen?.WorkingArea ?? Screen.GetWorkingArea(Point.Empty);
        var margin = LogicalToDeviceUnits(ToastLayout.ScreenMargin);
        Location = new Point(area.Right - Width - margin, area.Bottom - Height - margin);
        Show();
        _lifetime.Start();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        var corners = Dwmapi.RoundCorners;
        var border = ColorTranslator.ToWin32(Theme.WindowBorder);
        Dwmapi.DwmSetWindowAttribute(Handle, Dwmapi.WindowCornerPreference, ref corners, sizeof(int));
        Dwmapi.DwmSetWindowAttribute(Handle, Dwmapi.BorderColor, ref border, sizeof(int));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _lifetime.Dispose();
            _iconImage.Dispose();
            _titleFont.Dispose();
            _messageFont.Dispose();
        }

        base.Dispose(disposing);
    }

    private void OnToastClicked()
    {
        Clicked?.Invoke();
        Close();
    }
}
