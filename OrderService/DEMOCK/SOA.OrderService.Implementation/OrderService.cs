using Microsoft.EntityFrameworkCore;
using SOA.OrderService.Contracts;
using SOA.OrderService.Contracts.Models;
using SOA.OrderService.Implementation.Data;
using System.Net.Http.Json; // Cần cái này để bắn JSON
using System.Threading.Tasks;

namespace SOA.OrderService.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly OrderDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory; // Dùng để gọi Inventory Service

        public OrderService(OrderDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync(int userId)
        {
            // Chỉ lấy đơn hàng của UserId (Cửa hàng) đang đăng nhập
            return await _context.Orders
                                 .Where(o => o.UserId == userId)
                                 .OrderByDescending(o => o.OrderDate)
                                 .ToListAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int id, int userId)
        {
            return await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
        }

        public async Task<Order> CreateOrderAsync(Order newOrder)
        {
            // 1. Tính tổng tiền
            newOrder.OrderDate = DateTime.Now;
            decimal total = 0;
            if (newOrder.OrderItems != null)
            {
                foreach (var item in newOrder.OrderItems)
                {
                    total += item.Quantity * item.Price;
                }
            }
            newOrder.TotalAmount = total;
            await ReduceStockForOrder(newOrder);
            _context.Orders.Add(newOrder);
            await _context.SaveChangesAsync();
            return newOrder;
        }

        private async Task ReduceStockForOrder(Order order)
        {
            if (order.OrderItems == null || !order.OrderItems.Any()) return;

            var client = _httpClientFactory.CreateClient();
            string inventoryUrl = "https://localhost:7275/api/inventory/reduce";

            foreach (var item in order.OrderItems)
            {
                var payload = new
                {
                    ProductId = item.ProductId,
                    Amount = item.Quantity
                };

                try
                {
                    var response = await client.PostAsJsonAsync(inventoryUrl, payload);
                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Lỗi kho (SP {item.ProductId}): {errorContent}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Không thể trừ kho: {ex.Message}");
                }
            }
        }

        public async Task<bool> UpdateOrderStatusAsync(int id, string newStatus, int userId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            if (order == null) return false;

            order.Status = newStatus;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderAsync(int id, int userId)
        {
            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == id && o.UserId == userId);
            if (order == null) return false;

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}