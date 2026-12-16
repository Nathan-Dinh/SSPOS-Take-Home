using SSPPOS_Task_D.Domain.Src.Entities;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

namespace SSPPOS_Task_D.Application.Src.Interfaces.Messaging;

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
