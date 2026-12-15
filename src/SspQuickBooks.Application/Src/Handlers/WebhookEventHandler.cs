using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using SspQuickBooks.Application.Src.Extensions;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Handlers;

internal abstract class WebhookEventHandler<TData>(IServiceScopeFactory scopeFactory) : IWebhookEventObserver
    where TData : class
{
    public abstract WebhookEventType EventType { get; }

    protected abstract Task HandleAsync(TData data, IServiceProvider services, CancellationToken cancellationToken);

    public async Task OnEventAsync(PendingWebhookEvent webhookEvent, CancellationToken cancellationToken)
    {
        try
        {
            var data = JsonSerializer.Deserialize<TData>(webhookEvent.Data)
                ?? throw new JsonException($"{EventType} data is empty.");

            using var scope = scopeFactory.CreateScope();
            await HandleAsync(data, scope.ServiceProvider, cancellationToken);
            await scope.GetWebhookEventStore().MarkProcessedAsync(webhookEvent.EventId, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            using var scope = scopeFactory.CreateScope();
            await scope.GetWebhookEventStore().MarkFailedAsync(webhookEvent.EventId, ex.Message, cancellationToken);
        }
    }
}
