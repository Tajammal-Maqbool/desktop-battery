using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public sealed class ConfirmDialog : DarkDialog
{
    public ConfirmDialog(string title, string message, string confirmText, string? cancelText)
        : base(title)
    {
        AddText(message, Theme.Foreground);
        AddButton(confirmText, DialogResult.Yes, primary: true);
        if (cancelText is not null)
        {
            AddButton(cancelText, DialogResult.No, primary: false);
        }

        FitHeight();
    }
}
