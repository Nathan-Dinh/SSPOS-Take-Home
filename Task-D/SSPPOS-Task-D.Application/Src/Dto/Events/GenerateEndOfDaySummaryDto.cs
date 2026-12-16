namespace SSPPOS_Task_D.Application.Src.Dto.Events;

public sealed record GenerateEndOfDaySummaryDto(
    int InstallationId,
    int LocationId,
    DateOnly BusinessDate
);
