
using MenuNewsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MenuNewsApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Menu> Menus { get; set; }
        public DbSet<News> News { get; set; }
    }
}
