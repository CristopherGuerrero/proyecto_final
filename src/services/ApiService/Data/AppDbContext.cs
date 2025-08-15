using Microsoft.EntityFrameworkCore;
using ApiService.Models;

namespace ApiService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Post> Posts => Set<Post>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Post>(e =>
            {
                e.Property(p => p.Image).IsRequired();
                e.Property(p => p.Caption).IsRequired();
                e.Property(p => p.Date).IsRequired();
                e.Property(p => p.Likes).HasDefaultValue(0);
            });
        }
    }
}
