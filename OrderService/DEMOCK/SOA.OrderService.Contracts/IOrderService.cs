using System.Collections.Generic;
using System.Threading.Tasks;
using SOA.OrderService.Contracts.Models;

namespace SOA.OrderService.Contracts
{
    public interface IOrderService
    {
        // Lấy đơn hàng của 1 cửa hàng cụ thể
        Task<IEnumerable<Order>> GetAllOrdersAsync(int userId);

        // Lấy chi tiết đơn (phải đúng chủ sở hữu)
        Task<Order> GetOrderByIdAsync(int id, int userId);

        // Tạo đơn hàng (UserId đã nằm trong object Order)
        Task<Order> CreateOrderAsync(Order order);

        // Cập nhật trạng thái (phải đúng chủ sở hữu)
        Task<bool> UpdateOrderStatusAsync(int id, string newStatus, int userId);

        // Xóa đơn (phải đúng chủ sở hữu)
        Task<bool> DeleteOrderAsync(int id, int userId);
    }
}