namespace SSPPOS_Task_D.Domain.Src.Entities;

public sealed class EndOfDaySummary
{
    public int Id { get; init; }
    public required int InstallationId { get; init; }
    public required int LocationId { get; init; }
    public required DateOnly BusinessDate { get; init; }
    public required DateTime PeriodStartUtc { get; set; }
    public required DateTime PeriodEndUtc { get; set; }
    public required int OrderCount { get; set; }
    public required decimal Subtotal { get; set; }
    public required decimal Tax { get; set; }
    public required decimal Tip { get; set; }
    public required decimal Total { get; set; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime UpdatedAtUtc { get; set; }
}
