using Microsoft.AspNetCore.Mvc;
using SOA.OrderService.Contracts;
using SOA.OrderService.Contracts.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SOA.OrderService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Helper: Lấy UserId từ Header do Gateway truyền xuống
        private int CurrentUserId
        {
            get
            {
                if (Request.Headers.TryGetValue("UserId", out var headerValue) &&
                    int.TryParse(headerValue, out int userId))
                {
                    return userId;
                }
                return 0; // Trả về 0 nếu không tìm thấy
            }
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            if (CurrentUserId == 0) return Unauthorized();
            var orders = await _orderService.GetAllOrdersAsync(CurrentUserId);
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            if (CurrentUserId == 0) return Unauthorized();
            var order = await _orderService.GetOrderByIdAsync(id, CurrentUserId);

            if (order == null) return NotFound();
            return Ok(order);
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            if (CurrentUserId == 0) return Unauthorized();

            order.UserId = CurrentUserId;

            try
            {
                var createdOrder = await _orderService.CreateOrderAsync(order);
                return CreatedAtAction(nameof(GetOrder), new { id = createdOrder.Id }, createdOrder);
            }
            catch (Exception ex)
            {
                //   Nếu trừ kho lỗi, trả về BadRequest kèm thông báo
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Orders/1/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromQuery] string newStatus)
        {
            if (CurrentUserId == 0) return Unauthorized();
            if (string.IsNullOrEmpty(newStatus)) return BadRequest("Trạng thái mới không được để trống.");

            var success = await _orderService.UpdateOrderStatusAsync(id, newStatus, CurrentUserId);
            if (!success) return NotFound();

            return NoContent();
        }

        // DELETE: api/Orders/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            if (CurrentUserId == 0) return Unauthorized();
            var success = await _orderService.DeleteOrderAsync(id, CurrentUserId);
            if (!success) return NotFound();

            return NoContent();
        }
    }
}