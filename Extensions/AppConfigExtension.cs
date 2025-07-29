namespace ManagementApp.Extentions
{
    public static class AppConfigExtention
    {
        public static IServiceCollection AddCorePolicyConfig(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                      .WithOrigins("http://localhost:4200") // อย่าใช้ AllowAnyOrigin ในกรณีนี้
                      .AllowAnyHeader()
                      .AllowAnyMethod();
                });
            });
            return services;
        }
    }
}