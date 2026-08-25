# DSH WSL2 Desktop

基于 **.NET 8 WinForms + Microsoft Edge WebView2** 的轻量级 Windows 桌面应用，封装运行在 WSL2 Ubuntu 中的 [Deepseek Harness (DSH) Web](https://github.com/deepseek-ai/deepseek-harness)，提供原生窗口体验，无浏览器边框。

## 前置条件

- Windows 10/11，已启用 WSL2
- WSL2 中已安装 Ubuntu 26.04（或其他 Debian 系发行版）

---

## 一、Ubuntu 侧部署（WSL2 终端内执行）

### 1. 安装 DSH Web

```bash
# 确保 Node.js 和 npm 已安装
sudo apt update && sudo apt install -y nodejs npm

# 全局安装 Deepseek Harness
npm install -g @deepseek-ai/dsh

# 验证安装
dsh --version
```

### 2. 配置开机自启（systemd）

创建服务文件：

```bash
sudo tee /etc/systemd/system/dsh-web.service > /dev/null <<'EOF'
[Unit]
Description=DSH Web Server
After=network-online.target
Wants=network-online.target

[Service]
Type=simple
ExecStart=/usr/local/bin/dsh web
Restart=on-failure
RestartSec=5
StandardOutput=journal
StandardError=journal

[Install]
WantedBy=multi-user.target
EOF
```

> ⚠️ 如果 `dsh` 不在 `/usr/local/bin/dsh`，请先通过 `which dsh` 确认路径后修改上面的 `ExecStart`。

启用并启动服务：

```bash
sudo systemctl daemon-reload
sudo systemctl enable dsh-web    # 开机自启
sudo systemctl start dsh-web     # 立即启动
```

验证服务正常运行：

```bash
sudo systemctl status dsh-web    # 应显示 active (running)
curl -s -o /dev/null -w "HTTP %{http_code}\n" http://127.0.0.1:3080   # 应返回 HTTP 200
```

常用管理命令：

```bash
sudo systemctl restart dsh-web   # 重启
sudo systemctl stop dsh-web      # 停止
journalctl -u dsh-web -f         # 查看实时日志
```

---

## 二、Windows 侧构建与运行

### 1. 安装 .NET 8 SDK

前往 <https://dot.net> 下载并安装 **.NET 8.0 SDK**（选择对应 Windows x64 的版本）。

安装完成后验证：

```bash
dotnet --version
# 应输出 8.0.xxx
```

### 2. 准备鸿蒙字体

> 仓库因字体授权原因**不包含**鸿蒙字体文件。构建前需自行准备。

将以下 4 个 TTF 文件放入项目的 `fonts/` 目录：

| 文件名 | 字重 |
|--------|------|
| `HarmonyOS_Sans_SC_Light.ttf` | 300 |
| `HarmonyOS_Sans_SC_Regular.ttf` | 400 |
| `HarmonyOS_Sans_SC_Medium.ttf` | 500 |
| `HarmonyOS_Sans_SC_Bold.ttf` | 700 |

> 💡 这些字体仅嵌入到应用中用于中文显示，**不会修改系统字体**。

### 3. WebView2 Runtime

Windows 10/11 通常已随 Microsoft Edge 预装。如果应用启动时报 WebView2 相关错误，请手动下载安装：

👉 <https://developer.microsoft.com/microsoft-edge/webview2/>

### 4. 构建应用

```bash
cd <仓库目录>
dotnet publish -c Release -r win-x64 --self-contained true
```

构建产物位于：

```
bin/Release/net8.0-windows/win-x64/publish/
```

> `--self-contained true` 表示包含完整的 .NET 8 运行时，目标机器无需额外安装 .NET。

### 5. 运行

```bash
cd bin/Release/net8.0-windows/win-x64/publish
.\DeepseekHarness.exe
```

应用会自动检测 WSL2 中的 DSH Web 是否在运行；若未运行，会自动尝试拉起。

---

## 三、配置说明

复制 `config.json.example` 为 `config.json`，按需修改：

```json
{
  "targetUrl": "http://127.0.0.1:3080",
  "wslDistro": ""
}
```

| 字段 | 说明 |
|------|------|
| `targetUrl` | DSH Web 地址（一般无需修改） |
| `wslDistro` | WSL 发行版名，如 `Ubuntu-24.04`；**留空则使用默认发行版** |

查看 WSL 发行版名：

```bash
wsl -l -v
```

---

## 项目结构

```text
DeepseekHarness.csproj   # .NET 8 项目文件
Program.cs               # 应用入口
MainForm.cs              # WebView2 初始化 + DSH 自启 + 鸿蒙字体注入
AppConfig.cs             # 配置加载
icon.ico                 # 应用图标
assets/deepseek-color.svg# 图标源 SVG
fonts/                   # 鸿蒙字体（构建前自行放入）
config.json.example      # 配置模板
```

---

## License

MIT
