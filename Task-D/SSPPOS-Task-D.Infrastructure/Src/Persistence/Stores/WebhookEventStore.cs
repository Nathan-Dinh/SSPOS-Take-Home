using Microsoft.EntityFrameworkCore;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;
using SSPPOS_Task_D.Domain.Src.Entities;

namespace SSPPOS_Task_D.Infrastructure.Src.Persistence.Stores;

internal sealed class WebhookEventStore(AppDbContext db) : IWebhookEventStore
{
    public async Task<IReadOnlyList<PendingWebhookEvent>> GetPendingAsync(
        IReadOnlyCollection<WebhookEventType> eventTypes,
        int limit,
        CancellationToken cancellationToken
    ) => await db.WebhookDeliveries
        .AsNoTracking()
        .Where(e => eventTypes.Contains(e.EventType) && e.Status == WebhookStatus.Processing)
        .Where(e => !db.WebhookDeliveries.Any(n => n.EventId == e.EventId && n.Sequence > e.Sequence))
        .OrderBy(e => e.EventTimestampUtc)
        .Take(limit)
        .Select(e => new PendingWebhookEvent(e.EventId, e.EventType, e.Data))
        .ToListAsync(cancellationToken);

    public Task<bool> TryCreateAsync(
        NewWebhookEvent newEvent,
        CancellationToken cancellationToken
    ) => TryAppendAsync(newEvent.EventId, newEvent, from: null, WebhookStatus.Processing, null, cancellationToken);

    public Task<bool> TryRetryAsync(
        string eventId,
        CancellationToken cancellationToken
    ) => TryAppendAsync(eventId, null, WebhookStatus.Failed, WebhookStatus.Processing, null, cancellationToken);

    public Task<bool> MarkProcessedAsync(
        string eventId,
        CancellationToken cancellationToken
    ) => TryAppendAsync(eventId, null, WebhookStatus.Processing, WebhookStatus.Processed, null, cancellationToken);

    public Task<bool> MarkFailedAsync(
        string eventId,
        string error,
        CancellationToken cancellationToken
    ) => TryAppendAsync(eventId, null, WebhookStatus.Processing, WebhookStatus.Failed, error, cancellationToken);

    private async Task<bool> TryAppendAsync(
        string eventId,
        NewWebhookEvent? newEvent,
        WebhookStatus? from,
        WebhookStatus to,
        string? error,
        CancellationToken cancellationToken
    )
    {
        var latest = await db.WebhookDeliveries
            .AsNoTracking()
            .Where(e => e.EventId == eventId)
            .OrderByDescending(e => e.Sequence)
            .FirstOrDefaultAsync(cancellationToken);

        if (latest?.Status != from)
            return false;

        var sequence = (latest?.Sequence ?? 0) + 1;
        var now = DateTime.UtcNow;
        var entry = db.WebhookDeliveries.Add(new WebhookEvent
        {
            EventId = eventId,
            EventType = latest?.EventType ?? newEvent!.EventType,
            InstallationId = latest?.InstallationId ?? newEvent!.InstallationId,
            EventTimestampUtc = latest?.EventTimestampUtc ?? newEvent!.EventTimestampUtc,
            Data = latest?.Data ?? newEvent!.Data,
            Sequence = sequence,
            Status = to,
            CreatedAtUtc = now,
            CompletedAtUtc = to == WebhookStatus.Processed ? now : null,
            Error = error,
        });

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException)
        {
            entry.State = EntityState.Detached;

            if (await db.WebhookDeliveries.AnyAsync(
                    e => e.EventId == eventId && e.Sequence == sequence, cancellationToken))
                return false;
            throw;
        }
    }
}
