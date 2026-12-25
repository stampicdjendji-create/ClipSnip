using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ClipSnip.Core;
using ClipSnip.Native;

namespace ClipSnip.UI
{
    public partial class HistoryWindow : Window
    {
        private readonly HistoryStore _store;
        private readonly Action<HistoryItem> _onCopyItem;
        private readonly Action _onNewCapture;

        private readonly List<Border> _cardBorders = new List<Border>();
        private IReadOnlyList<HistoryItem> _snapshot = Array.Empty<HistoryItem>();
        private int _selectedIndex;
        private double _cardWidth = 212;
        private bool _suppressDeactivateClose;

        private static readonly Brush CardNormalBg = FreezeBrush(Color.FromRgb(0x20, 0x24, 0x2E));
        private static readonly Brush CardNormalBorder = FreezeBrush(Color.FromArgb(0x2E, 0xFF, 0xFF, 0xFF));
        private static readonly Brush CardHoverBorder = FreezeBrush(Color.FromRgb(0x38, 0xBD, 0xF8));
        private static readonly Brush CardSelectedBg = FreezeBrush(Color.FromRgb(0x23, 0x2B, 0x3A));
        private static readonly Brush ThumbBg = FreezeBrush(Color.FromRgb(0x0E, 0x10, 0x15));
        private static readonly Brush AccentBlue = FreezeBrush(Color.FromRgb(0x0E, 0xA5, 0xE9));
        private static readonly Brush BadgeMutedBg = FreezeBrush(Color.FromArgb(0xCC, 0x11, 0x18, 0x27));
        private static readonly Brush DeleteHoverBg = FreezeBrush(Color.FromArgb(0xDD, 0xDC, 0x26, 0x26));
        private static readonly Brush TextPrimary = FreezeBrush(Color.FromRgb(0xF3, 0xF4, 0xF6));
        private static readonly Brush TextSecondary = FreezeBrush(Color.FromRgb(0x9C, 0xA3, 0xAF));
        private static readonly Brush CopiedGreen = FreezeBrush(Color.FromRgb(0x34, 0xD3, 0x99));

        public HistoryWindow(HistoryStore store, Action<HistoryItem> onCopyItem, Action onNewCapture)
        {
            InitializeComponent();
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _onCopyItem = onCopyItem ?? throw new ArgumentNullException(nameof(onCopyItem));
            _onNewCapture = onNewCapture ?? throw new ArgumentNullException(nameof(onNewCapture));

            Title = Strings.HistoryWindowTitle;
            HeaderTitle.Text = Strings.HistoryHeader;
            HeaderBadge.Text = Strings.HistoryBadge;
            NewCaptureButton.Content = Strings.HistoryNewCaptureBtn;
            ClearButton.Content = Strings.HistoryClearBtn;
            CloseButton.ToolTip = Strings.HistoryCloseTip;
            EmptyTitle.Text = Strings.HistoryEmptyTitle;
            EmptyDesc.Text = Strings.HistoryEmptyDesc("Alt + Shift + Z");
            FooterHint.Text = Strings.HistoryFooter;
        }

        public void ShowAndFocus()
        {
            _selectedIndex = 0;

            // Show with Opacity=0 first so VisualTreeHelper.GetDpi returns the real monitor DPI
            _suppressDeactivateClose = true;
            Opacity = 0;
            Show();
            ComputeResponsiveCardWidth();
            RefreshItems();
            UpdateLayout();
            PositionOnActiveMonitor();
            Opacity = 1;

            IntPtr hwnd = new System.Windows.Interop.WindowInteropHelper(this).Handle;
            if (hwnd != IntPtr.Zero)
            {
                NativeMethods.SetForegroundWindow(hwnd);
            }
            Activate();
            Focus();
            _suppressDeactivateClose = false;
        }

        public void RefreshItems()
        {
            _snapshot = _store.Snapshot();
            int count = _snapshot.Count;

            CountText.Text = $"{count}/{HistoryStore.MaxItems}";
            ClearButton.IsEnabled = count > 0;
            ClearButton.Opacity = count > 0 ? 1.0 : 0.45;

            CardsPanel.Children.Clear();
            _cardBorders.Clear();

            if (count == 0)
            {
                CardsPanel.Visibility = Visibility.Collapsed;
                EmptyState.Visibility = Visibility.Visible;
                _selectedIndex = -1;
                return;
            }

            CardsPanel.Visibility = Visibility.Visible;
            EmptyState.Visibility = Visibility.Collapsed;

            if (_selectedIndex < 0 || _selectedIndex >= count)
            {
                _selectedIndex = 0;
            }

            Guid? lastCopiedId = _store.LastCopiedId;

            for (int i = 0; i < count; i++)
            {
                int index = i;
                HistoryItem item = _snapshot[i];
                bool isLastCopied = lastCopiedId.HasValue && item.Id == lastCopiedId.Value;

                Border card = BuildCard(index, item, isLastCopied, isLastInRow: i == count - 1);
                _cardBorders.Add(card);
                CardsPanel.Children.Add(card);
            }

            ApplySelectionVisuals();

            if (IsVisible)
            {
                UpdateLayout();
                PositionOnActiveMonitor();
            }
        }

