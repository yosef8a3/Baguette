using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IMongoCollection<Product> _collection;

    public ProductRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Product>("Products");
    }

    public async Task CreateAsync(Product product) =>
        await _collection.InsertOneAsync(product);

    public async Task<Product?> GetByIdAsync(string id) =>
        await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();

    public async Task<List<Product>> GetAllAsync() =>
        await _collection.Find(_ => true).ToListAsync();
}
