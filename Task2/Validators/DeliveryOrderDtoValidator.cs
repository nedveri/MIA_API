using FluentValidation;
using FoodDeliveryApi.DTOs;

namespace FoodDeliveryApi.Validators;

public class DeliveryOrderDtoValidator : AbstractValidator<CreateDeliveryOrderDto>
{
    public DeliveryOrderDtoValidator()
    {
        RuleFor(x => x.RestaurantId).NotEmpty();
        RuleFor(x => x.DishIds).NotEmpty();
        RuleForEach(x => x.DishIds).NotEmpty();
        RuleFor(x => x.DeliveryAddress).NotEmpty().Length(5, 200);
    }
}