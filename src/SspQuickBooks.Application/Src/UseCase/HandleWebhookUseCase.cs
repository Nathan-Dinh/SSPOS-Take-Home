using System.Text.Json;
using System.Threading.Channels;
using SspQuickBooks.Application.Src.Dto.Webhooks;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.Interfaces.Messaging;
using SspQuickBooks.Application.Src.Interfaces.Persistence;

namespace SspQuickBooks.Application.Src.UseCase;

public sealed record HandleWebhookRequest(JsonElement Payload);
internal sealed class HandleWebhookUseCase(
    IWebhookEventStore eventStore,
    IWebhookEventSignal signal
) : IUseCase<HandleWebhookRequest>
{
    public async Task ExecuteAsync(HandleWebhookRequest request, CancellationToken cancellationToken)
    {
        if (!WebhookDto.TryParse(request.Payload, out var webhook)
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

internal sealed class WebhookEventSignal : IWebhookEventSignal
{
    private readonly Channel<bool> channel = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1)
        {
            FullMode = BoundedChannelFullMode.DropWrite,
            SingleReader = true,
        });

    public void Notify() => channel.Writer.TryWrite(true);

    public async Task WaitAsync(TimeSpan timeout, CancellationToken cancellationToken)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(timeout);
        try
        {
            await channel.Reader.WaitToReadAsync(timeoutCts.Token);
            channel.Reader.TryRead(out _);
        }
        catch (OperationCanceledException)
        {
        }
    }
}
