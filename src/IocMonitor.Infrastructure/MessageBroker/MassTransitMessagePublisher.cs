using IocMonitor.Domain.Base.Services;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Infrastructure.MessageBroker;

public class MassTransitMessagePublisher : IMessagePublisher
{
    private readonly IPublishEndpoint _publishEndpoint; 
    private readonly ILogger<MassTransitMessagePublisher> _logger;

    public MassTransitMessagePublisher(
        IPublishEndpoint publishEndpoint, 
        ILogger<MassTransitMessagePublisher> logger)
    {
        _publishEndpoint = publishEndpoint; 
        _logger = logger;
    }

    public async Task PublishAsync<T>(T message, string topic, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            _logger.LogInformation("Publishing message to topic {Topic}. Message type: {MessageType}", topic, typeof(T).Name);

            await _publishEndpoint.Publish(message, context =>
            {
                context.SetRoutingKey(topic);
            }, cancellationToken);

            _logger.LogInformation("Message published successfully to topic {Topic}", topic);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message to topic {Topic}", topic);
            throw;
        }
    }

    public async Task PublishAsync<T>(T message, string topic, string routingKey, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            _logger.LogInformation("Publishing message to topic {Topic} with routing key {RoutingKey}. Message type: {MessageType}", 
                topic, routingKey, typeof(T).Name);

            await _publishEndpoint.Publish(message, context =>
            {
                context.SetRoutingKey(routingKey);
                if (!string.IsNullOrEmpty(topic))
                {
                    context.Headers.Set("Topic", topic);
                }
            }, cancellationToken);

            _logger.LogInformation("Message published successfully to topic {Topic} with routing key {RoutingKey}", topic, routingKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message to topic {Topic} with routing key {RoutingKey}", topic, routingKey);
            throw;
        }
    }

    public async Task PublishAsync<T>(T message, MessageOptions options, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            _logger.LogInformation("Publishing message with options. Topic: {Topic}, RoutingKey: {RoutingKey}, Message type: {MessageType}", 
                options.Topic, options.RoutingKey, typeof(T).Name);

            if (options.Delay.HasValue)
            {
                _logger.LogWarning("Delayed publish not implemented yet. Publishing immediately.");
            }

            await _publishEndpoint.Publish(message, context =>
            {
                ConfigurePublishContext(context, options);
            }, cancellationToken);

            _logger.LogInformation("Message published successfully with options. Topic: {Topic}, RoutingKey: {RoutingKey}", 
                options.Topic, options.RoutingKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message with options. Topic: {Topic}, RoutingKey: {RoutingKey}", 
                options.Topic, options.RoutingKey);
            throw;
        }
    }

    private static void ConfigurePublishContext<T>(PublishContext<T> context, MessageOptions options) where T : class
    {
        if (!string.IsNullOrEmpty(options.RoutingKey))
        {
            context.SetRoutingKey(options.RoutingKey);
        }

        if (!string.IsNullOrEmpty(options.Topic))
        {
            context.Headers.Set("Topic", options.Topic);
        }

        if (options.Headers.Count > 0)
        {
            foreach (var header in options.Headers)
            {
                context.Headers.Set(header.Key, header.Value);
            }
        }

        if (options.Priority > 0)
        {
            context.SetPriority((byte)Math.Min(options.Priority, 255));
        }

        if (options.TimeToLive.HasValue)
        {
            context.TimeToLive = options.TimeToLive.Value;
        }

        if (options.Persistent)
        {
            context.Durable = true;
        }
    }
}