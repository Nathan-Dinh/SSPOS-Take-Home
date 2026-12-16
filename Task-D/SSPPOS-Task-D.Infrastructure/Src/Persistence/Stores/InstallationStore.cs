using Microsoft.EntityFrameworkCore;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;
using SSPPOS_Task_D.Domain.Src.Entities;

namespace SSPPOS_Task_D.Infrastructure.Src.Persistence.Stores;

internal sealed class InstallationStore(AppDbContext db) : IInstallationStore
{
    public async Task<bool> UpsertAsync(
        NewInstallation installation,
        CancellationToken cancellationToken
    )
    {
        try
        {
            return await TryUpsertAsync(installation, cancellationToken);
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return await TryUpsertAsync(installation, cancellationToken);
        }
    }

    public async Task<bool> MarkRemovedAsync(
        int installationId,
        CancellationToken cancellationToken
    )
    {
        var existing = await db.Installations
            .FirstOrDefaultAsync(i => i.InstallationId == installationId, cancellationToken);

        if (existing is null)
            return false;

        if (existing.Status != InstallationStatus.Removed)
        {
            existing.Status = InstallationStatus.Removed;
            existing.UpdatedAtUtc = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }

        return true;
    }

    private async Task<bool> TryUpsertAsync(
        NewInstallation installation,
        CancellationToken cancellationToken
    )
    {
        var now = DateTime.UtcNow;
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        var previous = await db.Installations
            .Where(i => i.LocationId == installation.LocationId
                && i.InstallationId != installation.InstallationId
                && i.Status == InstallationStatus.Active)
            .ToListAsync(cancellationToken);

        foreach (var old in previous)
        {
            old.Status = InstallationStatus.Removed;
            old.UpdatedAtUtc = now;
        }

        await db.SaveChangesAsync(cancellationToken);

        var existing = await db.Installations
            .FirstOrDefaultAsync(i => i.InstallationId == installation.InstallationId, cancellationToken);
        var created = existing is null;
        if (existing is null)
        {
            db.Installations.Add(new Installation
            {
                InstallationId = installation.InstallationId,
                PluginId = installation.PluginId,
                OrganizationId = installation.OrganizationId,
                LocationId = installation.LocationId,
                IsTrial = installation.IsTrial,
                TrialEndsAtUtc = installation.TrialEndsAtUtc,
                Status = InstallationStatus.Active,
                InstalledAtUtc = now,
                UpdatedAtUtc = now,
            });
        }
        else
        {
            existing.PluginId = installation.PluginId;
            existing.OrganizationId = installation.OrganizationId;
            existing.LocationId = installation.LocationId;
            existing.IsTrial = installation.IsTrial;
            existing.TrialEndsAtUtc = installation.TrialEndsAtUtc;
            existing.Status = InstallationStatus.Active;
            existing.UpdatedAtUtc = now;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return created;
    }
}
