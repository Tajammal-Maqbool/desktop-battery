using DesktopBattery.Constants;
using DesktopBattery.Utils;

namespace DesktopBattery.UI;

public sealed class AboutForm : DarkDialog
{
    public AboutForm()
        : base("About")
    {
        AddText(AppIdentity.DisplayName, Theme.Foreground, 13f, FontStyle.Bold);
        AddText("Version " + AppVersion.Current, Theme.Muted);
        AddText("Reads battery data from Windows (WMI and ACPI) every 5 seconds. Works on ThinkPad and other Windows laptops.", Theme.Foreground);
        AddText("Battery detection by Windows does not prove that every physical connector is secure.", Theme.Muted);
        AddText("No battery data leaves this PC. No account, no network access, no ads.", Theme.Muted);
        AddButton("OK", DialogResult.OK, primary: true);
        FitHeight();
    }
}
