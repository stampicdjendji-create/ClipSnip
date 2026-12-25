using System;
using System.Globalization;

namespace ClipSnip.Core
{
    /// <summary>
    /// Lightweight, zero-disk, zero-satellite-assembly localization helper.
    /// Automatically selects Simplified Chinese on Chinese Windows systems
    /// and English everywhere else.
    /// </summary>
    public static class Strings
    {
        public static bool IsChinese { get; private set; } = DetectChinese();

        private static bool DetectChinese()
        {
            try
            {
                string lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                return string.Equals(lang, "zh", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private static string T(string zh, string en) => IsChinese ? zh : en;

        // App & Tray
        public static string AppTitle => T("ClipSnip 纯内存无痕截图器", "ClipSnip");
        public static string AlreadyRunningTitle => "ClipSnip";
        public static string AlreadyRunningMessage(string capKey, string histKey) => T(
            $"ClipSnip 已经在后台运行中。\n\n• 按 {capKey} 开始无痕截图\n• 按 {histKey} 查看最近 5 张历史截图\n\n可在右下角系统托盘图标找到它。",
            $"ClipSnip is already running in the background.\n\n• Press {capKey} to capture to clipboard\n• Press {histKey} to view the last 5 captures\n\nLook for the icon in the system tray.");

        public static string TrayCapture(string key, bool ok) => ok
            ? T($"截图到剪切板  ({key})", $"Capture to clipboard  ({key})")
            : T($"截图到剪切板  ({key} · 已被占用)", $"Capture to clipboard  ({key} · In use)");

        public static string TrayHistory(string key, bool ok) => ok
            ? T($"查看最近 5 张  ({key})", $"View last 5  ({key})")
            : T($"查看最近 5 张  ({key} · 已被占用)", $"View last 5  ({key} · In use)");

        public static string TrayClear(int count, int max) => T(
            $"清空内存历史 ({count}/{max})",
            $"Clear history ({count}/{max})");

        public static string TrayAutoStart => T("开机自动启动", "Launch at startup");
        public static string TrayDesktopShortcut => T("桌面快捷方式", "Desktop shortcut");
        public static string TrayAbout => T("使用说明 / 关于", "Help / About");
        public static string TrayExit => T("退出", "Exit");
        public static string ShortcutDescription => T("ClipSnip 纯内存无痕截图器", "ClipSnip Clipboard-Only Screenshot Utility");

        // Keep strictly under WinForms NotifyIcon 63-char limit
        public static string TrayTooltipNormal(string capKey, string histKey) => T(
            $"ClipSnip 无痕截图器\n{capKey} 截图 · {histKey} 历史",
            $"ClipSnip\n{capKey} Capture · {histKey} History");

        public static string TrayTooltipConflict => T(
            "ClipSnip (有快捷键冲突，请右键点击使用)",
            "ClipSnip (hotkey conflict - right-click)");

        public static string BalloonReadyTitle => T(
            "ClipSnip 已启动（纯内存不落盘）",
            "ClipSnip is ready (memory-only)");

        public static string BalloonReadyBody(string capKey, string histKey) => T(
            $"{capKey} 截图到剪切板\n{histKey} 查看最近 5 张历史截图",
            $"{capKey} Capture to clipboard\n{histKey} View last 5 captures");

        public static string BalloonConflictTitle => T("ClipSnip 快捷键冲突", "ClipSnip Hotkey Conflict");
        public static string BalloonConflictBody(bool captureOk, bool historyOk, string capKey, string histKey)
        {
            if (IsChinese)
            {
                string msg = "以下快捷键被其他软件占用：\n";
                if (!captureOk) msg += $"• {capKey}（截图）\n";
                if (!historyOk) msg += $"• {histKey}（历史记录）\n";
                return msg + "仍可通过右键点击托盘图标使用。";
            }
            else
            {
                string msg = "These shortcuts are used by another app:\n";
                if (!captureOk) msg += $"• {capKey} (Capture)\n";
                if (!historyOk) msg += $"• {histKey} (History)\n";
                return msg + "You can still use the tray menu.";
            }
        }

        // Toasts
        public static string ToastCleared => T("已清空内存中的历史截图", "In-memory history cleared");
        public static string ToastCaptureFailed(string err) => T($"截图失败：{err}", $"Capture failed: {err}");
        public static string ToastCopiedNew(string res, int count, int max) => T(
            $"已复制到剪切板  ·  {res}  ·  历史 {count}/{max}",
            $"Copied to clipboard  ·  {res}  ·  {count}/{max}");
        public static string ToastCopyRetry(string histKey) => T(
            $"已存入历史，但写入剪切板失败，请按 {histKey} 重试",
            $"Saved in memory, clipboard busy. Press {histKey} to retry");
        public static string ToastCopiedHistory(string res) => T(
            $"已复制历史截图  ·  {res}",
            $"Copied from history  ·  {res}");
        public static string ToastClipboardBusy => T("剪切板正被占用，请稍后重试", "Clipboard is busy, please try again");
        public static string ToastAutoStartOn => T("已开启开机自启", "Launch at startup enabled");
        public static string ToastAutoStartOff => T("已关闭开机自启", "Launch at startup disabled");
        public static string ToastAutoStartFailed => T("无法修改开机自启设置", "Could not update startup setting");
        public static string ToastShortcutCreated => T("已创建桌面快捷方式", "Desktop shortcut created");
        public static string ToastShortcutRemoved => T("已移除桌面快捷方式", "Desktop shortcut removed");
        public static string ToastShortcutFailed => T("无法操作桌面快捷方式", "Could not update desktop shortcut");

        // Errors
        public static string ErrScreenSize => T("无法获取屏幕尺寸。", "Unable to get screen size.");
        public static string ErrScreenDc => T("无法获取屏幕设备上下文。", "Unable to acquire screen device context.");
        public static string ErrMemBitmap => T("无法创建内存位图。", "Unable to create in-memory bitmap.");
        public static string ErrBitBlt => T("屏幕截图失败（BitBlt）。", "Screen capture failed (BitBlt).");

        // OverlayWindow
        public static string OverlayHint => T(
            "拖拽框选截图到剪切板  ·  双击或 Enter 截取当前屏幕  ·  Esc / 右键取消",
            "Drag to capture to clipboard  ·  Double-click / Enter for full screen  ·  Esc / Right-click to cancel");

        // HistoryWindow
        public static string HistoryWindowTitle => T("ClipSnip 最近截图", "ClipSnip Recent Captures");
        public static string HistoryHeader => T("最近截图", "Recent Captures");
        public static string HistoryBadge => T("纯内存 · 不落盘", "Memory-only · Zero disk");
        public static string HistoryNewCaptureBtn => T("+ 截图", "+ Capture");
        public static string HistoryClearBtn => T("清空", "Clear");
        public static string HistoryCloseTip => T("关闭 (Esc)", "Close (Esc)");
        public static string HistoryEmptyTitle => T("暂无历史截图", "No captures yet");
        public static string HistoryEmptyDesc(string capKey) => T(
            $"按 {capKey} 开始无痕截图，最多保留最近 5 张（仅存内存）",
            $"Press {capKey} to capture. Up to 5 items stay in memory.");
        public static string HistoryFooter => T(
            "点击卡片或按数字键 1-5 立即复制  ·  ← → 选择  ·  Enter 复制  ·  Delete 移除  ·  Esc 关闭",
            "Click or press 1–5 to copy  ·  ← → Select  ·  Enter Copy  ·  Delete Remove  ·  Esc Close");
        public static string HistoryCardRemoveTip => T("从内存中移除", "Remove from memory");
        public static string HistoryCardClickCopy => T("点击复制", "Click to copy");

        // AboutWindow
        public static string AboutWindowTitle => T("关于 ClipSnip", "About ClipSnip");
        public static string AboutSubtitle => T("版本 1.0.0 · 开源 MIT 协议", "Version 1.0.0 · Open Source MIT License");
        public static string AboutShortcutsTitle => T("快捷键说明", "Shortcuts");
        public static string AboutDescCapture => T("开始框选截图，松开即复制到剪切板", "Select a region and copy on release");
        public static string AboutDescHistory => T("横向显示最近 5 张缩小版历史截图", "Show last 5 thumbnails side-by-side");
        public static string AboutKeyNumbers => T("数字键 1 - 5", "Keys 1 - 5");
        public static string AboutDescNumbers => T("历史栏打开时一键复制对应截图", "Copy the corresponding capture immediately");
        public static string AboutKeyFull => T("双击 / Enter", "Double-click / Enter");
        public static string AboutDescFull => T("截图时直接截取当前显示器全屏", "Capture the entire current monitor");
        public static string AboutPrivacy => T(
            "隐私承诺：截图仅保存在内存中（最多 5 张），绝不写入硬盘、不联网、不上传任何数据。退出软件后立即清空。",
            "Privacy: Captures stay strictly in memory (max 5). Never written to disk, never uploaded. Cleared automatically on exit.");
        public static string AboutOk => T("知道了", "Got it");
    }
}
