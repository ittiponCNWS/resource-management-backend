
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ManagementApp.Namespace.Context;
using ManagementApp.Constants;
using Microsoft.AspNetCore.Authorization;

namespace ManagementApp.Namespace.FriendController
{
    [ApiController]
    [Route("api/[controller]")]
    public class FriendController : ControllerBase
    {
        private AppDbContext appContext;

        public FriendController(AppDbContext context)
        {
            appContext = context;
        }
        [HttpGet]
        [AllowAnonymous]
        public IActionResult getFriend()
        {
            var friendObj = appContext.Friend.ToList();
            if (friendObj == null)
            {
                return NotFound();
            }
            return Ok(friendObj); // returns 200 OK with JSON
        }

        [HttpPost]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Create([FromBody] Friend friend)
        {
            if (friend == null)
            {
                return BadRequest(new { message = ValidationMessages.PayloadIsNull("friend") });
            }

            // Get required field names from [Required] attributes (excluding 'id')
            var requiredFields = typeof(Friend)
                .GetProperties()
                .Where(prop => prop.Name != "id" && Attribute.IsDefined(prop, typeof(RequiredAttribute)))
                .Select(prop => prop.Name)
                .ToArray();

            // Validate required fields
            var requiredFieldError = ValidationHelper.CheckRequiredProperties(friend, requiredFields);
            if (requiredFieldError != null)
            {
                return BadRequest(new { message = requiredFieldError });
            }

            // Validate numeric-only fields and limit phonenumber
            var phoneNumberField = new[] { "phoneNumber" };
            var numericFieldError = ValidationHelper.CheckNumberOnlyProperties(friend, phoneNumberField);
            if (numericFieldError != null)
            {
                return BadRequest(new { message = numericFieldError });
            }

            var phoneNumberFieldError = ValidationHelper.CheckPhoneNumberProperties(friend, phoneNumberField);
            if (phoneNumberFieldError != null)
            {
                return BadRequest(new { message = phoneNumberFieldError });
            }

            // Save to database
            appContext.Add(friend);
            appContext.SaveChanges();

            return Ok(new { message = "Friend created successfully." });
        }


        [HttpPut]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Update([FromBody] Friend friend)
        {
            var req = appContext.Friend.Find(friend.id);
            if (friend.id <= 0)
            {
                return StatusCode(404, $"Friend {friend.id} not found message");
            }
            if (req == null)
            {
                return StatusCode(404, $"Friend must has data");
            }

            // Get required field names from [Required] attributes (excluding 'id')
            var requiredFields = typeof(Friend)
                .GetProperties()
                .Where(prop => prop.Name != "id" && Attribute.IsDefined(prop, typeof(RequiredAttribute)))
                .Select(prop => prop.Name)
                .ToArray();

            // Validate required fields
            var requiredFieldError = ValidationHelper.CheckRequiredProperties(friend, requiredFields);
            if (requiredFieldError != null)
            {
                return BadRequest(new { message = requiredFieldError });
            }

            // Validate numeric-only fields
            var phoneNumberField = new[] { "phoneNumber" };
            var numericFieldError = ValidationHelper.CheckNumberOnlyProperties(friend, phoneNumberField);
            if (numericFieldError != null)
            {
                return BadRequest(new { message = numericFieldError });
            }

            var phoneNumberFieldError = ValidationHelper.CheckPhoneNumberProperties(friend, phoneNumberField);
            if (phoneNumberFieldError != null)
            {
                return BadRequest(new { message = phoneNumberFieldError });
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
            return Ok(new { message = "Update friend success" });
        }

        [HttpDelete()]
        [Authorize(Roles = "Admin,User")]
        public IActionResult Delete([FromBody] DeleteIdListRequest req)
        {
            if (req.idList == null || req.idList.Count == 0)
            {
                return BadRequest(new { message = ErrorMessage.REQ_REQUIRE });
            }

            // Example: Delete from DB
            var friends = appContext.Friend.Where(f => req.idList.Contains(f.id)).ToList();
            appContext.Friend.RemoveRange(friends);
            appContext.SaveChanges();

            return Ok(new { message = "Deleted Friend successfully." });
        }
    }
}




