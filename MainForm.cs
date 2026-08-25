using System.Diagnostics;
using System.Drawing;
using System.Net.Sockets;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace DeepseekHarness;

public class MainForm : Form
{
    private const string DefaultTargetUrl = "http://127.0.0.1:3080";
    private const string FontHost = "harness.fonts";

    private readonly AppConfig _config;
    private WebView2? _webView;
    private readonly Label _status;

    public MainForm()
    {
        _config = AppConfig.Load(AppContext.BaseDirectory);
        if (string.IsNullOrWhiteSpace(_config.TargetUrl))
            _config.TargetUrl = DefaultTargetUrl;

        Text = "Deepseek Harness";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1400, 900);
        MinimumSize = new Size(800, 600);
        WindowState = FormWindowState.Maximized;
        BackColor = Color.White;

        _status = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Text = "正在检查 DSH Web 服务...",
            Font = new Font("Microsoft YaHei UI", 12f),
            ForeColor = Color.FromArgb(70, 70, 70)
        };
        Controls.Add(_status);

        Load += async (_, _) => await InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await EnsureDshRunningAsync();
        await InitializeWebViewAsync();
    }

    // ---------- 1. 确保 WSL2 中的 dsh web 在运行 ----------
    private async Task EnsureDshRunningAsync()
    {
        if (IsPortOpen()) return;

        _status.Text = "正在启动 WSL2 与 DSH Web 服务...";
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = "wsl.exe",
                Arguments = BuildWslStartCommand(),
                UseShellExecute = false,
                CreateNoWindow = true
            };
            Process.Start(psi);
        }
        catch (Exception ex)
        {
            _status.Text = "调用 wsl.exe 失败: " + ex.Message;
            return;
        }

        // 最多等 90 秒
        for (int i = 1; i <= 90; i++)
        {
            await Task.Delay(1000);
            if (IsPortOpen()) return;
            _status.Text = $"正在等待 DSH Web 启动... ({i}s)";
        }
        _status.Text = $"警告: 90 秒内未能检测到 DSH Web ({_config.TargetUrl})，仍将尝试打开页面。";
    }

    // 生成 wsl.exe 启动命令；若配置了发行版名则加 -d 参数
    private string BuildWslStartCommand()
    {
        var distroArg = string.IsNullOrWhiteSpace(_config.WslDistro)
            ? ""
            : $"-d {_config.WslDistro} ";
        return $"{distroArg}-- bash -lc " +
            "\"systemctl start dsh-web >/dev/null 2>&1 || (nohup dsh web >/dev/null 2>&1 &)\"";
    }

    private bool IsPortOpen()
    {
        try
        {
            var uri = new Uri(_config.TargetUrl);
            var host = uri.Host == "localhost" ? "127.0.0.1" : uri.Host;
            var port = uri.Port;
            using var client = new TcpClient();
            var task = client.ConnectAsync(host, port);
            return task.Wait(800) && client.Connected;
        }
        catch
        {
            return false;
        }
    }

    // ---------- 2. 初始化 WebView2 ----------
    private async Task InitializeWebViewAsync()
    {
        _webView = new WebView2 { Dock = DockStyle.Fill };
        _webView.CoreWebView2InitializationCompleted += OnWebViewInitialized;
        Controls.Add(_webView);

        try
        {
            // WebView2 用户数据目录放到 Windows 本地 AppData，
            // 避免应用位于 WSL 文件系统时缓存经 9P 协议读写导致变慢
            var userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DeepseekHarness", "WebView2");
            var env = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await _webView.EnsureCoreWebView2Async(env);
        }
        catch (Exception ex)
        {
            ShowFatalError("WebView2 初始化失败:\n" + ex.Message +
                "\n\n请确认已安装 WebView2 Runtime:\nhttps://developer.microsoft.com/microsoft-edge/webview2/");
        }
    }

    private async void OnWebViewInitialized(object? sender, CoreWebView2InitializationCompletedEventArgs e)
    {
        if (!e.IsSuccess)
        {
            ShowFatalError("WebView2 初始化失败:\n" + e.InitializationException.Message +
                "\n\n请安装 WebView2 Runtime:\nhttps://developer.microsoft.com/microsoft-edge/webview2/");
            return;
        }

        var core = _webView!.CoreWebView2;

        // 界面设置
        var settings = core.Settings;
        settings.AreDevToolsEnabled = false;
        settings.AreDefaultContextMenusEnabled = true;
        settings.IsZoomControlEnabled = true;

        // 内置鸿蒙字体: 把应用目录下的 fonts 文件夹映射为虚拟主机(仅本应用可见,不改系统字体)
        var fontsDir = Path.Combine(AppContext.BaseDirectory, "fonts");
        if (Directory.Exists(fontsDir))
        {
            core.SetVirtualHostNameToFolderMapping(FontHost, fontsDir,
                CoreWebView2HostResourceAccessKind.Allow);
            await core.AddScriptToExecuteOnDocumentCreatedAsync(BuildFontInjectionScript());
        }

        // 新窗口请求在同一窗口内导航
        core.NewWindowRequested += (s, args) =>
        {
            args.Handled = true;
            core.Navigate(args.Uri);
        };

        _status.Visible = false;
        core.Navigate(_config.TargetUrl);
    }

    // ---------- 3. 鸿蒙字体注入脚本(只作用于本应用) ----------
    private static string BuildFontInjectionScript()
    {
        return """
(function () {
  function inject() {
    if (document.getElementById('__dsh_font__')) return;
    var style = document.createElement('style');
    style.id = '__dsh_font__';
    style.textContent = [
      "@font-face{font-family:'HarmonyOS Sans SC';font-weight:300;src:url('https://harness.fonts/HarmonyOS_Sans_SC_Light.ttf') format('truetype');}",
      "@font-face{font-family:'HarmonyOS Sans SC';font-weight:400;src:url('https://harness.fonts/HarmonyOS_Sans_SC_Regular.ttf') format('truetype');}",
      "@font-face{font-family:'HarmonyOS Sans SC';font-weight:500;src:url('https://harness.fonts/HarmonyOS_Sans_SC_Medium.ttf') format('truetype');}",
      "@font-face{font-family:'HarmonyOS Sans SC';font-weight:700;src:url('https://harness.fonts/HarmonyOS_Sans_SC_Bold.ttf') format('truetype');}",
      "body *:not(code):not(pre):not(kbd):not(samp):not(textarea):not([class*='icon']):not([class*='Icon']):not(.material-icons){font-family:'HarmonyOS Sans SC','Microsoft YaHei UI','Segoe UI',sans-serif !important;}",
      "code,pre,kbd,samp,textarea{font-family:'Cascadia Code',Consolas,'Courier New',monospace !important;}"
    ].join('\n');
    (document.head || document.documentElement).appendChild(style);
  }
  if (document.head) inject();
  else document.addEventListener('DOMContentLoaded', inject);
})();
""";
    }

    private void ShowFatalError(string message)
    {
        _status.Text = message;
        _status.Font = new Font("Microsoft YaHei UI", 11f);
        _status.ForeColor = Color.Firebrick;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _webView?.Dispose();
        base.OnFormClosed(e);
    }
}
