// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace MyApp.Namespace.Context
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Friend> Friend { get; set; } // Add your models here
    }
}
