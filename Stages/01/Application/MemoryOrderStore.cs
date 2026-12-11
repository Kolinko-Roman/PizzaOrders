using System.Collections.Concurrent;
using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed class MemoryOrderStore : IOrderStore
{
    private static readonly ConcurrentDictionary<Guid, Order> Orders = new();

    public Task<Order?> FindAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(Orders.GetValueOrDefault(id));

    public void Add(Order order) => Orders.TryAdd(order.Id, order);
}
