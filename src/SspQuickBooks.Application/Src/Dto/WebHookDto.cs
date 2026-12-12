using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using SspQuickBooks.Application.Src.Constants;

namespace SspQuickBooks.Application.Src.Dto;

internal sealed class WebHookDto
{
    [Required]
    [JsonPropertyName("event_id")]
    public string EventId { get; set; } = String.Empty;
    [Required]
    [JsonPropertyName("event")]
    public string Event { get; set; } = String.Empty;
    [JsonIgnore]
    public EventType? EventType => EventConstants.MapEventToType.GetValueOrDefault(Event);
    [Required]
    [JsonPropertyName("timestamp")]
    public DateTimeOffset TimeStamp { get; set; }
    [Required]
    [JsonPropertyName("installation_id")]
    public int InstallationId { get; set; } = default;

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

internal sealed class WebhookDataDto<TData>
{
    [JsonPropertyName("data")]
    public TData Data { get; set; } = default!;

    internal static bool TryParse(
        JsonElement payload,
        [NotNullWhen(true)] out WebhookDataDto<TData>? webhookDataDto
    )
    {
        webhookDataDto = null;
        if (payload.ValueKind != JsonValueKind.Object)
            return false;
        try
        {
            webhookDataDto = payload.Deserialize<WebhookDataDto<TData>>();
        }
        catch (JsonException)
        {
            return false;
        }

        return webhookDataDto is not null && webhookDataDto.Data is not null;
    }
}