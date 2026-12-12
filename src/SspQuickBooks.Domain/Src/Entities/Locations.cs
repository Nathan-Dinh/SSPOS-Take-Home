namespace SspQuickBooks.Domain.Src.Entities;

public sealed class Location
{
    public required int LocationId { get; init; }
    public required int OrganizationId { get; set; }
    public string? TimeZone { get; set; }
    public TimeOnly DayEndCutoff { get; set; } = TimeOnly.MinValue;
    public DateTime CreatedAtUtc { get; set; }
    // SSP's updated_at for the location.
    public DateTime UpdatedAtUtc { get; set; }
}
