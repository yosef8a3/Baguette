using Baguette.Application.Interfaces;
using Baguette.Domain.Entities;
using Baguette.Domain.Exceptions;
using Baguette.Domain.ValueObjects;
using MongoDB.Driver;

namespace Baguette.Infrastructure.Services;

public class InventoryService : IInventoryService
{
    private readonly IMongoCollection<InventoryItem> _inventory;
    private readonly IMongoCollection<Recipe> _recipes;

    public InventoryService(IMongoDatabase database)
    {
        _inventory = database.GetCollection<InventoryItem>("Inventory");
        _recipes = database.GetCollection<Recipe>("Recipes");
    }

    public async Task ConsumeForProductAsync(Product product)
    {
        var recipe = await _recipes.Find(r => r.ProductId == product.Id).FirstOrDefaultAsync();
        if (recipe is null)
            throw new DomainException($"Recipe not found for product {product.Name}");

        foreach (var ingredient in recipe.Ingredients)
        {
            var item = await _inventory.Find(i => i.MaterialName == ingredient.MaterialName).FirstOrDefaultAsync();
            if (item is null || item.Quantity < ingredient.Quantity)
                throw new OutOfStockException(ingredient.MaterialName, ingredient.Quantity, item?.Quantity ?? 0);

            var update = Builders<InventoryItem>.Update.Inc(i => i.Quantity, -ingredient.Quantity);
            await _inventory.UpdateOneAsync(i => i.Id == item.Id, update);
        }
    }
}
