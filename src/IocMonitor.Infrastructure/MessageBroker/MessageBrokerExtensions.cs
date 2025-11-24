using IocMonitor.Domain.Base.Services;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace IocMonitor.Infrastructure.MessageBroker;

public static class MessageBrokerExtensions
{
    public static IServiceCollection AddMessageBroker(this IServiceCollection services, IConfiguration configuration)
    {
        var rabbitSettings = new RabbitMQSettings();
        configuration.GetSection("RabbitMQ").Bind(rabbitSettings);
        services.Configure<RabbitMQSettings>(config => configuration.GetSection("RabbitMQ").Bind(config));

        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                var settings = context.GetService<IOptions<RabbitMQSettings>>()?.Value ?? rabbitSettings;

                if (!string.IsNullOrEmpty(settings.ConnectionString))
                {
                    cfg.Host(new Uri(settings.ConnectionString));
                }
                else
                {
                    cfg.Host(settings.Host, h =>
                    {
                        h.Username(settings.Username);
                        h.Password(settings.Password);

                        if (settings.UseSsl)
                        {
                            h.UseSsl(s =>
                            {
                                s.Protocol = System.Security.Authentication.SslProtocols.Tls12;
                            });
                        }
                    });
                }

                cfg.UseMessageRetry(r => r.Incremental(
                    settings.RetryCount,
                    TimeSpan.FromSeconds(1),
                    settings.RetryDelay));

                cfg.UseConcurrencyLimit(settings.ConcurrentMessageLimit);
                cfg.PrefetchCount = settings.PrefetchCount;

                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IMessagePublisher, MassTransitMessagePublisher>();

        return services;
    }

    public static IServiceCollection AddMessageConsumers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        { 
            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitSettings = context.GetService<IOptions<RabbitMQSettings>>()?.Value ?? new RabbitMQSettings();

                if (!string.IsNullOrEmpty(rabbitSettings.ConnectionString))
                {
                    cfg.Host(new Uri(rabbitSettings.ConnectionString));
                }
                else
                {
                    cfg.Host(rabbitSettings.Host, h =>
                    {
                        h.Username(rabbitSettings.Username);
                        h.Password(rabbitSettings.Password);

                        if (rabbitSettings.UseSsl)
                        {
                            h.UseSsl(s =>
                            {
                                s.Protocol = System.Security.Authentication.SslProtocols.Tls12;
                            });
                        }
                    });
                }

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}