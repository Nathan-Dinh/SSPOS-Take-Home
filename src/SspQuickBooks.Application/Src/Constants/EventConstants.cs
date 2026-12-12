namespace SspQuickBooks.Application.Src.Constants;

internal enum EventType
{
    PaymentSucceeded,
    PaymentFailed,
    PaymentRefunded
}

public enum EnqueueResult
{
    Accepted,
    Duplicate,
    InvalidPayload,
}

internal static class EventConstants
{
    // Nullable values so GetValueOrDefault returns null for unknown events, not PaymentSucceeded (0).
    internal static readonly Dictionary<string, EventType?> MapEventToType = new()
    {
        ["payment.succeeded"] = EventType.PaymentSucceeded,
        ["payment.failed"] = EventType.PaymentFailed,
        ["payment.refunded"] = EventType.PaymentRefunded,
    };
}