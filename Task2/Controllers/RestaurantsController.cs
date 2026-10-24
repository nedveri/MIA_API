using System.Text.Json;
using FoodDeliveryApi.Models;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RestaurantsController : ControllerBase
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
        return Ok(data.Restaurants);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = LoadData();

        var restaurant = data.Restaurants.FirstOrDefault(x => x.Id == id);

        if (restaurant == null)
            return NotFound("Ресторан не знайдено.");

        return Ok(restaurant);
    }

    [HttpPost]
    public IActionResult Create(
        Restaurant restaurant,
        [FromServices] IValidator<Restaurant> validator)
    {
        var validation = validator.Validate(restaurant);

        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var data = LoadData();

        restaurant.Id = data.Restaurants.Count == 0
            ? 1
            : data.Restaurants.Max(x => x.Id) + 1;

        data.Restaurants.Add(restaurant);

        SaveData(data);

        return CreatedAtAction(
            nameof(GetById),
            new { id = restaurant.Id },
            restaurant);
    }

    [HttpPut("{id}")]
    public IActionResult Update(
        int id,
        Restaurant restaurant,
        [FromServices] IValidator<Restaurant> validator)
    {
        var validation = validator.Validate(restaurant);

        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var data = LoadData();

        var existing = data.Restaurants.FirstOrDefault(x => x.Id == id);

        if (existing == null)
            return NotFound("Ресторан не знайдено.");

        restaurant.Id = id;

        data.Restaurants.Remove(existing);
        data.Restaurants.Add(restaurant);

        SaveData(data);

        return Ok(restaurant);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = LoadData();

        var restaurant = data.Restaurants.FirstOrDefault(x => x.Id == id);

        if (restaurant == null)
            return NotFound("Ресторан не знайдено.");

        data.Restaurants.Remove(restaurant);

        SaveData(data);

        return NoContent();
    }
}

public class JsonData
{
    public List<Restaurant> Restaurants { get; set; } = new();
    public List<Dish> Dishes { get; set; } = new();
    public List<DeliveryOrder> DeliveryOrders { get; set; } = new();
}