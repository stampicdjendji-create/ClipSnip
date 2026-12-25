# ClipSnip

<p align="center">
  <b>纯内存无痕截图器 · Clipboard-Only Zero-Disk Screenshot Utility for Windows</b><br />
  截图只进剪切板，绝不落盘 · Screenshots go straight to your clipboard and never touch your disk
</p>

<p align="center">
  <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6?style=flat-square" />
  <img alt="Framework" src="https://img.shields.io/badge/.NET%20Framework-4.8%20(Built--in)-512BD4?style=flat-square" />
  <img alt="Size" src="https://img.shields.io/badge/Size-~95%20KB%20Portable-0EA5E9?style=flat-square" />
  <img alt="License" src="https://img.shields.io/badge/License-MIT-green?style=flat-square" />
  <img alt="Privacy" src="https://img.shields.io/badge/Privacy-Zero%20Disk%20·%20Zero%20Network-34D399?style=flat-square" />
</p>

<p align="center">
  <a href="#中文说明"><b>简体中文</b></a> &nbsp;|&nbsp; <a href="#english"><b>English</b></a>
</p>

---

# 中文说明

## 为什么做这个工具？

平时发聊天、写文档、问 AI，绝大多数截图**只是临时粘贴一次**，根本不需要保存成文件。  
但系统自带截图工具或电脑管家往往会自动把每张图存进 `图片/屏幕截图` 文件夹，几个月下来动辄几百上千张垃圾图片，还得手动清理。

**ClipSnip** 就是为这个场景而生的极简工具：

- **纯内存，零落盘**：截图只存在于内存与剪切板中，绝不在硬盘生成任何图片或缓存文件。
- **免安装，打开即用**：单文件绿色版 `.exe`，体积仅约 **95 KB**，**无需安装任何运行库**（基于 Windows 10/11 系统自带的 .NET Framework 4.8）。
- **最近 5 张横向历史栏**：临时复制过别的内容也不怕，一键横向弹出近 5 张缩略图，点一下立刻重新复制。
- **零第三方依赖，零联网**：纯微软官方 WPF + Win32 API 编写，代码透明可审计，无广告、无上传、无后台遥测。

## 小白 3 步上手

### 1. 下载
打开本仓库右侧 **[Releases](../../releases)** 页面，提供两种下载方式（任选其一）：
- **安装版（推荐小白）**：下载 **`ClipSnip-vX.Y.Z-setup.exe`**，无需管理员权限，**默认创建桌面快捷方式与开始菜单入口**，支持在 Windows 应用中一键卸载。
- **绿色免安装版**：下载 **`ClipSnip.exe`**（单文件约 105 KB），双击即用；右键托盘可一键创建桌面快捷方式。

### 2. 运行
安装完成后（或双击绿色版后），程序会自动缩到桌面**右下角系统托盘**（蓝色方框图标），静默等待你的快捷键。

> **提示**：如果 Windows 弹出“已保护你的电脑 (SmartScreen)”，点击 **更多信息 → 仍要运行** 即可（个人开源工具未购买商业代码签名证书属正常现象，你也可以随时自行编译源代码）。

### 3. 开始截图
- 按 **`Alt + Shift + Z`**：鼠标变成十字准星，**拖动框选**任意区域，**松开鼠标**立刻复制到剪切板！去微信、QQ、Word、浏览器直接 **`Ctrl + V`** 粘贴即可。
- 按 **`Alt + Shift + X`**：屏幕中央**横向列出最近 5 张缩小版历史截图**，**点击任意一张**（或按数字键 `1`–`5`）立即重新复制到剪切板。

> **为什么默认用 `Alt + Shift + Z` / `X` 而不是 `Ctrl + Alt + A` / `Z`？**  
> 因为常见组合容易和 QQ、微信、联想电脑管家等软件的默认快捷键撞车。`Alt + Shift + Z` / `Alt + Shift + X` 同样左手单手顺手按，又几乎零冲突。

## 快捷键一览

