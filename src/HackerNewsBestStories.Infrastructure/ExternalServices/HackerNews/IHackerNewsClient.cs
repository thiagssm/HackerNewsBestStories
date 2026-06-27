using HackerNewsBestStories.Core.Model;

namespace HackerNewsBestStories.Infrastructure.ExternalServices.HackerNews;

public interface IHackerNewsClient
{
    Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken);
    Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken cancellationToken);
}
