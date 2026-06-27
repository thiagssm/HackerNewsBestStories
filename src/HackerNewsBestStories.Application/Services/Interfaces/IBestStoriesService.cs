using HackerNewsBestStories.Application.DTOs.BestStories;

namespace HackerNewsBestStories.Application.Services.Interfaces;

public interface IBestStoriesService
{
    Task<IReadOnlyList<BestStoryViewModel>> GetBestStoriesAsync(
        int count,
        CancellationToken cancellationToken);
}
