using System.Net;
using System.Net.Http.Json;
using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Models;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Driver;
using Task2.IntegrationTests.Infrastructure;
using Xunit;

namespace Task2.IntegrationTests;

public class RestaurantsControllerTests : IClassFixture<FoodDeliveryApiFactory>, IDisposable
{
    private const string Route = "/api/Restaurants";

    private readonly HttpClient _client;
    private readonly IMongoCollection<Restaurant> _restaurants;

    public RestaurantsControllerTests(FoodDeliveryApiFactory factory)
    {
        _client = factory.CreateClient();
        _restaurants = factory.Services
            .GetRequiredService<IMongoDatabase>()
            .GetCollection<Restaurant>("Restaurants");

        _restaurants.DeleteMany(FilterDefinition<Restaurant>.Empty);
    }

    [Fact]
    public async Task GetAll_ReturnsRestaurants()
    {
        await AddRestaurantAsync("Pizza House");

        var response = await _client.GetAsync(Route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<List<RestaurantResponseDto>>();
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("Pizza House", result[0].Name);
    }

    [Fact]
    public async Task GetById_ExistingRestaurant_ReturnsRestaurant()
    {
        var restaurant = await AddRestaurantAsync("Pizza House");

        var response = await _client.GetAsync($"{Route}/{restaurant.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<RestaurantResponseDto>();
        Assert.NotNull(result);
        Assert.Equal(restaurant.Id, result.Id);
    }

    [Fact]
    public async Task GetById_MissingRestaurant_ReturnsNotFound()
    {
        var id = ObjectId.GenerateNewId().ToString();

        var response = await _client.GetAsync($"{Route}/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Create_ValidRestaurant_SavesRestaurant()
    {
        var dto = new CreateRestaurantDto(
            "Pizza House", "Main Street 10", true, 150m);

        var response = await _client.PostAsJsonAsync(Route, dto);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<RestaurantResponseDto>();
        Assert.NotNull(result);

        var saved = await _restaurants
            .Find(x => x.Id == result.Id)
            .FirstOrDefaultAsync();

        Assert.NotNull(saved);
        Assert.Equal(dto.Name, saved.Name);
    }

    [Fact]
    public async Task Create_InvalidRestaurant_ReturnsBadRequest()
    {
        var dto = new CreateRestaurantDto("", "x", true, -1m);

        var response = await _client.PostAsJsonAsync(Route, dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ExistingRestaurant_UpdatesDatabase()
    {
        var restaurant = await AddRestaurantAsync("Old Name");
        var dto = new UpdateRestaurantDto(
            "New Name", "New Street 20", false, 200m);

        var response = await _client.PutAsJsonAsync(
            $"{Route}/{restaurant.Id}", dto);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await _restaurants
            .Find(x => x.Id == restaurant.Id)
            .FirstOrDefaultAsync();

        Assert.NotNull(updated);
        Assert.Equal("New Name", updated.Name);
        Assert.Equal("New Street 20", updated.Address);
        Assert.False(updated.IsOpen);
        Assert.Equal(200m, updated.MinOrderAmount);
    }

    [Fact]
    public async Task Update_MissingRestaurant_ReturnsNotFound()
    {
        var id = ObjectId.GenerateNewId().ToString();
        var dto = new UpdateRestaurantDto(
            "New Name", "New Street 20", true, 200m);

        var response = await _client.PutAsJsonAsync($"{Route}/{id}", dto);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingRestaurant_DeletesFromDatabase()
    {
        var restaurant = await AddRestaurantAsync("Pizza House");

        var response = await _client.DeleteAsync($"{Route}/{restaurant.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var deleted = await _restaurants
            .Find(x => x.Id == restaurant.Id)
            .FirstOrDefaultAsync();
        Assert.Null(deleted);
    }

    [Fact]
    public async Task Delete_MissingRestaurant_ReturnsNotFound()
    {
        var id = ObjectId.GenerateNewId().ToString();

        var response = await _client.DeleteAsync($"{Route}/{id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<Restaurant> AddRestaurantAsync(string name)
    {
        var restaurant = new Restaurant
        {
            Id = ObjectId.GenerateNewId().ToString(),
            Name = name,
            Address = "Main Street 10",
            IsOpen = true,
            MinOrderAmount = 100m
        };

        await _restaurants.InsertOneAsync(restaurant);
        return restaurant;
    }

    public void Dispose() => _client.Dispose();
}
