using SSPPOS_Task_D.Domain.Src.Entities;

namespace SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

public sealed record NewLocation(
    int LocationId,
    int OrganizationId,
    string TimeZone,
    DateTime UpdatedAtUtc
);

public interface ILocationStore
{
    Task<bool> ExistsAsync(int locationId, CancellationToken cancellationToken);
    Task<Location?> GetAsync(int locationId, CancellationToken cancellationToken);
    Task AddAsync(NewLocation location, CancellationToken cancellationToken);
}
