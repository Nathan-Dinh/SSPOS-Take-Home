using Microsoft.AspNetCore.Mvc;

namespace SspQuickBooks.Presentation.Src.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok();
}
