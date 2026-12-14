using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.UseCase;
using static SspQuickBooks.Api.Src.Constants.WorkerConstants;

namespace SspQuickBooks.Api.Src.Workers;

internal sealed class WebhookEventsWorker(
    IServiceScopeFactory scopeFactory,
    IWebhookEventSignal signal
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            int processed;
            using (var scope = scopeFactory.CreateScope())
            {
                var processEvents = scope.ServiceProvider
                    .GetRequiredService<IUseCase<ProcessWebhookEventsRequest, int>>();
                processed = await processEvents.ExecuteAsync(
                    new ProcessWebhookEventsRequest(BatchSize),
                    stoppingToken);
            }

            var queueMightHaveMore = processed == BatchSize;
            if (queueMightHaveMore)
                continue;

            await signal.WaitAsync(IdleDelay, stoppingToken);
        }
    }
}
