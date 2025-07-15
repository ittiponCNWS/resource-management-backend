using Microsoft.AspNetCore.Mvc;
using MyApp.Namespace.Context;

namespace MyApp.Namespace.DropdownController
{
    [Route("api/dropdown/")]
    public class DropdownController : ControllerBase
    {
        private AppDbContext appContext;

        public DropdownController(AppDbContext context)
        {
            appContext = context;
        }

        [HttpGet("status")]
        public IActionResult getStatus()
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