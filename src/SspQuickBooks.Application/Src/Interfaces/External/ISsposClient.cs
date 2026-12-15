using SspQuickBooks.Application.Src.Dto.Sspos;


namespace SspQuickBooks.Application.Src.Interfaces.External;

public interface ISsposClient
{
    Task<SsposInstallationDto?> GetInstallationAsync(CancellationToken cancellationToken);
    Task<LocationDto?> GetLocationAsync(int locationId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderDto>> GetPaidOrdersAsync(int locationId, DateOnly since, CancellationToken cancellationToken);
}
