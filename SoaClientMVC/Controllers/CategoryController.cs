using Microsoft.AspNetCore.Mvc;
using SoaClient.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SoaClient.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // --- HÀM PHỤ: Chuẩn bị Client có kèm Token ---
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

        // --- 1. XEM DANH SÁCH (GET) ---
        public async Task<IActionResult> Index()
        {
            // Kiểm tra đăng nhập
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            // Gọi qua Gateway: /category (tương ứng GET GetAll)
            var response = await client.GetAsync("category");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<List<CategoryViewModel>>(content, _jsonOptions);
                return View(data);
            }

            // Nếu lỗi 401 (Hết hạn token) -> Cho về Login
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Logout", "Account");
            }

            return View(new List<CategoryViewModel>());
        }

        // --- 2. TẠO MỚI (CREATE) ---
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CategoryViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClient();
            // Gọi Gateway: POST /category
            var response = await client.PostAsJsonAsync("category", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Thêm danh mục thành công!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi khi gọi API: " + response.StatusCode);
            return View(model);
        }

        // --- 3. SỬA (EDIT) ---
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            // Gọi Gateway: GET /category/{id} để lấy thông tin cũ
            var response = await client.GetAsync($"category/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<CategoryViewModel>(content, _jsonOptions);
                return View(data);
            }

            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(CategoryViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClient();
            // Gọi Gateway: PUT /category/{id}
            var response = await client.PutAsJsonAsync($"category/{model.CategoryId}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Cập nhật thành công!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi cập nhật: " + response.StatusCode);
            return View(model);
        }

        // --- 4. XÓA (DELETE) ---
        // Để nhanh gọn, ta dùng luôn Action GET có confirm ở View, hoặc POST
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            // Gọi Gateway: DELETE /category/{id}
            var response = await client.DeleteAsync($"category/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Đã xóa danh mục!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa (Có thể đã hết phiên đăng nhập hoặc lỗi server)";
            }

            return RedirectToAction("Index");
        }
    }
}