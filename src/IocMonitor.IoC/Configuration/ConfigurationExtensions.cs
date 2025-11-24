using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IocMonitor.IoC.Configuration;

namespace IocMonitor.IoC.Configuration;

public static class ConfigurationExtensions
{
    public static IServiceCollection AddAllConfigurations(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSettings(configuration);
        services.AddCustomLogging(configuration);
        services.AddCustomCors(configuration);
        services.AddCustomHealthChecks(configuration);

        return services;
    }

    public static IServiceCollection AddIngestionApiConfigurations(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAllConfigurations(configuration);
        services.AddIngestionApiOpenApi(configuration);

        return services;
    }

    public static IServiceCollection AddMetricsApiConfigurations(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAllConfigurations(configuration);
        services.AddMetricsApiOpenApi(configuration);

        return services;
    }
}