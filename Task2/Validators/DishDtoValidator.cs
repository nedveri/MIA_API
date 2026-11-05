using FluentValidation;
using FoodDeliveryApi.DTOs;

namespace FoodDeliveryApi.Validators;

public class DishDtoValidator : AbstractValidator<CreateDishDto>
{
    public DishDtoValidator()
    {
        RuleFor(x => x.RestaurantId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().Length(2, 100);
        RuleFor(x => x.Price).InclusiveBetween(0.01m, 100000m);
    }
}