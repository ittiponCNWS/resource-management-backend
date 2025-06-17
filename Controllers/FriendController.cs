using Microsoft.AspNetCore.Mvc;

namespace MyApp.Namespace.FriendController
{
    [Route("api/getFriend")]
    public class FriendController : ControllerBase
    {
        // GET: HelloController
        public ActionResult Index()
        {
            return Content("Soong");
        }

    }
}
