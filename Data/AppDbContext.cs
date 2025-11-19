using Microsoft.EntityFrameworkCore;
using JwtAuthApiTask.Models;

namespace JwtAuthApiTask.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options){}

        public DbSet<User> Users { get; set; } = default!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = default!;
    }
}