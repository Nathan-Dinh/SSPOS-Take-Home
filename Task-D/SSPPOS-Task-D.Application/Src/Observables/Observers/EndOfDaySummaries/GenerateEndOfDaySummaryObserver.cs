using Microsoft.Extensions.DependencyInjection;
using SSPPOS_Task_D.Application.Src.Constants;
using SSPPOS_Task_D.Application.Src.Dto.Events;
using SSPPOS_Task_D.Application.Src.Interfaces.External;
using SSPPOS_Task_D.Application.Src.Interfaces.Persistence;
using SSPPOS_Task_D.Application.Src.Observables.Observers;
using SSPPOS_Task_D.Domain.Src.BusinessDays;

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
        var location = await services.GetRequiredService<ILocationStore>().GetAsync(data.LocationId, cancellationToken)
            ?? throw new InvalidOperationException($"Location {data.LocationId} not found.");

        var timeZone = BusinessDay.ResolveTimeZone(location.TimeZone);
        var (periodStartUtc, periodEndUtc) = BusinessDay.Window(data.BusinessDate, timeZone, location.DayEndCutoffLocal);

        var periodStart = new DateTimeOffset(periodStartUtc, TimeSpan.Zero);
        var periodEnd = new DateTimeOffset(periodEndUtc, TimeSpan.Zero);

        var paidOrders = await services.GetRequiredService<ISsposClient>()
            .GetPaidOrdersAsync(data.LocationId, data.BusinessDate, cancellationToken);
        var orders = paidOrders.Where(order => order.CreatedAt < periodEnd).ToList();

        await services.GetRequiredService<IEndOfDaySummaryStore>().UpsertSummaryAsync(
            new NewEndOfDaySummary(
                data.InstallationId,
                data.LocationId,
                data.BusinessDate,
                periodStartUtc,
                periodEndUtc,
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
