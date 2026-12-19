using Microsoft.AspNetCore.Mvc;
using SSPPOS_Task_D.Application.Src.Constants;
using SSPPOS_Task_D.Application.Src.Dto.Events;
using SSPPOS_Task_D.Application.Src.Interfaces;
using SSPPOS_Task_D.Application.Src.Interfaces.Messaging;
using SSPPOS_Task_D.Application.Src.UseCase;

namespace SSPPOS_Task_D.Presentation.Src.Controllers;

public sealed record TriggerEndOfDaySummaryRequest(int InstallationId, int LocationId, DateOnly BusinessDate);
[ApiController]
[Route("testing")]
public sealed class TestingController(IUseCase<PublishInternalEventsRequest> publishEvents) : ControllerBase
{
    [HttpPost("end-of-day-summaries")]
    public async Task<IActionResult> TriggerSummary([FromBody] TriggerEndOfDaySummaryRequest request, CancellationToken cancellationToken)
    {
        GenerateEndOfDaySummaryDto generateSummary = new(request.InstallationId, request.LocationId, request.BusinessDate);
        InternalEvent summaryEvent = new(InternalEventNames.GenerateEndOfDaySummary, generateSummary);
        PublishInternalEventsRequest eventList = new([summaryEvent]);
        await publishEvents.ExecuteAsync(eventList, cancellationToken);
        return Ok(generateSummary);
    }
}
