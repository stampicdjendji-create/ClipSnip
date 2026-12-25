using System;
using System.Windows.Media.Imaging;

namespace ClipSnip.Core
{
    public sealed class HistoryItem
    {
        public HistoryItem(BitmapSource image, BitmapSource thumbnail, DateTime capturedAt)
        {
            Id = Guid.NewGuid();
            Image = image ?? throw new ArgumentNullException(nameof(image));
            Thumbnail = thumbnail ?? throw new ArgumentNullException(nameof(thumbnail));
            Width = image.PixelWidth;
            Height = image.PixelHeight;
            CapturedAt = capturedAt;
        }

        public Guid Id { get; }
        public BitmapSource Image { get; }
        public BitmapSource Thumbnail { get; }
        public int Width { get; }
        public int Height { get; }
        public DateTime CapturedAt { get; }

        public string ResolutionText => $"{Width} × {Height}";
        public string TimeText => CapturedAt.ToString("HH:mm:ss");
    }
}
