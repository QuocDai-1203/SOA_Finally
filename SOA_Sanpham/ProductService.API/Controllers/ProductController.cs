using Microsoft.AspNetCore.Mvc;
using ProductService.Contract.Interfaces;
using ProductService.Contract.Models;

namespace ProductService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        // Đã xóa IHttpClientFactory vì chuyển xuống Service rồi
        public ProductController(IProductService service)
        {
            _service = service;
        }

        private int CurrentUserId
        {
            get
            {
                if (Request.Headers.TryGetValue("UserId", out var headerValue) &&
                    int.TryParse(headerValue, out int userId))
                {
                    return userId;
                }
                return 0;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            if (CurrentUserId == 0) return Unauthorized();
            return Ok(await _service.GetAllAsync(CurrentUserId));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (CurrentUserId == 0) return Unauthorized();
            var p = await _service.GetByIdAsync(id, CurrentUserId);
            return p == null ? NotFound() : Ok(p);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (CurrentUserId == 0) return Unauthorized();

            // Gán UserId
            product.UserId = CurrentUserId;

            var created = await _service.CreateAsync(product);

            return CreatedAtAction(nameof(GetById), new { id = created.ProductId }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (CurrentUserId == 0) return Unauthorized();
            if (id != product.ProductId) return BadRequest("ID không khớp");

            var updated = await _service.UpdateAsync(id, product, CurrentUserId);
            return updated == null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (CurrentUserId == 0) return Unauthorized();

            // Gọi Service (Service sẽ tự lo việc xóa Inventory)
            var deleted = await _service.DeleteAsync(id, CurrentUserId);

            return deleted ? NoContent() : NotFound();
        }
    }
}