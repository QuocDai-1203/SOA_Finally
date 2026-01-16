using InventoryService.Contract.Models; 
using InventoryService.Implement.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace InventoryService.Implement.Services
{
    public class InventoryServiceImpl : IInventoryService
    {
        private readonly InventoryDbContext _context;

        public InventoryServiceImpl(InventoryDbContext context) => _context = context;

        public async Task<InventoryDto> GetByProductIdAsync(int productId, int userId)
        {
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.UserId == userId);

            if (item == null) return null;

            return new InventoryDto
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                LastUpdated = item.LastUpdated
            };
        }

        public async Task<InventoryDto> CreateInventoryAsync(CreateInventoryRequest request)
        {
            var existing = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ProductId == request.ProductId);

            if (existing != null)
                throw new Exception($"Kho cho ProductId {request.ProductId} đã tồn tại.");

            var newItem = new InventoryItem
            {
                UserId = request.UserId, 
                ProductId = request.ProductId,
                Quantity = request.InitialQuantity,
                LastUpdated = DateTime.UtcNow
            };

            _context.InventoryItems.Add(newItem);
            await _context.SaveChangesAsync();

            return new InventoryDto
            {
                ProductId = newItem.ProductId,
                Quantity = newItem.Quantity,
                LastUpdated = newItem.LastUpdated
            };
        }

        public async Task<InventoryDto> IncreaseStockAsync(int productId, int amount, int userId)
        {
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.UserId == userId);

            if (item == null) throw new Exception("Không tìm thấy kho hoặc không có quyền");

            item.Quantity += amount;
            item.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new InventoryDto
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                LastUpdated = item.LastUpdated
            };
        }

        public async Task<bool> ReduceStockAsync(int productId, int amount, int userId)
        {
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ProductId == productId);

    

            if (item == null) throw new Exception("Sản phẩm chưa được quản lý kho");

            if (item.Quantity < amount) return false;

            item.Quantity -= amount;
            item.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task DeleteInventoryAsync(int productId, int userId)
        {
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ProductId == productId && x.UserId == userId);

            if (item != null)
            {
                _context.InventoryItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}