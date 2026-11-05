using FoodDeliveryApi.Models;
using MongoDB.Driver;

namespace FoodDeliveryApi.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MongoRepository<AppUser> _repository;
    private readonly IMongoCollection<AppUser> _users;

    public UserRepository(IMongoDatabase database)
    {
        _repository = new MongoRepository<AppUser>(database, "Users");
        _users = database.GetCollection<AppUser>("Users");
    }

    public Task<List<AppUser>> GetAllAsync() =>
        _repository.GetAllAsync();

    public Task<AppUser?> GetByIdAsync(string id) =>
        _repository.GetByIdAsync(id);

    public Task CreateAsync(AppUser user) =>
        _repository.CreateAsync(user);

    public Task UpdateAsync(string id, AppUser user) =>
        _repository.UpdateAsync(id, user);

    public Task DeleteAsync(string id) =>
        _repository.DeleteAsync(id);

    public Task<AppUser?> GetByEmailAsync(string email) =>
        _users.Find(x => x.Email == email.ToLowerInvariant())
            .FirstOrDefaultAsync();

    public Task<AppUser?> GetByRefreshTokenAsync(string refreshToken) =>
        _users.Find(x => x.RefreshToken == refreshToken)
            .FirstOrDefaultAsync();
}