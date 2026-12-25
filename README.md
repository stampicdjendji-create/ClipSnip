# ClipSnip · 纯内存无痕截图器

<p align="center">
  <b>截图只进剪切板，绝不落盘；告别满硬盘的临时截图垃圾。</b>
</p>

<p align="center">
  <img alt="Platform" src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6?style=flat-square" />
  <img alt="Framework" src="https://img.shields.io/badge/.NET%20Framework-4.8%20(系统自带)-512BD4?style=flat-square" />
  <img alt="License" src="https://img.shields.io/badge/License-MIT-green?style=flat-square" />
  <img alt="Zero Disk" src="https://img.shields.io/badge/隐私-纯内存%20·%20零落盘-0EA5E9?style=flat-square" />
</p>

---

## 为什么做这个工具？

平时发聊天、写文档、问 AI，绝大多数截图**只是临时粘贴一次**，根本不需要保存成文件。  
但 Windows 自带截图工具会自动把每张图存进 `图片/屏幕截图` 文件夹，几个月下来动辄几百上千张垃圾图片，还得手动清理。

**ClipSnip** 就是为这个场景而生的极简工具：

- **纯内存，零落盘**：截图只存在于内存与剪切板中，绝不在硬盘生成任何图片或缓存文件。
- **免安装，打开即用**：单文件绿色版 `.exe`，体积仅约百 KB，**无需安装任何运行库**（基于 Windows 10/11 系统自带的 .NET Framework 4.8）。
- **最近 5 张横向历史栏**：临时切过别的复制内容也不怕，一键横向弹出近 5 张缩略图，点一下立刻重新复制。
- **零第三方依赖，零联网**：纯微软官方 WPF + Win32 API 编写，代码透明可审计，无广告、无上传、无后台遥测。

---

## 小白 3 步上手

### 1. 下载
打开本仓库右侧 **[Releases](../../releases)** 页面，下载最新的 **`ClipSnip.exe`**（仅几十 KB，绿色单文件）。

### 2. 运行
直接**双击 `ClipSnip.exe`** 启动。  
没有安装向导、不需要管理员权限。启动后它会自动缩到桌面**右下角系统托盘**（蓝色方框小图标），静默等待你的快捷键。

> **提示**：如果 Windows 弹出“已保护你的电脑 (SmartScreen)”，点击 **更多信息 → 仍要运行** 即可（个人开源工具未购买商业代码签名证书属正常现象，你也可以随时自行编译源代码）。

### 3. 开始截图
- 按 **`Alt + Shift + Z`**：鼠标变成十字准星，**拖动框选**任意区域，**松开鼠标**立刻复制到剪切板！去微信、QQ、Word、浏览器直接 **`Ctrl + V`** 粘贴即可。
- 按 **`Alt + Shift + X`**：屏幕中央**横向列出最近 5 张缩小版历史截图**，**点击任意一张**（或按数字键 `1`–`5`）立即重新复制到剪切板。

> **为什么不用 `Ctrl + Alt + A` / `Ctrl + Alt + Z`？** 因为这些常见组合容易和 QQ、微信、联想电脑管家等软件的默认快捷键撞车。`Alt + Shift + Z` / `Alt + Shift + X` 同样左手单手顺手按，又几乎不冲突。

---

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

---

## 系统托盘功能

右键点击右下角 **ClipSnip 图标**：

- **截图到剪切板 (`Alt+Shift+Z`)**
- **查看最近 5 张 (`Alt+Shift+X`)**
- **清空内存历史 (N/5)** — 一键释放内存
- **开机自动启动** — 默认关闭；开启后仅写入当前用户标准启动项 (`HKCU\...\Run`)
- **使用说明 / 关于**
- **退出** — 退出时自动清空所有内存截图

---

## 特性细节

- **高分屏与多显示器友好**：支持 `PerMonitorV2` DPI 感知与多屏虚拟桌面，在 100% / 125% / 150% / 200% 缩放屏幕下均能像素级精确裁切。
- **兼容性强**：写入剪切板时同时提供标准 **Bitmap (DIB)** 与 **PNG** 两种格式，并带自动重试机制（避免微信/QQ 抢占剪切板导致偶尔复制失败）。
- **低内存零泄漏**：严格限制最多保留最近 5 张，并妥善释放所有 Win32 GDI 句柄（`HBITMAP` / `HDC`）。
- **单实例保护**：重复双击不会启动多个重复进程抢占快捷键。
- **自适应屏幕宽度**：在 1280×720、1366×768 或高分屏笔记本上，5 张历史缩略图也会自动缩放以完整横向显示。

---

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
- **更少误报、极低占用**：无需 PyInstaller 打包，纯微软官方技术栈，启动瞬间完成。

---

## 开发者本地编译

### 环境要求
- Windows 10 / 11
- Visual Studio 2022+（包含 `.NET 桌面开发` 工作负载）或独立 MSBuild

### 编译命令
```powershell
# 使用 Visual Studio 的 MSBuild（Developer PowerShell 中直接运行）
msbuild ClipSnip.sln /restore /p:Configuration=Release /p:Platform="Any CPU"
```
编译产物位于：`src\ClipSnip\bin\Release\net48\ClipSnip.exe`

### 发布新版本（GitHub Actions 自动构建）
推送 `v*` 标签即可自动编译、打包并上传到 GitHub Releases：
```bash
git tag v1.0.0
git push origin v1.0.0
```

---

## 项目结构

```text
ClipSnip/
├── .github/workflows/release.yml   # 自动编译与发布工作流
├── Assets/ClipSnip.ico             # 多分辨率应用图标 (16–256px)
├── src/ClipSnip/
│   ├── Native/NativeMethods.cs     # Win32 P/Invoke（热键、BitBlt、多屏 DPI）
│   ├── Core/
│   │   ├── HistoryItem.cs          # 内存截图数据模型
│   │   ├── HistoryStore.cs         # 线程安全、最多 5 张的内存队列
│   │   ├── ScreenCapture.cs        # 物理像素全屏抓取与高清缩略图生成
│   │   ├── ClipboardHelper.cs      # Bitmap + PNG 双格式剪切板写入（带重试）
│   │   ├── HotkeyManager.cs        # 全局热键消息窗口与释放管理
│   │   ├── AutoStartHelper.cs      # 可选开机自启（默认关闭）
│   │   └── IconFactory.cs          # 系统托盘图标加载
│   └── UI/
│       ├── OverlayWindow.*         # 全屏框选遮罩窗口
│       ├── HistoryWindow.*         # 横向最近 5 张历史缩略图栏
│       ├── ToastWindow.*           # 无焦点复制成功提示条
│       └── AboutWindow.*           # 快捷键与隐私说明弹窗
├── ClipSnip.sln
├── LICENSE                         # MIT License
└── README.md
```

---

## 开源协议

本项目基于 [MIT License](LICENSE) 开源，欢迎 Star、提 Issue 或提交 PR！
