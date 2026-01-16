using Microsoft.AspNetCore.Mvc;
using SoaClient.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace SoaClient.Controllers
{
    public class SupplierController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public SupplierController(IHttpClientFactory httpClientFactory)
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

        // 1. DANH SÁCH
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            // Gọi Gateway: /supplier
            var response = await client.GetAsync("supplier");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<List<SupplierViewModel>>(content, _jsonOptions);
                return View(data);
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Logout", "Account");
            }

            return View(new List<SupplierViewModel>());
        }

        // 2. TẠO MỚI
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(SupplierViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClient();
            var response = await client.PostAsJsonAsync("supplier", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Thêm nhà cung cấp thành công!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi Server: " + response.StatusCode);
            return View(model);
        }

        // 3. CẬP NHẬT
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            var response = await client.GetAsync($"supplier/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var data = JsonSerializer.Deserialize<SupplierViewModel>(content, _jsonOptions);
                return View(data);
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<IActionResult> Edit(SupplierViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var client = GetClient();
            var response = await client.PutAsJsonAsync($"supplier/{model.Id}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Cập nhật thành công!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Lỗi cập nhật: " + response.StatusCode);
            return View(model);
        }

        // 4. XÓA
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();
            var response = await client.DeleteAsync($"supplier/{id}");

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Đã xóa nhà cung cấp!";
            }
            else
            {
                TempData["Error"] = "Không thể xóa (Lỗi quyền hạn hoặc Server)";
            }

            return RedirectToAction("Index");
        }
    }
}