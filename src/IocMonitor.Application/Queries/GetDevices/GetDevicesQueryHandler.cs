using MediatR;
using Microsoft.Extensions.Logging;

namespace IocMonitor.Application.Queries.GetDevices;

public sealed class GetDevicesQueryHandler : IRequestHandler<GetDevicesQuery, GetDevicesResult>
{
    private readonly ILogger<GetDevicesQueryHandler> _logger;

    public GetDevicesQueryHandler(ILogger<GetDevicesQueryHandler> logger)
    {
        _logger = logger;
    }

    public async Task<GetDevicesResult> Handle(GetDevicesQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting devices - Page: {PageNumber}, Size: {PageSize}", request.PageNumber, request.PageSize);

        try
        {
            await Task.Delay(1, cancellationToken);
            var devices = new List<DeviceInfo>
            {
                new("device-001", "Temperature Sensor 1", "Building A", "Sensor", "Active", DateTime.UtcNow.AddMinutes(-5), 
                    new Dictionary<string, string> { ["Model"] = "TempSense Pro", ["Version"] = "1.2" }),
                new("device-002", "Humidity Sensor 1", "Building B", "Sensor", "Active", DateTime.UtcNow.AddMinutes(-2), 
                    new Dictionary<string, string> { ["Model"] = "HumidPro", ["Version"] = "2.1" }),
                new("device-003", "Motion Detector 1", "Building A", "Security", "Inactive", DateTime.UtcNow.AddHours(-2), 
                    new Dictionary<string, string> { ["Model"] = "MotionGuard", ["Version"] = "3.0" })
            };

            if (!string.IsNullOrEmpty(request.LocationFilter))
            {
                devices = devices.Where(d => d.Location.Contains(request.LocationFilter, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(request.StatusFilter))
            {
                devices = devices.Where(d => d.Status.Equals(request.StatusFilter, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var totalCount = devices.Count;
            var pagedDevices = devices
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            _logger.LogInformation("Found {TotalCount} devices, returning {ReturnedCount} for page {PageNumber}", 
                totalCount, pagedDevices.Count, request.PageNumber);

            return new GetDevicesResult(pagedDevices, totalCount, request.PageNumber, request.PageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting devices");
            return new GetDevicesResult(new List<DeviceInfo>(), 0, request.PageNumber, request.PageSize);
        }
    }
}