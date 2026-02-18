using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using myapp.Services;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using System.Linq;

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
                return Ok(new { });
            }
            return Ok(content);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateContent([FromBody] Dictionary<string, object> newContent)
        {
            var convertedContent = newContent.ToDictionary(
                kvp => kvp.Key,
                kvp => ConvertJsonElementToObject(kvp.Value)
            );

            await _firestoreService.UpdateContentAsync(convertedContent);
            return Ok(new { message = "Content updated successfully" });
        }

        private object ConvertJsonElementToObject(object element)
        {
            if (element is JsonElement jsonElement)
            {
                switch (jsonElement.ValueKind)
                {
                    case JsonValueKind.String:
                        return jsonElement.GetString();
                    case JsonValueKind.Number:
                        return jsonElement.TryGetInt64(out long l) ? l : jsonElement.GetDouble();
                    case JsonValueKind.True:
                        return true;
                    case JsonValueKind.False:
                        return false;
                    case JsonValueKind.Null:
                        return null;
                    case JsonValueKind.Object:
                        return jsonElement.EnumerateObject()
                            .ToDictionary(prop => prop.Name, prop => ConvertJsonElementToObject(prop.Value));
                    case JsonValueKind.Array:
                        return jsonElement.EnumerateArray()
                            .Select(item => ConvertJsonElementToObject(item))
                            .ToList();
                    default:
                        return null;
                }
            }
            return element;
        }
    }
}
