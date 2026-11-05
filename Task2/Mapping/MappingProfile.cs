using AutoMapper;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<CreateRestaurantDto, Restaurant>();
        CreateMap<UpdateRestaurantDto, Restaurant>();
        CreateMap<Restaurant, RestaurantResponseDto>();

        CreateMap<CreateDishDto, Dish>();
        CreateMap<UpdateDishDto, Dish>();
        CreateMap<Dish, DishResponseDto>();

        CreateMap<CreateDeliveryOrderDto, DeliveryOrder>();
        CreateMap<UpdateDeliveryOrderDto, DeliveryOrder>();
        CreateMap<DeliveryOrder, DeliveryOrderResponseDto>()
            .ForMember(
                destination => destination.Status,
                options => options.MapFrom(source => source.Status.ToString()));
    }
}