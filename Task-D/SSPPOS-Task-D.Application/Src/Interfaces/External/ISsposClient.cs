using SSPPOS_Task_D.Application.Src.Dto.Sspos;


namespace SSPPOS_Task_D.Application.Src.Interfaces.External;

public interface ISsposClient
{
    Task<SsposInstallationDto?> GetInstallationAsync(CancellationToken cancellationToken);
    Task<LocationDto?> GetLocationAsync(int locationId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderDto>> GetPaidOrdersAsync(int locationId, DateOnly since, CancellationToken cancellationToken);
}
