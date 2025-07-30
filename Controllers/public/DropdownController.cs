using Microsoft.AspNetCore.Mvc;
using ManagementApp.Namespace.Context;

namespace ManagementApp.Namespace.DropdownController
{
    [Route("api/[controller]")]
    public class DropdownController : ControllerBase
    {
        private AppDbContext appContext;

        public DropdownController(AppDbContext context)
        {
            appContext = context;
        }

        [HttpGet("role")]
        public IActionResult getRoleDropdown()
        {
            var roleObject = appContext.Roles.ToList();
            if (roleObject == null)
            {
                return NotFound();
            }
            return Ok(roleObject); // returns 200 OK with JSON
        }

        [HttpGet("status")]
        public IActionResult getStatusDropdown()
        {
            var statusObject = appContext.Status.ToList();
            if (statusObject == null)
            {
                return NotFound();
            }
            return Ok(statusObject); // returns 200 OK with JSON
        }
    }


}