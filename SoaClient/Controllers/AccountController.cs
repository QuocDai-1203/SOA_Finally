using Microsoft.AspNetCore.Mvc;
using SoaClient.Models;
using System.Text.Json; // Dùng thư viện chuẩn của .NET 8

namespace SoaClient.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        // Inject IHttpClientFactory đã khai báo ở Program.cs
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
                var client = _httpClientFactory.CreateClient("GatewayClient");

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
                    
                    var errorContent = await response.Content.ReadAsStringAsync();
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