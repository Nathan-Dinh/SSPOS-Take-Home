using SSPPOS_Task_D.Domain.Src.Entities;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

namespace SSPPOS_Task_D.Application.Src.Observables;

internal sealed class WebhookEventObservable(IEnumerable<IWebhookEventObserver> observers) : IWebhookEventObservable
{
    private readonly ILookup<WebhookEventType, IWebhookEventObserver> observersByType =
        observers.ToLookup(observer => observer.EventType);
    public IReadOnlyCollection<WebhookEventType> EventTypes
        => [.. observersByType.Select(group => group.Key)];

    public async Task PublishAsync(IReadOnlyList<PendingWebhookEvent> events, CancellationToken cancellationToken)
    {
        foreach (var webhookEvent in events)
            // routes each WebHookEvent to the proper observable
            foreach (var observer in observersByType[webhookEvent.EventType])
                await observer.OnEventAsync(webhookEvent, cancellationToken);
    }
}
