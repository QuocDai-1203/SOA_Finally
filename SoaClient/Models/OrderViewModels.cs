using System.ComponentModel.DataAnnotations;

namespace SoaClientMVC.Models
{
    // 1. Dùng để hiển thị danh sách đơn hàng
    public class OrderViewModel
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public string OrderItemsJson { get; set; }

        // List convert từ JSON để hiển thị ra View
        public List<OrderItemViewModel> OrderItems { get; set; } = new List<OrderItemViewModel>();
    }

    // 2. Chi tiết từng món trong đơn
    public class OrderItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } 
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }

    // 3. Dùng để Gửi yêu cầu tạo đơn hàng lên Server
    public class CreateOrderRequest
    {
        public string CustomerId { get; set; } = "KhachLe"; // Mặc định khách lẻ
        public List<OrderItemViewModel> OrderItems { get; set; } = new List<OrderItemViewModel>();
    }
}