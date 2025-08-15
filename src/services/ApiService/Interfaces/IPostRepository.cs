using ApiService.Models;
namespace ApiService.Interfaces
{
    public interface IPostRepository
    {
        Task<List<Post>> GetAllAsync();
        Task<Post> AddAsync(Post post);
    }
}
