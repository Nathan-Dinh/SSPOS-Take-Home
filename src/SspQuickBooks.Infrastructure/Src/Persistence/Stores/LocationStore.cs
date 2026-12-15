using Microsoft.EntityFrameworkCore;
using SspQuickBooks.Application.Src.Interfaces.Persistence;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Infrastructure.Src.Persistence.Stores;

internal sealed class LocationStore(AppDbContext db) : ILocationStore
{
    public Task<bool> ExistsAsync(int locationId, CancellationToken cancellationToken) =>
        db.Locations.AnyAsync(l => l.LocationId == locationId, cancellationToken);

    public Task<Location?> GetAsync(int locationId, CancellationToken cancellationToken) =>
        db.Locations.AsNoTracking().FirstOrDefaultAsync(l => l.LocationId == locationId, cancellationToken);

    public async Task AddAsync(NewLocation location, CancellationToken cancellationToken)
    {
        db.Locations.Add(new Location
        {
            LocationId = location.LocationId,
            OrganizationId = location.OrganizationId,
            TimeZone = location.TimeZone,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = location.UpdatedAtUtc,
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            if (!await ExistsAsync(location.LocationId, cancellationToken))
                throw;
        }
    }
}
