using IocMonitor.Ingestion.Processor;
using IocMonitor.Ingestion.Processor.Consumers;
using IocMonitor.Ingestion.Processor.Workers;
using IocMonitor.Infrastructure.MessageBroker;
using IocMonitor.IoC.DependencyInjection;
using IocMonitor.Application.Commands.PublishTelemetry;
using MassTransit;
using Microsoft.Extensions.Options;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDomainServices();
builder.Services.AddApplicationServices();

builder.Services.AddInfrastructureServicesWithoutMessageBroker(builder.Configuration);

var rabbitSettings = new RabbitMQSettings();
builder.Configuration.GetSection("RabbitMQ").Bind(rabbitSettings);
builder.Services.Configure<RabbitMQSettings>(config => builder.Configuration.GetSection("RabbitMQ").Bind(config));

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<TelemetryDataConsumer>();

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

        cfg.ReceiveEndpoint("telemetry-processing-queue", e =>
        {
            e.Bind<TelemetryData>();

            e.ConfigureConsumer<TelemetryDataConsumer>(context);
        });
    });
});

builder.Services.AddHostedService<Worker>();
builder.Services.AddHostedService<HistoricalAggregationWorker>();

var host = builder.Build();
host.Run();
