namespace PizzaOrders.Domain;

public static class PizzaMenu
{
    private static readonly string[] Items = ["Margherita", "Pepperoni", "Four Cheese"];
    public static IReadOnlyList<string> Names { get; } = Array.AsReadOnly(Items);

    public static string? Find(string? name) =>
        Names.FirstOrDefault(pizza => string.Equals(pizza, name?.Trim(), StringComparison.OrdinalIgnoreCase));
}