| 场景 | 快捷键 / 操作 | 效果 |
| --- | --- | --- |
| 全局 | `Alt + Shift + Z` | 开始框选截图（松开即复制） |
| 全局 | `Alt + Shift + X` | 显示 / 隐藏最近 5 张横向历史截图栏 |
| 截图时 | **鼠标左键拖拽** | 框选区域，实时显示像素尺寸 |
| 截图时 | **双击 / `Enter` / `Space`** | 直接截取鼠标所在显示器全屏 |
| 截图时 | **`Esc` / 鼠标右键** | 取消本次截图 |
| 历史栏 | **点击缩略图 / 数字键 `1`–`5`** | 立即将该张图片复制回剪切板 |
| 历史栏 | **`←` / `→` + `Enter`** | 键盘切换选择并复制 |
| 历史栏 | **`Delete` / 卡片右上角 `×`** | 从内存中移除该张截图 |
| 历史栏 | **`Esc` / 点击栏外空白处** | 关闭历史栏 |

## 系统托盘功能

右键点击右下角 **ClipSnip 图标**：

- **截图到剪切板 (`Alt+Shift+Z`)**
- **查看最近 5 张 (`Alt+Shift+X`)**
- **清空内存历史 (N/5)** — 一键释放内存
- **开机自动启动** — 默认关闭；开启后仅写入当前用户标准启动项 (`HKCU\...\Run`)
- **桌面快捷方式** — 一键在桌面创建 / 移除 `ClipSnip.lnk`
- **使用说明 / 关于**
- **退出** — 退出时自动清空所有内存截图

## 特性细节

- **高分屏与多显示器友好**：支持 `PerMonitorV2` DPI 感知与多屏虚拟桌面，在 100% / 125% / 150% / 200% 缩放屏幕下均能像素级精确裁切。
- **兼容性强**：写入剪切板时同时提供标准 **Bitmap (DIB)** 与 **PNG** 两种格式，并带自动重试机制，避免聊天软件抢占剪切板导致偶尔复制失败。
- **低内存零泄漏**：严格限制最多保留最近 5 张，并及时释放 Win32 GDI 句柄（`HBITMAP` / `HDC`）和全屏底图引用。
- **单实例保护**：重复双击不会启动多个进程抢占快捷键。
- **自适应屏幕宽度**：在 1280×720、1366×768 或高分屏笔记本上，5 张历史缩略图会自动调整宽度以完整横向展示。
- **自动匹配系统语言**：首次启动自动读取 Windows 显示语言，中文系统显示简体中文，其他系统显示 English，无需手动设置。

## 常见问题 (FAQ)

**Q：会偷偷在电脑里保存图片吗？**  
不会。整个程序没有任何写图片文件的代码，也**不会在 `%TEMP%` 解压临时 DLL**。你可以在源码中直接搜索验证。

**Q：关闭软件后，刚刚截图还能粘贴吗？**  
能。写入剪切板时使用了持久化拷贝，退出 ClipSnip 后**最后一次复制的图**仍保留在系统剪切板中（历史栏的 5 张会随退出自动清空）。

**Q：按 `Alt + Shift + Z` 或 `Alt + Shift + X` 没反应怎么办？**  
可能是快捷键被其他软件占用了。启动时若有冲突，托盘会弹出提示，且右键菜单对应项会标注 **`已被占用`**。你可以先右键托盘图标直接点击「截图到剪切板」或「查看最近 5 张」，或关闭冲突软件的同款快捷键。

**Q：为什么选 `.NET Framework 4.8` 而不是 Electron / Python / .NET 单文件打包？**  
- **小白体验最好**：Windows 10/11 原生自带，下载几十 KB 的 exe 双击就能跑，不用装运行库，也不用等几十 MB 解压启动。
- **真正的零落盘**：`.NET 8/10 SingleFile` 自解压模式启动时会往 `%TEMP%\.net` 解压原生 DLL，而 `net48` 零解压、零残余。
- **更少误报、极低占用**：纯微软官方技术栈，启动瞬间完成。

---

# English

## Why ClipSnip?

Most everyday screenshots—sharing a snippet in chat, pasting into docs, or asking an AI—are **meant to be pasted once**, not archived forever.  
Yet built-in tools like Windows Snipping Tool or OEM managers often auto-save every capture to disk, leaving hundreds of forgotten PNGs you eventually have to clean up.

