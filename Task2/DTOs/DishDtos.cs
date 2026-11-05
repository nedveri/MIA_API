namespace FoodDeliveryApi.DTOs;

public record CreateDishDto(
    string RestaurantId,
    string Name,
    decimal Price,
    bool IsAvailable);

public record UpdateDishDto(
    string RestaurantId,
    string Name,
    decimal Price,
    bool IsAvailable);

public record DishResponseDto(
    string Id,
    string RestaurantId,
    string Name,
    decimal Price,
    bool IsAvailable);