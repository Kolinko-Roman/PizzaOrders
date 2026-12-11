using FluentValidation;
using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(command => command.Pizza)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Вкажіть назву піци.")
            .Must(name => PizzaMenu.Find(name) is not null).WithMessage("Такої піци немає в меню.");

        RuleFor(command => command.Quantity)
            .InclusiveBetween(1, 20).WithMessage("Кількість має бути від 1 до 20.");
    }
}
