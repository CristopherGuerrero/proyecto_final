using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using ApiService.Data;
using System.IO;
using System;
using ApiService.Interfaces;
using ApiService.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- Config DB (SQLite) ---
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "Data");
Directory.CreateDirectory(dataDir);
var dbPath = Path.Combine(dataDir, "mygram.db");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite($"Data Source={dbPath}"));

// --- Servicios ---
builder.Services.AddControllers();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCors(opt =>
{
    opt.AddDefaultPolicy(p => p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());
});

// HttpClient hacia Analytics
var analyticsUrl = Environment.GetEnvironmentVariable("ANALYTICS_URL") ?? "http://localhost:5181/analyze";
builder.Services.AddHttpClient("analytics", client => { client.BaseAddress = new Uri(analyticsUrl); });

var app = builder.Build();

// Crear DB si no existe
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}



app.UseCors();

app.MapGet("/health", () => "OK");
app.UseStaticFiles();
app.MapControllers();
// SPA fallback
app.MapFallbackToFile("/index.html");

app.Run();