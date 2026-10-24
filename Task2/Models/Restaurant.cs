using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryApi.Models;

public class Restaurant
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 5)]
    public string Address { get; set; } = string.Empty;

    public bool IsOpen { get; set; }

    [Range(0, 100000)]
    public decimal MinOrderAmount { get; set; }
}