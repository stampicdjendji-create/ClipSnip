<a id="top"></a>
<p align="center">
  <img src="Assets/banner.svg" alt="ClipSnip Banner" width="100%" />
</p>

<p align="center">
  <a href="https://github.com/stampicdjendji-create/ClipSnip/actions/workflows/release.yml">
    <img alt="Build" src="https://img.shields.io/github/actions/workflow/status/stampicdjendji-create/ClipSnip/release.yml?style=for-the-badge&logo=githubactions&logoColor=white&label=Build" />
  </a>
  <a href="https://github.com/stampicdjendji-create/ClipSnip/releases/latest">
    <img alt="Release" src="https://img.shields.io/github/v/release/stampicdjendji-create/ClipSnip?style=for-the-badge&logo=github&color=0EA5E9" />
  </a>
  <a href="https://github.com/stampicdjendji-create/ClipSnip/releases">
    <img alt="Downloads" src="https://img.shields.io/github/downloads/stampicdjendji-create/ClipSnip/total?style=for-the-badge&color=10B981" />
  </a>
  <a href="https://github.com/stampicdjendji-create/ClipSnip/stargazers">
    <img alt="Stars" src="https://img.shields.io/github/stars/stampicdjendji-create/ClipSnip?style=for-the-badge&color=F59E0B" />
  </a>
  <a href="LICENSE">
    <img alt="License" src="https://img.shields.io/github/license/stampicdjendji-create/ClipSnip?style=for-the-badge&color=6366F1" />
  </a>
</p>

<p align="center">
  <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6?style=flat-square&logo=windows&logoColor=white" />
  <img alt="Runtime" src="https://img.shields.io/badge/.NET%20Framework-4.8%20(Built--in)-512BD4?style=flat-square&logo=dotnet&logoColor=white" />
  <img alt="Portable Size" src="https://img.shields.io/badge/Portable%20Exe-~106%20KB-0EA5E9?style=flat-square" />
  <img alt="Privacy" src="https://img.shields.io/badge/Privacy-Zero%20Disk%20·%20Zero%20Network-34D399?style=flat-square" />
</p>

<p align="center">
  <a href="https://github.com/stampicdjendji-create/ClipSnip/releases/latest"><b>⬇ 下载最新版 / Download</b></a> &nbsp;·&nbsp;
  <a href="#中文说明"><b>简体中文</b></a> &nbsp;·&nbsp;
  <a href="#english"><b>English</b></a> &nbsp;·&nbsp;
  <a href="https://github.com/stampicdjendji-create/ClipSnip/issues/new/choose"><b>反馈 / Issues</b></a>
</p>

---

## 🧭 工作原理 · How It Works

```mermaid
flowchart LR
    A["⌨️ Alt + Shift + Z<br/>框选截图 / Capture"] --> B["⚡ 纯内存裁切<br/>In-Memory Crop (BitBlt)"]
    B --> C["📋 系统剪切板<br/>Bitmap + PNG"]
    B --> D["🗂️ 内存历史队列<br/>Max 5 · FIFO"]
    D --> E["⌨️ Alt + Shift + X<br/>横向 5 张缩略图栏"]
    E -->|点击 / 按 1–5| C
    F["🚫 零硬盘写入 · 零网络请求<br/>Zero Disk · Zero Network"] -.-> B
```

---

# 中文说明

## 为什么做这个工具？

平时发聊天、写文档、问 AI，绝大多数截图**只是临时粘贴一次**，根本不需要保存成文件。  
但系统自带截图工具或电脑管家往往会自动把每张图存进 `图片/屏幕截图` 文件夹，几个月下来动辄几百上千张垃圾图片，还得手动清理。

**ClipSnip** 就是为这个场景而生的极简工具：

- **纯内存，零落盘**：截图只存在于内存与剪切板中，绝不在硬盘生成任何图片或缓存文件。
- **免安装，打开即用**：单文件绿色版 `.exe` 仅约 **106 KB**，**无需安装任何运行库**（基于 Windows 10/11 系统自带的 .NET Framework 4.8）。
- **最近 5 张横向历史栏**：临时复制过别的内容也不怕，一键横向弹出近 5 张缩略图，点一下立刻重新复制。
- **零第三方依赖，零联网**：纯微软官方 WPF + Win32 API 编写，代码透明可审计，无广告、无上传、无后台遥测。

## 📥 小白 3 步上手

