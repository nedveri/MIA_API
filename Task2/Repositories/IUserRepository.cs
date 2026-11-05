using FoodDeliveryApi.Models;

namespace FoodDeliveryApi.Repositories;

public interface IUserRepository : IRepository<AppUser>
{
    Task<AppUser?> GetByEmailAsync(string email);
    Task<AppUser?> GetByRefreshTokenAsync(string refreshToken);
}