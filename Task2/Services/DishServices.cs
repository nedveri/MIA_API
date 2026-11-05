using AutoMapper;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Repositories;

namespace FoodDeliveryApi.Services;

public class DishService : IDishService
{
    private readonly IRepository<Dish> _dishes;
    private readonly IRepository<Restaurant> _restaurants;
    private readonly IMapper _mapper;

    public DishService(
        IRepository<Dish> dishes,
        IRepository<Restaurant> restaurants,
        IMapper mapper)
    {
        _dishes = dishes;
        _restaurants = restaurants;
        _mapper = mapper;
    }

    public async Task<List<DishResponseDto>> GetAllAsync() =>
        _mapper.Map<List<DishResponseDto>>(await _dishes.GetAllAsync());

    public async Task<DishResponseDto?> GetByIdAsync(string id)
    {
        var dish = await _dishes.GetByIdAsync(id);
        return dish == null ? null : _mapper.Map<DishResponseDto>(dish);
    }

    public async Task<DishResponseDto> CreateAsync(CreateDishDto dto)
    {
        if (await _restaurants.GetByIdAsync(dto.RestaurantId) == null)
            throw new InvalidOperationException("Ресторан не знайдено.");

        var dish = _mapper.Map<Dish>(dto);
        dish.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        await _dishes.CreateAsync(dish);

        return _mapper.Map<DishResponseDto>(dish);
    }

    public async Task<DishResponseDto?> UpdateAsync(
        string id, UpdateDishDto dto)
    {
        var dish = await _dishes.GetByIdAsync(id);

        if (dish == null)
            return null;

        if (await _restaurants.GetByIdAsync(dto.RestaurantId) == null)
            throw new InvalidOperationException("Ресторан не знайдено.");

        _mapper.Map(dto, dish);
        await _dishes.UpdateAsync(id, dish);

        return _mapper.Map<DishResponseDto>(dish);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (await _dishes.GetByIdAsync(id) == null)
            return false;

        await _dishes.DeleteAsync(id);
        return true;
    }
}