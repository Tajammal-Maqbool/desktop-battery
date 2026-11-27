using System.Text.Json;
using DesktopBattery.Constants;
using DesktopBattery.Interfaces;
using DesktopBattery.Models;
using DesktopBattery.Utils;

namespace DesktopBattery.Services;

public sealed class JsonPositionStore : IPositionStore
{
    private readonly string _path;

    public JsonPositionStore(string path)
    {
        _path = path;
    }

    public static JsonPositionStore CreateDefault() =>
        new(Path.Combine(AppPaths.DataFolder, AppIdentity.PositionFileName));

    public WindowPosition? Load()
    {
        try
        {
            using var stream = File.OpenRead(_path);
            return JsonSerializer.Deserialize<WindowPosition>(stream);
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    public void Save(WindowPosition position)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var tempPath = _path + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(position));
        File.Move(tempPath, _path, overwrite: true);
    }
}
