using System.Text.Json.Serialization;
using SspQuickBooks.Application.Src.Converters;

namespace SspQuickBooks.Application.Src.Dto.Sspos;

public sealed class OrderDto
{
    [JsonRequired]
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonRequired]
    [JsonPropertyName("unique_orderid")]
    public string UniqueOrderId { get; set; } = string.Empty;
    [JsonRequired]
    [JsonPropertyName("order_status")]
    public string OrderStatus { get; set; } = string.Empty;
    [JsonPropertyName("order_type")]
    public string? OrderType { get; set; }
    [JsonPropertyName("table_number")]
    public string? TableNumber { get; set; }

    [JsonRequired]
    [JsonPropertyName("subtotal")]
    [JsonConverter(typeof(NullAsZeroDecimalConverter))]
    public decimal Subtotal { get; set; }
    [JsonRequired]
    [JsonPropertyName("tax")]
    [JsonConverter(typeof(NullAsZeroDecimalConverter))]
    public decimal Tax { get; set; }
    [JsonPropertyName("tip")]
    [JsonConverter(typeof(NullAsZeroDecimalConverter))]
    public decimal Tip { get; set; }
    [JsonRequired]
    [JsonPropertyName("total_amount")]
    [JsonConverter(typeof(NullAsZeroDecimalConverter))]
    public decimal TotalAmount { get; set; }

    [JsonPropertyName("customer_id")]
    public int? CustomerId { get; set; }
    [JsonRequired]
    [JsonPropertyName("location_id")]
    public int LocationId { get; set; }
    [JsonRequired]
    [JsonPropertyName("created_at")]
    public DateTimeOffset CreatedAt { get; set; }
    [JsonRequired]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; }
}
