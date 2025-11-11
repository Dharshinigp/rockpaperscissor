using Microsoft.EntityFrameworkCore;
using RockPaperScissorsWeb.Models;

namespace RockPaperScissorsWeb.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<GameResult> GameResults { get; set; }
    }
}
