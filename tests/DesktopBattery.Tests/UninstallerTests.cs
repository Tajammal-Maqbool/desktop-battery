using DesktopBattery.Services;
using DesktopBattery.Tests.Fakes;

namespace DesktopBattery.Tests;

public class UninstallerTests
{
    [Fact]
    public void Removes_startup_and_data_folder()
    {
        var folder = Path.Combine(Path.GetTempPath(), "bm-uninstall-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        File.WriteAllText(Path.Combine(folder, "settings.json"), "{}");
        var startup = new FakeStartupRegistration { Enabled = true };

        var problems = Uninstaller.Run(startup, folder);

        Assert.Empty(problems);
        Assert.False(startup.Enabled);
        Assert.False(Directory.Exists(folder));
    }

    [Fact]
    public void Missing_folder_is_not_a_problem()
    {
        var problems = Uninstaller.Run(new FakeStartupRegistration(), Path.Combine(Path.GetTempPath(), "bm-missing-" + Guid.NewGuid().ToString("N")));

        Assert.Empty(problems);
    }

    [Fact]
    public void Startup_failure_is_reported_and_folder_still_removed()
    {
        var folder = Path.Combine(Path.GetTempPath(), "bm-uninstall-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        var startup = new FakeStartupRegistration { DisableFailure = new UnauthorizedAccessException("denied") };

        var problems = Uninstaller.Run(startup, folder);

        Assert.Single(problems);
        Assert.False(Directory.Exists(folder));
    }
}
