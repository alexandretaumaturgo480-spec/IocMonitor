using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IocMonitor.IoC.Configuration;

public class AppSettings
{
    public string ApplicationName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = string.Empty;
}

public class DatabaseSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public int CommandTimeoutInSeconds { get; set; } = 30;
}

public class CacheSettings
{
    public bool Enabled { get; set; } = true;
    public int DefaultExpirationInMinutes { get; set; } = 60;
    public string ConnectionString { get; set; } = string.Empty;
}

public static class SettingsConfiguration
{
    public static IServiceCollection AddSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<AppSettings>(configuration.GetSection("App"));
        services.Configure<DatabaseSettings>(configuration.GetSection("Database"));
        services.Configure<CacheSettings>(configuration.GetSection("Cache"));

        return services;
    }
}