namespace SspQuickBooks.Application.Src.Interfaces;

public sealed record NewWebhookEvent(
    string EventId,
    string EventType,
    int InstallationId,
    DateTime EventTimestampUtc
);

public interface IWebhookEventStore
{
    Task<bool> TryCreateAsync(NewWebhookEvent newEvent, CancellationToken cancellationToken);
    Task<bool> TryRetryAsync(string eventId, CancellationToken cancellationToken);
    Task<bool> MarkProcessedAsync(string eventId, CancellationToken cancellationToken);
    Task<bool> MarkFailedAsync(string eventId, string error, CancellationToken cancellationToken);
}
