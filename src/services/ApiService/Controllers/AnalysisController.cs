using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApiService.Data;
using ApiService.Models;
using System.Net.Http.Json;

namespace ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _http;

        public AnalysisController(AppDbContext db, IHttpClientFactory http)
        {
            _db = db;
            _http = http;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var posts = await _db.Posts.OrderBy(p => p.Date).ToListAsync();
            if (!posts.Any())
            {
                return Ok(new {
                    wordLabels = Array.Empty<string>(),
                    wordData = Array.Empty<int>(),
                    postFrequencyLabels = Array.Empty<string>(),
                    postFrequencyData = Array.Empty<int>(),
                    suggestions = Array.Empty<string>(),
                    avgHour = (int?)null
                });
            }

            var client = _http.CreateClient("analytics");
            var resp = await client.PostAsJsonAsync("", new { posts });
            if (!resp.IsSuccessStatusCode)
            {
                return StatusCode(500, new { error = "Error al consultar el servicio de análisis" });
            }
            var json = await resp.Content.ReadFromJsonAsync<object>();
            return Ok(json!);
        }
    }
}
