using System.Text.Json;
using FoodDeliveryApi.Models;
using FluentValidation;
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
        var json = System.IO.File.ReadAllText(filePath);
        return JsonSerializer.Deserialize<JsonData>(json)
        ?? new JsonData();
    }
    private void SaveData(JsonData data)
    {
        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
        {
            WriteIndented = true
        });
        System.IO.File.WriteAllText(filePath, json);
    }
    [HttpGet]
    public IActionResult GetAll()
    {
        var data = LoadData();
        return Ok(data.DeliveryOrders);
    }
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = LoadData();
        var order = data.DeliveryOrders
        .FirstOrDefault(x => x.Id == id);
        if (order == null)
            return NotFound("Замовлення не знайдено.");
        return Ok(order);
    }
    [HttpPost]
    public IActionResult Create(
    DeliveryOrder order,
    [FromServices] IValidator<DeliveryOrder> validator)
    {
        var validation = validator.Validate(order);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);
        var data = LoadData();
    var restaurant = data.Restaurants
    .FirstOrDefault(x => x.Id == order.RestaurantId);
        if (restaurant == null)
            return BadRequest("Ресторан не існує.");
        if (!restaurant.IsOpen)
            return BadRequest("Ресторан зараз закритий.");
        var dishes = data.Dishes
        .Where(x => order.DishIds.Contains(x.Id))
        .ToList();
        if (dishes.Count != order.DishIds.Count)
            return BadRequest("Одна або декілька страв не існують.");
        if (dishes.Any(x => x.RestaurantId != order.RestaurantId))
            return BadRequest(
            "Усі страви повинні належати одному ресторану.");
        if (dishes.Any(x => !x.IsAvailable))
            return BadRequest(
            "Одна або декілька страв недоступні.");
        order.DishesTotal = dishes.Sum(x => x.Price);
        if (order.DishesTotal < restaurant.MinOrderAmount)
            return BadRequest(
            $"Мінімальна сума замовлення: {restaurant.MinOrderAmount} грн.");
        var currentTime = DateTime.Now.TimeOfDay;
        bool isPeak =
        (currentTime >= new TimeSpan(12, 0, 0) &&
        currentTime <= new TimeSpan(14, 0, 0))
        ||
        (currentTime >= new TimeSpan(18, 0, 0) &&
        currentTime <= new TimeSpan(20, 30, 0));
        order.DeliveryPrice =
        order.DishesTotal > 800 ? 0 : 70;
        if (isPeak)
            order.DeliveryPrice += 35;
        order.EstimatedDeliveryMinutes = 40;
        if (isPeak || dishes.Count > 5)
            order.EstimatedDeliveryMinutes += 20;
        order.TotalAmount =
        order.DishesTotal + order.DeliveryPrice;
        order.Status = OrderStatus.Pending;
        order.CreatedAt = DateTime.Now;
        order.DeliveredAt = null;
        order.CourierId = null;
        order.Id = data.DeliveryOrders.Count == 0
        ? 1
        : data.DeliveryOrders.Max(x => x.Id) + 1;
    data.DeliveryOrders.Add(order);
        SaveData(data);
        return CreatedAtAction(
        nameof(GetById),
        new { id = order.Id },
        order);
    }
    [HttpPut("{id}")]
    public IActionResult Update(
    int id,
    DeliveryOrder updatedOrder,
    [FromServices] IValidator<DeliveryOrder> validator)
    {
        var validation = validator.Validate(updatedOrder);
        if (!validation.IsValid)
            return BadRequest(validation.Errors);
        var data = LoadData();
        var order = data.DeliveryOrders
        .FirstOrDefault(x => x.Id == id);
        if (order == null)
            return NotFound("Замовлення не знайдено.");
        if (order.Status != OrderStatus.Pending)
            return BadRequest(
            "Змінювати замовлення можна тільки у статусі Pending.");
        updatedOrder.Id = id;
        updatedOrder.Status = order.Status;
        updatedOrder.CreatedAt = order.CreatedAt;
        data.DeliveryOrders.Remove(order);
        data.DeliveryOrders.Add(updatedOrder);
        SaveData(data);
        return Ok(updatedOrder);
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
            "Замовлення можна скасувати тільки до початку приготування.");
        data.DeliveryOrders.Remove(order);
        SaveData(data);
    return NoContent();
    }
    [HttpPatch("{id}/status")]
    public IActionResult ChangeStatus(
    int id,
    OrderStatus newStatus,
    int? courierId = null)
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
            $"Неможливий перехід {order.Status} → {newStatus}.");
        if (newStatus == OrderStatus.InTransit)
        {
            if (courierId == null)
                return BadRequest(
                "Для статусу InTransit необхідно призначити кур'єра.");
            order.CourierId = courierId;
        }
        order.Status = newStatus;
        if (newStatus == OrderStatus.Delivered)
            order.DeliveredAt = DateTime.Now;
        SaveData(data);
        return Ok(order);
    }
}