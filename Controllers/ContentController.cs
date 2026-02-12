using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myapp.Services;
using System.Threading.Tasks;

namespace myapp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContentController : ControllerBase
    {
        private readonly FirestoreService _firestoreService;

        public ContentController(FirestoreService firestoreService)
        {
            _firestoreService = firestoreService;
        }

        [HttpGet]
        public async Task<IActionResult> GetContent()
        {
            var content = await _firestoreService.GetContentAsync();
            if (content == null)
            {
                // Return a default empty object if the content doesn't exist in Firestore yet
                return Ok(new { }); 
            }
            return Ok(content);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateContent([FromBody] object newContent)
        {
            await _firestoreService.UpdateContentAsync(newContent);
            return Ok();
        }
    }
}
