using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Interfaces;

public interface IWebhookEventObserver
{
    WebhookEventType EventType { get; }
    Task OnEventAsync(PendingWebhookEvent webhookEvent, CancellationToken cancellationToken);
}

public interface IWebhookEventObservable
{
    IReadOnlyCollection<WebhookEventType> EventTypes { get; }
    Task PublishAsync(IReadOnlyList<PendingWebhookEvent> events, CancellationToken cancellationToken);
}
