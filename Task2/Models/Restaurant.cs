using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FoodDeliveryApi.Models;

public class Restaurant
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsOpen { get; set; }
    public decimal MinOrderAmount { get; set; }
}