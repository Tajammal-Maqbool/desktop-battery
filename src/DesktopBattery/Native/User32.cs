using System.Runtime.InteropServices;

namespace DesktopBattery.Native;

public static partial class User32
{
    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool ReleaseCapture();

    [LibraryImport("user32.dll")]
    public static partial nint SendMessageW(nint hWnd, int msg, nint wParam, nint lParam);
}
