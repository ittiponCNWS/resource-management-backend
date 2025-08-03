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
    [Authorize(Policy = "AdminOnly")]
    public IActionResult getRolePermission()
    {
        var roleList = appContext.Roles.ToList();
        if (roleList == null)
        {
            return NotFound(ErrorMessage.OBJECT_NOTFOUND);
        }
        return Ok(roleList);
    }

    [HttpGet("{userID}")]
    [Authorize(Policy = "AdminOnly")]
    public IActionResult GetRolePermissionByID(int userID)
    {
        var role = appContext.Roles.Find(userID);
        if (role == null)
        {
            return NotFound(ErrorMessage.OBJECT_NOTFOUND);
        }

        var permissions = appContext.RolePermissions
            .Where(rp => rp.roleID == userID)
            .Select(p => new PermissionDto
            {
                pageID = p.pageID,
                pageName = p.page.pageName,
                isCreate = p.isCreate,
                isEdit = p.isEdit,
                isDelete = p.isDelete,
                isExport = p.isExport,
            })
            .ToList();

        var result = new RolePermissionByIDResDto
        {
            roleID = role.roleID,
            roleName = role.roleName,
            roleDescription = role.roleDescription,
            permissions = permissions
        };

        return Ok(result);
    }



    [HttpPost()]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> createRole([FromBody] BaseRolePermissionDto roleReq)
    {
        if (roleReq == null)
        {
            return BadRequest(new { message = ValidationMessages.PayloadIsNull("role") });
        }

        using var transaction = await appContext.Database.BeginTransactionAsync();
        try
        {
            // add role
            var newRole = new Role
            {
                roleName = roleReq.roleName,
                roleDescription = roleReq.roleDescription,
            };
            // Save to database
            appContext.Roles.Add(newRole);
            await appContext.SaveChangesAsync();

            //Insert Permissions using RoleID
            var newPermission = roleReq.permissions.Select(p => new RolePermission
            {
                pageID = p.pageID,
                isCreate = p.isCreate,
                isEdit = p.isEdit,
                isDelete = p.isDelete,
                isExport = p.isExport,
                roleID = newRole.roleID // 🔗 link to inserted Role
            }).ToList();

            appContext.RolePermissions.AddRange(newPermission);
            await appContext.SaveChangesAsync();

            // Step 3: Commit transaction
            await transaction.CommitAsync();

            return Ok(new { message = "role created successfully." });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> UpdateRole([FromBody] UpdateRolePermissionDto roleObj)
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

        using var transaction = await appContext.Database.BeginTransactionAsync();

        try
        {
            // delete before
            var permissionDelete = appContext.RolePermissions.Where(e => roleObj.roleID == e.roleID).ToList();
            appContext.RolePermissions.RemoveRange(permissionDelete);
            //insert new value to db
            var newPermission = roleObj.permissions.Select(p => new RolePermission
            {
                pageID = p.pageID,
                isCreate = p.isCreate,
                isEdit = p.isEdit,
                isDelete = p.isDelete,
                isExport = p.isExport,
                roleID = roleObj.roleID // 🔗 link to inserted Role
            }).ToList();

            appContext.RolePermissions.AddRange(newPermission);

            roldRoleObj.roleName = roleObj.roleName;
            roldRoleObj.roleDescription = roleObj.roleDescription;
            appContext.Roles.Update(roldRoleObj);
            await appContext.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { message = "Update role successfully." });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
        }
    }

    [HttpDelete()]
    [Authorize(Policy = "AdminOnly")]

    public async Task<IActionResult> DeleteRole([FromBody] DeleteIdListRequest req)
    {
        if (req.idList == null || !req.idList.Any())
        {
            return BadRequest(new { message = ErrorMessage.REQ_REQUIRE });
        }

        using var transaction = await appContext.Database.BeginTransactionAsync();

        try
        {
            var permissionDelete = appContext.RolePermissions.Where(e => req.idList.Contains(e.roleID)).ToList();
            appContext.RolePermissions.RemoveRange(permissionDelete);
            var roleDelete = appContext.Roles.Where(e => req.idList.Contains(e.roleID)).ToList();
            appContext.Roles.RemoveRange(roleDelete);
            await appContext.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { message = "Deleted role successfully." });
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = ex.Message });
        }
    }
}
