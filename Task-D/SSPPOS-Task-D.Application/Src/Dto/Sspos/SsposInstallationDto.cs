using System.Text.Json.Serialization;

namespace SSPPOS_Task_D.Application.Src.Dto.Sspos;

public sealed class SsposInstallationDto
{
    [JsonPropertyName("installation_id")]
    public int InstallationId { get; set; }
    [JsonPropertyName("plugin_id")]
    public int PluginId { get; set; }
    [JsonPropertyName("organization_id")]
    public int? OrganizationId { get; set; }
    [JsonPropertyName("location_id")]
    public int? LocationId { get; set; }
    [JsonPropertyName("status")]
    public string? Status { get; set; }
    [JsonPropertyName("installed_at")]
    public DateTimeOffset? InstalledAt { get; set; }
}
