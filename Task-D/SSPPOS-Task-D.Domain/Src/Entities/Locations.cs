namespace SSPPOS_Task_D.Domain.Src.Entities;

public sealed class Location
{
    public required int LocationId { get; init; }
    public required int OrganizationId { get; set; }
    public required string TimeZone { get; set; }
    public TimeOnly DayEndCutoffLocal { get; set; } = TimeOnly.MinValue;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
