namespace SSPPOS_Task_D.Application.Src.Interfaces.Persistence;

public sealed record NewEndOfDaySummary(
    int InstallationId,
    int LocationId,
    DateOnly BusinessDate,
    int OrderCount,
    decimal Subtotal,
    decimal Tax,
    decimal Tip,
    decimal Total
);

public interface IEndOfDaySummaryStore
{
    Task<bool> UpsertSummaryAsync(NewEndOfDaySummary summary, CancellationToken cancellationToken);
}
