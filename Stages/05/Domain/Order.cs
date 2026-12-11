namespace PizzaOrders.Domain;

public enum OrderStatus { Pending, Confirmed }

public sealed class Order
{
    private Order() { }

    public Order(string pizza, int quantity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pizza);
        ArgumentOutOfRangeException.ThrowIfLessThan(quantity, 1);
        Id = Guid.NewGuid();
        Pizza = pizza;
        Quantity = quantity;
    }

    public Guid Id { get; private set; }
    public string Pizza { get; private set; } = "";
    public int Quantity { get; private set; }
    public OrderStatus Status { get; private set; }

    public bool Confirm()
    {
        if (Status == OrderStatus.Confirmed) return false;
        Status = OrderStatus.Confirmed;
        return true;
    }
}
