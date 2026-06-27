using HackerNewsBestStories.Application.Services.Interfaces;
using HackerNewsBestStories.Infrastructure.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HackerNewsBestStories.Api.Controllers;

[ApiController]
[Route("api/best-stories")]
public class BestStoriesController(
    IBestStoriesService bestStoriesService,
    IOptions<HackerNewsOptions> options) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int? n,
        CancellationToken cancellationToken)
    {
        var requestedCount = n ?? options.Value.DefaultStoryCount;

        if (requestedCount < 1 || requestedCount > options.Value.MaxStoryCount)
        {
            ModelState.AddModelError(nameof(n), $"Use a value between 1 and {options.Value.MaxStoryCount}.");
            return ValidationProblem(ModelState);
        }

        var stories = await bestStoriesService.GetBestStoriesAsync(requestedCount, cancellationToken);
        return Ok(stories);
    }
}
