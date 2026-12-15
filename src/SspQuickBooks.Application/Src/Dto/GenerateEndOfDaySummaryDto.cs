namespace SspQuickBooks.Application.Src.Dto;

public sealed record GenerateEndOfDaySummaryDto(
    int InstallationId,
    int LocationId,
    DateOnly BusinessDate
);
