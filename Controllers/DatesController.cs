using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myapp.Models;
using myapp.Services;

namespace myapp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatesController : ControllerBase
    {
        private readonly FirestoreService _firestoreService;
        private readonly NotificationService _notificationService;

        public DatesController(FirestoreService firestoreService, NotificationService notificationService)
        {
            _firestoreService = firestoreService;
            _notificationService = notificationService;
        }

        public class DateRequestInput
        {
            public string Activity { get; set; } = string.Empty;
            public string Subcategory { get; set; } = string.Empty;
            public string Day { get; set; } = string.Empty;
            public string PickupTime { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
        }

        public class DateStatusInput
        {
            public string Status { get; set; } = string.Empty;
        }

        // Timestamp (Google.Cloud.Firestore) has no public properties, so it serializes
        // to "{}" if returned as-is. This DTO converts it to a plain DateTime for the API response.
        public class DateRequestResponse
        {
            public string Id { get; set; } = string.Empty;
            public string Activity { get; set; } = string.Empty;
            public string Subcategory { get; set; } = string.Empty;
            public string Day { get; set; } = string.Empty;
            public string PickupTime { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public DateTime CreatedAt { get; set; }

            public static DateRequestResponse FromModel(DateRequest model) => new()
            {
                Id = model.Id,
                Activity = model.Activity,
                Subcategory = model.Subcategory,
                Day = model.Day,
                PickupTime = model.PickupTime,
                Notes = model.Notes,
                Status = model.Status,
                CreatedAt = model.CreatedAt.ToDateTime(),
            };
        }

        [HttpPost]
        public async Task<IActionResult> CreateDateRequest([FromBody] DateRequestInput input)
        {
            if (string.IsNullOrEmpty(input.Activity) || string.IsNullOrEmpty(input.Day) || string.IsNullOrEmpty(input.PickupTime))
            {
                return BadRequest("Activity, day and pickup time are required.");
            }

            var dateRequest = new DateRequest
            {
                Activity = input.Activity,
                Subcategory = input.Subcategory,
                Day = input.Day,
                PickupTime = input.PickupTime,
                Notes = input.Notes,
            };

            var created = await _firestoreService.CreateDateRequestAsync(dateRequest);
            await _notificationService.NotifyNewDateRequestAsync(created);
            return StatusCode(201, DateRequestResponse.FromModel(created));
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetDateRequests()
        {
            var dateRequests = await _firestoreService.GetDateRequestsAsync();
            return Ok(dateRequests.Select(DateRequestResponse.FromModel));
        }

        [HttpPatch("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateDateRequestStatus(string id, [FromBody] DateStatusInput input)
        {
            if (string.IsNullOrEmpty(input.Status))
            {
                return BadRequest("Status is required.");
            }

            var updated = await _firestoreService.UpdateDateRequestStatusAsync(id, input.Status);
            if (!updated)
            {
                return NotFound();
            }

            return Ok(new { message = "Date request status updated successfully" });
        }
    }
}
