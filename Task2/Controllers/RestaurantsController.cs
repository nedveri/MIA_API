using System.Text.Json;
using FoodDeliveryApi.Models;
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
        return Ok(LoadData().Restaurants);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var restaurant = LoadData().Restaurants
            .FirstOrDefault(x => x.Id == id);

        if (restaurant == null)
            return NotFound("Ресторан не знайдено.");

        return Ok(restaurant);
    }

    [HttpPost]
    public IActionResult Create(Restaurant restaurant)
    {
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
    public IActionResult Update(int id, Restaurant updatedRestaurant)
    {
        var data = LoadData();

        var restaurant = data.Restaurants
            .FirstOrDefault(x => x.Id == id);

        if (restaurant == null)
            return NotFound("Ресторан не знайдено.");

        restaurant.Name = updatedRestaurant.Name;
        restaurant.Address = updatedRestaurant.Address;
        restaurant.IsOpen = updatedRestaurant.IsOpen;
        restaurant.MinOrderAmount = updatedRestaurant.MinOrderAmount;

        SaveData(data);

        return Ok(restaurant);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var data = LoadData();

        var restaurant = data.Restaurants
            .FirstOrDefault(x => x.Id == id);

        if (restaurant == null)
            return NotFound("Ресторан не знайдено.");

        data.Restaurants.Remove(restaurant);
        SaveData(data);

        return NoContent();
    }
}