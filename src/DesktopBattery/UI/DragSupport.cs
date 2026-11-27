using DesktopBattery.Native;

namespace DesktopBattery.UI;

public static class DragSupport
{
    public static void MakeDragHandle(Control handle)
    {
        handle.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || handle.FindForm() is not { } form)
            {
                return;
            }

            // Hands the drag to Windows as if the caption were grabbed, which gives native snapping and WM_EXITSIZEMOVE.
            User32.ReleaseCapture();
            User32.SendMessageW(form.Handle, WindowMessages.WmNcLButtonDown, WindowMessages.HtCaption, 0);
        };
    }
}
