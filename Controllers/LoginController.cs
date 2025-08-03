using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ManagementApp.Namespace.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
namespace ManagementApp.Namespace.LoginController;

[ApiController]
[Route("api/")]
public class LoginController : ControllerBase
{
    private AppDbContext appContext;
    public readonly IPasswordHasher<LoginDto> _passwordHasher;
    private readonly IConfiguration _configuration;



    public LoginController(AppDbContext context, IPasswordHasher<LoginDto> passwordHasher,
    IConfiguration configuration)
    {
        appContext = context;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    [AllowAnonymous]
    [HttpPost("signin")]
    public async Task<ActionResult> SignIn([FromBody] LoginDto loginObj)
    {
        var user = await appContext.Users.Include(u => u.userRole).Include(u => u.status).FirstOrDefaultAsync(u => u.userName == loginObj.userName);
        if (user == null || user.status.statusName != "Active")
            return BadRequest(new { message = "Please input username and password" });

        var hasher = new PasswordHasher<User>();
        var verificationResult = hasher.VerifyHashedPassword(user, user.passwordHash, loginObj.password);

        if (verificationResult == PasswordVerificationResult.Success)
        {
            var signInKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Appsetting:JWTSecret"]!)
            );

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[] {
                new Claim("userID", user.userID.ToString()),
                new Claim("firstName", user.firstName.ToString()),
                new Claim("lastName", user.lastName.ToString()),
                new Claim("status", user.status.statusName.ToString()),
                new Claim("role", user.userRole.roleName.ToString()),
            }),
                Expires = DateTime.UtcNow.AddMinutes(10),
                SigningCredentials = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var token = tokenHandler.WriteToken(securityToken);

            return Ok(new { token });
        }

        return BadRequest(new { message = "Username or password is incorrect." });
    }

    [HttpPost("get-profile")]
    public async Task<ActionResult> GetUserProfile(ClaimsPrincipal user)
    {
        string userID = user.Claims.First(x => x.Type == "UserID").Value;
        var userDetail = await appContext.Users.FindAsync(userID);
        return Ok(new
        {
            firstName = userDetail.firstName,
            lastName = userDetail.lastName,
        });

    }

}