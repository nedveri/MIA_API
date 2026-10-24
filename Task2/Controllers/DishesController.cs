using System.Text.Json;
using FoodDeliveryApi.Models;
using FluentValidation;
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
        return Ok(data.Dishes);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var data = LoadData();

        var dish = data.Dishes.FirstOrDefault(x => x.Id == id);

        if (dish == null)
            return NotFound("Страву не знайдено.");

        return Ok(dish);
    }

    [HttpPost]
    public IActionResult Create(
        Dish dish,
        [FromServices] IValidator<Dish> validator)
    {
        var validation = validator.Validate(dish);

        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var data = LoadData();

        var restaurant = data.Restaurants
            .FirstOrDefault(x => x.Id == dish.RestaurantId);

        if (restaurant == null)
            return BadRequest("Ресторан не існує.");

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
    public IActionResult Update(
        int id,
        Dish dish,
        [FromServices] IValidator<Dish> validator)
    {
        var validation = validator.Validate(dish);

        if (!validation.IsValid)
            return BadRequest(validation.Errors);

        var data = LoadData();

        var existing = data.Dishes.FirstOrDefault(x => x.Id == id);

        if (existing == null)
            return NotFound("Страву не знайдено.");

        var restaurant = data.Restaurants
            .FirstOrDefault(x => x.Id == dish.RestaurantId);

        if (restaurant == null)
            return BadRequest("Ресторан не існує.");

        dish.Id = id;

        data.Dishes.Remove(existing);
        data.Dishes.Add(dish);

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