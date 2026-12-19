using System.Text.Json;
using System.Threading.Channels;
using SSPPOS_Task_D.Application.Src.Dto.Webhooks;
using SSPPOS_Task_D.Application.Src.Interfaces;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

namespace SSPPOS_Task_D.Application.Src.UseCase;

public sealed record HandleWebhookRequest(JsonElement Payload);
internal sealed class HandleWebhookUseCase(
    IWebhookEventStore eventStore,
    IWebhookEventSignal signal
) : IUseCase<HandleWebhookRequest>
{
    public async Task ExecuteAsync(HandleWebhookRequest request, CancellationToken cancellationToken)
    {
        if (!WebhookDto.TryParse(request.Payload, out var webhook)
            || webhook.EventType is not { } eventType)
            return;

        NewWebhookEvent newEvent = new(
                webhook.EventId,
                eventType,
                webhook.InstallationId,
                webhook.TimeStamp.UtcDateTime,
                webhook.Data.GetRawText()
            );

        if (await eventStore.TryCreateAsync(newEvent, cancellationToken))
            signal.Notify();
    }
}

internal sealed class WebhookEventSignal : IWebhookEventSignal
{
    // A thread-safe queue of bool values
    private readonly Channel<bool> channel = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) // The queue holds at most 1 item
        {
            FullMode = BoundedChannelFullMode.DropWrite, // extra writes are silently ignored
            SingleReader = true, // Only one consumer reads from the channel
        });

    public void Notify() => channel.Writer.TryWrite(true); // Writes to true into the channel

    public async Task WaitAsync(TimeSpan timeout, CancellationToken cancellationToken)
    {
        // Likes the timer to the cancellationToken to prevent ophaned process
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(timeout); // Sets the timout 
        try
        {
            // Adds this process to the cancellation chain. So if the timer runs out. This process is also cancelled
            await channel.Reader.WaitToReadAsync(timeoutCts.Token);
            channel.Reader.TryRead(out _); // Basic read 
        }
        catch (OperationCanceledException)
        {
        }
    }
}
