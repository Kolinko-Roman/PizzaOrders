using FluentValidation;
using PizzaOrders.Application;

namespace PizzaOrders.Web;

public sealed class CreateOrderValidationFilter(IValidator<CreateOrderCommand> validator) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var command = context.GetArgument<CreateOrderCommand>(0);
        var validation = await validator.ValidateAsync(command, context.HttpContext.RequestAborted);
        if (validation.IsValid) return await next(context);

        var errors = validation.Errors.GroupBy(error => error.PropertyName)
            .ToDictionary(group => group.Key, group => group.Select(error => error.ErrorMessage).ToArray());
        return Results.ValidationProblem(errors, title: "Перевірте дані замовлення");
    }
}
