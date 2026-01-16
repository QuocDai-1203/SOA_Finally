using InventoryService.Implement.Data;
using InventoryService.Implement.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using LibrarySOA.Common; // Đảm bảo đã add reference thư viện này

var builder = WebApplication.CreateBuilder(args);

// 1. DbContext
builder.Services.AddDbContext<InventoryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("InventoryDb")));

// --- ĐÃ XÓA PHẦN CẤU HÌNH JWT TẠI ĐÂY ---
// Vì Gateway đã xác thực rồi, Service này coi như tin tưởng request từ Gateway.

// 2. Dependency Injection
builder.Services.AddScoped<IInventoryService, InventoryServiceImpl>();

// 3. Consul (Service Discovery)
builder.Services.AddConsulConfig(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "InventoryService API", Version = "v1" });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- ĐÃ XÓA app.UseAuthentication() ---

// Vẫn giữ Authorization để lỡ sau này có logic phân quyền nội bộ (nếu không cần cũng có thể bỏ)
app.UseAuthorization();

app.MapControllers();

// 🔹 Health check (Consul sẽ gọi vào đây)
app.MapGet("/health", () => Results.Ok("Healthy"));

// 🔹 Kích hoạt Consul
app.UseConsul();

app.Run();