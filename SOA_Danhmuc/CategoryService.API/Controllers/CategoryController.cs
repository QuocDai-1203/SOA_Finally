using CategoryService.Contract.Interfaces;
using CategoryService.Contract.Models;
using Microsoft.AspNetCore.Mvc;

namespace CategoryService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        //Lấy UserID từ Header Gateway truyền xuống
        private bool TryGetUserIdFromHeader(out int userId)
        {
            userId = 0;
            if (!Request.Headers.TryGetValue("UserId", out var vals))
                return false;

            return int.TryParse(vals.FirstOrDefault(), out userId);
        }
        // ---------------------------------------------------------------

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (!TryGetUserIdFromHeader(out var userId)) return Unauthorized();

            var categories = await _service.GetAllByUserAsync(userId);
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (!TryGetUserIdFromHeader(out var userId)) return Unauthorized();

            var category = await _service.GetByIdAsync(id, userId);
            if (category == null) return NotFound();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            if (!TryGetUserIdFromHeader(out var userId)) return Unauthorized();
            category.UserId = userId;

            var created = await _service.CreateAsync(category);
            return Ok(created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            if (!TryGetUserIdFromHeader(out var userId)) return Unauthorized();

            if (id != category.CategoryId) return BadRequest("ID không khớp");

            // Service sẽ kiểm tra xem Category này có đúng là của User này không
            var updated = await _service.UpdateAsync(category, userId);

            if (updated == null) return NotFound("Không tìm thấy hoặc bạn không có quyền sửa mục này");

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!TryGetUserIdFromHeader(out var userId)) return Unauthorized();

            // Service sẽ kiểm tra xem Category này có đúng là của User này không
            var deleted = await _service.DeleteAsync(id, userId);

            if (!deleted) return NotFound("Không tìm thấy hoặc bạn không có quyền xóa mục này");

            return NoContent();
        }
    }
}