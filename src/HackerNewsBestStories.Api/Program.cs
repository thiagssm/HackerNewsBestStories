using HackerNewsBestStories.Application.Services.Implementations;
using HackerNewsBestStories.Application.Services.Interfaces;
using HackerNewsBestStories.Infrastructure.ExternalServices.HackerNews;
using HackerNewsBestStories.Infrastructure.Options;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<HackerNewsOptions>(
    builder.Configuration.GetSection(HackerNewsOptions.SectionName));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IHackerNewsClient, HackerNewsClient>((serviceProvider, httpClient) =>
{
    var options = serviceProvider.GetRequiredService<IOptions<HackerNewsOptions>>().Value;

    httpClient.BaseAddress = options.BaseUrl;
    httpClient.Timeout = options.Timeout;
    httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("HackerNewsBestStories.Api/1.0");
});

builder.Services.AddScoped<IBestStoriesService, BestStoriesService>();

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var feature = context.Features.Get<IExceptionHandlerFeature>();
        var problem = Results.Problem(
            title: "Unexpected error",
            detail: app.Environment.IsDevelopment() ? feature?.Error.Message : null,
            statusCode: StatusCodes.Status500InternalServerError);

        await problem.ExecuteAsync(context);
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
