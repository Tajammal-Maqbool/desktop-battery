using DesktopBattery.Constants;
using DesktopBattery.Interfaces;
using DesktopBattery.Utils;
using Microsoft.Win32;

namespace DesktopBattery.Services;

public sealed class StartupRegistry : IStartupRegistration
{
    private readonly string _command;
    private readonly string _valueName;

    public StartupRegistry()
        : this(
            StartupCommand.Build(Environment.ProcessPath ?? throw new InvalidOperationException("Process path is unknown.")),
            AppIdentity.RunValueName)
    {
    }

    public StartupRegistry(string command, string valueName)
    {
        _command = command;
        _valueName = valueName;
    }

    public bool IsEnabled()
    {
        using var key = Registry.CurrentUser.OpenSubKey(AppIdentity.RunKeyPath);
        return key?.GetValue(_valueName) is string;
    }

    public void Enable()
    {
        using var key = Registry.CurrentUser.CreateSubKey(AppIdentity.RunKeyPath);
        key.SetValue(_valueName, _command, RegistryValueKind.String);
    }

    public void Disable()
    {
        using var key = Registry.CurrentUser.OpenSubKey(AppIdentity.RunKeyPath, writable: true);
        key?.DeleteValue(_valueName, throwOnMissingValue: false);
    }
}
