using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoaClient.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SoaClient.Controllers
{
    public class InventoryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public InventoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // Helper: Lấy Client + Token
        private HttpClient GetClient()
        {
            var client = _httpClientFactory.CreateClient("GatewayClient");
            var token = HttpContext.Session.GetString("JwtToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            return client;
        }

        // --- HELPER: LẤY DANH SÁCH SẢN PHẨM ---
        private async Task LoadProductDropdown()
        {
            var client = GetClient();
            var response = await client.GetAsync("product"); // Gọi sang ProductService

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                // Dùng ProductViewModel đã tạo để hứng data
                var products = JsonSerializer.Deserialize<List<ProductViewModel>>(content, _jsonOptions);

                // Tạo SelectList: Value=ProductId, Text=Name
                ViewBag.Products = new SelectList(products, "ProductId", "Name");
            }
            else
            {
                ViewBag.Products = new SelectList(new List<ProductViewModel>(), "ProductId", "Name");
            }
        }


        // --- 1. NHẬP KHO (GET) ---
        [HttpGet]
        public async Task<IActionResult> StockIn()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            // Load danh sách sản phẩm để hiện Dropdown
            await LoadProductDropdown();

            return View();
        }

        // --- 2. NHẬP KHO (POST) ---
        [HttpPost]
        public async Task<IActionResult> StockIn(StockAdjustmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductDropdown();
                return View(model);
            }

            var client = GetClient();

            // Gọi Gateway: POST /inventory/stock-in
            var response = await client.PostAsJsonAsync("inventory/stock-in", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = $"Nhập kho thành công {model.Amount} đơn vị.";
                // Sau khi nhập kho thành công, reset form (redirect về chính nó)
                return RedirectToAction("StockIn");
            }

            ModelState.AddModelError("", "Lỗi Server: Không thể nhập kho (Kiểm tra lại ProductID hoặc Service)");
            await LoadProductDropdown();
            return View(model);
        }
    }
}