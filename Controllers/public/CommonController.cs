using Microsoft.AspNetCore.Mvc;
using ManagementApp.Namespace.Context;

namespace ManagementApp.Namespace.CommonController
{
    [Route("api/[controller]")]
    public class CommonController : ControllerBase
    {
        private AppDbContext appContext;

        public CommonController(AppDbContext context)
        {
            appContext = context;
        }

        [HttpGet("page")]
        public IActionResult getPage()
        {
            var pageObject = appContext.Pages.ToList();
            if (pageObject == null)
            {
                return NotFound();
            }
            return Ok(pageObject); // returns 200 OK with JSON
        }

    }
}