        private Border BuildCard(int index, HistoryItem item, bool isLastCopied, bool isLastInRow)
        {
            double thumbHeight = Math.Round(_cardWidth * 0.62);

            var card = new Border
            {
                Width = _cardWidth,
                Margin = new Thickness(0, 0, isLastInRow ? 0 : 12, 0),
                Background = CardNormalBg,
                BorderBrush = CardNormalBorder,
                BorderThickness = new Thickness(1.5),
                CornerRadius = new CornerRadius(11),
                Padding = new Thickness(8),
                Cursor = Cursors.Hand
            };

            var stack = new StackPanel();

            // Thumbnail box with overlays
            var thumbContainer = new Grid
            {
                Height = thumbHeight,
                ClipToBounds = true
            };

            var thumbBorder = new Border
            {
                Background = ThumbBg,
                CornerRadius = new CornerRadius(7),
                ClipToBounds = true
            };

            var image = new Image
            {
                Source = item.Thumbnail,
                Stretch = Stretch.Uniform,
                Margin = new Thickness(2)
            };
            RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
            thumbBorder.Child = image;
            thumbContainer.Children.Add(thumbBorder);

            // Top-left shortcut badge (1..5)
            var indexBadge = new Border
            {
                Background = index == 0 ? AccentBlue : BadgeMutedBg,
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(6, 1, 6, 1),
                Margin = new Thickness(6, 6, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false
            };
            indexBadge.Child = new TextBlock
            {
                Text = (index + 1).ToString(),
                Foreground = Brushes.White,
                FontFamily = (FontFamily)Application.Current.Resources["AppFont"],
                FontSize = 11,
                FontWeight = FontWeights.Bold
            };
            thumbContainer.Children.Add(indexBadge);

            // Top-right remove button
            var deleteBtn = new Border
            {
                Background = BadgeMutedBg,
                CornerRadius = new CornerRadius(5),
                Width = 20,
                Height = 20,
                Margin = new Thickness(0, 6, 6, 0),
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Top,
                Opacity = 0,
                ToolTip = Strings.HistoryCardRemoveTip
            };
            deleteBtn.Child = new TextBlock
            {
                Text = "×",
                Foreground = Brushes.White,
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, -1, 0, 0)
            };
            deleteBtn.MouseEnter += (_, _) => deleteBtn.Background = DeleteHoverBg;
            deleteBtn.MouseLeave += (_, _) => deleteBtn.Background = BadgeMutedBg;
            deleteBtn.MouseLeftButtonDown += (_, args) =>
            {
                args.Handled = true;
                _store.Remove(item.Id);
            };
            thumbContainer.Children.Add(deleteBtn);

            // Hover "点击复制" overlay pill
            var hoverOverlay = new Border
            {
                Background = FreezeBrush(Color.FromArgb(0xB8, 0x02, 0x84, 0xC7)),
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(0, 0, 0, 7),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Opacity = 0,
                IsHitTestVisible = false
            };
            hoverOverlay.Child = new TextBlock
            {
                Text = Strings.HistoryCardClickCopy,
                Foreground = Brushes.White,
                FontFamily = (FontFamily)Application.Current.Resources["AppFont"],
                FontSize = 11,
                FontWeight = FontWeights.SemiBold
            };
            thumbContainer.Children.Add(hoverOverlay);

            stack.Children.Add(thumbContainer);

            // Footer metadata row
            var footer = new Grid { Margin = new Thickness(2, 7, 2, 0) };
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var resText = new TextBlock
            {
                Text = item.ResolutionText,
                Foreground = TextPrimary,
                FontFamily = (FontFamily)Application.Current.Resources["AppFont"],
                FontSize = 11.5,
                FontWeight = FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(resText, 0);
            footer.Children.Add(resText);

            var rightMeta = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center
            };

            if (isLastCopied)
            {
                rightMeta.Children.Add(new TextBlock
                {
                    Text = "● ",
                    Foreground = CopiedGreen,
                    FontSize = 9,
                    VerticalAlignment = VerticalAlignment.Center
                });
            }

            rightMeta.Children.Add(new TextBlock
            {
                Text = item.TimeText,
                Foreground = TextSecondary,
                FontFamily = (FontFamily)Application.Current.Resources["AppFont"],
                FontSize = 10.5,
                VerticalAlignment = VerticalAlignment.Center
            });
            Grid.SetColumn(rightMeta, 1);
            footer.Children.Add(rightMeta);

            stack.Children.Add(footer);
            card.Child = stack;

            card.MouseEnter += (_, _) =>
            {
                _selectedIndex = index;
                ApplySelectionVisuals();
                deleteBtn.Opacity = 0.92;
                hoverOverlay.Opacity = 1;
            };

            card.MouseLeave += (_, _) =>
            {
                deleteBtn.Opacity = 0;
                hoverOverlay.Opacity = 0;
            };

            card.MouseLeftButtonDown += (_, args) =>
            {
                if (args.Handled) return;
                CopyAndClose(item);
            };

            return card;
        }

