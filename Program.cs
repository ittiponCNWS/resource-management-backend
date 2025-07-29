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
app.UseCors("AllowAll");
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


app.MapControllers();
app.Run();
