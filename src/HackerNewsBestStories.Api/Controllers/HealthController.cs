using Microsoft.AspNetCore.Mvc;

namespace HackerNewsBestStories.Api.Controllers;

[Route("api/health")]
[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { status = "ok" });
    }
}
