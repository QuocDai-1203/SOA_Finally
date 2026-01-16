using ProductService.Contract.Models;

namespace ProductService.Contract.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync(int userId);
        Task<Product?> GetByIdAsync(int id, int userId);
        Task<Product> CreateAsync(Product product);
        Task<Product?> UpdateAsync(int id, Product product, int userId);
        Task<bool> DeleteAsync(int id, int userId);
    }
}