using FluentValidation;
using Microsoft.EntityFrameworkCore;
using PizzaOrders.Application;
using PizzaOrders.Domain;
using PizzaOrders.Infrastructure;
using PizzaOrders.Web;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<OrdersDb>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Orders") ?? "Data Source=pizza-orders.db"));
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IOrderEvents, OrderEvents>();
builder.Services.AddScoped<IOrderCreatedHandler, OrderAudit>();
builder.Services.AddScoped<IOrderCreatedHandler, KitchenLog>();
builder.Services.AddScoped<Orders>();
builder.Services.AddScoped<IValidator<CreateOrderCommand>, CreateOrderValidator>();
builder.Services.AddSingleton<IOrderCache, MemcachedOrderCache>();

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    await scope.ServiceProvider.GetRequiredService<OrdersDb>().Database.EnsureCreatedAsync();
}

app.MapGet("/", () => Results.Redirect("/menu"));
app.MapGet("/menu", () => Results.Ok(PizzaMenu.Names));
app.MapPost("/orders", async (CreateOrderCommand command, Orders orders, CancellationToken ct) =>
{
    var order = await orders.CreateAsync(command, ct);
    return Results.Created($"/orders/{order.Id}", order);
}).AddEndpointFilter<CreateOrderValidationFilter>();
app.MapGet("/orders/{id:guid}", async (Guid id, Orders orders, CancellationToken ct) =>
{
    var order = await orders.GetAsync(id, ct);
    return order is null ? Results.NotFound() : Results.Ok(order);
});
app.MapPost("/orders/{id:guid}/confirm", async (Guid id, Orders orders, CancellationToken ct) =>
{
    var order = await orders.ConfirmAsync(id, ct);
    return order is null ? Results.NotFound() : Results.Ok(order);
});

app.Run();
