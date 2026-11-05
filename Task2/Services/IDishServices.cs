using FoodDeliveryApi.DTOs;

namespace FoodDeliveryApi.Services;

public interface IDishService
{
    Task<List<DishResponseDto>> GetAllAsync();
    Task<DishResponseDto?> GetByIdAsync(string id);
    Task<DishResponseDto> CreateAsync(CreateDishDto dto);
    Task<DishResponseDto?> UpdateAsync(string id, UpdateDishDto dto);
    Task<bool> DeleteAsync(string id);
}