**ClipSnip** solves this cleanly:

- **Memory-only, zero disk writes**: Captures live strictly in RAM and the Windows clipboard—never saved as files or temp caches.
- **Portable & zero setup**: A single ~**95 KB** `.exe` with **no runtime installer required** (uses `.NET Framework 4.8`, built into Windows 10 & 11).
- **Horizontal 5-shot history bar**: Accidentally copied something else? Bring up your last 5 thumbnails side-by-side and re-copy any of them in one click.
- **Zero third-party dependencies, zero network calls**: Pure Microsoft WPF + Win32 API. Small, readable, auditable, no ads, no telemetry.

## Quick Start (3 Steps)

### 1. Download
Go to the **[Releases](../../releases)** page and choose either:
- **Installer (Recommended)**: **`ClipSnip-vX.Y.Z-setup.exe`** — no admin rights needed, **creates a Desktop shortcut & Start Menu entry by default**, and cleanly uninstalls via Windows Apps.
- **Portable**: **`ClipSnip.exe`** (~105 KB single file) — double-click to run anywhere; optionally create a Desktop shortcut from the tray menu.

### 2. Run
Once installed (or launched directly), ClipSnip sits quietly in your **system tray** (bottom-right corner, blue frame icon) waiting for your shortcut.

> **Note**: If Windows SmartScreen displays *"Windows protected your PC"*, click **More info → Run anyway** (standard for unsigned indie open-source tools; you can also build from source yourself).

### 3. Capture
- Press **`Alt + Shift + Z`**: Drag to select any region. Release the mouse button and it's instantly copied to your clipboard—hit **`Ctrl + V`** anywhere to paste.
- Press **`Alt + Shift + X`**: Opens a **horizontal bar of your last 5 thumbnail captures**. Click any card (or press **`1`–`5`**) to copy it back to your clipboard immediately.

> **Why `Alt + Shift + Z` / `X` instead of `Ctrl + Alt + A` / `Z`?**  
> Those common combos frequently collide with QQ, WeChat, or OEM PC utilities. `Alt + Shift + Z` / `Alt + Shift + X` are just as easy to hit with one hand and rarely conflict with anything.

## Shortcuts

| Context | Shortcut / Action | Description |
| --- | --- | --- |
| Global | `Alt + Shift + Z` | Start region capture (auto-copies on release) |
| Global | `Alt + Shift + X` | Toggle the horizontal 5-screenshot history bar |
| Capturing | **Left-drag** | Select region with live pixel dimension badge |
| Capturing | **Double-click / `Enter` / `Space`** | Capture the full monitor under your cursor |
| Capturing | **`Esc` / Right-click** | Cancel capture |
| History bar | **Click card / Keys `1`–`5`** | Immediately copy that screenshot to clipboard |
| History bar | **`←` / `→` + `Enter`** | Navigate and copy with keyboard |
| History bar | **`Delete` / Card `×` button** | Remove that screenshot from memory |
| History bar | **`Esc` / Click outside** | Close the history bar |

## System Tray Menu

Right-click the **ClipSnip** tray icon:

- **Capture to clipboard (`Alt+Shift+Z`)**
- **View last 5 (`Alt+Shift+X`)**
- **Clear in-memory history (N/5)** — frees RAM immediately
- **Launch at startup** — off by default; only writes to standard `HKCU\...\Run` when enabled
- **Desktop shortcut** — toggle `ClipSnip.lnk` on your Desktop with one click
- **Help / About**
- **Exit** — clears all in-memory screenshots on exit

## Highlights

- **Per-Monitor V2 DPI & multi-monitor ready**: Accurate physical-pixel cropping on 100% / 125% / 150% / 200% displays.
- **Broad app compatibility**: Writes both **Bitmap (DIB)** and **PNG** clipboard formats with automatic retry logic to avoid transient clipboard lock errors.
- **Clean memory management**: Hard-capped at 5 items with proper Win32 GDI handle disposal (`HBITMAP` / `HDC`) and immediate release of the full-screen snapshot after capture.
- **Single-instance guard**: Double-clicking twice won't spawn duplicate background processes.
- **Responsive layout**: Thumbnail width adjusts automatically so all 5 items fit horizontally even on smaller or high-DPI laptop screens.
- **Live conflict indicator**: If another app already holds a shortcut, ClipSnip notifies you and marks the tray menu item accordingly.
- **Automatic UI language**: Detects your Windows display language on launch—Simplified Chinese on Chinese systems, English everywhere else, zero config needed.

