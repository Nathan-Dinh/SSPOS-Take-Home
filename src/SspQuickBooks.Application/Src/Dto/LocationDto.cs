using System.Text.Json.Serialization;

namespace SspQuickBooks.Application.Src.Dto;

public sealed class LocationDto
{
    [JsonRequired]
    [JsonPropertyName("id")]
    public int Id { get; set; }
    [JsonRequired]
    [JsonPropertyName("organization_id")]
    public int OrganizationId { get; set; }
    [JsonPropertyName("timezone")]
    public string? TimeZone { get; set; }
    [JsonRequired]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset UpdatedAt { get; set; }
}
