using Microsoft.EntityFrameworkCore;
using ProductService.Implement.Data;
using ProductService.Contract.Interfaces;
using ProductService.Implement.Services;
using LibrarySOA.Common;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<ProductDbContext>(options =>    
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddScoped<IProductService, ProductServiceImpl>();

builder.Services.AddHttpClient();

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
