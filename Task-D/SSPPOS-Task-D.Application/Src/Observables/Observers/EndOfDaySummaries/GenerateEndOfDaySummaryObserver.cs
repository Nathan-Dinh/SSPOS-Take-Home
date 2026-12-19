using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Application.Src.Constants;
using SSPPOS_Task_D.Application.Src.Dto.Events;
using SSPPOS_Task_D.Application.Src.Interfaces.External;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;
using SSPPOS_Task_D.Application.Src.Observables.Observers;

namespace SSPPOS_Task_D.Application.Src.Observables.Observers.EndOfDaySummaries;

internal sealed class GenerateEndOfDaySummaryObserver(IServiceScopeFactory scopeFactory)
    : InternalEventObserverBase<GenerateEndOfDaySummaryDto>(scopeFactory)
{
    public override string EventType => InternalEventNames.GenerateEndOfDaySummary;
    protected override async Task HandleAsync(
        GenerateEndOfDaySummaryDto data,
        IServiceProvider services,
        CancellationToken cancellationToken)
    {
        var orders = await services.GetRequiredService<ISsposClient>()
            .GetPaidOrdersAsync(data.LocationId, data.BusinessDate, cancellationToken);

        await services.GetRequiredService<IEndOfDaySummaryStore>().UpsertSummaryAsync(
            new NewEndOfDaySummary(
                data.InstallationId,
                data.LocationId,
                data.BusinessDate,
                OrderCount: orders.Count,
                Subtotal: orders.Sum(order => order.Subtotal),
                Tax: orders.Sum(order => order.Tax),
                Tip: orders.Sum(order => order.Tip),
                Total: orders.Sum(order => order.TotalAmount)
            ),
            cancellationToken
        );
    }
}
