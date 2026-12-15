using SspQuickBooks.Domain.Src.Entities;
using SspQuickBooks.Application.Src.Interfaces.Persistence;

namespace SspQuickBooks.Application.Src.Interfaces.Messaging;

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
