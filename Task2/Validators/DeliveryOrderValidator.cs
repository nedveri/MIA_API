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
            .Must(ids => ids.All(id => id > 0))
            .WithMessage("Список страв має містити додатні ідентифікатори.");

        RuleFor(x => x.DeliveryAddress)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(200);
    }
}