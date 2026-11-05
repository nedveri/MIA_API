using FoodDeliveryApi.DTOs;

namespace FoodDeliveryApi.Services;

public interface IRestaurantService
{
    Task<List<RestaurantResponseDto>> GetAllAsync();
    Task<RestaurantResponseDto?> GetByIdAsync(string id);
    Task<RestaurantResponseDto> CreateAsync(CreateRestaurantDto dto);
    Task<RestaurantResponseDto?> UpdateAsync(string id, UpdateRestaurantDto dto);
    Task<bool> DeleteAsync(string id);
}