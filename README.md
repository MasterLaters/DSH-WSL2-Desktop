# DSH WSL2 Desktop

一个轻量级 Windows 桌面应用，封装运行在 WSL2 Ubuntu 中的 Deepseek Harness (DSH) Web。基于 .NET 8 WinForms + WebView2 构建，原生窗口体验、无浏览器边框。

## 特性

- 原生 Windows 桌面窗口（无浏览器边框）
- 自动拉起 WSL2 中的 `dsh web`（若端口 3080 未监听）
- 内置 HarmonyOS Sans SC 鸿蒙字体（仅作用于本应用，不改系统字体）
- 高 DPI 感知（PerMonitorV2）
- .NET 8 自包含运行时，无需额外安装 .NET

## 环境要求

- Windows 10/11 + WSL2
- WebView2 Runtime（随 Microsoft Edge 预装）
- WSL2 内已启用 `dsh web` systemd 服务（`/etc/systemd/system/dsh-web.service`）

## 配置

复制 `config.json.example` 为 `config.json`，按需修改：

```json
{
  "targetUrl": "http://127.0.0.1:3080",
  "wslDistro": ""
}
```

- `targetUrl`：DSH Web 地址
- `wslDistro`：WSL 发行版名（如 `Ubuntu-24.04`）；留空则使用默认发行版

## 构建

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

产物在 `bin/Release/net8.0-windows/win-x64/publish/`。

## 项目结构

```text
DeepseekHarness.csproj   # 项目文件
Program.cs               # 入口
MainForm.cs              # WebView2 初始化 + DSH 自启 + 字体注入
AppConfig.cs             # 配置加载
icon.ico                 # 应用图标
assets/deepseek-color.svg# 图标源 SVG
fonts/                   # 鸿蒙字体（构建前自行放入）
```

## 字体

应用为中文界面使用 HarmonyOS Sans SC。字体文件因分发授权**未包含**在本仓库中，构建前请将以下 TTF 放入 `fonts/` 目录：

- `HarmonyOS_Sans_SC_Light.ttf`
- `HarmonyOS_Sans_SC_Regular.ttf`
- `HarmonyOS_Sans_SC_Medium.ttf`
- `HarmonyOS_Sans_SC_Bold.ttf`

## 使用

1. 确保 WSL2 中的 `dsh web` 运行于 `127.0.0.1:3080`。
2. 运行 `DeepseekHarness.exe`。
3. 应用会自动连接本地 DSH Web 实例。

## License

MIT
