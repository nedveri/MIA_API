using System.Text.Json;
using FoodDeliveryApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DishesController : ControllerBase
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
        return Ok(LoadData().Dishes);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var dish = LoadData().Dishes
            .FirstOrDefault(x => x.Id == id);

        if (dish == null)
            return NotFound("Страву не знайдено.");

        return Ok(dish);
    }

    [HttpPost]
    public IActionResult Create(Dish dish)
    {
        var data = LoadData();

        bool restaurantExists = data.Restaurants
            .Any(x => x.Id == dish.RestaurantId);

        if (!restaurantExists)
            return BadRequest("Ресторан не знайдено.");

        dish.Id = data.Dishes.Count == 0
            ? 1
            : data.Dishes.Max(x => x.Id) + 1;

        data.Dishes.Add(dish);
        SaveData(data);

        return CreatedAtAction(
            nameof(GetById),
            new { id = dish.Id },
            dish);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, Dish updatedDish)
    {
        var data = LoadData();

        var dish = data.Dishes.FirstOrDefault(x => x.Id == id);

        if (dish == null)
            return NotFound("Страву не знайдено.");

        bool restaurantExists = data.Restaurants
            .Any(x => x.Id == updatedDish.RestaurantId);

        if (!restaurantExists)
            return BadRequest("Ресторан не знайдено.");

        dish.RestaurantId = updatedDish.RestaurantId;
        dish.Name = updatedDish.Name;
        dish.Price = updatedDish.Price;
        dish.IsAvailable = updatedDish.IsAvailable;

        SaveData(data);

        return Ok(dish);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = LoadData();

        var dish = data.Dishes.FirstOrDefault(x => x.Id == id);

        if (dish == null)
            return NotFound("Страву не знайдено.");

        data.Dishes.Remove(dish);
        SaveData(data);

        return NoContent();
    }
}