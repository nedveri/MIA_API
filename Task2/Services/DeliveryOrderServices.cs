using AutoMapper;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;
using FoodDeliveryApi.Repositories;

namespace FoodDeliveryApi.Services;

public class DeliveryOrderService : IDeliveryOrderService
{
    private readonly IRepository<DeliveryOrder> _orders;
    private readonly IRepository<Restaurant> _restaurants;
    private readonly IRepository<Dish> _dishes;
    private readonly IMapper _mapper;

    public DeliveryOrderService(
        IRepository<DeliveryOrder> orders,
        IRepository<Restaurant> restaurants,
        IRepository<Dish> dishes,
        IMapper mapper)
    {
        _orders = orders;
        _restaurants = restaurants;
        _dishes = dishes;
        _mapper = mapper;
    }

    public async Task<List<DeliveryOrderResponseDto>> GetAllAsync() =>
        _mapper.Map<List<DeliveryOrderResponseDto>>(
            await _orders.GetAllAsync());

    public async Task<decimal> GetAverageOrderAmountAsync()
    {
        var orders = await _orders.GetAllAsync();
        return orders.Count == 0 ? 0 : orders.Average(x => x.TotalAmount);
    }

    public async Task<decimal> GetOrdersTotalForPeriodAsync(DateTime from, DateTime to)
    {
        if (from > to)
            throw new ArgumentException("Початкова дата не може бути пізнішою за кінцеву.");

        var orders = await _orders.GetAllAsync();

        return orders
            .Where(x => x.CreatedAt >= from && x.CreatedAt <= to)
            .Sum(x => x.TotalAmount);
    }

    public async Task<DeliveryOrderResponseDto?> GetByIdAsync(string id)
    {
        var order = await _orders.GetByIdAsync(id);
        return order == null
            ? null
            : _mapper.Map<DeliveryOrderResponseDto>(order);
    }

