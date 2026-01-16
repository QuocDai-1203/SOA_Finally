using CategoryService.Contract.Interfaces;
using CategoryService.Contract.Models;
using CategoryService.Implement.Data;
using Microsoft.EntityFrameworkCore;

namespace CategoryService.Implement.Services
{
    public class CategoryServiceImpl : ICategoryService
    {
        private readonly AppDbContext _context;
        public CategoryServiceImpl(AppDbContext context) => _context = context;

        // Lấy tất cả của 1 user
        public Task<List<Category>> GetAllByUserAsync(int userId) =>
            _context.Categories.Where(c => c.UserId == userId).ToListAsync();

        // Lấy 1 category
        public Task<Category?> GetByIdAsync(int id, int userId) =>
            _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && c.UserId == userId);

        // Tạo (client đã gán UserId trước khi gọi)
        public async Task<Category> CreateAsync(Category category)
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        // Cập nhật — chỉ khi thuộc user đó
        public async Task<Category?> UpdateAsync(Category category, int userId)
        {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == category.CategoryId && c.UserId == userId);
            if (existing == null) return null;

            existing.Name = category.Name;
            existing.Description = category.Description;
            await _context.SaveChangesAsync();
            return existing;
        }

        // Xóa — chỉ khi thuộc user đó
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == id && c.UserId == userId);
            if (existing == null) return false;

            _context.Categories.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
