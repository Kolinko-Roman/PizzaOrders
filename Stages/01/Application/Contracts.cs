using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed record CreateOrderCommand(string? Pizza, int Quantity);

public interface IOrderStore
{
    Task<Order?> FindAsync(Guid id, CancellationToken ct);
    void Add(Order order);
}


