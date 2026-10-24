namespace FoodDeliveryApi.Models;

public class JsonData
{
    public List<Restaurant> Restaurants { get; set; } = new();

    public List<Dish> Dishes { get; set; } = new();

    public List<DeliveryOrder> DeliveryOrders { get; set; } = new();
}