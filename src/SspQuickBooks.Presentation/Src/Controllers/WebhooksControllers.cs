using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SspQuickBooks.Application.Src.Constants;
using SspQuickBooks.Application.Src.Interfaces;
using SspQuickBooks.Application.Src.UseCase;
using SspQuickBooks.Presentation.Src.Annotation;

namespace SspQuickBooks.Presentation.Src.Controllers;

[ApiController]
[Route("webhooks")]
public sealed class WebhooksController(IUseCase<HandleWebhookRequest, EnqueueResult> handleWebhook)
    : ControllerBase
{
    [XSspSignature]
    [HttpPost("ssp")]
    public async Task<IActionResult> SSP([FromBody] JsonElement payload, CancellationToken cancellationToken)
    {
        var result = await handleWebhook.ExecuteAsync(new HandleWebhookRequest(payload), cancellationToken);

        return result switch
        {
            EnqueueResult.Accepted => Accepted(),
            EnqueueResult.Duplicate => Ok(),
            EnqueueResult.InvalidPayload => Ok(),
            _ => StatusCode(StatusCodes.Status500InternalServerError),
        };
    }
}
