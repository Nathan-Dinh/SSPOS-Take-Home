using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.UseCase;
using SspQuickBooks.Presentation.Src.Annotation;

namespace SspQuickBooks.Presentation.Src.Controllers;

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
