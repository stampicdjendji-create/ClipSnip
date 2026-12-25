using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ClipSnip.Native;

namespace ClipSnip.Core
{
    public sealed class CapturedScreen
    {
        public CapturedScreen(BitmapSource image, int virtualLeft, int virtualTop, int pixelWidth, int pixelHeight)
        {
            Image = image;
            VirtualLeft = virtualLeft;
            VirtualTop = virtualTop;
            PixelWidth = pixelWidth;
            PixelHeight = pixelHeight;
        }

        public BitmapSource Image { get; }
        public int VirtualLeft { get; }
        public int VirtualTop { get; }
        public int PixelWidth { get; }
        public int PixelHeight { get; }

        public BitmapSource Crop(Int32Rect pixelRect)
        {
            int x = Math.Max(0, Math.Min(pixelRect.X, PixelWidth - 1));
            int y = Math.Max(0, Math.Min(pixelRect.Y, PixelHeight - 1));
            int w = Math.Max(1, Math.Min(pixelRect.Width, PixelWidth - x));
            int h = Math.Max(1, Math.Min(pixelRect.Height, PixelHeight - y));

            var cropped = new CroppedBitmap(Image, new Int32Rect(x, y, w, h));
            var bgr = new FormatConvertedBitmap(cropped, PixelFormats.Bgr32, null, 0);
            bgr.Freeze();
            return bgr;
        }
    }

    public static class ScreenCapture
    {
        public static CapturedScreen CaptureVirtualScreen()
        {
            int left = NativeMethods.GetSystemMetrics(NativeMethods.SM_XVIRTUALSCREEN);
            int top = NativeMethods.GetSystemMetrics(NativeMethods.SM_YVIRTUALSCREEN);
            int width = NativeMethods.GetSystemMetrics(NativeMethods.SM_CXVIRTUALSCREEN);
            int height = NativeMethods.GetSystemMetrics(NativeMethods.SM_CYVIRTUALSCREEN);

            if (width <= 0 || height <= 0)
            {
                throw new InvalidOperationException(Strings.ErrScreenSize);
            }

            IntPtr screenDc = IntPtr.Zero;
            IntPtr memDc = IntPtr.Zero;
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldObj = IntPtr.Zero;

            try
            {
                screenDc = NativeMethods.GetDC(IntPtr.Zero);
                if (screenDc == IntPtr.Zero)
                {
                    throw new InvalidOperationException(Strings.ErrScreenDc);
                }

                memDc = NativeMethods.CreateCompatibleDC(screenDc);
                hBitmap = NativeMethods.CreateCompatibleBitmap(screenDc, width, height);
                if (memDc == IntPtr.Zero || hBitmap == IntPtr.Zero)
                {
                    throw new InvalidOperationException(Strings.ErrMemBitmap);
                }

                oldObj = NativeMethods.SelectObject(memDc, hBitmap);
                bool ok = NativeMethods.BitBlt(
                    memDc, 0, 0, width, height,
                    screenDc, left, top,
                    NativeMethods.SRCCOPY | NativeMethods.CAPTUREBLT);

                if (!ok)
                {
                    throw new InvalidOperationException(Strings.ErrBitBlt);
                }

                BitmapSource raw = Imaging.CreateBitmapSourceFromHBitmap(
                    hBitmap,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());

                // Force opaque Bgr32 so alpha channel quirks from layered windows never turn black
                var bgr = new FormatConvertedBitmap(raw, PixelFormats.Bgr32, null, 0);
                bgr.Freeze();

                return new CapturedScreen(bgr, left, top, width, height);
            }
            finally
            {
                if (oldObj != IntPtr.Zero && memDc != IntPtr.Zero)
                {
                    NativeMethods.SelectObject(memDc, oldObj);
                }

                if (hBitmap != IntPtr.Zero)
                {
                    NativeMethods.DeleteObject(hBitmap);
                }

                if (memDc != IntPtr.Zero)
                {
                    NativeMethods.DeleteDC(memDc);
                }

                if (screenDc != IntPtr.Zero)
                {
                    NativeMethods.ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
        }

        public static BitmapSource CreateThumbnail(BitmapSource source, int maxWidth, int maxHeight)
        {
            double scale = Math.Min(1.0, Math.Min((double)maxWidth / source.PixelWidth, (double)maxHeight / source.PixelHeight));
            int targetW = Math.Max(1, (int)Math.Round(source.PixelWidth * scale));
            int targetH = Math.Max(1, (int)Math.Round(source.PixelHeight * scale));

            var visual = new DrawingVisual();
            RenderOptions.SetBitmapScalingMode(visual, BitmapScalingMode.HighQuality);
            using (DrawingContext dc = visual.RenderOpen())
            {
                dc.DrawImage(source, new Rect(0, 0, targetW, targetH));
            }

            var rtb = new RenderTargetBitmap(targetW, targetH, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(visual);
            rtb.Freeze();
            return rtb;
        }

        internal static NativeMethods.RECT GetCurrentMonitorBounds()
        {
            NativeMethods.GetCursorPos(out NativeMethods.POINT pt);
            IntPtr hMon = NativeMethods.MonitorFromPoint(pt, NativeMethods.MONITOR_DEFAULTTONEAREST);
            var info = new NativeMethods.MONITORINFO
            {
                cbSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(NativeMethods.MONITORINFO))
            };

            if (NativeMethods.GetMonitorInfo(hMon, ref info))
            {
                return info.rcMonitor;
            }

            return new NativeMethods.RECT
            {
                Left = NativeMethods.GetSystemMetrics(NativeMethods.SM_XVIRTUALSCREEN),
                Top = NativeMethods.GetSystemMetrics(NativeMethods.SM_YVIRTUALSCREEN),
                Right = NativeMethods.GetSystemMetrics(NativeMethods.SM_XVIRTUALSCREEN) + NativeMethods.GetSystemMetrics(NativeMethods.SM_CXVIRTUALSCREEN),
                Bottom = NativeMethods.GetSystemMetrics(NativeMethods.SM_YVIRTUALSCREEN) + NativeMethods.GetSystemMetrics(NativeMethods.SM_CYVIRTUALSCREEN)
            };
        }

        internal static NativeMethods.RECT GetCurrentMonitorWorkArea()
        {
            NativeMethods.GetCursorPos(out NativeMethods.POINT pt);
            IntPtr hMon = NativeMethods.MonitorFromPoint(pt, NativeMethods.MONITOR_DEFAULTTONEAREST);
            var info = new NativeMethods.MONITORINFO
            {
                cbSize = System.Runtime.InteropServices.Marshal.SizeOf(typeof(NativeMethods.MONITORINFO))
            };

            if (NativeMethods.GetMonitorInfo(hMon, ref info))
            {
                return info.rcWork;
            }

            return GetCurrentMonitorBounds();
        }
    }
}
