using System.Text.Json;
using DesktopBattery.Constants;
using DesktopBattery.Interfaces;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.Services;

public sealed class JsonSettingsStore : ISettingsStore
{
    private readonly string _path;

    public JsonSettingsStore(string path)
    {
        _path = path;
    }

    public static JsonSettingsStore CreateDefault() =>
        new(Path.Combine(AppPaths.DataFolder, AppIdentity.SettingsFileName));

    public AppSettings Load()
    {
        try
        {
            using var stream = File.OpenRead(_path);
            return JsonSerializer.Deserialize<AppSettings>(stream) ?? new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return new AppSettings();
        }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var tempPath = _path + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(settings));
        File.Move(tempPath, _path, overwrite: true);
    }
}
