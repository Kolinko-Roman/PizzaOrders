using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed class Orders(IOrderEvents events)
{
    private readonly MemoryOrderStore repository = new MemoryOrderStore();
    public async Task<Order> CreateAsync(CreateOrderCommand command, CancellationToken ct)
    {
        var pizza = PizzaMenu.Find(command.Pizza) ?? throw new ArgumentException("Unknown pizza.");
        var order = new Order(pizza, command.Quantity);
        repository.Add(order);
        Console.WriteLine($"Audit: order {order.Id} created");
        await events.PublishAsync(new OrderCreated(order.Id), ct);
        return order;
    }

    public async Task<Order?> GetAsync(Guid id, CancellationToken ct)
    {
        var order = await repository.FindAsync(id, ct);
        if (order is null) return null;

        return order;
    }

    public async Task<Order?> ConfirmAsync(Guid id, CancellationToken ct)
    {
        var order = await repository.FindAsync(id, ct);
        if (order is null) return null;

        order.Confirm();
        return order;
    }


}
