using FluentValidation;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Validators;

public class DishValidator : AbstractValidator<Dish>
{
    public DishValidator()
    {
        RuleFor(x => x.RestaurantId)
            .GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100)
            .Matches(@"^[\p{L}\p{N}\s'-]+$")
            .WithMessage("Назва страви містить недопустимі символи.");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .LessThanOrEqualTo(100000);
    }
}