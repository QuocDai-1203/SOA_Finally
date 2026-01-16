using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoaClientMVC.Models;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Linq;
using SoaClient.Models;

namespace SoaClientMVC.Controllers
{
    public class OrderController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly JsonSerializerOptions _jsonOptions;

        public OrderController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        private HttpClient GetClient()
        {
            var client = _httpClientFactory.CreateClient("GatewayClient");
            var token = HttpContext.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public async Task<IActionResult> Index(string fromDate, string toDate, string searchProduct)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");

            var client = GetClient();

            // A. LẤY DANH SÁCH SẢN PHẨM (Cho Dropdown)
            var productResponse = await client.GetAsync("product");
            if (productResponse.IsSuccessStatusCode)
            {
                var prodContent = await productResponse.Content.ReadAsStringAsync();
                var products = JsonSerializer.Deserialize<List<ProductViewModel>>(prodContent, _jsonOptions);
                ViewBag.ProductList = new SelectList(products, "ProductId", "Name", searchProduct);
            }
            else
            {
                ViewBag.ProductList = new SelectList(new List<ProductViewModel>(), "ProductId", "Name");
            }

            // B. XỬ LÝ NGÀY THÁNG (Mặc định 3 ngày nếu không chọn)
            DateTime startDate, endDate;
            if (string.IsNullOrEmpty(fromDate)) startDate = DateTime.Today.AddDays(-3);
            else DateTime.TryParse(fromDate, out startDate);

            if (string.IsNullOrEmpty(toDate)) endDate = DateTime.Today;
            else DateTime.TryParse(toDate, out endDate);

            endDate = endDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

            // C. LẤY DỮ LIỆU
            var response = await client.GetAsync("order");
            List<OrderViewModel> filteredOrders = new List<OrderViewModel>();
            List<string> chartLabels = new List<string>();
            List<decimal> chartValues = new List<decimal>();

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var allOrders = JsonSerializer.Deserialize<List<OrderViewModel>>(content, _jsonOptions);

                // Parse OrderItems
                foreach (var order in allOrders)
                {
                    if (!string.IsNullOrEmpty(order.OrderItemsJson))
                    {
                        try { order.OrderItems = JsonSerializer.Deserialize<List<OrderItemViewModel>>(order.OrderItemsJson, _jsonOptions); } catch { }
                    }
                }

                // --- BƯỚC 1: LỌC DANH SÁCH ĐỂ HIỂN THỊ BẢNG ---
                var query = allOrders.AsQueryable();

                // Nếu chọn sản phẩm, chỉ lấy những đơn hàng CÓ CHỨA sản phẩm đó
                if (!string.IsNullOrEmpty(searchProduct))
                {
                    query = query.Where(o => o.OrderItems != null && o.OrderItems.Any(i => i.ProductId.ToString() == searchProduct));
                }

                // Lọc theo ngày cho bảng danh sách
                filteredOrders = query
                    .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();

                // --- BƯỚC 2 & 3: TÍNH TOÁN BIỂU ĐỒ (LOGIC MỚI) ---
                // Chạy vòng lặp từng ngày để biểu đồ liền mạch
                for (var day = startDate.Date; day <= endDate.Date; day = day.AddDays(1))
                {
                    chartLabels.Add(day.ToString("dd/MM"));

                    // Lấy các đơn hàng trong ngày 'day' (đã lọc ID sản phẩm ở step 1 rồi)
                    var ordersInDay = query.Where(o => o.OrderDate.Date == day).ToList();

                    decimal dailyTotal = 0;

                    if (string.IsNullOrEmpty(searchProduct))
                    {
                        // TRƯỜNG HỢP 1: Không chọn sản phẩm => Tính tổng giá trị đơn hàng
                        dailyTotal = ordersInDay.Sum(o => o.TotalAmount);
                    }
                    else
                    {
                        // TRƯỜNG HỢP 2: Có chọn sản phẩm => Chỉ cộng tiền của sản phẩm đó
                        foreach (var order in ordersInDay)
                        {
                            if (order.OrderItems != null)
                            {
                                // Tìm những dòng item khớp ID sản phẩm đang chọn
                                var targetItems = order.OrderItems.Where(i => i.ProductId.ToString() == searchProduct);

                                // Cộng dồn: Số lượng * Giá
                                // Lưu ý: Model OrderItemViewModel cần có field Price
                                dailyTotal += targetItems.Sum(i => i.Quantity * i.Price);
                            }
                        }
                    }

                    chartValues.Add(dailyTotal);
                }

                ViewBag.ChartLabels = JsonSerializer.Serialize(chartLabels);
                ViewBag.ChartValues = JsonSerializer.Serialize(chartValues);
                ViewBag.FromDate = startDate.ToString("yyyy-MM-dd");
                ViewBag.ToDate = endDate.Date.ToString("yyyy-MM-dd");
            }
            else
            {
                // Xử lý khi lỗi gọi API Order
                filteredOrders = new List<OrderViewModel>();
            }

            return View(filteredOrders);
        }

        // --- CÁC ACTION CREATE KHÔNG ĐỔI ---
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return RedirectToAction("Login", "Account");
            var client = GetClient();
            var response = await client.GetAsync("product");
            var productList = new List<ProductViewModel>();
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                productList = JsonSerializer.Deserialize<List<ProductViewModel>>(content, _jsonOptions);
                foreach (var product in productList)
                {
                    try
                    {
                        var invResponse = await client.GetAsync($"inventory/{product.ProductId}");
                        if (invResponse.IsSuccessStatusCode)
                        {
                            var invContent = await invResponse.Content.ReadAsStringAsync();
                            var invData = JsonSerializer.Deserialize<InventoryDto>(invContent, _jsonOptions);
                            product.Quantity = invData.Quantity;
                        }
                    }
                    catch { product.Quantity = 0; }
                }
            }
            ViewBag.ProductList = productList;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
        {
            if (HttpContext.Session.GetString("JwtToken") == null) return Json(new { success = false, message = "Hết phiên." });
            if (request == null || request.OrderItems == null || !request.OrderItems.Any()) return Json(new { success = false, message = "Giỏ hàng trống!" });
            var client = GetClient();
            try
            {
                var response = await client.PostAsJsonAsync("order", request);
                if (response.IsSuccessStatusCode) return Json(new { success = true, message = "Thành công!" });
                return Json(new { success = false, message = "Lỗi: " + await response.Content.ReadAsStringAsync() });
            }
            catch (Exception ex) { return Json(new { success = false, message = "Lỗi: " + ex.Message }); }
        }
    }
}