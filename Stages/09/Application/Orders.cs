using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed class Orders(IOrderRepository repository, IUnitOfWork unitOfWork, IOrderEvents events, IOrderCache cache)
{
    public async Task<OrderDto> CreateAsync(CreateOrderCommand command, CancellationToken ct)
    {
        var pizza = PizzaMenu.Find(command.Pizza) ?? throw new ArgumentException("Unknown pizza.");
        var order = new Order(pizza, command.Quantity);
        repository.Add(order);
        await unitOfWork.SaveAsync(ct);
        await events.PublishAsync(new OrderCreated(order.Id), ct);
        return Map(order);
    }

    public async Task<OrderDto?> GetAsync(Guid id, CancellationToken ct)
    {
        var cached = await cache.GetAsync(id, ct);
        if (cached is not null) return cached;

        var order = await repository.FindAsync(id, ct);
        if (order is null) return null;

        var response = Map(order);
        await cache.SetAsync(response, ct);
        return response;
    }

    public async Task<OrderDto?> ConfirmAsync(Guid id, CancellationToken ct)
    {
        var order = await repository.FindAsync(id, ct);
        if (order is null) return null;

        if (order.Confirm()) await unitOfWork.SaveAsync(ct);
        await cache.RemoveAsync(id, CancellationToken.None);
        return Map(order);
    }

    private static OrderDto Map(Order order) =>
        new(order.Id, order.Pizza, order.Quantity, order.Status.ToString());
}
