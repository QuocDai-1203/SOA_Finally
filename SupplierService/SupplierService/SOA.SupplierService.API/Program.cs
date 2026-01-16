using Microsoft.EntityFrameworkCore;
using SOA.SupplierService.Contracts;
using SOA.SupplierService.Implementation;
using SOA.SupplierService.Implementation.Data;
using LibrarySOA.Common;

var builder = WebApplication.CreateBuilder(args);

// 1. DbContext
builder.Services.AddDbContext<SupplierDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SupplierConnection")));

// --- ĐÃ XÓA PHẦN JWT AUTHENTICATION ---
// Vì Gateway đã xác thực rồi.

// 2. DI
builder.Services.AddScoped<ISupplierService, SupplierService>();

// 3. Consul
builder.Services.AddConsulConfig(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// app.UseAuthentication(); -> XÓA
app.UseAuthorization(); // Có thể giữ hoặc bỏ tùy ý

app.MapControllers();
app.MapGet("/health", () => Results.Ok("Healthy"));
app.UseConsul();

// Auto Migration (Optional)
// using (var scope = app.Services.CreateScope())
// {
//     var context = scope.ServiceProvider.GetRequiredService<SupplierDbContext>();
//     context.Database.Migrate();
// }

app.Run();