using Microsoft.AspNetCore.Mvc;
using SoaClient.Models;
using System.Text.Json; 

namespace SoaClient.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // Nếu đã đăng nhập thì đá về trang chủ (Product)
            if (HttpContext.Session.GetString("JwtToken") != null)
            {
                return RedirectToAction("Index", "Product");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                // Lấy client đã cấu hình base url: https://localhost:7294/
                var client = _httpClientFactory.CreateClient("GatewayClient");

                // Gọi API Login
                // Dựa trên Ocelot: Upstream là /user/auth/...
                // => Đường dẫn đầy đủ: https://localhost:7294/user/auth/login
                var response = await client.PostAsJsonAsync("user/auth/login", model);

                if (response.IsSuccessStatusCode)
                {
                    var responseBody = await response.Content.ReadAsStringAsync();

                    // Parse JSON (Case Insensitive để không lỗi hoa thường)
                    var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                    var result = JsonSerializer.Deserialize<LoginResponse>(responseBody, options);

                    if (result != null && !string.IsNullOrEmpty(result.Token))
                    {
                        // LƯU TOKEN VÀO SESSION
                        HttpContext.Session.SetString("JwtToken", result.Token);
                        HttpContext.Session.SetString("Username", model.Username);

                        // Đăng nhập xong chuyển sang trang Product
                        return RedirectToAction("Index", "Product");
                    }
                }

                ModelState.AddModelError("", "Đăng nhập thất bại. Sai tài khoản hoặc mật khẩu.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Không kết nối được Gateway: " + ex.Message);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                var client = _httpClientFactory.CreateClient("GatewayClient");

                // Gọi API Gateway: POST /user/auth/register
                var response = await client.PostAsJsonAsync("user/auth/register", model);

                if (response.IsSuccessStatusCode)
                {
                    // Đăng ký thành công -> Thông báo và chuyển về trang Login
                    TempData["SuccessMessage"] = "Đăng ký thành công! Mời bạn đăng nhập.";
                    return RedirectToAction("Login");
                }
                else
                {
                    // Đăng ký thất bại -> Đọc lỗi từ API trả về (ví dụ: Username đã tồn tại)
                    var errorContent = await response.Content.ReadAsStringAsync();

                    // API của bạn trả về JSON lỗi dạng: { "message": "Username đã tồn tại" }
                    // Ta sẽ parse lấy message hoặc hiện nguyên chuỗi nếu lười parse
                    ModelState.AddModelError("", "Đăng ký thất bại: " + errorContent);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi kết nối: " + ex.Message);
            }

            return View(model);
        }
    }
}