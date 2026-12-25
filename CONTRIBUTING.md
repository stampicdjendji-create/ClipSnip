# Contributing · 参与贡献

欢迎提交 Issue 或 Pull Request！  
Contributions, bug reports, and Pull Requests are welcome!

## Core Principles / 核心原则

1. **Zero disk writes / 零落盘**：截图与历史数据不得写入磁盘或 `%TEMP%`（仅用户主动开启的开机自启或桌面快捷方式例外）。
2. **Zero third-party dependencies / 零第三方依赖**：保持纯微软官方 WPF + WinForms + Win32 API 技术栈，单文件发布、易审计。
3. **Beginner-friendly UX / 小白友好**：保持开箱即用，文案统一放在 [Strings.cs](src/ClipSnip/Core/Strings.cs) 中并同时维护简体中文与 English。

## Local Build / 本地编译

```powershell
# Developer PowerShell for VS 2022+
msbuild ClipSnip.sln /restore /p:Configuration=Release /p:Platform="Any CPU"
```

## Optional: Build Installer / 可选：打包安装包

安装 [Inno Setup 6](https://jrsoftware.org/isinfo.php) 后运行：

```powershell
iscc /DAppVersion=1.0.0 installer\ClipSnip.iss
```
