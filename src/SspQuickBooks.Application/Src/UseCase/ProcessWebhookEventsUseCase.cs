using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.Interfaces.Messaging;
using SspQuickBooks.Application.Src.Interfaces.Persistence;
namespace SspQuickBooks.Application.Src.UseCase;

public sealed record ProcessWebhookEventsRequest(int BatchSize);
internal sealed class ProcessWebhookEventsUseCase(
    IWebhookEventStore eventStore,
    IWebhookEventObservable observable
) : IUseCase<ProcessWebhookEventsRequest, int>
{
    public async Task<int> ExecuteAsync(ProcessWebhookEventsRequest request, CancellationToken cancellationToken)
    {
        var pendingEvents = await eventStore.GetPendingAsync(observable.EventTypes, request.BatchSize, cancellationToken);
        await observable.PublishAsync(pendingEvents, cancellationToken);
        return pendingEvents.Count;
    }
}
