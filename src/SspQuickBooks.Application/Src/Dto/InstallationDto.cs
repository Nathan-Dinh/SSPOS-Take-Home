using System.Text.Json.Serialization;

namespace SspQuickBooks.Application.Src.Dto;

internal sealed class InstallationCreatedDto
{
    [JsonRequired]
    [JsonPropertyName("installation_id")]
    public int InstallationId { get; set; }
    [JsonRequired]
    [JsonPropertyName("plugin_id")]
    public int PluginId { get; set; }
    [JsonRequired]
    [JsonPropertyName("organization_id")]
    public int? OrganizationId { get; set; }
    [JsonRequired]
    [JsonPropertyName("location_id")]
    public int? LocationId { get; set; }
    [JsonPropertyName("is_trial")]
    public bool IsTrial { get; set; }
    [JsonPropertyName("trial_ends_at")]
    public DateTimeOffset? TrialEndsAt { get; set; }
}

internal sealed class InstallationRemovedDto
{
    [JsonRequired]
    [JsonPropertyName("installation_id")]
    public int InstallationId { get; set; }
    [JsonPropertyName("plugin_id")]
    public int PluginId { get; set; }
    [JsonPropertyName("organization_id")]
    public int? OrganizationId { get; set; }
    [JsonPropertyName("location_id")]
    public int? LocationId { get; set; }
}
