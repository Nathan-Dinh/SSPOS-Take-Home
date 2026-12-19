using SSPPOS_Task_D.Application.Src.Interfaces;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;
using SSPPOS_Task_D.Application.Src.Setup.Extensions;
using SSPPOS_Task_D.Application.Src.UseCase;

namespace SSPPOS_Task_D.Api.Src.Workers;

internal sealed class WebhookEventsWorker(
    IServiceScopeFactory scopeFactory,
    IWebhookEventSignal signal
) : BackgroundService
{
    private const int BatchSize = 50;
    private static readonly TimeSpan IdleDelay = TimeSpan.FromSeconds(5);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var processed = await scopeFactory.ExecuteInScopeAsync(services =>
                services.GetRequiredService<IUseCase<ProcessWebhookEventsRequest, int>>()
                    .ExecuteAsync(new ProcessWebhookEventsRequest(BatchSize), stoppingToken));

            var queueMightHaveMore = processed == BatchSize;
            if (queueMightHaveMore) continue;

            await signal.WaitAsync(IdleDelay, stoppingToken);
        }
    }
}
