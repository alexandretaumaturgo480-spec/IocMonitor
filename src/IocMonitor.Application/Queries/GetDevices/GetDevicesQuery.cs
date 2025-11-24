using MediatR;

namespace IocMonitor.Application.Queries.GetDevices;

public record GetDevicesQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? LocationFilter = null,
    string? StatusFilter = null
) : IRequest<GetDevicesResult>;

public record GetDevicesResult(
    List<DeviceInfo> Devices,
    int TotalCount,
    int PageNumber,
    int PageSize
);

public record DeviceInfo(
    string Id,
    string Name,
    string Location,
    string DeviceType,
    string Status,
    DateTime LastSeen,
    Dictionary<string, string> Properties
);