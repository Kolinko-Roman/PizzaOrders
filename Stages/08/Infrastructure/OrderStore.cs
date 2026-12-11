using Microsoft.EntityFrameworkCore;
using PizzaOrders.Application;
using PizzaOrders.Domain;

namespace PizzaOrders.Infrastructure;

public sealed class OrdersDb(DbContextOptions<OrdersDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
}

public sealed class OrderRepository(OrdersDb db) : IOrderRepository
{
    public Task<Order?> FindAsync(Guid id, CancellationToken ct) =>
        db.Orders.SingleOrDefaultAsync(order => order.Id == id, ct);

    public void Add(Order order) => db.Orders.Add(order);
}

public sealed class UnitOfWork(OrdersDb db) : IUnitOfWork
{
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
