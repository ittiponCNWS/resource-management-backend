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
                      .AllowAnyHeader()
                      .AllowAnyMethod();
                });
            });
            return services;
        }
    }
}