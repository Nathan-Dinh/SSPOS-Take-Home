using Microsoft.AspNetCore.Mvc;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Dto;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.UseCase;

namespace SspQuickBooks.Presentation.Src.Controllers;

public sealed record TriggerEndOfDaySummaryRequest(int InstallationId, int LocationId, DateOnly BusinessDate);

[ApiController]
[Route("testing")]
public sealed class TestingController(IUseCase<PublishInternalEventsRequest> publishEvents) : ControllerBase
{
    [HttpPost("end-of-day-summaries")]
    public async Task<IActionResult> TriggerSummary(
        [FromBody] TriggerEndOfDaySummaryRequest request,
        CancellationToken cancellationToken)
    {
        var generateSummary = new GenerateEndOfDaySummaryDto(request.InstallationId, request.LocationId, request.BusinessDate);
        await publishEvents.ExecuteAsync(
            new PublishInternalEventsRequest([new InternalEvent(EventConstants.GenerateEndOfDaySummary, generateSummary)]),
            cancellationToken);
        return Ok(generateSummary);
    }
}
