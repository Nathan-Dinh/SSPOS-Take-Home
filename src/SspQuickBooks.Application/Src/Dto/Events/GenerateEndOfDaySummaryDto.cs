namespace SspQuickBooks.Application.Src.Dto.Events;

public sealed record GenerateEndOfDaySummaryDto(
    int InstallationId,
    int LocationId,
    DateOnly BusinessDate
);
