using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Messaging;
using Microsoft.EntityFrameworkCore;
using ManagementApp.Namespace.Context;
using ManagementApp.Constants;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace ManagementApp.Namespace.UserSettingController;

[ApiController]
[Route("api/[controller]")]

public class UserSettingController : ControllerBase
{
    private AppDbContext appContext;
    public readonly IPasswordHasher<User> _passwordHasher;


    public UserSettingController(AppDbContext context, IPasswordHasher<User> passwordHasher)
    {
        appContext = context;
        _passwordHasher = passwordHasher;
    }
    [HttpGet]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult getUser()
    {
        var userObj = (from u in appContext.Users
                       join r in appContext.Roles on u.roleID equals r.roleID into role
                       from subRole in role.DefaultIfEmpty()
                       join s in appContext.Status on u.statusID equals s.statusID into status
                       from subStatus in status.DefaultIfEmpty()
                       select new UserDto()
                       {
                           userID = u.userID,
                           userName = u.userName,
                           firstName = u.firstName,
                           lastName = u.lastName,
                           dateOfBirth = u.dateOfBirth,
                           gender = u.gender,
                           registerDate = u.registerDate,
                           phoneNumber = u.phoneNumber,
                           roleID = u.roleID,
                           roleName = subRole.roleName,
                           statusID = u.statusID,
                           statusName = subStatus.statusName
                       }).ToList();

        // var userObj = appContext.Users.ToList();
        if (userObj == null)
        {
            return NotFound(ErrorMessage.OBJECT_NOTFOUND);
        }
        return Ok(userObj);
    }

