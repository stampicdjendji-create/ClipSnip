using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ClipSnip.Core;
using ClipSnip.Native;

namespace ClipSnip.UI
{
    public partial class OverlayWindow : Window
    {
        private readonly CapturedScreen _screen;
        private readonly NativeMethods.RECT _initialMonitor;
        private Point _startPoint;
        private Rect _selectionRect;
        private bool _isDragging;

        public BitmapSource? SelectedImage { get; private set; }

        public OverlayWindow(CapturedScreen screen)
        {
            InitializeComponent();
            _screen = screen ?? throw new ArgumentNullException(nameof(screen));
            _initialMonitor = ScreenCapture.GetCurrentMonitorBounds();

            ScreenImage.Source = _screen.Image;
            HintText.Text = Strings.OverlayHint;

            Loaded += OverlayWindow_Loaded;
            SizeChanged += (_, _) => UpdateScrimAndHint();
            Closed += (_, _) => ScreenImage.Source = null;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            NativeMethods.SetWindowPos(
                hwnd,
                NativeMethods.HWND_TOPMOST,
                _screen.VirtualLeft,
                _screen.VirtualTop,
                _screen.PixelWidth,
                _screen.PixelHeight,
                NativeMethods.SWP_SHOWWINDOW);

            NativeMethods.SetForegroundWindow(hwnd);
        }

        private void OverlayWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Activate();
            Focus();
            UpdateScrimAndHint();
        }

        private void UpdateScrimAndHint()
        {
            double w = ActualWidth;
            double h = ActualHeight;
            if (w <= 0 || h <= 0) return;

            UpdateScrim();
            PositionHintBanner(w, h);
        }

        private void PositionHintBanner(double overlayW, double overlayH)
        {
            double scaleX = overlayW / _screen.PixelWidth;
            double scaleY = overlayH / _screen.PixelHeight;

            double monLeftDip = (_initialMonitor.Left - _screen.VirtualLeft) * scaleX;
            double monTopDip = (_initialMonitor.Top - _screen.VirtualTop) * scaleY;
            double monWidthDip = _initialMonitor.Width * scaleX;

            HintBanner.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
            double bannerW = HintBanner.DesiredSize.Width;

            double left = monLeftDip + (monWidthDip - bannerW) / 2.0;
            double top = monTopDip + 22;

            left = Math.Max(12, Math.Min(left, overlayW - bannerW - 12));
            top = Math.Max(12, Math.Min(top, overlayH - 48));

            Canvas.SetLeft(HintBanner, left);
            Canvas.SetTop(HintBanner, top);
        }

        private void UpdateScrim()
        {
            var full = new RectangleGeometry(new Rect(0, 0, ActualWidth, ActualHeight));
            if (_selectionRect.Width > 0 && _selectionRect.Height > 0)
            {
                var hole = new RectangleGeometry(_selectionRect);
                ScrimPath.Data = new CombinedGeometry(GeometryCombineMode.Exclude, full, hole);
            }
            else
            {
                ScrimPath.Data = full;
            }
        }

