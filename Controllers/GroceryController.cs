using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using GroceryTrackerAPI.Models;
using GroceryTrackerAPI.Services;

namespace GroceryTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GroceryController : ControllerBase
    {
        private readonly IGroceryService _service;

        public GroceryController(IGroceryService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _service.GetAllItems();
            return Ok(items);
        }

        [HttpPost]
        public IActionResult AddItem(GroceryItem item)
        {
            var result = _service.AddItem(item);
            return Ok(result);
        }

        // 🔥 UPDATE API
        [HttpPut("{id}")]
        public IActionResult UpdateItem(int id, GroceryItem item)
        {
            var result = _service.UpdateItem(id, item);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

        // 🔥 DELETE API
        [HttpDelete("{id}")]
        public IActionResult DeleteItem(int id)
        {
            var result = _service.DeleteItem(id);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}