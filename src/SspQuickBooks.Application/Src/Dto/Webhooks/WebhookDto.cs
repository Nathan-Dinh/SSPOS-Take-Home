using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using SspQuickBooks.Domain.Src.Entities;
using SspQuickBooks.Application.Src.Constants;

namespace SspQuickBooks.Application.Src.Dto.Webhooks;

internal sealed class WebhookDto
{
    [Required]
    [JsonPropertyName("event_id")]
    public string EventId { get; set; } = string.Empty;
    [Required]
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;
    [JsonIgnore]
    public WebhookEventType? EventType => WebhookEventNames.MapEventToType.GetValueOrDefault(Event);
    [Required]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset TimeStamp { get; set; }
    [Required]
    [JsonPropertyName("installation_id")]
    public int InstallationId { get; set; } = default;
    [Required]
    [JsonPropertyName("data")]
    public JsonElement Data { get; set; }

    internal static bool TryParse(
        JsonElement payload,
        [NotNullWhen(true)] out WebhookDto? webhookDto
    )
    {
        webhookDto = null;
        if (payload.ValueKind != JsonValueKind.Object)
            return false;
        try
        {
            webhookDto = payload.Deserialize<WebhookDto>();
        }
        catch (JsonException)
        {
            return false;
        }

        if (webhookDto is not { Data.ValueKind: JsonValueKind.Object })
        {
            webhookDto = null;
            return false;
        }

        return true;
    }
}