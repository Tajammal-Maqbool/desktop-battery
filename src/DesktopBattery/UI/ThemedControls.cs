using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public static class ThemedControls
{
    public static RoundedButton CreateButton(string text, Color background) => new(text, background)
    {
        Font = new Font(Theme.FontFamily, 10f),
        Margin = new Padding(0, 0, 8, 0),
    };

    public static Label CreateLabel(Color color, float size = 10f, FontStyle style = FontStyle.Regular) => new()
    {
        AutoSize = true,
        ForeColor = color,
        Font = new Font(Theme.FontFamily, size, style),
    };

    public static CheckBox CreateCheckBox(string text, bool isChecked) => new()
    {
        AutoSize = true,
        Text = text,
        Checked = isChecked,
        ForeColor = Theme.Foreground,
        BackColor = Theme.Background,
        Font = new Font(Theme.FontFamily, 10f),
        FlatStyle = FlatStyle.Flat,
        Margin = new Padding(0, 0, 0, 12),
    };
}
