using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IocMonitor.IoC.Configuration;

public static class HealthCheckConfiguration
{
    public static IServiceCollection AddCustomHealthChecks(this IServiceCollection services, IConfiguration configuration)
    {
        var healthChecksBuilder = services.AddHealthChecks();

        return services;
    }
}