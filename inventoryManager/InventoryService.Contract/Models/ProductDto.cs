using System;

namespace InventoryService.Contract.Models
{
    public class InventoryItem
    {
        public int Id { get; set; }       // ID tự tăng của bảng kho
        public int UserId { get; set; }
        public int ProductId { get; set; }    // ID tham chiếu sang ProductService
        public int Quantity { get; set; }     // Số lượng tồn
        public DateTime LastUpdated { get; set; }
    }

    public class InventoryDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class CreateInventoryRequest
    {
        public int ProductId { get; set; }

        public int UserId { get; set; }
        public int InitialQuantity { get; set; } = 0;
    }

    public class StockAdjustmentRequest
    {
        public int ProductId { get; set; }
        public int Amount { get; set; }
    }
}