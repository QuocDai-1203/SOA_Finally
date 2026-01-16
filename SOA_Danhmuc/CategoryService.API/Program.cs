using CategoryService.Contract.Interfaces;
using CategoryService.Implement.Data; 
using CategoryService.Implement.Services;
using LibrarySOA.Common;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//  Database Context
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("CategoryService.Implement")
    ));
builder.Services.AddScoped<ICategoryService, CategoryServiceImpl>();

//  Consul & API Setup
builder.Services.AddConsulConfig(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Pipeline Configuration
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

// Health check 
app.MapGet("/health", () => Results.Ok("Healthy"));

// Kích hoạt Consul
app.UseConsul();

app.Run();