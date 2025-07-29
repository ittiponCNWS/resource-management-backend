
using System.ComponentModel.DataAnnotations;
using ManagementApp.Constants;
using ManagementApp.Namespace.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ManagementApp.Namespace.RolesController;

[ApiController]
[Route("api/[controller]")]

public class RoleController : ControllerBase
{
    private AppDbContext appContext;

    public RoleController(AppDbContext context)
    {
        appContext = context;
    }

    [HttpGet()]
    [Authorize(Roles = "Admin")]
    public IActionResult getRolePermission()
    {
        var roleList = appContext.Roles.ToList();
        if (roleList == null)
        {
            return NotFound(ErrorMessage.OBJECT_NOTFOUND);
        }
        return Ok(roleList);
    }


    [HttpPost()]
    [Authorize(Roles = "Admin")]
    public IActionResult createRole([FromBody] Role roleReq)
    {
        if (roleReq == null)
        {
            return BadRequest(new { message = ValidationMessages.PayloadIsNull("role obj") });
        }

        // Get required field names from [Required] attributes (excluding 'id')
        var requiredFields = typeof(Role)
            .GetProperties()
            .Where(prop => prop.Name != "id" && Attribute.IsDefined(prop, typeof(RequiredAttribute)))
            .Select(prop => prop.Name)
            .ToArray();

        // Save to database
        appContext.Add(roleReq);
        appContext.SaveChanges();

        return Ok(new { message = "role created successfully." });
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]

    public IActionResult UpdateRole([FromBody] Role roleObj)
    {
        var roldRoleObj = appContext.Roles.Find(roleObj.roleID);
        if (roleObj.roleID <= 0)
        {
            return StatusCode(404, $"Role {roleObj.roleID} not found message");
        }
        if (roldRoleObj == null)
        {
            return StatusCode(404, $"Role must has data");
        }

        // Get required field names from [Required] attributes (excluding 'id')
        var requiredFields = typeof(Role)
            .GetProperties()
            .Where(prop => prop.Name != "id" && Attribute.IsDefined(prop, typeof(RequiredAttribute)))
            .Select(prop => prop.Name)
            .ToArray();

        // Validate required fields
        var requiredFieldError = ValidationHelper.CheckRequiredProperties(roleObj, requiredFields);
        if (requiredFieldError != null)
        {
            return BadRequest(new { message = requiredFieldError });
        }
        roldRoleObj.roleName = roleObj.roleName;
        roldRoleObj.roleDescription = roleObj.roleDescription;

        appContext.Roles.Update(roldRoleObj);
        appContext.SaveChanges();
        return Ok(new { message = "Update role success" });
    }

    [HttpDelete()]
    [Authorize(Roles = "Admin")]

    public IActionResult DeleteRole([FromBody] DeleteIdListRequest req)
    {
        if (req.idList == null || req.idList.Count == 0)
        {
            return BadRequest(new { message = ErrorMessage.REQ_REQUIRE });
        }

        // Example: Delete from DB
        var friends = appContext.Friend.Where(f => req.idList.Contains(f.id)).ToList();
        appContext.Friend.RemoveRange(friends);
        appContext.SaveChanges();

        return Ok(new { message = "Deleted role successfully." });
    }

}
