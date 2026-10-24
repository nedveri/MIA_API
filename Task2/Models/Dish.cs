using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryApi.Models;

public class Dish
{
    public int Id { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    public bool IsAvailable { get; set; }
}