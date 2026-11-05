using MongoDB.Driver;

namespace FoodDeliveryApi.Repositories;

public class MongoRepository<T> : IRepository<T> where T : class
{
    private readonly IMongoCollection<T> _collection;

    public MongoRepository(IMongoDatabase database, string collectionName)
    {
        _collection = database.GetCollection<T>(collectionName);
    }

    public Task<List<T>> GetAllAsync() =>
        _collection.Find(FilterDefinition<T>.Empty).ToListAsync();

    public Task<T?> GetByIdAsync(string id) =>
        _collection.Find(Builders<T>.Filter.Eq("_id", MongoDB.Bson.ObjectId.Parse(id)))
            .FirstOrDefaultAsync();

    public Task CreateAsync(T entity) =>
        _collection.InsertOneAsync(entity);

    public async Task UpdateAsync(string id, T entity)
    {
        var filter = Builders<T>.Filter.Eq(
            "_id", MongoDB.Bson.ObjectId.Parse(id));

        var result = await _collection.ReplaceOneAsync(filter, entity);

        if (result.MatchedCount == 0)
            throw new KeyNotFoundException("Запис не знайдено.");
    }

    public async Task DeleteAsync(string id)
    {
        var filter = Builders<T>.Filter.Eq(
            "_id", MongoDB.Bson.ObjectId.Parse(id));

        var result = await _collection.DeleteOneAsync(filter);

        if (result.DeletedCount == 0)
            throw new KeyNotFoundException("Запис не знайдено.");
    }
}