using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ClipSnip.Core
{
    public static class ClipboardHelper
    {
        private const int MaxRetries = 6;
        private const int RetryDelayMs = 40;

        /// <summary>
        /// Copies an in-memory BitmapSource to the Windows clipboard in both
        /// Bitmap (DIB/CF_BITMAP) and PNG formats for broad app compatibility.
        /// Never touches disk.
        /// </summary>
        public static bool TryCopyImage(BitmapSource source)
        {
            if (source == null) return false;

            BitmapSource bgr = source.Format == PixelFormats.Bgr32
                ? source
                : new FormatConvertedBitmap(source, PixelFormats.Bgr32, null, 0);

            byte[] pngBytes = EncodePngBytes(bgr);

            using Bitmap gdiBitmap = ToGdiBitmap(bgr);

            for (int attempt = 0; attempt < MaxRetries; attempt++)
            {
                try
                {
                    var data = new System.Windows.Forms.DataObject();
                    data.SetImage(gdiBitmap);

                    using (var pngStream = new MemoryStream(pngBytes))
                    {
                        data.SetData("PNG", false, pngStream);
                        System.Windows.Forms.Clipboard.SetDataObject(data, true);
                    }

                    return true;
                }
                catch (ExternalException)
                {
                    Thread.Sleep(RetryDelayMs);
                }
            }

            // Final fallback via WPF clipboard API
            try
            {
                System.Windows.Clipboard.SetImage(bgr);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static byte[] EncodePngBytes(BitmapSource source)
        {
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(source));
            using var ms = new MemoryStream();
            encoder.Save(ms);
            return ms.ToArray();
        }

        private static Bitmap ToGdiBitmap(BitmapSource source)
        {
            int width = source.PixelWidth;
            int height = source.PixelHeight;
            var bitmap = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format24bppRgb);

            BitmapData? data = null;
            try
            {
                BitmapSource bgr24 = source.Format == PixelFormats.Bgr24
                    ? source
                    : new FormatConvertedBitmap(source, PixelFormats.Bgr24, null, 0);

                data = bitmap.LockBits(
                    new Rectangle(0, 0, width, height),
                    ImageLockMode.WriteOnly,
                    System.Drawing.Imaging.PixelFormat.Format24bppRgb);

                bgr24.CopyPixels(
                    System.Windows.Int32Rect.Empty,
                    data.Scan0,
                    data.Stride * height,
                    data.Stride);
            }
            finally
            {
                if (data != null)
                {
                    bitmap.UnlockBits(data);
                }
            }

            return bitmap;
        }
    }
}
