using DesktopBattery.Models;
using DesktopBattery.Services;

namespace DesktopBattery.Tests;

public sealed class JsonSettingsStoreTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "bm-settings-" + Guid.NewGuid().ToString("N"));

    private string FilePath => Path.Combine(_folder, "settings.json");

    [Fact]
    public void Missing_file_gives_defaults()
    {
        var settings = new JsonSettingsStore(FilePath).Load();

        Assert.True(settings.NonCriticalNotifications);
        Assert.False(settings.FirstRunDone);
    }

    [Fact]
    public void Save_then_load_round_trips()
    {
        var store = new JsonSettingsStore(FilePath);

        store.Save(new AppSettings { NonCriticalNotifications = false, FirstRunDone = true });

        Assert.Equal(new AppSettings { NonCriticalNotifications = false, FirstRunDone = true }, store.Load());
    }

    [Fact]
    public void Corrupt_file_gives_defaults()
    {
        Directory.CreateDirectory(_folder);
        File.WriteAllText(FilePath, "{ not json");

        Assert.Equal(new AppSettings(), new JsonSettingsStore(FilePath).Load());
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }
}
