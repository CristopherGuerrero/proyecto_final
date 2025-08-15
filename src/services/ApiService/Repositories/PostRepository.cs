using ApiService.Data;
using ApiService.Interfaces;
using ApiService.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiService.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _db;
        public PostRepository(AppDbContext db) => _db = db;

        public async Task<List<Post>> GetAllAsync()
        {
            return await _db.Posts.OrderBy(p => p.Date).ToListAsync();
        }

        public async Task<Post> AddAsync(Post post)
        {
            _db.Posts.Add(post);
            await _db.SaveChangesAsync();
            return post;
        }
    }
}
