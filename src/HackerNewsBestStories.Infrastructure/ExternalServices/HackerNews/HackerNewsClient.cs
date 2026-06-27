using System.Collections.Concurrent;
using System.Net.Http.Json;
using HackerNewsBestStories.Core.Model;
using HackerNewsBestStories.Infrastructure.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HackerNewsBestStories.Infrastructure.ExternalServices.HackerNews;

public sealed class HackerNewsClient(
    HttpClient httpClient,
    IMemoryCache cache,
    IOptions<HackerNewsOptions> options,
    ILogger<HackerNewsClient> logger) : IHackerNewsClient
{
    private const string BestStoryIdsCacheKey = "hacker-news:best-story-ids";
    private static readonly ConcurrentDictionary<string, Lazy<Task<object?>>> InFlightRequests = new();

    public async Task<IReadOnlyList<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken)
    {
        var ids = await GetOrCreateAsync<IReadOnlyList<int>>(
            BestStoryIdsCacheKey,
            options.Value.BestStoryIdsCacheDuration,
            async token =>
            {
                var ids = await httpClient.GetFromJsonAsync<int[]>("beststories.json", token);
                return ids ?? Array.Empty<int>();
            },
            cancellationToken);

        return ids ?? Array.Empty<int>();
    }

    public Task<HackerNewsItem?> GetItemAsync(int id, CancellationToken cancellationToken)
    {
        return GetOrCreateAsync(
            $"hacker-news:item:{id}",
            options.Value.StoryCacheDuration,
            token => httpClient.GetFromJsonAsync<HackerNewsItem>($"item/{id}.json", token),
            cancellationToken);
    }

    private async Task<T?> GetOrCreateAsync<T>(
        string cacheKey,
        TimeSpan cacheDuration,
        Func<CancellationToken, Task<T?>> factory,
        CancellationToken cancellationToken)
    {
        if (cache.TryGetValue(cacheKey, out T? cachedValue))
        {
            return cachedValue;
        }

        var lazyRequest = InFlightRequests.GetOrAdd(
            cacheKey,
            key => new Lazy<Task<object?>>(
                async () =>
                {
                    try
                    {
                        var value = await factory(CancellationToken.None);
                        cache.Set(cacheKey, value, cacheDuration);
                        return value;
                    }
                    catch (Exception ex)
                    {
                        logger.LogWarning(ex, "Failed to fetch Hacker News resource for cache key {CacheKey}", cacheKey);
                        throw;
                    }
                    finally
                    {
                        InFlightRequests.TryRemove(cacheKey, out _);
                    }
                },
                LazyThreadSafetyMode.ExecutionAndPublication));

        var result = await lazyRequest.Value.WaitAsync(cancellationToken);
        return (T?)result;
    }
}
