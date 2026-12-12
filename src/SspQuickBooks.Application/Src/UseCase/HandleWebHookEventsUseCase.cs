using System.Text.Json;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;

namespace SspQuickBooks.Application.Src.UseCase;

public sealed record HandleWebhookRequest(JsonElement Payload);
internal sealed class HandleWebHookEventsUseCase(
    IWebhookEventStore eventStore
) : IUseCase<HandleWebhookRequest, EnqueueResult>
{
    public async Task<EnqueueResult> ExecuteAsync(HandleWebhookRequest request, CancellationToken cancellationToken)
    {
        EnqueueResult res = WebHookDto.TryParse(request.Payload, out var webhook)
        ? (await eventStore.TryCreateAsync(
                    new NewWebhookEvent(
                        webhook.EventId,
                        webhook.Event,
                        webhook.InstallationId,
                        webhook.TimeStamp.UtcDateTime
                    ),
                    cancellationToken
                )
            ? EnqueueResult.Accepted
            : EnqueueResult.Duplicate)
        : EnqueueResult.InvalidPayload;

        return res;
    }
}
