using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed record CreateOrderCommand(string? Pizza, int Quantity);

public interface IOrderRepository
{
    Task<Order?> FindAsync(Guid id, CancellationToken ct);
    void Add(Order order);
}

public interface IUnitOfWork
{
    Task SaveAsync(CancellationToken ct);
}

public sealed record OrderCreated(Guid Id);

public interface IOrderCreatedHandler
{
    Task HandleAsync(OrderCreated notification, CancellationToken ct);
}

public interface IOrderEvents
{
    Task PublishAsync(OrderCreated notification, CancellationToken ct);
}

