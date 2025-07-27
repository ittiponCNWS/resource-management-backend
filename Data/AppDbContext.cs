// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

namespace ManagementApp.Namespace.Context
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Friend> Friend { get; set; } // Add your models here
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Page> Pages { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<Status> Status { get; set; }
    }
}
