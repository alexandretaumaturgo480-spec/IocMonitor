using MediatR;

namespace IocMonitor.Application.Commands.PublishTelemetry;

public record PublishTelemetryDataCommand(TelemetryData Telemetry) : IRequest;

