using System.Text.Json.Serialization;

namespace SspQuickBooks.Application.Src.Dto;

internal abstract class PaymentEventDto
{
    [JsonPropertyName("order_id")]
    public long OrderId { get; set; }
    [JsonPropertyName("amount")]
    public decimal Amount { get; set; }
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "";
    [JsonPropertyName("payment_method")]
    public string PaymentMethod { get; set; } = "";
    [JsonPropertyName("stripe_payment_intent_id")]
    public string? StripePaymentIntentId { get; set; }
}

internal sealed class PaymentSucceededDto : PaymentEventDto
{
    [JsonPropertyName("transaction_id")]
    public long TransactionId { get; set; }
    [JsonPropertyName("payment_id")]
    public long PaymentId { get; set; }
    // Full shape only
    [JsonPropertyName("tip_amount")]
    public decimal? TipAmount { get; set; }
    [JsonPropertyName("tax_amount")]
    public decimal? TaxAmount { get; set; }
    [JsonPropertyName("discount_amount")]
    public decimal? DiscountAmount { get; set; }
    [JsonPropertyName("transaction_type")]
    public string? TransactionType { get; set; }
    [JsonPropertyName("processed_at")]
    public DateTimeOffset? ProcessedAt { get; set; }
    // Short shape only
    [JsonPropertyName("provider")]
    public string? Provider { get; set; }
    [JsonPropertyName("provider_transaction_id")]
    public string? ProviderTransactionId { get; set; }
    [JsonPropertyName("remaining_balance")]
    public decimal? RemainingBalance { get; set; }
}

internal sealed class PaymentFailedDto : PaymentEventDto
{
    // Null for a failed attempt; set when an existing ledger row is marked failed.
    [JsonPropertyName("transaction_id")]
    public long? TransactionId { get; set; }
    [JsonPropertyName("error")]
    public string Error { get; set; } = "";
    [JsonPropertyName("failed_at")]
    public DateTimeOffset FailedAt { get; set; }

    // Failed-attempt shape only
    [JsonPropertyName("unique_orderid")]
    public string? UniqueOrderId { get; set; }
    [JsonPropertyName("error_code")]
    public string? ErrorCode { get; set; }
}

internal sealed class PaymentRefundedDto : PaymentEventDto
{
    [JsonPropertyName("transaction_id")]
    public long TransactionId { get; set; }
    [JsonPropertyName("parent_transaction_id")]
    public long ParentTransactionId { get; set; }
    [JsonPropertyName("transaction_type")]
    public string TransactionType { get; set; } = "";
    [JsonPropertyName("refunded_at")]
    public DateTimeOffset RefundedAt { get; set; }
    [JsonPropertyName("refund_id")]
    public string? RefundId { get; set; }
    [JsonPropertyName("tip_amount")]
    public decimal? TipAmount { get; set; }
    [JsonPropertyName("refund_reason")]
    public string? RefundReason { get; set; }
    [JsonPropertyName("refund_reason_code")]
    public string? RefundReasonCode { get; set; }
}
