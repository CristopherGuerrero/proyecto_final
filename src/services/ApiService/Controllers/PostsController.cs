using Microsoft.AspNetCore.Mvc;
using ApiService.Models;
using ApiService.Interfaces;

namespace ApiService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostsController : ControllerBase
    {
        private readonly IPostRepository _repo;
        private readonly Random _rand = new();

        public PostsController(IPostRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Post>>> GetAll()
        {
            var posts = await _repo.GetAllAsync();
            return Ok(posts);
        }

        [HttpPost]
        public async Task<ActionResult<Post>> Create([FromBody] PostCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Image) || string.IsNullOrWhiteSpace(dto.Caption))
                return BadRequest(new { error = "Faltan campos requeridos" });

            var likes = dto.Likes ?? (_rand.Next(50, 550));
            var post = new Post(dto.Image, dto.Caption, dto.Date, dto.Location, likes);
            var saved = await _repo.AddAsync(post);
            return CreatedAtAction(nameof(GetAll), new { id = saved.Id }, saved);
        }
    }
}
