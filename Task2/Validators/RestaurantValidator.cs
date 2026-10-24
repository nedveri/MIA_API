using FluentValidation;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Validators;

public class RestaurantValidator : AbstractValidator<Restaurant>
{
    public RestaurantValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(2)
            .MaximumLength(100)
            .Matches(@"^[\p{L}\p{N}\s'-]+$")
            .WithMessage("Назва ресторану містить недопустимі символи.");

        RuleFor(x => x.Address)
            .NotEmpty()
            .MinimumLength(5)
            .MaximumLength(200);

        RuleFor(x => x.MinOrderAmount)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(100000);
    }
}