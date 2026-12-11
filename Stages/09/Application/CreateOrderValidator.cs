using FluentValidation;
using PizzaOrders.Domain;

namespace PizzaOrders.Application;

public sealed class CreateOrderValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderValidator()
    {
        RuleFor(command => command.Pizza)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("����?�� ����� �?�.")
            .Must(name => PizzaMenu.Find(name) is not null).WithMessage("����� �?� ����� � ����.");

        RuleFor(command => command.Quantity)
            .InclusiveBetween(1, 20).WithMessage("�?��?��� ��� ��� �?� 1 �� 20.");
    }
}
