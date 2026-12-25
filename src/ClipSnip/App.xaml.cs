using System;
using System.Drawing;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using ClipSnip.Core;
using ClipSnip.Native;
using ClipSnip.UI;

namespace ClipSnip
{
    public partial class App : System.Windows.Application
    {
        private const string MutexName = @"Local\ClipSnip_SingleInstance_v1";

        private Mutex? _instanceMutex;
        private bool _ownsMutex;

        private const string CaptureHotkeyText = "Alt+Shift+Z";
        private const string HistoryHotkeyText = "Alt+Shift+X";

        private readonly HistoryStore _history = new HistoryStore();
        private HotkeyManager? _hotkeys;
        private NotifyIcon? _trayIcon;
        private Icon? _appIcon;
        private ToolStripMenuItem? _captureMenuItem;
        private ToolStripMenuItem? _historyMenuItem;
        private ToolStripMenuItem? _clearMenuItem;
        private ToolStripMenuItem? _autoStartMenuItem;

        private OverlayWindow? _overlayWindow;
        private HistoryWindow? _historyWindow;
        private ToastWindow? _toastWindow;
        private AboutWindow? _aboutWindow;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                NativeMethods.SetProcessDpiAwarenessContext(NativeMethods.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2);
            }
            catch
            {
                // Older Windows builds fall back to app.manifest DPI settings
            }

            _instanceMutex = new Mutex(true, MutexName, out _ownsMutex);
            if (!_ownsMutex)
            {
                System.Windows.MessageBox.Show(
                    "ClipSnip 已经在后台运行中。\n\n" +
                    $"• 按 {CaptureHotkeyText} 开始无痕截图\n" +
                    $"• 按 {HistoryHotkeyText} 查看最近 5 张历史截图\n\n" +
                    "可在右下角系统托盘图标找到它。",
                    "ClipSnip",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
                Shutdown();
                return;
            }

            _history.Changed += OnHistoryChanged;

            InitializeTray();
            RegisterHotkeys();
        }

        private void InitializeTray()
        {
            _appIcon = IconFactory.LoadTrayIcon();

            var menu = new ContextMenuStrip();

            _captureMenuItem = new ToolStripMenuItem($"截图到剪切板  ({CaptureHotkeyText})")
            {
                Font = new Font(menu.Font, System.Drawing.FontStyle.Bold)
            };
            _captureMenuItem.Click += (_, _) => StartCapture();

            _historyMenuItem = new ToolStripMenuItem($"查看最近 5 张  ({HistoryHotkeyText})");
            _historyMenuItem.Click += (_, _) => ShowHistory();

            _clearMenuItem = new ToolStripMenuItem("清空内存历史 (0/5)")
            {
                Enabled = false
            };
            _clearMenuItem.Click += (_, _) =>
            {
                _history.Clear();
                ShowToast("已清空内存中的历史截图", isWarning: false);
            };

            _autoStartMenuItem = new ToolStripMenuItem("开机自动启动")
            {
                Checked = AutoStartHelper.IsEnabled()
            };
            _autoStartMenuItem.Click += (_, _) => ToggleAutoStart();

            var aboutItem = new ToolStripMenuItem("使用说明 / 关于");
            aboutItem.Click += (_, _) => ShowAbout();

            var exitItem = new ToolStripMenuItem("退出");
            exitItem.Click += (_, _) => Shutdown();

            menu.Items.Add(_captureMenuItem);
            menu.Items.Add(_historyMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_clearMenuItem);
            menu.Items.Add(_autoStartMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(aboutItem);
            menu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon
            {
                Icon = _appIcon,
                Text = $"ClipSnip 无痕截图器\n{CaptureHotkeyText} 截图 · {HistoryHotkeyText} 历史",
                ContextMenuStrip = menu,
                Visible = true
            };

            _trayIcon.MouseClick += (_, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    ToggleHistory();
                }
            };
        }

        private void RegisterHotkeys()
        {
            _hotkeys = new HotkeyManager();

            bool captureOk = _hotkeys.Register(
                HotkeyManager.IdCapture,
                NativeMethods.MOD_ALT | NativeMethods.MOD_SHIFT,
                NativeMethods.VK_Z,
                StartCapture);

            bool historyOk = _hotkeys.Register(
                HotkeyManager.IdHistory,
                NativeMethods.MOD_ALT | NativeMethods.MOD_SHIFT,
                NativeMethods.VK_X,
                ToggleHistory);

            if (_captureMenuItem != null)
            {
                _captureMenuItem.Text = captureOk
                    ? $"截图到剪切板  ({CaptureHotkeyText})"
                    : $"截图到剪切板  ({CaptureHotkeyText} · 已被占用)";
            }

            if (_historyMenuItem != null)
            {
                _historyMenuItem.Text = historyOk
                    ? $"查看最近 5 张  ({HistoryHotkeyText})"
                    : $"查看最近 5 张  ({HistoryHotkeyText} · 已被占用)";
            }

            if (captureOk && historyOk)
            {
                _trayIcon?.ShowBalloonTip(
                    3000,
                    "ClipSnip 已启动（纯内存不落盘）",
                    $"{CaptureHotkeyText} 截图到剪切板\n{HistoryHotkeyText} 查看最近 5 张历史截图",
                    ToolTipIcon.Info);
            }
            else
            {
                if (_trayIcon != null)
                {
                    _trayIcon.Text = "ClipSnip (有快捷键冲突，请右键点击使用)";
                }

                string msg = "以下快捷键被其他软件占用：\n";
                if (!captureOk) msg += $"• {CaptureHotkeyText}（截图）\n";
                if (!historyOk) msg += $"• {HistoryHotkeyText}（历史记录）\n";
                msg += "仍可通过右键点击托盘图标使用。";

                _trayIcon?.ShowBalloonTip(
                    5000,
                    "ClipSnip 快捷键冲突",
                    msg,
                    ToolTipIcon.Warning);
            }
        }

