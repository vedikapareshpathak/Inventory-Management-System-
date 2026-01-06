using Inventory.Application;
using Inventory.Infrastructure;
using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models;
using Serilog;

// =======================
// CONFIGURE SERILOG
// =======================
Log.Logger = new LoggerConfiguration()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// ENABLE SERILOG
builder.Host.UseSerilog();

// =======================
// ADD SERVICES
// =======================

// Add Controllers
builder.Services.AddControllers();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Inventory Management API",
        Version = "v1"
    });
});

// Dependency Injection
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

// =======================
// MIDDLEWARE PIPELINE
// =======================

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Inventory API v1");
});

// HTTPS & Authorization
app.UseHttpsRedirection();
app.UseAuthorization();

// Map Controllers
app.MapControllers();

app.Run();
