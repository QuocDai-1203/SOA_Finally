using Microsoft.EntityFrameworkCore;
using SOA.OrderService.Contracts;
using SOA.OrderService.Implementation;
using SOA.OrderService.Implementation.Data;
using LibrarySOA.Common;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<OrderDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddHttpClient();

// Consul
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
app.UseAuthorization();
app.MapControllers();

// 🔹 Health check
app.MapGet("/health", () => Results.Ok("Healthy"));

// 🔹 Register Consul
app.UseConsul();

app.Run();
