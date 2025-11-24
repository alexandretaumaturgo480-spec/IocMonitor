using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IocMonitor.IoC.Configuration;
using IocMonitor.IoC.DependencyInjection;

namespace IocMonitor.IoC;

public static class ApiServiceRegistration
{
    public static IServiceCollection RegisterIngestionApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddIngestionApiConfigurations(configuration);
        services.AddAllServices(configuration);

        return services;
    }

    public static IServiceCollection RegisterMetricsApiServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddControllers();
        services.AddMetricsApiConfigurations(configuration);
        services.AddAllServices(configuration);

        return services;
    }
}