        private void UpdateSelectionVisuals()
        {
            bool visible = _selectionRect.Width >= 2 && _selectionRect.Height >= 2;
            var state = visible ? Visibility.Visible : Visibility.Collapsed;

            SelectionBorder.Visibility = state;
            HandleTL.Visibility = state;
            HandleTR.Visibility = state;
            HandleBL.Visibility = state;
            HandleBR.Visibility = state;
            SizeBadge.Visibility = state;

            if (!visible)
            {
                UpdateScrim();
                return;
            }

            double x = _selectionRect.X;
            double y = _selectionRect.Y;
            double w = _selectionRect.Width;
            double h = _selectionRect.Height;

            Canvas.SetLeft(SelectionBorder, x);
            Canvas.SetTop(SelectionBorder, y);
            SelectionBorder.Width = w;
            SelectionBorder.Height = h;

            const double hs = 4.0;
            Canvas.SetLeft(HandleTL, x - hs); Canvas.SetTop(HandleTL, y - hs);
            Canvas.SetLeft(HandleTR, x + w - hs); Canvas.SetTop(HandleTR, y - hs);
            Canvas.SetLeft(HandleBL, x - hs); Canvas.SetTop(HandleBL, y + h - hs);
            Canvas.SetLeft(HandleBR, x + w - hs); Canvas.SetTop(HandleBR, y + h - hs);

            Int32Rect pxRect = ToPixelRect(_selectionRect);
            SizeText.Text = $"{pxRect.Width} × {pxRect.Height} px";
            SizeBadge.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));

            double badgeW = SizeBadge.DesiredSize.Width;
            double badgeH = SizeBadge.DesiredSize.Height;

            double badgeX = x;
            double badgeY = y - badgeH - 8;
            if (badgeY < 6)
            {
                badgeY = (y + h + badgeH + 8 <= ActualHeight) ? y + h + 8 : y + 8;
            }
            if (badgeX + badgeW > ActualWidth - 6)
            {
                badgeX = Math.Max(6, ActualWidth - badgeW - 6);
            }

            Canvas.SetLeft(SizeBadge, badgeX);
            Canvas.SetTop(SizeBadge, badgeY);

            UpdateScrim();
        }

        private Int32Rect ToPixelRect(Rect dipRect)
        {
            double scaleX = _screen.PixelWidth / Math.Max(1.0, ActualWidth);
            double scaleY = _screen.PixelHeight / Math.Max(1.0, ActualHeight);

            int x = (int)Math.Round(dipRect.X * scaleX);
            int y = (int)Math.Round(dipRect.Y * scaleY);
            int w = Math.Max(1, (int)Math.Round(dipRect.Width * scaleX));
            int h = Math.Max(1, (int)Math.Round(dipRect.Height * scaleY));

            return new Int32Rect(x, y, w, h);
        }

        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                CaptureCurrentMonitor();
                return;
            }

            _startPoint = e.GetPosition(OverlayCanvas);
            _selectionRect = new Rect(_startPoint, _startPoint);
            _isDragging = true;
            HintBanner.Visibility = Visibility.Collapsed;
            OverlayCanvas.CaptureMouse();
            UpdateSelectionVisuals();
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging) return;

            Point current = e.GetPosition(OverlayCanvas);
            double x = Math.Max(0, Math.Min(_startPoint.X, current.X));
            double y = Math.Max(0, Math.Min(_startPoint.Y, current.Y));
            double right = Math.Min(ActualWidth, Math.Max(_startPoint.X, current.X));
            double bottom = Math.Min(ActualHeight, Math.Max(_startPoint.Y, current.Y));

            _selectionRect = new Rect(x, y, Math.Max(0, right - x), Math.Max(0, bottom - y));
            UpdateSelectionVisuals();
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (!_isDragging) return;

            _isDragging = false;
            OverlayCanvas.ReleaseMouseCapture();

            if (_selectionRect.Width >= 4 && _selectionRect.Height >= 4)
            {
                Int32Rect pixelRect = ToPixelRect(_selectionRect);
                SelectedImage = _screen.Crop(pixelRect);
                DialogResult = true;
                Close();
            }
            else
            {
                // Ignore accidental tiny clicks; keep overlay open
                _selectionRect = Rect.Empty;
                HintBanner.Visibility = Visibility.Visible;
                UpdateSelectionVisuals();
            }
        }

        private void Canvas_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            Cancel();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Cancel();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter || e.Key == Key.Space)
            {
                CaptureCurrentMonitor();
                e.Handled = true;
            }
        }

        private void CaptureCurrentMonitor()
        {
            if (_isDragging)
            {
                _isDragging = false;
                OverlayCanvas.ReleaseMouseCapture();
            }

            NativeMethods.RECT mon = ScreenCapture.GetCurrentMonitorBounds();
            var pixelRect = new Int32Rect(
                mon.Left - _screen.VirtualLeft,
                mon.Top - _screen.VirtualTop,
                mon.Width,
                mon.Height);

            SelectedImage = _screen.Crop(pixelRect);
            DialogResult = true;
            Close();
        }

        private void Cancel()
        {
            if (_isDragging)
            {
                _isDragging = false;
                OverlayCanvas.ReleaseMouseCapture();
            }

            SelectedImage = null;
            DialogResult = false;
            Close();
        }
    }
}
