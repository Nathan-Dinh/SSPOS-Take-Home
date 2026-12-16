namespace SSPPOS_Task_D.Domain.Src.Entities;

public enum WebhookStatus { Processing, Processed, Failed }
public enum WebhookEventType
{
    InstallationCreated = 0,
    InstallationRemoved = 1,
}

public sealed class WebhookEvent
{
    public long Id { get; init; }
    public required string EventId { get; init; }
    public required WebhookEventType EventType { get; init; }
    public required int InstallationId { get; init; }
    public required DateTime EventTimestampUtc { get; init; }
    public required string Data { get; init; }
    public required int Sequence { get; init; }
    public required WebhookStatus Status { get; init; }
    public DateTime CreatedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
    public string? Error { get; init; }
}
