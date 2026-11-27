using DesktopBattery.Constants;
using DesktopBattery.Services;
using DesktopBattery.Utils;
using Microsoft.Win32;

namespace DesktopBattery.Tests;

public sealed class StartupRegistryTests : IDisposable
{
    private const string TestValueName = "DesktopBattery.Test";
    private const string Command = "\"C:\\Apps\\DesktopBattery.exe\" --startup";

    [Fact]
    public void Command_quotes_path_and_adds_startup_flag() =>
        Assert.Equal(Command, StartupCommand.Build(@"C:\Apps\DesktopBattery.exe"));

    [Fact]
    public void Enable_and_disable_change_the_run_value()
    {
        var registry = new StartupRegistry(Command, TestValueName);

        registry.Enable();
        Assert.True(registry.IsEnabled());
        using (var key = Registry.CurrentUser.OpenSubKey(AppIdentity.RunKeyPath))
        {
            Assert.Equal(Command, key!.GetValue(TestValueName));
        }

        registry.Disable();
        Assert.False(registry.IsEnabled());
        registry.Disable();
    }

    public void Dispose()
    {
        using var key = Registry.CurrentUser.OpenSubKey(AppIdentity.RunKeyPath, writable: true);
        key?.DeleteValue(TestValueName, throwOnMissingValue: false);
    }
}
