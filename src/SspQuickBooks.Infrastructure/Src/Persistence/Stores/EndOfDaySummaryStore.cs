using Microsoft.EntityFrameworkCore;
using SspQuickBooks.Application.Src.Interfaces.Persistence;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Infrastructure.Src.Persistence.Stores;

internal sealed class EndOfDaySummaryStore(AppDbContext db) : IEndOfDaySummaryStore
{
    public async Task<bool> UpsertSummaryAsync(NewEndOfDaySummary summary, CancellationToken cancellationToken)
    {
        try
        {
            return await TryUpsertAsync(summary, cancellationToken);
        }
        catch (DbUpdateException)
        {
            db.ChangeTracker.Clear();
            return await TryUpsertAsync(summary, cancellationToken);
        }
    }

    private async Task<bool> TryUpsertAsync(NewEndOfDaySummary summary, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var existing = await db.EndOfDaySummaries.FirstOrDefaultAsync(
            s => s.InstallationId == summary.InstallationId && s.BusinessDate == summary.BusinessDate,
            cancellationToken);

        if (existing is null)
        {
            db.EndOfDaySummaries.Add(new EndOfDaySummary
            {
                InstallationId = summary.InstallationId,
                LocationId = summary.LocationId,
                BusinessDate = summary.BusinessDate,
                PeriodStartUtc = summary.PeriodStartUtc,
                PeriodEndUtc = summary.PeriodEndUtc,
                OrderCount = summary.OrderCount,
                Subtotal = summary.Subtotal,
                Tax = summary.Tax,
                Tip = summary.Tip,
                Total = summary.Total,
                CreatedAtUtc = now,
                UpdatedAtUtc = now,
            });
        }
        else
        {
            existing.PeriodStartUtc = summary.PeriodStartUtc;
            existing.PeriodEndUtc = summary.PeriodEndUtc;
            existing.OrderCount = summary.OrderCount;
            existing.Subtotal = summary.Subtotal;
            existing.Tax = summary.Tax;
            existing.Tip = summary.Tip;
            existing.Total = summary.Total;
            existing.UpdatedAtUtc = now;
        }

        await db.SaveChangesAsync(cancellationToken);
        return existing is null;
    }
}
