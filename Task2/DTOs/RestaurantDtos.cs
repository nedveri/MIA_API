namespace FoodDeliveryApi.DTOs;

public record CreateRestaurantDto(
    string Name,
    string Address,
    bool IsOpen,
    decimal MinOrderAmount);

public record UpdateRestaurantDto(
    string Name,
    string Address,
    bool IsOpen,
    decimal MinOrderAmount);

public record RestaurantResponseDto(
    string Id,
    string Name,
    string Address,
    bool IsOpen,
    decimal MinOrderAmount);