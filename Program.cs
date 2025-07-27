using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ManagementApp.Namespace.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using NuGet.Common;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;
using ManagementApp.Extentions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.InjectDbContext(builder.Configuration)
                .AddUserAuth(builder.Configuration)
                .AddSwaggerExtension()
                .AddCorePolicyConfig()
                .AddScopeHashPassword();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.ConfigureSwaggerExplorer()
    .AddUserAuth();

app.UseHttpsRedirection();

// one way for identityOptions but i'm not use identityUser  
// app.MapPost("/api/signin", async (UserManager<AppDbContext> context, [FromBody] LoginDto loginObj) =>
// {
//     var user = await context.FindByNameAsync(loginObj.userName);
//     if (user != null && await context.ChangePasswordAsync(user, loginObj.password))
//     {

//     }
//     else
//     {
//         return Results.BadRequest(new { message = "Username or password is incorrect." });
//     }
// });

app.UseCors("AllowAll");

app.MapControllers();
app.Run();
