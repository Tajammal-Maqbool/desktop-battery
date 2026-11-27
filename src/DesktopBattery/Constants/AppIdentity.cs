namespace DesktopBattery.Constants;

public static class AppIdentity
{
    public const string DisplayName = "Desktop Battery";
    public const string SingleInstanceMutexName = @"Local\DesktopBattery.Instance";
    public const string ShowWindowEventName = @"Local\DesktopBattery.Show";
    public const string DataFolderName = "DesktopBattery";
    public const string PositionFileName = "window-position.json";
    public const string SettingsFileName = "settings.json";
    public const string IconResourceName = "DesktopBattery.Assets.app.ico";
    public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string RunValueName = "DesktopBattery";
    public const string ReportFilePrefix = "Desktop-Battery-Report-";
}
