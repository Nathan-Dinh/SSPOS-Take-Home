namespace SspQuickBooks.Domain.Src.Entities;

public enum InstallationStatus { Active, Removed }

public sealed class Installation
{
    public required int InstallationId { get; init; }
    public required int PluginId { get; set; }
    public required int OrganizationId { get; set; }
    public required int LocationId { get; set; }
    public required bool IsTrial { get; set; }
    public DateTime? TrialEndsAtUtc { get; set; }
    public required InstallationStatus Status { get; set; }
    public DateTime InstalledAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