        private void ApplySelectionVisuals()
        {
            for (int i = 0; i < _cardBorders.Count; i++)
            {
                bool selected = i == _selectedIndex;
                _cardBorders[i].BorderBrush = selected ? CardHoverBorder : CardNormalBorder;
                _cardBorders[i].Background = selected ? CardSelectedBg : CardNormalBg;
            }
        }

        private void ComputeResponsiveCardWidth()
        {
            NativeMethods.RECT work = ScreenCapture.GetCurrentMonitorWorkArea();
            DpiScale dpi = VisualTreeHelper.GetDpi(this);
            double workWidthDip = work.Width / Math.Max(0.5, dpi.DpiScaleX);

            // Fit 5 cards horizontally with gaps, padding, and shadow margin comfortably inside the active screen
            double available = workWidthDip - 150;
            double perCard = Math.Floor(available / HistoryStore.MaxItems);
            _cardWidth = Math.Max(140, Math.Min(216, perCard));
        }

        private void PositionOnActiveMonitor()
        {
            NativeMethods.RECT work = ScreenCapture.GetCurrentMonitorWorkArea();
            DpiScale dpi = VisualTreeHelper.GetDpi(this);
            double sx = Math.Max(0.5, dpi.DpiScaleX);
            double sy = Math.Max(0.5, dpi.DpiScaleY);

            double workLeft = work.Left / sx;
            double workTop = work.Top / sy;
            double workWidth = work.Width / sx;
            double workHeight = work.Height / sy;

            double targetLeft = workLeft + (workWidth - ActualWidth) / 2.0;
            double targetTop = workTop + workHeight * 0.62 - ActualHeight / 2.0;

            targetLeft = Math.Max(workLeft + 4, Math.Min(targetLeft, workLeft + workWidth - ActualWidth - 4));
            targetTop = Math.Max(workTop + 4, Math.Min(targetTop, workTop + workHeight - ActualHeight - 4));

            Left = targetLeft;
            Top = targetTop;
        }

        private void CopyAndClose(HistoryItem item)
        {
            Hide();
            _onCopyItem(item);
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Hide();
                e.Handled = true;
                return;
            }

            if (_snapshot.Count == 0)
            {
                return;
            }

            // Number keys 1..5 (top row & numpad)
            int num = -1;
            if (e.Key >= Key.D1 && e.Key <= Key.D5) num = e.Key - Key.D1;
            else if (e.Key >= Key.NumPad1 && e.Key <= Key.NumPad5) num = e.Key - Key.NumPad1;

            if (num >= 0 && num < _snapshot.Count)
            {
                CopyAndClose(_snapshot[num]);
                e.Handled = true;
                return;
            }

            if (e.Key == Key.Left)
            {
                _selectedIndex = (_selectedIndex - 1 + _snapshot.Count) % _snapshot.Count;
                ApplySelectionVisuals();
                e.Handled = true;
            }
            else if (e.Key == Key.Right)
            {
                _selectedIndex = (_selectedIndex + 1) % _snapshot.Count;
                ApplySelectionVisuals();
                e.Handled = true;
            }
            else if (e.Key == Key.Enter || e.Key == Key.Space)
            {
                if (_selectedIndex >= 0 && _selectedIndex < _snapshot.Count)
                {
                    CopyAndClose(_snapshot[_selectedIndex]);
                }
                e.Handled = true;
            }
            else if (e.Key == Key.Delete || e.Key == Key.Back)
            {
                if (_selectedIndex >= 0 && _selectedIndex < _snapshot.Count)
                {
                    _store.Remove(_snapshot[_selectedIndex].Id);
                }
                e.Handled = true;
            }
        }

        private void Window_Deactivated(object sender, EventArgs e)
        {
            if (!_suppressDeactivateClose && IsVisible)
            {
                Hide();
            }
        }

        private void NewCaptureButton_Click(object sender, RoutedEventArgs e)
        {
            Hide();
            _onNewCapture();
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            _store.Clear();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Hide();
        }

        private static SolidColorBrush FreezeBrush(Color color)
        {
            var b = new SolidColorBrush(color);
            b.Freeze();
            return b;
        }
    }
}