| 版本 | 下载文件 | 特点 | 推荐人群 |
| --- | --- | --- | --- |
| **安装版（推荐）** | [`ClipSnip-*-setup.exe`](https://github.com/stampicdjendji-create/ClipSnip/releases/latest) | 无需管理员权限，**默认创建桌面快捷方式与开始菜单入口**，可在系统应用中一键卸载 | 大多数用户 / 小白 |
| **绿色便携版** | [`ClipSnip.exe`](https://github.com/stampicdjendji-create/ClipSnip/releases/latest) | 单文件约 **106 KB**，双击即用；右键托盘可一键创建桌面快捷方式 | 极客 / U盘随身 |

> **提示**：如果 Windows 弹出“已保护你的电脑 (SmartScreen)”，点击 **更多信息 → 仍要运行** 即可（个人开源工具未购买商业代码签名证书属正常现象，也可随时自行编译源代码）。

启动后它会自动缩到桌面**右下角系统托盘**（蓝色方框图标）：
- 按 **`Alt + Shift + Z`**：鼠标变成十字准星，**拖动框选**任意区域，**松开鼠标**立刻复制到剪切板，直接 **`Ctrl + V`** 粘贴。
- 按 **`Alt + Shift + X`**：屏幕中央**横向列出最近 5 张缩小版历史截图**，**点击任意一张**（或按数字键 `1`–`5`）立即重新复制到剪切板。

> **为什么默认用 `Alt + Shift + Z` / `X` 而不是 `Ctrl + Alt + A` / `Z`？**  
> 因为常见组合容易和 QQ、微信、联想电脑管家等软件的默认快捷键撞车。`Alt + Shift + Z` / `Alt + Shift + X` 同样左手单手顺手按，又几乎零冲突。

## ⌨️ 快捷键一览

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

## ✨ 特性细节

- **高分屏与多显示器友好**：支持 `PerMonitorV2` DPI 感知与多屏虚拟桌面，在 100% / 125% / 150% / 200% 缩放屏幕下均能像素级精确裁切。
- **兼容性强**：写入剪切板时同时提供标准 **Bitmap (DIB)** 与 **PNG** 两种格式，并带自动重试机制，避免聊天软件抢占剪切板导致偶尔复制失败。
- **低内存零泄漏**：严格限制最多保留最近 5 张，并及时释放 Win32 GDI 句柄（`HBITMAP` / `HDC`）和全屏底图引用。
- **单实例保护**：重复双击不会启动多个进程抢占快捷键。
- **自适应屏幕宽度**：在 1280×720、1366×768 或高分屏笔记本上，5 张历史缩略图会自动调整宽度以完整横向展示。
- **自动匹配系统语言**：首次启动自动读取 Windows 显示语言，中文系统显示简体中文，其他系统显示 English，无需手动设置。
- **托盘便捷管理**：支持一键清空内存历史、开关开机自启（默认关闭）、创建/移除桌面快捷方式、热键冲突实时提示。

<details>
<summary><b>❓ 常见问题 (FAQ)</b></summary>

<br />

**Q：会偷偷在电脑里保存图片吗？**  
不会。整个程序没有任何写图片文件的代码，也**不会在 `%TEMP%` 解压临时 DLL**。你可以在源码中直接搜索验证。

**Q：关闭软件后，刚刚截图还能粘贴吗？**  
能。写入剪切板时使用了持久化拷贝，退出 ClipSnip 后**最后一次复制的图**仍保留在系统剪切板中（历史栏的 5 张会随退出自动清空）。

**Q：按 `Alt + Shift + Z` 或 `Alt + Shift + X` 没反应怎么办？**  
可能是快捷键被其他软件占用了。启动时若有冲突，托盘会弹出提示，且右键菜单对应项会标注 **`已被占用`**。你可以先右键托盘图标直接点击「截图到剪切板」或「查看最近 5 张」，或关闭冲突软件的同款快捷键。

**Q：为什么选 `.NET Framework 4.8` 而不是 Electron / Python / .NET 单文件打包？**  
- **小白体验最好**：Windows 10/11 原生自带，下载百 KB 的 exe 双击就能跑，不用装运行库，也不用等几十 MB 解压启动。
- **真正的零落盘**：`.NET 8/10 SingleFile` 自解压模式启动时会往 `%TEMP%\.net` 解压原生 DLL，而 `net48` 零解压、零残余。
- **更少误报、极低占用**：纯微软官方技术栈，启动瞬间完成。

</details>

---

# English

## Why ClipSnip?

Most everyday screenshots—sharing a snippet in chat, pasting into docs, or asking an AI—are **meant to be pasted once**, not archived forever.  
Yet built-in tools like Windows Snipping Tool or OEM managers often auto-save every capture to disk, leaving hundreds of forgotten PNGs you eventually have to clean up.

**ClipSnip** solves this cleanly:

- **Memory-only, zero disk writes**: Captures live strictly in RAM and the Windows clipboard—never saved as files or temp caches.
- **Portable & zero setup**: A single ~**106 KB** `.exe` with **no runtime installer required** (uses `.NET Framework 4.8`, built into Windows 10 & 11).
- **Horizontal 5-shot history bar**: Accidentally copied something else? Bring up your last 5 thumbnails side-by-side and re-copy any of them in one click.
- **Zero third-party dependencies, zero network calls**: Pure Microsoft WPF + Win32 API. Small, readable, auditable, no ads, no telemetry.

## 📥 Quick Start

| Edition | Download | Highlights | Best For |
| --- | --- | --- | --- |
| **Installer (Recommended)** | [`ClipSnip-*-setup.exe`](https://github.com/stampicdjendji-create/ClipSnip/releases/latest) | No admin rights needed, **creates Desktop & Start Menu shortcuts by default**, clean uninstall | Most users |
| **Portable** | [`ClipSnip.exe`](https://github.com/stampicdjendji-create/ClipSnip/releases/latest) | Single ~**106 KB** file, double-click anywhere; toggle Desktop shortcut from tray menu | Power users |

> **Note**: If Windows SmartScreen shows *"Windows protected your PC"*, click **More info → Run anyway** (standard for unsigned indie open-source tools; you can also build from source).

Once running, ClipSnip sits quietly in your system tray:
- Press **`Alt + Shift + Z`**: Drag to select any region and release—instantly copied to your clipboard. Hit **`Ctrl + V`** anywhere to paste.
- Press **`Alt + Shift + X`**: Opens a **horizontal bar of your last 5 thumbnail captures**. Click any card (or press **`1`–`5`**) to copy it back immediately.

> **Why `Alt + Shift + Z` / `X` instead of `Ctrl + Alt + A` / `Z`?**  
> Those common combos frequently collide with QQ, WeChat, or OEM PC utilities. `Alt + Shift + Z` / `Alt + Shift + X` are just as easy to hit with one hand and rarely conflict with anything.

## ⌨️ Shortcuts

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

## ✨ Highlights

- **Per-Monitor V2 DPI & multi-monitor ready**: Accurate physical-pixel cropping on 100% / 125% / 150% / 200% displays.
- **Broad app compatibility**: Writes both **Bitmap (DIB)** and **PNG** clipboard formats with automatic retry logic.
- **Clean memory management**: Hard-capped at 5 items with proper Win32 GDI handle disposal (`HBITMAP` / `HDC`).
- **Single-instance guard**: Double-clicking twice won't spawn duplicate background processes.
- **Responsive layout**: Thumbnail width adjusts automatically so all 5 items fit horizontally on smaller laptop screens.
- **Automatic UI language**: Detects your Windows display language on launch—Simplified Chinese on Chinese systems, English everywhere else.
- **Tray utilities**: Clear history, optional launch at startup (off by default), one-click Desktop shortcut toggle, and live hotkey conflict indicator.

---

## 🛠️ Build from Source · 开发者本地编译

```powershell
# Visual Studio 2022+ Developer PowerShell
msbuild ClipSnip.sln /restore /p:Configuration=Release /p:Platform="Any CPU"
```
Output / 产物：`src\ClipSnip\bin\Release\net48\ClipSnip.exe`

```bash
# Trigger automated GitHub Release (Installer + Portable + Zip + SHA256)
git tag v1.0.0 && git push origin v1.0.0
```

<details>
<summary><b>📁 Project Structure · 项目结构</b></summary>

```text
ClipSnip/
├── .github/
│   ├── ISSUE_TEMPLATE/             # Bug report & feature request forms
│   └── workflows/release.yml       # CI build, Inno Setup installer & Release
├── Assets/
│   ├── ClipSnip.ico                # Multi-resolution icon (16–256px)
│   └── banner.svg                  # README hero banner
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

</details>

---

## ⭐ Star History · 热度曲线

<a href="https://star-history.com/#stampicdjendji-create/ClipSnip&Date">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="https://api.star-history.com/svg?repos=stampicdjendji-create/ClipSnip&type=Date&theme=dark" />
    <source media="(prefers-color-scheme: light)" srcset="https://api.star-history.com/svg?repos=stampicdjendji-create/ClipSnip&type=Date" />
    <img alt="Star History Chart" src="https://api.star-history.com/svg?repos=stampicdjendji-create/ClipSnip&type=Date" width="100%" />
  </picture>
</a>

---

## 👥 Contributors · 贡献者

<a href="https://github.com/stampicdjendji-create/ClipSnip/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=stampicdjendji-create/ClipSnip" alt="Contributors" />
</a>

---

## 📄 License · 开源协议

Released under the [MIT License](LICENSE). 如果觉得好用，欢迎点个 ⭐ Star 支持一下！

<p align="center">
  <a href="#top">⬆ 回到顶部 / Back to Top</a>
</p>
