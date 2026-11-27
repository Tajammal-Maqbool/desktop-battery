using System.Runtime.InteropServices;

namespace DesktopBattery.Native;

internal static partial class IconHandles
{
    [LibraryImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DestroyIcon(IntPtr handle);
}
