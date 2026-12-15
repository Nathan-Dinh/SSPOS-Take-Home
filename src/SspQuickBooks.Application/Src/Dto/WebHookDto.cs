using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Domain.Src.Entities;

namespace SspQuickBooks.Application.Src.Dto;

internal sealed class WebHookDto
{
    [Required]
    [JsonPropertyName("event_id")]
    public string EventId { get; set; } = string.Empty;
    [Required]
    [JsonPropertyName("event")]
    public string Event { get; set; } = string.Empty;
    [JsonIgnore]
    public WebhookEventType? EventType =>
        EventConstants.MapEventToType.TryGetValue(Event, out var type) ? type : null;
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
        [NotNullWhen(true)] out WebHookDto? webHookDto
    )
    {
        webHookDto = null;
        if (payload.ValueKind != JsonValueKind.Object)
            return false;
        try
        {
            webHookDto = payload.Deserialize<WebHookDto>();
        }
        catch (JsonException)
        {
            return false;
        }

        return webHookDto is not null;
    }
}