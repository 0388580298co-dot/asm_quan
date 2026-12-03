using Microsoft.Extensions.Configuration;
namespace FashionStore.Tests.Configuration;
public sealed class TestSettings
{
    public string Browser { get; init; } = "Chrome";
    public bool Headless { get; init; } = true;
    public int TimeoutSeconds { get; init; } = 10;
    public int PageLoadTimeoutSeconds { get; init; } = 30;
    public string BaseUrl
    {
        get
        {
            foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                var directory = new DirectoryInfo(start);
                while (directory != null)
                {
                    var path = Path.Combine(directory.FullName, "FashionStore.Web", "index.html");
                    if (File.Exists(path)) return new Uri(path).AbsoluteUri;
                    directory = directory.Parent;
                }
            }
            throw new DirectoryNotFoundException("Không tìm thấy FashionStore.Web/index.html. Hãy chạy test trong repository đã giải nén đầy đủ.");
        }
    }
    public static TestSettings Load() =>
        new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables().Build().GetSection("TestSettings").Get<TestSettings>() ?? new();
}