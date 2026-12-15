using System.Text.Json.Serialization;

namespace SspQuickBooks.Application.Src.Dto.Sspos;

public sealed class LocationDto
{
    [JsonRequired]
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonRequired]
    [JsonPropertyName("organization_id")]
    public int OrganizationId { get; set; }
    [JsonRequired]
    [JsonPropertyName("timezone")]
    public string TimeZone { get; set; } = string.Empty;
    [JsonRequired]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; }
}
