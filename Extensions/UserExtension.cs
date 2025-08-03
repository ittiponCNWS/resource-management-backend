using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace ManagementApp.Extentions
{
    public static class UserExtension
    {
        public static IServiceCollection AddUserAuth(this IServiceCollection services, IConfiguration config)
        {
            services.AddAuthentication(
            JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(y =>
            {
                y.SaveToken = false;
                y.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            config["Appsetting:JWTSecret"]!
                        )
                    ),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };
            });

            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder().AddAuthenticationSchemes(
                    JwtBearerDefaults.AuthenticationScheme).RequireAuthenticatedUser().Build();

                options.AddPolicy("AdminOnly", policy => policy.RequireClaim(ClaimTypes.Role, "Admin"));
                // this is example for use int number
                // options.AddPolicy("Under10", policy => policy.RequireAssertion(context =>
                //     Int32.Parse(context.User.Claims.First(x => x.Type == "Age").Value) < 10
                // ));
            });

            return services;
        }

        public static WebApplication AddUserAuth(this WebApplication app)
        {
            app.UseAuthentication();
            app.UseAuthorization();
            return app;
        }

        public static IServiceCollection AddScopeHashPassword(this IServiceCollection services)
        {
            services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
            services.AddScoped<IPasswordHasher<LoginDto>, PasswordHasher<LoginDto>>();
            return services;
        }
    }
}