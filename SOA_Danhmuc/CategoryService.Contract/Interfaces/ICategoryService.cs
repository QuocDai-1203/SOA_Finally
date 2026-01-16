using CategoryService.Contract.Models;

namespace CategoryService.Contract.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllByUserAsync(int userId);
        Task<Category?> GetByIdAsync(int id, int userId);
        Task<Category> CreateAsync(Category category); // category.UserId phải được set trước khi gọi
        Task<Category?> UpdateAsync(Category category, int userId);
        Task<bool> DeleteAsync(int id, int userId);
    }
}
