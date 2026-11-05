using FluentValidation;
using FoodDeliveryApi.DTOs;

namespace FoodDeliveryApi.Validators;

public class RestaurantDtoValidator : AbstractValidator<CreateRestaurantDto>
{
    public RestaurantDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(2, 100);
        RuleFor(x => x.Address).NotEmpty().Length(5, 200);
        RuleFor(x => x.MinOrderAmount).InclusiveBetween(0, 100000);
    }
}