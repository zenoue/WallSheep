using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace MonitorLayoutTool
{
    public static class DragDropHandler
    {
        [ComImport]
        [Guid("B92B56A9-8B55-4E14-9A89-0199BBB6F93B")]
        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IDesktopWallpaper
        {
            void SetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitorID, [MarshalAs(UnmanagedType.LPWStr)] string wallpaper);
            [return: MarshalAs(UnmanagedType.LPWStr)]
            string GetWallpaper([MarshalAs(UnmanagedType.LPWStr)] string monitorID);
            void GetMonitorDevicePathAt(uint monitorIndex, [Out, MarshalAs(UnmanagedType.LPWStr)] out string monitorID);
            uint GetMonitorDevicePathCount();
            void GetMonitorRECT([MarshalAs(UnmanagedType.LPWStr)] string monitorID, [Out] out RECT displayRect);
        }

        [ComImport]
        [Guid("C2CF3110-460E-4fc1-B9D0-8A1C0C9CC4BD")]
        private class DesktopWallpaper { }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        public static void SetWallpaperForScreen(Rectangle targetScreenBounds, string imagePath)
        {
            var wallpaperObj = (IDesktopWallpaper)new DesktopWallpaper();
            uint count = wallpaperObj.GetMonitorDevicePathCount();

            for (uint i = 0; i < count; i++)
            {
                wallpaperObj.GetMonitorDevicePathAt(i, out string monitorId);
                wallpaperObj.GetMonitorRECT(monitorId, out RECT rect);

                if (rect.Left == targetScreenBounds.X &&
                    rect.Top == targetScreenBounds.Y &&
                    (rect.Right - rect.Left) == targetScreenBounds.Width &&
                    (rect.Bottom - rect.Top) == targetScreenBounds.Height)
                {
                    wallpaperObj.SetWallpaper(monitorId, imagePath);
                    break;
                }
            }
        }
    }
}