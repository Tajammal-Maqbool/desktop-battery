namespace DesktopBattery.Utils;

public static class ScreenPlacement
{
    public static bool IsReachable(Point location, Size size, IEnumerable<Rectangle> workingAreas, int minimumVisible)
    {
        var window = new Rectangle(location, size);
        return workingAreas.Any(area =>
        {
            var overlap = Rectangle.Intersect(area, window);
            return overlap.Width >= minimumVisible && overlap.Height >= minimumVisible;
        });
    }
}
