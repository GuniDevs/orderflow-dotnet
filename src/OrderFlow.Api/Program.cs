using OrderFlow.Api.Middleware;
using OrderFlow.Application.Abstractions;
using OrderFlow.Application.Pricing;
using OrderFlow.Application.Services;
using OrderFlow.Infrastructure;
using OrderFlow.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton(new Database(builder.Configuration.GetConnectionString("OrderFlow") ?? "Data Source=orderflow.db"));
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<IShipmentRepository, ShipmentRepository>();
builder.Services.AddSingleton<IDiscountRule, LoyaltyDiscount>();
builder.Services.AddSingleton<IDiscountRule, BulkDiscount>();
builder.Services.AddSingleton<IDiscountRule, CouponDiscount>();
builder.Services.AddSingleton<PricingService>();
builder.Services.AddScoped<CatalogService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<ReportService>();

var app = builder.Build();
await app.Services.GetRequiredService<Database>().InitialiseAsync();

app.UseMiddleware<ErrorMiddleware>();
app.UseMiddleware<ApiKeyMiddleware>();
app.MapGet("/healthz", () => Results.Ok(new { status = "ok" }));
app.MapControllers();
app.Run();
