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
            var processed = 0;
            try
            {
                using var scope = scopeFactory.CreateScope();
                var processEvents = scope.ServiceProvider
                    .GetRequiredService<IUseCase<ProcessWebhookEventsRequest, int>>();
                processed = await processEvents.ExecuteAsync(
                    new ProcessWebhookEventsRequest(BatchSize),
                    stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                return;
            }
            catch (Exception)
            {
            }

            var queueMightHaveMore = processed == BatchSize;
            if (queueMightHaveMore)
                continue;

            try
            {
                await signal.WaitAsync(IdleDelay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
    }
}
