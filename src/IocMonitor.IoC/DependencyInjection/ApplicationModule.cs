using Microsoft.Extensions.DependencyInjection;

namespace IocMonitor.IoC.DependencyInjection;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationHandlers(this IServiceCollection services)
    {
        return services;
    }

    public static IServiceCollection AddApplicationValidators(this IServiceCollection services)
    {
        return services;
    }
}