using FluentValidation;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Validators;

public class DeliveryOrderValidator : AbstractValidator<DeliveryOrder>
{
    public DeliveryOrderValidator()
    {
        RuleFor(x => x.RestaurantId)
            .GreaterThan(0);

        RuleFor(x => x.DishIds)
            .NotEmpty()
            .Must(x => x.Count > 0)
            .WithMessage("Замовлення повинно містити хоча б одну страву.");

        RuleFor(x => x.DeliveryAddress)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(200);
    }
}