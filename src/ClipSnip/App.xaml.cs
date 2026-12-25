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
        private ToolStripMenuItem? _shortcutMenuItem;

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
                    Strings.AlreadyRunningMessage(CaptureHotkeyText, HistoryHotkeyText),
                    Strings.AlreadyRunningTitle,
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

            _captureMenuItem = new ToolStripMenuItem(Strings.TrayCapture(CaptureHotkeyText, ok: true))
            {
                Font = new Font(menu.Font, System.Drawing.FontStyle.Bold)
            };
            _captureMenuItem.Click += (_, _) => StartCapture();

            _historyMenuItem = new ToolStripMenuItem(Strings.TrayHistory(HistoryHotkeyText, ok: true));
            _historyMenuItem.Click += (_, _) => ShowHistory();

            _clearMenuItem = new ToolStripMenuItem(Strings.TrayClear(0, HistoryStore.MaxItems))
            {
                Enabled = false
            };
            _clearMenuItem.Click += (_, _) =>
            {
                _history.Clear();
                ShowToast(Strings.ToastCleared, isWarning: false);
            };

            _autoStartMenuItem = new ToolStripMenuItem(Strings.TrayAutoStart)
            {
                Checked = AutoStartHelper.IsEnabled()
            };
            _autoStartMenuItem.Click += (_, _) => ToggleAutoStart();

            _shortcutMenuItem = new ToolStripMenuItem(Strings.TrayDesktopShortcut)
            {
                Checked = ShortcutHelper.Exists()
            };
            _shortcutMenuItem.Click += (_, _) => ToggleDesktopShortcut();

            var aboutItem = new ToolStripMenuItem(Strings.TrayAbout);
            aboutItem.Click += (_, _) => ShowAbout();

            var exitItem = new ToolStripMenuItem(Strings.TrayExit);
            exitItem.Click += (_, _) => Shutdown();

            menu.Items.Add(_captureMenuItem);
            menu.Items.Add(_historyMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_clearMenuItem);
            menu.Items.Add(_autoStartMenuItem);
            menu.Items.Add(_shortcutMenuItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(aboutItem);
            menu.Items.Add(exitItem);

            _trayIcon = new NotifyIcon
            {
                Icon = _appIcon,
                Text = Strings.TrayTooltipNormal(CaptureHotkeyText, HistoryHotkeyText),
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
                _captureMenuItem.Text = Strings.TrayCapture(CaptureHotkeyText, captureOk);
            }

            if (_historyMenuItem != null)
            {
                _historyMenuItem.Text = Strings.TrayHistory(HistoryHotkeyText, historyOk);
            }

            if (captureOk && historyOk)
            {
                _trayIcon?.ShowBalloonTip(
                    3000,
                    Strings.BalloonReadyTitle,
                    Strings.BalloonReadyBody(CaptureHotkeyText, HistoryHotkeyText),
                    ToolTipIcon.Info);
            }
            else
            {
                if (_trayIcon != null)
                {
                    _trayIcon.Text = Strings.TrayTooltipConflict;
                }

                _trayIcon?.ShowBalloonTip(
                    5000,
                    Strings.BalloonConflictTitle,
                    Strings.BalloonConflictBody(captureOk, historyOk, CaptureHotkeyText, HistoryHotkeyText),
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
                    _clearMenuItem.Text = Strings.TrayClear(count, HistoryStore.MaxItems);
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
                ShowToast(Strings.ToastCaptureFailed(ex.Message), isWarning: true);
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
                    ShowToast(Strings.ToastCopiedNew(item.ResolutionText, _history.Count, HistoryStore.MaxItems), isWarning: false);
                }
                else
                {
                    ShowToast(Strings.ToastCopyRetry(HistoryHotkeyText), isWarning: true);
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
                ShowToast(Strings.ToastCopiedHistory(item.ResolutionText), isWarning: false);
            }
            else
            {
                ShowToast(Strings.ToastClipboardBusy, isWarning: true);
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

                ShowToast(target ? Strings.ToastAutoStartOn : Strings.ToastAutoStartOff, isWarning: false);
            }
            else
            {
                ShowToast(Strings.ToastAutoStartFailed, isWarning: true);
            }
        }

        private void ToggleDesktopShortcut()
        {
            bool create = !ShortcutHelper.Exists();
            bool ok = create ? ShortcutHelper.Create() : ShortcutHelper.Remove();

            if (ok)
            {
                if (_shortcutMenuItem != null)
                {
                    _shortcutMenuItem.Checked = create;
                }

                ShowToast(create ? Strings.ToastShortcutCreated : Strings.ToastShortcutRemoved, isWarning: false);
            }
            else
            {
                ShowToast(Strings.ToastShortcutFailed, isWarning: true);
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
