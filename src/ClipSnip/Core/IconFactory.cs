using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Resources;

namespace ClipSnip.Core
{
    public static class IconFactory
    {
        public static Icon LoadTrayIcon()
        {
            try
            {
                var uri = new Uri("pack://application:,,,/Assets/ClipSnip.ico", UriKind.Absolute);
                StreamResourceInfo? info = System.Windows.Application.GetResourceStream(uri);
                if (info != null)
                {
                    using Stream stream = info.Stream;
                    return new Icon(stream, SystemInformation.SmallIconSize);
                }
            }
            catch
            {
                // Fall back to programmatically drawn icon
            }

            return CreateFallbackIcon();
        }

        private static Icon CreateFallbackIcon()
        {
            int size = Math.Max(16, SystemInformation.SmallIconSize.Width);
            using var bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using var bg = new SolidBrush(Color.FromArgb(14, 165, 233));
                g.FillEllipse(bg, 1, 1, size - 2, size - 2);
                using var pen = new Pen(Color.White, Math.Max(1.5f, size / 10f));
                float m = size * 0.28f;
                g.DrawRectangle(pen, m, m, size - 2 * m, size - 2 * m);
            }

            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using Icon temp = Icon.FromHandle(hIcon);
                return (Icon)temp.Clone();
            }
            finally
            {
                NativeMethodsDestroyIcon(hIcon);
            }
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private static void NativeMethodsDestroyIcon(IntPtr hIcon)
        {
            if (hIcon != IntPtr.Zero) DestroyIcon(hIcon);
        }
    }
}
