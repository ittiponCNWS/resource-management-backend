
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.Elfie.Serialization;
using MyApp.Namespace.Context;

namespace MyApp.Namespace.FriendController
{
    [Route("api/[controller]")]
    public class FriendController : ControllerBase
    {
        private AppDbContext appContext;

        public FriendController(AppDbContext context)
        {
            appContext = context;
        }
        // GET: HelloController
        public IActionResult Index()
        {
            var friendObj = appContext.Friend.ToList();
            if (friendObj == null)
            {
                return NotFound();
            }
            return Ok(friendObj); // returns 200 OK with JSON
        }

        [HttpPost]
        public IActionResult Create([FromBody] Friend friend)
        {
            if (friend == null)
            {
                Console.WriteLine($"Received Name: {friend?.firstName}, : {friend?.lastName}");
                return BadRequest(new { message = "Payload is null. can't create friend" });
            }
            appContext.Add(friend);
            appContext.SaveChanges();
            return Ok(new { message = "User created successfully." });
            // This code will save the pizza and return a result
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Friend friend)
        {
            var req = appContext.Friend.Find(id);
            if (id == null)
            {
                return StatusCode(404, $"Friend {id} not found message");
            }
            if (req == null)
            {
                return StatusCode(404, $"Friend must has data");
            }
            req.firstName = friend.firstName;
            req.lastName = friend.lastName;
            req.phoneNumber = friend.phoneNumber;
            req.gender = friend.gender;
            req.birthDay = friend.birthDay;
            req.isFavorite = friend.isFavorite;
            req.remark = friend.remark;
            appContext.Friend.Update(req);
            appContext.SaveChanges();
            return Ok("Update Success");
        }

        [HttpDelete()]
        public IActionResult Delete([FromBody] DeleteFriendRequest req)
        {
            if (req.idList == null || req.idList.Count == 0)
            {
                return BadRequest(new { message = "No IDs provided." });
            }

            // Example: Delete from DB
            var friends = appContext.Friend.Where(f => req.idList.Contains(f.id)).ToList();
            appContext.Friend.RemoveRange(friends);
            appContext.SaveChanges();

            return Ok(new { message = "Deleted Friend successfully." });
        }
    }
}




