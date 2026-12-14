using SspQuickBooks.Application.Src.Dto;

namespace SspQuickBooks.Application.Src.Interfaces;

public interface ISsposClient
{
    Task<SsposInstallationDto?> GetInstallationAsync(CancellationToken cancellationToken);
    Task<LocationDto?> GetLocationAsync(int locationId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderDto>> GetPaidOrdersAsync(int locationId, DateTimeOffset since, CancellationToken cancellationToken);
}
