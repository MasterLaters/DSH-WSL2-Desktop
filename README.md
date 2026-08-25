# Deepseek Harness Desktop

A lightweight Windows desktop wrapper for DSH Web running inside WSL2 Ubuntu, built with .NET 8 WinForms + Microsoft Edge WebView2.

## Features

- Native Windows desktop window (no browser chrome)
- Auto-starts WSL2 + `dsh web` systemd service if port 3080 is not open
- Embeds HarmonyOS Sans SC font for Chinese UI (app-scoped, no system font changes)
- High-DPI aware (PerMonitorV2)
- Self-contained .NET 8 runtime — no separate runtime install needed

## Requirements

- Windows 10/11 with WSL2
- WebView2 Runtime (pre-installed with Microsoft Edge)
- `dsh web` systemd service enabled inside WSL2 (`/etc/systemd/system/dsh-web.service`)

## Build

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

The published output goes to `bin/Release/net8.0-windows/win-x64/publish/`.

## Project Structure

```text
DeepseekHarness.csproj   # .NET project file
Program.cs               # Entry point
MainForm.cs              # WebView2 setup + DSH auto-start + font injection
icon.ico                 # App icon (DeepSeek blue whale)
assets/deepseek-color.svg# Source SVG icon
fonts/                   # HarmonyOS Sans SC fonts embedded into the app
```

## Fonts

The app references HarmonyOS Sans SC for Chinese text. The font files are **not** included in this repository due to redistribution licensing. Place the following TTF files in the `fonts/` directory before building:

- `HarmonyOS_Sans_SC_Light.ttf`
- `HarmonyOS_Sans_SC_Regular.ttf`
- `HarmonyOS_Sans_SC_Medium.ttf`
- `HarmonyOS_Sans_SC_Bold.ttf`

## Usage

1. Make sure `dsh web` is running inside WSL2 on `127.0.0.1:3080`.
2. Run `DeepseekHarness.exe`.
3. The app will connect to the local DSH Web instance automatically.

## License

MIT
