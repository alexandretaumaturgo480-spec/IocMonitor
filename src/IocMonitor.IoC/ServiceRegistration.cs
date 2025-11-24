using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IocMonitor.IoC.Configuration;
using IocMonitor.IoC.DependencyInjection;

namespace IocMonitor.IoC;

public static class ServiceRegistration
{
    public static IServiceCollection RegisterIocMonitorServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAllConfigurations(configuration);
        services.AddAllServices(configuration);

        return services;
    }
}