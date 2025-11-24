using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using IocMonitor.Infrastructure.MessageBroker;
using IocMonitor.Infrastructure.Services;
using IocMonitor.Domain.Services;
using Microsoft.OpenApi.Models;
using MediatR;
using System.Reflection;
using IocMonitor.Infrastructure.Data;

namespace IocMonitor.IoC.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var applicationAssembly = Assembly.Load("IocMonitor.Application");
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMessageBroker(configuration);

        services.AddMemoryCache();
        services.AddSingleton<IIdempotencyService, MemoryIdempotencyService>();

        services.AddDatabaseServices(configuration);

        return services;
    }

    public static IServiceCollection AddInfrastructureServicesWithoutMessageBroker(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddSingleton<IIdempotencyService, MemoryIdempotencyService>();

        services.AddDatabaseServices(configuration);
        
        services.AddScoped<IocMonitor.Domain.Base.Services.IMessagePublisher, MassTransitMessagePublisher>();

        return services;
    }

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services, string apiTitle, string apiVersion = "v1", string? apiDescription = null)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc(apiVersion, new OpenApiInfo
            {
                Title = apiTitle,
                Version = apiVersion,
                Description = apiDescription ?? $"API documentation for {apiTitle}"
            });
        });

        return services;
    }

    public static IServiceCollection AddAllServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDomainServices();
        services.AddApplicationServices();
        services.AddInfrastructureServices(configuration);

        return services;
    }
}