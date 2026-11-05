using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FoodDeliveryApi.Models;

public class DeliveryOrder
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string RestaurantId { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public List<string> DishIds { get; set; } = new();

    public string DeliveryAddress { get; set; } = string.Empty;
    public decimal DishesTotal { get; set; }
    public decimal DeliveryPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public int EstimatedDeliveryMinutes { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    [BsonRepresentation(BsonType.ObjectId)]
    public string? CourierId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeliveredAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public decimal CancellationCharge { get; set; }
}