    public async Task<DeliveryOrderResponseDto> CreateAsync(
        CreateDeliveryOrderDto dto)
    {
        var restaurant = await _restaurants.GetByIdAsync(dto.RestaurantId);

        if (restaurant == null)
            throw new KeyNotFoundException("Ресторан не знайдено.");

        if (!restaurant.IsOpen)
            throw new InvalidOperationException("Ресторан зачинений.");

        if (dto.DishIds.Count == 0)
            throw new InvalidOperationException("Кошик порожній.");

        var dishes = new List<Dish>();

        foreach (var dishId in dto.DishIds)
        {
            var dish = await _dishes.GetByIdAsync(dishId);

            if (dish == null)
                throw new KeyNotFoundException($"Страву {dishId} не знайдено.");

            if (dish.RestaurantId != restaurant.Id)
                throw new InvalidOperationException(
                    "Усі страви мають належати одному ресторану.");

            if (!dish.IsAvailable)
                throw new InvalidOperationException(
                    $"Страва «{dish.Name}» недоступна.");

            dishes.Add(dish);
        }

        var dishesTotal = dishes.Sum(x => x.Price);

        if (dishesTotal < restaurant.MinOrderAmount)
            throw new InvalidOperationException(
                $"Мінімальна сума замовлення: {restaurant.MinOrderAmount} грн.");

        var now = DateTime.Now;
        var time = now.TimeOfDay;

        var isPeakTime =
            (time >= new TimeSpan(12, 0, 0) &&
             time < new TimeSpan(14, 0, 0)) ||
            (time >= new TimeSpan(18, 0, 0) &&
             time < new TimeSpan(20, 30, 0));

        var deliveryPrice = dishesTotal > 800 ? 0 : 70;

        if (isPeakTime)
            deliveryPrice += 35;

        var order = new DeliveryOrder
        {
            RestaurantId = restaurant.Id,
            DishIds = dishes.Select(x => x.Id).ToList(),
            DeliveryAddress = dto.DeliveryAddress,
            DishesTotal = dishesTotal,
            DeliveryPrice = deliveryPrice,
            TotalAmount = dishesTotal + deliveryPrice,
            EstimatedDeliveryMinutes =
                40 + (isPeakTime || dishes.Count > 5 ? 20 : 0),
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        order.Id = MongoDB.Bson.ObjectId.GenerateNewId().ToString();

        await _orders.CreateAsync(order);

        return _mapper.Map<DeliveryOrderResponseDto>(order);
    }

    public async Task<DeliveryOrderResponseDto?> UpdateAsync(
        string id, UpdateDeliveryOrderDto dto)
    {
        var order = await _orders.GetByIdAsync(id);

        if (order == null)
            return null;

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException(
                "Змінювати можна лише замовлення зі статусом Pending.");

        var restaurant = await _restaurants.GetByIdAsync(dto.RestaurantId);

        if (restaurant == null)
            throw new KeyNotFoundException("Ресторан не знайдено.");

        if (!restaurant.IsOpen)
            throw new InvalidOperationException("Ресторан зачинений.");

        if (dto.DishIds.Count == 0)
            throw new InvalidOperationException("Кошик порожній.");

        var dishes = new List<Dish>();

        foreach (var dishId in dto.DishIds)
        {
            var dish = await _dishes.GetByIdAsync(dishId);

            if (dish == null)
                throw new KeyNotFoundException($"Страву {dishId} не знайдено.");

            if (dish.RestaurantId != restaurant.Id || !dish.IsAvailable)
                throw new InvalidOperationException(
                    "Страва належить іншому ресторану або недоступна.");

            dishes.Add(dish);
        }

        var total = dishes.Sum(x => x.Price);

        if (total < restaurant.MinOrderAmount)
            throw new InvalidOperationException(
                $"Мінімальна сума замовлення: {restaurant.MinOrderAmount} грн.");

        var now = DateTime.Now;
        var time = now.TimeOfDay;

        var peak =
            (time >= new TimeSpan(12, 0, 0) && time < new TimeSpan(14, 0, 0)) ||
            (time >= new TimeSpan(18, 0, 0) && time < new TimeSpan(20, 30, 0));

        var delivery = total > 800 ? 0 : 70;

        if (peak)
            delivery += 35;

        order.RestaurantId = restaurant.Id;
        order.DishIds = dishes.Select(x => x.Id).ToList();
        order.DeliveryAddress = dto.DeliveryAddress;
        order.DishesTotal = total;
        order.DeliveryPrice = delivery;
        order.TotalAmount = total + delivery;
        order.EstimatedDeliveryMinutes =
            40 + (peak || dishes.Count > 5 ? 20 : 0);

        await _orders.UpdateAsync(id, order);

        return _mapper.Map<DeliveryOrderResponseDto>(order);
    }

    public async Task<bool> DeleteAsync(string id)
    {
        var order = await _orders.GetByIdAsync(id);

        if (order == null)
            return false;

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException(
                "Видаляти можна лише замовлення зі статусом Pending.");

        await _orders.DeleteAsync(id);
        return true;
    }

    public async Task<DeliveryOrderResponseDto?> UpdateStatusAsync(
        string id, UpdateOrderStatusDto dto)
    {
        var order = await _orders.GetByIdAsync(id);

        if (order == null)
            return null;

        var valid =
            (order.Status == OrderStatus.Pending &&
             dto.NewStatus == OrderStatus.Cooking) ||
            (order.Status == OrderStatus.Cooking &&
             dto.NewStatus == OrderStatus.InTransit) ||
            (order.Status == OrderStatus.InTransit &&
             dto.NewStatus == OrderStatus.Delivered);

        if (!valid)
            throw new InvalidOperationException(
                $"Недопустимий перехід: {order.Status} → {dto.NewStatus}.");

        if (dto.NewStatus == OrderStatus.InTransit)
        {
            if (string.IsNullOrWhiteSpace(dto.CourierId) ||
                !MongoDB.Bson.ObjectId.TryParse(dto.CourierId, out _))
                throw new InvalidOperationException(
                    "Для доставки потрібен коректний ID кур'єра.");

            order.CourierId = dto.CourierId;
        }

        if (dto.NewStatus == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.UtcNow;

        order.Status = dto.NewStatus;

        await _orders.UpdateAsync(id, order);

        return _mapper.Map<DeliveryOrderResponseDto>(order);
    }

    public async Task<DeliveryOrderResponseDto?> CancelAsync(string id)
    {
        var order = await _orders.GetByIdAsync(id);

        if (order == null)
            return null;

        if (order.Status == OrderStatus.Pending)
        {
            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.UtcNow;
        }
        else if (order.Status is OrderStatus.Cooking or OrderStatus.InTransit)
        {
            order.CancellationCharge = order.TotalAmount;
            order.Status = OrderStatus.Cancelled;
            order.CancelledAt = DateTime.UtcNow;
        }
        else
        {
            throw new InvalidOperationException(
                "Це замовлення неможливо скасувати.");
        }

        await _orders.UpdateAsync(id, order);

        return _mapper.Map<DeliveryOrderResponseDto>(order);
    }
}