using ILogger_DbContext_WebAPI.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ? Add built-in logging providers
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ? Configure EF Core (using InMemory DB for testing)
builder.Services.AddDbContext<AppDbContext>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseInMemoryDatabase("ProductsDb"));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed some sample data
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//    db.Products.AddRange(
//        new() { Id = 1, Name = "Laptop", Price = 1200 },
//        new() { Id = 2, Name = "Mouse", Price = 25 },
//        new() { Id = 3, Name = "Keyboard", Price = 80 }
//    );
//    db.SaveChanges();
//}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();
