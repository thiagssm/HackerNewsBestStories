using HackerNewsBestStories.Application.DTOs.BestStories;
using HackerNewsBestStories.Application.Services.Interfaces;
using HackerNewsBestStories.Core.Model;
using HackerNewsBestStories.Infrastructure.ExternalServices.HackerNews;
using HackerNewsBestStories.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace HackerNewsBestStories.Application.Services.Implementations;

public sealed class BestStoriesService(
    IHackerNewsClient hackerNewsClient,
    IOptions<HackerNewsOptions> options) : IBestStoriesService
{
    public async Task<IReadOnlyList<BestStoryViewModel>> GetBestStoriesAsync(
        int count,
        CancellationToken cancellationToken)
    {
        var storyIds = await hackerNewsClient.GetBestStoryIdsAsync(cancellationToken);
        var candidateIds = storyIds.Take(count);
        var stories = await FetchStoriesAsync(candidateIds, cancellationToken);

        return stories
            .Where(IsRenderableStory)
            .OrderByDescending(story => story.Score)
            .Take(count)
            .Select(ToViewModel)
            .ToArray();
    }

    private async Task<IReadOnlyList<HackerNewsItem>> FetchStoriesAsync(
        IEnumerable<int> storyIds,
        CancellationToken cancellationToken)
    {
        using var throttle = new SemaphoreSlim(options.Value.MaxConcurrentStoryRequests);
        var fetchTasks = storyIds.Select(async id =>
        {
            await throttle.WaitAsync(cancellationToken);

            try
            {
                return await hackerNewsClient.GetItemAsync(id, cancellationToken);
            }
            finally
            {
                throttle.Release();
            }
        });

        var items = await Task.WhenAll(fetchTasks);
        return items.OfType<HackerNewsItem>().ToArray();
    }

    private static bool IsRenderableStory(HackerNewsItem story)
    {
        return story is
        {
            Deleted: false,
            Dead: false,
            Type: "story",
            Title.Length: > 0,
            By.Length: > 0
        };
    }

    private static BestStoryViewModel ToViewModel(HackerNewsItem story)
    {
        return new BestStoryViewModel(
            Title: story.Title!,
            Url: story.Url,
            PostedBy: story.By!,
            Time: DateTimeOffset.FromUnixTimeSeconds(story.Time),
            Score: story.Score,
            CommentCount: story.CommentCount);
    }
}
