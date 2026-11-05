using AutoMapper;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Repositories;
using FoodDeliveryApi.Services;
using MongoDB.Bson;
using Moq;
using Xunit;

namespace Task2.UnitTests;

public class DeliveryOrderServiceTests
{
    private readonly Mock<IRepository<DeliveryOrder>> _orders = new();
    private readonly Mock<IRepository<Restaurant>> _restaurants = new();
    private readonly Mock<IRepository<Dish>> _dishes = new();
    private readonly Mock<IMapper> _mapper = new();

    private DeliveryOrderService CreateService() => new(
        _orders.Object,
        _restaurants.Object,
        _dishes.Object,
        _mapper.Object);

    [Fact]
    public async Task GetAverageOrderAmountAsync_WithOrders_ReturnsAverage()
    {
        var orders = new List<DeliveryOrder>
        {
            new() { TotalAmount = 100m },
            new() { TotalAmount = 200m },
            new() { TotalAmount = 300m }
        };

        _orders.Setup(x => x.GetAllAsync()).ReturnsAsync(orders);

        var result = await CreateService().GetAverageOrderAmountAsync();

        Assert.Equal(200m, result);
        _orders.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAverageOrderAmountAsync_EmptyCollection_ReturnsZero()
    {
        _orders.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<DeliveryOrder>());

        var result = await CreateService().GetAverageOrderAmountAsync();

        Assert.Equal(0m, result);
        _orders.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetOrdersTotalForPeriodAsync_ValidPeriod_ReturnsTotal()
    {
        var from = new DateTime(2026, 1, 1);
        var to = new DateTime(2026, 1, 31, 23, 59, 59);
        var orders = new List<DeliveryOrder>
        {
            new() { CreatedAt = new DateTime(2026, 1, 5), TotalAmount = 100m },
            new() { CreatedAt = new DateTime(2026, 1, 20), TotalAmount = 250m },
            new() { CreatedAt = new DateTime(2026, 2, 1), TotalAmount = 500m }
        };

        _orders.Setup(x => x.GetAllAsync()).ReturnsAsync(orders);

        var result = await CreateService().GetOrdersTotalForPeriodAsync(from, to);

        Assert.Equal(350m, result);
        _orders.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetOrdersTotalForPeriodAsync_NoOrdersInPeriod_ReturnsZero()
    {
        _orders.Setup(x => x.GetAllAsync()).ReturnsAsync(new List<DeliveryOrder>());

        var result = await CreateService().GetOrdersTotalForPeriodAsync(
            new DateTime(2026, 1, 1), new DateTime(2026, 1, 31));

        Assert.Equal(0m, result);
        _orders.Verify(x => x.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetOrdersTotalForPeriodAsync_InvalidPeriod_ThrowsArgumentException()
    {
        var from = new DateTime(2026, 2, 1);
        var to = new DateTime(2026, 1, 1);

        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().GetOrdersTotalForPeriodAsync(from, to));

        _orders.Verify(x => x.GetAllAsync(), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_ValidOrder_CreatesPendingOrder()
    {
        var restaurantId = ObjectId.GenerateNewId().ToString();
        var dishId = ObjectId.GenerateNewId().ToString();
        var restaurant = new Restaurant
        {
            Id = restaurantId,
            IsOpen = true,
            MinOrderAmount = 100m
        };
        var dish = new Dish
        {
            Id = dishId,
            RestaurantId = restaurantId,
            Name = "Pizza",
            Price = 150m,
            IsAvailable = true
        };
        DeliveryOrder? createdOrder = null;

        _restaurants.Setup(x => x.GetByIdAsync(restaurantId))
            .ReturnsAsync(restaurant);
        _dishes.Setup(x => x.GetByIdAsync(dishId))
            .ReturnsAsync(dish);
        _orders.Setup(x => x.CreateAsync(It.IsAny<DeliveryOrder>()))
            .Callback<DeliveryOrder>(order => createdOrder = order)
            .Returns(Task.CompletedTask);
        _mapper.Setup(x => x.Map<DeliveryOrderResponseDto>(It.IsAny<object>()))
            .Returns((object source) => ToResponse((DeliveryOrder)source));

        var dto = new CreateDeliveryOrderDto(
            restaurantId, new List<string> { dishId }, "Test delivery address");

        var result = await CreateService().CreateAsync(dto);

        Assert.Equal(OrderStatus.Pending.ToString(), result.Status);
        Assert.NotNull(createdOrder);
        Assert.Equal(150m, createdOrder!.DishesTotal);
        Assert.Equal(restaurantId, createdOrder.RestaurantId);

        _restaurants.Verify(x => x.GetByIdAsync(restaurantId), Times.Once);
        _dishes.Verify(x => x.GetByIdAsync(dishId), Times.Once);
        _orders.Verify(
            x => x.CreateAsync(It.Is<DeliveryOrder>(o => o.Status == OrderStatus.Pending)),
            Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ClosedRestaurant_ThrowsInvalidOperationException()
    {
        var restaurantId = ObjectId.GenerateNewId().ToString();
        _restaurants.Setup(x => x.GetByIdAsync(restaurantId))
            .ReturnsAsync(new Restaurant { Id = restaurantId, IsOpen = false });

        var dto = new CreateDeliveryOrderDto(
            restaurantId, new List<string> { ObjectId.GenerateNewId().ToString() },
            "Test delivery address");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().CreateAsync(dto));

        _dishes.Verify(x => x.GetByIdAsync(It.IsAny<string>()), Times.Never);
        _orders.Verify(x => x.CreateAsync(It.IsAny<DeliveryOrder>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_EmptyCart_ThrowsInvalidOperationException()
    {
        var restaurantId = ObjectId.GenerateNewId().ToString();
        _restaurants.Setup(x => x.GetByIdAsync(restaurantId))
            .ReturnsAsync(new Restaurant { Id = restaurantId, IsOpen = true });

        var dto = new CreateDeliveryOrderDto(
            restaurantId, new List<string>(), "Test delivery address");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().CreateAsync(dto));

        _dishes.Verify(x => x.GetByIdAsync(It.IsAny<string>()), Times.Never);
        _orders.Verify(x => x.CreateAsync(It.IsAny<DeliveryOrder>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_RestaurantDoesNotExist_ThrowsKeyNotFoundException()
    {
        var restaurantId = ObjectId.GenerateNewId().ToString();
        _restaurants.Setup(x => x.GetByIdAsync(restaurantId))
            .ReturnsAsync((Restaurant?)null);

        var dto = new CreateDeliveryOrderDto(
            restaurantId, new List<string>(), "Test delivery address");

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => CreateService().CreateAsync(dto));

        _orders.Verify(x => x.CreateAsync(It.IsAny<DeliveryOrder>()), Times.Never);
    }

    private static DeliveryOrderResponseDto ToResponse(DeliveryOrder order) => new(
        order.Id,
        order.RestaurantId,
        order.DishIds,
        order.DeliveryAddress,
        order.DishesTotal,
        order.DeliveryPrice,
        order.TotalAmount,
        order.EstimatedDeliveryMinutes,
        order.Status.ToString(),
        order.CourierId,
        order.CreatedAt,
        order.DeliveredAt,
        order.CancelledAt,
        order.CancellationCharge);
}
