using System.Text.Json;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.UseCase;

public sealed record HandleWebhookRequest(JsonElement Payload);
internal sealed class HandleWebHookEventsUseCase(
    IWebhookEventStore eventStore,
    IWebhookEventSignal signal
) : IUseCase<HandleWebhookRequest>
{
    public async Task ExecuteAsync(HandleWebhookRequest request, CancellationToken cancellationToken)
    {
        if (!WebHookDto.TryParse(request.Payload, out var webhook)
            || webhook.EventType is not { } eventType
            || webhook.Data.ValueKind != JsonValueKind.Object)
            return;

        var created = await eventStore.TryCreateAsync(
            new NewWebhookEvent(
                webhook.EventId,
                eventType,
                webhook.InstallationId,
                webhook.TimeStamp.UtcDateTime,
                webhook.Data.GetRawText()
            ),
            cancellationToken
        );

        if (created) signal.Notify();
    }
}
