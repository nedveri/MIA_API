namespace FoodDeliveryApi.DTOs;

public record CreateDeliveryOrderDto(
    string RestaurantId,
    List<string> DishIds,
    string DeliveryAddress);

public record UpdateDeliveryOrderDto(
    string RestaurantId,
    List<string> DishIds,
    string DeliveryAddress);

public record DeliveryOrderResponseDto(
    string Id,
    string RestaurantId,
    List<string> DishIds,
    string DeliveryAddress,
    decimal DishesTotal,
    decimal DeliveryPrice,
    decimal TotalAmount,
    int EstimatedDeliveryMinutes,
    string Status,
    string? CourierId,
    DateTime CreatedAt,
    DateTime? DeliveredAt,
    DateTime? CancelledAt,
    decimal CancellationCharge);

public record UpdateOrderStatusDto(
    FoodDeliveryApi.Models.OrderStatus NewStatus,
    string? CourierId);