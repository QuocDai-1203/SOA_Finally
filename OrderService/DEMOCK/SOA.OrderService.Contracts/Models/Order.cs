using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json; // Dùng thư viện có sẵn của .NET

namespace SOA.OrderService.Contracts.Models
{
    public class Order
    {
        public int Id { get; set; }
        public String CustomerId { get; set; }
        public int UserId { get; set; } 
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        // Cột này sẽ lưu xuống SQL dưới dạng text dài
        // VD: '[{"ProductId":1,"Quantity":2,"Price":100}, {"ProductId":5,"Quantity":1,"Price":50}]'
        public string OrderItemsJson { get; set; }

        
        [NotMapped]
        public List<OrderItemDto> OrderItems
        {
            get => string.IsNullOrEmpty(OrderItemsJson)
                   ? new List<OrderItemDto>()
                   : JsonSerializer.Deserialize<List<OrderItemDto>>(OrderItemsJson);
            set => OrderItemsJson = JsonSerializer.Serialize(value);
        }
    }

   
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}