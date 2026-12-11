using Microsoft.Extensions.Logging;
using PizzaOrders.Application;

namespace PizzaOrders.Infrastructure;

public sealed class OrderEvents(IEnumerable<IOrderCreatedHandler> handlers, ILogger<OrderEvents> logger) : IOrderEvents
{
    public async Task PublishAsync(OrderCreated notification, CancellationToken ct)
    {
        foreach (var handler in handlers)
        {
            try
            {
                await handler.HandleAsync(notification, ct);
            }
            catch (Exception error) when (error is not OperationCanceledException)
            {
                logger.LogError(error, "Order {OrderId} event handler failed", notification.Id);
            }
        }
    }
}

public sealed class OrderAudit(ILogger<OrderAudit> logger) : IOrderCreatedHandler
{
    public Task HandleAsync(OrderCreated notification, CancellationToken ct)
    {
        logger.LogInformation("Audit: order {OrderId} created", notification.Id);
        return Task.CompletedTask;
    }
}

public sealed class KitchenLog(ILogger<KitchenLog> logger) : IOrderCreatedHandler
{
    public Task HandleAsync(OrderCreated notification, CancellationToken ct)
    {
        logger.LogInformation("Kitchen demo: received order {OrderId}", notification.Id);
        return Task.CompletedTask;
    }
}
