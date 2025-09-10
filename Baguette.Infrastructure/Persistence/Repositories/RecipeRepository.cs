using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Persistence.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly IMongoCollection<Recipe> _collection;

    public RecipeRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Recipe>("Recipes");
    }

    public async Task CreateAsync(Recipe recipe) =>
        await _collection.InsertOneAsync(recipe);

    public async Task<Recipe?> GetByProductIdAsync(string productId) =>
        await _collection.Find(r => r.ProductId == productId).FirstOrDefaultAsync();
}
