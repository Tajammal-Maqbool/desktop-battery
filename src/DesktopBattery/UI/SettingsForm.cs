namespace DesktopBattery.UI;

public sealed class SettingsForm : DarkDialog
{
    private readonly CheckBox _startWithWindows;
    private readonly CheckBox _nonCritical;

    public SettingsForm(bool startWithWindows, bool nonCriticalNotifications)
        : base("Settings")
    {
        _startWithWindows = ThemedControls.CreateCheckBox("Start with Windows", startWithWindows);
        _nonCritical = ThemedControls.CreateCheckBox("Show non-critical notifications", nonCriticalNotifications);
        _nonCritical.MaximumSize = new Size(ContentWidth, 0);
        AddControl(_startWithWindows);
        AddControl(_nonCritical);
        AddButton("Save", DialogResult.OK, primary: true);
        AddButton("Cancel", DialogResult.Cancel, primary: false);
        FitHeight();
    }

    public bool StartWithWindows => _startWithWindows.Checked;

    public bool NonCriticalNotifications => _nonCritical.Checked;
}
