using AutoMapper;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Repositories;

namespace FoodDeliveryApi.Services;

public class RestaurantService : IRestaurantService
{
    private readonly IRepository<Restaurant> _repository;
    private readonly IMapper _mapper;

    public RestaurantService(
        IRepository<Restaurant> repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<RestaurantResponseDto>> GetAllAsync() =>
        _mapper.Map<List<RestaurantResponseDto>>(
            await _repository.GetAllAsync());

    public async Task<RestaurantResponseDto?> GetByIdAsync(string id)
    {
        var item = await _repository.GetByIdAsync(id);
        return item == null ? null : _mapper.Map<RestaurantResponseDto>(item);
    }

    public async Task<RestaurantResponseDto> CreateAsync(CreateRestaurantDto dto)
    {
        var item = _mapper.Map<Restaurant>(dto);
        item.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();
        await _repository.CreateAsync(item);
        return _mapper.Map<RestaurantResponseDto>(item);
    }

    public async Task<RestaurantResponseDto?> UpdateAsync(
        string id, UpdateRestaurantDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);

        if (existing == null)
            return null;

        _mapper.Map(dto, existing);
        await _repository.UpdateAsync(id, existing);

        return _mapper.Map<RestaurantResponseDto>(existing);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        if (await _repository.GetByIdAsync(id) == null)
            return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}