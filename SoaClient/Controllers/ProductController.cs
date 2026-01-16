using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; 
using SoaClient.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SoaClient.Controllers
{
    public class ProductController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public ProductController(IHttpClientFactory httpClientFactory)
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

        // --- 1. DANH SÁCH SẢN PHẨM ---
        // --- 1. DANH SÁCH SẢN PHẨM (ĐÃ NÂNG CẤP LẤY KHO) ---
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();

            // Bước 1: Lấy danh sách sản phẩm
            var response = await client.GetAsync("product");
            var productList = new List<ProductViewModel>();

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                productList = JsonSerializer.Deserialize<List<ProductViewModel>>(content, _jsonOptions);

                // Bước 2: Lấy số lượng tồn kho cho TỪNG sản phẩm
                // (Lưu ý: Cách này hơi chậm nếu list dài, nhưng phù hợp với API hiện tại của bạn)
                foreach (var product in productList)
                {
                    try
                    {
                        // Gọi Gateway: GET /inventory/{id}
                        var invResponse = await client.GetAsync($"inventory/{product.ProductId}");
                        if (invResponse.IsSuccessStatusCode)
                        {
                            var invContent = await invResponse.Content.ReadAsStringAsync();
                            var invData = JsonSerializer.Deserialize<InventoryDto>(invContent, _jsonOptions);

                            // Gán số lượng vào ViewModel
                            product.Quantity = invData.Quantity;
                        }
                    }
                    catch
                    {
                        // Nếu lỗi kết nối kho thì cứ để Quantity = 0, không làm crash trang web
                    }
                }
            }

            return View(productList);
        }

        // --- 2. TẠO MỚI ---
        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            
            await LoadCategoryDropdown();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoryDropdown();
                return View(model);
            }

            var client = GetClient();
            // Gọi Gateway: POST /product
            var response = await client.PostAsJsonAsync("product", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Thêm sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi Server: " + response.StatusCode);
            await LoadCategoryDropdown();
            return View(model);
        }

        // --- 3. XÓA ---
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            // Gọi Gateway: DELETE /product/{id}
            var response = await client.DeleteAsync($"product/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Đã xóa sản phẩm!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa sản phẩm này.";
            }

            return RedirectToAction("Index");
        }

        // --- 4. SỬA (EDIT) ---
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();

            // 1. Gọi API lấy thông tin sản phẩm cũ
            var response = await client.GetAsync($"product/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var model = JsonSerializer.Deserialize<ProductViewModel>(content, _jsonOptions);

                // 2. Load danh mục để hiện Dropdown (quan trọng)
                await LoadCategoryDropdown();

                return View(model);
            }

            return NotFound("Không tìm thấy sản phẩm");
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoryDropdown(); // Load lại dropdown nếu lỗi validate
                return View(model);
            }

            var client = GetClient();

            // 3. Gọi API PUT để cập nhật
            var response = await client.PutAsJsonAsync($"product/{model.ProductId}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Cập nhật sản phẩm thành công!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi cập nhật: " + response.StatusCode);
            await LoadCategoryDropdown();
            return View(model);
        }

        // --- HELPER: LẤY DANH MỤC TỪ GATEWAY ---
        private async Task LoadCategoryDropdown()
        {
            var client = GetClient();
            var response = await client.GetAsync("category"); // Gọi sang CategoryService

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var categories = JsonSerializer.Deserialize<List<CategoryViewModel>>(content, _jsonOptions);

                // Tạo SelectList để View dùng: Value=CategoryId, Text=Name
                ViewBag.Categories = new SelectList(categories, "CategoryId", "Name");
            }
            else
            {
                ViewBag.Categories = new SelectList(new List<CategoryViewModel>(), "CategoryId", "Name");
            }
        }
    }
}