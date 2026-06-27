namespace HackerNewsBestStories.Infrastructure.Options;

public sealed class HackerNewsOptions
{
    public const string SectionName = "HackerNews";

    public Uri BaseUrl { get; init; } = new("https://hacker-news.firebaseio.com/v0/");
    public int DefaultStoryCount { get; init; } = 10;
    public int MaxStoryCount { get; init; } = 200;
    public int BestStoryIdsCacheSeconds { get; init; } = 60;
    public int StoryCacheSeconds { get; init; } = 300;
    public int MaxConcurrentStoryRequests { get; init; } = 12;
    public int TimeoutSeconds { get; init; } = 10;

    public TimeSpan Timeout => TimeSpan.FromSeconds(TimeoutSeconds);
    public TimeSpan BestStoryIdsCacheDuration => TimeSpan.FromSeconds(BestStoryIdsCacheSeconds);
    public TimeSpan StoryCacheDuration => TimeSpan.FromSeconds(StoryCacheSeconds);
}
