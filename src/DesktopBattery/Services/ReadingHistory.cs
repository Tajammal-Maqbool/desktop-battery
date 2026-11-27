using DesktopBattery.Models;

namespace DesktopBattery.Services;

public sealed class ReadingHistory
{
    private readonly BatteryReading[] _items;
    private int _next;

    public ReadingHistory(int capacity)
    {
        _items = new BatteryReading[capacity];
    }

    public int Count { get; private set; }

    public BatteryReading? Latest => Count == 0 ? null : _items[(_next - 1 + _items.Length) % _items.Length];

    public void Add(BatteryReading reading)
    {
        _items[_next] = reading;
        _next = (_next + 1) % _items.Length;
        if (Count < _items.Length)
        {
            Count++;
        }
    }

    public IReadOnlyList<BatteryReading> NewestFirst()
    {
        var list = new List<BatteryReading>(Count);
        for (var i = 1; i <= Count; i++)
        {
            list.Add(_items[(_next - i + _items.Length) % _items.Length]);
        }

        return list;
    }
}
