using System.Text.Json.Serialization;

namespace SSPPOS_Task_D.Application.Src.Dto.Webhooks;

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
