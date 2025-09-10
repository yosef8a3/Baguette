using Baguette.Domain.ValueObjects;

namespace Baguette.Domain.Entities;

public class Recipe
{
    public string Id { get; private set; } = Guid.NewGuid().ToString();
    public string ProductId { get; private set; }
    public List<RecipeIngredient> Ingredients { get; private set; } = new();

    public Recipe(string productId, List<RecipeIngredient> ingredients)
    {
        ProductId = productId;
        Ingredients = ingredients;
    }
}
