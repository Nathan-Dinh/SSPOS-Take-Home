using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.Observables;

internal sealed class WebhookEventObservable(IEnumerable<IWebhookEventObserver> observers) : IWebhookEventObservable
{
    private readonly ILookup<string, IWebhookEventObserver> observersByType =
        observers.ToLookup(observer => observer.EventType);

    public IReadOnlyCollection<string> EventTypes => [.. observersByType.Select(group => group.Key)];

    public async Task PublishAsync(IReadOnlyList<PendingWebhookEvent> events, CancellationToken cancellationToken)
    {
        foreach (var webhookEvent in events)
            foreach (var observer in observersByType[webhookEvent.EventType])
                await observer.OnEventAsync(webhookEvent, cancellationToken);
    }
}
