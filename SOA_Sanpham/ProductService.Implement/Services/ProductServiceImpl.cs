using ProductService.Contract.Interfaces;
using ProductService.Contract.Models;
using ProductService.Implement.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json; // Cần dòng này để dùng PostAsJsonAsync

namespace ProductService.Implement.Services
{
    public class ProductServiceImpl : IProductService
    {
        private readonly ProductDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory; // Thêm cái này để gọi Inventory

        public ProductServiceImpl(ProductDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IEnumerable<Product>> GetAllAsync(int userId)
        {
            return await _context.Products
                                 .Where(p => p.UserId == userId)
                                 .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id, int userId)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null || p.UserId != userId) return null;
            return p;
        }

        // TẠO SẢN PHẨM + TẠO KHO 
        public async Task<Product> CreateAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _ = CreateInventoryForProduct(product.ProductId, product.UserId);

            return product;
        }

        //   XÓA SẢN PHẨM + XÓA KHO 
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null || p.UserId != userId) return false;

            // 1. Xóa trong DB Product
            _context.Products.Remove(p);
            await _context.SaveChangesAsync();

            // 2. Gọi Inventory để xóa kho
            _ = DeleteInventoryForProduct(id, userId);

            return true;
        }

        public async Task<Product?> UpdateAsync(int id, Product product, int userId)
        {
            var p = await _context.Products.FindAsync(id);
            if (p == null || p.UserId != userId) return null;

            p.Name = product.Name;
            p.Description = product.Description;
            p.Price = product.Price;
            p.CategoryId = product.CategoryId;

            await _context.SaveChangesAsync();
            return p;
        }

        // CÁC HÀM PRIVATE GỌI SANG INVENTORY 

        private async Task CreateInventoryForProduct(int productId, int userId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                string inventoryUrl = "https://localhost:7275/api/inventory";

                var payload = new
                {
                    UserId = userId,
                    ProductId = productId,
                    InitialQuantity = 0
                };

                await client.PostAsJsonAsync(inventoryUrl, payload);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Tạo kho thất bại cho Product {productId}: {ex.Message}");
            }
        }

        private async Task DeleteInventoryForProduct(int productId, int userId)
        {
            try
            {
                var client = _httpClientFactory.CreateClient();
                string inventoryUrl = $"https://localhost:7275/api/inventory/{productId}";

 
                client.DefaultRequestHeaders.Add("UserId", userId.ToString());

                await client.DeleteAsync(inventoryUrl);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WARNING] Xóa kho thất bại cho Product {productId}: {ex.Message}");
            }
        }
    }
}