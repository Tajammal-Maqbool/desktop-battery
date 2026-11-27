using DesktopBattery.Constants;
using DesktopBattery.Services;
using DesktopBattery.UI;

namespace DesktopBattery;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        // A stray UI-thread exception must not kill the tray app; the next poll recovers.
        Application.ThreadException += (_, _) => { };

        using var singleInstance = new SingleInstanceService();
        if (!singleInstance.TryAcquire())
        {
            SingleInstanceService.SignalExistingInstance();
            return;
        }

        using var context = new TrayApplicationContext(
            singleInstance,
            new WmiBatteryReader(),
            JsonSettingsStore.CreateDefault(),
            new StartupRegistry(),
            startHidden: args.Contains(LaunchArguments.Startup));
        Application.Run(context);
    }
}
