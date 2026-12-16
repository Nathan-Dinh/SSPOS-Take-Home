using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SSPPOS_Task_D.Application.Src.Interfaces;
using SSPPOS_Task_D.Application.Src.UseCase;
using SSPPOS_Task_D.Presentation.Src.Filters;

namespace SSPPOS_Task_D.Presentation.Src.Controllers;

[ApiController]
[Route("webhooks")]
public sealed class WebhooksController(IUseCase<HandleWebhookRequest> handleWebhook)
    : ControllerBase
{
    [XSspSignature]
    [HttpPost("ssp")]
    public async Task<IActionResult> SSP([FromBody] JsonElement payload, CancellationToken cancellationToken)
    {
        await handleWebhook.ExecuteAsync(new HandleWebhookRequest(payload), cancellationToken);
        return Ok();
    }
}
