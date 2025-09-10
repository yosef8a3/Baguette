using MongoDB.Driver;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class GenericRepository<T>
{
    private readonly IMongoCollection<T> _collection;

    public GenericRepository(IMongoDatabase database, string collectionName)
    {
        _collection = database.GetCollection<T>(collectionName);
    }

    public async Task InsertAsync(T entity) => await _collection.InsertOneAsync(entity);

    public async Task<List<T>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();

    public async Task<T?> GetByIdAsync(string id) =>
        await _collection.Find(Builders<T>.Filter.Eq("Id", id)).FirstOrDefaultAsync();
}
