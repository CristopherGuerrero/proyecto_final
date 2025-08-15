using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AnalyticsService.Services;
using AnalyticsService.Interfaces;
using AnalyticsService.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(opt => opt.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));
builder.Services.AddSingleton<IAnalyzer, AnalysisService>();

var app = builder.Build();

app.UseCors();

app.MapGet("/health", () => "OK");

app.MapPost("/analyze", (List<Post> posts, IAnalyzer svc) =>
{
    var result = svc.Analyze(posts ?? new List<Post>());
    return Results.Ok(result);
})
.WithName("Analyze")
.Produces<object>(200);

app.Run();
