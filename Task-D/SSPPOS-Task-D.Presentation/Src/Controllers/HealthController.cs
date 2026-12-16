using Microsoft.AspNetCore.Mvc;

namespace SSPPOS_Task_D.Presentation.Src.Controllers;

[ApiController]
[Route("health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok();
}
