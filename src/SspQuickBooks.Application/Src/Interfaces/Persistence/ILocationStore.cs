using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Interfaces.Persistence;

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
