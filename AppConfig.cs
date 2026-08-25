using System.Text.Json;

namespace DeepseekHarness;

public sealed class AppConfig
{
    /// <summary>DSH Web 地址</summary>
    public string TargetUrl { get; set; } = "http://127.0.0.1:3080";

    /// <summary>WSL 发行版名；留空则使用默认发行版（不带 -d 参数）</summary>
    public string WslDistro { get; set; } = string.Empty;

    public static AppConfig Load(string baseDirectory)
    {
        try
        {
            var path = Path.Combine(baseDirectory, "config.json");
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var cfg = JsonSerializer.Deserialize<AppConfig>(json);
                if (cfg != null)
                {
                    if (string.IsNullOrWhiteSpace(cfg.TargetUrl))
                        cfg.TargetUrl = "http://127.0.0.1:3080";
                    return cfg;
                }
            }
        }
        catch
        {
            // 读取失败则用默认值
        }
        return new AppConfig();
    }
}
