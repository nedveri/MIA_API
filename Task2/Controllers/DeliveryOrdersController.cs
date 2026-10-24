using System.Text.Json;
using FoodDeliveryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeliveryOrdersController : ControllerBase
{
    private readonly string filePath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "Data",
        "data.json");

    private JsonData LoadData()
    {
        if (!System.IO.File.Exists(filePath))
            return new JsonData();

        string json = System.IO.File.ReadAllText(filePath);

        return JsonSerializer.Deserialize<JsonData>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new JsonData();
    }

    private void SaveData(JsonData data)
    {
        string? directory = Path.GetDirectoryName(filePath);

        if (directory != null)
            Directory.CreateDirectory(directory);

        string json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions { WriteIndented = true });

        System.IO.File.WriteAllText(filePath, json);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(LoadData().DeliveryOrders);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var order = LoadData().DeliveryOrders
            .FirstOrDefault(x => x.Id == id);

        if (order == null)
            return NotFound("Замовлення не знайдено.");

        return Ok(order);
    }

    [HttpPost]
    public IActionResult Create(DeliveryOrder order)
    {
        var data = LoadData();

        var restaurant = data.Restaurants
            .FirstOrDefault(x => x.Id == order.RestaurantId);

        if (restaurant == null)
            return BadRequest("Ресторан не знайдено.");

        if (!restaurant.IsOpen)
            return BadRequest("Ресторан зачинений.");

        var dishes = new List<Dish>();

        foreach (int dishId in order.DishIds)
        {
            var dish = data.Dishes
                .FirstOrDefault(x => x.Id == dishId);

            if (dish == null)
                return BadRequest($"Страву з ID {dishId} не знайдено.");

            if (dish.RestaurantId != restaurant.Id)
                return BadRequest(
                    "Усі страви мають належати одному ресторану.");

            if (!dish.IsAvailable)
                return BadRequest(
                    $"Страва «{dish.Name}» зараз недоступна.");

            dishes.Add(dish);
        }

        decimal dishesTotal = dishes.Sum(x => x.Price);

        if (dishesTotal < restaurant.MinOrderAmount)
            return BadRequest(
                $"Мінімальна сума замовлення: {restaurant.MinOrderAmount}.");

        DateTime now = DateTime.Now;
        TimeSpan time = now.TimeOfDay;

        bool isPeakTime =
            (time >= new TimeSpan(12, 0, 0) &&
             time < new TimeSpan(14, 0, 0))
            ||
            (time >= new TimeSpan(18, 0, 0) &&
             time < new TimeSpan(20, 30, 0));

        decimal deliveryPrice = dishesTotal > 800 ? 0 : 70;

        if (isPeakTime)
            deliveryPrice += 35;

        int estimatedDeliveryMinutes = 40;

        if (isPeakTime || dishes.Count > 5)
            estimatedDeliveryMinutes += 20;

        order.Id = data.DeliveryOrders.Count == 0
            ? 1
            : data.DeliveryOrders.Max(x => x.Id) + 1;

        order.DishesTotal = dishesTotal;
        order.DeliveryPrice = deliveryPrice;
        order.TotalAmount = dishesTotal + deliveryPrice;
        order.EstimatedDeliveryMinutes = estimatedDeliveryMinutes;
        order.Status = OrderStatus.Pending;
        order.CourierId = null;
        order.CreatedAt = now;
        order.DeliveredAt = null;

        data.DeliveryOrders.Add(order);
        SaveData(data);

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            order);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, DeliveryOrder updatedOrder)
    {
        var data = LoadData();

        var order = data.DeliveryOrders
            .FirstOrDefault(x => x.Id == id);

        if (order == null)
            return NotFound("Замовлення не знайдено.");

        if (order.Status != OrderStatus.Pending)
            return BadRequest(
                "Можна змінювати лише замовлення зі статусом Pending.");

        var restaurant = data.Restaurants
            .FirstOrDefault(x => x.Id == updatedOrder.RestaurantId);

        if (restaurant == null)
            return BadRequest("Ресторан не знайдено.");

        if (!restaurant.IsOpen)
            return BadRequest("Ресторан зачинений.");

        var dishes = new List<Dish>();

        foreach (int dishId in updatedOrder.DishIds)
        {
            var dish = data.Dishes
                .FirstOrDefault(x => x.Id == dishId);

            if (dish == null)
                return BadRequest($"Страву з ID {dishId} не знайдено.");

            if (dish.RestaurantId != restaurant.Id)
                return BadRequest(
                    "Усі страви мають належати одному ресторану.");

            if (!dish.IsAvailable)
                return BadRequest(
                    $"Страва «{dish.Name}» зараз недоступна.");

            dishes.Add(dish);
        }

        decimal dishesTotal = dishes.Sum(x => x.Price);

        if (dishesTotal < restaurant.MinOrderAmount)
            return BadRequest(
                $"Мінімальна сума замовлення: {restaurant.MinOrderAmount}.");

        DateTime now = DateTime.Now;
        TimeSpan time = now.TimeOfDay;

        bool isPeakTime =
            (time >= new TimeSpan(12, 0, 0) &&
             time < new TimeSpan(14, 0, 0))
            ||
            (time >= new TimeSpan(18, 0, 0) &&
             time < new TimeSpan(20, 30, 0));

        decimal deliveryPrice = dishesTotal > 800 ? 0 : 70;

        if (isPeakTime)
            deliveryPrice += 35;

        int estimatedDeliveryMinutes = 40;

        if (isPeakTime || dishes.Count > 5)
            estimatedDeliveryMinutes += 20;

        order.RestaurantId = updatedOrder.RestaurantId;
        order.DishIds = updatedOrder.DishIds;
        order.DeliveryAddress = updatedOrder.DeliveryAddress;
        order.DishesTotal = dishesTotal;
        order.DeliveryPrice = deliveryPrice;
        order.TotalAmount = dishesTotal + deliveryPrice;
        order.EstimatedDeliveryMinutes = estimatedDeliveryMinutes;

        SaveData(data);

        return Ok(order);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = LoadData();

        var order = data.DeliveryOrders
            .FirstOrDefault(x => x.Id == id);

        if (order == null)
            return NotFound("Замовлення не знайдено.");

        if (order.Status != OrderStatus.Pending)
            return BadRequest(
                "Можна видалити лише замовлення зі статусом Pending.");

        data.DeliveryOrders.Remove(order);
        SaveData(data);

        return NoContent();
    }

    [HttpPatch("{id}/status")]
    public IActionResult UpdateStatus(
        int id,
        [FromQuery] OrderStatus newStatus,
        [FromQuery] int? courierId = null)
    {
        var data = LoadData();

        var order = data.DeliveryOrders
            .FirstOrDefault(x => x.Id == id);

        if (order == null)
            return NotFound("Замовлення не знайдено.");

        bool validTransition =
            (order.Status == OrderStatus.Pending &&
             newStatus == OrderStatus.Cooking)
            ||
            (order.Status == OrderStatus.Cooking &&
             newStatus == OrderStatus.InTransit)
            ||
            (order.Status == OrderStatus.InTransit &&
             newStatus == OrderStatus.Delivered);

        if (!validTransition)
            return BadRequest(
                $"Недопустимий перехід статусу {order.Status} → {newStatus}.");

        if (newStatus == OrderStatus.InTransit)
        {
            if (!courierId.HasValue || courierId.Value <= 0)
                return BadRequest(
                    "Для доставки потрібно вказати коректний courierId.");

            order.CourierId = courierId.Value;
        }

        if (newStatus == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.Now;

        order.Status = newStatus;

        SaveData(data);

        return Ok(order);
    }
}