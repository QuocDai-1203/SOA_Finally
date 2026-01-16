using Microsoft.AspNetCore.Mvc;
using InventoryService.Contract.Models;

namespace InventoryService.Api.Controllers
{
    [Route("api/inventory")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _service;
        public InventoryController(IInventoryService service) => _service = service;

        // Helper lấy ID từ Header (Do Gateway bơm vào)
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

        // GET: api/inventory/{productId}
        [HttpGet("{productId}")]
        public async Task<IActionResult> Get(int productId)
        {
            if (CurrentUserId == 0) return Unauthorized();
            var stock = await _service.GetByProductIdAsync(productId, CurrentUserId);
            return stock == null ? NotFound("Không tìm thấy kho hoặc bạn không có quyền") : Ok(stock);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateInventoryRequest req)
        {
            try
            {
                if (req.UserId == 0) req.UserId = CurrentUserId;
                return Ok(await _service.CreateInventoryAsync(req));
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message); 
            }
        }

        // POST: api/inventory/stock-in (Nhập kho - Chủ shop làm)
        [HttpPost("stock-in")]
        public async Task<IActionResult> StockIn([FromBody] StockAdjustmentRequest req)
        {
            if (CurrentUserId == 0) return Unauthorized();
            return Ok(await _service.IncreaseStockAsync(req.ProductId, req.Amount, CurrentUserId));
        }

        // POST: api/inventory/reduce (Trừ kho - OrderService làm hoặc Chủ shop làm)
        // Lưu ý: Nếu OrderService gọi, nó cần truyền UserId của người bán vào Header hoặc Body
        [HttpPost("reduce")]
        public async Task<IActionResult> ReduceStock([FromBody] StockAdjustmentRequest req)
        {
            try
            {
                // Ở đây tạm thời lấy CurrentUserId (Giả sử Gateway đã forward đúng ID người bán)
                // Hoặc trong thực tế OrderService sẽ phải handle việc này kỹ hơn
                var userId = CurrentUserId;

                var result = await _service.ReduceStockAsync(req.ProductId, req.Amount, userId);
                if (!result) return BadRequest("Số lượng tồn kho không đủ!");
                return Ok(new { Message = "Trừ kho thành công" });
            }
            catch (System.Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{productId}")]
        public async Task<IActionResult> Delete(int productId)
        {
            if (CurrentUserId == 0) return Unauthorized();
            await _service.DeleteInventoryAsync(productId, CurrentUserId);
            return NoContent();
        }
    }
}