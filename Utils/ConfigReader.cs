using Microsoft.Extensions.Configuration;

namespace UIAutomationFramework.Utils;

public static class ConfigReader
{
    private static IConfigurationRoot _config;

    static ConfigReader()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

        _config = builder.Build();
    }

    public static bool Headless => bool.Parse(_config["Browser:Headless"]);
    public static int SlowMo => int.Parse(_config["Browser:SlowMo"]);
    public static string Browser => _config["Browser:Name"];
    public static string BaseUrl => _config["TestSettings:BaseUrl"];
    public static int Width => int.Parse(_config["Browser:Width"]);
    public static int Height => int.Parse(_config["Browser:Height"]);
}