namespace SspQuickBooks.Domain.Src.Entities;

public enum WebhookStatus { Processing, Processed, Failed }
public sealed class WebhookEvent
{
    public long Id { get; init; }
    public required string EventId { get; init; }
    public required string EventType { get; init; }
    public required int InstallationId { get; init; }
    public required DateTime EventTimestampUtc { get; init; }
    public long? OrderId { get; init; }
    public required int Sequence { get; init; }
    public required WebhookStatus Status { get; init; }
    public string? StatusReason { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
    public string? Error { get; init; }
}
