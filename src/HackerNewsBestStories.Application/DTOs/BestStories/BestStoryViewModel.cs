namespace HackerNewsBestStories.Application.DTOs.BestStories;

public sealed record BestStoryViewModel(
    string Title,
    string? Url,
    string PostedBy,
    DateTimeOffset Time,
    int Score,
    int CommentCount);
