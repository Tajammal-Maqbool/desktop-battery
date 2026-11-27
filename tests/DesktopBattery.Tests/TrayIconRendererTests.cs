using DesktopBattery.Tests.Fakes;
using DesktopBattery.Types;
using DesktopBattery.UI;

namespace DesktopBattery.Tests;

public class TrayIconRendererTests
{
    [Theory]
    [InlineData(16)]
    [InlineData(20)]
    [InlineData(24)]
    [InlineData(32)]
    public void Renders_every_state_at_every_size(int size)
    {
        foreach (var state in Enum.GetValues<BatteryState>())
        {
            using var bitmap = TrayIconRenderer.RenderBitmap(state, 50, pending: false, size);

            Assert.Equal(size, bitmap.Width);
            Assert.True(HasVisiblePixels(bitmap));
        }
    }

    [Fact]
    public void States_use_distinct_symbols()
    {
        var symbols = new[] { BatteryState.Detected, BatteryState.Charging, BatteryState.OnAc, BatteryState.Discharging, BatteryState.Critical, BatteryState.Unavailable }
            .Select(BatteryAppearance.SymbolFor);

        Assert.Equal(6, symbols.Distinct().Count());
    }

    [Fact]
    public void Temporary_state_shows_last_good_state_as_pending()
    {
        var snapshot = Snapshots.For(BatteryState.TemporarilyUnavailable, UnavailableReason.TelemetryMissing) with
        {
            LastGoodState = BatteryState.Charging,
        };

        Assert.Equal((BatteryState.Charging, true), BatteryAppearance.IconStateFor(snapshot));
    }

    [Fact]
    public void Icon_handle_is_usable_after_render()
    {
        using var icon = TrayIconRenderer.RenderIcon(BatteryState.Charging, 70, pending: false, 16);

        Assert.Equal(16, icon.Width);
    }

    private static bool HasVisiblePixels(Bitmap bitmap)
    {
        for (var x = 0; x < bitmap.Width; x++)
        {
            for (var y = 0; y < bitmap.Height; y++)
            {
                if (bitmap.GetPixel(x, y).A > 0)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
