using SSPPOS_Task_D.Domain.Src.Entities;

namespace SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

public sealed record NewWebhookEvent(
    string EventId,
    WebhookEventType EventType,
    int InstallationId,
    DateTime EventTimestampUtc,
    string Data
);

public sealed record PendingWebhookEvent(
    string EventId,
    WebhookEventType EventType,
    string Data
);

public interface IWebhookEventStore
{
    Task<IReadOnlyList<PendingWebhookEvent>> GetPendingAsync(
        IReadOnlyCollection<WebhookEventType> eventTypes,
        int limit,
        CancellationToken cancellationToken);
    Task<bool> TryCreateAsync(NewWebhookEvent newEvent, CancellationToken cancellationToken);
    Task<bool> TryRetryAsync(string eventId, CancellationToken cancellationToken);
    Task<bool> MarkProcessedAsync(string eventId, CancellationToken cancellationToken);
    Task<bool> MarkFailedAsync(string eventId, string error, CancellationToken cancellationToken);
}
