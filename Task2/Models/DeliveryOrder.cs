using System.ComponentModel.DataAnnotations;

namespace FoodDeliveryApi.Models;

public class DeliveryOrder
{
    public int Id { get; set; }

    [Required]
    public int RestaurantId { get; set; }

    [Required]
    [MinLength(1)]
    public List<int> DishIds { get; set; } = new();

    [Required]
    [StringLength(200, MinimumLength = 5)]
    public string DeliveryAddress { get; set; } = string.Empty;

    public decimal DishesTotal { get; set; }

    public decimal DeliveryPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public int EstimatedDeliveryMinutes { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int? CourierId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime? DeliveredAt { get; set; }
}