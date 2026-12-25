using System;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using ClipSnip.Core;
using ClipSnip.Native;

namespace ClipSnip.UI
{
    public partial class ToastWindow : Window
    {
        private readonly DispatcherTimer _timer;
        private static readonly Brush OkBrush = FreezeBrush(Color.FromRgb(0x34, 0xD3, 0x99));
        private static readonly Brush WarnBrush = FreezeBrush(Color.FromRgb(0xFB, 0xBF, 0x24));

        public ToastWindow()
        {
            InitializeComponent();

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(1650)
            };
            _timer.Tick += Timer_Tick;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);

            IntPtr hwnd = new WindowInteropHelper(this).Handle;
            int exStyle = NativeMethods.GetWindowLong(hwnd, NativeMethods.GWL_EXSTYLE);
            NativeMethods.SetWindowLong(
                hwnd,
                NativeMethods.GWL_EXSTYLE,
                exStyle | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOOLWINDOW);
        }

        public void ShowMessage(string message, bool isWarning)
        {
            _timer.Stop();
            BeginAnimation(OpacityProperty, null);

            StatusDot.Fill = isWarning ? WarnBrush : OkBrush;
            MessageText.Text = message;

            Opacity = 0;
            Show();
            UpdateLayout();
            PositionBottomRight();

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(140));
            BeginAnimation(OpacityProperty, fadeIn);

            _timer.Start();
        }

        private void PositionBottomRight()
        {
            NativeMethods.RECT work = ScreenCapture.GetCurrentMonitorWorkArea();
            DpiScale dpi = VisualTreeHelper.GetDpi(this);
            double sx = Math.Max(0.5, dpi.DpiScaleX);
            double sy = Math.Max(0.5, dpi.DpiScaleY);

            double workRight = work.Right / sx;
            double workBottom = work.Bottom / sy;

            Left = workRight - ActualWidth - 16;
            Top = workBottom - ActualHeight - 16;
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _timer.Stop();

            var fadeOut = new DoubleAnimation(Opacity, 0, TimeSpan.FromMilliseconds(260));
            fadeOut.Completed += (_, _) =>
            {
                if (!_timer.IsEnabled)
                {
                    Hide();
                }
            };
            BeginAnimation(OpacityProperty, fadeOut);
        }

        private static SolidColorBrush FreezeBrush(Color color)
        {
            var b = new SolidColorBrush(color);
            b.Freeze();
            return b;
        }
    }
}
