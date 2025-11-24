using MediatR;

namespace IocMonitor.Application.Commands.ProcessTelemetry;

public sealed record ProcessTelemetryCommand(TelemetryData Data,
    string? IdempotencyKey = null,
    string? CorrelationId = null) : IRequest<ProcessTelemetryResult>
{
    public string GetIdempotencyKey()
    {
        if (!string.IsNullOrEmpty(IdempotencyKey))
            return IdempotencyKey;

        var baseKey = $"{Data.DeviceId}_{Data.Timestamp:yyyyMMddHHmmssfff}";
        var hash = Convert.ToBase64String(
            System.Security.Cryptography.SHA256.HashData(
                System.Text.Encoding.UTF8.GetBytes(baseKey)
            )
        );

        return hash[..16];
    }
}