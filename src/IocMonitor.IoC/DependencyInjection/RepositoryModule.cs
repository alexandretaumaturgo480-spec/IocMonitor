using Microsoft.Extensions.DependencyInjection;

namespace IocMonitor.IoC.DependencyInjection;

public static class RepositoryModule
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        return services;
    }
}