using InventoryService.Contract.Models;

public interface IInventoryService
{
    Task<InventoryDto> GetByProductIdAsync(int productId, int userId);
    Task<InventoryDto> CreateInventoryAsync(CreateInventoryRequest request);
    Task<InventoryDto> IncreaseStockAsync(int productId, int amount, int userId);
    Task<bool> ReduceStockAsync(int productId, int amount, int userId); 
    Task DeleteInventoryAsync(int productId, int userId);
}