    [HttpGet("{userID}")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult GetUserById(int userID)
    {
        var user = (from u in appContext.Users
                    where u.userID == userID
                    join r in appContext.Roles on u.roleID equals r.roleID into role
                    from subRole in role.DefaultIfEmpty()
                    join s in appContext.Status on u.statusID equals s.statusID into status
                    from subStatus in status.DefaultIfEmpty()
                    select new UserDto()
                    {
                        userID = u.userID,
                        userName = u.userName,
                        firstName = u.firstName,
                        lastName = u.lastName,
                        dateOfBirth = u.dateOfBirth,
                        gender = u.gender,
                        registerDate = u.registerDate,
                        phoneNumber = u.phoneNumber,
                        roleID = u.roleID,
                        roleName = subRole != null ? subRole.roleName : null,
                        statusID = u.statusID,
                        statusName = subStatus != null ? subStatus.statusName : null
                    }).FirstOrDefault();

        if (user == null)
        {
            return NotFound(ErrorMessage.OBJECT_NOTFOUND);
        }

        return Ok(user);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult createUser([FromBody] UserCreateDto req)
    {
        if (req == null)
        {
            return BadRequest(new { message = ValidationMessages.PayloadIsNull("user") });
        }

        // Validate required fields
        // Get required field names from [Required] attributes (excluding 'id')
        var requiredUser = typeof(User)
            .GetProperties()
            .Where(prop => prop.Name != "id"
            && Attribute.IsDefined(prop, typeof(RequiredAttribute)))
            .Select(prop => prop.Name)
            .ToArray();
        var requiredFieldError = ValidationHelper.CheckRequiredProperties(req, requiredUser);
        // if (requiredFieldError != null)
        // {
        //     return BadRequest(new { message = requiredFieldError });
        // }

        // Validate numeric-only fields and limit phonenumber
        var numericField = new[] { "phoneNumber" };
        var numericFieldError = ValidationHelper.CheckNumberOnlyProperties(req, numericField);
        if (numericFieldError != null)
        {
            return BadRequest(new { message = numericFieldError });
        }

        var hasher = new PasswordHasher<User>();
        var user = new User
        {
            userName = req.userName,
            passwordHash = new PasswordHasher<User>().HashPassword(null!, req.password),
            firstName = req.firstName,
            lastName = req.lastName,
            dateOfBirth = req.dateOfBirth,
            gender = req.gender,
            phoneNumber = req.phoneNumber,
            roleID = req.roleID,
            statusID = req.statusID,
            registerDate = DateTime.UtcNow
        };
        appContext.Users.Add(user);
        appContext.SaveChanges();
        return Ok(new { message = "User created successfully." });
    }

    [HttpPut]
    [Authorize(Policy = "AdminOnly")]
    // update user not allow edit password
    public IActionResult updateUser([FromBody] UserUpdateRequest req)
    {
        var userObj = appContext.Users.Find(req.userID);
        if (req.userID <= 0)
        {
            return StatusCode(404, $"Friend {req.userID} not found message");
        }
        if (userObj == null)
        {
            return BadRequest(new { message = ValidationMessages.PayloadIsNull("user") });
        }

        // Validate required fields
        // Get required field names from [Required] attributes (excluding 'id')
        var requiredUser = typeof(UserUpdateRequest)
            .GetProperties()
            .Where(prop => prop.Name != "id" && Attribute.IsDefined(prop, typeof(RequiredAttribute)))
            .Select(prop => prop.Name)
            .ToArray();
        var requiredFieldError = ValidationHelper.CheckRequiredProperties(req, requiredUser);
        if (requiredFieldError != null)
        {
            return BadRequest(new { message = requiredFieldError });
        }

        // Validate numeric-only fields and limit phonenumber
        var phoneNumberField = new[] { "phoneNumber" };
        var numericFieldError = ValidationHelper.CheckNumberOnlyProperties(req, phoneNumberField);
        if (numericFieldError != null)
        {
            return BadRequest(new { message = numericFieldError });
        }

        userObj.userName = req.userName;
        userObj.firstName = req.firstName;
        userObj.lastName = req.lastName;
        userObj.dateOfBirth = req.dateOfBirth;
        userObj.gender = req.gender;
        userObj.phoneNumber = req.phoneNumber;
        // userObj.RegisterDate = DateTime.UtcNow;
        userObj.roleID = req.roleID;
        userObj.statusID = req.statusID;

        appContext.Users.Update(userObj);
        appContext.SaveChanges();
        return Ok(new { message = "User update successfully." });
    }

    [HttpDelete]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult deleteUser([FromBody] DeleteIdListRequest req)
    {
        if (req.idList == null || !req.idList.Any())
        {
            return BadRequest(new { message = "No IDs provided." });
        }

        // Example: Delete from DB
        var users = appContext.Users.Where(user => req.idList.Contains(user.userID)).ToList();
        appContext.Users.RemoveRange(users);
        appContext.SaveChanges();



        return Ok(new { message = "Delete user successfully." });
    }
    [HttpPost("reset-password")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult UpdatePassword([FromBody] UpdatePasswordRequest req)
    {
        if (req == null)
            return BadRequest(new { message = ErrorMessage.REQ_REQUIRE });

        if (string.IsNullOrWhiteSpace(req.newPassword))
            return BadRequest(ValidationMessages.Required("newPassword"));

        var user = appContext.Users.Find(req.userID);
        if (user == null)
            return NotFound(new { message = $"UserID {req.userID} not found" });

        var hasher = new PasswordHasher<UpdatePasswordRequest>();

        // Check if new password is same as old one
        var verificationResult = hasher.VerifyHashedPassword(req, user.passwordHash, req.newPassword);
        if (verificationResult == PasswordVerificationResult.Success)
            return StatusCode((int)ErrorCode.Conflict, new
            {
                errorCode = "PASSWORD_DUPLICATE",
                message = ErrorMessage.PASSWORD_UNCHANGED
            });

        // Update password
        user.passwordHash = hasher.HashPassword(req, req.newPassword);
        appContext.Users.Update(user);
        appContext.SaveChanges();
        return Ok(new { message = "Password updated successfully." });

    }

    [HttpGet("adminOnly")]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminOnly()
    { return Content("Admin Only"); }
}