## FAQ

**Q: Does ClipSnip save any image or temp files silently?**  
No. There is zero file-writing or network code anywhere in `src/`, and unlike self-extracting `.NET 8/10` single-file builds, `net48` doesn't even extract native DLLs into `%TEMP%`.

**Q: Can I still paste my last screenshot after closing ClipSnip?**  
Yes. The clipboard copy is persisted with the OS, so your most recently copied image stays available after exit (while the 5-item history is cleared).

**Q: Why `.NET Framework 4.8` instead of Electron, Python, or self-contained .NET?**  
- **Best beginner experience**: Preinstalled on Windows 10/11—download a ~95 KB `.exe` and double-click.
- **True zero-disk footprint**: Zero extraction to `%TEMP%`, instant startup, low footprint.
- **Pure Microsoft stack**: Zero third-party dependencies and fewer false positives than packed scripts.

---

## Build from Source · 开发者本地编译

### Requirements / 环境要求
- Windows 10 / 11
- Visual Studio 2022+ (with *.NET desktop development* workload) or standalone MSBuild

### Build / 编译
```powershell
msbuild ClipSnip.sln /restore /p:Configuration=Release /p:Platform="Any CPU"
```
Output / 产物：`src\ClipSnip\bin\Release\net48\ClipSnip.exe`

### Release / 自动发版 (GitHub Actions)
Push a `v*` tag to automatically build and publish `ClipSnip.exe`, `ClipSnip-vX.Y.Z-win.zip`, and `SHA256SUMS.txt` to GitHub Releases:
```bash
git tag v1.0.0
git push origin v1.0.0
```

## Project Structure · 项目结构

```text
ClipSnip/
├── .github/
│   ├── ISSUE_TEMPLATE/             # Bug report & feature request forms
│   └── workflows/release.yml       # CI build, Inno Setup installer & Release
├── Assets/ClipSnip.ico             # Multi-resolution icon (16–256px)
├── installer/ClipSnip.iss          # Inno Setup 6 script (desktop shortcut default ON)
├── src/ClipSnip/
│   ├── Native/NativeMethods.cs     # Win32 P/Invoke (hotkeys, BitBlt, DPI, monitors)
│   ├── Core/
│   │   ├── HistoryItem.cs          # In-memory screenshot model
│   │   ├── HistoryStore.cs         # Thread-safe 5-item memory store
│   │   ├── ScreenCapture.cs        # Physical-pixel capture & thumbnail generator
│   │   ├── ClipboardHelper.cs      # Bitmap + PNG clipboard writer with retry
│   │   ├── HotkeyManager.cs        # Global hotkey sink & clean disposal
│   │   ├── AutoStartHelper.cs      # Optional HKCU Run toggle (off by default)
│   │   ├── ShortcutHelper.cs       # Desktop .lnk create/remove helper
│   │   ├── IconFactory.cs          # Tray icon loader
│   │   └── Strings.cs              # Zero-disk auto Chinese/English UI strings
│   └── UI/
│       ├── OverlayWindow.*         # Full-screen selection overlay
│       ├── HistoryWindow.*         # Horizontal 5-thumbnail history bar
│       ├── ToastWindow.*           # Non-focus-stealing toast notification
│       └── AboutWindow.*           # Shortcuts & privacy dialog
├── Directory.Build.props           # Shared version & compiler settings
├── .editorconfig                   # Formatting conventions
├── CONTRIBUTING.md                 # Bilingual contribution guide
├── ClipSnip.sln
├── LICENSE                         # MIT License
└── README.md
```

## License · 开源协议

Released under the [MIT License](LICENSE). Contributions, issues, and stars are welcome!