        private void OnHistoryChanged(object? sender, EventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                int count = _history.Count;
                if (_clearMenuItem != null)
                {
                    _clearMenuItem.Text = $"清空内存历史 ({count}/{HistoryStore.MaxItems})";
                    _clearMenuItem.Enabled = count > 0;
                }

                if (_historyWindow != null && _historyWindow.IsVisible)
                {
                    _historyWindow.RefreshItems();
                }
            }));
        }

        public void StartCapture()
        {
            if (_overlayWindow != null)
            {
                return;
            }

            bool hidHistory = false;
            if (_historyWindow != null && _historyWindow.IsVisible)
            {
                _historyWindow.Hide();
                hidHistory = true;
            }

            if (_toastWindow != null && _toastWindow.IsVisible)
            {
                _toastWindow.Hide();
                hidHistory = true;
            }

            if (hidHistory)
            {
                // Allow DWM to compose the frame without our floating bars before grabbing pixels
                try { NativeMethods.DwmFlush(); } catch { }
                Thread.Sleep(45);
            }

            CapturedScreen screen;
            try
            {
                screen = ScreenCapture.CaptureVirtualScreen();
            }
            catch (Exception ex)
            {
                ShowToast($"截图失败：{ex.Message}", isWarning: true);
                return;
            }

            var overlay = new OverlayWindow(screen);
            _overlayWindow = overlay;
            overlay.Closed += (_, _) => _overlayWindow = null;

            bool? ok = overlay.ShowDialog();
            BitmapSource? result = overlay.SelectedImage;
            _overlayWindow = null;

            if (ok == true && result != null)
            {
                HistoryItem item = _history.Add(result);
                bool copied = ClipboardHelper.TryCopyImage(item.Image);

                if (copied)
                {
                    ShowToast($"已复制到剪切板  ·  {item.ResolutionText}  ·  历史 {_history.Count}/{HistoryStore.MaxItems}", isWarning: false);
                }
                else
                {
                    ShowToast($"已存入历史，但写入剪切板失败，请按 {HistoryHotkeyText} 重试", isWarning: true);
                }
            }
        }

        public void ToggleHistory()
        {
            if (_overlayWindow != null)
            {
                return;
            }

            if (_historyWindow != null && _historyWindow.IsVisible)
            {
                _historyWindow.Hide();
                return;
            }

            ShowHistory();
        }

        private void ShowHistory()
        {
            if (_overlayWindow != null)
            {
                return;
            }

            if (_historyWindow == null)
            {
                _historyWindow = new HistoryWindow(
                    _history,
                    onCopyItem: CopyHistoryItem,
                    onNewCapture: StartCapture);
            }

            _historyWindow.ShowAndFocus();
        }

        private void CopyHistoryItem(HistoryItem item)
        {
            _history.MarkCopied(item.Id);
            bool copied = ClipboardHelper.TryCopyImage(item.Image);

            if (copied)
            {
                ShowToast($"已复制历史截图  ·  {item.ResolutionText}", isWarning: false);
            }
            else
            {
                ShowToast("剪切板正被占用，请稍后重试", isWarning: true);
            }
        }

        private void ShowToast(string message, bool isWarning)
        {
            if (_toastWindow == null)
            {
                _toastWindow = new ToastWindow();
            }

            _toastWindow.ShowMessage(message, isWarning);
        }

        private void ToggleAutoStart()
        {
            bool target = !AutoStartHelper.IsEnabled();
            if (AutoStartHelper.SetEnabled(target))
            {
                if (_autoStartMenuItem != null)
                {
                    _autoStartMenuItem.Checked = target;
                }

                ShowToast(target ? "已开启开机自启" : "已关闭开机自启", isWarning: false);
            }
            else
            {
                ShowToast("无法修改开机自启设置", isWarning: true);
            }
        }

        private void ShowAbout()
        {
            if (_aboutWindow != null && _aboutWindow.IsVisible)
            {
                _aboutWindow.Activate();
                return;
            }

            _aboutWindow = new AboutWindow();
            _aboutWindow.Closed += (_, _) => _aboutWindow = null;
            _aboutWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _history.Changed -= OnHistoryChanged;
            _history.Clear();

            _hotkeys?.Dispose();
            _hotkeys = null;

            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }

            _appIcon?.Dispose();
            _appIcon = null;

            if (_ownsMutex && _instanceMutex != null)
            {
                try { _instanceMutex.ReleaseMutex(); } catch { }
            }
            _instanceMutex?.Dispose();
            _instanceMutex = null;

            base.OnExit(e);
        }
    }
}
