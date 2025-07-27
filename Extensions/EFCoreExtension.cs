using ManagementApp.Namespace.Context;
using Microsoft.EntityFrameworkCore;

namespace ManagementApp.Extentions
{
    public static class EFCoreExtension
    {
        public static IServiceCollection InjectDbContext(this IServiceCollection services,
        IConfiguration config)
        {
            services.AddDbContext<AppDbContext>(options =>
        options.UseSqlServer(config.GetConnectionString("DefaultConnection")));
            return services;
        }
    }
}